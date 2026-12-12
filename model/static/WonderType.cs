namespace model;

/// <summary>
/// A type of wonder: what a wonder is, such as a stone forest, a great falls or a stone ring
/// (map-generation.md section 20). The 140 types of docs/wonders-adjusted-to-world-domain.md, in
/// the order of their numbers there: a new type goes last. Each has what one sees, what people
/// tell, what it needs of a hamlet, how its places differ and what it does to the game play.
/// The texts, the site and the influence are those of that document: change them together.
/// </summary>
public sealed class WonderType : StaticType<WonderType>
{
    /// <summary>Any river: one that drains more than no hamlet.</summary>
    private const double AnyRiver = 1e-9;

    public static readonly WonderType StoneForest = new(
        "stoneForest", "Stone forest", WonderKind.Natural, WonderRarity.Rare,
        description: "Grey blades of limestone stand as close as trees, many times the height of a person, with knife edges and deep clefts between them. A walker inside sees a strip of sky and nothing else. Nothing with hooves can cross it.",
        lore: "A forest stood here and refused the axe, and was allowed to stay as stone. A goat that strays in comes out as a ghost or not at all. Builders call it rock that the rain is still eating and will not build near it.",
        site: new() { Bedrocks = [Bedrock.Carbonate], Elevations = [Elevation.Hills, Elevation.Lowland], Biomes = [Biome.TropicalRainForest, Biome.TropicalDryForest, Biome.TemperateBroadleafForest] },
        placement: "Bedrock Carbonate platform. Elevation Hills or Lowland. Biome Tropical rain forest, Tropical dry forest or Temperate broadleaf forest.",
        variants:
        [
            new("The stone", ["pale grey", "black with lichen", "streaked with rust"]),
            new("The height", ["a head-high maze", "blades as high as towers"]),
            new("What lies between the blades", ["dry clefts", "a stream", "pockets of forest with animals of their own"]),
            new("The tale", ["the forest that refused the axe", "a host turned to stone"]),
        ],
        influence: "Ability: Agility +1, since the young of the county grow up climbing it. Quest: something was carried into the middle, where no rider can follow, and is still there.",
        abilities: [(Ability.Agility, 1)], quest: "Something was carried into the middle, where no rider can follow, and is still there.");

    public static readonly WonderType TowerHills = new(
        "towerHills", "Tower hills", WonderKind.Natural, WonderRarity.Rare,
        description: "A dozen steep green towers of limestone rise from flat fields at a bend of a slow river, each alone, and one has a cave straight through it. In the morning mist only the tops show. A boat can pass between them all in an hour.",
        lore: "The towers are the teeth of something that lies under the plain, and the river is its tongue. Boatmen name every tower and greet it. Painters come from three kingdoms away and say they never get it right.",
        site: new() { Bedrocks = [Bedrock.Carbonate], Elevations = [Elevation.Lowland, Elevation.FlatLand], Biomes = [Biome.TropicalRainForest, Biome.TropicalDryForest, Biome.TemperateBroadleafForest], RiverAtLeast = AnyRiver },
        placement: "Bedrock Carbonate platform. Elevation Lowland or Flat land. Biome Tropical rain forest, Tropical dry forest or Temperate broadleaf forest. A `river`, better a navigable one.",
        variants:
        [
            new("The count", ["five to twenty towers"]),
            new("The one that stands out", ["a tower with a cave through it", "a tower with a shrine on top", "a leaning one"]),
            new("The season of the mist", ["every morning", "only in the rains"]),
            new("The tale", ["teeth", "the pieces of a board game of giants"]),
        ],
        influence: "Wealth: travellers and painters come for it and are rowed, fed and housed. Quest: the cave through the tallest tower can be entered by boat only at low water, and something is kept in it.",
        wealth: true, quest: "The cave through the tallest tower can be entered by boat only at low water, and something is kept in it.");

    public static readonly WonderType PillarForest = new(
        "pillarForest", "Pillar forest", WonderKind.Natural, WonderRarity.Rare,
        description: "Thousands of slender pillars of sandstone stand out of a wooded ravine, each with a tuft of trees on its top. Mist moves between them. Natural bridges of rock join a few.",
        lore: "The pillars are an army that was on its way to a war and is still on its way. Each village below claims one pillar as its ancestor. Whoever sleeps on a top wakes knowing one true thing.",
        site: new() { Bedrocks = [Bedrock.Clastic], Elevations = [Elevation.Hills], Biomes = [Biome.TemperateRainForest, Biome.TemperateBroadleafForest, Biome.TropicalRainForest] },
        placement: "Bedrock Clastic basin. Elevation Hills. Biome Temperate rain forest, Temperate broadleaf forest or Tropical rain forest.",
        variants:
        [
            new("The stone", ["pale", "red", "grey"]),
            new("The tops", ["tufts of pine", "bare rock", "the nests of large birds"]),
            new("Bridges of rock", ["none", "one", "a chain of three"]),
            new("The tale", ["an army", "the ancestors of the villages"]),
        ],
        influence: "Ability: Insight +1, from the custom of sleeping a night on a top before a great decision. Quest: one pillar is said to give a true answer, and nobody agrees which.",
        abilities: [(Ability.Insight, 1)], quest: "One pillar is said to give a true answer, and nobody agrees which.");

    public static readonly WonderType GreatArch = new(
        "greatArch", "Great arch", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A span of rock stands free on a bare ridge, wide enough for a hall to fit under it. Smaller windows pierce the fins of rock around it. On some days of the year the sun rises through it.",
        lore: "It is called a door without a house. Couples walk through it to be wed, and a traveller who walks through it the wrong way returns home a stranger. Surveyors of the Old Realms cut a mark on one foot of it, and no one can read the mark.",
        site: new() { Bedrocks = [Bedrock.Clastic], Elevations = [Elevation.Hills, Elevation.Lowland], Biomes = [Biome.HotDesert, Biome.ColdDesert, Biome.ThornScrub] },
        placement: "Bedrock Clastic basin. Elevation Hills or Lowland. Biome Hot desert, Cold desert or Thorn scrub.",
        variants:
        [
            new("The rock", ["red", "buff", "white"]),
            new("The form", ["one span", "a double arch", "an arch with a fallen twin beside it"]),
            new("What rises through it", ["the sun on the longest day", "the sun on the shortest", "the full moon"]),
            new("The custom", ["weddings", "the last walk of the dying"]),
        ],
        influence: "Wealth: wedding parties and pilgrims pass through the nearest settlement. Quest: the mark on its foot is one of a set, and the others stand elsewhere.",
        wealth: true, quest: "The mark on its foot is one of a set, and the others stand elsewhere.");

    public static readonly WonderType SpireField = new(
        "spireField", "Spire field", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A bowl in the edge of a plateau is filled with thin spires of banded rock, each with a harder cap. Snow lies between them in winter. At dusk they look like a crowd.",
        lore: "They were people: a wedding party, a market or a host of raiders, turned to stone for a broken oath. Parents count the spires with their children, and the count never comes out the same twice.",
        site: new() { Bedrocks = [Bedrock.Clastic], Elevations = [Elevation.Hills], Biomes = [Biome.ColdDesert, Biome.ColdSteppe, Biome.WoodlandAndShrubland] },
        placement: "Bedrock Clastic basin. Elevation Hills. Biome Cold desert, Cold steppe or Woodland & shrubland.",
        variants:
        [
            new("The bands", ["orange", "pink and white", "grey and yellow"]),
            new("The caps", ["flat stones", "round boulders", "none left"]),
            new("Who they were", ["a wedding party", "a market", "raiders"]),
            new("The count the children are taught", ["a different number in every place"]),
        ],
        influence: "Ability: Wits +1, since every child of the county learns to count on the spires and to argue the count. Quest: one spire is new, and someone is missing.",
        abilities: [(Ability.Wits, 1)], quest: "One spire is new, and someone is missing.");

    public static readonly WonderType LoneRock = new(
        "loneRock", "Lone rock", WonderKind.Natural, WonderRarity.Rare,
        description: "One rounded rock, a hundred metres high and a mile around, stands on a plain that is flat to the horizon. It changes colour through the day, from grey to red to violet. Pools lie in hollows on its top, and there are paintings under its overhangs.",
        lore: "Every people within sight of it holds it sacred and none claims to own it. It is the first thing that was made, set down to hold the plain in place. Climbing it is forbidden by everyone and done by the young of everyone.",
        site: new() { Bedrocks = [Bedrock.Shield, Bedrock.Granite, Bedrock.Clastic], Elevations = [Elevation.FlatLand], NotBesideElevations = [Elevation.Hills, Elevation.Mountains], Biomes = [Biome.HotDesert, Biome.ThornScrub, Biome.Savanna] },
        placement: "Bedrock Crystalline shield, Granite intrusion or Clastic basin. Elevation Flat land, in a county with no Hills or Mountains county beside it. Biome Hot desert, Thorn scrub or Savanna.",
        variants:
        [
            new("The form", ["one dome", "a dome with a split down the middle", "three domes close together"]),
            new("The water", ["pools on the top", "a spring at the foot that never dries"]),
            new("The paintings", ["hands", "beasts", "a map of water holes"]),
            new("The rule", ["no climbing", "no speaking in its shadow"]),
        ],
        influence: "Ability: Attunement +1, from the rites that every household of the county keeps at it. Quest: the paintings under one overhang show a place that someone needs to find.",
        abilities: [(Ability.Attunement, 1)], quest: "The paintings under one overhang show a place that someone needs to find.");

    public static readonly WonderType BalancedStone = new(
        "balancedStone", "Balanced stone", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A boulder the size of a house rests on a point no wider than a table. It looks as if a push would send it over. On some of them a child can make the stone rock.",
        lore: "A giant set it there on a wager and never came back to collect. Oaths are sworn with a hand on the stone, and it will fall on the day a liar touches it. In cold lands they say the ice left it, and nobody knows what they mean.",
        site: new() { Bedrocks = [Bedrock.Granite, Bedrock.Shield] },
        placement: "Bedrock Granite intrusion or Crystalline shield. Any elevation but Ocean. Any land biome.",
        variants:
        [
            new("The setting", ["on a hilltop", "on a bare slab", "the top stone of a stack of three. It rocks to the hand", "it has never moved"]),
            new("The custom", ["oaths", "wagers", "a yearly push by the strongest of the district"]),
            new("The tale", ["a giant's wager", "a stone left by the ice"]),
        ],
        influence: "Wealth: bargains sworn on the stone are held to bind, and traders come to the nearest settlement to close them. Quest: someone has sworn falsely on it, and the stone has begun to lean.",
        wealth: true, quest: "Someone has sworn falsely on it, and the stone has begun to lean.");

    public static readonly WonderType PaintedHills = new(
        "paintedHills", "Painted hills", WonderKind.Natural, WonderRarity.Uncommon,
        description: "Low bare hills are striped in bands of colour, one over the other, as if laid by a brush. After rain the colours deepen. Nothing grows on the bands.",
        lore: "The hills are the cloth of a people who wove too well and were buried under their own work. Potters and dyers come to them for earth. The Ashen Years are read in one grey band by those who claim to know.",
        site: new() { Bedrocks = [Bedrock.Clastic], Elevations = [Elevation.Lowland, Elevation.Hills], Biomes = [Biome.ColdDesert, Biome.ColdSteppe, Biome.HotDesert, Biome.ThornScrub] },
        placement: "Bedrock Clastic basin. Elevation Lowland or Hills. Biome Cold desert, Cold steppe, Hot desert or Thorn scrub.",
        variants:
        [
            new("The colours", ["red", "gold and black", "green", "white and violet"]),
            new("The form", ["round hills", "sharp ridges like folded cloth"]),
            new("The band that is read", ["a grey one for the Ashen Years", "a black one for a fire of the Dawn"]),
            new("Who comes", ["potters", "dyers", "painters of walls"]),
        ],
        influence: "Resource: Clay (kaolin), the white band, dug at the foot of the hills. Quest: one band holds something that was buried when it was laid down.",
        resource: Resource.Clay, resourceVariant: "kaolin", quest: "One band holds something that was buried when it was laid down.");

    public static readonly WonderType SlotCanyon = new(
        "slotCanyon", "Slot canyon", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A crack in the plateau, deep as a tower and so narrow that both walls can be touched at once. The walls are smooth and curved like poured cloth, and light comes down in single shafts. It floods in minutes when it rains far away.",
        lore: "It is a road for those who know it and a grave for those who do not. Smugglers and fugitives of every age have left marks in it. The echo answers a question once.",
        site: new() { Bedrocks = [Bedrock.Clastic, Bedrock.Carbonate], Elevations = [Elevation.Hills], Biomes = [Biome.HotDesert, Biome.ColdDesert, Biome.ThornScrub] },
        placement: "Bedrock Clastic basin or Carbonate platform. Elevation Hills. Biome Hot desert, Cold desert or Thorn scrub.",
        variants:
        [
            new("The walls", ["red", "honey-coloured", "grey"]),
            new("The floor", ["dry sand", "standing pools", "a stream after every rain"]),
            new("The marks", ["tallies of smugglers", "names of fugitives", "the signs of a guild"]),
            new("The length", ["a hundred strides", "half a day"]),
        ],
        influence: "Wealth: goods that pay no toll come through it, and the nearest settlement lives well on them. Quest: a cache was left in a side cleft before the last flood.",
        wealth: true, quest: "A cache was left in a side cleft before the last flood.");

    public static readonly WonderType GiantsSteps = new(
        "giantsSteps", "Giant's steps", WonderKind.Natural, WonderRarity.Rare,
        description: "Thousands of six-sided columns of dark rock stand packed together and step down into the water like a stair. Their tops fit as neatly as tiles. Further up, the columns stand as a cliff like the pipes of an organ.",
        lore: "Nobody believes that this is not built. A giant laid a road here to cross the water to an enemy or a bride. Miners say with some heat that rock does this by itself, and are not believed.",
        site: new() { Bedrocks = [Bedrock.Basalt, Bedrock.Volcanic], Coastal = true, Or = new() { Bedrocks = [Bedrock.Basalt, Bedrock.Volcanic], RiverAtLeast = AnyRiver } },
        placement: "Bedrock Flood basalt or Volcanic arc. A coastal hamlet or a `river`. Any land biome.",
        variants:
        [
            new("The setting", ["a stair into the sea", "a pavement in a river bed", "a cliff of pipes"]),
            new("The colour", ["black", "rust", "grey-green with lichen"]),
            new("The columns", ["straight", "bent like a fan"]),
            new("Where the road was to lead", ["to an enemy", "to a bride"]),
        ],
        influence: "Resource: Stone (basalt), which breaks out here in ready blocks. Quest: the road is said to go on under the water to its other end.",
        resource: Resource.Stone, resourceVariant: "basalt", quest: "The road is said to go on under the water to its other end.");

    public static readonly WonderType StoneWave = new(
        "stoneWave", "Stone wave", WonderKind.Natural, WonderRarity.Uncommon,
        description: "The foot of a granite hill curls over like a breaking wave, three times the height of a rider and a bowshot long. Rain has streaked it in grey, rust and black.",
        lore: "A flood came this far and was told to stop. Herders shelter their flocks under the curl. Whoever shouts at it hears the sea.",
        site: new() { Bedrocks = [Bedrock.Granite, Bedrock.Shield], Elevations = [Elevation.FlatLand, Elevation.Lowland], Biomes = [Biome.ThornScrub, Biome.Savanna, Biome.TemperateGrassland, Biome.WoodlandAndShrubland] },
        placement: "Bedrock Granite intrusion or Crystalline shield. Elevation Flat land or Lowland. Biome Thorn scrub, Savanna, Temperate grassland or Woodland & shrubland.",
        variants:
        [
            new("The streaks", ["grey and rust", "black and white"]),
            new("The length", ["a bowshot", "the whole side of the hill"]),
            new("What is under the curl", ["a fold for flocks", "a row of old hearths", "paintings"]),
            new("What a shout brings back", ["the sea", "a second voice"]),
        ],
        influence: "Resource: Livestock (goats), which winter under the curl and drink from the rock pools that the hill feeds. Quest: the paintings under the curl are being added to, and nobody is seen doing it.",
        resource: Resource.Livestock, resourceVariant: "goats", quest: "The paintings under the curl are being added to, and nobody is seen doing it.");

    public static readonly WonderType LonePeak = new(
        "lonePeak", "Lone peak", WonderKind.Natural, WonderRarity.Rare,
        description: "One mountain stands apart from its range and above it, with a summit that is seen from every part of the kingdom on a clear day. A cap of cloud often sits on it like a lid.",
        lore: "Every kingdom in sight of it draws it on its maps before anything else. The peoples around it agree that something lives on top and disagree on what. A cloud cap means rain in two days, and that part is true.",
        site: new() { Elevations = [Elevation.Mountains], Relief = WonderRelief.Highest },
        placement: "Elevation Mountains. The highest hamlet of the kingdom by the height map, where it does not lie on the ridge of the kingdom border. Any land biome.",
        variants:
        [
            new("The summit", ["a sharp horn", "a broad white dome", "twin heads"]),
            new("Its cover, by the biome", ["snow all year", "bare black rock"]),
            new("What lives on top", ["an eagle the size of a boat", "a hermit", "a sleeping king"]),
            new("The cloud cap", ["a sign of rain", "a sign of a death"]),
        ],
        influence: "Ability: Endurance +1, in a county where every errand is a climb. Quest: reach the top and say what is there.",
        abilities: [(Ability.Endurance, 1)], quest: "Reach the top and say what is there.");

    public static readonly WonderType StoneEggs = new(
        "stoneEggs", "Stone eggs", WonderKind.Natural, WonderRarity.Uncommon,
        description: "Round grey stones, some as large as a cart, lie along a shore or weather out of a clay bank. A few have split and show what is inside.",
        lore: "They are the eggs of sea serpents, or of the first dragons, laid in the Dawn and never hatched. Fishers will not break one. A cracked egg is taken as proof that something got out.",
        site: new() { Bedrocks = [Bedrock.Clastic], Elevations = [Elevation.FlatLand, Elevation.Lowland], Coastal = true, Or = new() { Bedrocks = [Bedrock.Clastic], Elevations = [Elevation.FlatLand, Elevation.Lowland], RiverAtLeast = AnyRiver } },
        placement: "Bedrock Clastic basin. A coastal hamlet or a `river`. Elevation Flat land or Lowland. Any land biome.",
        variants:
        [
            new("The size", ["from a head to a cart"]),
            new("The inside", ["a honeycomb of yellow crystal", "a hollow lined with violet crystal", "a stone shell coiled like a horn"]),
            new("The setting", ["a row on a beach", "a bank they fall from one by one"]),
            new("Whose eggs", ["serpents", "dragons"]),
        ],
        influence: "Resource: Gems & pearls (amethyst and agate), cut from the split ones. Quest: one egg is cracked from the inside, and the crack is new.",
        resource: Resource.GemsAndPearls, resourceVariant: "amethyst and agate", quest: "One egg is cracked from the inside, and the crack is new.");

    public static readonly WonderType WhiteHead = new(
        "whiteHead", "White head", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A headland of white chalk stands a hundred metres over the sea, with green turf on top and black flints in lines across its face. Ships steer by it.",
        lore: "Sailors call it the first or the last sight of home. It is the bones of the sea's own dead. Each winter a piece falls, and the old tell which field went with it.",
        site: new() { Bedrocks = [Bedrock.Carbonate], Coastal = true, Elevations = [Elevation.Hills, Elevation.Lowland], Biomes = [Biome.TemperateGrassland, Biome.TemperateBroadleafForest, Biome.TemperateMixedForest, Biome.WoodlandAndShrubland] },
        placement: "Bedrock Carbonate platform. A coastal hamlet of a Hills or Lowland county. Biome Temperate grassland, Temperate broadleaf forest, Temperate mixed forest or Woodland & shrubland.",
        variants:
        [
            new("The face", ["pure white", "white with one red band"]),
            new("At its foot", ["a beach of flint", "a white stack", "an arch"]),
            new("What it is to sailors", ["the first sight of home", "the last"]),
            new("What fell last", ["a field", "a chapel", "a lighthouse of the Old Realms"]),
        ],
        influence: "Wealth: every ship of the coast steers by it, and pilots and chandlers of the nearest settlement live on them. Resource: Stone (chalk).",
        wealth: true, resource: Resource.Stone, resourceVariant: "chalk");

    public static readonly WonderType GiantsKettles = new(
        "giantsKettles", "Giant's kettles", WonderKind.Natural, WonderRarity.Uncommon,
        description: "Smooth round shafts, wide as a well or a house, are drilled straight down into bare rock beside a river. Round stones lie at the bottom of each. Some hold black water.",
        lore: "Giants cooked in them. Offerings are still dropped in the deepest. The stones at the bottom turn when no one looks.",
        site: new() { Bedrocks = [Bedrock.Shield, Bedrock.Granite], RiverAtLeast = AnyRiver, Biomes = [Biome.BorealForest, Biome.Tundra, Biome.TemperateMixedForest] },
        placement: "Bedrock Crystalline shield or Granite intrusion. A `river`. Biome Boreal forest, Tundra or Temperate mixed forest.",
        variants:
        [
            new("The count", ["three kettles", "thirty"]),
            new("The width", ["a well", "a house"]),
            new("The filling", ["dry with round stones", "black water", "ice that never melts"]),
            new("The offerings", ["coins", "knives", "the first fish of the year"]),
        ],
        influence: "Resource: Gold (placer gold), which the river has dropped in the kettles for as long as it has run. Quest: the deepest kettle has never been emptied, and something was dropped in it on purpose.",
        resource: Resource.Gold, resourceVariant: "placer gold", quest: "The deepest kettle has never been emptied, and something was dropped in it on purpose.");

    public static readonly WonderType GreatFalls = new(
        "greatFalls", "Great falls", WonderKind.Natural, WonderRarity.Rare,
        description: "A large river goes over a ledge and falls into a cleft, and the spray stands over it like smoke. The ground shakes at the edge. A wood of its own grows in the rain of the spray.",
        lore: "The name is nearly always some form of \"the smoke\" or \"the thunder\". The peoples above and below it have been strangers for all of history, since no boat passes. A spirit of the pool is owed the first catch of the year.",
        site: new() { Elevations = [Elevation.Hills], RiverAtLeast = 80, Relief = WonderRelief.Steepest },
        placement: "A large `river` (80 and up) in a Hills county, in the hamlet where the river bed drops most by the height map. The fall is told, not cut: the height map is not changed. Any land biome.",
        variants:
        [
            new("The form", ["one curtain", "a horseshoe", "a stair of three drops"]),
            new("Around it, by the biome", ["a spray wood", "bare wet rock"]),
            new("At the full moon", ["a white bow in the spray", "none"]),
            new("The name", ["the smoke", "the thunder"]),
        ],
        influence: "Wealth: no boat passes, so every load is carried around the falls by the people of the nearest settlement. Quest: there is a ledge behind the curtain, and something on it.",
        wealth: true, quest: "There is a ledge behind the curtain, and something on it.");

    public static readonly WonderType RibbonFall = new(
        "ribbonFall", "Ribbon fall", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A stream drops off a cliff so high that the water turns to mist before it lands. In wind the fall bends and sways. In a dry season it is only a dark streak on the rock.",
        lore: "It is the veil or the hair of a woman who waits at the top. A wish made under it in the mist is heard. Such a fall is a river that lost its courage.",
        site: new() { Elevations = [Elevation.Mountains, Elevation.Hills], RiverAtLeast = AnyRiver, RiverBelow = 8, Relief = WonderRelief.Steepest, NotBiomes = [Biome.HotDesert, Biome.ColdDesert] },
        placement: "Elevation Mountains or Hills. A `river` of small flow (below 8), where the height map is steepest. Any land biome but Hot desert and Cold desert.",
        variants:
        [
            new("The form", ["one thread", "a pair side by side", "a fall that lands on a ledge and falls again"]),
            new("In the dry season", ["a streak", "nothing"]),
            new("A bow in the mist", ["by day", "at the full moon"]),
            new("Who waits at the top", ["a bride", "a mother", "a widow"]),
        ],
        influence: "Resource: Herbs (gentian), which grows thick in the meadow that the mist waters. Quest: someone made a wish here that has come true in the wrong way.",
        resource: Resource.Herbs, resourceVariant: "gentian", quest: "Someone made a wish here that has come true in the wrong way.");

