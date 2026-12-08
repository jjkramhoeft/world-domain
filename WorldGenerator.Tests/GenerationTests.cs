using model;

namespace WorldGenerator.Tests;

public class GenerationTests
{
    private static readonly KingdomId Home = new(0, 0);

    [Fact]
    public void The_same_seed_gives_the_same_kingdom()
    {
        var first = KingdomDigest.Text(World.Create("a seed"), Home);
        var second = KingdomDigest.Text(World.Create("a seed"), Home);

        Assert.Equal(first, second);
    }

    [Fact]
    public void Another_seed_gives_another_kingdom()
    {
        var first = KingdomDigest.Hash(World.Create("a seed"), Home);
        var second = KingdomDigest.Hash(World.Create("another seed"), Home);

        Assert.NotEqual(first, second);
    }

    /// <summary>A kingdom is the same whether it is generated first or after the kingdoms around it (readme, "Randomness").</summary>
    [Fact]
    public void A_kingdom_does_not_depend_on_the_order_of_generation()
    {
        var alone = KingdomDigest.Text(World.Create("order"), Home);

        var world = World.Create("order");
        world.Advance(new KingdomId(2, 1), KingdomStage.Elevated);
        world.Advance(new KingdomId(-1, -1), KingdomStage.Detailed);
        world.Advance(new KingdomId(1, 0), KingdomStage.Outlined);
        var later = KingdomDigest.Text(world, Home);

        Assert.Equal(alone, later);
    }

    [Fact]
    public void A_kingdom_advances_one_stage_at_a_time_and_takes_its_neighbours_along()
    {
        var world = World.Create(Seed.DefaultText);
        Assert.Equal(KingdomStage.Sited, world.StageOf(Home));

        var kingdom = world.Advance(Home, KingdomStage.Elevated);

        Assert.Equal(KingdomStage.Elevated, kingdom.Stage);
        Assert.Same(kingdom, world.Find(Home));
        // Elevated needs every bordering kingdom Detailed.
        foreach (var neighbour in KingdomStageRules.Bordering(Home))
            Assert.True(world.StageOf(neighbour) >= KingdomStage.Detailed, $"{neighbour} is {world.StageOf(neighbour)}");
    }

    [Fact]
    public void An_outlined_kingdom_has_counties_and_no_hamlets()
    {
        var kingdom = World.Create(Seed.DefaultText).Advance(Home, KingdomStage.Outlined);

        Assert.Equal(KingdomStage.Outlined, kingdom.Stage);
        Assert.NotEmpty(kingdom.Counties);
        Assert.Empty(kingdom.Hamlets);
        Assert.Null(kingdom.Rivers);
        Assert.Null(kingdom.HeightMap);
        Assert.All(kingdom.Counties, county =>
        {
            Assert.Equal(Home, county.Kingdom);
            Assert.NotNull(county.Elevation);
            Assert.NotEmpty(county.Cells);
            // An ocean county has no bedrock, and a land county has one.
            Assert.Equal(county.IsOcean, county.Bedrock is null);
        });
    }

    [Fact]
    public void A_detailed_kingdom_has_hamlets_in_the_estimated_form()
    {
        var kingdom = World.Create(Seed.DefaultText).Advance(Home, KingdomStage.Detailed);

        Assert.NotNull(kingdom.Rivers);
        Assert.Null(kingdom.HeightMap);
        Assert.All(kingdom.Counties, county =>
        {
            Assert.NotEmpty(county.Hamlets);
            Assert.All(county.Hamlets, hamlet =>
            {
                Assert.Equal(county.Id, hamlet.County);
                Assert.Equal(county.IsOcean, hamlet.IsOcean);
                Assert.NotEmpty(hamlet.Cells);
                Assert.Equal(Resource.All.Count, hamlet.Resources.Amounts.Count);
                Assert.Null(hamlet.MeanHeightM);
                if (hamlet.IsOcean)
                {
                    Assert.Null(hamlet.Biome);
                    Assert.Null(hamlet.Climate);
                    Assert.All(hamlet.Flora, flora => Assert.True(flora.Sea));
                    Assert.All(hamlet.Fauna, fauna => Assert.True(fauna.Sea));
                }
                else
                {
                    Assert.NotNull(hamlet.Biome);
                    Assert.Same(hamlet.Biome, hamlet.Climate!.Biome);
                    Assert.False(hamlet.IsFinal);
                    Assert.All(hamlet.Flora, flora => Assert.Contains(hamlet.Biome, flora.Biomes));
                    Assert.All(hamlet.Fauna, fauna => Assert.Contains(hamlet.Biome, fauna.Biomes));
                }
            });
        });
    }

    [Fact]
    public void An_elevated_kingdom_has_a_height_map_and_hamlets_in_the_final_form()
    {
        var kingdom = World.Create(Seed.DefaultText).Advance(Home, KingdomStage.Elevated);

        Assert.NotNull(kingdom.HeightMap);
        Assert.All(kingdom.Hamlets, hamlet => Assert.True(hamlet.IsFinal));
        Assert.Contains(kingdom.Hamlets, hamlet => hamlet.MeanHeightM > 0);
        Assert.All(kingdom.Hamlets.Where(h => !h.IsOcean), hamlet =>
        {
            Assert.All(hamlet.Flora, flora => Assert.Contains(hamlet.Biome, flora.Biomes));
            Assert.All(hamlet.Fauna, fauna => Assert.Contains(hamlet.Biome, fauna.Biomes));
        });
    }

    /// <summary>The texts of a variant are found by the name the resource rules give it (map-generation.md section 14).</summary>
    [Fact]
    public void Every_variant_the_rules_give_is_a_variant_of_its_resource()
    {
        var world = World.Create(Seed.DefaultText);
        var unknown = new SortedSet<string>();
        for (var j = -1; j <= 1; j++)
            for (var i = -1; i <= 1; i++)
                foreach (var hamlet in world.Advance(new KingdomId(i, j), KingdomStage.Elevated).Hamlets)
                    foreach (var resource in Resource.All)
                    {
                        var amount = hamlet.Resources[resource];
                        if (amount.Variant is { } variant && resource.Variant(variant) is null)
                            unknown.Add($"{resource.Id}: {variant}");
                    }

        Assert.Empty(unknown);
    }
}
