namespace model;

public sealed class Biome : StaticType<Biome>
{
    public static readonly Biome IceAndSnow = new(
        "iceAndSnow", 
        name: "Ice & snow",
        factors: new(Soil: 0, TreeGround: 0, Pasture: 0, Game: 0.05, Wood: 0, Fur: 0.05, Mounts: 0.25, Honey: 0, Herb: 0, Veg: 1.5, RoadCost: 5),
        description: "Ice caps and polar barrens: the high Arctic, Greenland, the Antarctic coast.",
        lore: "The Hoarkin gave up their own warmth to live here, and sleep through the dark half of the year. Everyone else holds that the ice is where the world was left unfinished.");

    public static readonly Biome Tundra = new(
        "tundra", 
        name: "Tundra",
        factors: new(Soil: 0.3, TreeGround: 0.2, Pasture: 0.25, Game: 0.3, Wood: 0, Fur: 0.5, Mounts: 0.3, Honey: 0, Herb: 0.15, Veg: 1.1, RoadCost: 1.6),
        description: "Arctic tundra, and alpine tundra above the tree line.",
        lore: "A land with no trees to hide in and no night in summer. The herders follow the reindeer across it, and the dead of the Dawn lie whole in its frozen ground.");

    public static readonly Biome ColdSteppe = new(
        "coldSteppe", 
        name: "Cold steppe",
        factors: new(Soil: 1, TreeGround: 1, Pasture: 0.7, Game: 0.3, Wood: 0.08, Fur: 0.15, Mounts: 0.9, Honey: 0.1, Herb: 0.3, Veg: 1, RoadCost: 1.1),
        description: "The Mongolian and Kazakh steppe, the high plateau steppe, Patagonia.",
        lore: "The sea of grass. The Grassriders hold that it belongs to no one and that walls are an insult to it. Every few generations it empties itself onto the settled lands.");

    public static readonly Biome BorealForest = new(
        "borealForest", 
        name: "Boreal forest",
        factors: new(Soil: 0.55, TreeGround: 1, Pasture: 0.25, Game: 0.7, Wood: 1, Fur: 0.85, Mounts: 0.25, Honey: 0.2, Herb: 0.4, Veg: 1.3, RoadCost: 1.4),
        description: "The taiga of Siberia, Scandinavia and Canada.",
        lore: "The Northmen farm its edge and do not go far in. It is a week of the same tree in every direction, and what lives in the middle has no dealings with people.");
    
    public static readonly Biome ColdDesert = new(
        "coldDesert", 
        name: "Cold desert",
        factors: new(Soil: 1, TreeGround: 1, Pasture: 0.2, Game: 0.1, Wood: 0, Fur: 0, Mounts: 0.5, Honey: 0, Herb: 0.1, Veg: 1, RoadCost: 3.5),
        description: "The Gobi, the Taklamakan, the Great Basin.",
        lore: "The caravans cross it from well to well, and a well is worth a kingdom. Buried cities of the Old Realms show in the sand after a storm, and are gone after the next.");

    public static readonly Biome TemperateGrassland = new(
        "temperateGrassland", 
        name: "Temperate grassland",
        factors: new(Soil: 1, TreeGround: 1, Pasture: 1, Game: 0.4, Wood: 0.1, Fur: 0, Mounts: 0.9, Honey: 0.2, Herb: 0.4, Veg: 1, RoadCost: 1),
        description: "Prairie, the Pontic steppe, the pampas. Most of it is farmland where people live.",
        lore: "The bread land. Most of it is under the plough, and every army that ever marched came across it. The barrows of forgotten kings are the only hills.");

    public static readonly Biome WoodlandAndShrubland = new(
        "woodlandAndShrubland", 
        name: "Woodland & shrubland",
        factors: new(Soil: 1, TreeGround: 1, Pasture: 0.7, Game: 0.45, Wood: 0.4, Fur: 0, Mounts: 0.3, Honey: 0.3, Herb: 0.8, Veg: 1.1, RoadCost: 1.1),
        description: "Mediterranean woodland and scrub, chaparral. At its cool end an open oak, pine and juniper woodland.",
        lore: "The land of the olive, the vine and the goat. The Old Realms were richest here and cut the forest for their fleets. The goats have seen to it that it did not come back.");

    public static readonly Biome TemperateMixedForest = new(
        "temperateMixedForest", 
        name: "Temperate mixed forest",
        factors: new(Soil: 1, TreeGround: 1, Pasture: 0.6, Game: 0.8, Wood: 1, Fur: 0.3, Mounts: 0.15, Honey: 0.2, Herb: 0.6, Veg: 1.3, RoadCost: 1.3),
        description: "The conifer and hardwood forests of the Baltic, New England and Manchuria.",
        lore: "Half cleared and half not: the Midlanders call the cleared half the kingdom and the rest the wood. Charcoal burners, outlaws and hermits live in the rest.");

    public static readonly Biome TemperateBroadleafForest = new(
        "temperateBroadleafForest", 
        name: "Temperate broadleaf forest",
        factors: new(Soil: 1, TreeGround: 1, Pasture: 0.6, Game: 0.8, Wood: 1, Fur: 0.1, Mounts: 0.15, Honey: 0.3, Herb: 0.6, Veg: 1.3, RoadCost: 1.3),
        description: "The oak and beech forests of western Europe, and the broadleaf forests of eastern China and Japan.",
        lore: "The old forest of the Elves, who garden it and are losing it, an acre at a time, to the plough. The oldest oaks were saplings in the Dawn.");