    public static readonly WonderType SeaStacks = new(
        "seaStacks", "Sea stacks", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A row of rock pillars stands in the surf off a cliffed shore, each the height of a tower, with seabirds on every ledge. One is joined to the land by an arch.",
        lore: "They are sisters, or drowned sailors, or the legs of a bridge that the sea took. Each has a name and a temper. When one falls, the villages on the cliff keep a day of mourning.",
        site: new() { Coastal = true, Elevations = [Elevation.Hills, Elevation.Mountains], Bedrocks = [Bedrock.Carbonate, Bedrock.Basalt, Bedrock.Clastic, Bedrock.Volcanic] },
        placement: "A coastal hamlet of a Hills or Mountains county. Bedrock Carbonate platform, Flood basalt, Clastic basin or Volcanic arc.",
        variants:
        [
            new("The count", ["three to nine"]),
            new("The rock, by the bedrock", ["white", "black", "red"]),
            new("The odd one", ["a stack joined by an arch", "a leaning one", "the stump of one that fell in living memory"]),
            new("What they are", ["sisters", "sailors", "the legs of a bridge"]),
        ],
        influence: "Resource: Wild food & game (edible seaweed and kelp), cut from the reef between the stacks at low water. Quest: something stands on top of the one stack that nobody has climbed.",
        resource: Resource.WildFoodAndGame, resourceVariant: "edible seaweed and kelp", quest: "Something stands on top of the one stack that nobody has climbed.");

    public static readonly WonderType EchoCave = new(
        "echoCave", "Echo cave", WonderKind.Natural, WonderRarity.Rare,
        description: "The sea runs into a cave whose walls and roof are straight dark columns, like a hall built for a king. Each wave sounds in it like a struck drum, and the sound carries over the water.",
        lore: "It is the hall of a sea lord, entered only by boat and only in calm. Singers come to try their voices against it. A boat that hears the cave from far out knows that weather is coming.",
        site: new() { Bedrocks = [Bedrock.Basalt, Bedrock.Volcanic], Coastal = true, Elevations = [Elevation.Hills] },
        placement: "Bedrock Flood basalt or Volcanic arc. A coastal hamlet of a Hills county.",
        variants:
        [
            new("The columns", ["straight", "curved like ribs"]),
            new("The voice", ["a drum", "an organ note", "a groan"]),
            new("The way in", ["by boat in calm", "on foot at the lowest tide"]),
            new("The depth", ["a ship's length", "further than anyone has rowed"]),
        ],
        influence: "Ability: Presence +1, in a county where everyone is taught to sing against the cave. Quest: the back of the cave has not been reached.",
        abilities: [(Ability.Presence, 1)], quest: "The back of the cave has not been reached.");

    public static readonly WonderType SpoutingShore = new(
        "spoutingShore", "Spouting shore", WonderKind.Natural, WonderRarity.Uncommon,
        description: "On a low shelf of rock the sea shoots up through holes in the ground, with a roar, as high as a mast. Between the spouts the rock is cut into squares like a paved court.",
        lore: "Whales are held under the shore and breathe there. Children dare each other to stand over a hole between waves. The paved court is taken for the floor of a hall of the Dawn.",
        site: new() { Coastal = true, Bedrocks = [Bedrock.Basalt, Bedrock.Clastic, Bedrock.Carbonate], Elevations = [Elevation.Lowland, Elevation.Hills] },
        placement: "A coastal hamlet. Bedrock Flood basalt, Clastic basin or Carbonate platform. Elevation Lowland or Hills.",
        variants:
        [
            new("The spouts", ["one great one", "a dozen small"]),
            new("The sound", ["a roar", "a whistle"]),
            new("The shelf", ["squared like paving", "smooth"]),
            new("What breathes below", ["whales", "a dragon that took to the sea"]),
        ],
        influence: "Resource: Salt (solar sea salt), raked from the pans of the shelf where the spray dries. Quest: the paved court has a slab that is not rock.",
        resource: Resource.Salt, resourceVariant: "solar sea salt", quest: "The paved court has a slab that is not rock.");

    public static readonly WonderType TideIsland = new(
        "tideIsland", "Tide island", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A steep rock stands a few hundred strides off a flat shore. Twice a day the sea draws back and a path of wet sand leads out to it, and twice a day the path is gone. Quicksand lies on both sides of the path.",
        lore: "Such a rock always draws hermits, shrines and people in flight. The tide keeps an account and takes one careless walker in each generation. What stands on top is older than the oldest tale of it.",
        site: new() { Coastal = true, Elevations = [Elevation.FlatLand, Elevation.Lowland], NotBiomes = [Biome.IceAndSnow] },
        placement: "A coastal hamlet of a Flat land or Lowland county, better at a `harbour`. Any land biome but Ice & snow.",
        variants:
        [
            new("What stands on top", ["a hermit's cell", "a shrine", "a ruined keep", "a single cairn"]),
            new("The path", ["sand", "cobbles", "a row of old posts"]),
            new("How long it is open", ["an hour", "half a day"]),
            new("Who is on it now", ["a hermit", "someone in flight"]),
        ],
        influence: "Wealth: pilgrims wait for the tide in the nearest settlement and pay for the waiting. Quest: someone has taken refuge on the rock, and the tide is the only gate.",
        wealth: true, quest: "Someone has taken refuge on the rock, and the tide is the only gate.");

    public static readonly WonderType RiverWave = new(
        "riverWave", "River wave", WonderKind.Natural, WonderRarity.Rare,
        description: "At the highest tides a single wave runs up the river from the sea, against the current, with a sound like a wind. Boats ride it or are broken by it. Behind it the river flows backwards for an hour.",
        lore: "The wave is the sea coming to collect a debt from the river. River towns ring a bell when it is due. To ride it from the mouth to the bell is a feat that young boatmen are remembered for.",
        site: new() { Elevations = [Elevation.FlatLand], MouthAtLeast = 80, Harbour = true },
        placement: "The `mouth` of a large river (80 and up) in a Flat land county, at a `harbour`.",
        variants:
        [
            new("The height", ["to the knee", "over the head"]),
            new("The form", ["one wave", "a train of seven"]),
            new("The season", ["the spring tides", "the autumn ones"]),
            new("The warning", ["a bell", "a horn", "a fire on the bank"]),
        ],
        influence: "Ability: Agility +1, from a county of boatmen who ride it. Quest: the wave brought something up the river and left it on the bank.",
        abilities: [(Ability.Agility, 1)], quest: "The wave brought something up the river and left it on the bank.");

    public static readonly WonderType Maelstrom = new(
        "maelstrom", "Maelstrom", WonderKind.Natural, WonderRarity.Rare,
        description: "In the mouth of a bay the sea turns in a ring a bowshot wide, with a hole at its middle and a sound that is heard on land. It runs with the tide and sleeps at slack water.",
        lore: "It is the mouth of the sea, and what goes in comes out on a shore no one has seen. Pilots who know its hours are paid like captains. The bold swim it for a dare.",
        site: new() { Coastal = true, Harbour = true },
        placement: "A coastal hamlet at a `harbour`: the ring turns in the mouth of the bay. Any land biome.",
        variants:
        [
            new("The form", ["one ring", "three small ones in a row"]),
            new("Its hours", ["with every tide", "only at the spring tides"]),
            new("The sound", ["a roar", "a low hum"]),
            new("What it has given back", ["wreckage", "a boat with nobody in it", "nothing ever"]),
        ],
        influence: "Wealth: no ship enters the bay without a pilot of the nearest settlement. Quest: something that went in has come out, far away.",
        wealth: true, quest: "Something that went in has come out, far away.");

    public static readonly WonderType BlueHole = new(
        "blueHole", "Blue hole", WonderKind.Natural, WonderRarity.Rare,
        description: "In pale shallow water off the shore lies a perfect round of dark blue, where the bottom drops away out of sight. From a hill on land it looks like an eye.",
        lore: "It is an eye, and it is unlucky to sail over the pupil. Divers who went deep tell of stone icicles down there, as in a cave. Pearl divers leave the first shell of the season at its edge.",
        site: new() { Coastal = true, Bedrocks = [Bedrock.Carbonate], Biomes = [Biome.Mangrove, Biome.TropicalRainForest, Biome.TropicalDryForest, Biome.Savanna] },
        placement: "A coastal hamlet. Bedrock Carbonate platform. Biome Mangrove, Tropical rain forest, Tropical dry forest or Savanna.",
        variants:
        [
            new("The width", ["a ship's length", "a bowshot"]),
            new("The rim", ["white sand", "a ring of coral"]),
            new("What divers tell of", ["stone icicles", "bones", "a current that pulls down"]),
            new("The offering", ["the first shell of the season", "a coin from every boat"]),
        ],
        influence: "Resource: Gems & pearls (pearl oyster), from the beds around its rim. Quest: a diver came up from it with something that is not from the sea. Race: Bitterbloods.",
        resource: Resource.GemsAndPearls, resourceVariant: "pearl oyster", quest: "A diver came up from it with something that is not from the sea.", race: Race.Bitterbloods);

    public static readonly WonderType SinkholeWells = new(
        "sinkholeWells", "Sinkhole wells", WonderKind.Natural, WonderRarity.Uncommon,
        description: "The land is flat, dry on top and without a stream. Here and there the ground opens in a round pit with sheer walls and clear water at the bottom, hung with roots. The pits are joined by flooded caves.",
        lore: "The wells are doors to the land under the land, and offerings of every age lie on their floors. Each village owns one well and guards it as it would a child.",
        site: new() { Bedrocks = [Bedrock.Carbonate], Elevations = [Elevation.FlatLand, Elevation.Lowland], NoRiver = true, Biomes = [Biome.TropicalDryForest, Biome.TropicalRainForest, Biome.Savanna, Biome.WoodlandAndShrubland] },
        placement: "Bedrock Carbonate platform. Elevation Flat land or Lowland. A hamlet without a `river`. Biome Tropical dry forest, Tropical rain forest, Savanna or Woodland & shrubland. The pits are far smaller than a lake of the map and are told only.",
        variants:
        [
            new("The count", ["three pits", "a dozen"]),
            new("The water", ["green", "blue", "black"]),
            new("What hangs in them", ["roots", "vines", "the nests of swallows"]),
            new("What lies on the floors", ["pots", "jade", "bones"]),
        ],
        influence: "Wealth: in a land without streams, the settlement that owns the wells sells water to everyone who passes. Quest: the flooded caves join the pits, and one diver knows the way through.",
        wealth: true, quest: "The flooded caves join the pits, and one diver knows the way through.");

    public static readonly WonderType GlowingBay = new(
        "glowingBay", "Glowing bay", WonderKind.Natural, WonderRarity.Rare,
        description: "On dark nights the water of a sheltered bay lights wherever it is touched. An oar leaves a trail of fire, and fish are seen as streaks. By day it is an ordinary lagoon.",
        lore: "The lights are the lamps of the drowned, kindly meant. Children are bathed in it once, at the dark of the moon. Fishing there by night is easy and held to be theft.",
        site: new() { Biomes = [Biome.Mangrove], Or = new() { Coastal = true, Harbour = true, Biomes = [Biome.TropicalRainForest, Biome.TropicalDryForest, Biome.Savanna] } },
        placement: "Biome Mangrove; or a coastal hamlet at a `harbour` with the biome Tropical rain forest, Tropical dry forest or Savanna.",
        variants:
        [
            new("The light", ["blue-green", "white"]),
            new("Its season", ["every dark night", "only after the rains"]),
            new("The rule", ["no fishing by night", "fishing by licence"]),
            new("The custom", ["a bath for every child", "for every bride"]),
        ],
        influence: "Ability: Beauty +1, which the county puts down to the bath. Quest: the lights have gone out, and the bay is dark for the first time in memory. Race: Shoalfolk.",
        abilities: [(Ability.Beauty, 1)], quest: "The lights have gone out, and the bay is dark for the first time in memory.", race: Race.Shoalfolk);

    public static readonly WonderType PinkPans = new(
        "pinkPans", "Pink pans", WonderKind.Natural, WonderRarity.Uncommon,
        description: "Shallow pans of brine the colour of roses lie between white banks of salt, a hand deep and a bowshot across. In the heat of the year the colour is strongest. Salt is raked from them in heaps.",
        lore: "A queen wept here, or bled. The salt is sold dearer than white salt and keeps meat twice as long. Wading birds come in their thousands and take the colour with them.",
        site: new() { Biomes = [Biome.HotDesert, Biome.ThornScrub, Biome.Savanna], Elevations = [Elevation.FlatLand] },
        placement: "Biome Hot desert, Thorn scrub or Savanna. Elevation Flat land. The pans are no lake of the map: they are brine a hand deep and are told only.",
        variants:
        [
            new("The colour", ["rose", "orange", "blood red"]),
            new("The banks", ["white salt", "grey towers of lime where springs come up"]),
            new("The water", ["plain brine", "so caustic that a bird that falls in is found later whole and hard as stone"]),
            new("The tale", ["a queen who wept", "one who bled"]),
        ],
        influence: "Resource: Salt (lake and playa salt). Wealth: the rose salt is sold dearer than any other.",
        resource: Resource.Salt, resourceVariant: "lake and playa salt", wealth: true);

    public static readonly WonderType MirrorFlat = new(
        "mirrorFlat", "Mirror flat", WonderKind.Natural, WonderRarity.Rare,
        description: "A pan of white salt, flat as a table, fills the hamlet from edge to edge, cracked into six-sided plates. After rain a finger of water covers it and the sky is doubled: a rider seems to cross the clouds.",
        lore: "A sea stood here and was drunk dry in the Old Realms, or it is the floor of the sky fallen down. Caravans cross it by the stars only.",
        site: new() { Biomes = [Biome.HotDesert, Biome.ColdDesert], Elevations = [Elevation.FlatLand], Bedrocks = [Bedrock.Clastic] },
        placement: "Biome Hot desert or Cold desert. Elevation Flat land. Bedrock Clastic basin.",
        variants:
        [
            new("The crust", ["six-sided plates", "low ridges like a ploughed field"]),
            new("The mirror", ["after every rain", "once in some years"]),
            new("On hot still days", ["towers", "walls and ships stand in the air over it", "nothing does"]),
            new("The tale", ["a sea drunk dry", "the fallen floor of the sky"]),
        ],
        influence: "Resource: Reagents (borax), scraped from the crust at its edge. Quest: the city that stands in the air over the flat is the picture of a real one. Race: Brinefolk.",
        resource: Resource.Reagents, resourceVariant: "borax", quest: "The city that stands in the air over the flat is the picture of a real one.", race: Race.Brinefolk);

    public static readonly WonderType FloatingMeadows = new(
        "floatingMeadows", "Floating meadows", WonderKind.Natural, WonderRarity.Uncommon,
        description: "On a shallow lake lie islands of matted reed and peat that drift with the wind. Some carry huts, gardens and small deer. The ground gives underfoot like a bed.",
        lore: "The islands are land that would not take a master. Families that live on them pay no rent and belong to no village. When two islands meet, there is a wedding or a feud.",
        site: new() { Lake = true, Elevations = [Elevation.FlatLand, Elevation.Lowland], Biomes = [Biome.TemperateBroadleafForest, Biome.TemperateMixedForest, Biome.TemperateRainForest, Biome.TropicalRainForest, Biome.TropicalDryForest, Biome.Savanna] },
        placement: "A `lake`, in a Flat land or Lowland county. Biome Temperate broadleaf forest, Temperate mixed forest, Temperate rain forest, Tropical rain forest, Tropical dry forest or Savanna.",
        variants:
        [
            new("The islands", ["three", "thirty"]),
            new("What they are made of", ["reed", "peat", "the roots of floating trees"]),
            new("What they carry", ["huts", "gardens", "small deer", "only birds"]),
            new("When two meet", ["a wedding", "a feud"]),
        ],
        influence: "Resource: Fish (lake fish), which shelter under the islands and are speared through holes in them. Quest: someone who is wanted lives on an island that is never in the same place.",
        resource: Resource.Fish, resourceVariant: "lake fish", quest: "Someone who is wanted lives on an island that is never in the same place.");

    public static readonly WonderType BoilingRiver = new(
        "boilingRiver", "Boiling river", WonderKind.Natural, WonderRarity.Rare,
        description: "For a stretch in deep forest a river runs hot enough to cook what falls in. Steam hangs over it at dawn. The stones of its bank burn the foot, and the trees lean away.",
        lore: "The river is the breath of a serpent mother who heats the water she gives birth to. Healers draw from it and name the price in silence.",
        site: new() { Biomes = [Biome.TropicalRainForest, Biome.TropicalDryForest], RiverAtLeast = AnyRiver, NotBedrocks = [Bedrock.Volcanic] },
        placement: "Biome Tropical rain forest or Tropical dry forest. A `river`. Bedrock not Volcanic arc: the heat comes from below and not from a fire mountain.",
        variants:
        [
            new("The hot stretch", ["a hundred strides", "an hour's walk"]),
            new("The stones", ["white with crust", "rust red"]),
            new("The steam", ["at dawn only", "all day"]),
            new("Who keeps it", ["a line of healers", "nobody dares"]),
        ],
        influence: "Resource: Herbs (fever bark), from the trees of its hot bank, which the healers strip. Quest: the river has gone cold. Race: Twofold.",
        resource: Resource.Herbs, resourceVariant: "fever bark", quest: "The river has gone cold.", race: Race.Twofold);

    public static readonly WonderType WhiteTerraces = new(
        "whiteTerraces", "White terraces", WonderKind.Natural, WonderRarity.Rare,
        description: "A hillside is covered in white stone basins, step under step, each full of warm blue water that spills into the next. From far off it looks like snow that does not melt.",
        lore: "The water cures the skin, the joints and regret. Bath houses of the Old Realms stand ruined at the top. The white grows a finger in a lifetime and has buried a road.",
        site: new() { Bedrocks = [Bedrock.Carbonate], BesideBedrock = Bedrock.Volcanic, Elevations = [Elevation.Hills], NotBiomes = [Biome.IceAndSnow] },
        placement: "Bedrock Carbonate platform, in a county that borders a county on Volcanic arc. Elevation Hills. Any land biome but Ice & snow.",
        variants:
        [
            new("The stone", ["white", "cream", "stained with rust"]),
            new("The water", ["blue", "milky", "green"]),
            new("At the top", ["ruined bath houses", "a spring house still in use", "nothing built"]),
            new("What the white has buried", ["a road", "a wall", "a row of statues to the neck"]),
        ],
        influence: "Ability: Endurance +1, in a county that bathes its sick and its old here. Wealth: bathers come from far away and stay for weeks.",
        abilities: [(Ability.Endurance, 1)], wealth: true);

    public static readonly WonderType VanishingStream = new(
        "vanishingStream", "Vanishing stream", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A stream runs into the mouth of a cave at the foot of a cliff and is gone. Lower down it comes out of the rock again, colder and clear, and joins the river. Things thrown in at one end come out at the other after some days.",
        lore: "The stream goes to pay its respects below and comes back clean. A duck that went through is the hero of a local tale. Nobody has made the journey alive, and two have tried.",
        site: new() { Bedrocks = [Bedrock.Carbonate], Elevations = [Elevation.Hills, Elevation.Lowland], RiverAtLeast = AnyRiver },
        placement: "Bedrock Carbonate platform. Elevation Hills or Lowland. A hamlet with a `river`: the stream is a side stream too small for the rivers of the map, so no river is broken.",
        variants:
        [
            new("The way below", ["a bowshot", "a mile"]),
            new("The time a thing takes", ["one day", "three", "seven"]),
            new("How the water comes out", ["colder", "stained red after rain"]),
            new("The hero of the tale", ["a duck", "a dog", "a hat"]),
        ],
        influence: "Ability: Attunement +1, in a county that reads rain in the far hills from what the stream brings out. Quest: something went in that has not come out.",
        abilities: [(Ability.Attunement, 1)], quest: "Something went in that has not come out.");

    public static readonly WonderType BirdCliffs = new(
        "birdCliffs", "Bird cliffs", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A sea cliff is white with birds on every ledge, in the hundred thousands, and the air over it is a storm of wings. The noise and the smell reach a mile inland. Men go down it on ropes for eggs.",
        lore: "The birds are the souls of sailors, and still they are eaten. Rights to a ledge pass from father to son and are fought over. The year the birds do not come is the year of a great change.",
        site: new() { Coastal = true, Elevations = [Elevation.Hills, Elevation.Mountains], Biomes = [Biome.Tundra, Biome.BorealForest, Biome.TemperateRainForest, Biome.ColdSteppe] },
        placement: "A coastal hamlet of a Hills or Mountains county. Biome Tundra, Boreal forest, Temperate rain forest or Cold steppe.",
        variants:
        [
            new("The birds", ["white with black wing tips", "black with white bellies", "grey"]),
            new("Their season", ["spring to autumn", "all year"]),
            new("The rights", ["by family", "by village", "by lot each year"]),
            new("The omen", ["a year they do not come", "a white one among the black"]),
        ],
        influence: "Resource: Wild food & game (waterfowl), the eggs and the young birds taken on ropes. Quest: the birds did not come this year.",
        resource: Resource.WildFoodAndGame, resourceVariant: "waterfowl", quest: "The birds did not come this year.");

    public static readonly WonderType DrownedForest = new(
        "drownedForest", "Drowned forest", WonderKind.Natural, WonderRarity.Uncommon,
        description: "At the lowest tides, black stumps and fallen trunks stand out of the sand of a beach, a whole wood with its roots in place. The wood is soft as cheese and older than any town.",
        lore: "A land lay here that the sea took in one night for the pride of its king. On still evenings bells are heard from further out. Those who know trees name the kind of each stump and say nothing more.",
        site: new() { Coastal = true, Elevations = [Elevation.FlatLand, Elevation.Lowland], Bedrocks = [Bedrock.Alluvium, Bedrock.Clastic], Biomes = [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateGrassland, Biome.BorealForest] },
        placement: "A coastal hamlet of a Flat land or Lowland county. Bedrock Unconsolidated cover or Clastic basin. Biome Temperate mixed forest, Temperate broadleaf forest, Temperate grassland or Boreal forest.",
        variants:
        [
            new("The trees", ["oak", "pine", "yew"]),
            new("When it shows", ["at every spring tide", "once in some years after a storm"]),
            new("What lies among the stumps", ["a track of planks", "footprints in the peat", "a hearth"]),
            new("What is heard", ["bells", "a horn"]),
        ],
        influence: "Resource: Gems & pearls (amber), washed out of the old wood and gathered after storms. Quest: the land that the sea took had a name, and someone claims to be its heir. Race: Amberbloods.",
        resource: Resource.GemsAndPearls, resourceVariant: "amber", quest: "The land that the sea took had a name, and someone claims to be its heir.", race: Race.Amberbloods);

