using System.Globalization;
using System.Text;
using model;
using Play;
using WorldGenerator.Rendering;

namespace PlayDemo;

/// <summary>
/// The skyline of a settlement (docs/plans/skyline-and-way-rose.md): one house for each household,
/// as SVG. The kind of house and its color say the race of the household, its size the wealth; a
/// windmill stands by the house of a miller, smoke rises from that of a trade with a furnace, and
/// a temple or a shrine has the color of its belief. The land behind follows the elevation and the
/// biome, and the sea is in front of a settlement by the sea.
///
/// The houses are those of <see cref="Houses"/>, solid models in one light (<see cref="HouseModel"/>).
/// It is drawing only: it follows from the place alone, no rule reads it, and what it varies comes
/// from <see cref="Vary"/>, not from the hashing of the generator.
/// </summary>
public static class Skyline
{
    public const int Width = 1100, Height = 520;

    private const double Horizon = 128;

    /// <summary>The vocations with a furnace, a kiln or a kettle: the house of such a head has smoke. None of them is a trade anybody hides.</summary>
    private static readonly HashSet<Vocation> Smokes =
        [Vocation.Brewer, Vocation.CharcoalBurner, Vocation.Smith, Vocation.Smelter, Vocation.Baker, Vocation.Potter];

    // ───────────────────────── The settlement ─────────────────────────

    /// <summary>The drawings a picture uses, each written once and placed as often as it is needed.</summary>
    private sealed class Stock
    {
        private readonly Dictionary<string, HouseModel> _held = [];

        public Item Get(string id, Func<HouseModel> make, bool smoke = false)
        {
            if (!_held.TryGetValue(id, out var model)) _held[id] = model = make();
            return new(id, model, smoke);
        }

        public override string ToString() => "<defs>" + string.Concat(_held.Select(h => $"<g id=\"sk-{h.Key}\">{h.Value}</g>")) + "</defs>";
    }

    /// <summary>The skyline of the settlement of a place. Null where nobody lives.</summary>
    public static string? Of(Place place)
    {
        if (place.Settlement is not { } settlement) return null;
        var vary = new Vary(place.Hamlet.Id.Coord.I, place.Hamlet.Id.Coord.J);
        var households = place.Kingdom.Households.Where(h => h.Settlement == settlement.Id).ToList();
        var stock = new Stock();

        // The houses, the richest first with some disorder: they take the plots from the square outwards.
        var tenants = new List<(Tenant Tenant, double Rank)>();
        foreach (var household in households)
        {
            double rank = household.Wealth.Index + vary.Next() * 1.6;
            var wealth = household.Wealth.Index;
            var smoke = household.HeadVocation is { } work && Smokes.Contains(work);
            tenants.Add((new(variant => stock.Get($"{household.Race.Id}-{wealth}-{variant}", () => Houses.Build(household.Race, RoofOf(household.Race), wealth, variant), smoke), (int)(vary.Next() * Houses.Variants)), rank));
            if (household.HeadVocation == Vocation.Miller) tenants.Add((new(_ => stock.Get("mill", Landmarks.Windmill), 0), rank - 0.01));
        }
        List<Item> Holy(TempleKind kind) => settlement.Temples.Where(t => t.Kind == kind).OrderByDescending(t => t.Households).Select(t =>
        {
            var color = place.Kingdom.BeliefOf(t.Belief)?.Color.Hex ?? "#c0c4c8";
            return kind == TempleKind.Shrine
                ? stock.Get($"shrine-{color[1..]}", () => Landmarks.Shrine(color))
                : stock.Get($"temple-{color[1..]}", () => Landmarks.Temple(color));
        }).ToList();

        var sea = place.Hamlet.IsCoastal;
        var town = settlement.Kind != SettlementKind.Village;
        var plan = new TownPlan(Holy(TempleKind.Temple), Holy(TempleKind.Shrine), [.. tenants.OrderByDescending(t => t.Rank).Select(t => t.Tenant)], town, sea, vary);
        var view = View.Of(plan, Width, 196, sea ? 428 : 496, 40);
        var land = LandOf(place.Hamlet.Biome);

        var pen = new HousePen();
        Backdrop(pen, place, land, vary);
        Ground(pen, land, sea);
        if (land.Fields) Fields(pen, land, plan, view, sea, vary);
        Streets(pen, land, plan, view, town, vary);
        Grass(pen, land, plan, view, sea, vary);
        var scene = new StringBuilder(pen.ToString());
        // The sea lies on the ground, and the pier on the sea. Everything that stands comes after them, the farthest first.
        if (sea) scene.Append(Sea(stock, plan, view, vary));
        var standing = plan.Built.Concat(OnTheSquare(stock, land, plan, town)).Concat(Trees(stock, land, plan, view, sea, vary)).OrderByDescending(s => s.Z).ToList();
        // The air between: a veil over what is far, laid again as the scene comes nearer.
        var veils = new Queue<double>([view.Far * 1.6, view.Far * 0.7]);
        foreach (var at in standing)
        {
            while (veils.Count > 0 && at.Z < veils.Peek()) scene.Append(Veil(view.On(0, veils.Dequeue()).Y));
            scene.Append(Placed(new(at.Item, view.On(at.X, at.Z).X, view.On(at.X, at.Z).Y, view.ScaleAt(at.Z))));
        }
        return Svg(Width, Height, Sky + stock + scene, $"The skyline of {settlement.Name}: {households.Count} houses");
    }

