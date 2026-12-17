using model;
using WorldGenerator.People;

namespace WorldGenerator.Tests;

/// <summary>
/// The needs (society-generation.md section 13): the list and the numbers of a person without a
/// world, and the needs of every person of three Peopled kingdoms against the rule.
/// </summary>
[Collection(SettledWorld.Collection)]
public class NeedTests(SettledWorld shared)
{
    private World SharedWorld => shared.World;
    private NeedRules Rules => SharedWorld.NeedRules;

    private Kingdom[] Kingdoms =>
        new[] { (0, 0), (1, 0), (-2, 3) }.Select(c => SharedWorld.Advance(new KingdomId(c.Item1, c.Item2), KingdomStage.Peopled)).ToArray();

    private IEnumerable<(Household Household, Person Person, NeedPlace Place, PersonNeeds Needs)> Everybody(Kingdom kingdom)
    {
        var homes = kingdom.Households.ToLookup(h => h.Settlement);
        foreach (var settlement in kingdom.Settlements)
        {
            var place = Rules.PlaceOf(kingdom, settlement);
            foreach (var home in homes[settlement.Id])
                foreach (var person in home.Persons)
                    yield return (home, person, place, Rules.NeedsOf(place, home, person));
        }
    }

    [Fact]
    public void The_list_keeps_its_order_and_love_is_for_the_grown()
    {
        Assert.Equal(["food", "drink", "rest", "safety", "income", "belonging", "purpose", "love"], Need.All.Select(n => n.Id));
        Assert.Equal([Need.Income, Need.Purpose], Need.All.Where(n => n.OfWork));
        Assert.All(Need.All.Where(n => n != Need.Love), n => Assert.Equal(0, n.FirstAge));
        Assert.Equal((18, 18), (Need.Love.FirstAge, LifeStage.Young.FirstAge));
        Assert.All(Need.All, n => Assert.NotEmpty(n.Description));
    }

    [Fact]
    public void The_urgency_and_the_stress_follow_from_the_weights_and_the_satisfactions()
    {
        // Food 80 and half met, Drink 40 and not met at all, Rest 80 and met; the others the person does not have.
        var needs = new PersonNeeds([80, 40, 80, 0, 0, 0, 0, 0], [50, 0, 100, 0, 0, 0, 0, 0]);
        Assert.Equal((40, 40, 0, 0), (needs.UrgencyOf(Need.Food), needs.UrgencyOf(Need.Drink), needs.UrgencyOf(Need.Rest), needs.UrgencyOf(Need.Safety)));
        // Two are as urgent: the first of the list.
        Assert.Same(Need.Food, needs.MostPressing);
        Assert.Equal(40, needs.Stress, 9);
        Assert.Equal([Need.Food, Need.Drink], needs.From(40));
        Assert.Empty(needs.From(41));
        Assert.False(needs.Has(Need.Safety));
        Assert.DoesNotContain(Need.Safety, needs.From(0));

        var none = new PersonNeeds(new int[8], new int[8]);
        Assert.Equal((null, 0d), (none.MostPressing, none.Stress));
        Assert.Throws<ArgumentException>(() => new PersonNeeds(new int[7], new int[8]));
        Assert.Throws<ArgumentException>(() => new PersonNeeds([101, 0, 0, 0, 0, 0, 0, 0], new int[8]));
        Assert.Throws<ArgumentException>(() => new PersonNeeds(new int[8], [-1, 0, 0, 0, 0, 0, 0, 0]));
    }

    /// <summary>Nobody under 18 in human years has the need Love, whatever the working age or the stats, and a child none of work.</summary>
    [Fact]
    public void A_person_has_the_needs_of_its_age()
    {
        var working = SharedWorld.Parameters.People.WorkingAge;
        var ages = new HashSet<int>();
        foreach (var kingdom in Kingdoms)
            foreach (var (_, person, _, needs) in Everybody(kingdom))
            {
                ages.Add(person.HumanAge);
                if (person.HumanAge < 18) Assert.Equal(0, needs.WeightOf(Need.Love));
                if (person.HumanAge < working) Assert.Equal((0, 0), (needs.WeightOf(Need.Income), needs.WeightOf(Need.Purpose)));
                Assert.True(needs.WeightOf(Need.Food) >= 30 && needs.WeightOf(Need.Drink) >= 30);
            }
        Assert.Contains(17, ages);
        Assert.Contains(18, ages);
        Assert.False(Rules.HasAt(Need.Love, 17));
        Assert.True(Rules.HasAt(Need.Love, 18));
        var early = new NeedRules(ParameterSet.Default with { People = new PeopleParameters { WorkingAge = 5 } });
        Assert.True(early.HasAt(Need.Income, 5));
        Assert.False(early.HasAt(Need.Love, 17));
    }

