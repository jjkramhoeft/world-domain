namespace model;

/// <summary>
/// The Looks of a person: its portrait components (society-generation.md section 9). Each value
/// is an entry of a list of the reference data. The looks are derived data: a portrait is
/// authored from them, and every portrait of the person repeats them.
/// </summary>
public class Looks
{
    /// <summary>The skin colour. Null when the race of the person lists none.</summary>
    public SkinColor? SkinColor { get; set; }

    /// <summary>The eye colour. Null when the race of the person lists none.</summary>
    public EyeColor? EyeColor { get; set; }

    /// <summary>
    /// The hair colour a picture shows: the natural hair colour, or the colour it has turned into
    /// at the age of the person. Null when the race of the person lists none: a race without hair.
    /// </summary>
    public HairColor? HairColor { get; set; }

    /// <summary>
    /// The hair colour before it greys: a colour of the race, and the one a child shares with its
    /// father or its mother. Null when the race of the person lists none.
    /// </summary>
    public HairColor? NaturalHairColor { get; set; }

    /// <summary>The hairstyle. Null when no hairstyle fits the person.</summary>
    public Hairstyle? Hairstyle { get; set; }

    /// <summary>The outfit. Null when no outfit fits the person.</summary>
    public Outfit? Outfit { get; set; }

    /// <summary>The main colour of the outfit. Null without an outfit.</summary>
    public Color? OutfitMainColor { get; set; }

    /// <summary>The accent colour of the outfit. Null without an outfit.</summary>
    public Color? OutfitAccentColor { get; set; }

    /// <summary>The accessories the person wears, at most one of a kind. Empty without any.</summary>
    public List<Accessory> Accessories { get; set; }

    public Looks()
    {
        Accessories = [];
    }

    /// <summary>What a picture shows of the outfit: its description with the names of its two colours. Null without an outfit.</summary>
    public string? OutfitDescription => Outfit?.DescriptionIn(Outfit.MainColour ?? OutfitMainColor, Outfit.AccentColour ?? OutfitAccentColor);
}
