using model;
using WorldGenerator.People;

namespace WorldGenerator.Tests;

/// <summary>The Housed and the Peopled stage: the households of the settlements and their persons.</summary>
[Collection(SettledWorld.Collection)]
public class PeopleTests(SettledWorld shared)
{
    private World SharedWorld => shared.World;

    private Kingdom[] Kingdoms =>
        new[] { (0, 0), (1, 0), (-2, 3) }.Select(c => SharedWorld.Advance(new KingdomId(c.Item1, c.Item2), KingdomStage.Peopled)).ToArray();

    /// <summary>The hashes are reference hashes: see <see cref="ReferenceTests"/>.</summary>
    [Theory]
    [InlineData(0, 0, "7EF328ADC59FE01D0D436B1F45BC229F978AA9C4CB88B309F3F952A2D5C4FFE0")]
    [InlineData(1, 0, "D34C2FBA37E9C8D17B2BFF3303AAE1F87F8AE050995A9128FFDD6DE84FA5DB11")]
    [InlineData(-2, 3, "428044742427423795C2F1213D2E389D7DB68B386736B74D7214A8DBDCA2B8FB")]
    // The wonder of (−1, 0) favours a race and moves an ability; the one of (0, 1) raises wealth.
    [InlineData(-1, 0, "22BD8522D11BCC877A06E7946D06D6E8665244635AEE545ABB9A115B35519E01")]
    [InlineData(0, 1, "6DE1F7FB9143E162AA2793CE5040377BF2A3B140BD69F5E68566A6A67F497A39")]
    public void A_peopled_kingdom_is_what_the_reference_holds(int i, int j, string hash)
    {
        Assert.Equal(hash, PeopleDigest.Hash(SharedWorld, new KingdomId(i, j)));
    }

    [Fact]
    public void Peopled_is_the_last_stage()
    {
        var kingdom = SharedWorld.Advance(new KingdomId(0, 0), KingdomStage.Peopled);

        Assert.Equal(KingdomStage.Peopled, kingdom.Stage);
        Assert.Null(KingdomStageRules.Next(kingdom.Stage));
        Assert.Same(kingdom, SharedWorld.Advance(kingdom.Id, KingdomStage.Outlined));
    }

    [Fact]
    public void The_households_of_a_settlement_hold_exactly_its_persons_race_by_race()
    {
        Assert.All(Kingdoms, kingdom =>
        {
            Assert.Equal(Enumerable.Range(0, kingdom.Households.Count), kingdom.Households.Select(h => h.Slot));
            foreach (var settlement in kingdom.Settlements)
            {
                var persons = kingdom.Households.Where(h => h.Settlement == settlement.Id).SelectMany(h => h.Persons).ToList();
                Assert.Equal(settlement.Persons, persons.Count);
                foreach (var race in settlement.Races)
                    Assert.Equal(race.Persons, persons.Count(p => p.Race == race.Race));
            }
            Assert.Equal(kingdom.Population!.Total, kingdom.Persons.Count());
        });
    }

    [Fact]
    public void A_household_holds_its_head_its_family_and_its_servants()
    {
        Assert.All(Kingdoms, kingdom =>
            Assert.All(kingdom.Households, household =>
            {
                Assert.Equal(household.Size, household.Persons.Count);
                Assert.Equal(Enumerable.Range(0, household.Persons.Count), household.Persons.Select(p => p.Slot));
                var head = household.Persons[0];
                Assert.Same(head, household.Head);
                Assert.Same(HouseholdRole.Head, head.Role);
                Assert.Same(household.HeadSex, head.Sex);
                Assert.Equal(household.HeadAge, head.Age);
                Assert.Equal(household.HeadHumanAge, head.HumanAge);
                Assert.Single(household.Persons, p => p.Role == HouseholdRole.Head);
                Assert.Equal(household.ServantCount, household.Persons.Count(p => p.Role == HouseholdRole.Servant));

                foreach (var person in household.Persons)
                {
                    Assert.Equal(household.Id, person.Household);
                    Assert.False(string.IsNullOrWhiteSpace(person.GivenName));
                    // The two ages: the human age follows from the age, and a human has one age.
                    Assert.Equal(person.Race.HumanAgeOf(person.Age), person.HumanAge);
                    if (person.Race.Human) Assert.Equal(person.Age, person.HumanAge);
                    Assert.InRange(person.HumanAge, 0, PersonRules.MaxAge);
                    if (person.Role == HouseholdRole.Servant) continue;
                    // The family is of one race and bears the surname of the household.
                    Assert.Same(household.Race, person.Race);
                    Assert.Equal(household.Surname, person.Surname);
                }
            }));
    }

