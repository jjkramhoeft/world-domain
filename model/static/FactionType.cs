namespace model;

/// <summary>
/// What binds the members of a faction (society-generation.md section 4.1).
/// </summary>
public sealed class FactionType : StaticType<FactionType>
{
    public static readonly FactionType Family = new(
        "family", "Family",
        description: "Bound by blood and marriage: a house and its household.",
        lore: "The oldest bond, and the one that outlasts every other. A house remembers a slight for five generations and a kindness for two.");

    public static readonly FactionType Race = new(
        "race", "Race",
        description: "Bound by a people: one race, its clans and its customs.",
        lore: "A people looks after its own first. In the Ashen Years each of them learnt who would open a gate to it, and none has forgotten.");

    public static readonly FactionType Vocation = new(
        "vocation", "Vocation",
        description: "Bound by work: a trade, its masters and its monopoly.",
        lore: "A trade is a brotherhood with secrets, dues and a feast day. Its masters decide who may work, and call that protecting the craft.");

    public static readonly FactionType Belief = new(
        "belief", "Belief",
        description: "Bound by a faith: a temple, an order, a sect.",
        lore: "A faith holds what the crown cannot reach: the conscience, the calendar and the dead. It is also the largest landlord in most kingdoms.");

    public static readonly FactionType Magic = new(
        "magic", "Magic",
        description: "Bound by the arcane: a college, a circle, a cabal.",
        lore: "The sorcerer-kings ruled the Old Realms and broke them. Every bond of mages since has been watched for the same ambition, usually with reason.");

    public static readonly FactionType Place = new(
        "place", "Place",
        description: "Bound by a home: a town or a valley that rules itself.",
        lore: "Town air makes free, the saying goes: a year and a day inside the walls, and no lord may claim you. Those who share a wall or a valley defend it together.");

    public string Description { get; }
    public string Lore { get; }

    private FactionType(string id, string name, string description, string lore) : base(id, name) =>
        (Description, Lore) = (description, lore);
}
