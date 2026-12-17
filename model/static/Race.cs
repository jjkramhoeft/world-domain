namespace model;

/// <summary>
/// A race: a people that can live in the world (society-generation.md section 2 and Appendix A).
/// 28 races, seven of them human peoples; there is no plain human race. A race has the Common
/// name style unless its entry names another: Common for the human races and the races that are
/// their kin or live among them, Exotic for the Elves and the races of the forest, the water and
/// the gods, Dark for the Orcs and the races of harsh land, night and poison. Five races have a
/// height modifier. The colors are listed the dearest or the commonest first.
/// </summary>
public sealed class Race : StaticType<Race>
{
    public static readonly Race Northmen = new(
        "northmen", "Northmen",
        common: 3,
        skills: new Dictionary<Skill, int> { [Skill.Boating] = 1, [Skill.Seamanship] = 1, [Skill.AxesAndMaces] = 1, [Skill.Law] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.IceAndSnow] = 1,
            [Biome.Tundra] = 2,
            [Biome.ColdSteppe] = 1,
            [Biome.BorealForest] = 3,
            [Biome.TemperateGrassland] = 1,
            [Biome.TemperateMixedForest] = 3,
            [Biome.TemperateBroadleafForest] = 1,
            [Biome.TemperateRainForest] = 2,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 2,
            [FactionType.Race] = 1,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 3,
        },
        human: true,
        appreciated: ["dwarf", "hoarkin", "widegaze"],
        hated: ["elf", "hearthbloods"],
        favouriteColors: [Color.Red, Color.Blue, Color.Silver],
        favouredFigures: [Figure.Ship, Figure.StarFigure],
        favouredFauna: [Fauna.Whale, Fauna.Moose, Fauna.Walrus, Fauna.Capercaillie], favouredFlora: [Flora.Spruce, Flora.Birch, Flora.ScotsPine],
        skinColors: [SkinColor.FairNeutral, SkinColor.RuddyFair, SkinColor.VeryFairCool],
        eyeColors: [EyeColor.Blue, EyeColor.Grey, EyeColor.Green],
        hairColors: [HairColor.Flaxen, HairColor.GoldenBlond, HairColor.Sandy, HairColor.LightBrown, HairColor.CopperRed, HairColor.Auburn],
        heightCm: 180, build: 25,
        convictions: new Dictionary<Conviction, int> { [Conviction.Freedom] = 15, [Conviction.Law] = 10 },
        description:
        "Tall, long in the leg and heavy in the shoulder. The skin is fair and burns before it browns. " +
        "Hair runs from flaxen through red to light brown and is worn long and combed daily. Men braid their beards. " +
        "Eyes are blue, grey or green. They dress in wool and linen under a fur-lined cloak pinned at one shoulder, " +
        "and wear their wealth as silver arm-rings that are cut up when a payment falls due.",
        lore:
        "Before the Ashen Years the Northmen were forest farmers and fishers at the cold edge of the ploughed world, " +
        "living on rye, barley, cattle and herring. They call the Ashen Years the Great Winter: three winters with no summer between them, " +
        "and four more years of bad hay. A farm that fed ten now fed four. The younger sons took the boats that " +
        "had been built for fishing and went to find out who still had grain. Some traded furs, amber and walrus ivory for it. " +
        "Some took it. Most did both on the same voyage, and the choice depended on how well the town was walled." + "\n\n" +
        "The hunger ended, and the sea-road did not. Their shallow clinker-built ships can cross open water, " +
        "run up a river and be dragged over a watershed, so Northmen turned up far inland as traders, settlers of empty coasts, " +
        "and hired guards of kings who trusted no one born nearby.\n\nThey hold that the world is the upturned hull of a ship, " +
        "built by the first Shipwright: the sky is its planking and the stars are the rivets. One day it will be righted and launched, " +
        "and those who died well will row it. A person who dies in bed can still earn a bench by being remembered, " +
        "which is why they carve stones for kin who died abroad and why a good poet eats at the high table.",
        portrait:
        "A long, strong-boned face with a high brow, a straight nose and a firm chin, on a sturdy neck. " +
        "The skin is wind-reddened across the cheeks and the nose. The hair is straight or lightly waved.",
        fullBody:
        "A tall, big-framed body with long legs, broad shoulders and large hands, " +
        "tall and strongly built for a man or for a woman."
        );

    public static readonly Race Midlanders = new(
        "midlanders", "Midlanders",
        common: 3.5,
        skills: new Dictionary<Skill, int> { [Skill.Etiquette] = 1, [Skill.Heraldry] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.ColdSteppe] = 1,
            [Biome.BorealForest] = 1,
            [Biome.TemperateGrassland] = 3,
            [Biome.WoodlandAndShrubland] = 2,
            [Biome.TemperateMixedForest] = 2,
            [Biome.TemperateBroadleafForest] = 3,
            [Biome.TemperateRainForest] = 2,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 3,
            [FactionType.Race] = 1,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 2,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 2,
        },
        human: true,
        appreciated: ["halfling", "dwarf", "gnome", "flinchless", "catfolk"],
        hated: ["northmen", "grassRiders", "elf"],
        favouriteColors: [Color.Blue, Color.Red, Color.Gold, Color.Green],
        favouredFigures: [Figure.Crown, Figure.Tower],
        favouredFauna: [Fauna.RedDeer, Fauna.GreyWolf, Fauna.Aurochs], favouredFlora: [Flora.Flax, Flora.Lavender],
        skinColors: [SkinColor.FairNeutral, SkinColor.LightBeigeWarm, SkinColor.RuddyFair, SkinColor.Olive, SkinColor.VeryFairCool],
        eyeColors: [EyeColor.EarthBrown, EyeColor.ClearBrown, EyeColor.Blue, EyeColor.Grey, EyeColor.HazelGreen, EyeColor.Green, EyeColor.Amber, EyeColor.Jet],
        hairColors: [HairColor.DarkBrown, HairColor.LightBrown, HairColor.Chestnut, HairColor.Sandy, HairColor.Black, HairColor.GoldenBlond, HairColor.SoftBlack, HairColor.Auburn, HairColor.CopperRed, HairColor.Flaxen],
        heightCm: 173, build: 23.5,
        convictions: new Dictionary<Conviction, int> { [Conviction.Faith] = 10, [Conviction.Family] = 10, [Conviction.Tradition] = 5 },
        description:
            "Middling in height and build, and mixed in coloring: skin from fair to olive, hair from blond to " +
            "black, straight or curled, eyes of any color. " +
            "A crowd of Midlanders looks like several peoples, which it once was. " +
            "Rank shows in the clothes. " +
            "Peasants wear undyed wool and wooden shoes. " +
            "Townsfolk wear dyed cloth cut to the fashion of their guild. " +
            "The nobility wear fur trim, long sleeves and a coat of arms.",
        lore:
            "The Midlanders are the people of the old provinces. " +
            "When an Old Realm ruled the temperate plains, their ancestors were its farmers, soldiers and clerks, " +
            "drawn from many conquered tribes and taught one script and one law. " +
            "When the Realm broke in the Ashen Years they stayed where they were. " +
            "The roads were still there, and the bridges, the boundary stones and the habit of writing things " +
            "down. " +
            "The sorcery was gone. " +
            "What grew over the ruins was smaller and tougher: a lord with a wooden tower and a dozen horsemen, " +
            "who protected the villages in his sight and took a share of their harvest for it.\n\n" +
            "Everything since has been built up from that bargain. " +
            "Lords swore to greater lords, and the greatest called themselves kings. " +
            "Each Midlander kingdom claims to be the true successor of the Realm and keeps a little of its " +
            "ceremony: a crown, an anointing, a court language no peasant speaks. " +
            "Their histories are full of the wish to put the Realm back together and the wars fought over who " +
            "would hold it.\n\n" +
            "The Midlanders are also the people of the heavy plough. " +
            "Eight oxen and an iron share turn the wet clay that lighter ploughs cannot, and that opened the " +
            "forest lowlands to grain. " +
            "Their saying is that land unploughed is land unfinished. " +
            "The Elves have another word for it.",
        portrait:
            "An ordinary, open face with soft, rounded features, a medium nose and a plain, sturdy neck. " +
            "Nothing about the face is marked or unusual.",
        fullBody:
            "A body of middling height and middling build, neither tall nor short, with ordinary proportions, " +
            "solid shoulders and plain working hands.");

    public static readonly Race SaltroadFolk = new(
        "saltroadFolk", "Saltroad folk",
        common: 2.5,
        skills: new Dictionary<Skill, int> { [Skill.Caravaneering] = 2, [Skill.DesertCraft] = 2, [Skill.ReadingAndWriting] = 0, [Skill.Reckoning] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.ColdDesert] = 2,
            [Biome.TemperateGrassland] = 1,
            [Biome.WoodlandAndShrubland] = 2,
            [Biome.HotDesert] = 3,
            [Biome.ThornScrub] = 3,
            [Biome.Savanna] = 2,
            [Biome.TropicalDryForest] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 2,
            [FactionType.Race] = 2,
            [FactionType.Vocation] = 3,
            [FactionType.Belief] = 2,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 1,
        },
        human: true,
        appreciated: ["sunlanders", "duskreaders", "lanternkin", "noonfolk", "catfolk"],
        hated: ["grassRiders", "orc"],
        favouriteColors: [Color.Indigo, Color.White, Color.Ochre],
        favouredFigures: [Figure.River, Figure.SaltCrystal],
        favouredFauna: [Fauna.GoldDiggingAnt],
        skinColors: [SkinColor.RedBrown, SkinColor.LightBrownGolden, SkinColor.DeepRedBrown],
        eyeColors: [EyeColor.EarthBrown, EyeColor.Green, EyeColor.Amber],
        hairColors: [HairColor.Black, HairColor.SoftBlack, HairColor.DarkBrown],
        heightCm: 175, build: 21.5,
        convictions: new Dictionary<Conviction, int> { [Conviction.Wealth] = 15, [Conviction.Family] = 10, [Conviction.Knowledge] = 10, [Conviction.Faith] = 5 },
        description:
            "Lean, fine-boned and long in the limb, built to shed heat. " +
            "The skin runs from light brown at the cooler coasts to a deep red-brown in the far desert and the " +
            "highlands. " +
            "Hair is black or dark brown, wavy to tightly curled. " +
            "Eyes are dark brown, now and then green or amber. " +
            "They wear loose robes in layers and a long cloth wound as turban and veil. " +
            "Among the desert clans it is the men who veil their faces, and a man of standing is never seen " +
            "without it.",
        lore:
            "The Saltroad folk say their cities are older than the Old Realms, and the ruins bear them out. " +
            "Along the one great river of a desert country their ancestors built in stone before anyone else did, " +
            "and counted years by the river's flood. " +
            "When the sorcerer-kings rose elsewhere, the desert was too wide to be worth conquering and too hard " +
            "to cross without a guide. " +
            "That has been the fortune of the Saltroad folk ever since: they live on land nobody else can use, " +
            "and they own the way across it.\n\n" +
            "The way is the salt road. " +
            "South of the desert lie the gold fields of the Sunlanders, where salt is scarce enough to be weighed " +
            "against gold. " +
            "North of it are the coasts that want gold. " +
            "Between them are forty days of sand and a chain of wells that only the desert clans can find. " +
            "A caravan of a thousand camels carries slabs of salt south and comes back with gold, ivory and kola " +
            "nuts, and every oasis on the route takes its fee.\n\n" +
            "In the Ashen Years the desert suffered least, since it had no harvest to lose. " +
            "Scholars fled to the oasis towns with their books, and the towns have been places of learning since. " +
            "A Saltroad library is a family's treasure, walled into the house and passed down. " +
            "They follow one unseen god, whose law is written, and whose judges are the scholars. " +
            "In the dry highlands an older rite survives, with priest-kings and temples cut down into the living " +
            "rock.",
        portrait:
            "A long, narrow, fine-boned face with high cheekbones, a slender high-bridged nose, dark arched brows " +
            "and deep-set eyes under heavy lids. " +
            "The neck is long and slender. " +
            "The hair is wavy to tightly curled.",
        fullBody:
            "A lean, long-limbed body with narrow shoulders and hips, slender wrists and ankles and long hands: " +
            "spare and upright, with no heaviness anywhere.");

    public static readonly Race Sunlanders = new(
        "sunlanders", "Sunlanders",
        common: 4,
        skills: new Dictionary<Skill, int> { [Skill.AnimalHandling] = 1, [Skill.SpearsAndPolearms] = 1, [Skill.Performance] = 1, [Skill.History] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.HotDesert] = 1,
            [Biome.ThornScrub] = 2,
            [Biome.Savanna] = 3,
            [Biome.TropicalDryForest] = 3,
            [Biome.TropicalRainForest] = 2,
            [Biome.Mangrove] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 3,
            [FactionType.Race] = 2,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 2,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 2,
        },
        human: true,
        appreciated: ["saltroadFolk", "noonfolk", "boughwalkers", "twofold", "catfolk"],
        hated: ["orc", "brinefolk"],
        favouriteColors: [Color.Indigo, Color.Gold, Color.Red, Color.Orange],
        favouredFigures: [Figure.Sun, Figure.Spear],
        favouredFauna: [Fauna.Lion, Fauna.AfricanElephant, Fauna.Cattle, Fauna.Leopard], favouredFlora: [Flora.Baobab, Flora.Acacia, Flora.Sorghum],
        skinColors: [SkinColor.DarkBrownWarm, SkinColor.DeepBrownCool],
        eyeColors: [EyeColor.EarthBrown, EyeColor.Jet],
        hairColors: [HairColor.Black],
        heightCm: 176, build: 22.5,
        convictions: new Dictionary<Conviction, int> { [Conviction.Family] = 15, [Conviction.Tradition] = 15 },
        description:
            "The Sunlanders vary more in build than any other human race. " +
            "The cattle herders of the open grass are among the tallest people in the world, slender and " +
            "long-legged. " +
            "The farmers of the forest edge are of middling height and strongly built, and the hunters of the " +
            "deep forest are short and light. " +
            "The skin runs from dark brown to a black with a blue sheen. " +
            "Hair is black and tightly coiled, and is braided, shaved in patterns or built up with clay and beads " +
            "to show age, rank and home. " +
            "Dress is wrapped cotton in strong dyes, indigo first among them.",
        lore:
            "The Sunlanders hold that they were the first to draw iron from stone, and nobody has proof against " +
            "it. " +
            "Their smiths smelted in tall clay furnaces while the Old Realms were still working bronze. " +
            "A Sunlander smith is more than a craftsman: he commands fire, makes the hoe and the spear, and is " +
            "feared and honoured like a priest. " +
            "In many of their kingdoms the first king is remembered as a smith.\n\n" +
            "Iron cleared the forest edge and armed the grassland, and gold paid for the rest. " +
            "The gold fields lie in Sunlander country, washed from river gravel and dug from shallow pits. " +
            "The kings who held them grew rich enough that one, on a journey, gave away so much gold that its " +
            "price fell for a generation. " +
            "That is the tale the Saltroad folk tell, and the Sunlanders do not deny it.\n\n" +
            "The Old Realms never ruled them. " +
            "A fly of the wet forest kills horses and cattle with a sleeping sickness, and no mounted army could " +
            "pass it. " +
            "So the grassland built empires on cavalry, and the forest built walled city-states that no cavalry " +
            "could reach. " +
            "In the Ashen Years the rains failed, the herders moved south and east, and the kingdoms they met or " +
            "founded on the way make up the Sunlander lands today.\n\n" +
            "Little of this is written down. " +
            "It is kept by the praise-singers, a hereditary class who hold the genealogy and deeds of every great " +
            "family in memory and sing them on demand. " +
            "A king without a praise-singer has no past.",
        portrait:
            "A face with full lips, a broad nose, high rounded cheekbones and a smooth, high forehead. " +
            "The skin is very dark and even, with a soft sheen. " +
            "The hair is black and tightly coiled.",
        fullBody:
            "A well-proportioned, upright body with long legs, square shoulders, a straight back and long, strong " +
            "hands.");

    public static readonly Race GrassRiders = new(
        "grassRiders", "Grass riders",
        common: 3,
        skills: new Dictionary<Skill, int> { [Skill.Riding] = 2, [Skill.AnimalHandling] = 1, [Skill.Bows] = 1, [Skill.MountedFighting] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.Tundra] = 1,
            [Biome.ColdSteppe] = 3,
            [Biome.BorealForest] = 1,
            [Biome.ColdDesert] = 2,
            [Biome.TemperateGrassland] = 3,
            [Biome.WoodlandAndShrubland] = 1,
            [Biome.HotDesert] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 2,
            [FactionType.Race] = 3,
            [FactionType.Vocation] = 1,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 0,
        },
        human: true,
        appreciated: ["widegaze", "brinefolk"],
        hated: ["orc", "canalFolk", "saltroadFolk"],
        favouriteColors: [Color.SkyBlue, Color.Red, Color.Gold],
        favouredFigures: [Figure.Bow, Figure.Standard],
        favouredFauna: [Fauna.Horse, Fauna.GoldenEagle, Fauna.GreyWolf, Fauna.Griffin], favouredFlora: [Flora.FeatherGrass, Flora.Tulip],
        skinColors: [SkinColor.WeatheredBronze, SkinColor.GoldenTan],
        eyeColors: [EyeColor.EarthBrown, EyeColor.Jet],
        hairColors: [HairColor.Black],
        heightCm: 167, build: 25,
        convictions: new Dictionary<Conviction, int> { [Conviction.Power] = 15, [Conviction.Law] = 10, [Conviction.Freedom] = 10 },
        description:
            "Compact, deep-chested and bow-legged from a life on horseback, with broad faces, high cheekbones and " +
            "narrow dark eyes creased against wind and glare. " +
            "The skin is tan to bronze and weathered early. " +
            "Hair is straight and black, and men shave the crown and braid what is left behind the ears. " +
            "Both sexes wear a long wrapped coat belted at the waist, felt boots and a fur hat, and carry a bow " +
            "case and a knife.",
        lore:
            "The steppe cannot be ploughed. " +
            "It has grass, and what turns grass into a living is the horse, the sheep and the will to move. " +
            "The Grass riders have lived that way since the Dawn: a few families and their herds, shifting camp " +
            "four or five times a year, each clan at feud or at marriage with the next.\n\n" +
            "Their history has one shape, which repeats. " +
            "For generations the clans raid each other and the farmers at the steppe's edge, and no one outside " +
            "pays them much attention. " +
            "Then a leader appears who can make the clans obey. " +
            "He breaks up the old clans and sorts the fighting men into tens, hundreds and thousands under " +
            "officers chosen for merit. " +
            "He gives one written law for everyone. " +
            "In a few years he has an army in which every man has three remounts and can shoot from the saddle at " +
            "a gallop, and no farming kingdom can stand against it. " +
            "The Old Realms paid tribute to such khans. " +
            "The Ashen Years, which killed the herds and drove the clans outward together, broke the realms that " +
            "still stood.\n\n" +
            "Then the khan dies, his heirs divide the conquests, and within a few generations each is ruling " +
            "farmers from a palace and is a steppe lord in name only. " +
            "The clans at home begin again. " +
            "Every Grass rider knows the shape and believes the next khan will be the one whose realm holds.\n\n" +
            "They worship the Sky, which is everywhere and needs no temple. " +
            "A shaman speaks to the lesser spirits for a fee. " +
            "They care little what conquered people believe, tax every faith alike and enjoy setting priests to " +
            "argue before the khan.",
        portrait:
            "A broad, flat face with high, wide cheekbones, a low nose bridge and narrow dark eyes with a fold at " +
            "the inner corner, creased at the outer corners from wind and glare. " +
            "The skin is weathered, with wind-reddened cheeks. " +
            "The neck is short and strong. " +
            "The hair is thick and straight.",
        fullBody:
            "A compact, stocky body with a deep barrel chest, a short thick trunk, strong thighs and short, bowed " +
            "legs from a life on horseback.");

    public static readonly Race Rainkeepers = new(
        "rainkeepers", "Rainkeepers",
        common: 4,
        skills: new Dictionary<Skill, int> { [Skill.Boating] = 1, [Skill.WeatherLore] = 2, [Skill.Engineering] = 0 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.TemperateBroadleafForest] = 1,
            [Biome.ThornScrub] = 1,
            [Biome.Savanna] = 2,
            [Biome.TropicalDryForest] = 3,
            [Biome.TropicalRainForest] = 2,
            [Biome.Mangrove] = 2,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 2,
            [FactionType.Race] = 1,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 3,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 2,
        },
        human: true,
        appreciated: ["boughwalkers", "saltroadFolk", "shoalfolk", "catfolk"],
        hated: ["canalFolk", "twofold"],
        favouriteColors: [Color.Saffron, Color.Crimson, Color.Green, Color.Rose],
        favouredFigures: [Figure.Raincloud, Figure.River],
        favouredFauna: [Fauna.Tiger, Fauna.AsianElephant, Fauna.Peafowl, Fauna.Cobra], favouredFlora: [Flora.Lotus, Flora.BanyanAndSacredFig, Flora.Mango],
        skinColors: [SkinColor.MediumBrownNeutral, SkinColor.LightBrownGolden, SkinColor.DarkBrownWarm],
        eyeColors: [EyeColor.EarthBrown, EyeColor.Jet],
        hairColors: [HairColor.Black, HairColor.SoftBlack],
        heightCm: 167, build: 21.5,
        convictions: new Dictionary<Conviction, int> { [Conviction.Tradition] = 20, [Conviction.Faith] = 15, [Conviction.Freedom] = -15, [Conviction.Nature] = 10 },
        description:
            "Slight to middling in height and fine-featured. " +
            "The skin runs from a light wheat-brown to very dark brown, often within one town. " +
            "Hair is black, straight or wavy, oiled, and worn long by both sexes. " +
            "Eyes are large and dark. " +
            "Dress is unsewn cotton: a length of cloth wrapped and pleated at the waist for a man, a longer one " +
            "drawn over the shoulder for a woman, in colors that tell the wearer's community. " +
            "A mark of colored paste on the brow shows which god the wearer follows.",
        lore:
            "The monsoon lands get a year's rain in three months and none in the other nine. " +
            "The Rainkeepers became a people when they learned to hold on to it. " +
            "They dammed a shallow valley with an earth bank to make a reservoir, then another below it to catch " +
            "the overflow, and another below that. " +
            "A chain of reservoirs feeds rice fields through the dry season, and the kingdom that builds the " +
            "chains can feed cities. " +
            "Their kings are judged by their dams, and the proudest boast in their inscriptions is that not one " +
            "drop reaches the sea without first serving the people.\n\n" +
            "The Old Realms traded with them and did not conquer them. " +
            "Their own empires rose and fell on the rain: a run of bad monsoons broke more dynasties than any " +
            "enemy. " +
            "The Ashen Years stopped the rain for three seasons. " +
            "The cities emptied and the forest took the canals. " +
            "What the Rainkeepers rebuilt afterwards was a land of many middling kingdoms, each around a temple " +
            "town.\n\n" +
            "Their thought runs to great spans of time. " +
            "They hold that the world is made, destroyed and made again in cycles of millions of years, and that " +
            "a soul is reborn through many lives, higher or lower by its deeds, until it wins release. " +
            "They have a thousand gods, whom their teachers call so many faces of one. " +
            "Their epics are the longest poems in the world. " +
            "Their scholars gave the world its numerals, the zero and the game of kings.",
        portrait:
            "A fine-featured oval face with large, dark, almond-shaped eyes under thick dark brows and lashes, a " +
            "straight slender nose and full lips. " +
            "The neck is slender. " +
            "The hair is thick, glossy with oil, and straight or wavy. " +
            "A small mark of colored paste is worn on the brow between the eyes.",
        fullBody:
            "A slight, fine-boned body of small to middling height, with narrow shoulders, slim arms and legs and " +
            "small hands and feet.");

    public static readonly Race CanalFolk = new(
        "canalFolk", "Canal folk",
        common: 3.25,
        skills: new Dictionary<Skill, int> { [Skill.Boating] = 2, [Skill.Etiquette] = 1, [Skill.ReadingAndWriting] = 0, [Skill.Engineering] = 0 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.ColdSteppe] = 1,
            [Biome.TemperateGrassland] = 2,
            [Biome.WoodlandAndShrubland] = 1,
            [Biome.TemperateMixedForest] = 2,
            [Biome.TemperateBroadleafForest] = 3,
            [Biome.TemperateRainForest] = 3,
            [Biome.TropicalDryForest] = 2,
            [Biome.TropicalRainForest] = 1,
            [Biome.Mangrove] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 2,
            [FactionType.Race] = 1,
            [FactionType.Vocation] = 3,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 1,
        },
        human: true,
        appreciated: ["lanternkin", "gnome", "dwarf", "catfolk"],
        hated: ["grassRiders", "elf", "shoalfolk"],
        favouriteColors: [Color.Red, Color.Yellow, Color.Teal],
        favouredFigures: [Figure.Throne, Figure.Bridge],
        favouredFauna: [Fauna.Otter, Fauna.Silkworm], favouredFlora: [Flora.Peony, Flora.Bamboo, Flora.Mulberry],
        skinColors: [SkinColor.GoldenTan, SkinColor.LightBeigeWarm],
        eyeColors: [EyeColor.EarthBrown, EyeColor.Jet],
        hairColors: [HairColor.Black],
        heightCm: 169, build: 22,
        convictions: new Dictionary<Conviction, int> { [Conviction.Knowledge] = 20, [Conviction.Family] = 15, [Conviction.Law] = 10, [Conviction.Tradition] = 10 },
        description:
            "Middling in height, slender in the south and sturdier in the north. " +
            "The skin runs from pale tan to golden-brown. " +
            "Hair is straight and black, never cut, and worn in a topknot under a cap. " +
            "Eyes are dark and narrow-lidded. " +
            "Dress is a robe crossed left over right and tied with a sash. " +
            "Farmers wear hemp or cotton and a wide straw hat. " +
            "Officials wear silk in the color of their grade, with a square badge on the chest that shows their " +
            "rank to anyone who can read it.",
        lore:
            "The Canal folk live on river plains that flood. " +
            "Their first hero was an engineer who tamed the flood by digging channels to lead the water away, " +
            "after his father had failed with dams. " +
            "The lesson shaped everything after: water is managed by many people working to one plan for many " +
            "years, and that needs someone to keep the plan. " +
            "So they have the oldest continuous state in the world, built to maintain dikes, canals and " +
            "granaries.\n\n" +
            "They call that state the Realm, and they hold that there is only one. " +
            "Heaven grants its mandate to a ruling house for as long as the house rules well. " +
            "Floods, famines and rebellions are signs that the mandate has been withdrawn, and whoever then wins " +
            "the throne has received it. " +
            "So a dynasty may fall, and the Realm goes on. " +
            "The Canal folk alone among peoples say that their Old Realm never ended. " +
            "It lost its sorcery in the Ashen Years and kept its files.\n\n" +
            "In the Scattered Age the throne is disputed or empty, and each Canal folk state is ruled by a " +
            "governor or king who holds it, by his own account, in trust for the emperor to come. " +
            "All of them keep the same calendar, script, weights and ritual, so that the pieces will fit when " +
            "they are put back together.\n\n" +
            "Their teaching is about conduct, not gods: the duty of child to parent, subject to ruler, younger to " +
            "elder, and the duty of the ruler to deserve it. " +
            "Ancestors are fed and informed at the family altar. " +
            "Other faiths are welcome so long as they do not question the order.",
        portrait:
            "A smooth oval face with a low nose bridge, a small straight nose, flat high cheekbones and dark, " +
            "narrow eyes with a single-lidded fold. " +
            "The skin is smooth and even. " +
            "The hair is thick, glossy and perfectly straight.",
        fullBody:
            "A slender body of middling height, with narrow sloping shoulders, a straight carriage and small, " +
            "neat hands.");

    public static readonly Race Elf = new(
        "elf", "Elves",
        common: 4,
        skills: new Dictionary<Skill, int> { [Skill.ForestCraft] = 2, [Skill.Herbalism] = 1, [Skill.Bows] = 2, [Skill.Sneaking] = 1, [Skill.History] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.BorealForest] = 2,
            [Biome.TemperateGrassland] = 1,
            [Biome.WoodlandAndShrubland] = 1,
            [Biome.TemperateMixedForest] = 3,
            [Biome.TemperateBroadleafForest] = 3,
            [Biome.TemperateRainForest] = 3,
            [Biome.TropicalDryForest] = 1,
            [Biome.TropicalRainForest] = 2,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 2,
            [FactionType.Race] = 3,
            [FactionType.Vocation] = 1,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 2,
            [FactionType.Place] = 1,
        },
        nameStyle: NameStyle.Exotic,
        heightModifier: OnlyBelow(200),
        appreciated: ["halfling", "swiftborn", "amberbloods"],
        hated: ["midlanders", "canalFolk", "dwarf"],
        favouriteColors: [Color.ForestGreen, Color.Grey, Color.Brown, Color.Silver],
        favouredFigures: [Figure.Moon, Figure.StarFigure],
        favouredFauna: [Fauna.HercynianStag, Fauna.RedSquirrel], favouredFlora: [Flora.Yew, Flora.GiantConifers, Flora.ElvenSapflower],
        skinColors: [SkinColor.FairNeutral, SkinColor.VeryFairCool, SkinColor.MediumBrownNeutral, SkinColor.DarkBrownWarm],
        eyeColors: [EyeColor.Green, EyeColor.Gold, EyeColor.Grey],
        hairColors: [HairColor.DarkBrown, HairColor.Chestnut, HairColor.SilverWhite, HairColor.Black],
        heightCm: 195, build: 20.5, grownAge: 80, lifespan: 550,
        abilities: new Dictionary<Ability, int> { [Ability.Attunement] = 2, [Ability.Dexterity] = 1, [Ability.Wits] = 1, [Ability.Beauty] = 1, [Ability.Might] = -1 },
        facets: new Dictionary<Facet, int> { [Facet.Temper] = -15, [Facet.Seriousness] = 10, [Facet.Honesty] = 10, [Facet.Boldness] = -10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Nature] = 20, [Conviction.Tradition] = 20, [Conviction.Law] = 10, [Conviction.Wealth] = -10 },
        description:
            "A head taller than most humans and lighter in build, with long hands and a way of standing entirely " +
            "still. " +
            "The ears rise to a point. " +
            "The face is fine-boned and shows no age after the thirtieth year: an Elf of four hundred has a " +
            "smooth brow and old eyes. " +
            "Coloring follows the forest. " +
            "Elves of the cold woods are pale and silver-haired, those of the oak woods brown-haired and " +
            "green-eyed, those of the warm forests dark and gold-eyed. " +
            "They dress in greens, greys and browns that are hard to see between trees.",
        lore:
            "The Elves say the temperate world was once forest from shore to shore and that they planted a good " +
            "part of it. " +
            "It may be so. " +
            "An Elf thinks nothing of setting an acorn where a hall will be wanted in two hundred years. " +
            "In the Dawn they tended the woods as a farmer tends a field, but on a rotation of centuries. " +
            "They thinned and coppiced, moved saplings, bred trees for nuts and fruit, and grew their halls from " +
            "living trunks.\n\n" +
            "Then humans came with fire and the plough. " +
            "The Elves did not at first understand that a people could clear land and never let it grow back. " +
            "By the time of the Old Realms they understood it well. " +
            "The Realms cut whole forests for fleets and furnaces, and the Elves fought them in a string of wars " +
            "that each lasted one human generation and that the Elves count as a single war, not yet over. " +
            "They also taught the first sorcerer-kings. " +
            "Elves do not like to be reminded of it.\n\n" +
            "In the Ashen Years the old forest lived on its stored strength while the grain fields died. " +
            "Some elven houses opened their stores of nuts and dried fruit to the starving farmers at the forest " +
            "edge. " +
            "Others closed the paths. " +
            "That choice still divides them into the Open houses and the Closed, and it still decides how each " +
            "forest is regarded by its neighbours.\n\n" +
            "They are few and grow fewer. " +
            "A couple may have two children in five centuries, and a war that kills fifty is a disaster that " +
            "takes three hundred years to mend.",
        portrait:
            "Long ears that rise to a sharp point and stand clear of the hair. " +
            "A long, narrow, fine-boned face with high cheekbones, a slim straight nose, a pointed chin and " +
            "slanted, almond-shaped eyes. " +
            "The skin is smooth, and the neck is long and slender.",
        fullBody:
            "A very tall, slender, light-built body, a head taller than a human, with long legs, long arms, " +
            "narrow shoulders and hips and long, fine hands. " +
            "The figure stands perfectly straight and still. " +
            "The pointed ears show.");

    public static readonly Race Dwarf = new(
        "dwarf", "Dwarves",
        common: 7,
        skills: new Dictionary<Skill, int> { [Skill.Riding] = -1, [Skill.Swimming] = -2, [Skill.ReadingAndWriting] = 0, [Skill.Law] = 1, [Skill.Engineering] = 1, [Skill.Appraisal] = 2 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.IceAndSnow] = 1,
            [Biome.Tundra] = 2,
            [Biome.ColdSteppe] = 1,
            [Biome.BorealForest] = 2,
            [Biome.ColdDesert] = 1,
            [Biome.TemperateGrassland] = 1,
            [Biome.WoodlandAndShrubland] = 1,
            [Biome.TemperateMixedForest] = 2,
            [Biome.TemperateBroadleafForest] = 1,
            [Biome.TemperateRainForest] = 1,
            [Biome.Volcano] = 3,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 1,
            [FactionType.Race] = 3,
            [FactionType.Vocation] = 3,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 1,
        },
        heightModifier: OnlyFrom(200),
        appreciated: ["gnome", "hearthbloods", "northmen", "midlanders"],
        hated: ["orc", "elf", "amberbloods"],
        favouriteColors: [Color.Gold, Color.Russet, Color.Black],
        favouredFigures: [Figure.Mountain, Figure.Portcullis],
        favouredFauna: [Fauna.WildSheepAndIbex, Fauna.SnowLeopard, Fauna.HillDrake, Fauna.Griffin], favouredFlora: [Flora.GentianAndArnica, Flora.Glowcap],
        skinColors: [SkinColor.SeamedRuddy, SkinColor.SeamedBrown],
        eyeColors: [EyeColor.EarthBrown, EyeColor.ClearBrown, EyeColor.Grey],
        hairColors: [HairColor.DarkBrown, HairColor.Black, HairColor.Auburn, HairColor.CopperRed, HairColor.Chestnut],
        heightCm: 130, build: 38, grownAge: 40, lifespan: 250,
        abilities: new Dictionary<Ability, int> { [Ability.Endurance] = 2, [Ability.Might] = 1, [Ability.Dexterity] = 1, [Ability.Agility] = -2 },
        facets: new Dictionary<Facet, int> { [Facet.Discipline] = 15, [Facet.Honesty] = 15, [Facet.Greed] = 10, [Facet.Seriousness] = 10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Law] = 20, [Conviction.Wealth] = 15, [Conviction.Family] = 15, [Conviction.Tradition] = 15 },
        description:
            "Four to four and a half feet tall and nearly as broad, with thick wrists, big hands and a heavy " +
            "brow. " +
            "The skin is ruddy or brown and seamed like worked leather. " +
            "Both men and women grow beards, which are braided and ringed to show clan, craft and standing, so " +
            "outsiders often cannot tell the sexes apart and Dwarves see no reason to help them. " +
            "They see well in very little light. " +
            "They dress in leather and thick wool and are rarely without a tool on the belt.",
        lore:
            "The Dwarves hold that the first of them were not born. " +
            "They woke inside the rock and dug their way out, and the urge to dig is the memory of it. " +
            "They have a sense no other race has: a Dwarf feels the depth, the direction and the grain of the " +
            "stone around him, and is never lost underground.\n\n" +
            "Through the Dawn and the Old Realms they went deeper. " +
            "A hold begins as a mine and becomes a city: halls, forges, cisterns and tombs cut into a mountain " +
            "behind one gate. " +
            "The sorcerer-kings never ruled them, since a hold cannot be taken except by starving it, and the " +
            "Realms wanted dwarven steel more than dwarven obedience. " +
            "They paid in grain. " +
            "For a thousand years the holds grew rich and stopped keeping fields.\n\n" +
            "Then the Ashen Years came and the grain carts did not. " +
            "The Dwarves call this the Hungry Gate. " +
            "Holds that had never been breached starved behind their own doors. " +
            "Others opened the gate and sent their people out as smiths, masons and soldiers to anyone who could " +
            "feed them. " +
            "The holds that came through drew two lessons, which are now law in all of them. " +
            "Every hold keeps seven years of grain in sealed halls. " +
            "And every hold keeps treaties with the farmers below it, and honours them to the grain.",
        portrait:
            "A broad, heavy face with a jutting brow, a large wide nose, deep-set eyes and thick eyebrows. " +
            "The skin is seamed and creased like worked leather. " +
            "The head sits on a short, thick neck and very wide shoulders.",
        fullBody:
            "A very short and very broad body, about three quarters of the height of a human and nearly as wide " +
            "as it is tall, with a wide, deep trunk, a thick waist, short sturdy legs, long strong arms, thick " +
            "wrists and big square hands. " +
            "The head is large for the body.");

    public static readonly Race Halfling = new(
        "halfling", "Halflings",
        common: 2,
        skills: new Dictionary<Skill, int> { [Skill.Boating] = 1, [Skill.Throwing] = 1, [Skill.Sneaking] = 1, [Skill.Hiding] = 2, [Skill.Carousing] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.ColdSteppe] = 1,
            [Biome.BorealForest] = 1,
            [Biome.TemperateGrassland] = 3,
            [Biome.WoodlandAndShrubland] = 3,
            [Biome.TemperateMixedForest] = 2,
            [Biome.TemperateBroadleafForest] = 2,
            [Biome.TemperateRainForest] = 1,
            [Biome.Savanna] = 1,
            [Biome.TropicalDryForest] = 1,
            [Biome.TropicalRainForest] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 2,
            [FactionType.Race] = 1,
            [FactionType.Vocation] = 1,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 0,
            [FactionType.Place] = 3,
        },
        appreciated: ["midlanders", "elf", "gnome", "swiftborn", "catfolk"],
        hated: ["orc", "grassRiders"],
        favouriteColors: [Color.Yellow, Color.Green, Color.Red],
        favouredFigures: [Figure.Hive],
        favouredFauna: [Fauna.Honeybee, Fauna.RedFox, Fauna.Tortoise, Fauna.Waterfowl], favouredFlora: [Flora.Apple, Flora.Hawthorn, Flora.CloverAndLucerne],
        skinColors: [SkinColor.FairNeutral, SkinColor.RuddyFair, SkinColor.LightBeigeWarm],
        eyeColors: [EyeColor.ClearBrown, EyeColor.HazelGreen, EyeColor.Blue],
        hairColors: [HairColor.DarkBrown, HairColor.LightBrown, HairColor.Sandy],
        heightCm: 100, build: 27, grownAge: 22, lifespan: 90,
        abilities: new Dictionary<Ability, int> { [Ability.Might] = -3, [Ability.Dexterity] = 2, [Ability.Agility] = 1 },
        facets: new Dictionary<Facet, int> { [Facet.Sociability] = 15, [Facet.Boldness] = -10, [Facet.Discipline] = 5 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Pleasures] = 20, [Conviction.Power] = -15, [Conviction.Freedom] = 10, [Conviction.Family] = 10 },
        description:
            "Three to three and a half feet tall, built like small adults, not like children: sturdy, round in " +
            "the face and inclined to be stout. " +
            "The hair is thick and curly, brown or sandy. " +
            "The eyes are bright and the hands are deft. " +
            "They walk very quietly without trying. " +
            "They have a sense of taste and smell far finer than a human's and can name the field a cheese came " +
            "from. " +
            "They dress in bright waistcoats, wide hats and good boots, and wear their prosperity on their backs.",
        lore:
            "The small folk have always lived in the gaps the big folk left: river meadows, the hedged corners of " +
            "the lowlands, the sunny slopes too steep for the heavy plough. " +
            "They have no tale of where they came from and no interest in one. " +
            "Their history is family history, kept in genealogies that every Halfling can recite to the seventh " +
            "cousin.\n\n" +
            "Their name is a tax record. " +
            "The registers of an Old Realm entered each of them at half a head, since they ate half a ration and " +
            "could carry half a load. " +
            "The clerks wrote \"halfling\" in the margin and the word stuck. " +
            "Their own word for themselves just means the Folk.\n\n" +
            "A Halfling household has always kept a deep cellar, and custom says it should hold enough to feed " +
            "the family for seven years, though no one remembers who set the number. " +
            "In the Ashen Years the custom paid. " +
            "Small bodies need little, the cellars were full, and the Halflings were the one people of the " +
            "farmland who did not starve. " +
            "Most of them fed their human neighbours as well. " +
            "The neighbours have not forgotten. " +
            "The charters that give Halfling districts their own law inside human kingdoms nearly all date from " +
            "the first years after the ash.",
        portrait:
            "A round face with full, ruddy cheeks, a small snub nose, bright eyes and a soft chin. " +
            "The hair is thick and curly.",
        fullBody:
            "A very small person, little more than half the height of a human, built like a small, sturdy adult " +
            "and not like a child, with a round belly, a stout trunk, short strong legs and small deft hands.");

    public static readonly Race Gnome = new(
        "gnome", "Gnomes",
        common: 1,
        skills: new Dictionary<Skill, int> { [Skill.PickLocks] = 1, [Skill.ReadingAndWriting] = 0, [Skill.Engineering] = 1, [Skill.Appraisal] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.Tundra] = 1,
            [Biome.ColdSteppe] = 1,
            [Biome.BorealForest] = 2,
            [Biome.ColdDesert] = 1,
            [Biome.TemperateGrassland] = 1,
            [Biome.WoodlandAndShrubland] = 2,
            [Biome.TemperateMixedForest] = 2,
            [Biome.TemperateBroadleafForest] = 3,
            [Biome.TemperateRainForest] = 1,
            [Biome.ThornScrub] = 1,
            [Biome.Savanna] = 1,
            [Biome.TropicalDryForest] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 1,
            [FactionType.Race] = 1,
            [FactionType.Vocation] = 3,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 2,
            [FactionType.Place] = 2,
        },
        appreciated: ["dwarf", "halfling", "lanternkin", "swiftborn"],
        hated: ["orc"],
        favouriteColors: [Color.Purple, Color.Gold, Color.Teal],
        favouredFigures: [Figure.SeedJar, Figure.Gear],
        favouredFlora: [Flora.Beech, Flora.Cep],
        skinColors: [SkinColor.FairNeutral, SkinColor.LightBeigeWarm],
        eyeColors: [EyeColor.Grey, EyeColor.ClearBrown],
        hairColors: [HairColor.SnowWhite],
        heightCm: 92, build: 21, grownAge: 35, lifespan: 200,
        abilities: new Dictionary<Ability, int> { [Ability.Might] = -3, [Ability.Dexterity] = 3, [Ability.Wits] = 2, [Ability.Magic] = -1 },
        facets: new Dictionary<Facet, int> { [Facet.Curiosity] = 20, [Facet.Seriousness] = -15, [Facet.Discipline] = 10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Knowledge] = 20, [Conviction.Faith] = -15 },
        description:
            "About three feet tall and lightly built, with a large head, a long nose, big ears and very large " +
            "eyes of a clear grey or brown. " +
            "Hair goes white early and is worn in tufts or under a pointed cap. " +
            "The fingers are long and thin. " +
            "A Gnome sees close detail as a human sees through a lens: the facets of a seed, the scratches on a " +
            "gear. " +
            "At thirty paces the same Gnome sees a blur and wears ground glass spectacles to correct it. " +
            "They dress in many pockets.",
        lore:
            "The Gnomes are hill folk. " +
            "Where the Dwarves went into the mountain, the Gnomes dug warrens under the roots of the oak and " +
            "beech woods in the foothills, shallow, dry and warm. " +
            "They were never numerous and never fought anyone if there was a back door.\n\n" +
            "Their close sight made them the makers of everything fine. " +
            "In the Old Realms the sorcerer-kings prized them above gold. " +
            "Gnomes ground the lenses, cut the crystals, engraved the measuring rings and built the clockwork " +
            "that the sorcery needed, and they were kept in comfortable workshops that had locks on the outside. " +
            "Being Gnomes, they kept a copy of every design.\n\n" +
            "When the Realms broke, the Gnomes walked out with the drawings and without the masters. " +
            "They drew one conclusion from the whole age and made it a rule. " +
            "No workshop takes more than a third of its work from one patron. " +
            "A Gnome will sell to a king, and will not belong to one.\n\n" +
            "They went into their warrens in the Ashen Years with mushroom beds and with something nobody else " +
            "had thought to save in good order: seed. " +
            "Sorted, labelled and sealed, the seed vaults of the warrens resowed a good many fields when the sun " +
            "came back. " +
            "Farmers still buy their seed from Gnomes when they want it true to kind.",
        portrait:
            "A head large for the body, with a long, pointed nose, big ears that stand out from the head and very " +
            "large, round eyes. " +
            "The face is narrow, with a sharp chin and thin lips. " +
            "Round spectacles of ground glass sit on the nose.",
        fullBody:
            "A tiny, lightly built body, about half the height of a human, with a large head, narrow shoulders, " +
            "thin arms and legs and long, thin fingers.");

    public static readonly Race Orc = new(
        "orc", "Orcs",
        common: 1.75,
        skills: new Dictionary<Skill, int> { [Skill.Survival] = 2, [Skill.AxesAndMaces] = 1, [Skill.Intimidation] = 2 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.Tundra] = 1,
            [Biome.ColdSteppe] = 3,
            [Biome.BorealForest] = 1,
            [Biome.ColdDesert] = 2,
            [Biome.TemperateGrassland] = 2,
            [Biome.WoodlandAndShrubland] = 2,
            [Biome.TemperateMixedForest] = 1,
            [Biome.TemperateBroadleafForest] = 1,
            [Biome.TemperateRainForest] = 1,
            [Biome.HotDesert] = 2,
            [Biome.ThornScrub] = 2,
            [Biome.Savanna] = 2,
            [Biome.TropicalDryForest] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 1,
            [FactionType.Race] = 3,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 0,
        },
        nameStyle: NameStyle.Dark,
        appreciated: ["widegaze", "sunlanders", "flinchless"],
        hated: ["dwarf", "catfolk", "grassRiders"],
        favouriteColors: [Color.Black, Color.Crimson, Color.Tan],
        favouredFigures: [Figure.LegionStandard, Figure.Shield],
        favouredFauna: [Fauna.WildBoarAndPig, Fauna.Onager], favouredFlora: [Flora.Cedar, Flora.Wormwood],
        skinColors: [SkinColor.GreyGreen, SkinColor.DeepOlive, SkinColor.DunBrown],
        eyeColors: [EyeColor.Yellow, EyeColor.RustBrown],
        hairColors: [HairColor.Black],
        heightCm: 198, build: 28, grownAge: 12, lifespan: 45,
        abilities: new Dictionary<Ability, int> { [Ability.Might] = 3, [Ability.Endurance] = 1, [Ability.Dexterity] = -1 },
        facets: new Dictionary<Facet, int> { [Facet.Boldness] = 15, [Facet.Temper] = 10, [Facet.Honesty] = 10, [Facet.Greed] = -10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Power] = 20, [Conviction.Wealth] = -15, [Conviction.Family] = 10, [Conviction.Tradition] = 10 },
        description:
            "Six to seven feet tall and heavy in the bone, with long arms, a thick neck, a low brow and two tusks " +
            "rising from the lower jaw. " +
            "The skin is grey-green, olive or dun brown. " +
            "Hair is coarse and black and is worn in a crest or a knot. " +
            "The eyes are small, yellow or red-brown, and see well at dusk. " +
            "Scars are left to show and are sometimes rubbed with ash so that they stand out: an Orc's skin is a " +
            "record. " +
            "Dress is leather, hide and whatever armour was won.",
        lore:
            "In the Dawn the Orcs lived on good land too. " +
            "Humans with ploughs fed ten on the ground that fed one Orc hunter, and over the generations the Orcs " +
            "were pushed outward to the dry plains, the scrub and the badlands, which is where they are now. " +
            "The land made them what they are. " +
            "An Orc can eat carrion, bone, bark and meat a week dead and take no harm, heals from wounds that " +
            "would kill a human, and is full grown at twelve.\n\n" +
            "The Old Realms saw a use for that. " +
            "They raised orc legions, the heavy infantry of the sorcerer-kings, paid them in loot and settled the " +
            "veterans in forts along the frontiers. " +
            "When the Realms fell the garrisons did not go home, because the forts were home. " +
            "Many orc holds today stand on the walls of an old frontier fort, and their chiefs keep the standard " +
            "of a legion that no state has paid for a thousand years.\n\n" +
            "They have a name for the Ashen Years, and it is the Lean Feast. " +
            "When the harvests failed, the Orcs lived on what the others could not eat. " +
            "They came out of the poor land into country emptied by famine and took a good deal of it. " +
            "The stories that make them monsters date from then: they arrived when everyone was starving, and " +
            "they were not.",
        portrait:
            "A heavy, rough face with a low, sloping brow, a flat wide nose, small deep-set eyes and a heavy " +
            "lower jaw. " +
            "Two tusks rise from the lower jaw over the upper lip. " +
            "The neck is thick. " +
            "Old scars cross the face. " +
            "The hair is coarse.",
        fullBody:
            "A very tall, heavy-boned body, taller than a tall human, with wide shoulders, long strong arms that " +
            "hang low and big hands. " +
            "Old scars mark the arms.");

    public static readonly Race Hoarkin = new(
        "hoarkin", "Hoarkin",
        common: 1,
        skills: new Dictionary<Skill, int> { [Skill.IceCraft] = 3, [Skill.DesertCraft] = -2, [Skill.Fishing] = 1, [Skill.Swimming] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.IceAndSnow] = 3,
            [Biome.Tundra] = 2,
            [Biome.BorealForest] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 1,
            [FactionType.Race] = 2,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 3,
        },
        appreciated: ["northmen"],
        hated: ["hearthbloods"],
        favouriteColors: [Color.White, Color.SkyBlue, Color.Grey],
        favouredFigures: [Figure.Snowflake],
        favouredFauna: [Fauna.PolarBear, Fauna.Walrus, Fauna.WoollyMammoth, Fauna.RingedSeal], favouredFlora: [Flora.ArcticPoppy],
        skinColors: [SkinColor.FrostPale],
        eyeColors: [EyeColor.RimmedPaleGrey],
        hairColors: [HairColor.SnowWhite, HairColor.AshGrey],
        showsExpression: false,
        heightCm: 162, build: 27, grownAge: 20, lifespan: 100,
        abilities: new Dictionary<Ability, int> { [Ability.Endurance] = 2, [Ability.Agility] = -1 },
        facets: new Dictionary<Facet, int> { [Facet.Temper] = -15, [Facet.Discipline] = 10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Family] = 10, [Conviction.Law] = 10, [Conviction.Tradition] = 10 },
        description:
            "Stocky and short-limbed, with skin as pale as skimmed milk that shades to blue-grey at the lips, the " +
            "nails, the eyelids and the tips of the ears. " +
            "Hair is white or ash-grey, fine and dense. " +
            "The eyes are pale grey with a dark rim. " +
            "A Hoarkin never shivers and moves slowly and exactly. " +
            "Their breath makes no cloud in the frost, and their hand is as cold as a stone from the beach. " +
            "They wear one layer of sealskin, against wind and wet. " +
            "They do not need it against cold.",
        lore:
            "The Hoarkin are cousins of the humans who followed the seals out onto the ice in the Dawn and " +
            "stayed, for more generations than human history has. " +
            "A warm body on the ice burns food all day to stay alive. " +
            "Over that long time the Hoarkin body stopped trying. " +
            "Something in their blood keeps it liquid far below freezing. " +
            "At rest the heart beats twenty times a minute. " +
            "A Hoarkin can sit by a seal's breathing hole from one tide to the next without moving and without " +
            "harm, and needs a third of the food a human does. " +
            "That is how the ice can feed a people at all.\n\n" +
            "Their own account is a bargain. " +
            "The First Mother met Cold on the ice, and Cold was killing her children. " +
            "She gave him their fire, and he agreed to stop. " +
            "So the Hoarkin have no fire inside them, and they call every other people the Burning: folk who are " +
            "alight within, eat without end to feed the flame, and die of it young.\n\n" +
            "In the Ashen Years the ice spread south and the Hoarkin came with it, further than they had ever " +
            "been, onto coasts emptied by famine. " +
            "They call that time the Wide Years. " +
            "When the sun returned the ice drew back and most of them followed it home. " +
            "A few bands were stranded on high glaciers, where they still are.",
        portrait:
            "A broad, round face with a short nose and full cheeks, calm and without expression. " +
            "The skin is as pale as skimmed milk and shades to blue-grey at the lips, the eyelids and the tips of " +
            "the ears. " +
            "The hair is fine and dense.",
        fullBody:
            "A stocky, compact body with short arms and legs, a thick trunk and small hands and feet. " +
            "The fingernails are blue-grey.");

    public static readonly Race Hearthbloods = new(
        "hearthbloods", "Hearthbloods",
        common: 0.5,
        skills: new Dictionary<Skill, int> { [Skill.Mountaineering] = 3, [Skill.IceCraft] = 2, [Skill.DesertCraft] = -1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.IceAndSnow] = 2,
            [Biome.Tundra] = 3,
            [Biome.ColdSteppe] = 1,
            [Biome.BorealForest] = 2,
            [Biome.TemperateMixedForest] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 2,
            [FactionType.Race] = 2,
            [FactionType.Vocation] = 1,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 2,
        },
        nameStyle: NameStyle.Dark,
        heightModifier: [new(100, 0.5), new(400, 1)],
        appreciated: ["dwarf", "northmen", "midlanders"],
        hated: ["hoarkin"],
        favouriteColors: [Color.Orange, Color.Red, Color.Black],
        favouredFigures: [Figure.Flame],
        favouredFauna: [Fauna.MuskOx, Fauna.SnowyOwl, Fauna.Yak, Fauna.RimeDrake], favouredFlora: [Flora.FrostLotus, Flora.DwarfWillow],
        skinColors: [SkinColor.FlushedCopper],
        eyeColors: [EyeColor.EmberDark],
        hairColors: [HairColor.Black, HairColor.DarkRed],
        heightCm: 172, build: 28, grownAge: 15, lifespan: 45,
        abilities: new Dictionary<Ability, int> { [Ability.Might] = 2, [Ability.Endurance] = 1 },
        facets: new Dictionary<Facet, int> { [Facet.Sociability] = 15, [Facet.Compassion] = 15 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Pleasures] = 20, [Conviction.Family] = 10 },
        description:
            "Broad, deep-chested and well fleshed, with skin of a flushed copper red, like someone just in from a " +
            "hard run. " +
            "Hair is black or dark red and cropped short. " +
            "The eyes are dark with a ruddy light in them. " +
            "In frost a Hearthblood walks in a cloud of their own breath, steam rises from the bare shoulders, " +
            "and snow melts where they sit. " +
            "They wear a kilt and an open vest in weather that kills. " +
            "Their touch is as hot as a brow in a fever.",
        lore:
            "The Hearthbloods are the youngest of the races, and they remember their making. " +
            "They were a human people of the high valleys. " +
            "When the Ashen Years came, the snow in the passes did not melt for three summers, and they were shut " +
            "in. " +
            "They burned the firewood, then the furniture, then the roof beams. " +
            "In the third winter the hearth-keeper of the last hall that still had a fire stood over the last " +
            "coals. " +
            "The hall stood by a warm spring, in a place where the world is thin and things asked for are " +
            "sometimes given. " +
            "She asked that the fire should not go out. " +
            "Then she stirred the coals into the last broth, and everyone drank.\n\n" +
            "Nobody in that hall was ever cold again, and neither were their children. " +
            "No Hearthblood hall has had a hearth since. " +
            "The people are the hearth.\n\n" +
            "The price showed within the week. " +
            "A fire has to be fed. " +
            "A Hearthblood eats twice what a human eats and is in danger after two days without food. " +
            "On the fifth day they are dead. " +
            "They also burn out early, and forty-five is old.",
        portrait:
            "A broad, full-fleshed face with round cheeks and a sturdy neck. " +
            "The skin is flushed copper red all over and glistens with heat, like that of someone just in from a " +
            "hard run. " +
            "The dark eyes have a ruddy glow in them. " +
            "A faint steam rises from the skin.",
        fullBody:
            "A broad, well-fleshed, solidly built body with wide shoulders, full arms and strong legs. " +
            "The same flushed copper-red skin covers the whole body, and a faint steam rises from the bare " +
            "shoulders and arms.");

    public static readonly Race Widegaze = new(
        "widegaze", "Widegaze",
        common: 1,
        skills: new Dictionary<Skill, int> { [Skill.Watchfulness] = 3, [Skill.Searching] = -1, [Skill.LipReading] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.ColdSteppe] = 3,
            [Biome.ColdDesert] = 1,
            [Biome.TemperateGrassland] = 3,
            [Biome.ThornScrub] = 1,
            [Biome.Savanna] = 2,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 1,
            [FactionType.Race] = 2,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 2,
            [FactionType.Place] = 2,
        },
        nameStyle: NameStyle.Dark,
        heightModifier: [new(300, 1), new(500, 0)],
        appreciated: ["grassRiders", "orc", "northmen"],
        hated: ["catfolk"],
        favouriteColors: [Color.Gold, Color.Tan, Color.Black],
        favouredFigures: [Figure.Mirror, Figure.Eye],
        favouredFauna: [Fauna.Giraffe, Fauna.Sheep, Fauna.StormCrane], favouredFlora: [Flora.Tallgrass],
        skinColors: [SkinColor.Tawny],
        eyeColors: [EyeColor.BarPupilGold],
        hairColors: [HairColor.Sandy, HairColor.LightBrown, HairColor.DarkBrown],
        heightCm: 183, build: 21,
        abilities: new Dictionary<Ability, int> { [Ability.Insight] = 3, [Ability.Dexterity] = -2 },
        facets: new Dictionary<Facet, int> { [Facet.Honesty] = 20, [Facet.Boldness] = -10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Law] = 15, [Conviction.Freedom] = 10 },
        description:
            "Tall, lean and long-necked, with tawny skin and sand-colored or brown hair tied back hard, so that " +
            "it never crosses the eyes. " +
            "The eyes are set wide, almost at the corners of the face. " +
            "The iris is pale gold, and the pupil is a dark bar that stays level with the ground however the head " +
            "is tilted. " +
            "A Widegaze never seems to look at the person they are talking to, because they have no need to turn " +
            "towards what they watch. " +
            "They wear long plain coats and a brimmed hat cut away at the sides.",
        lore:
            "The Widegaze say plainly that their mothers were hunted. " +
            "In the Dawn their ancestors lived on open grassland among great cats and running wolves, with no " +
            "trees to climb and no caves. " +
            "Those who saw the grass move lived. " +
            "After enough generations of that, they were a people who could not be surprised: able to see in " +
            "front, to both sides and most of the way behind in a single glance, and to pick out a rider at the " +
            "edge of sight.\n\n" +
            "They never built a wall. " +
            "Their safety was to see first and to be gone.\n\n" +
            "The Old Realms gave them a second trade. " +
            "A sorcerer-king's frontier was too long to garrison, so the Realm raised a line of earth mounds " +
            "across the plain, each within sight of the next, and set a Widegaze family on every one. " +
            "A message passed by mirror flash and smoke from mound to mound crossed the Realm in an afternoon. " +
            "The Realm fell, and the line remained. " +
            "The mounds are now the Widegaze villages, the families still pass messages along them for a fee, and " +
            "nobody else has ever learned the code. " +
            "They call the line the Watch.\n\n" +
            "In the Ashen Years they were the first on the plain to see the ash coming, as a brown wall on the " +
            "horizon, three days out. " +
            "They moved their herds early and lost fewer than anyone.",
        portrait:
            "The eyes are set very far apart, almost at the corners of the face, with a wide, flat stretch of " +
            "brow and nose bridge between them. " +
            "Each eye has a pale gold iris and a pupil that is a dark horizontal bar, like the eye of a goat. " +
            "The face is long and lean, on a long neck. " +
            "The hair is pulled back hard from the face, so that no strand crosses the eyes.",
        fullBody:
            "A tall, lean, long-necked body with long arms and legs, narrow shoulders and a spare, upright frame.");

    public static readonly Race Amberbloods = new(
        "amberbloods", "Amberbloods",
        common: 1,
        skills: new Dictionary<Skill, int> { [Skill.ForestCraft] = 3, [Skill.Herbalism] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.BorealForest] = 3,
            [Biome.TemperateMixedForest] = 3,
            [Biome.TemperateBroadleafForest] = 2,
            [Biome.TemperateRainForest] = 2,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 1,
            [FactionType.Race] = 2,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 2,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 2,
        },
        nameStyle: NameStyle.Exotic,
        appreciated: ["elf", "stillfaces"],
        hated: ["dwarf", "midlanders", "hearthbloods"],
        favouriteColors: [Color.Ochre, Color.ForestGreen, Color.Brown],
        favouredFigures: [Figure.AmberDrop],
        favouredFauna: [Fauna.BrownBear], favouredFlora: [Flora.Larch, Flora.Elderwood],
        skinColors: [SkinColor.ResinFreckledGold],
        eyeColors: [EyeColor.BeadAmber],
        hairColors: [HairColor.Chestnut, HairColor.CopperRed, HairColor.BarkBrown],
        heightCm: 172, build: 25.5, grownAge: 20, lifespan: 110,
        abilities: new Dictionary<Ability, int> { [Ability.Endurance] = 2, [Ability.Attunement] = 2 },
        facets: new Dictionary<Facet, int> { [Facet.Temper] = -10, [Facet.Compassion] = 10, [Facet.Seriousness] = 5 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Nature] = 20, [Conviction.Tradition] = 15, [Conviction.Family] = 10 },
        description:
            "Sturdy and broad-handed, with brown-gold skin scattered with freckles the color of clear resin. " +
            "The eyes are amber and catch the light like a bead held to the sun. " +
            "Hair is chestnut, copper or bark-brown. " +
            "A faint grain, like that of planed wood, runs along the backs of the hands and down the spine, and " +
            "deepens with age. " +
            "A cut does not bleed. " +
            "It wells one golden bead, which hardens in a breath. " +
            "The old move stiffly, their skin is ridged, and their voices creak.",
        lore:
            "In the age of the Old Realms the loggers came north. " +
            "The Realms wanted masts and charcoal, and they cut the great cold forests a valley at a time. " +
            "The people who lived there were human then: woodcutters, trappers and charcoal burners, paid by the " +
            "Realm to fell their own home. " +
            "One winter they stopped.\n\n" +
            "Their story says that the forest itself made the offer, through whatever it is that lives in the " +
            "oldest stands, where the world is thin. " +
            "Trees cannot walk and cannot fight. " +
            "The forest needed a people who could. " +
            "It would give them its blood, so that steel could hardly kill them. " +
            "In return they would give it their ending: when one of them could walk no longer, they would come " +
            "back and stand. " +
            "The people agreed, drove the loggers out over thirty years, and have kept the terms since.\n\n" +
            "The Elves say the compact was offered to them first and that they refused the price. " +
            "The Amberbloods say nobody asked the Elves.\n\n" +
            "Later ages brought a worse enemy than loggers. " +
            "Their blood, once set, is the finest varnish and glue there is, staunches any wound, and after some " +
            "years in the ground becomes true amber. " +
            "In the Tapping Wars, human slavers took Amberbloods alive to bleed them, a cup a week. " +
            "They do not forgive it, and the trade in blood amber is not quite dead.",
        portrait:
            "A broad, sturdy face with wide cheekbones. " +
            "The skin is scattered with freckles the color of clear golden resin across the nose, the cheeks and " +
            "the shoulders. " +
            "The eyes catch the light like beads of amber held to the sun.",
        fullBody:
            "A sturdy, solid body with broad shoulders and wide, strong hands. " +
            "A faint grain like that of planed wood runs along the backs of the hands and the forearms, and " +
            "resin-golden freckles are scattered over the arms.");

    public static readonly Race Brinefolk = new(
        "brinefolk", "Brinefolk",
        common: 1,
        skills: new Dictionary<Skill, int> { [Skill.DesertCraft] = 2, [Skill.Haggling] = 1, [Skill.Appraisal] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.ColdSteppe] = 1,
            [Biome.ColdDesert] = 3,
            [Biome.HotDesert] = 2,
            [Biome.ThornScrub] = 1,
            [Biome.Mangrove] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 1,
            [FactionType.Race] = 1,
            [FactionType.Vocation] = 3,
            [FactionType.Belief] = 2,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 2,
        },
        nameStyle: NameStyle.Dark,
        appreciated: ["saltroadFolk", "grassRiders", "shoalfolk"],
        hated: ["canalFolk"],
        favouriteColors: [Color.White, Color.Rose, Color.Russet],
        favouredFigures: [Figure.SaltCrystal, Figure.Wave],
        favouredFauna: [Fauna.BactrianCamel], favouredFlora: [Flora.Saxaul, Flora.MyrrhTree],
        skinColors: [SkinColor.ShellGreyWhite],
        eyeColors: [EyeColor.VeryLightGrey, EyeColor.VeryLightGreen],
        hairColors: [HairColor.SaltPale],
        heightCm: 170, build: 21, lifespan: 70,
        abilities: new Dictionary<Ability, int> { [Ability.Endurance] = 1 },
        facets: new Dictionary<Facet, int> { [Facet.Honesty] = 15, [Facet.Discipline] = 10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Wealth] = 15, [Conviction.Law] = 15 },
        description:
            "Spare and smooth-skinned, with a grey-white skin that has the faint sheen of the inside of a shell. " +
            "Hair is pale and stiff. " +
            "The eyes are a very light grey or green. " +
            "Beside each eye lies a gland that sheds the salt they take in, so a Brinefolk weeps brine all day " +
            "without sorrow. " +
            "It dries to a white crust on the lashes, in the corners of the eyes and along the brow, which they " +
            "brush away or shape into ornament as fashion bids. " +
            "They lick their lips often. " +
            "They dress in pale wrapped linen, and both sexes line the eyes with dark paint against the glare of " +
            "the flats.",
        lore:
            "The Brinefolk are not cousins of the humans, and their oldest carvings say so. " +
            "The basins of the cold desert once held an inland sea. " +
            "In its shallows lived a people the carvings show with fins along the arms, who gathered shellfish " +
            "and never left the water for long. " +
            "Over the Dawn the sea shrank. " +
            "Each generation waded in shallower, saltier water than the last, and each stood a little straighter. " +
            "When the last of the sea had gone into the sky, what was left on the white flats walked on two legs " +
            "and looked, to a stranger, like a pale kind of human.\n\n" +
            "The clerks of the Old Realms listed them as human and taxed them in salt. " +
            "The Realms needed salt in quantity, to keep meat for their armies and fish for their cities, and the " +
            "Brinefolk had the pans and the patience. " +
            "They grew rich on it. " +
            "In the Ashen Years they grew richer. " +
            "What little food the world had needed keeping, and for seven years a block of salt bought its weight " +
            "in silver. " +
            "Other peoples remember those years with grief, and remember who set the price.\n\n" +
            "They believe the sea will come back. " +
            "The flats are its bed, kept in trust. " +
            "So they do not plough there or build higher than one storey, and they bury their dead packed in " +
            "salt, sitting up, so that the dead will be whole and ready when the water returns.",
        portrait:
            "A spare, smooth face with fine features and thin lips. " +
            "The skin is grey-white with the faint pearly sheen of the inside of a shell. " +
            "A white crust of dried salt lies on the lashes, in the corners of the eyes and along the brows, and " +
            "the eyes are lined with dark paint. " +
            "The hair is pale and stiff.",
        fullBody:
            "A spare, slim body with smooth limbs, narrow shoulders and long hands. " +
            "The same grey-white, faintly pearly skin covers the whole body.");

    public static readonly Race Duskreaders = new(
        "duskreaders", "Duskreaders",
        common: 1,
        skills: new Dictionary<Skill, int> { [Skill.DesertCraft] = 2, [Skill.Tracking] = 2, [Skill.Sneaking] = 1, [Skill.Watchfulness] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.ColdDesert] = 2,
            [Biome.HotDesert] = 3,
            [Biome.ThornScrub] = 2,
            [Biome.Savanna] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 2,
            [FactionType.Race] = 1,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 2,
            [FactionType.Place] = 2,
        },
        nameStyle: NameStyle.Dark,
        appreciated: ["noonfolk", "saltroadFolk"],
        hated: ["midlanders", "catfolk"],
        favouriteColors: [Color.Black, Color.Grey, Color.Indigo],
        favouredFigures: [Figure.Moon, Figure.Flame],
        favouredFauna: [Fauna.HornedViper, Fauna.GazelleAndOryx, Fauna.Basilisk], favouredFlora: [Flora.MirageLily, Flora.Mesquite],
        skinColors: [SkinColor.DeepBrownGrey],
        eyeColors: [EyeColor.AllBlack],
        hairColors: [HairColor.Black],
        heightCm: 164, build: 20.5, lifespan: 65,
        abilities: new Dictionary<Ability, int> { [Ability.Insight] = 2, [Ability.Might] = -1 },
        facets: new Dictionary<Facet, int> { [Facet.Sociability] = -15, [Facet.Seriousness] = 10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Faith] = 15, [Conviction.Knowledge] = 15, [Conviction.Tradition] = 10 },
        description:
            "Slight and narrow-built, with deep brown skin that has a grey undertone. " +
            "The eyes are large and wholly black, without a visible white or iris, and glossy as wet stone. " +
            "By day they wear a visor of smoked horn with a slit in it, or a veil of dark gauze. " +
            "Among themselves they dress in thick quilted robes, gloves and often a mask of stiffened cloth. " +
            "The robes are not for warmth. " +
            "They hide the body's heat, and with it everything the body gives away.",
        lore:
            "In the Dawn their ancestors sheltered from the desert day in deep canyons and caves and came out to " +
            "hunt at night. " +
            "Over many generations in the dark, their eyes learned to see warmth: a hare under a bush, a snake on " +
            "a rock, the ground a herd lay on an hour ago. " +
            "A cool seep under sand shows dark to them, so they find water where others die.\n\n" +
            "The same sight shows them a blush, a fever, a quickened pulse in the throat and the heat of a hand " +
            "that has just held a hidden knife. " +
            "The sorcerer-kings of the Old Realms saw the use in it at once. " +
            "They set Duskreaders beside their thrones as examiners. " +
            "Subjects called them the King's Eyes, since nobody could stand in front of one and lie calmly. " +
            "The kings were served, and their examiners were hated. " +
            "When the Realms fell the mobs went for them first, and the survivors fled back into the deep desert.\n\n" +
            "Out of that they made the rule every Duskreader child learns: we read, we do not tell. " +
            "A Duskreader says what they have been hired to see and nothing else, ever. " +
            "An order of them, the Discreet, takes it as a formal vow.\n\n" +
            "The Ashen Years they remember differently from everyone else. " +
            "The dimmed sun made the desert day mild, and for seven years they walked abroad at noon. " +
            "They call it the Kind Time, and they have learned not to say so in company.",
        portrait:
            "The eyes are large and wholly black from lid to lid, with no white and no visible iris, and glossy " +
            "as wet stone. " +
            "The face is narrow and fine-boned, with a small nose, a small mouth and a slender neck. " +
            "The skin has a grey undertone.",
        fullBody:
            "A slight, narrow-built body with thin shoulders, slender arms and legs and small hands.");

    public static readonly Race Noonfolk = new(
        "noonfolk", "Noonfolk",
        common: 1,
        skills: new Dictionary<Skill, int> { [Skill.WeatherLore] = 1, [Skill.Athletics] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.TemperateGrassland] = 1,
            [Biome.WoodlandAndShrubland] = 1,
            [Biome.HotDesert] = 2,
            [Biome.ThornScrub] = 3,
            [Biome.Savanna] = 3,
            [Biome.TropicalDryForest] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 0,
            [FactionType.Race] = 1,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 2,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 3,
        },
        nameStyle: NameStyle.Exotic,
        appreciated: ["duskreaders", "sunlanders", "catfolk", "swiftborn", "flinchless"],
        hated: ["midlanders", "northmen"],
        favouriteColors: [Color.Yellow, Color.Olive, Color.Cream],
        favouredFigures: [Figure.Sun],
        favouredFauna: [Fauna.Hyena, Fauna.Quelea], favouredFlora: [Flora.Sunflower, Flora.SisalAndAgave],
        // The Noonfolk have no hair at all.
        skinColors: [SkinColor.CopperBrownGreenVeined, SkinColor.DeepOliveGreenVeined],
        eyeColors: [EyeColor.Green, EyeColor.Gold],
        hairColors: [],
        heightCm: 185, build: 21.5, lifespan: 70,
        abilities: new Dictionary<Ability, int> { [Ability.Endurance] = 2, [Ability.Might] = 1 },
        facets: new Dictionary<Facet, int> { [Facet.Discipline] = 10, [Facet.Temper] = -10, [Facet.Greed] = -10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Law] = 15, [Conviction.Wealth] = 10, [Conviction.Pleasures] = -15 },
        description:
            "Tall, slender and wide in the shoulder. " +
            "The skin runs from copper-brown to deep olive and carries a tracery of green-bronze lines, most " +
            "clearly across the shoulders, the back and the upper arms. " +
            "The lines darken through the day and pale overnight. " +
            "Noonfolk have no hair at all. " +
            "The eyes are green or gold, with pupils that shrink to a point in full sun. " +
            "They wear a wrap at the hips, and nothing that shades the back.",
        lore:
            "There was a kingdom of the Old Realms in the dry grassland that suffered one famine after another. " +
            "Its sorcerer-king saw that most of every harvest went to feed the people who grew it. " +
            "He set his makers to breed field hands who would not need feeding. " +
            "They took debtors and convicts and worked on them, generation after generation, with a craft " +
            "borrowed from the leaf. " +
            "The result was the Noonfolk, who laboured from dawn to dusk on a bowl of gruel and a great deal of " +
            "water.\n\n" +
            "The makers left two flaws. " +
            "A Noonfolk falls asleep when the sun goes down, wherever they are standing, and nothing wakes them " +
            "before dawn. " +
            "So they were useless as soldiers, sentries or house servants. " +
            "And nobody had planned for a sky without sun. " +
            "When the Ashen Years came, the made people starved faster than anyone. " +
            "Their stomachs were too small to live on food alone. " +
            "Nine in ten died. " +
            "They call it the Dark Hunger. " +
            "The kingdom died in the same years, and the Noonfolk who were left walked off the estates and were " +
            "not stopped.\n\n" +
            "They say of it: the king made us to eat light. " +
            "Nobody asked the Sun. " +
            "The Sun feeds us anyway.",
        portrait:
            "A completely hairless head: a smooth bald scalp, no eyebrows, no eyelashes and no beard. " +
            "A tracery of fine green-bronze lines, like the veins of a leaf, runs under the skin of the neck and " +
            "the shoulders and up the sides of the head. " +
            "The face is long and calm, with high cheekbones. " +
            "The pupils are small points.",
        fullBody:
            "A tall, slender body with wide, square shoulders, long arms and long legs, and no hair anywhere on " +
            "it. " +
            "The tracery of green-bronze lines is clearest across the shoulders, the upper arms and the back.");

    public static readonly Race Boughwalkers = new(
        "boughwalkers", "Boughwalkers",
        common: 1,
        skills: new Dictionary<Skill, int> { [Skill.ForestCraft] = 1, [Skill.Climbing] = 3, [Skill.Acrobatics] = 2, [Skill.Ciphers] = 0 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.TemperateRainForest] = 1,
            [Biome.TropicalDryForest] = 2,
            [Biome.TropicalRainForest] = 3,
            [Biome.Mangrove] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 2,
            [FactionType.Race] = 2,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 2,
        },
        nameStyle: NameStyle.Exotic,
        appreciated: ["rainkeepers", "sunlanders", "shoalfolk"],
        hated: ["bitterbloods"],
        favouriteColors: [Color.Brown, Color.White, Color.Purple],
        favouredFauna: [Fauna.Jaguar, Fauna.ParrotAndMacaw, Fauna.CanopySpinner], favouredFlora: [Flora.Kapok, Flora.Cacao],
        skinColors: [SkinColor.DarkBrownWarm, SkinColor.DeepRedBrown],
        eyeColors: [EyeColor.HazelGreen],
        hairColors: [HairColor.Black],
        heightCm: 165, build: 19.5, lifespan: 65,
        abilities: new Dictionary<Ability, int> { [Ability.Agility] = 3, [Ability.Insight] = 1, [Ability.Attunement] = 1, [Ability.Might] = -1 },
        facets: new Dictionary<Facet, int> { [Facet.Boldness] = 10, [Facet.Curiosity] = 10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Nature] = 20, [Conviction.Family] = 10 },
        description:
            "Slender and very light, with arms that reach the knee, long hands, and feet that grip like a second " +
            "pair of hands. " +
            "The skin is dark brown to red-brown. " +
            "Hair is black and braided flat to the skull, so that nothing can catch on it. " +
            "The eyes are large and hazel-green. " +
            "A Boughwalker has perfect balance and no fear of a drop. " +
            "They wear belts, pouches and short wraps of cloth that looks plain brown or white to everyone else. " +
            "To their own eyes it blazes with pattern.",
        lore:
            "In the Dawn their ancestors went up into the canopy of the wet forest and stayed. " +
            "The fruit is there, with the light and the breeze. " +
            "The forest floor is dark, flooded half the year, and full of fever and things with teeth. " +
            "Countless generations aloft gave them their reach and grip. " +
            "It also gave them eyes for the work that matters most up there: telling ripe fruit from unripe, and " +
            "wholesome from poisonous, among a thousand shades of green. " +
            "Flowers, fruit, feathers and some poisons show a color beyond violet. " +
            "Boughwalkers see it. " +
            "They call it the high color and cannot describe it to anyone else.\n\n" +
            "The Old Realms never reached them. " +
            "The Ashen Years did. " +
            "The canopy thinned, the fruit failed, and for the first time in memory the Boughwalkers came down to " +
            "the ground to look for food. " +
            "They call it the Year on the Floor. " +
            "Many died of the fevers of the floor, and those who lived had met the ground peoples and started to " +
            "trade with them. " +
            "One custom has been kept from it. " +
            "Every young Boughwalker spends a floor-year among the ground peoples before marrying.",
        portrait:
            "A small, fine-boned face with large, wide-set eyes, a short nose and a narrow chin, on a slender " +
            "neck and narrow, sloping shoulders. " +
            "The hair is braided flat against the skull.",
        fullBody:
            "A slender, very light body with arms so long that the hands reach the knees, long narrow hands with " +
            "long fingers, and bare feet with long toes that grip like a second pair of hands, the big toe set " +
            "apart like a thumb.");

    public static readonly Race Shoalfolk = new(
        "shoalfolk", "Shoalfolk",
        common: 1,
        skills: new Dictionary<Skill, int> { [Skill.Boating] = 1, [Skill.Fishing] = 1, [Skill.Swimming] = 3, [Skill.Diving] = 3 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.BorealForest] = 1,
            [Biome.WoodlandAndShrubland] = 1,
            [Biome.TemperateRainForest] = 2,
            [Biome.TropicalDryForest] = 1,
            [Biome.TropicalRainForest] = 1,
            [Biome.Mangrove] = 3,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 1,
            [FactionType.Race] = 1,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 3,
        },
        nameStyle: NameStyle.Exotic,
        heightModifier: [new(20, 1), new(80, 0)],
        appreciated: ["boughwalkers", "brinefolk", "northmen"],
        hated: ["canalFolk", "bitterbloods"],
        favouriteColors: [Color.Teal, Color.Cream, Color.Rose],
        favouredFigures: [Figure.Wave],
        favouredFauna: [Fauna.BullShark, Fauna.Dugong, Fauna.Roc, Fauna.FiddlerCrab], favouredFlora: [Flora.Mangrove, Flora.Coconut],
        skinColors: [SkinColor.GreyCastBrown, SkinColor.GreenCastBrown],
        eyeColors: [EyeColor.EarthBrown, EyeColor.Jet],
        hairColors: [HairColor.Black],
        heightCm: 170, build: 23,
        abilities: new Dictionary<Ability, int> { [Ability.Endurance] = 2, [Ability.Agility] = 1 },
        facets: new Dictionary<Facet, int> { [Facet.Boldness] = 15, [Facet.Sociability] = 5 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Freedom] = 15, [Conviction.Family] = 10, [Conviction.Nature] = 10 },
        description:
            "Lean, sleek and very deep in the chest. " +
            "The skin is brown with a grey or green cast, smooth and faintly oiled. " +
            "Hair is black, cropped short or braided with shell. " +
            "The eyes are large and dark. " +
            "When a Shoalfolk blinks, a clear membrane flicks sideways across the eye, and it stays shut under " +
            "water. " +
            "The nostrils are slits that close at will. " +
            "They wear a loincloth and a knife, and add a belt of lead weights when diving. " +
            "Children swim before they walk.",
        lore:
            "Their ancestors were shore gatherers on the warm tidal coasts, where the mangroves leave no land to " +
            "farm and the sea is full of food. " +
            "Generations of diving for it remade them. " +
            "The lungs and spleen grew and the eyes learned to focus in water. " +
            "The skin came to need the sea.\n\n" +
            "The Old Realms found them useful. " +
            "Officials set a quota of pearls on every Shoalfolk village and sent the divers deeper each year to " +
            "fill it. " +
            "Many came up bleeding from the ears, or did not come up. " +
            "The Shoalfolk answer was to leave the land altogether. " +
            "They rebuilt their villages on stilts in the shallows, or on rafts of boats, past the low-water mark " +
            "where a king's law stops. " +
            "No ground, no lord, they say, and they have kept to it. " +
            "To this day a Shoalfolk village pays no land tax, because it stands on none.\n\n" +
            "In the Ashen Years the fields failed, and the tide still came in twice a day and brought fish with " +
            "it. " +
            "The Shoalfolk ate, and sold dried fish to the coast farmers who had looked down on them. " +
            "They took the lesson that the land fails and the sea does not, and they do not let the farmers " +
            "forget it.",
        portrait:
            "A sleek, smooth face with a wide, flat nose whose nostrils are narrow slits, large dark eyes and a " +
            "strong neck. " +
            "The skin is smooth and faintly oiled, with a wet sheen.",
        fullBody:
            "A lean, sleek swimmer's body with a very deep, wide chest, broad shoulders, narrow hips, long legs " +
            "and large hands and feet. " +
            "The skin is smooth all over, with a wet sheen.");

    public static readonly Race Swiftborn = new(
        "swiftborn", "Swiftborn",
        common: 1,
        skills: new Dictionary<Skill, int> { [Skill.Running] = 3, [Skill.Acrobatics] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.TemperateGrassland] = 2,
            [Biome.WoodlandAndShrubland] = 3,
            [Biome.TemperateMixedForest] = 1,
            [Biome.TemperateBroadleafForest] = 2,
            [Biome.ThornScrub] = 1,
            [Biome.Savanna] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 0,
            [FactionType.Race] = 1,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 3,
        },
        appreciated: ["elf", "gnome", "halfling", "noonfolk", "flinchless", "bitterbloods"],
        hated: ["midlanders"],
        favouriteColors: [Color.Purple, Color.Olive, Color.Orange],
        favouredFigures: [Figure.Hourglass],
        favouredFauna: [Fauna.Sloth], favouredFlora: [Flora.Olive, Flora.GrapeVine, Flora.SaffronCrocus],
        skinColors: [SkinColor.Olive, SkinColor.MediumBrownNeutral, SkinColor.DeepOlive],
        eyeColors: [EyeColor.EarthBrown, EyeColor.ClearBrown, EyeColor.HazelGreen],
        hairColors: [HairColor.RingedDarkAndPale],
        heightCm: 155, build: 21, grownAge: 7, lifespan: 30,
        abilities: new Dictionary<Ability, int> { [Ability.Agility] = 3, [Ability.Wits] = 1, [Ability.Might] = -1 },
        facets: new Dictionary<Facet, int> { [Facet.Sociability] = 15, [Facet.Seriousness] = -15, [Facet.Boldness] = 10, [Facet.Curiosity] = 10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Pleasures] = 20, [Conviction.Freedom] = 10, [Conviction.Tradition] = -10 },
        description:
            "Small, wiry and quick, with warm olive or brown skin that is hot to the touch, and a pulse that can " +
            "be seen in the throat. " +
            "The eyes are bright and never still. " +
            "The hair grows a hand's width in a year, dark in summer and pale in winter, so that it is ringed " +
            "like a cut tree and an age can be counted off a braid. " +
            "It is worn long for that reason. " +
            "A Swiftborn of ten is a grown adult. " +
            "One of thirty-five has the lined face and white brows of a human of seventy.",
        lore:
            "Late in the age of the Old Realms a plague emptied a warm and fertile province. " +
            "The vineyards went wild, the olive harvest fell unpicked, and whole towns stood with their doors " +
            "open. " +
            "The sorcerer who governed the province wanted it full again in his own lifetime. " +
            "His makers took settlers and quickened them. " +
            "Their children were grown in seven years and had large families of their own, and in thirty years " +
            "the province was full.\n\n" +
            "Nobody had asked what would happen in the thirty-first. " +
            "The first quickened generation died of old age, all within a few years of each other, and the " +
            "governor who had made them watched it. " +
            "He lived to bury four generations of his people. " +
            "They say it broke his mind, and that it was the fifth generation that pulled him down.\n\n" +
            "The Ashen Years lasted seven years. " +
            "That is a quarter of a Swiftborn life. " +
            "A whole generation was born, grew up and had children without once seeing a clear sun, and is " +
            "remembered as the Ash-born. " +
            "The Swiftborn came through by numbers alone. " +
            "They died fast, and were born faster.",
        portrait:
            "A small, sharp-featured, lively face with bright, alert eyes, a narrow chin and a slender neck. " +
            "The hair is long and banded across its length in alternating dark and pale rings, like the rings of " +
            "a cut tree.",
        fullBody:
            "A small, wiry, lean body, a head shorter than a human, with narrow shoulders, slim quick limbs and " +
            "no spare flesh.");

    public static readonly Race Flinchless = new(
        "flinchless", "Flinchless",
        common: 0.5,
        skills: new Dictionary<Skill, int> { [Skill.Shields] = 1, [Skill.Intimidation] = 1, [Skill.FirstAid] = 2, [Skill.Medicine] = 0 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.ColdSteppe] = 1,
            [Biome.TemperateGrassland] = 2,
            [Biome.WoodlandAndShrubland] = 2,
            [Biome.TemperateMixedForest] = 1,
            [Biome.TemperateBroadleafForest] = 2,
            [Biome.Savanna] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 1,
            [FactionType.Race] = 1,
            [FactionType.Vocation] = 3,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 1,
        },
        appreciated: ["midlanders", "noonfolk", "swiftborn", "bitterbloods"],
        hated: ["orc"],
        favouriteColors: [Color.Silver, Color.White, Color.Crimson],
        favouredFigures: [Figure.Shield],
        favouredFlora: [Flora.Coneflower, Flora.Yarrow],
        // Bred from prisoners of many peoples: skin and hair of every human kind, and always the same eyes.
        skinColors: [SkinColor.FairNeutral, SkinColor.LightBeigeWarm, SkinColor.Olive, SkinColor.LightBrownGolden, SkinColor.MediumBrownNeutral, SkinColor.VeryFairCool, SkinColor.RuddyFair, SkinColor.GoldenTan, SkinColor.WeatheredBronze, SkinColor.RedBrown, SkinColor.DarkBrownWarm, SkinColor.DeepBrownCool],
        eyeColors: [EyeColor.SilverGrey],
        hairColors: [HairColor.DarkBrown, HairColor.Black, HairColor.LightBrown, HairColor.Chestnut, HairColor.SoftBlack, HairColor.Sandy, HairColor.GoldenBlond, HairColor.Flaxen, HairColor.CopperRed, HairColor.Auburn],
        heightCm: 182, build: 25, grownAge: 16, lifespan: 50,
        abilities: new Dictionary<Ability, int> { [Ability.Endurance] = 3, [Ability.Might] = 1, [Ability.Dexterity] = -1 },
        facets: new Dictionary<Facet, int> { [Facet.Discipline] = 20, [Facet.Boldness] = 15, [Facet.Seriousness] = 10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Law] = 15, [Conviction.Knowledge] = 15 },
        description:
            "Tall, strong and upright. " +
            "They were bred from prisoners of many peoples, so skin and hair are of every kind. " +
            "The eyes are always the same, a pale silver-grey, which was the maker's mark. " +
            "The skin is crossed with thin white scars, and a missing fingertip or a crooked, badly healed bone " +
            "is common. " +
            "What unsettles a stranger is what is absent. " +
            "A Flinchless does not blink at a raised hand, does not favour a hurt leg and does not wince.",
        lore:
            "A war-wizard of an Old Realm, remembered only as the Marshal, wanted foot soldiers who would not " +
            "break. " +
            "He bred them from captives and took the pain out of them. " +
            "The legion he raised never lost a battle line. " +
            "It also lost a third of its strength every winter, to wounds nobody had noticed, frostbite nobody " +
            "had felt, and broken feet that had been marched on for a week.\n\n" +
            "The makers could not put the pain back. " +
            "They solved it with drill. " +
            "Every soldier was paired with another, and at dawn and dusk each pair stripped and examined one " +
            "another from scalp to sole. " +
            "This was called the Looking-over. " +
            "It worked, and it is the root of everything the Flinchless are.\n\n" +
            "When the Realm fell the legion was left without a master. " +
            "Part of it marched into the farmland, took up empty holdings and married. " +
            "Part stayed under arms as companies for hire. " +
            "Both parts still exist. " +
            "They divide on one question: whether the oath sworn to the Marshal passed to the kingdoms that claim " +
            "to be the Realm's heirs. " +
            "The Oathkept say yes and serve those crowns. " +
            "The Released say the oath died with him.",
        portrait:
            "A strong-boned, composed face, held perfectly still, with a flat, unblinking stare. " +
            "Thin white scars cross the face and the neck, and the nose has been broken and has healed crooked.",
        fullBody:
            "A tall, strong, upright body with a very straight back, level shoulders and lean, fit arms. " +
            "Thin white scars cross the arms and the hands, and the tip of one finger is missing.");

    public static readonly Race Lanternkin = new(
        "lanternkin", "Lanternkin",
        common: 0.5,
        skills: new Dictionary<Skill, int> { [Skill.Diplomacy] = 1, [Skill.ReadingAndWriting] = 0, [Skill.Reckoning] = 2, [Skill.Law] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.TemperateGrassland] = 1,
            [Biome.WoodlandAndShrubland] = 1,
            [Biome.TemperateMixedForest] = 1,
            [Biome.TemperateBroadleafForest] = 1,
            [Biome.TemperateRainForest] = 2,
            [Biome.Savanna] = 1,
            [Biome.TropicalDryForest] = 2,
            [Biome.TropicalRainForest] = 2,
            [Biome.Mangrove] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 1,
            [FactionType.Race] = 1,
            [FactionType.Vocation] = 3,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 2,
            [FactionType.Place] = 1,
        },
        appreciated: ["gnome", "canalFolk", "saltroadFolk"],
        hated: ["midlanders"],
        favouriteColors: [Color.Teal, Color.Silver, Color.Black],
        favouredFigures: [Figure.Lantern],
        favouredFauna: [Fauna.Firefly], favouredFlora: [Flora.Foxfire],
        skinColors: [SkinColor.ClearPale],
        eyeColors: [EyeColor.LightGreyBlue],
        hairColors: [HairColor.AshGrey],
        heightCm: 163, build: 20, lifespan: 70,
        abilities: new Dictionary<Ability, int> { [Ability.Magic] = 2, [Ability.Might] = -1, [Ability.Endurance] = -1 },
        facets: new Dictionary<Facet, int> { [Facet.Honesty] = 15, [Facet.Discipline] = 10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Law] = 15, [Conviction.Wealth] = 15, [Conviction.Family] = 10 },
        description:
            "Slight and very pale, with skin so thin that it seems almost clear, and fine hair the color of ash. " +
            "The eyes are a light grey-blue. " +
            "In daylight a Lanternkin looks only sickly. " +
            "In shadow a blue-green tracery shows at the wrists, the throat and the temples, and it brightens and " +
            "dims with the heartbeat. " +
            "The sun burns them quickly, so out of doors they wear a hood, long sleeves and gloves.",
        lore:
            "Their ancestors lived on the floor of the deepest wet forest, where daylight never reaches, among " +
            "fungi that glow. " +
            "It was a place where the world is thin. " +
            "In a famine in the Dawn they ate the glowing caps, having nothing else. " +
            "Their children's blood shone. " +
            "It has shone in every generation since.\n\n" +
            "For a long time it was only a way to find each other in the dark. " +
            "Then a mother noticed that the drop she had kept in a glass bead from each of her children still " +
            "glowed, year after year, until the one bead that went dark on the night her son drowned three " +
            "valleys away. " +
            "That is the lamp, and it changed what the Lanternkin were for.\n\n" +
            "The sorcerer-kings were quick to see the use of it. " +
            "An Old Realm placed a Lanternkin on the staff of every governor and general, and kept the lamps " +
            "together in a hall in the capital, so that the death of an officer's household was known at court " +
            "the same hour. " +
            "Other peoples' blood was tried and did not work.\n\n" +
            "In the Ashen Years, when the days were dark at noon, villages of every race took Lanternkin in as " +
            "the light of the house. " +
            "Many never went back to the forest. " +
            "Most Lanternkin have lived in other peoples' towns ever since.",
        portrait:
            "A slight, delicate face with very pale skin, so thin that it is almost translucent. " +
            "A fine tracery of blue-green veins shows through the skin at the temples and the throat and glows " +
            "faintly. " +
            "The hair is fine and thin.",
        fullBody:
            "A slight, frail-looking body with narrow shoulders, thin arms and legs and slender hands. " +
            "The same faintly glowing blue-green tracery shows at the wrists.");

    public static readonly Race Stillfaces = new(
        "stillfaces", "Stillfaces",
        common: 1,
        skills: new Dictionary<Skill, int> { [Skill.Tracking] = 3, [Skill.Herbalism] = 1, [Skill.ReadingPeople] = 2, [Skill.Gambling] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.BorealForest] = 2,
            [Biome.WoodlandAndShrubland] = 1,
            [Biome.TemperateMixedForest] = 3,
            [Biome.TemperateBroadleafForest] = 2,
            [Biome.TemperateRainForest] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 1,
            [FactionType.Race] = 2,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 2,
            [FactionType.Place] = 1,
        },
        nameStyle: NameStyle.Exotic,
        appreciated: ["amberbloods", "catfolk"],
        hated: ["bitterbloods"],
        favouriteColors: [Color.Grey, Color.Brown, Color.Olive],
        favouredFigures: [Figure.Mask],
        favouredFlora: [Flora.Lime, Flora.Truffle],
        skinColors: [SkinColor.TawnyGrey],
        eyeColors: [EyeColor.EarthBrown, EyeColor.Jet],
        hairColors: [HairColor.BrindledBrownGrey],
        showsExpression: false,
        heightCm: 170, build: 25, lifespan: 75,
        abilities: new Dictionary<Ability, int> { [Ability.Insight] = 3, [Ability.Attunement] = 1, [Ability.Presence] = -1 },
        facets: new Dictionary<Facet, int> { [Facet.Honesty] = 20, [Facet.Temper] = -10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Pleasures] = 10, [Conviction.Tradition] = 10, [Conviction.Knowledge] = -10 },
        description:
            "Of middling height, sturdy and soft-footed, with tawny-grey skin and thick hair brindled in brown " +
            "and grey. " +
            "The eyes are dark, round and steady. " +
            "The nose is broad, with wide nostrils that flare when they attend to something. " +
            "The face is well made and entirely still. " +
            "It does not smile, frown or lift a brow, and the mouth moves only to eat and to speak. " +
            "A row of dark spots, like a string of moles, runs along each side of the jaw and behind the ear. " +
            "Their voices are level. " +
            "They stand close to a stranger and breathe in.",
        lore:
            "The Stillfaces say they were in the forest before the upright peoples came. " +
            "In their own telling their ancestors went on four feet and spoke entirely by scent. " +
            "When the first humans walked into the woods, they stood up to meet them, out of courtesy, and stayed " +
            "standing. " +
            "The face came last, they say, and they never learned to work it. " +
            "Scholars who have examined them agree at least that the bones are arranged differently, and that " +
            "nothing in them is cousin to a human.\n\n" +
            "The Old Realms listed them as the mask people and used them as trackers and as finders of poison at " +
            "court. " +
            "They left little mark on them.\n\n" +
            "The Ashen Years left a deep one. " +
            "The ash that hid the sun also smothered scent. " +
            "For seven years the forest smelled of nothing but cinders. " +
            "To a Stillface that was like going deaf and dumb at once. " +
            "They call those years the Silence. " +
            "Villages that had talked across a valley on the wind fell out of touch, families broke, and many " +
            "went mad. " +
            "In that need they learned speech in the mouth, properly, from their human neighbours. " +
            "Their spoken language to this day is a borrowed human one, used flatly, like a tool.",
        portrait:
            "A well-made face that is entirely still and blank: no smile, no frown, a closed, level mouth and " +
            "smooth brows. " +
            "The nose is broad and flat with wide, flared nostrils, and the eyes are dark, round and steady. " +
            "A row of dark round spots, like a string of moles, runs along each side of the jaw and behind the " +
            "ear. " +
            "The hair is thick.",
        fullBody:
            "A sturdy body of middling height, with solid shoulders, a thick trunk and strong legs, standing " +
            "balanced and quiet.");

    public static readonly Race Twofold = new(
        "twofold", "Twofold",
        common: 1,
        skills: new Dictionary<Skill, int> { [Skill.ReadingPeople] = 1, [Skill.Haggling] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.ThornScrub] = 1,
            [Biome.Savanna] = 2,
            [Biome.TropicalDryForest] = 3,
            [Biome.TropicalRainForest] = 2,
            [Biome.Mangrove] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 3,
            [FactionType.Race] = 1,
            [FactionType.Vocation] = 1,
            [FactionType.Belief] = 2,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 1,
        },
        nameStyle: NameStyle.Exotic,
        appreciated: ["sunlanders", "rainkeepers"],
        hated: ["canalFolk"],
        favouriteColors: [Color.Saffron, Color.Indigo, Color.Gold],
        favouredFigures: [Figure.Moon],
        favouredFlora: [Flora.FlameOfTheForest],
        skinColors: [SkinColor.MediumBrownNeutral, SkinColor.DarkBrownWarm],
        eyeColors: [EyeColor.EarthBrown, EyeColor.Jet],
        hairColors: [HairColor.Black],
        heightCm: 170, build: 22, lifespan: 65,
        abilities: new Dictionary<Ability, int> { [Ability.Beauty] = 1, [Ability.Insight] = 1 },
        facets: new Dictionary<Facet, int> { [Facet.Compassion] = 10, [Facet.Sociability] = 10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Family] = 20, [Conviction.Tradition] = 15, [Conviction.Faith] = 10 },
        description:
            "Of middling height, graceful and even-featured. " +
            "At any age an outsider finds it hard to say whether a given Twofold is a man or a woman, and the " +
            "Twofold are amused by the effort. " +
            "The skin is warm brown to dark brown. " +
            "The hair is black and worn long by everyone. " +
            "In the hollow of the throat lies a small patch of skin, pale gold in the young and deep indigo in " +
            "the old, which changes during the year of the Turning. " +
            "Everyone dresses alike, in wrapped cotton. " +
            "Only the sash differs: saffron before the Turning, indigo after it.",
        lore:
            "The Twofold tell it like this. " +
            "Once they were as other peoples are, and their men and women fell into a war with each other that " +
            "lasted three generations. " +
            "Each half held its own villages. " +
            "Children were stolen back and forth across the line. " +
            "At the end both sides were too few to go on. " +
            "Both went to the shrine of the Pair, the god with two faces, and each asked for judgement against " +
            "the other.\n\n" +
            "The Pair gave one judgement to both: each of you will be both, and will judge the other as yourself. " +
            "Since then no Twofold has been only a man or only a woman, and there has been nothing left to have " +
            "that war about.\n\n" +
            "The Old Realms had no column in their registers for them, and in the end taxed them by the hearth. " +
            "In the Ashen Years many Twofold turned early, some at twenty, as if the body knew that mothers were " +
            "needed. " +
            "Their houses refilled within a generation.",
        portrait:
            "An even-featured, graceful, androgynous face that could be a man's or a woman's, with smooth skin, a " +
            "soft jaw and clear, balanced features. " +
            "In the hollow of the throat lies a small oval patch of colored skin, pale gold in the young and deep " +
            "indigo in the old.",
        fullBody:
            "A graceful body of middling height and slender, even build, neither clearly a man's nor clearly a " +
            "woman's, with level shoulders, narrow hips and long limbs.");

    public static readonly Race Bitterbloods = new(
        "bitterbloods", "Bitterbloods",
        common: 0.5,
        skills: new Dictionary<Skill, int> { [Skill.MarshCraft] = 2, [Skill.Herbalism] = 2, [Skill.Poisons] = 3 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.TemperateRainForest] = 1,
            [Biome.TropicalDryForest] = 1,
            [Biome.TropicalRainForest] = 3,
            [Biome.Mangrove] = 3,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 1,
            [FactionType.Race] = 2,
            [FactionType.Vocation] = 3,
            [FactionType.Belief] = 1,
            [FactionType.Magic] = 2,
            [FactionType.Place] = 2,
        },
        nameStyle: NameStyle.Dark,
        appreciated: ["noonfolk", "swiftborn", "flinchless"],
        hated: ["stillfaces"],
        favouriteColors: [Color.SkyBlue, Color.Yellow, Color.Orange],
        favouredFigures: [Figure.Cup],
        favouredFauna: [Fauna.Python, Fauna.MonitorLizard, Fauna.PoisonFrog], favouredFlora: [Flora.Rafflesia, Flora.FeverBarkTree],
        skinColors: [SkinColor.OliveBrownBrightPatched],
        eyeColors: [EyeColor.YellowRingedDark],
        hairColors: [HairColor.Black],
        heightCm: 170, build: 21.5, lifespan: 55,
        abilities: new Dictionary<Ability, int> { [Ability.Endurance] = 2, [Ability.Wits] = 1 },
        facets: new Dictionary<Facet, int> { [Facet.Sociability] = -15, [Facet.Discipline] = 10, [Facet.Curiosity] = 10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Knowledge] = 15, [Conviction.Law] = 10 },
        description:
            "Lean and smooth-skinned, with a dark olive-brown skin broken by patches of bright color: sky blue, " +
            "sulphur yellow, sometimes orange, across the throat, the shoulders and the outer arms. " +
            "The patches are brightest in those whose blood is strongest, and are worn uncovered with pride at " +
            "home. " +
            "Hair is black and slicked back with oil. " +
            "The eyes are dark with a yellow ring. " +
            "Among other peoples a Bitterblood wears gloves and a coat of wax on the skin, and carries a cup of " +
            "their own.",
        lore:
            "One of the Old Realms lay in the wet tropics, and its court ruled by poison. " +
            "Every heir came to the throne over the bodies of the others. " +
            "The dynasty wanted tasters who could not be killed at the table. " +
            "Over forty generations the court alchemists raised a caste of servants on rising doses of every " +
            "venom, root and mineral in the kingdom, and worked the tolerance into the blood, so that it was " +
            "passed to the children.\n\n" +
            "They did it too well. " +
            "The tasters became proof against poison, and then they became poison. " +
            "A king died of a cup that a taster had sipped from first. " +
            "A prince died of a kiss. " +
            "The makers had given the caste its colors so that anyone at court could tell a taster at sight, as a " +
            "livery worn in the skin. " +
            "The court now read those colors as a threat, and ordered the caste destroyed.\n\n" +
            "The tasters fled into the swamp forest and the mangroves, where the fevers killed the soldiers sent " +
            "after them and did not touch the fugitives. " +
            "The dynasty starved in the Ashen Years. " +
            "The Bitterbloods did not, because they can eat what poisons everyone else: bitter roots raw, " +
            "toadstools, puffer fish, the frogs of the forest floor. " +
            "No one has ever competed with them for their food.",
        portrait:
            "A lean, smooth face with sharp cheekbones. " +
            "The skin is broken by irregular patches of bright color, sky blue and sulphur yellow, across the " +
            "throat, the sides of the neck and the shoulders, as vivid as the skin of a poison frog. " +
            "The dark eyes have a bright yellow ring in them. " +
            "The hair is slicked back with oil.",
        fullBody:
            "A lean, smooth-skinned body with slim limbs. " +
            "The same bright sky-blue and sulphur-yellow patches run across the shoulders and down the outer " +
            "arms.");

    public static readonly Race Catfolk = new(
        "catfolk", "Catfolk",
        common: 1.8,
        skills: new Dictionary<Skill, int> { [Skill.Climbing] = 1, [Skill.Acrobatics] = 1, [Skill.Sneaking] = 2, [Skill.Hiding] = 1 },
        habitat: new Dictionary<Biome, int>
        {
            [Biome.ColdSteppe] = 1,
            [Biome.ColdDesert] = 1,
            [Biome.TemperateGrassland] = 2,
            [Biome.WoodlandAndShrubland] = 1,
            [Biome.TemperateMixedForest] = 1,
            [Biome.TemperateBroadleafForest] = 1,
            [Biome.TemperateRainForest] = 1,
            [Biome.HotDesert] = 2,
            [Biome.ThornScrub] = 2,
            [Biome.Savanna] = 3,
            [Biome.TropicalDryForest] = 2,
            [Biome.TropicalRainForest] = 2,
            [Biome.Mangrove] = 1,
        },
        leaning: new Dictionary<FactionType, double>
        {
            [FactionType.Family] = 1,
            [FactionType.Race] = 2,
            [FactionType.Vocation] = 2,
            [FactionType.Belief] = 2,
            [FactionType.Magic] = 1,
            [FactionType.Place] = 1,
        },
        nameStyle: NameStyle.Exotic,
        appreciated: ["halfling", "noonfolk", "sunlanders", "stillfaces", "midlanders"],
        hated: ["orc", "duskreaders"],
        favouriteColors: [Color.Tan, Color.Russet, Color.Cream, Color.Gold],
        favouredFigures: [Figure.Moon, Figure.Eye],
        favouredFauna: [Fauna.Lion, Fauna.Cougar], favouredFlora: [Flora.Valerian],
        skinColors: [SkinColor.LightBeigeWarm, SkinColor.Tawny, SkinColor.FairNeutral, SkinColor.RedBrown, SkinColor.LightBrownGolden, SkinColor.DarkBrownWarm, SkinColor.SmokeGrey, SkinColor.DeepBrownCool],
        eyeColors: [EyeColor.SlitPupilAmber, EyeColor.SlitPupilGold, EyeColor.SlitPupilGreen, EyeColor.SlitPupilCopper, EyeColor.SlitPupilPaleBlue, EyeColor.OddSlitPupilEyes],
        hairColors: [HairColor.Black, HairColor.DarkBrown, HairColor.Sandy, HairColor.CopperRed, HairColor.PatchedTwoColor, HairColor.AshGrey, HairColor.SnowWhite],
        heightCm: 172, build: 22, lifespan: 65,
        abilities: new Dictionary<Ability, int> { [Ability.Agility] = 2, [Ability.Insight] = 2 },
        facets: new Dictionary<Facet, int> { [Facet.Curiosity] = 10, [Facet.Honesty] = 10, [Facet.Sociability] = -10 },
        convictions: new Dictionary<Conviction, int> { [Conviction.Faith] = 15, [Conviction.Law] = 10, [Conviction.Freedom] = 10 },
        description:
            "Apart from the ears, the tail and the eyes, a Catfolk looks like a human. " +
            "The skin is human skin, bare and smooth, with no fur on the face or the body. " +
            "There are no whiskers, no muzzle and no claws: the nose, the mouth, the teeth, the hands and the " +
            "nails are human. " +
            "They are lean, a little under middling height, and light on their feet.\n\n" +
            "The ears are a cat's ears: upright, pointed and furred, set high on the head. " +
            "A Catfolk has no other ears, and the sides of the head are smooth under the hair. " +
            "The ears turn toward a sound. " +
            "The tail is as long as the leg, furred all over, and never quite still. " +
            "Ears and tail show what the person feels, and a Catfolk cannot stop them.\n\n" +
            "The coloring follows the cat. " +
            "The skin runs through the colors of a cat's coat: cream, sand, tawny gold, russet, warm brown, smoke " +
            "grey and near black. " +
            "The hair is human hair, worn at any length, in black, brown, sand, ginger, grey or white, and often " +
            "in two of them, streaked or patched. " +
            "The fur of the ears and the tail matches the hair, sometimes with a darker tip or with rings. " +
            "The eyes are amber, gold, copper, green or pale blue, brighter than a human's, and now and then one " +
            "of each. " +
            "The pupil is a cat's: an upright slit in daylight, wide and round in the dark. " +
            "They wear light, loose clothes cut to leave the tail free, and nothing that covers the ears.",
        lore:
            "The Catfolk were human once. " +
            "They were the granary keepers of the Old Realms. " +
            "Every city of that age lived on its stores, and a guild of wardens watched them, with cats to keep " +
            "down the mice. " +
            "Their patron was a small goddess of the storehouse, the Small Huntress, who has a cat's head in the " +
            "old carvings.\n\n" +
            "In the Ashen Years the stores were all a city had. " +
            "In the second year without a summer the mice and the rats bred in the granaries, and the wardens " +
            "starved beside the grain they guarded. " +
            "Their story is that they went to the Small Huntress and asked for two things: to keep the stores " +
            "from the vermin, and to keep them from themselves. " +
            "She gave both. " +
            "The children born that winter had her ears and her tail. " +
            "They heard a mouse through a wall, and they could not eat bread. " +
            "The Catfolk call them the First Litter.\n\n" +
            "A warden who cannot eat grain can be trusted with it. " +
            "By the Catfolk account, the cities that came through the Ashen Years with their stores whole were " +
            "the ones that kept such wardens, and the charters date from then. " +
            "A grain town gives its Catfolk meat and fish, and they keep the town's stores. " +
            "This is the Warden's Portion, and many towns of the Scattered Age still pay it.\n\n" +
            "Not all of them stayed. " +
            "When the Old Realms broke, most wardens had no city left to serve. " +
            "They went out into the open grassland, where the game was, and became hunters. " +
            "The two kinds, the wards of the towns and the bands of the grassland, still count themselves one " +
            "people and marry between them.",
        portrait:
            "A human face with human skin: bare and smooth, with no fur, no whiskers and no muzzle, and a human " +
            "nose, mouth and teeth. " +
            "But in place of human ears are two cat's ears, upright, pointed and furred, set high on the top of the " +
            "head, in the color of the hair. " +
            "The pupils are upright slits, like a cat's.",
        fullBody:
            "A lean, lithe human body with bare human skin, human hands with human nails, and no fur and no " +
            "claws. " +
            "A long cat's tail, as long as the leg and furred all over in the color of the hair, hangs from the " +
            "base of the spine behind the legs. " +
            "The two furred cat's ears stand on top of the head.");

    /// <summary>How common the race is in the world: the factor its habitat weights are multiplied by.</summary>
    public double Common { get; }

    /// <summary>
    /// The habitat weight of the race in each biome it lives in: 1 tolerated, 2 good, 3 native. A
    /// biome it avoids is left out.
    /// </summary>
    public IReadOnlyDictionary<Biome, int> Habitat { get; }

    /// <summary>
    /// How frequent the race is in each biome, relative to the other races: <see cref="Common"/>
    /// times the <see cref="Habitat"/> weight. The potential population of a hamlet is shared
    /// between the races in proportion to these numbers, so only the proportions between the races
    /// within one biome matter. A biome the race does not live in is left out (society §3.2).
    /// </summary>
    public IReadOnlyDictionary<Biome, double> BiomeFrequency { get; }

    /// <summary>
    /// How much the race leans to each type of faction, 0 to 3: 3 for the kind of group it forms
    /// first, 0 for a kind it never forms. It weighs the race in the draws for the type and the
    /// lead race of a faction (society §4.4).
    /// </summary>
    public IReadOnlyDictionary<FactionType, double> FactionLeaning { get; }

    /// <summary>
    /// Whether the race is a human people. The name of a kingdom is drawn from the word lists of the
    /// human races when the lead race of its ruling faction is human (society §2 and §4.10).
    /// </summary>
    public bool Human { get; }

    /// <summary>Which name model the names of the race are drawn from (society §2, §4.10 and §7).</summary>
    public NameStyle NameStyle { get; }

    /// <summary>
    /// How the height of the land changes the frequency of the race: control points from the mean
    /// height of a hamlet to a factor on its biome frequencies. The factor runs in a straight line
    /// between two points and is constant beyond the first and the last. Two points at the same
    /// height make a step. Null when the height does not matter to the race (society §3.2).
    /// </summary>
    public IReadOnlyList<HeightFactorPoint>? HeightModifier { get; }

    /// <summary>
    /// The other races this race appreciates: peoples it trades with, lives well beside or looks up
    /// to. One-directional. No generation rule reads it yet (society §2).
    /// </summary>
    public IReadOnlyList<Race> AppreciatedRaces => appreciated.Value;

    /// <summary>
    /// The other races this race hates: peoples it fears, fights or holds a grudge against.
    /// One-directional. No generation rule reads it yet (society §2).
    /// </summary>
    public IReadOnlyList<Race> HatedRaces => hated.Value;

    /// <summary>
    /// The favourite colors of the race, the dearest first: the colors of its dress, its banners
    /// and its goods. The colors of a faction and of an outfit are drawn mostly from those of the
    /// lead race (society §2, §4.9 and §9.7).
    /// </summary>
    public IReadOnlyList<Color> FavouriteColors { get; }

    /// <summary>
    /// The kinds of fauna the race holds dear, the dearest first: the animals of its tales, its
    /// signs and its coats of arms. A kind need not live where the race lives. Can be empty
    /// (society §2 and §4.11).
    /// </summary>
    public IReadOnlyList<Fauna> FavouredFauna { get; }

    /// <summary>The kinds of flora the race holds dear, the dearest first. Can be empty (society §2 and §4.11).</summary>
    public IReadOnlyList<Flora> FavouredFlora { get; }

    /// <summary>
    /// The figures the race holds dear, the dearest first: the sun, a mountain, a ship. Things of
    /// its tales that are no kind of fauna or flora. Can be empty (society §2 and §4.11).
    /// </summary>
    public IReadOnlyList<Figure> FavouredFigures { get; }

    /// <summary>The skin colors a person of the race can have, the commonest first (society §9.2).</summary>
    public IReadOnlyList<SkinColor> SkinColors { get; }

    /// <summary>The eye colors a person of the race can have, the commonest first (society §9.2).</summary>
    public IReadOnlyList<EyeColor> EyeColors { get; }

    /// <summary>
    /// The hair colors a person of the race can have before the hair greys, the commonest first.
    /// Empty for a race without hair (society §9.2).
    /// </summary>
    public IReadOnlyList<HairColor> HairColors { get; }

    /// <summary>The height of a grown man of the race, in cm. A woman is shorter by a factor of the Parameter Set (society §10).</summary>
    public double HeightCm { get; }

    /// <summary>The build of a grown person of the race: its weight in kg per square metre of its height (society §10).</summary>
    public double Build { get; }

    /// <summary>
    /// The age at which a person of the race is fully grown, in the years of the race: what 18 is
    /// to a human (society §2 and §7).
    /// </summary>
    public int GrownAge { get; }

    /// <summary>
    /// The age a person of the race lives to, in the years of the race: what 60 is to a human. A
    /// person can be older (society §2 and §7).
    /// </summary>
    public int Lifespan { get; }

    /// <summary>
    /// How the race leans the abilities of its persons, −3 to 3. An ability it does not name is
    /// not moved. A human race names none: the human races differ in body and convictions only
    /// (society §10).
    /// </summary>
    public IReadOnlyDictionary<Ability, int> AbilityLeaning { get; }

    /// <summary>
    /// How the race leans the facets of its persons, −20 to 20. A facet it does not name is not
    /// moved. A human race names none (society §10).
    /// </summary>
    public IReadOnlyDictionary<Facet, int> FacetLeaning { get; }

    /// <summary>
    /// How the race leans the convictions of its persons, −20 to 20: what its way of life holds
    /// dear or holds off. A conviction it does not name is not moved (society §10).
    /// </summary>
    public IReadOnlyDictionary<Conviction, int> ConvictionLeaning { get; }

    /// <summary>What a person of the race looks like: build, skin, hair, eyes, dress and marks (society §2).</summary>
    public string Description { get; }

    /// <summary>Where the race comes from and what it tells about itself (society §2).</summary>
    public string Lore { get; }

    /// <summary>
    /// What a head-and-shoulders picture shows of every person of the race: the head, the face,
    /// the ears, the neck and the marks that tell the race apart. Written for the image model and
    /// not for a reader: only what can be seen, no clothes, and no color or hairstyle that
    /// differs from person to person, since the looks of the person say those (society §2 and §9).
    /// </summary>
    public string PortraitPrompt { get; }

    /// <summary>
    /// What a full-body picture shows of every person of the race beyond
    /// <see cref="PortraitPrompt"/>: the build, the proportions, the limbs and the marks of the
    /// body. Written for the image model, to the same rules (society §2 and §9).
    /// </summary>
    public string FullBodyPrompt { get; }

    /// <summary>
    /// Whether the face of a person of the race shows what the person is like: a smile, a look,
    /// a brow. False for a race whose <see cref="PortraitPrompt"/> says that its face is still:
    /// a portrait of it says no expression (society §2 and §9).
    /// </summary>
    public bool ShowsExpression { get; }

    // The relations name races by id and are resolved on first use: a race can name one that is
    // declared after it, whose field is still null while this one is constructed.
    private readonly Lazy<IReadOnlyList<Race>> appreciated;
    private readonly Lazy<IReadOnlyList<Race>> hated;

    /// <summary>
    /// The skills the race unlocks and boosts (society-generation.md section 12), in the order of
    /// <see cref="Skill.All"/>: <see cref="LeastSkillBoost"/> to <see cref="MostSkillBoost"/>, and at
    /// most <see cref="MostHumanSkillBoost"/> for a human race. Listing a locked skill with a boost of
    /// 0 or more unlocks it. A person has the boosts in full from the working age, and a child in
    /// part (see the Parameter Set).
    /// </summary>
    public IReadOnlyDictionary<Skill, int> SkillBoosts { get; }

    /// <summary>The lowest and the highest boost a race gives a skill.</summary>
    public const int LeastSkillBoost = -2, MostSkillBoost = 3;

    /// <summary>The highest boost a human race gives a skill: its way of life teaches, its body does not.</summary>
    public const int MostHumanSkillBoost = 2;

    private Race(
        string id, string name,
        double common,
        IDictionary<Biome, int> habitat,
        IDictionary<FactionType, double> leaning,
        string description, string lore,
        string portrait, string fullBody,
        bool human = false,
        NameStyle? nameStyle = null,
        IReadOnlyList<HeightFactorPoint>? heightModifier = null,
        string[]? appreciated = null,
        string[]? hated = null,
        Color[]? favouriteColors = null,
        Fauna[]? favouredFauna = null,
        Flora[]? favouredFlora = null,
        Figure[]? favouredFigures = null,
        SkinColor[]? skinColors = null,
        EyeColor[]? eyeColors = null,
        HairColor[]? hairColors = null,
        double heightCm = DefaultHeightCm,
        double build = DefaultBuild,
        int grownAge = HumanGrownAge,
        int lifespan = HumanLifespan,
        IDictionary<Ability, int>? abilities = null,
        IDictionary<Facet, int>? facets = null,
        IDictionary<Conviction, int>? convictions = null,
        IDictionary<Skill, int>? skills = null,
        bool showsExpression = true) : base(id, name)
    {
        ShowsExpression = showsExpression;
        SkillBoosts = Vocation.SkillBoostsOf(id, skills, LeastSkillBoost, human ? MostHumanSkillBoost : MostSkillBoost);
        if (habitat.Values.Any(w => w is < 0 or > 3))
            throw new ArgumentException($"Race '{id}' has a habitat weight outside 0 to 3.", nameof(habitat));
        Common = common;
        Habitat = habitat.Where(kv => kv.Value != 0).ToDictionary().AsReadOnly();
        // Rounded, so that a product such as 3 · 2.3 is 6.9 and not 6.8999999999999995.
        BiomeFrequency = Habitat.ToDictionary(kv => kv.Key, kv => Math.Round(common * kv.Value, 10)).AsReadOnly();
        if (FactionType.All.Any(t => !leaning.ContainsKey(t)) || leaning.Values.Any(v => v is < 0 or > 3))
            throw new ArgumentException($"Race '{id}' needs a leaning from 0 to 3 for every faction type.", nameof(leaning));
        FactionLeaning = new Dictionary<FactionType, double>(leaning).AsReadOnly();
        Human = human;
        NameStyle = nameStyle ?? NameStyle.Common;
        HeightModifier = heightModifier;
        this.appreciated = Resolve(appreciated);
        this.hated = Resolve(hated);
        FavouriteColors = Array.AsReadOnly(favouriteColors ?? []);
        FavouredFauna = Array.AsReadOnly(favouredFauna ?? []);
        FavouredFlora = Array.AsReadOnly(favouredFlora ?? []);
        FavouredFigures = Array.AsReadOnly(favouredFigures ?? []);
        if (FavouredFauna.Distinct().Count() != FavouredFauna.Count || FavouredFlora.Distinct().Count() != FavouredFlora.Count
            || FavouredFigures.Distinct().Count() != FavouredFigures.Count)
            throw new ArgumentException($"Race '{id}' favours a kind twice.", nameof(favouredFauna));
        SkinColors = Array.AsReadOnly(skinColors ?? []);
        EyeColors = Array.AsReadOnly(eyeColors ?? []);
        HairColors = Array.AsReadOnly(hairColors ?? []);
        if (!(heightCm > 0) || !(build > 0))
            throw new ArgumentException($"Race '{id}' needs a height and a build above 0.", nameof(heightCm));
        HeightCm = heightCm;
        Build = build;
        if (grownAge <= 0 || lifespan <= grownAge)
            throw new ArgumentException($"Race '{id}' needs a grown age above 0 and a lifespan above it.", nameof(grownAge));
        if (human && (grownAge != HumanGrownAge || lifespan != HumanLifespan))
            throw new ArgumentException($"Race '{id}' is human: a human race ages as a human does.", nameof(grownAge));
        GrownAge = grownAge;
        Lifespan = lifespan;
        AbilityLeaning = Leaning(id, abilities, MostAbilityLeaning, nameof(abilities));
        FacetLeaning = Leaning(id, facets, MostFacetLeaning, nameof(facets));
        ConvictionLeaning = Leaning(id, convictions, MostConvictionLeaning, nameof(convictions));
        if (human && (AbilityLeaning.Count > 0 || FacetLeaning.Count > 0))
            throw new ArgumentException($"Race '{id}' is human: a human race leans no ability and no facet.", nameof(abilities));
        Description = description;
        Lore = lore;
        if (string.IsNullOrWhiteSpace(portrait) || string.IsNullOrWhiteSpace(fullBody))
            throw new ArgumentException($"Race '{id}' needs a text for its portrait and one for its full-body picture.", nameof(portrait));
        PortraitPrompt = portrait;
        FullBodyPrompt = fullBody;
    }

    /// <summary>The height of a grown man and the build of a race that names none.</summary>
    public const double DefaultHeightCm = 172, DefaultBuild = 23;

    /// <summary>The most a race can lean an ability, a facet and a conviction, up or down.</summary>
    public const int MostAbilityLeaning = 3, MostFacetLeaning = 20, MostConvictionLeaning = 20;

    private static IReadOnlyDictionary<T, int> Leaning<T>(string id, IDictionary<T, int>? leaning, int most, string argument) where T : notnull
    {
        if (leaning is null) return new Dictionary<T, int>().AsReadOnly();
        if (leaning.Values.Any(v => v < -most || v > most))
            throw new ArgumentException($"Race '{id}' has a leaning outside −{most} to {most}.", argument);
        return leaning.Where(kv => kv.Value != 0).ToDictionary().AsReadOnly();
    }

    /// <summary>The grown age and the lifespan of a human race. Every race that names none has them.</summary>
    public const int HumanGrownAge = 18, HumanLifespan = 60;

    /// <summary>
    /// The age of the race at a human age: a straight line from birth to the grown age at 18, and
    /// another from there through the lifespan at 60 and on (society §7).
    /// </summary>
    public double AgeAt(double humanAge) => humanAge <= HumanGrownAge
        ? humanAge * GrownAge / HumanGrownAge
        : GrownAge + (humanAge - HumanGrownAge) * (Lifespan - GrownAge) / (HumanLifespan - HumanGrownAge);

    /// <summary>
    /// The human age of a person of the race at an age: how old a human is who is as far into its
    /// life. The whole number h with AgeAt(h) ≤ age &lt; AgeAt(h + 1). The age itself for a human
    /// race (society §7).
    /// </summary>
    public int HumanAgeOf(int age)
    {
        if (age <= 0) return 0;
        var exact = age <= GrownAge
            ? (double)age * HumanGrownAge / GrownAge
            : HumanGrownAge + (double)(age - GrownAge) * (HumanLifespan - HumanGrownAge) / (Lifespan - GrownAge);
        // The line and its inverse can differ in the last bit: the line decides.
        var human = (int)Math.Floor(exact);
        while (AgeAt(human + 1) <= age) human++;
        while (human > 0 && AgeAt(human) > age) human--;
        return human;
    }

    /// <summary>
    /// The first age of the race that is a human age. Above <see cref="LastAgeOf"/> where the
    /// race ages faster than a human and has no age that is this human age.
    /// </summary>
    public int FirstAgeOf(int humanAge) => (int)Math.Ceiling(AgeAt(Math.Max(0, humanAge)));

    /// <summary>The last age of the race that is a human age.</summary>
    public int LastAgeOf(int humanAge) => (int)Math.Ceiling(AgeAt(Math.Max(0, humanAge) + 1)) - 1;

    /// <summary>The frequency of the race in a biome: 0 in a biome it does not live in.</summary>
    public double FrequencyIn(Biome biome) => BiomeFrequency.GetValueOrDefault(biome);

    /// <summary>The height modifier of a race that only lives from a height and up.</summary>
    public static IReadOnlyList<HeightFactorPoint> OnlyFrom(double heightM) => [new(heightM, 0), new(heightM, 1)];

    /// <summary>The height modifier of a race that only lives below a height.</summary>
    public static IReadOnlyList<HeightFactorPoint> OnlyBelow(double heightM) => [new(heightM, 1), new(heightM, 0)];

    private static Lazy<IReadOnlyList<Race>> Resolve(string[]? ids) =>
        new(() => Array.AsReadOnly(Array.ConvertAll(ids ?? [], FromId)));

}
