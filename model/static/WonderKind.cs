namespace model;

/// <summary>
/// What a wonder is: natural, ancient or magical (map-generation.md section 20). Most wonders are
/// natural or ancient, and a few are magical.
/// </summary>
public sealed class WonderKind : StaticType<WonderKind>
{
    public static readonly WonderKind Natural = new("natural", "Natural", "Made by the land, the water or the weather, or grown.");
    public static readonly WonderKind Ancient = new("ancient", "Ancient", "Very old remains, made or left so long ago that nobody living remembers the making.");
    public static readonly WonderKind Magical = new("magical", "Magical", "A place that the Supernatural has made, and that the land alone would not hold.");

    public string Description { get; }

    private WonderKind(string id, string name, string description) : base(id, name) => Description = description;
}
