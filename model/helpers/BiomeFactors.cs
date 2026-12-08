namespace model;

/// <summary>The factors of a biome that the resource and travel rules read (map-generation.md Appendix C).</summary>
/// <param name="Soil">Soil quality for field crops (14.2).</param>
/// <param name="TreeGround">Ground quality for tree crops (14.2).</param>
/// <param name="Pasture">Livestock potential (D.1).</param>
/// <param name="Game">Wild food potential (D.1).</param>
/// <param name="Wood">Timber potential (D.1).</param>
/// <param name="Fur">Furs and ivory potential (D.1).</param>
/// <param name="Mounts">Horses and pack animals potential (D.1).</param>
/// <param name="Honey">Honey potential, a stimulant (D.1).</param>
/// <param name="Herb">Herbs potential (D.1).</param>
/// <param name="Veg">The travel slowdown of the central-place graph (15.2).</param>
/// <param name="RoadCost">The biome factor of the travel grid (16.1).</param>
public readonly record struct BiomeFactors(
    double Soil,
    double TreeGround,
    double Pasture,
    double Game,
    double Wood,
    double Fur,
    double Mounts,
    double Honey,
    double Herb,
    double Veg,
    double RoadCost)
{
    /// <summary>The Ocean row: the ocean is not a biome, but the travel rules read it.</summary>
    public static BiomeFactors Ocean { get; } = new(0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1);
}
