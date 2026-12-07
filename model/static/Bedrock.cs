namespace model;

public sealed class Bedrock
{
    public static readonly Bedrock Shield = new(
        "shield", "Crystalline shield", 20, 20, 20, 10,
        "Mostly under flat land, lowland and hills. Gives granite, banded iron, lode gold in the hills, diamonds and kaolin.",
        "The oldest rock, the floor of the world. Dwarves say it was laid down before the Dawn and that nothing has happened to it since, which is why they trust it.");

    public static readonly Bedrock FoldBelt = new(
        "foldBelt", "Fold belt", 0, 5, 30, 40,
        "Mostly under hills and mountains. Gives slate, marble, silver, lode gold, garnet and emerald.",
        "The earth here was pushed up like a rucked carpet, and seashells lie on the peaks. The priests say it was a flood, and the Dwarves say it was a quarrel.");

    public static readonly Bedrock Granite = new(
        "granite", "Granite intrusion", 0, 3, 15, 20,
        "Mostly under hills and mountains. Gives granite, tin lodes, skarn iron, topaz and beryl, and kaolin.",
        "Rock that rose molten and cooled in the dark. The Dwarves cut their oldest holds in it and say the fire left its wealth along the edges.");

    public static readonly Bedrock Volcanic = new(
        "volcanic", "Volcanic arc", 0, 2, 10, 30,
        "Mostly under mountains. Gives basalt, obsidian, pumice, porphyry copper, gold, rock crystal, alum, sulphur and quicksilver.",
        "Young rock that is not yet finished. The ground steams and shakes, and those who mine it grow rich quickly and do not build in stone.");

    public static readonly Bedrock Basalt = new(
        "basalt", "Flood basalt", 10, 10, 15, 5,
        "Mostly under flat land, lowland and hills. Gives basalt, native copper, agate and black sands.",
        "Black rock that once ran like water over the whole land, layer on layer. The steps of it climb the horizon, and the soil on top is dark and deep.");

    public static readonly Bedrock Ophiolite = new(
        "ophiolite", "Ophiolite", 0, 2, 10, 15,
        "Mostly under hills and mountains. Gives soapstone, massive-sulfide copper and jade.",
        "Green rock from the floor of a vanished sea, pushed up among the mountains. Little grows on it, and what does grows nowhere else.");

    public static readonly Bedrock Carbonate = new(
        "carbonate", "Carbonate platform", 15, 30, 30, 15,
        "Mostly under lowland and hills. Gives limestone, chalk, flint, lead and zinc, skarn iron and cave saltpetre.",
        "Rock built of shells, which water hollows out. The rivers go underground, the hills are full of caves, and every cave has its tale of what was put there.");

    public static readonly Bedrock Clastic = new(
        "clastic", "Clastic basin", 40, 40, 20, 5,
        "Mostly under flat land and lowland. Gives sandstone, coal, lignite, red-bed copper, rock salt, amber, gypsum and alum shale.",
        "Sand and mud laid down by old rivers and turned to stone, with the forests of another age pressed black between the beds. The bones of dragons weather out of it.");

    public static readonly Bedrock Alluvium = new(
        "alluvium", "Unconsolidated cover", 60, 40, 0, 0,
        "Mostly under flat land and lowland. Gives field stone and clay only.",
        "No rock at all, the Dwarves say: only what the rivers and the ice left lying. The farmers call it the best land there is and do not ask what is under it.");

    public string Id { get; }
    public string Name { get; }

    /// <summary>
    /// How likely this bedrock is under each land elevation. Ocean has no weight.
    /// </summary>
    public IReadOnlyDictionary<Elevation, int> Weights { get; }
    public string Description { get; }
    public string Lore { get; }

    private Bedrock(string id, string name, int flatLand, int lowland, int hills, int mountains, string description, string lore)
    {
        Id = id;
        Name = name;
        Weights = new Dictionary<Elevation, int>
        {
            [Elevation.FlatLand] = flatLand,
            [Elevation.Lowland] = lowland,
            [Elevation.Hills] = hills,
            [Elevation.Mountains] = mountains,
        };
        Description = description;
        Lore = lore;
    }
}
