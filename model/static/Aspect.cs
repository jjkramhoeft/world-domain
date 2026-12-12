namespace model;

/// <summary>
/// An aspect of the nature of God (society-generation.md section 11.1). There is one God, and
/// a belief holds one aspect above all the others. The list holds the 72 focuses of the notes,
/// merged to 40: a focus that is no aspect of its own is a wording of one.
/// </summary>
/// <remarks>
/// The generation reads the index of an aspect and draws by index from its wordings and its
/// epithets, so a new aspect goes last, and a new wording or epithet goes last in its list:
/// anything else changes the names of the beliefs of every world.
/// </remarks>
public sealed class Aspect : StaticType<Aspect>
{
    // ───────────────────────── Virtue ─────────────────────────

    public static readonly Aspect Justice = new(
        "justice", "Justice", AspectGroup.Virtue,
        wordings: ["Justice", "Judgement", "Fairness"],
        epithets: ["Even Scale", "Just", "Weigher of Deeds"],
        symbol: "Scale", faithful: "Weighers", byname: "the Scale-counters",
        conviction: Conviction.Law, opposite: "mercy", holyPlace: HolyPlaceKind.Temple, land: AspectLand.Anywhere,
        description: "God weighs every deed, and what is owed is paid.",
        lore: "Its judges sit in the open and take no fee. A debt, a theft and a killing are all the same thing to it: a weight on one side that needs its like on the other.");

    public static readonly Aspect Honor = new(
        "honor", "Honor", AspectGroup.Virtue,
        wordings: ["Honor", "Courage", "Valor", "the Kept Word"],
        epithets: ["Unflinching", "Kept Word", "First Through the Gate"],
        symbol: "White Banner", faithful: "Sworn", byname: "the Braggarts",
        conviction: Conviction.Power, opposite: null, holyPlace: HolyPlaceKind.Temple, land: AspectLand.Anywhere,
        description: "God is in the one who stands when the others run, and in the word that is kept.",
        lore: "A promise made before its altar cannot be taken back by either side. Its faithful would sooner lose a war than win it by a lie.");

    public static readonly Aspect Wisdom = new(
        "wisdom", "Wisdom", AspectGroup.Virtue,
        wordings: ["Wisdom", "Patience", "Prudence"],
        epithets: ["Slow Answer", "Patient", "One Who Waits"],
        symbol: "Knot", faithful: "Patient", byname: "the Ditherers",
        conviction: Conviction.Knowledge, opposite: null, holyPlace: HolyPlaceKind.Temple, land: AspectLand.Anywhere,
        description: "God does not hurry, and neither should the one who would understand.",
        lore: "Its teachers answer a question on the third day. Rulers send for them, and regret the wait and seldom the answer.");

    public static readonly Aspect Love = new(
        "love", "Love", AspectGroup.Virtue,
        wordings: ["Love", "the Heart", "Affection"],
        epithets: ["Beloved", "Open Door", "One Who Stays"],
        symbol: "Rose", faithful: "Beloved", byname: "the Moon-calves",
        conviction: Conviction.Family, opposite: "duty", holyPlace: HolyPlaceKind.Temple, land: AspectLand.Anywhere,
        description: "God is what one person feels for another, and nothing else is holy.",
        lore: "It weds whoever asks, against any family and any law. Half the runaways of a kingdom are found at its door.");

    public static readonly Aspect Mercy = new(
        "mercy", "Mercy", AspectGroup.Virtue,
        wordings: ["Mercy", "Compassion", "Forgiveness"],
        epithets: ["Merciful", "Open Hand", "One Who Forgives"],
        symbol: "Open Hand", faithful: "Open-handed", byname: "the Soft-hands",
        conviction: null, opposite: "justice", holyPlace: HolyPlaceKind.Shrine, land: new(Poor: 1),
        description: "God lets go of what is owed, and asks the same of everyone.",
        lore: "Its houses take in the sick, the mad and the condemned, and ask no name. A judge who sends it a prisoner has closed the case.");

    public static readonly Aspect Humility = new(
        "humility", "Humility", AspectGroup.Virtue,
        wordings: ["Humility", "Selflessness", "Modesty"],
        epithets: ["Least", "Bowed Head", "Unnamed"],
        symbol: "Bare Foot", faithful: "Lowly", byname: "the Dust-eaters",
        conviction: null, opposite: "wealth", holyPlace: HolyPlaceKind.Shrine, land: new(Poor: 1.5),
        description: "God is found by the one who makes itself small.",
        lore: "Its faithful take the lowest seat and the last bowl. A lord who joins it gives up the name of the house, and the house seldom forgives it.");