    private static string Veil(double to) =>
        $"<rect y=\"{N(Horizon - 30)}\" width=\"{Width}\" height=\"{N(Math.Max(1, to - Horizon + 30))}\" fill=\"url(#sk-air)\"/>";

    /// <summary>One house of a race, for the legend.</summary>
    public static string HouseOf(Race race)
    {
        var model = Houses.Build(race, RoofOf(race), 2, 0);
        // The same scale for every race, as far as the picture holds it.
        double wide = model.Right - model.Left, scale = Math.Min(1.12, Math.Min(76 / wide, 74 / (12 - model.Top)));
        return Svg(80, 78, $"<g transform=\"translate({N(40 - (model.Left + model.Right) / 2 * scale)} {N(76 - 11 * scale)}) scale({N3(scale)})\">{model}</g>", null);
    }

    private readonly record struct Spot(Item Item, double X, double Y, double Scale);

    private static string Placed(Spot at)
    {
        var use = $"<use href=\"#sk-{at.Item.Id}\" transform=\"translate({N(at.X)} {N(at.Y)}) scale({N3(at.Scale)})\"/>";
        if (!at.Item.Smoke) return use;
        // Smoke that widens and thins out as the wind takes it.
        var (x, y) = (at.X + at.Item.Model.Vent.X * at.Scale, at.Y + at.Item.Model.Vent.Y * at.Scale);
        var pen = new HousePen();
        for (var i = 0; i < 14; i++)
        {
            var t = i / 2.0;
            pen.Disc(x + (t * t * 0.75 + Math.Sin(t * 1.7)) * at.Scale, y - (t * 4.4 + 1) * at.Scale, (1.6 + t * 0.8) * at.Scale, "#f4efe6", Math.Round(0.36 - i * 0.023, 2));
        }
        return use + pen;
    }

    /// <summary>The color of the roofs of a race: that of its dots on the map of the population, softened to stand in the picture.</summary>
    internal static string RoofOf(Race race)
    {
        var c = MapRenderer.RaceColor(race);
        static int Mix(int value, int to) => (int)Math.Round(value * 0.72 + to * 0.28);
        return $"#{Mix(c.R, 0x8a):x2}{Mix(c.G, 0x74):x2}{Mix(c.B, 0x5c):x2}";
    }

    // ───────────────────────── The land ─────────────────────────

    /// <summary>What the land of a biome looks like: the color of its ground and of its far hills, whether it is ploughed, how many trees, and which.</summary>
    private sealed record Land(string Ground, string Far, bool Fields, int Trees, params Landmarks.Tree[] Kinds);

    private static readonly Land Unnamed = new("#a8b070", "#8fa184", true, 14, Landmarks.Tree.Shrub);
    private static readonly IReadOnlyDictionary<Biome, Land> Lands = new Dictionary<Biome, Land>
    {
        [Biome.IceAndSnow] = new("#e6eff3", "#c3d5e0", false, 0),
        [Biome.Tundra] = new("#aeae84", "#93a39a", false, 14, Landmarks.Tree.Shrub),
        [Biome.ColdSteppe] = new("#c4b77a", "#a3aa86", false, 12, Landmarks.Tree.Shrub),
        [Biome.BorealForest] = new("#87a065", "#5f8577", true, 54, Landmarks.Tree.Conifer),
        [Biome.ColdDesert] = new("#d2bd93", "#b8ab95", false, 9, Landmarks.Tree.Shrub),
        [Biome.TemperateGrassland] = new("#a9ba62", "#8dab76", true, 16, Landmarks.Tree.Shrub, Landmarks.Tree.Broadleaf),
        [Biome.WoodlandAndShrubland] = new("#b1ad62", "#8fa270", true, 32, Landmarks.Tree.Shrub, Landmarks.Tree.Broadleaf),
        [Biome.TemperateMixedForest] = new("#92ae60", "#769a78", true, 48, Landmarks.Tree.Broadleaf, Landmarks.Tree.Conifer),
        [Biome.TemperateBroadleafForest] = new("#98b35f", "#7da272", true, 48, Landmarks.Tree.Broadleaf),
        [Biome.TemperateRainForest] = new("#769f58", "#5c8d74", true, 56, Landmarks.Tree.Conifer, Landmarks.Tree.Conifer, Landmarks.Tree.Broadleaf),
        [Biome.HotDesert] = new("#e6bf80", "#d3a877", false, 9, Landmarks.Tree.Cactus),
        [Biome.ThornScrub] = new("#cfae6b", "#b5a077", false, 24, Landmarks.Tree.Shrub, Landmarks.Tree.Umbrella),
        [Biome.Savanna] = new("#d6b75c", "#b7ac66", false, 20, Landmarks.Tree.Umbrella, Landmarks.Tree.Shrub),
        [Biome.TropicalDryForest] = new("#b0ae58", "#8aa062", true, 40, Landmarks.Tree.Umbrella, Landmarks.Tree.Broadleaf),
        [Biome.TropicalRainForest] = new("#6ba34d", "#4a8a60", true, 58, Landmarks.Tree.Broadleaf, Landmarks.Tree.Palm),
        [Biome.Mangrove] = new("#809a55", "#639070", false, 42, Landmarks.Tree.Broadleaf, Landmarks.Tree.Palm, Landmarks.Tree.Shrub),
        [Biome.Volcano] = new("#7a6d68", "#6b5d64", false, 8, Landmarks.Tree.Shrub),
    };

