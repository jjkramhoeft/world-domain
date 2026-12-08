using model;

namespace WorldGenerator.Tests;

/// <summary>What the generator relies on in the reference data of model/static.</summary>
public class StaticTypeTests
{
    [Fact]
    public void The_index_of_a_value_is_its_place_in_the_list()
    {
        Assert.Equal(Enumerable.Range(0, Resource.All.Count), Resource.All.Select(r => r.Index));
        Assert.Equal(Enumerable.Range(0, Biome.All.Count), Biome.All.Select(b => b.Index));
        Assert.Equal(Enumerable.Range(0, Crop.All.Count), Crop.All.Select(c => c.Number));
    }

    /// <summary>The height map and the land elevation draw read the elevations by their place: Ocean first, then the land from flat to mountains.</summary>
    [Fact]
    public void The_elevations_run_from_ocean_to_mountains()
    {
        Assert.Equal(
            [Elevation.Ocean, Elevation.FlatLand, Elevation.Lowland, Elevation.Hills, Elevation.Mountains],
            Elevation.All);
    }

    /// <summary>The resource rules compare thermal belts by their place: coldest first.</summary>
    [Fact]
    public void The_thermal_belts_run_from_cold_to_warm()
    {
        Assert.Equal(
            [ThermalBelt.Polar, ThermalBelt.Subpolar, ThermalBelt.Boreal, ThermalBelt.Temperate, ThermalBelt.Tropical],
            ThermalBelt.All);
    }

    [Fact]
    public void In_finds_a_value_among_others_and_never_null()
    {
        Biome? none = null;

        Assert.True(Biome.Tundra.In(Biome.IceAndSnow, Biome.Tundra));
        Assert.False(Biome.Savanna.In(Biome.IceAndSnow, Biome.Tundra));
        Assert.False(none.In(Biome.IceAndSnow, Biome.Tundra));
    }

    [Fact]
    public void An_amount_that_was_never_set_is_a_potential_of_nothing()
    {
        var amount = HamletResources.None[Resource.Gold];

        Assert.Equal(0, amount.Amount);
        Assert.Same(ResourceOrigin.Potential, amount.Origin);
        Assert.False(amount.IsListed);
    }
}