    public static readonly Aspect Sacrifice = new(
        "sacrifice", "Sacrifice", AspectGroup.Virtue,
        wordings: ["Sacrifice", "the Offering", "the Gift"],
        epithets: ["Given", "One Who Paid", "First Offering"],
        symbol: "Altar Stone", faithful: "Givers", byname: "the Butchers",
        conviction: Conviction.Tradition, opposite: null, holyPlace: HolyPlaceKind.Temple, land: AspectLand.Anywhere,
        description: "God gave something up to make the world, and the debt is paid in kind.",
        lore: "The first of every harvest, herd and catch goes to its altar. What is given must be missed: a gift that costs nothing is an insult.");

    // ───────────────────────── Bond ─────────────────────────

    public static readonly Aspect Duty = new(
        "duty", "Duty", AspectGroup.Bond,
        wordings: ["Duty", "Obedience", "Service"],
        epithets: ["Taskgiver", "Yoke", "One Who Appoints"],
        symbol: "Yoke", faithful: "Bound", byname: "the Oxen",
        conviction: Conviction.Law, opposite: "love", holyPlace: HolyPlaceKind.Temple, land: new(Rich: 0.5),
        description: "God has given every person a place and a task, and to keep them is the whole of the good.",
        lore: "It asks what one's father did and says: that. Its stewards and soldiers are prized by every ruler, and trusted by none who mean to change anything.");

    public static readonly Aspect Loyalty = new(
        "loyalty", "Loyalty", AspectGroup.Bond,
        wordings: ["Loyalty", "Faithfulness", "the Oath"],
        epithets: ["Steadfast", "Unbroken Oath", "One Who Holds"],
        symbol: "Link", faithful: "Steadfast", byname: "the Hounds",
        conviction: Conviction.Tradition, opposite: null, holyPlace: HolyPlaceKind.Temple, land: AspectLand.Anywhere,
        description: "God is the tie between the one who swears and the one sworn to.",
        lore: "An oath is taken with both hands on an iron chain, and each side keeps a link. It does not ask whether the lord is good.");

    public static readonly Aspect Family = new(
        "family", "Family", AspectGroup.Bond,
        wordings: ["Family", "Kinship", "the Hearth", "the Forebears"],
        epithets: ["First Parent", "Mother of Houses", "Keeper of the Fire"],
        symbol: "Hearth", faithful: "Kin", byname: "the Cousins",
        conviction: Conviction.Family, opposite: null, holyPlace: HolyPlaceKind.Temple, land: AspectLand.Anywhere,
        description: "God is the first parent, and every house is a branch of one house.",
        lore: "Every home has its altar by the fire, with the names of the dead of the house. Its priests are the eldest, and its only sin is to leave one's own without bread.");

    public static readonly Aspect Community = new(
        "community", "Community", AspectGroup.Bond,
        wordings: ["Community", "Society", "Fellowship", "the Commons"],
        epithets: ["Many Hands", "Common Table", "One Among All"],
        symbol: "Long Table", faithful: "Fellows", byname: "the Crumb-sharers",
        conviction: Conviction.Law, opposite: null, holyPlace: HolyPlaceKind.Temple, land: new(Poor: 0.5),
        description: "God is not in any one person: God is what people are together.",
        lore: "It eats at one table and stores its grain in one barn. A village of it has no beggar and no rich house, and little patience with a lord.");

    public static readonly Aspect Civilization = new(
        "civilization", "Civilization", AspectGroup.Bond,
        wordings: ["Civilization", "the City", "the Wall", "Craft"],
        epithets: ["Builder", "First Wall", "Layer of Stones"],
        symbol: "Gate", faithful: "Builders", byname: "the Wall-lickers",
        conviction: Conviction.Law, opposite: "wilderness", holyPlace: HolyPlaceKind.Temple, land: new(Base: 0.5, Rich: 2),
        description: "God set people to build, and a city is the nearest thing to God that hands have made.",
        lore: "It blesses a road, a bridge and a wall as others bless a field. To pull down what was built well is its one unforgivable act.");

