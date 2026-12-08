namespace model;

/// <summary>
/// Integer indices of a grid square. Every grid square of a level holds exactly one Voronoi site,
/// so a grid coordinate is the deterministic identity of a cell.
/// </summary>
public readonly record struct GridCoord(int I, int J) : IComparable<GridCoord>
{
    /// <summary>
    /// Packs (i, j) into one number: (i + 2^21)·2^22 + (j + 2^21). Keys order cells by i first,
    /// then j. Several generation steps break ties "by key".
    /// </summary>
    public long Key => ((long)I + (1L << 21)) * (1L << 22) + ((long)J + (1L << 21));

    public static GridCoord FromKey(long key) =>
        new((int)(key / (1L << 22) - (1L << 21)), (int)(key % (1L << 22) - (1L << 21)));

    public int CompareTo(GridCoord other) => Key.CompareTo(other.Key);

    public GridCoord Offset(int di, int dj) => new(I + di, J + dj);

    public override string ToString() => $"({I}, {J})";
}
