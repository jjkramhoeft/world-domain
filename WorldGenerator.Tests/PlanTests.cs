using model;

namespace WorldGenerator.Tests;

/// <summary>The Planned stage: Prospects, the potential population, the factions and the names.</summary>
public class PlanTests
{
    private static readonly KingdomId Home = new(0, 0);

    private static readonly Lazy<Kingdom[]> Shared = new(() =>
    {
        var world = World.Create(Seed.DefaultText);
        return new[] { (0, 0), (1, 0), (1, 1), (-2, 3) }
            .Select(c => world.Advance(new KingdomId(c.Item1, c.Item2), KingdomStage.Planned))
            .ToArray();
    });

    private static Kingdom[] Kingdoms => Shared.Value;

    [Fact]
    public void A_planned_kingdom_does_not_depend_on_the_order_of_generation()
    {
        var alone = PlanDigest.Text(World.Create("order"), Home);

        var world = World.Create("order");
        world.Advance(new KingdomId(1, 1), KingdomStage.Planned);
        world.Advance(new KingdomId(-1, 0), KingdomStage.Elevated);
        var later = PlanDigest.Text(world, Home);

        Assert.Equal(alone, later);
    }

    /// <summary>A kingdom reads nothing from another kingdom when it is planned: no neighbour has to be planned for it.</summary>
    [Fact]
    public void Planning_a_kingdom_plans_no_other_kingdom()
    {
        var world = World.Create(Seed.DefaultText);

        world.Advance(Home, KingdomStage.Planned);

        Assert.Equal([Home], world.Kingdoms.Where(k => k.Stage >= KingdomStage.Planned).Select(k => k.Id));
    }

    [Fact]
    public void A_planned_kingdom_has_a_name_races_and_factions()
    {
        Assert.All(Kingdoms, kingdom =>
        {
            Assert.Equal(KingdomStage.Planned, kingdom.Stage);
            Assert.False(string.IsNullOrWhiteSpace(kingdom.Name));
            Assert.Equal(Race.All, kingdom.Population!.Races.Select(r => r.Race));
            Assert.True(kingdom.Population.Total > 0);

            // One ruling faction in slot 0, at most one opposition in slot 1, the lesser factions from slot 2.
            Assert.NotNull(kingdom.Ruling);
            Assert.Equal(Faction.RulingSlot, kingdom.Ruling.Slot);
            Assert.Single(kingdom.Factions, f => f.Role == FactionRole.Ruling);
            Assert.True(kingdom.Factions.Count(f => f.Role == FactionRole.Opposition) <= 1);
            Assert.All(kingdom.Lesser, f => Assert.True(f.Slot >= Faction.FirstLesserSlot));
            Assert.All(kingdom.Factions, faction =>
            {
                Assert.Equal(kingdom.Id, faction.Id.Kingdom);
                Assert.Contains(faction.LeadRace, kingdom.Population.KingdomRaces);
                Assert.InRange(faction.Grip, 0, 1);
                Assert.NotNull(faction.MainColor);
                Assert.NotSame(faction.MainColor, faction.SecondaryColor);
                Assert.Equal(faction.Role == FactionRole.Opposition, faction.Ground is not null);
            });
        });
    }

    [Fact]
    public void A_race_of_a_kingdom_holds_persons_and_the_others_hold_none()
    {
        Assert.All(Kingdoms, kingdom =>
            Assert.All(kingdom.Population!.Races, race =>
                Assert.Equal(race.Standing == RaceStanding.Absent, race.Persons == 0)));
    }

    [Fact]
    public void The_prospects_come_in_the_order_cities_towns_villages()
    {
        Assert.All(Kingdoms, kingdom =>
        {
            Assert.NotEmpty(kingdom.Prospects);
            var order = kingdom.Prospects.Select(p => p.ForCity ? 0 : p.ForTown ? 1 : 2).ToArray();
            Assert.Equal(order.Order(), order);
            // A hamlet holds at most one Prospect, and it is a land hamlet of the kingdom.
            Assert.Equal(kingdom.Prospects.Count, kingdom.Prospects.Select(p => p.Hamlet).Distinct().Count());
            var land = kingdom.Hamlets.Where(h => !h.IsOcean).Select(h => h.Id).ToHashSet();
            Assert.All(kingdom.Prospects, prospect =>
            {
                Assert.Contains(prospect.Hamlet, land);
                Assert.InRange(prospect.Score, 0, 100);
                Assert.False(string.IsNullOrWhiteSpace(prospect.Name));
                Assert.All(prospect.Races, race => Assert.Contains(race, kingdom.Population!.KingdomRaces));
                // Every Prospect for a village is on show.
                if (prospect.ForVillage) Assert.True(prospect.OnShow);
            });
        });
    }

    [Fact]
    public void No_two_prospects_of_a_kingdom_have_the_same_name()
    {
        Assert.All(Kingdoms, kingdom =>
            Assert.Equal(kingdom.Prospects.Count, kingdom.Prospects.Select(p => p.Name).Distinct().Count()));
    }

    [Fact]
    public void A_faction_sits_on_a_prospect_on_show_for_a_city_or_a_town()
    {
        Assert.All(Kingdoms, kingdom =>
            Assert.All(kingdom.Factions, faction =>
            {
                var seat = Assert.Single(kingdom.Prospects, p => p.Hamlet == faction.Seat);
                Assert.True(seat.OnShow);
                Assert.False(seat.ForVillage);
            }));
        Assert.All(Kingdoms, kingdom => Assert.Same(
            kingdom.Prospects.Single(p => p.Hamlet == kingdom.Ruling!.Seat), kingdom.Seat));
    }
}
