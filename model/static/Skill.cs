namespace model;

/// <summary>
/// A skill: something a person has learned to do that play asks for, such as ride, climb, pick
/// a lock or haggle (society-generation.md section 12). 92 skills in nine groups. A skill is not
/// production, which is the vocation, and not an ability, which is what a person can do by
/// nature: a check reads the ability of the skill and the rank together. An open skill can be
/// tried by anybody at rank 0; a locked one cannot be tried at all until a vocation or a race
/// unlocks it. A rule reads <see cref="StaticType{T}.Index"/>, so a new skill goes last.
/// </summary>
public sealed class Skill : StaticType<Skill>
{
    // Travel
    public static readonly Skill Riding = new("riding", "Riding", SkillGroup.Travel, Ability.Agility,
        "Ride a horse, a mule, a camel or a reindeer: speed on the road, long days in the saddle, staying on in a fall or a fight.");
    public static readonly Skill Driving = new("driving", "Driving", SkillGroup.Travel, Ability.Attunement,
        "Drive a cart, a wagon, a sled or a team of oxen or dogs, and keep it out of the ditch.");
    public static readonly Skill Caravaneering = new("caravaneering", "Caravaneering", SkillGroup.Travel, Ability.Wits,
        "Run a train of pack animals or carts: water, fodder, loads, camps and the order of march.");
    public static readonly Skill Boating = new("boating", "Boating", SkillGroup.Travel, Ability.Agility,
        "Row, pole and paddle a small boat on rivers, lakes and the shore.");
    public static readonly Skill Seamanship = new("seamanship", "Seamanship", SkillGroup.Travel, Ability.Agility,
        "Work a sailing ship: rigging, sails, helm and knots, in calm and in storm.", locked: true);
    public static readonly Skill Navigation = new("navigation", "Navigation", SkillGroup.Travel, Ability.Wits,
        "Find the way at sea or in trackless land by the stars, the sun, charts and instruments.", locked: true);
    public static readonly Skill Pathfinding = new("pathfinding", "Pathfinding", SkillGroup.Travel, Ability.Attunement,
        "Find a way through open land without a road: the pass, the ford, the safe spring, and not getting lost.");
    public static readonly Skill Mountaineering = new("mountaineering", "Mountaineering", SkillGroup.Travel, Ability.Endurance,
        "Cross mountains and climb peaks: ropes, ice, crevasses, avalanche sense and thin air.");
    public static readonly Skill IceCraft = new("iceCraft", "Ice craft", SkillGroup.Travel, Ability.Endurance,
        "Travel on snow, glaciers and sea ice: skis, snowshoes, thin ice and the cold.");
    public static readonly Skill DesertCraft = new("desertCraft", "Desert craft", SkillGroup.Travel, Ability.Endurance,
        "Travel desert and dry scrub: water, heat, dunes, salt flats and sandstorms.");
    public static readonly Skill ForestCraft = new("forestCraft", "Forest craft", SkillGroup.Travel, Ability.Attunement,
        "Move through deep forest and rain forest: trails, undergrowth, keeping a heading under the canopy.");
    public static readonly Skill MarshCraft = new("marshCraft", "Marsh craft", SkillGroup.Travel, Ability.Attunement,
        "Cross marsh, swamp and mangrove: firm ground, channels, leeches and fevers.");
    public static readonly Skill WeatherLore = new("weatherLore", "Weather lore", SkillGroup.Travel, Ability.Attunement,
        "Read the sky: the storm, the snow, the flood, and the right day to set out.");
    public static readonly Skill Running = new("running", "Running", SkillGroup.Travel, Ability.Endurance,
        "Run far and fast: carry a message, outrun a pursuer, keep a forced march with a load.");

