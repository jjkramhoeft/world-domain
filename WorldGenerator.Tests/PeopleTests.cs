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
    [InlineData(0, 0, "D66023F90FD60A2771F7ECF42C31D1D04B20DC9D389F063A57F7ACCD3DB96284")]
    [InlineData(1, 0, "2A888221B437F91DDD9548819622484F10F2C0C5A7C10E187441DD8E3576C082")]
    [InlineData(-2, 3, "53EA17918A1F2B81DDD6348FA77F051B6D7A13CAB429A316BA8CDE8B12CB6827")]
    // The wonder of (−1, 0) favours a race and moves an ability; the one of (0, 1) raises wealth.
    [InlineData(-1, 0, "21B9FC515AAA31678BF2AE37F8952D560D7969BDEE05A9BC12F78B3E2E6170EC")]
    [InlineData(0, 1, "98C7E5A6E52617C1F783D9C113AF2FD6519ECB7076A05F28B794E8C419155BAC")]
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
    public void Only_a_man_who_heads_a_household_has_a_spouse_in_it()
    {
        Assert.All(Kingdoms, kingdom =>
            Assert.All(kingdom.Households, household =>
            {
                var head = household.Persons[0];
                var spouses = household.Persons.Where(p => p.Role == HouseholdRole.Spouse).ToList();
                if (spouses.Count == 0)
                {
                    Assert.Null(head.Spouse);
                    return;
                }
                var wife = Assert.Single(spouses);
                Assert.Same(Sex.Male, head.Sex);
                Assert.Same(Sex.Female, wife.Sex);
                Assert.Equal(wife.Id, head.Spouse);
                Assert.Equal(head.Id, wife.Spouse);
            }));
        // And some men who head a household have a wife in it.
        Assert.Contains(Kingdoms.SelectMany(k => k.Households), h => h.Persons.Any(p => p.Role == HouseholdRole.Spouse));
    }

    [Fact]
    public void A_person_holds_only_a_vocation_its_sex_and_its_age_allow()
    {
        Assert.All(Kingdoms, kingdom =>
            Assert.All(kingdom.Persons, person =>
            {
                if (person.Vocation is not { } vocation) return;
                Assert.True(vocation.Allows(person.Sex, person.HumanAge), $"{person.Sex.Name} of {person.HumanAge} as {vocation.Name}");
                if (vocation == Vocation.Courtesan)
                {
                    Assert.Same(Sex.Female, person.Sex);
                    Assert.InRange(person.HumanAge, 18, 59);
                }
            }));
    }

    /// <summary>
    /// 56 % of the persons are women. Every sex that is drawn is a woman by the female share, and
    /// a married couple, a man and a woman, is made up for by the women who head a household.
    /// </summary>
    [Fact]
    public void Women_are_the_female_share_of_the_persons()
    {
        var persons = Kingdoms.SelectMany(k => k.Persons).ToList();
        Assert.True(persons.Count > 3000);
        var women = (double)persons.Count(p => p.Sex == Sex.Female) / persons.Count;
        Assert.InRange(women, 0.53, 0.59);
        // The sexes that are drawn alone: the children, the siblings and the servants.
        var drawn = persons.Where(p => p.Role.In(HouseholdRole.Child, HouseholdRole.Sibling, HouseholdRole.Servant)).ToList();
        Assert.InRange((double)drawn.Count(p => p.Sex == Sex.Female) / drawn.Count, 0.52, 0.60);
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
