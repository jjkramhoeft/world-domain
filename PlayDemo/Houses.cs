using model;

namespace PlayDemo;

/// <summary>A house to draw: the width and the height of its walls, the color of its race, the wealth of its household from 0 to 4, and which of the variants of the kind it is.</summary>
internal sealed record Lot(double W, double H, string Color, int Wealth, int Variant)
{
    /// <summary>The floors the walls hold.</summary>
    public int Floors => Wealth >= 4 ? 2 : Wealth == 3 && Variant % 2 == 0 ? 2 : 1;

    /// <summary>Which side the smaller huts of a round house stand on: 1 as they are written, −1 on the other.</summary>
    public int Flip => Variant >= 2 ? -1 : 1;
}

/// <summary>
/// The house of every race (docs/plans/skyline-and-way-rose.md), after its way of life in
/// docs/races-basis.md. The notes do not say how Rainkeepers, Gnomes, Swiftborn, Flinchless and
/// Twofold build: those five are made up. Each house has the color of its race on its roof, or on its
/// cloth and its painted parts where the roof is turf, straw, felt or snow. A richer household has a
/// larger house with more to it: a second floor, a wing, another hut, ornament.
/// </summary>
internal static class Houses
{
    public const int Variants = 4;

    /// <summary>The width and the height of the walls by the wealth of the household, the poorest first.</summary>
    private static readonly (double W, double H)[] Sizes = [(25, 11), (30, 12.5), (36, 14.5), (43, 19), (51, 26)];

    /// <summary>How far a variant of a house is turned: some show their right side, some their left.</summary>
    private static readonly double[] Yaws = [30, -34, 42, -23];

    /// <summary>What a variant makes of the width and the height of the walls: broad and low, or narrow and tall. Small beside a step of wealth.</summary>
    private static readonly (double W, double H)[] Builds = [(1, 1), (1.03, 0.97), (1.07, 0.88), (0.93, 1.13)];

    /// <summary>How the color of the race has aged on a variant: as it is, dark with damp, bleached by the sun, brown with dust.</summary>
    private static readonly (string Toward, double By)[] Ages = [("#ffffff", 0), ("#2e2a3a", 0.13), ("#ead9b2", 0.2), ("#7a5a3a", 0.17)];

    /// <summary>The races with no room in the yard for a washing line or a well: they build over water, on snow, in a tree or around a court, or have poles of their own there.</summary>
    private static readonly HashSet<Race> FullYards = [Race.Hoarkin, Race.Shoalfolk, Race.Boughwalkers, Race.Bitterbloods, Race.Noonfolk, Race.Swiftborn];

    private static readonly IReadOnlyDictionary<Race, Action<HouseModel, Lot>> Kinds = new Dictionary<Race, Action<HouseModel, Lot>>
    {
        [Race.Northmen] = Longhouse,
        [Race.Midlanders] = HalfTimbered,
        [Race.SaltroadFolk] = MudBrick,
        [Race.Sunlanders] = RoundHuts,
        [Race.GrassRiders] = FeltTent,
        [Race.Rainkeepers] = Tiered,
        [Race.CanalFolk] = SweptEaves,
        [Race.Elf] = Grown,
        [Race.Dwarf] = StoneGate,
        [Race.Halfling] = Burrow,
        [Race.Gnome] = Workshop,
        [Race.Orc] = HideTent,
        [Race.Hoarkin] = SnowHouse,
        [Race.Hearthbloods] = LowHall,
        [Race.Widegaze] = SlitHouse,
        [Race.Amberbloods] = AFrame,
        [Race.Brinefolk] = SaltBlock,
        [Race.Duskreaders] = WrittenWalls,
        [Race.Noonfolk] = OpenYard,
        [Race.Boughwalkers] = Hanging,
        [Race.Shoalfolk] = Posts,
        [Race.Swiftborn] = Festive,
        [Race.Flinchless] = Vaulted,
        [Race.Lanternkin] = LampTower,
        [Race.Stillfaces] = Close,
        [Race.Twofold] = Paired,
        [Race.Bitterbloods] = SwampHut,
        [Race.Catfolk] = Ledges,
    };

    public static HouseModel Build(Race race, string color, int wealth, int variant)
    {
        var (w, h) = Sizes[wealth];
        (w, h) = (w * Builds[variant].W, h * Builds[variant].H);
        var model = new HouseModel(Yaws[variant], race.Index * 97 + wealth * 11 + variant + 1) { Swapped = variant >= 2 };
        Kinds[race](model, new Lot(w, h, Skyline.Hex(color, Ages[variant].Toward, Ages[variant].By), wealth, variant));
        if (FullYards.Contains(race)) return model;
        // In front of the end of the house whose side is not seen.
        var x = -model.Turn * w;
        if (variant == 2) model.Washing(x * 0.34, -w * 0.66, [Cream, color, "#f4ecd8", "#8fa9b5"]);
        if (variant == 3) model.Well(x * 0.52, -w * 0.58, Skyline.Hex(color, "#6e4f34", 0.5));
        return model;
    }

    private const string Earth = "#8a7350", Cream = "#efe3c8", Straw = "#d2ab5a", Sand = "#d9b27c", Grey = "#a29c90";

    // ───────────────────────── The human races ─────────────────────────

    /// <summary>A long hall of logs under turf, with painted gables whose boards cross, and shields along the wall of a rich one.</summary>
    private static void Longhouse(HouseModel m, Lot a)
    {
        m.Yard(Earth, a.W * 0.78, a.W * 0.52);
        double w = a.W * 1.16, d = a.W * 0.62, h = a.H * 0.78, rise = a.W * 0.36, over = 3;
        var b = Block.Centred(w, d, h);
        m.At(0, 0);
        m.Walls(new(b.X - 1, b.Y - 1, 0, b.W + 2, b.D + 2, 2.4), Stuff.Stone, Grey);
        var (front, side) = m.Gabled(b with { Z = 2.4 }, false, rise, over, Stuff.Turf, m.Pick("#7c9a4e", "#87a055", "#70904b"), Stuff.Planks, m.Pick("#94683f", "#85603d", "#a07448"), a.Color, 2.2);
        // The gable is painted, with a band of carving.
        m.Fill(side, a.Color, 0, (0, b.H), (side.W, b.H), (side.W / 2, b.H + rise));
        m.Box(side, 0, b.H - 1, side.W, 1.6, HouseModel.Gold, -0.1);
        m.Fill(side, HouseModel.Gold, 0.1, (side.W / 2 - 2.4, b.H + rise * 0.36), (side.W / 2, b.H + rise * 0.2), (side.W / 2 + 2.4, b.H + rise * 0.36), (side.W / 2, b.H + rise * 0.56));
        m.Door(side, side.W / 2, 5.6, Math.Min(8.4, b.H - 1), Head.Round, a.Color, "#5b4029");
        if (a.Wealth >= 1) for (var i = 0; i < 1 + a.Wealth; i++) m.Window(front, (i + 0.5) * w / (1 + a.Wealth), b.H * 0.42, 2.6, 2.8, Head.Flat, "#5b4029", null, i % 2 == 0);
        if (a.Wealth >= 3)
            for (var i = 0; i < 4 + a.Wealth; i++)
            {
                var u = (i + 0.5) * w / (4 + a.Wealth);
                Disc(m, front, u, 2.7, 2.2, "#4a3526");
                Disc(m, front, u, 2.7, 1.8, i % 2 == 0 ? a.Color : Cream);
                Disc(m, front, u, 2.7, 0.6, HouseModel.Gold);
            }
        // The boards of both gables run on past the ridge and cross.
        var top = b.H + 2.4 + rise;
        foreach (var x in (double[])[b.X - over, b.X + b.W + over])
            foreach (var y in (int[])[-1, 1])
                m.Pole(a.Color, 1.5, new(x, y * -2, top - 2), new(x, y * 3.4, top + 6.5));
        m.At(0, 0, 40).Chimney(-w * 0.18, 0, top - 2, top + 3.5, "#8b8378", Stuff.Stone, 4.4);
        m.Woodpile(-w * 0.2, -d / 2 - 5, 9);
        if (a.Variant % 2 == 0) m.Barrel(w * 0.3, -d / 2 - 5);
        if (a.Wealth >= 2) m.Bush(-w / 2 - 2, -d / 2 - 4, 3, HouseModel.Leaf);
    }

    /// <summary>A house with a timber frame under tiles, on a stone ground floor when it is rich, with a brick chimney.</summary>
    private static void HalfTimbered(HouseModel m, Lot a)
    {
        m.Yard(Earth, a.W * 0.7, a.W * 0.58);
        var plaster = m.Pick(Cream, "#f4ecd8", "#e6d0a3", "#ecd9b4");
        var beams = m.Pick("#5b4130", "#4b3629", "#6b4b33");
        var atFront = a.Variant is 0 or 3;
        double w = a.W, d = a.W * 0.76, rise = a.W * 0.52;
        var b = Block.Centred(w, d, a.H);
        var windows = new Openings(4, 5, Head.Flat, "#e9dcc0", m.Pick("#6e4f34", "#4d6a5b", "#7c3f35"), a.Wealth >= 2 ? m.Pick("#5d7a63", "#8c4a3c", "#46617c") : null);
        m.At(0, 0);
        if (a.Floors == 2)
        {
            var ground = Block.Centred(w - 3, d - 3, a.H * 0.48);
            var (f, s) = m.Walls(ground, Stuff.Stone, "#b8ad98");
            m.Facade(f, windows with { Shutter = null }, 1, 12, true);
            m.Facade(s, windows with { Shutter = null }, 1, 12, false);
            b = b with { Z = ground.H, H = a.H * 0.52 };
            var (front, side) = m.Gabled(b, atFront, rise, 3, Stuff.Tile, a.Color, Stuff.Plaster, plaster, beams);
            m.Box(m.Front(b), 0, -0.2, w, 1.2, beams, -0.3);
            Frame(front, side, b.H);
            m.Facade(front, windows with { Sill = 4 }, 1, 12, false);
            m.Facade(side, windows with { Sill = 4 }, 1, 12, false);
            Attic(front, side);
        }
        else
        {
            m.Walls(new(b.X - 0.6, b.Y - 0.6, 0, w + 1.2, d + 1.2, 2), Stuff.Stone, Grey);
            var (front, side) = m.Gabled(b with { Z = 1 }, atFront, rise, 3, a.Wealth == 0 ? Stuff.Shingle : Stuff.Tile, a.Color, Stuff.Plaster, plaster, beams);
            Frame(front, side, b.H);
            m.Facade(front, windows, 1, 12, true);
            m.Facade(side, windows, 1, 12, false);
            Attic(front, side);
        }
        void Frame(Face front, Face side, double floor)
        {
            m.Timber(front, beams, floor, 1.4);
            m.Timber(side, beams, floor, 1.4);
        }
        void Attic(Face front, Face side)
        {
            var f = atFront ? front : side;
            if (a.Wealth >= 1) m.Window(f, f.W / 2, b.H + rise * 0.14, 3, 4, Head.Flat, "#e9dcc0", null, m.Next() < 0.6);
        }
        // The chimney stands on the slope that is seen.
        if (atFront) m.At(0, 0, 40).Chimney(m.Turn * w * 0.17, d * 0.16, b.Top + rise * 0.6, b.Top + rise + 5, "#a65f46");
        else m.At(0, 0, 40).Chimney(-w * 0.28, -d * 0.1, b.Top + rise * 0.74, b.Top + rise + 5, "#a65f46");
        if (a.Wealth >= 3) Dormer(m, a, b, atFront, rise, plaster, beams);
        Garden(m, a, w, d);
    }

    /// <summary>A small gable that looks out of the slope of a roof that can be seen.</summary>
    private static void Dormer(HouseModel m, Lot a, Block b, bool atFront, double rise, string wall, string beams)
    {
        if (atFront) return;
        foreach (var x in (double[])[0.02, 0.27])
        {
            m.At(b.W * x, 0, 42);
            var small = new Block(b.W * x - 3.6, b.Y + b.D * 0.13, b.Top + rise * 0.12, 7.2, 8, 5);
            var (front, _) = m.Gabled(small, true, 4.4, 1, Stuff.Tile, a.Color, Stuff.Plaster, wall, beams, 1);
            m.Window(front, 3.6, 1.6, 3.2, 3.6, Head.Flat, "#e9dcc0", null, true);
        }
    }

    /// <summary>A house of mud brick with a flat roof behind a parapet, beam ends in the wall and an awning; a wind tower on a rich one.</summary>
    private static void MudBrick(HouseModel m, Lot a)
    {
        m.Yard("#cfa66e", a.W * 0.74, a.W * 0.6);
        var mud = m.Pick("#d8ac74", "#cf9f69", "#e0b985", "#c99763");
        double w = a.W * 0.94, d = a.W * 0.74, h = a.H * 1.02;
        var b = Block.Centred(w, d, h);
        var windows = new Openings(3.2, 4.8, Head.Round, "#f0dcb4", a.Color, null, 0.3, 5);
        if (a.Wealth >= 2)
        {
            // The room on the roof stands at the back.
            m.At(w * 0.16, d * 0.2, -1);
            var up = new Block(-w * 0.12, -d * 0.02, h, w * 0.56, d * 0.46, a.H * 0.52);
            var (f, s) = m.Walls(up, Stuff.Plaster, mud, true);
            Parapet(up);
            m.Facade(f, windows with { Sill = 3, H = 4 }, 1, 9, false);
            m.Facade(s, windows with { Sill = 3, H = 4 }, 1, 9, false);
        }
        m.At(0, 0);
        if (a.Wealth >= 2) m.At(0, 0, -30);
        var (front, side) = m.Walls(b, Stuff.Plaster, mud, true);
        m.At(0, 0, a.Wealth >= 2 ? -29 : 0);
        Parapet(b);
        foreach (var f in (Face[])[front, side])
        {
            for (var u = 3.0; u < f.W - 1; u += 4.4) { m.Box(f, u, h - 4.4, 1.3, 1.3, HouseModel.DarkWood); m.Box(f, u, h - 6.2, 1.1, 1.8, mud, -0.45); }
            m.Box(f, 0, 0, f.W, 2.2, "#a7774b");
        }
        m.Facade(front, windows, a.Floors, h * 0.44, true);
        m.Facade(side, windows, a.Floors, h * 0.44, false);
        void Parapet(Block of)
        {
            foreach (var f in (Face[])[m.Front(of), m.Side(of)])
            {
                m.Fill(f with { Shape = [(-0.6, of.H - 1.4), (f.W + 0.6, of.H - 1.4), (f.W + 0.6, of.H + 1.6), (-0.6, of.H + 1.6)] }, a.Color);
                for (var u = 0.0; u < f.W; u += f.W / Math.Round(f.W / 6)) m.Fill(f with { Shape = [(u - 0.4, of.H + 1.6), (u + 2.6, of.H + 1.6), (u + 1.1, of.H + 4.4)] }, a.Color, 0.1);
            }
        }
        // The awning over the door, in stripes.
        m.At(0, -d / 2, 6);
        for (var i = 0; i < 6; i++)
        {
            double x = -w * 0.2 + i * w * 0.4 / 6, next = x + w * 0.4 / 6;
            m.Sheet(i % 2 == 0 ? a.Color : Cream, 0.2, new(x, -d / 2, 12.6), new(x, -d / 2 - 7, 9.4), new(next, -d / 2 - 7, 9.4), new(next, -d / 2, 12.6));
        }
        m.Pole(HouseModel.Wood, 0.9, new(-w * 0.2, -d / 2 - 7, 0), new(-w * 0.2, -d / 2 - 7, 9.4));
        m.Pole(HouseModel.Wood, 0.9, new(w * 0.2, -d / 2 - 7, 0), new(w * 0.2, -d / 2 - 7, 9.4));
        m.VentAt(new(w * 0.3, d * 0.3, h + 3));
        if (a.Wealth >= 4)
        {
            m.At(-w * 0.3, d * 0.2, -2);
            var tower = new Block(-w * 0.4, d * 0.06, h, 8.5, 8.5, 20);
            var (f, s) = m.Walls(tower, Stuff.Plaster, mud, true);
            foreach (var t in (Face[])[f, s]) for (var i = 0; i < 3; i++) m.Box(t, 1.3 + i * 2.3, 9, 1.4, 8, "#5a3d28");
            Parapet(tower);
        }
        m.Jar(-w * 0.36, -d / 2 - 4, "#b5683f");
        m.Jar(-w * 0.26, -d / 2 - 6, a.Color, 0.8);
        if (a.Variant % 2 == 1 || a.Wealth >= 3) Palm(m, w / 2 + 5, -d * 0.1, a.H * 0.6 + 16);
    }

