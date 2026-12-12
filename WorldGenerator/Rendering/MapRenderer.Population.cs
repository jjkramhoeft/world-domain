using model;
using WorldGenerator.Basics;

namespace WorldGenerator.Rendering;

public static partial class MapRenderer
{
    /// <summary>
    /// How many persons one dot of the population layer stands for. The persons of a hamlet are
    /// those of the city, town or village on it, and the most populated hamlet is a capital on
    /// one hamlet cell: 724 persons among 12,264 settlements of 324 kingdoms on 2026-12-12 (the
    /// median settlement holds 29 persons, 99 % hold less than 362). With 10 persons per dot it has
    /// 72 dots on the <see cref="PlacesAcrossHamletCell"/>² = 81 places of its hamlet cell, and
    /// the median village 3.
    /// </summary>
    public const double PersonsPerDot = 10;

    /// <summary>
    /// How many places for a dot lie along the side of a hamlet cell. With 9 a hamlet cell has 81
    /// places, so one that holds 810 persons is full: the most populated one fills nine tenths.
    /// </summary>
    public const int PlacesAcrossHamletCell = 9;

    /// <summary>The radius of a dot and the most a dot is moved off its place, as shares of the spacing: two dots never touch.</summary>
    private const double DotRadius = 0.36, DotJitter = 0.12;

    /// <summary>The fixed seed of what the renderer varies, as in <see cref="Vary"/>.</summary>
    private const uint RenderSeed = 0x51ed270bu;

    /// <summary>
    /// The colors of the races whose favourite colors are all taken by a race before them, and
    /// that find no color of the reference data free.
    /// </summary>
    private static readonly Rgb[] SpareRaceColors =
    [
        new(194, 24, 155), new(155, 209, 42), new(25, 195, 214), new(169, 155, 232), new(255, 128, 160),
    ];

    private static readonly Rgb[] RaceColors = BuildRaceColors();

    /// <summary>
    /// The color the dots of a race are drawn in: its first favourite color that no race before it
    /// in the list has taken. A race that finds none takes a color no race has as its own.
    /// </summary>
    public static Rgb RaceColor(Race race) => RaceColors[race.Index];

    private static Rgb[] BuildRaceColors()
    {
        var races = Race.All;
        var colors = new Rgb?[races.Count];
        var taken = new HashSet<Color>();
        foreach (var race in races)
            if (race.FavouriteColors.FirstOrDefault(c => !taken.Contains(c)) is { } own)
            {
                taken.Add(own);
                colors[race.Index] = FromHex(own.Hex);
            }
        var spare = new Queue<Rgb>(Color.All.Where(c => !taken.Contains(c)).Select(c => FromHex(c.Hex)).Concat(SpareRaceColors));
        return colors
            .Select((c, k) => c ?? (spare.Count > 0 ? spare.Dequeue() : new Rgb((byte)(k * 67), (byte)(k * 131), (byte)(k * 29))))
            .ToArray();
    }

    private static Rgb FromHex(string hex) => new(
        Convert.ToByte(hex.Substring(1, 2), 16), Convert.ToByte(hex.Substring(3, 2), 16), Convert.ToByte(hex.Substring(5, 2), 16));

    /// <summary>What the population layer reads of a hamlet with a settlement: per race of it, the running sum of the dots per place.</summary>
    private sealed record HamletDots(double[] Running, Race[] Races);

