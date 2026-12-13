using model;
using WorldGenerator.Basics;
using WorldGenerator.Biomes;
using WorldGenerator.Cells;

namespace WorldGenerator.Rendering;

/// <summary>What the base color of the map shows.</summary>
public enum MapMode
{
    /// <summary>The elevation type of the counties.</summary>
    Map,
    /// <summary>The biome of the hamlets.</summary>
    Biomes,
    /// <summary>A hypsometric tint of the height map.</summary>
    Height,
    /// <summary>A blank white base, land and sea alike, for looking at the layers alone.</summary>
    None,
    /// <summary>
    /// The biome of the hamlets in the muted colors of an atlas, for a map to be played on: the sea, the coast,
    /// the lakes and the rivers take colors that go with it.
    /// </summary>
    Atlas,
}

/// <summary>The layers drawn on top of the base color.</summary>
public sealed record MapLayers
{
    /// <summary>The main borders: the coastline and the kingdom borders.</summary>
    public bool MainBorders { get; init; } = true;
    /// <summary>The other borders: the county borders and the hamlet borders.</summary>
    public bool OtherBorders { get; init; } = true;
    public bool Rivers { get; init; } = true;
    public bool Lakes { get; init; } = true;
    /// <summary>The Prospects on show (section 15) and the wonders (section 20). They take every kingdom in view to the Planned stage.</summary>
    public bool Prospects { get; init; } = false;
    /// <summary>The travel network (section 16). It takes every kingdom in view and the kingdoms around them to the Settled stage.</summary>
    public bool Travel { get; init; } = false;
    public bool Hillshade { get; init; } = false;
    /// <summary>Biomes mode shows the final biomes (Elevated) instead of the estimated ones (Detailed).</summary>
    public bool FinalBiomes { get; init; } = false;
    /// <summary>The field layers: each tints the land in the bands of one field (section 9).</summary>
    public bool InitialTemperature { get; init; } = false;
    public bool Precipitation { get; init; } = false;
    public bool Prosperity { get; init; } = false;
    public bool Supernatural { get; init; } = false;
    /// <summary>
    /// The population: a dot for every ten persons of a race on a hamlet, the persons of the city, town or
    /// village on it. It takes every kingdom in view to the Settled stage, and the kingdoms around them to Planned.
    /// </summary>
    public bool Population { get; init; } = false;
    /// <summary>The id of the one race the population layer shows; null for every race.</summary>
    public string? PopulationRace { get; init; }
    /// <summary>
    /// The beliefs (society-generation.md section 11): the land of every kingdom is tinted in the color of its
    /// largest belief, stronger with its share. It needs the foundation only and takes no kingdom to a stage.
    /// </summary>
    public bool Beliefs { get; init; } = false;
    /// <summary>
    /// The key of the one belief the belief layer shows (<see cref="MapRenderer.BeliefKey"/>): the kingdoms it
    /// reaches are tinted by its share, and the others are not. Null for the largest belief of every kingdom.
    /// </summary>
    public string? Belief { get; init; }

    public bool Shows(FieldKind kind) => kind switch
    {
        FieldKind.InitialTemperature => InitialTemperature,
        FieldKind.Precipitation => Precipitation,
        FieldKind.Prosperity => Prosperity,
        FieldKind.Supernatural => Supernatural,
        _ => false,
    };

    public static MapLayers None { get; } = new() { MainBorders = false, OtherBorders = false, Rivers = false, Lakes = false };
}

/// <summary>The part of the world an image shows: the world position of its top-left corner and the scale.</summary>
public readonly record struct MapView(double Left, double Top, double MetresPerPixel, int Width, int Height)
{
    public double ToPixelX(double worldX) => (worldX - Left) / MetresPerPixel;
    public double ToPixelY(double worldY) => (worldY - Top) / MetresPerPixel;
}