    public static readonly Aspect Order = new(
        "order", "Order", AspectGroup.Bond,
        wordings: ["Order", "Rank", "the Pattern"],
        epithets: ["Straight Line", "Measurer", "One Who Sets in Place"],
        symbol: "Plumb Line", faithful: "Ordered", byname: "the Rule-lovers",
        conviction: Conviction.Law, opposite: "change", holyPlace: HolyPlaceKind.Temple, land: new(Rich: 1),
        description: "God is the pattern in things, and whatever is out of its place is a wound in it.",
        lore: "It numbers the streets, the ranks and the hours. Its faithful keep the best records in any kingdom, and the longest list of what is not allowed.");

    // ───────────────────────── Devotion ─────────────────────────

    public static readonly Aspect Devotion = new(
        "devotion", "Devotion", AspectGroup.Devotion,
        wordings: ["Devotion", "Piety", "Worship", "Prayer"],
        epithets: ["Listener", "One Who Hears", "Ever-near"],
        symbol: "Bell", faithful: "Devout", byname: "the Knee-benders",
        conviction: Conviction.Faith, opposite: null, holyPlace: HolyPlaceKind.Shrine, land: AspectLand.Anywhere,
        description: "God is the one who is prayed to, and prayer is all that God asks.",
        lore: "Its bell is rung at the set hours and work stops where it is heard. What one does between the hours is one's own affair.");

    public static readonly Aspect Contemplation = new(
        "contemplation", "Contemplation", AspectGroup.Devotion,
        wordings: ["Contemplation", "Meditation", "Stillness", "Silence"],
        epithets: ["Still Water", "Silent", "Unmoving"],
        symbol: "Still Pool", faithful: "Silent", byname: "the Sleepers",
        conviction: Conviction.Faith, opposite: null, holyPlace: HolyPlaceKind.Cave, land: new(Rough: 0.5),
        description: "God is heard only when everything else is quiet.",
        lore: "Its houses stand far from roads, and a guest is fed without a word. A teacher of it is known by how long a pupil can sit before asking.");

    public static readonly Aspect Asceticism = new(
        "asceticism", "Asceticism", AspectGroup.Devotion,
        wordings: ["Asceticism", "Fasting", "the Empty Bowl", "Want"],
        epithets: ["Empty Bowl", "Unburdened", "One Who Needs Nothing"],
        symbol: "Empty Bowl", faithful: "Bowl-bearers", byname: "the Starvelings",
        conviction: Conviction.Faith, opposite: "pleasure", holyPlace: HolyPlaceKind.Cave, land: new(Poor: 1, Dry: 0.5),
        description: "God needs nothing, and the one who needs least is nearest.",
        lore: "Its faithful own a bowl, a blanket and a staff. They are fed by those who are not ready to follow them, which is nearly everyone.");

    public static readonly Aspect Mysticism = new(
        "mysticism", "Mysticism", AspectGroup.Devotion,
        wordings: ["Mysticism", "the Hidden", "Vision", "the Veil"],
        epithets: ["Veiled", "Unspoken", "One Behind the World"],
        symbol: "Veil", faithful: "Veiled", byname: "the Smoke-breathers",
        conviction: Conviction.Faith, opposite: "knowledge", holyPlace: HolyPlaceKind.Cave, land: new(Base: 0.5, Arcane: 3),
        description: "God cannot be told, only met, and the meeting cannot be told either.",
        lore: "It has no book and wants none. Its seers go under the earth or into the smoke, and those who come back are listened to and not understood.");

    // ───────────────────────── Worldly ─────────────────────────

    public static readonly Aspect Knowledge = new(
        "knowledge", "Knowledge", AspectGroup.Worldly,
        wordings: ["Knowledge", "Learning", "Truth"],
        epithets: ["Lamp", "Knower", "One Who Is Not Deceived"],
        symbol: "Lamp", faithful: "Lamplighters", byname: "the Ink-drinkers",
        conviction: Conviction.Knowledge, opposite: "mysticism", holyPlace: HolyPlaceKind.Temple, land: new(Rich: 1),
        description: "God knows, and to learn a true thing is to come one step nearer.",
        lore: "Its temples are libraries, and a copied book is an offering. It holds an error to be worse than a crime, and has said so to kings.");

