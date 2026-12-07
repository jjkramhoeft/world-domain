namespace model;

/// <summary>
/// The tier of a place, lowest first (society-generation.md section 8). A tier follows from what the place is, not from its head count. The descriptions say what life in the tier is like.
/// </summary>
public sealed class SettlementTier : StaticType<SettlementTier>
{
    public static readonly SettlementTier Countryside = new(
        "countryside", "Countryside",
        description: "The land outside the towns: villages, hamlets and lone farms among fields, pasture and wood, with a mill on the stream, a small shrine and a manor house. Where most people live, and where nearly all of them work the land.",
        lore: "The common people live here and are born, wed and buried within sight of one tower. The year is the plough, the scythe and the feast days.");

    public static readonly SettlementTier Town = new(
        "town", "Town",
        description: "The life of a small market town: a few streets of craftsmen and shopkeepers round a market square, where the country comes to sell and buy. Everyone knows everyone, and a guild is a dozen masters.",
        lore: "A townsman is a farmer's grandson with a trade. The guild, the market cross and the council of twelve are the whole of public life.");

    public static readonly SettlementTier City = new(
        "city", "City",
        description: "The life of a city: whole streets given to one trade, great merchants and their warehouses, schools, courts and temples, and crowds of labourers, servants, beggars and thieves. Here are the rare crafts that a town cannot feed.",
        lore: "A city has a stranger in every street and a guild for every craft, the thieves and the beggars included. What is new begins here, and what is banned is sold here.");

    public static readonly SettlementTier Capital = new(
        "capital", "Capital",
        description: "The seat of a ruler: a city with a court. A palace or a citadel above the roofs, the halls of the officials, the mint and the treasury, the houses of the great families, envoys from other lands, and the finest craftsmen there are, who work for the court.",
        lore: "Where the court sits, everything is for sale and everyone is a petitioner. The capital lives on the taxes of the realm, and is the first place to riot.");

    public string Description { get; }
    public string Lore { get; }

    private SettlementTier(string id, string name, string description, string lore) : base(id, name) =>
        (Description, Lore) = (description, lore);
}
