using System.Security.Cryptography;
using model;
using WorldGenerator.Rendering;

namespace WorldGenerator.Tests;

/// <summary>
/// Eviction (docs/plans/model-and-eviction.md): the data of a kingdom is only a cache. The
/// world drops it and makes it again, identical, and the stage of the kingdom stays.
/// </summary>
public class EvictionTests
{
    private static readonly KingdomId Home = new(0, 0);

    /// <summary>The five digests of a kingdom: everything the generator makes for it, at every stage.</summary>
    private static string[] Digests(World world, KingdomId id) =>
    [
        KingdomDigest.Hash(world, id),
        PlanDigest.Hash(world, id),
        SettleDigest.Hash(world, id),
        PeopleDigest.Hash(world, id),
        BeliefDigest.Hash(world, id),
    ];

    /// <summary>A small view inside the home kingdom, with the Prospects drawn: it reads the cells and the Planned data.</summary>
    private static string Drawn(World world)
    {
        var canvas = MapRenderer.Render(world, new MapView(10_000, 10_000, 1000, 64, 64), MapMode.Biomes, new MapLayers { Prospects = true });
        return Convert.ToHexString(SHA256.HashData(canvas.Pixels));
    }

    [Fact]
    public void An_evicted_kingdom_comes_back_identical_and_keeps_its_stage()
    {
        var world = World.Create(Seed.DefaultText);
        var digests = Digests(world, Home);
        var drawn = Drawn(world);
        var kingdom = world.Find(Home)!;
        var persons = kingdom.Persons.Count();

        // The kingdom itself.
        Assert.True(world.Evict(Home));
        Assert.False(world.Evict(Home));
        Assert.Null(world.Find(Home));
        Assert.Equal(KingdomStage.Peopled, world.StageOf(Home));
        // The caller still holds a complete kingdom that the world no longer knows.
        Assert.Equal(persons, kingdom.Persons.Count());

        // Asked for at an earlier stage, the data comes back so far, and the stage does not move.
        var again = world.Advance(Home, KingdomStage.Detailed);
        Assert.NotSame(kingdom, again);
        Assert.Equal(KingdomStage.Detailed, again.Stage);
        Assert.Equal(KingdomStage.Peopled, world.StageOf(Home));
        Assert.Equal(digests, Digests(world, Home));
        Assert.Same(again, world.Find(Home));

        // A neighbour of a Settled kingdom: both keep their stage, and the kingdom is untouched.
        var neighbour = new KingdomId(1, 0);
        var neighbourStage = world.StageOf(neighbour);
        Assert.True(neighbourStage >= KingdomStage.Planned);
        Assert.True(world.Evict(neighbour));
        Assert.Equal(neighbourStage, world.StageOf(neighbour));
        Assert.Equal(KingdomStage.Peopled, world.StageOf(Home));
        Assert.Same(again, world.Find(Home));
        Assert.Equal(digests, Digests(world, Home));

        // Everything, and the caches of the cell map with it.
        var held = world.HeldCount;
        Assert.Equal(held, world.EvictOldest(0));
        Assert.Equal(0, world.HeldCount);
        Assert.Empty(world.Kingdoms);
        Assert.True(world.Trim(0));
        Assert.Equal(digests, Digests(world, Home));
        Assert.Equal(drawn, Drawn(world));
    }

    [Fact]
    public void Trimming_between_two_stages_changes_nothing()
    {
        var id = new KingdomId(1, 0);
        var plain = World.Create(Seed.DefaultText);
        var expected = Digests(plain, id);

        var world = World.Create(Seed.DefaultText);
        foreach (var stage in new[] { KingdomStage.Detailed, KingdomStage.Elevated, KingdomStage.Planned, KingdomStage.Settled })
        {
            world.Advance(id, stage);
            Assert.True(world.Trim(0));
        }
        // Under the limit nothing is cleared.
        world.Advance(id, KingdomStage.Peopled);
        Assert.False(world.Trim(int.MaxValue));

        Assert.Equal(expected, Digests(world, id));
    }

    [Fact]
    public void The_kingdoms_asked_for_longest_ago_are_evicted_first()
    {
        var world = World.Create(Seed.DefaultText);
        world.Advance(Home, KingdomStage.Detailed);          // holds the kingdom and its 8 bordering kingdoms
        var last = new KingdomId(1, 1);
        world.Advance(last, KingdomStage.Outlined);          // asked for again: the newest

        Assert.Equal(9, world.HeldCount);
        Assert.Equal(0, world.EvictOldest(9));
        Assert.Equal(7, world.EvictOldest(2));

        // The kingdom advanced was asked for before its neighbours were: it goes before the newest two.
        Assert.Equal(2, world.HeldCount);
        Assert.NotNull(world.Find(last));
        Assert.Null(world.Find(Home));
        Assert.Equal(KingdomStage.Detailed, world.StageOf(Home));
    }
}
