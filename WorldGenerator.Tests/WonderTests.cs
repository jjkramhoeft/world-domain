using model;

namespace WorldGenerator.Tests;

/// <summary>
/// The wonders (map-generation.md section 20): the list of types held to its rules without a
/// world, and the wonder of a kingdom on a block of kingdoms of the default seed.
/// </summary>
public class WonderTests
{
    /// <summary>The kingdoms (−3, −2) to (2, 1) of the default seed, Planned: 24 kingdoms.</summary>
    private static readonly Lazy<Kingdom[]> Shared = new(() =>
    {
        var world = World.Create(Seed.DefaultText);
        return (from j in Enumerable.Range(-2, 4) from i in Enumerable.Range(-3, 6) select world.Advance(new KingdomId(i, j), KingdomStage.Planned))
            .ToArray();
    });

    private static Kingdom[] Kingdoms => Shared.Value;

    private static IEnumerable<(Kingdom Kingdom, Wonder Wonder)> Wonders =>
        Kingdoms.Where(k => k.Wonder != null).Select(k => (k, k.Wonder!));

    [Fact]
    public void The_list_holds_the_types_of_the_catalogue()
    {
        Assert.Equal(140, WonderType.All.Count);
        Assert.Equal(90, WonderType.All.Count(t => t.Kind == WonderKind.Natural));
        Assert.Equal(36, WonderType.All.Count(t => t.Kind == WonderKind.Ancient));
        Assert.Equal(14, WonderType.All.Count(t => t.Kind == WonderKind.Magical));
        Assert.Equal(59, WonderType.All.Count(t => t.Rarity == WonderRarity.Uncommon));
        Assert.Equal(81, WonderType.All.Count(t => t.Rarity == WonderRarity.Rare));
        Assert.Equal(WonderType.All.Count, WonderType.All.Select(t => t.Name).Distinct().Count());
    }

    [Fact]
    public void Every_type_is_told_varies_and_does_something()
    {
        Assert.All(WonderType.All, type =>
        {
            Assert.False(string.IsNullOrWhiteSpace(type.Description), type.Id);
            Assert.False(string.IsNullOrWhiteSpace(type.Lore), type.Id);
            Assert.False(string.IsNullOrWhiteSpace(type.Placement), type.Id);
            Assert.False(string.IsNullOrWhiteSpace(type.Influence), type.Id);
            Assert.True(type.Variants.Count >= 3, $"{type.Id} has {type.Variants.Count} variant slots");
            Assert.All(type.Variants, slot =>
            {
                Assert.False(string.IsNullOrWhiteSpace(slot.Name), type.Id);
                Assert.NotEmpty(slot.Options);
                Assert.All(slot.Options, option => Assert.False(string.IsNullOrWhiteSpace(option), $"{type.Id}: {slot.Name}"));
            });
            var does = type.RaisesWealth || type.Resource != null || type.ArcaneVariant != null || type.Abilities.Count > 0
                || type.Race != null || type.Quest != null;
            Assert.True(does, $"{type.Id} has no influence");
        });
    }

    [Fact]
    public void A_resource_of_a_type_is_one_the_list_of_resources_knows()
    {
        Assert.All(WonderType.All, type =>
        {
            if (type.ResourceVariant != null)
                Assert.True(type.Resource?.Variant(type.ResourceVariant) != null, $"{type.Id}: {type.Resource?.Id} has no variant '{type.ResourceVariant}'");
            if (type.ArcaneVariant != null)
                Assert.True(Resource.ArcaneMaterials.Variant(type.ArcaneVariant) != null, $"{type.Id}: no arcane material '{type.ArcaneVariant}'");
        });
    }

    [Fact]
    public void A_magical_type_needs_the_supernatural_and_no_other_does()
    {
        Assert.All(WonderType.All, type =>
            Assert.Equal(type.Kind == WonderKind.Magical, type.Site.FullPower || type.Site.PowerAbove != null));
    }

    [Fact]
    public void A_favoured_race_is_not_a_human_race_and_an_ability_moves_by_one()
    {
        Assert.Equal(39, WonderType.All.Count(t => t.Race != null));
        Assert.All(WonderType.All.Where(t => t.Race != null), type => Assert.False(type.Race!.Human, type.Id));
        Assert.All(WonderType.All.SelectMany(t => t.Abilities.Values), change => Assert.Equal(1, Math.Abs(change)));
    }

    [Fact]
    public void About_every_second_kingdom_holds_a_wonder()
    {
        var count = Wonders.Count();

        Assert.InRange(count, 6, 18);
    }