    [Fact]
    public void The_family_links_point_at_persons_of_the_household_and_make_sense()
    {
        Assert.All(Kingdoms, kingdom =>
            Assert.All(kingdom.Households, household =>
            {
                Person Of(PersonId id)
                {
                    Assert.Equal(household.Id, id.Household);
                    return household.Persons[id.Slot];
                }
                foreach (var person in household.Persons)
                {
                    if (person.Spouse is { } spouse)
                    {
                        Assert.Equal(person.Id, Of(spouse).Spouse);
                        Assert.NotSame(person.Sex, Of(spouse).Sex);
                    }
                    if (person.Father is { } father)
                    {
                        Assert.Same(Sex.Male, Of(father).Sex);
                        OlderByTheGap(Of(father), person);
                    }
                    if (person.Mother is { } mother)
                    {
                        Assert.Same(Sex.Female, Of(mother).Sex);
                        OlderByTheGap(Of(mother), person);
                    }
                }
            }));
    }

    [Fact]
    public void A_person_wears_what_fits_it()
    {
        Assert.All(Kingdoms, kingdom =>
            Assert.All(kingdom.Households, household =>
                Assert.All(household.Persons, person =>
                {
                    var looks = person.Looks;
                    Assert.NotNull(looks);
                    var wearer = Wearer.Of(person, household);
                    if (looks.Hairstyle is { } hairstyle) Assert.True(LooksRules.Fits(hairstyle.WornBy, wearer));
                    if (looks.Outfit is { } outfit) Assert.True(LooksRules.Fits(outfit.WornBy, wearer));
                    Assert.All(looks.Accessories, accessory => Assert.True(LooksRules.Fits(accessory.WornBy, wearer)));
                    // At most one accessory of a kind, and never more than three.
                    Assert.Equal(looks.Accessories.Count, looks.Accessories.Select(a => a.Kind).Distinct().Count());
                    Assert.True(looks.Accessories.Count <= LooksRules.MostAccessories);
                    // The colors are colors of the race, and an outfit has its two colors.
                    if (looks.SkinColor is { } skin) Assert.Contains(skin, person.Race.SkinColors);
                    if (looks.EyeColor is { } eyes) Assert.Contains(eyes, person.Race.EyeColors);
                    if (looks.NaturalHairColor is { } hair) Assert.Contains(hair, person.Race.HairColors);
                    Assert.Equal(looks.Outfit is null, looks.OutfitMainColor is null);
                    // An outfit that leaves its fabric has one of its fabrics, of the wealth of the household.
                    Assert.Equal(looks.Outfit is { Fabrics.Count: > 0 }, looks.OutfitFabric is not null);
                    if (looks.OutfitFabric is { } fabric)
                    {
                        Assert.Contains(fabric, looks.Outfit!.Fabrics);
                        Assert.True(fabric.WornAt(household.Wealth));
                    }
                })));
    }

    /// <summary>Whether a race ages faster than a human somewhere in its life: it has no age for some human ages.</summary>
    private static bool SkipsHumanAges(Race race) =>
        race.GrownAge < Race.HumanGrownAge || race.Lifespan - race.GrownAge < Race.HumanLifespan - Race.HumanGrownAge;

    /// <summary>
    /// A parent is older than its child, and by the gap in human years. The gap is drawn, and a
    /// race that skips human ages can lose up to three years of it.
    /// </summary>
    private static void OlderByTheGap(Person parent, Person child)
    {
        Assert.True(parent.Age > child.Age);
        var slack = SkipsHumanAges(parent.Race) ? 3 : 0;
        Assert.True(parent.HumanAge - child.HumanAge >= PersonRules.ParentAgeGap - slack);
    }

