namespace PlayDemo;

/// <summary>What stands in the skyline of a settlement beside its houses: temples and shrines, windmills, trees and boats, in the light of the <see cref="HouseModel"/>.</summary>
internal static class Landmarks
{
    internal enum Tree { Broadleaf, Conifer, Palm, Umbrella, Cactus, Shrub }

    private const string Marble = "#f0e6d0";

    /// <summary>A temple: steps, a hall between columns and a dome in the color of its belief, with its banner.</summary>
    public static HouseModel Temple(string color)
    {
        var m = new HouseModel(31, 7);
        m.Yard("#c9b78f", 62, 50, 0.8);
        m.At(0, 0, -20);
        for (var i = 0; i < 3; i++) m.Walls(Block.Centred(92 - i * 6, 72 - i * 6, 2.2, i * 2.2), Stuff.Plain, i == 1 ? "#dccfb4" : Marble, true);
        var hall = Block.Centred(62, 44, 30, 6.6);
        m.At(0, 0, -10);
        var (front, side) = m.Walls(hall, Stuff.Stone, "#e6d8ba");
        m.Door(front, 31, 11, 21, Head.Round, color, HouseModel.Gold);
        foreach (var u in (double[])[10, 52]) m.Window(front, u, 8, 5, 14, Head.Round, Marble, null, true);
        foreach (var u in (double[])[8, 22, 36]) m.Window(side, u, 8, 5, 14, Head.Round, Marble, null, true);
        // The columns stand on the edge of the steps, the near ones last.
        m.At(0, 0);
        void Column(double x, double y)
        {
            m.Round(x, y, Marble, [(2.9, 6.6), (2.9, 8.4), (2.1, 9), (1.8, 32), (3, 34.4), (3, 36)], 10, 1, false);
            m.Strands(x, y, (2.1, 9), (1.8, 32), 4, "#cdbc97", 0.4, 1, true);
        }
        for (var i = 4; i >= 1; i--) Column(37, -29 + i * 14.5);
        for (var i = 0; i < 6; i++) Column(-37 + i * 14.8, -29);
        var beam = Block.Centred(82, 66, 5, 36);
        var (bf, bs) = m.Walls(beam, Stuff.Plain, Marble, true);
        foreach (var f in (Face[])[bf, bs])
        {
            m.Box(f, 0, 0.8, f.W, 1.6, color);
            for (var u = 2.0; u < f.W; u += 4) m.Box(f, u, 3, 1.8, 1.4, HouseModel.Gold);
            m.Box(f, 0, 4.4, f.W, 0.6, Marble, 0.3);
        }
        // The drum with its windows, the dome and the lantern on it.
        m.At(0, 0, 10);
        m.Walls(Block.Centred(50, 44, 4, 41), Stuff.Plain, "#e6d8ba", true);
        m.Round(0, 0, Marble, [(20.5, 45), (20, 46.5), (19, 47), (19, 55), (20.6, 56), (20.6, 57.4)], 24, 1, false);
        for (var i = -4; i <= 4; i++) m.Window(m.Tangent(0, 0, 19.2, m.Toward(i * 19), 47, 5, 8), 2.5, 1.4, 2.6, 5.4, Head.Round, "#dccfb4", null, i % 2 == 0);
        (double R, double Z)[] dome = [.. Enumerable.Range(0, 9).Select(i => (20 * Math.Cos(i * Math.PI / 17.4), 57.4 + 22 * Math.Sin(i * Math.PI / 17.4)))];
        m.Round(0, 0, color, dome, 26, 1, false);
        for (var i = 0; i + 1 < dome.Length; i++) m.Strands(0, 0, dome[i], dome[i + 1], 9, HouseModel.Gold, 0.8, 1, true);
        m.Ring(0, 0, 20.2, 57.6, HouseModel.Gold, 1.3);
        var top = dome[^1].Z;
        m.Round(0, 0, Marble, [(3.6, top - 1), (3.2, top), (3.2, top + 6), (4, top + 6.6)], 10, 1, false);
        for (var i = -1; i <= 1; i++) m.Fill(m.Tangent(0, 0, 3.3, m.Toward(i * 46), top + 1, 1.5, 4.4), HouseModel.Glow, 0.4);
        m.Round(0, 0, color, [(4.2, top + 6.6), (2.6, top + 9.6), (0, top + 11.4)], 10, 1, false);
        m.Round(0, 0, HouseModel.Gold, [(0.8, top + 11), (1.7, top + 13), (0.8, top + 15), (0, top + 19)], 8, 1, false);
        m.At(-46, -36, 5);
        m.Banner(-47, -37, 0, 46, color, 17);
        m.At(47, -37, 5);
        m.Banner(47, -37, 0, 46, color, 17);
        return m;
    }