    private static Land LandOf(Biome? biome) => biome is not null && Lands.TryGetValue(biome, out var land) ? land : Unnamed;

    /// <summary>The colors that run into each other: the sky from its height to the horizon, and the sea from the shore outwards.</summary>
    private const string Sky = "<defs><linearGradient id=\"sk-sky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fa6c4\"/><stop offset=\".5\" stop-color=\"#b5d3d6\"/><stop offset=\"1\" stop-color=\"#fbe6c0\"/></linearGradient>"
        + "<linearGradient id=\"sk-sea\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#7cc0bd\"/><stop offset=\".35\" stop-color=\"#4a97a8\"/><stop offset=\"1\" stop-color=\"#2c6585\"/></linearGradient>"
        + "<linearGradient id=\"sk-air\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e3e6d8\" stop-opacity=\"0\"/><stop offset=\".35\" stop-color=\"#e3e6d8\" stop-opacity=\".3\"/><stop offset=\"1\" stop-color=\"#e3e6d8\" stop-opacity=\"0\"/></linearGradient></defs>"
        + "<rect width=\"1100\" height=\"150\" fill=\"url(#sk-sky)\"/>";

    internal static string Hex(string from, string to, double by)
    {
        int Part(int at) { int a = Convert.ToInt32(from.Substring(at, 2), 16), b = Convert.ToInt32(to.Substring(at, 2), 16); return (int)Math.Round(a + (b - a) * by); }
        return $"#{Part(1):x2}{Part(3):x2}{Part(5):x2}";
    }

    /// <summary>The clouds, and the far land in layers: the farther, the more of the sky is in its color.</summary>
    private static void Backdrop(HousePen pen, Place place, Land land, Vary vary)
    {
        for (var i = 0; i < 5; i++)
        {
            double x = 40 + i * 225 + vary.Next() * 120, y = 30 + vary.Next() * 44, s = 0.55 + vary.Next() * 0.6;
            // The outline of heaps on a flat foot: in the shade, and then the part of it in the light.
            (double X, double R)[] heaps = [.. Enumerable.Range(0, 7).Select(k => ((k - 3) * 15.0 + vary.Next() * 6, (8 + vary.Next() * 7) * (1.35 - Math.Abs(k - 3) * 0.24)))];
            // A heap that reaches past the foot sinks to it, so that no cloud ends in a cut.
            double Heap(double at) => heaps.Max(h => Math.Sqrt(Math.Max(0, h.R * h.R - (at - h.X) * (at - h.X)))) * Math.Sqrt(Math.Min(1, (58 - Math.Abs(at)) / 12));
            foreach (var (left, up, color) in ((double, double, string)[])[(0, 1, "#d3dfe0"), (-1.6, 0.98, "#fdf8ec")])
                pen.Shape([(x - 58 * s, y), .. Enumerable.Range(0, 59).Select(k => (x + (k * 2 - 58 + left) * s, y - Math.Max(0, Heap(k * 2 - 58) * up - (up < 1 ? 3.4 : 0)) * s - (up < 1 ? 1.2 * s : 0))), (x + 58 * s, y)], color, 0.88);
        }
        const string haze = "#d9dfd2";
        var elevation = place.County.Elevation;
        var volcano = place.Hamlet.Biome == Biome.Volcano;
        if (elevation == Elevation.Mountains || volcano)
        {
            var cold = place.Hamlet.Climate is { TemperatureC: < 8 };
            var rock = Hex(land.Far, "#7f8494", 0.6);
            for (var layer = 0; layer < 2; layer++)
                for (var i = 0; i < 7; i++)
                    Mountain(pen, i * 185 - 30 + layer * 90 + vary.Next() * 60, (layer == 0 ? 26 : 54) + vary.Next() * 26, 150 - layer * 26 + vary.Next() * 40, Hex(rock, haze, layer == 0 ? 0.55 : 0.2), cold ? 0.42 : layer == 0 ? 0.2 : 0, vary);
            if (volcano) Volcano(pen, 820, vary);
        }
        var high = elevation == Elevation.Hills ? 58.0 : elevation == Elevation.Mountains ? 40 : elevation == Elevation.Lowland ? 32 : 17;
        for (var layer = 0; layer < 3; layer++)
        {
            double a = vary.Next() * 6, b = vary.Next() * 6, rise = high * (1 - layer * 0.27);
            double Top(double x) => Horizon + 6 - rise * (0.6 + 0.28 * Math.Sin(x / (128 - layer * 18) + a) + 0.16 * Math.Sin(x / 57 + b));
            var color = Hex(Hex(land.Far, land.Ground, layer * 0.3), haze, 0.52 - layer * 0.22);
            pen.Shape([(0, Horizon + 30), .. Enumerable.Range(0, 56).Select(i => (i * 20.0, Top(i * 20))), (Width, Horizon + 30)], color);
            // The side of the hills in the light, and woods on the nearer ones.
            pen.Line(Enumerable.Range(0, 56).Select(i => (i * 20.0, Top(i * 20) + 0.8)), HouseModel.Tone(color, 1), 1.4);
            if (layer == 0 || land.Trees < 20) continue;
            for (var i = 0; i < land.Trees * 1.6; i++)
            {
                double x = vary.Next() * Width, y = Top(x) + vary.Next() * 9, r = 2 + vary.Next() * 2.4;
                pen.Disc(x, y, r, HouseModel.Tone(Hex(land.Far, "#3f6b4c", 0.45), -0.1), 0.75);
                pen.Disc(x - r * 0.25, y - r * 0.3, r * 0.6, HouseModel.Tone(Hex(land.Far, "#6d9a58", 0.5), 0.6), 0.75);
            }
        }
    }