/// <summary>
/// Drawing the map (map-generation.md section 17): per pixel, classify the pixel's world
/// position and color it; then the borders, rivers, lakes, travel and Prospects on top.
/// Rendering advances the kingdoms in view as far as the requested mode and layers need.
/// </summary>
public static partial class MapRenderer
{
    private static readonly Rgb OceanColor = new(38, 84, 132);
    private static readonly Rgb CoastColor = new(14, 20, 30);
    private static readonly Rgb KingdomBorderColor = new(235, 28, 36);
    private static readonly Rgb WaterColor = new(64, 122, 178);
    private static readonly Rgb AtlasOceanColor = new(132, 162, 172);
    private static readonly Rgb AtlasCoastColor = new(72, 64, 54);
    private static readonly Rgb AtlasKingdomBorderColor = new(122, 70, 42);
    private static readonly Rgb AtlasWaterColor = new(96, 134, 154);

    public static Rgb ElevationColor(Elevation type) =>
        type == Elevation.FlatLand ? new Rgb(143, 174, 93)
        : type == Elevation.Lowland ? new Rgb(92, 134, 74)
        : type == Elevation.Hills ? new Rgb(154, 138, 98)
        : type == Elevation.Mountains ? new Rgb(124, 116, 112)
        : OceanColor;

    public static Canvas Render(World world, MapView view, MapMode mode, MapLayers? layers = null)
    {
        layers ??= new MapLayers();
        var cells = world.Cells;
        var canvas = new Canvas(view.Width, view.Height);
        var mpp = view.MetresPerPixel;

        // Classify every pixel, with a margin of 5 so borders match across neighbouring tiles:
        // a border dot looks up to 5 pixels beyond its own pixel.
        const int margin = 5;
        var bw = view.Width + 2 * margin;
        var bh = view.Height + 2 * margin;
        var info = new CellInfo[bw * bh];
        var kingdomsInView = new HashSet<GridCoord>();
        for (var y = 0; y < bh; y++)
        {
            var wy = view.Top + (y - margin + 0.5) * mpp;
            for (var x = 0; x < bw; x++)
            {
                var c = cells.CellAt(view.Left + (x - margin + 0.5) * mpp, wy);
                info[y * bw + x] = c;
                kingdomsInView.Add(c.Kingdom);
            }
        }

        var needHeight = mode == MapMode.Height || layers.Hillshade;
        var heights = needHeight ? HeightBuffer(world, view, info, bw, bh, margin) : null;

        // Base color, then the field layers on the land.
        var fields = FieldLayers(layers);
        var hamletColor = new Dictionary<long, Rgb>();
        var shownBelief = ParseBeliefKey(layers.Belief);
        var beliefTint = new Dictionary<long, (Rgb Color, double Strength)?>();
        for (var y = 0; y < view.Height; y++)
            for (var x = 0; x < view.Width; x++)
            {
                var c = info[(y + margin) * bw + x + margin];
                Rgb color;
                if (mode == MapMode.Height)
                {
                    color = HeightColor(heights![(y + margin) * bw + x + margin]);
                }
                else if (mode == MapMode.None)
                {
                    color = BlankColor;
                }
                else if (!hamletColor.TryGetValue(c.HamletCell.Key, out color))
                {
                    color = BaseColor(world, c, mode, layers.FinalBiomes);
                    hamletColor[c.HamletCell.Key] = color;
                }
                if (fields.Length > 0 && !c.Ocean)
                {
                    var wx = view.Left + (x + 0.5) * mpp;
                    var wy = view.Top + (y + 0.5) * mpp;
                    foreach (var kind in fields)
                        color = color.Multiply(FieldColor(kind, world.Fields.Sample(kind, wx, wy)));
                }
                if (layers.Beliefs && !c.Ocean)
                {
                    if (!beliefTint.TryGetValue(c.Kingdom.Key, out var tint))
                        beliefTint[c.Kingdom.Key] = tint = BeliefTint(world, c.Kingdom, shownBelief);
                    if (tint is { } t) color = Rgb.Lerp(color, t.Color, t.Strength);
                }
                if (layers.Hillshade && heights != null)
                    color = color.Scale(Shade(heights, bw, x + margin, y + margin, mpp));
                canvas.Set(x, y, color);
            }

        if (layers.MainBorders || layers.OtherBorders)
            DrawBorders(canvas, view, cells, info, bw, margin, layers.MainBorders, layers.OtherBorders,
                mode == MapMode.Atlas ? AtlasCoastColor : CoastColor,
                mode == MapMode.Atlas ? AtlasKingdomBorderColor : KingdomBorderColor);

        // Rivers of a landlocked kingdom can cross its neighbours, so look one ring further.
        // Travel needs the same ring: a link is drawn from the kingdom that decides it, and its
        // route can run anywhere on that kingdom's 3 × 3 raster. This is exact, not cheap: the
        // kingdoms in view include those whose warped land just reaches the view, so a 3 × 3 view
        // settles about 45 kingdoms, and their neighbours must be Planned. A square-based set
        // (25) was measured on 2026-11-21 and drops roads that do reach the view on some seeds
        // (and would cut roads at tile seams in the demo), so it was not taken.
        var around = new HashSet<GridCoord>();
        foreach (var r in kingdomsInView)
            for (var dj = -1; dj <= 1; dj++)
                for (var di = -1; di <= 1; di++)
                    around.Add(r.Offset(di, dj));

        if (layers.Rivers || layers.Lakes)
            foreach (var r in around.OrderBy(r => r.Key))
                DrawWater(world, canvas, view, r, layers, mode == MapMode.Atlas ? AtlasWaterColor : WaterColor);
        if (layers.Population)
            DrawPopulation(world, canvas, view, Race.All.FirstOrDefault(r => r.Id == layers.PopulationRace));
        if (layers.Travel) DrawTravel(world, canvas, view, around);
        if (layers.Prospects) DrawProspects(world, canvas, view, kingdomsInView);
        return canvas;
    }

