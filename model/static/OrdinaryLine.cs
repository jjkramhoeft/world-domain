namespace model;

/// <summary>The edge of a band on a coat of arms (society-generation.md section 4.11).</summary>
public sealed class OrdinaryLine : StaticType<OrdinaryLine>
{
    public static readonly OrdinaryLine Straight = new("straight", "Straight", "", "");
    public static readonly OrdinaryLine Wavy = new("wavy", "Wavy", "wavy", "with wavy edges like water");
    public static readonly OrdinaryLine Indented = new("indented", "Saw-toothed", "saw-toothed", "with saw-toothed zigzag edges");
    public static readonly OrdinaryLine Embattled = new("embattled", "Battlemented", "battlemented", "with square battlements along its edge like a castle wall");

    /// <summary>The line in the words of a blazon; empty for a straight line.</summary>
    public string Blazon { get; }

    /// <summary>The line as a picture shows it; empty for a straight line.</summary>
    public string Picture { get; }

    private OrdinaryLine(string id, string name, string blazon, string picture) : base(id, name) =>
        (Blazon, Picture) = (blazon, picture);
}
