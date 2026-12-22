using System.Globalization;
using System.Text;
using Icons;
using model;
using Play;

namespace PlayDemo;

/// <summary>
/// A cut through the ground of a hamlet (docs/plans/sheet-elements.md): what grows and lives on the
/// land, the soil, the layers of the bedrock of its county, and every resource where it is found,
/// each with its icon and its name on a paper label. The more there is of a resource, the more or
/// the larger it is drawn. Before the hamlet is surveyed the whole cut is dark, and it is the same
/// picture for every hamlet, so that it gives nothing of the land away.
///
/// The page says the same in words beside it, so the picture is hidden from a screen reader. The
/// labels are groups of the class "lab": the page can hide them where they are too small to read,
/// and the picture stands without them.
///
/// It is drawing only: it follows from the place alone, no rule reads it, and what it varies comes
/// from <see cref="Vary"/>, not from the hashing of the generator.
/// </summary>
public static class GroundCut
{
    public const int Width = 760, Height = 360;

    private const string Ink = "#2a241c", Paper = "#fbf8ef", Wood = "#5d4a33", Leaf = "#5d7c55", DarkLeaf = "#4c6b4d",
        PaleLeaf = "#8a9a5c", Bone = "#efe6cf", Water = "#5f8794", Foam = "#a9c3c6", Quartz = "#ece6da";

    /// <summary>How high the tallest things on the ground stand, and the room between two rows of labels.</summary>
    private const double Tallest = 58, LabelHeight = 32, RowStep = 39, Edge = 7;

    // ───────────────────────── The cut ─────────────────────────

    /// <summary>The cut through the ground of a hamlet, or the dark one where it is not explored.</summary>
    public static string Of(Place place, bool explored) =>
        explored ? Explored(place.Hamlet, place.County) : Unsurveyed;

    /// <summary>
    /// The picture of every hamlet that is not surveyed. It is a constant, and not drawn from a place,
    /// so that nothing of the land can find its way into it: not the bedrock, not the sea, and not even
    /// that two hamlets differ.
    /// </summary>
    private static readonly string Unsurveyed = MakeUnsurveyed();

    private static string MakeUnsurveyed()
    {
        var pen = new Pen();
        pen.Fill($"M0 0H{Width}V{Height}H0z", "#4d4a45");
        const string surface = "M0 132C120 120 210 142 340 134S600 120 760 134";
        pen.Fill($"{surface}V{Height}H0z", "#3f3c38");
        var hatch = new StringBuilder();
        for (var x = -200; x < Width; x += 26) hatch.Append($"M{x} {Height}L{x + 130} 134");
        pen.Line(hatch.ToString(), "#4d4a45", 1.2);
        for (var i = 1; i < 4; i++) pen.Line($"M0 {132 + i * 56}C120 {120 + i * 56} 210 {146 + i * 54} 340 {134 + i * 56}S600 {118 + i * 56} 760 {136 + i * 56}", "#55514b", 1.4);
        // The ground lies over the ends of the hatching.
        pen.Fill("M0 0H760V134C600 120 480 126 340 134S120 120 0 132z", "#4d4a45");
        pen.Line(surface, "#6d675e", 2);
        pen.Text(Width / 2.0, 92, "not yet surveyed", 30, "#d8cfbd", "middle");
        return Svg(pen, Height);
    }

    private static string Explored(Hamlet hamlet, County county)
    {
        var vary = new Vary(hamlet.Id.Coord.I, hamlet.Id.Coord.J);
        var finds = hamlet.Resources.Listed.Select(r => FindOf(r.Resource, r.Amount, hamlet.IsCoastal)).ToList();
        var above = finds.Where(f => f.Look.Where != Where.In).OrderBy(f => f.Look.Where).ThenBy(f => f.Look.Order).ToList();
        var below = finds.Where(f => f.Look.Where == Where.In).ToList();

        // The labels take the rows they need, and the ground lies under those of the things on it.
        var up = RowsFor(above);
        var down = RowsFor(below);
        var ground = Math.Max(138, Edge + up * RowStep + Tallest + 8);
        // The rock keeps room for what lies in it under the soil. Only a hamlet with far more names on it
        // than one has as a rule needs a taller picture for that.
        const double soil = 26, least = 58;
        var height = Math.Max(Height, Math.Ceiling(ground + soil + (below.Count == 0 ? 0 : least + 4 + down * RowStep + Edge)));
        var bottom = below.Count == 0 ? height - 14 : height - Edge - down * RowStep - 4;
        var land = LandOf(hamlet.Biome);
        var lie = new Lie(ground, height, county.Elevation, above, hamlet.IsCoastal, vary);

        var pen = new Pen();
        Sky(pen, lie, land, county.Elevation, hamlet, vary);

        // Where each thing of the ground lies: a column of its own under the land, beside the water.
        var clip = $"ground-{hamlet.Id.Coord.I}-{hamlet.Id.Coord.J}";
        var cave = county.Bedrock == Bedrock.Carbonate;
        var columns = below.Count + (cave ? 1 : 0);
        var hollow = cave ? (int)(vary.Next() * columns) : -1;
        var wide = (lie.LandEnd - 16) / Math.Max(1, columns);
        (double X, double W) Column(int at) => (8 + at * wide, wide);

        pen.Out($"<clipPath id=\"{clip}\"><path d=\"{lie.Under(0)}\"/></clipPath><g clip-path=\"url(#{clip})\">");
        Rock(pen, county.Bedrock, lie, vary);
        if (cave)
        {
            var (x, w) = Column(hollow);
            Cave(pen, x + w / 2, (lie.Rock(x + w / 2) + bottom) / 2, Math.Min(w - 10, 170), Math.Min(66, bottom - lie.Rock(x + w / 2) - 16), true);
        }
        Soil(pen, lie, land, vary);
        pen.Out("</g>");
        lie.DrawWater(pen, vary);
        pen.Line(lie.Line(0, 0, lie.LandEnd), Ink, 1.2);
        Tufts(pen, lie, land, vary);

        // The labels keep the order the things stand in, from left to right.
        var under = new List<Label>();
        for (var i = 0; i < below.Count; i++)
        {
            var (x, w) = Column(cave && i >= hollow ? i + 1 : i);
            var room = Math.Min(w - 8, 180);
            // A lone find does not stand stiffly in the middle of its column.
            x += (w - room) * (0.25 + vary.Next() * 0.5);
            var middle = x + room / 2;
            var spot = new Spot(x, room, below[i].Amount.Amount, lie, lie.Rock(middle) + 6, bottom);
            under.Add(new Label(below[i], below[i].Look.Draw(pen, spot, vary)));
        }
        var over = new Label[above.Count];
        // The things that swim or lie in the water come first, since what stands on the shore is in front of it.
        foreach (var (i, find) in above.Index().Reverse())
        {
            var (x, w) = lie.Room[find];
            var spot = new Spot(x, w, find.Amount.Amount, lie, lie.Level, find.Look.Where == Where.Sea ? height : bottom);
            over[i] = new Label(find, find.Look.Draw(pen, spot, vary));
        }
        Labels(pen, over, up, Edge + up * RowStep - (RowStep - LabelHeight), -1);
        Labels(pen, under, down, height - Edge - down * RowStep + (RowStep - LabelHeight), 1);
        return Svg(pen, height);
    }

    /// <summary>Where a resource is found: on the land, in the ground, in a river or a lake, or in the sea.</summary>
    private enum Where { On, In, River, Sea }

    /// <summary>Draws a resource in its spot, and says where the line of its label touches it.</summary>
    private delegate (double X, double Y) Draw(Pen pen, Spot spot, Vary vary);

    /// <summary>
    /// How a resource is drawn: where it is found, how much of the surface it takes beside the others
    /// there, and its place among them from the left (the forest) to the right (the water).
    /// </summary>
    private sealed record Look(Where Where, Draw Draw, double Share = 1, int Order = 50);

    /// <summary>A resource of the hamlet, with its look.</summary>
    private sealed record Find(Resource Resource, ResourceAmount Amount, Look Look)
    {
        /// <summary>The name of the resource, as the page writes it.</summary>
        public string Name { get; } = Amount.Variant ?? Resource.Name;
    }

    private static Find FindOf(Resource resource, ResourceAmount amount, bool coastal) => new(resource, amount,
        Looks.TryGetValue(resource, out var look) ? look(amount.Variant ?? "", coastal) : new Look(Where.In, Lumps("#8d8579", "#6f685d")));

    /// <summary>The room a thing is drawn in: from its left edge, on the land, or between a top and a bottom under it.</summary>
    private readonly record struct Spot(double X, double W, double Amount, Lie Lie, double Top, double Bottom)
    {
        public double M => X + W / 2;
        /// <summary>The middle of the room in the rock.</summary>
        public double Y => (Top + Bottom) / 2;
        public double High => Bottom - Top;
        /// <summary>The share of its room a thing fills: a small amount is seen, a full one fills it.</summary>
        public double Fill => 0.42 + 0.58 * Math.Clamp(Amount, 0, 1);
        public double G(double x) => Lie.Surface(x);
    }

    // ───────────────────────── The lie of the land ─────────────────────────

    /// <summary>
    /// The line of the surface: land from the left, then a river or a lake where something lives or
    /// lies in one, then the sea of a coastal hamlet. It also shares the surface among what is on it.
    /// </summary>
    private sealed class Lie
    {
        private const double RiverDepth = 40, SeaDepth = 78;
        private readonly double _ground, _high, _a, _b, _river, _riverEnd, _sea;

        public Dictionary<Find, (double X, double W)> Room { get; } = [];
        private double Shore => Math.Min(_river, _sea);
        /// <summary>Where the dry land ends: at the first water, or at the edge of the picture.</summary>
        public double LandEnd => Math.Min(Width, Shore);
        /// <summary>How high the water stands.</summary>
        public double Level => _ground + 5;
        public double Ground => _ground;
        /// <summary>The bottom of the picture.</summary>
        public double Foot { get; }

        public Lie(double ground, double foot, Elevation? elevation, List<Find> above, bool coastal, Vary vary)
        {
            (_ground, Foot) = (ground, foot);
            _high = elevation == Elevation.Mountains ? 9 : elevation == Elevation.Hills ? 7 : elevation == Elevation.Lowland ? 4 : 2;
            (_a, _b) = (vary.Next() * 6, vary.Next() * 6);
            var on = above.Where(f => f.Look.Where == Where.On).ToList();
            var river = above.Where(f => f.Look.Where == Where.River).ToList();
            var sea = above.Where(f => f.Look.Where == Where.Sea).ToList();
            var riverShare = river.Count == 0 ? 0 : 1.1 + 0.8 * river.Count;
            var seaShare = sea.Count == 0 && !coastal ? 0 : 1.5 + 0.7 * sea.Count;
            var landShare = Math.Max(4, on.Sum(f => f.Look.Share));
            var unit = Width / (landShare + riverShare + seaShare);
            // Water never takes so much that it is all there is to see.
            var most = 0.3 * Width;
            var (riverWide, seaWide) = (Math.Min(most, unit * riverShare), Math.Min(most, unit * seaShare));
            _sea = seaWide > 0 ? Width - Math.Max(seaWide, 110) : Width + 200;
            _riverEnd = seaWide > 0 ? _sea - 14 : Width - 22;
            _river = riverWide > 0 ? _riverEnd - Math.Max(riverWide, 84) : Width + 200;
            var end = LandEnd - 4;
            var x = 6.0;
            var step = (end - x) / Math.Max(1, on.Sum(f => f.Look.Share));
            foreach (var find in on) { Room[find] = (x, step * find.Look.Share); x += step * find.Look.Share; }
            Divide(river, _river + 9, _riverEnd - 9);
            Divide(sea, _sea + 26, Width - 4);
        }

        private void Divide(List<Find> finds, double from, double to)
        {
            for (var i = 0; i < finds.Count; i++) Room[finds[i]] = (from + (to - from) * i / finds.Count, (to - from) / finds.Count);
        }

        /// <summary>The height of the surface: of the land, or of the bed under the water.</summary>
        public double Surface(double x)
        {
            if (x >= _sea) return _ground + SeaDepth * Math.Pow(Math.Clamp((x - _sea) / (Width - _sea), 0, 1), 0.62);
            if (x >= _river && x <= _riverEnd) return _ground + RiverDepth * Math.Pow(Math.Max(0, Math.Sin(Math.PI * (x - _river) / (_riverEnd - _river))), 0.55);
            // The land is level where it meets the water, so that the water does not stand over its banks.
            var calm = Math.Clamp((Shore - x) / 90, 0, 1);
            return _ground + calm * _high * (Math.Sin(x / 105 + _a) * 0.7 + Math.Sin(x / 47 + _b) * 0.3);
        }

        private double SoilDepth(double x) => 8 + 16 * Math.Clamp((Shore - x) / 60 + 0.4, 0, 1);

        /// <summary>Where the soil ends and the rock begins.</summary>
        public double Rock(double x) => Surface(x) + SoilDepth(x) + 2 * Math.Sin(x / 23 + _b);

        /// <summary>A line along the surface, so many units under it.</summary>
        public string Line(double under, double from, double to) => Trace(x => Surface(x) + under, from, to);
        /// <summary>All the ground under a line along the surface.</summary>
        public string Under(double under) => $"{Line(under, 0, Width)}V{N(Foot)}H0z";
        public string UnderSoil => $"{Trace(Rock, 0, Width)}V{N(Foot)}H0z";

        public void DrawWater(Pen pen, Vary vary)
        {
            if (_river < Width) Fill(pen, _river, _riverEnd, vary);
            if (_sea < Width) Fill(pen, _sea, Width, vary);
        }

        private void Fill(Pen pen, double from, double to, Vary vary)
        {
            var bed = Trace(Surface, from, to);
            pen.Fill($"{bed}V{N(Level)}H{N(from)}z", Water);
            pen.Fill($"M{N(from + 3)} {N(Level)}H{N(to)}v9H{N(from + 8)}z", "#7199a3");
            pen.Line(bed, Ink, 1.2);
            var waves = new StringBuilder();
            for (var x = from + 8; x < to - 14; x += 26) waves.Append($"M{N(x + vary.Next() * 6)} {N(Level + 5 + vary.Next() * 3)}q4 -3.5 8 0t8 0");
            pen.Line(waves.ToString(), Foam, 1.3);
            pen.Line($"M{N(from + 3)} {N(Level)}H{N(to - (to < Width ? 3 : 0))}", "#dfeaea", 1.4);
        }
    }

    /// <summary>A line through the heights of a curve.</summary>
    private static string Trace(Func<double, double> y, double from, double to, double step = 10)
    {
        var line = new StringBuilder($"M{N(from)} {N(y(from))}L");
        for (var x = from + step; x < to; x += step) line.Append($"{N(x)} {N(y(x))} ");
        return line.Append($"{N(to)} {N(y(to))}").ToString();
    }

    /// <summary>The colors of the land of a biome: the turf, the far land behind it and the soil, and whether anything roots in it.</summary>
    private sealed record Land(string Turf, string Far, string Soil, bool Grass = true);

    private static readonly Land Unnamed = new("#a8a877", "#a9b599", "#7b5f42");
    private static readonly IReadOnlyDictionary<Biome, Land> Lands = new Dictionary<Biome, Land>
    {
        [Biome.IceAndSnow] = new("#f2f6f7", "#dbe5e9", "#b9c9cf", false),
        [Biome.Tundra] = new("#a9a67f", "#b3baa8", "#75675a"),
        [Biome.ColdSteppe] = new("#c0b283", "#bcb99c", "#84694a"),
        [Biome.BorealForest] = new("#83926a", "#93a897", "#6e5b49"),
        [Biome.ColdDesert] = new("#cbb995", "#c8bda9", "#a98f6b"),
        [Biome.TemperateGrassland] = new("#a5ab63", "#b3be94", "#5f4a37"),
        [Biome.WoodlandAndShrubland] = new("#aaa564", "#abb48f", "#8a6044"),
        [Biome.TemperateMixedForest] = new("#8c9f63", "#a4b39a", "#6f5641"),
        [Biome.TemperateBroadleafForest] = new("#93a560", "#a2b592", "#6d5540"),
        [Biome.TemperateRainForest] = new("#758f59", "#8aa892", "#5c4a3a"),
        [Biome.HotDesert] = new("#dfc08a", "#dcc19b", "#c49a62"),
        [Biome.ThornScrub] = new("#c9ab72", "#c6b795", "#a9774e"),
        [Biome.Savanna] = new("#cdb266", "#c6bc88", "#a3694a"),
        [Biome.TropicalDryForest] = new("#a5a45a", "#a9b484", "#9c6246"),
        [Biome.TropicalRainForest] = new("#6b974f", "#7fa67d", "#9a5a3f"),
        [Biome.Mangrove] = new("#7c8f56", "#8ea88a", "#5e564c"),
        [Biome.Volcano] = new("#6b625b", "#8d807a", "#4f4540"),
    };

    private static Land LandOf(Biome? biome) => biome is not null && Lands.TryGetValue(biome, out var land) ? land : Unnamed;

    private static void Sky(Pen pen, Lie lie, Land land, Elevation? elevation, Hamlet hamlet, Vary vary)
    {
        string[] sky = ["#c3d3d2", "#d0dad2", "#dfe2d0", "#ece6d0"];
        var band = (lie.Ground + 16) / sky.Length;
        for (var i = 0; i < sky.Length; i++) pen.Fill($"M0 {N(i * band)}H{Width}v{N(band + 1)}H0z", sky[i]);
        for (var i = 0; i < 3; i++)
        {
            var (x, y, l) = (50 + i * 250 + vary.Next() * 110, 18 + vary.Next() * 44, 50 + vary.Next() * 50);
            pen.Line($"M{N(x)} {N(y)}h{N(l)}m{N(14 - l)} 6h{N(l * 0.7)}", "#f3f1e4", 3.4, 0.7);
        }
        var g = lie.Ground + 12;
        // The far land ends at the sea, where the sky comes down to the water.
        var end = lie.Room.Keys.Any(f => f.Look.Where == Where.Sea) || hamlet.IsCoastal ? lie.LandEnd + 6 : Width + 60;
        if (elevation == Elevation.Mountains || hamlet.Biome == Biome.Volcano)
        {
            var peaks = new StringBuilder($"M0 {N(g)}V{N(g - 40)}");
            for (var x = 0.0; x < end - 40;)
            {
                var (half, high) = (36 + vary.Next() * 26, 62 + vary.Next() * 36);
                peaks.Append($"L{N(x + half)} {N(g - high)}L{N(x + half * 1.5)} {N(g - high * 0.72)}l{N(half * 0.12)} -4L{N(x + half * 2)} {N(g - 34)}");
                x += half * 2;
            }
            pen.Fill(peaks.Append($"L{N(end)} {N(g)}z").ToString(), land.Far);
        }
        else
        {
            var high = elevation == Elevation.Hills ? 40 : elevation == Elevation.Lowland ? 25 : 15;
            var (a, b) = (vary.Next() * 6, vary.Next() * 6);
            pen.Fill($"{Trace(x => g - 10 - high * Math.Clamp((end - x) / 90, 0, 1) * (0.62 + 0.28 * Math.Sin(x / 70 + a) + 0.1 * Math.Sin(x / 26 + b)), 0, Math.Min(Width, end), 14)}V{N(g)}H0z", land.Far);
        }
    }

    private static void Soil(Pen pen, Lie lie, Land land, Vary vary)
    {
        pen.Fill($"{Trace(lie.Rock, 0, Width)}L{Trace(lie.Surface, 0, Width)[1..].Replace("L", " ").Trim().Split(' ').Chunk(2).Reverse().Aggregate(new StringBuilder(), (s, p) => s.Append($"{p[0]} {p[1]} "))}z", land.Soil);
        var (stones, roots) = (new StringBuilder(), new StringBuilder());
        for (var i = 0; i < 46; i++)
        {
            var x = vary.Next() * Width;
            stones.Append(Dot(x, lie.Surface(x) + 9 + vary.Next() * 12));
        }
        pen.Line(stones.ToString(), Mix(land.Soil, "#ffffff", 0.22), 2.2);
        for (var i = 0; i < 40; i++)
        {
            var x = vary.Next() * lie.LandEnd;
            roots.Append($"M{N(x)} {N(lie.Surface(x) + 3)}q{N(vary.Next() * 4 - 2)} 4 {N(vary.Next() * 6 - 3)} {N(5 + vary.Next() * 6)}");
        }
        if (land.Grass) pen.Line(roots.ToString(), Mix(land.Soil, "#000000", 0.28), 0.9);
        pen.Line(lie.Line(1.6, 0, lie.LandEnd), land.Turf, 5);
    }

    private static void Tufts(Pen pen, Lie lie, Land land, Vary vary)
    {
        if (!land.Grass) return;
        var tufts = new StringBuilder();
        for (var i = 0; i < 44; i++)
        {
            var x = 4 + vary.Next() * (lie.LandEnd - 12);
            tufts.Append($"M{N(x)} {N(lie.Surface(x))}l-2 -5m2 5l1 -7m-1 7l3 -4");
        }
        pen.Line(tufts.ToString(), Mix(land.Turf, "#3d4a2c", 0.35), 1);
    }

    // ───────────────────────── The bedrock ─────────────────────────

    /// <summary>How the rock under the soil is drawn: after the description of each kind in the list.</summary>
    private static readonly IReadOnlyDictionary<Bedrock, Action<Pen, Lie, Vary>> Rocks = new Dictionary<Bedrock, Action<Pen, Lie, Vary>>
    {
        [Bedrock.Shield] = Gneiss,
        [Bedrock.FoldBelt] = Folds,
        [Bedrock.Granite] = Granite,
        [Bedrock.Volcanic] = LavaAndAsh,
        [Bedrock.Basalt] = Columns,
        [Bedrock.Ophiolite] = SeaFloor,
        [Bedrock.Carbonate] = PaleBeds,
        [Bedrock.Clastic] = SandAndMud,
        [Bedrock.Alluvium] = GravelAndClay,
    };

    private static void Rock(Pen pen, Bedrock? bedrock, Lie lie, Vary vary)
    {
        if (bedrock is not null && Rocks.TryGetValue(bedrock, out var draw)) draw(pen, lie, vary);
        else PlainGround(pen, lie, vary);
    }

    /// <summary>Beds under each other: each covers the ones above it from its own top down.</summary>
    private static void Beds(Pen pen, Lie lie, double sway, double phase, params (double Depth, string Color)[] beds)
    {
        pen.Fill(lie.Under(0), beds[0].Color);
        foreach (var (depth, color) in beds.Skip(1))
            pen.Fill($"{Trace(Bed(lie, depth, sway, phase), 0, Width, 20)}V{N(lie.Foot)}H0z", color);
    }

    /// <summary>The top of a bed: so deep under the ground, swaying a little on its own.</summary>
    private static Func<double, double> Bed(Lie lie, double depth, double sway, double phase) =>
        x => lie.Ground + depth + sway * (Math.Sin(x / 120 + phase) + 0.35 * Math.Sin(x / 43 + phase + depth / 30));