    public static readonly Aspect Magic = new(
        "magic", "Magic", AspectGroup.Worldly,
        wordings: ["Magic", "the Art", "the Weave"],
        epithets: ["Source", "Unseen Hand", "First Word"],
        symbol: "Spiral", faithful: "Adepts", byname: "the Hex-mongers",
        conviction: Conviction.Knowledge, opposite: null, holyPlace: HolyPlaceKind.Temple, land: new(Base: 0.1, Arcane: 6),
        description: "God is the power that magic draws on, and to work it is to touch God.",
        lore: "It holds that a spell is a prayer that is answered. The mages mostly call that flattery, and come to its rites all the same.");

    public static readonly Aspect Pleasure = new(
        "pleasure", "Pleasure", AspectGroup.Worldly,
        wordings: ["Pleasure", "Sensuality", "Joy", "the Feast"],
        epithets: ["Glad", "Full Cup", "One Who Laughs"],
        symbol: "Full Cup", faithful: "Revellers", byname: "the Sots",
        conviction: Conviction.Pleasures, opposite: "asceticism", holyPlace: HolyPlaceKind.Temple, land: new(Rich: 1.5),
        description: "God made the world sweet, and to refuse the sweetness is the only blasphemy.",
        lore: "Its feasts are open to anyone who brings something. Its neighbours complain of the noise and send their sons and daughters by the back way.");

    public static readonly Aspect Wealth = new(
        "wealth", "Wealth", AspectGroup.Worldly,
        wordings: ["Wealth", "Plenty", "Fortune", "Trade"],
        epithets: ["Golden Hand", "Open Purse", "Giver of Plenty"],
        symbol: "Coin", faithful: "Prosperous", byname: "the Coin-kissers",
        conviction: Conviction.Wealth, opposite: "humility", holyPlace: HolyPlaceKind.Temple, land: new(Base: 0.5, Rich: 2.5),
        description: "God rewards, and what a person has is the measure of how it stands with God.",
        lore: "Its temples lend at interest and keep honest scales. It holds the poor to be loved less, and gives to them so as to be loved more.");

    public static readonly Aspect Fertility = new(
        "fertility", "Fertility", AspectGroup.Worldly,
        wordings: ["Fertility", "Procreation", "the Harvest", "Birth"],
        epithets: ["Full Granary", "Sower", "Mother of the Field"],
        symbol: "Sheaf", faithful: "Sowers", byname: "the Rabbits",
        conviction: Conviction.Family, opposite: null, holyPlace: HolyPlaceKind.Temple, land: new(Wet: 0.5),
        description: "God is what makes the field, the herd and the house bear.",
        lore: "Its rites follow the plough and the cradle. A house without children and a field left fallow are the same grief to it, and are prayed over the same way.");

    // ───────────────────────── Course ─────────────────────────

    public static readonly Aspect Time = new(
        "time", "Time", AspectGroup.Course,
        wordings: ["Time", "the Seasons", "the Hours", "Memory"],
        epithets: ["Unhurried", "Turning Wheel", "One Who Remembers"],
        symbol: "Wheel", faithful: "Reckoners", byname: "the Day-counters",
        conviction: Conviction.Tradition, opposite: null, holyPlace: HolyPlaceKind.Temple, land: AspectLand.Anywhere,
        description: "God is the turning of the year, and everything that has been comes round again.",
        lore: "It keeps the calendar, and so it says when to sow, when to wed and when the tax is due. Nobody loves it and nobody can do without it.");

    public static readonly Aspect Life = new(
        "life", "Life", AspectGroup.Course,
        wordings: ["Life", "Breath", "Growth", "Health"],
        epithets: ["Breath", "Giver", "Quickener"],
        symbol: "Seed", faithful: "Living", byname: "the Leeches",
        conviction: null, opposite: "death", holyPlace: HolyPlaceKind.Spring, land: new(Wet: 1),
        description: "God is the breath in every living thing, and to keep it there is the highest work.",
        lore: "Its healers treat a friend and an enemy alike, and will not help at a hanging. It buries its dead quickly and does not speak of them.");

    public static readonly Aspect Death = new(
        "death", "Death", AspectGroup.Course,
        wordings: ["Death", "the End", "Rest", "the Last Door"],
        epithets: ["Last Door", "Quiet One", "One Who Waits at the End"],
        symbol: "Door", faithful: "Doorkeepers", byname: "the Crows",
        conviction: Conviction.Tradition, opposite: "life", holyPlace: HolyPlaceKind.Cave, land: new(Cold: 0.5, Rough: 0.5),
        description: "God waits at the end of every life, and a life is the road there.",
        lore: "Its priests wash the dead, keep the graves and remember the names. It is not grim: it holds that the door opens onto something, and it is in no hurry.");

