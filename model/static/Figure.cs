namespace model;

/// <summary>
/// A figure on a coat of arms that is no kind of fauna or flora, no tool and no symbol of a
/// belief: what a bearer shows for what it is, or a thing a race holds dear
/// (society-generation.md section 4.11). A figure names the forms of faction it fits, a race
/// names it among its favoured figures, or both.
/// </summary>
public sealed class Figure : StaticType<Figure>
{
    public static readonly Figure Crown = new("crown", "Crown", [FactionForm.Crown],
        "an open crown: a band with tall points");
    public static readonly Figure Tower = new("tower", "Tower", [FactionForm.House, FactionForm.FreeCity],
        "a round stone tower with battlements and a door");
    public static readonly Figure Sword = new("sword", "Sword", [FactionForm.House, FactionForm.Order],
        "a straight sword, point upward", tall: true);
    public static readonly Figure Standard = new("standard", "Horse-tail standard", [FactionForm.Horde],
        "a horse-tail standard: a pole with a long tuft of horsehair under a ball", tall: true);
    public static readonly Figure Horn = new("horn", "Horn", [FactionForm.Clan],
        "a curved war horn with a mouthpiece and a wide bell");
    public static readonly Figure Mountain = new("mountain", "Mountain", [FactionForm.Hold],
        "a mountain of three peaks, the middle one highest");
    public static readonly Figure Portcullis = new("portcullis", "Portcullis", [FactionForm.Hold, FactionForm.Enclave],
        "a portcullis: a gate grille of crossed bars with spiked feet");
    public static readonly Figure Scroll = new("scroll", "Scroll", [FactionForm.Enclave],
        "a rolled charter with a hanging seal");
    public static readonly Figure Ship = new("ship", "Ship", [FactionForm.MerchantRepublic],
        "a ship with one mast and one square sail, seen from the side");
    public static readonly Figure Anchor = new("anchor", "Anchor", [FactionForm.MerchantRepublic],
        "a ship's anchor with a ring at the top");
    public static readonly Figure Cup = new("cup", "Guild cup", [FactionForm.Guild],
        "a covered cup on a stem");
    public static readonly Figure Temple = new("temple", "Temple", [FactionForm.TempleState],
        "the front of a temple: a row of pillars under a pointed roof");
    public static readonly Figure Torch = new("torch", "Torch", [FactionForm.Sect],
        "a burning torch held upright", tall: true);
    public static readonly Figure Staff = new("staff", "Staff", [FactionForm.Order, FactionForm.TempleState],
        "a tall staff with a curled head", tall: true);
    public static readonly Figure Orb = new("orb", "Orb", [FactionForm.Magocracy],
        "a round orb with rays around it");
    public static readonly Figure Eye = new("eye", "Eye", [FactionForm.Cabal],
        "one open eye");
    public static readonly Figure Cauldron = new("cauldron", "Cauldron", [FactionForm.Circle],
        "a round cauldron on three legs");
    public static readonly Figure Key = new("key", "Key", [FactionForm.FreeCity, FactionForm.CharteredTown],
        "a large key, held upright with the bit at the top", tall: true);
    public static readonly Figure Bridge = new("bridge", "Bridge", [FactionForm.CharteredTown],
        "a stone bridge of three arches");
    public static readonly Figure Hands = new("hands", "Clasped hands", [FactionForm.Commune],
        "two right hands clasped");

    // The figures a race can hold dear (society-generation.md section 2). They name no form.
    public static readonly Figure Sun = new("sun", "Sun", [],
        "a round sun with straight rays all round it");
    public static readonly Figure Moon = new("moon", "Moon", [],
        "a crescent moon, its horns pointing upward");
    public static readonly Figure StarFigure = new("star", "Star", [],
        "a star of five straight points");
    public static readonly Figure River = new("river", "River", [],
        "a river: three wavy lines one above the other");
    public static readonly Figure Flame = new("flame", "Flame", [],
        "a single flame of three tongues");
    public static readonly Figure Wave = new("wave", "Wave", [],
        "one great curling sea wave");
    public static readonly Figure Raincloud = new("raincloud", "Raincloud", [],
        "a cloud with drops of rain falling from it");
    public static readonly Figure Snowflake = new("snowflake", "Snowflake", [],
        "a snowflake: an ice crystal of six branched arms");
    public static readonly Figure SaltCrystal = new("saltCrystal", "Salt crystal", [],
        "a cube of salt crystal, seen from one corner");
    public static readonly Figure Mirror = new("mirror", "Signal mirror", [],
        "a round polished mirror on a short handle, with a flash of light on it");
    public static readonly Figure Lantern = new("lantern", "Lantern", [],
        "a glass lantern with a ring at the top and a small light inside");
    public static readonly Figure Mask = new("mask", "Mask", [],
        "a plain face mask with two eye holes and no mouth");
    public static readonly Figure SeedJar = new("seedJar", "Seed jar", [],
        "a sealed clay jar with a sprouting seed drawn on it");
    public static readonly Figure Gear = new("gear", "Gear wheel", [],
        "a toothed gear wheel with a hole in the middle");
    public static readonly Figure Bow = new("bow", "Horse bow", [],
        "a short recurved bow, strung, with one arrow laid across it");
    public static readonly Figure Spear = new("spear", "Spear", [],
        "a spear with a broad leaf-shaped iron head, point upward", tall: true);
    public static readonly Figure Shield = new("shield", "Round shield", [],
        "a small round shield with a boss in the middle");
    public static readonly Figure LegionStandard = new("legionStandard", "Legion standard", [],
        "a legion standard: a pole with a wreath, a row of discs and a plaque at the top", tall: true);
    public static readonly Figure Throne = new("throne", "Empty throne", [],
        "an empty throne with a high back, seen from the front");
    public static readonly Figure Hive = new("hive", "Beehive", [],
        "a domed beehive of coiled straw");
    public static readonly Figure AmberDrop = new("amberDrop", "Amber drop", [],
        "one large drop of amber");
    public static readonly Figure Hourglass = new("hourglass", "Hourglass", [],
        "an hourglass in a frame of two plates and three rods");

    /// <summary>The forms of faction the figure names. Empty for a figure that only a race holds dear.</summary>
    public IReadOnlyList<FactionForm> Forms { get; }

    /// <summary>What the figure looks like: the text a picture of it is drawn from.</summary>
    public string Description { get; }

    /// <summary>
    /// Whether the figure is long and stands upright, such as a spear or a staff: three of them
    /// stand side by side in a picture, where three of another figure stand two above and one below.
    /// </summary>
    public bool Tall { get; }

    private Figure(string id, string name, FactionForm[] forms, string description, bool tall = false) : base(id, name)
    {
        Tall = tall;
        Forms = Array.AsReadOnly(forms);
        Description = description;
    }
}
