using System.Security.Cryptography;
using model;
using WorldGenerator.Rendering;

namespace WorldGenerator.Tests;

/// <summary>
/// The Settled stage: the cities, towns and villages and the travel network. Settling a kingdom
/// plans the kingdoms around it, so the tests share one world of the default seed: a kingdom is
/// the same whatever was generated before it.
/// </summary>
[Collection(SettledWorld.Collection)]
public class SettleTests(SettledWorld shared)
{
    private World SharedWorld => shared.World;

    private Kingdom[] Kingdoms =>
        new[] { (0, 0), (1, 0), (-2, 3) }.Select(c => SharedWorld.Advance(new KingdomId(c.Item1, c.Item2), KingdomStage.Settled)).ToArray();

    /// <summary>The hashes are reference hashes: see <see cref="ReferenceTests"/>.</summary>
    [Theory]
    [InlineData(0, 0, "413592AFE759A7E7D6432C9CCEA84D5228AC0DF2B6FD49762C4FC1F192C14A63")]
    [InlineData(1, 0, "2822B4950B0BAC71F92DEADB0CE51E4419AF1974582BEF5D6E3BE9974C7DBBE4")]
    [InlineData(-2, 3, "6201DE8285C45251D567EF47FBDEDEC41C5790272D56541507D92AEAF963E66A")]
    // The wonder of (−1, 0) favours a race and moves an ability; the one of (0, 1) raises wealth.
    [InlineData(-1, 0, "730FAD71D31B8E00BB52377DBC9A8580691B1E9EEC5FFD38C51BADFE8CEB8BB0")]
    [InlineData(0, 1, "45E9E27C0FF6A2147D5A3587FD02237D7FFBC370107B94B10D1BDC21D548B61B")]
    public void A_settled_kingdom_is_what_the_reference_holds(int i, int j, string hash)
    {
        Assert.Equal(hash, SettleDigest.Hash(SharedWorld, new KingdomId(i, j)));
    }

