namespace model;

// All structural identities are deterministic: a kingdom, a county cell and a hamlet cell are a
// coordinate in the grid of their level, and a county and a hamlet have the identity of their
// root cell. No database generated ids appear in the domain.

/// <summary>Kingdom = coordinate in the kingdom grid.</summary>
public readonly record struct KingdomId(GridCoord Coord)
{
    public KingdomId(int i, int j) : this(new GridCoord(i, j)) { }
    public override string ToString() => $"K{Coord}";
}

/// <summary>County cell = coordinate in the county grid.</summary>
public readonly record struct CountyCellId(GridCoord Coord)
{
    public CountyCellId(int i, int j) : this(new GridCoord(i, j)) { }
    public override string ToString() => $"C{Coord}";
}

/// <summary>Hamlet cell = coordinate in the hamlet grid.</summary>
public readonly record struct HamletCellId(GridCoord Coord)
{
    public HamletCellId(int i, int j) : this(new GridCoord(i, j)) { }
    public override string ToString() => $"H{Coord}";
}

/// <summary>
/// A County is one or more county cells that have merged. It has the identity of its root cell -
/// the cell the others have merged into.
/// </summary>
public readonly record struct CountyId(CountyCellId Root)
{
    public CountyId(int i, int j) : this(new CountyCellId(i, j)) { }
    public GridCoord Coord => Root.Coord;
    public override string ToString() => $"County{Root.Coord}";
}

/// <summary>
/// A Hamlet is one or more hamlet cells that have merged. It has the identity of its root cell,
/// and it belongs to the county of that cell.
/// </summary>
public readonly record struct HamletId(HamletCellId Root)
{
    public HamletId(int i, int j) : this(new HamletCellId(i, j)) { }
    public GridCoord Coord => Root.Coord;
    public override string ToString() => $"Hamlet{Root.Coord}";
}