    public static readonly Aspect Change = new(
        "change", "Change", AspectGroup.Course,
        wordings: ["Change", "Transformation", "Chance", "the Road"],
        epithets: ["Shifting", "One Who Turns", "Many-shaped"],
        symbol: "Moth", faithful: "Turned", byname: "the Weathercocks",
        conviction: Conviction.Freedom, opposite: "order", holyPlace: HolyPlaceKind.Shrine, land: AspectLand.Anywhere,
        description: "God never holds one shape, and whatever stays as it is has turned away.",
        lore: "Its faithful take a new name at each turn of their lives. It has no temple older than a generation: it burns them and builds again.");

    public static readonly Aspect Creation = new(
        "creation", "Creation", AspectGroup.Course,
        wordings: ["Creation", "the Making", "the Beginning"],
        epithets: ["Maker", "First Hand", "One Who Began"],
        symbol: "Kiln", faithful: "Made", byname: "the Mud-shapers",
        conviction: Conviction.Tradition, opposite: null, holyPlace: HolyPlaceKind.Temple, land: AspectLand.Anywhere,
        description: "God made the world once, and every thing well made is a part of that work.",
        lore: "A potter, a smith and a mother are its priests, each at their own work. It holds a thing made badly on purpose to be a lie.");

    // ───────────────────────── Living world ─────────────────────────

    public static readonly Aspect Nature = new(
        "nature", "Nature", AspectGroup.LivingWorld,
        wordings: ["Nature", "the Green", "the Forests", "the Grove", "Plants"],
        epithets: ["Green One", "Root", "One Who Grows"],
        symbol: "Tree", faithful: "Rooted", byname: "the Moss-backs",
        conviction: Conviction.Nature, opposite: null, holyPlace: HolyPlaceKind.Grove, land: new(Base: 0.5, Wet: 1.5),
        description: "God is the green of the world, and people are one growth among many.",
        lore: "It plants a tree for every birth and cuts none without asking. Its groves are older than the kingdoms around them, and it means to keep them so.");

    public static readonly Aspect Wilderness = new(
        "wilderness", "Wilderness", AspectGroup.LivingWorld,
        wordings: ["Wilderness", "the Wild", "the Hunt", "Animals", "the Beasts"],
        epithets: ["Untamed", "Howl", "Shepherd of Beasts"],
        symbol: "Antler", faithful: "Wild", byname: "the Wolf-suckled",
        conviction: Conviction.Nature, opposite: "civilization", holyPlace: HolyPlaceKind.Grove, land: new(Base: 0.5, Poor: 1.5, Rough: 1),
        description: "God lives where no one has ploughed, and is met in the beast that will not be owned.",
        lore: "Its faithful hunt on foot and thank what they kill. They hold a fence to be a small sin and a city a great one.");

    public static readonly Aspect Elements = new(
        "elements", "The Elements", AspectGroup.LivingWorld,
        wordings: ["the Elements", "Fire", "the Volcanoes", "the Four"],
        epithets: ["Kindler", "Fourfold", "One Who Burns"],
        symbol: "Flame", faithful: "Kindled", byname: "the Cinder-heads",
        conviction: Conviction.Nature, opposite: null, holyPlace: HolyPlaceKind.Peak, land: new(Base: 0.5, Rough: 1.5, Hot: 0.5),
        description: "God is the fire in the mountain and in the hearth, and earth, water and air are what fire has made.",
        lore: "Its fire is carried from the first altar and has never gone out. A new house of the belief begins with a coal and a long walk.");

    // ───────────────────────── Heavens ─────────────────────────

    public static readonly Aspect Sun = new(
        "sun", "The Sun", AspectGroup.Heavens,
        wordings: ["the Sun", "the Day", "the Dawn", "Light"],
        epithets: ["Unsleeping Eye", "Dawnbringer", "One Who Sees All"],
        symbol: "Sun Disc", faithful: "Dawn-watchers", byname: "the Squinters",
        conviction: Conviction.Faith, opposite: "moon", holyPlace: HolyPlaceKind.Peak, land: new(Base: 0.5, Dry: 1, Hot: 1),
        description: "God is the sun: seen by all, seeing all, and the same for everyone.",
        lore: "Its rites are at dawn, in the open, and it builds no roof over an altar. What is done in the dark it holds to be done against God.");

