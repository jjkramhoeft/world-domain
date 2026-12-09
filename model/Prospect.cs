namespace model;

/// <summary>
/// A Prospect: a place the generator can establish a city, a town or a village
/// (map-generation.md section 15). A hamlet holds at most one.
/// </summary>
/// <remarks>
/// A Prospect for a city or a town is one of the best hamlets of the kingdom by score: it never
/// touches the land of another kingdom, and it only reads the estimated biomes and resources. A
/// Prospect for a village is placed where the persons of the kingdom live, biome by biome, so it
/// reads the potential population (section 15.7).
/// </remarks>
public class Prospect
{
    /// <summary>The hamlet the Prospect is on.</summary>
    public HamletId Hamlet { get; init; }

    /// <summary>Where in the hamlet the Prospect is placed.</summary>
    public WorldPoint Spot { get; init; }

    /// <summary>What the Prospect is for: a city, a town or a village.</summary>
    public required SettlementKind For { get; init; }

    /// <summary>
    /// The name of a settlement on the Prospect, from the city and town name generator
    /// (society-generation.md section 5.3). No two Prospects of a kingdom have the same name.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>0 to 100. A Prospect for a village can have a score of 0.</summary>
    public double Score { get; init; }

    /// <summary>Rich, Average or Poor, by the score.</summary>
    public required ProspectClass Class { get; init; }

    /// <summary>
    /// The Prospect is one of the kingdom's Prospects on show: a map draws it and a settlement
    /// will stand on it. The sum of the scores of a kingdom's Prospects for cities and towns
    /// decides how many of them are on show, and the best ones are. Every Prospect for a village
    /// is on show.
    /// </summary>
    public bool OnShow { get; init; }

    /// <summary>The five factors the hamlet was scored on.</summary>
    public required ProspectFactors Factors { get; init; }

    /// <summary>What the Prospect knows about its hamlet: water, coast and position in the kingdom.</summary>
    public required ProspectFacts Facts { get; init; }

    /// <summary>
    /// The races of a settlement on the Prospect, the largest around it first and the drawn one
    /// last (society-generation.md section 5.1). They are races of the kingdom.
    /// </summary>
    public IReadOnlyList<Race> Races { get; init; }

    public Prospect()
    {
        Name = null;
        Races = [];
    }

    /// <summary>The Prospect is one of the kingdom's Prospects for cities.</summary>
    public bool ForCity => For == SettlementKind.City;

    /// <summary>The Prospect is one of the kingdom's Prospects for towns.</summary>
    public bool ForTown => For == SettlementKind.Town;

    /// <summary>The Prospect is one of the kingdom's Prospects for villages.</summary>
    public bool ForVillage => For == SettlementKind.Village;
}
