namespace model;

/// <summary>What the holy place of a belief is (society-generation.md section 11.4).</summary>
public sealed class HolyPlaceKind : StaticType<HolyPlaceKind>
{
    public static readonly HolyPlaceKind Temple = new("temple", "Temple", "A great house of the belief, built where it began.");
    public static readonly HolyPlaceKind Shrine = new("shrine", "Shrine", "A small place with an altar, kept by a few.");
    public static readonly HolyPlaceKind Cave = new("cave", "Cave", "A cave the founder went into, with lamps on the way down.");
    public static readonly HolyPlaceKind Grove = new("grove", "Grove", "A stand of old trees that is never cut.");
    public static readonly HolyPlaceKind Spring = new("spring", "Spring", "A spring or a pool, with offerings in the water.");
    public static readonly HolyPlaceKind Peak = new("peak", "Peak", "A height under the open sky, with an altar of stacked stone.");

    public string Description { get; }

    private HolyPlaceKind(string id, string name, string description) : base(id, name) => Description = description;
}