    /// <summary>Old gneiss: light and dark bands kneaded into each other, with flecks along them.</summary>
    private static void Gneiss(Pen pen, Lie lie, Vary vary)
    {
        pen.Fill(lie.Under(0), "#a39ba0");
        string[] tones = ["#8b8189", "#bdaeab", "#7a727b", "#b49a95", "#958b92", "#c6bcb8"];
        var phase = vary.Next() * 6;
        Func<double, double> Kneaded(double depth) => x =>
            lie.Ground + depth + 9 * Math.Sin(x / 88 + phase + depth / 70) + 4.5 * Math.Sin(x / 27 + phase * 2 + depth / 24) + 2 * Math.Sin(x / 11 + depth / 9);
        var i = 0;
        for (double depth = 12; depth < 260; depth += 11 + vary.Next() * 9)
            pen.Line(Trace(Kneaded(depth), 0, Width, 9), tones[i++ % tones.Length], 2.5 + vary.Next() * 6);
        var flecks = new StringBuilder();
        for (var n = 0; n < 170; n++)
        {
            var (x, depth) = (vary.Next() * Width, 14 + vary.Next() * 230);
            var line = Kneaded(depth);
            flecks.Append($"M{N(x)} {N(line(x))}L{N(x + 6)} {N(line(x + 6))}");
        }
        pen.Line(flecks.ToString(), "#554d57", 1.5);
    }

    /// <summary>Strata pushed up like a rucked carpet: one set of beds in tight folds.</summary>
    private static void Folds(Pen pen, Lie lie, Vary vary)
    {
        string[] tones = ["#8f9499", "#b7ab98", "#737a83", "#c6bda9", "#858b88", "#a4957f", "#5f6872", "#bdb5a6"];
        var (phase, i) = (vary.Next() * 6, 0);
        // A sine leaned over to one side, so that the folds lie down as they were pushed.
        double Fold(double x) => Math.Sin(x / 47 + phase + 0.75 * Math.Sin(x / 47 + phase)) * (30 + 9 * Math.Sin(x / 150 + phase));
        pen.Fill(lie.Under(0), tones[^1]);
        for (double depth = -30; depth < 270; depth += 11 + vary.Next() * 9)
        {
            var at = depth;
            pen.Fill($"{Trace(x => lie.Ground + at + Fold(x), 0, Width, 9)}V{N(lie.Foot)}H0z", tones[i++ % tones.Length]);
            if (i % 3 == 0) pen.Line(Trace(x => lie.Ground + at + 5 + Fold(x), 0, Width, 9), "#4f5860", 0.8, 0.6);
        }
    }

    /// <summary>A mass of speckled rock without beds, in joints, and older rock at its edge with the veins it sent out.</summary>
    private static void Granite(Pen pen, Lie lie, Vary vary)
    {
        pen.Fill(lie.Under(0), "#cbb5aa");
        Speckle(pen, lie, "#8d7f7c", 520, 2.3, vary);
        Speckle(pen, lie, "#ece2d8", 380, 2.6, vary);
        Speckle(pen, lie, "#544b4c", 260, 2, vary);
        var joints = new StringBuilder();
        for (var i = 0; i < 9; i++)
        {
            var x = 190 + i * 66 + vary.Next() * 26;
            joints.Append($"M{N(x)} {N(lie.Ground + 18)}q{N(vary.Next() * 12 - 6)} 60 {N(vary.Next() * 14 - 7)} 110t{N(vary.Next() * 10 - 5)} 120");
        }
        for (var i = 0; i < 4; i++) joints.Append(Trace(Bed(lie, 52 + i * 48 + vary.Next() * 10, 4, i), 170, Width, 40));
        pen.Line(joints.ToString(), "#93807a", 1.2, 0.8);
        // The older rock it rose into, dark and baked, on the left.
        var edge = 128 + vary.Next() * 40;
        pen.Fill($"M0 0H{N(edge - 26)}q16 {N(lie.Ground + 40)} 4 {N(lie.Ground + 70)}q-12 40 22 76q30 40 14 {N(lie.Foot)}H0z", "#6f6863");
        var bake = new StringBuilder();
        for (var i = 0; i < 7; i++) bake.Append($"M0 {N(lie.Ground + 36 + i * 32)}q50 {N(-14 + vary.Next() * 8)} {N(edge - 34)} {N(-8 + vary.Next() * 10)}");
        pen.Line(bake.ToString(), "#5a5450", 2.4);
        var veins = new StringBuilder();
        foreach (var (y, l) in ((double, double)[])[(44, 62), (92, 88), (150, 74), (196, 96)])
            veins.Append($"M{N(edge + 16)} {N(lie.Ground + y)}q{N(-l * 0.4)} -9 {N(-l * 0.6)} 2t{N(-l * 0.6)} {N(-6 + vary.Next() * 14)}");
        pen.Line(veins.ToString(), "#d9c6ba", 4);
        pen.Line(veins.ToString(), "#efe6dc", 1.4);
    }

    /// <summary>Beds of ash with cinders between flows of dark lava, and the red pipe they came up through.</summary>
    private static void LavaAndAsh(Pen pen, Lie lie, Vary vary)
    {
        var p = vary.Next() * 6;
        (double Depth, string Color)[] beds = [(0, "#b08f78"), (42, "#5b5150"), (72, "#c3a688"), (92, "#a8806c"), (112, "#4f4748"), (150, "#b99a80"), (176, "#655857"), (208, "#a98872")];
        Beds(pen, lie, 7, p, beds);
        var (cinders, holes, crust) = (new StringBuilder(), new StringBuilder(), new StringBuilder());
        for (var b = 0; b < beds.Length; b++)
        {
            var (from, to) = (beds[b].Depth, b + 1 < beds.Length ? beds[b + 1].Depth : 260);
            var lava = beds[b].Color is "#5b5150" or "#4f4748" or "#655857";
            for (var n = 0; n < (to - from) * 1.7; n++)
            {
                var x = vary.Next() * Width;
                var y = Bed(lie, from, 7, p)(x) + 4 + vary.Next() * (to - from - 7);
                if (lava) holes.Append($"M{N(x)} {N(y)}h{N(2 + vary.Next() * 4)}");
                else cinders.Append(Dot(x, y));
            }
            // The rubble a flow pushes along under itself.
            if (lava) crust.Append(Trace(Bed(lie, from, 7, p), 0, Width, 20));
        }
        pen.Line(cinders.ToString(), "#77604f", 2.4);
        pen.Line(holes.ToString(), "#897b78", 1.6);
        pen.Line(crust.ToString(), "#8c4a38", 3);
        var pipe = 560 + vary.Next() * 110;
        pen.Path($"M{N(pipe)} {N(lie.Foot)}q-4 -50 8 -90t-2 -{N(lie.Foot - 90 - lie.Ground - 40)}h13q8 40 4 {N(lie.Foot - 90 - lie.Ground - 40)}t2 90z", "#9a4f3a", "#5b3329", 1);
    }

    /// <summary>Flow on flow of black rock that cooled into columns, each with a red and crumbled top.</summary>
    private static void Columns(Pen pen, Lie lie, Vary vary)
    {
        var p = vary.Next() * 6;
        double[] tops = [6, 78, 158];
        string[] tones = ["#5e5f63", "#525458", "#47494e"];
        for (var f = 0; f < tops.Length; f++)
        {
            var top = Bed(lie, tops[f], 3, p + f);
            var foot = f + 1 < tops.Length ? Bed(lie, tops[f + 1], 3, p + f + 1) : _ => lie.Foot;
            pen.Fill($"{Trace(top, 0, Width, 20)}V{N(lie.Foot)}H0z", tones[f]);
            var (seams, lights, rests) = (new StringBuilder(), new StringBuilder(), new StringBuilder());
            for (double x = -6 + vary.Next() * 6; x < Width;)
            {
                var w = 15 + vary.Next() * 7;
                seams.Append($"M{N(x)} {N(top(x) + 12)}L{N(x + vary.Next() * 3 - 1.5)} {N(foot(x))}");
                lights.Append($"M{N(x + 3)} {N(top(x) + 14)}V{N(foot(x) - 3)}");
                for (var y = top(x) + 24 + vary.Next() * 26; y < foot(x) - 8; y += 24 + vary.Next() * 26) rests.Append($"M{N(x + 1)} {N(y)}q{N(w / 2)} 4 {N(w - 2)} 0");
                x += w;
            }
            pen.Line(lights.ToString(), "#7a7b7e", 2, 0.5);
            pen.Line(seams.ToString(), "#2f3135", 1.4);
            pen.Line(rests.ToString(), "#36383c", 1);
            pen.Line(Trace(x => top(x) + 6, 0, Width, 20), "#7f5a4c", 12);
            var rubble = new StringBuilder();
            for (var n = 0; n < 90; n++) { var x = vary.Next() * Width; rubble.Append(Dot(x, top(x) + 2 + vary.Next() * 9)); }
            pen.Line(rubble.ToString(), "#a37d69", 2.6);
        }
    }

    /// <summary>The floor of a vanished sea: pillows of lava, a wall of upright sheets under them, and green rock in a net below.</summary>
    private static void SeaFloor(Pen pen, Lie lie, Vary vary)
    {
        pen.Fill(lie.Under(0), "#4d6a5b");
        for (var row = 0; row < 3; row++)
            for (double x = -10 + row * 9; x < Width + 10;)
            {
                var r = 14 + vary.Next() * 7;
                var y = lie.Ground + 30 + row * 17 + vary.Next() * 4;
                pen.Path($"M{N(x)} {N(y)}q1 -10 {N(r)} -11t{N(r)} 11q-2 9 {N(-r)} 8t{N(-r)} -8z", vary.Next() < 0.5 ? "#6f8f79" : "#7d9a80", "#3c5548", 1.4);
                x += r * 2 - 1;
            }
        var p = vary.Next() * 6;
        pen.Fill($"{Trace(Bed(lie, 82, 4, p), 0, Width, 20)}V{N(lie.Foot)}H0z", "#5f7d69");
        var sheets = new StringBuilder();
        for (double x = 4; x < Width; x += 9 + vary.Next() * 9) sheets.Append($"M{N(x)} {N(Bed(lie, 83, 4, p)(x))}l{N(vary.Next() * 4 - 6)} 62");
        pen.Line(sheets.ToString(), "#46604f", 2);
        pen.Fill($"{Trace(Bed(lie, 136, 6, p + 1), 0, Width, 20)}V{N(lie.Foot)}H0z", "#57705a");
        var net = new StringBuilder();
        for (var row = 0; row < 5; row++)
            for (double x = row % 2 * 26 - 20; x < Width; x += 52)
            {
                var y = lie.Ground + 158 + row * 24;
                net.Append($"M{N(x)} {N(y)}q{N(13 + vary.Next() * 6)} {N(-14 - vary.Next() * 4)} 26 -12q{N(12 + vary.Next() * 5)} 3 26 12q-14 13 -26 12t-26 -12z");
            }
        pen.Line(net.ToString(), "#9dbb98", 1.6, 0.75);
    }

    /// <summary>Pale beds of shell, split by upright joints into blocks. The cave of it is drawn beside the resources.</summary>
    private static void PaleBeds(Pen pen, Lie lie, Vary vary)
    {
        var p = vary.Next() * 6;
        string[] tones = ["#d9d0b8", "#e4dcc6", "#cfc6ae", "#ddd5c2", "#c8bfa8"];
        var beds = new List<(double Depth, string Color)> { (0, tones[0]) };
        for (double depth = 26 + vary.Next() * 8; depth < 240; depth += 20 + vary.Next() * 16) beds.Add((depth, tones[beds.Count % tones.Length]));
        Beds(pen, lie, 3.5, p, [.. beds]);
        var (lines, joints, shells) = (new StringBuilder(), new StringBuilder(), new StringBuilder());
        for (var b = 1; b < beds.Count; b++)
        {
            var (top, foot) = (Bed(lie, beds[b].Depth, 3.5, p), Bed(lie, b + 1 < beds.Count ? beds[b + 1].Depth : 270, 3.5, p));
            lines.Append(Trace(top, 0, Width, 20));
            for (double x = vary.Next() * 50; x < Width; x += 40 + vary.Next() * 46) joints.Append($"M{N(x)} {N(top(x))}L{N(x + 1)} {N(foot(x))}");
            for (var n = 0; n < 9; n++)
            {
                var x = vary.Next() * Width;
                shells.Append($"M{N(x)} {N((top(x) + foot(x)) / 2 + vary.Next() * 8 - 2)}a4 4 0 0 1 7 0zm3.5 0v-3.4");
            }
        }
        pen.Line(lines.ToString(), "#a89d84", 1.4);
        pen.Line(joints.ToString(), "#b3a88f", 1.1);
        pen.Line(shells.ToString(), "#a3967b", 0.9);
    }

    /// <summary>Beds of sand, some laid slanting by a river, between thinner beds of dark mud.</summary>
    private static void SandAndMud(Pen pen, Lie lie, Vary vary)
    {
        var p = vary.Next() * 6;
        (double Depth, string Color)[] beds = [(0, "#c49a63"), (48, "#7d6f63"), (64, "#d0aa74"), (106, "#a9674a"), (124, "#8b7b6c"), (138, "#cba26c"), (184, "#75695f"), (202, "#b98d5c")];
        Beds(pen, lie, 6, p, beds);
        var (slants, mud, grains) = (new StringBuilder(), new StringBuilder(), new StringBuilder());
        for (var b = 0; b < beds.Length; b++)
        {
            var (from, to) = (beds[b].Depth, b + 1 < beds.Length ? beds[b + 1].Depth : 260);
            var (top, foot) = (Bed(lie, from, 6, p), Bed(lie, to, 6, p));
            if (beds[b].Color is "#7d6f63" or "#8b7b6c" or "#75695f")
                for (var d = 4.0; d < to - from; d += 4.5)
                    for (var x = vary.Next() * 20; x < Width; x += 40 + vary.Next() * 50) mud.Append($"M{N(x)} {N(top(x) + d)}L{N(x + 24)} {N(top(x + 24) + d)}");
            else if (b is 2 or 5)
                for (var x = vary.Next() * 20; x < Width; x += 17) slants.Append($"M{N(x)} {N(top(x) + 3)}Q{N(x + 5)} {N(foot(x) - 6)} {N(x + 30)} {N(foot(x + 30) - 2)}");
            else
                for (var n = 0; n < 90; n++) { var x = vary.Next() * Width; grains.Append(Dot(x, top(x) + 4 + vary.Next() * (to - from - 6))); }
        }
        pen.Line(slants.ToString(), "#ab8350", 1.1);
        pen.Line(mud.ToString(), "#574c44", 1);
        pen.Line(grains.ToString(), "#8d6a41", 1.7);
    }

    /// <summary>What rivers and ice left lying: gravel, sand and clay in lenses, and no rock at all.</summary>
    private static void GravelAndClay(Pen pen, Lie lie, Vary vary)
    {
        var p = vary.Next() * 6;
        Beds(pen, lie, 6, p, (0, "#a8885f"), (70, "#b99a6c"), (132, "#9c7f5b"), (190, "#87705a"));
        var ripples = new StringBuilder();
        foreach (var d in (double[])[52, 60, 104, 112, 120, 168, 178]) ripples.Append(Trace(Bed(lie, d, 6, p), vary.Next() * 200, 420 + vary.Next() * 330, 24));
        pen.Line(ripples.ToString(), "#8b6f4a", 1, 0.8);
        for (var i = 0; i < 9; i++)
        {
            var (x, w, t) = (30 + i * 84 + vary.Next() * 40, 60 + vary.Next() * 50, 12 + vary.Next() * 10);
            var y = lie.Ground + 46 + i * 5 % 3 * 56 + vary.Next() * 34;
            var clay = i % 2 == 1;
            pen.Fill($"M{N(x - w)} {N(y)}q{N(w * 0.8)} {N(-t * 1.5)} {N(w * 2)} 2q{N(-w * 1.1)} {N(t * 2.1)} {N(-w * 2)} -2z", clay ? "#8f9489" : "#c6ab7e");
            if (clay) { pen.Line($"M{N(x - w * 0.6)} {N(y)}q{N(w * 0.6)} {N(-t * 0.5)} {N(w * 1.2)} 1M{N(x - w * 0.4)} {N(y + 5)}q{N(w * 0.4)} 2 {N(w * 0.8)} -1", "#767c73", 1); continue; }
            var (light, dark) = (new StringBuilder(), new StringBuilder());
            for (var n = 0; n < 26; n++)
            {
                var u = vary.Next() * 1.5 - 0.75;
                (n % 2 == 0 ? light : dark).Append(Dot(x + u * w, y + (vary.Next() - 0.45) * t * (1 - u * u) * 1.2));
            }
            pen.Line(dark.ToString(), "#7d6f60", 5);
            pen.Line(light.ToString(), "#e2d5bd", 4.2);
        }
    }

    /// <summary>The ground of a county whose bedrock is not known, or is of a kind without a drawing of its own.</summary>
    private static void PlainGround(Pen pen, Lie lie, Vary vary)
    {
        Beds(pen, lie, 5, vary.Next() * 6, (0, "#a58c6d"), (60, "#977f63"), (120, "#89735a"), (180, "#7b6751"));
        Speckle(pen, lie, "#6b5a47", 120, 2.4, vary);
        Speckle(pen, lie, "#c2ac8c", 70, 3, vary);
    }

    private static void Speckle(Pen pen, Lie lie, string color, int count, double size, Vary vary)
    {
        var dots = new StringBuilder();
        for (var i = 0; i < count; i++)
        {
            var x = vary.Next() * Width;
            dots.Append(Dot(x, lie.Ground + 12 + vary.Next() * (lie.Foot - lie.Ground - 12)));
        }
        pen.Line(dots.ToString(), color, size);
    }

    /// <summary>A hollow in the rock with dripstone, and a stream on its floor where it is a cave of the land itself.</summary>
    private static void Cave(Pen pen, double x, double y, double w, double h, bool stream)
    {
        var (l, t, b) = (x - w / 2, y - h / 2, y + h / 2);
        pen.Path($"M{N(l)} {N(y + h * 0.2)}q{N(-w * 0.02)} {N(-h * 0.5)} {N(w * 0.24)} {N(-h * 0.52)}q{N(w * 0.2)} {N(-h * 0.3)} {N(w * 0.44)} {N(-h * 0.06)}q{N(w * 0.34)} {N(h * 0.02)} {N(w * 0.32)} {N(h * 0.5)}q0 {N(h * 0.4)} {N(-w * 0.3)} {N(h * 0.36)}H{N(l + w * 0.2)}q{N(-w * 0.2)} {N(h * 0.02)} {N(-w * 0.2)} {N(-h * 0.28)}z", "#4b443d", "#8d8168", 2);
        var drips = new StringBuilder();
        foreach (var (u, d) in ((double, double)[])[(0.27, 0.2), (0.4, 0.34), (0.55, 0.2), (0.68, 0.28), (0.8, 0.16)])
            drips.Append($"M{N(l + w * u - 3)} {N(t + h * 0.16)}h6l-3 {N(h * d)}z");
        foreach (var (u, d) in ((double, double)[])[(0.36, 0.2), (0.72, 0.26)])
            drips.Append($"M{N(l + w * u - 4)} {N(b - h * 0.04)}h8l-4 {N(-h * d)}z");
        pen.Fill(drips.ToString(), "#cdc3aa");
        if (stream) pen.Line($"M{N(l + w * 0.16)} {N(b - h * 0.06)}H{N(l + w * 0.82)}", "#6f97a0", 3.4);
    }

    // ───────────────────────── The table of the resources ─────────────────────────

    private static Look On(int order, Draw draw, double share = 1) => new(Where.On, draw, share, order);
    private static Look In(Draw draw) => new(Where.In, draw);
    private static Look River(Draw draw) => new(Where.River, draw, 1, 80);
    private static Look Sea(Draw draw) => new(Where.Sea, draw, 1, 100);

