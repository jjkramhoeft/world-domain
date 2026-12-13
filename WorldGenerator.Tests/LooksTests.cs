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

    /// <summary>An outfit that leaves its fabric to the person holds the mark of it, and no other outfit does (section 9.4).</summary>
    [Fact]
    public void An_outfit_holds_the_mark_of_the_fabric_when_it_lists_fabrics() =>
        Assert.All(Outfit.All, outfit =>
            Assert.Equal(outfit.Fabrics.Count > 0, outfit.Description.Contains(Outfit.FabricMark, StringComparison.Ordinal)));

    [Fact]
    public void An_outfit_that_lists_fabrics_has_one_for_each_wealth_it_is_worn_at() =>
        Assert.All(Outfit.All.Where(o => o.Fabrics.Count > 0), outfit =>
            Assert.All(WealthLevel.All.Where(w => outfit.WornBy.LowestWealth.Value <= w.Value && w.Value <= outfit.WornBy.HighestWealth.Value),
                wealth => Assert.True(outfit.FabricsAt(wealth).Count > 0, $"{outfit.Id} at {wealth.Id}")));

    /// <summary>
    /// The outfits written for the child under 5 name their cloth, so that they are the same in
    /// every house. The dress of a race that is worn from birth can leave its fabric.
    /// </summary>
    [Fact]
    public void An_outfit_of_the_child_under_5_leaves_no_fabric()
    {
        var young = Outfit.All.Where(o => o.WornBy.HighestAge < 5).ToList();
        Assert.Equal(2, young.Count);
        Assert.All(young, o => Assert.True(o.Fabrics.Count == 0, o.Id));
    }

    [Fact]
    public void No_fabric_runs_its_wealth_backwards() =>
        Assert.All(Fabric.All, fabric => Assert.True(fabric.LowestWealth.Value <= fabric.HighestWealth.Value, fabric.Id));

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
