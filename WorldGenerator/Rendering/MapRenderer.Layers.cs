using model;
using WorldGenerator.Cells;

namespace WorldGenerator.Rendering;

public static partial class MapRenderer
{
    private static readonly Rgb RoadColor = new(112, 62, 30);
    private static readonly Rgb RiverRouteColor = new(206, 236, 255);
    private static readonly Rgb SeaLaneColor = new(238, 242, 250);
    private static readonly Rgb MarkerEdge = new(24, 20, 20);
    private static readonly Rgb CapitalRing = new(250, 247, 238);

    private static readonly (double HeightM, Rgb Color)[] HypsometricStops =
    [
        (0, new Rgb(72, 128, 76)),
        (60, new Rgb(104, 152, 84)),
        (180, new Rgb(150, 176, 98)),
        (400, new Rgb(206, 194, 122)),
        (700, new Rgb(182, 142, 94)),
        (1100, new Rgb(150, 120, 98)),
        (1600, new Rgb(168, 160, 156)),
        (2400, new Rgb(246, 246, 246)),
    ];

    /// <summary>The biome of a land hamlet: the estimated one of the Detailed stage, or the final one of the Elevated stage.</summary>
    private static Biome? BiomeOf(World world, CellInfo c, bool finalBiomes)
    {
        var kingdom = new KingdomId(c.Kingdom);
        if (finalBiomes && world.ElevationOf(kingdom).Find(c.Hamlet) is { } final) return final.Biome.Biome;
        return world.DetailOf(kingdom).Find(c.Hamlet)?.Biome?.Biome;
    }

    /// <summary>The height of every pixel of the classified buffer, read from the height map of the pixel's kingdom.</summary>
    private static float[] HeightBuffer(World world, MapView view, CellInfo[] info, int bw, int bh, int margin)
    {
        var heights = new float[bw * bh];
        var mpp = view.MetresPerPixel;
        GridCoord? lastKingdom = null;
        HeightMap? map = null;
        for (var y = 0; y < bh; y++)
        {
            var wy = view.Top + (y - margin + 0.5) * mpp;
            for (var x = 0; x < bw; x++)
            {
                var kingdom = info[y * bw + x].Kingdom;
                if (kingdom != lastKingdom)
                {
                    map = world.ElevationOf(new KingdomId(kingdom)).Heights.Map;
                    lastKingdom = kingdom;
                }
                heights[y * bw + x] = (float)map!.Sample(new WorldPoint(view.Left + (x - margin + 0.5) * mpp, wy));
            }
        }
        return heights;
    }

    /// <summary>A hypsometric tint, linear between the stops; the sea from the shore color to the color at 1200 m depth.</summary>
    private static Rgb HeightColor(float h)
    {
        if (h < 0) return Rgb.Lerp(new Rgb(84, 150, 200), new Rgb(22, 46, 100), -h / 1200.0);
        for (var i = 1; i < HypsometricStops.Length; i++)
            if (h <= HypsometricStops[i].HeightM)
            {
                var (h0, c0) = HypsometricStops[i - 1];
                var (h1, c1) = HypsometricStops[i];
                return Rgb.Lerp(c0, c1, (h - h0) / (h1 - h0));
            }
        return HypsometricStops[^1].Color;
    }

    /// <summary>
    /// Hillshade from the height differences to the left and upper pixel, exaggerated 4 ×, lit
    /// from the north-west at 45°: the factor the pixel is scaled by.
    /// </summary>
    private static double Shade(float[] heights, int bw, int x, int y, double mpp)
    {
        var h = heights[y * bw + x];
        var dzdx = (h - heights[y * bw + x - 1]) * 4 / mpp;
        var dzdy = (h - heights[(y - 1) * bw + x]) * 4 / mpp;
        var length = Math.Sqrt(dzdx * dzdx + dzdy * dzdy + 1);
        // The light comes from (−1, −1, √2) / 2: north-west, 45° above the horizon.
        var shade = (0.5 * dzdx + 0.5 * dzdy + 0.7071067811865476) / length;
        return Math.Clamp(1 + 1.25 * (shade - 0.7071067811865476), 0.35, 1.45);
    }

    /// <summary>Roads, river routes and sea lanes as lines, stretch by stretch, from the kingdom that decides each route.</summary>
    private static void DrawTravel(World world, Canvas canvas, MapView view, HashSet<GridCoord> kingdoms)
    {
        var zoom = Math.Clamp(2000 / view.MetresPerPixel / 7, 0.6, 2.2);
        foreach (var kingdom in kingdoms.OrderBy(r => r.Key))
            foreach (var link in world.SettlementOf(new KingdomId(kingdom)).Links)
                foreach (var stretch in link.Stretches)
                {
                    var (color, width) = TravelStyle(stretch.Kind, zoom);
                    if (stretch.Kind == TravelLink.SeaLane)
                    {
                        DrawDotted(canvas, view, stretch.Points, 1.9 * zoom, 5.5 * zoom, color);
                        continue;
                    }
                    for (var i = 1; i < stretch.Points.Count; i++)
                    {
                        var a = stretch.Points[i - 1];
                        var b = stretch.Points[i];
                        canvas.Line(view.ToPixelX(a.X), view.ToPixelY(a.Y), view.ToPixelX(b.X), view.ToPixelY(b.Y),
                            width, color, stretch.Kind == TravelLink.Road ? 1 : 0.85);
                    }
                }
    }