    /// <summary>
    /// Where each resource is found and how it is drawn, by its variant and by whether the hamlet lies
    /// at the sea (map-generation.md Appendix D). A variant without a line of its own is drawn as the
    /// most common one of its resource, and a resource without an entry as lumps in the ground.
    /// The order on the surface runs from the forest on the left over the fields to the water.
    /// </summary>
    private static readonly IReadOnlyDictionary<Resource, Func<string, bool, Look>> Looks = new Dictionary<Resource, Func<string, bool, Look>>
    {
        [Resource.Timber] = (v, _) => v == "driftwood" ? On(74, Driftwood, 1.1) : On(1, Forest(TreeOf(v)), 1.35),
        [Resource.Fuel] = (v, _) => v switch
        {
            "charcoal" => On(5, CharcoalMound),
            "dung fuel" => On(41, DungCakes, 0.9),
            "turf and sod" => On(6, Bricks("#7f8550", "#5b4a33"), 0.9),
            "peat" => In(Bog("#3f3027", null)),
            "coal" => In(Seam("#26262a", "#4a4a50", "#3a3a40")),
            "lignite" => In(Seam("#54392a", "#7a5a40", "#66472f")),
            "oil and naphtha seeps" => In(Seep("#1f1c1b", "#4a4440", false)),
            _ => On(5, Firewood),
        },
        [Resource.FursAndIvory] = (v, coastal) => v switch
        {
            "whales" => Sea(Whale),
            "narwhal tusk" => Sea(Narwhal),
            "seals" => On(76, Seals("#8f959a", false)),
            "walrus" => On(76, Seals("#9b735a", true)),
            "ostrich" => On(11, Birds(BirdOf(v))),
            "exotic feathers" => On(11, Birds(BirdOf(v))),
            _ => On(v == "beaver" ? 78 : 11, Herd(BeastOf(v))),
        },
        [Resource.WildFoodAndGame] = (v, coastal) => v switch
        {
            "edible seaweed and kelp" => coastal ? Sea(Kelp) : River(Kelp),
            "seals" => On(76, Seals("#8f959a", false)),
            "lotus" => River(Lotus),
            "waterfowl" => On(79, Birds(BirdOf(v))),
            "upland game birds" => On(14, Birds(BirdOf(v))),
            "forest mushrooms" => On(8, Mushrooms("#a5713f", "#e8d9bb", null), 0.8),
            "cloudberry and crowberry" => On(14, Shrubs("#75814f", "#e2933c", 13), 0.9),
            "bilberry and blueberry" => On(8, Shrubs("#5f7a4b", "#3f4a86", 14), 0.9),
            "raspberry and bramble" => On(8, Shrubs("#5d7c55", "#a5304a", 19), 0.9),
            "acorns" => On(4, Forest(new(Crown.Round, "#6b7f4a", "#b07a3a"))),
            "wild herbs" => On(15, Herbs(Leaf, "#c9b6d8", 17), 0.8),
            _ => On(12, Herd(BeastOf(v))),
        },
        [Resource.Herbs] = (v, _) => HerbLook(v),
        [Resource.Spices] = (v, _) => SpiceLook(v),
        [Resource.StimulantsAndSugar] = (v, _) => v switch
        {
            "sugar cane" => On(26, Canes("#8fa85a", "#6f9148")),
            "palm sugar and toddy" => On(24, Forest(new(Crown.Palm, "#5c8152", "#a5673f"))),
            "betel nut" => On(24, Forest(new(Crown.Palm, "#5c8152", "#dd8a35"))),
            "tea" => On(26, Hedges("#4f7a4d", "#8fb06a")),
            "coffee" => On(26, Shrubs("#3f6b46", "#b8342c", 25)),
            "coca" => On(26, Shrubs("#79a25a", "#c9d98a", 23)),
            "cacao" => On(24, Forest(new(Crown.Round, "#557a48", "#c9762f"))),
            "kola nut" => On(24, Forest(new(Crown.Round, "#4c6b4d", "#d9a0a0"))),
            "tobacco" => On(26, Broadleaves("#7fa04e", "#e3a0b4", 27)),
            _ => On(17, Hives),
        },
        [Resource.Dyes] = (v, coastal) => v switch
        {
            "murex" => coastal ? Sea(Shells("#8a5a86", "#e0c9d2", true)) : In(Shells("#8a5a86", "#e0c9d2", true)),
            "lichen dyes" => On(16, Boulders("#9a9a90", "#d98f3c"), 0.9),
            "cochineal" => On(18, Cacti("#c23a4a")),
            "kermes" => On(18, Shrubs("#5d7046", "#b03530", 21)),
            "red dyewoods" => On(9, Forest(new(Crown.Round, "#5d7c55", "#b5392f"))),
            "lac" => On(9, Forest(new(Crown.Round, "#71875a", "#c2542f"))),
            "henna" => On(28, Shrubs("#8a9a5c", "#f0e2c8", 21)),
            "annatto" => On(28, Shrubs("#5d7c55", "#c8402e", 23)),
            "madder" => On(28, Roots("#7f9a5c", "#b03a2c", RootShape.Long)),
            "indigo" => On(28, Herbs("#547a5e", "#7a5fa8", 22)),
            "safflower" => On(28, Herbs("#7f8f55", "#e8862e", 22)),
            "weld" => On(28, Spires("#8a9a4c", "#e3d25a")),
            _ => On(28, Herbs("#6d9080", "#e8cf3e", 22)),
        },
        [Resource.Orchard] = (v, _) => OrchardLook(v),
        [Resource.Produce] = (v, _) => ProduceLook(v),
        [Resource.Grain] = (v, _) => v switch
        {
            "durum wheat" => On(36, Corn("#c9a24a", "#d9a83c", 29, Ear.Bearded), 1.15),
            "barley" => On(36, Corn("#cdb565", "#e3c870", 24, Ear.Bearded), 1.15),
            "rye" => On(36, Corn("#a9a874", "#c2b682", 33, Ear.Bearded), 1.15),
            "oats" => On(36, Corn("#c3b56c", "#e0cb8a", 27, Ear.Drooping), 1.15),
            "paddy rice" => On(37, Paddy, 1.15),
            "maize" => On(36, Corn("#7f9a4c", "#e8b93a", 42, Ear.Cob), 1.15),
            "sorghum" => On(36, Corn("#8f9a55", "#a8452f", 40, Ear.Round), 1.15),
            "pearl millet" => On(36, Corn("#94a05e", "#9b9484", 38, Ear.Spike), 1.15),
            "finger millet" => On(36, Corn("#8f9a55", "#8f4f35", 24, Ear.Fingers), 1.15),
            "proso millet" => On(36, Corn("#a9a95c", "#dcb23c", 25, Ear.Drooping), 1.15),
            "buckwheat" => On(36, Corn("#b0503f", "#f6efe0", 21, Ear.Round), 1.15),
            "fonio" or "teff" => On(36, Corn("#b5ad63", "#cfa56a", 18, Ear.Drooping), 1.15),
            "quinoa" => On(36, Corn("#9a8f55", "#b5385a", 32, Ear.Spike), 1.15),
            _ => On(36, Corn("#cfa94a", "#e0b548", 28, Ear.Plain), 1.15),
        },
        [Resource.Fibre] = (v, _) => v switch
        {
            "hemp" => On(39, Broadleaves("#5f8450", null, 38)),
            "cotton" => On(39, Shrubs("#76804c", "#fbf8ef", 24)),
            "jute" or "ramie" or "kenaf" => On(39, Canes("#8f9f58", "#76955a")),
            "sisal and agave" or "New Zealand flax" => On(39, Rosettes("#7f9c86", 20)),
            "abaca" => On(39, Bananas("#6f9a55", null)),
            "esparto grass" => On(39, Tussocks("#b9b07a")),
            "silk" => On(22, Forest(new(Crown.Round, "#8fae5e", "#f6efda"))),
            "kapok" => On(22, Forest(new(Crown.Giant, "#6c8f56", "#fbf8ef"))),
            "nettle and lime-bast" => On(39, Broadleaves("#567a4a", null, 24)),
            _ => On(39, Herbs("#7f9a6c", "#6f8fc8", 24)),
        },
        [Resource.HorsesAndPackAnimals] = (v, _) => On(46, Herd(BeastOf(v)), 1.1),
        [Resource.Livestock] = (v, _) => v == "poultry" ? On(43, Birds(BirdOf(v))) : On(43, Herd(BeastOf(v)), 1.1),

        [Resource.Fish] = (v, coastal) => v switch
        {
            "sturgeon" => River(School("#77808a", 34, Swimmer.Sturgeon)),
            "salmon runs" => River(School("#d08a72", 21, Swimmer.Fish)),
            "eels" => River(School("#4f5340", 24, Swimmer.Eel)),
            "river fish" => River(School("#a59a55", 18, Swimmer.Fish)),
            "lake fish" => River(School("#a9b7a8", 19, Swimmer.Fish)),
            "cod banks" => Sea(School("#8f9a78", 24, Swimmer.Fish)),
            "herring" => Sea(School("#cfdde2", 14, Swimmer.Fish)),
            "sardine and anchovy" => Sea(School("#dfe7e4", 11, Swimmer.Fish)),
            "reef fish and shellfish" => Sea(School("#eaa53c", 16, Swimmer.Reef)),
            "tuna and large pelagics" => Sea(School("#4a6a94", 34, Swimmer.Fish)),
            "crabs, lobsters and shrimp" => coastal ? Sea(Crabs) : River(Crabs),
            "oysters and mussels" => Sea(Shells("#5f6a78", "#cfd4d2", false)),
            _ => coastal ? Sea(School("#cfdde2", 16, Swimmer.Fish)) : River(School("#a59a55", 18, Swimmer.Fish)),
        },

        [Resource.Stone] = (v, _) => v switch
        {
            "granite" => In(Quarry("#b9a59d", Face.Speckled)),
            "slate" => In(Slates),
            "marble" => In(Quarry("#f1ede6", Face.Veined)),
            "whetstone" => In(Quarry("#a3a8a2", Face.Lined)),
            "basalt" => In(Prisms),
            "pumice and pozzolana" => In(Rubble("#c9c3b8", "#8f887d", true)),
            "obsidian" => In(Shards),
            "millstone and quern stone" => In(Millstones),
            "soapstone" => In(Quarry("#93aa97", Face.Plain)),
            "chalk" => In(Quarry("#fbf9f1", Face.Plain)),
            "flint and chert" => In(Flints),
            "sandstone" => In(Quarry("#c97f55", Face.Lined)),
            "field stone and boulders" => In(Rubble("#b3aa9a", "#8d8475", false)),
            "gypsum and alabaster" => In(Pocket("#f3ece2", "#e3cfc2", "#8d7f73")),
            _ => In(Quarry("#dccfaf", Face.Plain)),
        },
        [Resource.Clay] = (v, _) => v switch
        {
            "adobe and mud-brick earth" => In(Pit("#d1a56b", "#b98a52")),
            "wattle and daub" => In(Pit("#b99a63", "#97793f")),
            "rammed earth and cob" => In(Pit("#b7774a", "#925a34")),
            "kaolin" => In(Pit("#f7f3ea", "#d6cdbf")),
            _ => In(Pit("#cf7a52", "#a9583a")),
        },
        [Resource.Crystal] = (v, coastal) => v == "glass sand"
            ? On(coastal ? 90 : 72, Sand("#f6ecd2", "#fffaf0", "#d8c79c"))
            : In(Pocket("#e9f3f5", "#c3dbe2", "#5b6670")),
        [Resource.Salt] = (v, _) => v switch
        {
            "solar sea salt" => On(88, SaltPans, 1.2),
            "lake and playa salt" => On(60, Crust("#fbfaf6", "#cfcabd"), 1.1),
            "natron and soda" => On(60, Crust("#e3ded0", "#b5ad9a"), 1.1),
            "brine springs" => In(Seep("#7fb0b8", "#cfe4e4", true)),
            _ => In(Seam("#f3dcd4", "#fbf6f0", "#dba9a0")),
        },
        [Resource.IronOre] = (v, _) => v switch
        {
            "bog iron" => In(Lumps("#a5552c", "#6b3a22")),
            "lateritic iron and ironstone" => In(Lumps("#8f3a26", "#c56a3f")),
            "banded iron formation" => In(Seam("#8f3027", "#2f2c30", "#8f979c")),
            "black sands" => On(91, Sand("#4a4746", "#8f8d8c", "#2f2c2b")),
            _ => In(Lode("#2f2d30", "#77787c", false)),
        },
        [Resource.CopperOre] = (v, _) => v switch
        {
            "malachite and azurite" => In(Lode("#2f8f6a", "#3558a5", false)),
            "red-bed copper" => In(Lumps("#3f9a80", "#a5482f")),
            "massive-sulfide copper" => In(Mass("#c9a23a", "#f0d87a", "#8f4a2c")),
            "native copper" => In(Lode("#c96a3c", "#4f9a80", false)),
            _ => In(Lode("#b98a35", "#3f9a80", false)),
        },
        [Resource.Tin] = (v, _) => v == "stream tin" ? River(Gravel("#2c292a", "#6a666a")) : In(Lode("#46352b", "#8a6a52", true)),
        [Resource.SilverAndLead] = (v, _) => v switch
        {
            "lead-zinc in carbonates" => In(Cubes("#7d848c", "#b9c0c6")),
            "calamine" => In(Lumps("#d3b276", "#8f7444")),
            "lead-zinc skarns and veins" => In(Lode("#6b727a", "#4a3a33", true)),
            _ => In(Lode("#a9b1b8", "#f3f6f8", true)),
        },
        [Resource.Gold] = (v, coastal) => v switch
        {
            "placer gold" => River(Gravel("#f0c23a", "#c9922a")),
            "beach gold" => On(92, Sand("#a5937a", "#f2c53c", "#8d7b63")),
            _ => In(Lode("#eab72f", "#fbe08a", true)),
        },
        [Resource.GemsAndPearls] = (v, coastal) => v switch
        {
            "pearl oyster" => Sea(Shells("#8d8478", "#fbf6f0", false)),
            "precious red coral" => Sea(Coral),
            "freshwater pearl mussel" => River(Shells("#4a4a48", "#fbf6f0", false)),
            "diamond" => In(Gems("#eef6fa", "#b9d3e0")),
            "garnet" => In(Gems("#8f2436", "#c9526a")),
            "emerald" => In(Pocket("#2f9a62", "#8fd6a8", "#4a4d50")),
            "amethyst and agate" => In(Pocket("#8a62b5", "#c3a3de", "#5b4a5e")),
            "ruby and sapphire" => In(Gems("#c22a45", "#3659b0")),
            "jade" => In(Rubble("#6fae86", "#3f7a5a", false)),
            "lapis lazuli" => In(Lode("#2f4fa5", "#e3c25a", false)),
            "turquoise" => In(Lode("#4fb3ad", "#8a6a45", false)),
            "opal" => In(Seam("#e6e3ea", "#e9a6b4", "#8fcfc6")),
            "amber" => On(93, Sand("#d9c79c", "#e59a28", "#b9a274")),
            "jet" => On(93, Sand("#cdbf9f", "#1f1d1f", "#a99a78")),
            _ => In(Pocket("#e8b548", "#8fc9b4", "#5b5350")),
        },
        [Resource.Reagents] = (v, _) => v switch
        {
            "sulphur" => In(Pocket("#efd33a", "#faec8a", "#6b5b3a")),
            "quicksilver" => In(Lode("#b5302a", "#dfe6ea", false)),
            "alum shale and vitriol" => In(Seam("#3a3d42", "#6fae9a", "#575b60")),
            "saltpetre" or "borax" => On(61, Crust("#f3f0e6", "#c3bba6")),
            "cave saltpetre" => In(Hollow("#f6f2e6", false)),
            _ => In(Lode("#f3efe6", "#d6cbb8", false)),
        },
        [Resource.ArcaneMaterials] = (v, coastal) => v switch
        {
            "star metal" => On(62, FallenStar),
            "truesilver" => In(Lode("#dff1fb", "#8fd0f0", true)),
            "dragonbone" => In(Bones),
            "glowcap fungi" => In(Hollow("#8fe6c9", true)),
            "moonpearls" => coastal ? Sea(Shells("#7f8f9c", "#d6f0ff", true)) : In(Gems("#d6f0ff", "#9fc8e6")),
            "frost-lotus" => River(Lotus),
            "windcrystal" => In(Pocket("#d9f1fb", "#9fd3ea", "#4f6470")),
            "sunstone" => In(Gems("#f3a52c", "#fbd56a")),
            "elderwood" => On(3, Forest(new(Crown.Giant, "#5f8f86", "#d6efc9")), 1.2),
            "sap of Elanor" => On(16, Herbs("#6f9a5c", "#f6df6a", 26)),
            "dreamleaf" => On(16, Shrubs("#6f8fa0", "#b9a5e0", 24)),
            "ghostlight peat" => In(Bog("#2f2b2c", "#9fdcf0")),
            "stormglass" => On(63, Stormglass),
            _ => In(Pocket("#8a7be0", "#cfc6fb", "#3f3b55")),
        },
    };

    private static Look HerbLook(string variant) => variant switch
    {
        "gentian" => On(16, Herbs(Leaf, "#3f55b0", 17), 0.8),
        "arnica" or "St John's wort" => On(16, Herbs(Leaf, "#eec22f", 21), 0.8),
        "roseroot" => On(16, Herbs("#8fa58f", "#e6cf5a", 13), 0.8),
        "Iceland moss" => On(16, Boulders("#a09d92", "#8a6a48"), 0.8),
        "bog myrtle" or "Labrador tea" => On(16, Shrubs("#7f8f6c", "#f3efe0", 17), 0.8),
        "wormwood" or "sage" => On(16, Shrubs("#9fae9f", "#b0a0cc", 18), 0.8),
        "ephedra" => On(16, Shrubs("#93a35c", "#c0392f", 17), 0.8),
        "thyme and rosemary" => On(16, Shrubs("#6b8468", "#a99ad0", 16), 0.8),
        "liquorice" => On(16, Roots("#7f9a5c", "#8d6237", RootShape.Long), 0.8),
        "poppy" => On(16, Herbs("#8fa58a", "#c98fc0", 25), 0.8),
        "hops" => On(16, Climbers("#7f9f4f", "#c9d47a"), 0.8),
        "valerian" or "angelica" => On(16, Herbs(Leaf, "#ecc9cf", 28), 0.8),
        "foxglove" or "comfrey" => On(16, Spires("#5d7c55", "#a5558f"), 0.8),
        "aloe" => On(16, Rosettes("#7fa58a", 15), 0.8),
        "senna" or "devil's claw" => On(16, Shrubs("#8a9a5c", "#eec93c", 17), 0.8),
        "neem" => On(9, Forest(new(Crown.Round, "#6b8f52", null)), 0.9),
        "fever bark" => On(9, Forest(new(Crown.Round, "#5d7c55", "#d9a0a0")), 0.9),
        "arrow-poison vine" => On(16, Climbers("#4c6b4d", "#8f4a55"), 0.8),
        "holy basil" => On(16, Shrubs("#6d7a58", "#9a6aa5", 19), 0.8),
        "ipecac" or "water hyssop" => On(16, Shrubs("#5f8450", "#f3efe0", 11), 0.8),
        "chamomile" => On(16, Herbs(PaleLeaf, "#fbf8ef", 16), 0.8),
        _ => On(16, Herbs(PaleLeaf, "#f6f1e3", 20), 0.8),
    };

    private static Look SpiceLook(string variant) => variant switch
    {
        "black pepper" or "vanilla" => On(20, Climbers("#4f7a4d", variant == "vanilla" ? "#7a5a3a" : "#a5342c")),
        "clove" => On(20, Forest(new(Crown.Round, "#4f7a55", "#d9707c"))),
        "nutmeg and mace" => On(20, Forest(new(Crown.Round, "#557a48", "#ecc05a"))),
        "cinnamon" => On(20, Forest(new(Crown.Round, "#5d8250", "#c98a4f"))),
        "cardamom" => On(27, Broadleaves("#5f8f55", "#cfe0a0", 32)),
        "ginger" => On(27, Roots("#7fa055", "#e0c48f", RootShape.Knobs)),
        "turmeric" => On(27, Roots("#6f9a50", "#e88a24", RootShape.Knobs)),
        "myrrh" or "frankincense" => On(20, Forest(new(Crown.Gnarled, "#94a378", variant == "myrrh" ? "#a5502c" : "#f3e6bd"))),
        "gum arabic" => On(20, Forest(new(Crown.Flat, "#7f8f52", "#e5a13a"))),
        "sandalwood" or "rubber latex" => On(20, Forest(new(Crown.Round, "#6b8a58", variant == "sandalwood" ? "#d9b46a" : "#fbf8ef"))),
        _ => On(27, Shrubs("#5f8450", "#cf3a28", 21)),
    };

    private static Look OrchardLook(string variant) => variant switch
    {
        "olive" => On(30, Forest(new(Crown.Gnarled, "#8f9f80", "#4a4a3a")), 1.1),
        "grape" => On(30, Vines, 1.1),
        "date palm" => On(30, Forest(new(Crown.Palm, "#6b8a5c", "#9a5a2f")), 1.1),
        "coconut" => On(30, Forest(new(Crown.Palm, "#5c8a55", "#7a5a3a")), 1.1),
        "oil palm" => On(30, Forest(new(Crown.Palm, "#527a4c", "#d9582c")), 1.1),
        "fig" => On(30, Forest(new(Crown.Round, "#6f8f58", "#6f4a78")), 1.1),
        "pomegranate" => On(30, Forest(new(Crown.Round, "#6b8a55", "#c2352f")), 1.1),
        "almond" => On(30, Forest(new(Crown.Round, "#b9b58a", "#f3c9d0")), 1.1),
        "pistachio" => On(30, Forest(new(Crown.Round, "#8a9a62", "#c98a78")), 1.1),
        "pear" => On(30, Forest(new(Crown.Round, "#6b8a50", "#c9c25a")), 1.1),
        "peach and stone fruit" => On(30, Forest(new(Crown.Round, "#6f9055", "#ee9a68")), 1.1),
        "citrus" => On(30, Forest(new(Crown.Round, "#3f6b46", "#f0a02c")), 1.1),
        "walnut" or "hazel" or "sweet chestnut" => On(30, Forest(new(Crown.Round, "#71875a", "#a5733f")), 1.1),
        "mango" or "avocado" or "breadfruit" => On(30, Forest(new(Crown.Round, "#476b42", "#a9c04f")), 1.1),
        "cashew" or "shea" or "tamarind" => On(30, Forest(new(Crown.Flat, "#7a8f52", variant == "cashew" ? "#e06a35" : "#a57a45")), 1.1),
        "baobab" => On(30, Forest(new(Crown.Baobab, "#7f9258", "#d9cfae")), 1.1),
        "Brazil nut" => On(30, Forest(new(Crown.Giant, "#5b7f4c", "#8a5f38")), 1.1),
        "sunflower" => On(34, Sunflowers, 1.1),
        "rapeseed" => On(34, Herbs("#7fa04e", "#f0d02c", 24), 1.1),
        "sesame" => On(34, Spires("#7f9a55", "#f3e6dc"), 1.1),
        "groundnut" => On(34, Roots("#76964f", "#d6ad72", RootShape.Knobs), 1.1),
        "soybean" => On(34, Shrubs("#7f9a50", "#c9c27a", 20), 1.1),
        _ => On(30, Forest(new(Crown.Round, "#5d7c55", "#c2392f")), 1.1),
    };

    private static Look ProduceLook(string variant) => variant switch
    {
        "potato" => On(33, Roots("#5f8450", "#c99a62", RootShape.Knobs), 1.1),
        "sweet potato" => On(33, Roots("#5f8450", "#b5553f", RootShape.Knobs), 1.1),
        "cassava" or "greater yam" => On(33, Roots("#6b8f4c", "#8d6237", RootShape.Long), 1.1),
        "taro" => On(33, Roots("#4f8055", "#a59a92", RootShape.Bulb), 1.1),
        "banana and plantain" => On(33, Bananas("#79a554", "#eccb45"), 1.1),
        "enset" => On(33, Bananas("#6f9f5c", null), 1.1),
        "sago palm" => On(33, Forest(new(Crown.Palm, "#5c8a55", null)), 1.1),
        "faba bean" or "lentil" or "chickpea" or "cowpea" => On(33, Shrubs("#7a955c", "#d8dfa8", 19), 1.1),
        "pea" or "common bean" => On(33, Climbers("#6f9a50", "#cfe08a"), 1.1),
        "cabbage and kale" => On(33, Cabbages, 1.1),
        "onion and alliums" => On(33, Roots("#7fa568", "#e6cfa5", RootShape.Bulb), 1.1),
        "melons" => On(33, Melons, 1.1),
        _ => On(33, Roots("#6b9048", "#e07f2c", RootShape.Long), 1.1),
    };

    // ───────────────────────── What grows ─────────────────────────

    /// <summary>The places of the plants or animals of a kind along the ground: as many as its amount fills, at least one.</summary>
    private static List<(double X, double G)> Along(Spot s, double gap, Vary vary, double margin = 4)
    {
        var count = Math.Max(1, (int)((s.W - margin) * s.Fill / gap));
        var left = s.M - (count - 1) * gap / 2;
        return Enumerable.Range(0, count).Select(i => left + i * gap + (vary.Next() - 0.5) * gap * 0.25).Select(x => (x, s.G(x))).ToList();
    }

    private enum Crown { Round, Conifer, Cypress, Palm, Flat, Giant, Gnarled, Baobab, Stilted }

    /// <summary>A kind of tree: the shape of its crown, its color, and that of its fruit where it bears any worth the drawing.</summary>
    private sealed record TreeKind(Crown Crown, string Color, string? Fruit);

