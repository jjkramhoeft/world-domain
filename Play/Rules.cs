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

    /// <summary>
    /// How much slower the ground of an elevation is than flat land: the county factor of the
    /// cost grid (map-generation.md section 16.1). The biome factor beside it is
    /// <see cref="model.BiomeFactors.RoadCost"/>.
    /// </summary>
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

    /// <summary>How many households of standing a person tells of, the richest first. A first value.</summary>
    public const int HouseholdsOfStandingTold = 5;

    /// <summary>
    /// Whether a person knows of the kingdoms around its own: by a vocation that deals with
    /// far places, or by a rank in a skill of the way. A first list.
    /// </summary>
    public static bool KnowsTheKingdomsAround(model.Person person) =>
        model.StaticTypeExtensions.In(person.Vocation, model.Vocation.Merchant, model.Vocation.Carter, model.Vocation.Sailor,
            model.Vocation.Scholar, model.Vocation.Official, model.Vocation.Noble)
        || person.Rank(model.Skill.Geography) > 0 || person.Rank(model.Skill.Navigation) > 0 || person.Rank(model.Skill.Caravaneering) > 0;

    public static double GroundFactor(model.Elevation elevation) =>
        elevation == model.Elevation.FlatLand ? 1
        : elevation == model.Elevation.Lowland ? 1.15
        : elevation == model.Elevation.Hills ? 1.8
        : 4;
}
