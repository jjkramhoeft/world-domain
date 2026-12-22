using System.Globalization;
using model;

namespace PlayDemo;

/// <summary>
/// The weaves of the races (docs/plans/sheet-elements.md, element 5): for each race the pattern of its
/// cloth in the woven band of a settlement, as the inside of a tile of 40 by 40 that repeats without a
/// seam in both directions. The ground is the color of the roofs of the race in the <see cref="Skyline"/>,
/// so a race has one color on the sheet, and the pattern is one thread that is lighter or darker than it.
///
/// It is drawing only: a weave follows from its race alone, and no rule reads it.
/// </summary>
public static class Weaves
{
    private const int Size = 40;

    /// <summary>The markup that fills one tile of the cloth of a race. It holds no id, so a page may show it as often as it likes.</summary>
    public static string Of(Race race)
    {
        var ground = Skyline.RoofOf(race);
        return $"<rect width=\"{Size}\" height=\"{Size}\" fill=\"{ground}\"/>"
            + $"<g fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\">{Patterns[race](Yarn.On(ground))}</g>";
    }

    // ───────────────────────── The threads ─────────────────────────

    /// <summary>
    /// The colors a weave is drawn with: its thread, the same thread half sunk into the ground for what
    /// should stand back, and the ground itself for what is left out of a figure.
    /// </summary>
    private readonly record struct Yarn(string Thread, string Half, string Ground)
    {
        private const string Pale = "#fff3d9", Dark = "#1d1712";

        /// <summary>
        /// The thread for a ground: the pale one or the dark one, whichever stands out more, with a
        /// little of the ground in it so that it looks dyed with the cloth and not printed on it.
        /// </summary>
        public static Yarn On(string ground)
        {
            var thread = Contrast(Pale, ground) >= Contrast(Dark, ground) ? Pale : Dark;
            return new(Mix(thread, ground, 0.86), Mix(thread, ground, 0.34), ground);
        }

        private static double Contrast(string a, string b)
        {
            var (x, y) = (Light(a) + 0.05, Light(b) + 0.05);
            return Math.Max(x, y) / Math.Min(x, y);
        }

        /// <summary>How light a color is to the eye, from 0 to 1.</summary>
        private static double Light(string hex)
        {
            static double Linear(int value) => value <= 10 ? value / 255.0 / 12.92 : Math.Pow((value / 255.0 + 0.055) / 1.055, 2.4);
            var (r, g, b) = Parts(hex);
            return 0.2126 * Linear(r) + 0.7152 * Linear(g) + 0.0722 * Linear(b);
        }

        private static string Mix(string a, string b, double share)
        {
            var (p, q) = (Parts(a), Parts(b));
            int Of(int x, int y) => (int)Math.Round(x * share + y * (1 - share));
            return $"#{Of(p.R, q.R):x2}{Of(p.G, q.G):x2}{Of(p.B, q.B):x2}";
        }

        private static (int R, int G, int B) Parts(string hex)
        {
            var value = int.Parse(hex.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            return (value >> 16, value >> 8 & 255, value & 255);
        }
    }

    // ───────────────────────── The weaves ─────────────────────────

    /// <summary>
    /// The weave of every race, after its crafts, its way of life and its looks in docs/races-basis.md.
    /// The notes name a weave for the Widegaze alone, whose weaving is striped. What the others show comes
    /// from the notes, but that they weave it is made up. For the Midlanders, the Saltroad folk, the Canal
    /// folk, the Hearthbloods, the Swiftborn and the Twofold the figure is made up too: it only stands for
    /// what the notes say of them.
    /// </summary>
    private static readonly IReadOnlyDictionary<Race, Func<Yarn, string>> Patterns = new Dictionary<Race, Func<Yarn, string>>
    {
        [Race.Northmen] = Plait,
        [Race.Midlanders] = Chequers,
        [Race.SaltroadFolk] = Stars,
        [Race.Sunlanders] = StripCloth,
        [Race.GrassRiders] = Lattice,
        [Race.Rainkeepers] = Towers,
        [Race.CanalFolk] = Fret,
        [Race.Elf] = Leaves,
        [Race.Dwarf] = Hammers,
        [Race.Halfling] = Flowers,
        [Race.Gnome] = Cogs,
        [Race.Orc] = Tusks,
        [Race.Hoarkin] = Snow,
        [Race.Hearthbloods] = Flames,
        [Race.Widegaze] = Stripes,
        [Race.Amberbloods] = Grain,
        [Race.Brinefolk] = SaltPans,
        [Race.Duskreaders] = WrittenWall,
        [Race.Noonfolk] = Noon,
        [Race.Boughwalkers] = Bridges,
        [Race.Shoalfolk] = Shoals,
        [Race.Swiftborn] = Arrows,
        [Race.Flinchless] = Sutures,
        [Race.Lanternkin] = Vials,
        [Race.Stillfaces] = Cords,
        [Race.Twofold] = Halves,
        [Race.Bitterbloods] = Patches,
        [Race.Catfolk] = Eyes,
    };

    /// <summary>Two strands laid around each other, as in the braids of their beards.</summary>
    private static string Plait(Yarn y)
    {
        const string falling = "M0 9C10 9 10 31 20 31", rising = "M20 31C30 31 30 9 40 9", first = "M0 31C10 31 10 9 20 9", second = "M20 9C30 9 30 31 40 31";
        // Where two strands cross, the one on top has a little of the ground along both its sides. The gap stops short of
        // the crests, where the strands of two tiles meet.
        return Line(falling + second, y.Thread, 6) + Line("M6.5 25.5L13.5 14.5M26.5 25.5L33.5 14.5", y.Ground, 11, "butt") + Line(first + rising, y.Thread, 6);
    }

    /// <summary>The chequers of a coat of arms, which their nobles wear.</summary>
    private static string Chequers(Yarn y) => Fill("M0 0h20v20h-20zM20 20h20v20h-20z", y.Thread) + Fill("M7 7h6v6h-6zM27 27h6v6h-6z", y.Ground);

    /// <summary>The stars over a caravan that crosses the desert.</summary>
    private static string Stars(Yarn y) =>
        Fill("M9 9H31V31H9zM20 4.4L35.6 20L20 35.6L4.4 20z", y.Thread) + Fill("M20 13L27 20L20 27L13 20z", y.Ground) + Corners(4.5, y.Thread);

    /// <summary>Cloth sewn from narrow strips, whose bars lie now across and now along: they are weavers of the highest order.</summary>
    private static string StripCloth(Yarn y)
    {
        const string across = "M2.5 4H17.5M2.5 10H17.5M2.5 16H17.5", along = "M4 2.5V17.5M10 2.5V17.5M16 2.5V17.5";
        return At(0, 0, Line(across, y.Thread, 3.4)) + At(20, 20, Line(across, y.Thread, 3.4))
            + At(20, 0, Line(along, y.Thread, 3.4)) + At(0, 20, Line(along, y.Thread, 3.4));
    }

    /// <summary>The wooden lattice under the felt of their tents, with its pegs.</summary>
    private static string Lattice(Yarn y) =>
        Line("M0 0L40 40M40 0L0 40", y.Thread, 3.4) + Dot(20, 20, 5, y.Thread) + Corners(5, y.Thread, round: true);

    /// <summary>The stepped towers of their temples.</summary>
    private static string Towers(Yarn y) =>
        Fill("M3 33V27H8V21H12V15H16V9H18V4H22V9H24V15H28V21H32V27H37V33z", y.Thread) + Fill("M17 33V26a3 3 0 0 1 6 0V33z", y.Ground) + Line("M0 37.5H40", y.Thread, 2.6);

    /// <summary>A line that turns at right angles, as their canals do.</summary>
    private static string Fret(Yarn y) => Line("M0 34H40M33 34V6H7V24H21V15", y.Thread, 4);

    /// <summary>The leaves of the forest they live in and dress like.</summary>
    private static string Leaves(Yarn y)
    {
        var leaf = Fill("M-8.5 8.5C-9 -3 -3 -9 8.5 -8.5C9 3 3 9 -8.5 8.5z", y.Thread) + Line("M-8.5 8.5L3 -3", y.Ground, 2);
        return At(10, 10, leaf) + At(30, 30, leaf, "scale(-1 1)");
    }

    /// <summary>The hammers of their smiths, one up and one down.</summary>
    private static string Hammers(Yarn y)
    {
        const string hammer = "M-11 3H4L11 6V10L4 13H3V37H-3V13H-11z";
        return At(10, 0, Fill(hammer, y.Thread)) + At(50, 0, Fill(hammer, y.Thread))
            + At(30, 40, Fill(hammer, y.Thread), "scale(1 -1)") + At(-10, 40, Fill(hammer, y.Thread), "scale(1 -1)");
    }

    /// <summary>The flowers of their gardens.</summary>
    private static string Flowers(Yarn y)
    {
        var flower = string.Concat(Enumerable.Range(0, 5).Select(k => Around(k * 72 - 90, 5.2)).Select(p => Dot(p.X, p.Y, 4.1, y.Thread))) + Dot(0, 0, 2.6, y.Ground);
        return At(10, 10, flower) + At(30, 30, flower);
    }

    /// <summary>The wheels of their clocks.</summary>
    private static string Cogs(Yarn y)
    {
        var teeth = string.Concat(Enumerable.Range(0, 8).Select(k => (A: Around(k * 45, 10), B: Around(k * 45, 16))).Select(t => $"M{N(t.A.X)} {N(t.A.Y)}L{N(t.B.X)} {N(t.B.Y)}"));
        return At(20, 20, $"<path d=\"{teeth}\" stroke=\"{y.Thread}\" stroke-width=\"5.5\" stroke-linecap=\"butt\"/><circle r=\"9\" stroke=\"{y.Thread}\" stroke-width=\"5\"/>") + Corners(3.6, y.Thread, round: true);
    }

    /// <summary>The two tusks of the lower jaw.</summary>
    private static string Tusks(Yarn y)
    {
        const string tusk = "M-3 15C-14 13 -18 0 -13 -14C-12 -4 -8 2 -2 5z";
        return At(20, 20, Fill(tusk, y.Thread)) + At(20, 20, Fill(tusk, y.Thread), "scale(-1 1)");
    }

    /// <summary>The snow their houses are built of.</summary>
    private static string Snow(Yarn y)
    {
        var arm = Line("M0 0V-16M-5 -14L0 -9L5 -14", y.Thread, 2.8);
        return string.Concat(Enumerable.Range(0, 6).Select(k => At(20, 20, arm, $"rotate({k * 60})"))) + Corners(2.6, y.Thread, round: true);
    }

    /// <summary>Tongues of fire, for the heat of their blood: they light no hearth.</summary>
    private static string Flames(Yarn y)
    {
        var flame = Fill("M1 -13C2 -6 8 -3 8 5C8 10 4.5 13 0 13S-8 10 -8 5C-8 1 -6 -1 -5.5 -5C-3.5 -4 -2.5 -2.5 -2 -1C0 -4 1 -8 1 -13z", y.Thread) + Fill("M0.5 2C1 5 3.5 5.5 3.5 8.5A3.5 3 0 0 1 -3.5 8.5C-3.5 6 0 5.5 0.5 2z", y.Ground);
        return At(10, 14, flame) + At(30, 34, flame) + At(30, -6, flame);
    }

    /// <summary>The striped weaving the notes name, bold and large, and level as the dark bar of their eyes.</summary>
    private static string Stripes(Yarn y) => Fill("M0 4H40V18H0z", y.Thread) + Fill("M0 24.5H40V28H0zM0 32.5H40V36H0z", y.Thread);

    /// <summary>The grain of wood that runs along their hands, around a knot.</summary>
    private static string Grain(Yarn y) =>
        Line("M12 0C12 8 7 12 7 20S12 32 12 40M28 0C28 8 33 12 33 20S28 32 28 40M20 0V6M20 34V40M0 0V40M40 0V40", y.Thread, 2.8)
        + $"<ellipse cx=\"20\" cy=\"20\" rx=\"5\" ry=\"8\" stroke=\"{y.Thread}\" stroke-width=\"2.8\"/>";

    /// <summary>The pans their salt dries in, some still wet and some white.</summary>
    private static string SaltPans(Yarn y) =>
        Fill("M2 2H22V16H2zM26 20H38V38H26z", y.Thread) + Fill("M26 2H38V16H26zM2 20H11V38H2z", y.Half) + Line("M15.5 21.5H20.5V36.5H15.5z", y.Thread, 3);

    /// <summary>The stones of a wall they write with: some hold the light of the day, and some do not.</summary>
    private static string WrittenWall(Yarn y) =>
        Line("M0 0H40M0 10H40M0 20H40M0 30H40M0 40H40M0 0V10M20 0V10M10 10V20M30 10V20M0 20V30M20 20V30M10 30V40M30 30V40M40 0V10M40 20V30", y.Half, 2.4)
        + Fill("M1 1H19V9H1zM31 11H49V19H31zM-9 11H9V19H-9zM21 21H39V29H21zM11 31H29V39H11z", y.Thread);

    /// <summary>The sun at noon, which they stand still for.</summary>
    private static string Noon(Yarn y)
    {
        var rays = string.Concat(Enumerable.Range(0, 8).Select(k => At(20, 20, Fill(k % 2 == 0 ? "M-3.5 -11L0 -19L3.5 -11z" : "M-3.5 -11L0 -27L3.5 -11z", y.Thread), $"rotate({k * 45})")));
        return rays + Dot(20, 20, 8, y.Thread);
    }

    /// <summary>The rope bridges between their trees.</summary>
    private static string Bridges(Yarn y) =>
        Line("M0 5Q20 21 40 5", y.Thread, 2.8) + Line("M0 20Q20 36 40 20", y.Thread, 5) + Line("M0 5V20M10 11V26M20 13V28M30 11V26M40 5V20", y.Thread, 2.4);

    /// <summary>The waves over their shoals.</summary>
    private static string Shoals(Yarn y)
    {
        var wave = Line("M-17 0A17 17 0 0 1 17 0M-10 0A10 10 0 0 1 10 0", y.Thread, 3.4) + Dot(0, -1.5, 3, y.Thread);
        return At(20, 20, wave) + At(0, 40, wave) + At(40, 40, wave) + At(0, 0, wave) + At(40, 0, wave);
    }

    /// <summary>Arrows that all run one way, for a people that does everything quickly.</summary>
    private static string Arrows(Yarn y) => Line("M4 0L18 20L4 40", y.Thread, 7) + Line("M24 0L38 20L24 40", y.Half, 5);

    /// <summary>The scars on their skin, with the stitches of their surgeons.</summary>
    private static string Sutures(Yarn y) =>
        Line("M0 40L40 0M-4 4L4 -4M36 44L44 36", y.Thread, 2.8) + Line("M1.5 31.5L8.5 38.5M11.5 21.5L18.5 28.5M21.5 11.5L28.5 18.5M31.5 1.5L38.5 8.5", y.Thread, 2.8);

    /// <summary>The racks of glass vials in a lamp hall, each with its light.</summary>
    private static string Vials(Yarn y)
    {
        var vial = Line("M-3 6V11C-6 12 -7 14 -7 17V29Q-7 32 -4 32H4Q7 32 7 29V17C7 14 6 12 3 11V6", y.Thread, 2.6) + Line("M-3.5 4H3.5", y.Thread, 4) + Dot(0, 23, 4, y.Thread);
        return At(10, 0, vial) + At(30, 0, vial) + Line("M0 37H40", y.Thread, 2.8);
    }

    /// <summary>The scented cords they send their messages on, with a knot here and there.</summary>
    private static string Cords(Yarn y) =>
        Line("M10 0V40M30 0V40", y.Thread, 2.6) + Dot(10, 8, 5, y.Thread) + Dot(10, 20, 5, y.Thread) + Dot(30, 28, 5, y.Thread);

    /// <summary>Two halves of one round, one full and one open, for the two parts of their life on each side of the Turning.</summary>
    private static string Halves(Yarn y) =>
        At(20, 20, Fill("M-17 -2A13.5 13.5 0 0 1 10 -2z", y.Thread) + Line("M-8.5 3.5H15.5A12 12 0 0 1 -8.5 3.5z", y.Thread, 3), "rotate(-45)");

    /// <summary>The bright patches of their skin.</summary>
    private static string Patches(Yarn y) =>
        Fill("M4 8C2 1 10 3 14 2C20 0 21 7 18 10C16 13 21 17 16 19C11 21 11 14 8 14C5 14 5 11 4 8zM23 27C22 21 29 24 31 20C33 16 39 20 37 25C36 29 39 33 34 36C29 39 29 33 26 33C23 33 23 30 23 27zM27 5C29 1 35 4 34 8C33 12 29 10 28 13C25 13 25 8 27 5zM6 27C8 23 14 26 12 30C11 33 14 36 10 37C5 38 4 31 6 27z", y.Thread);

    /// <summary>The slit pupils of their eyes.</summary>
    private static string Eyes(Yarn y)
    {
        var eye = Fill("M-17 0Q0 -17 17 0Q0 17 -17 0z", y.Thread) + Fill("M0 -7.5Q5.5 0 0 7.5Q-5.5 0 0 -7.5z", y.Ground);
        return At(20, 10, eye) + At(0, 30, eye) + At(40, 30, eye);
    }

    // ───────────────────────── The drawing ─────────────────────────

    private static string Line(string d, string stroke, double width, string? ends = null) =>
        $"<path d=\"{d}\" stroke=\"{stroke}\" stroke-width=\"{N(width)}\"{(ends is null ? "" : $" stroke-linecap=\"{ends}\"")}/>";
    private static string Fill(string d, string fill) => $"<path d=\"{d}\" fill=\"{fill}\"/>";
    private static string Dot(double x, double y, double r, string fill) => $"<circle cx=\"{N(x)}\" cy=\"{N(y)}\" r=\"{N(r)}\" fill=\"{fill}\"/>";
    private static string At(double x, double y, string inner, string turn = "") => $"<g transform=\"translate({N(x)} {N(y)}){(turn.Length > 0 ? " " + turn : "")}\">{inner}</g>";

    /// <summary>A small figure where four tiles meet: a quarter of it in each corner.</summary>
    private static string Corners(double r, string fill, bool round = false) =>
        string.Concat(new[] { (0, 0), (Size, 0), (0, Size), (Size, Size) }.Select(p => At(p.Item1, p.Item2, round ? Dot(0, 0, r, fill) : Fill($"M0 {N(-r)}L{N(r)} 0L0 {N(r)}L{N(-r)} 0z", fill))));

    /// <summary>The point at an angle in degrees and a distance from the middle.</summary>
    private static (double X, double Y) Around(double degrees, double distance)
    {
        var (sin, cos) = Math.SinCos(degrees * Math.PI / 180);
        return (distance * cos, distance * sin);
    }

    private static string N(double value) => Math.Round(value, 1).ToString(CultureInfo.InvariantCulture);
}
