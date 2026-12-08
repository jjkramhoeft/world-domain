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

    /// <summary>The hashes are those of the generator of the gameworld repo: see <see cref="ReferenceTests"/>.</summary>
    [Theory]
    [InlineData(0, 0, "A8077F9D2F35C1F0C3DD2A3E23BF752D9BB5D995C6F46FD53A1A67F82A41AAB9")]
    [InlineData(1, 0, "2CB9B6DF21767BDA72121CB438B78602848B66CF572A160436E912F9581E0BFF")]
    [InlineData(-2, 3, "F317176F11B8ECFC059B36DDDBBB0E3CFD8FF829DCCE1EFE2ECD69AE1A218E4F")]
    public void A_peopled_kingdom_is_what_the_gameworld_generator_made(int i, int j, string hash)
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
            Assert.Equal(kingdom.Population!.Total - kingdom.RuralPersons, kingdom.Persons.Count());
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
                Assert.Single(household.Persons, p => p.Role == HouseholdRole.Head);
                Assert.Equal(household.ServantCount, household.Persons.Count(p => p.Role == HouseholdRole.Servant));

                foreach (var person in household.Persons)
                {
                    Assert.Equal(household.Id, person.Household);
                    Assert.False(string.IsNullOrWhiteSpace(person.GivenName));
                    Assert.InRange(person.Age, 0, PersonRules.MaxAge);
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
                        Assert.True(Of(father).Age - person.Age >= PersonRules.ParentAgeGap);
                    }
                    if (person.Mother is { } mother)
                    {
                        Assert.Same(Sex.Female, Of(mother).Sex);
                        Assert.True(Of(mother).Age - person.Age >= PersonRules.ParentAgeGap);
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
                    // The colours are colours of the race, and an outfit has its two colours.
                    if (looks.SkinColor is { } skin) Assert.Contains(skin, person.Race.SkinColours);
                    if (looks.EyeColor is { } eyes) Assert.Contains(eyes, person.Race.EyeColours);
                    if (looks.NaturalHairColor is { } hair) Assert.Contains(hair, person.Race.HairColours);
                    Assert.Equal(looks.Outfit is null, looks.OutfitMainColor is null);
                })));
    }

    [Fact]
    public void A_child_below_the_working_age_has_no_vocation_and_a_servant_serves()
    {
        var workingAge = SharedWorld.Parameters.People.WorkingAge;
        Assert.All(Kingdoms, kingdom =>
            Assert.All(kingdom.Persons, person =>
            {
                if (person.Role == HouseholdRole.Servant) Assert.Same(Vocation.FromId("servant"), person.Vocation);
                else if (person.Role != HouseholdRole.Head && person.Age < workingAge) Assert.Null(person.Vocation);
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