    private static TreeKind TreeOf(string variant) => variant switch
    {
        "larch" => new(Crown.Conifer, "#93995a", null),
        "spruce" or "fir" => new(Crown.Conifer, "#3f5d49", null),
        "Scots pine" => new(Crown.Conifer, "#54775f", null),
        "cedar" => new(Crown.Conifer, "#466a58", null),
        "giant conifers" => new(Crown.Conifer, "#3d6650", null),
        "cypress" or "poplar" => new(Crown.Cypress, variant == "poplar" ? "#8aa05c" : "#3f5d49", null),
        "juniper" => new(Crown.Cypress, "#5f7a66", null),
        "Mediterranean pines" => new(Crown.Flat, "#4f7352", null),
        "cork oak" => new(Crown.Gnarled, "#6b8058", null),
        "thorn-scrub wood" => new(Crown.Flat, "#8a9258", null),
        "African mahogany" or "mahogany" or "iroko" or "teak" or "sal" => new(Crown.Giant, "#567c4b", null),
        "mangrove timber" => new(Crown.Stilted, "#5b8056", null),
        "willow and poplar" => new(Crown.Round, "#93a868", null),
        "beech" or "lime" => new(Crown.Round, "#7a9a58", null),
        _ => new(Crown.Round, Leaf, null),
    };

    private static Draw Forest(TreeKind kind) => (pen, s, vary) =>
    {
        var gap = kind.Crown is Crown.Cypress ? 15 : kind.Crown is Crown.Conifer ? 20 : kind.Crown is Crown.Baobab or Crown.Flat ? 34 : 27;
        var size = kind.Crown is Crown.Giant ? 58 : kind.Fruit is null ? 53 : 45;
        var top = double.MaxValue;
        // Every second tree stands behind the others.
        foreach (var (i, tree) in Along(s, Math.Min(gap, Math.Max(12, s.W - 6)), vary).Index().OrderBy(t => t.Index % 2 == 0))
        {
            var high = (size - (i % 2 == 0 ? 0 : 5)) * (0.86 + vary.Next() * 0.14) * Math.Min(1, 0.6 + s.W / 130);
            DrawTree(pen, i % 2 == 0 ? kind : kind with { Color = Mix(kind.Color, "#2f4236", 0.22) }, tree.X, tree.G, high, vary);
            if (Math.Abs(tree.X - s.M) < gap) top = Math.Min(top, tree.G - high);
        }
        return (s.M, Math.Min(top, s.G(s.M) - 20) + 3);
    };

    private static void DrawTree(Pen pen, TreeKind kind, double x, double g, double s, Vary vary)
    {
        var c = kind.Color;
        (double X, double Y, double Rx, double Ry) crown = (x, g - s * 0.68, s * 0.28, s * 0.3);
        switch (kind.Crown)
        {
            case Crown.Conifer:
                pen.Line($"M{N(x)} {N(g)}v{N(-s * 0.2)}", Wood, 3);
                pen.Path($"M{N(x - s * 0.21)} {N(g - s * 0.13)}L{N(x - s * 0.08)} {N(g - s * 0.42)}h{N(-s * 0.07)}L{N(x - s * 0.04)} {N(g - s * 0.7)}h{N(-s * 0.05)}L{N(x)} {N(g - s)}L{N(x + s * 0.09)} {N(g - s * 0.7)}h{N(-s * 0.05)}L{N(x + s * 0.15)} {N(g - s * 0.42)}h{N(-s * 0.07)}L{N(x + s * 0.21)} {N(g - s * 0.13)}z", c, Ink, 1);
                return;
            case Crown.Cypress:
                pen.Line($"M{N(x)} {N(g)}v{N(-s * 0.2)}", Wood, 2.4);
                pen.Path($"M{N(x)} {N(g - s)}Q{N(x + s * 0.2)} {N(g - s * 0.4)} {N(x + s * 0.07)} {N(g - s * 0.1)}h{N(-s * 0.14)}Q{N(x - s * 0.2)} {N(g - s * 0.4)} {N(x)} {N(g - s)}z", c, Ink, 1);
                return;
            case Crown.Palm:
                pen.Line($"M{N(x)} {N(g)}q{N(s * 0.1)} {N(-s * 0.45)} 0 {N(-s * 0.8)}", Ink, 4.6);
                pen.Line($"M{N(x)} {N(g)}q{N(s * 0.1)} {N(-s * 0.45)} 0 {N(-s * 0.8)}", "#8a6d48", 2.8);
                var fronds = $"M{N(x)} {N(g - s * 0.8)}q{N(-s * 0.16)} {N(-s * 0.18)} {N(-s * 0.32)} {N(s * 0.1)}m{N(s * 0.32)} {N(-s * 0.1)}q{N(s * 0.16)} {N(-s * 0.18)} {N(s * 0.32)} {N(s * 0.1)}m{N(-s * 0.32)} {N(-s * 0.1)}q{N(-s * 0.08)} {N(-s * 0.2)} {N(-s * 0.26)} {N(-s * 0.13)}m{N(s * 0.26)} {N(s * 0.13)}q{N(s * 0.08)} {N(-s * 0.2)} {N(s * 0.26)} {N(-s * 0.13)}";
                pen.Line(fronds, Ink, 5.4);
                pen.Line(fronds, c, 3.6);
                if (kind.Fruit is { } nuts) pen.Line(Dot(x - 3.5, g - s * 0.74) + Dot(x + 3.5, g - s * 0.73) + Dot(x, g - s * 0.7), nuts, 5);
                return;
            case Crown.Flat:
                pen.Line($"M{N(x)} {N(g)}v{N(-s * 0.4)}l{N(-s * 0.16)} {N(-s * 0.2)}m{N(s * 0.16)} {N(s * 0.2)}l{N(s * 0.16)} {N(-s * 0.2)}", Wood, 2.6);
                pen.Path($"M{N(x - s * 0.4)} {N(g - s * 0.55)}Q{N(x - s * 0.3)} {N(g - s * 0.84)} {N(x)} {N(g - s * 0.86)}T{N(x + s * 0.4)} {N(g - s * 0.55)}z", c, Ink, 1);
                crown = (x, g - s * 0.67, s * 0.24, s * 0.09);
                break;
            case Crown.Giant:
                pen.Path($"M{N(x - 6)} {N(g)}Q{N(x - 2)} {N(g - 7)} {N(x - 2)} {N(g - s * 0.6)}h4Q{N(x + 2)} {N(g - 7)} {N(x + 6)} {N(g)}z", "#84694a", Ink, 1);
                pen.Path(Cloud(x, g - s * 0.76, s * 0.33, s * 0.23), c, Ink, 1);
                crown = (x, g - s * 0.76, s * 0.24, s * 0.14);
                break;
            case Crown.Gnarled:
                pen.Line($"M{N(x - 2)} {N(g)}q6 {N(-s * 0.2)} 0 {N(-s * 0.34)}l{N(-s * 0.13)} {N(-s * 0.14)}M{N(x)} {N(g - s * 0.3)}l{N(s * 0.14)} {N(-s * 0.16)}", Wood, 4);
                pen.Path(Cloud(x, g - s * 0.62, s * 0.31, s * 0.2), c, Ink, 1);
                crown = (x, g - s * 0.62, s * 0.23, s * 0.12);
                break;
            case Crown.Baobab:
                pen.Line($"M{N(x - 4)} {N(g - s * 0.55)}l{N(-s * 0.2)} {N(-s * 0.2)}M{N(x)} {N(g - s * 0.55)}v{N(-s * 0.3)}M{N(x + 4)} {N(g - s * 0.55)}l{N(s * 0.2)} {N(-s * 0.2)}", "#8f7c68", 3.4);
                pen.Path($"M{N(x - 9)} {N(g)}Q{N(x - 13)} {N(g - s * 0.4)} {N(x - 6)} {N(g - s * 0.6)}h12Q{N(x + 13)} {N(g - s * 0.4)} {N(x + 9)} {N(g)}z", "#a3907b", Ink, 1);
                foreach (var (u, v) in ((double, double)[])[(-0.27, 0.78), (0, 0.9), (0.27, 0.78)]) pen.Path(Cloud(x + s * u, g - s * v, s * 0.15, s * 0.08), c, Ink, 0.9);
                return;
            case Crown.Stilted:
                pen.Line($"M{N(x)} {N(g - s * 0.5)}V{N(g - s * 0.2)}M{N(x)} {N(g - s * 0.26)}q-7 3 -9 {N(s * 0.26)}M{N(x)} {N(g - s * 0.26)}q7 3 9 {N(s * 0.26)}M{N(x)} {N(g - s * 0.2)}l-3 {N(s * 0.2)}M{N(x)} {N(g - s * 0.2)}l3 {N(s * 0.2)}", "#7a5140", 2);
                pen.Path(Cloud(x, g - s * 0.68, s * 0.28, s * 0.22), c, Ink, 1);
                return;
            default:
                pen.Line($"M{N(x)} {N(g)}v{N(-s * 0.45)}", Wood, 3.2);
                pen.Path(Cloud(x, g - s * 0.66, s * 0.28, s * 0.31), c, Ink, 1);
                break;
        }
        if (kind.Fruit is not { } fruit) return;
        var dots = new StringBuilder();
        foreach (var (u, v) in ((double, double)[])[(-0.6, 0.1), (0.1, -0.55), (0.65, 0.05), (-0.05, 0.25), (0.35, 0.7), (-0.45, -0.5), (-0.4, 0.75)])
            dots.Append(Dot(crown.X + u * crown.Rx, crown.Y + v * crown.Ry));
        pen.Line(dots.ToString(), fruit, 3.8);
    }

    /// <summary>A round crown with a lobed edge.</summary>
    private static string Cloud(double x, double y, double rx, double ry)
    {
        var d = new StringBuilder();
        const int lobes = 7;
        for (var i = 0; i <= lobes; i++)
        {
            var (sin, cos) = Math.SinCos(2 * Math.PI * i / lobes - Math.PI / 2);
            var (px, py) = (x + rx * 0.92 * cos, y + ry * 0.92 * sin);
            d.Append(i == 0 ? $"M{N(px)} {N(py)}" : $"A{N(rx * 0.46)} {N(ry * 0.46)} 0 0 1 {N(px)} {N(py)}");
        }
        return d.Append('z').ToString();
    }

    private enum Ear { Plain, Bearded, Drooping, Cob, Round, Spike, Fingers }

    /// <summary>A field of standing corn: a back row in shade and a front row.</summary>
    private static Draw Corn(string stem, string head, double high, Ear ear) => (pen, s, vary) =>
    {
        var gap = ear is Ear.Cob ? 9.5 : ear is Ear.Round or Ear.Spike ? 7.5 : 5.6;
        foreach (var back in (bool[])[true, false])
        {
            var (stems, heads, beards) = (new StringBuilder(), new StringBuilder(), new StringBuilder());
            foreach (var (at, ground) in Along(s, gap, vary))
            {
                var (x, g) = (at + (back ? gap / 2 : 0), ground - (back ? 3 : 0));
                var h = high * (0.9 + vary.Next() * 0.16);
                stems.Append($"M{N(x)} {N(g)}v{N(-h)}");
                var t = g - h;
                switch (ear)
                {
                    case Ear.Plain: heads.Append($"M{N(x)} {N(t)}v7"); break;
                    case Ear.Bearded: heads.Append($"M{N(x)} {N(t)}v7"); beards.Append($"M{N(x)} {N(t + 3)}l-2.5 -8m2.5 8v-9m0 9l2.5 -8"); break;
                    case Ear.Drooping: heads.Append($"M{N(x)} {N(t)}q3 -2.5 4.5 5"); break;
                    case Ear.Cob:
                        stems.Append($"M{N(x)} {N(g - h * 0.3)}q-5 -8 -7 -2M{N(x)} {N(g - h * 0.45)}q5 -9 7 -2M{N(x)} {N(g - h * 0.72)}q-5 -7 -6 -1M{N(x)} {N(t)}l-3 -4m3 4l3 -4");
                        heads.Append($"M{N(x + 2)} {N(g - h * 0.44)}l1.5 -6");
                        break;
                    case Ear.Round: heads.Append(Dot(x, t)); stems.Append($"M{N(x)} {N(g - h * 0.4)}q4 -5 5 -1"); break;
                    case Ear.Spike: heads.Append($"M{N(x)} {N(t - 1)}v10"); stems.Append($"M{N(x)} {N(g - h * 0.4)}q-4 -6 -5 -1"); break;
                    default: heads.Append($"M{N(x)} {N(t + 3)}l-3 -4m3 4v-5m0 5l3 -4"); break;
                }
            }
            string Tone(string color) => back ? Mix(color, "#5d4a33", 0.3) : color;
            pen.Line(stems.ToString(), Tone(stem), 1.5);
            if (beards.Length > 0) pen.Line(beards.ToString(), Tone(head), 0.8);
            pen.Line(heads.ToString(), Tone(head), ear is Ear.Round ? 6 : ear is Ear.Spike or Ear.Cob ? 4.4 : ear is Ear.Fingers ? 2 : 3.2);
        }
        return (s.M, s.G(s.M) - high - 1);
    };

    /// <summary>A flooded field between two banks, with rice in it.</summary>
    private static (double X, double Y) Paddy(Pen pen, Spot s, Vary vary)
    {
        var (l, r) = (s.X + 3, s.X + s.W - 3);
        var g = Math.Min(s.G(l), Math.Min(s.G(r), s.G(s.M)));
        pen.Path($"M{N(l)} {N(s.G(l) + 1)}l4 {N(g - 7 - s.G(l))}H{N(r - 4)}L{N(r)} {N(s.G(r) + 1)}z", "#8fb3b5", Ink, 1);
        var (stems, heads) = (new StringBuilder(), new StringBuilder());
        foreach (var (x, _) in Along(s with { X = s.X + 5, W = s.W - 10 }, 7, vary, 0))
        {
            stems.Append($"M{N(x)} {N(g - 4)}q-1 -10 -4 -14M{N(x)} {N(g - 4)}q0 -10 1 -18M{N(x)} {N(g - 4)}q1 -9 4 -13");
            heads.Append($"M{N(x + 1)} {N(g - 22)}q4 0 4 6");
        }
        pen.Line(stems.ToString(), "#6f9a4c", 1.4);
        pen.Line(heads.ToString(), "#dcbf5a", 2);
        return (s.M, g - 23);
    }

    private static Draw Herbs(string leaf, string flower, double high) => (pen, s, vary) =>
    {
        var (stems, heads, hearts) = (new StringBuilder(), new StringBuilder(), new StringBuilder());
        foreach (var (x, g) in Along(s, 7.5, vary))
        {
            var (h, lean) = (high * (0.72 + vary.Next() * 0.32), vary.Next() * 5 - 2.5);
            stems.Append($"M{N(x)} {N(g)}q{N(lean * 0.2)} {N(-h * 0.6)} {N(lean)} {N(-h)}M{N(x)} {N(g - h * 0.24)}q-4 -5 -5 -1M{N(x)} {N(g - h * 0.38)}q4 -5 5 -1");
            heads.Append(Dot(x + lean, g - h));
            hearts.Append(Dot(x + lean, g - h));
        }
        pen.Line(stems.ToString(), leaf, 1.7);
        pen.Line(heads.ToString(), Ink, 6.8);
        pen.Line(heads.ToString(), flower, 5.2);
        pen.Line(hearts.ToString(), Mix(flower, "#8a5a10", 0.45), 1.8);
        return (s.M, s.G(s.M) - high);
    };

    /// <summary>Tall flowers in a spike, with bells down the stalk.</summary>
    private static Draw Spires(string leaf, string flower) => (pen, s, vary) =>
    {
        var (stems, bells) = (new StringBuilder(), new StringBuilder());
        foreach (var (x, g) in Along(s, 10, vary))
        {
            var h = 27 + vary.Next() * 7;
            stems.Append($"M{N(x)} {N(g)}v{N(-h)}M{N(x)} {N(g - 3)}q-5 -5 -6 0M{N(x)} {N(g - 4)}q5 -5 6 0");
            for (var i = 0; i < 4; i++) bells.Append(Dot(x + (i % 2 == 0 ? -2 : 2), g - h + 2 + i * 4.5));
        }
        pen.Line(stems.ToString(), leaf, 1.8);
        pen.Line(bells.ToString(), flower, 4);
        return (s.M, s.G(s.M) - 32);
    };

    /// <summary>Low bushes with berries, bolls or flowers.</summary>
    private static Draw Shrubs(string leaf, string fruit, double high) => (pen, s, vary) =>
    {
        var dots = new StringBuilder();
        foreach (var (x, g) in Along(s, high * 1.02, vary))
        {
            var h = high * (0.84 + vary.Next() * 0.2);
            pen.Path($"M{N(x - h * 0.44)} {N(g + 1)}q{N(-h * 0.16)} {N(-h * 0.42)} {N(h * 0.1)} {N(-h * 0.56)}q{N(h * 0.02)} {N(-h * 0.4)} {N(h * 0.34)} {N(-h * 0.42)}q{N(h * 0.34)} 0 {N(h * 0.36)} {N(h * 0.4)}q{N(h * 0.26)} {N(h * 0.16)} {N(h * 0.08)} {N(h * 0.58)}z", leaf, Ink, 1);
            foreach (var (u, v) in ((double, double)[])[(-0.26, 0.3), (0.02, 0.76), (0.28, 0.4), (-0.02, 0.44), (-0.2, 0.62), (0.24, 0.68), (0.1, 0.18)])
                dots.Append(Dot(x + h * u, g - h * v));
        }
        pen.Line(dots.ToString(), fruit, Math.Clamp(high * 0.17, 2.4, 4));
        return (s.M, s.G(s.M) - high * 0.9);
    };

    /// <summary>Clipped hedges in rows, as tea is kept.</summary>
    private static Draw Hedges(string leaf, string tips) => (pen, s, vary) =>
    {
        var sprigs = new StringBuilder();
        foreach (var (x, g) in Along(s, 25, vary))
        {
            pen.Path($"M{N(x - 11)} {N(g + 1)}q-2 -16 5 -17h12q7 1 5 17z", leaf, Ink, 1);
            for (var i = -2; i <= 2; i++) sprigs.Append($"M{N(x + i * 4)} {N(g - 15)}l-1.5 -4m1.5 4l1.5 -4");
        }
        pen.Line(sprigs.ToString(), tips, 1.5);
        return (s.M, s.G(s.M) - 19);
    };

    /// <summary>Canes taller than a person, close together.</summary>
    private static Draw Canes(string stem, string leaf) => (pen, s, vary) =>
    {
        var (stems, joints, leaves) = (new StringBuilder(), new StringBuilder(), new StringBuilder());
        foreach (var (x, g) in Along(s, 6.5, vary))
        {
            var h = 30 + vary.Next() * 9;
            stems.Append($"M{N(x)} {N(g)}v{N(-h)}");
            joints.Append($"M{N(x - 1)} {N(g - h * 0.25)}h2m-2 {N(-h * 0.25)}h2m-2 {N(-h * 0.25)}h2");
            leaves.Append($"M{N(x)} {N(g - h)}q-5 -9 -8 -1M{N(x)} {N(g - h)}q5 -10 8 -2M{N(x)} {N(g - h * 0.7)}q5 -8 7 -1");
        }
        pen.Line(stems.ToString(), Mix(stem, Ink, 0.35), 3.4);
        pen.Line(stems.ToString(), stem, 2.2);
        pen.Line(joints.ToString(), Mix(stem, Ink, 0.5), 0.9);
        pen.Line(leaves.ToString(), leaf, 1.8);
        return (s.M, s.G(s.M) - 42);
    };

    /// <summary>Upright plants with large leaves on both sides, with or without a flower on top.</summary>
    private static Draw Broadleaves(string leaf, string? flower, double high) => (pen, s, vary) =>
    {
        var (stems, leaves, heads) = (new StringBuilder(), new StringBuilder(), new StringBuilder());
        foreach (var (x, g) in Along(s, 17, vary))
        {
            var h = high * (0.88 + vary.Next() * 0.16);
            stems.Append($"M{N(x)} {N(g)}v{N(-h)}");
            for (var i = 0; i < 4; i++)
            {
                var (y, l) = (g - h * (0.2 + i * 0.22), 11 - i * 1.8);
                leaves.Append(Blade(x, y, -l, -4)).Append(Blade(x, y - 2, l, -4));
            }
            heads.Append(Dot(x - 2, g - h)).Append(Dot(x + 2, g - h - 1));
        }
        pen.Line(stems.ToString(), Mix(leaf, Ink, 0.3), 1.8);
        pen.Path(leaves.ToString(), leaf, Ink, 0.8);
        if (flower is not null) pen.Line(heads.ToString(), flower, 4.6);
        return (s.M, s.G(s.M) - high);
    };

    /// <summary>A leaf from its foot to its tip.</summary>
    private static string Blade(double x, double y, double dx, double dy, double width = 0.3) =>
        $"M{N(x)} {N(y)}q{N(dx / 2 - dy * width)} {N(dy / 2 + dx * width)} {N(dx)} {N(dy)}q{N(-dx / 2 - (-dy * width))} {N(-dy / 2 - dx * width)} {N(-dx)} {N(-dy)}z";

    private static Draw Rosettes(string leaf, double high) => (pen, s, vary) =>
    {
        foreach (var (x, g) in Along(s, high * 1.5, vary))
        {
            var d = new StringBuilder();
            foreach (var degrees in (double[])[8, 172, 32, 148, 58, 122, 90])
            {
                var (sin, cos) = Math.SinCos(degrees * Math.PI / 180);
                var l = high * (0.7 + 0.3 * sin);
                d.Append($"M{N(x + 2 * sin)} {N(g + 1)}L{N(x + l * cos)} {N(g - l * sin)}L{N(x - 2 * sin)} {N(g - 1)}z");
            }
            pen.Path(d.ToString(), leaf, Ink, 0.9);
        }
        return (s.M, s.G(s.M) - high);
    };

    private static Draw Tussocks(string leaf) => (pen, s, vary) =>
    {
        var d = new StringBuilder();
        foreach (var (x, g) in Along(s, 15, vary))
            foreach (var (u, h) in ((double, double)[])[(-9, 10), (-5, 17), (-2, 20), (2, 21), (5, 17), (9, 9)]) d.Append($"M{N(x)} {N(g)}q{N(u * 0.2)} {N(-h * 0.8)} {N(u)} {N(-h)}");
        pen.Line(d.ToString(), Mix(leaf, Ink, 0.4), 2.6);
        pen.Line(d.ToString(), leaf, 1.5);
        return (s.M, s.G(s.M) - 20);
    };

