using model;
using Play;
using WorldGenerator;
using WorldGenerator.Biomes;
using WorldGenerator.Rendering;

namespace PlayDemo;

/// <summary>
/// The map of what the player knows (docs/plans/first-play.md, "Knowledge and the map"), as tiles
/// in the colors of the atlas. A hamlet has one of three states. Unknown: under the veil, where
/// the sea, the coast and the land show as shapes and nothing else. Heard of: the biome in its
/// color, washed out, with the rivers, the lakes and the roads on it. Seen: the same in full color.
/// </summary>
/// <remarks>
/// It is drawing only: no rule reads it. Land the player knows nothing of is drawn from the cell
/// map alone, so looking at the map advances no kingdom. What is drawn on known land is read from
/// the kingdoms the knowledge names, which an arrival has taken to Settled already. The tiles are
/// kept with a stamp of what was known in their reach, and drawn again only when that has gained.
/// </remarks>
public sealed class PlayMap(World world)
{
    public const int TileSize = 256;

    /// <summary>The metres a pixel shows at each zoom level, the widest view first. A hamlet is 8 km: 12 to 200 pixels.</summary>
    public static readonly double[] MetresPerPixel = [640, 320, 160, 80, 40];

    private static readonly Rgb Ocean = new(132, 162, 172), Coast = new(72, 64, 54), Water = new(96, 134, 154), Border = new(122, 70, 42);
    /// <summary>The veil: land the player knows nothing of, in the tone of the paper.</summary>
    private static readonly Rgb Veil = new(224, 217, 200);
    /// <summary>How far a hamlet that is only heard of is washed out towards the veil.</summary>
    private const double HeardOfWash = 0.5;
    private const byte Sea = 0, Unknown = 1, HeardOf = 2, Seen = 3;

    /// <summary>What is drawn of a kingdom on known land, kept as plain points: its roads, its rivers and its lakes.</summary>
    private sealed record Overlay(WorldPoint Site, List<(WorldPoint A, WorldPoint B)> Roads, List<(WorldPoint A, WorldPoint B, int Flow)> Rivers, List<WorldPoint[]> Lakes);

    private readonly Dictionary<(int Z, int X, int Y), (long Stamp, byte[] Png)> _tiles = new();
    private readonly Dictionary<GridCoord, Overlay> _overlays = new();
    private readonly Dictionary<long, Rgb> _biomeColor = new();
    private readonly Dictionary<long, WorldPoint> _sites = new();

    /// <summary>How many tiles were drawn, and how many were answered from those kept: for the tester.</summary>
    public int Drawn { get; private set; }
    public int Kept { get; private set; }

    public WorldPoint SiteOf(HamletId hamlet)
    {
        if (!_sites.TryGetValue(hamlet.Coord.Key, out var site)) _sites[hamlet.Coord.Key] = site = world.Cells.Hamlets.Site(hamlet.Coord);
        return site;
    }

    /// <summary>The tile (x, y) of a zoom level: the square of the world from (x, y) · size to (x + 1, y + 1) · size.</summary>
    public byte[] Tile(Knowledge known, int z, int x, int y)
    {
        var mpp = MetresPerPixel[z];
        var view = new MapView(x * TileSize * mpp, y * TileSize * mpp, mpp, TileSize, TileSize);
        var stamp = StampOf(known, view);
        if (_tiles.TryGetValue((z, x, y), out var kept) && kept.Stamp == stamp)
        {
            Kept++;
            return kept.Png;
        }
        if (_tiles.Count > 4000) _tiles.Clear();
        var png = Draw(known, view, stamp == 0).ToPng();
        _tiles[(z, x, y)] = (stamp, png);
        Drawn++;
        return png;
    }

