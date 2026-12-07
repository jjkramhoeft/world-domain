namespace model;

/// <summary>
/// A skin colour: one of the tones a person can have (society-generation.md §9.2).
/// The description is what a picture shows, written to be set into a sentence about the person.
/// </summary>
public sealed class SkinColour : StaticType<SkinColour>
{
    // The human tones, from light to dark
    public static readonly SkinColour VeryFairCool = new("veryFairCool", "Very fair, cool", "very fair skin with a cool pink undertone, lightly freckled");
    public static readonly SkinColour FairNeutral = new("fairNeutral", "Fair, neutral", "fair skin with a neutral ivory undertone");
    public static readonly SkinColour RuddyFair = new("ruddyFair", "Ruddy fair", "fair skin with a ruddy, wind-reddened flush across the cheeks and nose");
    public static readonly SkinColour LightBeigeWarm = new("lightBeigeWarm", "Light beige, warm", "light beige skin with a warm yellow undertone");
    public static readonly SkinColour Olive = new("olive", "Olive", "light olive skin, a light brown with a muted green-grey undertone");
    public static readonly SkinColour GoldenTan = new("goldenTan", "Golden tan", "golden-tan skin with a warm yellow-gold undertone");
    public static readonly SkinColour WeatheredBronze = new("weatheredBronze", "Weathered bronze", "sun-weathered bronze skin with a warm red-brown cast, creased at the eyes");
    public static readonly SkinColour LightBrownGolden = new("lightBrownGolden", "Light brown, golden", "light brown skin with a warm golden undertone");
    public static readonly SkinColour RedBrown = new("redBrown", "Red-brown", "medium red-brown skin with a warm copper undertone");
    public static readonly SkinColour MediumBrownNeutral = new("mediumBrownNeutral", "Medium brown, neutral", "medium brown skin with a neutral undertone");
    public static readonly SkinColour DarkBrownWarm = new("darkBrownWarm", "Dark brown, warm", "dark brown skin with a warm red undertone");
    public static readonly SkinColour DeepBrownCool = new("deepBrownCool", "Deep brown, cool", "very deep brown skin, near black, with a cool blue sheen in the highlights");

    // The tones of single races
    public static readonly SkinColour DeepRedBrown = new("deepRedBrown", "Deep red-brown", "deep red-brown skin with a warm copper undertone");
    public static readonly SkinColour DeepOlive = new("deepOlive", "Deep olive", "deep olive skin, a medium brown with a muted green undertone");
    public static readonly SkinColour SeamedRuddy = new("seamedRuddy", "Seamed ruddy", "ruddy, wind-reddened skin, thick and deeply creased like worked leather");
    public static readonly SkinColour SeamedBrown = new("seamedBrown", "Seamed brown", "medium brown skin, thick and deeply creased like worked leather");
    public static readonly SkinColour GreyGreen = new("greyGreen", "Grey-green", "dull grey-green skin, the colour of weathered slate with a moss cast");
    public static readonly SkinColour DunBrown = new("dunBrown", "Dun brown", "dull grey-brown skin with no warmth in it");
    public static readonly SkinColour FrostPale = new("frostPale", "Frost pale", "very pale white skin with a cold cast, shading to blue-grey at the lips, the eyelids, the nails and the tips of the ears");
    public static readonly SkinColour FlushedCopper = new("flushedCopper", "Flushed copper", "flushed copper-red skin, as if just in from a hard run");
    public static readonly SkinColour Tawny = new("tawny", "Tawny", "tawny skin, a light yellow-brown");
    public static readonly SkinColour ResinFreckledGold = new("resinFreckledGold", "Resin-freckled gold", "brown-gold skin scattered with small freckles the colour of clear amber resin");
    public static readonly SkinColour ShellGreyWhite = new("shellGreyWhite", "Shell grey-white", "smooth grey-white skin with the faint pearly sheen of the inside of a shell");
    public static readonly SkinColour DeepBrownGrey = new("deepBrownGrey", "Deep brown, grey", "deep brown skin with a cool grey undertone");
    public static readonly SkinColour CopperBrownGreenVeined = new("copperBrownGreenVeined", "Copper-brown, green-veined", "copper-brown skin with a fine tracery of green-bronze lines, like the veins of a leaf, across the shoulders and upper arms");
    public static readonly SkinColour DeepOliveGreenVeined = new("deepOliveGreenVeined", "Deep olive, green-veined", "deep olive skin with a fine tracery of green-bronze lines, like the veins of a leaf, across the shoulders and upper arms");
    public static readonly SkinColour GreyCastBrown = new("greyCastBrown", "Grey-cast brown", "smooth medium brown skin with a grey cast and a faint oiled sheen");
    public static readonly SkinColour GreenCastBrown = new("greenCastBrown", "Green-cast brown", "smooth medium brown skin with a green cast and a faint oiled sheen");
    public static readonly SkinColour ClearPale = new("clearPale", "Clear pale", "very pale, thin skin that seems almost clear, with a faint blue-green tracery of veins at the wrists, the throat and the temples");
    public static readonly SkinColour TawnyGrey = new("tawnyGrey", "Tawny-grey", "tawny-grey skin, a light yellow-brown dulled with grey");
    public static readonly SkinColour OliveBrownBrightPatched = new("oliveBrownBrightPatched", "Olive-brown, bright-patched", "dark olive-brown skin broken by patches of bright colour, sky blue and sulphur yellow, across the throat, the shoulders and the outer arms");
    public static readonly SkinColour SmokeGrey = new("smokeGrey", "Smoke grey", "smooth, even grey skin with a cool cast, the colour of wood smoke");

    public string Description { get; }

    private SkinColour(string id, string name, string description) : base(id, name) =>
        Description = description;
}
