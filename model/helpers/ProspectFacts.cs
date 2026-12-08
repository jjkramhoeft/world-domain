namespace model;

/// <summary>The five factors every land hamlet is scored on, each in [0, 1] (map-generation.md section 15.3).</summary>
public sealed record ProspectFactors(
    double Resources,
    double Geography,
    double Trade,
    double Climate,
    double Prosperity);

/// <summary>
/// What a Prospect knows about its hamlet: water, coast and position in the kingdom
/// (map-generation.md section 15.1). River sizes are in hamlets drained.
/// </summary>
/// <param name="Coast">The hamlet has an ocean hamlet as neighbour.</param>
/// <param name="Harbour">The hamlet borders a bay.</param>
/// <param name="River">The largest river on the hamlet; 8 and up is navigable, 80 and up a large river.</param>
/// <param name="Mouth">The largest river mouth on the hamlet.</param>
/// <param name="Confluence">The smaller branch of the biggest river junction on the hamlet.</param>
/// <param name="HeadOfNavigation">The hamlet holds the upstream end of navigation.</param>
/// <param name="LakeAreaM2">The area of the largest lake in the hamlet, 0 without a lake.</param>
/// <param name="Depth">Hamlet steps to the nearest hamlet that touches the land of another kingdom; 99 without a land connection to one.</param>
public sealed record ProspectFacts(
    bool Coast,
    bool Harbour,
    double River,
    double Mouth,
    double Confluence,
    bool HeadOfNavigation,
    double LakeAreaM2,
    int Depth);
