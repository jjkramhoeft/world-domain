namespace model;

/// <summary>
/// The nine sectors the vocations are grouped in (society-generation.md section 8). The
/// descriptions follow the column "What the work is" of docs/research/vocations.md section 2.1.
/// </summary>
public sealed class VocationSector : StaticType<VocationSector>
{
    public static readonly VocationSector LandAndWater = new(
        "landAndWater", "Land and water", Ability.Endurance, Ability.Attunement,
        "Wins a raw resource from the land or the water: the farmer, the herder, the fisher, the miner.");

    public static readonly VocationSector Processing = new(
        "processing", "Processing", Ability.Endurance, Ability.Dexterity,
        "Turns a raw resource into food, drink, fuel or a material, the first steps of a chain: the miller, the brewer, the smelter, the tanner.");

    public static readonly VocationSector Craft = new(
        "craft", "Craft", Ability.Dexterity, Ability.Wits,
        "Turns materials into finished goods: the smith, the carpenter, the mason, the jeweller.");

    public static readonly VocationSector TradeAndTransport = new(
        "tradeAndTransport", "Trade and transport", Ability.Presence, Ability.Wits,
        "Moves goods and people, and buys and sells: the merchant, the shopkeeper, the carter, the sailor, the innkeeper.");

    public static readonly VocationSector Service = new(
        "service", "Service", Ability.Insight, Ability.Presence,
        "Works on persons, not on goods: the healer, the servant, the entertainer, the courtesan.");

    public static readonly VocationSector GovernanceAndWar = new(
        "governanceAndWar", "Governance and war", Ability.Presence, Ability.Might,
        "Rules, administers, fights and keeps order: the noble, the official, the soldier, the guard.");

    public static readonly VocationSector FaithAndLearning = new(
        "faithAndLearning", "Faith and learning", Ability.Wits, Ability.Insight,
        "Keeps the cult, the records and the knowledge: the priest, the scribe, the scholar.");

    public static readonly VocationSector Supernatural = new(
        "supernatural", "Supernatural", Ability.Magic, Ability.Wits,
        "Works with magic and the unseen, what the Supernatural field stands for: the mage, the alchemist, the seer.");

    public static readonly VocationSector Margins = new(
        "margins", "Margins", Ability.Endurance, Ability.Agility,
        "Unskilled, dependent or outlawed work at the bottom of society: the labourer, the beggar, the thief, the bandit.");

    /// <summary>The ability the work of the sector trains most, where a vocation of it names no other (society §10).</summary>
    public Ability MainAbility { get; }

    /// <summary>The ability the work of the sector trains second, where a vocation of it names no other (society §10).</summary>
    public Ability SecondaryAbility { get; }

    /// <summary>What the work of the sector is, with some of its vocations.</summary>
    public string Description { get; }

    private VocationSector(string id, string name, Ability mainAbility, Ability secondaryAbility, string description) : base(id, name) =>
        (MainAbility, SecondaryAbility, Description) = (mainAbility, secondaryAbility, description);
}