    /// <summary>A shrine: an open roof on four posts over a stone with a light.</summary>
    public static HouseModel Shrine(string color)
    {
        var m = new HouseModel(31, 5);
        m.Yard("#c9b78f", 20, 17, 0.8);
        m.At(0, 0);
        m.Walls(Block.Centred(28, 26, 2), Stuff.Plain, "#dccfb4", true);
        m.Walls(Block.Centred(23, 21, 2, 2), Stuff.Plain, Marble, true);
        m.Pole(Marble, 2.6, new(9, 8, 4), new(9, 8, 22));
        m.Pole(Marble, 2.6, new(-9, 8, 4), new(-9, 8, 22));
        m.Walls(Block.Centred(7, 6, 7, 4), Stuff.Stone, "#c5b797", true);
        m.Light(new(0, 0, 13.4), 1.9);
        foreach (var x in (int[])[-9, 9]) m.Round(x, -8, Marble, [(1.9, 4), (1.4, 5.4), (1.3, 20), (2, 22)], 8, 1, false);
        var top = Block.Centred(23, 21, 2, 22);
        var (f, s) = m.Walls(top, Stuff.Plain, Marble);
        m.Box(f, 0, 0.5, f.W, 1, HouseModel.Gold);
        m.Box(s, 0, 0.5, s.W, 1, HouseModel.Gold);
        m.Hipped(top, Stuff.Tile, color, HouseModel.Gold, (-3.4, -0.4), (0.4, 3), (5, 8.6), (10.5, 17));
        m.Round(0, 0, HouseModel.Gold, [(0.8, 40.4), (1.5, 42), (0, 46)], 8, 1, false);
        m.Bush(-14, -13, 2.4, "#6a9150", "#ffffff");
        return m;
    }

    /// <summary>A windmill: a tower that narrows, a cap, and four sails of cloth on lattices.</summary>
    public static HouseModel Windmill()
    {
        var m = new HouseModel(31, 3);
        m.Yard("#a98d5c", 17, 14);
        m.At(0, 0);
        m.Round(0, 0, "#a39a8a", [(12.6, 0), (12, 5)], 12);
        m.Round(0, 0, "#ece0c6", [(11.6, 5), (7.4, 44)], 12);
        for (var i = 1; i < 6; i++) m.Ring(0, 0, 11.6 - i * 0.7, 5 + i * 6.5, "#cbbb98", 0.6);
        m.Door(m.Tangent(0, 0, 12.6, m.Toward(-10), 0, 10, 14), 5, 5.6, 9, Head.Round, "#7a4f36", "#e9dcc0");
        m.Window(m.Tangent(0, 0, 9.8, m.Toward(-6), 21, 6, 8), 3, 1, 3.2, 4.6, Head.Round, "#e9dcc0", null, true);
        m.Window(m.Tangent(0, 0, 10, m.Toward(46), 20, 6, 8), 3, 1, 3.2, 4.6, Head.Round, "#e9dcc0");
        m.Round(0, 0, "#6d4a35", [(8.6, 43.4), (8.8, 45)], 14, 1, false);
        m.Round(0, 0, "#9c5b41", [(8.8, 45), (7.4, 50), (4, 53.6), (0, 55)], 14, 1, false);
        m.Ring(0, 0, 7.4, 50, "#7a4330", 0.6);
        // The sails turn in a plane before the cap.
        var hub = new P3(0, -11, 48);
        m.At(0, -12, 4);
        m.Pole("#5a4030", 2.4, new(0, -5, 48), hub);
        for (var i = 0; i < 4; i++)
        {
            var (s, c) = Math.SinCos((24 + i * 90) * Math.PI / 180);
            P3 along = new(c, 0, s), across = new(-s, 0, c);
            m.Sheet("#f7efdb", i % 2 * 0.12, hub + along * 7, hub + along * 32, hub + along * 32 + across * 7, hub + along * 7 + across * 5.6);
            for (var k = 0; k < 7; k++) m.Pole("#a98560", 0.5, hub + along * (7 + k * 4.1), hub + along * (7 + k * 4.1) + across * (5.6 + k * 0.23));
            m.Pole("#a98560", 0.5, hub + along * 7 + across * 2.9, hub + along * 32 + across * 3.6);
            m.Pole("#5a4030", 1.5, hub, hub + along * 33);
        }
        m.Pole("#3b2a20", 3.2, hub, hub + new P3(0, -0.2, 0));
        return m;
    }