    // Wilderness
    public static readonly Skill Survival = new("survival", "Survival", SkillGroup.Wilderness, Ability.Endurance,
        "Live off the land: food, water, shelter and fire for days away from any settlement.");
    public static readonly Skill Tracking = new("tracking", "Tracking", SkillGroup.Wilderness, Ability.Insight,
        "Read tracks and signs, and follow a beast or a person for days.");
    public static readonly Skill Trapping = new("trapping", "Trapping", SkillGroup.Wilderness, Ability.Wits,
        "Set snares, pits and deadfalls for game, or for people.");
    public static readonly Skill Fishing = new("fishing", "Fishing", SkillGroup.Wilderness, Ability.Attunement,
        "Catch fish with line, net, trap or spear.");
    public static readonly Skill Herbalism = new("herbalism", "Herbalism", SkillGroup.Wilderness, Ability.Wits,
        "Find and know plants: food, remedies, poisons, dyes.");
    public static readonly Skill AnimalHandling = new("animalHandling", "Animal handling", SkillGroup.Wilderness, Ability.Attunement,
        "Calm, lead and care for beasts: mounts, pack animals, dogs, herds.");
    public static readonly Skill AnimalTraining = new("animalTraining", "Animal training", SkillGroup.Wilderness, Ability.Attunement,
        "Train a beast to a task: a hawk to hunt, a horse to war, a dog to guard.", locked: true);

    // Body
    public static readonly Skill Athletics = new("athletics", "Athletics", SkillGroup.Body, Ability.Might,
        "Lift, push, carry, throw a heavy thing, break down a door, jump a gap.");
    public static readonly Skill Climbing = new("climbing", "Climbing", SkillGroup.Body, Ability.Might,
        "Climb walls, cliffs, trees, ropes and rigging.");
    public static readonly Skill Swimming = new("swimming", "Swimming", SkillGroup.Body, Ability.Endurance,
        "Swim, keep afloat in armour or a current, cross a river.");
    public static readonly Skill Diving = new("diving", "Diving", SkillGroup.Body, Ability.Endurance,
        "Dive deep, hold the breath long, work and see under water.");
    public static readonly Skill Acrobatics = new("acrobatics", "Acrobatics", SkillGroup.Body, Ability.Agility,
        "Tumble, balance on a ledge or a rope, fall without harm, squeeze through a gap.");
    public static readonly Skill EscapeArtist = new("escapeArtist", "Escape artist", SkillGroup.Body, Ability.Agility,
        "Slip bonds and manacles, wriggle through bars and out of a grip.");

    // Combat
    public static readonly Skill Blades = new("blades", "Blades", SkillGroup.Combat, Ability.Agility,
        "Swords, sabres, long knives and daggers.");
    public static readonly Skill AxesAndMaces = new("axesAndMaces", "Axes and maces", SkillGroup.Combat, Ability.Might,
        "Axes, maces, hammers, clubs and flails.");
    public static readonly Skill SpearsAndPolearms = new("spearsAndPolearms", "Spears and polearms", SkillGroup.Combat, Ability.Might,
        "Spears, pikes, halberds and staves.");
    public static readonly Skill Bows = new("bows", "Bows", SkillGroup.Combat, Ability.Dexterity,
        "Short bows, long bows, horse bows.");
    public static readonly Skill Crossbows = new("crossbows", "Crossbows", SkillGroup.Combat, Ability.Dexterity,
        "Crossbows of every size, and their loading.");
    public static readonly Skill Throwing = new("throwing", "Throwing", SkillGroup.Combat, Ability.Dexterity,
        "Knives, javelins, slings, bolas and stones.");
    public static readonly Skill Brawling = new("brawling", "Brawling", SkillGroup.Combat, Ability.Might,
        "Fists, wrestling and the dirty tricks of a tavern fight.");
    public static readonly Skill Shields = new("shields", "Shields", SkillGroup.Combat, Ability.Endurance,
        "Block, cover another, hold a shield wall.");
    public static readonly Skill Evasion = new("evasion", "Evasion", SkillGroup.Combat, Ability.Agility,
        "Dodge a blow, an arrow or a falling stone.");
    public static readonly Skill MountedFighting = new("mountedFighting", "Mounted fighting", SkillGroup.Combat, Ability.Agility,
        "Fight from the saddle: the lance, the charge, the bow on horseback.", locked: true);
    public static readonly Skill Tactics = new("tactics", "Tactics", SkillGroup.Combat, Ability.Wits,
        "Lead a small band in a fight: choose the ground, the moment and who goes where.");