    public static readonly WonderType GreatCavern = new(
        "greatCavern", "Great cavern", WonderKind.Natural, WonderRarity.Rare,
        description: "A cave mouth as high as a cliff opens into a hall where a town would fit, with stone columns as thick as towers. Further in, the roof has fallen and a wood grows in the light.",
        lore: "It is the hall of the mountain's own king, and guests are warned to take nothing. Miners measure it and grow quiet. Every people of the kingdom has hidden in it at some time.",
        site: new() { Bedrocks = [Bedrock.Carbonate], Elevations = [Elevation.Hills, Elevation.Mountains], Biomes = [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest, Biome.TropicalDryForest, Biome.TropicalRainForest] },
        placement: "Bedrock Carbonate platform. Elevation Hills or Mountains. Biome a forest.",
        variants:
        [
            new("The hall", ["one", "three in a row"]),
            new("Deeper in", ["a fallen roof with a wood in the light", "a black pool with no far shore"]),
            new("Its dwellers", ["bats in a cloud at dusk", "swifts"]),
            new("Who hid there last", ["a village in a war", "a court in a plague", "a band of outlaws"]),
        ],
        influence: "Resource: Reagents (cave saltpetre), dug from the floor under the roosts. Quest: every people that hid here left something behind, and one of them wants it back. Race: Dwarves.",
        resource: Resource.Reagents, resourceVariant: "cave saltpetre", quest: "Every people that hid here left something behind, and one of them wants it back.", race: Race.Dwarf);

    public static readonly WonderType CrystalCave = new(
        "crystalCave", "Crystal cave", WonderKind.Natural, WonderRarity.Rare,
        description: "A chamber deep in the rock is crossed by clear crystals as long as tree trunks, leaning in every direction. The air is hot and wet enough to kill in an hour. Lamp light goes through the beams like water.",
        lore: "Miners who broke into one sealed it again and told no one for a generation. The crystals are the bones of light. A splinter is paid for with its weight in gold, and the buyer is often cheated.",
        site: new() { Bedrocks = [Bedrock.Granite, Bedrock.Volcanic, Bedrock.Carbonate], Elevations = [Elevation.Hills, Elevation.Mountains] },
        placement: "Bedrock Granite intrusion, Volcanic arc or Carbonate platform. Elevation Hills or Mountains. Any land biome.",
        variants:
        [
            new("The crystals", ["clear", "milky", "violet"]),
            new("Their size", ["the length of an arm", "of a tree trunk"]),
            new("The air", ["hot and wet", "cold and dry"]),
            new("The way in", ["an old mine gallery", "a crack that a child fits through"]),
        ],
        influence: "Resource: Crystal (rock crystal). Wealth: one splinter pays a household for a year, and the nearest settlement guards the way in. Race: Dwarves.",
        resource: Resource.Crystal, resourceVariant: "rock crystal", wealth: true, race: Race.Dwarf);

    public static readonly WonderType StarlitCave = new(
        "starlitCave", "Starlit cave", WonderKind.Natural, WonderRarity.Rare,
        description: "A stream runs through a cave whose roof is covered in thousands of small lights, like a night sky seen from a boat. Threads of silk hang under each light. A sound puts them out for a moment.",
        lore: "It is the sky of the people who live below. Visitors go in by boat and in silence. A light that falls on a traveller's sleeve is a blessing for one year.",
        site: new() { Bedrocks = [Bedrock.Carbonate], Biomes = [Biome.TemperateRainForest, Biome.TemperateBroadleafForest, Biome.TropicalRainForest] },
        placement: "Bedrock Carbonate platform. Biome Temperate rain forest, Temperate broadleaf forest or Tropical rain forest. Better with a `river`.",
        variants:
        [
            new("The lights", ["blue-green", "white", "gold"]),
            new("The way in", ["by boat", "on foot along a ledge"]),
            new("What a sound does", ["the lights go out for a moment", "they pulse"]),
            new("The belief", ["a fallen light is a blessing", "a soul that chose the visitor"]),
        ],
        influence: "Wealth: the boatmen of the nearest settlement take visitors in, a few at a time and for a good price. Quest: the lights are going out, from the back of the cave forward. Race: Lanternkin.",
        wealth: true, quest: "The lights are going out, from the back of the cave forward.", race: Race.Lanternkin);

    public static readonly WonderType IceCave = new(
        "iceCave", "Ice cave", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A cave in a warm-summer hillside holds ice all year: a frozen fall, columns of blue ice and a floor like glass. A cold wind blows out of its mouth in summer.",
        lore: "Winter sleeps here from spring to autumn. Villages cut ice in it for their lords and their sick. Something is said to lie in the floor, too deep to make out.",
        site: new() { Bedrocks = [Bedrock.Carbonate, Bedrock.Basalt, Bedrock.Volcanic], Elevations = [Elevation.Hills, Elevation.Mountains], Biomes = [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateGrassland, Biome.WoodlandAndShrubland, Biome.BorealForest] },
        placement: "Bedrock Carbonate platform, Flood basalt or Volcanic arc. Elevation Hills or Mountains. Biome Temperate mixed forest, Temperate broadleaf forest, Temperate grassland, Woodland & shrubland or Boreal forest.",
        variants:
        [
            new("The ice", ["a frozen fall", "a forest of columns", "one clear floor"]),
            new("The wind from the mouth", ["steady", "in gusts like breath"]),
            new("Who has the ice", ["the lord", "the sick", "whoever pays"]),
            new("In the floor", ["a shape like a person", "a beast", "a boat"]),
        ],
        influence: "Wealth: ice is cut here all summer and sold as far as a cart can carry it. Quest: the shape in the floor is nearer the surface every year.",
        wealth: true, quest: "The shape in the floor is nearer the surface every year.");

    public static readonly WonderType SeaCaveStream = new(
        "seaCaveStream", "Sea cave stream", WonderKind.Natural, WonderRarity.Rare,
        description: "A stream comes out of a cave straight onto the beach, and a boat can be rowed in from the sea under a roof hung with stone. The tide is felt far inside. Bats leave at dusk in a stream that takes an hour to pass.",
        lore: "It is the road that the dead of the coast take inland, against the stream. The nests of the swifts on its roof are sold for soup at a high price. Somewhere inside is a hall that no lamp has lit to the end.",
        site: new() { Bedrocks = [Bedrock.Carbonate], Coastal = true, Biomes = [Biome.TropicalRainForest, Biome.TropicalDryForest, Biome.Mangrove] },
        placement: "Bedrock Carbonate platform. A coastal hamlet. Biome Tropical rain forest, Tropical dry forest or Mangrove. The stream is too small for the rivers of the map.",
        variants:
        [
            new("How far a boat goes", ["an hour", "half a day"]),
            new("What lives on the roof", ["bats", "swifts", "both in shifts"]),
            new("The stone", ["white icicles", "curtains stained red"]),
            new("The hall inside", ["unlit", "lit once by someone who did not come out"]),
        ],
        influence: "Wealth: the nests are gathered on bamboo poles and sold dear. Quest: the hall at the end has not been seen to its far wall. Race: Bitterbloods.",
        wealth: true, quest: "The hall at the end has not been seen to its far wall.", race: Race.Bitterbloods);

    public static readonly WonderType LavaTunnel = new(
        "lavaTunnel", "Lava tunnel", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A round tunnel as wide as a street runs under a field of black rock, with a floor like frozen rope. Here and there the roof has fallen and ferns grow in the hole.",
        lore: "A fire worm made it on its way to the sea. Outlaws and whole villages have lived in such tunnels in bad years. Miners think little of a tunnel that nobody dug.",
        site: new() { Bedrocks = [Bedrock.Basalt, Bedrock.Volcanic], Or = new() { Biomes = [Biome.Volcano] } },
        placement: "Bedrock Flood basalt or Volcanic arc, or a hamlet of the biome Volcano. Any elevation but Ocean. Any land biome.",
        variants:
        [
            new("The floor", ["ropes of rock", "smooth as a road"]),
            new("The skylights", ["none", "a row with ferns in each"]),
            new("The far end", ["blocked by a fall", "open to the sea", "closed by ice that never melts"]),
            new("Who lived in it", ["outlaws", "a village in a bad year"]),
        ],
        influence: "Resource: Stone (pumice and pozzolana), from the light rock of its roof. Quest: the last people who lived in it walled up a side passage.",
        resource: Resource.Stone, resourceVariant: "pumice and pozzolana", quest: "The last people who lived in it walled up a side passage.");

    public static readonly WonderType SkyPit = new(
        "skyPit", "Sky pit", WonderKind.Natural, WonderRarity.Rare,
        description: "The forest floor ends at a round hole half a mile across, with walls that drop sheer for hundreds of metres. At the bottom grows another wood, with its own mist and its own birds. A stream is heard down there and not seen.",
        lore: "The pit is where a star went in, or where a mountain was pulled out by the root. Hunters lower themselves for game that has never seen a person. Clouds form in it and rise out as a sign of rain.",
        site: new() { Bedrocks = [Bedrock.Carbonate], Elevations = [Elevation.Hills], Biomes = [Biome.TropicalRainForest, Biome.TropicalDryForest, Biome.TemperateRainForest] },
        placement: "Bedrock Carbonate platform. Elevation Hills. Biome Tropical rain forest, Tropical dry forest or Temperate rain forest. The pit is told, not cut: the height map is not changed.",
        variants:
        [
            new("The bottom", ["a wood", "a round pool", "bare scree"]),
            new("The way down", ["by rope only", "through a cave from the side"]),
            new("What rises from it", ["clouds before rain", "birds in thousands at dawn"]),
            new("The tale", ["a star went in", "a mountain came out"]),
        ],
        influence: "Resource: Wild food & game (deer), tame to the hunter because it has never seen one. Quest: someone went down and did not come up, and the rope was cut from below. Race: Boughwalkers.",
        resource: Resource.WildFoodAndGame, resourceVariant: "deer", quest: "Someone went down and did not come up, and the rope was cut from below.", race: Race.Boughwalkers);

    public static readonly WonderType BreathingCave = new(
        "breathingCave", "Breathing cave", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A small cave mouth blows a strong wind out for hours and then draws it in, with a low note like a horn. Grass at the mouth lies flat one way in the morning and the other at night.",
        lore: "Something very large is asleep. Shepherds read the weather from the breath, and they are right. An offering of cloth is tied where the wind can take it.",
        site: new() { Bedrocks = [Bedrock.Carbonate], Elevations = [Elevation.Hills, Elevation.Mountains] },
        placement: "Bedrock Carbonate platform. Elevation Hills or Mountains. Any land biome.",
        variants:
        [
            new("The note", ["a low horn", "a whistle", "a sigh"]),
            new("The breath", ["out by day and in by night", "turning before every storm"]),
            new("Its feel", ["cold", "warm and damp"]),
            new("The offering", ["cloth", "hair", "a written wish"]),
        ],
        influence: "Ability: Attunement +1, in a county where every shepherd reads the weather from the breath. Quest: the cave has stopped breathing.",
        abilities: [(Ability.Attunement, 1)], quest: "The cave has stopped breathing.");

    public static readonly WonderType SaltHalls = new(
        "saltHalls", "Salt halls", WonderKind.Natural, WonderRarity.Rare,
        description: "Under a low hill lie chambers of clear and banded salt, with walls that glitter in lamp light. A still pool of brine lies on the floor, so heavy that a person cannot sink.",
        lore: "Salt is the one treasure a mountain gives without a fight. Carvers have cut shrines and figures in the walls for a thousand years. A promise made over salt in the halls binds two houses.",
        site: new() { Bedrocks = [Bedrock.Clastic], Elevations = [Elevation.Lowland, Elevation.Hills] },
        placement: "Bedrock Clastic basin. Elevation Lowland or Hills. Any land biome.",
        variants:
        [
            new("The salt", ["clear", "rose", "banded grey"]),
            new("The floor", ["a pool of brine", "dry and swept"]),
            new("The carving", ["shrines", "a row of figures", "a whole chapel with its lamps"]),
            new("The custom", ["promises between houses", "the naming of children"]),
        ],
        influence: "Resource: Salt (rock salt). Quest: one carved figure in the halls is of nobody the carvers can name, and it is newer than the rest.",
        resource: Resource.Salt, resourceVariant: "rock salt", quest: "One carved figure in the halls is of nobody the carvers can name, and it is newer than the rest.");

    public static readonly WonderType GiantGrove = new(
        "giantGrove", "Giant grove", WonderKind.Natural, WonderRarity.Rare,
        description: "A stand of trees so large that twenty people cannot ring one trunk. The crowns close a hundred metres up, and the floor below is dim, soft and silent. Some trunks are black from old fires and alive all the same.",
        lore: "The grove was old when the Old Realms were young, and their loggers turned back at its edge. A count of its trees is kept, and each has a name. The largest are held to be the oldest dead of the land, standing.",
        site: new() { Biomes = [Biome.TemperateRainForest, Biome.TemperateMixedForest], Elevations = [Elevation.Hills, Elevation.Lowland], ProsperityBelow = 0.4 },
        placement: "Biome Temperate rain forest or Temperate mixed forest. Elevation Hills or Lowland. Low Prosperity: land that people have left alone.",
        variants:
        [
            new("The trees", ["red-barked conifers", "grey cedars", "pale broadleaf giants"]),
            new("The marks of fire", ["black hollows one can stand in", "none"]),
            new("The fallen one", ["a trunk that serves as a road", "as a hall"]),
            new("Who keeps the count", ["a family", "a temple", "nobody now"]),
        ],
        influence: "Ability: Attunement +1, in a county that grows up under it and will not cut it. Quest: one tree of the count is gone, and there is no stump. Race: Elves.",
        abilities: [(Ability.Attunement, 1)], quest: "One tree of the count is gone, and there is no stump.", race: Race.Elf);

    public static readonly WonderType ElderTree = new(
        "elderTree", "Elder tree", WonderKind.Natural, WonderRarity.Uncommon,
        description: "One tree stands apart, of vast girth and hollow at the foot, with limbs propped on their own elbows. A dozen people can stand inside it. Strips of cloth and small gifts hang from it.",
        lore: "It is the oldest living thing in the kingdom, and councils have met under it since before there was a kingdom. Judgements given under it may not be appealed. To cut a twig brings seven bad years.",
        site: new() { Biomes = [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest, Biome.TropicalDryForest, Biome.TropicalRainForest, Biome.Savanna, Biome.TemperateGrassland] },
        placement: "Biome a forest, or Savanna or Temperate grassland, where it stands alone. Any elevation but Ocean.",
        variants:
        [
            new("The kind, by the biome", ["an oak", "a yew", "a fig", "a cedar", "a baobab"]),
            new("The hollow", ["a room for a dozen", "a door one must stoop through"]),
            new("What hangs on it", ["strips of cloth", "nails", "coins pressed into the bark"]),
            new("What is held under it", ["councils", "courts", "weddings"]),
        ],
        influence: "Ability: Presence +1, in a county that settles its affairs by speaking under the tree. Quest: a judgement given under it long ago is being called in.",
        abilities: [(Ability.Presence, 1)], quest: "A judgement given under it long ago is being called in.");

    public static readonly WonderType OneTreeWood = new(
        "oneTreeWood", "One-tree wood", WonderKind.Natural, WonderRarity.Rare,
        description: "A wood of pale-barked trees turns gold on the same day in autumn and drops its leaves on the same night. Every trunk rises from one root: the whole wood is a single tree.",
        lore: "A grief that strikes one trunk is felt by all, so no one cuts here. It is older than the ice. Lovers who quarrel in it are reconciled by morning.",
        site: new() { Biomes = [Biome.BorealForest, Biome.TemperateMixedForest, Biome.ColdSteppe], Elevations = [Elevation.Hills, Elevation.Mountains] },
        placement: "Biome Boreal forest, Temperate mixed forest or Cold steppe. Elevation Hills or Mountains.",
        variants:
        [
            new("The bark", ["white", "silver", "pale green"]),
            new("What it does as one", ["turns gold in a day", "leafs in a day", "shivers with no wind"]),
            new("Its size", ["a hundred trunks", "ten thousand"]),
            new("What it mends", ["quarrels of lovers", "feuds of houses"]),
        ],
        influence: "Ability: Insight +1, which the county holds it learned from a wood that feels as one. Quest: one trunk is dying, and the rest are following. Race: Amberbloods.",
        abilities: [(Ability.Insight, 1)], quest: "One trunk is dying, and the rest are following.", race: Race.Amberbloods);