    /// <summary>The well of a square.</summary>
    public static HouseModel Well()
    {
        var m = new HouseModel(31, 11);
        m.Yard("#8f8169", 9, 8, 0.4);
        m.Well(0, 0, "#8c5a44");
        return m;
    }

    /// <summary>A stall of the market: a table with goods under a striped cloth on four posts.</summary>
    public static HouseModel Stall(int kind)
    {
        var m = new HouseModel(kind == 1 ? -30 : 28, 21 + kind);
        var color = kind == 0 ? "#b5483a" : kind == 1 ? "#3f7f8c" : "#d09a35";
        m.Yard("#5b4a38", 11, 8, 0.25);
        foreach (var x in (int[])[-8, 8]) m.At(x, 5).Pole(HouseModel.Wood, 0.9, new(x, 5, 0), new(x, 5, 14));
        m.At(0, 0);
        m.Walls(Block.Centred(15, 6, 5), Stuff.Planks, "#a57c4a", true);
        for (var i = 0; i < 5; i++) m.Leaves(m.Pick("#c9553f", "#e0b04a", "#7f9f4a", "#e8dcc0"), (new(-5.6 + i * 2.8, -1 + i % 2 * 1.6, 6), 1.3));
        foreach (var x in (int[])[-8, 8]) m.At(x, -5).Pole(HouseModel.Wood, 0.9, new(x, -5, 0), new(x, -5, 11));
        m.At(0, -6);
        for (var i = 0; i < 6; i++)
        {
            double a = -9 + i * 3, b = a + 3;
            m.Sheet(i % 2 == 0 ? color : "#f6ecd6", 0.25, new(a, 6, 15), new(b, 6, 15), new(b, -7, 11), new(a, -7, 11));
            m.Sheet(i % 2 == 0 ? color : "#f6ecd6", -0.1, new(a, -7, 11), new(b, -7, 11), new(b, -7, 9), new(a, -7, 9));
        }
        return m;
    }