    /// <summary>A mountain with a side in the light and one in the shade, spurs down both, and snow.</summary>
    private static void Mountain(HousePen pen, double x, double top, double half, string rock, double snow, Vary vary)
    {
        const double foot = Horizon + 20;
        var high = foot - top;
        List<(double X, double Y)> ridge = [(x, top)], left = [(x, top)], right = [(x, top)];
        for (var i = 1; i <= 6; i++)
        {
            double t = i / 6.0, y = top + high * t;
            ridge.Add((x + (vary.Next() - 0.36) * half * 0.26 * (i % 2 == 0 ? 1 : 0.2) + half * 0.1 * t, y));
            left.Add((x - half * t * (0.92 + vary.Next() * 0.16), y - vary.Next() * 5));
            right.Add((x + half * t * (0.92 + vary.Next() * 0.16), y - vary.Next() * 5));
        }
        pen.Shape(left.Concat(Enumerable.Reverse(ridge)), HouseModel.Tone(rock, 0.95));
        pen.Shape(right.Concat(Enumerable.Reverse(ridge)), HouseModel.Tone(rock, -0.1));
        for (var i = 1; i < 5; i++)
        {
            var at = ridge[i];
            pen.Shape([at, (at.X - half * 0.16, at.Y + high * 0.2), (at.X - half * 0.05, at.Y + high * 0.24)], HouseModel.Tone(rock, 0.35));
            pen.Shape([at, (at.X + half * 0.24, at.Y + high * 0.24), (at.X + half * 0.08, at.Y + high * 0.26)], HouseModel.Tone(rock, 0.3));
        }
        if (snow <= 0) return;
        double s = snow, y1 = top + high * s;
        pen.Shape([(x, top), (x - half * s, y1), (x - half * s * 0.7, y1 - high * 0.05), (x - half * s * 0.5, y1 + high * 0.05), (x - half * s * 0.2, y1 - high * 0.04), (x + half * 0.03, y1 + high * 0.02)], "#fffaf0");
        pen.Shape([(x, top), (x + half * 0.03, y1 + high * 0.02), (x + half * s * 0.34, y1 - high * 0.06), (x + half * s * 0.6, y1 + high * 0.04), (x + half * s, y1)], "#c5d3e4");
    }

    private static void Volcano(HousePen pen, double x, Vary vary)
    {
        Mountain(pen, x, 26, 210, "#5f5258", 0, vary);
        pen.Shape([(x - 32, 46), (x - 17, 36), (x + 17, 36), (x + 32, 46), (x + 16, 52), (x - 16, 52)], "#3c3036");
        pen.Shape([(x - 15, 39), (x + 15, 39), (x + 6, 46), (x + 9, 76), (x + 2, 108), (x - 3, 72), (x - 8, 47)], "#ff8b3a");
        pen.Shape([(x - 8, 40), (x + 8, 40), (x + 3, 50), (x + 3, 84), (x, 60)], "#ffd06a");
        // The plume: one billowing shape that leans with the wind and grows as it goes, and the side of it in the light.
        const int parts = 44;
        (double, double) Edge(int k, double side, double share)
        {
            double t = k / (double)parts, wide = (6 + 25 * t) * Math.Sqrt(Math.Min(1, (1 - t) * 5)) * share;
            return (x - 2 + 215 * Math.Pow(t, 1.35), 38 - 30 * Math.Sqrt(t) + side * wide * (0.72 + 0.28 * Math.Abs(Math.Sin(k * 0.42 + (side > 0 ? 0.9 : 0)))));
        }
        foreach (var (share, color, through) in ((double, string, double)[])[(1, "#6f6468", 0.55), (0.35, "#94888a", 0.5)])
            pen.Shape([.. Enumerable.Range(0, parts + 1).Select(k => Edge(k, -1, 1)), .. Enumerable.Range(0, parts + 1).Reverse().Select(k => share == 1 ? Edge(k, 1, 1) : Edge(k, -1, share))], color, through);
    }

    /// <summary>The bare ground: lighter toward the horizon, richer in front.</summary>
    private static void Ground(HousePen pen, Land land, bool sea)
    {
        const int bands = 7;
        for (var i = 0; i < bands; i++)
        {
            double y = Horizon + 6 + i * i * (sea ? 7 : 9.4), wave = 2 + i * 1.3;
            var at = i;
            pen.Shape([(0, Height), .. Enumerable.Range(0, 28).Select(k => (k * 41.0, y + Math.Sin(k * 0.55 + at * 1.9) * wave)), (Width + 10, Height)], Hex(HouseModel.Tone(land.Ground, 0.9), HouseModel.Tone(land.Ground, 0.2), i / (bands - 1.0)));
        }
    }