    /// <summary>
    /// What is known in the reach of a tile, as one number that only grows: 1 for every hamlet
    /// heard of and 2 for every hamlet seen, within three hamlets of the tile. A hamlet of merged
    /// cells reaches further than its site.
    /// </summary>
    private long StampOf(Knowledge known, MapView view)
    {
        var reach = 3 * world.Cells.HamletSize;
        var (left, top) = (view.Left - reach, view.Top - reach);
        var (right, bottom) = (view.Left + view.Width * view.MetresPerPixel + reach, view.Top + view.Height * view.MetresPerPixel + reach);
        long stamp = 0;
        foreach (var (hamlet, learned) in known.Hamlets)
        {
            var site = SiteOf(hamlet);
            if (site.X >= left && site.X <= right && site.Y >= top && site.Y <= bottom) stamp += learned.Familiarity == Familiarity.Seen ? 2 : 1;
        }
        return stamp;
    }

    private Canvas Draw(Knowledge known, MapView view, bool nothingKnown)
    {
        var cells = world.Cells;
        var (mpp, size) = (view.MetresPerPixel, TileSize);
        // Every pixel, with one more to the left and above: a line is drawn where a pixel differs from those two.
        var w = size + 1;
        var state = new byte[w * w];
        var hamlet = new long[w * w];
        var kingdom = new long[w * w];
        var states = new Dictionary<long, byte>();
        for (var py = 0; py < w; py++)
        {
            var wy = view.Top + (py - 1 + 0.5) * mpp;
            for (var px = 0; px < w; px++)
            {
                var c = cells.CellAt(view.Left + (px - 1 + 0.5) * mpp, wy);
                var at = py * w + px;
                (hamlet[at], kingdom[at]) = (c.Hamlet.Key, c.Kingdom.Key);
                if (c.Ocean) continue;
                if (nothingKnown) { state[at] = Unknown; continue; }
                if (!states.TryGetValue(c.Hamlet.Key, out var s))
                    states[c.Hamlet.Key] = s = known.Hamlets.TryGetValue(new HamletId(new HamletCellId(c.Hamlet)), out var learned)
                        ? learned.Familiarity == Familiarity.Seen ? Seen : HeardOf
                        : Unknown;
                state[at] = s;
            }
        }

        var canvas = new Canvas(size, size);
        var ground = new Rgb[size * size];
        for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var at = (y + 1) * w + x + 1;
                var color = state[at] == Sea ? Ocean : state[at] == Unknown ? Veil : BiomeColor(hamlet[at], kingdom[at], state[at]);
                ground[y * size + x] = color;
                canvas.Set(x, y, color);
            }

        if (!nothingKnown)
        {
            // The rivers, the lakes and the roads of every kingdom the player knows of, where they reach the tile.
            // They are drawn whole and then taken off again wherever the land is not known.
            var zoom = Math.Clamp(2000 / mpp / 7, 0.45, 2.2);
            var road = MapRenderer.TravelColor(TravelLink.Road);
            var (left, top, right, bottom) = (view.Left, view.Top, view.Left + size * mpp, view.Top + size * mpp);
            bool Near(WorldPoint a, WorldPoint b) =>
                Math.Max(a.X, b.X) >= left - 4 * mpp && Math.Min(a.X, b.X) <= right + 4 * mpp && Math.Max(a.Y, b.Y) >= top - 4 * mpp && Math.Min(a.Y, b.Y) <= bottom + 4 * mpp;
            var middle = new WorldPoint((left + right) / 2, (top + bottom) / 2);
            var far = 2.5 * cells.KingdomSize + size * mpp;
            foreach (var id in known.Kingdoms.Keys.OrderBy(k => k.Coord.Key))
            {
                var overlay = OverlayOf(id);
                if (overlay.Site.DistanceTo(middle) > far) continue;
                foreach (var lake in overlay.Lakes)
                    if (lake.Any(p => Near(p, p)))
                        canvas.FillPolygon([.. lake.Select(p => (view.ToPixelX(p.X), view.ToPixelY(p.Y)))], Water);
                foreach (var (a, b, flow) in overlay.Rivers)
                    if (Near(a, b))
                        canvas.Line(view.ToPixelX(a.X), view.ToPixelY(a.Y), view.ToPixelX(b.X), view.ToPixelY(b.Y), 0.8 * zoom * (0.45 + 3 * Math.Pow(flow / 100.0, 0.4)), Water);
                foreach (var (a, b) in overlay.Roads)
                    if (Near(a, b))
                        canvas.Line(view.ToPixelX(a.X), view.ToPixelY(a.Y), view.ToPixelX(b.X), view.ToPixelY(b.Y), 1.5 * Math.Max(zoom, 0.6), road);
            }
            for (var y = 0; y < size; y++)
                for (var x = 0; x < size; x++)
                    if (state[(y + 1) * w + x + 1] < HeardOf) canvas.Set(x, y, ground[y * size + x]);
        }

