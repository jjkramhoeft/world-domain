namespace model;

/// <summary>
/// The Looks of a person: its portrait components (society-generation.md section 9). Each value
/// is an entry of a list of the reference data. The looks are derived data: a portrait is
/// authored from them, and every portrait of the person repeats them.
/// </summary>
public class Looks
{
    /// <summary>The skin color. Null when the race of the person lists none.</summary>
    public SkinColor? SkinColor { get; init; }

    /// <summary>The eye color. Null when the race of the person lists none.</summary>
    public EyeColor? EyeColor { get; init; }

    /// <summary>
    /// The hair color a picture shows: the natural hair color, or the color it has turned into
    /// at the age of the person. Null when the race of the person lists none: a race without hair.
    /// </summary>
    public HairColor? HairColor { get; init; }

    /// <summary>
    /// The hair color before it greys: a color of the race, and the one a child shares with its
    /// father or its mother. Null when the race of the person lists none.
    /// </summary>
    public HairColor? NaturalHairColor { get; init; }

    /// <summary>The hairstyle. Null when no hairstyle fits the person.</summary>
    public Hairstyle? Hairstyle { get; init; }

    /// <summary>The outfit. Null when no outfit fits the person.</summary>
    public Outfit? Outfit { get; init; }

    /// <summary>The main color of the outfit. Null without an outfit.</summary>
    public Color? OutfitMainColor { get; init; }

    /// <summary>The accent color of the outfit. Null without an outfit.</summary>
    public Color? OutfitAccentColor { get; init; }

    /// <summary>
    /// The fabric of the outfit: one of the fabrics the outfit is made in, by the wealth of the
    /// household. Null without an outfit, and for an outfit that names its material.
    /// </summary>
    public Fabric? OutfitFabric { get; init; }

    /// <summary>The accessories the person wears, at most one of a kind. Empty without any.</summary>
    public IReadOnlyList<Accessory> Accessories { get; init; }

    public Looks()
    {
        Accessories = [];
    }

    /// <summary>What a picture shows of the outfit: its description with the names of its two colors and of its fabric. Null without an outfit.</summary>
    public string? OutfitDescription => Outfit?.DescriptionIn(Outfit.MainColor ?? OutfitMainColor, Outfit.AccentColor ?? OutfitAccentColor, OutfitFabric);
}