    /// <summary>A shape on the ground, given in its units, as it is seen. What is nearer than the picture reaches is brought to its edge.</summary>
    private static IEnumerable<(double X, double Y)> Seen(View view, IEnumerable<(double X, double Z)> shape)
    {
        var nearest = View.Lens * view.High / (Height + 40 - View.Vanish) - view.Far;
        return shape.Select(p => view.On(p.X, Math.Max(p.Z, nearest)));
    }

    /// <summary>The fields around the settlement, on the lines of its blocks, so that their furrows and hedges run to the horizon with its streets.</summary>
    private static void Fields(HousePen pen, Land land, TownPlan plan, View view, bool sea, Vary vary)
    {
        string[] crops = ["#d9b957", "#c9a253", "#8fae4c", "#b98d58", "#e3cb74", "#7da04f"];
        double wide = TownPlan.BlockStep, deep = TownPlan.RowStep;
        for (var row = 26; row >= -6; row--)
            for (var column = -16; column <= 16; column++)
            {
                double u0 = column * wide - wide / 2 + 11, u1 = u0 + wide - 22, v0 = row * deep - 58, v1 = v0 + deep - 14;
                var chance = vary.Next();
                var crop = Hex(crops[(int)(vary.Next() * crops.Length)], land.Ground, 0.3);
                var across = vary.Next() < 0.4;
                var (mx, mz) = plan.Bent((u0 + u1) / 2, (v0 + v1) / 2);
                if (mz + view.Far < 40) continue;
                var (px, py) = view.On(mx, mz);
                // Fewer the farther from the settlement: behind the fields lie the woods.
                if (chance > 0.72 - Math.Max(0, mz) / view.Far * 0.2 - Math.Abs(column) * 0.02 || px < -200 || px > Width + 200 || py < Horizon + 9 || py > (sea ? 405 : Height + 60)) continue;
                (double U, double V)[] corners = [(u0, v0), (u1, v0), (u0, v1), (u1, v1), ((u0 + u1) / 2, (v0 + v1) / 2)];
                if (corners.Any(c => { var (x, z) = plan.Bent(c.U, c.V); return plan.Holds(x, z, 34) || (Math.Abs(x) < 60 && z < 0) || plan.OnRoad(x, z, 12); })) continue;
                Plot(pen, land, plan, view, u0, u1, v0, v1, crop, across, view.ScaleAt(mz) > 0.3 ? 14 : 8);
            }
    }

    /// <summary>One field or garden: its furrows, and a hedge around it.</summary>
    private static void Plot(HousePen pen, Land land, TownPlan plan, View view, double u0, double u1, double v0, double v1, string crop, bool across, int furrows)
    {
        IEnumerable<(double, double)> Quad(double a0, double a1, double b0, double b1) =>
            Seen(view, [plan.Bent(a0, b0), plan.Bent((a0 + a1) / 2, b0), plan.Bent(a1, b0), plan.Bent(a1, b1), plan.Bent((a0 + a1) / 2, b1), plan.Bent(a0, b1)]);
        pen.Shape(Quad(u0 - 3, u1 + 3, v0 - 3, v1 + 3), HouseModel.Tone(Hex(land.Ground, "#4f7040", 0.55), 0.1));
        pen.Shape(Quad(u0, u1, v0, v1), HouseModel.Tone(crop, 0.55));
        for (var i = 0; i < furrows; i += 2)
        {
            double a = (i + 0.5) / furrows, b = (i + 1.4) / furrows;
            pen.Shape(across ? Quad(u0, u1, v0 + (v1 - v0) * a, v0 + (v1 - v0) * b) : Quad(u0 + (u1 - u0) * a, u0 + (u1 - u0) * b, v0, v1), HouseModel.Tone(crop, 0.1));
        }
    }

    /// <summary>A road as it is seen: as wide on the picture as it is near.</summary>
    private static IEnumerable<(double X, double Y)> Strip(View view, IReadOnlyList<(double X, double Z)> way, double width)
    {
        var left = new List<(double, double)>();
        var right = new List<(double, double)>();
        for (var i = 0; i < way.Count; i++)
        {
            var (a, b) = (way[Math.Max(0, i - 1)], way[Math.Min(way.Count - 1, i + 1)]);
            double dx = b.X - a.X, dz = b.Z - a.Z, l = Math.Max(1e-6, Math.Sqrt(dx * dx + dz * dz));
            // Rounded off at both ends.
            var end = Math.Min(Math.Sqrt(Math.Pow(way[i].X - way[0].X, 2) + Math.Pow(way[i].Z - way[0].Z, 2)), Math.Sqrt(Math.Pow(way[i].X - way[^1].X, 2) + Math.Pow(way[i].Z - way[^1].Z, 2)));
            var half = width / 2 * Math.Sqrt(1 - Math.Pow(1 - Math.Min(1, (end + 0.4) / (width / 2)), 2));
            left.Add((way[i].X - dz / l * half, way[i].Z + dx / l * half));
            right.Add((way[i].X + dz / l * half, way[i].Z - dx / l * half));
        }
        return Seen(view, left.Concat(Enumerable.Reverse(right)));
    }

