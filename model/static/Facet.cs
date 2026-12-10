namespace model;

/// <summary>
/// A facet: how a person tends to act (society-generation.md section 10). Ten facets, each from
/// 0 to 100 with 50 in the middle: 0 is the low end and 100 the high end. The stats of a person
/// hold one number for each, in the order of the list.
/// </summary>
public sealed class Facet : StaticType<Facet>
{
    public static readonly Facet Boldness = new("boldness", "Boldness", "timid", "reckless", "How readily the person takes a risk or a fight.");
    public static readonly Facet Greed = new("greed", "Greed", "generous", "grasping", "How much the person wants for itself.");
    public static readonly Facet Honesty = new("honesty", "Honesty", "deceitful", "candid", "How far the person keeps to the truth.");
    public static readonly Facet Compassion = new("compassion", "Compassion", "cruel", "kind", "How much the pain of others weighs with the person.");
    public static readonly Facet Sociability = new("sociability", "Sociability", "reclusive", "gregarious", "How much the person seeks the company of others.");
    public static readonly Facet Temper = new("temper", "Temper", "calm", "volatile", "How easily the person is moved to anger.");
    public static readonly Facet Discipline = new("discipline", "Discipline", "lazy", "diligent", "How steadily the person works and keeps its word.");
    public static readonly Facet Curiosity = new("curiosity", "Curiosity", "incurious", "inquisitive", "How much the person wants to know.");
    public static readonly Facet Decency = new("decency", "Decency", "promiscuous", "chaste", "How strictly the person keeps to one partner and to the morals of its people.");
    public static readonly Facet Seriousness = new("seriousness", "Seriousness", "prankster", "stiff", "How gravely the person takes itself and the world.");

    /// <summary>The lowest, the middle and the highest number a facet can have.</summary>
    public const int Lowest = 0, Middle = 50, Highest = 100;

    /// <summary>What a person at 0 is.</summary>
    public string LowEnd { get; }

    /// <summary>What a person at 100 is.</summary>
    public string HighEnd { get; }

    /// <summary>What the facet says about a person.</summary>
    public string Description { get; }

    private Facet(string id, string name, string lowEnd, string highEnd, string description) : base(id, name) =>
        (LowEnd, HighEnd, Description) = (lowEnd, highEnd, description);
}