    [Fact]
    public void The_satisfaction_is_the_sum_of_its_terms_and_no_term_gives_more_than_its_best()
    {
        foreach (var (home, person, place, needs) in Kingdoms.SelectMany(Everybody))
        {
            foreach (var need in Need.All)
            {
                var terms = Rules.TermsOf(place, home, person, need);
                Assert.All(terms, t => Assert.True(t.Loss >= -1e-9, $"{person.Id} {need}: {t}"));
                Assert.Equal(Math.Clamp(terms.Sum(t => t.Value), 0, 100), needs.SatisfactionOf(need), 0.5001);
            }
            Assert.InRange(needs.Stress, 0, 100);
        }
    }

    /// <summary>The numbers of the rule on persons it is written out for.</summary>
    [Fact]
    public void The_rule_gives_what_the_document_says()
    {
        foreach (var (home, person, place, needs) in Kingdoms.SelectMany(Everybody))
        {
            var stats = person.Stats!;
            static int Whole(double v) => Math.Clamp((int)Math.Floor(v + 0.5), 0, 100);
            Assert.Equal(Whole(50 - 0.5 * (stats.Of(Facet.Boldness) - 50)), needs.WeightOf(Need.Safety));
            Assert.Equal(Whole(50 + 0.5 * (stats.Of(Facet.Sociability) - 50) + 0.5 * stats.Of(Conviction.Family)), needs.WeightOf(Need.Belonging));
            Assert.Equal(Whole(new[] { 25, 45, 70, 85, 95 }[home.Wealth.Value] + 40 * (place.FoodSupply - 0.5)), needs.SatisfactionOf(Need.Food));
            if (person.HumanAge >= 18) Assert.Equal(person.Spouse is null ? 25 : 80, needs.SatisfactionOf(Need.Love));
            if (person.Vocation is not null) Assert.Equal(35 + 15 * person.Grade!.Index + (person.Belief is null ? 0 : 10), needs.SatisfactionOf(Need.Purpose));
        }
    }

    [Fact]
    public void Want_raises_the_stress_and_ease_above_common_does_not_lower_it_much_further()
    {
        var all = Kingdoms.SelectMany(Everybody).ToList();
        var stress = WealthLevel.All.Select(w => NeedRules.StressOf(all.Where(x => x.Household.Wealth == w).Select(x => (x.Person, x.Needs)))).ToList();
        Assert.True(stress[0] > stress[1] && stress[1] > stress[2] && stress[2] > stress[3] && stress[2] > stress[4], string.Join(", ", stress));
        // A Comfortable and a Rich household are as good as equal: what wealth still buys is little beside family and work.
        Assert.Equal(stress[3], stress[4], 3.0);
        Assert.Equal(0, NeedRules.StressOf(all.Where(x => x.Person.HumanAge < 18).Select(x => (x.Person, x.Needs))));
    }

    [Fact]
    public void An_evicted_kingdom_gives_the_same_needs_and_one_that_is_not_peopled_none()
    {
        var world = World.Create(Seed.DefaultText);
        var id = new KingdomId(0, 0);
        var settled = world.Advance(id, KingdomStage.Settled);
        Assert.Throws<ArgumentException>(() => world.NeedRules.PlaceOf(settled, settled.Capital!));

        List<string> Written(Kingdom kingdom) => kingdom.Persons.Where(p => p.Household.Slot % 20 == 0).Select(p =>
        {
            var needs = world.NeedRules.NeedsOf(kingdom, p);
            return $"{p.Id} {string.Join(",", Need.All.Select(n => $"{needs.WeightOf(n)}/{needs.SatisfactionOf(n)}"))}";
        }).ToList();
        var before = Written(world.Advance(id, KingdomStage.Peopled));
        Assert.NotEmpty(before);
        Assert.True(world.Evict(id));
        Assert.Equal(before, Written(world.Advance(id, KingdomStage.Peopled)));
    }
}