    /// <summary>The trodden ground of the blocks, the streets between them, the square, and the roads that lead away.</summary>
    private static void Streets(HousePen pen, Land land, TownPlan plan, View view, bool town, Vary vary)
    {
        // On pale land the roads are darker than the ground, elsewhere paler.
        var pale = Convert.ToInt32(land.Ground.Substring(1, 2), 16) > 0xd0;
        var road = town ? Hex(land.Ground, pale ? "#a98f70" : "#d8c8a8", 0.82) : Hex(land.Ground, pale ? "#b08d62" : "#dcc08e", 0.8);
        string surface = HouseModel.Tone(road, 0.6), edge = HouseModel.Tone(Hex(road, "#6f5638", 0.42), 0.3), rut = HouseModel.Tone(Hex(road, "#6f5638", 0.2), 0.3);

        // The blocks: a little barer than the land around them.
        var bare = Hex(land.Ground, "#c0a06c", 0.3);
        foreach (var block in plan.Blocks)
        {
            double u0 = block.From - 10, u1 = block.To + 10, v0 = block.V - TownPlan.ToStreet, v1 = block.V + 50;
            pen.Shape(Seen(view, Enumerable.Range(0, 40).Select(i =>
            {
                var (s, c) = Math.SinCos(i * Math.PI / 20);
                static double Square(double t) => Math.Sign(t) * Math.Pow(Math.Abs(t), 0.4);
                return plan.Bent((u0 + u1) / 2 + (u1 - u0) / 2 * Square(c), (v0 + v1) / 2 + (v1 - v0) / 2 * Square(s));
            })), HouseModel.Tone(bare, 0.5));
        }
        // The gardens behind the houses.
        if (land.Fields)
            foreach (var block in plan.Blocks)
                for (var u = block.From + 8; u + 52 < block.To; u += 58)
                    if (vary.Next() < 0.5)
                        Plot(pen, land, plan, view, u, u + 42 + vary.Next() * 8, block.V + 34, block.V + 52, Hex(vary.Next() < 0.6 ? "#86a552" : "#a9804f", land.Ground, 0.25), false, 8);

        var roads = plan.Roads.Concat(Away(plan, view, vary)).ToList();
        foreach (var r in roads) pen.Shape(Strip(view, r.Way, r.Width + 5), edge);
        var square = plan.Square;
        IEnumerable<(double, double)> Paved(double grow) => Seen(view, Enumerable.Range(0, 64).Select(i =>
        {
            // Round the same way as the roads: they are one shape with it.
            var (s, c) = Math.SinCos(-i * Math.PI / 32);
            static double Box(double t) => Math.Sign(t) * Math.Pow(Math.Abs(t), 0.12);
            return plan.Bent((square + grow) * Box(c), TownPlan.RowStep / 2 - TownPlan.ToStreet + (TownPlan.RowStep / 2 + grow) * Box(s));
        }));
        foreach (var r in roads) pen.Shape(Strip(view, r.Way, r.Width), surface);
        if (town)
        {
            pen.Shape(Paved(0), surface);
            // The slabs of the square, whose joints run to the horizon.
            double v0 = -TownPlan.ToStreet + 11, v1 = TownPlan.RowStep - TownPlan.ToStreet - 11, half = square - 15;
            pen.Shape(Seen(view, TownPlan.Line(-half, half, u => plan.Bent(u, v0)).Concat(TownPlan.Line(half, -half, u => plan.Bent(u, v1)))), HouseModel.Tone(Hex(road, "#efe6d2", 0.45), 0.6));
            var joint = HouseModel.Tone(Hex(road, "#8d7a5e", 0.4), 0.4);
            for (var u = -half; u <= half + 1; u += half / Math.Round(half / 17)) pen.Line(Seen(view, TownPlan.Line(v0, v1, v => plan.Bent(u, v))), joint, 0.6);
            for (var k = 0; k <= 7; k++) pen.Line(Seen(view, TownPlan.Line(-half, half, u => plan.Bent(u, v0 + (v1 - v0) * k / 7))), joint, 0.6);
        }
        // The ruts of the carts, thinner where the road is farther.
        foreach (var r in roads.Where(r => r.Main))
            foreach (var side in (double[])[-0.2, 0.2])
                pen.Shape(Strip(view, [.. r.Way.Select((p, i) => (p.X + side * r.Width, p.Z))], 1.5), rut);
    }

