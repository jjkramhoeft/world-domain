namespace model;

/// <summary>
/// How the field of a coat of arms is parted (society-generation.md section 4.11). A plain
/// field has one color and every other division two.
/// </summary>
public sealed class FieldDivision : StaticType<FieldDivision>
{
    public static readonly FieldDivision Plain = new("plain", "Plain", "{0}", "a plain {0} field");
    public static readonly FieldDivision PerPale = new("perPale", "Halved down the middle", "Halved down the middle {0} and {1}", "a field split down the middle, the left half {0} and the right half {1}");
    public static readonly FieldDivision PerFess = new("perFess", "Halved across", "Halved across {0} and {1}", "a field split across the middle, the upper half {0} and the lower half {1}");
    public static readonly FieldDivision PerBend = new("perBend", "Halved aslant", "Halved aslant {0} and {1}", "a field split by a diagonal line from the upper left to the lower right, {0} above it and {1} below it");
    public static readonly FieldDivision Quarterly = new("quarterly", "Quartered", "Quartered {0} and {1}", "a field split into four quarters, {0} and {1} in turn like a chessboard");
    public static readonly FieldDivision PerChevron = new("perChevron", "Parted by a chevron", "Parted by a chevron {0} and {1}", "a field split by a line that rises to a point in the middle, {0} above it and {1} below it");

    /// <summary>The field in the words of a blazon: {0} is its first color and {1} its second.</summary>
    public string Blazon { get; }

    /// <summary>The field as a picture shows it: {0} is its first color and {1} its second.</summary>
    public string Picture { get; }

    /// <summary>Whether the field has a second color.</summary>
    public bool Parted => this != Plain;

    private FieldDivision(string id, string name, string blazon, string picture) : base(id, name) =>
        (Blazon, Picture) = (blazon, picture);
}
