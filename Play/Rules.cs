namespace Play;

/// <summary>The numbers of the rules of play, all in one place so they can be measured and set.</summary>
public static class Rules
{
    /// <summary>
    /// The difficulties of skills.md, "What reads a skill". They are first values: an untrained
    /// ability of 7 makes Easy 42 % of the time and Normal 3 %, so they are to be set again when
    /// something in play asks for a check.
    /// </summary>
    public const int Easy = 8, Normal = 12, Hard = 16, VeryHard = 20, Legendary = 26;

    /// <summary>The pace of the player on foot over open flat land, in km an hour. A first value (docs/plans/first-play.md, "First values").</summary>
    public const double PaceKmAnHour = 4;

    /// <summary>The share of its hours a step takes where a road of the travel network runs between the two hamlets. A first value.</summary>
    public const double RoadShare = 0.5;

    /// <summary>The hours a survey of the land of a hamlet takes (docs/plans/map-explored.md). A first value.</summary>
    public const int SurveyHours = 4;

    /// <summary>
    /// The vocations that know every corner of the county they live in and tell it as the last
    /// thing of their work, which explores its land (docs/plans/map-explored.md): the ruler, a
    /// miner, a hunter and a trader. A first list.
    /// </summary>
    public static bool KnowsTheCounty(model.Vocation? vocation) => model.StaticTypeExtensions.In(vocation,
        model.Vocation.Noble, model.Vocation.Miner, model.Vocation.Hunter, model.Vocation.Merchant);

    /// <summary>
    /// The vocations that meet the public: the list of the persons of a settlement puts them
    /// before the others. A first list (docs/plans/first-play.md, "First values").
    /// </summary>
    public static bool MeetsThePublic(model.Vocation? vocation) => model.StaticTypeExtensions.In(vocation,
        model.Vocation.Innkeeper, model.Vocation.Shopkeeper, model.Vocation.Merchant, model.Vocation.Carter, model.Vocation.Sailor,
        model.Vocation.Guard, model.Vocation.Priest, model.Vocation.Entertainer, model.Vocation.Healer, model.Vocation.Beggar);

    /// <summary>The human age from which a person tells the player anything. A first value.</summary>
    public const int TalksFromAge = 5;

    /// <summary>The human age from which a person tells of the kingdom, of the roads and of what lies beyond. A first value.</summary>
    public const int KnowsTheKingdomFromAge = 12;

    /// <summary>The needs a person below the working age speaks of: a child does not talk of what troubles the grown.</summary>
    public static bool ChildTellsOf(model.Need need) => model.StaticTypeExtensions.In(need, model.Need.Food, model.Need.Rest, model.Need.Belonging, model.Need.Shelter);

    /// <summary>How cold a place is, 0 to 1 (<c>NeedRules.ColdOf</c>), from which a person names the cold beside its want of Shelter. A first value.</summary>
    public const double ColdToldFrom = 0.5;

    /// <summary>
    /// What a cause takes from a need before a person names it as a second reason, in points of
    /// the satisfaction. The first reason is the cause that takes the most. A first value.
    /// </summary>
    public const double SecondReasonFrom = 10;

    /// <summary>The most households of standing a person tells of, the richest first: what a person tells in full. A first value.</summary>
    public const int HouseholdsOfStandingTold = 5;

    // ───────── The detail of an answer (docs/plans/talk-rework.md, "Detail"). First values. ─────────

    /// <summary>The human age under which a person always answers briefly.</summary>
    public const int SpeaksBrieflyUnderAge = 13;

    /// <summary>The human age under which a person answers plainly at the most.</summary>
    public const int SpeaksInFullFromAge = 18;

    /// <summary>The Wits, at its age, at or under which a person tells less: the 10th percentile of kingdom-statistics.md.</summary>
    public const int DullWits = 5;

    /// <summary>The Wits, at its age, at or over which a person tells more: the 90th percentile.</summary>
    public const int SharpWits = 10;

    /// <summary>Whether a topic is of the field of a vocation: who holds it tells more of the topic. A first list.</summary>
    public static bool KnowsWell(model.Vocation? vocation, Topic topic) =>
        topic == Topic.ThisPlace ? model.StaticTypeExtensions.In(vocation, model.Vocation.Innkeeper, model.Vocation.Official, model.Vocation.Priest, model.Vocation.Guard)
        : topic == Topic.TheKingdom ? model.StaticTypeExtensions.In(vocation, model.Vocation.Official, model.Vocation.Noble, model.Vocation.Scholar)
        : topic == Topic.TheRoads ? model.StaticTypeExtensions.In(vocation, model.Vocation.Carter, model.Vocation.Merchant, model.Vocation.Sailor, model.Vocation.Innkeeper)
        : topic == Topic.TheKingdomsAround && model.StaticTypeExtensions.In(vocation, model.Vocation.Merchant, model.Vocation.Sailor, model.Vocation.Scholar);