    /// <summary>Round houses of clay under cones of straw, painted with a band; the more huts the richer, with a grain store on stones.</summary>
    private static void RoundHuts(HouseModel m, Lot a)
    {
        m.Yard("#c08d58", a.W * 0.8, a.W * 0.62);
        var clay = m.Pick("#c07b4c", "#b56f45", "#cb8a59");
        var r = a.W * 0.36;
        Hut(a.Wealth >= 2 ? -a.Flip * a.W * 0.1 : 0, 0, r, a.H * 0.86, true);
        if (a.Wealth >= 2) Hut(a.Flip * a.W * 0.46, a.W * 0.16, r * 0.66, a.H * 0.62, false);
        if (a.Wealth >= 3) Hut(-a.Flip * a.W * 0.58, a.W * 0.24, r * 0.6, a.H * 0.56, false);
        if (a.Wealth >= 1) Store(a.Flip * a.W * 0.36, -a.W * 0.34);
        m.Jar(-a.W * 0.42, -a.W * 0.3, clay, 1.1);
        m.Fence("#8a6a45", (-a.W * 0.62, -a.W * 0.12), (-a.W * 0.52, -a.W * 0.42), (-a.W * 0.2, -a.W * 0.55));
        void Hut(double x, double y, double size, double h, bool door)
        {
            m.At(x, y).Round(x, y, clay, [(size * 1.03, 0), (size, h)]);
            // A band of triangles in the color of the race, on white.
            m.Round(x, y, Cream, [(size + 0.1, h * 0.46), (size + 0.1, h * 0.8)], 18, 1, false);
            for (var i = -4; i <= 4; i++)
            {
                var f = m.Tangent(x, y, size + 0.2, m.Toward(i * 19.5), h * 0.46, size * 0.33, h * 0.34);
                m.Fill(f, a.Color, 0, (0, 0), (f.W, 0), (f.W / 2, f.H));
            }
            if (door) m.Door(m.Tangent(x, y, size + 0.3, m.Toward(-14), 0, 9, h), 4.5, 5, Math.Min(8.4, h * 0.84), Head.Round, "#5b3c27", "#e9cfa0");
            else m.Fill(m.Tangent(x, y, size + 0.3, m.Toward(10), 0, 4, h * 0.7), "#4a2f20");
            double eaves = size * 1.42, low = h - size * 0.24, top = h + size * 1.36;
            m.Round(x, y, "#8a6b35", [(eaves * 0.97, low - 1.4), (eaves, low)], 18, 1, false);
            m.Round(x, y, Straw, [(eaves, low), (size * 0.72, low + (top - low) * 0.5), (0.8, top)], 20, 1, false);
            m.Strands(x, y, (eaves, low), (size * 0.72, low + (top - low) * 0.5), (int)(size * 3.4), "#c0954a", 0.6);
            m.Strands(x, y, (size * 0.72, low + (top - low) * 0.5), (0.8, top), (int)(size * 1.8), "#c0954a", 0.6);
            m.Ring(x, y, eaves * 0.86, low + (top - low) * 0.17, "#9b7434", 0.8);
            m.Ring(x, y, size * 0.74, low + (top - low) * 0.5, a.Color, 1.7);
            m.Round(x, y, a.Color, [(2, top - 2.4), (1.6, top + 1), (0, top + 4)], 10, 1, false);
            if (door) m.VentAt(new(x, y, top + 3));
        }
        void Store(double x, double y)
        {
            m.At(x, y);
            foreach (var dx in (double[])[-2.4, 2.4]) m.Pole("#6b5138", 1.4, new(x + dx, y, 0), new(x + dx, y, 4));
            m.Round(x, y, "#d59c66", [(3, 3), (4, 6), (3.2, 10)], 12, 1, false);
            m.Round(x, y, Straw, [(5, 9.4), (0.3, 15)], 12, 1, false);
        }
    }

    /// <summary>A round tent of white felt with bands in the color of the race; a rich one has a second tent and a standard.</summary>
    private static void FeltTent(HouseModel m, Lot a)
    {
        m.Yard("#a39a5c", a.W * 0.72, a.W * 0.56);
        var felt = m.Pick("#f1ead8", "#e9dfc8", "#f5f0e2");
        Tent(a.Wealth >= 3 ? -a.Flip * a.W * 0.12 : 0, 0, a.W * 0.44, a.H * 0.72, true);
        if (a.Wealth >= 3) Tent(a.Flip * a.W * 0.52, a.W * 0.2, a.W * 0.27, a.H * 0.46, false);
        void Tent(double x, double y, double r, double h, bool main)
        {
            double top = h + r * 0.62;
            m.At(x, y).Round(x, y, felt, [(r * 1.02, 0), (r, h)]);
            m.Strands(x, y, (r, 0), (r, h), 9, "#cfc3a4", 0.6, 1, true);
            m.Round(x, y, a.Color, [(r + 0.2, h - 3), (r + 0.2, h - 0.4)], 18, 1, false);
            m.Ring(x, y, r + 0.3, h - 3.6, HouseModel.Gold, 0.8);
            m.Ring(x, y, r + 0.2, h * 0.36, "#8d6a44", 0.8);
            for (var i = -5; i <= 5; i++) m.Fill(m.Tangent(x, y, r + 0.3, m.Toward(i * 16), h - 2.6, 1.6, 1.6), Cream, 0.2, (0.8, 0), (1.6, 0.8), (0.8, 1.6), (0, 0.8));
            m.Round(x, y, felt, [(r * 1.05, h - 0.4), (r * 0.8, h + r * 0.27), (r * 0.44, h + r * 0.5), (r * 0.2, top)], 20, 1, false);
            m.Strands(x, y, (r * 1.05, h - 0.4), (r * 0.44, h + r * 0.5), 10, "#b8a67e", 0.7, 1, true);
            // The flap of cloth over the smoke hole, with its pattern.
            m.Round(x, y, a.Color, [(r * 0.5, h + r * 0.47), (r * 0.2, top + 0.4)], 20, 1, false);
            m.Ring(x, y, r * 0.5, h + r * 0.47, HouseModel.Gold, 0.8);
            m.Round(x, y, "#7a5636", [(r * 0.2, top), (r * 0.2, top + 1.8), (0, top + 1.8)], 12, 1, false);
            if (main)
            {
                m.VentAt(new(x, y, top + 2));
                var f = m.Tangent(x, y, r + 0.5, m.Toward(-12), 0, 12, h);
                m.Door(f, 6, 5.6, Math.Min(h - 1, 8.4), Head.Flat, a.Color, "#c98f43");
            }
        }
        if (a.Wealth >= 2) { m.At(-a.Flip * a.W * 0.56, -a.W * 0.1); m.Banner(-a.Flip * a.W * 0.56, -a.W * 0.1, 0, a.H + 14, a.Color, 9); }
        // A cart, or the saddles on their rail.
        m.At(a.W * 0.4, -a.W * 0.36);
        if (a.Variant % 2 == 0 && a.Wealth >= 1)
        {
            var (f, _) = m.Walls(new(a.W * 0.3, -a.W * 0.42, 2.4, 11, 6, 3), Stuff.Planks, "#9a6f42", true);
            Disc(m, f, 2.5, -0.4, 2.6, HouseModel.DarkWood); Disc(m, f, 2.5, -0.4, 1.7, "#b98a55");
            Disc(m, f, 8.8, -0.4, 2.6, HouseModel.DarkWood); Disc(m, f, 8.8, -0.4, 1.7, "#b98a55");
        }
        else m.Fence(HouseModel.Wood, (a.W * 0.2, -a.W * 0.44), (a.W * 0.52, -a.W * 0.36));
    }

    /// <summary>A house of carved sandstone on a plinth, with pillars before the door and a tower roof in tiers under a gold finial.</summary>
    private static void Tiered(HouseModel m, Lot a)
    {
        m.Yard("#b98f5e", a.W * 0.7, a.W * 0.6);
        var stone = m.Pick("#e2b58a", "#d9a679", "#ecc7a0", "#dba58d");
        double w = a.W * 0.86, d = a.W * 0.74, h = a.H * 0.92;
        m.At(0, 0);
        m.Walls(Block.Centred(w + 7, d + 7, 2.2), Stuff.Stone, "#c4946a", true);
        m.Walls(Block.Centred(w + 3, d + 3, 1.8, 2.2), Stuff.Stone, "#cfa078", true);
        var b = Block.Centred(w, d, h, 4);
        var (front, side) = m.Walls(b, Stuff.Plaster, stone);
        foreach (var f in (Face[])[front, side])
        {
            m.Box(f, 0, h - 2.6, f.W, 1.5, a.Color);
            m.Box(f, 0, 1.2, f.W, 1, "#a9714c");
            for (var u = 1.4; u < f.W - 1; u += 3.2) Disc(m, f, u + 0.6, h - 4.2, 0.8, "#a9714c");
        }
        var windows = new Openings(3.4, 5.4, Head.Pointed, "#f3ddb8", "#7b3f2c", null, 0.4, 4, 10);
        m.Facade(front, windows, a.Floors, h * 0.46, true);
        m.Facade(side, windows, a.Floors, h * 0.46, false);
        // The tiers, each narrower than the one under it.
        double z = b.Top, wide = w, deep = d;
        var tiers = a.Wealth >= 3 ? 4 : a.Wealth >= 1 ? 3 : 2;
        for (var i = 0; i < tiers; i++)
        {
            var at = Block.Centred(wide, deep, 0, z);
            var up = 5.4 + a.W * 0.07;
            m.Hipped(at, Stuff.Tile, a.Color, HouseModel.Gold, (-2.6, 0), (wide * 0.1, up * 0.72));
            var neck = Block.Centred(wide * 0.76, deep * 0.76, 2.6, z + up * 0.62);
            var (f, s) = m.Walls(neck, Stuff.Plain, stone);
            foreach (var t in (Face[])[f, s]) for (var u = 1.5; u < t.W - 1; u += 3) m.Box(t, u, 0.7, 1.3, 1.6, "#7d4a33");
            (z, wide, deep) = (neck.Top, wide * 0.74, deep * 0.74);
        }
        m.Hipped(Block.Centred(wide, deep, 0, z), Stuff.Tile, a.Color, HouseModel.Gold, (-1.4, 0), (wide * 0.3, 3.4), (wide / 2, 5));
        m.Round(0, 0, HouseModel.Gold, [(1.9, z + 4), (2.3, z + 5.6), (0.8, z + 7), (1.2, z + 8), (0, z + 11.5)], 10, 1, false);
        m.VentAt(new(w * 0.36, 0, b.Top + 5));
        // The porch.
        m.At(0, -d / 2 - 4, 4);
        foreach (var x in (double[])[-w * 0.17, w * 0.17])
        {
            m.Round(x, -d / 2 - 4, "#f0cfa6", [(1.5, 0), (1.1, 1.6), (1, 10.6), (1.8, 12.4)], 8, 1, false);
        }
        m.Hipped(new(-w * 0.21, -d / 2 - 5.4, 12.2, w * 0.42, 5.6, 0), Stuff.Tile, a.Color, HouseModel.Gold, (-1, 0), (2.4, 3.6));
        m.Jar(-w * 0.44, -d / 2 - 6, HouseModel.Gold, 0.8);
        if (a.Wealth >= 1) m.Bush(w * 0.4, -d / 2 - 6, 2.8, "#4f8a4d", "#f08a3c");
    }

    /// <summary>A white house with red posts on a stone terrace, under a heavy roof whose corners swing up; two roofs on a rich one.</summary>
    private static void SweptEaves(HouseModel m, Lot a)
    {
        m.Yard("#a79c7c", a.W * 0.74, a.W * 0.6);
        double w = a.W * 0.94, d = a.W * 0.68, h = a.H * 0.8;
        const string red = "#a8382c";
        m.At(0, 0);
        m.Walls(Block.Centred(w + 6, d + 6, 2.6), Stuff.Stone, "#b7b3a6", true);
        var b = Block.Centred(w, d, a.Floors == 2 ? h * 0.56 : h, 2.6);
        Storey(b, true);
        double reach = 4 + a.W * 0.05, up = a.W * 0.27;
        if (a.Floors == 2)
        {
            m.Hipped(b, Stuff.Tile, a.Color, red, (-reach, -0.6), (-reach * 0.2, 2), (w * 0.12, up * 0.56));
            Tips(b, reach);
            b = Block.Centred(w * 0.74, d * 0.74, h * 0.44, b.Top + up * 0.42);
            Storey(b, false);
        }
        m.Hipped(b, Stuff.Tile, a.Color, red, (-reach, -0.6), (-reach * 0.2, 2), (b.D * 0.24, up * 0.56), (b.D * 0.5, up));
        Tips(b, reach);
        // The ridge, with the two fishes that keep fire away.
        double half = (b.W - b.D) / 2, top = b.Top + up;
        m.Pole("#6f6a5c", 2.2, new(-half - 1, 0, top + 0.4), new(half + 1, 0, top + 0.4));
        foreach (var s in (int[])[-1, 1]) m.Pole(HouseModel.Gold, 1.5, new(s * (half + 0.6), 0, top + 0.6), new(s * (half + 1.6), 0, top + 2.6), new(s * (half + 0.2), 0, top + 4.6));
        m.VentAt(new(half * 0.5, 0, top + 2));
        void Storey(Block at, bool door)
        {
            var (front, side) = m.Walls(at, Stuff.Plaster, "#f3ecdb");
            foreach (var f in (Face[])[front, side])
            {
                var n = Math.Max(2, (int)Math.Round(f.W / 9));
                // Lattices between the posts.
                for (var i = 0; i < n; i++)
                {
                    double u = i * f.W / n + 1.8, wide = f.W / n - 3.6;
                    if (door && f == front && i == n / 2) { m.Door(f, u + wide / 2, Math.Min(6, wide), Math.Min(9, at.H - 2), Head.Flat, red, "#5e2a20"); continue; }
                    m.Box(f, u, at.H * 0.36, wide, at.H * 0.42, "#5e2a20");
                    m.Box(f, u + 0.5, at.H * 0.36 + 0.5, wide - 1, at.H * 0.42 - 1, m.Next() < 0.5 ? "#f0c873" : "#d9c79a", 0.2);
                    for (var k = 1; k < 4; k++) m.Line(f, u + k * wide / 4, at.H * 0.36, u + k * wide / 4, at.H * 0.78, "#5e2a20", 0.5);
                    m.Line(f, u, at.H * 0.57, u + wide, at.H * 0.57, "#5e2a20", 0.5);
                }
                for (var i = 0; i <= n; i++) m.Box(f, Math.Clamp(i * f.W / n - 0.8, 0, f.W - 1.6), 0, 1.6, at.H, red);
                m.Box(f, 0, at.H - 3.4, f.W, 1.5, "#3f6f68");
                m.Box(f, 0, at.H - 1.9, f.W, 1.9, red, -0.35);
            }
        }
        void Tips(Block at, double over)
        {
            foreach (var (x, y) in ((double, double)[])[(at.X - over, at.Y - over), (at.X + at.W + over, at.Y - over), (at.X + at.W + over, at.Y + at.D + over), (at.X - over, at.Y + at.D + over)])
                m.Pole(a.Color, 1.6, new(x * 0.8, y * 0.8, at.Top + 1.6), new(x * 0.96, y * 0.96, at.Top + 0.4), new(x * 1.08, y * 1.08, at.Top + 2.6));
        }
        // Lanterns before the door.
        m.At(0, -d / 2 - 2, 6);
        foreach (var x in (double[])[-w * 0.24, w * 0.24]) { m.Light(new(x, -d / 2 - 2, h * 0.5 + 2), 1.2, "#ff9a4a"); m.Round(x, -d / 2 - 2, "#d8452f", [(0.6, h * 0.5), (1.5, h * 0.5 + 1.6), (0.6, h * 0.5 + 3.4)], 8, 1, false); }
        if (a.Wealth >= 1) Pine(m, -w * 0.56, -d * 0.34, 10 + a.Wealth * 1.5);
        if (a.Variant % 2 == 0) m.Jar(w * 0.44, -d / 2 - 4, "#4f7c97");
    }

