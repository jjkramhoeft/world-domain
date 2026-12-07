namespace model;

/// <summary>
/// The types of flora.
/// </summary>
public sealed class FloraType : StaticType<FloraType>
{
    public static readonly FloraType Tree = new("tree", "Tree", "Woody plants of tree height, palms included.");

    public static readonly FloraType Shrub = new("shrub", "Shrub", "Woody or succulent plants below tree height.");

    public static readonly FloraType Flower = new("flower", "Flower", "Plants known for the bloom.");

    public static readonly FloraType Herb = new("herb", "Herb", "Soft plants gathered or grown for medicine, poison, dye, fibre or fodder.");

    public static readonly FloraType Fruit = new("fruit", "Fruit", "Plants known for an edible fruit, nut or berry.");

    public static readonly FloraType Grass = new("grass", "Grass", "Grasses, sedges, reeds and bamboo.");

    public static readonly FloraType Vine = new("vine", "Vine", "Climbers and trailers.");

    public static readonly FloraType Fungus = new("fungus", "Fungus", "Mushrooms and the fungi of grain and wood.");

    public static readonly FloraType Moss = new("moss", "Moss", "Mosses, lichens, ferns and algae.");

    public static readonly FloraType Aquatic = new("aquatic", "Aquatic", "Plants of fresh water and of the sea.");

    public static readonly FloraType Arcane = new("arcane", "Arcane", "Plants and fungi with a supernatural property. The counterpart of a monster.");

    public string Description { get; }

    private FloraType(string id, string name, string description) : base(id, name) =>
        Description = description;
}
