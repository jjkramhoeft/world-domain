namespace model;

/// <summary>
/// A hair colour (society-generation.md §9.2). A colour can name the colour it turns into as the person greys.
/// The description is what a picture shows, written to be set into a sentence about the person.
/// </summary>
public sealed class HairColor : StaticType<HairColor>
{
    // The base colours
    public static readonly HairColor Black = new("black", "Black", "jet black hair with a faint blue sheen", greying: "greyingDark");
    public static readonly HairColor SoftBlack = new("softBlack", "Soft black", "off-black hair that shows dark brown in sunlight", greying: "greyingDark");
    public static readonly HairColor DarkBrown = new("darkBrown", "Dark brown", "dark brown hair", greying: "greyingDark");
    public static readonly HairColor Chestnut = new("chestnut", "Chestnut", "chestnut brown hair with a reddish cast", greying: "greyingDark");
    public static readonly HairColor LightBrown = new("lightBrown", "Light brown", "light ash-brown hair", greying: "greyingDark");
    public static readonly HairColor Sandy = new("sandy", "Sandy", "sandy dark-blond hair", greying: "greyingFair");
    public static readonly HairColor GoldenBlond = new("goldenBlond", "Golden blond", "golden blond hair", greying: "greyingFair");
    public static readonly HairColor Flaxen = new("flaxen", "Flaxen", "pale flaxen blond hair, the colour of dry straw", greying: "greyingFair");
    public static readonly HairColor CopperRed = new("copperRed", "Copper red", "bright copper-red hair", greying: "greyingFair");
    public static readonly HairColor Auburn = new("auburn", "Auburn", "dark auburn hair, red-brown", greying: "greyingFair");

    // The colours of age
    public static readonly HairColor GreyingDark = new("greyingDark", "Greying dark", "dark hair streaked with grey at the temples and through the length", greying: "ironGrey");
    public static readonly HairColor GreyingFair = new("greyingFair", "Greying fair", "faded blond or red hair turning ash-white at the temples", greying: "white");
    public static readonly HairColor IronGrey = new("ironGrey", "Iron grey", "fully iron-grey hair", greying: "white");
    public static readonly HairColor White = new("white", "White", "thin white hair of old age");

    // The colours of single races. Not from age: they do not grey.
    public static readonly HairColor SilverWhite = new("silverWhite", "Silver-white", "smooth, shining silver-white hair on a young face");
    public static readonly HairColor AshGrey = new("ashGrey", "Ash grey", "pale ash-grey hair, even in colour from root to tip, on a young face");
    public static readonly HairColor SnowWhite = new("snowWhite", "Snow white", "dense pure white hair with no yellow in it, on an unlined face");
    public static readonly HairColor DarkRed = new("darkRed", "Dark red", "deep dark red hair, near black in shadow and wine-red in the light", greying: "greyingDark");
    public static readonly HairColor BarkBrown = new("barkBrown", "Bark brown", "dull grey-brown hair, the colour of tree bark", greying: "greyingDark");
    public static readonly HairColor SaltPale = new("saltPale", "Salt pale", "pale, stiff hair bleached almost white, with a dull straw cast");
    public static readonly HairColor RingedDarkAndPale = new("ringedDarkAndPale", "Ringed dark and pale", "long hair banded along its whole length in rings of dark brown and pale blond, each ring a hand's width");
    public static readonly HairColor BrindledBrownGrey = new("brindledBrownGrey", "Brindled brown-grey", "thick hair streaked unevenly in brown and grey");
    public static readonly HairColor PatchedTwoColour = new("patchedTwoColour", "Patched two-colour", "hair of two colours, black broken by uneven patches and streaks of ginger");

    public string Description { get; }

    private readonly string? greyingId;

    /// <summary>
    /// The hair colour this one turns into as the person greys; null when it does not change with
    /// age. Resolved by id, so a colour can name one declared after it.
    /// </summary>
    public HairColor? Greying => greyingId is null ? null : FromId(greyingId);

    private HairColor(string id, string name, string description, string? greying = null) : base(id, name) =>
        (Description, greyingId) = (description, greying);
}