    // ───────────────────────── The classic races ─────────────────────────

    /// <summary>A hall grown from trees: living trunks for posts, woven walls, roofs like closed buds and leaves over all of it.</summary>
    private static void Grown(HouseModel m, Lot a)
    {
        m.Yard("#6f8a4b", a.W * 0.68, a.W * 0.56);
        var leaves = Lighter(a.Color, 0.32);
        var r = a.W * 0.31;
        // The crowns of the living trees stand behind.
        m.At(0, a.W * 0.4);
        m.Pole("#6a5440", 3, new(-r * 1.2, r * 1.2, 0), new(-r * 1.1, r * 1.1, a.H * 1.5));
        m.Leaves("#5b8a4c", (new(-r * 1.5, r * 1.2, a.H * 1.5), r * 0.62), (new(-r * 0.7, r * 1.3, a.H * 1.7 + 4), r * 0.7), (new(r * 0.5, r * 1.4, a.H * 1.4), r * 0.6));
        if (a.Wealth >= 2) Spire(a.Flip * r * 1.45, r * 0.5, r * 0.56, a.H * 0.8, false);
        if (a.Wealth >= 4) Spire(-a.Flip * r * 1.35, r * 0.2, r * 0.5, a.H * 0.66, false);
        Spire(0, 0, r, a.H, true);
        void Spire(double x, double y, double size, double h, bool main)
        {
            m.At(x, y).Round(x, y, "#dccfa6", [(size * 1.06, 0), (size * 0.94, h * 0.5), (size, h)], 16);
            for (var i = 1; i < 5; i++) m.Ring(x, y, size * 0.97, h * i / 5, "#b39d6c", 0.5);
            m.Strands(x, y, (size, 0), (size, h), 13, "#a8915f", 0.45, 1, true);
            // Trunks that carry the roof, with roots.
            foreach (var turn in (double[])[-72, -28, 20, 66])
            {
                var (s, c) = Math.SinCos(m.Toward(turn) * Math.PI / 180);
                m.Pole("#7b6247", size * 0.16, new(x + c * size * 1.34, y + s * size * 1.34, 0), new(x + c * size * 1.1, y + s * size * 1.1, h * 0.3), new(x + c * size * 1.06, y + s * size * 1.06, h * 0.8), new(x + c * size * 1.3, y + s * size * 1.3, h * 1.06));
            }
            var f = m.Tangent(x, y, size + 0.4, m.Toward(-4), 0, size * 1.1, h * 1.02);
            if (main) m.Door(f, f.W / 2, 5.4, Math.Min(10.5, h * 0.76), Head.Pointed, "#8a6b43", "#f0e6c0");
            foreach (var turn in main ? (double[])[-48, 42] : [0.0])
                m.Window(m.Tangent(x, y, size + 0.3, m.Toward(turn), h * 0.34, 6, h * 0.6), 3, 0.8, 2.8, Math.Min(7, h * 0.46), Head.Pointed, "#f0e6c0", null, true);
            // The roof swings from wide eaves up to a point, in rings of leaves.
            double top = h + size * 2.5;
            (double R, double Z)[] line = [(size * 1.42, h - 1.4), (size * 1.16, h + size * 0.34), (size * 0.8, h + size * 0.8), (size * 0.44, h + size * 1.36), (size * 0.16, h + size * 2), (0, top)];
            m.Round(x, y, a.Color, line, 20, 1, false);
            for (var i = 0; i < 4; i++) m.Strands(x, y, line[i], line[i + 1], (int)(size * (2 - i * 0.4)), leaves, 0.8);
            for (var i = 0; i < 4; i++) m.Ring(x, y, line[i].R, line[i].Z, leaves, 0.8);
            m.Round(x, y, HouseModel.Gold, [(0.9, top - 1.4), (0.4, top + 1.6), (0, top + 4)], 8, 1, false);
            if (main) m.VentAt(new(x, y, top));
        }
        m.Bush(-a.W * 0.44, -a.W * 0.34, 3, "#5f9150", "#f7f3df");
        m.At(a.W * 0.36, -a.W * 0.4).Pole("#7b6247", 0.9, new(a.W * 0.36, -a.W * 0.4, 0), new(a.W * 0.36, -a.W * 0.4, 8));
        m.Light(new(a.W * 0.36, -a.W * 0.4, 9), 1.2, "#d9f08a");
    }

    /// <summary>The gate of a hold: blocks of dressed stone in steps, with a great arched door of metal between two fires.</summary>
    private static void StoneGate(HouseModel m, Lot a)
    {
        m.Yard("#8d877a", a.W * 0.72, a.W * 0.58);
        var stone = m.Pick("#9d9a92", "#928f8a", "#a8a297");
        double w = a.W * 1.02, d = a.W * 0.74, h = a.H * 0.94, z = 0;
        m.At(0, 0);
        m.Walls(Block.Centred(w + 5, d + 5, 2.4), Stuff.Stone, "#7f7c76", true);
        z = 2.4;
        Face front = null!, side = null!;
        var steps = a.Wealth >= 3 ? 4 : 3;
        for (var i = 0; i < steps; i++)
        {
            var b = Block.Centred(w * (1 - i * 0.21), d * (1 - i * 0.21), i == 0 ? h : h * 0.32 + 1, z);
            var (f, s) = m.Walls(b, Stuff.Stone, stone, true);
            if (i == 0) (front, side) = (f, s);
            foreach (var t in (Face[])[f, s])
            {
                m.Box(t, 0, b.H - 1.8, t.W, 1.8, stone, 0.25);
                m.Box(t, 0, b.H - 2.6, t.W, 0.8, stone, -0.5);
                if (i > 0) for (var u = 2.0; u < t.W - 2; u += 3.6) m.Fill(t, a.Color, 0, (u, b.H * 0.3), (u + 1, b.H * 0.12), (u + 2, b.H * 0.3), (u + 1, b.H * 0.5));
            }
            z = b.Top;
        }
        m.VentAt(new(0, 0, z + 1));
        m.Round(0, 0, "#c9853c", [(2.6, z), (3, z + 1.6), (1.4, z + 2.4), (0, z + 2.4)], 10, 1, false);
        // The door, with its two leaves and a band of runes that glow.
        double door = a.W * 0.36, high = h * 0.84;
        m.Door(front, w / 2, door + 3, high + 1.4, Head.Round, "#6d6a65", "#c4beb1");
        m.Door(front, w / 2, door, high, Head.Round, a.Color, "#55514b");
        m.Line(front, w / 2, 0, w / 2, high, "#2e2a27", 0.9);
        foreach (var s in (int[])[-1, 1]) { Disc(m, front, w / 2 + s * door * 0.2, high * 0.48, door * 0.1, HouseModel.Gold); Disc(m, front, w / 2 + s * door * 0.2, high * 0.48, door * 0.05, a.Color); }
        foreach (var f in (Face[])[front, side])
            foreach (var u in f == front ? (double[])[f.W * 0.1, f.W * 0.9] : [f.W * 0.24, f.W * 0.5, f.W * 0.76])
            {
                m.Box(f, u - 1.7, 1, 3.4, h - 5, stone, 0.22);
                for (var v = 3.0; v < h - 6; v += 3) { m.Line(f, u - 0.8, v, u + 0.8, v + 1.4, "#ffcf6b", 0.7, 0.8); m.Line(f, u, v, u, v + 1.8, "#ffcf6b", 0.6, 0.8); }
            }
        // The fires.
        foreach (var x in (double[])[-w * 0.33, w * 0.33])
        {
            var y = -d / 2 - 5;
            m.At(x, y).Round(x, y, "#5c5955", [(1.8, 0), (1.1, 1.4), (1.1, 4.4), (2.6, 6.4), (0, 6)], 10, 1, false);
            m.Light(new(x, y, 7.6), 1.5, "#ff9c3a");
        }
        if (a.Variant % 2 == 0) m.Barrel(w * 0.46, -d / 2 - 1); else m.Crate(w * 0.46, -d / 2 - 2, 4.6);
    }

    /// <summary>A house in a bank of turf, with a round door, round windows, a chimney and a garden behind a fence.</summary>
    private static void Burrow(HouseModel m, Lot a)
    {
        m.Yard("#7f9a4d", a.W * 0.82, a.W * 0.62);
        double r = a.W * 0.6, up = a.H * 0.62 + a.W * 0.16;
        var turf = m.Pick("#7fa04c", "#8aa955", "#749647");
        (double R, double Z)[] line = [(r, 0), (r * 0.95, up * 0.36), (r * 0.8, up * 0.68), (r * 0.52, up * 0.91), (r * 0.2, up), (0, up)];
        m.At(0, 0).Round(0, 0, turf, line, 24, 0.72);
        for (var i = 0; i < 4; i++) m.Strands(0, 0, line[i], line[i + 1], (int)(a.W * (0.9 - i * 0.16)), turf, 0.7, 0.72);
        // The front is cut out of the bank and faced with stone and plaster.
        double wide = a.W * 0.86, high = up * 0.7, y = -r * 0.62;
        m.At(0, y, 8);
        var wall = new Block(-wide / 2, y, 0, wide, 3, high);
        var front = m.Front(wall) with { Shape = [(0, 0), (wide, 0), (wide, high * 0.42), (wide * 0.86, high * 0.84), (wide * 0.66, high * 1.02), (wide * 0.5, high * 1.06), (wide * 0.34, high * 1.02), (wide * 0.14, high * 0.84), (0, high * 0.42)] };
        m.Fill(front with { O = front.O - new P3(1.4, 0, 0), Shape = [.. front.Shape.Select(p => (p.U * (wide + 2.8) / wide, p.V + (p.V > 0 ? 2 : 0)))] }, turf, 0.3);
        m.Cover(front, Stuff.Plaster, m.Pick(Cream, "#f0dcb2", "#eadfc9"));
        m.Box(front, 0, 0, wide, 2.4, Grey, 0.1);
        for (var u = 0.0; u < wide; u += 3.4) m.Line(front, u, 0, u, 2.4, "#6f695f", 0.5);
        double door = Math.Min(high * 0.4, a.W * 0.15) + 0.6;
        Disc(m, front, wide / 2, door + 0.6, door + 1.7, "#a89f8f");
        for (var i = 0; i < 14; i++) { var (s, c) = Math.SinCos(i * Math.PI / 7); m.Line(front, wide / 2 + c * door, door + 0.6 + s * door, wide / 2 + c * (door + 1.7), door + 0.6 + s * (door + 1.7), "#6f695f", 0.5); }
        Disc(m, front, wide / 2, door + 0.6, door, a.Color);
        for (var i = -2; i <= 2; i++) m.Line(front, wide / 2 + i * door * 0.36, door + 0.6 - door * 0.9, wide / 2 + i * door * 0.36, door + 0.6 + door * (0.95 - Math.Abs(i) * 0.14), a.Color, 0.45, -0.4);
        Disc(m, front, wide / 2, door + 0.6, 0.8, HouseModel.Gold);
        foreach (var u in a.Wealth >= 3 ? (double[])[0.13, 0.27, 0.73, 0.87] : a.Wealth >= 1 ? [0.2, 0.8] : [0.8])
        {
            Disc(m, front, wide * u, high * 0.48, 2.9, "#8a6a45");
            Disc(m, front, wide * u, high * 0.48, 2.2, HouseModel.Glow, 0.4);
            m.Line(front, wide * u - 2.2, high * 0.48, wide * u + 2.2, high * 0.48, "#8a6a45", 0.6);
            m.Line(front, wide * u, high * 0.48 - 2.2, wide * u, high * 0.48 + 2.2, "#8a6a45", 0.6);
        }
        m.At(0, 0, 9).Chimney(r * 0.38, r * 0.1, up * 0.72, up + 6, "#a8644a", Stuff.Brick, 4.4);
        if (a.Wealth >= 4) m.Chimney(-r * 0.36, r * 0.1, up * 0.72, up + 5, "#a8644a", Stuff.Brick, 4.4);
        // The garden.
        m.Bush(-wide * 0.42, y - 4, 2.6, "#5f9446", "#e8607a");
        m.Bush(wide * 0.38, y - 4, 2.4, "#6da04c", "#f6d34a");
        if (a.Wealth >= 1) m.Fence("#c9b48c", (-r * 1.02, y - 2), (-wide * 0.62, y - 9), (-wide * 0.12, y - 10));
        if (a.Wealth >= 2) m.Fence("#c9b48c", (wide * 0.14, y - 10), (wide * 0.62, y - 9), (r * 1.02, y - 2));
    }

