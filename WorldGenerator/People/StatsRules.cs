using model;
using WorldGenerator.Basics;
using WorldGenerator.Households;

namespace WorldGenerator.People;

/// <summary>
/// The stats of the persons of a household (society-generation.md section 10): the abilities,
/// the facets, the convictions, the height and the weight of each. A pure function of the
/// household, the type of its faction and its persons. Each kind of stat has a stream of its
/// own per person, so a new entry in one list moves the stats of that list only.
/// </summary>
public sealed class StatsRules
{
    /// <summary>Hash purpose of the draws for the abilities of a person.</summary>
    public const uint AbilityPurpose = 0x4e05;
    /// <summary>Hash purpose of the draws for the facets of a person.</summary>
    public const uint FacetPurpose = 0x4e06;
    /// <summary>Hash purpose of the draws for the convictions of a person: its own part.</summary>
    public const uint ConvictionPurpose = 0x4e07;
    /// <summary>Hash purpose of the draws for the height and the build of a person.</summary>
    public const uint BodyPurpose = 0x4e08;
    /// <summary>Hash purpose of the draws for the convictions of a household: the part its family has in common.</summary>
    public const uint HouseholdConvictionPurpose = 0x4e09;

    /// <summary>The share of its grown height a person has at an age: a straight line between the points, and all of it from the last.</summary>
    public static readonly IReadOnlyList<(int Age, double Share)> Growth = [(0, 0.29), (2, 0.49), (10, 0.78), (18, 1)];
    /// <summary>The age at which a person has its grown build.</summary>
    public const int GrownAge = 18;
    /// <summary>The share of its grown build a newborn has: a child is slighter for its height than an adult.</summary>
    public const double NewbornBuild = 0.7;

    private readonly PeopleParameters _parameters;
    private readonly uint _seed;

    /// <param name="seed">The seed of the foundation: it gives the draws.</param>
    public StatsRules(ParameterSet parameters, uint seed = 0)
    {
        _parameters = parameters.People;
        _seed = seed;
    }

    /// <summary>
    /// A number around 0 from three numbers of a stream: −1.5 to 1.5, the middle most often, with
    /// a standard deviation of 0.5.
    /// </summary>
    public static double Bell(Sfc32 rng) => rng.Next() + rng.Next() + rng.Next() - 1.5;

    /// <summary>The share of its grown height a person has at an age.</summary>
    public static double GrowthAt(int age)
    {
        if (age <= Growth[0].Age) return Growth[0].Share;
        for (var k = 1; k < Growth.Count; k++)
        {
            var (a, b) = (Growth[k - 1], Growth[k]);
            if (age <= b.Age) return a.Share + (b.Share - a.Share) * (age - a.Age) / (b.Age - a.Age);
        }
        return Growth[^1].Share;
    }

    /// <summary>
    /// The ability a person has at a life stage, from the ability it has fully grown: the grown
    /// one times the factor of the stage for the group of the ability, rounded, within 1 to 20.
    /// </summary>
    public static int AbilityAt(Ability ability, int grown, LifeStage stage) =>
        Math.Clamp(Rounded(grown * stage.Factor(ability.Group)), Ability.Lowest, Ability.Highest);

    /// <summary>The height a person has at an age, in cm, from the height it has fully grown.</summary>
    public static int HeightAt(int grownHeightCm, int age) => Rounded(grownHeightCm * GrowthAt(age));

    /// <summary>
    /// The weight a person has at an age, in kg, from the weight and the height it has fully
    /// grown: the weight follows the square of the height, and a child is slighter for its height.
    /// </summary>
    public static int WeightAt(int grownWeightKg, int grownHeightCm, int age)
    {
        var height = (double)HeightAt(grownHeightCm, age) / grownHeightCm;
        var build = NewbornBuild + (1 - NewbornBuild) * Math.Min(1.0, (double)age / GrownAge);
        return Math.Max(1, Rounded(grownWeightKg * build * height * height));
    }

    /// <summary>The stats of the persons of one household, by slot.</summary>
    /// <param name="household">The household: the identity the draws are seeded from.</param>
    /// <param name="faction">The faction of the household: its type leans a conviction. Null for a household of no faction.</param>
    /// <param name="persons">The persons of the household, by slot. Their race, sex, human age, role and vocation are read.</param>
    /// <param name="wonder">What a wonder in the county of the household adds to the abilities of its persons, fully grown; null without one.</param>
    public IReadOnlyList<Stats> StatsOf(
        Household household, Faction? faction, IReadOnlyList<Person> persons, IReadOnlyDictionary<Ability, int>? wonder = null)
    {
        var shared = SharedConvictions(household);
        var stats = new Stats[persons.Count];
        for (var slot = 0; slot < persons.Count; slot++)
        {
            var person = persons[slot];
            stats[slot] = Draw(household, faction, shared, slot, person.Race, person.Sex, person.HumanAge, person.Vocation,
                person.Role != HouseholdRole.Servant, wonder);
        }
        return stats;
    }