        // The coast everywhere. On known land the border of a kingdom, dashed, and the edge of a hamlet, faint, where a hamlet is wide enough.
        var showHamlets = cells.HamletSize / mpp >= 40;
        var (gx0, gy0) = ((long)Math.Round(view.Left / mpp), (long)Math.Round(view.Top / mpp));
        for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var (here, leftOf, above) = ((y + 1) * w + x + 1, (y + 1) * w + x, y * w + x + 1);
                if ((state[here] == Sea) != (state[leftOf] == Sea) || (state[here] == Sea) != (state[above] == Sea))
                {
                    canvas.Set(x, y, Coast);
                    continue;
                }
                if (state[here] < HeardOf) continue;
                var known2 = state[leftOf] >= HeardOf && state[above] >= HeardOf;
                if (known2 && (kingdom[here] != kingdom[leftOf] || kingdom[here] != kingdom[above]))
                {
                    if (((gx0 + x + gy0 + y) % 6 + 6) % 6 < 4) canvas.Set(x, y, Border);
                }
                else if (showHamlets && (hamlet[here] != hamlet[leftOf] || hamlet[here] != hamlet[above]))
                    canvas.Set(x, y, canvas.Get(x, y).Scale(0.86));
            }
        return canvas;
    }

    /// <summary>The color of a known hamlet: that of its final biome in the atlas, washed out where it is only heard of.</summary>
    private Rgb BiomeColor(long hamletKey, long kingdomKey, byte state)
    {
        if (!_biomeColor.TryGetValue(hamletKey, out var color))
        {
            var root = GridCoord.FromKey(hamletKey);
            var biome = world.Advance(new KingdomId(GridCoord.FromKey(kingdomKey)), KingdomStage.Settled).Hamlets.First(h => h.Id.Coord == root).Biome;
            var (r, g, b) = biome is null ? ((byte)Veil.R, (byte)Veil.G, (byte)Veil.B) : BiomeRules.AtlasColor(biome);
            _biomeColor[hamletKey] = color = new Rgb(r, g, b);
        }
        return state == Seen ? color : Rgb.Lerp(color, Veil, HeardOfWash);
    }

    private Overlay OverlayOf(KingdomId id)
    {
        if (_overlays.TryGetValue(id.Coord, out var overlay)) return overlay;
        var kingdom = world.Advance(id, KingdomStage.Settled);
        var roads = new List<(WorldPoint, WorldPoint)>();
        foreach (var stretch in kingdom.Routes.SelectMany(r => r.Stretches).Where(s => s.Kind == TravelLink.Road))
            for (var i = 1; i < stretch.Points.Count; i++)
                roads.Add((stretch.Points[i - 1], stretch.Points[i]));
        var rivers = new List<(WorldPoint, WorldPoint, int)>();
        if (kingdom.Rivers is { } all)
            foreach (var node in all.Nodes)
                if (!node.IsRoot && !node.Wet) rivers.Add((node.Position, all.Nodes[node.Parent].Position, node.Flow));
        return _overlays[id.Coord] = new Overlay(world.Cells.Kingdoms.Site(id.Coord), roads, rivers, [.. kingdom.Lakes.Select(l => l.Outline.ToArray())]);
    }
}