    /// <summary>A narrow brick workshop with a steep, crooked roof, a dial on its gable, copper pipes and a glass eye in the roof.</summary>
    private static void Workshop(HouseModel m, Lot a)
    {
        m.Yard("#948a78", a.W * 0.64, a.W * 0.54);
        var brick = m.Pick("#b4694c", "#a65d47", "#c07a57");
        double w = a.W * 0.74, d = a.W * 0.7, h = a.H * 1.08, rise = a.W * 0.62;
        const string copper = "#c67a3e";
        var windows = new Openings(3.8, 5.2, Head.Round, "#e4cfa0", "#3e6b63", null, 0.6, 5, 9.5);
        if (a.Wealth >= 2)
        {
            // The engine house at the side.
            var x = w * 0.62;
            m.At(x + 4, 0);
            var b2 = new Block(w / 2 - 1, -d * 0.3, 0, a.W * 0.34, d * 0.66, h * 0.5);
            var (f, s) = m.Gabled(b2, false, d * 0.2, 1.5, Stuff.Shingle, Lighter(a.Color, 0.12), Stuff.Brick, brick, copper, 1);
            m.Facade(f, windows with { Sill = 3, H = 4 }, 1, 9, false);
            m.Facade(s, windows with { Sill = 3, H = 4 }, 1, 9, false);
        }
        m.At(0, 0);
        m.Walls(Block.Centred(w + 1.6, d + 1.6, 2.4), Stuff.Stone, Grey);
        var b = Block.Centred(w, d, h);
        var (front, side) = m.Gabled(b, true, rise, 2.4, Stuff.Shingle, a.Color, Stuff.Brick, brick, copper);
        m.Box(front, 0, h - 1, w, 1.5, "#e4cfa0");
        m.Facade(front, windows, a.Floors, h * 0.46, true);
        m.Facade(side, windows, a.Floors, h * 0.46, false);
        // The dial.
        double v = h + rise * 0.34, dial = a.W * 0.11 + 0.8;
        for (var i = 0; i < 10; i++) { var (s, c) = Math.SinCos(i * Math.PI / 5); m.Beam(front, w / 2, v, w / 2 + c * (dial + 2.4), v + s * (dial + 2.4), 1.7, HouseModel.Gold); }
        Disc(m, front, w / 2, v, dial + 0.6, HouseModel.Gold);
        Disc(m, front, w / 2, v, dial - 0.7, "#fff4d2", 0.4);
        m.Line(front, w / 2, v, w / 2, v + dial * 0.6, "#2c2622", 0.7);
        m.Line(front, w / 2, v, w / 2 + dial * 0.42, v - dial * 0.16, "#2c2622", 0.7);
        // Pipes, and a glass on the ridge that looks at the sky.
        m.At(0, 0, 40).Chimney(m.Turn * w * 0.18, d * 0.2, h + rise * 0.58, h + rise + 6, brick, Stuff.Brick, 4.6);
        m.Pole(copper, 1.6, new(w / 2 + 1, -d * 0.36, 0), new(w / 2 + 1, -d * 0.36, h * 0.7), new(w / 2 + 1, -d * 0.1, h * 0.8));
        if (a.Wealth >= 1)
        {
            double z = h + rise + 1;
            m.Round(0, -d * 0.2, copper, [(2.6, z - 2), (2.4, z + 0.6)], 10, 1, false);
            m.Round(0, -d * 0.2, "#9fd0d2", [(2.3, z + 0.6), (1.8, z + 2.6), (0, z + 3.6)], 10, 1, false);
        }
        if (a.Wealth >= 3)
        {
            double z = h + rise;
            m.Pole(HouseModel.Iron, 0.9, new(0, d * 0.36, z), new(0, d * 0.36, z + 12));
            m.Pole(copper, 1.1, new(-3.4, d * 0.36, z + 9), new(3.4, d * 0.36, z + 9));
            m.Light(new(0, d * 0.36, z + 12.5), 0.9, "#9fe0e6");
        }
        m.Crate(-w * 0.52, -d / 2 - 3, 4.6);
        if (a.Variant % 2 == 1) m.Barrel(w * 0.4, -d / 2 - 5, 0.9);
    }

    /// <summary>A tent of hides on crossed poles, sewn and painted, with tusks at the entrance; a rich one is a row of tents behind stakes.</summary>
    private static void HideTent(HouseModel m, Lot a)
    {
        m.Yard("#80684a", a.W * 0.72, a.W * 0.56);
        var hide = m.Pick("#b88b5a", "#a87a4c", "#c49a68");
        double r = a.W * 0.44;
        if (a.Wealth >= 3) Tent(a.Flip * a.W * 0.46, a.W * 0.22, r * 0.66, a.H * 1.1, false);
        if (a.Wealth >= 4) Tent(-a.Flip * a.W * 0.48, a.W * 0.22, r * 0.62, a.H * 1.02, false);
        Tent(0, 0, r, a.H * 0.96 + a.W * 0.42, true);
        // Stakes, and a hide that dries on its frame.
        if (a.Wealth >= 1)
            for (var i = 0; i < 4 + a.Wealth; i++)
            {
                double x = -a.Flip * (a.W * 0.66 - i * 3.2), y = -a.W * 0.2 - i * 1.6;
                m.At(x, y).Pole("#6d5038", 1.7, new(x, y, 0), new(x + 0.6, y - 0.8, 8 + i % 2 * 1.6));
            }
        double fx = a.Flip * a.W * 0.42, fy = -a.W * 0.36;
        m.At(fx, fy).Pole(HouseModel.Wood, 1, new(fx - 4, fy, 0), new(fx - 4, fy, 9), new(fx + 4, fy, 9), new(fx + 4, fy, 0));
        m.Sheet("#d0a876", 0, new(fx - 3, fy, 2), new(fx + 3, fy, 1.6), new(fx + 2.6, fy, 8), new(fx - 2.4, fy, 8.4));
        void Tent(double x, double y, double size, double h, bool main)
        {
            (double R, double Z)[] line = [(size, 0), (size * 0.66, h * 0.3), (size * 0.34, h * 0.66), (size * 0.09, h)];
            m.At(x, y);
            for (var i = 0; i < 6; i++)
            {
                var (s, c) = Math.SinCos(i * Math.PI / 3 + 0.3);
                m.Pole("#6d5038", 1.2, new(x - c * size * 0.04, y - s * size * 0.04, h - 2), new(x + c * size * 0.24, y + s * size * 0.24, h + size * 0.42 + 2));
            }
            m.Round(x, y, hide, line, 14);
            m.Strands(x, y, line[0], line[1], 8, "#7d5a39", 0.7, 1, true);
            m.Strands(x, y, line[1], line[2], 8, "#7d5a39", 0.7, 1, true);
            m.Strands(x, y, line[2], line[3], 8, "#7d5a39", 0.7, 1, true);
            // Bands of paint, and rings of rope.
            m.Round(x, y, a.Color, [(size * 0.6, h * 0.37), (size * 0.5, h * 0.48)], 14, 1, false);
            m.Ring(x, y, size * 0.6, h * 0.37, "#e6d2a8", 0.8);
            m.Ring(x, y, size * 0.5, h * 0.48, "#e6d2a8", 0.8);
            m.Round(x, y, a.Color, [(size * 0.2, h * 0.84), (size * 0.09, h)], 14, 1, false);
            m.Ring(x, y, size * 1.0, 0.8, "#6b4c30", 1.2);
            if (!main) return;
            m.VentAt(new(x, y, h + 2));
            var f = m.FaceOf(new P3(x, y, 0) + Toward(m, -14, size * 1.0) - Across(m, -14) * (size * 0.4), Across(m, -14), new P3(0, 0, 1) - Toward(m, -14, 0.62), (0, 0), (size * 0.8, 0), (size * 0.4, h * 0.6));
            m.Fill(f, "#2c211b");
            m.Fill(f, a.Color, 0.1, (0, 0), (size * 0.2, 0), (size * 0.4, h * 0.6));
            m.Fill(f, hide, 0.3, (size * 0.8, 0), (size * 0.4, h * 0.6), (size * 0.62, 0));
            // The tusks.
            foreach (var s in (int[])[-1, 1])
            {
                var foot = new P3(x, y, 0) + Toward(m, -14, size * 1.12) + Across(m, -14) * (s * size * 0.52);
                m.Pole("#efe6cf", 1.7, foot, foot + Across(m, -14) * (s * 1.4) + new P3(0, 0, 5), foot + Across(m, -14) * (-s * 1.2) + new P3(0, 0, 10));
            }
        }
        if (a.Wealth >= 2) { m.At(-a.Flip * a.W * 0.3, -a.W * 0.42); m.Banner(-a.Flip * a.W * 0.3, -a.W * 0.42, 0, a.H + 12, Lighter(a.Color, 0.1), 8, "#efe6cf"); }
    }

    // ───────────────────────── The new races ─────────────────────────

    /// <summary>A dome of snow blocks with a tunnel under the ribs of a whale, and meat on its rack.</summary>
    private static void SnowHouse(HouseModel m, Lot a)
    {
        m.Yard("#e9f1f4", a.W * 0.82, a.W * 0.62, 0.8);
        if (a.Wealth >= 2) Dome(a.Flip * a.W * 0.44, a.W * 0.2, a.W * 0.28, false);
        if (a.Wealth >= 4) Dome(-a.Flip * a.W * 0.5, a.W * 0.22, a.W * 0.26, false);
        Dome(0, 0, a.W * 0.45, true);
        void Dome(double x, double y, double r, bool main)
        {
            var h = r * 0.88 + a.H * 0.12;
            var line = Enumerable.Range(0, 8).Select(i => (r * Math.Cos(i * Math.PI / 14), h * Math.Sin(i * Math.PI / 14))).ToArray();
            m.At(x, y).Round(x, y, "#eef5f8", line, 22);
            for (var i = 1; i < 7; i++) m.Ring(x, y, line[i].Item1, line[i].Item2, "#a9c3d2", 0.7);
            for (var i = 0; i < 6; i++) m.Strands(x, y, line[i], line[i + 1], 7 - i % 2, "#a9c3d2", 0.6, 1, true);
            if (!main) return;
            m.VentAt(new(x, y, h));
            // The tunnel, drawn as three rings one before the other.
            double wide = r * 0.36;
            for (var i = 0; i < 4; i++)
            {
                var at = Toward(m, -16, r * (0.94 + i * 0.13));
                m.At(at.X, at.Y, 2);
                var f = m.FaceOf(at - Across(m, -16) * wide, Across(m, -16), new(0, 0, 1), Arch(wide * 2, wide * 1.5));
                m.Fill(f, i % 2 == 0 ? "#dfeaf0" : "#f4f9fb");
                if (i < 3) continue;
                m.Fill(f with { O = f.O + Across(m, -16) * (wide * 0.3), Shape = Arch(wide * 1.4, wide * 1.14) }, "#2b3a4c");
                m.Fill(f with { O = f.O + Across(m, -16) * (wide * 0.3), Shape = Arch(wide * 1.4, wide * 1.14) }, a.Color, 0.1, (0, 0), (wide * 0.74, 0), (wide * 0.5, wide * 1.2), (0, wide * 1.2));
            }
            // The ribs over the way in.
            foreach (var s in (int[])[-1, 1])
            {
                var foot = Toward(m, -16, r * 1.42) + Across(m, -16) * (s * wide * 1.3);
                m.Pole("#f3ead2", 1.8, foot, foot + Across(m, -16) * (s * 1.2) + new P3(0, 0, wide * 1.1), foot - Across(m, -16) * (s * wide * 0.7) + new P3(0, 0, wide * 2.3), foot - Across(m, -16) * (s * wide * 1.25) + new P3(0, 0, wide * 2.5));
            }
        }
        double rx = a.Flip * a.W * 0.5, ry = -a.W * 0.3;
        m.At(rx, ry).Pole("#7a6248", 1, new(rx - 4, ry, 0), new(rx - 4, ry, 9), new(rx + 4, ry, 9), new(rx + 4, ry, 0));
        for (var i = 0; i < 4; i++) m.Sheet(i % 2 == 0 ? "#b4564a" : a.Color, 0, new(rx - 3.4 + i * 1.8, ry, 4), new(rx - 2.2 + i * 1.8, ry, 4), new(rx - 2.2 + i * 1.8, ry, 9), new(rx - 3.4 + i * 1.8, ry, 9));
        if (a.Wealth >= 1) { m.At(-a.Flip * a.W * 0.5, -a.W * 0.26); m.Banner(-a.Flip * a.W * 0.5, -a.W * 0.26, 0, 13 + a.Wealth * 2, "#7f9fb5", 7, "#f3ead2"); }
    }

    /// <summary>A low hall of fieldstone under a wide roof, open to the cold: its embers show through every opening.</summary>
    private static void LowHall(HouseModel m, Lot a)
    {
        m.Yard("#94897a", a.W * 0.78, a.W * 0.56);
        double w = a.W * 1.2, d = a.W * 0.72, h = a.H * 0.6;
        var stone = m.Pick("#a39a8d", "#978d80", "#b0a698");
        var b = Block.Centred(w, d, h);
        m.At(0, 0);
        var (front, side) = m.Walls(b, Stuff.Stone, stone);
        foreach (var f in (Face[])[front, side])
        {
            var n = Math.Max(2, (int)Math.Round(f.W / 9));
            for (var i = 0; i < n; i++)
            {
                var u = (i + 0.5) * f.W / n;
                var way = f == front && i == n / 2;
                m.Window(f, u, way ? 0.6 : h * 0.28, way ? 6 : 3.8, way ? h * 0.8 : h * 0.5, Head.Round, "#6d6358", null, true);
                m.Fill(f, "#ff7e33", 0.5, (u - (way ? 3 : 1.9), way ? 0.6 : h * 0.28), (u + (way ? 3 : 1.9), way ? 0.6 : h * 0.28), (u + 0.6, h * 0.5), (u - 0.8, h * 0.44));
            }
            for (var i = 0; i <= n; i++) m.Box(f, Math.Clamp(i * f.W / n - 1.1, 0, f.W - 2.2), 0, 2.2, h, stone, -0.2);
        }
        m.Hipped(b, Stuff.Shingle, a.Color, "#5a4334", (-4.6, -1.4), (d * 0.3, a.W * 0.2), (d * 0.5, a.W * 0.3));
        // The long vent over the ridge.
        double z = h + a.W * 0.3, half = (w - d) / 2;
        var vent = new Block(-half - 1, -2.6, z - 1.6, half * 2 + 2, 5.2, 3.2);
        var (vf, vs) = m.Walls(vent, Stuff.Plain, "#5a4334");
        for (var u = 1.0; u < vf.W - 1; u += 2.4) m.Box(vf, u, 0.7, 1.4, 1.6, "#ffb04a", 0.6);
        m.Hipped(vent, Stuff.Shingle, a.Color, "#5a4334", (-1.4, 0), (2.6, 3));
        m.VentAt(new(0, 0, z + 4));
        if (a.Wealth >= 3)
            foreach (var x in (double[])[-w * 0.36, w * 0.36]) { m.At(x, 0, 30); m.Chimney(x, 0, h + 2, z + 6, stone, Stuff.Stone, 6); }
        m.Woodpile(-w * 0.34, -d / 2 - 6, 10);
        if (a.Wealth >= 1) { var x = w * 0.32; m.At(x, -d / 2 - 6).Round(x, -d / 2 - 6, "#4a4541", [(1.6, 0), (3.4, 1.8), (3, 4), (3.5, 4.4), (0, 4.2)], 12, 1, false); m.Light(new(x, -d / 2 - 6, 4.8), 1.2, "#ff8a3a"); }
        if (a.Wealth >= 2) m.Crate(-w * 0.5, -d / 2 - 1, 4.4);
    }

