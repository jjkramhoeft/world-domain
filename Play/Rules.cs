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
    public static double GroundFactor(model.Elevation elevation) =>
        elevation == model.Elevation.FlatLand ? 1
        : elevation == model.Elevation.Lowland ? 1.15
        : elevation == model.Elevation.Hills ? 1.8
        : 4;
}
