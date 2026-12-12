namespace model;

/// <summary>
/// How rare a wonder is: uncommon or rare (map-generation.md section 20.3). No wonder is common.
/// With about one wonder for every second kingdom no type has a frequency of its own, so the
/// rarity is a weight between the types that fit a kingdom.
/// </summary>
public sealed class WonderRarity : StaticType<WonderRarity>
{
    public static readonly WonderRarity Uncommon = new("uncommon", "Uncommon", 3);
    public static readonly WonderRarity Rare = new("rare", "Rare", 1);

    /// <summary>The weight of a type of this rarity in the draw among the types that fit a kingdom.</summary>
    public int Weight { get; }

    private WonderRarity(string id, string name, int weight) : base(id, name) => Weight = weight;
}