    /// <summary>The roads into the land: toward the viewer, to both sides, and back to the horizon.</summary>
    private static IEnumerable<Road> Away(TownPlan plan, View view, Vary vary)
    {
        var (front, rear, left, right) = plan.Exits;
        double lean = vary.Next() < 0.5 ? -1 : 1, turn = vary.Next() * 2;
        // To the viewer, or down to the water.
        var end = View.Lens * view.High / (Height + 40 - View.Vanish) - view.Far - 40;
        yield return new(TownPlan.Avenue * 1.15, true, TownPlan.Line(end, front, v => { var (x, z) = plan.Bent(0, v); var t = front - v; return (x + (plan.First is null ? 0 : lean * t * t / (t + 160) * 0.7), z); }));
        // To the horizon, in bends that grow with the way.
        var steps = Enumerable.Range(0, 90).Select(i => rear * 1.0 + (rear + view.Far) * (Math.Pow(1.034, i) - 1)).TakeWhile(v => view.On(0, v).Y > Horizon + 9).ToList();
        yield return new(TownPlan.Avenue * 0.8, true, [.. steps.Select(v =>
        {
            var (x, z) = plan.Bent(lean * plan.Square, Math.Min(v, rear + 60));
            var t = Math.Log((v + view.Far) / (rear + view.Far));
            return (x + lean * (v - rear) * 0.55 * Math.Sin(t * 2.4 + 0.1), v <= rear + 60 ? z : v + (z - rear - 60));
        })]);
        // To both sides, along the street behind the square.
        foreach (var (from, side) in ((double, int)[])[(left, -1), (right, 1)])
        {
            var far = (Width / 2 + 260) / view.ScaleAt(TownPlan.RowStep) * 1.9;
            if (far <= Math.Abs(from)) continue;
            yield return new(TownPlan.Street, true, TownPlan.Line(from, side * far, u =>
            {
                var (x, z) = plan.Bent(u, TownPlan.RowStep - TownPlan.ToStreet);
                var t = Math.Abs(u) - Math.Abs(from);
                // It bends away from the viewer, but never so far that it does not leave the picture.
                return (x, z + t * t / (t + 500) * (side * lean > 0 ? 0.42 : 0.12) + 16 * Math.Sin(t / 90 + turn) * Math.Min(1, t / 120));
            }));
        }
    }

    /// <summary>Tufts of grass and stones, larger where they are nearer.</summary>
    private static void Grass(HousePen pen, Land land, TownPlan plan, View view, bool sea, Vary vary)
    {
        foreach (var light in (double[])[-0.1, 1])
            for (var i = 0; i < 120; i++)
            {
                double x = vary.Next() * Width, y = Horizon + 50 + vary.Next() * (Height - Horizon - 50), h = 1 + (y - Horizon) / 105;
                var (gx, gz) = view.Under(x, y);
                if ((sea && y > 430) || plan.Holds(gx, gz, 14) || plan.OnRoad(gx, gz, 8) || (Math.Abs(gx) < 90 && gz < 0)) continue;
                for (var k = 0; k < 4; k++) pen.Line([(x + k * h * 0.5, y), (x + k * h * 0.5 + (k - 1.4) * h * 0.24, y - h * (k is 1 or 2 ? 1.25 : 0.8))], HouseModel.Tone(land.Ground, light), 0.7);
            }
    }

    /// <summary>What stands on the square: a well, and in a town the stalls of its market.</summary>
    private static IEnumerable<Standing> OnTheSquare(Stock stock, Land land, TownPlan plan, bool town)
    {
        var (x, z) = plan.Bent(town ? 0 : -22, 10);
        yield return new(stock.Get("well", Landmarks.Well), x, z);
        if (!town)
        {
            // A village has a green with its old tree.
            if (land.Trees == 0) yield break;
            var kind = land.Kinds[^1];
            (x, z) = plan.Bent(26, 16);
            yield return new(stock.Get($"tree-{kind}-3", () => Landmarks.TreeOf(kind, 3)), x, z);
            yield break;
        }
        foreach (var (u, v, kind) in ((double, double, int)[])[(-58, -10, 0), (-34, 32, 1), (40, 30, 2), (66, -12, 1)])
        {
            var (sx, sz) = plan.Bent(u, v);
            if (plan.Built.Any(b => Math.Abs(b.X - sx) < 38 && Math.Abs(b.Z - sz) < 34)) continue;
            yield return new(stock.Get($"stall-{kind}", () => Landmarks.Stall(kind)), sx, sz);
        }
    }

    /// <summary>The trees: some behind the houses, and woods around the settlement, denser away from it.</summary>
    private static IEnumerable<Standing> Trees(Stock stock, Land land, TownPlan plan, View view, bool sea, Vary vary)
    {
        if (land.Trees == 0) yield break;
        Item Tree()
        {
            var kind = land.Kinds[(int)(vary.Next() * land.Kinds.Length)];
            var variant = (int)(vary.Next() * 4);
            return stock.Get($"tree-{kind}-{variant}", () => Landmarks.TreeOf(kind, variant));
        }
        foreach (var house in plan.Built)
            if (vary.Next() < land.Trees / 110.0 + 0.08) yield return new(Tree(), house.X + (vary.Next() < 0.5 ? -1 : 1) * (house.Item.Width / 2 + 2), house.Z + 34 + vary.Next() * 12);
        // By the picture and not by the ground, or nearly all of them would stand at the horizon.
        for (var i = 0; i < land.Trees * 20; i++)
        {
            double x = vary.Next() * (Width + 60) - 30, y = Horizon + 12 + Math.Pow(vary.Next(), 1.5) * ((sea ? 424 : Height + 20) - Horizon - 12);
            var (gx, gz) = view.Under(x, y);
            var side = Math.Abs(x - Width / 2.0) / (Width / 2.0);
            // Woods stand in patches.
            var wood = Math.Max(0, Math.Sin(gx / view.Far * 4.1 + 1.3) * Math.Sin(gz / view.Far * 5.3 + 0.7) + 0.25);
            if (vary.Next() > 0.07 + (0.35 + 0.65 * side) * wood * wood * 1.5 + (y < Horizon + 50 ? 0.25 * wood : 0)) continue;
            // Not before a house either: a tree there would hide it.
            if (plan.Holds(gx, gz, 26) || plan.Holds(gx, gz + 70, 16) || plan.OnRoad(gx, gz, 12) || (Math.Abs(gx) < 110 && gz < 0)) continue;
            yield return new(Tree(), gx, gz);
        }
    }

