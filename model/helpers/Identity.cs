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

// A faction = its kingdom + a slot index. The identity is deterministic, and it says where the
// faction was generated: it never changes.

/// <summary>A faction = its kingdom + its slot: 0 the ruling faction, 1 the opposition, 2 and up the lesser factions.</summary>
public readonly record struct FactionId(KingdomId Kingdom, int Slot)
{
    public override string ToString() => $"{Kingdom}/F{Slot}";
}

/// <summary>
/// A belief = the square of kingdoms it is drawn in + its slot in the square. A belief belongs to
/// no kingdom: it is found in every kingdom it reaches.
/// </summary>
public readonly record struct BeliefId(GridCoord Square, int Slot)
{
    public override string ToString() => $"B{Square}/{Slot}";
}

/// <summary>A settlement (a city, a town or a village) = its kingdom + its slot: the index of its Prospect among the Prospects of the kingdom.</summary>
public readonly record struct SettlementId(KingdomId Kingdom, int Slot)
{
    public override string ToString() => $"{Kingdom}/S{Slot}";
}

/// <summary>A household = its kingdom + its slot: the index among the households of the kingdom.</summary>
public readonly record struct HouseholdId(KingdomId Kingdom, int Slot)
{
    public override string ToString() => $"{Kingdom}/H{Slot}";
}

/// <summary>A person = its household + its slot in it: 0 the head, then the family, then the servants.</summary>
public readonly record struct PersonId(HouseholdId Household, int Slot)
{
    public PersonId(KingdomId kingdom, int household, int slot) : this(new HouseholdId(kingdom, household), slot) { }

    /// <summary>The kingdom of the household of the person.</summary>
    public KingdomId Kingdom => Household.Kingdom;

    public override string ToString() => $"{Household}/P{Slot}";
}