    /// <summary>
    /// A dotted line: a dot every <paramref name="spacing"/> pixels along the line, counted from
    /// its start on the first half and from its end on the second, so that two lines out of one
    /// place put their dots on the same points as long as they run together.
    /// </summary>
    private static void DrawDotted(Canvas canvas, MapView view, IReadOnlyList<WorldPoint> points, double size, double spacing, Rgb color)
    {
        var total = 0.0;
        for (var i = 1; i < points.Count; i++) total += points[i - 1].DistanceTo(points[i]);
        var step = spacing * view.MetresPerPixel;
        var half = (int)(total / 2 / step);

        void Dots(bool fromEnd)
        {
            var next = 0;
            var walked = 0.0;
            for (var i = 1; i < points.Count && next <= half; i++)
            {
                var a = fromEnd ? points[^i] : points[i - 1];
                var b = fromEnd ? points[^(i + 1)] : points[i];
                var length = a.DistanceTo(b);
                for (; next <= half && next * step <= walked + length; next++)
                {
                    var f = length > 0 ? (next * step - walked) / length : 0;
                    canvas.Disc(view.ToPixelX(a.X + (b.X - a.X) * f), view.ToPixelY(a.Y + (b.Y - a.Y) * f), size / 2, color, 0.9);
                }
                walked += length;
            }
        }

        Dots(fromEnd: false);
        Dots(fromEnd: true);
    }

    private static (Rgb Color, double Width) TravelStyle(TravelLink kind, double zoom) =>
        kind == TravelLink.Road ? (RoadColor, 1.5 * zoom)
        : kind == TravelLink.RiverRoute ? (RiverRouteColor, 1.1 * zoom)
        : (SeaLaneColor, 1.1 * zoom);

    /// <summary>The color a kind of route is drawn in.</summary>
    public static Rgb TravelColor(TravelLink kind) => TravelStyle(kind, 1).Color;

    /// <summary>
    /// A diamond for a city Prospect, a dot for a town Prospect and a small dot for a village
    /// Prospect, colored by class. Only Prospects on show are drawn. The capital of the kingdom, the seat of its ruling faction, is
    /// a larger diamond with a light ring, whatever its Prospect is for: the capital is a city.
    /// The wonder of a kingdom is drawn with them, as a star.
    /// </summary>
    private static void DrawProspects(World world, Canvas canvas, MapView view, HashSet<GridCoord> kingdoms)
    {
        var zoom = Math.Clamp(2000 / view.MetresPerPixel / 7, 0.7, 1.8);
        foreach (var kingdom in kingdoms.OrderBy(r => r.Key))
        {
            var plan = world.PlanOf(new KingdomId(kingdom));
            var capital = plan.Factions.Ruling?.Seat;
            foreach (var prospect in plan.Prospects)
            {
                if (!prospect.OnShow) continue;
                var x = view.ToPixelX(prospect.Spot.X);
                var y = view.ToPixelY(prospect.Spot.Y);
                var color = ProspectColor(prospect.Class);
                if (prospect.Hamlet == capital)
                {
                    canvas.Diamond(x, y, 10.5 * zoom, MarkerEdge);
                    canvas.Diamond(x, y, 8.8 * zoom, CapitalRing);
                    canvas.Diamond(x, y, 7 * zoom, MarkerEdge);
                    canvas.Diamond(x, y, 5.5 * zoom, color);
                }
                else if (prospect.ForCity)
                {
                    canvas.Diamond(x, y, 7.5 * zoom, MarkerEdge);
                    canvas.Diamond(x, y, 5.5 * zoom, color);
                }
                else if (prospect.ForVillage)
                {
                    canvas.Disc(x, y, 2.6 * zoom, MarkerEdge);
                    canvas.Disc(x, y, 1.6 * zoom, color);
                }
                else
                {
                    canvas.Disc(x, y, 4.2 * zoom, MarkerEdge);
                    canvas.Disc(x, y, 2.9 * zoom, color);
                }
            }
            if (plan.Wonder is { } wonder) DrawWonder(canvas, view, wonder, zoom);
        }
    }

    /// <summary>The color a wonder is drawn in.</summary>
    public static readonly Rgb WonderColor = new(196, 150, 255);

    /// <summary>A four-pointed star for the wonder of a kingdom (section 20).</summary>
    private static void DrawWonder(Canvas canvas, MapView view, Wonder wonder, double zoom)
    {
        var x = view.ToPixelX(wonder.Spot.X);
        var y = view.ToPixelY(wonder.Spot.Y);
        canvas.FillPolygon(Star(x, y, 9.5 * zoom, 4.2 * zoom), MarkerEdge);
        canvas.FillPolygon(Star(x, y, 7 * zoom, 2.6 * zoom), WonderColor);
    }

    /// <summary>A star of four points: the points up, right, down and left.</summary>
    private static (double X, double Y)[] Star(double cx, double cy, double outer, double inner)
    {
        var i = inner * 0.7071067811865476;
        return
        [
            (cx, cy - outer), (cx + i, cy - i), (cx + outer, cy), (cx + i, cy + i),
            (cx, cy + outer), (cx - i, cy + i), (cx - outer, cy), (cx - i, cy - i),
        ];
    }

    /// <summary>Gold for a Rich Prospect, silver for an Average one and bronze for a Poor one.</summary>
    public static Rgb ProspectColor(ProspectClass prospectClass) =>
        prospectClass == ProspectClass.Rich ? new Rgb(244, 196, 48)
        : prospectClass == ProspectClass.Average ? new Rgb(228, 231, 236)
        : new Rgb(170, 104, 50);
}
