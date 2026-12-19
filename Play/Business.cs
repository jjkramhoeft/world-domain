using model;

namespace Play;

/// <summary>
/// Who does business with the player, and what it has to offer (docs/plans/talk-rework.md,
/// "Topics"): the hook of the topic Business. Nothing is bought yet. What a vocation offers is
/// made up here, as what a reason knows is: the domain has no goods, and the plan of trade
/// replaces the list.
/// </summary>
public static class Business
{
    /// <summary>What a vocation sells, in a few words. A first list.</summary>
    private static readonly IReadOnlyDictionary<Vocation, string> Goods = new Dictionary<Vocation, string>
    {
        [Vocation.Miller] = "flour and meal",
        [Vocation.Baker] = "bread",
        [Vocation.Brewer] = "ale and beer",
        [Vocation.Butcher] = "meat and sausages",
        [Vocation.CharcoalBurner] = "charcoal",
        [Vocation.Smelter] = "metal in bars",
        [Vocation.Tanner] = "tanned hides",
        [Vocation.Weaver] = "cloth and rope",
        [Vocation.Smith] = "tools, nails and blades",
        [Vocation.Carpenter] = "furniture and woodwork",
        [Vocation.Shipwright] = "boats",
        [Vocation.Mason] = "cut stone and stonework",
        [Vocation.Potter] = "pots and jars",
        [Vocation.Glassmaker] = "glass and bottles",
        [Vocation.Leatherworker] = "shoes, belts and bags",
        [Vocation.Tailor] = "clothes",
        [Vocation.Jeweller] = "rings and jewellery",
        [Vocation.Artist] = "pictures and carvings",
        [Vocation.Artificer] = "mechanisms and instruments",
        [Vocation.Merchant] = "goods from far away",
        [Vocation.Shopkeeper] = "everyday goods",
        [Vocation.Innkeeper] = "a bed, a meal and a drink",
    };

    /// <summary>The vocations that do business: the sectors Processing and Craft, and the merchant, the shopkeeper and the innkeeper.</summary>
    public static IEnumerable<Vocation> Vocations => Goods.Keys;

    /// <summary>What a vocation sells. Null for one that does no business.</summary>
    public static string? GoodsOf(Vocation? vocation) => vocation is not null && Goods.TryGetValue(vocation, out var goods) ? goods : null;

    /// <summary>Whether a person does business with the player: by its vocation, and not while it is still an apprentice.</summary>
    public static bool Does(Person person) => GoodsOf(person.Vocation) is not null && person.Grade != Grade.Apprentice;

    /// <summary>Whether a person has a workshop another could work in: a crafter.</summary>
    public static bool HasWorkshop(Person person) => person.Vocation?.Sector == VocationSector.Craft;
}
