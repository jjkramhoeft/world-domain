using model;
using WorldGenerator.People;

namespace WorldGenerator.Tests;

/// <summary>
/// The lists of hairstyles, outfits and accessories against the rules they keep
/// (society-generation.md sections 9.3 to 9.6): who has something to wear, and what a child
/// does not wear.
/// </summary>
public class LooksTests
{
    /// <summary>The oldest age the lists are checked at.</summary>
    private const int OldestAge = 100;

    /// <summary>Every wearer without a vocation: each race, sex, wealth and age, married or not.</summary>
    private static IEnumerable<Wearer> Wearers() =>
        from race in Race.All
        from sex in Sex.All
        from wealth in WealthLevel.All
        from age in Enumerable.Range(0, OldestAge + 1)
        from married in new[] { false, true }
        select new Wearer(race, sex, age, wealth, married, null);

    [Fact]
    public void Every_race_has_a_hairstyle_for_each_sex_at_each_wealth_and_every_age() =>
        Assert.All(Wearers(), wearer => Assert.NotEmpty(LooksRules.HairstylesOf(wearer)));

    [Fact]
    public void Every_race_has_an_outfit_for_each_sex_at_each_wealth_and_every_age() =>
        Assert.All(Wearers(), wearer => Assert.NotEmpty(LooksRules.OutfitsOf(wearer)));

    /// <summary>A beard is part of a hairstyle (section 9.6), so the description is what tells it.</summary>
    [Fact]
    public void Nobody_under_18_wears_a_beard()
    {
        var bearded = Hairstyle.All
            .Where(h => h.Description.Contains("beard", StringComparison.OrdinalIgnoreCase)
                && !h.Description.Contains("beardless", StringComparison.OrdinalIgnoreCase))
            .ToList();

        Assert.Equal(4, bearded.Count);
        Assert.All(bearded, h => Assert.True(h.WornBy.LowestAge >= 18, h.Id));
    }

    [Fact]
    public void A_child_that_cannot_walk_wears_no_accessory() =>
        Assert.All(Wearers().Where(w => w.Age < 2 && !w.Married), wearer => Assert.Empty(LooksRules.AccessoriesOf(wearer)));

    /// <summary>The baby and the small child are dressed alike in every house: nothing they wear asks for a wealth.</summary>
    [Fact]
    public void A_child_under_5_wears_the_same_whatever_the_house() =>
        Assert.All(Wearers().Where(w => w.Age < 5 && !w.Married), wearer =>
        {
            static bool AnyWealth(WornBy wornBy) => wornBy.LowestWealth == WealthLevel.Destitute && wornBy.HighestWealth == WealthLevel.Rich;
            Assert.All(LooksRules.HairstylesOf(wearer), h => Assert.True(AnyWealth(h.WornBy), h.Id));
            Assert.All(LooksRules.OutfitsOf(wearer), o => Assert.True(AnyWealth(o.WornBy), o.Id));
        });
}
