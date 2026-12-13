namespace model;

/// <summary>
/// A band on the field of a coat of arms, what the heralds call an ordinary
/// (society-generation.md section 4.11).
/// </summary>
public sealed class Ordinary : StaticType<Ordinary>
{
    public static readonly Ordinary Fess = new("fess", "Bar", "a {0} bar", "a broad {0} band across the middle of the shield from side to side");
    public static readonly Ordinary Pale = new("pale", "Upright stripe", "a {0} upright stripe", "a broad {0} band down the middle of the shield from top to bottom");
    public static readonly Ordinary Bend = new("bend", "Slanting stripe", "a {0} slanting stripe", "a broad {0} diagonal band from the upper left to the lower right of the shield");
    public static readonly Ordinary Chevron = new("chevron", "Chevron", "a {0} chevron", "a broad {0} chevron, an upturned V, across the shield");
    public static readonly Ordinary Cross = new("cross", "Cross", "a {0} cross", "a broad {0} upright cross that reaches the edges of the shield");
    public static readonly Ordinary Saltire = new("saltire", "Slanted cross", "a {0} slanted cross", "a broad {0} diagonal cross, an X, that reaches the edges of the shield");
    public static readonly Ordinary Chief = new("chief", "Band at the top", "a {0} band at the top", "a broad {0} band along the top edge of the shield");
    public static readonly Ordinary Base = new("base", "Band at the foot", "a {0} band at the foot", "a broad {0} band along the foot of the shield");
    public static readonly Ordinary Bordure = new("bordure", "Border", "a {0} border", "a broad {0} border all round the edge of the shield");

    /// <summary>The band in the words of a blazon: {0} is its color, with its line when it is not straight.</summary>
    public string Blazon { get; }

    /// <summary>The band as a picture shows it: {0} is its color.</summary>
    public string Picture { get; }

    private Ordinary(string id, string name, string blazon, string picture) : base(id, name) =>
        (Blazon, Picture) = (blazon, picture);
}
