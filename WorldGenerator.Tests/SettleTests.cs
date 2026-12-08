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
    [InlineData(0, 0, "7C8A59CFF46E07AC8D39AD018DA35A3DCB3612FE9FF8181BB5B8087EF7E3D851")]
    [InlineData(1, 0, "00D5A3A131974648D126FBFDD37785536A843A2CAA6AFEBF35E6ECBB58951A84")]
    [InlineData(-2, 3, "BC3A795BA073339606C2C49F60293DD70CBF3ABA1C8C8C437B77F5EE36A43813")]
    public void A_settled_kingdom_is_what_the_reference_holds(int i, int j, string hash)
    {
        Assert.Equal(hash, SettleDigest.Hash(SharedWorld, new KingdomId(i, j)));
    }

    [Theory]
    [InlineData(MapMode.Map, "1B1EBD18F17CA20F8592FFDB1CF87A2615610C9DB1B069C63CE74A1E2413453E")]
    [InlineData(MapMode.Biomes, "71D15628F68D9D9FD6D4BF12174AABBFC5574E00901254EAABF38BDA2FB20D2E")]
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

    /// <summary>Every person of a kingdom lives in a settlement or outside them: nobody is lost, and with the default shares nobody is outside.</summary>
    [Fact]
    public void Every_person_of_a_kingdom_lives_somewhere()
    {
        Assert.All(Kingdoms, kingdom =>
        {
            var total = kingdom.Population!.Total;
            Assert.Equal(total, kingdom.CityPersons + kingdom.TownPersons + kingdom.VillagePersons + kingdom.RuralPersons);
            Assert.Equal(0, kingdom.RuralPersons);
            foreach (var race in kingdom.Population.Races)
            {
                var settled = kingdom.Settlements.Sum(s => s.Races.Where(r => r.Race == race.Race).Sum(r => r.Persons));
                var rural = kingdom.Rural.Single(r => r.Race == race.Race).Persons;
                Assert.Equal(race.Persons, settled + rural);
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