    [Fact]
    public void Every_person_has_stats_within_their_ranges()
    {
        Assert.All(Kingdoms, kingdom =>
            Assert.All(kingdom.Persons, person =>
            {
                var stats = person.Stats;
                Assert.NotNull(stats);
                Assert.Same(LifeStage.Of(person.HumanAge), stats.LifeStage);
                foreach (var ability in Ability.All)
                {
                    Assert.InRange(stats.Grown(ability), Ability.Lowest, Ability.Highest);
                    // What a person has at its age follows from what it has fully grown.
                    Assert.Equal(StatsRules.AbilityAt(ability, stats.Grown(ability), stats.LifeStage), stats.Of(ability));
                }
                Assert.All(Facet.All, facet => Assert.InRange(stats.Of(facet), Facet.Lowest, Facet.Highest));
                Assert.All(Conviction.All, conviction => Assert.InRange(stats.Of(conviction), Conviction.Lowest, Conviction.Highest));

                Assert.InRange(stats.GrownHeightCm, 60, 260);
                Assert.Equal(StatsRules.HeightAt(stats.GrownHeightCm, person.HumanAge), stats.HeightCm);
                Assert.Equal(StatsRules.WeightAt(stats.GrownWeightKg, stats.GrownHeightCm, person.HumanAge), stats.WeightKg);
                Assert.True(stats.HeightCm <= stats.GrownHeightCm && stats.WeightKg <= stats.GrownWeightKg);
                if (person.HumanAge >= StatsRules.GrownAge)
                    Assert.Equal((stats.GrownHeightCm, stats.GrownWeightKg), (stats.HeightCm, stats.WeightKg));
            }));
    }

    /// <summary>
    /// The stats have streams of their own. A world whose vocations train nothing and whose
    /// persons draw nothing has the same persons, each with the stats its race, its sex and the
    /// faction of its household give.
    /// </summary>
    [Fact]
    public void Without_a_draw_the_stats_are_what_the_lists_and_the_parameters_say()
    {
        var parameters = ParameterSet.Default;
        parameters = parameters with
        {
            People = parameters.People with
            {
                AbilitySpread = 0, FacetSpread = 0, ConvictionSpread = 0, HeightSpread = 0, BuildSpread = 0,
                MainAbilityBonus = 0, SecondaryAbilityBonus = 0,
            },
        };
        var id = new KingdomId(0, 0);
        var plain = World.Create(Seed.DefaultText, parameters).Advance(id, KingdomStage.Peopled);
        var reference = SharedWorld.Advance(id, KingdomStage.Peopled);

        Assert.Equal(reference.Persons.Select(p => (p.Id, p.Name, p.Age, p.Vocation)), plain.Persons.Select(p => (p.Id, p.Name, p.Age, p.Vocation)));
        Assert.All(plain.Households, household =>
        {
            var faction = household.Faction is { } f ? plain.Factions.Single(x => x.Id == f) : null;
            Assert.All(household.Persons, person =>
            {
                var (stats, race) = (person.Stats!, person.Race);
                foreach (var ability in Ability.All)
                    Assert.Equal(
                        7 + race.AbilityLeaning.GetValueOrDefault(ability) + (ability == Ability.Might && person.Sex == Sex.Male ? 1 : 0),
                        stats.Grown(ability));
                foreach (var facet in Facet.All)
                    Assert.Equal(Facet.Middle + race.FacetLeaning.GetValueOrDefault(facet), stats.Of(facet));
                foreach (var conviction in Conviction.All)
                    Assert.Equal(
                        Math.Clamp(
                            race.ConvictionLeaning.GetValueOrDefault(conviction)
                            + (person.Vocation?.ConvictionLeaning.GetValueOrDefault(conviction) ?? 0)
                            + (faction?.Type.Conviction == conviction ? 15 : 0),
                            Conviction.Lowest, Conviction.Highest),
                        stats.Of(conviction));
                Assert.Equal((int)Math.Floor(race.HeightCm * (person.Sex == Sex.Female ? 0.93 : 1) + 0.5), stats.GrownHeightCm);
            });
        });
    }

    [Fact]
    public void A_child_below_the_working_age_has_no_vocation_and_a_servant_serves()
    {
        var workingAge = SharedWorld.Parameters.People.WorkingAge;
        Assert.All(Kingdoms, kingdom =>
            Assert.All(kingdom.Persons, person =>
            {
                if (person.Role == HouseholdRole.Servant) Assert.Same(Vocation.FromId("servant"), person.Vocation);
                // The working age is held on the age that was drawn. A race that skips human
                // ages can have a human age up to three years below it.
                else if (person.Role != HouseholdRole.Head && person.HumanAge < workingAge - (SkipsHumanAges(person.Race) ? 3 : 0))
                    Assert.Null(person.Vocation);
            }));
    }

    [Fact]
    public void The_first_household_of_the_ruling_faction_is_rich()
    {
        Assert.All(Kingdoms, kingdom =>
        {
            var first = kingdom.Households.First(h => h.Faction == kingdom.Ruling!.Id);
            Assert.Same(WealthLevel.Rich, first.Wealth);
            Assert.Same(kingdom.Ruling!.Type == FactionType.Race ? kingdom.Ruling.LeadRace : first.Race, first.Race);
        });
    }
}
