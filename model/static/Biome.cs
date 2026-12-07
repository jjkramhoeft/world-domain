namespace model;

public sealed class Biome
{
    public static Biome IceAndSnow => new(
        "iceAndSnow", 
        Name: "Ice & snow",
        Description: "Ice caps and polar barrens: the high Arctic, Greenland, the Antarctic coast.",
        Lore: "The Hoarkin gave up their own warmth to live here, and sleep through the dark half of the year. Everyone else holds that the ice is where the world was left unfinished.");

    public static Biome Tundra => new(
        "tundra", 
        Name: "Tundra",
        Description: "Arctic tundra, and alpine tundra above the tree line.",
        Lore: "A land with no trees to hide in and no night in summer. The herders follow the reindeer across it, and the dead of the Dawn lie whole in its frozen ground.");

    public static Biome ColdSteppe => new(
        "coldSteppe", 
        Name: "Cold steppe",
        Description: "The Mongolian and Kazakh steppe, the high plateau steppe, Patagonia.",
        Lore: "The sea of grass. The Grass riders hold that it belongs to no one and that walls are an insult to it. Every few generations it empties itself onto the settled lands.");

    public static Biome BorealForest => new(
        "borealForest", 
        Name: "Boreal forest",
        Description: "The taiga of Siberia, Scandinavia and Canada.",
        Lore: "The Northmen farm its edge and do not go far in. It is a week of the same tree in every direction, and what lives in the middle has no dealings with people.");
    
    public static Biome ColdDesert => new(
        "coldDesert", 
        Name: "Cold desert",
        Description: "The Gobi, the Taklamakan, the Great Basin.",
        Lore: "The caravans cross it from well to well, and a well is worth a kingdom. Buried cities of the Old Realms show in the sand after a storm, and are gone after the next.");

    public static Biome TemperateGrassland => new(
        "temperateGrassland", 
        Name: "Temperate grassland",
        Description: "Prairie, the Pontic steppe, the pampas. Most of it is farmland where people live.",
        Lore: "The bread land. Most of it is under the plough, and every army that ever marched came across it. The barrows of forgotten kings are the only hills.");

    public static Biome WoodlandAndShrubland => new(
        "woodlandAndShrubland", 
        Name: "Woodland & shrubland",
        Description: "Mediterranean woodland and scrub, chaparral. At its cool end an open oak, pine and juniper woodland.",
        Lore: "The land of the olive, the vine and the goat. The Old Realms were richest here and cut the forest for their fleets. The goats have seen to it that it did not come back.");

    public static Biome TemperateMixedForest => new(
        "temperateMixedForest", 
        Name: "Temperate mixed forest",
        Description: "The conifer and hardwood forests of the Baltic, New England and Manchuria.",
        Lore: "Half cleared and half not: the Midlanders call the cleared half the kingdom and the rest the wood. Charcoal burners, outlaws and hermits live in the rest.");

    public static Biome TemperateBroadleafForest => new(
        "temperateBroadleafForest", 
        Name: "Temperate broadleaf forest",
        Description: "The oak and beech forests of western Europe, and the broadleaf forests of eastern China and Japan.",
        Lore: "The old forest of the Elves, who garden it and are losing it, an acre at a time, to the plough. The oldest oaks were saplings in the Dawn.");

    public static Biome TemperateRainForest => new(
        "temperateRainForest", 
        Name: "Temperate rain forest",
        Description: "The Pacific Northwest, Valdivia, New Zealand, the Atlantic oakwoods.",
        Lore: "It rains two days in three and moss covers whatever stands still. The Amberbloods end their lives here, standing as trees, and the groves are counted as graveyards.");

    public static Biome HotDesert => new(
        "hotDesert", 
        Name: "Hot desert",
        Description: "The Sahara, Arabia, the Sonoran desert.",
        Lore: "The Duskreaders cross it by night and the Saltroad folk from well to well. The sorcerer-kings are said to have made it, out of a land that had displeased them.");

    public static Biome ThornScrub => new(
        "thornScrub", 
        Name: "Thorn scrub",
        Description: "The Sahel, the Horn of Africa, the Caatinga, the Chaco, the Indian thorn forest.",
        Lore: "Everything here has a thorn or a sting, and every tree is someone's. The herders fold their cattle in rings of cut thorn, and the lions test them nightly.");

    public static Biome Savanna => new(
        "savanna", 
        Name: "Savanna",
        Description: "The African and Indian savannas.",
        Lore: "The long grass of the Sunlanders, their cattle and their kings. It burns each dry season and is green a week after the rain, and the herds of game follow the green.");

    public static Biome TropicalDryForest => new(
        "tropicalDryForest", 
        Name: "Tropical dry forest",
        Description: "The monsoon forests of India and Indochina (teak and sal), the dry forests of Central America.",
        Lore: "The Rainkeepers' land of two seasons: half the year the trees are bare and the reservoirs sink, and then the monsoon breaks and everything is forgiven.");

    public static Biome TropicalRainForest => new(
        "tropicalRainForest", 
        Name: "Tropical rain forest",
        Description: "The Amazon, the Congo, the Malay archipelago.",
        Lore: "The Boughwalkers live in its crown and seldom touch the ground. Below, it is dusk at noon. Outsiders die of its fevers, and so it has never been conquered.");

    public static Biome Mangrove => new(
        "mangrove", 
        Name: "Mangrove",
        Description: "The Sundarbans and other mangrove coasts.",
        Lore: "Neither land nor sea, and under the law of neither. The Shoalfolk live on stilts at its edge, and the Bitterbloods fled into it to be let alone.");

    public static Biome Volcano => new(
        "volcano", 
        Name: "Volcano",
        Description: "A lone fire mountain: a steep, dark cone with a smoking crater, black lava fields and grey ash on its flanks, and hot springs and yellow sulphur vents at its foot. Little grows on it but birch, heather and fireweed. Etna, Hekla, Fuji.",
        Lore: "Every people says a smith or a dragon lives under it, and the Dwarves do not contradict either. The soil at its foot is the richest there is, so it is farmed between its tempers.");

    public string Id { get; }
    public string Name { get; }
    public string Description { get; }
    public string Lore { get; }

    private Biome(string id, string name, string description, string lore) =>
        (Id, Name, Description, Lore) =
        (id, name, description, lore);
}