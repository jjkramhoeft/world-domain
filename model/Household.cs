namespace model;

/// <summary>
/// A Household: a family and its servants, living in one settlement
/// (society-generation.md section 6). A household shares its wealth and its faction. Its identity
/// is the kingdom and the slot. Everything in it is derived data.
/// </summary>
public class Household
{
    /// <summary>
    /// The identity: the kingdom and the slot in it, the index among the households of the
    /// kingdom. The households of the factions come first, by faction and round, then the others
    /// by the rank of their settlement.
    /// </summary>
    public HouseholdId Id { get; init; }

    /// <summary>The settlement the household lives in.</summary>
    public SettlementId Settlement { get; init; }

    /// <summary>The faction the household belongs to. Null for a household of no faction.</summary>
    public FactionId? Faction { get; init; }

    /// <summary>
    /// The belief of the household: one of the beliefs of its kingdom (society-generation.md
    /// section 11.6). Null for a household that holds none.
    /// </summary>
    public BeliefId? Belief { get; internal set; }

    /// <summary>The race of the family.</summary>
    public required Race Race { get; init; }

    /// <summary>How well off the household is.</summary>
    public required WealthLevel Wealth { get; init; }

    /// <summary>
    /// The vocation of the head of the household (society-generation.md section 6 and 7): it is
    /// drawn with the household, because the wealth of the household reads it. Null where no
    /// vocation has a weight in the place.
    /// </summary>
    public Vocation? HeadVocation { get; init; }

    /// <summary>
    /// What moved the wealth of the household one level from the wealth it was first drawn with:
    /// the land around its place, by the vocation of its head (society-generation.md section 6).
    /// Null for a household whose wealth was not moved. No rule reads it.
    /// </summary>
    public HouseholdFortune? Fortune { get; init; }

    /// <summary>The surname of the family. The households of one faction of the type Family are one house and share it.</summary>
    public required string Surname { get; init; }

    /// <summary>The sex of the head of the household.</summary>
    public required Sex HeadSex { get; init; }

    /// <summary>The age of the head of the household, in the years of its race at the start of play.</summary>
    public int HeadAge { get; init; }

    /// <summary>The age of the head of the household in human years (society-generation.md section 7).</summary>
    public int HeadHumanAge { get; init; }

    /// <summary>How many persons the family holds, the head included. At least 1.</summary>
    public int Family { get; init; }

    /// <summary>The servants of the household, per race, in the order of the races of the settlement. Empty without servants.</summary>
    public IReadOnlyList<RacePersons> Servants { get; init; }

    /// <summary>
    /// The household is a branch of a house: how its head is kin of the head of the first
    /// household of the house. Null otherwise.
    /// </summary>
    public HouseholdKin? Kin { get; init; }

    /// <summary>
    /// The persons of the household, by slot: the head, then the family, then the servants. From
    /// the Peopled stage of the kingdom on.
    /// </summary>
    public IReadOnlyList<Person> Persons { get; internal set; }

    public Household()
    {
        Servants = [];
        Persons = [];
    }

    /// <summary>How many servants the household holds.</summary>
    public long ServantCount => Servants.Sum(s => s.Persons);

    /// <summary>How many persons the household holds: the family and the servants.</summary>
    public long Size => Family + ServantCount;

    /// <summary>The slot of the household in its kingdom.</summary>
    public int Slot => Id.Slot;

    /// <summary>The head of the household; null before the Peopled stage.</summary>
    public Person? Head => Persons.FirstOrDefault();
}
