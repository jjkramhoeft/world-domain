using model;

namespace WorldGenerator.Tests;

public class ParameterSetTests
{
    [Fact]
    public void A_parameter_changes_the_map()
    {
        var parameters = ParameterSet.Default with
        {
            Siting = ParameterSet.Default.Siting with { OceanSeedsPerKingdom = new IntRange(3, 3) },
        };
        var id = new KingdomId(0, 0);

        var changed = KingdomDigest.Hash(World.Create(Seed.DefaultText, parameters), id);

        Assert.NotEqual(KingdomDigest.Hash(World.Create(Seed.DefaultText), id), changed);
    }
}