    // Stealth
    public static readonly Skill Sneaking = new("sneaking", "Sneaking", SkillGroup.Stealth, Ability.Agility,
        "Move without being heard or seen.");
    public static readonly Skill Hiding = new("hiding", "Hiding", SkillGroup.Stealth, Ability.Agility,
        "Stay unseen while still: in the shadows, behind cover, in a crowd.");
    public static readonly Skill Shadowing = new("shadowing", "Shadowing", SkillGroup.Stealth, Ability.Insight,
        "Follow a person through a town without being noticed.");
    public static readonly Skill Watchfulness = new("watchfulness", "Watchfulness", SkillGroup.Stealth, Ability.Insight,
        "Keep watch: notice the one who sneaks, the hand in a pocket, the ambush ahead.");
    public static readonly Skill Searching = new("searching", "Searching", SkillGroup.Stealth, Ability.Insight,
        "Find what is hidden in a place: a door, a compartment, a trap, a clue.");
    public static readonly Skill SleightOfHand = new("sleightOfHand", "Sleight of hand", SkillGroup.Stealth, Ability.Dexterity,
        "Palm, swap and conjure small things, cheat at dice and cards.");
    public static readonly Skill PickPockets = new("pickPockets", "Pick pockets", SkillGroup.Stealth, Ability.Dexterity,
        "Take a purse or a key from a person who does not notice, or plant one.", locked: true);
    public static readonly Skill PickLocks = new("pickLocks", "Pick locks", SkillGroup.Stealth, Ability.Dexterity,
        "Open a lock without its key.", locked: true);
    public static readonly Skill DisarmTraps = new("disarmTraps", "Disarm traps", SkillGroup.Stealth, Ability.Dexterity,
        "Make a found trap safe, or set it off from a distance.", locked: true);
    public static readonly Skill Disguise = new("disguise", "Disguise", SkillGroup.Stealth, Ability.Wits,
        "Look like somebody else: another rank, trade, people or sex.");
    public static readonly Skill Forgery = new("forgery", "Forgery", SkillGroup.Stealth, Ability.Dexterity,
        "Copy a hand, a seal or a document so that it passes.", locked: true);
    public static readonly Skill Poisons = new("poisons", "Poisons", SkillGroup.Stealth, Ability.Wits,
        "Make, use, taste out and treat poisons.", locked: true);
    public static readonly Skill Smuggling = new("smuggling", "Smuggling", SkillGroup.Stealth, Ability.Wits,
        "Hide goods and carry them past a toll, a gate or a search.");
    public static readonly Skill Streetwise = new("streetwise", "Streetwise", SkillGroup.Stealth, Ability.Insight,
        "Know the underside of a town: the fence, the black market, who to ask and who not to.");
    public static readonly Skill Ambush = new("ambush", "Ambush", SkillGroup.Stealth, Ability.Wits,
        "Lay an ambush and strike first from hiding.");
    public static readonly Skill LipReading = new("lipReading", "Lip reading", SkillGroup.Stealth, Ability.Insight,
        "Read what is said from the lips, across a hall or a square.", locked: true);

