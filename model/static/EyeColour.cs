namespace model;

/// <summary>
/// An eye colour, with the pupil where the pupil is the mark of a race (society-generation.md §9.2).
/// The description is what a picture shows, written to be set into a sentence about the person.
/// </summary>
public sealed class EyeColour : StaticType<EyeColour>
{
    // The human colours
    public static readonly EyeColour Blue = new("blue", "Blue", "clear blue eyes");
    public static readonly EyeColour Grey = new("grey", "Grey", "clear grey eyes");
    public static readonly EyeColour Green = new("green", "Green", "green eyes");
    public static readonly EyeColour HazelGreen = new("hazelGreen", "Hazel-green", "hazel-green eyes, green at the rim and brown around the pupil");
    public static readonly EyeColour ClearBrown = new("clearBrown", "Clear brown", "clear light brown eyes");
    public static readonly EyeColour EarthBrown = new("earthBrown", "Earth brown", "dark brown eyes");
    public static readonly EyeColour Jet = new("jet", "Jet", "eyes so dark that iris and pupil read as one black");
    public static readonly EyeColour Amber = new("amber", "Amber", "amber eyes, a clear golden brown");

    // The colours of single races
    public static readonly EyeColour Gold = new("gold", "Gold", "clear gold eyes");
    public static readonly EyeColour Yellow = new("yellow", "Yellow", "small yellow eyes");
    public static readonly EyeColour RustBrown = new("rustBrown", "Rust brown", "small red-brown eyes");
    public static readonly EyeColour RimmedPaleGrey = new("rimmedPaleGrey", "Rimmed pale grey", "pale grey eyes with a dark rim around the iris");
    public static readonly EyeColour EmberDark = new("emberDark", "Ember dark", "dark eyes with a ruddy light in them, like a coal seen through ash");
    public static readonly EyeColour BarPupilGold = new("barPupilGold", "Bar-pupil gold", "pale gold eyes whose pupil is a dark horizontal bar, level with the ground");
    public static readonly EyeColour BeadAmber = new("beadAmber", "Bead amber", "amber-gold eyes that catch the light like a bead of resin held to the sun");
    public static readonly EyeColour VeryLightGrey = new("veryLightGrey", "Very light grey", "very light grey eyes, almost without colour");
    public static readonly EyeColour VeryLightGreen = new("veryLightGreen", "Very light green", "very light green eyes, almost without colour");
    public static readonly EyeColour AllBlack = new("allBlack", "All black", "large eyes that are wholly black from lid to lid, with no white and no iris, glossy as wet stone");
    public static readonly EyeColour SilverGrey = new("silverGrey", "Silver-grey", "pale silver-grey eyes");
    public static readonly EyeColour LightGreyBlue = new("lightGreyBlue", "Light grey-blue", "light grey-blue eyes");
    public static readonly EyeColour YellowRingedDark = new("yellowRingedDark", "Yellow-ringed dark", "dark eyes with a narrow yellow ring around the iris");

    // The Catfolk: the slit pupil is part of the colour
    public static readonly EyeColour SlitPupilAmber = new("slitPupilAmber", "Slit-pupil amber", "bright amber eyes whose pupil is a narrow upright slit, like a cat's");
    public static readonly EyeColour SlitPupilGold = new("slitPupilGold", "Slit-pupil gold", "bright gold eyes whose pupil is a narrow upright slit, like a cat's");
    public static readonly EyeColour SlitPupilCopper = new("slitPupilCopper", "Slit-pupil copper", "bright copper eyes, a red-gold, whose pupil is a narrow upright slit, like a cat's");
    public static readonly EyeColour SlitPupilGreen = new("slitPupilGreen", "Slit-pupil green", "bright green eyes whose pupil is a narrow upright slit, like a cat's");
    public static readonly EyeColour SlitPupilPaleBlue = new("slitPupilPaleBlue", "Slit-pupil pale blue", "bright pale blue eyes whose pupil is a narrow upright slit, like a cat's");
    public static readonly EyeColour OddSlitPupilEyes = new("oddSlitPupilEyes", "Odd slit-pupil eyes", "one bright amber eye and one bright pale blue eye, each with a pupil that is a narrow upright slit, like a cat's");

    public string Description { get; }

    private EyeColour(string id, string name, string description) : base(id, name) =>
        Description = description;
}
