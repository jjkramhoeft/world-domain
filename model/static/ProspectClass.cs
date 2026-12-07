namespace model;

/// <summary>
/// How well off a Prospect, a potential location for a settlement, is by its score
/// (map-generation.md section 15). A map draws Rich in gold, Average in silver and Poor in bronze.
/// </summary>
public sealed class ProspectClass : StaticType<ProspectClass>
{
    public static readonly ProspectClass Poor = new("poor", "Poor", 0, mapColour: "bronze");
    public static readonly ProspectClass Average = new("average", "Average", 1, mapColour: "silver");
    public static readonly ProspectClass Rich = new("rich", "Rich", 2, mapColour: "gold");

    /// <summary>The place of the class, from 0 (Poor) up: a higher value is a better Prospect.</summary>
    public int Value { get; }

    /// <summary>The metal a map draws the Prospect in.</summary>
    public string MapColour { get; }

    private ProspectClass(string id, string name, int value, string mapColour) : base(id, name) =>
        (Value, MapColour) = (value, mapColour);
}