    /// <summary>Plants grown up poles.</summary>
    private static Draw Climbers(string leaf, string fruit) => (pen, s, vary) =>
    {
        var (poles, leaves, pods) = (new StringBuilder(), new StringBuilder(), new StringBuilder());
        foreach (var (x, g) in Along(s, 15, vary))
        {
            var h = 36 + vary.Next() * 7;
            poles.Append($"M{N(x)} {N(g)}v{N(-h)}");
            for (var y = 5.0; y < h - 3; y += 6.5)
            {
                var side = (int)(y / 6.5) % 2 == 0 ? 1 : -1;
                leaves.Append(Dot(x + side * 2.8, g - y));
                if (side > 0) pods.Append($"M{N(x - 2.6)} {N(g - y - 2)}v3.4");
            }
        }
        pen.Line(poles.ToString(), Wood, 1.8);
        pen.Line(leaves.ToString(), Mix(leaf, Ink, 0.4), 8);
        pen.Line(leaves.ToString(), leaf, 6.6);
        pen.Line(pods.ToString(), fruit, 2.8);
        return (s.M, s.G(s.M) - 40);
    };

    private enum RootShape { Long, Knobs, Bulb }

    /// <summary>A crop whose worth is under the ground: leaves over the turf, and the roots in the soil that the cut lays open.</summary>
    private static Draw Roots(string leaf, string root, RootShape shape) => (pen, s, vary) =>
    {
        var (leaves, roots) = (new StringBuilder(), new StringBuilder());
        foreach (var (x, g) in Along(s, 15, vary))
        {
            foreach (var (u, h) in ((double, double)[])[(-7, 10), (-3, 16), (3, 17), (7, 11)]) leaves.Append(Blade(x, g, u, -h, 0.24));
            if (shape == RootShape.Long) roots.Append($"M{N(x - 3.2)} {N(g + 1)}q3.2 -2 6.4 0q-.6 9 -3.2 15q-2.6 -6 -3.2 -15z");
            else if (shape == RootShape.Bulb) roots.Append(Oval(x, g + 6, 4.6, 5));
            else roots.Append(Oval(x - 3.6, g + 7, 4, 3.2)).Append(Oval(x + 4, g + 8.5, 3.8, 3)).Append(Oval(x + 0.4, g + 13, 3.6, 2.8));
        }
        pen.Path(roots.ToString(), root, Ink, 0.9);
        pen.Path(leaves.ToString(), leaf, Ink, 0.8);
        return (s.M, s.G(s.M) - 17);
    };

    private static (double X, double Y) Cabbages(Pen pen, Spot s, Vary vary)
    {
        foreach (var (x, g) in Along(s, 19, vary))
        {
            pen.Path($"M{N(x - 9)} {N(g + 1)}q-3 -11 5 -12q4 -5 8 0q8 1 5 12z", "#7f9f8a", Ink, 1);
            pen.Path(Oval(x, g - 6, 5.6, 6), "#b5cba0", Ink, 0.9);
            pen.Line($"M{N(x)} {N(g - 1)}v-9m0 5l-3 -3m3 3l3 -3", "#8fae7f", 0.9);
        }
        return (s.M, s.G(s.M) - 14);
    }

    private static (double X, double Y) Melons(Pen pen, Spot s, Vary vary)
    {
        pen.Line(Trace(x => s.G(x) - 4 - 2 * Math.Sin(x / 4), s.X + 5, s.X + s.W - 5, 4), Leaf, 2);
        foreach (var (x, g) in Along(s, 22, vary))
        {
            pen.Path(Oval(x, g - 5.5, 8, 6.5), "#8fae4f", Ink, 1);
            pen.Line($"M{N(x - 3)} {N(g - 11)}q-3 5.5 0 11M{N(x + 3)} {N(g - 11)}q3 5.5 0 11", "#5f8238", 1.2);
            pen.Path(Blade(x + 7, g - 7, 8, -7, 0.4), Leaf, Ink, 0.8);
        }
        return (s.M, s.G(s.M) - 12);
    }

    private static Draw Bananas(string leaf, string? fruit) => (pen, s, vary) =>
    {
        foreach (var (x, g) in Along(s, 26, vary))
        {
            pen.Path($"M{N(x - 3)} {N(g)}l1 -24h4l1 24z", "#a9b574", Ink, 0.9);
            pen.Path(Blade(x, g - 23, -14, -8, 0.3) + Blade(x, g - 23, 14, -7, 0.3) + Blade(x, g - 23, -8, -20, 0.22) + Blade(x, g - 23, 9, -19, 0.22), leaf, Ink, 0.9);
            if (fruit is not null) pen.Line($"M{N(x + 5)} {N(g - 20)}v7m-2.4 -5v5m4.8 -5v5", fruit, 2.6);
        }
        return (s.M, s.G(s.M) - 40);
    };

    private static (double X, double Y) Vines(Pen pen, Spot s, Vary vary)
    {
        var (stakes, grapes) = (new StringBuilder(), new StringBuilder());
        var stocks = Along(s, 22, vary);
        foreach (var (x, g) in stocks)
        {
            stakes.Append($"M{N(x)} {N(g)}v-27");
            foreach (var (u, v) in ((double, double)[])[(-7, 15), (-4.6, 15), (-5.8, 12.2), (5, 13), (7.4, 13), (6.2, 10.2)]) grapes.Append(Dot(x + u, g - v));
        }
        pen.Line(stakes.ToString(), Wood, 2.4);
        foreach (var (x, g) in stocks) pen.Path(Cloud(x, g - 21, 10.5, 6), "#7a9a4f", Ink, 0.9);
        pen.Line(grapes.ToString(), "#6a4585", 3.2);
        return (s.M, s.G(s.M) - 28);
    }

    private static (double X, double Y) Sunflowers(Pen pen, Spot s, Vary vary)
    {
        var (stems, leaves, heads) = (new StringBuilder(), new StringBuilder(), new StringBuilder());
        foreach (var (x, g) in Along(s, 13.5, vary))
        {
            var h = 33 + vary.Next() * 7;
            stems.Append($"M{N(x)} {N(g)}v{N(-h)}");
            leaves.Append(Blade(x, g - h * 0.35, -8, -4, 0.35)).Append(Blade(x, g - h * 0.55, 8, -4, 0.35));
            heads.Append(Dot(x, g - h));
        }
        pen.Line(stems.ToString(), "#6f8f48", 1.9);
        pen.Path(leaves.ToString(), "#7a9c50", Ink, 0.7);
        pen.Line(heads.ToString(), Ink, 12);
        pen.Line(heads.ToString(), "#f0be2c", 10.6);
        pen.Line(heads.ToString(), "#6b4526", 5);
        return (s.M, s.G(s.M) - 44);
    }

    private static Draw Mushrooms(string cap, string stalk, string? glow) => (pen, s, vary) =>
    {
        foreach (var (i, (x, g)) in Along(s, 14, vary).Index()) Mushroom(pen, x, g, 11 + i % 3 * 4, cap, stalk, glow);
        return (s.M, s.G(s.M) - 16);
    };

    private static void Mushroom(Pen pen, double x, double g, double h, string cap, string stalk, string? glow)
    {
        if (glow is not null) pen.Fill(Oval(x, g - h * 0.8, h * 0.95, h * 0.75), glow, 0.3);
        pen.Path($"M{N(x - 2)} {N(g)}l0.6 {N(-h * 0.7)}h2.8l0.6 {N(h * 0.7)}z", stalk, Ink, 0.8);
        pen.Path($"M{N(x - h * 0.5)} {N(g - h * 0.6)}q0 {N(-h * 0.46)} {N(h * 0.5)} {N(-h * 0.46)}t{N(h * 0.5)} {N(h * 0.46)}z", cap, Ink, 0.9);
    }

    private static Draw Cacti(string dust) => (pen, s, vary) =>
    {
        var spots = new StringBuilder();
        foreach (var (x, g) in Along(s, 25, vary))
        {
            pen.Path(Oval(x, g - 9, 6, 9.5) + Oval(x - 7, g - 21, 4.6, 7) + Oval(x + 6.5, g - 22, 5, 7.5) + Oval(x + 1, g - 32, 4, 6), "#7d9f62", Ink, 1);
            spots.Append(Dot(x - 2, g - 12) + Dot(x + 2, g - 6) + Dot(x - 7, g - 21) + Dot(x + 7, g - 24) + Dot(x + 1, g - 33));
        }
        pen.Line(spots.ToString(), "#f6f0ea", 4);
        pen.Line(spots.ToString(), dust, 2.4);
        return (s.M, s.G(s.M) - 34);
    };

    private static (double X, double Y) Kelp(Pen pen, Spot s, Vary vary)
    {
        var d = new StringBuilder();
        for (var x = s.X + 6; x < s.X + s.W * s.Fill; x += 9)
        {
            var bed = s.G(x);
            var h = Math.Max(8, (bed - s.Top) * (0.55 + vary.Next() * 0.35));
            d.Append($"M{N(x)} {N(bed)}q-6 {N(-h * 0.25)} 0 {N(-h * 0.5)}t0 {N(-h * 0.5)}");
        }
        pen.Line(d.ToString(), Ink, 4.6);
        pen.Line(d.ToString(), "#7d7a3c", 3);
        return (s.X + s.W * s.Fill / 2, s.Top + 12);
    }

    private static (double X, double Y) Lotus(Pen pen, Spot s, Vary vary)
    {
        var y = s.Top;
        var stalks = new StringBuilder();
        var count = Math.Max(1, (int)(s.W * s.Fill / 26));
        for (var i = 0; i < count; i++)
        {
            var x = s.X + s.W * (i + 0.5) / count;
            stalks.Append($"M{N(x)} {N(y)}Q{N(x + 3)} {N((y + s.G(x)) / 2)} {N(x)} {N(s.G(x))}");
        }
        pen.Line(stalks.ToString(), "#6f8f5c", 1.6);
        for (var i = 0; i < count; i++)
        {
            var x = s.X + s.W * (i + 0.5) / count;
            pen.Path(Oval(x + 5, y + 0.5, 9, 2.4), "#6f9a5c", Ink, 0.8);
            pen.Path(Blade(x, y - 1, -9, -7, 0.35) + Blade(x, y - 1, 9, -7, 0.35) + Blade(x, y - 1, -4, -11, 0.35) + Blade(x, y - 1, 4, -11, 0.35), "#efc3d2", Ink, 0.8);
        }
        return (s.M, y - 12);
    }

    // ───────────────────────── What lives there ─────────────────────────

    private enum Horns { None, Short, Curled, Antlers, Straight, Tusks }
    private enum Tail { Tuft, None, Bush, Flat, Curl }

    /// <summary>A beast on four legs, in units of the drawing at a size of 1: long, high in the body and in the leg, and its neck.</summary>
    private sealed record Beast(string Coat, double Size, double Long, double Thick, double Leg, double NeckX, double NeckY, double Head = 3.6)
    {
        public Horns Horns { get; init; }
        public Tail Tail { get; init; }
        public int Humps { get; init; }
        public bool Wool { get; init; }
        public string? Mane { get; init; }
        public string? Marks { get; init; }
        public string? Belly { get; init; }
        public bool Trunk { get; init; }
        public bool LongEars { get; init; }
    }

    private static Beast BeastOf(string variant) => variant switch
    {
        // Livestock.
        "yak" => new("#4a3d35", 1, 13, 7, 6, 4, 0, 4.4) { Horns = Horns.Curled, Tail = Tail.Bush, Mane = "#6b5a4d", Humps = 1 },
        "goats" => new("#d9cfbd", 0.8, 10, 5, 9, 4, 7) { Horns = Horns.Curled, Tail = Tail.None },
        "sheep" => new("#f1ebdc", 0.85, 10, 6, 6.5, 3, 4) { Wool = true, Tail = Tail.None },
        "pigs" => new("#b98d7a", 0.85, 12, 6.4, 4.5, 3.4, -1, 4.4) { Tail = Tail.Curl },
        "water buffalo" => new("#5d5f63", 1, 14, 7, 7, 5, 1, 4.4) { Horns = Horns.Curled },
        "herded reindeer" or "reindeer" or "caribou" => new("#9b8878", 0.95, 11, 5.4, 11, 4.5, 7) { Horns = Horns.Antlers, Tail = Tail.None, Belly = "#e6ddcf" },
        "alpine summer pasture" => new("#c9a277", 0.95, 13, 6.6, 7.5, 4.5, 3) { Horns = Horns.Short, Marks = "#f6efe2" },
        // Those that carry and pull.
        "horses" => new("#8a5a3c", 1.08, 12.5, 5.8, 12, 6, 10, 3.8) { Tail = Tail.Bush, Mane = "#3b2a20" },
        "donkeys and mules" => new("#8f867b", 0.92, 11, 5.4, 9.5, 4.5, 8, 4) { LongEars = true, Mane = "#5b5148", Belly = "#d9d1c3" },
        "dromedary camel" => new("#cfa36c", 1.08, 11.5, 5.4, 13.5, 8, 11, 3.4) { Humps = 1 },
        "Bactrian camel" => new("#94643f", 1.08, 12, 5.8, 12, 8, 10, 3.6) { Humps = 2, Mane = "#6b4429" },
        "llama and alpaca-like camelids" => new("#e3d3b8", 0.95, 9.5, 5.6, 10, 2.5, 14, 3.2) { Wool = true, Tail = Tail.None, LongEars = true },
        "elephants" or "elephant ivory" => new("#8d8b8a", 1.25, 13, 9, 10, 4, 3, 6.4) { Trunk = true, Horns = Horns.Tusks },
        "sled dogs" => new("#7d8288", 0.72, 10, 4.8, 8, 4, 6) { Tail = Tail.Curl, Belly = "#eef0ee" },
        // Game and furs.
        "deer" => new("#a5673f", 0.95, 10.5, 5, 11.5, 4, 9, 3.2) { Horns = Horns.Antlers, Tail = Tail.None, Belly = "#e6d3b8" },
        "deer and elk" => new("#7f5b42", 1.08, 11, 5.8, 12.5, 4, 9, 3.6) { Horns = Horns.Antlers, Tail = Tail.None },
        "wild boar" => new("#5b4a40", 0.92, 12, 6.6, 6, 4, -1, 4.8) { Horns = Horns.Tusks, Mane = "#33281f" },
        "bison and wild cattle" => new("#6b4a35", 1.1, 12, 7, 7.5, 4, -1, 5) { Horns = Horns.Short, Humps = 1, Mane = "#46301f" },
        "antelope and gazelle" => new("#d2a064", 0.9, 9.5, 4.4, 12, 4, 9, 3) { Horns = Horns.Straight, Tail = Tail.None, Belly = "#f6ecd8" },
        "hares and rabbits" => new("#ad9072", 0.6, 9, 5.6, 3.4, 2.4, 5, 4.4) { LongEars = true, Tail = Tail.None },
        "wild sheep and ibex" => new("#a5896b", 0.95, 11, 5.6, 9, 4, 7) { Horns = Horns.Curled, Tail = Tail.None },
        "musk deer" => new("#7a6350", 0.85, 9.5, 5, 9, 3.4, 7, 3.2) { Tail = Tail.None, Horns = Horns.Tusks },
        "bear" => new("#6b4a35", 1.05, 13.5, 8, 6, 4, 2, 5.2) { Tail = Tail.None },
        "beaver" => new("#7a5236", 0.75, 11, 6.4, 2.6, 2.6, 2, 4.6) { Tail = Tail.Flat },
        "sable and marten" => new("#5b3f2c", 0.72, 13, 3.6, 4, 4, 5, 3.4) { Tail = Tail.Bush, Belly = "#e6cfa0" },
        "ermine" => new("#fbf8f2", 0.68, 13, 3.4, 4, 4, 5, 3.4) { Tail = Tail.Tuft },
        "squirrel" => new("#8f949c", 0.7, 8, 5, 3.4, 2.4, 5, 4) { Tail = Tail.Curl, Belly = "#f6f2ea", Mane = "#7b818a" },
        "fox and Arctic fox" => new("#c9703a", 0.8, 11, 4.4, 7, 4, 4, 3.8) { Tail = Tail.Bush, Belly = "#f6efe4" },
        "big cats" => new("#d9a24f", 0.98, 13, 5.2, 8, 4, 4, 4.4) { Marks = "#4a3524" },
        _ => new("#a5613c", 1, 13.5, 7, 7.5, 4.5, 2, 4.2) { Horns = Horns.Short, Marks = "#f3e8d6" },
    };

    private static Draw Herd(Beast beast) => (pen, s, vary) =>
    {
        var gap = (beast.Long * 2 + beast.NeckX + beast.Head * 2 + 6) * beast.Size * (s.W > 90 ? 1.2 : 1);
        var top = 0.0;
        foreach (var (i, (x, g)) in Along(s, gap, vary).Index())
        {
            var size = beast.Size * Math.Min(1.2, 0.45 + s.W / gap * 0.55) * (i % 3 == 1 ? 0.88 : 1);
            top = Math.Max(top, (beast.Leg + beast.Thick * 2 + Math.Max(0, beast.NeckY - beast.Thick * 0.4)) * size);
            DrawBeast(pen, beast, x, g + 1, size, vary.Next() < 0.5);
        }
        return (s.M, s.G(s.M) - Math.Min(top + 1, Tallest));
    };

    private static void DrawBeast(Pen pen, Beast b, double x, double g, double size, bool right)
    {
        pen.Open($"translate({N(x)} {N(g)})scale({N3(right ? -size : size)} {N3(size)})");
        var y = -b.Leg - b.Thick;
        var (nx, ny) = (-b.Long * 0.72 - b.NeckX, y - b.Thick * 0.25 - b.NeckY);
        var back = $"M{N(b.Long * 0.95)} {N(y - 2)}";
        if (b.Tail == Tail.Bush) pen.Path($"M{N(b.Long * 0.8)} {N(y - 2)}q{N(b.Long * 0.5)} 0 {N(b.Long * 0.62)} {N(b.Thick + 5)}q-6 1 {N(-b.Long * 0.62)} {N(-b.Thick)}z", b.Mane ?? b.Coat, Ink, 1);
        else if (b.Tail == Tail.Flat) pen.Path(Oval(b.Long * 1.35, -2.4, 6, 2.4), "#4f4038", Ink, 1);
        else if (b.Tail == Tail.Curl) pen.Line($"{back}q7 -2 5 -8t-5 0", b.Mane ?? Mix(b.Coat, Ink, 0.3), b.Belly is null ? 1.6 : 4.4);
        else if (b.Tail == Tail.Tuft) pen.Line($"{back}q5 1 4 {N(b.Thick + b.Leg * 0.4)}", Ink, 1.3);
        // One outline round the whole beast: every part is wound the same way, so that they join.
        var d = new StringBuilder();
        foreach (var u in (double[])[-0.68, -0.42, 0.46, 0.72]) d.Append(Limb(b.Long * u, y, b.Long * u, -0.6, b.Trunk ? 3 : 1.9, b.Trunk ? 2.6 : 1.2));
        d.Append(Oval(0, y, b.Long, b.Thick));
        if (b.Wool)
            for (var i = 0; i < 10; i++) { var (sin, cos) = Math.SinCos(i * Math.PI / 5); d.Append(Oval(cos * b.Long * 0.86, y + sin * b.Thick * 0.8, 3.6, 3.2)); }
        if (b.Humps == 1) d.Append(Oval(b.Horns == Horns.None ? 0 : -b.Long * 0.45, y - b.Thick * 0.8, b.Long * 0.36, b.Thick * 0.8));
        if (b.Humps == 2) d.Append(Oval(-b.Long * 0.42, y - b.Thick * 0.85, b.Long * 0.24, b.Thick * 0.85)).Append(Oval(b.Long * 0.36, y - b.Thick * 0.85, b.Long * 0.24, b.Thick * 0.85));
        d.Append(Limb(-b.Long * 0.66, y - b.Thick * 0.1, nx, ny, b.Thick * 0.62, b.Head * 0.72));
        if (b.Trunk) d.Append(Oval(nx, ny, b.Head, b.Head)).Append(Limb(nx - 4, ny + 2, nx - 8, ny + 12, 2.6, 1.6)).Append(Limb(nx - 8, ny + 12, nx - 11, ny + 16, 1.6, 1.3));
        else d.Append(Limb(nx, ny, nx - b.Head * 1.7, ny + b.Head * 0.75, b.Head * 0.82, b.Head * 0.46));
        d.Append(b.LongEars ? Limb(nx + 1, ny - 1, nx + 2.6, ny - b.Head * 2, 1.2, 0.7) : Limb(nx + 1, ny - 1, nx + 3.4, ny - b.Head * 0.9, 1.1, 0.5));
        pen.Out($"<path d=\"{d}\" fill=\"{b.Coat}\" stroke=\"{Ink}\" stroke-width=\"2.2\" paint-order=\"stroke\"/>");
        if (b.Belly is not null) pen.Fill($"M{N(-b.Long * 0.8)} {N(y + b.Thick * 0.45)}q{N(b.Long * 0.8)} {N(b.Thick * 0.85)} {N(b.Long * 1.6)} 0q{N(-b.Long * 0.8)} {N(b.Thick * 0.3)} {N(-b.Long * 1.6)} 0z", b.Belly);
        if (b.Marks is not null) pen.Fill(b.Horns == Horns.None
            ? string.Concat((((double, double)[])[(-0.6, -0.1), (-0.32, -0.5), (-0.28, 0.25), (0, -0.2), (0.12, 0.5), (0.3, -0.5), (0.42, 0.1), (0.7, -0.2)]).Select(p => Oval(b.Long * p.Item1, y + b.Thick * p.Item2, 1.2, 1)))
            : $"M{N(b.Long * 0.1)} {N(y - b.Thick * 0.95)}q-3 7 3 8q5 0 {N(b.Long * 0.42)} {N(-b.Thick * 0.72)}q-4 -2 {N(-b.Long * 0.42 - 3)} {N(b.Thick * 0.72 - 8)}zM{N(-b.Long * 0.62)} {N(y + b.Thick * 0.2)}q4 -5 7 0q0 4 -4 4q-3 0 -3 -4z", b.Marks);
        if (b.Mane is not null && b.Tail != Tail.Curl) pen.Line($"M{N(nx + 2)} {N(ny - b.Head * 0.7)}L{N(-b.Long * 0.5)} {N(y - b.Thick * (b.Humps == 1 ? 1.4 : 0.9))}", b.Mane, 2.6);
        if (b.Trunk) pen.Path(Oval(nx + 3.4, ny + 0.6, 4, 5.4), "#a3a09e", Ink, 0.9);
        var (hx, hy) = (nx - 0.5, ny - b.Head * 0.6);
        var horns = b.Horns switch
        {
            Horns.Short => $"M{N(hx)} {N(hy)}q-1 -4 -4 -4M{N(hx + 1)} {N(hy)}q2 -4 5 -4",
            Horns.Curled => $"M{N(hx)} {N(hy)}q3 -8 8 -4q3 3 0 5",
            Horns.Antlers => $"M{N(hx)} {N(hy)}q-1 -6 -5 -9m3 5l-5 -1M{N(hx + 1)} {N(hy)}q2 -6 6 -9m-3 5l5 0",
            Horns.Straight => $"M{N(hx)} {N(hy)}l2 -10M{N(hx + 1.6)} {N(hy)}l3.4 -9",
            Horns.Tusks when b.Trunk => $"M{N(nx - 3)} {N(ny + 5)}q-2 7 -9 6",
            Horns.Tusks => $"M{N(nx - b.Head * 1.3)} {N(ny + b.Head * 0.9)}q-1.6 1 -1.2 -2.6",
            _ => null,
        };
        if (horns is not null)
        {
            pen.Line(horns, Ink, 2.7);
            pen.Line(horns, Bone, 1.5);
        }
        pen.Line(Dot(nx - b.Head * 0.5, ny - b.Head * 0.1), b.Coat == "#4a3d35" ? Paper : Ink, 1.5);
        pen.Close();
    }

