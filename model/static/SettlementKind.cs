namespace model;

/// <summary>
/// What a settlement is: a village, a town or a city, smallest first. A Prospect is for one of
/// them (map-generation.md section 15). The descriptions say what the place looks like.
/// </summary>
public sealed class SettlementKind : StaticType<SettlementKind>
{
    public static readonly SettlementKind Village = new(
        "village", "Village",
        description: "A cluster of low farmhouses with thatched or turf roofs round a green or along one muddy lane: barns, byres and kitchen gardens, a well, a small shrine and a threshing floor, with a mill or a smithy at the edge. Strip fields, pasture and woodland begin behind the last fence, and there is no wall.",
        lore: "A village is one harvest, one well and a handful of surnames. Everyone is kin or a neighbour's kin, a stranger is news for a month, and the elders settle what the lord's bailiff does not hear of.");

    public static readonly SettlementKind Town = new(
        "town", "Town",
        description: "A small market place: a square with a well, a temple, an inn, a row of workshops and a weekly market, behind a ditch and a palisade or a low wall. Fields and gardens begin at the last house.",
        lore: "A town is where the country comes on market day. Everyone knows whose daughter you are, and the lord's bailiff lives in the big house by the square.");

    public static readonly SettlementKind City = new(
        "city", "City",
        description: "A large walled place: stone walls with towers and gates, crowded streets of tall, narrow houses, guild halls, a great temple, markets for every trade, and a castle or a palace. Its smoke is seen from far off, and suburbs spill out along the roads.",
        lore: "A city eats more people than are born in it, and fills up again from the villages. They come because behind its walls no one asks who their father was.");

    public string Description { get; }
    public string Lore { get; }

    private SettlementKind(string id, string name, string description, string lore) : base(id, name) =>
        (Description, Lore) = (description, lore);
}