    public static HouseModel TreeOf(Tree kind, int variant)
    {
        var m = new HouseModel(20, (int)kind * 13 + variant + 1);
        var k = 0.86 + variant * 0.1;
        var green = kind == Tree.Conifer ? m.Pick("#3f7352", "#4a7c58", "#386a55") : m.Pick("#5f9147", "#6d9d4a", "#4f8447", "#84a648");
        m.Yard("#1f2a30", 8 * k, 6 * k, 0.2);
        m.At(0, 0);
        const string bark = "#74573d";
        if (kind == Tree.Broadleaf)
        {
            m.Pole(bark, 2.6 * k, new(0, 0, 0), new(0.4, 0, 14 * k));
            m.Pole(bark, 1.3, new(0, 0, 9 * k), new(5 * k, 0, 16 * k));
            m.Leaves(green, (new(-6.4 * k, 0, 17 * k), 6.4 * k), (new(6.6 * k, 0, 17.6 * k), 6 * k), (new(0, -1, 15.6 * k), 6.2 * k), (new(-3 * k, 0, 24 * k), 6.8 * k), (new(4 * k, 0, 25 * k), 6 * k));
        }
        else if (kind == Tree.Conifer)
        {
            m.Pole(bark, 2, new(0, 0, 0), new(0, 0, 8 * k));
            for (var i = 0; i < 5; i++)
            {
                double r = (8.6 - i * 1.4) * k, z = (5 + i * 6.2) * k;
                m.Round(0, 0, green, [(r, z), (r * 0.55, z + 4.6 * k), (0.2, z + 9.6 * k)], 11, 1, false);
                m.Ring(0, 0, r, z, "#2c5444", 0.7);
            }
        }
        else if (kind == Tree.Palm)
        {
            var h = 26 * k;
            m.Pole("#9a7550", 2.4, new(0, 0, 0), new(2.4, 0, h * 0.5), new(1.6, 0, h));
            for (var i = 0; i < 11; i++)
            {
                var (s, c) = Math.SinCos(i * Math.PI / 5.5);
                P3 top = new(1.6, 0, h);
                m.Pole(i % 2 == 0 ? "#4f8a42" : "#7dae50", 1.9, top, top + new P3(c * 5, s * 5, 3), top + new P3(c * 10, s * 10, 0.6), top + new P3(c * 12.6, s * 12.6, -4.4));
            }
        }
        else if (kind == Tree.Umbrella)
        {
            m.Pole(bark, 2, new(0, 0, 0), new(0.6, 0, 11 * k));
            foreach (var x in (double[])[-7, -2.4, 3.4, 8]) m.Pole(bark, 1.1, new(0.6, 0, 11 * k), new(x * k, 0, 18 * k));
            var dry = m.Pick("#8a9a46", "#7c9348", "#99a44e");
            m.Leaves(dry, (new(-9 * k, 0, 19 * k), 3.9 * k), (new(-3.4 * k, 0, 20.6 * k), 4.8 * k), (new(3 * k, 0, 20.8 * k), 4.8 * k), (new(9.4 * k, 0, 19.2 * k), 3.9 * k), (new(0, 0, 19 * k), 4 * k));
        }
        else if (kind == Tree.Cactus)
        {
            const string flesh = "#5f8f5c";
            m.Pole(flesh, 4.4, new(0, 0, 1), new(0, 0, 20 * k));
            m.Pole(flesh, 3, new(0, 0, 8 * k), new(-6, 0, 8.6 * k), new(-6, 0, 15 * k));
            m.Pole(flesh, 2.8, new(0, 0, 6 * k), new(5.4, 0, 6.6 * k), new(5.4, 0, 12 * k));
        }
        else m.Leaves(green, (new(-3.4 * k, 0, 2.6), 3.4 * k), (new(3.4 * k, 0, 2.4), 3.2 * k), (new(0, 0, 4.4 * k), 4 * k));
        return m;
    }

    /// <summary>A fishing boat under sail.</summary>
    public static HouseModel Boat()
    {
        var m = new HouseModel(0, 9);
        m.At(0, 0);
        m.Yard("#1f4a63", 27, 7, 0.45);
        m.Sheet("#5e3d28", -0.1, new(-25, 2, 7), new(26, 2, 8), new(22, 2, 3), new(-20, 2, 3));
        m.Sheet("#9a663f", 0, new(-26, -2, 6.4), new(27, -2, 8), new(20, -2, -1), new(-19, -2, -1));
        m.Pole("#c58f5a", 1.3, new(-26, -2, 6.4), new(27, -2, 8));
        m.Pole("#7a4c2f", 0.7, new(-23, -2.1, 3), new(23, -2.1, 4));
        m.At(0, -3);
        m.Pole("#5a4030", 1.6, new(2, 0, 5), new(2, 0, 44));
        m.Sheet("#f8efda", 0.2, new(3.6, 0, 11), new(23, 0, 14), new(14, 0, 28), new(3.6, 0, 42));
        m.Sheet("#d9c7a2", 0, new(3.6, 0, 11), new(9, 0, 12), new(7, 0, 28), new(3.6, 0, 42));
        m.Sheet("#c9553f", 0.2, new(4, 0, 22), new(19, 0, 22), new(16.6, 0, 26), new(4, 0, 26));
        m.Sheet("#efe2c4", 0.1, new(0.6, 0, 12), new(0.6, 0, 38), new(-18, 0, 10));
        m.Banner(2, 0, 40, 6, "#c9553f", 7);
        return m;
    }
}
