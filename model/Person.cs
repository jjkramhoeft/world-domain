namespace model;

/// <summary>
/// A Person (society-generation.md section 7). Its identity is its household and its slot in it.
/// Everything in it is derived data: the person as it is at the start of play.
/// </summary>
public class Person
{
    /// <summary>
    /// The identity: the household and the slot in it, 0 the head, then the family, then the
    /// servants. It says where the person was generated and never changes.
    /// </summary>
    public PersonId Id { get; set; }

    /// <summary>The given name, from the name generator in the name style of the race.</summary>
    public required string GivenName { get; set; }

    /// <summary>The surname: that of the household for the family, its own for a servant.</summary>
    public required string Surname { get; set; }

    /// <summary>The race of the person.</summary>
    public required Race Race { get; set; }

    public required Sex Sex { get; set; }

    /// <summary>The age in years at the start of play.</summary>
    public int Age { get; set; }

    /// <summary>The position of the person in the household.</summary>
    public required HouseholdRole Role { get; set; }

    /// <summary>The vocation of the person. Null for a child and where no vocation fits.</summary>
    public Vocation? Vocation { get; set; }

    /// <summary>The husband or the wife. Null without one in the household.</summary>
    public PersonId? Spouse { get; set; }

    /// <summary>The father. Null when he does not live in the household.</summary>
    public PersonId? Father { get; set; }

    /// <summary>The mother. Null when she does not live in the household.</summary>
    public PersonId? Mother { get; set; }

    /// <summary>The looks of the person: its portrait components (society-generation.md section 9), drawn with the person.</summary>
    public Looks? Looks { get; set; }

    /// <summary>The given name and the surname.</summary>
    public string Name => GivenName + " " + Surname;

    /// <summary>The household the person was generated in.</summary>
    public HouseholdId Household => Id.Household;

    /// <summary>The slot of the person in its household.</summary>
    public int Slot => Id.Slot;
}
