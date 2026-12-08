namespace model;

/// <summary>The potential population of one race in a kingdom.</summary>
/// <param name="Race">The race.</param>
/// <param name="Persons">How many persons of the race the land of the kingdom can feed. 0 for a race that is not a race of the kingdom.</param>
/// <param name="Standing">Whether the race is a main race or a minority race of the kingdom, or not a race of it.</param>
public sealed record RacePopulation(Race Race, long Persons, RaceStanding Standing);

/// <summary>
/// The potential population of a kingdom: how many persons its land can feed, by its food
/// resources and the Prosperity field, shared between the races of the kingdom by their
/// frequency in the biome of each hamlet and their height modifier at its height
/// (society-generation.md section 3). A kingdom holds a few races only: its main races and its
/// minority races. It is an estimate of what the land can carry, not a count of people that exist.
/// </summary>
/// <param name="Races">One entry for every race, in the order of <see cref="Race.All"/>. A race that is not a race of the kingdom has 0 persons.</param>
public sealed record PotentialPopulation(IReadOnlyList<RacePopulation> Races)
{
    public static PotentialPopulation None { get; } = new([]);

    /// <summary>The potential population of all races together.</summary>
    public long Total => Races.Sum(r => r.Persons);

    /// <summary>The potential population of one race; 0 for a race that is not a race of the kingdom.</summary>
    public long Of(Race race) => Races.FirstOrDefault(r => r.Race == race)?.Persons ?? 0;

    /// <summary>The races of the kingdom, main and minority, in the order of <see cref="Race.All"/>.</summary>
    public IEnumerable<Race> KingdomRaces => Races.Where(r => r.Standing != RaceStanding.Absent).Select(r => r.Race);

    /// <summary>The main races of the kingdom, in the order of <see cref="Race.All"/>.</summary>
    public IEnumerable<Race> MainRaces => Races.Where(r => r.Standing == RaceStanding.Main).Select(r => r.Race);

    /// <summary>The minority races of the kingdom, in the order of <see cref="Race.All"/>.</summary>
    public IEnumerable<Race> MinorityRaces => Races.Where(r => r.Standing == RaceStanding.Minority).Select(r => r.Race);
}