    public static readonly WonderType CrookedWood = new(
        "crookedWood", "Crooked wood", WonderKind.Natural, WonderRarity.Uncommon,
        description: "Several hundred trees grow in rows, and every one bends sharply at the foot before it rises straight. The wood around them is ordinary.",
        lore: "Nobody knows who bent them or what for. The tales say shipwrights of a lost fleet, or a wind that blew for one year only. Children are told the trees bowed to someone who passed.",
        site: new() { Biomes = [Biome.TemperateMixedForest, Biome.BorealForest, Biome.TemperateBroadleafForest], Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Biome Temperate mixed forest, Boreal forest or Temperate broadleaf forest. Elevation Flat land or Lowland.",
        variants:
        [
            new("The trees, by the biome", ["pines", "oaks"]),
            new("The bend", ["all to the north", "all towards one spot in the middle"]),
            new("The count", ["a hundred", "four hundred"]),
            new("Who bent them", ["shipwrights", "a wind", "a guest they bowed to"]),
        ],
        influence: "Resource: Timber (Scots pine), grown ready bent for the ribs of ships and the runners of sledges. Quest: the trees all bend towards one spot, and nobody has dug there. Race: Stillfaces.",
        resource: Resource.Timber, resourceVariant: "Scots pine", quest: "The trees all bend towards one spot, and nobody has dug there.", race: Race.Stillfaces);

    public static readonly WonderType BloodsapTrees = new(
        "bloodsapTrees", "Bloodsap trees", WonderKind.Natural, WonderRarity.Rare,
        description: "On a stony height in mist stand trees like opened umbrellas, with crowns as dense as a roof. A cut in the bark bleeds a dark red resin that dries hard.",
        lore: "Two beasts fought to the death here in the Dawn, and the trees grew where the blood fell. The resin is sold as a dye, a varnish and a cure. Each tree is tapped once in a year.",
        site: new() { Biomes = [Biome.WoodlandAndShrubland, Biome.ThornScrub], Bedrocks = [Bedrock.Carbonate], Elevations = [Elevation.Hills] },
        placement: "Biome Woodland & shrubland or Thorn scrub. Bedrock Carbonate platform. Elevation Hills.",
        variants:
        [
            new("The resin", ["dark red", "black", "amber"]),
            new("The crowns", ["umbrellas", "mushrooms on a thick stem"]),
            new("Whose they are", ["one tree to one family", "common to the village"]),
            new("The beasts of the tale", ["a dragon and an elephant", "two brothers in beast shape"]),
        ],
        influence: "Resource: Dyes (red dyewoods), the nearest variant to the red resin. Wealth: the resin is carried far and paid for in silver. Race: Swiftborn.",
        resource: Resource.Dyes, resourceVariant: "red dyewoods", wealth: true, race: Race.Swiftborn);

    public static readonly WonderType ButterflyGrove = new(
        "butterflyGrove", "Butterfly grove", WonderKind.Natural, WonderRarity.Rare,
        description: "For one season the trees of a mountain wood are hung so thick with butterflies that the boughs bend. When the sun reaches them they rise together with a sound like rain.",
        lore: "They are the dead of the year come back for a visit, and they arrive on the right day. Nobody speaks loudly in the grove. The year they came late is still dated from.",
        site: new() { Elevations = [Elevation.Mountains, Elevation.Hills], Biomes = [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest, Biome.TropicalDryForest, Biome.TropicalRainForest], TropicalHighland = true },
        placement: "A tropical highland, as the resource rules know it: warm at sea level and temperate after the cooling by height. Elevation Mountains or Hills. Biome a forest.",
        variants:
        [
            new("The butterflies", ["orange", "blue", "white"]),
            new("The trees", ["firs", "oaks"]),
            new("Their day", ["the same day every year", "the first frost"]),
            new("What they are", ["the dead of the year", "letters from them"]),
        ],
        influence: "Wealth: the feast of their arrival fills the nearest settlement for a week. Quest: this year they came to the wrong grove.",
        wealth: true, quest: "This year they came to the wrong grove.");

    public static readonly WonderType FireflyWood = new(
        "fireflyWood", "Firefly wood", WonderKind.Natural, WonderRarity.Uncommon,
        description: "For two weeks in early summer the fireflies of one river wood flash all together and go dark all together. The light runs through the trees in waves, and the river shows it twice.",
        lore: "The wood is breathing. Villages near it hold their betrothals in those two weeks. Whoever counts the beats between the flashes is told his remaining years, so few count.",
        site: new() { Biomes = [Biome.TemperateBroadleafForest, Biome.TemperateMixedForest, Biome.TropicalRainForest], RiverAtLeast = AnyRiver, Elevations = [Elevation.Lowland, Elevation.Hills] },
        placement: "Biome Temperate broadleaf forest, Temperate mixed forest or Tropical rain forest. A `river`. Elevation Lowland or Hills.",
        variants:
        [
            new("The light", ["green", "yellow", "blue"]),
            new("The beat", ["slow as breathing", "quick as a pulse"]),
            new("The weeks", ["early summer", "the end of the rains"]),
            new("The custom", ["betrothals", "the naming of the year's children"]),
        ],
        influence: "Wealth: the betrothals of half the county are held in the nearest settlement in those two weeks. Quest: someone counted the beats and was told a number. Race: Lanternkin.",
        wealth: true, quest: "Someone counted the beats and was told a number.", race: Race.Lanternkin);

    public static readonly WonderType GreatCrossing = new(
        "greatCrossing", "Great crossing", WonderKind.Natural, WonderRarity.Rare,
        description: "Once a year a herd beyond counting comes down to one ford and crosses, a week long from first to last. Dust stands over it, and the river is brown with beasts. Hunters of every kind keep the account.",
        lore: "The herd is older than the kingdoms and has right of way over all of them. Herders move their cattle aside and call the week a feast. A white beast in the herd is seen once in a reign.",
        site: new() { Biomes = [Biome.Savanna, Biome.TemperateGrassland], RiverAtLeast = AnyRiver, Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Biome Savanna or Temperate grassland. A `river`. Elevation Flat land or Lowland. The wonder is the ford, not the road of the herd.",
        variants:
        [
            new("The beasts, by the biome", ["antelope in Savanna", "wild cattle in Temperate grassland"]),
            new("The ford", ["wide and shallow", "a steep bank where many fall"]),
            new("What waits there", ["great cats", "river beasts", "only people"]),
            new("The omen", ["a white beast", "a year the herd turns back"]),
        ],
        influence: "Resource: Wild food & game (antelope and gazelle in Savanna, bison and wild cattle in Temperate grassland). Quest: the white beast has been seen, and several people want it for different reasons. Race: Catfolk.",
        resource: Resource.WildFoodAndGame, quest: "The white beast has been seen, and several people want it for different reasons.", race: Race.Catfolk);

    public static readonly WonderType FloweringDesert = new(
        "floweringDesert", "Flowering desert", WonderKind.Natural, WonderRarity.Rare,
        description: "Most years this basin is bare gravel. After the right rain it is covered for three weeks in flowers from edge to edge, and the air smells of honey. Then it is gravel again.",
        lore: "The desert remembers that it was a garden before the sorcerer-kings were displeased with it. News of a bloom travels faster than news of a war. Beekeepers cross two kingdoms to be there.",
        site: new() { Biomes = [Biome.HotDesert, Biome.ColdDesert], Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Biome Hot desert or Cold desert. Elevation Flat land or Lowland. One basin: it does not pass the hamlet.",
        variants:
        [
            new("The colours", ["purple", "yellow and white", "one colour only"]),
            new("How often", ["every third year", "once in a reign"]),
            new("The smell", ["honey", "bitter almond"]),
            new("Who comes", ["beekeepers", "perfumers", "painters"]),
        ],
        influence: "Resource: Stimulants & sugar (honey and beeswax), from the hives that are carried in for the bloom. Quest: the basin has bloomed out of season, in one colour it never had.",
        resource: Resource.StimulantsAndSugar, resourceVariant: "honey and beeswax", quest: "The basin has bloomed out of season, in one colour it never had.");

    public static readonly WonderType GrassRings = new(
        "grassRings", "Grass rings", WonderKind.Natural, WonderRarity.Uncommon,
        description: "The dry grassland is dotted to the horizon with bare round patches, each a few strides wide and ringed by taller grass. They are evenly spaced, like a pattern on cloth.",
        lore: "They are the footprints of spirits who dance at night, or the breath holes of a dragon under the plain. Herders will not sleep inside one. The learned argue about termites.",
        site: new() { Biomes = [Biome.ThornScrub, Biome.Savanna, Biome.TemperateGrassland], Elevations = [Elevation.FlatLand] },
        placement: "Biome Thorn scrub, Savanna or Temperate grassland. Elevation Flat land.",
        variants:
        [
            new("The patches", ["red earth", "white sand", "grey crust"]),
            new("Their width", ["three strides", "thirty"]),
            new("The spacing", ["even as a weave", "in lines"]),
            new("The tale", ["dancers", "a dragon's breath", "the hoof prints of a sky herd"]),
        ],
        influence: "Resource: Herbs (devil's claw), which grows in the tall ring and nowhere else on the plain. Quest: a new ring has opened in the middle of a village. Race: Noonfolk.",
        resource: Resource.Herbs, resourceVariant: "devil's claw", quest: "A new ring has opened in the middle of a village.", race: Race.Noonfolk);

    public static readonly WonderType MangroveTunnels = new(
        "mangroveTunnels", "Mangrove tunnels", WonderKind.Natural, WonderRarity.Uncommon,
        description: "Channels of still water wind under an arched roof of roots and branches, wide enough for one boat. Crabs climb the roots, and the tide turns the current twice a day. It is easy to be lost in an hour.",
        lore: "Those who live there know every turn and move the markers. Each channel ends at a place that is on no map. The tunnels were grown and not found.",
        site: new() { Biomes = [Biome.Mangrove] },
        placement: "Biome Mangrove.",
        variants:
        [
            new("The water", ["brown", "black", "clear"]),
            new("The markers", ["rags", "carved posts", "none that a stranger can read"]),
            new("Where a channel ends", ["a pool", "a shrine on stilts", "a wreck"]),
            new("What lives in the roof", ["crabs", "monkeys", "fireflies"]),
        ],
        influence: "Resource: Fish (crabs, lobsters and shrimp), trapped among the roots. Quest: one channel leads to a place that is on no map, and the markers to it have been moved. Race: Shoalfolk.",
        resource: Resource.Fish, resourceVariant: "crabs, lobsters and shrimp", quest: "One channel leads to a place that is on no map, and the markers to it have been moved.", race: Race.Shoalfolk);

    public static readonly WonderType BottleTreeStand = new(
        "bottleTreeStand", "Bottle-tree stand", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A dozen trees with trunks like great jars stand along a track on open land, bare of leaves for most of the year, with branches like roots in the air. Each holds water in its trunk.",
        lore: "The trees were planted upside down by a god in a temper. They were left standing when the land around them was cleared, since no axe is paid for wood like sponge. Travellers tap them in the dry season and leave a coin in the bark.",
        site: new() { Biomes = [Biome.Savanna, Biome.TropicalDryForest, Biome.ThornScrub], Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Biome Savanna, Tropical dry forest or Thorn scrub. Elevation Flat land or Lowland.",
        variants:
        [
            new("The count", ["five", "twenty"]),
            new("The trunks", ["grey", "red"]),
            new("The hollow one", ["a cistern", "a lock-up", "a shrine", "a grave"]),
            new("The custom", ["a coin in the bark", "a knot in a strip of bast"]),
        ],
        influence: "Resource: Orchard (baobab), for the fruit, the leaves and the water. Quest: the hollow tree holds something that was locked in and forgotten. Race: Catfolk.",
        resource: Resource.Orchard, resourceVariant: "baobab", quest: "The hollow tree holds something that was locked in and forgotten.", race: Race.Catfolk);

    public static readonly WonderType TermiteCity = new(
        "termiteCity", "Termite city", WonderKind.Natural, WonderRarity.Uncommon,
        description: "Thousands of earth towers taller than a rider stand over the plain, like the stones of a graveyard. All are turned edge-on to the noon sun.",
        lore: "It is a city, with a queen, and travellers ask leave to camp. The earth of a tower makes the best floors and ovens. The builders are held to have the right idea about the sun.",
        site: new() { Biomes = [Biome.Savanna, Biome.ThornScrub, Biome.TropicalDryForest], Elevations = [Elevation.FlatLand] },
        placement: "Biome Savanna, Thorn scrub or Tropical dry forest. Elevation Flat land.",
        variants:
        [
            new("The towers", ["red", "grey", "white"]),
            new("Their form", ["thin blades edge-on to the noon sun", "domes with chimneys"]),
            new("Their height", ["to the chest", "over a rider"]),
            new("The custom", ["asking leave to camp", "a yearly gift of grain"]),
        ],
        influence: "Resource: Clay (rammed earth and cob), the earth of old towers, which sets like stone. Quest: the towers of one quarter are empty, and something else has moved in.",
        resource: Resource.Clay, resourceVariant: "rammed earth and cob", quest: "The towers of one quarter are empty, and something else has moved in.");

    public static readonly WonderType SingingDunes = new(
        "singingDunes", "Singing dunes", WonderKind.Natural, WonderRarity.Rare,
        description: "A field of high dunes hums when the wind is right, and booms like a drum when sand slides down a face. The note is felt in the chest. It can last a quarter of an hour.",
        lore: "An army is buried under the dunes and still beats its drums. The hour of a coming storm is told from the pitch. To make the dune sing by sliding down it is a rite for the young.",
        site: new() { Biomes = [Biome.HotDesert, Biome.ColdDesert], Elevations = [Elevation.FlatLand, Elevation.Lowland], Bedrocks = [Bedrock.Clastic, Bedrock.Alluvium] },
        placement: "Biome Hot desert or Cold desert. Elevation Flat land or Lowland. Bedrock Clastic basin or Unconsolidated cover.",
        variants:
        [
            new("The voice", ["a hum", "a boom", "a note like a horn"]),
            new("The form", ["a row of ridges", "one dune with three sharp arms that never moves and that caravans steer by"]),
            new("At its foot", ["a spring pool with reeds", "nothing"]),
            new("Who is buried", ["an army", "a city with its bells"]),
        ],
        influence: "Ability: Attunement +1, in a county that tells the weather from the pitch of the sand. Quest: the dunes have begun to sing at night, with no wind. Race: Duskreaders.",
        abilities: [(Ability.Attunement, 1)], quest: "The dunes have begun to sing at night, with no wind.", race: Race.Duskreaders);

    public static readonly WonderType WhiteDunes = new(
        "whiteDunes", "White dunes", WonderKind.Natural, WonderRarity.Rare,
        description: "Dunes as white as snow and cool to the hand roll across a basin between dark hills. Under the moon they glow. Animals that live there have turned white too.",
        lore: "It is snow that fell once in the Ashen Years and stayed out of spite. A pale lizard from the dunes is kept as a charm against fever. Plasterers send carts for the sand.",
        site: new() { Bedrocks = [Bedrock.Clastic], Biomes = [Biome.HotDesert, Biome.ColdDesert, Biome.ThornScrub], Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Bedrock Clastic basin. Biome Hot desert, Cold desert or Thorn scrub. Elevation Flat land or Lowland.",
        variants:
        [
            new("The sand", ["snow white", "faintly rose"]),
            new("The white animals", ["a lizard", "a mouse", "a moth"]),
            new("Between the dunes", ["hard flats", "pools after rain"]),
            new("The tale", ["snow of the Ashen Years", "the ground bones of a giant"]),
        ],
        influence: "Resource: Stone (gypsum and alabaster), carted away for plaster. Quest: a buyer wants the white lizard alive, and pays too much for a charm.",
        resource: Resource.Stone, resourceVariant: "gypsum and alabaster", quest: "A buyer wants the white lizard alive, and pays too much for a charm.");

    public static readonly WonderType StoneRoses = new(
        "stoneRoses", "Stone roses", WonderKind.Natural, WonderRarity.Uncommon,
        description: "On the floor of a dry basin lie clusters of sand-coloured crystal in the shape of roses. The smallest is the size of a coin and the largest the size of a wheel.",
        lore: "They grow where a traveller died of thirst, one rose for each. They are carried as tokens between lovers who will be long apart. A rose that is watered crumbles in a week.",
        site: new() { Biomes = [Biome.HotDesert, Biome.ColdDesert], Bedrocks = [Bedrock.Clastic], Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Biome Hot desert or Cold desert. Bedrock Clastic basin. Elevation Flat land or Lowland.",
        variants:
        [
            new("The colour", ["sand", "rust red", "white"]),
            new("The size", ["a coin", "a wheel"]),
            new("Where they lie", ["on the surface", "a spade deep"]),
            new("What they mark", ["the dead of thirst", "the tears of a bride who waited"]),
        ],
        influence: "Wealth: the roses are gathered and sold along every road as tokens. Quest: a rose the size of a wheel was carried off, and the one who has it wants to be rid of it.",
        wealth: true, quest: "A rose the size of a wheel was carried off, and the one who has it wants to be rid of it.");

    public static readonly WonderType WalkingStones = new(
        "walkingStones", "Walking stones", WonderKind.Natural, WonderRarity.Rare,
        description: "On a dry bed of cracked clay lie heavy stones, each at the end of a long straight furrow that it has ploughed. Some tracks turn a corner. Nobody has seen a stone move.",
        lore: "The stones walk at night to a meeting. Pilgrims set a stone of their own and come back after a year to see how far it has gone. To carry one away is to be followed.",
        site: new() { Biomes = [Biome.ColdDesert, Biome.HotDesert], Elevations = [Elevation.FlatLand] },
        placement: "Biome Cold desert or Hot desert. Elevation Flat land.",
        variants:
        [
            new("The stones", ["the size of a loaf", "of a sheep"]),
            new("The tracks", ["straight", "with one corner", "in pairs side by side"]),
            new("Where they head", ["all one way", "towards one spot"]),
            new("The custom", ["a pilgrim's stone", "a wager on the fastest"]),
        ],
        influence: "Wealth: pilgrims come to set a stone and come back a year later, and both times they lodge in the nearest settlement. Quest: someone carried a stone away and is being followed.",
        wealth: true, quest: "Someone carried a stone away and is being followed.");

    public static readonly WonderType TarPits = new(
        "tarPits", "Tar pits", WonderKind.Natural, WonderRarity.Uncommon,
        description: "Black pools lie in the grass with a skin of dust and leaves, and bubbles rise through them slowly. Bones stand out of the tar: horns, tusks and the skulls of great cats.",
        lore: "The pit is patient and takes one beast, then the beast that comes to eat it. Shipwrights and roofers dig the tar. The largest bones are held to be dragons, and some are sold as such.",
        site: new() { Bedrocks = [Bedrock.Clastic], Elevations = [Elevation.FlatLand, Elevation.Lowland], NotBiomes = [Biome.IceAndSnow] },
        placement: "Bedrock Clastic basin. Elevation Flat land or Lowland. Any land biome but Ice & snow.",
        variants:
        [
            new("The pools", ["one large", "a dozen small"]),
            new("The bones", ["horns", "tusks", "the skulls of great cats", "a bird with a wing longer than a boat"]),
            new("The skin", ["dust and leaves", "water that looks fit to drink"]),
            new("Who digs", ["shipwrights", "roofers", "torch makers"]),
        ],
        influence: "Resource: Fuel (oil and naphtha seeps). Quest: a skull from the pit was sold as a dragon's, and the buyer wants the rest of the beast.",
        resource: Resource.Fuel, resourceVariant: "oil and naphtha seeps", quest: "A skull from the pit was sold as a dragon's, and the buyer wants the rest of the beast.");

    public static readonly WonderType WindShips = new(
        "windShips", "Wind ships", WonderKind.Natural, WonderRarity.Uncommon,
        description: "Long ridges of pale rock, all pointing the same way, stand on the desert floor like the hulls of a fleet turned keel up. The wind has cut them and still blows down the lanes between.",
        lore: "A fleet sailed here when this was sea and was caught by the drying. At night the wind in the lanes sounds like speech. Guides will not camp between two hulls.",
        site: new() { Biomes = [Biome.HotDesert, Biome.ColdDesert], Elevations = [Elevation.FlatLand], Bedrocks = [Bedrock.Clastic, Bedrock.Alluvium] },
        placement: "Biome Hot desert or Cold desert. Elevation Flat land. Bedrock Clastic basin or Unconsolidated cover.",
        variants:
        [
            new("The hulls", ["a dozen", "a hundred"]),
            new("The rock", ["pale", "yellow", "red"]),
            new("What the wind says", ["speech", "singing", "orders called from ship to ship"]),
            new("The fleet", ["of traders", "of a king who sailed against the sun"]),
        ],
        influence: "Resource: Salt (lake and playa salt), from the old sea bed that lies bare in the lanes. Quest: one hull is not rock.",
        resource: Resource.Salt, resourceVariant: "lake and playa salt", quest: "One hull is not rock.");

    public static readonly WonderType SkyCrater = new(
        "skyCrater", "Sky crater", WonderKind.Natural, WonderRarity.Rare,
        description: "A round bowl half a mile wide and deep as a tower lies in flat ground, with a raised rim of broken rock. Its floor is level. Lumps of heavy iron lie in the land around it.",
        lore: "A star fell here, and smiths have worked its iron ever since. Blades of it never rust. The star was sent and not dropped.",
        site: new() { Biomes = [Biome.HotDesert, Biome.ColdDesert, Biome.ThornScrub, Biome.ColdSteppe, Biome.Tundra], Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Biome Hot desert, Cold desert, Thorn scrub, Cold steppe or Tundra: dry or cold land keeps the shape. Elevation Flat land or Lowland. The bowl is told, not cut: the height map is not changed.",
        variants:
        [
            new("The floor", ["dry and level", "a round pool", "a grove where nothing else grows for miles"]),
            new("The rim", ["sharp", "worn to a low ring"]),
            new("The iron", ["lumps in the fields", "one mass that no team can move"]),
            new("The tale", ["a star that fell", "a star that was sent"]),
        ],
        influence: "Resource: Iron ore, as sky iron that needs no smelting; where the Supernatural power is above zero, Arcane materials (star metal). Quest: the largest piece of the star was never found.",
        arcaneVariant: "star metal", resource: Resource.IronOre, quest: "The largest piece of the star was never found.");

    public static readonly WonderType GlassField = new(
        "glassField", "Glass field", WonderKind.Natural, WonderRarity.Rare,
        description: "The gravel of a plain is mixed with drops, rods and buttons of glass, smooth as if poured. They ring when struck together.",
        lore: "They are the tears of the sky from the night the star fell. Jewellers of the Old Realms set them in gold. A drop worn at the throat turns a lie back on the liar.",
        site: new() { Biomes = [Biome.HotDesert, Biome.ColdDesert, Biome.ThornScrub, Biome.ColdSteppe, Biome.Savanna, Biome.TemperateGrassland], Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Biome Hot desert, Cold desert, Thorn scrub, Cold steppe, Savanna or Temperate grassland. Elevation Flat land or Lowland.",
        variants:
        [
            new("The glass", ["black", "bottle green", "yellow"]),
            new("The shapes", ["drops", "rods", "buttons with a rim"]),
            new("How it lies", ["thin over the whole plain", "thick in one streak"]),
            new("What it does when worn", ["turns a lie back", "keeps off lightning"]),
        ],
        influence: "Wealth: the pieces are gathered after every rain and sold to jewellers. Quest: a drop with something inside it has turned up.",
        wealth: true, quest: "A drop with something inside it has turned up.");

    public static readonly WonderType SaltGlacier = new(
        "saltGlacier", "Salt glacier", WonderKind.Natural, WonderRarity.Rare,
        description: "A tongue of grey and white salt comes out of a mountain side and runs down the valley like ice, banded and cracked. It moves a hand's breadth after each rain.",
        lore: "The mountain is being emptied by something that pushes from below. Salt cutters work the foot and leave the head alone. It speeds up before an earthquake.",
        site: new() { Bedrocks = [Bedrock.Clastic], BesideBedrock = Bedrock.FoldBelt, Elevations = [Elevation.Hills, Elevation.Mountains], Biomes = [Biome.HotDesert, Biome.ColdDesert] },
        placement: "Bedrock Clastic basin, in a county that borders a county on Fold belt. Elevation Hills or Mountains. Biome Hot desert or Cold desert.",
        variants:
        [
            new("The bands", ["grey and white", "rose and rust"]),
            new("Its length", ["a bowshot", "a mile"]),
            new("When it moves", ["after rain", "before the ground shakes"]),
            new("Why the head is left alone", ["a rule of the cutters", "a thing seen there"]),
        ],
        influence: "Resource: Salt (rock salt), cut at the foot. Quest: the glacier has pushed something out at its head. Race: Brinefolk.",
        resource: Resource.Salt, resourceVariant: "rock salt", quest: "The glacier has pushed something out at its head.", race: Race.Brinefolk);

    public static readonly WonderType FogShore = new(
        "fogShore", "Fog shore", WonderKind.Natural, WonderRarity.Rare,
        description: "High dunes run straight into a cold sea. Every morning fog rolls in over them and is gone by noon, and beetles stand on the crests to drink from it. Wrecks lie half buried on the beach.",
        lore: "It never rains, and yet things live. Sailors call the shore the gate of bones. A desert that touches the sea is a desert that has been insulted.",
        site: new() { Coastal = true, Biomes = [Biome.HotDesert, Biome.ColdDesert], Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "A coastal hamlet. Biome Hot desert or Cold desert. Elevation Flat land or Lowland.",
        variants:
        [
            new("The dunes", ["red", "yellow"]),
            new("The wrecks", ["ribs of ships", "the bones of whales"]),
            new("What drinks the fog", ["beetles", "grey plants that are older than the kingdom"]),
            new("The fog", ["every morning", "in one season"]),
        ],
        influence: "Resource: Fish (sardine and anchovy), which the cold sea off this shore holds in shoals. Quest: one wreck on the beach was not there last year, and it is very old.",
        resource: Resource.Fish, resourceVariant: "sardine and anchovy", quest: "One wreck on the beach was not there last year, and it is very old.");

    public static readonly WonderType GlacierSnout = new(
        "glacierSnout", "Glacier snout", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A river of ice comes down between mountains and ends here in a wall, split by blue cracks, from which towers of ice fall with a sound like thunder. It groans at night.",
        lore: "It is a slow beast, and it is counted as alive. Its cracks are read as others read tracks. What it took a hundred years ago it gives back at its foot, and people come to look for their dead.",
        site: new() { Elevations = [Elevation.Mountains], Biomes = [Biome.IceAndSnow, Biome.Tundra] },
        placement: "Elevation Mountains. Biome Ice & snow or Tundra. The wonder is the end of the ice in one valley, not the ice above it.",
        variants:
        [
            new("Where it ends", ["on a plain of grey gravel", "in the sea", "in a coastal hamlet"]),
            new("The ice", ["clean blue", "striped with dirt"]),
            new("Its voice", ["groans at night", "cracks like a whip"]),
            new("What it gives back", ["the dead", "their goods", "trees from a wood nobody knew"]),
        ],
        influence: "Resource: Crystal (rock crystal), from the clefts that the ice lays bare as it draws back. Quest: the ice has given back someone who should not have been in it.",
        resource: Resource.Crystal, resourceVariant: "rock crystal", quest: "The ice has given back someone who should not have been in it.");

    public static readonly WonderType IcebergBay = new(
        "icebergBay", "Iceberg bay", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A bay is packed with icebergs, white, blue and striped with dirt, that have grounded and cannot leave. They roll over without warning. Seals lie on the low ones.",
        lore: "It is a graveyard of ice, and each berg has come to die where its kin did. Hunters call from berg to berg and never raise their voice. A black berg is a bad year.",
        site: new() { Coastal = true, Harbour = true, Biomes = [Biome.IceAndSnow, Biome.Tundra] },
        placement: "A coastal hamlet at a `harbour`. Biome Ice & snow or Tundra.",
        variants:
        [
            new("The bergs", ["white", "blue", "striped with dirt"]),
            new("What lies on them", ["seals", "walrus", "white bears"]),
            new("The omen", ["a black berg", "a berg with something frozen in it"]),
            new("The rule of the hunters", ["no raised voice", "no iron on the ice"]),
        ],
        influence: "Resource: Furs & ivory (seals), hunted from berg to berg. Quest: a berg has grounded with a ship frozen in it. Race: Hoarkin.",
        resource: Resource.FursAndIvory, resourceVariant: "seals", quest: "A berg has grounded with a ship frozen in it.", race: Race.Hoarkin);

    public static readonly WonderType IceHills = new(
        "iceHills", "Ice hills", WonderKind.Natural, WonderRarity.Uncommon,
        description: "Round hills stand alone on a flat frozen plain, some as high as a tower, each with a cracked top. One has fallen in and holds a round pool.",
        lore: "Each hill is a sleeper who turned over. Herders bury their dead in the lee of one. A hill that cracks open lets its sleeper out.",
        site: new() { Biomes = [Biome.Tundra], Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Biome Tundra. Elevation Flat land or Lowland.",
        variants:
        [
            new("The count", ["three", "twenty"]),
            new("The height", ["a house", "a tower"]),
            new("The one that fell in", ["a round pool", "a pit of clear ice"]),
            new("What is in the lee", ["graves", "a hunters' camp", "a ring of antlers"]),
        ],
        influence: "Resource: Wild food & game (caribou), since the hills are the only heights from which the herds are seen in time. Quest: a hill has cracked open, and what was under it is gone. Race: Hearthbloods.",
        resource: Resource.WildFoodAndGame, resourceVariant: "caribou", quest: "A hill has cracked open, and what was under it is gone.", race: Race.Hearthbloods);

    public static readonly WonderType RingedGround = new(
        "ringedGround", "Ringed ground", WonderKind.Natural, WonderRarity.Uncommon,
        description: "The ground is laid out in rings and many-sided cells of stones, each a few strides wide, with fine earth in the middle. The pattern runs as far as one can see.",
        lore: "It is the plan of a city that the first people marked out and did not build. Herders step from ring to ring and not on the lines. The ground sorts itself, as a careful person does.",
        site: new() { Biomes = [Biome.Tundra, Biome.IceAndSnow], Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Biome Tundra or Ice & snow. Elevation Flat land or Lowland.",
        variants:
        [
            new("The pattern", ["rings", "many-sided cells", "stripes down a slope"]),
            new("The width", ["a stride", "ten"]),
            new("The stones", ["fist-sized", "boulders"]),
            new("The tale", ["the plan of a city", "a net that was cast over the land"]),
        ],
        influence: "Resource: Stone (field stone and boulders), sorted by the frost and ready to be carried off. Quest: in one place the rings are laid by hands, and they spell something.",
        resource: Resource.Stone, resourceVariant: "field stone and boulders", quest: "In one place the rings are laid by hands, and they spell something.");

    public static readonly WonderType ThawPit = new(
        "thawPit", "Thaw pit", WonderKind.Natural, WonderRarity.Rare,
        description: "A raw gash has opened in the forest, with walls of frozen mud and ice that fall in each summer. Tusks, horns and whole trunks of trees stick out of the wall. It booms when a piece goes.",
        lore: "It is a mouth, and it is growing. Ivory diggers work the bottom between falls. The ground is giving back what the Dawn lent it.",
        site: new() { Biomes = [Biome.BorealForest, Biome.Tundra], Elevations = [Elevation.Lowland, Elevation.Hills] },
        placement: "Biome Boreal forest or Tundra. Elevation Lowland or Hills.",
        variants:
        [
            new("The length", ["a bowshot", "a mile"]),
            new("What sticks out", ["tusks", "horns", "the trunks of a wood that does not grow here"]),
            new("Its voice", ["a boom", "a long hiss"]),
            new("How fast it grows", ["a stride a year", "a house a year"]),
        ],
        influence: "Resource: Furs & ivory, as old tusks dug from the wall; no variant of the list is old ivory. Quest: the wall has shown something that is not a beast.",
        resource: Resource.FursAndIvory, quest: "The wall has shown something that is not a beast.");

    public static readonly WonderType FrozenFalls = new(
        "frozenFalls", "Frozen falls", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A waterfall stands still for most of the year, as a wall of blue-white pillars, and one can walk behind it. In the thaw it breaks in a day with a noise heard down the valley.",
        lore: "The fall is a hall with doors that open once a year. Something left behind it in autumn is safe till spring. Bets are laid on the day it breaks.",
        site: new() { RiverAtLeast = AnyRiver, Elevations = [Elevation.Hills, Elevation.Mountains], Biomes = [Biome.BorealForest, Biome.Tundra, Biome.IceAndSnow] },
        placement: "A `river` in a Hills or Mountains county. Biome Boreal forest, Tundra or Ice & snow.",
        variants:
        [
            new("How long it stands", ["five months", "eight"]),
            new("The ice", ["blue-white", "green"]),
            new("Behind it", ["a dry hall", "a cave that goes on"]),
            new("The custom", ["bets on the day it breaks", "a fair on the ice below"]),
        ],
        influence: "Wealth: the nearest settlement stores its goods behind the ice all winter, safe from thieves and from rot, and holds the fair of the breaking. Quest: something was left behind the fall in autumn, and the fall has not broken this year.",
        wealth: true, quest: "Something was left behind the fall in autumn, and the fall has not broken this year.");

    public static readonly WonderType BlueIceField = new(
        "blueIceField", "Blue ice field", WonderKind.Natural, WonderRarity.Rare,
        description: "A plain of bare ice, swept clean of snow by the wind, is as blue and clear as glass and rippled like water. Dark stones lie on it that fell from the sky and were carried here.",
        lore: "One can look down into it and see things. Sky stones are gathered on it as nowhere else. It is crossed only in pairs.",
        site: new() { Biomes = [Biome.IceAndSnow], Elevations = [Elevation.FlatLand, Elevation.Lowland], BesideElevations = [Elevation.Mountains] },
        placement: "Biome Ice & snow. Elevation Flat land or Lowland, in a county that borders a Mountains county.",
        variants:
        [
            new("The surface", ["rippled", "smooth as a floor"]),
            new("What lies on it", ["dark sky stones", "nothing at all"]),
            new("What is seen below", ["fish", "a boat", "a figure"]),
            new("The rule", ["cross in pairs", "never look down"]),
        ],
        influence: "Ability: Insight +1, in a county that crosses it and has learned to look hard at what it sees. Quest: a figure in the ice is in a different place each winter. Race: Hoarkin.",
        abilities: [(Ability.Insight, 1)], quest: "A figure in the ice is in a different place each winter.", race: Race.Hoarkin);

    public static readonly WonderType WarmValley = new(
        "warmValley", "Warm valley", WonderKind.Natural, WonderRarity.Rare,
        description: "In the middle of ice and bare rock lies a valley that is green: hot springs keep the ground open, moss and small trees grow, and steam stands over it in the cold. Birds winter there.",
        lore: "It is a piece of summer that was left behind for safe keeping. Feuds are set aside inside it. Exiles of the Old Realms lived out their lives there.",
        site: new() { Biomes = [Biome.IceAndSnow, Biome.Tundra], Elevations = [Elevation.Mountains, Elevation.Hills], Bedrocks = [Bedrock.Volcanic] },
        placement: "Biome Ice & snow or Tundra. Elevation Mountains or Hills. Bedrock Volcanic arc.",
        variants:
        [
            new("The green", ["moss and birch", "grass and willow"]),
            new("The water", ["pools one can bathe in", "a warm stream"]),
            new("Who winters there", ["birds", "deer", "people who should not be found"]),
            new("What the exiles left", ["walls", "graves", "a garden gone wild"]),
        ],
        influence: "Ability: Endurance +1, in a county that winters its weak in the warm. Resource: Herbs (angelica), which grows here far north of its land. Race: Hearthbloods.",
        abilities: [(Ability.Endurance, 1)], resource: Resource.Herbs, resourceVariant: "angelica", race: Race.Hearthbloods);

    public static readonly WonderType StormLake = new(
        "stormLake", "Storm lake", WonderKind.Natural, WonderRarity.Rare,
        description: "Over a lake at the foot of the hills, lightning plays on most nights of the year for hours on end, without rain and almost without sound. Travellers steer by it from a day away.",
        lore: "It is a lighthouse that nobody built. Two sky spirits hold a quarrel there that neither can win. The fishers of the lake are not afraid of it and are thought odd for that.",
        site: new() { Lake = true, Elevations = [Elevation.Lowland, Elevation.FlatLand], BesideElevations = [Elevation.Hills, Elevation.Mountains], Biomes = [Biome.TropicalRainForest, Biome.TropicalDryForest, Biome.Savanna] },
        placement: "A `lake`, in a Lowland or Flat land county that borders a Hills or Mountains county. Biome Tropical rain forest, Tropical dry forest or Savanna.",
        variants:
        [
            new("The lightning", ["white", "violet", "orange"]),
            new("Its sound", ["none", "a far mutter"]),
            new("Its nights", ["most of the year", "one season"]),
            new("The quarrel", ["two spirits", "a spirit and its own reflection"]),
        ],
        influence: "Wealth: the boats of the nearest settlement fish and carry all night by its light. Quest: the lightning stopped for one night, and something happened in the dark.",
        wealth: true, quest: "The lightning stopped for one night, and something happened in the dark.");

    public static readonly WonderType LightsRidge = new(
        "lightsRidge", "Lights ridge", WonderKind.Natural, WonderRarity.Uncommon,
        description: "From a bare ridge in the far cold the winter sky is seen from rim to rim. On most clear nights curtains of light move across it, and the snow takes their colour.",
        lore: "The lights are the dead at play, or the shields of a host. People whistle to bring them closer and tell their children not to. Some sleep through them and dream them.",
        site: new() { Biomes = [Biome.Tundra, Biome.IceAndSnow, Biome.BorealForest], Elevations = [Elevation.Hills, Elevation.Mountains] },
        placement: "Biome Tundra, Ice & snow or Boreal forest. Elevation Hills or Mountains.",
        variants:
        [
            new("The lights", ["green", "red", "violet"]),
            new("Their sound", ["none", "a faint hiss"]),
            new("The custom", ["whistling them closer", "covering the head"]),
            new("What they are", ["the dead at play", "the shields of a host"]),
        ],
        influence: "Ability: Attunement +1, in a county that reads the coming cold from the colour of the lights. Quest: the lights came down to the ridge once, and left a mark.",
        abilities: [(Ability.Attunement, 1)], quest: "The lights came down to the ridge once, and left a mark.");

    public static readonly WonderType RollCloudCoast = new(
        "rollCloudCoast", "Roll-cloud coast", WonderKind.Natural, WonderRarity.Rare,
        description: "In one season, at dawn, a single tube of cloud that reaches from horizon to horizon rolls in from the sea, low over the plain. A gust and a chill come with it. Then a second follows, and a third.",
        lore: "It is the bow wave of the day. Birds ride it, and so do the bold, in tales. A morning without it in its season is a morning to stay home.",
        site: new() { Coastal = true, Elevations = [Elevation.FlatLand], Biomes = [Biome.Savanna, Biome.ThornScrub] },
        placement: "A coastal hamlet of a Flat land county. Biome Savanna or Thorn scrub.",
        variants:
        [
            new("The season", ["the end of the dry months", "the start"]),
            new("The count", ["one tube", "a train of seven"]),
            new("What comes with it", ["a gust and a chill", "a heavy dew"]),
            new("Who rides it", ["birds", "a hero of the district"]),
        ],
        influence: "Resource: Grain (sorghum), grown on the dew that the cloud leaves on a dry coast. Quest: the cloud brought something in from the sea and set it down on the plain. Race: Noonfolk.",
        resource: Resource.Grain, resourceVariant: "sorghum", quest: "The cloud brought something in from the sea and set it down on the plain.", race: Race.Noonfolk);

    public static readonly WonderType SpectreRidge = new(
        "spectreRidge", "Spectre ridge", WonderKind.Natural, WonderRarity.Uncommon,
        description: "On a ridge above a valley that fills with mist, a walker with the sun at his back sees a giant figure on the cloud below, with a ring of colours around its head. It moves when he moves.",
        lore: "It is the mountain's watchman, or the walker's own soul shown to him. To see it three times is to die on the mountain. Hermits build near such ridges.",
        site: new() { Elevations = [Elevation.Mountains, Elevation.Hills], Biomes = [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest, Biome.TropicalDryForest, Biome.TropicalRainForest], Relief = WonderRelief.Summit },
        placement: "Elevation Mountains or Hills. Biome a forest. A hamlet higher than its neighbours by the height map.",
        variants:
        [
            new("The figure", ["one", "a pair"]),
            new("The ring", ["of all colours", "white"]),
            new("Its season", ["autumn mornings", "after every rain"]),
            new("What it is", ["a watchman", "the walker's own soul"]),
        ],
        influence: "Ability: Insight +1, in a county whose people have each seen themselves from outside. Quest: someone has seen the figure three times and is still alive.",
        abilities: [(Ability.Insight, 1)], quest: "Someone has seen the figure three times and is still alive.");

    public static readonly WonderType BoomingShore = new(
        "boomingShore", "Booming shore", WonderKind.Natural, WonderRarity.Uncommon,
        description: "On calm days a boom like a distant drum rolls in over the water, with nothing to be seen. It comes in twos and threes. The shutters of the shore villages rattle.",
        lore: "It is a war that goes on beyond the horizon. Fishers count the booms and stay in after three. Nobody has found the place they come from.",
        site: new() { Coastal = true, Or = new() { Lake = true } },
        placement: "A coastal hamlet, or a hamlet with a `lake`. Any land biome.",
        variants:
        [
            new("The booms", ["in twos", "in threes", "one alone"]),
            new("Their days", ["calm ones", "the day before a storm"]),
            new("What they are", ["a war beyond the horizon", "a giant's door"]),
            new("The rule", ["stay in after three", "put out at once"]),
        ],
        influence: "Ability: Attunement +1, in a county that has learned which booms mean weather. Quest: find the place the booms come from.",
        abilities: [(Ability.Attunement, 1)], quest: "Find the place the booms come from.");

    public static readonly WonderType WindGate = new(
        "windGate", "Wind gate", WonderKind.Natural, WonderRarity.Uncommon,
        description: "In a gap between two mountains the wind never stops. Trees grow flat along the ground, stones are polished on one side, and the gap howls on one note that is heard in the valley.",
        lore: "Two lands breathe through it. Travellers tie themselves to their mules. Mills of the Old Realms stood here, and their stones still lie in the grass.",
        site: new() { Elevations = [Elevation.Mountains], Relief = WonderRelief.Pass },
        placement: "Elevation Mountains. A hamlet lower than its neighbours on two opposite sides by the height map. Any land biome.",
        variants:
        [
            new("The note", ["a howl", "a hum", "a chord of two"]),
            new("What the wind has done", ["trees flat on the ground", "stones polished on one side", "a hollow worn like a bowl"]),
            new("The mills", ["ruins", "one that still turns"]),
            new("The custom", ["travellers tied to their mules", "a toll paid to the wind"]),
        ],
        influence: "Wealth: the mills of the gap turn every day of the year, and the whole county brings its grain to the nearest settlement. Quest: the wind has stopped.",
        wealth: true, quest: "The wind has stopped.");

    public static readonly WonderType GeyserBasin = new(
        "geyserBasin", "Geyser basin", WonderKind.Natural, WonderRarity.Rare,
        description: "A valley of white crust smokes from a hundred holes. Every hour or so one of them throws a column of boiling water as high as a tower and holds it there, and then it sinks back. Pools between them are too hot to touch.",
        lore: "The ground here has a pulse, and the hours of the great spout are kept like the hours of a temple. A giant sleeps on his back under it and snores. Bathers use the cooler pools and lose one of their number now and then.",
        site: new() { Bedrocks = [Bedrock.Volcanic], Elevations = [Elevation.Hills, Elevation.Mountains], Coastal = false },
        placement: "Bedrock Volcanic arc. Elevation Hills or Mountains. Not a coastal hamlet. Any land biome.",
        variants:
        [
            new("The great spout", ["every hour", "twice a day", "when it likes"]),
            new("The crust", ["white", "rust and yellow"]),
            new("The spouts", ["one", "a dozen that answer each other"]),
            new("Who keeps the hours", ["a temple", "a family with a bell"]),
        ],
        influence: "Wealth: bathers and the curious come all year and lodge in the nearest settlement. Quest: the great spout has missed its hour for the first time.",
        wealth: true, quest: "The great spout has missed its hour for the first time.");

    public static readonly WonderType PaintedSprings = new(
        "paintedSprings", "Painted springs", WonderKind.Natural, WonderRarity.Rare,
        description: "A hot pool as wide as a field is deep blue in the middle and ringed in green, yellow and orange, with a rust-red rim. Steam drifts over it and takes the colours.",
        lore: "It is an eye that looks up, and people cover their heads to pass. Dyers have tried for ages to take the colours home. A coin thrown in is seen for a long time on the way down.",
        site: new() { Bedrocks = [Bedrock.Volcanic], Elevations = [Elevation.Hills, Elevation.Mountains], Coastal = false },
        placement: "Bedrock Volcanic arc. Elevation Hills or Mountains. Not a coastal hamlet. Any land biome.",
        variants:
        [
            new("The rings", ["blue to orange", "green to black"]),
            new("The width", ["a room", "a field"]),
            new("The steam", ["thin", "a wall that hides the far side"]),
            new("The custom", ["a covered head", "a coin for a question"]),
        ],
        influence: "Resource: Gold (epithermal and hot-spring gold-silver), in the crust that the hot water lays down. Quest: something at the bottom of the pool looks back.",
        resource: Resource.Gold, resourceVariant: "epithermal and hot-spring gold-silver", quest: "Something at the bottom of the pool looks back.");

    public static readonly WonderType MudCauldrons = new(
        "mudCauldrons", "Mud cauldrons", WonderKind.Natural, WonderRarity.Uncommon,
        description: "Mud boils in pits and builds small cones that spit. The air smells of rotten eggs, and the ground is warm and sounds hollow.",
        lore: "Something below is cooking, and nobody is invited. The mud is carried away for the skin and for pots. Cattle that stray in are not fetched out.",
        site: new() { Bedrocks = [Bedrock.Volcanic, Bedrock.Clastic] },
        placement: "Bedrock Volcanic arc or Clastic basin. Any elevation but Ocean. Any land biome.",
        variants:
        [
            new("The mud", ["grey", "red", "black"]),
            new("The pits", ["one great cauldron", "a field of small cones"]),
            new("The sound", ["a slow plop", "a rattle like a kettle"]),
            new("What the mud is for", ["the skin", "pots", "the walls of ovens"]),
        ],
        influence: "Ability: Beauty +1, in a county that has always put the mud on its skin. Quest: a cone has spat out something made of metal.",
        abilities: [(Ability.Beauty, 1)], quest: "A cone has spat out something made of metal.");

    public static readonly WonderType SmokingGround = new(
        "smokingGround", "Smoking ground", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A slope of yellow and white crust hisses with jets of steam, and crystals of sulphur grow around each vent. Nothing lives on it. By night some vents burn with a blue flame.",
        lore: "The mountain is breathing out. Sulphur cutters work it with wet cloths over their faces and do not grow old. The blue fire is the only fire that is cold.",
        site: new() { Biomes = [Biome.Volcano], Or = new() { Bedrocks = [Bedrock.Volcanic], Elevations = [Elevation.Mountains] } },
        placement: "The biome Volcano; or bedrock Volcanic arc in a Mountains county.",
        variants:
        [
            new("The crust", ["yellow", "white", "orange"]),
            new("The vents", ["hissing", "whistling on one note"]),
            new("By night", ["blue flames", "a red glow in the cracks"]),
            new("The cutters", ["a guild", "convicts"]),
        ],
        influence: "Resource: Reagents (sulphur). Ability: Endurance −1, in a county that breathes what the mountain breathes out.",
        resource: Resource.Reagents, resourceVariant: "sulphur", abilities: [(Ability.Endurance, -1)]);

    public static readonly WonderType FireCrater = new(
        "fireCrater", "Fire crater", WonderKind.Natural, WonderRarity.Rare,
        description: "In the crater of a volcano lies a pit of molten rock, black-skinned and cracked with orange, that heaves and throws up fountains. At night its glow on the cloud is seen across the kingdom.",
        lore: "It is the open forge of the smith who lives below. Smiths go to look at it once in a life and do not speak of it. What is thrown in is forged again somewhere else.",
        site: new() { Biomes = [Biome.Volcano] },
        placement: "The biome Volcano.",
        variants:
        [
            new("The surface", ["a black skin with orange cracks", "open fire"]),
            new("Its level", ["steady", "rising and sinking like a tide"]),
            new("The glow", ["every night", "only before bad years"]),
            new("What is thrown in", ["broken blades", "the oath rings of the dead"]),
        ],
        influence: "Ability: Dexterity +1, in a county whose smiths have each stood at the forge below and try to work as it does. Quest: a thing that was thrown in has turned up, forged anew, in a far place.",
        abilities: [(Ability.Dexterity, 1)], quest: "A thing that was thrown in has turned up, forged anew, in a far place.");

    public static readonly WonderType VolcanosThroat = new(
        "volcanosThroat", "Volcano's throat", WonderKind.Natural, WonderRarity.Rare,
        description: "A tower of dark fluted rock stands straight up out of open country, hundreds of metres high, with sides like a bundle of pillars. Low walls of the same rock run out from it across the plain like spokes.",
        lore: "A great bear clawed its sides to reach those who sheltered on top. Others say it is the stump of a tree that held up the sky. Every people around it claims it, and so nobody builds there.",
        site: new() { Bedrocks = [Bedrock.Volcanic, Bedrock.Basalt], Elevations = [Elevation.FlatLand, Elevation.Lowland, Elevation.Hills], Biomes = [Biome.TemperateGrassland, Biome.ColdSteppe, Biome.HotDesert, Biome.ColdDesert, Biome.ThornScrub, Biome.Savanna] },
        placement: "Bedrock Volcanic arc or Flood basalt. Elevation Flat land, Lowland or Hills. Biome Temperate grassland, Cold steppe, Hot desert, Cold desert, Thorn scrub or Savanna. The tower is told, not cut: the height map is not changed.",
        variants:
        [
            new("The rock", ["black", "grey", "rust"]),
            new("The top", ["flat with grass", "a point nobody has stood on"]),
            new("The spokes", ["three", "a dozen"]),
            new("The tale", ["the claws of a bear", "the stump of the sky tree"]),
        ],
        influence: "Resource: Stone (millstone and quern stone), split from the spokes, which grind without grit. Quest: there is something on the flat top, and no way up.",
        resource: Resource.Stone, resourceVariant: "millstone and quern stone", quest: "There is something on the flat top, and no way up.");

    public static readonly WonderType GlassFlow = new(
        "glassFlow", "Glass flow", WonderKind.Natural, WonderRarity.Rare,
        description: "A tongue of black glass lies on a mountain side, broken into blocks with edges that cut a boot. It shines in the sun like water.",
        lore: "The first knives were made here, and peoples who agree on nothing have a truce at the quarry. A mirror of this glass shows the one who looks as he will be. Surgeons of the Old Realms would use no other blade.",
        site: new() { Biomes = [Biome.Volcano], Or = new() { Bedrocks = [Bedrock.Volcanic], Elevations = [Elevation.Mountains, Elevation.Hills] } },
        placement: "The biome Volcano; or bedrock Volcanic arc in a Mountains or Hills county.",
        variants:
        [
            new("The glass", ["pure black", "streaked with red", "with a sheen of many colours"]),
            new("The blocks", ["the size of a fist", "of a house"]),
            new("The truce", ["kept by all", "broken once and remembered"]),
            new("What a mirror of it shows", ["the looker as he will be", "as others see him"]),
        ],
        influence: "Resource: Stone (obsidian). Quest: a mirror cut from the flow showed someone a thing he now needs to prevent.",
        resource: Resource.Stone, resourceVariant: "obsidian", quest: "A mirror cut from the flow showed someone a thing he now needs to prevent.");

    public static readonly WonderType EverburningVents = new(
        "everburningVents", "Everburning vents", WonderKind.Natural, WonderRarity.Rare,
        description: "Flames stand out of cracks in a bare hillside, a dozen of them, knee high, by day and night and in the rain. They have burned for longer than anyone knows.",
        lore: "A beast was killed here and still breathes fire under the rock. A fire is carried from the vents to light every new hearth of the land around. Sailors once steered by them.",
        site: new() { Bedrocks = [Bedrock.Clastic, Bedrock.Ophiolite, Bedrock.FoldBelt], Elevations = [Elevation.Hills] },
        placement: "Bedrock Clastic basin, Ophiolite or Fold belt. Elevation Hills. Any land biome.",
        variants:
        [
            new("The flames", ["three", "a dozen"]),
            new("Their colour", ["yellow", "blue"]),
            new("Their keepers", ["a shrine", "a family", "nobody"]),
            new("The custom", ["fire for every new hearth", "for every funeral"]),
        ],
        influence: "Wealth: nobody of the land around lights a new hearth without fire from the vents, and the keepers in the nearest settlement are paid for it. Quest: one flame has gone out, and the hearths lit from it are failing.",
        wealth: true, quest: "One flame has gone out, and the hearths lit from it are failing.");

    public static readonly WonderType SmoulderingHill = new(
        "smoulderingHill", "Smouldering hill", WonderKind.Natural, WonderRarity.Uncommon,
        description: "A hill smokes from cracks, the ground is hot, and the trees on it are dead and white. The fire below moves a stride or two in a year, and a trail of baked red earth marks where it has been.",
        lore: "A miner's lamp lit it in the time of the Old Realms, or lightning in the Dawn. It is used to date things: before or after the fire passed the ford. Miners count the lost coal and grieve.",
        site: new() { Bedrocks = [Bedrock.Clastic], Elevations = [Elevation.Lowland, Elevation.Hills] },
        placement: "Bedrock Clastic basin. Elevation Lowland or Hills. Any land biome.",
        variants:
        [
            new("The smoke", ["thin and grey", "yellow and choking"]),
            new("The trail", ["baked red earth", "a line of dead white trees"]),
            new("What lit it", ["a lamp", "lightning"]),
            new("Where it is heading", ["towards a village", "a wood", "the river"]),
        ],
        influence: "Resource: Fuel (coal), from the seam ahead of the fire, which is dug in a race with it. Quest: the fire is a few years from something that must not burn.",
        resource: Resource.Fuel, resourceVariant: "coal", quest: "The fire is a few years from something that must not burn.");

    public static readonly WonderType StoneRing = new(
        "stoneRing", "Stone ring", WonderKind.Ancient, WonderRarity.Uncommon,
        description: "A ring of rough standing stones, each taller than a person, stands on open ground inside a low bank and ditch. Two stones frame the sunrise on one day of the year. Some have fallen.",
        lore: "The first peoples raised it in the Dawn to keep the year. Later peoples have each claimed it: as a court, a dancing floor, a place of oaths. It is unlucky to count the stones, and nobody gets the same number twice.",
        site: new() { Biomes = [Biome.TemperateGrassland, Biome.ColdSteppe, Biome.Tundra, Biome.WoodlandAndShrubland, Biome.Savanna], Elevations = [Elevation.FlatLand, Elevation.Lowland, Elevation.Hills], NotBedrocks = [Bedrock.Alluvium] },
        placement: "Biome Temperate grassland, Cold steppe, Tundra, Woodland & shrubland or Savanna. Elevation Flat land, Lowland or Hills. Bedrock not Unconsolidated cover: the land must give stone.",
        variants:
        [
            new("The stones", ["nine to thirty", "of the stone of the bedrock"]),
            new("Their state", ["all standing", "some fallen", "one missing"]),
            new("The day they frame", ["the longest", "the shortest", "a moonrise that comes every nineteenth year"]),
            new("What it is used as now", ["a court", "a dancing floor", "a place of oaths"]),
        ],
        influence: "Ability: Attunement +1, in a county that still keeps its year by the ring. Quest: one stone is missing from the ring, and it stands somewhere else.",
        abilities: [(Ability.Attunement, 1)], quest: "One stone is missing from the ring, and it stands somewhere else.");

    public static readonly WonderType StoneRows = new(
        "stoneRows", "Stone rows", WonderKind.Ancient, WonderRarity.Rare,
        description: "Hundreds of upright stones stand in straight rows that run over the heath for a mile. The largest stand at one end and the smallest at the other.",
        lore: "It is an army halted in mid-march, or a count of the dead of a plague of the Dawn, one stone for each. The rows point at nothing anyone can find. Farmers plough around them and never between.",
        site: new() { Biomes = [Biome.TemperateGrassland, Biome.WoodlandAndShrubland, Biome.ColdSteppe], Bedrocks = [Bedrock.Granite, Bedrock.Shield], Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Biome Temperate grassland, Woodland & shrubland or Cold steppe. Bedrock Granite intrusion or Crystalline shield. Elevation Flat land or Lowland.",
        variants:
        [
            new("The rows", ["three", "twelve"]),
            new("Their end", ["a ring of stones", "a single giant", "nothing"]),
            new("What they are", ["an army", "a count of the dead"]),
            new("What they point at", ["a notch in the hills", "a star", "open sea"]),
        ],
        influence: "Resource: Stone (granite), from the quarry of the row builders, which lies beside the rows and is still worked. Quest: the rows point at a place, and someone has worked out where.",
        resource: Resource.Stone, resourceVariant: "granite", quest: "The rows point at a place, and someone has worked out where.");

    public static readonly WonderType TableStone = new(
        "tableStone", "Table stone", WonderKind.Ancient, WonderRarity.Uncommon,
        description: "Three or four upright slabs carry a flat capstone as large as a cart, with room to crouch beneath. The mound that covered it is gone.",
        lore: "Giants ate here. A sick child is passed under the stone at sunrise to be made well. The bones that lay beneath were taken long ago, and nobody admits to having them.",
        site: new() { NotBiomes = [Biome.IceAndSnow, Biome.HotDesert], NotBedrocks = [Bedrock.Alluvium] },
        placement: "Any land biome but Ice & snow and Hot desert. Any elevation but Ocean. Bedrock not Unconsolidated cover.",
        variants:
        [
            new("The uprights", ["three", "four"]),
            new("The capstone", ["flat", "tilted like a lid half off"]),
            new("The mound", ["gone", "a low ring left"]),
            new("The custom", ["a sick child passed under", "a bride who must walk around it"]),
        ],
        influence: "Ability: Endurance +1, in a county whose children were all passed under the stone. Quest: the bones that lay beneath it have turned up, and their keeper wants them put back.",
        abilities: [(Ability.Endurance, 1)], quest: "The bones that lay beneath it have turned up, and their keeper wants them put back.");

    public static readonly WonderType PassageMound = new(
        "passageMound", "Passage mound", WonderKind.Ancient, WonderRarity.Rare,
        description: "A round green mound faced with pale stones stands above a bend of a river. A low passage of carved slabs runs to a chamber at its heart, and at dawn on one day of the year a beam of sun reaches the back wall for a few minutes.",
        lore: "It is a house built for the sun to be born in. Kings of every later age have wished to be buried in it, and none has been allowed. The spirals on the stones are a map, and nobody agrees of what.",
        site: new() { RiverAtLeast = AnyRiver, Elevations = [Elevation.Lowland, Elevation.Hills], Biomes = [Biome.TemperateGrassland, Biome.TemperateBroadleafForest, Biome.TemperateMixedForest] },
        placement: "A `river`, in a Lowland or Hills county. Biome Temperate grassland, Temperate broadleaf forest or Temperate mixed forest.",
        variants:
        [
            new("The facing", ["white stones", "grey"]),
            new("The day of the beam", ["the shortest", "the longest", "the day when night and day are equal"]),
            new("The carvings", ["spirals", "lozenges", "rows of cups"]),
            new("What the carvings are", ["a map", "a count", "a song"]),
        ],
        influence: "Wealth: on the day of the beam the nearest settlement is full, and a place in the chamber is paid for. Quest: the spirals are a map, and one reading of it leads somewhere.",
        wealth: true, quest: "The spirals are a map, and one reading of it leads somewhere.");

    public static readonly WonderType BarrowField = new(
        "barrowField", "Barrow field", WonderKind.Ancient, WonderRarity.Uncommon,
        description: "Dozens of grass mounds stand on the plain, the only heights in sight, the largest ringed by a ditch. Some have a dent at the top where they were opened. Horses graze between them.",
        lore: "They are the forgotten kings of the grassland, each with his horses and his cup. Riders pass a barrow sunwise and never camp on one. A robbed barrow robs in return.",
        site: new() { Biomes = [Biome.TemperateGrassland, Biome.ColdSteppe, Biome.Savanna], Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Biome Temperate grassland, Cold steppe or Savanna. Elevation Flat land or Lowland.",
        variants:
        [
            new("The count", ["a dozen", "a hundred"]),
            new("Their state", ["whole", "dented", "one cut clean in half"]),
            new("What a king lies with", ["horses", "a cup", "a boat"]),
            new("The rule", ["ride sunwise", "dismount in sight of them"]),
        ],
        influence: "Resource: Horses & pack animals (horses), a breed that has grazed the barrows since they were raised and is held to descend from the kings' own. Quest: a barrow was robbed, and the robber's house is being emptied in turn. Race: Widegaze.",
        resource: Resource.HorsesAndPackAnimals, resourceVariant: "horses", quest: "A barrow was robbed, and the robber's house is being emptied in turn.", race: Race.Widegaze);

    public static readonly WonderType GreatMound = new(
        "greatMound", "Great mound", WonderKind.Ancient, WonderRarity.Rare,
        description: "A flat-topped grass hill as high as a tower and round as a bowl stands in a valley floor. It is plainly made by hands. No door has ever been found.",
        lore: "Nobody knows what it is for, and that is its fame. Each age has dug a shaft into it and found only earth and turf. A golden rider sits inside, and each failed digger moves him further in.",
        site: new() { Bedrocks = [Bedrock.Carbonate, Bedrock.Alluvium], Elevations = [Elevation.FlatLand, Elevation.Lowland], RiverAtLeast = AnyRiver, Biomes = [Biome.TemperateGrassland, Biome.TemperateBroadleafForest, Biome.TemperateMixedForest] },
        placement: "Bedrock Carbonate platform or Unconsolidated cover. Elevation Flat land or Lowland. A `river`. Biome Temperate grassland, Temperate broadleaf forest or Temperate mixed forest.",
        variants:
        [
            new("The top", ["bare", "with one old tree"]),
            new("The shafts of the diggers", ["one", "one for every age"]),
            new("Who sits inside", ["a golden rider", "a sleeping queen", "a silver boat"]),
            new("What is held on top", ["a fair", "a court", "bonfires"]),
        ],
        influence: "Wealth: the yearly fair on its top is the largest of the county, and the nearest settlement holds it. Quest: a new shaft has been dug at night, and this time something was found. Race: Flinchless.",
        wealth: true, quest: "A new shaft has been dug at night, and this time something was found.", race: Race.Flinchless);

    public static readonly WonderType ChalkFigure = new(
        "chalkFigure", "Chalk figure", WonderKind.Ancient, WonderRarity.Rare,
        description: "On a steep green hillside a figure a hundred strides long is cut through the turf to the white rock. It is seen whole only from the far side of the valley.",
        lore: "Every seven years the villages below scour it white again and hold a fair, as they have since before their own records. It is the sign of a people of the Dawn whose name is lost. If it is let to grow over, the valley's luck goes with it.",
        site: new() { Bedrocks = [Bedrock.Carbonate], Elevations = [Elevation.Hills], Biomes = [Biome.TemperateGrassland, Biome.WoodlandAndShrubland, Biome.TemperateBroadleafForest], ProsperityAbove = 0.6 },
        placement: "Bedrock Carbonate platform. Elevation Hills. Biome Temperate grassland, Woodland & shrubland or Temperate broadleaf forest. High Prosperity: land that people have kept.",
        variants:
        [
            new("The figure", ["a running horse", "a giant with a club", "a long-necked bird", "a stag"]),
            new("The scouring", ["every seven years", "every year"]),
            new("Its state", ["fresh white", "half grown over"]),
            new("What goes with it", ["the luck of the valley", "its rain"]),
        ],
        influence: "Wealth: the fair of the scouring is held in the nearest settlement. Quest: the figure has been changed in one night, by one line. Race: Halflings.",
        wealth: true, quest: "The figure has been changed in one night, by one line.", race: Race.Halfling);

    public static readonly WonderType DesertLines = new(
        "desertLines", "Desert lines", WonderKind.Ancient, WonderRarity.Rare,
        description: "On a stony plain the dark gravel has been swept aside to show pale ground, in lines that run dead straight to the edge of sight and in figures as large as fields. From the ground they are only paths.",
        lore: "They were made to be read from above, and so not by people or not for people. A figure is walked from end to end to ask for rain. The sorcerer-kings found them already old.",
        site: new() { Biomes = [Biome.HotDesert, Biome.ColdDesert], Elevations = [Elevation.FlatLand] },
        placement: "Biome Hot desert or Cold desert. Elevation Flat land. One plain of figures: it does not pass the hamlet.",
        variants:
        [
            new("The figures", ["a spider", "a hand", "a bird", "a spiral"]),
            new("The lines", ["a few", "a fan of dozens from one point"]),
            new("What they are walked for", ["rain", "a safe birth", "the return of someone lost"]),
            new("Who made them", ["people for the sky", "the sky for people"]),
        ],
        influence: "Ability: Endurance +1, in a county where everyone walks a figure from end to end once a year, in the sun. Quest: the straight lines meet at a point outside the plain.",
        abilities: [(Ability.Endurance, 1)], quest: "The straight lines meet at a point outside the plain.");

    public static readonly WonderType CarvedRocks = new(
        "carvedRocks", "Carved rocks", WonderKind.Ancient, WonderRarity.Uncommon,
        description: "Boulders and rock faces along an old trail are covered with pecked pictures: herds, hunters, boats, suns, hands, and beasts that no longer live. Newer pictures are cut over older ones.",
        lore: "It is the oldest book there is, and everybody reads it differently. Hunters add a mark before a long journey. A beast pictured here and nowhere alive is sought by the bold.",
        site: new() { Biomes = [Biome.HotDesert, Biome.ColdDesert, Biome.ThornScrub, Biome.ColdSteppe, Biome.Savanna, Biome.Tundra], Elevations = [Elevation.Hills, Elevation.Lowland, Elevation.Mountains], Bedrocks = [Bedrock.Clastic, Bedrock.Basalt, Bedrock.Granite, Bedrock.Shield] },
        placement: "Biome Hot desert, Cold desert, Thorn scrub, Cold steppe, Savanna or Tundra. Elevation Hills, Lowland or Mountains. Bedrock Clastic basin, Flood basalt, Granite intrusion or Crystalline shield: rock that holds a mark.",
        variants:
        [
            new("The pictures", ["herds and hunters", "boats where there is no water", "suns and hands"]),
            new("The odd one", ["a beast that no longer lives", "a thing nobody can name"]),
            new("The layers", ["one", "pictures cut over pictures"]),
            new("The custom", ["a mark before a journey", "a mark for each child"]),
        ],
        influence: "Ability: Insight +1, in a county that is taught to read the rocks, each household in its own way. Quest: a beast is pictured here that is found nowhere alive, and someone says he has seen one.",
        abilities: [(Ability.Insight, 1)], quest: "A beast is pictured here that is found nowhere alive, and someone says he has seen one.");

    public static readonly WonderType PaintedCave = new(
        "paintedCave", "Painted cave", WonderKind.Ancient, WonderRarity.Rare,
        description: "Deep inside a cave, far from daylight, the walls are covered with painted animals, with the swell of the rock used for their bodies. Outlines of hands are sprayed among them.",
        lore: "The painters lived in the Dawn and left nothing else. The animals move in torchlight, and they do seem to. Those who are shown it stay a long time and will not say what they saw.",
        site: new() { Bedrocks = [Bedrock.Carbonate], Elevations = [Elevation.Hills], RiverAtLeast = AnyRiver, Biomes = [Biome.TemperateGrassland, Biome.TemperateBroadleafForest, Biome.TemperateMixedForest, Biome.WoodlandAndShrubland] },
        placement: "Bedrock Carbonate platform. Elevation Hills. A `river`. Biome Temperate grassland, Temperate broadleaf forest, Temperate mixed forest or Woodland & shrubland.",
        variants:
        [
            new("The animals", ["bulls", "horses", "deer", "great cats", "tusked beasts with long hair"]),
            new("The colours", ["red", "black and ochre", "white on black"]),
            new("The hands", ["of grown people", "of children"]),
            new("The way in", ["a walk", "a crawl of an hour"]),
        ],
        influence: "Ability: Dexterity +1, in a county whose painters and carvers all learn from the cave. Quest: one painting shows a thing that happened last year.",
        abilities: [(Ability.Dexterity, 1)], quest: "One painting shows a thing that happened last year.");

    public static readonly WonderType GorgeTombs = new(
        "gorgeTombs", "Gorge tombs", WonderKind.Ancient, WonderRarity.Rare,
        description: "The walls of a narrow cleft are cut into the fronts of palaces: columns, doors and urns, all carved from the living rock, with plain dark rooms behind. Channels and cisterns are cut for the rare rain.",
        lore: "A trading people of the Old Realms grew rich here on the caravans and buried its dead in finer houses than it lived in. Then the roads moved. The way in is known to few, and the knowledge is sold by the day.",
        site: new() { Bedrocks = [Bedrock.Clastic], Elevations = [Elevation.Hills], Biomes = [Biome.HotDesert, Biome.ColdDesert, Biome.ThornScrub] },
        placement: "Bedrock Clastic basin. Elevation Hills. Biome Hot desert, Cold desert or Thorn scrub.",
        variants:
        [
            new("The rock", ["red", "rose", "buff"]),
            new("The fronts", ["five", "fifty"]),
            new("The cisterns", ["dry", "still full"]),
            new("The way in", ["a cleft a rider fits through", "a stair cut down from above"]),
        ],
        influence: "Wealth: guides of the nearest settlement sell the way in, and what is found inside. Quest: one front has a door that was never opened.",
        wealth: true, quest: "One front has a door that was never opened.");

    public static readonly WonderType CliffHouses = new(
        "cliffHouses", "Cliff houses", WonderKind.Ancient, WonderRarity.Rare,
        description: "Under the overhang of a cliff, halfway up, stands a village of stone rooms and round towers, reached by hand-holds cut in the rock. Pots still stand on its floors.",
        lore: "Its people left in one season, in the Ashen Years, and took almost nothing. Why they built where every jar of water had to be carried up is told in a dozen ways. Nobody has lived there since, though it would keep out an army.",
        site: new() { Bedrocks = [Bedrock.Clastic], Elevations = [Elevation.Hills], Biomes = [Biome.WoodlandAndShrubland, Biome.ColdDesert, Biome.ThornScrub, Biome.ColdSteppe] },
        placement: "Bedrock Clastic basin. Elevation Hills. Biome Woodland & shrubland, Cold desert, Thorn scrub or Cold steppe.",
        variants:
        [
            new("The rooms", ["twenty", "two hundred"]),
            new("The towers", ["round", "square"]),
            new("What was left", ["pots", "sealed jars of seed", "sandals in a row"]),
            new("Why they left", ["drought", "a fear", "a call"]),
        ],
        influence: "Resource: Grain (maize), an old hardy strain grown from the seed that was found in the sealed jars. Quest: someone is living in the houses again and does not want to be seen. Race: Swiftborn.",
        resource: Resource.Grain, resourceVariant: "maize", quest: "Someone is living in the houses again and does not want to be seen.", race: Race.Swiftborn);

    public static readonly WonderType WatcherStatues = new(
        "watcherStatues", "Watcher statues", WonderKind.Ancient, WonderRarity.Rare,
        description: "A row of great stone figures, all alike, with long faces and no legs, stands on a platform near the shore. More lie unfinished in a quarry, and some lie fallen along the road between.",
        lore: "They watch the land and not the sea, and so what they guard against is inland. The people who carved them cut their last tree to move the last one. Fish are still left at their feet.",
        site: new() { Coastal = true, Bedrocks = [Bedrock.Volcanic, Bedrock.Basalt] },
        placement: "A coastal hamlet. Bedrock Volcanic arc or Flood basalt. Any land biome.",
        variants:
        [
            new("The count", ["five", "fifteen"]),
            new("The heads", ["bare", "with hats of red stone"]),
            new("Which way they look", ["inland", "out to sea"]),
            new("The unfinished ones", ["in the quarry", "fallen on the road"]),
        ],
        influence: "Ability: Might +1, in a county that moves one fallen figure a year back towards its platform, by rope and muscle. Quest: one figure has been turned to face the other way.",
        abilities: [(Ability.Might, 1)], quest: "One figure has been turned to face the other way.");

    public static readonly WonderType SeatedColossi = new(
        "seatedColossi", "Seated colossi", WonderKind.Ancient, WonderRarity.Rare,
        description: "Two seated figures of stone, each as high as six houses, sit side by side on the plain, with worn faces and their hands on their knees. The temple they sat before is gone. At dawn one of them gives a low note as the sun warms it.",
        lore: "They are a sorcerer-king and the same sorcerer-king, since he trusted no other at his side. The singing one is asked questions at sunrise. Travellers have cut their names in the feet for a thousand years.",
        site: new() { Elevations = [Elevation.FlatLand], RiverAtLeast = 8, Biomes = [Biome.HotDesert, Biome.ThornScrub, Biome.Savanna, Biome.TemperateGrassland] },
        placement: "Elevation Flat land. A navigable `river` (8 and up). Biome Hot desert, Thorn scrub, Savanna or Temperate grassland.",
        variants:
        [
            new("The pair", ["two whole", "one and a stump"]),
            new("The note at dawn", ["still heard", "silent since someone mended the crack"]),
            new("The faces", ["worn smooth", "one of them freshly cut"]),
            new("The names in the feet", ["of travellers", "of every ruler since"]),
        ],
        influence: "Wealth: travellers have come to ask the singing one for a thousand years, and the nearest settlement houses them. Quest: the singing one has given an answer that is being acted on.",
        wealth: true, quest: "The singing one has given an answer that is being acted on.");

    public static readonly WonderType GreatHeads = new(
        "greatHeads", "Great heads", WonderKind.Ancient, WonderRarity.Rare,
        description: "Heads of dark stone taller than a person lie half sunk in the forest floor, with broad faces and close helmets. No bodies were ever carved. The stone is not of this country.",
        lore: "They are portraits, and each is of a different man. They fell from the canopy of an older forest. Whoever moved the stone here had no beasts to pull it.",
        site: new() { Biomes = [Biome.TropicalRainForest, Biome.TropicalDryForest, Biome.Mangrove], Elevations = [Elevation.FlatLand, Elevation.Lowland], NotBedrocks = [Bedrock.Basalt, Bedrock.Volcanic] },
        placement: "Biome Tropical rain forest, Tropical dry forest or Mangrove. Elevation Flat land or Lowland. Bedrock not Flood basalt and not Volcanic arc: the stone is foreign to the place.",
        variants:
        [
            new("The count", ["three", "nine"]),
            new("The headgear", ["helmets", "bands with a sign"]),
            new("How they lie", ["half sunk", "upright on a platform"]),
            new("The faces", ["each a different man", "one man at different ages"]),
        ],
        influence: "Ability: Presence +1, in a county that grows up under the stare of rulers and carries itself to match. Quest: a tenth head is said to lie deeper in, with a face someone knows. Race: Twofold.",
        abilities: [(Ability.Presence, 1)], quest: "A tenth head is said to lie deeper in, with a face someone knows.", race: Race.Twofold);

    public static readonly WonderType GiantBuiltWall = new(
        "giantBuiltWall", "Giant-built wall", WonderKind.Ancient, WonderRarity.Uncommon,
        description: "A wall of boulders, each the size of an ox, fitted without mortar, runs around a hilltop and encloses nothing but grass. A gate of three stones still stands.",
        lore: "People could not have lifted these, so giants did. Others say the legions of a sorcerer-king did it in a summer and were not paid. Shepherds fold their flocks in it.",
        site: new() { Elevations = [Elevation.Hills], Bedrocks = [Bedrock.Carbonate, Bedrock.Granite, Bedrock.FoldBelt, Bedrock.Shield] },
        placement: "Elevation Hills. Any land biome. Bedrock Carbonate platform, Granite intrusion, Fold belt or Crystalline shield: rock that gives large blocks.",
        variants:
        [
            new("The blocks", ["rough", "many-sided and fitted to a hair"]),
            new("What it encloses", ["grass", "a spring", "a single tree"]),
            new("The gate", ["standing", "fallen"]),
            new("Who built it", ["giants", "legions that were not paid"]),
        ],
        influence: "Resource: Livestock (sheep), folded in the wall, safe from wolves and from weather. Quest: the unpaid builders are owed, and someone has come to collect.",
        resource: Resource.Livestock, resourceVariant: "sheep", quest: "The unpaid builders are owed, and someone has come to collect.");

    public static readonly WonderType RoundTowers = new(
        "roundTowers", "Round towers", WonderKind.Ancient, WonderRarity.Uncommon,
        description: "Five stout round towers of dry stone, with double walls and a stair between them, stand on the knolls around one valley, each in sight of the next. Most are stumps. One still rises to its full height.",
        lore: "Each was the strength of one family when there were no kings. Signals passed from tower to tower in an hour. The builders are called the tower people, and nothing more is known.",
        site: new() { Elevations = [Elevation.Hills, Elevation.Lowland], Biomes = [Biome.TemperateGrassland, Biome.WoodlandAndShrubland, Biome.ColdSteppe, Biome.Tundra], NotBedrocks = [Bedrock.Alluvium] },
        placement: "Elevation Hills or Lowland. Biome Temperate grassland, Woodland & shrubland, Cold steppe or Tundra. Bedrock not Unconsolidated cover.",
        variants:
        [
            new("The count", ["three to seven"]),
            new("Their state", ["all stumps", "one at full height"]),
            new("The walls", ["double with a stair between", "solid with one room"]),
            new("What passed between them", ["fire signals", "horn calls"]),
        ],
        influence: "Ability: Insight +1, in a county that still keeps a watch from the whole tower, by turns. Quest: a signal fire has been lit on a tower nobody climbed.",
        abilities: [(Ability.Insight, 1)], quest: "A signal fire has been lit on a tower nobody climbed.");

    public static readonly WonderType SteppedMound = new(
        "steppedMound", "Stepped mound", WonderKind.Ancient, WonderRarity.Rare,
        description: "A hill of weathered brick rises in broad steps from a river plain, with a ramp up one side and a flat top. Rain has cut gullies in it. Baked tablets wash out of its sides.",
        lore: "An Old Realm kept its god, its grain and its accounts on top. The tablets are lists of debts, and some families of the plain say they are still owed. Its bricks are in every wall for a day around.",
        site: new() { Elevations = [Elevation.FlatLand], RiverAtLeast = 8, Bedrocks = [Bedrock.Alluvium, Bedrock.Clastic], Biomes = [Biome.HotDesert, Biome.ThornScrub, Biome.Savanna, Biome.TemperateGrassland, Biome.TropicalDryForest] },
        placement: "Elevation Flat land. A navigable `river` (8 and up). Bedrock Unconsolidated cover or Clastic basin. Biome Hot desert, Thorn scrub, Savanna, Temperate grassland or Tropical dry forest.",
        variants:
        [
            new("The steps", ["three", "seven"]),
            new("The way up", ["a ramp", "a stair on each side"]),
            new("The tablets", ["lists of debts", "of stars", "of kings"]),
            new("The brick", ["red", "grey"]),
        ],
        influence: "Ability: Wits +1, in a county that learned its letters and its sums from the tablets and still teaches them so. Quest: a tablet names a debt that a living house would have to pay.",
        abilities: [(Ability.Wits, 1)], quest: "A tablet names a debt that a living house would have to pay.");

    public static readonly WonderType SerpentMound = new(
        "serpentMound", "Serpent mound", WonderKind.Ancient, WonderRarity.Rare,
        description: "A low bank of earth winds along a ridge for a quarter of a mile in the shape of a beast, with a coiled tail and an open mouth that holds an oval. It is seen whole only from a height.",
        lore: "The serpent is swallowing the sun, or an egg, or the moon. It was built in the Dawn over a place where the ground is wrong. Nothing has ever been found inside it.",
        site: new() { Elevations = [Elevation.Hills, Elevation.Lowland], RiverAtLeast = AnyRiver, Biomes = [Biome.TemperateBroadleafForest, Biome.TemperateMixedForest, Biome.TemperateGrassland] },
        placement: "Elevation Hills or Lowland. A `river`. Biome Temperate broadleaf forest, Temperate mixed forest or Temperate grassland.",
        variants:
        [
            new("The shape", ["a serpent", "a bird with spread wings", "a bear"]),
            new("What the mouth holds", ["the sun", "an egg", "the moon"]),
            new("The coil of the tail", ["sunwise", "against"]),
            new("How the ground is wrong", ["no bird lands", "needles turn", "sleep brings one dream"]),
        ],
        influence: "Ability: Magic +1, in a county that lives over ground that is wrong. Quest: the oval in the mouth is hollow. Race: Gnomes.",
        abilities: [(Ability.Magic, 1)], quest: "The oval in the mouth is hollow.", race: Race.Gnome);

    public static readonly WonderType StagStones = new(
        "stagStones", "Stag stones", WonderKind.Ancient, WonderRarity.Uncommon,
        description: "Tall thin slabs stand in the grass beside low cairns. Each is carved with rows of leaping stags with antlers that sweep back, and with a belt, a knife and a ring.",
        lore: "Each is a warrior of the first riders, and the stags carry him up. Riders pour milk at the foot when they pass. One stone stands apart with its carving unfinished.",
        site: new() { Biomes = [Biome.ColdSteppe, Biome.TemperateGrassland], Elevations = [Elevation.FlatLand, Elevation.Lowland, Elevation.Hills] },
        placement: "Biome Cold steppe or Temperate grassland. Elevation Flat land, Lowland or Hills.",
        variants:
        [
            new("The count", ["three", "forty"]),
            new("The carving", ["stags", "horses", "birds"]),
            new("What is poured", ["milk", "the first drink of a feast"]),
            new("The odd one", ["unfinished", "carved on both sides"]),
        ],
        influence: "Ability: Attunement +1, in a county of riders who hold that the stones gave them their way with horses. Quest: the unfinished stone is being finished, a line at a time. Race: Widegaze.",
        abilities: [(Ability.Attunement, 1)], quest: "The unfinished stone is being finished, a line at a time.", race: Race.Widegaze);

    public static readonly WonderType StoneShip = new(
        "stoneShip", "Stone ship", WonderKind.Ancient, WonderRarity.Uncommon,
        description: "Tall stones stand on a headland in the outline of a long ship, the highest at stem and stern. Inside lies a low grave mound.",
        lore: "A sea king had it built so that he could sail on a tide that never comes this high. No boat is launched without a word to it. On one night of the year it is gone.",
        site: new() { Coastal = true, Biomes = [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateGrassland, Biome.Tundra], Elevations = [Elevation.Lowland, Elevation.Hills] },
        placement: "A coastal hamlet. Biome Boreal forest, Temperate mixed forest, Temperate grassland or Tundra. Elevation Lowland or Hills.",
        variants:
        [
            new("The length", ["a boat", "a longship of thirty oars"]),
            new("Where it points", ["out to sea", "inland"]),
            new("Inside", ["a grave mound", "a hearth", "bare turf"]),
            new("The night it is gone", ["midwinter", "the night a ship of the coast is lost"]),
        ],
        influence: "Wealth: every crew of the coast puts in at the nearest settlement to say its word and leave its gift. Quest: on the night the ship is gone, it has been seen under sail.",
        wealth: true, quest: "On the night the ship is gone, it has been seen under sail.");

    public static readonly WonderType FallenNeedle = new(
        "fallenNeedle", "Fallen needle", WonderKind.Ancient, WonderRarity.Rare,
        description: "A four-sided shaft of stone, longer than a ship, lies in the quarry where it was cut, cracked across the middle. Three sides are finished and smooth. The marks of the tools are fresh.",
        lore: "It was meant for the gate of an Old Realm capital, and the crack ended a reign. The quarry was left on that day, with the wedges still in the rock. Masons come to learn how it was done.",
        site: new() { Bedrocks = [Bedrock.Granite, Bedrock.Shield], Elevations = [Elevation.Hills, Elevation.Lowland], RiverAtLeast = 8, Biomes = [Biome.HotDesert, Biome.ThornScrub, Biome.Savanna, Biome.TropicalDryForest] },
        placement: "Bedrock Granite intrusion or Crystalline shield. Elevation Hills or Lowland. A navigable `river` (8 and up): the stone was to go by water. Biome Hot desert, Thorn scrub, Savanna or Tropical dry forest.",
        variants:
        [
            new("The stone", ["red", "black", "grey"]),
            new("Its state", ["cracked across", "whole and never raised"]),
            new("What was left", ["wedges in the rock", "sledges", "the huts of the gang"]),
            new("The writing on it", ["none", "a name begun and not ended"]),
        ],
        influence: "Ability: Dexterity +1, in a county whose masons all learn their trade on the needle. Quest: someone means to finish and raise it.",
        abilities: [(Ability.Dexterity, 1)], quest: "Someone means to finish and raise it.");

    public static readonly WonderType UndergroundTown = new(
        "undergroundTown", "Underground town", WonderKind.Ancient, WonderRarity.Rare,
        description: "Under a plain of soft pale rock lie rooms on many levels: stables, presses, wells and a hall, joined by sloping passages, with round stone doors that roll shut from the inside. Air comes down narrow shafts.",
        lore: "A whole people sat out the Ashen Years down here, and some did not come up. Farmers find a new room when a cellar floor gives way. A tunnel is said to run to the next town.",
        site: new() { Bedrocks = [Bedrock.Volcanic, Bedrock.Basalt, Bedrock.Carbonate], Elevations = [Elevation.FlatLand, Elevation.Lowland, Elevation.Hills], Biomes = [Biome.ColdSteppe, Biome.ColdDesert, Biome.WoodlandAndShrubland] },
        placement: "Bedrock Volcanic arc, Flood basalt or Carbonate platform. Elevation Flat land, Lowland or Hills. Biome Cold steppe, Cold desert or Woodland & shrubland.",
        variants:
        [
            new("The levels", ["three", "eight"]),
            new("What the rooms were", ["stables", "presses", "a chapel", "a school"]),
            new("The doors", ["rolled shut", "all open"]),
            new("The lowest level", ["flooded", "walled up", "never found"]),
        ],
        influence: "Wealth: the upper rooms are the cool cellars of the nearest settlement, and its wine, cheese and grain keep through any summer. Quest: one stone door was rolled shut from the inside and has never been opened.",
        wealth: true, quest: "One stone door was rolled shut from the inside and has never been opened.");

    public static readonly WonderType DrownedTown = new(
        "drownedTown", "Drowned town", WonderKind.Ancient, WonderRarity.Rare,
        description: "In clear shallow water off the shore lie streets, the stumps of columns and a harbour wall, grown with weed. At a very low tide the tops of walls stand dry.",
        lore: "It was a port of the Old Realms, and the sea took it in a day. Divers bring up jars and, now and then, gold. Its bell is heard before a storm.",
        site: new() { Coastal = true, NotBiomes = [Biome.IceAndSnow, Biome.Tundra] },
        placement: "A coastal hamlet, better at a `harbour`. Any land biome but Ice & snow and Tundra.",
        variants:
        [
            new("How it shows", ["wall tops at low tide", "only to divers"]),
            new("What comes up", ["jars", "gold", "statues without heads"]),
            new("What is heard", ["a bell", "a market"]),
            new("Why the sea took it", ["a quake", "the pride of its council"]),
        ],
        influence: "Wealth: the divers of the nearest settlement sell what they bring up. Quest: a diver found a room down there that still holds air.",
        wealth: true, quest: "A diver found a room down there that still holds air.");

    public static readonly WonderType GlassedFort = new(
        "glassedFort", "Glassed fort", WonderKind.Ancient, WonderRarity.Rare,
        description: "The stone rampart of a hill fort has melted and run together into a dark, bubbled glass. No ordinary fire does this.",
        lore: "A dragon did it, or a sorcerer-king made an example. Smiths say it would take a month of the hottest fire they can make. Nothing grows on the wall.",
        site: new() { Elevations = [Elevation.Hills], Biomes = [Biome.TemperateGrassland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.WoodlandAndShrubland, Biome.BorealForest, Biome.ColdSteppe, Biome.Tundra], NotBedrocks = [Bedrock.Alluvium] },
        placement: "Elevation Hills. Biome Temperate grassland, Temperate mixed forest, Temperate broadleaf forest, Woodland & shrubland, Boreal forest, Cold steppe or Tundra. Bedrock not Unconsolidated cover.",
        variants:
        [
            new("The glass", ["black", "bottle green"]),
            new("How much of the ring", ["all of it", "one stretch by the gate"]),
            new("Who did it", ["a dragon", "a sorcerer-king"]),
            new("What is inside the ring", ["nothing", "the stumps of burnt posts turned to stone"]),
        ],
        influence: "Quest: what fire did this, and whether it can be made again. The glassed fort has a quest hook only: it is a riddle and nothing more, since nobody lives by it, digs in it or visits it for gain.",
        quest: "What fire did this, and whether it can be made again. The glassed fort has a quest hook only: it is a riddle and nothing more, since nobody lives by it, digs in it or visits it for gain.");

    public static readonly WonderType BogRoad = new(
        "bogRoad", "Bog road", WonderKind.Ancient, WonderRarity.Uncommon,
        description: "A walk of split planks, black with age, runs straight across a bog, a hand below the moss. Beside it the peat cutters find things laid down with care: an axe of green stone, a wheel, a braided rope, and sometimes a body.",
        lore: "The dead of the bog are whole, with their hair and their last meal, and each was killed three ways. The road was built in one year of the Dawn and used for ten. A bog keeps what it is given and should be given little.",
        site: new() { Elevations = [Elevation.FlatLand, Elevation.Lowland], Biomes = [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateRainForest, Biome.Tundra] },
        placement: "Elevation Flat land or Lowland. Biome Boreal forest, Temperate mixed forest, Temperate rain forest or Tundra.",
        variants:
        [
            new("The planks", ["oak", "alder", "pine"]),
            new("What lies beside it", ["an axe of green stone", "a wheel", "a rope", "a cauldron"]),
            new("The dead", ["none found yet", "one", "a row"]),
            new("Where the road leads", ["to an island in the bog", "to nothing"]),
        ],
        influence: "Resource: Fuel (peat), cut along the road, which is the one firm way in. Quest: a body from the bog has the face of someone living.",
        resource: Resource.Fuel, resourceVariant: "peat", quest: "A body from the bog has the face of someone living.");

    public static readonly WonderType FlintPits = new(
        "flintPits", "Flint pits", WonderKind.Ancient, WonderRarity.Uncommon,
        description: "A heath is dimpled with hundreds of round hollows, each the mouth of a filled shaft. Below, low galleries follow a seam of black flint, and picks of antler lie where they were dropped.",
        lore: "The first miners worked here in the Dawn, before metal. Miners visit as others visit a grandmother's house. The hollows are named after a god nobody worships.",
        site: new() { Bedrocks = [Bedrock.Carbonate], Elevations = [Elevation.Lowland, Elevation.Hills], Biomes = [Biome.TemperateGrassland, Biome.TemperateBroadleafForest, Biome.TemperateMixedForest] },
        placement: "Bedrock Carbonate platform. Elevation Lowland or Hills. Biome Temperate grassland, Temperate broadleaf forest or Temperate mixed forest.",
        variants:
        [
            new("The hollows", ["fifty", "five hundred"]),
            new("Below", ["galleries filled in", "one still open"]),
            new("What was left", ["picks of antler", "lamps of chalk", "an offering on a ledge"]),
            new("The name", ["of a forgotten god", "of the devil"]),
        ],
        influence: "Resource: Stone (flint and chert). Quest: one gallery was sealed by the first miners on purpose. Race: Gnomes.",
        resource: Resource.Stone, resourceVariant: "flint and chert", quest: "One gallery was sealed by the first miners on purpose.", race: Race.Gnome);

    public static readonly WonderType OldRealmBridge = new(
        "oldRealmBridge", "Old Realm bridge", WonderKind.Ancient, WonderRarity.Uncommon,
        description: "A bridge of fitted stone crosses a river on a road that no longer leads anywhere. Grass grows on its deck. Its paving shows ruts cut by wheels.",
        lore: "The sorcerer-kings built it, and it has needed no mason since. A toll was last taken on it in the Ashen Years. To take a stone from it is still a crime in most kingdoms, by a law nobody remembers passing.",
        site: new() { RiverAtLeast = AnyRiver, Elevations = [Elevation.FlatLand, Elevation.Lowland, Elevation.Hills] },
        placement: "A `river`, in a Flat land, Lowland or Hills county. Any land biome. Whether a road of the travel network may use it is open (section 8).",
        variants:
        [
            new("The form", ["one high arch", "a dozen low ones", "a broken span mended with timber"]),
            new("On it", ["a toll house in ruins", "a statue at the middle", "nothing"]),
            new("The ruts", ["of carts", "of wheels wider than any cart"]),
            new("The law", ["a stone taken is a crime", "a toll is still owed to nobody"]),
        ],
        influence: "Wealth: it is the one dry crossing for a day up and down the river, and what crosses stops at the nearest settlement. Quest: the road it was built for led somewhere, and the far end can still be found.",
        wealth: true, quest: "The road it was built for led somewhere, and the far end can still be found.");

    public static readonly WonderType WaterTunnels = new(
        "waterTunnels", "Water tunnels", WonderKind.Ancient, WonderRarity.Uncommon,
        description: "A line of low rings of earth, like the molehills of a giant, runs across the desert from the foot of the hills. Each is the mouth of a shaft. Far below, cold water runs in a tunnel to a walled garden.",
        lore: "The tunnel is older than the village it feeds, and the right to clean it passes from father to son. Its diggers were blind, by choice. A dry tunnel means a village that will be gone in a year.",
        site: new() { Biomes = [Biome.HotDesert, Biome.ColdDesert], Elevations = [Elevation.FlatLand, Elevation.Lowland], BesideElevations = [Elevation.Hills, Elevation.Mountains], NoRiver = true },
        placement: "Biome Hot desert or Cold desert. Elevation Flat land or Lowland, in a county that borders a Hills or Mountains county. A hamlet without a `river`.",
        variants:
        [
            new("The shafts", ["twenty", "two hundred"]),
            new("The water", ["full", "failing"]),
            new("What it feeds", ["a walled garden", "a pool under palms", "a bath house"]),
            new("The right to clean it", ["of one family", "of a guild of the blind"]),
        ],
        influence: "Resource: Orchard (date palm in Hot desert, pistachio in Cold desert), watered by the tunnel. Quest: the water is failing, and the fault is far up the tunnel, where nobody has been. Race: Duskreaders.",
        resource: Resource.Orchard, quest: "The water is failing, and the fault is far up the tunnel, where nobody has been.", race: Race.Duskreaders);

    public static readonly WonderType StoneLabyrinth = new(
        "stoneLabyrinth", "Stone labyrinth", WonderKind.Ancient, WonderRarity.Rare,
        description: "On a bare headland, rows of stones are laid in a spiral path that winds in to a small cairn and out again. Moss has grown over the stones. There are several such spirals close together.",
        lore: "It is a trap for the souls of the drowned, to keep them from walking home. Fishers walk one before the season. To step across the rows is to carry something out with you.",
        site: new() { Coastal = true, Biomes = [Biome.Tundra, Biome.BorealForest, Biome.TemperateMixedForest] },
        placement: "A coastal hamlet. Biome Tundra, Boreal forest or Temperate mixed forest.",
        variants:
        [
            new("The spirals", ["one", "a dozen"]),
            new("The stones", ["the size of a fist", "of a head"]),
            new("At the middle", ["a cairn", "an upright stone", "a hollow"]),
            new("Who walks it", ["fishers before the season", "widows after it"]),
        ],
        influence: "Ability: Attunement +1, in a county of fishers who walk the spiral before the season and say it teaches them the moods of the sea. Quest: someone stepped across the rows and carried something out. Race: Stillfaces.",
        abilities: [(Ability.Attunement, 1)], quest: "Someone stepped across the rows and carried something out.", race: Race.Stillfaces);

    public static readonly WonderType GreatBones = new(
        "greatBones", "Great bones", WonderKind.Ancient, WonderRarity.Rare,
        description: "The ribs of a beast stand out of a hillside like the frame of a hall, each longer than a mast, and a skull with teeth like swords lies lower down. They are stone now.",
        lore: "It is a dragon of the Dawn, and the hill is what it was guarding. Feasts have been held between the ribs. Miners admit that the stone was bone once, and that is all they will admit.",
        site: new() { Bedrocks = [Bedrock.Clastic], Elevations = [Elevation.Lowland, Elevation.Hills], Biomes = [Biome.ColdDesert, Biome.HotDesert, Biome.ColdSteppe, Biome.ThornScrub] },
        placement: "Bedrock Clastic basin. Elevation Lowland or Hills. Biome Cold desert, Hot desert, Cold steppe or Thorn scrub.",
        variants:
        [
            new("The beast", ["winged", "long-necked", "a fish with a beak"]),
            new("How it lies", ["ribs in a hillside", "a row of arches on the plain with a hut built in the skull"]),
            new("The stone", ["grey", "black", "rust"]),
            new("What it guarded", ["the hill", "what lies under it"]),
        ],
        influence: "Wealth: teeth and small bones are dug and sold as a dragon's. Resource: where the Supernatural power is above zero, Arcane materials (dragonbone).",
        wealth: true, arcaneVariant: "dragonbone");

    public static readonly WonderType StoneTrees = new(
        "stoneTrees", "Stone trees", WonderKind.Ancient, WonderRarity.Rare,
        description: "Logs of stone lie on a bare plain, whole trunks with bark and rings, broken into drums as if sawn. Inside they are crystal of many colours.",
        lore: "A forest stood here that was cursed, or blessed, to last. Those who love trees grieve over it and those who love stone admire it, and the two have nearly come to blows. Its stone is cut for table tops for the rich.",
        site: new() { Bedrocks = [Bedrock.Clastic], Biomes = [Biome.HotDesert, Biome.ColdDesert, Biome.ColdSteppe, Biome.ThornScrub], Elevations = [Elevation.FlatLand, Elevation.Lowland, Elevation.Hills] },
        placement: "Bedrock Clastic basin. Biome Hot desert, Cold desert, Cold steppe or Thorn scrub. Elevation Flat land, Lowland or Hills.",
        variants:
        [
            new("The inside", ["red and yellow", "violet", "milk white with fire in it"]),
            new("The trunks", ["whole", "in drums"]),
            new("Standing stumps", ["none", "a grove of them"]),
            new("The tale", ["a curse", "a blessing"]),
        ],
        influence: "Resource: Gems & pearls (opal), from the heart of the logs. Quest: one stone stump has put out a green shoot.",
        resource: Resource.GemsAndPearls, resourceVariant: "opal", quest: "One stone stump has put out a green shoot.");

    public static readonly WonderType GiantTracks = new(
        "giantTracks", "Giant tracks", WonderKind.Ancient, WonderRarity.Uncommon,
        description: "A slab of rock, tilted or flat, carries a line of footprints, each as long as a person's arm, that run across it and under the hill. A second, smaller line runs beside the first.",
        lore: "A dragon walked here when the stone was mud, with its young. Hunters set their own foot in a print for luck. Where the trail goes under the hill, people have dug, and stopped.",
        site: new() { Bedrocks = [Bedrock.Clastic, Bedrock.Carbonate], RiverAtLeast = AnyRiver, Or = new() { Bedrocks = [Bedrock.Clastic, Bedrock.Carbonate], Coastal = true } },
        placement: "Bedrock Clastic basin or Carbonate platform. A `river` or a coastal hamlet, where rock is laid bare. Any land biome.",
        variants:
        [
            new("The prints", ["three-toed", "five-toed", "round like a dish"]),
            new("The trails", ["one", "one with its young", "a chase of two kinds"]),
            new("The slab", ["flat", "tilted up like a wall"]),
            new("Where the trail ends", ["under the hill", "at a place where the prints just stop"]),
        ],
        influence: "Ability: Insight +1, in a county whose hunters all learn tracking on the slab. Quest: the trail goes under the hill, and the diggers stopped for a reason.",
        abilities: [(Ability.Insight, 1)], quest: "The trail goes under the hill, and the diggers stopped for a reason.");

    public static readonly WonderType FrozenHerd = new(
        "frozenHerd", "Frozen herd", WonderKind.Ancient, WonderRarity.Rare,
        description: "In a river bank of frozen earth stand great hairy beasts with curved tusks, whole, with their hide on, as if they had lain down yesterday. Each thaw shows a little more.",
        lore: "They are the herds of the Dawn, kept in the ground for a day of need. Their meat is known and is not eaten. Tusk hunters come from the south and pay the river people to forget where.",
        site: new() { Biomes = [Biome.Tundra, Biome.BorealForest], RiverAtLeast = AnyRiver, Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Biome Tundra or Boreal forest. A `river`. Elevation Flat land or Lowland.",
        variants:
        [
            new("The beasts", ["tusked and hairy", "horned and woolly", "a great cat among them"]),
            new("The count", ["one", "a herd"]),
            new("Their state", ["whole with the hide on", "bones and hair"]),
            new("The rule", ["the meat is not eaten", "it is eaten once in a life"]),
        ],
        influence: "Wealth: the tusk hunters pay the nearest settlement well, for guides and for silence. Quest: the herds are kept for a day of need, and someone says the day has come.",
        wealth: true, quest: "The herds are kept for a day of need, and someone says the day has come.");

    public static readonly WonderType RootBridges = new(
        "rootBridges", "Root bridges", WonderKind.Ancient, WonderRarity.Rare,
        description: "Across a gorge in wet forest hang bridges that were grown, not built. They are the living roots of fig trees, trained across on a frame generations ago and now as thick as a thigh, with a floor of flat stones.",
        lore: "A bridge is begun by a grandmother for her grandchildren's use. The oldest are older than any tale of the villages they join. This is held to be the only honest way to build.",
        site: new() { Biomes = [Biome.TropicalRainForest], Elevations = [Elevation.Hills, Elevation.Mountains], RiverAtLeast = AnyRiver },
        placement: "Biome Tropical rain forest. Elevation Hills or Mountains. A `river`.",
        variants:
        [
            new("The form", ["one bridge", "two on top of each other", "a chain of three"]),
            new("The floor", ["flat stones", "bamboo"]),
            new("The age", ["the oldest tale", "older"]),
            new("Who tends it", ["one family", "every child of two villages"]),
        ],
        influence: "Ability: Dexterity +1, in a county where every child spends years training roots by hand. Quest: a bridge is being grown towards a place where nobody lives. Race: Boughwalkers.",
        abilities: [(Ability.Dexterity, 1)], quest: "A bridge is being grown towards a place where nobody lives.", race: Race.Boughwalkers);

    public static readonly WonderType SandBuriedCity = new(
        "sandBuriedCity", "Sand-buried city", WonderKind.Ancient, WonderRarity.Rare,
        description: "After a storm the tops of walls, a row of dead trees and the frames of doors stand out of the dunes. Paper, cloth and wood lie as they were left, dry and whole. The next storm covers it again.",
        lore: "It was a city of the Old Realms on a river that changed its bed. The sand keeps what it takes better than any vault. Caravans tell of it, and few can find it twice.",
        site: new() { Biomes = [Biome.ColdDesert, Biome.HotDesert], Elevations = [Elevation.FlatLand, Elevation.Lowland], NoRiver = true },
        placement: "Biome Cold desert or Hot desert. Elevation Flat land or Lowland. A hamlet without a `river`.",
        variants:
        [
            new("What shows", ["wall tops", "dead trees in a row", "door frames", "one tower"]),
            new("What is found", ["paper", "cloth", "painted boards", "dried fruit in a bowl"]),
            new("How often it shows", ["after every storm", "once in a life"]),
            new("Why it died", ["the river moved", "the wells were stopped"]),
        ],
        influence: "Wealth: what the storms uncover is sold in the nearest settlement, to buyers who ask no questions. Quest: a paper from the city names a place and a thing that was hidden there.",
        wealth: true, quest: "A paper from the city names a place and a thing that was hidden there.");

    public static readonly WonderType FloatingRocks = new(
        "floatingRocks", "Floating rocks", WonderKind.Magical, WonderRarity.Rare,
        description: "Above a highland valley hang islands of rock, from the size of a hut to the size of a field, still in the air, with grass and small trees on top and bare stone tapering below. Water runs off some of them and turns to mist before it lands.",
        lore: "The sorcerer-kings are blamed, as for most things. Birds nest there that nest nowhere else, and their eggs are worth a year's wage. The rocks drift a little in a century, and maps mark where they stood.",
        site: new() { FullPower = true, Elevations = [Elevation.Mountains, Elevation.Hills] },
        placement: "Supernatural power 1. Elevation Mountains or Hills. Any land biome.",
        variants:
        [
            new("The count", ["three", "twenty"]),
            new("What is on top", ["grass and small trees", "a ruin", "a spring that falls as mist"]),
            new("What holds them", ["nothing", "old chains that hang slack"]),
            new("The birds", ["white", "of a colour not seen below"]),
        ],
        influence: "Resource: Arcane materials (windcrystal), which forms on the underside of the rocks and falls after storms. Quest: one rock has a ruin on top, and nobody has found a way up.",
        resource: Resource.ArcaneMaterials, resourceVariant: "windcrystal", quest: "One rock has a ruin on top, and nobody has found a way up.");

    public static readonly WonderType GreatTree = new(
        "greatTree", "Great tree", WonderKind.Magical, WonderRarity.Rare,
        description: "A single tree stands over the forest as a tower stands over huts. Its crown is in the cloud, its lowest boughs carry woods of their own, and its roots fill the hamlet. It is seen from the border of the kingdom.",
        lore: "It was the first tree, and all others are its seedlings. The oldest councils are held at its foot, and no stranger is let past the roots. A leaf of it does not wither, and one is carried by every ruler who can get it.",
        site: new() { FullPower = true, Biomes = [Biome.TemperateBroadleafForest, Biome.TemperateRainForest, Biome.TropicalRainForest], Elevations = [Elevation.Lowland, Elevation.Hills] },
        placement: "Supernatural power 1. Biome Temperate broadleaf forest, Temperate rain forest or Tropical rain forest. Elevation Lowland or Hills.",
        variants:
        [
            new("The kind, by the biome", ["a broadleaf with grey bark", "a conifer", "a fig that stands on a hundred pillars"]),
            new("The leaves", ["green all year", "gold", "silver"]),
            new("What the boughs carry", ["woods", "a village of ropes", "the nests of great birds"]),
            new("Who keeps the roots", ["a council", "an order", "the tree itself"]),
        ],
        influence: "Resource: Arcane materials (elderwood), taken only as fallen boughs. Ability: Attunement +1, in a county that lives in its shade.",
        resource: Resource.ArcaneMaterials, resourceVariant: "elderwood", abilities: [(Ability.Attunement, 1)]);

    public static readonly WonderType GlowcapDeep = new(
        "glowcapDeep", "Glowcap deep", WonderKind.Magical, WonderRarity.Rare,
        description: "A great hall under the hills is lit from end to end by mushrooms as tall as trees, with caps that glow. A stream runs through it, and pale fish follow the light.",
        lore: "A people found such a place in a famine of the Dawn and came out changed. It is always evening there. What grows in it does not grow in the sun.",
        site: new() { PowerAbove = 0.5, Bedrocks = [Bedrock.Carbonate], Elevations = [Elevation.Hills, Elevation.Mountains] },
        placement: "Supernatural power above a half. Bedrock Carbonate platform. Elevation Hills or Mountains. Any land biome.",
        variants:
        [
            new("The caps", ["blue", "green", "violet"]),
            new("The water", ["a stream with pale fish", "still pools that shine back"]),
            new("The size", ["a hall", "three halls joined by low doors"]),
            new("What changed in those who came out", ["their eyes", "their sleep", "their voices"]),
        ],
        influence: "Resource: Arcane materials (glowcap fungi). Quest: the people who came out changed left something of themselves inside.",
        resource: Resource.ArcaneMaterials, resourceVariant: "glowcap fungi", quest: "The people who came out changed left something of themselves inside.");

    public static readonly WonderType SorcerersWaste = new(
        "sorcerersWaste", "Sorcerer's waste", WonderKind.Magical, WonderRarity.Rare,
        description: "The ground of the hamlet is fused to a glass, cracked into plates, with the stumps of towers standing out of it. Nothing grows. On hot days the air above it shows things that are not there.",
        lore: "An Old Realm ended here in an afternoon, by its own king's hand or by his rival's. People who cross it dream the same dream. Those who made the instruments of the sorcerer-kings do not discuss it.",
        site: new() { PowerAbove = 0.5, Biomes = [Biome.HotDesert, Biome.ColdDesert, Biome.ThornScrub], Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Supernatural power above a half. Biome Hot desert, Cold desert or Thorn scrub. Elevation Flat land or Lowland.",
        variants:
        [
            new("The glass", ["grey-green", "black", "violet"]),
            new("The stumps of towers", ["one", "three", "seven"]),
            new("The dream", ["a door", "a fall", "a voice that counts"]),
            new("What the air shows", ["the towers whole", "the afternoon it ended"]),
        ],
        influence: "Ability: Magic +1 and Endurance −1, in a county that lives beside it and dreams its dream. Quest: one tower stump has a stair that goes down.",
        abilities: [(Ability.Magic, 1), (Ability.Endurance, -1)], quest: "One tower stump has a stair that goes down.");

    public static readonly WonderType StandingStorm = new(
        "standingStorm", "Standing storm", WonderKind.Magical, WonderRarity.Rare,
        description: "One cloud stands over a height and does not move, black at the base and lit from inside. It has thundered there for as long as there are records, while the land around lies in sun.",
        lore: "Something on the height is guarded, or is being punished. Those who went up tell of stone pillars and a ring of statues. Farmers downwind have never known a drought and pay for it in lightning.",
        site: new() { PowerAbove = 0.5, Elevations = [Elevation.Hills, Elevation.Mountains], Relief = WonderRelief.Summit },
        placement: "Supernatural power above a half. Elevation Hills or Mountains. A hamlet higher than its neighbours by the height map. Any land biome.",
        variants:
        [
            new("What falls", ["rain without end", "dry lightning", "snow in summer"]),
            new("What stands under it", ["pillars", "a ring of statues", "a door in the rock"]),
            new("The lightning", ["white", "green"]),
            new("The farmers downwind", ["grateful", "leaving"]),
        ],
        influence: "Resource: Arcane materials (stormglass), found where the lightning strikes the same rock again and again. Quest: what is guarded on the height, or who is punished there.",
        resource: Resource.ArcaneMaterials, resourceVariant: "stormglass", quest: "What is guarded on the height, or who is punished there.");

    public static readonly WonderType StoneArmy = new(
        "stoneArmy", "Stone army", WonderKind.Magical, WonderRarity.Rare,
        description: "A field is full of soldiers of stone, life-size, each different, caught in the middle of a step, with their banners and their horses. Weather has worn the faces of those at the edge.",
        lore: "They marched for a sorcerer-king against another and were stopped between one breath and the next. Old soldiers know the regiment by its shields and salute it. The tale that they will finish their march is told to children.",
        site: new() { PowerAbove = 0, Biomes = [Biome.TemperateGrassland, Biome.ColdSteppe, Biome.Savanna, Biome.ThornScrub], Elevations = [Elevation.FlatLand, Elevation.Lowland] },
        placement: "Supernatural power above zero. Biome Temperate grassland, Cold steppe, Savanna or Thorn scrub. Elevation Flat land or Lowland.",
        variants:
        [
            new("The host", ["a hundred", "thousands"]),
            new("With them", ["horses", "banners", "war beasts"]),
            new("The sign on the shields", ["a sun", "a hand", "a tower"]),
            new("The gap", ["none", "one place in the front rank where nobody stands"]),
        ],
        influence: "Ability: Might +1, in a county whose young drill among the ranks and measure themselves against them. Quest: there is a gap in the front rank, and its soldier is somewhere. Race: Flinchless.",
        abilities: [(Ability.Might, 1)], quest: "There is a gap in the front rank, and its soldier is somewhere.", race: Race.Flinchless);

    public static readonly WonderType HummingStone = new(
        "hummingStone", "Humming stone", WonderKind.Magical, WonderRarity.Uncommon,
        description: "A single smooth pillar of dark stone, taller than a house and of no rock of the country, stands in a clearing. A hand laid on it feels a hum, and at certain hours the hum can be heard.",
        lore: "It was set here to hold something down or to call something in. Animals will not graze near it. Whoever sleeps against it wakes with a skill he did not have and a debt he does not know.",
        site: new() { PowerAbove = 0 },
        placement: "Supernatural power above zero. Any land biome. Any elevation but Ocean.",
        variants:
        [
            new("The stone", ["black", "green", "veined with metal"]),
            new("The hour of the hum", ["dawn", "noon", "the full moon"]),
            new("The animals", ["none come near", "they gather and lie down"]),
            new("The marks on it", ["none", "a line of signs at the height of a hand"]),
        ],
        influence: "Ability: Magic +1, in a county where most have at some time laid a hand on the stone. Quest: someone slept against the stone, and the debt has come due.",
        abilities: [(Ability.Magic, 1)], quest: "Someone slept against the stone, and the debt has come due.");

    public static readonly WonderType RisingFalls = new(
        "risingFalls", "Rising falls", WonderKind.Magical, WonderRarity.Rare,
        description: "At the foot of a cliff a stream leaves its bed and climbs the rock face in a white sheet, to run on from the top. Spray falls upward around it. Fish go up with it.",
        lore: "The stream was once ordered to turn back and obeyed as far as it could. A boat has ridden it, once. The water from the top lightens what it wets.",
        site: new() { FullPower = true, Elevations = [Elevation.Mountains, Elevation.Hills], RiverAtLeast = AnyRiver, RiverBelow = 8, Relief = WonderRelief.Steepest },
        placement: "Supernatural power 1. Elevation Mountains or Hills. A `river` of small flow (below 8), where the height map is steepest. The rivers of the map are not changed: the climb is told.",
        variants:
        [
            new("The height", ["a tower", "a cliff lost in cloud"]),
            new("What goes up with it", ["fish", "leaves", "a boat once"]),
            new("The sound", ["a fall played backwards", "none"]),
            new("What the water does", ["lightens what it wets", "floats in the cup"]),
        ],
        influence: "Ability: Agility +1, in a county that drinks the water from the top and is light on its feet. Quest: the one boat that rode the fall never came down, and its owner is expected.",
        abilities: [(Ability.Agility, 1)], quest: "The one boat that rode the fall never came down, and its owner is expected.");

    public static readonly WonderType MoonPool = new(
        "moonPool", "Moon pool", WonderKind.Magical, WonderRarity.Rare,
        description: "A still round pool in a hollow shows the night sky by day, with stars that are not the stars above it. At the full moon it is as bright as a lamp.",
        lore: "It is a window that was left open. Seers read from it and age quickly. Pearls taken from its mussels shine in the dark.",
        site: new() { PowerAbove = 0.5, Biomes = [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest, Biome.TropicalDryForest, Biome.TropicalRainForest, Biome.Tundra], NoRiver = true },
        placement: "Supernatural power above a half. Biome a forest, or Tundra. Any elevation but Ocean. A hamlet without a `river`. The pool is far smaller than a lake of the map and is told only.",
        variants:
        [
            new("The sky it shows", ["other stars", "tomorrow's sky", "the sky of one night long ago"]),
            new("When it is bright", ["at the full moon", "at the new"]),
            new("Its mussels", ["with pearls", "empty since a theft"]),
            new("The seers", ["a line of them", "one who will not leave"]),
        ],
        influence: "Resource: Arcane materials (moonpearls). Ability: Insight +1, in a county that has all looked into it once.",
        resource: Resource.ArcaneMaterials, resourceVariant: "moonpearls", abilities: [(Ability.Insight, 1)]);

    public static readonly WonderType CrystalField = new(
        "crystalField", "Crystal field", WonderKind.Magical, WonderRarity.Rare,
        description: "In the cold barrens the ground of one hamlet bristles with crystal: spikes the height of a person, plates like standing glass and a hill that rings in the wind. The sun on it blinds. A pale flower grows in the lee of the largest.",
        lore: "It is a winter that set hard and never thawed. It sings the sleepers of the cold to sleep in autumn. Crystal cut from it stays cold in the hand for a year.",
        site: new() { PowerAbove = 0.5, Biomes = [Biome.Tundra, Biome.IceAndSnow] },
        placement: "Supernatural power above a half. Biome Tundra or Ice & snow. Any elevation but Ocean.",
        variants:
        [
            new("The crystal", ["clear", "pale blue", "rose"]),
            new("Its forms", ["spikes", "standing plates", "one ringing hill"]),
            new("Its song", ["in wind only", "at every dusk"]),
            new("The flower", ["one each year", "a bed of them"]),
        ],
        influence: "Resource: Arcane materials (frost-lotus), the pale flower that grows in the lee of the crystal. Quest: the crystal is spreading, a stride a year, towards a village.",
        resource: Resource.ArcaneMaterials, resourceVariant: "frost-lotus", quest: "The crystal is spreading, a stride a year, towards a village.");

    public static readonly WonderType SleepingGiant = new(
        "sleepingGiant", "Sleeping giant", WonderKind.Magical, WonderRarity.Rare,
        description: "A long hill has the plain shape of a person lying down: a shoulder, a hip, a bent knee, and a rock face with a brow and a closed eye. Trees grow on it as on any hill. In a hard frost, mist leaves the rock at the mouth in slow puffs.",
        lore: "It lay down to rest in the Dawn. Nobody quarries there, and the villages around keep their feasts quiet. It has turned over once, and the river still runs in the bed it made.",
        site: new() { PowerAbove = 0, Elevations = [Elevation.Hills] },
        placement: "Supernatural power above zero. Elevation Hills. Any land biome. The shape is told, not cut: the height map is not changed.",
        variants:
        [
            new("How it lies", ["on its side", "on its back", "face down with only a shoulder to see"]),
            new("Its hair, by the biome", ["pines", "birches", "thorn"]),
            new("Its breath", ["in frost only", "every dawn"]),
            new("The rule", ["quiet feasts", "no iron driven into the hill"]),
        ],
        influence: "Ability: Endurance +1, in a county that takes after its hill: slow, strong and long-lived. Quest: the breath is coming faster.",
        abilities: [(Ability.Endurance, 1)], quest: "The breath is coming faster.");

    public static readonly WonderType EverAutumnWood = new(
        "everAutumnWood", "Ever-autumn wood", WonderKind.Magical, WonderRarity.Rare,
        description: "The leaves of one wood are red and gold in every month of the year. They fall and are replaced, and the floor is deep in them. The woods around it keep the seasons.",
        lore: "A year stopped here to wait for someone. The old come to it near their end. Nothing born in the wood grows old inside it, and nothing can stay.",
        site: new() { PowerAbove = 0.5, Biomes = [Biome.TemperateBroadleafForest, Biome.TemperateMixedForest] },
        placement: "Supernatural power above a half. Biome Temperate broadleaf forest or Temperate mixed forest.",
        variants:
        [
            new("The leaves", ["red and gold", "copper", "white"]),
            new("How they fall", ["down", "slowly", "as if through water"]),
            new("Who comes", ["the old", "lovers who want one day to last"]),
            new("What the year waits for", ["a person", "a word"]),
        ],
        influence: "Ability: Beauty +1, in a county whose people walk in the wood and keep their looks longer than their neighbours. Quest: the one the year waits for has come, and the first green leaf has shown. Race: Elves.",
        abilities: [(Ability.Beauty, 1)], quest: "The one the year waits for has come, and the first green leaf has shown.", race: Race.Elf);

    public static readonly WonderType SilentVale = new(
        "silentVale", "Silent vale", WonderKind.Magical, WonderRarity.Rare,
        description: "In one valley there is no sound. A stream runs without a noise, a shout does not leave the mouth, and birds fly over it and not into it. A step past its edge the world is loud again.",
        lore: "Something was said here that must not be repeated, and the valley sees to it. Monks of several beliefs have houses at its edge. Deals made inside it are made by hand and are held to be the most binding.",
        site: new() { PowerAbove = 0.5, Elevations = [Elevation.Hills, Elevation.Mountains] },
        placement: "Supernatural power above a half. Elevation Hills or Mountains. Any land biome.",
        variants:
        [
            new("The edge", ["sharp as a wall", "fading over a hundred strides"]),
            new("The one sound that is heard inside", ["none", "a bell", "one's own name"]),
            new("Who lives at the edge", ["monks", "the deaf of three kingdoms"]),
            new("What was said", ["a name", "a curse", "a promise"]),
        ],
        influence: "Wealth: the great bargains of the kingdom are closed inside it, by hand, and the nearest settlement hosts the parties. Quest: what was said here, and who is trying to learn it.",
        wealth: true, quest: "What was said here, and who is trying to learn it.");

    public static readonly WonderType ShipOnTheMountain = new(
        "shipOnTheMountain", "Ship on the mountain", WonderKind.Magical, WonderRarity.Rare,
        description: "The hull of a great ship lies on a mountain shoulder, far above any water, with its keel in the heather and its ribs open to the sky. The timber is of no tree that grows within a month's journey.",
        lore: "There was a flood, or the ship sailed on something that was not water. Shipwrights climb to it to take its lines. Every people of the sea has a tale of the crew, and no two agree.",
        site: new() { PowerAbove = 0.5, Elevations = [Elevation.Mountains] },
        placement: "Supernatural power above a half. Elevation Mountains. Any land biome. Better in a landlocked kingdom.",
        variants:
        [
            new("The timber", ["black", "white", "red"]),
            new("What is left", ["bare ribs", "a deck", "one mast still standing"]),
            new("The figurehead", ["a woman", "a beast", "cut away"]),
            new("The tale", ["a flood", "a sea that was not water"]),
        ],
        influence: "Ability: Dexterity +1, in a county whose carpenters copy its joints, which no other yard knows. Quest: the log of the ship exists, and it names a harbour.",
        abilities: [(Ability.Dexterity, 1)], quest: "The log of the ship exists, and it names a harbour.");

    public static readonly WonderType Fjord = new(
        "fjord", "Fjord", WonderKind.Natural, WonderRarity.Uncommon,
        description: "Where a river comes out of the mountains, the sea stands in the last of its valley: a narrow arm of dark, still water between walls many hundreds of metres high. Falls come down the sides, and the river enters at the head over a bar of gravel. A ship in it looks like a toy.",
        lore: "The ice cut it, and the sea came in when the ice left. Others say a sea giant dragged his keel here and the river has followed the furrow since. The farm at its head can only be reached by water, and its people count as a folk of their own.",
        site: new() { Coastal = true, Elevations = [Elevation.Mountains], MouthAtLeast = 8 },
        placement: "A coastal hamlet of a Mountains county with a `mouth`, of a navigable river or larger. Any land biome. Told only: the map shows the river mouth, and the height map already gives the walls.",
        variants:
        [
            new("The cold", ["snow on the tops and ice on the water in winter (Tundra, Boreal forest, Ice & snow)", "green walls to the waterline"]),
            new("The water", ["black and clear", "milky green from the river"]),
            new("What stands at the head", ["a single farm", "a boat shed of a people long gone", "nothing"]),
            new("The tale", ["the ice", "the keel of the giant"]),
        ],
        influence: "Wealth: ships shelter and take on water in it in any weather, and a settlement near it lives well off them. Quest: something was sunk in the deepest part on purpose, and the water is too deep and too cold for a diver.",
        wealth: true, quest: "Something was sunk in the deepest part on purpose, and the water is too deep and too cold for a diver.");

    /// <summary>Natural, ancient or magical.</summary>
    public WonderKind Kind { get; }
    /// <summary>Uncommon or rare: the weight of the type among the types that fit a kingdom.</summary>
    public WonderRarity Rarity { get; }
    /// <summary>What one sees.</summary>
    public string Description { get; }
    /// <summary>What people tell about it. It names no race.</summary>
    public string Lore { get; }
    /// <summary>What the type needs of a hamlet.</summary>
    public WonderSite Site { get; }
    /// <summary>What the type needs of a hamlet, in words.</summary>
    public string Placement { get; }
    /// <summary>How the places of the type differ: a place draws one option for each slot.</summary>
    public IReadOnlyList<WonderVariantSlot> Variants { get; }
    /// <summary>What the type does to the game play, in words.</summary>
    public string Influence { get; }
    /// <summary>The wonder raises the wealth of the households of a settlement in its hamlet or a neighbouring one.</summary>
    public bool RaisesWealth { get; }
    /// <summary>The resource the wonder gives its hamlet; null when it gives none, or only an arcane material.</summary>
    public Resource? Resource { get; }
    /// <summary>The variant of <see cref="Resource"/>; null without one.</summary>
    public string? ResourceVariant { get; }
    /// <summary>The arcane material the wonder gives its hamlet where the supernatural power is above zero, in place of <see cref="Resource"/>; null without one.</summary>
    public string? ArcaneVariant { get; }
    /// <summary>What the wonder adds to the abilities of the persons living in its county, fully grown. Empty for most types.</summary>
    public IReadOnlyDictionary<Ability, int> Abilities { get; }
    /// <summary>The race the wonder favours in its county: one of the less well represented races. Null for most types.</summary>
    public Race? Race { get; }
    /// <summary>What a quest could be about. Quest lines are a later feature.</summary>
    public string? Quest { get; }

    private WonderType(
        string id, string name, WonderKind kind, WonderRarity rarity, string description, string lore, WonderSite site, string placement,
        WonderVariantSlot[] variants, string influence, bool wealth = false, Resource? resource = null, string? resourceVariant = null,
        string? arcaneVariant = null, (Ability Ability, int Change)[]? abilities = null, Race? race = null, string? quest = null)
        : base(id, name)
    {
        (Kind, Rarity, Description, Lore, Site, Placement) = (kind, rarity, description, lore, site, placement);
        Variants = Array.AsReadOnly(variants);
        (Influence, RaisesWealth, Resource, ResourceVariant, ArcaneVariant, Race, Quest) =
            (influence, wealth, resource, resourceVariant, arcaneVariant, race, quest);
        Abilities = (abilities ?? []).ToDictionary(a => a.Ability, a => a.Change);
    }
}