    /// <summary>A bird: the color of its body, its size, the length of its legs and its neck, and the color of its tail or its comb.</summary>
    private sealed record Bird(string Body, double Size, double Leg, double Neck, string Accent, bool Swims = false);

    private static Bird BirdOf(string variant) => variant switch
    {
        "ostrich" => new("#3f3a38", 1.35, 14, 13, "#f3efe6"),
        "exotic feathers" => new("#2f8f8a", 0.95, 4, 3, "#d9402c"),
        "waterfowl" => new("#7f8a78", 1, 3, 4, "#e6a23a"),
        "upland game birds" => new("#9a6f48", 0.95, 4, 2, "#c94a32"),
        _ => new("#f3ece0", 0.95, 4, 3, "#c93a2c"),
    };

    private static Draw Birds(Bird bird) => (pen, s, vary) =>
    {
        foreach (var (i, (x, g)) in Along(s, 21 * bird.Size, vary).Index())
        {
            var body = i % 3 == 2 && bird.Leg < 10 ? Mix(bird.Body, "#6b4a30", 0.5) : bird.Body;
            pen.Open($"translate({N(x)} {N(g)})scale({N3(vary.Next() < 0.5 ? -bird.Size : bird.Size)} {N3(bird.Size)})");
            var y = -bird.Leg - 5;
            pen.Line($"M-1 {N(y + 3)}V0h-2M2 {N(y + 3)}V0h-2", "#8a6a35", 1.3);
            pen.Path($"M5 {N(y)}q6 -2 6 -8q-6 1 -9 5z", bird.Accent, Ink, 0.9);
            pen.Out($"<path d=\"{Oval(0, y, 7.4, 5)}{Limb(-5, y - 1, -7, y - 4 - bird.Neck, 2.4, 1.7)}{Oval(-7.4, y - 5 - bird.Neck, 2.8, 2.6)}\" fill=\"{body}\" stroke=\"{Ink}\" stroke-width=\"2\" paint-order=\"stroke\"/>");
            pen.Line($"M-1 {N(y - 1)}q4 4 7 0", Mix(body, Ink, 0.35), 1.2);
            pen.Path($"M-10 {N(y - 5.6 - bird.Neck)}l-3.6 1.4l3.4 1z", "#e0a035", Ink, 0.6);
            if (bird.Leg < 10) pen.Line($"M-8.6 {N(y - 8.4 - bird.Neck)}h2.6", bird.Accent, 2.2);
            pen.Line(Dot(-8, y - 5.6 - bird.Neck), Ink, 1.1);
            pen.Close();
        }
        return (s.M, s.G(s.M) - (bird.Leg + 13 + bird.Neck) * bird.Size - 1);
    };

    private static Draw Seals(string coat, bool tusks) => (pen, s, vary) =>
    {
        foreach (var (x, g) in Along(s, 40, vary))
        {
            pen.Open($"translate({N(x)} {N(g + 1)})scale({N3(Math.Min(1, 0.3 + s.W / 55))})");
            pen.Path("M-17 -15q3 -5 8 -3q5 3 8 8q8 1 14 6l5 -4l1 5l5 2q-6 3 -12 1h-22q-7 0 -7 -8q0 -4 0 -7z", coat, Ink, 1.2);
            pen.Path("M-8 -4q2 5 -4 6q-1 -4 0 -7z", Mix(coat, Ink, 0.25), Ink, 0.9);
            pen.Line(Dot(-13, -14.5) + Dot(-17, -13), Ink, 1.7);
            if (tusks) { pen.Line("M-16 -11v7M-13.6 -11v7", Ink, 3); pen.Line("M-16 -11v7M-13.6 -11v7", Bone, 1.7); }
            else pen.Line(Dot(-3, -6) + Dot(3, -4) + Dot(1, -8 + 4), Mix(coat, Ink, 0.4), 1.8);
            pen.Close();
        }
        return (s.M, s.G(s.M) - 18);
    };

    private enum Swimmer { Fish, Eel, Sturgeon, Reef }

    /// <summary>Fish in the water, the more the larger the catch.</summary>
    private static Draw School(string color, double size, Swimmer kind) => (pen, s, vary) =>
    {
        var count = Math.Max(2, (int)(s.W * s.Fill * 1.5 / (size + 8)));
        var highest = (X: s.M, Y: double.MaxValue);
        var l = Math.Min(size, s.W * 0.55);
        for (var i = 0; i < count; i++)
        {
            // A fish keeps to where the water is deep enough for it, or lies at the deepest place there is.
            var x = s.X + l / 2 + (s.W - l) * ((i + 0.5 * vary.Next() + 0.25) / count);
            var (top, bed) = (s.Top + 10 + l * 0.14, Math.Min(s.G(x - l / 2), s.G(Math.Min(Width, x + l / 2))) - 3 - l * 0.16);
            if (bed < top) { if (i < count - 1 || highest.Y < double.MaxValue) continue; bed = top; }
            var y = top + (bed - top) * (i % 2 == 0 ? vary.Next() * 0.4 : 0.55 + vary.Next() * 0.45);
            var body = kind == Swimmer.Reef && i % 2 == 1 ? "#5fa0c0" : color;
            pen.Open($"translate({N(x)} {N(y)})scale({N3((vary.Next() < 0.3 ? -1 : 1) * l / 20)} {N3(l / 20)})");
            if (kind == Swimmer.Eel) { pen.Line("M-10 0q5 -5 10 0t10 -1", Ink, 4.6); pen.Line("M-10 0q5 -5 10 0t10 -1", body, 3.2); }
            else
            {
                var fat = kind == Swimmer.Sturgeon ? 2.6 : kind == Swimmer.Reef ? 6 : 4;
                pen.Path($"M-10 0Q-3 {N(-fat * 1.5)} 5 -1L10 -4.4L8.6 0L10 4.4L5 1Q-3 {N(fat * 1.5)} -10 0z", body, Ink, 1);
                if (kind == Swimmer.Sturgeon) pen.Line("M-5 -2.6l1.4 -1.4l1.4 1.2l1.4 -1.4l1.4 1.6", Ink, 0.9);
                if (kind == Swimmer.Reef) pen.Line($"M-2 {N(-fat * 0.6)}v{N(fat * 1.2)}M2 {N(-fat * 0.4)}v{N(fat * 0.8)}", Paper, 1.4);
                pen.Line(Dot(-6.4, -0.8), Ink, 1.3);
            }
            pen.Close();
            if (y < highest.Y) highest = (x, y - l * 0.14);
        }
        return highest;
    };

    private static (double X, double Y) Whale(Pen pen, Spot s, Vary vary)
    {
        var w = Math.Min(70, s.W - 4) * (0.7 + 0.3 * s.Amount) / 60;
        var (x, y) = (s.M, s.Top + 13 * w);
        pen.Open($"translate({N(x)} {N(y)})scale({N3(w)})");
        pen.Path("M-30 2Q-28 -13 -8 -13Q12 -12 22 -3L30 -11L31 -2L30 4Q10 10 -8 11Q-28 12 -30 2z", "#5b6872", Ink, 1.3);
        pen.Path("M-29 4Q-14 6 -4 10.6Q-26 12 -29 4z", "#d6dcda", Ink, 0.8);
        pen.Line(Dot(-20, 0), Ink, 2);
        pen.Line("M-14 -14q-1 -9 -7 -10M-14 -14q1 -9 7 -10", "#e6f0f0", 2);
        pen.Close();
        return (x + 12 * w, y - 12 * w);
    }

    private static (double X, double Y) Narwhal(Pen pen, Spot s, Vary vary)
    {
        var w = Math.Min(60, s.W - 4) * (0.7 + 0.3 * s.Amount) / 60;
        var (x, y) = (s.M + 8 * w, s.Top + 16 * w);
        pen.Open($"translate({N(x)} {N(y)})scale({N3(w)})");
        pen.Line("M-19 -3L-42 -13", Ink, 3.4);
        pen.Line("M-19 -3L-42 -13", Bone, 2);
        pen.Path("M-22 0Q-18 -9 -4 -8Q8 -7 15 -1L21 -7V5L15 2Q4 8 -6 7Q-20 8 -22 0z", "#b3bcc0", Ink, 1.3);
        pen.Line(Dot(-4, -3) + Dot(2, -4) + Dot(6, -1) + Dot(-1, 0), "#6b747a", 2);
        pen.Line(Dot(-17, -2), Ink, 1.8);
        pen.Close();
        return (x - 36 * w, y - 13 * w);
    }

    private static (double X, double Y) Crabs(Pen pen, Spot s, Vary vary)
    {
        var count = Math.Max(1, (int)(s.W * s.Fill / 26));
        for (var i = 0; i < count; i++)
        {
            var x = s.X + s.W * (i + 0.5) / count;
            pen.Open($"translate({N(x)} {N(s.G(x) - 3)})");
            pen.Line("M-7 -3l-4 5M-5 -1l-3 5M7 -3l4 5M5 -1l3 5M-7 -5l-4 -5M7 -5l4 -5", Ink, 1.6);
            pen.Path(Oval(0, -4, 8, 4.6), "#c9583a", Ink, 1);
            pen.Path(Oval(-11.4, -11, 3, 2.4) + Oval(11.4, -11, 3, 2.4), "#c9583a", Ink, 1);
            pen.Line(Dot(-2.4, -7) + Dot(2.4, -7), Ink, 1.5);
            pen.Close();
        }
        var at = s.X + s.W * (count / 2 + 0.5) / count;
        return (at, s.G(at) - 12);
    }

    /// <summary>Shells on the bed, open on a pearl, or the snails a purple is made of.</summary>
    private static Draw Shells(string shell, string pearl, bool snails) => (pen, s, vary) =>
    {
        var count = Math.Max(1, (int)(s.W * s.Fill / 19));
        double At(int i) => s.X + s.W * (i + 0.5) / count;
        // In the ground there is no bed to lie on: they lie in the rock then, as the shells of an old sea.
        double Bed(double x) => s.Lie.LandEnd > x ? s.Y : s.G(x);
        for (var i = 0; i < count; i++)
        {
            pen.Open($"translate({N(At(i))} {N(Bed(At(i)) - 1)})scale({N3(0.95 + vary.Next() * 0.25)})");
            if (snails && pearl != "#d6f0ff")
            {
                pen.Path("M-8 0Q-8 -9 1 -9L9 -1Q2 2 -8 0z", shell, Ink, 1);
                pen.Line("M-6 -7l-3 -3M-1 -9l0 -4M4 -6l3 -3", Ink, 1.6);
                pen.Line("M-4 -3q1 -3 5 -3", pearl, 1.8);
            }
            else
            {
                pen.Path("M-8 0Q-7 -12 1 -12Q8 -11 8 -4z", Mix(shell, "#ffffff", 0.5), Ink, 1);
                pen.Path("M-9 0Q0 6 9 -2Q3 -3 -9 0z", shell, Ink, 1);
                if (pearl == "#d6f0ff") pen.Fill(Oval(0, -5, 8, 8), pearl, 0.4);
                pen.Path(Oval(0.5, -4.4, 2.7, 2.7), pearl, Ink, 0.7);
            }
            pen.Close();
        }
        var at = At(count / 2);
        return (at, s.Lie.LandEnd > at ? Bed(at) + 5 : Bed(at) - 13);
    };

    private static (double X, double Y) Coral(Pen pen, Spot s, Vary vary)
    {
        var d = new StringBuilder();
        var count = Math.Max(1, (int)(s.W * s.Fill / 24));
        for (var i = 0; i < count; i++)
        {
            var x = s.X + s.W * (i + 0.5) / count;
            var h = Math.Min(24, (s.G(x) - s.Top) * 0.7) / 24;
            var g = s.G(x);
            d.Append($"M{N(x)} {N(g)}v{N(-22 * h)}M{N(x)} {N(g - 7 * h)}q-8 -2 -8 {N(-11 * h)}M{N(x)} {N(g - 11 * h)}q7 -1 8 {N(-9 * h)}M{N(x - 6)} {N(g - 10 * h)}l-4 {N(-5 * h)}");
        }
        pen.Line(d.ToString(), Ink, 4.8);
        pen.Line(d.ToString(), "#c22f35", 3.2);
        var at = s.X + s.W * (count / 2 + 0.5) / count;
        return (at, s.G(at) - 20);
    }

    /// <summary>Heavy grains in the gravel of a river bed.</summary>
    private static Draw Gravel(string grain, string dark) => (pen, s, vary) =>
    {
        var (stones, grains, glints) = (new StringBuilder(), new StringBuilder(), new StringBuilder());
        for (var x = s.X + 2; x < s.X + s.W - 2; x += 5.5) stones.Append(Oval(x, s.G(x) - 1.6 - vary.Next() * 2, 3.4, 2.6));
        for (var i = 0; i < 6 + 14 * s.Amount; i++)
        {
            var x = s.X + 3 + vary.Next() * (s.W - 6);
            var y = s.G(x) - 5 + vary.Next() * 8;
            (i % 3 == 0 ? glints : grains).Append(Dot(x, y));
        }
        pen.Path(stones.ToString(), "#b3a68f", Ink, 0.7);
        pen.Line(grains + glints.ToString(), Ink, 4.8);
        pen.Line(grains.ToString(), grain, 3.6);
        pen.Line(glints.ToString(), dark, 3.6);
        return (s.M, s.G(s.M) - 5);
    };

    // ───────────────────────── What lies on the ground ─────────────────────────

    private static (double X, double Y) Firewood(Pen pen, Spot s, Vary vary)
    {
        const double r = 4.4;
        var most = Math.Max(2, (int)((s.W - 6) * s.Fill / (r * 2)));
        most = Math.Min(most, 7);
        var g = Enumerable.Range(0, 5).Max(i => s.G(s.M + (i - 2) * most * r / 2)) - 1;
        var (ends, rings) = (new StringBuilder(), new StringBuilder());
        var rows = Math.Min(4, most);
        for (var row = 0; row < rows; row++)
            for (var i = 0; i < most - row; i++)
            {
                var (x, y) = (s.M + (i - (most - row - 1) / 2.0) * r * 2, g - r - row * r * 1.75);
                ends.Append(Oval(x, y, r, r));
                rings.Append($"M{N(x - 1.6)} {N(y)}a1.6 1.6 0 1 0 1.6 -1.6");
            }
        pen.Path(ends.ToString(), "#d9b27a", Wood, 1.6);
        pen.Line(rings.ToString(), "#a57a48", 0.9);
        return (s.M, g - r * 2 - (rows - 1) * r * 1.75);
    }

    /// <summary>A mound of turf over smouldering wood.</summary>
    private static (double X, double Y) CharcoalMound(Pen pen, Spot s, Vary vary)
    {
        var w = Math.Min(s.W - 6, 62) * (0.7 + 0.3 * s.Amount);
        var g = s.G(s.M) + 2;
        pen.Line($"M{N(s.M)} {N(g - w * 0.5)}q-6 -6 1 -11t0 -12", "#8b8276", 3.4, 0.6);
        pen.Path($"M{N(s.M - w / 2)} {N(g)}Q{N(s.M - w * 0.36)} {N(g - w * 0.5)} {N(s.M)} {N(g - w * 0.52)}T{N(s.M + w / 2)} {N(g)}z", "#6f6a45", Ink, 1.1);
        pen.Path($"M{N(s.M - w * 0.16)} {N(g)}q0 {N(-w * 0.2)} {N(w * 0.16)} {N(-w * 0.2)}t{N(w * 0.16)} {N(w * 0.2)}z", "#2f2a27", Ink, 1);
        pen.Line(Dot(s.M - w * 0.05, g - 3) + Dot(s.M + w * 0.07, g - 4), "#e0742c", 2.4);
        return (s.M + w * 0.16, g - w * 0.47);
    }

    /// <summary>Slabs stacked to dry, with air between them.</summary>
    private static Draw Bricks(string color, string side) => (pen, s, vary) =>
    {
        var across = Math.Clamp((int)((s.W - 4) * s.Fill / 11), 2, 6);
        var g = s.G(s.M) + 1;
        var d = new StringBuilder();
        for (var row = 0; row < 4; row++)
            for (var i = 0; i < across - row * 0.6; i++) d.Append(Box(s.M + (i - (across - row * 0.6) / 2.0) * 11 + row % 2 * 2, g - 5.5 - row * 6, 9.6, 5));
        pen.Path(d.ToString(), color, side, 1.4);
        return (s.M, g - 25);
    };

    private static (double X, double Y) DungCakes(Pen pen, Spot s, Vary vary)
    {
        var d = new StringBuilder();
        var across = Math.Clamp((int)((s.W - 4) * s.Fill / 13), 2, 5);
        var g = s.G(s.M) + 1;
        for (var row = 0; row < 4; row++)
            for (var i = 0; i < across - row; i++) d.Append(Oval(s.M + (i - (across - row - 1) / 2.0) * 13, g - 3 - row * 5, 6.6, 3));
        pen.Path(d.ToString(), "#8a6c48", Ink, 1);
        return (s.M, g - 6 - Math.Min(3, across - 1) * 5);
    }

    private static (double X, double Y) Hives(Pen pen, Spot s, Vary vary)
    {
        var bees = new StringBuilder();
        foreach (var (x, g) in Along(s, 25, vary))
        {
            pen.Path($"M{N(x - 11)} {N(g)}v-3h22v3z", Wood, Ink, 0.9);
            pen.Path($"M{N(x - 9.5)} {N(g - 3)}q-1 -20 9.5 -20t9.5 20z", "#dcb25a", Ink, 1.1);
            pen.Line($"M{N(x - 9)} {N(g - 8)}h18M{N(x - 8)} {N(g - 13)}h16M{N(x - 6)} {N(g - 18)}h12", "#a97f35", 1.2);
            pen.Path($"M{N(x - 2.6)} {N(g - 3)}v-2.6a2.6 2.6 0 0 1 5.2 0v2.6z", Ink, Ink, 0.5);
            for (var i = 0; i < 3; i++) bees.Append($"M{N(x - 10 + vary.Next() * 20)} {N(g - 27 - vary.Next() * 9)}h2.4");
        }
        pen.Line(bees.ToString(), Ink, 2.6);
        return (s.M, s.G(s.M) - 23);
    }

    private static (double X, double Y) Driftwood(Pen pen, Spot s, Vary vary)
    {
        var w = (s.W - 8) * s.Fill;
        var (l, g) = (s.M - w / 2, s.G(s.M));
        pen.Out($"<path d=\"{Limb(l + 4, g - 3, l + w - 4, g - 5, 3.6, 2.6)}{Limb(l + w * 0.12, g - 9, l + w * 0.8, g - 11, 3.2, 2.4)}{Limb(l + w * 0.55, g - 10, l + w * 0.7, g - 22, 2, 1)}{Limb(l + w * 0.3, g - 10, l + w * 0.2, g - 18, 1.8, 0.9)}\" fill=\"#c6bfb0\" stroke=\"{Ink}\" stroke-width=\"2\" paint-order=\"stroke\"/>");
        pen.Line($"M{N(l + w * 0.2)} {N(g - 9.4)}h{N(w * 0.3)}M{N(l + w * 0.4)} {N(g - 4)}h{N(w * 0.3)}", "#8f8778", 1);
        return (s.M, g - 13);
    }

    private static Draw Boulders(string stone, string crust) => (pen, s, vary) =>
    {
        var spots = new StringBuilder();
        foreach (var (x, g) in Along(s, 23, vary))
        {
            var h = 13 + vary.Next() * 7;
            pen.Path($"M{N(x - 11)} {N(g + 1)}q-1 {N(-h * 0.8)} 6 {N(-h)}q9 -3 14 4q5 {N(h * 0.3)} 3 {N(h - 3)}z", stone, Ink, 1.1);
            spots.Append(Dot(x - 5, g - h * 0.6) + Dot(x, g - h * 0.85) + Dot(x + 5, g - h * 0.4) + Dot(x + 1, g - h * 0.45));
        }
        pen.Line(spots.ToString(), crust, 4.2);
        return (s.M, s.G(s.M) - 17);
    };

    /// <summary>Banked pans by the shore where the sea dries to salt, with the salt raked into heaps.</summary>
    private static (double X, double Y) SaltPans(Pen pen, Spot s, Vary vary)
    {
        var (l, r) = (s.X + 2, s.X + s.W - 2);
        var g = s.G(s.M) + 1;
        pen.Path($"M{N(l)} {N(g)}l3 -7H{N(r - 3)}l3 7z", "#c9dcdc", Ink, 1);
        var walls = new StringBuilder();
        for (var x = l + 20; x < r - 12; x += 22) walls.Append($"M{N(x)} {N(g)}v-9");
        pen.Line(walls.ToString(), Wood, 2.4);
        foreach (var (x, _) in Along(s with { X = l + 4, W = r - l - 8 }, 22, vary, 0)) pen.Path($"M{N(x - 8)} {N(g - 6)}L{N(x)} {N(g - 20)}L{N(x + 8)} {N(g - 6)}z", "#fdfcf8", Ink, 1);
        return (s.M, g - 20);
    }

    /// <summary>The cracked white crust of a lake that dried out, with a few heaps scraped from it.</summary>
    private static Draw Crust(string crust, string crack) => (pen, s, vary) =>
    {
        var w = (s.W - 6) * (0.75 + 0.25 * s.Amount);
        var (l, g) = (s.M - w / 2, s.G(s.M));
        pen.Path($"M{N(l)} {N(s.G(l) - 1)}Q{N(s.M)} {N(g - 6)} {N(l + w)} {N(s.G(l + w) - 1)}Q{N(s.M)} {N(g + 15)} {N(l)} {N(s.G(l) - 1)}z", crust, Ink, 1);
        var cracks = new StringBuilder();
        for (var x = l + 10; x < l + w - 10; x += 9) cracks.Append($"M{N(x)} {N(g - 3)}l{N(vary.Next() * 4 - 2)} 4l{N(vary.Next() * 6 - 3)} 4");
        pen.Line(cracks.ToString(), crack, 1.1);
        foreach (var (x, y) in Along(s, 26, vary)) pen.Path($"M{N(x - 9)} {N(y - 2)}L{N(x - 1)} {N(y - 13)}L{N(x + 9)} {N(y - 2)}z", crust, Ink, 1);
        return (s.M, g - 10);
    };