    public static readonly Aspect Moon = new(
        "moon", "The Moon", AspectGroup.Heavens,
        wordings: ["the Moon", "the Night", "Dreams"],
        epithets: ["Pale Watcher", "Changing Face", "One Who Keeps the Night"],
        symbol: "Crescent", faithful: "Wakeful", byname: "the Moon-struck",
        conviction: Conviction.Faith, opposite: "sun", holyPlace: HolyPlaceKind.Peak, land: new(Sea: 0.5),
        description: "God shows a different face each night, and is whole only to the one who has watched them all.",
        lore: "It keeps vigil through the dark of the moon and reads dreams for a small gift. Sailors and midwives are of it more often than not.");

    public static readonly Aspect Stars = new(
        "stars", "The Stars", AspectGroup.Heavens,
        wordings: ["the Stars", "the Planets", "Space", "the Far Fires"],
        epithets: ["Thousand Lamps", "Far Fire", "One Who Wrote the Sky"],
        symbol: "Star", faithful: "Star-readers", byname: "the Neck-cranes",
        conviction: Conviction.Knowledge, opposite: null, holyPlace: HolyPlaceKind.Peak, land: new(Dry: 1, Rough: 0.5),
        description: "God wrote everything that will be in the stars, for those who learn to read.",
        lore: "Its towers stand on the highest ground of a kingdom. It will tell a ruler the day to march, and it writes down every time it was wrong.");

    public static readonly Aspect Divine = new(
        "divine", "The Divine", AspectGroup.Heavens,
        wordings: ["the Divine", "the Whole", "the Universe", "the One"],
        epithets: ["Whole", "Undivided", "One Without a Second"],
        symbol: "Circle", faithful: "Witnesses", byname: "the Everything-and-nothings",
        conviction: Conviction.Faith, opposite: null, holyPlace: HolyPlaceKind.Temple, land: AspectLand.Anywhere,
        description: "God is all of it at once, and to choose one aspect is to worship a part.",
        lore: "It is the belief that will not choose, and so it is a heresy to each of the others. Its temples are round and have a door for every one of them.");

    // ───────────────────────── Land ─────────────────────────

    public static readonly Aspect Ocean = new(
        "ocean", "The Ocean", AspectGroup.Land,
        wordings: ["the Ocean", "the Sea", "the Tide", "the Deep"],
        epithets: ["Deep", "Tide", "One Who Gives and Takes"],
        symbol: "Wave", faithful: "Tidekeepers", byname: "the Tide-fools",
        conviction: Conviction.Nature, opposite: "wastes", holyPlace: HolyPlaceKind.Shrine, land: new(Base: 0.05, Sea: 6),
        description: "God is the sea: it feeds, it drowns, and it is not to be bargained with.",
        lore: "No boat of its faithful leaves without something thrown over the side. The drowned are not mourned: they were asked for.");

    public static readonly Aspect Earth = new(
        "earth", "The Earth", AspectGroup.Land,
        wordings: ["the Earth", "the Mountains", "the Caves", "the Stone"],
        epithets: ["Unmoved", "Bones of the World", "One Who Bears All"],
        symbol: "Standing Stone", faithful: "Stonefast", byname: "the Clods",
        conviction: Conviction.Tradition, opposite: "winds", holyPlace: HolyPlaceKind.Cave, land: new(Base: 0.2, Rough: 4),
        description: "God is the ground itself: under everything, bearing everything, and never moved.",
        lore: "Its altars are stones nobody set up. Miners and masons ask its leave before the first cut, and leave the last of a vein in the rock.");

    public static readonly Aspect Waters = new(
        "waters", "The Waters", AspectGroup.Land,
        wordings: ["the Waters", "the Rivers", "the Rain", "the Swamps", "the Springs"],
        epithets: ["Giver of Rain", "Running One", "One Who Finds the Way"],
        symbol: "Reed", faithful: "Wellkeepers", byname: "the Frogs",
        conviction: Conviction.Nature, opposite: null, holyPlace: HolyPlaceKind.Spring, land: new(Base: 0.3, Wet: 3),
        description: "God is the water that comes down, runs through and goes on, and the land lives by its leave.",
        lore: "Every spring has its keeper and every ford its small altar. To foul a well is the one crime it punishes with its own hands.");