    [Fact]
    public void A_wonder_stands_on_a_land_hamlet_of_its_kingdom_that_fits_its_type()
    {
        Assert.NotEmpty(Wonders);
        Assert.All(Wonders, x =>
        {
            var (kingdom, wonder) = x;
            var hamlet = Assert.Single(kingdom.Hamlets, h => h.Id == wonder.Hamlet);
            Assert.False(hamlet.IsOcean);
            Assert.Equal(hamlet.County, wonder.County);
            var county = Assert.Single(kingdom.Counties, c => c.Id == wonder.County);

            Assert.True(Meets(wonder.Type.Site, hamlet, county), $"{wonder.Type.Id} in {kingdom.Id}");
            Assert.Equal(wonder.Type.Variants.Select(s => s.Name), wonder.Variants.Select(v => v.Name));
            Assert.All(wonder.Variants.Zip(wonder.Type.Variants), pair => Assert.Contains(pair.First.Option, pair.Second.Options));
        });

        // The needs a hamlet and its county show on the model: the biome, the elevation, the bedrock and the coast.
        static bool Meets(WonderSite site, Hamlet hamlet, County county) =>
            ((site.Biomes.Count == 0 || site.Biomes.Contains(hamlet.Biome!))
             && !site.NotBiomes.Contains(hamlet.Biome!)
             && (site.Elevations.Count == 0 || site.Elevations.Contains(county.Elevation!))
             && (site.Bedrocks.Count == 0 || site.Bedrocks.Contains(county.Bedrock!))
             && !site.NotBedrocks.Contains(county.Bedrock!)
             && (site.Coastal is not { } coastal || coastal == hamlet.IsCoastal))
            || (site.Or != null && Meets(site.Or, hamlet, county));
    }

    [Fact]
    public void Two_wonders_of_one_type_stand_apart()
    {
        var spacing = ParameterSet.Default.Planning.Wonders.TypeSpacing;

        Assert.All(Wonders.GroupBy(x => x.Wonder.Type), group =>
            Assert.All(group, a => Assert.All(group, b =>
            {
                var (di, dj) = (Math.Abs(a.Kingdom.Id.Coord.I - b.Kingdom.Id.Coord.I), Math.Abs(a.Kingdom.Id.Coord.J - b.Kingdom.Id.Coord.J));
                Assert.True(di % spacing == 0 && dj % spacing == 0, $"{group.Key.Id} in {a.Kingdom.Id} and {b.Kingdom.Id}");
            })));
    }

    [Fact]
    public void The_race_a_wonder_favours_is_a_race_of_its_kingdom()
    {
        Assert.All(Wonders, x =>
        {
            var (kingdom, wonder) = x;
            if (wonder.Type.Race == null) Assert.Null(wonder.Race);
            if (wonder.Race is not { } race) return;
            Assert.Same(wonder.Type.Race, race);
            Assert.NotEqual(RaceStanding.Absent, kingdom.Population!.Races.Single(r => r.Race == race).Standing);
        });
    }

    [Fact]
    public void A_resource_of_a_wonder_is_its_own_and_leaves_the_hamlet_as_it_was()
    {
        Assert.All(Wonders, x =>
        {
            var (_, wonder) = x;
            if (wonder.Resource is not { } resource) return;
            Assert.True(wonder.Type.Resource == resource.Resource || resource.Resource == Resource.ArcaneMaterials);
            Assert.InRange(resource.Amount, 0, 1);
        });
    }

    [Fact]
    public void A_favoured_race_is_more_common_in_the_county_of_the_wonder_and_takes_a_place_in_the_kingdom()
    {
        var world = World.Create(Seed.DefaultText);
        var home = new KingdomId(0, 0);
        var hamlets = world.ElevationOf(home).Hamlets;
        var km = world.Cells.HamletSize / 1000;
        var land = hamlets
            .Select(x => new Races.PopulationHamlet(x.Biome.Biome, x.HeightM, x.Hamlet.Shape.Cells.Length * km * km, x.Resources, x.Hamlet.Prosperity))
            .ToArray();
        var rules = world.PopulationRules;
        var plain = rules.Share(home.Coord, land);

        // The smallest race that the land feeds and that is not a race of the kingdom, and the county where it has most land.
        var race = Enumerable.Range(0, rules.Races.Count)
            .Where(k => !plain.Races.Contains(k) && plain.Plain[k] >= 1)
            .OrderBy(k => plain.Plain[k])
            .First();
        var county = hamlets
            .GroupBy(x => x.Hamlet.Shape.County)
            .OrderByDescending(g => g.Sum(x => rules.Shares(x.Biome.Biome, x.HeightM) is { Length: > 0 } s ? s[race] : 0))
            .First().Key;
        var inCounty = hamlets.Select(x => x.Hamlet.Shape.County == county).ToArray();

        var favoured = rules.Share(home.Coord, land, new Races.FavouredRace(race, inCounty, 3));
        var unshifted = rules.Share(home.Coord, land, new Races.FavouredRace(race, inCounty, 1));

        // It is a minority race of the kingdom now, and the main races are as they were.
        Assert.True(favoured.IsMinority(race));
        Assert.True(unshifted.IsMinority(race));
        Assert.Equal(plain.Races[..plain.MainCount], favoured.Races[..favoured.MainCount]);
        // The shift gives it more persons in the county.
        double Persons(Races.KingdomRaces shared) =>
            Enumerable.Range(0, land.Length).Where(p => inCounty[p]).Sum(p => shared.HamletPersons[p][Array.IndexOf(shared.Races, race)]);
        Assert.True(Persons(favoured) > Persons(unshifted));
        // The land feeds as many persons as before.
        Assert.Equal(plain.Persons.Sum(), favoured.Persons.Sum(), 6);
    }