    // Interaction
    public static readonly Skill Persuasion = new("persuasion", "Persuasion", SkillGroup.Interaction, Ability.Presence,
        "Win somebody over with reasons and good will.");
    public static readonly Skill Deception = new("deception", "Deception", SkillGroup.Interaction, Ability.Presence,
        "Lie, bluff and mislead, and keep a story straight.");
    public static readonly Skill Intimidation = new("intimidation", "Intimidation", SkillGroup.Interaction, Ability.Presence,
        "Make somebody afraid enough to do what is asked.");
    public static readonly Skill ReadingPeople = new("readingPeople", "Reading people", SkillGroup.Interaction, Ability.Insight,
        "Tell a lie, a mood or an intent from a face, a voice or a smell.");
    public static readonly Skill Haggling = new("haggling", "Haggling", SkillGroup.Interaction, Ability.Wits,
        "Bargain over a price, a wage or a ransom.");
    public static readonly Skill Bribery = new("bribery", "Bribery", SkillGroup.Interaction, Ability.Insight,
        "Know whom to bribe, how much and how to offer it without offence.");
    public static readonly Skill Etiquette = new("etiquette", "Etiquette", SkillGroup.Interaction, Ability.Presence,
        "Behave right at a court, a temple or a foreign hearth: titles, gifts, precedence.");
    public static readonly Skill Leadership = new("leadership", "Leadership", SkillGroup.Interaction, Ability.Presence,
        "Lead, rally and hold a band together, in a fight and on a long road.");
    public static readonly Skill Oratory = new("oratory", "Oratory", SkillGroup.Interaction, Ability.Presence,
        "Move a crowd or an assembly with a speech.");
    public static readonly Skill Diplomacy = new("diplomacy", "Diplomacy", SkillGroup.Interaction, Ability.Wits,
        "Settle a quarrel, broker a deal between two sides, keep a truce.");
    public static readonly Skill Seduction = new("seduction", "Seduction", SkillGroup.Interaction, Ability.Beauty,
        "Charm somebody who is drawn to the person.");
    public static readonly Skill Carousing = new("carousing", "Carousing", SkillGroup.Interaction, Ability.Endurance,
        "Drink, sing and make friends in a tavern, and hear what is said there.");
    public static readonly Skill Performance = new("performance", "Performance", SkillGroup.Interaction, Ability.Presence,
        "Music, song, story and dance before an audience.");
    public static readonly Skill Gambling = new("gambling", "Gambling", SkillGroup.Interaction, Ability.Wits,
        "Know the odds of dice, cards and bets, and the players at a table.");
    public static readonly Skill Interrogation = new("interrogation", "Interrogation", SkillGroup.Interaction, Ability.Insight,
        "Get the truth out of somebody who does not want to give it.");
    public static readonly Skill Teaching = new("teaching", "Teaching", SkillGroup.Interaction, Ability.Presence,
        "Teach a skill to another: the way the player learns from a person of the world.");

    // Knowledge
    public static readonly Skill ReadingAndWriting = new("readingAndWriting", "Reading and writing", SkillGroup.Knowledge, Ability.Wits,
        "Read and write: letters, signs, contracts, books. Most persons cannot.", locked: true);
    public static readonly Skill Reckoning = new("reckoning", "Reckoning", SkillGroup.Knowledge, Ability.Wits,
        "Count, weigh and keep accounts, and see where the numbers do not add up.");
    public static readonly Skill Law = new("law", "Law", SkillGroup.Knowledge, Ability.Wits,
        "The law of a kingdom: rights, courts, fines, contracts and who may judge whom.");
    public static readonly Skill History = new("history", "History", SkillGroup.Knowledge, Ability.Wits,
        "The past: the Old Realms, the Ashen Years, the ruins and who built them.");
    public static readonly Skill Heraldry = new("heraldry", "Heraldry", SkillGroup.Knowledge, Ability.Wits,
        "Read a coat of arms, and know the houses and the factions behind it.");
    public static readonly Skill Religion = new("religion", "Religion", SkillGroup.Knowledge, Ability.Wits,
        "The beliefs and their aspects, rites, holy places and taboos.");
    public static readonly Skill ArcaneLore = new("arcaneLore", "Arcane lore", SkillGroup.Knowledge, Ability.Wits,
        "What is known of magic, its workings, its places and its dangers.");
    public static readonly Skill MonsterLore = new("monsterLore", "Monster lore", SkillGroup.Knowledge, Ability.Wits,
        "The beasts that hunt people: their signs, their lairs, their weak spots.");
    public static readonly Skill Geography = new("geography", "Geography", SkillGroup.Knowledge, Ability.Wits,
        "The lands, the routes, the peoples, and reading and drawing maps.");
    public static readonly Skill Engineering = new("engineering", "Engineering", SkillGroup.Knowledge, Ability.Wits,
        "How mines, bridges, canals, walls, siege engines and mechanisms are built, and how they fail.", locked: true);
    public static readonly Skill Appraisal = new("appraisal", "Appraisal", SkillGroup.Knowledge, Ability.Insight,
        "Judge the worth of a thing: a gem, a horse, a blade, a fake.");
    public static readonly Skill Ciphers = new("ciphers", "Ciphers", SkillGroup.Knowledge, Ability.Wits,
        "Write and break codes and hidden writing.", locked: true);