    private static double Vary(uint purpose, GridCoord c, double amount) =>
        1 + (Hashing.Unit(0x51ed270bu, purpose, c.I, c.J) * 2 - 1) * amount;

    private static Rgb BaseColor(World world, CellInfo c, MapMode mode, bool finalBiomes)
    {
        if (c.Ocean)
            return mode == MapMode.Atlas ? AtlasOceanColor : OceanColor.Scale(Vary(1, c.County, 0.07) * Vary(2, c.Hamlet, 0.03));
        if (mode == MapMode.Atlas && BiomeOf(world, c, finalBiomes) is { } atlasBiome)
        {
            var (r, g, bl) = BiomeRules.AtlasColor(atlasBiome);
            return new Rgb(r, g, bl); // flat: one color per biome, as a painted map has it
        }
        if (mode == MapMode.Biomes)
        {
            var biome = BiomeOf(world, c, finalBiomes);
            if (biome is { } b)
            {
                var (r, g, bl) = BiomeRules.Color(b);
                return new Rgb(r, g, bl); // exact, so a hamlet can be matched against the legend
            }
        }
        return ElevationColor(world.Cells.CountyElevation(c.County)).Scale(Vary(4, c.Hamlet, 0.08));
    }

    private static void DrawBorders(Canvas canvas, MapView view, CellMap cells, CellInfo[] info, int bw, int margin, bool main, bool other, Rgb coastColor, Rgb kingdomBorderColor)
    {
        var mpp = view.MetresPerPixel;
        var showCounties = other && cells.CountySize / mpp >= 24;
        var showHamlets = other && cells.HamletSize / mpp >= 14;
        // Dots are anchored to world pixels so tiles join.
        var gx0 = (long)Math.Round(view.Left / mpp);
        var gy0 = (long)Math.Round(view.Top / mpp);

        for (var y = 0; y < view.Height; y++)
            for (var x = 0; x < view.Width; x++)
            {
                var bx = x + margin;
                var by = y + margin;
                var here = info[by * bw + bx];
                var left = info[by * bw + bx - 1];
                var up = info[(by - 1) * bw + bx];

                if (here.Ocean != left.Ocean || here.Ocean != up.Ocean)
                {
                    // Without the main borders the coast stays as it is: no county or hamlet border is drawn on it.
                    if (main) canvas.Set(x, y, coastColor);
                    continue;
                }
                if (here.Ocean) continue;

                // Kingdom border: a 3 px dot on every point of a 6 px lattice that the border passes.
                var dx = DotOffset(gx0 + x);
                var dy = DotOffset(gy0 + y);
                if (main && Math.Abs(dx) <= 1 && Math.Abs(dy) <= 1 && KingdomEdgeAround(info, bw, bx - dx, by - dy))
                {
                    canvas.Set(x, y, kingdomBorderColor);
                    continue;
                }
                if (showCounties && (here.County != left.County || here.County != up.County))
                    canvas.Set(x, y, canvas.Get(x, y).Scale(0.5));
                else if (showHamlets && (here.Hamlet != left.Hamlet || here.Hamlet != up.Hamlet))
                    canvas.Set(x, y, canvas.Get(x, y).Scale(0.8));
            }
    }

