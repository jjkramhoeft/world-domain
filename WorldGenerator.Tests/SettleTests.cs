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
    [InlineData(0, 0, "DC98AD655D829CE62A15E3225795184BF181A5E0CDCEBE4E289B64CF74F74C03")]
    [InlineData(1, 0, "CE7A26F62FD134EC04E5B99BA1FA0C9AFD8ADC3B9B69B418F313AD1BE5593ABC")]
    [InlineData(-2, 3, "684C52FC5FF8E16BDCD58EBD2A10D2D4BABEB5BEB70C3BD10D7B7D0494231B73")]
    // The wonder of (−1, 0) favours a race and moves an ability; the one of (0, 1) raises wealth.
    [InlineData(-1, 0, "6B9CFCC29639D937B27056BD39FBFF5A549BAE1ED24013A9C3743E8997A0E9AC")]
    [InlineData(0, 1, "CA60071504D7805C2A8D53EA37A902DBD2895E633CFE8DEE8833D7A7214B98E7")]
    public void A_settled_kingdom_is_what_the_reference_holds(int i, int j, string hash)
    {
        Assert.Equal(hash, SettleDigest.Hash(SharedWorld, new KingdomId(i, j)));
    }

    [Theory]
    [InlineData(MapMode.Map, "C0478A4E115F8DD0CB8D72F0B97F642B0EDAD84D24B4E957715BA3A7D7CDEF65")]
    [InlineData(MapMode.Biomes, "5CF574111219F044412B1338B6DA199FA1352244BD9EA9BEA51413C512F19188")]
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