    // Care
    public static readonly Skill FirstAid = new("firstAid", "First aid", SkillGroup.Care, Ability.Dexterity,
        "Stop bleeding, bind a wound, set a bone, keep somebody alive until help comes.");
    public static readonly Skill Medicine = new("medicine", "Medicine", SkillGroup.Care, Ability.Wits,
        "Treat illness and wounds properly: surgery, remedies, fevers.", locked: true);
    public static readonly Skill Mending = new("mending", "Mending", SkillGroup.Care, Ability.Dexterity,
        "Repair gear in the field: a strap, a wheel, a sail, a link of mail.");

    // Supernatural
    public static readonly Skill SenseMagic = new("senseMagic", "Sense magic", SkillGroup.Supernatural, Ability.Magic,
        "Feel a working, a ward or a cursed thing near by.");
    public static readonly Skill Spellcraft = new("spellcraft", "Spellcraft", SkillGroup.Supernatural, Ability.Magic,
        "Cast spells.", locked: true);
    public static readonly Skill Ritual = new("ritual", "Ritual", SkillGroup.Supernatural, Ability.Magic,
        "The long workings: wards, circles, summonings, done with others.", locked: true);
    public static readonly Skill Enchanting = new("enchanting", "Enchanting", SkillGroup.Supernatural, Ability.Magic,
        "Bind magic into a thing.", locked: true);
    public static readonly Skill Divination = new("divination", "Divination", SkillGroup.Supernatural, Ability.Magic,
        "Read what is hidden or to come: by cards, bones, stars or trance.", locked: true);
    public static readonly Skill Alchemy = new("alchemy", "Alchemy", SkillGroup.Supernatural, Ability.Wits,
        "Make potions, reagents and transmutations.", locked: true);
    public static readonly Skill Rites = new("rites", "Rites", SkillGroup.Supernatural, Ability.Presence,
        "Bless, bury, consecrate and exorcise in the name of a belief.", locked: true);

    /// <summary>The lowest and the highest rank a person can have in a skill.</summary>
    public const int LowestRank = 0, HighestRank = 10;

    /// <summary>The kind of play the skill serves.</summary>
    public SkillGroup Group { get; }

    /// <summary>The ability a check adds to the rank.</summary>
    public Ability Ability { get; }

    /// <summary>
    /// Whether the skill is locked: a person cannot try it until its vocation or its race
    /// unlocks it. An open skill can be tried by anybody, at rank 0 without training.
    /// </summary>
    public bool Locked { get; }

    /// <summary>What the skill does.</summary>
    public string Description { get; }

    private Skill(string id, string name, SkillGroup group, Ability ability, string description, bool locked = false) : base(id, name)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException($"Skill '{id}' needs a description.", nameof(description));
        (Group, Ability, Locked, Description) = (group, ability, locked, description);
    }
}
