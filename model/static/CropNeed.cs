namespace model;

/// <summary>What a crop requires of its patch (map-generation.md Appendix B, column "Needs").</summary>
public sealed class CropNeed : StaticType<CropNeed>
{
    public static readonly CropNeed None = new("none", "None", "The crop has no requirement of its own.");
    public static readonly CropNeed River = new("river", "River", "Scores a quarter without a river or lake.");
    public static readonly CropNeed Coast = new("coast", "Coast", "Grows on coastal patches only.");
    public static readonly CropNeed Highland = new("highland", "Highland", "Grows in tropical highlands only.");

    public string Description { get; }

    private CropNeed(string id, string name, string description) : base(id, name) =>
        Description = description;
}
