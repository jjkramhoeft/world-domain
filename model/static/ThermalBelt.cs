namespace model;

/// <summary>
/// The thermal belts of the biome classification, coldest first.
/// </summary>
public sealed class ThermalBelt : StaticType<ThermalBelt>
{
    public static readonly ThermalBelt Polar = new("polar", "Polar");
    public static readonly ThermalBelt Subpolar = new("subpolar", "Subpolar");
    public static readonly ThermalBelt Boreal = new("boreal", "Boreal");
    public static readonly ThermalBelt Temperate = new("temperate", "Temperate");
    public static readonly ThermalBelt Tropical = new("tropical", "Tropical");

    private ThermalBelt(string id, string name) : base(id, name) { }
}