    /// <summary>A round house on a mound, with one slit of light all the way round at the height of the eye and striped cloth.</summary>
    private static void SlitHouse(HouseModel m, Lot a)
    {
        m.Yard("#a5a05c", a.W * 0.78, a.W * 0.6);
        double r = a.W * 0.42, z = 2.4 + a.Wealth * 0.7, h = a.H * 0.78;
        m.At(0, 0).Round(0, 0, "#9dab5e", [(r * 1.62, 0), (r * 1.5, z * 0.6), (r * 1.2, z), (0, z)], 22);
        m.Strands(0, 0, (r * 1.62, 0), (r * 1.2, z), 26, "#8a9a4c", 0.7);
        var wall = m.Pick("#e6d6b2", "#dcc89e", "#eee1c4");
        m.Round(0, 0, wall, [(r * 1.03, z), (r, z + h)]);
        // Stripes of woven cloth around the foot, and the slit.
        m.Round(0, 0, Darker(a.Color, 0.25), [(r + 0.3, z + h * 0.1), (r + 0.3, z + h * 0.24)], 18, 1, false);
        m.Round(0, 0, "#a4483a", [(r + 0.3, z + h * 0.24), (r + 0.3, z + h * 0.32)], 18, 1, false);
        m.Round(0, 0, "#5b4634", [(r + 0.2, z + h * 0.52), (r + 0.2, z + h * 0.84)], 18, 1, false);
        m.Ring(0, 0, r + 0.4, z + h * 0.68, HouseModel.Glow, h * 0.17);
        m.Ring(0, 0, r + 0.4, z + h * 0.71, "#fff0b8", h * 0.06);
        m.Strands(0, 0, (r + 0.5, z + h * 0.52), (r + 0.5, z + h * 0.84), 9, "#5b4634", 0.9, 1, true);
        m.Door(m.Tangent(0, 0, r + 0.5, m.Toward(-16), z, 10, h), 5, 5.2, Math.Min(8.6, h * 0.9), Head.Flat, "#7a5636", "#f0e2c2");
        double low = z + h - 1.6, top = z + h + a.W * 0.27;
        m.Round(0, 0, "#6a5138", [(r * 1.34, low - 1.3), (r * 1.36, low)], 22, 1, false);
        (double R, double Z)[] line = [(r * 1.36, low), (r * 0.9, low + (top - low) * 0.5), (r * 0.4, low + (top - low) * 0.86), (0, top)];
        m.Round(0, 0, a.Color, line, 22, 1, false);
        for (var i = 0; i < 2; i++) m.Strands(0, 0, line[i], line[i + 1], (int)(a.W * 0.9), a.Color, 0.6);
        foreach (var t in (double[])[0.3, 0.62]) m.Ring(0, 0, r * (1.36 - 0.92 * t), low + (top - low) * t, "#a4483a", 1);
        m.Round(0, 0, "#6a5138", [(1.8, top - 1), (1.6, top + 2), (0, top + 2)], 10, 1, false);
        m.VentAt(new(0, 0, top + 2));
        if (a.Wealth >= 2) for (var i = 0; i < a.Wealth; i++) { double x = -r * 1.5 + i * 3.4, y = -r * 0.7 - i * 2.4; m.At(x, y); m.Banner(x, y, 0, 13 + a.Wealth, i % 2 == 0 ? "#a4483a" : Cream, 6); }
        if (a.Variant % 2 == 0) m.Jar(r * 1.2, -r * 0.7, "#a4483a");
    }

    /// <summary>A steep house of windfall timber whose roof comes down to the ground, with a wall of amber glass and a clay stove outside.</summary>
    private static void AFrame(HouseModel m, Lot a)
    {
        m.Yard("#7d7a4c", a.W * 0.66, a.W * 0.6);
        double w = a.W * 0.92, d = a.W * 0.86, rise = a.H * 0.7 + a.W * 0.56;
        m.At(0, 0);
        m.Walls(new(-w / 2 - 1, -d / 2 - 5, 0, w + 2, d + 6, 1.4), Stuff.Planks, "#8b6a47", true);
        var b = Block.Centred(w, d, 1.2, 1.4);
        var (front, _) = m.Gabled(b, true, rise, 1.6, Stuff.Shingle, a.Color, Stuff.Boards, "#a87b4c", "#5d412b", 2.4);
        // The glass of the gable, in panes, over the door.
        double v = Math.Min(11, rise * 0.36), glass = b.H + rise - 5, half = (1 - (v - b.H) / rise) * w / 2 - 2.6;
        m.Fill(front, "#5d412b", 0, (w / 2 - half - 1, v - 1), (w / 2 + half + 1, v - 1), (w / 2, glass + 2));
        m.Fill(front, "#e08a1e", 0.5, (w / 2 - half, v), (w / 2 + half, v), (w / 2, glass));
        m.Fill(front, "#ffc447", 0.7, (w / 2 - half * 0.5, v), (w / 2 + half * 0.7, v), (w / 2, glass * 0.9 + v * 0.1));
        m.Fill(front, "#ffe59a", 0.9, (w / 2 - half * 0.1, v), (w / 2 + half * 0.35, v), (w / 2, v + (glass - v) * 0.6));
        foreach (var t in (double[])[-0.5, 0, 0.5]) m.Line(front, w / 2 + half * t, v, w / 2 + half * t, v + (glass - v) * (1 - Math.Abs(t)), "#5d412b", 0.8);
        foreach (var t in (double[])[0.32, 0.6]) m.Line(front, w / 2 - half * (1 - t), v + (glass - v) * t, w / 2 + half * (1 - t), v + (glass - v) * t, "#5d412b", 0.8);
        m.Door(front, w / 2, 5.4, Math.Min(8.6, v - 2), Head.Flat, "#6b4a30", "#d9b98a", 1.2);
        if (a.Wealth >= 2) foreach (var u in (double[])[0.26, 0.74]) m.Window(front, w * u, 4, 3, 4, Head.Flat, "#d9b98a", null, true);
        // The ridge boards run on past the gable.
        foreach (var s in (int[])[-1, 1]) m.Pole("#5d412b", 1.7, new(s * 1.6, -d / 2 - 1.6, b.Top + rise - 1), new(-s * 3, -d / 2 - 1.6, b.Top + rise + 6));
        // The closed stove stands away from the wood.
        double x = w * 0.62, y = -d * 0.3;
        m.At(x, y).Round(x, y, "#c78a63", [(3.6, 0), (3.8, 3), (2.4, 5.6), (1.3, 7), (1.2, 12), (1.7, 12.4), (0, 12.4)], 12, 1, false);
        m.Fill(m.Tangent(x, y, 3.8, m.Toward(-10), 0.8, 2.6, 2.6), "#3a2019");
        m.VentAt(new(x, y, 13));
        if (a.Wealth >= 3)
        {
            m.At(-w * 0.62, 0);
            var wing = new Block(-w * 0.86, -d * 0.2, 0, w * 0.36, d * 0.62, 1.4);
            var (wf, _) = m.Gabled(wing, true, rise * 0.5, 1.2, Stuff.Shingle, a.Color, Stuff.Boards, "#a87b4c", "#5d412b", 1.8);
            m.Window(wf, wf.W / 2, 3, 3.4, 5, Head.Flat, "#d9b98a", null, true);
        }
        if (a.Wealth >= 1) Pine(m, -w * 0.6, -d * 0.5, 9);
        m.Woodpile(w * 0.3, -d / 2 - 9, 6);
    }

    /// <summary>A block of salt with bottle glass in its walls and a coping in the color of the race, beside its pans of brine.</summary>
    private static void SaltBlock(HouseModel m, Lot a)
    {
        m.Yard("#efe3dc", a.W * 0.8, a.W * 0.64, 0.8);
        double w = a.W * 0.92, d = a.W * 0.72, h = a.H * 0.94;
        // The pans.
        string[] brine = ["#f3b9b4", "#e88f8c", "#fbf6f0", "#8fc7c4", "#f0cfa8"];
        for (var i = 0; i < 2 + a.Wealth; i++)
        {
            double x = -w * 0.6 + i % 4 * 9.4, y = -d / 2 - 12 - i / 4 * 7;
            m.At(x + 4, y + 3, -40);
            var pan = new Block(x, y, 0, 8.4, 6, 0.9);
            m.Fill(m.Lid(pan), "#ffffff");
            m.Fill(m.Front(pan), "#d6c5bd");
            m.Box(m.Lid(pan), 0.8, 0.8, 6.8, 4.4, brine[(i + a.Variant) % brine.Length], 0.1);
            m.Box(m.Lid(pan), 1.4, 3, 3, 0.8, "#ffffff", 0.3);
        }
        m.At(0, 0);
        var b = Block.Centred(w, d, h);
        var (front, side) = m.Walls(b, Stuff.Plain, "#f6eeea", true);
        foreach (var f in (Face[])[front, side]) Blocks(f);
        Coping(b);
        var windows = new Openings(3.6, 4.6, Head.Flat, "#fffaf5", a.Color, null, 0, 5.4);
        m.Facade(front, windows, a.Floors, h * 0.46, true);
        m.Facade(side, windows, a.Floors, h * 0.46, false);
        // Rows of bottle ends.
        foreach (var f in (Face[])[front, side])
            for (var u = 3.0; u < f.W - 2; u += 3.6) Disc(m, f, u, h - 4.4, 1.05, ((int)(u / 3.6) % 3) switch { 0 => "#4fb0aa", 1 => "#7fd0c4", _ => "#e59a94" }, 0.3);
        if (a.Wealth >= 2)
        {
            m.At(0, 0, 20);
            var up = new Block(w * 0.02, -d * 0.12, h, w * 0.42, d * 0.56, a.H * 0.42 + 2);
            var (f, s) = m.Walls(up, Stuff.Plain, "#f6eeea", true);
            Blocks(f); Blocks(s);
            Coping(up);
            m.Facade(f, windows with { Sill = 2.6, H = 3.6 }, 1, 9, false);
        }
        m.At(0, 0, 21).Chimney(-w * 0.28, d * 0.16, h, h + 7, "#ecd5cd", Stuff.Plain, 3.8);
        void Blocks(Face f)
        {
            var row = 0;
            for (var v = 0.0; v < f.H; v += 4.2, row++)
            {
                for (var u = row % 2 * -3.5; u < f.W; u += 7)
                {
                    if (m.Next() < 0.36) m.Box(f, u, v, 7, 4.2, m.Pick("#f4d3cd", "#ffffff", "#eac3bd"));
                    m.Line(f, u, v, u, v + 4.2, "#c9a9a4", 0.5);
                }
                m.Line(f, 0, v, f.W, v, "#c9a9a4", 0.6);
            }
        }
        void Coping(Block of)
        {
            var c = new Block(of.X - 1.2, of.Y - 1.2, of.Top, of.W + 2.4, of.D + 2.4, 2.4);
            m.Fill(m.Front(c), a.Color);
            m.Fill(m.Side(c), a.Color);
            m.Fill(m.Lid(c), a.Color, 0.1);
            m.Fill(m.Lid(c with { X = c.X + 1.8, Y = c.Y + 1.8, W = c.W - 3.6, D = c.D - 3.6 }), "#e9dcd6", -0.3);
        }
        m.Jar(w * 0.42, -d / 2 - 4, "#6fc0b8", 1.1);
    }

    /// <summary>Walls an arm thick that lean in, with a text set in dark and pale stones, slits for windows and cloth for shade.</summary>
    private static void WrittenWalls(HouseModel m, Lot a)
    {
        m.Yard("#d2a56c", a.W * 0.78, a.W * 0.62);
        double w = a.W, d = a.W * 0.76, h = a.H * 1.02, lean = 0.13;
        var stone = m.Pick("#c98f62", "#bd8258", "#d59f70");
        const string dark = "#6b4232", pale = "#f0d3a4";
        m.At(0, 0);
        var low = Tapered(0, 0, 0, w, d, h);
        if (a.Wealth >= 2) Tapered(w * 0.1, d * 0.08, h, w * 0.5, d * 0.5, a.H * 0.5);
        if (a.Wealth >= 4) Tapered(w * 0.14, d * 0.1, h + a.H * 0.5, w * 0.27, d * 0.28, a.H * 0.36);
        m.VentAt(new(-w * 0.26, d * 0.2, h + 1));
        Face Tapered(double x, double y, double z, double wide, double deep, double high)
        {
            var b = new Block(x - wide / 2, y - deep / 2, z, wide, deep, high);
            var i = high * lean;
            m.Walls(b with { H = 0.01 }, Stuff.Plain, stone);
            (double, double)[] Shape(double u) => [(0, 0), (u, 0), (u - i, high), (i, high)];
            var front = m.FaceOf(new(b.X, b.Y, z), new(1, 0, 0), new(0, i, high), Shape(wide));
            var s = m.Side(b);
            var side = m.FaceOf(s.O, s.U, new P3(0, 0, high) - s.U.Cross(new(0, 0, 1)) * i, Shape(deep));
            foreach (var f in (Face[])[front, side])
            {
                m.Cover(f, Stuff.Stone, stone);
                // The writing: bands of stones, each row a line of its text.
                for (var row = 0; row < (high > 15 ? 3 : 2); row++)
                {
                    var v = high * 0.52 + row * 2.6;
                    if (v > high - 4) break;
                    for (var u = i + 2.0; u < f.W - i - 2; u += 2)
                        if (m.Next() < 0.62) m.Box(f, u, v, m.Next() < 0.3 ? 3.6 : 1.6, 1.7, m.Next() < 0.55 ? dark : pale);
                }
                m.Box(f, 0, high - 2.6, f.W, 2.6, a.Color);
                m.Box(f, 0, high - 3.2, f.W, 0.6, stone, -0.5);
                var n = Math.Max(1, (int)(f.W / 10));
                for (var k = 0; k < n; k++)
                    if (f != front || z > 0 || k != n / 2) m.Box(f, (k + 0.5) * f.W / n - 0.8, high * 0.16, 1.6, high * 0.28, "#33211b");
            }
            var lid = new Block(b.X + i, b.Y + i, z, wide - 2 * i, deep - 2 * i, high);
            m.Fill(m.Lid(lid), a.Color, 0.1);
            m.Fill(m.Lid(lid with { X = lid.X + 1.8, Y = lid.Y + 1.8, W = lid.W - 3.6, D = lid.D - 3.6 }), stone, -0.3);
            return front;
        }
        m.Door(low, w / 2, 5.6, 8.8, Head.Round, "#4e3a63", pale);
        // A sail of cloth over the way in.
        m.At(0, -d / 2 - 4, 6).Sheet("#4e3a63", 0.1, new(-w * 0.26, -d / 2 - 9, 9), new(w * 0.26, -d / 2 - 9, 9), new(w * 0.2, -d / 2 + 1, 12.6), new(-w * 0.2, -d / 2 + 1, 12.6));
        foreach (var s in (int[])[-1, 1]) m.Pole(HouseModel.Wood, 0.9, new(s * w * 0.26, -d / 2 - 9, 0), new(s * w * 0.26, -d / 2 - 9, 9.2));
        m.Light(new(-w * 0.32, -d / 2 - 4, 5), 1, "#ffd27a");
        m.Jar(w * 0.42, -d / 2 - 5, "#8f4f38", 1.1);
    }

