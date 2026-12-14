using model;
using WorldGenerator.Basics;

namespace WorldGenerator.Travel;

/// <summary>
/// A read-only view of the travel cost grids of the 3 × 3 kingdoms around a kingdom, laid on one
/// raster of 2 km cells as the travel network lays them (map-generation.md sections 16.1 and
/// 16.2). It reads the cost grids <see cref="World"/> holds and copies them: it is a pure function
/// of the Detailed stage of the nine kingdoms, and the world keeps no copy of it. Play reads it
/// for the ways over the land (docs/plans/playthrough-and-travel.md, "The way").
/// </summary>
public sealed class TravelRaster
{
    /// <summary>The side of a cell in metres.</summary>
    public const double CellSize = CostGrid.CellSize;

    /// <summary>The kind of a cell: of none of the nine kingdoms, sea, or land.</summary>
    public const byte None = CostGrid.NotOwn, Sea = CostGrid.Sea, Land = CostGrid.Land;

    /// <summary>The 8 moves to the neighbours of a cell, by their index: the order of the river links.</summary>
    public static readonly IReadOnlyList<(int Dx, int Dy)> Moves =
        [(1, 0), (0, 1), (-1, 0), (0, -1), (1, 1), (-1, 1), (-1, -1), (1, -1)];

    private readonly byte[] _kind;
    private readonly float[] _cost;
    private readonly float[] _height;
    private readonly byte[] _kingdom;
    private readonly GridCoord[] _hamlet;
    private readonly byte[] _elevation;
    private readonly bool[] _lake;
    private readonly bool[] _link;
    private readonly bool[] _river;

    private TravelRaster(KingdomId centre, IReadOnlyList<KingdomId> kingdoms, int i0, int j0, int width, int height)
    {
        Centre = centre;
        Kingdoms = kingdoms;
        I0 = i0;
        J0 = j0;
        Width = width;
        Height = height;
        var n = width * height;
        _kind = new byte[n];
        _cost = new float[n];
        _height = new float[n];
        _kingdom = new byte[n];
        _hamlet = new GridCoord[n];
        _elevation = new byte[n];
        _lake = new bool[n];
        _link = new bool[n * 8];
        _river = new bool[n];
    }

    /// <summary>The kingdom in the middle of the nine.</summary>
    public KingdomId Centre { get; }

    /// <summary>The nine kingdoms, ordered by key, as the travel network orders them.</summary>
    public IReadOnlyList<KingdomId> Kingdoms { get; }

    /// <summary>The global cell coordinate of the first column and row.</summary>
    public int I0 { get; }
    public int J0 { get; }
    public int Width { get; }
    public int Height { get; }

    /// <summary>How many cells the raster has: its width times its height.</summary>
    public int Count => Width * Height;

    /// <summary>None, Sea or Land.</summary>
    public byte Kind(int cell) => _kind[cell];

    /// <summary>
    /// The travel cost per km of a cell as the shortest-path forests of section 16.2 read it: the
    /// road cost of a land cell raised by 1 + height / 1500 m, and the lane cost of a sea cell.
    /// </summary>
    public double CostPerKm(int cell) => _cost[cell];

    /// <summary>The estimated height of a land cell in metres.</summary>
    public double HeightM(int cell) => _height[cell];

    /// <summary>The kingdom a cell belongs to; null for a cell of none of the nine.</summary>
    public KingdomId? KingdomOf(int cell) => _kind[cell] == None ? null : Kingdoms[_kingdom[cell]];

    /// <summary>The hamlet the centre of a cell lies in; null for a cell of none of the nine.</summary>
    public HamletId? HamletOf(int cell) => _kind[cell] == None ? null : new HamletId(new HamletCellId(_hamlet[cell]));

    /// <summary>The elevation of the county of a cell: Ocean for a sea cell and a cell of none of the nine.</summary>
    public Elevation ElevationOf(int cell) => Elevation.All[_elevation[cell]];

    /// <summary>Whether the centre of a land cell lies in a lake.</summary>
    public bool InLake(int cell) => _lake[cell];

    /// <summary>Whether a navigable river links a cell with its neighbour by a move of <see cref="Moves"/>.</summary>
    public bool RiverLink(int cell, int move) => _link[cell * 8 + move];

    /// <summary>Whether a navigable river passes through a cell: it has a river link to a neighbour.</summary>
    public bool HasRiver(int cell) => _river[cell];