    [Fact]
    public void A_wonder_that_raises_wealth_makes_more_households_well_off()
    {
        var world = World.Create(Seed.DefaultText);
        var home = new KingdomId(0, 0);
        var kingdom = world.Advance(home, KingdomStage.Settled);
        var plan = world.PlanOf(home);
        var everywhere = kingdom.Settlements.Select(s => s.Hamlet.Coord.Key).ToHashSet();

        var plain = world.HouseholdRules.Build(home.Coord, kingdom.Factions, kingdom.Settlements, plan.Naming?.RulingHouse);
        var richer = world.HouseholdRules.Build(home.Coord, kingdom.Factions, kingdom.Settlements, plan.Naming?.RulingHouse, everywhere, 1.5);
        var same = world.HouseholdRules.Build(home.Coord, kingdom.Factions, kingdom.Settlements, plan.Naming?.RulingHouse, everywhere, 1);

        static int WellOff(IEnumerable<Household> households) =>
            households.Count(h => h.Faction == null && h.Wealth.In(WealthLevel.Comfortable, WealthLevel.Rich));
        Assert.True(WellOff(richer) > WellOff(plain));
        Assert.Equal(plain.Select(h => h.Wealth), same.Select(h => h.Wealth));
        // The households of the factions are left as they were.
        Assert.Equal(plain.Where(h => h.Faction != null).Select(h => h.Wealth), richer.Where(h => h.Faction != null).Select(h => h.Wealth));
    }

    [Fact]
    public void A_wonder_moves_an_ability_of_the_persons_of_its_county_by_what_its_type_says()
    {
        var world = World.Create(Seed.DefaultText);
        var kingdom = world.Advance(new KingdomId(0, 0), KingdomStage.Peopled);
        var change = new Dictionary<Ability, int> { [Ability.Agility] = 1, [Ability.Endurance] = -1 };

        foreach (var household in kingdom.Households.Take(40))
        {
            var faction = household.Faction is { } id ? kingdom.Factions.First(f => f.Id == id) : null;
            var plain = world.StatsRules.StatsOf(household, faction, household.Persons);
            var moved = world.StatsRules.StatsOf(household, faction, household.Persons, change);
            for (var slot = 0; slot < plain.Count; slot++)
                foreach (var ability in Ability.All)
                {
                    var expected = Math.Clamp(plain[slot].Grown(ability) + change.GetValueOrDefault(ability), Ability.Lowest, Ability.Highest);
                    Assert.Equal(expected, moved[slot].Grown(ability));
                }
        }
    }

    /// <summary>(2, 2) holds a wonder that favours a race: its races, its Prospects and its factions follow from it.</summary>
    [Fact]
    public void A_kingdom_with_a_wonder_does_not_depend_on_the_order_of_generation()
    {
        var home = new KingdomId(2, 2);
        var alone = PlanDigest.Text(World.Create(Seed.DefaultText), home);
        Assert.Contains("\nWON ", alone);

        var world = World.Create(Seed.DefaultText);
        world.Advance(new KingdomId(3, 2), KingdomStage.Planned);
        world.Advance(new KingdomId(2, 1), KingdomStage.Planned);
        world.Advance(new KingdomId(1, 3), KingdomStage.Elevated);

        Assert.Equal(alone, PlanDigest.Text(world, home));
    }

    [Fact]
    public void A_world_without_the_chance_holds_no_wonder()
    {
        var parameters = ParameterSet.Default with
        {
            Planning = ParameterSet.Default.Planning with { Wonders = new WonderParameters { Chance = 0 } },
        };
        var world = World.Create(Seed.DefaultText, parameters);

        Assert.Null(world.Advance(new KingdomId(0, 0), KingdomStage.Planned).Wonder);
        Assert.Null(world.Advance(new KingdomId(1, 0), KingdomStage.Planned).Wonder);
    }
}
