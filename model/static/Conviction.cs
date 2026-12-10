namespace model;

/// <summary>
/// A conviction: what a person believes (society-generation.md section 10). Ten convictions, each
/// from −50 to 50 with 0 in the middle: at −50 the person rejects it, at 50 it holds it fully.
/// The stats of a person hold one number for each, in the order of the list.
/// </summary>
public sealed class Conviction : StaticType<Conviction>
{
    public static readonly Conviction Law = new("law", "Law", "Rules must be obeyed.");
    public static readonly Conviction Tradition = new("tradition", "Tradition", "The old ways are right.");
    public static readonly Conviction Family = new("family", "Family", "Kin come first.");
    public static readonly Conviction Wealth = new("wealth", "Wealth", "Money is the measure of worth.");
    public static readonly Conviction Faith = new("faith", "Faith", "The gods are real and watching.");
    public static readonly Conviction Knowledge = new("knowledge", "Knowledge", "Learning is sacred.");
    public static readonly Conviction Power = new("power", "Power", "Strength earns the right to rule.");
    public static readonly Conviction Freedom = new("freedom", "Freedom", "No one should be ruled.");
    public static readonly Conviction Pleasures = new("pleasures", "Pleasures", "Life is for enjoying.");
    public static readonly Conviction Nature = new("nature", "Nature", "The wild and its creatures come first.");

    /// <summary>The lowest and the highest number a conviction can have.</summary>
    public const int Lowest = -50, Highest = 50;

    /// <summary>What a person at 50 believes.</summary>
    public string Description { get; }

    private Conviction(string id, string name, string description) : base(id, name) =>
        Description = description;
}