    /// <summary>How many households of standing a person tells of at a detail.</summary>
    public static int HouseholdsOfStandingAt(Detail detail) => detail == Detail.Brief ? 1 : detail == Detail.Plain ? 3 : HouseholdsOfStandingTold;

    /// <summary>How many routes from its settlement, and how many kingdoms around, a person tells of at a detail.</summary>
    public static int RoutesAt(Detail detail) => detail == Detail.Brief ? 2 : detail == Detail.Plain ? 4 : int.MaxValue;

    /// <summary>How many of its pressing needs a person tells of at a detail.</summary>
    public static int NeedsAt(Detail detail) => detail == Detail.Brief ? 1 : detail == Detail.Plain ? 2 : int.MaxValue;

    /// <summary>How many reasons a person gives for a need at a detail.</summary>
    public static int ReasonsAt(Detail detail) => detail == Detail.Brief ? 0 : detail == Detail.Plain ? 1 : 2;

    /// <summary>How many of its tools a person names at a detail.</summary>
    public static int ToolsAt(Detail detail) => detail == Detail.Brief ? 1 : detail == Detail.Plain ? 3 : 6;

    // ───────── What a person thinks of the player (docs/plans/talk-rework.md, "Regard"). First values. ─────────

    /// <summary>The lowest regard of each level above Hostile.</summary>
    public const int WaryFrom = -30, NeutralFrom = -5, FriendlyFrom = 12, TrustingFrom = 50;

    /// <summary>What the first view gains from a player of the race of the person, of its household and of its settlement, of its vocation, and with a child.</summary>
    public const int SameRaceRegard = 10, SameHouseholdRegard = 40, SameSettlementRegard = 10, SameVocationRegard = 8, ChildRegard = 10;

    /// <summary>What the Sociability and the Compassion of a person move its first view by, at the end of the facet.</summary>
    public const int SociabilityRegard = 15, CompassionRegard = 10;

    /// <summary>The Presence that moves no first view, what a point of it moves, and the most it moves.</summary>
    public const int MiddlingPresence = 7, PresenceRegardAPoint = 2, MostPresenceRegard = 12;

    /// <summary>What a level of wealth of the player under and over that of the household moves the first view by, and the most.</summary>
    public const int PoorerRegardALevel = 4, RicherRegardALevel = 2, MostWealthRegard = 10;

    /// <summary>What play gains: by the introduction, by asking of the work of the person, and by each later day the player comes back, up to a limit.</summary>
    public const int IntroductionGain = 5, VocationGain = 5, ReturnGain = 5, MostReturnGain = 15;

    /// <summary>
    /// The regard from which a person talks of a topic. It names itself to anybody, tells of its
    /// place unless it is hostile, and of what troubles it only to somebody it likes: a child
    /// under the working age is not that careful.
    /// </summary>
    public static RegardLevel RegardFor(Topic topic, bool child) =>
        topic == Topic.Introduction ? RegardLevel.Hostile
        : topic == Topic.ThisPlace ? RegardLevel.Wary
        : topic == Topic.Needs && !child ? RegardLevel.Friendly
        : RegardLevel.Neutral;

    /// <summary>
    /// The regard from which a person of a hidden trade tells the truth of its work
    /// (docs/plans/talk-covers.md), from the visit <see cref="CandidFromVisit"/> on: until then it
    /// tells its cover (<see cref="Covers"/>). The level at which a person tells what troubles it.
    /// A first value.
    /// </summary>
    public const RegardLevel CandidFrom = RegardLevel.Friendly;

    /// <summary>
    /// The visit from which a person of a hidden trade tells the truth of its work: the day of
    /// the first meeting is the first, so the player is a new acquaintance until a later day. A
    /// first value: by the regard alone most told the truth on the day they met (talk-covers.md, "As built").
    /// </summary>
    public const int CandidFromVisit = 2;

    /// <summary>The human years in its work under which a person says that it took the work up only this year. A first value.</summary>
    public const int NewToWorkUnderYears = 1;

    /// <summary>
    /// Whether a person knows of the kingdoms around its own: by a vocation that deals with
    /// far places, or by a rank in a skill of the way. A first list.
    /// </summary>
    public static bool KnowsTheKingdomsAround(model.Person person) =>
        model.StaticTypeExtensions.In(person.Vocation, model.Vocation.Merchant, model.Vocation.Carter, model.Vocation.Sailor,
            model.Vocation.Scholar, model.Vocation.Official, model.Vocation.Noble)
        || person.Rank(model.Skill.Geography) > 0 || person.Rank(model.Skill.Navigation) > 0 || person.Rank(model.Skill.Caravaneering) > 0;

    /// <summary>
    /// How much slower the ground of an elevation is than flat land: the county factor of the
    /// cost grid (map-generation.md section 16.1). The biome factor beside it is
    /// <see cref="model.BiomeFactors.RoadCost"/>.
    /// </summary>
    public static double GroundFactor(model.Elevation elevation) =>
        elevation == model.Elevation.FlatLand ? 1
        : elevation == model.Elevation.Lowland ? 1.15
        : elevation == model.Elevation.Hills ? 1.8
        : 4;
}
