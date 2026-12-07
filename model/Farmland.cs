namespace model;

/// <summary>The farmland factor of a crop by elevation (map-generation.md Appendix B, column "F/L/H/M").</summary>
/// <param name="Flat">The factor on flat land.</param>
/// <param name="Lowland">The factor on lowland.</param>
/// <param name="Hills">The factor in the hills.</param>
/// <param name="Mountains">The factor in the mountains.</param>
public readonly record struct Farmland(double Flat, double Lowland, double Hills, double Mountains)
{
    /// <summary>The factor at an elevation; 0 on the ocean.</summary>
    public double Of(Elevation elevation) =>
        elevation == Elevation.FlatLand ? Flat
        : elevation == Elevation.Lowland ? Lowland
        : elevation == Elevation.Hills ? Hills
        : elevation == Elevation.Mountains ? Mountains
        : 0;
}