    /// <summary>
    /// The stats one more person of the family of a household would have: a person the household
    /// does not hold, such as the player of a playthrough that is added to it. It is drawn as a
    /// person of the family is, with the part of its convictions that the family has in common,
    /// from the streams of a slot past the persons of the household. So it draws nothing that a
    /// person of the world has.
    /// </summary>
    /// <param name="extra">Which of the persons that are added: 0 the first.</param>
    /// <param name="wonder">What a wonder in the county of the household adds to the abilities of its persons, fully grown; null without one.</param>
    public Stats StatsOfOneMore(
        Household household, Faction? faction, int extra, Race race, Sex sex, int age, Vocation? vocation,
        IReadOnlyDictionary<Ability, int>? wonder = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(extra);
        var slot = checked((int)Math.Max(household.Size, household.Persons.Count)) + extra;
        return Draw(household, faction, SharedConvictions(household), slot, race, sex, age, vocation, family: true, wonder);
    }

    /// <summary>The part of each conviction that the family of a household has in common: one bell each.</summary>
    private double[] SharedConvictions(Household household)
    {
        var shared = new double[Conviction.All.Count];
        var house = new Sfc32(HouseholdRules.Key(_seed, HouseholdConvictionPurpose, household.Id.Kingdom.Coord, household.Slot, 0));
        for (var c = 0; c < shared.Length; c++) shared[c] = Bell(house);
        return shared;
    }

    /// <summary>The stats of the person of a slot of a household.</summary>
    /// <param name="family">Whether the person is of the family: a servant has no part in what the family believes.</param>
    private Stats Draw(
        Household household, Faction? faction, double[] shared, int slot, Race race, Sex sex, int age, Vocation? vocation, bool family,
        IReadOnlyDictionary<Ability, int>? wonder = null)
    {
        var kingdom = household.Id.Kingdom.Coord;
        var p = _parameters;
        var share = Math.Clamp(p.HouseholdConvictionShare, 0, 1);
        var (ofHouse, ofPerson) = (Math.Sqrt(share), Math.Sqrt(1 - share));
        var stage = LifeStage.Of(age);
        Sfc32 Stream(uint purpose) => new(HouseholdRules.Key(_seed, purpose, kingdom, household.Slot, slot));

        var rng = Stream(AbilityPurpose);
        var grown = new int[Ability.All.Count];
        var abilities = new int[grown.Length];
        foreach (var ability in Ability.All)
        {
            var value = p.AbilityAverage + race.AbilityLeaning.GetValueOrDefault(ability) + p.AbilitySpread * 2 * Bell(rng);
            if (ability == Ability.Might && sex == Sex.Male) value += p.MaleMight;
            if (vocation?.MainAbility == ability) value += p.MainAbilityBonus;
            else if (vocation?.SecondaryAbility == ability) value += p.SecondaryAbilityBonus;
            // map-generation.md 20.5: a wonder in the county moves an ability of everyone who lives there.
            if (wonder != null) value += wonder.GetValueOrDefault(ability);
            grown[ability.Index] = Math.Clamp(Rounded(value), Ability.Lowest, Ability.Highest);
            abilities[ability.Index] = AbilityAt(ability, grown[ability.Index], stage);
        }

        rng = Stream(FacetPurpose);
        var facets = new int[Facet.All.Count];
        foreach (var facet in Facet.All)
            facets[facet.Index] = Math.Clamp(
                Rounded(Facet.Middle + race.FacetLeaning.GetValueOrDefault(facet) + p.FacetSpread * 2 * Bell(rng)),
                Facet.Lowest, Facet.Highest);

        rng = Stream(ConvictionPurpose);
        var convictions = new int[Conviction.All.Count];
        foreach (var conviction in Conviction.All)
        {
            var own = Bell(rng);
            var part = family ? ofHouse * shared[conviction.Index] + ofPerson * own : own;
            var value = race.ConvictionLeaning.GetValueOrDefault(conviction)
                + (vocation?.ConvictionLeaning.GetValueOrDefault(conviction) ?? 0)
                + (faction?.Type.Conviction == conviction ? p.FactionConviction : 0)
                + p.ConvictionSpread * 2 * part;
            convictions[conviction.Index] = Math.Clamp(Rounded(value), Conviction.Lowest, Conviction.Highest);
        }

        rng = Stream(BodyPurpose);
        var (uHeight, uBuild) = (Bell(rng), Bell(rng));
        var grownHeight = Math.Max(1, Rounded(
            race.HeightCm * (sex == Sex.Female ? p.FemaleHeight : 1) * (1 + p.HeightSpread * 2 * uHeight)));
        var metres = grownHeight / 100.0;
        var grownWeight = Math.Max(1, Rounded(race.Build * (1 + p.BuildSpread * 2 * uBuild) * metres * metres));

        return new Stats(grown, abilities, facets, convictions)
        {
            LifeStage = stage,
            GrownHeightCm = grownHeight,
            HeightCm = HeightAt(grownHeight, age),
            GrownWeightKg = grownWeight,
            WeightKg = WeightAt(grownWeight, grownHeight, age),
        };
    }

    /// <summary>The nearest whole number; a half goes up.</summary>
    private static int Rounded(double value) => (int)Math.Floor(value + 0.5);
}