    public static readonly Aspect Wastes = new(
        "wastes", "The Wastes", AspectGroup.Land,
        wordings: ["the Wastes", "the Deserts", "the Plains", "the Empty Land"],
        epithets: ["Empty", "Far Horizon", "One Who Strips Away"],
        symbol: "Dune", faithful: "Wanderers", byname: "the Sand-eaters",
        conviction: Conviction.Freedom, opposite: "ocean", holyPlace: HolyPlaceKind.Shrine, land: new(Base: 0.1, Dry: 5),
        description: "God is the open land where nothing hides, and only what is true lasts there.",
        lore: "It builds nothing that cannot be carried. Its faithful walk out alone once in their lives, and are known ever after by what they left behind.");

    public static readonly Aspect Winds = new(
        "winds", "The Winds", AspectGroup.Land,
        wordings: ["the Winds", "the Sky", "the Storm", "Weather"],
        epithets: ["Unbound", "Storm-voice", "One Who Passes"],
        symbol: "Kite", faithful: "Windborne", byname: "the Wind-bags",
        conviction: Conviction.Freedom, opposite: "earth", holyPlace: HolyPlaceKind.Peak, land: new(Base: 0.5, Sea: 1, Dry: 0.5),
        description: "God is the wind: it goes where it will, and is felt and never held.",
        lore: "Its prayers are written on cloth and left to fray on a line. It keeps no oath that binds for longer than a season.");

    public static readonly Aspect Cold = new(
        "cold", "The Cold", AspectGroup.Land,
        wordings: ["the Cold", "the Ice", "the Snow", "the Tundra", "Winter"],
        epithets: ["White Silence", "Long Night", "One Who Keeps"],
        symbol: "Icicle", faithful: "Winterers", byname: "the Blue-lips",
        conviction: Conviction.Nature, opposite: null, holyPlace: HolyPlaceKind.Peak, land: new(Base: 0.02, Cold: 6),
        description: "God is the cold that comes for everything, and keeps whole what it takes.",
        lore: "Its dead are given to the ice and are thought to wait there. It counts a year by its winters, and a person by how many it has come through.");

    /// <summary>What the aspect is about.</summary>
    public AspectGroup Group { get; }

    /// <summary>
    /// The words the aspect goes by, as they stand after "of": "Mercy", "the Sun". The first is
    /// the name of the aspect, and the others are other wordings of it: the focuses that were
    /// merged into it, and words for the names of the beliefs.
    /// </summary>
    public IReadOnlyList<string> Wordings { get; }

    /// <summary>What a belief calls God under this aspect, as it stands after "the": "Even Scale", "Merciful".</summary>
    public IReadOnlyList<string> Epithets { get; }

    /// <summary>The thing a belief of the aspect is drawn with, as it stands after "the". No two aspects share one.</summary>
    public string Symbol { get; }

    /// <summary>A word for those who hold a belief of the aspect, as it stands after "the": "Weighers".</summary>
    public string Faithful { get; }

    /// <summary>What a belief of the aspect is called by those who are opposed to it or its rivals.</summary>
    public string Byname { get; }

    /// <summary>The conviction a belief of the aspect stands for. Null for an aspect of none. No rule reads it yet.</summary>
    public Conviction? Conviction { get; }

    /// <summary>The kind of the holy place of a belief of the aspect.</summary>
    public HolyPlaceKind HolyPlace { get; }

    /// <summary>The land a belief of the aspect begins in.</summary>
    public AspectLand Land { get; }

    /// <summary>What a belief of the aspect holds.</summary>
    public string Description { get; }

    /// <summary>What people tell of the beliefs of the aspect.</summary>
    public string Lore { get; }

    private readonly string? _opposite;

    /// <summary>The aspect it stands against: a belief of one is opposed to a belief of the other. Null without one.</summary>
    public Aspect? Opposite => _opposite is null ? null : FromId(_opposite);

    private Aspect(
        string id, string name, AspectGroup group, string[] wordings, string[] epithets, string symbol, string faithful,
        string byname, Conviction? conviction, string? opposite, HolyPlaceKind holyPlace, AspectLand land,
        string description, string lore) : base(id, name)
    {
        Group = group;
        Wordings = wordings;
        Epithets = epithets;
        Symbol = symbol;
        Faithful = faithful;
        Byname = byname;
        Conviction = conviction;
        _opposite = opposite;
        HolyPlace = holyPlace;
        Land = land;
        Description = description;
        Lore = lore;
    }
}
