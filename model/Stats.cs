namespace model;

/// <summary>
/// The Stats of a person (society-generation.md section 10): its abilities, its facets, its
/// convictions, its height and its weight. The stats are derived data: the person as it is at
/// the start of play. An ability, the height and the weight are kept twice: as the person has
/// them fully grown, and as it has them at its age.
/// </summary>
public class Stats
{
    // One small number per ability (grown, then at the age), facet and conviction, in the order
    // of the four lists: a kingdom holds the stats of every person.
    private readonly sbyte[] values;
    private static readonly int Abilities = Ability.All.Count, Facets = Facet.All.Count, Convictions = Conviction.All.Count;

    /// <param name="grownAbilities">The abilities of the person fully grown, in the order of <see cref="Ability.All"/>.</param>
    /// <param name="abilities">The abilities of the person at its age, in the same order.</param>
    /// <param name="facets">The facets, in the order of <see cref="Facet.All"/>.</param>
    /// <param name="convictions">The convictions, in the order of <see cref="Conviction.All"/>.</param>
    public Stats(IReadOnlyList<int> grownAbilities, IReadOnlyList<int> abilities, IReadOnlyList<int> facets, IReadOnlyList<int> convictions)
    {
        if (grownAbilities.Count != Abilities || abilities.Count != Abilities || facets.Count != Facets || convictions.Count != Convictions)
            throw new ArgumentException("The stats of a person hold one number for every ability, facet and conviction.");
        values = new sbyte[2 * Abilities + Facets + Convictions];
        var at = 0;
        Store(grownAbilities);
        Store(abilities);
        Store(facets);
        Store(convictions);

        void Store(IReadOnlyList<int> list)
        {
            for (var k = 0; k < list.Count; k++) values[at++] = checked((sbyte)list[k]);
        }
    }

    /// <summary>The life stage of the person at the start of play: it gives what the person has of its grown abilities.</summary>
    public required LifeStage LifeStage { get; init; }

    /// <summary>The height of the person fully grown, in cm.</summary>
    public int GrownHeightCm { get; init; }

    /// <summary>The height of the person at its age, in cm.</summary>
    public int HeightCm { get; init; }

    /// <summary>The weight of the person fully grown, in kg.</summary>
    public int GrownWeightKg { get; init; }

    /// <summary>The weight of the person at its age, in kg.</summary>
    public int WeightKg { get; init; }

    /// <summary>An ability of the person at its age: 1 to 20, where the average grown person of a human race has 7.</summary>
    public int Of(Ability ability) => values[Abilities + ability.Index];

    /// <summary>An ability of the person fully grown: what it has, had or will have as an adult.</summary>
    public int Grown(Ability ability) => values[ability.Index];

    /// <summary>A facet of the person: 0 the low end, 50 the middle, 100 the high end.</summary>
    public int Of(Facet facet) => values[2 * Abilities + facet.Index];

    /// <summary>A conviction of the person: −50 rejects it, 0 the middle, 50 holds it fully.</summary>
    public int Of(Conviction conviction) => values[2 * Abilities + Facets + conviction.Index];
}