    /// <summary>A walled yard under the open sky, seen from above: a store and a room to sleep in, a tree, jars and mats.</summary>
    private static void OpenYard(HouseModel m, Lot a)
    {
        m.Yard("#cda765", a.W * 0.82, a.W * 0.68);
        double w = a.W * 1.12, d = a.W * 0.96, wall = 6 + a.Wealth * 0.5;
        var clay = m.Pick("#e4bf83", "#dab276", "#ecca94");
        // The floor and the inner sides of the two far walls.
        m.At(0, 0, -60);
        m.Fill(m.Lid(Block.Centred(w, d, 0.3)), "#d9b778", 0.1);
        m.Fill(m.Lid(new(-w * 0.12, -d * 0.36, 0.4, w * 0.3, d * 0.22, 0)), a.Color, 0.2);
        m.Fill(m.Lid(new(-w * 0.09, -d * 0.33, 0.5, w * 0.24, d * 0.16, 0)), "#f0dcae");
        var back = new Block(-w / 2, d / 2 - 2, 0, w, 2, wall);
        Wall(back);
        // The side wall that is farther away is the one that is not seen from outside.
        var far = m.Turn > 0 ? new Block(-w / 2, -d / 2, 0, 2, d, wall) : new Block(w / 2 - 2, -d / 2, 0, 2, d, wall);
        var near = m.Turn > 0 ? new Block(w / 2 - 2, -d / 2, 0, 2, d, wall) : new Block(-w / 2, -d / 2, 0, 2, d, wall);
        m.At(0, 0, -50);
        Wall(far);
        Room(-w * 0.28, d * 0.2, w * 0.36, d * 0.42, a.H * 0.9, true);
        if (a.Wealth >= 2) Room(w * 0.26, d * 0.24, w * 0.32, d * 0.36, a.H * 0.7, false);
        // The tree in the yard.
        double tx = w * 0.12, ty = -d * 0.02;
        m.At(tx, ty).Pole("#7a5c3e", 1.8, new(tx, ty, 0), new(tx + 1, ty, 7), new(tx, ty, 11));
        m.Leaves("#8aa03e", (new(tx - 3.4, ty, 12), 3.6), (new(tx + 3.6, ty, 12), 3.8), (new(tx, ty, 15), 4.4));
        m.Jar(-w * 0.3, -d * 0.2, "#b5653b", 0.9);
        m.At(0, -d / 2, 30);
        Wall(near);
        var front = new Block(-w / 2, -d / 2, 0, w, 2, wall);
        Wall(front);
        var face = m.Front(front);
        for (var u = 2.0; u < w - 3; u += 5) m.Fill(face, a.Color, 0, (u, wall * 0.5), (u + 1.5, wall * 0.26), (u + 3, wall * 0.5), (u + 1.5, wall * 0.74));
        // The gate, with the disc of the sun over it.
        m.Walls(new(-3.6 + w * 0.2, -d / 2 - 0.6, 0, 9.6, 3, wall + 4.4), Stuff.Plaster, clay, true);
        var gate = m.Front(new(-3.6 + w * 0.2, -d / 2 - 0.6, 0, 9.6, 3, wall + 4.4));
        m.Door(gate, 4.8, 5.4, 7.4, Head.Round, a.Color, "#f3dcae");
        var (sx, sz) = (w * 0.2 + 1.2, wall + 7.4);
        m.Pole(HouseModel.Gold, 0.7, new(sx - 4, -d / 2, sz), new(sx + 4, -d / 2, sz));
        m.Pole(HouseModel.Gold, 0.7, new(sx, -d / 2, sz - 4), new(sx, -d / 2, sz + 4));
        m.Light(new(sx, -d / 2, sz), 1.7, "#ffd23e");
        void Wall(Block b)
        {
            m.Walls(b, Stuff.Plaster, clay, true);
            m.Fill(m.Lid(b), "#f5dfb0", 0.2);
        }
        void Room(double x, double y, double wide, double deep, double high, bool sleeps)
        {
            var b = new Block(x - wide / 2, y - deep / 2, 0, wide, deep, high);
            m.At(x, y);
            var (f, s) = m.Walls(b, Stuff.Plaster, clay, true);
            m.Hipped(b, Stuff.Tile, a.Color, "#8a6a3c", (-1.6, 0), (deep * 0.5, deep * 0.24));
            m.Window(s, s.W / 2, high * 0.5, 3, 3.6, Head.Round, "#f3dcae");
            if (sleeps) m.Door(f, f.W * 0.5, 4.6, Math.Min(high - 2, 7.6), Head.Round, "#7a5636", "#f3dcae");
            else m.Window(f, f.W * 0.5, high * 0.4, 3, 3.8, Head.Round, "#f3dcae");
            if (sleeps) m.VentAt(new(x, y, high + deep * 0.24));
        }
    }

    /// <summary>Woven houses that hang in a great tree over a platform with a rail, with a rope ladder and lights; the richer the more.</summary>
    private static void Hanging(HouseModel m, Lot a)
    {
        m.Yard("#5f7a45", a.W * 0.6, a.W * 0.5);
        double z = a.H * 0.62 + 3, r = a.W * 0.44, crown = z + a.H * 0.7 + a.W * 0.42;
        const string bark = "#7d6148";
        // The trunk, with its roots, and the crown behind the houses.
        m.At(0, 6);
        m.Round(0, 3, bark, [(a.W * 0.2, 0), (a.W * 0.12, 3), (a.W * 0.09, z), (a.W * 0.08, crown)], 12);
        m.Strands(0, 3, (a.W * 0.13, 2), (a.W * 0.085, z), 7, "#5b4433", 0.7, 1, true);
        foreach (var x in (int[])[-1, 1]) m.Pole(bark, a.W * 0.05, new(0, 3, crown * 0.7), new(x * r * 0.8, 5, crown * 0.98));
        m.Leaves("#4d8646", (new(-r * 0.95, 4, crown), r * 0.5), (new(r * 0.95, 4, crown), r * 0.5), (new(-r * 0.4, 6, crown + r * 0.36), r * 0.58), (new(r * 0.45, 6, crown + r * 0.4), r * 0.56), (new(0, 2, crown + r * 0.62), r * 0.5));
        // The platform.
        m.At(0, 0);
        m.Round(0, 0, "#8a6741", [(r * 0.2, z - 5), (r * 0.9, z - 1.4)], 16, 1, false);
        m.Round(0, 0, "#b08654", [(r * 1.06, z - 1.4), (r * 1.06, z), (0, z)], 20, 1, false);
        m.Ring(0, 0, r * 0.7, z, "#8a6741", 0.5);
        var pods = a.Wealth >= 3 ? 3 : a.Wealth >= 1 ? 2 : 1;
        for (var i = 0; i < pods; i++)
        {
            double x = pods == 1 ? 0 : (i - (pods - 1) / 2.0) * r * (pods == 2 ? 0.98 : 0.86), y = pods == 3 && i == 1 ? -r * 0.34 : -r * 0.1;
            var size = r * (pods == 1 ? 0.5 : pods == 2 ? 0.42 : 0.36);
            Pod(x, y, size, a.H * 0.62 + size * 0.6, i == 0);
        }
        // The rail at the front.
        m.At(0, -r, 8);
        m.Ring(0, 0, r * 1.05, z + 3.6, "#d0a870", 0.9);
        m.Ring(0, 0, r * 1.05, z + 1.9, "#d0a870", 0.6);
        for (var i = 0; i < 9; i++) { var p = Toward(m, -84 + i * 21, r * 1.05); m.Pole("#a37b4b", 0.9, p + new P3(0, 0, z), p + new P3(0, 0, z + 4)); }
        // The rope ladder.
        var foot = Toward(m, -20, r * 1.08);
        var along = Across(m, -20);
        foreach (var s in (int[])[-1, 1]) m.Pole("#d0b98a", 0.6, foot + along * (s * 1.5) + new P3(0, 0, z), foot + along * (s * 1.7));
        for (var k = 1.2; k < z - 1; k += 1.9) m.Pole("#b8935e", 0.7, foot - along * 1.6 + new P3(0, 0, k), foot + along * 1.6 + new P3(0, 0, k));
        m.Bush(-a.W * 0.34, -a.W * 0.24, 3, "#4f8a4a");
        m.VentAt(new(r * 0.4, 0, z + a.H + 6));
        void Pod(double x, double y, double size, double h, bool door)
        {
            m.At(x, y, 3);
            m.Pole("#d0b98a", 0.8, new(x, y, z + h), new(x, y + 1, crown));
            (double R, double Z)[] line = [(size * 0.6, z + 0.4), (size, z + h * 0.24), (size * 0.98, z + h * 0.5)];
            m.Round(x, y, "#cfa66a", line, 16, 1, false);
            for (var i = 1; i < 6; i++) m.Ring(x, y, size * (i < 2 ? 0.86 : 1), z + h * 0.09 * i, "#9c7743", 0.5);
            m.Strands(x, y, (size * 0.98, z + h * 0.24), (size * 0.98, z + h * 0.5), 9, "#9c7743", 0.5, 1, true);
            m.Round(x, y, a.Color, [(size * 1.2, z + h * 0.46), (size * 0.86, z + h * 0.72), (size * 0.36, z + h * 0.94), (0, z + h)], 18, 1, false);
            m.Strands(x, y, (size * 1.2, z + h * 0.46), (size * 0.86, z + h * 0.72), (int)(size * 3), a.Color, 0.7);
            m.Strands(x, y, (size * 0.86, z + h * 0.72), (size * 0.36, z + h * 0.94), (int)(size * 2), a.Color, 0.7);
            m.Ring(x, y, size * 1.2, z + h * 0.46, "#e0b26a", 0.9);
            var f = m.Tangent(x, y, size + 0.3, m.Toward(-8), z + 0.6, size * 1.2, h * 0.5);
            if (door) m.Door(f, f.W / 2, Math.Min(5, size), Math.Min(8, h * 0.42), Head.Round, "#5a4029", "#f0d9a4");
            else m.Window(f, f.W / 2, h * 0.14, 3, 3.4, Head.Round, "#f0d9a4", null, true);
            m.Light(new(x + size * 1.1, y - 2, z + h * 0.36), 0.8, "#ffd66b");
        }
    }

    /// <summary>A house of planks on posts over water, with a deck, a ladder, nets and a boat.</summary>
    private static void Posts(HouseModel m, Lot a)
    {
        m.Yard("#5f9aa0", a.W * 0.84, a.W * 0.68, 0.85);
        m.Yard("#79b3b4", a.W * 0.6, a.W * 0.44, 0.6);
        double w = a.W * 0.92, d = a.W * 0.66, z = 7 + a.Wealth * 0.6, h = a.H * 0.72;
        var planks = m.Pick("#b98f62", "#a98056", "#c6a077");
        const string post = "#5f4a38";
        void House(double x, double y, double wide, double deep, double high, bool door)
        {
            m.At(x, y);
            var deck = new Block(x - wide / 2 - 3, y - deep / 2 - (door ? 6 : 2), z - 1.4, wide + 6, deep + (door ? 8 : 4), 1.4);
            for (var i = 0; i < 4; i++)
                foreach (var py in (double[])[deck.Y + deck.D - 1, deck.Y + 1])
                    m.Pole(post, 1.7, new(deck.X + 1 + i * (deck.W - 2) / 3, py, -1), new(deck.X + 1 + i * (deck.W - 2) / 3, py, z - 1));
            m.Walls(deck, Stuff.Planks, "#9a7a55", true);
            for (var i = 1; i < 6; i++) m.Line(m.Lid(deck), 0, i * deck.D / 6, deck.W, i * deck.D / 6, "#6d543b", 0.45);
            var b = new Block(x - wide / 2, y - deep / 2, z, wide, deep, high);
            var (front, side) = m.Gabled(b, false, deep * 0.56, 3.4, Stuff.Shingle, a.Color, Stuff.Boards, planks, "#6b5038", 1.8);
            var windows = new Openings(4, 4.6, Head.Flat, "#ecdcba", "#d8c08d", Lighter(a.Color, 0.2), 0.5, 4);
            m.Facade(front, windows, 1, 12, door);
            m.Facade(side, windows with { Shutter = null }, 1, 12, false);
            if (door) m.VentAt(new(x + wide * 0.26, y, z + high + deep * 0.56));
        }
        if (a.Wealth >= 3) House(w * 0.86, d * 0.4, w * 0.44, d * 0.62, h * 0.7, false);
        House(0, 0, w, d, h, true);
        // The chimney of clay, the ladder and the net on the rail.
        m.At(0, 0, 40).Chimney(w * 0.26, d * 0.1, z + h + d * 0.3, z + h + d * 0.56 + 4, "#b9785a", Stuff.Plain, 3.8);
        double y0 = -d / 2 - 6;
        m.At(0, y0, 8);
        foreach (var x in (double[])[-w * 0.3, -w * 0.3 + 3.4]) m.Pole("#8a6b49", 0.9, new(x, y0 - 3, -1), new(x, y0, z + 2));
        for (var k = 1; k < z; k += 2) m.Pole("#8a6b49", 0.8, new(-w * 0.3, y0 - 3 + 3.0 * k / z, k), new(-w * 0.3 + 3.4, y0 - 3 + 3.0 * k / z, k));
        foreach (var x in (double[])[w * 0.04, w * 0.24, w * 0.46]) m.Pole("#8a6b49", 1, new(x, y0, z), new(x, y0, z + 5));
        m.Pole("#8a6b49", 0.8, new(w * 0.04, y0, z + 4.6), new(w * 0.46, y0, z + 4.6));
        for (var i = 0; i < 6; i++) { var x = w * (0.06 + i * 0.065); m.Pole("#e9dfc0", 0.4, new(x, y0, z + 4.6), new(x + 2.6, y0, z - 0.6)); m.Pole("#e9dfc0", 0.4, new(x + 2.6, y0, z + 4.6), new(x, y0, z - 0.6)); }
        if (a.Wealth >= 1)
        {
            double bx = w * 0.2, by = -d / 2 - 14;
            m.At(bx, by);
            m.Sheet("#8d5b3a", 0, new(bx - 8, by, 2.6), new(bx + 8, by, 2.6), new(bx + 5.4, by - 1, 0), new(bx - 5.4, by - 1, 0));
            m.Sheet("#3a2a20", 0, new(bx - 7.4, by, 2.6), new(bx + 7.4, by, 2.6), new(bx + 5, by + 2, 2.7), new(bx - 5, by + 2, 2.7));
            m.Pole(a.Color, 0.9, new(bx - 8.4, by, 2.8), new(bx + 8.4, by, 2.8));
        }
    }

    /// <summary>A bright house with arches, a loggia and strings of flags, because the next feast is always near.</summary>
    private static void Festive(HouseModel m, Lot a)
    {
        m.Yard("#b59a68", a.W * 0.72, a.W * 0.58);
        var wash = m.Pick("#f2c46d", "#eaa07a", "#f4dca0", "#a9c9b8");
        double w = a.W * 0.92, d = a.W * 0.72, h = a.H * 1.04, rise = a.W * 0.3;
        var windows = new Openings(3.8, 5.4, Head.Round, "#fff3d6", "#3f7077", m.Pick("#3f7f86", "#c4553f", "#5a7d4c"), 0.5);
        m.At(0, 0);
        m.Walls(Block.Centred(w + 1.4, d + 1.4, 2), Stuff.Stone, "#c9b795");
        var b = Block.Centred(w, d, h);
        var (front, side) = m.Walls(b, Stuff.Plaster, wash);
        foreach (var f in (Face[])[front, side])
        {
            m.Box(f, 0, h - 2, f.W, 2, "#fff3d6");
            if (a.Floors == 2) m.Box(f, 0, h * 0.47, f.W, 1.2, "#fff3d6");
            for (var v = 2.0; v < h - 3; v += 3.4) m.Box(f, f.O.X < 0 && f == front ? 0 : f.W - 1.8, v, 1.8, 1.8, "#fff3d6");
        }
        m.Facade(front, windows, a.Floors, h * 0.49, true);
        m.Facade(side, windows, a.Floors, h * 0.49, false);
        m.Hipped(b, Stuff.Tile, a.Color, "#8a5a38", (-3.4, -0.8), (d * 0.5, rise));
        m.At(0, 0, 30).Chimney(w * 0.22, d * 0.14, h + rise * 0.3, h + rise + 4, "#e6c79a", Stuff.Plaster, 4);
        // A look-out on the roof of a rich house.
        var top = h + rise;
        if (a.Wealth >= 3)
        {
            var up = Block.Centred(9, 9, 8, top - 3);
            m.At(0, 0, 32);
            var (f, s) = m.Walls(up, Stuff.Plaster, wash);
            m.Window(f, 4.5, 2, 3.6, 5, Head.Round, "#fff3d6", null, true);
            m.Window(s, 4.5, 2, 3.6, 5, Head.Round, "#fff3d6", null, true);
            m.Hipped(up, Stuff.Tile, a.Color, "#8a5a38", (-1.6, 0), (4.5, 5));
            top = up.Top + 5;
        }
        m.At(0, 0, 33);
        m.Banner(0, 0, top - 1, 11, "#f0b43a", 9);
        // The strings of flags, from the eaves to two poles.
        string[] flags = [a.Color, "#f0b43a", "#3f8f96", "#fff3d6", "#d9603f"];
        m.At(0, -d / 2 - 8, 10);
        var y = -d / 2 - 8;
        foreach (var s in (int[])[-1, 1])
        {
            P3 from = new(s * w * 0.56, y, h * 0.8 + 3), to = new(0, -d / 2 - 1, h - 1);
            m.Pole(HouseModel.Wood, 1, new(from.X, y, 0), from + new P3(0, 0, 1));
            P3 Rope(double t) => from + (to - from) * t - new P3(0, 0, Math.Sin(t * Math.PI) * 3);
            m.Pole("#6b5a42", 0.5, [.. Enumerable.Range(0, 9).Select(i => Rope(i / 8.0))]);
            for (var i = 0; i < 7; i++)
            {
                P3 p = Rope((i + 0.5) / 7.5), q = Rope((i + 1.1) / 7.5);
                m.Sheet(flags[(i + (s > 0 ? 2 : 0)) % flags.Length], 0.2, p, q, (p + q) * 0.5 - new P3(0, 0, 2.8));
            }
        }
        m.Bush(-w * 0.34, -d / 2 - 4, 2.2, "#6a9448", "#e2506a");
        m.Barrel(w * 0.36, -d / 2 - 4, 0.9);
    }

