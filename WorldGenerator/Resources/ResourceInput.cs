using model;

namespace WorldGenerator.Resources;

/// <summary>
/// The water site of a hamlet, from the kingdom's rivers and lakes (map-generation.md section 14.1).
/// River sizes are flows divided by the attractors per hamlet, so they read as "hamlets drained".
/// </summary>
/// <param name="River">The largest flow of a river node in the hamlet; 8 and up is navigable, 80 and up a large river.</param>
/// <param name="Mouth">The same for nodes whose parent is a root or lies over the sea.</param>
/// <param name="LakeAreaM2">The area of the largest lake placed in the hamlet; 0 without a lake.</param>
/// <param name="Harbour">The hamlet borders a bay.</param>
/// <param name="GoldLoad">The share of the land river nodes at and upstream of the hamlet's largest river node that lie in hills or mountains counties on gold-bearing bedrock.</param>
/// <param name="TinLoad">The same share for granite.</param>
public readonly record struct WaterSite(
    double River,
    double Mouth,
    double LakeAreaM2,
    bool Harbour,
    double GoldLoad,
    double TinLoad)
{
    public bool HasLake => LakeAreaM2 > 0;
}

/// <summary>Everything the resource rules read for one land hamlet. The layer is a pure function of this.</summary>
/// <param name="Seed">The foundation seed.</param>
/// <param name="Hamlet">The grid coordinate of the hamlet (its root cell).</param>
/// <param name="County">The grid coordinate of the hamlet's county (its root cell).</param>
/// <param name="Biome">The biome record, estimated or final.</param>
/// <param name="CountyElevation">The elevation type of the county (never Ocean).</param>
/// <param name="Bedrock">The bedrock of the county.</param>
/// <param name="Coastal">One of the hamlet's cells has an ocean hamlet cell as neighbour.</param>
/// <param name="RiverPoor">The hamlet lies in a river-poor flat county ("sparse").</param>
/// <param name="Water">The water site.</param>
/// <param name="Prosperity">The Prosperity field at the hamlet's site, rescaled to 0–1.</param>
/// <param name="Supernatural">The Supernatural field at the hamlet's site, 0–100.</param>
/// <param name="Parameters">How far the Prosperity moves the resources.</param>
public readonly record struct LandResourceInput(
    uint Seed,
    GridCoord Hamlet,
    GridCoord County,
    BiomeRecord Biome,
    Elevation CountyElevation,
    Bedrock? Bedrock,
    bool Coastal,
    bool RiverPoor,
    WaterSite Water,
    double Prosperity,
    double Supernatural,
    ResourceParameters Parameters);

/// <summary>Everything the resource rules read for one ocean hamlet (Appendix D.3).</summary>
/// <param name="Seed">The foundation seed.</param>
/// <param name="Hamlet">The grid coordinate of the hamlet (its root cell).</param>
/// <param name="OnShelf">One of the hamlet's cells has a land hamlet as neighbour.</param>
/// <param name="SeaLevelTemperatureC">The Initial Temperature field at the hamlet's site.</param>
/// <param name="Prosperity">The Prosperity field at the hamlet's site, rescaled to 0–1.</param>
/// <param name="Parameters">How far the Prosperity moves the resources.</param>
public readonly record struct OceanResourceInput(
    uint Seed,
    GridCoord Hamlet,
    bool OnShelf,
    double SeaLevelTemperatureC,
    double Prosperity,
    ResourceParameters Parameters);