    /// <summary>A bank of sand with what the river or the sea has sorted out of it.</summary>
    private static Draw Sand(string sand, string grain, string shade) => (pen, s, vary) =>
    {
        var w = (s.W - 2) * (0.75 + 0.25 * s.Amount);
        var (l, g) = (s.M - w / 2, s.G(s.M));
        var h = Math.Min(20, w * 0.3);
        pen.Path($"M{N(l)} {N(s.G(l) + 1)}Q{N(l + w * 0.3)} {N(g - h * 1.5)} {N(l + w * 0.55)} {N(g - h * 0.7)}T{N(l + w)} {N(s.G(l + w) + 1)}Q{N(s.M)} {N(g + 14)} {N(l)} {N(s.G(l) + 1)}z", sand, Ink, 1.1);
        pen.Line($"M{N(l + w * 0.24)} {N(g - h * 0.45)}q{N(w * 0.2)} -4 {N(w * 0.4)} 3M{N(l + w * 0.2)} {N(g)}q{N(w * 0.24)} -4 {N(w * 0.5)} 1", shade, 1.2);
        var dots = new StringBuilder();
        for (var i = 0; i < 6 + s.Amount * 12; i++)
        {
            var u = 0.16 + vary.Next() * 0.62;
            var high = h * Math.Min(Math.Min(0.75, u * 2.3), 1.3 * (1 - u));
            dots.Append(Dot(l + w * u, s.G(l + w * u) - high * vary.Next()));
        }
        pen.Line(dots.ToString(), Ink, 3.9);
        pen.Line(dots.ToString(), grain, 2.9);
        return (l + w * 0.34, g - h * 0.95);
    };

    private static (double X, double Y) FallenStar(Pen pen, Spot s, Vary vary)
    {
        var (x, g, r) = (s.M, s.G(s.M), Math.Min(15, s.W * 0.28) * (0.7 + 0.3 * s.Amount));
        pen.Path($"M{N(x - r * 2)} {N(g)}q{N(r * 0.5)} -5 {N(r * 0.9)} -4q{N(r)} {N(r * 0.9)} {N(r * 2.2)} 0q{N(r * 0.6)} -1 {N(r * 0.9)} 4q{N(-r * 2)} {N(r * 1.1)} {N(-r * 4)} 0z", "#6b5a4a", Ink, 1);
        pen.Path($"M{N(x - r)} {N(g)}l{N(r * 0.2)} {N(-r * 0.9)}l{N(r * 0.7)} {N(-r * 0.5)}l{N(r * 0.8)} {N(r * 0.4)}l{N(r * 0.3)} {N(r)}l{N(-r * 0.8)} {N(r * 0.4)}z", "#33333b", Ink, 1.2);
        pen.Line(Dot(x - r * 0.4, g - r * 0.5) + Dot(x + r * 0.3, g - r * 0.7) + Dot(x + r * 0.2, g - 1), "#8a8f9f", 2.8);
        pen.Line($"M{N(x + r * 1.1)} {N(g - r * 1.8)}l5 -5M{N(x)} {N(g - r * 2)}v-6M{N(x - r * 1.1)} {N(g - r * 1.8)}l-5 -5", "#e5a13a", 1.8);
        return (x, g - r * 1.4);
    }

    /// <summary>Twisted tubes of glass that stand in the sand where lightning struck it.</summary>
    private static (double X, double Y) Stormglass(Pen pen, Spot s, Vary vary)
    {
        var d = new StringBuilder();
        foreach (var (x, g) in Along(s, 20, vary)) d.Append($"M{N(x)} {N(g + 12)}l-3 -9l5 -7l-4 -8l5 -9M{N(x - 1)} {N(g + 3)}l-7 7M{N(x + 1)} {N(g - 12)}l6 -5");
        pen.Line(d.ToString(), Ink, 5);
        pen.Line(d.ToString(), "#9fc7b0", 3.4);
        pen.Line(d.ToString(), "#e3f3e6", 1);
        return (s.M, s.G(s.M) - 21);
    }

    // ───────────────────────── What lies in the ground ─────────────────────────

    /// <summary>A closed line through the middles between its corners, so that it has none.</summary>
    private static string Smooth(IReadOnlyList<(double X, double Y)> corners)
    {
        var (last, first) = (corners[^1], corners[0]);
        var d = new StringBuilder($"M{N((last.X + first.X) / 2)} {N((last.Y + first.Y) / 2)}Q");
        for (var i = 0; i < corners.Count; i++)
        {
            var (at, next) = (corners[i], corners[(i + 1) % corners.Count]);
            d.Append($"{N(at.X)} {N(at.Y)} {N((at.X + next.X) / 2)} {N((at.Y + next.Y) / 2)} ");
        }
        return d.Append('z').ToString();
    }

    /// <summary>A body in the rock with an uneven edge: a flat one thins out to its two ends, and a thick one is a lump.</summary>
    private static string Lens(double x, double y, double w, double t, Vary vary)
    {
        const int corners = 18;
        var ends = Math.Clamp(0.5 - 1.1 * t / w, 0, 0.3);
        return Smooth([.. Enumerable.Range(0, corners).Select(i =>
        {
            var (sin, cos) = Math.SinCos(2 * Math.PI * i / corners);
            return (x + w / 2 * cos * (0.96 + vary.Next() * 0.08), y + t / 2 * sin * Math.Pow(Math.Abs(sin), ends) * (0.88 + vary.Next() * 0.3));
        })]);
    }

    /// <summary>A crack through the rock that wanders from one point to another.</summary>
    private static List<(double X, double Y)> Crack((double X, double Y) from, (double X, double Y) to, double wander, Vary vary)
    {
        const int steps = 8;
        var (dx, dy) = (to.X - from.X, to.Y - from.Y);
        var length = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
        return [.. Enumerable.Range(0, steps + 1).Select(i =>
        {
            var u = i / (double)steps;
            var off = i is 0 or steps ? 0 : (i % 2 == 0 ? 1 : -1) * wander * (0.3 + 0.7 * vary.Next());
            return (from.X + dx * u - dy / length * off, from.Y + dy * u + dx / length * off);
        })];
    }

    /// <summary>What fills a crack: thick and thin by turns, and nothing at its ends.</summary>
    private static string Vein(List<(double X, double Y)> crack, double thick, Vary vary)
    {
        var (one, other) = (new List<(double, double)>(), new List<(double, double)>());
        for (var i = 0; i < crack.Count; i++)
        {
            var (before, after) = (crack[Math.Max(0, i - 1)], crack[Math.Min(crack.Count - 1, i + 1)]);
            var (dx, dy) = (after.X - before.X, after.Y - before.Y);
            var length = Math.Max(0.1, Math.Sqrt(dx * dx + dy * dy));
            var half = thick / 2 * Math.Pow(Math.Sin(Math.PI * i / (crack.Count - 1.0)), 0.5) * (0.6 + 0.8 * vary.Next()) + 0.3;
            one.Add((crack[i].X + dy / length * half, crack[i].Y - dx / length * half));
            other.Add((crack[i].X - dy / length * half, crack[i].Y + dx / length * half));
        }
        other.Reverse();
        return Smooth([.. one, .. other]);
    }

    /// <summary>Clay under the soil, in a lens with layers.</summary>
    private static Draw Pit(string clay, string shade) => (pen, s, vary) =>
    {
        var (w, t) = (s.W * (0.7 + 0.3 * s.Amount), 15 + 12 * s.Amount);
        var y = s.Top + t / 2 + 1;
        pen.Path(Lens(s.M, y, w, t, vary), clay, Ink, 1.2);
var marks = new StringBuilder();
        for (var i = 0; i < 9; i++)
        {
            var u = (i + 0.5) / 9 - 0.5;
            marks.Append($"M{N(s.M + u * w * 0.76)} {N(y + (vary.Next() - 0.5) * t * 0.62 * (1 - 1.4 * Math.Abs(u)))}h{N(4 + vary.Next() * 9)}");
        }
        pen.Line(marks.ToString(), shade, 1.5);
        return (s.M, y + t * 0.4);
    };

    /// <summary>A pit in a bog, cut in steps, with the bricks still standing in its wall. Pale lights stand over a bog where they burn.</summary>
    private static Draw Bog(string peat, string? lights) => (pen, s, vary) =>
    {
        var (w, t) = (s.W * (0.7 + 0.3 * s.Amount), 20 + 12 * s.Amount);
        var y = s.Top + t / 2 - 2;
        pen.Path(Lens(s.M, y, w, t * 1.1, vary), peat, Ink, 1.2);
        var (cuts, fibres) = (new StringBuilder(), new StringBuilder());
        for (var row = 0; row < 3; row++)
            for (var x = s.M - w * 0.24 + row * 4; x < s.M + w * 0.22; x += 12) cuts.Append(Box(x, y - t * 0.3 + row * 6.4, 10.4, 5));
        for (var i = 0; i < 9; i++) fibres.Append($"M{N(s.M - w * 0.38 + vary.Next() * w * 0.7)} {N(y - t * 0.3 + vary.Next() * t * 0.6)}q3 -2 6 0");
        pen.Line(fibres.ToString(), Mix(peat, "#c9a878", 0.35), 1);
        pen.Path(cuts.ToString(), Mix(peat, "#a5815c", 0.4), Mix(peat, "#000000", 0.4), 0.9);
        if (lights is not null)
        {
            var glow = Dot(s.M - w * 0.2, y - 2) + Dot(s.M + w * 0.08, y + t * 0.2) + Dot(s.M + w * 0.26, y - 4);
            pen.Line(glow, lights, 11, 0.45);
            pen.Line(glow, "#eafaff", 4);
        }
        return (s.M, y + t * 0.42);
    };

    /// <summary>A seam between the beds of the rock, in three tones.</summary>
    private static Draw Seam(string main, string light, string dark) => (pen, s, vary) =>
    {
        var (w, t) = (s.W * (0.8 + 0.2 * s.Amount), Math.Min(15 + 19 * s.Amount, s.High * 0.8));
        var y = s.Y + (vary.Next() - 0.5) * Math.Max(0, s.High - t) * 0.3;
        var l = s.M - w / 2;
        // The bed sways a little, and runs out at both ends.
        double Sway(double u) => 3.4 * Math.Sin(u * 6.3 + 0.6);
        double Half(double u) => t / 2 * Math.Pow(Math.Max(0, 1 - Math.Pow(Math.Abs(2 * u - 1), 6)), 0.6);
        var us = Enumerable.Range(0, 25).Select(i => i / 24.0).ToList();
        pen.Path(Smooth([.. us.Select(u => (l + w * u, y + Sway(u) - Half(u))), .. us.AsEnumerable().Reverse().Select(u => (l + w * u, y + Sway(u) + Half(u)))]), main, Ink, 1.3);
        foreach (var (at, color, width) in ((double, string, double)[])[(-0.26, light, 2.4), (-0.02, dark, 3), (0.24, light, 1.8)])
            pen.Line(Trace(x => y + Sway((x - l) / w) + t * at, l + w * (0.05 + vary.Next() * 0.05), l + w * (0.95 - vary.Next() * 0.05)), color, width * t / 24);
        var glints = new StringBuilder();
        for (var i = 0; i < 5 + w / 14; i++) glints.Append($"M{N(l + w * (0.08 + vary.Next() * 0.82))} {N(y + (vary.Next() - 0.5) * t * 0.6)}l3 -2.5");
        pen.Line(glints.ToString(), light, 1.4);
        return (s.M, y + t / 2 - 1);
    };

    /// <summary>A vein that slants through the rock and splits as it goes, in white quartz where it is one of those.</summary>
    private static Draw Lode(string ore, string glint, bool quartz) => (pen, s, vary) =>
    {
        var (w, h) = (Math.Min(s.W, 150) * s.Fill, Math.Min(s.High - 8, 40 + 36 * s.Amount));
        var side = vary.Next() < 0.5 ? -1 : 1;
        (double X, double Y) At(double u, double v) => (s.M + side * w * (u - 0.5), s.Y + h * (v - 0.5));
        var thick = 8 + 7 * s.Amount;
        var main = Crack(At(0, 0.02), At(1, 0.98), 3.4, vary);
        var cracks = new List<(List<(double X, double Y)> Line, double Thick)>
        {
            (main, thick),
            (Crack(main[2], At(0.78 + vary.Next() * 0.1, 0.24), 1.8, vary), thick * 0.55),
            (Crack(main[5], At(1.02, 0.56 + vary.Next() * 0.1), 1.4, vary), thick * 0.45),
            (Crack(At(0.04, 0.5 + vary.Next() * 0.1), At(0.5, 1), 1.8, vary), thick * 0.4),
        };
        var body = string.Concat(cracks.Select(c => Vein(c.Line, c.Thick, vary)));
        pen.Out($"<path d=\"{body}\" fill=\"{(quartz ? Quartz : ore)}\" stroke=\"{Ink}\" stroke-width=\"2.4\" paint-order=\"stroke\"/>");
        if (quartz) pen.Fill(string.Concat(cracks.Select(c => Vein(c.Line, c.Thick * 0.5, vary))), ore);
        var sparks = new StringBuilder();
        foreach (var (line, t) in cracks)
            foreach (var (x, y) in line.Skip(1).SkipLast(1)) sparks.Append(Dot(x + (vary.Next() - 0.5) * t * 0.5, y + (vary.Next() - 0.5) * t * 0.4));
        pen.Line(sparks.ToString(), glint, 2.4);
        return main[^2];
    };

    /// <summary>One heavy body of ore under a rusty rim.</summary>
    private static Draw Mass(string ore, string glint, string rust) => (pen, s, vary) =>
    {
        var (w, t) = (Math.Min(s.W, 130) * s.Fill, Math.Min(26 + 26 * s.Amount, s.High * 0.8));
        pen.Path(Lens(s.M, s.Y, w + 12, t + 10, vary), rust, Ink, 1.2);
        pen.Path(Lens(s.M, s.Y, w, t, vary), ore, rust, 1);
        var sparks = new StringBuilder();
        for (var i = 0; i < 12; i++) sparks.Append($"M{N(s.M + (vary.Next() - 0.5) * w * 0.6)} {N(s.Y + (vary.Next() - 0.5) * t * 0.6)}h2.6v2.6h-2.6z");
        pen.Fill(sparks.ToString(), glint);
        return (s.M, s.Y + t / 2 + 2);
    };

    /// <summary>Lumps that lie loose, or in nests, in the ground.</summary>
    private static Draw Lumps(string lump, string rim) => (pen, s, vary) =>
    {
        var count = 4 + (int)(9 * s.Amount * Math.Min(1, s.W / 80));
        var (w, h) = (Math.Min(s.W - 6, 120) * (0.7 + 0.3 * s.Amount), Math.Min(38, s.High * 0.7));
        var d = new StringBuilder();
        for (var i = 0; i < count; i++)
        {
            var (x, y, r) = (s.M + w * ((i + 0.5) / count - 0.5), s.Top + 9 + (i % 3 * 0.42 + vary.Next() * 0.16) * h, 5.5 + vary.Next() * 4);
            d.Append($"M{N(x - r)} {N(y)}q0 {N(-r * 0.9)} {N(r * 0.8)} {N(-r * 0.9)}q{N(r)} {N(-r * 0.1)} {N(r * 1.2)} {N(r * 0.8)}q{N(-r * 0.2)} {N(r * 0.8)} {N(-r)} {N(r * 0.8)}q{N(-r)} 0 {N(-r)} {N(-r * 0.7)}z");
        }
        pen.Path(d.ToString(), rim, Ink, 3.4);
        pen.Path(d.ToString(), lump, rim, 1.8);
        return (s.M, s.Top + 9 + h * 0.8);
    };

    /// <summary>A hollow in the rock lined with crystals.</summary>
    private static Draw Pocket(string crystal, string light, string hollow) => (pen, s, vary) =>
    {
        var r = Math.Min(Math.Min(s.W * 0.46, s.High * 0.46), 21 + 15 * s.Amount);
        var (x, y) = (s.M, s.Y);
        pen.Path(Cloud(x, y, r * 1.18, r), Mix(hollow, "#e6ddcf", 0.55), Ink, 1.3);
        pen.Path(Cloud(x, y, r * 0.98, r * 0.82), hollow, Ink, 0.8);
        var (bodies, ridges) = (new StringBuilder(), new StringBuilder());
        foreach (var (degrees, long_) in ((double, double)[])[(200, 0.6), (160, 0.66), (18, 0.6), (340, 0.62), (128, 0.8), (52, 0.76), (90, 1.02), (245, 0.5), (292, 0.52)])
        {
            var (sin, cos) = Math.SinCos(degrees * Math.PI / 180);
            var (fx, fy) = (x - cos * r * -0.86, y + sin * r * 0.7);
            // Each stands on the wall and points to the middle.
            var (dx, dy) = (-cos * 0.9, -sin);
            var (l, t) = (r * long_, r * 0.15);
            bodies.Append($"M{N(fx - dy * t)} {N(fy + dx * t)}l{N(dx * l * 0.7)} {N(dy * l * 0.7)}L{N(fx + dx * l)} {N(fy + dy * l)}L{N(fx + dy * t + dx * l * 0.7)} {N(fy - dx * t + dy * l * 0.7)}L{N(fx + dy * t)} {N(fy - dx * t)}z");
            ridges.Append($"M{N(fx)} {N(fy)}l{N(dx * l * 0.72)} {N(dy * l * 0.72)}");
        }
        pen.Path(bodies.ToString(), crystal, Ink, 0.9);
        pen.Line(ridges.ToString(), light, 1.5);
        return (x, y + r * 0.95);
    };

    /// <summary>Bright stones strewn in the rock, in two colors.</summary>
    private static Draw Gems(string first, string second) => (pen, s, vary) =>
    {
        var count = 3 + (int)(5 * s.Amount);
        var (w, h) = (Math.Min(s.W - 14, 112), Math.Min(s.High - 24, 50));
        var low = (X: s.M, Y: 0.0);
        for (var i = 0; i < count; i++)
        {
            var (x, y, r) = (s.M + w * ((i + 0.5) / count - 0.5), s.Y + h * ((i * 2 % 5) / 4.0 - 0.5), Math.Min(7.5 + vary.Next() * 3.5, s.W * 0.16));
            var color = i % 3 == 1 ? second : first;
            pen.Path($"M{N(x - r)} {N(y - r * 0.2)}l{N(r * 0.5)} {N(-r * 0.6)}h{N(r)}l{N(r * 0.5)} {N(r * 0.6)}L{N(x)} {N(y + r)}z", color, Paper, 4);
            pen.Path($"M{N(x - r)} {N(y - r * 0.2)}l{N(r * 0.5)} {N(-r * 0.6)}h{N(r)}l{N(r * 0.5)} {N(r * 0.6)}L{N(x)} {N(y + r)}z", color, Ink, 1.3);
            pen.Line($"M{N(x - r * 0.9)} {N(y - r * 0.2)}h{N(r * 1.8)}M{N(x - r * 0.3)} {N(y - r * 0.2)}L{N(x)} {N(y + r * 0.8)}L{N(x + r * 0.3)} {N(y - r * 0.2)}", Mix(color, "#ffffff", 0.55), 1);
            if (y + r > low.Y) low = (x, y + r);
        }
        return low;
    };

    private static Draw Cubes(string ore, string light) => (pen, s, vary) =>
    {
        var count = 5 + (int)(6 * s.Amount);
        var (w, h) = (Math.Min(s.W - 14, 86), Math.Min(s.High - 14, 46));
        pen.Path(Lens(s.M, s.Y, w + 14, h * 1.1, vary), Quartz, Ink, 1.1);
        for (var i = 0; i < count; i++)
        {
            var (u, a) = ((i + 0.5) / count - 0.5, 8 + vary.Next() * 4);
            var (x, y) = (s.M + w * 0.84 * u - a / 2, s.Y + h * 0.5 * (i * 2 % 5 / 4.0 - 0.5) * (1 - 2 * Math.Abs(u) * 0.6) - a / 2);
            pen.Path(Box(x, y, a, a), ore, Ink, 1);
            pen.Path($"M{N(x)} {N(y)}l3 -3h{N(a)}l-3 3z", light, Ink, 0.9);
            pen.Path($"M{N(x + a)} {N(y)}l3 -3v{N(a)}l-3 3z", Mix(ore, Ink, 0.35), Ink, 0.9);
        }
        return (s.M, s.Y + h * 0.5);
    };

    private enum Face { Plain, Speckled, Veined, Lined }

    /// <summary>A body of good stone in the rock, cut into blocks from one side, with the first of them already gone.</summary>
    private static Draw Quarry(string stone, Face face) => (pen, s, vary) =>
    {
        const double bw = 22, bh = 13;
        var (w, h) = (s.W * (0.6 + 0.4 * s.Amount), Math.Min(s.High - 6, 48 + 30 * s.Amount));
        pen.Path(Lens(s.M, s.Y, w, h, vary), Mix(stone, Ink, 0.16), Ink, 1.3);
        var (rows, across) = (Math.Max(2, (int)(h * 0.78 / bh)), Math.Max(1, (int)(w * 0.76 / bw)));
        var (l, t) = (s.M - (across * bw + bw / 2) / 2, s.Y - rows * bh / 2);
        var (blocks, marks) = (new StringBuilder(), new StringBuilder());
        for (var row = 0; row < rows; row++)
            for (var i = 0; i < across; i++)
            {
                if (across > 2 && i >= across - rows + row + 1) continue;
                var (x, y) = (l + i * bw + row % 2 * bw / 2, t + row * bh);
                blocks.Append(Box(x, y, bw, bh));
                if (face == Face.Speckled) for (var n = 0; n < 6; n++) marks.Append(Dot(x + 3 + vary.Next() * 16, y + 3 + vary.Next() * 7));
                if (face == Face.Veined && vary.Next() < 0.8) marks.Append($"M{N(x + 2)} {N(y + 3 + vary.Next() * 7)}q6 {N(vary.Next() * 6 - 3)} 10 1t8 -2");
                if (face == Face.Lined) marks.Append($"M{N(x + 2)} {N(y + 4.5)}h{N(8 + vary.Next() * 9)}M{N(x + 6)} {N(y + 9)}h{N(6 + vary.Next() * 7)}");
            }
        pen.Path(blocks.ToString(), stone, Ink, 1.1);
        if (marks.Length > 0) pen.Line(marks.ToString(), Mix(stone, Ink, face == Face.Speckled ? 0.55 : 0.3), face == Face.Speckled ? 1.8 : 1);
        return (s.M, s.Y + h / 2);
    };

