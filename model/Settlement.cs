namespace model;

/// <summary>
/// A Settlement: a city, a town or a village on a Prospect on show
/// (society-generation.md section 5.2). Its identity is the kingdom and the slot. Everything in
/// it is derived data.
/// </summary>
public class Settlement
{
    /// <summary>The identity: the kingdom and the slot in it, the index of its Prospect among the Prospects of the kingdom.</summary>
    public SettlementId Id { get; init; }

    /// <summary>Its name: the name of its Prospect (society-generation.md section 5.3). No other settlement of the kingdom has it.</summary>
    public required string Name { get; init; }

    /// <summary>A city, a town or a village. The capital is a city whatever its Prospect is for.</summary>
    public required SettlementKind Kind { get; init; }

    /// <summary>The city is the capital of the kingdom: the seat of its ruling faction.</summary>
    public bool Capital { get; init; }

    /// <summary>The hamlet of its Prospect.</summary>
    public HamletId Hamlet { get; init; }

    /// <summary>Its rank among the settlements of the kingdom, from 1: the capital, the other cities, the towns, then the villages.</summary>
    public int Rank { get; init; }

    /// <summary>How many persons live in it.</summary>
    public long Persons { get; init; }

    /// <summary>
    /// The persons of each of its races, in the order of the races of the Prospect: the largest
    /// around it first and the drawn one last. A race of the list can hold nobody in a small
    /// place. A village lists the races that live in it only.
    /// </summary>
    public IReadOnlyList<RacePersons> Races { get; init; }

    /// <summary>
    /// The temples and the shrines of a city or a town, the belief of the most households first
    /// (society-generation.md section 11.6). From the Housed stage of the kingdom on. A village has none.
    /// </summary>
    public IReadOnlyList<Temple> Temples { get; internal set; }

    public Settlement()
    {
        Races = [];
        Temples = [];
    }

    /// <summary>The slot of the settlement in its kingdom.</summary>
    public int Slot => Id.Slot;

    public bool IsCity => Kind == SettlementKind.City;
    public bool IsTown => Kind == SettlementKind.Town;
    public bool IsVillage => Kind == SettlementKind.Village;
}
