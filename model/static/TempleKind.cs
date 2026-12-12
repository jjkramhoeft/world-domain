namespace model;

/// <summary>What a belief has built in a city or a town (society-generation.md section 11.6).</summary>
public sealed class TempleKind : StaticType<TempleKind>
{
    public static readonly TempleKind Temple = new("temple", "Temple", "A house of the belief with priests of its own: the belief is strong in the place.");
    public static readonly TempleKind Shrine = new("shrine", "Shrine", "An altar in a small house or a corner of the market, kept by the few of the belief who live in the place.");

    public string Description { get; }

    private TempleKind(string id, string name, string description) : base(id, name) => Description = description;
}