    /// <summary>The cell a point lies in; −1 off the raster.</summary>
    public int CellAt(WorldPoint p)
    {
        var x = (int)Math.Floor(p.X / CellSize) - I0;
        var y = (int)Math.Floor(p.Y / CellSize) - J0;
        return x < 0 || y < 0 || x >= Width || y >= Height ? -1 : y * Width + x;
    }

    /// <summary>The centre of a cell.</summary>
    public WorldPoint CentreOf(int cell) => new((I0 + cell % Width + 0.5) * CellSize, (J0 + cell / Width + 0.5) * CellSize);

    /// <summary>The neighbour of a cell by a move of <see cref="Moves"/>; −1 off the raster.</summary>
    public int Neighbour(int cell, int move)
    {
        var x = cell % Width + Moves[move].Dx;
        var y = cell / Width + Moves[move].Dy;
        return x < 0 || y < 0 || x >= Width || y >= Height ? -1 : y * Width + x;
    }

    /// <summary>The length of a move in km.</summary>
    public static double MoveKm(int move) => (move < 4 ? 1 : DetMath.Sqrt2) * CellSize / 1000;

    /// <summary>
    /// The cost of a step between two neighbouring land cells as a road of section 16.2 costs it:
    /// the length in km times the mean cost of the two cells, raised by the slope. It leaves out
    /// the half bridge of a river. Negative where either cell is not land.
    /// </summary>
    public double LandStep(int cell, int move)
    {
        var b = Neighbour(cell, move);
        if (b < 0 || _kind[cell] != Land || _kind[b] != Land) return -1;
        var lengthKm = MoveKm(move);
        var c = (_cost[cell] + _cost[b]) / 2.0;
        var climb = Math.Abs(_height[b] - _height[cell]);
        var steep = climb / (lengthKm * 1000) / 0.05;
        return lengthKm * c * (1 + Math.Min(12, steep * steep));
    }

    /// <summary>The raster of the nine kingdoms around a kingdom. It takes them to the Detailed stage.</summary>
    internal static TravelRaster Around(World world, KingdomId centre)
    {
        var around = new List<GridCoord>();
        for (var dj = -1; dj <= 1; dj++)
            for (var di = -1; di <= 1; di++)
                around.Add(centre.Coord.Offset(di, dj));
        around.Sort();
        var grids = around.Select(r => world.CostGridOf(new KingdomId(r))).ToArray();

        var i0 = grids.Min(g => g.I0);
        var j0 = grids.Min(g => g.J0);
        var w = grids.Max(g => g.I0 + g.Width) - i0;
        var h = grids.Max(g => g.J0 + g.Height) - j0;
        var raster = new TravelRaster(centre, around.Select(r => new KingdomId(r)).ToArray(), i0, j0, w, h);

        for (var g = 0; g < grids.Length; g++)
        {
            var grid = grids[g];
            for (var y = 0; y < grid.Height; y++)
                for (var x = 0; x < grid.Width; x++)
                {
                    var own = y * grid.Width + x;
                    var k = grid.Kind[own];
                    if (k == CostGrid.NotOwn) continue;
                    var c = (grid.J0 - j0 + y) * w + grid.I0 - i0 + x;
                    raster._kind[c] = k;
                    raster._kingdom[c] = (byte)g;
                    raster._hamlet[c] = grid.Hamlet[own];
                    raster._elevation[c] = grid.ElevationIndex[own];
                    raster._lake[c] = grid.InLake[own];
                    raster._height[c] = grid.HeightM[own];
                    raster._cost[c] = k == CostGrid.Land
                        ? (float)(grid.Cost[own] * (1 + grid.HeightM[own] / 1500.0))
                        : grid.Cost[own];
                }
        }
        foreach (var grid in grids)
            foreach (var link in grid.Links)
            {
                int ax = link.Ia - i0, ay = link.Ja - j0, bx = link.Ib - i0, by = link.Jb - j0;
                if (ax < 0 || ay < 0 || bx < 0 || by < 0 || ax >= w || bx >= w || ay >= h || by >= h) continue;
                var a = ay * w + ax;
                var b = by * w + bx;
                if (raster._kind[a] == None || raster._kind[b] == None) continue;
                var m = MoveIndex(bx - ax, by - ay);
                var back = MoveIndex(ax - bx, ay - by);
                if (m < 0) continue;
                raster._link[a * 8 + m] = true;
                raster._link[b * 8 + back] = true;
                raster._river[a] = true;
                raster._river[b] = true;
            }
        return raster;
    }

    private static int MoveIndex(int dx, int dy)
    {
        for (var m = 0; m < 8; m++)
            if (Moves[m].Dx == dx && Moves[m].Dy == dy) return m;
        return -1;
    }
}
