namespace model;

/// <summary>
/// A Faction: an organized group of people with a common purpose, a political grouping of one
/// kingdom (society-generation.md section 4). Its identity is the kingdom and the slot.
/// Everything in it is derived data.
/// </summary>
public class Faction
{
    /// <summary>The slot of the ruling faction.</summary>
    public const int RulingSlot = 0;
    /// <summary>The slot of the opposition.</summary>
    public const int OppositionSlot = 1;
    /// <summary>The slot of the first lesser faction.</summary>
    public const int FirstLesserSlot = 2;

    /// <summary>
    /// The identity: the kingdom and the slot in it. Slot 0 is the ruling faction, 1 the
    /// opposition, 2 and up the lesser factions. Slot 1 is empty in a kingdom without an opposition.
    /// </summary>
    public FactionId Id { get; init; }

    /// <summary>Not generated yet.</summary>
    public string? Name { get; init; }

    /// <summary>How the faction stands in its kingdom: ruling, opposition or lesser.</summary>
    public required FactionRole Role { get; init; }

    /// <summary>What binds its members.</summary>
    public required FactionType Type { get; init; }

    /// <summary>The name of its type in its role: a crown, a guild, a sect. No rule reads it.</summary>
    public required FactionForm Form { get; init; }

    /// <summary>
    /// The race of its leaders. A faction of the type Race holds that race only; any other faction
    /// is open to the races of its seat.
    /// </summary>
    public required Race LeadRace { get; init; }

    /// <summary>The hamlet of the Prospect the faction sits on. Null in a kingdom without a Prospect on show.</summary>
    public HamletId? Seat { get; init; }

    /// <summary>The id of the kind of a lesser faction, and of the trade of a guild in opposition. Null otherwise.</summary>
    public string? Kind { get; init; }

    /// <summary>The vocations the faction gathers, for a guild, an order and a circle. Empty otherwise.</summary>
    public IReadOnlyList<Vocation> Vocations { get; init; }

    /// <summary>What an opposition stands on. Null for the other roles.</summary>
    public OppositionGround? Ground { get; init; }

    /// <summary>0 to 1. The ruling faction: 1 − the tension of the kingdom. The opposition: the tension. A lesser faction: its fit.</summary>
    public double Grip { get; init; }

    /// <summary>
    /// The belief the faction holds: one of the beliefs of its kingdom, for a faction of the type
    /// Belief (society-generation.md section 11.5). Null for a faction of another type.
    /// </summary>
    public BeliefId? Belief { get; internal set; }

    /// <summary>Its main color: the field of its banner and the cloth of its livery.</summary>
    public Color? MainColor { get; init; }

    /// <summary>Its secondary color: the device on the banner and the trim of the livery. Never the main color.</summary>
    public Color? SecondaryColor { get; init; }

    public Faction()
    {
        Name = null;
        Vocations = [];
    }

    /// <summary>The slot of the faction in its kingdom.</summary>
    public int Slot => Id.Slot;
}
