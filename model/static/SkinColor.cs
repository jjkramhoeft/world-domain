namespace model;

/// <summary>
/// A skin colour: one of the tones a person can have (society-generation.md §9.2).
/// The description is what a picture shows, written to be set into a sentence about the person.
/// </summary>
public sealed class SkinColor : StaticType<SkinColor>
{
    // The human tones, from light to dark
    public static readonly SkinColor VeryFairCool = new("veryFairCool", "Very fair, cool", "very fair skin with a cool pink undertone, lightly freckled");
    public static readonly SkinColor FairNeutral = new("fairNeutral", "Fair, neutral", "fair skin with a neutral ivory undertone");
    public static readonly SkinColor RuddyFair = new("ruddyFair", "Ruddy fair", "fair skin with a ruddy, wind-reddened flush across the cheeks and nose");
    public static readonly SkinColor LightBeigeWarm = new("lightBeigeWarm", "Light beige, warm", "light beige skin with a warm yellow undertone");
    public static readonly SkinColor Olive = new("olive", "Olive", "light olive skin, a light brown with a muted green-grey undertone");
    public static readonly SkinColor GoldenTan = new("goldenTan", "Golden tan", "golden-tan skin with a warm yellow-gold undertone");
    public static readonly SkinColor WeatheredBronze = new("weatheredBronze", "Weathered bronze", "sun-weathered bronze skin with a warm red-brown cast, creased at the eyes");
    public static readonly SkinColor LightBrownGolden = new("lightBrownGolden", "Light brown, golden", "light brown skin with a warm golden undertone");
    public static readonly SkinColor RedBrown = new("redBrown", "Red-brown", "medium red-brown skin with a warm copper undertone");
    public static readonly SkinColor MediumBrownNeutral = new("mediumBrownNeutral", "Medium brown, neutral", "medium brown skin with a neutral undertone");
    public static readonly SkinColor DarkBrownWarm = new("darkBrownWarm", "Dark brown, warm", "dark brown skin with a warm red undertone");
    public static readonly SkinColor DeepBrownCool = new("deepBrownCool", "Deep brown, cool", "very deep brown skin, near black, with a cool blue sheen in the highlights");

    // The tones of single races
    public static readonly SkinColor DeepRedBrown = new("deepRedBrown", "Deep red-brown", "deep red-brown skin with a warm copper undertone");
    public static readonly SkinColor DeepOlive = new("deepOlive", "Deep olive", "deep olive skin, a medium brown with a muted green undertone");
    public static readonly SkinColor SeamedRuddy = new("seamedRuddy", "Seamed ruddy", "ruddy, wind-reddened skin, thick and deeply creased like worked leather");
    public static readonly SkinColor SeamedBrown = new("seamedBrown", "Seamed brown", "medium brown skin, thick and deeply creased like worked leather");
    public static readonly SkinColor GreyGreen = new("greyGreen", "Grey-green", "dull grey-green skin, the colour of weathered slate with a moss cast");
    public static readonly SkinColor DunBrown = new("dunBrown", "Dun brown", "dull grey-brown skin with no warmth in it");
    public static readonly SkinColor FrostPale = new("frostPale", "Frost pale", "very pale white skin with a cold cast, shading to blue-grey at the lips, the eyelids, the nails and the tips of the ears");
    public static readonly SkinColor FlushedCopper = new("flushedCopper", "Flushed copper", "flushed copper-red skin, as if just in from a hard run");
    public static readonly SkinColor Tawny = new("tawny", "Tawny", "tawny skin, a light yellow-brown");
    public static readonly SkinColor ResinFreckledGold = new("resinFreckledGold", "Resin-freckled gold", "brown-gold skin scattered with small freckles the colour of clear amber resin");
    public static readonly SkinColor ShellGreyWhite = new("shellGreyWhite", "Shell grey-white", "smooth grey-white skin with the faint pearly sheen of the inside of a shell");
    public static readonly SkinColor DeepBrownGrey = new("deepBrownGrey", "Deep brown, grey", "deep brown skin with a cool grey undertone");
    public static readonly SkinColor CopperBrownGreenVeined = new("copperBrownGreenVeined", "Copper-brown, green-veined", "copper-brown skin with a fine tracery of green-bronze lines, like the veins of a leaf, across the shoulders and upper arms");
    public static readonly SkinColor DeepOliveGreenVeined = new("deepOliveGreenVeined", "Deep olive, green-veined", "deep olive skin with a fine tracery of green-bronze lines, like the veins of a leaf, across the shoulders and upper arms");
    public static readonly SkinColor GreyCastBrown = new("greyCastBrown", "Grey-cast brown", "smooth medium brown skin with a grey cast and a faint oiled sheen");
    public static readonly SkinColor GreenCastBrown = new("greenCastBrown", "Green-cast brown", "smooth medium brown skin with a green cast and a faint oiled sheen");
    public static readonly SkinColor ClearPale = new("clearPale", "Clear pale", "very pale, thin skin that seems almost clear, with a faint blue-green tracery of veins at the wrists, the throat and the temples");
    public static readonly SkinColor TawnyGrey = new("tawnyGrey", "Tawny-grey", "tawny-grey skin, a light yellow-brown dulled with grey");
    public static readonly SkinColor OliveBrownBrightPatched = new("oliveBrownBrightPatched", "Olive-brown, bright-patched", "dark olive-brown skin broken by patches of bright colour, sky blue and sulphur yellow, across the throat, the shoulders and the outer arms");
    public static readonly SkinColor SmokeGrey = new("smokeGrey", "Smoke grey", "smooth, even grey skin with a cool cast, the colour of wood smoke");

    public string Description { get; }

    private SkinColor(string id, string name, string description) : base(id, name) =>
        Description = description;
}