    [Theory]
    [InlineData(MapMode.Map, "5B9AE0D2DA81234B4277BB8D81BA853F942E09D95C870F6F0C3690D57013C729")]
    [InlineData(MapMode.Biomes, "FC36DC95E4219AF14424123EB15B852B4C9B5995F2B365EB7F21B2B6E7390A3B")]
    public void The_travel_network_is_drawn_as_the_reference_holds(MapMode mode, string hash)
    {
        var view = new MapView(-150_000, -120_000, 1000, 512, 384);

        var canvas = MapRenderer.Render(SharedWorld, view, mode, new MapLayers { Prospects = true, Travel = true });

        Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(canvas.Pixels)));
    }

    [Fact]
    public void A_settled_kingdom_does_not_depend_on_the_order_of_generation()
    {
        var home = new KingdomId(0, 0);
        var world = World.Create(Seed.DefaultText);
        world.Advance(new KingdomId(1, 1), KingdomStage.Settled);

        Assert.Equal(SettleDigest.Text(SharedWorld, home), SettleDigest.Text(world, home));
    }

    [Fact]
    public void Settling_a_kingdom_plans_the_kingdoms_around_it()
    {
        var home = new KingdomId(0, 0);
        SharedWorld.Advance(home, KingdomStage.Settled);

        foreach (var neighbour in KingdomStageRules.Bordering(home))
            Assert.True(SharedWorld.StageOf(neighbour) >= KingdomStage.Planned, $"{neighbour} is {SharedWorld.StageOf(neighbour)}");
    }

    [Fact]
    public void A_settlement_stands_on_every_prospect_on_show()
    {
        Assert.All(Kingdoms, kingdom =>
        {
            Assert.True(kingdom.Stage >= KingdomStage.Settled);
            var onShow = kingdom.Prospects.Select((prospect, slot) => (prospect, slot)).Where(x => x.prospect.OnShow).ToArray();
            Assert.Equal(onShow.Select(x => x.slot).Order(), kingdom.Settlements.Select(s => s.Slot).Order());
            Assert.All(kingdom.Settlements, settlement =>
            {
                var prospect = kingdom.Prospects[settlement.Slot];
                Assert.Equal(kingdom.Id, settlement.Id.Kingdom);
                Assert.Equal(prospect.Hamlet, settlement.Hamlet);
                Assert.Equal(prospect.Name, settlement.Name);
                Assert.Equal(settlement.Persons, settlement.Races.Sum(r => r.Persons));
                // A village stands on a Prospect for a village, and the capital is a city whatever its Prospect is for.
                Assert.Equal(prospect.ForVillage, settlement.IsVillage);
                if (settlement.Capital) Assert.True(settlement.IsCity);
            });
            // By rank from 1: the capital, the other cities, the towns, then the villages.
            Assert.Equal(Enumerable.Range(1, kingdom.Settlements.Count), kingdom.Settlements.Select(s => s.Rank));
            var order = kingdom.Settlements.Select(s => s.Capital ? 0 : s.IsCity ? 1 : s.IsTown ? 2 : 3).ToArray();
            Assert.Equal(order.Order(), order);
        });
    }

    [Fact]
    public void The_capital_is_the_seat_of_the_ruling_faction()
    {
        Assert.All(Kingdoms, kingdom =>
        {
            var capital = Assert.Single(kingdom.Settlements, s => s.Capital);
            Assert.Same(capital, kingdom.Capital);
            Assert.Equal(kingdom.Ruling!.Seat, capital.Hamlet);
            Assert.Equal(1, capital.Rank);
        });
    }

    /// <summary>Every person of a kingdom lives in a settlement: nobody is lost.</summary>
    [Fact]
    public void Every_person_of_a_kingdom_lives_in_a_settlement()
    {
        Assert.All(Kingdoms, kingdom =>
        {
            var total = kingdom.Population!.Total;
            Assert.Equal(total, kingdom.CityPersons + kingdom.TownPersons + kingdom.VillagePersons);
            foreach (var race in kingdom.Population.Races)
            {
                var settled = kingdom.Settlements.Sum(s => s.Races.Where(r => r.Race == race.Race).Sum(r => r.Persons));
                Assert.Equal(race.Persons, settled);
            }
        });
    }

    [Fact]
    public void A_route_runs_between_two_prospects_on_show_for_a_city_or_a_town()
    {
        Assert.All(Kingdoms, kingdom =>
            Assert.All(kingdom.Routes, route =>
            {
                Assert.NotEmpty(route.Stretches);
                Assert.True(route.Cost > 0);
                // A road is one stretch of road; a water route has no road in it.
                if (route.Kind == TravelLink.Road) Assert.Equal([TravelLink.Road], route.Stretches.Select(s => s.Kind));
                else Assert.DoesNotContain(route.Stretches, s => s.Kind == TravelLink.Road);

                foreach (var (owner, hamlet) in new[] { (route.FromKingdom, route.From), (route.ToKingdom, route.To) })
                {
                    // The other end can lie in a kingdom up to two away, which is Planned.
                    var prospect = Assert.Single(SharedWorld.Advance(owner, KingdomStage.Planned).Prospects, p => p.Hamlet == hamlet);
                    Assert.True(prospect.OnShow);
                    Assert.False(prospect.ForVillage);
                }
                // The route starts at the spot of the first Prospect and ends at that of the second.
                var from = SharedWorld.Find(route.FromKingdom)!.Prospects.Single(p => p.Hamlet == route.From);
                var to = SharedWorld.Find(route.ToKingdom)!.Prospects.Single(p => p.Hamlet == route.To);
                Assert.Equal(from.Spot, route.Stretches[0].Points[0]);
                Assert.Equal(to.Spot, route.Stretches[^1].Points[^1]);
            }));
    }
}
