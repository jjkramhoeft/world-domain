namespace model;

/// <summary>
/// The biome of a land hamlet with the climate it came from. The temperature is the Initial
/// Temperature field cooled by the height of the hamlet; the aridity is the precipitation
/// relative to what the temperature demands.
/// </summary>
public sealed record BiomeRecord(
    Biome Biome,
    ThermalBelt Belt,
    double TemperatureC,
    double SeaLevelTemperatureC,
    double PrecipitationMm,
    double Aridity);