    /// <summary>
    /// The population layer: a dot for every <see cref="PersonsPerDot"/> persons of a race on a
    /// hamlet, in the color of the race. The persons of a hamlet are those of the city, town or
    /// village on it (society-generation.md section 5.2): nobody lives outside a settlement, so a
    /// hamlet without one has no dot. The dots of a settlement are spread over its whole hamlet.
    ///
    /// The places for a dot are a lattice over the world, each moved a little off its point. A
    /// place holds a dot of a race by a threshold of its own, so a tile needs nothing of the
    /// hamlet beyond the place itself and the tiles join. The thresholds are spread evenly over
    /// the lattice (the R2 sequence), so a hamlet gets the dots of its persons to within one or
    /// two, and a race with fewer persons than a dot stands for has a dot on some of its hamlets.
    /// </summary>
    /// <param name="only">Draw the dots of this race only; the other dots keep their places. Null for every race.</param>
    private static void DrawPopulation(World world, Canvas canvas, MapView view, Race? only)
    {
        var cells = world.Cells;
        var spacing = cells.HamletSize / PlacesAcrossHamletCell;
        var mpp = view.MetresPerPixel;
        var radius = DotRadius * spacing / mpp;
        const double placesPerHamletCell = PlacesAcrossHamletCell * PlacesAcrossHamletCell;

        var kingdoms = new Dictionary<long, Dictionary<long, HamletDots>>();
        HamletDots? DotsOf(GridCoord kingdom, GridCoord hamlet)
        {
            if (!kingdoms.TryGetValue(kingdom.Key, out var hamlets))
            {
                hamlets = [];
                var id = new KingdomId(kingdom);
                var detail = world.DetailOf(id);
                foreach (var settlement in world.SettlementOf(id).Places.Settlements)
                {
                    if (detail.Find(settlement.Hamlet.Coord) is not { } land) continue;
                    var places = land.Shape.Cells.Length * placesPerHamletCell;
                    var races = settlement.Races.Where(r => r.Persons > 0).ToArray();
                    var running = new double[races.Length];
                    var sum = 0.0;
                    for (var r = 0; r < running.Length; r++)
                    {
                        sum += races[r].Persons / PersonsPerDot / places;
                        running[r] = sum;
                    }
                    if (sum > 0) hamlets[settlement.Hamlet.Coord.Key] = new HamletDots(running, races.Select(r => r.Race).ToArray());
                }
                kingdoms[kingdom.Key] = hamlets;
            }
            return hamlets.GetValueOrDefault(hamlet.Key);
        }

        // A dot reaches less than one spacing from its lattice point, so one more row and column on every side.
        var i0 = (int)Math.Floor(view.Left / spacing) - 1;
        var i1 = (int)Math.Floor((view.Left + view.Width * mpp) / spacing) + 1;
        var j0 = (int)Math.Floor(view.Top / spacing) - 1;
        var j1 = (int)Math.Floor((view.Top + view.Height * mpp) / spacing) + 1;
        for (var j = j0; j <= j1; j++)
            for (var i = i0; i <= i1; i++)
            {
                var wx = (i + 0.5 + (Hashing.Unit(RenderSeed, 5, i, j) * 2 - 1) * DotJitter) * spacing;
                var wy = (j + 0.5 + (Hashing.Unit(RenderSeed, 6, i, j) * 2 - 1) * DotJitter) * spacing;
                var c = cells.CellAt(wx, wy);
                if (c.Ocean || DotsOf(c.Kingdom, c.Hamlet) is not { } dots) continue;

                var t = i * 0.7548776662466927 + j * 0.5698402909980532;
                var threshold = t - Math.Floor(t);
                var at = 0;
                while (at < dots.Running.Length && threshold >= dots.Running[at]) at++;
                if (at == dots.Running.Length) continue;
                var race = dots.Races[at];
                if (only != null && race != only) continue;

                var x = view.ToPixelX(wx);
                var y = view.ToPixelY(wy);
                var color = RaceColor(race);
                if (radius < 0.7)
                {
                    // Smaller than a pixel: the pixel is tinted by the area of the dot.
                    canvas.Blend((int)Math.Floor(x), (int)Math.Floor(y), color, Math.PI * radius * radius);
                }
                else if (radius < 3)
                {
                    canvas.Disc(x, y, radius, color);
                }
                else
                {
                    canvas.Disc(x, y, radius, MarkerEdge);
                    canvas.Disc(x, y, radius - Math.Max(1, radius * 0.16), color);
                }
            }
    }
}