    private const int DotSpacing = 6;

    /// <summary>The offset of a world pixel from the nearest dot lattice line, -3 to 2.</summary>
    private static int DotOffset(long worldPixel)
    {
        var m = (int)(((worldPixel + DotSpacing / 2) % DotSpacing + DotSpacing) % DotSpacing);
        return m - DotSpacing / 2;
    }

    /// <summary>
    /// A kingdom border passes within half a dot spacing of the lattice point. An edge lies on the
    /// left or upper side of its pixel, hence the half pixel shift: a straight border then hits
    /// exactly one lattice line, so the dots neither double nor leave gaps.
    /// </summary>
    private static bool KingdomEdgeAround(CellInfo[] info, int bw, int bx, int by)
    {
        bool Edge(int x, int y)
        {
            var here = info[y * bw + x];
            var left = info[y * bw + x - 1];
            var up = info[(y - 1) * bw + x];
            return (!left.Ocean && !here.Ocean && here.Kingdom != left.Kingdom)
                || (!up.Ocean && !here.Ocean && here.Kingdom != up.Kingdom);
        }
        for (var dy = -2; dy <= 3; dy++)
            for (var dx = -2; dx <= 3; dx++)
                if ((dx - 0.5) * (dx - 0.5) + (dy - 0.5) * (dy - 0.5) <= 9 && Edge(bx + dx, by + dy))
                    return true;
        return false;
    }

    private static void DrawWater(World world, Canvas canvas, MapView view, GridCoord kingdom, MapLayers layers, Rgb waterColor)
    {
        var detail = world.DetailOf(new KingdomId(kingdom));
        var mpp = view.MetresPerPixel;
        if (layers.Lakes)
            foreach (var lake in detail.Lakes)
            {
                var points = new (double, double)[Lakes.LakeShape.RayCount];
                for (var k = 0; k < points.Length; k++)
                {
                    var p = lake.OutlinePoint(k);
                    points[k] = (view.ToPixelX(p.X), view.ToPixelY(p.Y));
                }
                canvas.FillPolygon(points, waterColor);
            }

        if (!layers.Rivers) return;
        // Width = scale · zoom · (0.45 + 3 · (flow / 100)^0.4), zoom = (2 km on screen in px) / 7 clamped to [0.45, 2.2].
        var zoom = Math.Clamp(2000 / mpp / 7, 0.45, 2.2);
        var nodes = detail.Rivers.Nodes;
        foreach (var n in nodes)
        {
            if (n.IsRoot || n.Wet) continue; // the stretch over the sea is hidden
            var parent = nodes[n.Parent];
            var width = 0.8 * zoom * (0.45 + 3 * Math.Pow(n.Flow / 100.0, 0.4));
            canvas.Line(
                view.ToPixelX(n.Position.X), view.ToPixelY(n.Position.Y),
                view.ToPixelX(parent.Position.X), view.ToPixelY(parent.Position.Y),
                width, waterColor);
        }
    }
}