    /// <summary>A white house without a sharp corner: rounded walls, a barrel vault for a roof, and a rail wherever one could fall.</summary>
    private static void Vaulted(HouseModel m, Lot a)
    {
        m.Yard("#a8a27e", a.W * 0.7, a.W * 0.58);
        double w = a.W * 0.84, d = a.W * 0.78, h = a.H * 0.8, up = w * 0.42;
        var white = m.Pick("#f2ede2", "#e9e4d8", "#f3e6d2");
        const string teal = "#4f8d8a";
        if (a.Wealth >= 2) Vault(w * 0.62, d * 0.12, w * 0.5, d * 0.66, h * 0.7, false);
        Vault(0, 0, w, d, h, true);
        void Vault(double x, double y, double wide, double deep, double high, bool main)
        {
            m.At(x, y);
            var b = new Block(x - wide / 2, y - deep / 2, 0, wide, deep, high);
            var rise = wide * 0.44;
            var (_, side) = m.Walls(b, Stuff.Plaster, white);
            // The vault, in strips from one eaves to the other.
            const int n = 12;
            P3 At(double t, double py, double grow) => new(x - Math.Cos(t * Math.PI) * (wide / 2 + grow), py, high + Math.Sin(t * Math.PI) * (rise + grow));
            for (var i = 0; i < n; i++)
            {
                P3 p = At(i / (double)n, b.Y - 1.6, 1.4), q = At((i + 1) / (double)n, b.Y - 1.6, 1.4);
                var strip = m.FaceOf(q, new(0, 1, 0), p - q, (0, 0), (deep + 3.2, 0), (deep + 3.2, (p - q).Length), (0, (p - q).Length));
                // Its normal looks out of the vault on both sides.
                m.Fill(strip, a.Color);
                for (var u = i % 2 * 2.5; u < strip.W; u += 5) m.Line(strip, u, 0, u, strip.H, a.Color, 0.5, -0.35);
                m.Line(strip, 0, 0, strip.W, 0, a.Color, 0.5, -0.3);
            }
            (double, double)[] Arc(double grow) => [.. Enumerable.Range(0, 15).Select(i => (wide / 2 + Math.Cos(i * Math.PI / 14) * (wide / 2 + grow), high + Math.Sin(i * Math.PI / 14) * (rise + grow)))];
            var end = m.Front(b with { Y = b.Y - 1.6 });
            m.Fill(end with { Shape = Arc(1.4) }, a.Color, 0.25);
            m.Cover(m.Front(b with { Y = b.Y - 1.6 }) with { Shape = [(0, 0), (wide, 0), .. Arc(-0.6)] }, Stuff.Plaster, white);
            var front = end with { Shape = [(0, 0), (wide, 0), .. Arc(-0.6)] };
            m.Box(front, 0, 0, wide, 2, teal, 0.1);
            m.Box(side, 0, 0, side.W, 2, teal, 0.1);
            var windows = new Openings(4, 4.8, Head.Round, "#ffffff", teal, null, 0.4, 4.6, 12);
            m.Facade(front, windows, 1, 12, main);
            m.Facade(side, windows, 1, 12, false);
            // A round window in the arch.
            Disc(m, front, wide / 2, high + rise * 0.42, wide * 0.12, "#ffffff", 0.2);
            Disc(m, front, wide / 2, high + rise * 0.42, wide * 0.09, HouseModel.Glow, 0.5);
            m.Line(front, wide / 2 - wide * 0.09, high + rise * 0.42, wide / 2 + wide * 0.09, high + rise * 0.42, "#ffffff", 0.7);
            m.Line(front, wide / 2, high + rise * 0.42 - wide * 0.09, wide / 2, high + rise * 0.42 + wide * 0.09, "#ffffff", 0.7);
        }
        m.At(0, 0, 40).Round(w * 0.2, d * 0.16, white, [(2.2, h + up * 0.7), (2, h + up + 5), (2.6, h + up + 5.4), (0, h + up + 7)], 12, 1, false);
        m.VentAt(new(w * 0.2, d * 0.16, h + up + 7));
        // The rail, and the basin to test the water in.
        double y0 = -d / 2 - 7;
        m.At(-w * 0.34, y0);
        m.Pole("#ffffff", 1.4, new(-w * 0.56, y0 + 5, 0), new(-w * 0.56, y0 + 5, 4), new(-w * 0.52, y0, 4.6), new(-w * 0.2, y0, 4.6), new(-w * 0.16, y0, 4), new(-w * 0.16, y0, 0));
        m.Pole("#ffffff", 1.1, new(-w * 0.36, y0, 0), new(-w * 0.36, y0, 4.4));
        m.At(w * 0.34, y0 + 1).Round(w * 0.34, y0 + 1, "#dcd6c8", [(1.4, 0), (1.2, 3), (3, 4.6), (2.4, 4.4), (0, 4)], 12, 1, false);
        m.Ring(w * 0.34, y0 + 1, 1.8, 4.6, "#6fb6c0", 1.2);
        if (a.Wealth >= 1) m.Bush(-w * 0.6, -d * 0.3, 2.8, "#739a58", "#ffffff");
    }

    /// <summary>A house of the town under a steep roof, with a lantern of glass on top that is never dark.</summary>
    private static void LampTower(HouseModel m, Lot a)
    {
        m.Yard("#7d7a86", a.W * 0.68, a.W * 0.56);
        double w = a.W * 0.86, d = a.W * 0.74, h = a.H * 1.04, rise = a.W * 0.3;
        var wall = m.Pick("#d8cfe0", "#e4dccb", "#c9c6da", "#e9d9dc");
        const string dark = "#4a3c5c";
        m.At(0, 0);
        m.Walls(Block.Centred(w + 1.6, d + 1.6, 2.6), Stuff.Stone, "#8d8896");
        var b = Block.Centred(w, d, h);
        var (front, side) = m.Walls(b, Stuff.Plaster, wall);
        foreach (var f in (Face[])[front, side])
        {
            m.Timber(f, dark, h / a.Floors, 1.2);
            m.Box(f, 0, h - 1.6, f.W, 1.6, dark);
        }
        var windows = new Openings(3.8, 5.6, Head.Pointed, "#f7e9c0", dark, null, 1, 4.4, 10.5);
        m.Facade(front, windows, a.Floors, h * 0.48, true);
        m.Facade(side, windows, a.Floors, h * 0.48, false);
        m.Hipped(b, Stuff.Tile, a.Color, dark, (-2.8, -0.6), (w * 0.12, rise * 0.72), (w * 0.26, rise));
        // The lantern.
        double z = h + rise, r = 3.4 + a.W * 0.045, glass = 5 + a.W * 0.1;
        m.At(0, 0, 34);
        m.Light(new(0, 0, z + glass * 0.5), r * 1.5, "#ffdf7a");
        m.Round(0, 0, dark, [(r + 1.2, z - 1.6), (r + 1.2, z)], 8, 1, false);
        m.Round(0, 0, "#ffe48a", [(r, z), (r, z + glass)], 8, 1, false);
        m.Round(0, 0, "#fffbe0", [(r * 0.5, z + 0.6), (r * 0.5, z + glass - 0.6)], 8, 1, false);
        m.Strands(0, 0, (r, z), (r, z + glass), 5, dark, 0.9, 1, true);
        m.Ring(0, 0, r, z + glass * 0.5, dark, 0.6);
        m.Round(0, 0, a.Color, [(r + 1.4, z + glass), (r * 0.6, z + glass + r * 0.9), (0.6, z + glass + r * 2.1)], 8, 1, false);
        m.Round(0, 0, HouseModel.Gold, [(0.7, z + glass + r * 2), (1.1, z + glass + r * 2 + 1.4), (0, z + glass + r * 2 + 4)], 8, 1, false);
        m.At(0, 0, 33).Chimney(w * 0.28, d * 0.16, h + rise * 0.3, h + rise + 3, "#9a7f8e", Stuff.Brick, 4);
        // Dormers with a light, and lamps on brackets.
        if (a.Wealth >= 2)
        {
            m.At(0, 0, 36);
            foreach (var x in (double[])[-w * 0.26, w * 0.2])
            {
                var (f, _) = m.Gabled(new(x - 2.8, -d / 2 - 0.4, h + rise * 0.16, 5.6, 6, 4), true, 4, 0.9, Stuff.Tile, a.Color, Stuff.Plain, wall, dark, 0.9);
                m.Window(f, 2.8, 1, 2.6, 4, Head.Pointed, "#f7e9c0", null, true);
            }
        }
        double lx = -w * 0.5, ly = -d / 2 - 6;
        m.At(lx, ly).Pole(HouseModel.Iron, 1, new(lx, ly, 0), new(lx, ly, 11), new(lx + 2.6, ly, 12));
        m.Light(new(lx + 2.8, ly, 10), 1.3, "#ffdf7a");
        if (a.Wealth >= 1) m.Bush(w * 0.44, -d / 2 - 4, 2.4, "#59805e", "#e9a7d8");
    }

    /// <summary>A low house whose roof comes down to the ground and keeps the air in, without a window, beside its post of scented cords.</summary>
    private static void Close(HouseModel m, Lot a)
    {
        m.Yard("#6f7b45", a.W * 0.78, a.W * 0.58);
        double w = a.W * 1.04, d = a.W * 0.82, h = 2.6 + a.Wealth * 0.5, rise = a.H * 0.52 + a.W * 0.22;
        var moss = Darker(a.Color, 0.16);
        m.At(0, 0);
        var b = Block.Centred(w, d, h);
        m.Walls(b.Grow(0.6), Stuff.Stone, "#857f72");
        (double In, double Up)[] rings = [(-2.6, -1), (d * 0.16, rise * 0.58), (d * 0.34, rise * 0.9), (d * 0.5, rise)];
        m.Hipped(b, Stuff.Thatch, moss, "#5d4c34", rings);
        // Moss and small growth on the roof.
        m.At(0, 0, 20);
        for (var i = 0; i < 4 + a.Wealth; i++)
        {
            double x = m.Between(-w * 0.34, w * 0.34), t = m.Between(0.1, 0.5);
            m.Leaves(Lighter(a.Color, 0.06), (new(x, -d / 2 + d * 0.16 * t * 2, h + rise * 0.58 * t * 2), m.Between(1, 1.9)));
        }
        m.Pole("#6b5538", 2, new(-(w - d) / 2 - 1.4, 0, h + rise + 0.4), new((w - d) / 2 + 1.4, 0, h + rise + 0.4));
        m.VentAt(new((w - d) / 4, 0, h + rise + 1));
        // The way in: a porch of its own with a leather curtain.
        double pw = 10 + a.Wealth * 0.6, ph = 7 + a.Wealth * 0.4;
        m.At(0, -d / 2 - 4, 6);
        var porch = new Block(-pw / 2, -d / 2 - 5, 0, pw, d * 0.4, ph - 1);
        var (front, _) = m.Gabled(porch, true, pw * 0.44, 1.8, Stuff.Thatch, moss, Stuff.Boards, "#7a6246", "#5d4c34", 2);
        m.Door(front, pw / 2, 5, ph - 0.4, Head.Flat, "#6a3f2c", "#a08a62");
        for (var i = 0; i < 4; i++) m.Line(front, pw / 2 - 1.8 + i * 1.2, 0.4, pw / 2 - 1.8 + i * 1.2, 2.4, "#d9b98a", 0.4);
        // The post of news.
        double x0 = w * 0.56, y0 = -d * 0.42;
        m.At(x0, y0).Pole("#7a5f42", 1.9, new(x0, y0, 0), new(x0, y0, 12 + a.Wealth * 1.4));
        m.Pole("#7a5f42", 1.1, new(x0 - 3.4, y0, 10), new(x0 + 3.4, y0, 10));
        string[] cords = ["#c4573f", "#e8d9a8", a.Color, "#4f7f8c"];
        for (var i = 0; i < 4; i++) m.Pole(cords[i], 0.8, new(x0 - 3 + i * 2, y0, 10), new(x0 - 3 + i * 2, y0, 4.4 + i % 2 * 1.6));
        m.Bush(-w * 0.5, -d * 0.4, 3, "#5c7d3c");
        if (a.Wealth >= 3) Pine(m, -w * 0.58, d * 0.1, 15);
    }

    /// <summary>Two houses that have grown into one: a high gable in the color of the race and a lower pale one, with one door between them.</summary>
    private static void Paired(HouseModel m, Lot a)
    {
        m.Yard("#a98a5e", a.W * 0.74, a.W * 0.58);
        double w = a.W * 0.52, d = a.W * 0.74, h = a.H * 0.96;
        const string pale = "#e9dcc0", earth = "#b8694a";
        // The one that is farther to the back is drawn first.
        void Half(double x, double high, double rise, string roof, string wall, string trim, bool lit)
        {
            m.At(x, 0);
            var b = new Block(x - w / 2, -d / 2, 0, w, d, high);
            m.Walls(b.Grow(0.7) with { H = 2 }, Stuff.Stone, "#a79b86");
            var (front, side) = m.Gabled(b, true, rise, 2.2, Stuff.Tile, roof, Stuff.Plaster, wall, trim);
            var windows = new Openings(3.6, 5, Head.Round, lit ? "#fff6dc" : "#f1cf9a", trim, null, lit ? 0.8 : 0.2, 5, 11);
            m.Facade(front, windows, a.Floors, high * 0.47, false);
            m.Facade(side, windows, a.Floors, high * 0.47, false);
            foreach (var f in (Face[])[front, side]) m.Box(f, 0, high - 2.6, f.W, 1.4, trim);
            // The sun of the Going and the moon of the Staying.
            Disc(m, front, w / 2, high + rise * 0.36, w * 0.12, lit ? HouseModel.Gold : "#f7f3e4", 0.3);
            if (!lit) Disc(m, front, w / 2 + w * 0.05, high + rise * 0.4, w * 0.1, wall);
        }
        Half(-w / 2 - 0.4, h, a.W * 0.42, a.Color, "#f3ead6", Darker(a.Color, 0.35), true);
        Half(w / 2 + 0.4, h * 0.84, a.W * 0.32, pale, earth, "#7a4632", false);
        // The door they share.
        m.At(0, -d / 2 - 3, 12);
        var porch = new Block(-4.6, -d / 2 - 3.4, 0, 9.2, 4.2, 9.4);
        var (door, _) = m.Walls(porch, Stuff.Plaster, "#f6eedd");
        m.Door(door, 4.6, 5.6, 8, Head.Round, a.Color, HouseModel.Gold);
        m.Fill(door, "#7a4632", 0, (4.6, 0), (7.4, 0), (7.4, 5.2), (6.6, 7.2), (4.6, 8));
        m.Hipped(porch, Stuff.Tile, a.Color, "#7a4632", (-1.2, 0), (2.1, 3.4));
        m.At(0, 0, 40).Chimney(-w / 2 + m.Turn * w * 0.18, d * 0.2, h + a.W * 0.25, h + a.W * 0.42 + 4, "#c7a582", Stuff.Brick, 4.2);
        m.Jar(-w * 0.7, -d / 2 - 5, a.Color, 1);
        m.Jar(w * 0.7, -d / 2 - 5, pale, 1);
        if (a.Wealth >= 2) m.Bush(w * 1.06, -d * 0.3, 3, "#6a9150", "#ffffff");
        if (a.Wealth >= 3) m.Bush(-w * 1.06, -d * 0.36, 3, "#5f8a4a", HouseModel.Gold);
    }