    private static (double X, double Y) Slates(Pen pen, Spot s, Vary vary)
    {
        var (w, count) = (Math.Min(s.W - 10, 110) * s.Fill, 6 + (int)(4 * s.Amount));
        var t = s.Y - count * 2.2 - 4;
        for (var i = 0; i < count; i++)
        {
            var (x, y, l) = (s.M - w / 2 + vary.Next() * 9, t + i * 5, w - 4 - vary.Next() * 14);
            pen.Path($"M{N(x)} {N(y + 4)}l5 -4h{N(l)}l-4 5.4h{N(-l)}z", i % 2 == 0 ? "#66717e" : "#7d8894", Ink, 1);
        }
        return (s.M, t + count * 5);
    }

    /// <summary>The columns of old lava, broken off at different heights.</summary>
    private static (double X, double Y) Prisms(Pen pen, Spot s, Vary vary)
    {
        var count = Math.Clamp((int)(Math.Min(s.W, 120) * s.Fill / 13), 3, 9);
        var h = Math.Min(s.High * 0.75, 58);
        var foot = s.Y + h / 2;
        for (var i = 0; i < count; i++)
        {
            var (x, t) = (s.M + (i - count / 2.0) * 13, foot - h * (0.62 + vary.Next() * 0.38));
            pen.Path($"M{N(x)} {N(t)}l3 -3.4h7l3 3.4V{N(foot)}h-13z", "#6d7076", Ink, 1.1);
            pen.Path($"M{N(x)} {N(t)}l3 -3.4h7l3 3.4l-3 3h-7z", "#a0a4a9", Ink, 0.8);
            pen.Line($"M{N(x + 3.4)} {N(t + 4)}V{N(foot - 2)}", "#8e9297", 1.4);
        }
        return (s.M, foot);
    }

    /// <summary>Rounded stones in a heap: field stones, jade, or pumice full of holes.</summary>
    private static Draw Rubble(string stone, string mark, bool holes) => (pen, s, vary) =>
    {
        var count = 5 + (int)(6 * s.Amount);
        var w = Math.Min(s.W - 16, 110) * s.Fill;
        var dots = new StringBuilder();
        var y0 = s.Top + Math.Min(16, s.High * 0.3);
        for (var i = 0; i < count; i++)
        {
            var row = i % 3;
            var (x, y, r) = (s.M + w * ((i + 0.5) / count - 0.5), y0 + row * 11 + vary.Next() * 3, 7.5 + vary.Next() * 4);
            pen.Path(Oval(x, y, r * 1.12, r * 0.86), i % 2 == 0 ? stone : Mix(stone, mark, 0.35), Ink, 1.2);
            if (holes) dots.Append(Dot(x - r * 0.5, y - 1) + Dot(x + r * 0.2, y + r * 0.3) + Dot(x + r * 0.4, y - r * 0.4) + Dot(x - r * 0.1, y - r * 0.4));
            else dots.Append($"M{N(x - r * 0.6)} {N(y - r * 0.3)}q{N(r * 0.4)} {N(-r * 0.4)} {N(r * 0.9)} {N(-r * 0.2)}");
        }
        pen.Line(dots.ToString(), holes ? mark : Mix(stone, "#ffffff", 0.5), holes ? 2.3 : 1.5);
        return (s.M, y0 + 30);
    };

    private static (double X, double Y) Shards(Pen pen, Spot s, Vary vary)
    {
        var (count, w) = (4 + (int)(4 * s.Amount), Math.Min(s.W - 14, 96) * s.Fill);
        for (var i = 0; i < count; i++)
        {
            var (x, y, h) = (s.M + w * ((i + 0.5) / count - 0.5), s.Y + (i % 2 == 0 ? 3 : -5), 13 + vary.Next() * 9);
            pen.Path($"M{N(x - 8)} {N(y + h * 0.4)}L{N(x - 3)} {N(y - h)}L{N(x + 6)} {N(y - h * 0.4)}L{N(x + 8)} {N(y + h * 0.6)}z", "#1f1d24", "#c9c3cf", 1.1);
            pen.Path($"M{N(x - 4)} {N(y)}q3 {N(-h * 0.5)} 6 {N(-h * 0.3)}q-3 3 -3 {N(h * 0.4)}z", "#6b6780", "none", 0);
        }
        return (s.M, s.Y + 14);
    }

    private static (double X, double Y) Millstones(Pen pen, Spot s, Vary vary)
    {
        var count = Math.Clamp((int)(Math.Min(s.W, 130) * s.Fill / 32), 1, 4);
        for (var i = 0; i < count; i++)
        {
            var (x, y, r) = (s.M + (i - (count - 1) / 2.0) * 31, s.Y + (i % 2 == 0 ? 2 : -4), 15);
            pen.Path(Oval(x, y, r, r), "#b5a68e", Ink, 1.3);
            var grooves = new StringBuilder();
            for (var a = 0; a < 8; a++) { var (sin, cos) = Math.SinCos(a * Math.PI / 4 + 0.2); grooves.Append($"M{N(x + cos * 5.5)} {N(y + sin * 5.5)}L{N(x + cos * 12.6)} {N(y + sin * 12.6)}"); }
            pen.Line(grooves.ToString(), "#7d6f5a", 1.4);
            pen.Path(Oval(x, y, 3.6, 3.6), "#4b4238", Ink, 1);
        }
        return (s.M, s.Y + 16);
    }

    /// <summary>Nodules, black inside a white rind, in rows along the bed.</summary>
    private static (double X, double Y) Flints(Pen pen, Spot s, Vary vary)
    {
        var (count, w) = (5 + (int)(6 * s.Amount), Math.Min(s.W - 14, 120) * s.Fill);
        var d = new StringBuilder();
        for (var i = 0; i < count; i++)
        {
            var (x, y, r) = (s.M + w * ((i + 0.5) / count - 0.5), s.Y + (i % 3 - 1) * 15, 6 + vary.Next() * 3);
            d.Append($"M{N(x - r)} {N(y)}q{N(r * 0.1)} {N(-r)} {N(r * 0.8)} {N(-r * 0.6)}q{N(r * 0.8)} {N(-r * 0.5)} {N(r * 1.3)} {N(r * 0.5)}q{N(r * 0.1)} {N(r)} {N(-r * 0.9)} {N(r * 0.8)}q{N(-r * 1.1)} {N(r * 0.4)} {N(-r * 1.2)} {N(-r * 0.7)}z");
        }
        pen.Path(d.ToString(), Ink, Ink, 5.6);
        pen.Path(d.ToString(), "#3f4248", "#fdfbf4", 3.2);
        return (s.M, s.Y + 21);
    }

    /// <summary>Oil or brine that wells up from a pocket in the rock to a pool.</summary>
    private static Draw Seep(string liquid, string light, bool bubbles) => (pen, s, vary) =>
    {
        var w = Math.Min(s.W - 8, 92) * s.Fill;
        var (top, y) = (s.G(s.M), s.Top + s.High * 0.62);
        pen.Path($"M{N(s.M - 3)} {N(top)}q5 {N((y - top) * 0.3)} -1 {N((y - top) * 0.55)}t1 {N((y - top) * 0.45)}h7q-5 {N(-(y - top) * 0.25)} 0 {N(-(y - top) * 0.5)}t0 {N(-(y - top) * 0.5)}z", liquid, Ink, 1.1);
        pen.Path(Lens(s.M, y, w, 15 + 12 * s.Amount, vary), liquid, Ink, 1.2);
        pen.Path(Oval(s.M, top + 1, w * 0.3, 4), liquid, Ink, 1.1);
        pen.Line($"M{N(s.M - w * 0.16)} {N(top)}q{N(w * 0.1)} -2 {N(w * 0.2)} 0M{N(s.M - w * 0.26)} {N(y - 2)}q{N(w * 0.2)} -4 {N(w * 0.4)} -1", light, 1.6);
        if (bubbles) pen.Line(Dot(s.M - 4, top - 5) + Dot(s.M + 3, top - 9) + Dot(s.M + 7, top - 4), "#f3fafa", 3);
        return (s.M, y + 6 + 5 * s.Amount);
    };

    /// <summary>A cave with something of worth on its floor: a white crust, or fungi that glow.</summary>
    private static Draw Hollow(string color, bool fungi) => (pen, s, vary) =>
    {
        var (w, h) = (Math.Min(s.W - 4, 130), Math.Min(s.High - 4, 62));
        Cave(pen, s.M, s.Y, w, h, false);
        var floor = s.Y + h * 0.42;
        if (fungi)
            foreach (var (u, high) in ((double, double)[])[(-0.24, 14), (-0.1, 21), (0.06, 16), (0.2, 23), (0.33, 12)]) Mushroom(pen, s.M + w * u * 0.95, floor, Math.Min(high, h * 0.42), color, "#d6e6d6", color);
        else
        {
            pen.Path($"M{N(s.M - w * 0.34)} {N(floor + 1)}q{N(w * 0.08)} -9 {N(w * 0.18)} -5q{N(w * 0.1)} -10 {N(w * 0.22)} -3q{N(w * 0.12)} -6 {N(w * 0.24)} 8z", color, Ink, 0.9);
            pen.Line($"M{N(s.M - w * 0.42)} {N(s.Y)}q-1 5 1 10M{N(s.M + w * 0.42)} {N(s.Y - 4)}q2 6 0 12", color, 3.4);
        }
        return (s.M, s.Y + h / 2);
    };

    /// <summary>The bones of a dragon: the skull, the spine and the ribs.</summary>
    private static (double X, double Y) Bones(Pen pen, Spot s, Vary vary)
    {
        var w = Math.Min(Math.Min(s.W - 6, 150) * (0.8 + 0.2 * s.Amount) / 100, s.High * 0.95 / 52);
        pen.Open($"translate({N(s.M)} {N(s.Y)})scale({N3(w)})");
        var ribs = new StringBuilder();
        for (var i = 0; i < 6; i++) ribs.Append($"M{-14 + i * 9} -9q8 {N(12 + 6 * Math.Sin(i * 0.6))} 0 {N(24 + 6 * Math.Sin(i * 0.6))}");
        var spine = "M-24 -10Q8 -18 36 -4T50 10";
        pen.Line(ribs.ToString(), Ink, 4.4); pen.Line(spine, Ink, 6.6);
        pen.Line(ribs.ToString(), Bone, 2.6); pen.Line(spine, Bone, 4.8);
        pen.Line("M-16 -13v3M-6 -14v3M4 -15v3M14 -14v3M24 -11v3", "#a5977a", 1.4);
        pen.Path("M-24 -18q8 2 6 11q-6 5 -14 4l-15 5l-1 -6l14 -7l-2 -6l6 3z", Bone, Ink, 1.2);
        pen.Path(Oval(-28, -10, 2, 1.8), Ink, Ink, 0.4);
        pen.Line("M-45 1l2 3M-40 -1l2 3M-35 -2l2 3", Ink, 1.6);
        pen.Close();
        return (s.M + 6 * w, s.Y + 20 * w);
    }

    // ───────────────────────── The labels ─────────────────────────

    /// <summary>The label of a resource, and the point of its drawing that the line leads to.</summary>
    private sealed record Label(Find Find, (double X, double Y) At);

    /// <summary>The name on a label, in one line, or in two where it is long.</summary>
    private static string[] LinesOf(string name)
    {
        if (name.Length < 13) return [name];
        var best = -1;
        for (var i = 0; i < name.Length; i++)
            if (name[i] is ' ' && (best < 0 || Math.Max(i, name.Length - i) < Math.Max(best, name.Length - best))) best = i;
        return best < 0 ? [name] : [name[..best], name[(best + 1)..]];
    }

    private const double LetterSize = 13, IconSize = 27;

    /// <summary>
    /// How wide a text is at most, in units: the widths of the letters of the plain fonts of the
    /// systems, with some room, since the server does not know which font the page is read in.
    /// </summary>
    private static double WidthOf(string text) => LetterSize * 1.12 * text.Sum(c => c switch
    {
        'i' or 'j' or 'l' or '\'' or ',' or '.' or '’' => 0.25,
        ' ' or 'f' or 'r' or 't' or 'I' or '-' or '(' or ')' => 0.35,
        'c' or 's' or 'v' or 'x' or 'y' or 'z' or 'k' => 0.49,
        'm' or 'w' or 'M' or 'W' or '&' or '@' => 0.89,
        >= 'A' and <= 'Z' => 0.69,
        _ => 0.59,
    });

    private static double WidthOf(Find find) => IconSize + 14 + LinesOf(find.Name).Max(WidthOf);

    /// <summary>The room a row of labels keeps free between two of them, for the lines that come down from the rows behind.</summary>
    private const double Gap = 13;

    /// <summary>The fewest rows the labels fit in, when they take turns in the rows from left to right.</summary>
    private static int RowsFor(List<Find> finds)
    {
        if (finds.Count == 0) return 0;
        for (var rows = 1; ; rows++)
            if (Enumerable.Range(0, rows).All(row => finds.Where((_, i) => i % rows == row).Sum(f => WidthOf(f) + Gap) - Gap <= Width - 2 * Edge)) return rows;
    }

    /// <summary>
    /// The labels in their rows, each as near to its thing as the others let it. The first row is the
    /// one next to the drawings; the line of a label further away runs through the gaps of the rows
    /// between, so that no line crosses a label or another line.
    /// </summary>
    private static void Labels(Pen pen, IReadOnlyList<Label> labels, int rows, double near, int side)
    {
        if (labels.Count == 0) return;
        var width = labels.Select(l => WidthOf(l.Find)).ToArray();
        var left = new double[labels.Count];
        for (var row = 0; row < rows; row++) Settle(labels, width, left, row, rows);

        // The edge of a row that looks at the drawings, and the one that looks away from them.
        double Front(int row) => near + side * row * RowStep;
        double Rear(int row) => Front(row) + side * LabelHeight;
        for (var k = 0; k < labels.Count; k++)
        {
            var at = labels[k].At;
            var line = new List<(double X, double Y)>();
            for (var row = k % rows - 1; row >= 0; row--)
            {
                var before = Enumerable.Range(0, k).LastOrDefault(i => i % rows == row, -1);
                var after = Enumerable.Range(k, labels.Count - k).FirstOrDefault(i => i % rows == row, -1);
                var (from, to) = (before < 0 ? 1 : left[before] + width[before], after < 0 ? Width - 1 : left[after]);
                // The lines that share a gap keep the order of their things.
                var sharing = Enumerable.Range(before + 1, (after < 0 ? labels.Count : after) - before - 1).Where(i => i % rows > row).ToList();
                var place = sharing.IndexOf(k);
                var room = Math.Min(4, (to - from) / (sharing.Count + 1));
                var x = Math.Clamp(at.X, from + room * (place + 1), Math.Max(from + room * (place + 1), to - room * (sharing.Count - place)));
                line.Add((x, Rear(row)));
                line.Add((x, Front(row)));
            }
            var start = Math.Clamp(line.Count > 0 ? line[0].X : at.X, left[k] + 7, left[k] + width[k] - 7);
            line.Insert(0, (start, Front(k % rows)));
            line.Add(at);
            Write(pen, labels[k].Find, left[k], side < 0 ? Rear(k % rows) : Front(k % rows), width[k], line);
        }
    }

    /// <summary>Places the labels of one row: beside each other, none outside the picture, each near its thing.</summary>
    private static void Settle(IReadOnlyList<Label> labels, double[] width, double[] left, int row, int rows)
    {
        var mine = Enumerable.Range(0, labels.Count).Where(i => i % rows == row).ToList();
        var (a, b) = (new double[mine.Count], new double[mine.Count]);
        double Wish(int n) => labels[mine[n]].At.X - width[mine[n]] / 2;
        // From the left as near as the ones before allow, and from the right as near as those behind do.
        // Both keep all the gaps, so the middle between them does too.
        for (var n = 0; n < mine.Count; n++) a[n] = Math.Max(Wish(n), n == 0 ? Edge : a[n - 1] + width[mine[n - 1]] + Gap);
        for (var n = mine.Count - 1; n >= 0; n--) a[n] = Math.Min(a[n], (n == mine.Count - 1 ? Width - Edge : a[n + 1] - Gap) - width[mine[n]]);
        for (var n = mine.Count - 1; n >= 0; n--) b[n] = Math.Min(Wish(n), (n == mine.Count - 1 ? Width - Edge : b[n + 1] - Gap) - width[mine[n]]);
        for (var n = 0; n < mine.Count; n++) b[n] = Math.Max(b[n], n == 0 ? Edge : b[n - 1] + width[mine[n - 1]] + Gap);
        for (var n = 0; n < mine.Count; n++) left[mine[n]] = (a[n] + b[n]) / 2;
    }

    private static void Write(Pen pen, Find find, double x, double y, double w, List<(double X, double Y)> line)
    {
        pen.Out("<g class=\"lab\">");
        var d = "M" + string.Join("L", line.Select(p => $"{N(p.X)} {N(p.Y)}"));
        // Light under dark, so that the line is seen on the black rock as well as on the pale.
        pen.Line(d, Paper, 2.8, 0.75);
        pen.Line(d, Ink, 1.1);
        pen.Path(Oval(line[^1].X, line[^1].Y, 2.2, 2.2), Ink, Paper, 0.9);
        pen.Out($"<rect x=\"{N(x)}\" y=\"{N(y)}\" width=\"{N(w)}\" height=\"{N(LabelHeight)}\" rx=\"2\" fill=\"{Paper}\" stroke=\"{Ink}\" stroke-width=\"1\"/>");
        pen.Out(IconOf(find.Resource, x + 3, y + (LabelHeight - IconSize) / 2));
        var lines = LinesOf(find.Name);
        for (var i = 0; i < lines.Length; i++) pen.Text(x + IconSize + 7, y + (lines.Length == 1 ? 20.6 : 13.6 + i * 13.4), lines[i], LetterSize, Ink, null);
        pen.Out("</g>");
    }

    /// <summary>The icon of a resource at a place in the drawing. A resource without an icon has none, and keeps its name.</summary>
    private static string IconOf(Resource resource, double x, double y)
    {
        string svg;
        try { svg = IconSet.Svg(resource); }
        catch (InvalidOperationException) { return ""; }
        var title = (From: svg.IndexOf("<title>", StringComparison.Ordinal), To: svg.IndexOf("</title>", StringComparison.Ordinal));
        if (title.From >= 0 && title.To > title.From) svg = svg.Remove(title.From, title.To + 8 - title.From);
        return svg.Replace(" xmlns=\"http://www.w3.org/2000/svg\"", "")
            .Replace("width=\"32\" height=\"32\"", $"x=\"{N(x)}\" y=\"{N(y)}\" width=\"{N(IconSize)}\" height=\"{N(IconSize)}\" color=\"{Ink}\"")
            .Replace("\r", "").Replace("\n", "").Replace("  ", "");
    }

    // ───────────────────────── The drawing ─────────────────────────

    private static string N(double value) => Math.Round(value, 1).ToString(CultureInfo.InvariantCulture);
    private static string N3(double value) => Math.Round(value, 3).ToString(CultureInfo.InvariantCulture);

    /// <summary>A dot of a line with round ends: as wide as the line.</summary>
    private static string Dot(double x, double y) => $"M{N(x)} {N(y)}h.01";
    private static string Box(double x, double y, double w, double h) => $"M{N(x)} {N(y)}h{N(w)}v{N(h)}h{N(-w)}z";
    private static string Oval(double x, double y, double rx, double ry) =>
        $"M{N(x - rx)} {N(y)}a{N(rx)} {N(ry)} 0 1 1 {N(2 * rx)} 0a{N(rx)} {N(ry)} 0 1 1 {N(-2 * rx)} 0z";

    /// <summary>A limb with round ends, thicker at one of them. It is wound the same way as <see cref="Oval"/>.</summary>
    private static string Limb(double x1, double y1, double x2, double y2, double r1, double r2)
    {
        var length = Math.Max(0.01, Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1)));
        var (nx, ny) = ((y2 - y1) / length, -(x2 - x1) / length);
        return $"M{N(x1 + nx * r1)} {N(y1 + ny * r1)}L{N(x2 + nx * r2)} {N(y2 + ny * r2)}A{N(r2)} {N(r2)} 0 0 1 {N(x2 - nx * r2)} {N(y2 - ny * r2)}L{N(x1 - nx * r1)} {N(y1 - ny * r1)}A{N(r1)} {N(r1)} 0 0 1 {N(x1 + nx * r1)} {N(y1 + ny * r1)}z";
    }

    /// <summary>A color moved some of the way to another.</summary>
    private static string Mix(string color, string to, double share)
    {
        int At(string hex, int i) => int.Parse(hex.AsSpan(1 + i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        int Part(int i) => (int)Math.Round(At(color, i) * (1 - share) + At(to, i) * share);
        return $"#{Part(0):x2}{Part(1):x2}{Part(2):x2}";
    }

    private static string Svg(Pen pen, double height) =>
        $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {Width} {N(height)}\" stroke-linejoin=\"round\" stroke-linecap=\"round\" aria-hidden=\"true\">{pen}</svg>";

    /// <summary>Writes the elements of a drawing.</summary>
    private sealed class Pen
    {
        private readonly StringBuilder _out = new();

        public void Path(string d, string fill, string stroke = Ink, double width = 1.2) =>
            _out.Append($"<path d=\"{d}\" fill=\"{fill}\" stroke=\"{stroke}\" stroke-width=\"{N(width)}\"/>");
        public void Fill(string d, string fill, double opacity = 1) =>
            _out.Append($"<path d=\"{d}\" fill=\"{fill}\"{(opacity < 1 ? $" opacity=\"{N3(opacity)}\"" : "")}/>");
        public void Line(string d, string stroke, double width, double opacity = 1) =>
            _out.Append($"<path d=\"{d}\" fill=\"none\" stroke=\"{stroke}\" stroke-width=\"{N(width)}\"{(opacity < 1 ? $" opacity=\"{N3(opacity)}\"" : "")}/>");
        public void Text(double x, double y, string text, double size, string color, string? anchor) =>
            _out.Append($"<text x=\"{N(x)}\" y=\"{N(y)}\" font-size=\"{N(size)}\" fill=\"{color}\" font-family=\"system-ui, 'Segoe UI', sans-serif\"{(anchor is null ? "" : $" text-anchor=\"{anchor}\"")}>{System.Security.SecurityElement.Escape(text)}</text>");
        public void Open(string transform) => _out.Append($"<g transform=\"{transform}\">");
        public void Close() => _out.Append("</g>");
        public void Out(string raw) => _out.Append(raw);
        public override string ToString() => _out.ToString();
    }

    /// <summary>The numbers a drawing varies by, from 0 to 1: the same for the same hamlet.</summary>
    private sealed class Vary(int i, int j)
    {
        private uint _state = unchecked((uint)i * 73856093u ^ (uint)j * 19349663u ^ 0x6c07a1u) | 1u;

        public double Next()
        {
            _state ^= _state << 13;
            _state ^= _state >> 17;
            _state ^= _state << 5;
            return _state / 4294967296.0;
        }
    }
}
