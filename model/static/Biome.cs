namespace model;

public sealed class Biome
{
    public static readonly Biome IceAndSnow = new(
        "iceAndSnow", 
        name: "Ice & snow",
        description: "Ice caps and polar barrens: the high Arctic, Greenland, the Antarctic coast.",
        lore: "The Hoarkin gave up their own warmth to live here, and sleep through the dark half of the year. Everyone else holds that the ice is where the world was left unfinished.");

    public static readonly Biome Tundra = new(
        "tundra", 
        name: "Tundra",
        description: "Arctic tundra, and alpine tundra above the tree line.",
        lore: "A land with no trees to hide in and no night in summer. The herders follow the reindeer across it, and the dead of the Dawn lie whole in its frozen ground.");

    public static readonly Biome ColdSteppe = new(
        "coldSteppe", 
        name: "Cold steppe",
        description: "The Mongolian and Kazakh steppe, the high plateau steppe, Patagonia.",
        lore: "The sea of grass. The Grass riders hold that it belongs to no one and that walls are an insult to it. Every few generations it empties itself onto the settled lands.");

    public static readonly Biome BorealForest = new(
        "borealForest", 
        name: "Boreal forest",
        description: "The taiga of Siberia, Scandinavia and Canada.",
        lore: "The Northmen farm its edge and do not go far in. It is a week of the same tree in every direction, and what lives in the middle has no dealings with people.");
    
    public static readonly Biome ColdDesert = new(
        "coldDesert", 
        name: "Cold desert",
        description: "The Gobi, the Taklamakan, the Great Basin.",
        lore: "The caravans cross it from well to well, and a well is worth a kingdom. Buried cities of the Old Realms show in the sand after a storm, and are gone after the next.");

    public static readonly Biome TemperateGrassland = new(
        "temperateGrassland", 
        name: "Temperate grassland",
        description: "Prairie, the Pontic steppe, the pampas. Most of it is farmland where people live.",
        lore: "The bread land. Most of it is under the plough, and every army that ever marched came across it. The barrows of forgotten kings are the only hills.");

    public static readonly Biome WoodlandAndShrubland = new(
        "woodlandAndShrubland", 
        name: "Woodland & shrubland",
        description: "Mediterranean woodland and scrub, chaparral. At its cool end an open oak, pine and juniper woodland.",
        lore: "The land of the olive, the vine and the goat. The Old Realms were richest here and cut the forest for their fleets. The goats have seen to it that it did not come back.");

    public static readonly Biome TemperateMixedForest = new(
        "temperateMixedForest", 
        name: "Temperate mixed forest",
        description: "The conifer and hardwood forests of the Baltic, New England and Manchuria.",
        lore: "Half cleared and half not: the Midlanders call the cleared half the kingdom and the rest the wood. Charcoal burners, outlaws and hermits live in the rest.");

    public static readonly Biome TemperateBroadleafForest = new(
        "temperateBroadleafForest", 
        name: "Temperate broadleaf forest",
        description: "The oak and beech forests of western Europe, and the broadleaf forests of eastern China and Japan.",
        lore: "The old forest of the Elves, who garden it and are losing it, an acre at a time, to the plough. The oldest oaks were saplings in the Dawn.");

    public static readonly Biome TemperateRainForest = new(
        "temperateRainForest", 
        name: "Temperate rain forest",
        description: "The Pacific Northwest, Valdivia, New Zealand, the Atlantic oakwoods.",
        lore: "It rains two days in three and moss covers whatever stands still. The Amberbloods end their lives here, standing as trees, and the groves are counted as graveyards.");

    public static readonly Biome HotDesert = new(
        "hotDesert", 
        name: "Hot desert",
        description: "The Sahara, Arabia, the Sonoran desert.",
        lore: "The Duskreaders cross it by night and the Saltroad folk from well to well. The sorcerer-kings are said to have made it, out of a land that had displeased them.");

    public static readonly Biome ThornScrub = new(
        "thornScrub", 
        name: "Thorn scrub",
        description: "The Sahel, the Horn of Africa, the Caatinga, the Chaco, the Indian thorn forest.",
        lore: "Everything here has a thorn or a sting, and every tree is someone's. The herders fold their cattle in rings of cut thorn, and the lions test them nightly.");

    public static readonly Biome Savanna = new(
        "savanna", 
        name: "Savanna",
        description: "The African and Indian savannas.",
        lore: "The long grass of the Sunlanders, their cattle and their kings. It burns each dry season and is green a week after the rain, and the herds of game follow the green.");

    public static readonly Biome TropicalDryForest = new(
        "tropicalDryForest", 
        name: "Tropical dry forest",
        description: "The monsoon forests of India and Indochina (teak and sal), the dry forests of Central America.",
        lore: "The Rainkeepers' land of two seasons: half the year the trees are bare and the reservoirs sink, and then the monsoon breaks and everything is forgiven.");

    public static readonly Biome TropicalRainForest = new(
        "tropicalRainForest", 
        name: "Tropical rain forest",
        description: "The Amazon, the Congo, the Malay archipelago.",
        lore: "The Boughwalkers live in its crown and seldom touch the ground. Below, it is dusk at noon. Outsiders die of its fevers, and so it has never been conquered.");

    public static readonly Biome Mangrove = new(
        "mangrove", 
        name: "Mangrove",
        description: "The Sundarbans and other mangrove coasts.",
        lore: "Neither land nor sea, and under the law of neither. The Shoalfolk live on stilts at its edge, and the Bitterbloods fled into it to be let alone.");

    public static readonly Biome Volcano = new(
        "volcano", 
        name: "Volcano",
        description: "A lone fire mountain: a steep, dark cone with a smoking crater, black lava fields and grey ash on its flanks, and hot springs and yellow sulphur vents at its foot. Little grows on it but birch, heather and fireweed. Etna, Hekla, Fuji.",
        lore: "Every people says a smith or a dragon lives under it, and the Dwarves do not contradict either. The soil at its foot is the richest there is, so it is farmed between its tempers.");

    public string Id { get; }
    public string Name { get; }
    public string Description { get; }
    public string Lore { get; }

    private Biome(string id, string name, string description, string lore) =>
        (Id, Name, Description, Lore) =
        (id, name, description, lore);
}