    /// <summary>A house of reed on crooked legs over a black pool, under a hood of thatch, with herbs that dry and brews that glow.</summary>
    private static void SwampHut(HouseModel m, Lot a)
    {
        m.Yard("#4d5f44", a.W * 0.78, a.W * 0.6, 0.85);
        m.Yard("#3f5a58", a.W * 0.52, a.W * 0.38, 0.8);
        double z = 7 + a.Wealth * 0.7, r = a.W * 0.36, h = a.H * 0.66;
        if (a.Wealth >= 3) Hut(a.Flip * a.W * 0.48, a.W * 0.2, r * 0.6, h * 0.72, false);
        Hut(a.Wealth >= 3 ? -a.Flip * a.W * 0.1 : 0, 0, r, h, true);
        void Hut(double x, double y, double size, double high, bool main)
        {
            m.At(x, y);
            for (var i = 0; i < 5; i++)
            {
                P3 foot = Toward(m, -80 + i * 40, size * 1.24), knee = Toward(m, -80 + i * 40, size * 1.12), top = Toward(m, -80 + i * 40, size * 0.8), at = new(x, y, 0);
                m.Pole("#54442f", 1.8, at + foot + new P3(0, 0, -1), at + knee + new P3(0, 0, z * 0.5), at + top + new P3(0, 0, z));
            }
            m.Round(x, y, "#7d6644", [(size * 1.2, z - 1.2), (size * 1.2, z), (0, z)], 18, 1, main);
            m.Round(x, y, "#b99b62", [(size * 0.96, z), (size, z + high)], 18, 1, false);
            m.Strands(x, y, (size, z), (size, z + high), 17, "#8f7443", 0.55, 1, true);
            m.Ring(x, y, size + 0.2, z + high * 0.34, "#6d5733", 0.9);
            m.Ring(x, y, size + 0.2, z + high * 0.7, "#6d5733", 0.9);
            if (main) m.Door(m.Tangent(x, y, size + 0.4, m.Toward(-14), z, 9, high), 4.5, 5, Math.Min(8, high * 0.88), Head.Round, "#4f3b28", "#d9c08a");
            foreach (var turn in main ? (double[])[-56, 34] : [-8.0])
                Glowing(m, x, y, size + 0.4, turn, z + high * 0.36, "#b7f06a");
            // The hood.
            double low = z + high - 2.6, top2 = low + size * 1.7;
            (double R, double Z)[] line = [(size * 1.44, low), (size * 1.36, low + size * 0.42), (size * 1.02, low + size * 0.98), (size * 0.5, low + size * 1.42), (0.5, top2)];
            m.Round(x, y, Darker(a.Color, 0.4), [(size * 1.36, low - 1.6), (size * 1.44, low)], 20, 1, false);
            m.Round(x, y, a.Color, line, 20, 1, false);
            for (var i = 0; i < 4; i++) m.Strands(x, y, line[i], line[i + 1], (int)(size * 2.6), a.Color, 0.7);
            m.Ring(x, y, line[1].R, line[1].Z, "#d9c08a", 0.8);
            m.Ring(x, y, line[2].R, line[2].Z, "#d9c08a", 0.8);
            m.Round(x, y, "#6d5733", [(1.3, top2 - 1), (0.9, top2 + 2.4), (0, top2 + 4)], 8, 1, false);
            if (main) m.VentAt(new(x, y, top2 + 2));
            // The herbs under the eaves.
            for (var i = 0; i < (main ? 6 : 2); i++)
            {
                var p = new P3(x, y, low - 0.6) + Toward(m, -66 + i * 26, size * 1.36);
                m.Pole("#d9c08a", 0.4, p, p - new P3(0, 0, 1.6));
                m.Leaves(m.Pick("#6f8f45", "#9a7fb0", "#a65a4a"), (p - new P3(0, 0, 2.6), 1.1));
            }
        }
        // The steps, and the pot.
        for (var i = 0; i < 4; i++) { var p = Toward(m, -16, r * (1.24 + i * 0.13)) - (a.Wealth >= 3 ? new P3(a.Flip * a.W * 0.1, 0, 0) : new P3(0, 0, 0)); m.At(p.X, p.Y, 2).Pole("#7d6644", 1.6, p - Across(m, -16) * 2.6 + new P3(0, 0, z * (1 - i / 4.0) - 1), p + Across(m, -16) * 2.6 + new P3(0, 0, z * (1 - i / 4.0) - 1)); }
        double px = a.Flip * a.W * 0.42, py = -a.W * 0.34;
        m.At(px, py).Round(px, py, "#39403c", [(1.4, 0.8), (3, 2.4), (2.6, 4.6), (3, 5), (0, 4.8)], 12, 1, false);
        m.Light(new(px, py, 5.4), 1.2, "#b7f06a");
        for (var i = 0; i < 5; i++) { double x = -a.Flip * (a.W * 0.5 - i * 1.8), y = -a.W * 0.2 - i % 2 * 2; m.At(x, y).Pole("#7f9450", 0.7, new(x, y, 0), new(x + 0.8, y, 8 + i % 3 * 2)); m.Pole("#6b4a2e", 1.3, new(x + 0.7, y, 6.6 + i % 3 * 2), new(x + 0.8, y, 8.4 + i % 3 * 2)); }
    }

    /// <summary>Boxes set back over each other, so that every roof is a ledge to lie on, with cushions, cloth for shade and ladders.</summary>
    private static void Ledges(HouseModel m, Lot a)
    {
        m.Yard("#c2a268", a.W * 0.76, a.W * 0.62);
        var clay = m.Pick("#d99a6a", "#cf8a5e", "#e2ab7c");
        const string teal = "#3f8b8c", rust = "#b5483a";
        double w = a.W * 0.96, d = a.W * 0.8;
        var floors = a.Wealth >= 4 ? 4 : a.Wealth >= 2 ? 3 : 2;
        var high = (a.H * 1.5 + 5) / floors;
        double x = 0, y = 0, z = 0, wide = w, deep = d;
        for (var i = 0; i < floors; i++)
        {
            m.At(0, 0, i * 10);
            var b = new Block(x - wide / 2, y - deep / 2, z, wide, deep, high);
            var (front, side) = m.Walls(b, Stuff.Plaster, clay, true);
            var slab = new Block(b.X - 1.8, b.Y - 1.8, b.Top, wide + 3.6, deep + 3.6, 1.6);
            foreach (var f in (Face[])[front, side]) m.Box(f, 0, high - 1.6, f.W, 1.6, clay, -0.5);
            m.Fill(m.Front(slab), a.Color);
            m.Fill(m.Side(slab), a.Color);
            m.Fill(m.Lid(slab), a.Color, 0.1);
            if (i == 0) m.Door(front, wide * 0.3, 5.2, Math.Min(8, high - 2), Head.Round, teal, "#f6dfb4");
            for (var k = 0; k < Math.Max(1, (int)(wide / 13)); k++)
            {
                var u = i == 0 ? wide * (0.62 + k * 0.24) : wide * (k + 0.5) / Math.Max(1, (int)(wide / 13));
                if (u < wide - 2) { Disc(m, front, u, high * 0.5, 2.5, "#f6dfb4"); Disc(m, front, u, high * 0.5, 1.9, m.Next() < 0.5 ? HouseModel.Glow : HouseModel.Glass, 0.3); }
            }
            Disc(m, side, side.W * 0.5, high * 0.5, 2.5, "#f6dfb4"); Disc(m, side, side.W * 0.5, high * 0.5, 1.9, HouseModel.Glass);
            // A cushion and a shade on the ledge, before the next box.
            z = slab.Top;
            double nextWide = wide * 0.66, nextDeep = deep * 0.7, nextX = x + (i % 2 == 0 ? 1 : -1) * wide * 0.12, nextY = y + deep * 0.13;
            var free = i % 2 == 0 ? b.X + 3 : b.X + wide - 9;
            var cushion = new Block(free, b.Y + 1.2, z, 6, 3.4, 1.3);
            m.Fill(m.Front(cushion), i % 2 == 0 ? teal : rust); m.Fill(m.Side(cushion), i % 2 == 0 ? teal : rust); m.Fill(m.Lid(cushion), i % 2 == 0 ? teal : rust, 0.2);
            if (i == floors - 1)
            {
                m.VentAt(new(x, y, z));
                foreach (var (px, py) in ((double, double)[])[(b.X + 1, b.Y + deep - 1), (b.X + wide - 1, b.Y + deep - 1), (b.X + 1, b.Y + 1), (b.X + wide - 1, b.Y + 1)]) m.Pole(HouseModel.Wood, 0.9, new(px, py, z), new(px, py, z + 7));
                m.Sheet(rust, 0.3, new(b.X - 0.5, b.Y, z + 6.6), new(b.X + wide + 0.5, b.Y, z + 6.6), new(b.X + wide + 0.5, b.Y + deep, z + 8), new(b.X - 0.5, b.Y + deep, z + 8));
                m.Pole("#f6dfb4", 0.7, new(b.X - 0.5, b.Y, z + 6.6), new(b.X + wide + 0.5, b.Y, z + 6.6));
            }
            else
            {
                double lx = i % 2 == 0 ? b.X + wide * 0.2 : b.X + wide * 0.8;
                m.At(0, 0, i * 10 + 11);
                foreach (var s in (double[])[-1.3, 1.3]) m.Pole("#8a6540", 0.8, new(lx + s, nextY - nextDeep / 2 - 3, z), new(lx + s, nextY - nextDeep / 2 - 0.6, z + high + 2.6));
                for (var k = 1.2; k < high; k += 1.8) m.Pole("#8a6540", 0.7, new(lx - 1.3, nextY - nextDeep / 2 - 3 + 2.4 * k / high, z + k), new(lx + 1.3, nextY - nextDeep / 2 - 3 + 2.4 * k / high, z + k));
            }
            (x, y, wide, deep) = (nextX, nextY, nextWide, nextDeep);
        }
        m.Jar(w * 0.36, -d / 2 - 4, rust, 1.1);
        if (a.Variant % 2 == 0) Palm(m, -w * 0.6, -d * 0.1, a.H * 0.5 + 14);
        else m.Bush(-w * 0.52, -d * 0.4, 3, "#7f9a48", "#f08a5a");
    }

    // ───────────────────────── What the houses share ─────────────────────────

    /// <summary>What stands around a house of the temperate land: bushes, wood, a barrel, a fence.</summary>
    private static void Garden(HouseModel m, Lot a, double w, double d)
    {
        m.Bush(-w * 0.42, -d / 2 - 4, 2.6, m.Pick("#5f8f49", "#6b9850", "#54803f"), m.Pick(null, "#e8607a", "#f7f3df", "#f6c343"));
        if (a.Variant % 2 == 0) m.Barrel(w * 0.4, -d / 2 - 4); else m.Woodpile(w * 0.3, -d / 2 - 5, 8);
        if (a.Wealth is 1 or 2) m.Fence("#a98d62", (-w * 0.66, -d * 0.3), (-w * 0.6, -d / 2 - 8), (-w * 0.16, -d / 2 - 10));
        if (a.Wealth >= 3) m.Bush(w * 0.62, -d * 0.2, 3, "#5f8f49");
    }

    private static void Palm(HouseModel m, double x, double y, double h)
    {
        m.At(x, y).Pole("#9a7550", 1.8, new(x, y, 0), new(x + 1.2, y, h * 0.5), new(x + 0.4, y, h));
        for (var i = 0; i < 9; i++)
        {
            var (s, c) = Math.SinCos(i * Math.PI / 4.5 + 0.3);
            P3 top = new(x + 0.4, y, h);
            m.Pole(i % 2 == 0 ? "#5d8f45" : "#79a84f", 1.5, top, top + new P3(c * 4, s * 4, 2.2), top + new P3(c * 7.4, s * 7.4, 0.2), top + new P3(c * 9, s * 9, -3));
        }
    }

    private static void Pine(HouseModel m, double x, double y, double h)
    {
        m.At(x, y).Pole("#6a4f38", 1.2, new(x, y, 0), new(x, y, h * 0.3));
        for (var i = 0; i < 3; i++) m.Round(x, y, "#3f7352", [(h * (0.3 - i * 0.07), h * (0.18 + i * 0.24)), (0.1, h * (0.56 + i * 0.22))], 9, 1, false);
    }

    /// <summary>A small round window with a light of its own color, in a round wall.</summary>
    private static void Glowing(HouseModel m, double x, double y, double r, double turn, double z, string color)
    {
        var f = m.Tangent(x, y, r, m.Toward(turn), z, 5, 5);
        Disc(m, f, 2.5, 2.2, 2.2, "#5f4a2e");
        Disc(m, f, 2.5, 2.2, 1.6, color, 0.6);
        m.Line(f, 0.9, 2.2, 4.1, 2.2, "#5f4a2e", 0.5);
    }

    private static void Disc(HouseModel m, Face f, double u, double v, double r, string color, double add = 0) =>
        m.Fill(f, color, add, [.. Enumerable.Range(0, 14).Select(i => (u + r * Math.Cos(i * Math.PI / 7), v + r * Math.Sin(i * Math.PI / 7)))]);

    private static (double, double)[] Arch(double w, double h) =>
        [(0, 0), (w, 0), .. Enumerable.Range(0, 9).Select(i => (w / 2 + w / 2 * Math.Cos(i * Math.PI / 8), h - w / 2 + w / 2 * Math.Sin(i * Math.PI / 8)))];

    /// <summary>So far from the middle toward the viewer, turned by some degrees to the right.</summary>
    private static P3 Toward(HouseModel m, double degrees, double by)
    {
        var (s, c) = Math.SinCos(m.Toward(degrees) * Math.PI / 180);
        return new(c * by, s * by, 0);
    }

    /// <summary>The direction to the right of what looks toward the viewer at that angle.</summary>
    private static P3 Across(HouseModel m, double degrees)
    {
        var (s, c) = Math.SinCos(m.Toward(degrees) * Math.PI / 180);
        return new(-s, c, 0);
    }

    private static string Mixed(string hex, int to, double by)
    {
        int Part(int at) { var v = Convert.ToInt32(hex.Substring(at, 2), 16); return (int)Math.Round(v + (to - v) * by); }
        return $"#{Part(1):x2}{Part(3):x2}{Part(5):x2}";
    }

    private static string Lighter(string hex, double by) => Mixed(hex, 255, by);
    private static string Darker(string hex, double by) => Mixed(hex, 20, by);
}
