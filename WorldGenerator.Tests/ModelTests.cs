using System.Reflection;
using System.Runtime.CompilerServices;
using model;

namespace WorldGenerator.Tests;

/// <summary>
/// The model as derived data: only the generator writes it, and a kingdom only gains as it
/// advances (docs/plans/model-and-eviction.md).
/// </summary>
public class ModelTests
{
    private static readonly Type[] Entities =
    [
        typeof(Kingdom), typeof(County), typeof(Hamlet), typeof(Prospect), typeof(Faction),
        typeof(Settlement), typeof(TravelRoute), typeof(Household), typeof(Person), typeof(Looks),
        typeof(Stats), typeof(Wonder), typeof(Belief),
    ];

    [Fact]
    public void No_entity_can_be_written_from_outside_the_generator()
    {
        var open = new SortedSet<string>();
        foreach (var entity in Entities)
            foreach (var property in entity.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var name = $"{entity.Name}.{property.Name}";
                // A public setter is allowed only where it is init-only.
                if (property.SetMethod is { IsPublic: true } setter
                    && !setter.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit)))
                    open.Add(name + " has a public setter");
                var type = property.PropertyType;
                if (type.IsArray || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>)))
                    open.Add(name + " is a list that can be changed");
            }

        Assert.Empty(open);
    }

    [Fact]
    public void A_kingdom_only_gains_as_it_advances()
    {
        var home = new KingdomId(0, 0);
        var world = World.Create(Seed.DefaultText);

        var kingdom = world.Advance(home, KingdomStage.Outlined);
        var counties = kingdom.Counties.ToArray();

        world.Advance(home, KingdomStage.Detailed);
        var hamlets = kingdom.Hamlets.ToArray();
        var estimated = hamlets.Select(h => h.Estimated).ToArray();
        var rivers = kingdom.Rivers;
        Assert.All(hamlets, h => Assert.Equal(h.IsOcean, h.IsFinal));

        world.Advance(home, KingdomStage.Elevated);
        var heightMap = kingdom.HeightMap;
        var final = hamlets.Select(h => h.Final).ToArray();

        world.Advance(home, KingdomStage.Planned);
        var prospects = kingdom.Prospects.ToArray();
        var factions = kingdom.Factions.ToArray();
        var wonder = kingdom.Wonder;

        world.Advance(home, KingdomStage.Settled);
        var settlements = kingdom.Settlements.ToArray();

        world.Advance(home, KingdomStage.Housed);
        var households = kingdom.Households.ToArray();

        world.Advance(home, KingdomStage.Peopled);

        Assert.Same(kingdom, world.Find(home));
        Same(counties, kingdom.Counties);
        Same(hamlets, kingdom.Hamlets.ToArray());
        Same(estimated, kingdom.Hamlets.Select(h => h.Estimated).ToArray());
        Same(final, kingdom.Hamlets.Select(h => h.Final).ToArray());
        Assert.Same(rivers, kingdom.Rivers);
        Assert.Same(heightMap, kingdom.HeightMap);
        Same(prospects, kingdom.Prospects);
        Assert.Same(wonder, kingdom.Wonder);
        Same(factions, kingdom.Factions);
        Same(settlements, kingdom.Settlements);
        Same(households, kingdom.Households);

        // A land hamlet holds both forms, an ocean hamlet one.
        Assert.All(kingdom.Hamlets, h =>
        {
            Assert.True(h.IsFinal);
            Assert.Equal(h.IsOcean, h.Final is null);
            Assert.Same(h.Final ?? h.Estimated, h.Form);
        });
        Assert.All(kingdom.Prospects, p => Assert.NotNull(p.Name));
        Assert.NotEmpty(kingdom.Persons);
    }

    private static void Same<T>(IReadOnlyList<T> before, IReadOnlyList<T> now) where T : class?
    {
        Assert.Equal(before.Count, now.Count);
        for (var i = 0; i < before.Count; i++) Assert.Same(before[i], now[i]);
    }
}