    /// <summary>The shore and the sea before the settlement, the pier its main road runs out on, and boats.</summary>
    private static string Sea(Stock stock, TownPlan plan, View view, Vary vary)
    {
        var pen = new HousePen();
        double a = vary.Next() * 6;
        double Shore(double x) => 452 + Math.Sin(x / 96 + a) * 5 + Math.Sin(x / 41 + a * 2) * 2;
        IEnumerable<(double, double)> Edge(double down) => Enumerable.Range(0, 57).Select(i => (i * 20.0, Shore(i * 20) + down));
        pen.Shape([.. Edge(-17), (1120, Height), (0, Height)], "#c9ae78");
        pen.Shape([.. Edge(-13), (1120, Height), (0, Height)], "#ead5a2");
        for (var i = 0; i < 34; i++) { double x = vary.Next() * Width; pen.Disc(x, Shore(x) - 3 - vary.Next() * 7, 0.8 + vary.Next() * 1.5, vary.Next() < 0.5 ? "#b59b6a" : "#fbf0cf"); }
        var water = new StringBuilder(pen.ToString());
        water.Append($"<path fill=\"url(#sk-sea)\" d=\"M0 {Height}").Append(string.Concat(Edge(0).Select(p => $"L{N(p.Item1)} {N(p.Item2)}"))).Append($"L1120 {Height}z\"/>");
        pen = new HousePen();
        pen.Line(Edge(1), "#fdfaf0", 2.4);
        pen.Line(Edge(6), "#bfe3dc", 1.2);
        for (var i = 0; i < 80; i++)
        {
            double x = vary.Next() * Width, y = 466 + vary.Next() * 52, l = 6 + (y - 460) * 0.36;
            pen.Line([(x, y), (x + l * 0.3, y - 1.2), (x + l * 0.7, y - 1.2), (x + l, y)], i % 3 == 0 ? "#d7efe8" : "#6fb0bb", 0.9);
        }
        // The pier: planks across, on posts, narrower the farther it is.
        double start = view.Under(0, 438).Z, stop = view.Under(0, 497).Z, half = 13;
        var foot = plan.Bent(0, plan.Exits.Front).X;
        pen.Shape(Seen(view, [(foot - half, start), (foot + half, start), (foot + half, stop), (foot - half, stop)]).Select(p => (p.X + 3, p.Y + 5)), "#28566f", 0.55);
        foreach (var x in (double[])[-half, half])
            for (var k = 0; k <= 5; k++) { var (px, py) = view.On(foot + x, start + (stop - start) * k / 5); var s = view.ScaleAt(start + (stop - start) * k / 5); pen.Line([(px, py - 3 * s), (px, py + 6 * s)], "#4a3526", 2.2 * s); }
        const int planks = 22;
        for (var k = 0; k < planks; k++)
        {
            double z0 = start + (stop - start) * k / planks, z1 = start + (stop - start) * (k + 0.86) / planks;
            pen.Shape(Seen(view, [(foot - half, z0), (foot + half, z0), (foot + half, z1), (foot - half, z1)]), k % 3 == 0 ? "#b98d5c" : k % 3 == 1 ? "#c59a68" : "#ad8253");
        }
        water.Append(pen);
        foreach (var (at, y, s) in ((double, double, double)[])[(110, 484, 1), (760, 500, 1.25), (930, 476, 0.85)])
            water.Append(Placed(new(stock.Get("boat", Landmarks.Boat), at + vary.Next() * 110, y, s)));
        return water.ToString();
    }

    // ───────────────────────── The drawing ─────────────────────────

    private static string N(double value) => Math.Round(value, 1).ToString(CultureInfo.InvariantCulture);
    private static string N3(double value) => Math.Round(value, 3).ToString(CultureInfo.InvariantCulture);

    private static string Svg(int width, int height, string body, string? label) =>
        $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {width} {height}\" stroke-width=\".3\" stroke-linejoin=\"round\" stroke-linecap=\"round\" "
        + (label is null ? "aria-hidden=\"true\"" : $"role=\"img\" aria-label=\"{System.Security.SecurityElement.Escape(label)}\"") + $">{body}</svg>";
}

/// <summary>The numbers a drawing varies by, from 0 to 1: the same for the same two numbers, such as the place of a hamlet.</summary>
internal sealed class Vary(int i, int j)
{
    private uint _state = unchecked((uint)i * 73856093u ^ (uint)j * 19349663u ^ 0x5b1ce7u) | 1u;

    public double Next()
    {
        _state ^= _state << 13;
        _state ^= _state >> 17;
        _state ^= _state << 5;
        return _state / 4294967296.0;
    }
}
