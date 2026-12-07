namespace model;

/// <summary>
/// Which name model the names of a race are drawn from (society-generation.md sections 2 and 7).
/// Each style is three pregenerated models of the name generator: male, female and surname.
/// </summary>
public sealed class NameStyle : StaticType<NameStyle>
{
    public static readonly NameStyle Common = new("common", "Common", "British given names and surnames (files: GB_*).");
    public static readonly NameStyle Exotic = new("exotic", "Exotic", "Elven (files: elven_*).");
    public static readonly NameStyle Dark = new("dark", "Dark", "Dark elven (files: darkelve_*).");

    public string Description { get; }

    private NameStyle(string id, string name, string description) : base(id, name) =>
        Description = description;
}