    public static readonly Biome TemperateRainForest = new(
        "temperateRainForest", 
        name: "Temperate rain forest",
        factors: new(Soil: 0.55, TreeGround: 1, Pasture: 0.5, Game: 0.8, Wood: 1, Fur: 0.2, Mounts: 0, Honey: 0.15, Herb: 0.6, Veg: 2, RoadCost: 2),
        description: "The Pacific Northwest, Valdivia, New Zealand, the Atlantic oakwoods.",
        lore: "It rains two days in three and moss covers whatever stands still. The Amberbloods end their lives here, standing as trees, and the groves are counted as graveyards.");

    public static readonly Biome HotDesert = new(
        "hotDesert", 
        name: "Hot desert",
        factors: new(Soil: 1, TreeGround: 1, Pasture: 0.15, Game: 0.05, Wood: 0, Fur: 0, Mounts: 0.5, Honey: 0, Herb: 0.1, Veg: 1.1, RoadCost: 4),
        description: "The Sahara, Arabia, the Sonoran desert.",
        lore: "The Duskreaders cross it by night and the Saltroad folk from well to well. The sorcerer-kings are said to have made it, out of a land that had displeased them.");

    public static readonly Biome ThornScrub = new(
        "thornScrub", 
        name: "Thorn scrub",
        factors: new(Soil: 0.7, TreeGround: 1, Pasture: 0.5, Game: 0.3, Wood: 0.25, Fur: 0.25, Mounts: 0.4, Honey: 0.15, Herb: 0.35, Veg: 1.1, RoadCost: 1.5),
        description: "The Sahel, the Horn of Africa, the Caatinga, the Chaco, the Indian thorn forest.",
        lore: "Everything here has a thorn or a sting, and every tree is someone's. The herders fold their cattle in rings of cut thorn, and the lions test them nightly.");

    public static readonly Biome Savanna = new(
        "savanna", 
        name: "Savanna",
        factors: new(Soil: 0.6, TreeGround: 1, Pasture: 0.8, Game: 0.6, Wood: 0.35, Fur: 0.4, Mounts: 0.3, Honey: 0.2, Herb: 0.4, Veg: 1, RoadCost: 1.05),
        description: "The African and Indian savannas.",
        lore: "The long grass of the Sunlanders, their cattle and their kings. It burns each dry season and is green a week after the rain, and the herds of game follow the green.");

    public static readonly Biome TropicalDryForest = new(
        "tropicalDryForest", 
        name: "Tropical dry forest",
        factors: new(Soil: 0.7, TreeGround: 1, Pasture: 0.45, Game: 0.6, Wood: 0.8, Fur: 0.35, Mounts: 0.3, Honey: 0.2, Herb: 0.6, Veg: 1.3, RoadCost: 1.3),
        description: "The monsoon forests of India and Indochina (teak and sal), the dry forests of Central America.",
        lore: "The Rainkeepers' land of two seasons: half the year the trees are bare and the reservoirs sink, and then the monsoon breaks and everything is forgiven.");

    public static readonly Biome TropicalRainForest = new(
        "tropicalRainForest", 
        name: "Tropical rain forest",
        factors: new(Soil: 0.4, TreeGround: 1, Pasture: 0.15, Game: 0.6, Wood: 1, Fur: 0.35, Mounts: 0.25, Honey: 0.15, Herb: 0.8, Veg: 2, RoadCost: 2.2),
        description: "The Amazon, the Congo, the Malay archipelago.",
        lore: "The Boughwalkers live in its crown and seldom touch the ground. Below, it is dusk at noon. Outsiders die of its fevers, and so it has never been conquered.");

    public static readonly Biome Mangrove = new(
        "mangrove", 
        name: "Mangrove",
        factors: new(Soil: 0.3, TreeGround: 0.4, Pasture: 0.1, Game: 0.4, Wood: 0.5, Fur: 0, Mounts: 0, Honey: 0.1, Herb: 0.3, Veg: 2, RoadCost: 3),
        description: "The Sundarbans and other mangrove coasts.",
        lore: "Neither land nor sea, and under the law of neither. The Shoalfolk live on stilts at its edge, and the Bitterbloods fled into it to be let alone.");

    public static readonly Biome Volcano = new(
        "volcano", 
        name: "Volcano",
        factors: new(Soil: 0.2, TreeGround: 0.2, Pasture: 0, Game: 0.1, Wood: 0, Fur: 0, Mounts: 0, Honey: 0, Herb: 0.1, Veg: 1.5, RoadCost: 5),
        description: "A lone fire mountain: a steep, dark cone with a smoking crater, black lava fields and grey ash on its flanks, and hot springs and yellow sulphur vents at its foot. Little grows on it but birch, heather and fireweed. Etna, Hekla, Fuji.",
        lore: "Every people says a smith or a dragon lives under it, and the Dwarves do not contradict either. The soil at its foot is the richest there is, so it is farmed between its tempers.");

    /// <summary>The factors the resource and travel rules read (map-generation.md Appendix C).</summary>
    public BiomeFactors Factors { get; }

    public string Description { get; }
    public string Lore { get; }

    private Biome(string id, string name, BiomeFactors factors, string description, string lore) : base(id, name) =>
        (Factors, Description, Lore) = (factors, description, lore);
}