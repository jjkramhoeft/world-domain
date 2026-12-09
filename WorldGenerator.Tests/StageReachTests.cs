using model;

namespace WorldGenerator.Tests;

/// <summary>
/// How far a stage reaches: which kingdoms around a kingdom it takes along, and how far out
/// (readme, "Kingdom generation stage"). An eviction policy must know this reach.
/// </summary>
/// <remarks>
/// Measured on 2026-12-09 on 25 kingdoms of each of the seeds <c>cellgen</c> and <c>atlas</c>,
/// each in a world of its own. Every stage reaches what its need says, but the Elevated stage:
/// the height map reads the rivers of every kingdom with land on it, and the beds of those
/// rivers read the kingdoms around them. So it leaves kingdoms Detailed 3 rings out (in 45 of
/// the 50 cases, 2 rings in the other 5), and 23 to 36 of them where its need names 8.
/// </remarks>
public class StageReachTests
{
    [Theory]
    [InlineData("cellgen", 0, 0)]
    [InlineData("atlas", 3, -6)]
    public void A_stage_takes_along_the_kingdoms_its_need_names_and_the_height_map_a_few_more(string seed, int i, int j)
    {
        var home = new KingdomId(i, j);
        var world = World.Create(seed);

        // Detailed: all bordering kingdoms Outlined, and no kingdom beyond them.
        world.Advance(home, KingdomStage.Detailed);
        AssertBordering(world, home, KingdomStage.Outlined);
        Assert.Equal(1, Reach(world, home, KingdomStage.Outlined));
        Assert.Equal(0, Reach(world, home, KingdomStage.Detailed));

        // Elevated: all bordering kingdoms Detailed, and the kingdoms the height map asks for.
        world.Advance(home, KingdomStage.Elevated);
        AssertBordering(world, home, KingdomStage.Detailed);
        Assert.InRange(Reach(world, home, KingdomStage.Detailed), 1, 3);
        Assert.InRange(Reach(world, home, KingdomStage.Outlined), 2, 4);
        Assert.Equal(0, Reach(world, home, KingdomStage.Elevated));

        // Planned: the kingdom itself only.
        var held = world.Kingdoms.Count;
        world.Advance(home, KingdomStage.Planned);
        Assert.Equal(held, world.Kingdoms.Count);
        Assert.Equal(0, Reach(world, home, KingdomStage.Elevated));

        // Settled: all bordering kingdoms Planned and no other, each with the reach of its own height map.
        world.Advance(home, KingdomStage.Settled);
        AssertBordering(world, home, KingdomStage.Planned);
        Assert.Equal(1, Reach(world, home, KingdomStage.Elevated));
        Assert.InRange(Reach(world, home, KingdomStage.Detailed), 2, 4);
        Assert.InRange(Reach(world, home, KingdomStage.Outlined), 3, 5);
        Assert.Equal(0, Reach(world, home, KingdomStage.Settled));

        // Housed and Peopled: the kingdom itself only.
        held = world.Kingdoms.Count;
        var stages = world.Kingdoms.Where(k => k.Id != home).ToDictionary(k => k.Id, k => k.Stage);
        world.Advance(home, KingdomStage.Peopled);
        Assert.Equal(held, world.Kingdoms.Count);
        Assert.All(stages, kv => Assert.Equal(kv.Value, world.StageOf(kv.Key)));
    }

    /// <summary>The largest number of rings from the kingdom to another kingdom at the stage or later; 0 when there is none.</summary>
    private static int Reach(World world, KingdomId home, KingdomStage stage) =>
        world.Kingdoms.Where(k => k.Id != home && k.Stage >= stage)
            .Select(k => Math.Max(Math.Abs(k.Id.Coord.I - home.Coord.I), Math.Abs(k.Id.Coord.J - home.Coord.J)))
            .DefaultIfEmpty(0).Max();

    private static void AssertBordering(World world, KingdomId home, KingdomStage stage) =>
        Assert.All(KingdomStageRules.Bordering(home), neighbour =>
            Assert.True(world.StageOf(neighbour) >= stage, $"{neighbour} is {world.StageOf(neighbour)}"));
}
