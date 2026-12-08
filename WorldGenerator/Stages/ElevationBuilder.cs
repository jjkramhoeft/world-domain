using model;
using WorldGenerator.Biomes;
using WorldGenerator.Heights;

namespace WorldGenerator.Stages;

/// <summary>The final form of a land hamlet: its biome and resources with the height from the height map.</summary>
public sealed class HamletFinal
{
    public required HamletDetail Hamlet { get; init; }
    /// <summary>The mean height of the hamlet's land; null when no raster cell centre lies in it.</summary>
    public required double? MeanHeightM { get; init; }
    /// <summary>The height the final form is calculated with: the mean height, not below sea level, or the typical height of the elevation type when there is no mean.</summary>
    public required double HeightM { get; init; }
    public required BiomeRecord Biome { get; init; }
    public required HamletResources Resources { get; init; }
    /// <summary>The kinds of flora of the final biome.</summary>
    public required IReadOnlyList<Flora> Flora { get; init; }
    /// <summary>The kinds of fauna of the final biome.</summary>
    public required IReadOnlyList<Fauna> Fauna { get; init; }
}

/// <summary>The working data of an Elevated kingdom.</summary>
public sealed class ElevationWork
{
    private readonly Dictionary<long, HamletFinal> _byRoot;

    public ElevationWork(GridCoord kingdom, HeightMapResult heights, HamletFinal[] hamlets)
    {
        Kingdom = kingdom;
        Heights = heights;
        Hamlets = hamlets;
        _byRoot = hamlets.ToDictionary(p => p.Hamlet.Root.Key);
    }

    public GridCoord Kingdom { get; }
    public HeightMapResult Heights { get; }
    /// <summary>The land hamlets of the kingdom, sorted by key.</summary>
    public HamletFinal[] Hamlets { get; }

    public HamletFinal? Find(GridCoord root) => _byRoot.GetValueOrDefault(root.Key);

    /// <summary>
    /// Detailed → Elevated: gives the kingdom its height map, and every land hamlet of it the
    /// final form of its biome, resources, flora and fauna with its mean height.
    /// </summary>
    public void ApplyTo(Kingdom kingdom)
    {
        foreach (var hamlet in kingdom.Hamlets)
        {
            if (Find(hamlet.Id.Coord) is not { } final) continue;
            hamlet.MeanHeightM = final.MeanHeightM;
            hamlet.Biome = final.Biome.Biome;
            hamlet.Climate = final.Biome;
            hamlet.Resources = final.Resources;
            hamlet.Flora = final.Flora.ToList();
            hamlet.Fauna = final.Fauna.ToList();
            hamlet.IsFinal = true;
        }
        kingdom.HeightMap = Heights.Map;
        kingdom.Stage = KingdomStage.Elevated;
    }
}

/// <summary>
/// The Elevated stage: the height map (map-generation.md section 12) and the final biomes and
/// resources, calculated with the mean height of each hamlet instead of the typical height of
/// its elevation type (sections 13.1 and 14), with the flora and fauna of the final biomes
/// (section 13.4).
/// </summary>
internal static class ElevationBuilder
{
    public static ElevationWork Build(World world, DetailWork detail)
    {
        var heights = HeightMapBuilder.Build(world, detail.Kingdom);
        var seed = world.Foundation.Seed.Value;
        var hamlets = new List<HamletFinal>();
        foreach (var hamlet in detail.Hamlets)
        {
            if (hamlet.Shape.Ocean) continue;
            double? mean = heights.MeanHeightByHamlet.TryGetValue(hamlet.Root.Key, out var m) ? m : null;
            var h = mean is { } v ? Math.Max(0, v) : BiomeRules.TypicalHeightM(hamlet.CountyElevation);
            var biome = world.BiomeRules.Classify(
                hamlet.SeaLevelTemperatureC, hamlet.FieldPrecipitationMm, h, hamlet.CountyElevation, hamlet.Shape.Coastal, hamlet.RiverPoor,
                world.BiomeRules.IsVolcano(seed, hamlet.Root, hamlet.CountyElevation));
            hamlets.Add(new HamletFinal
            {
                Hamlet = hamlet,
                MeanHeightM = mean,
                HeightM = h,
                Biome = biome,
                Resources = DetailBuilder.ResourcesOf(world, hamlet, biome),
                Flora = world.FloraFaunaRules.Flora(seed, hamlet.Root, biome.Biome, hamlet.Supernatural),
                Fauna = world.FloraFaunaRules.Fauna(seed, hamlet.Root, biome.Biome, hamlet.Supernatural),
            });
        }
        return new ElevationWork(detail.Kingdom, heights, hamlets.ToArray());
    }
}
