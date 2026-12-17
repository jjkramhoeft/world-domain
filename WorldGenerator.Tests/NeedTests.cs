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
        Assert.Equal(["food", "drink", "rest", "safety", "income", "belonging", "purpose", "love", "shelter", "health", "status"], Need.All.Select(n => n.Id));
        Assert.Equal([Need.Income, Need.Purpose], Need.All.Where(n => n.OfWork));
        Assert.All(Need.All.Where(n => !n.In(Need.Love, Need.Status)), n => Assert.Equal(0, n.FirstAge));
        Assert.Equal((18, 18, 18), (Need.Love.FirstAge, Need.Status.FirstAge, LifeStage.Young.FirstAge));
        Assert.All(Need.All, n => Assert.NotEmpty(n.Description));
    }

    [Fact]
    public void The_urgency_and_the_stress_follow_from_the_weights_and_the_satisfactions()
    {
        // Food 80 and half met, Drink 40 and not met at all, Rest 80 and met; the others the person does not have.
        var needs = new PersonNeeds([80, 40, 80, 0, 0, 0, 0, 0, 0, 0, 0], [50, 0, 100, 0, 0, 0, 0, 0, 0, 0, 0]);
        Assert.Equal((40, 40, 0, 0), (needs.UrgencyOf(Need.Food), needs.UrgencyOf(Need.Drink), needs.UrgencyOf(Need.Rest), needs.UrgencyOf(Need.Safety)));
        // Two are as urgent: the first of the list.
        Assert.Same(Need.Food, needs.MostPressing);
        Assert.Equal(40, needs.Stress, 9);
        Assert.Equal([Need.Food, Need.Drink], needs.From(40));
        Assert.Empty(needs.From(41));
        Assert.False(needs.Has(Need.Safety));
        Assert.DoesNotContain(Need.Safety, needs.From(0));

        var none = new PersonNeeds(new int[11], new int[11]);
        Assert.Equal((null, 0d), (none.MostPressing, none.Stress));
        // Every need met: nothing presses, so there is no most pressing need.
        var content = new PersonNeeds(Enumerable.Repeat(50, 11).ToArray(), Enumerable.Repeat(100, 11).ToArray());
        Assert.Equal((null, 0d), (content.MostPressing, content.Stress));
        Assert.Empty(content.From(1));
        Assert.Throws<ArgumentException>(() => new PersonNeeds(new int[10], new int[11]));
        Assert.Throws<ArgumentException>(() => new PersonNeeds([101, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0], new int[11]));
        Assert.Throws<ArgumentException>(() => new PersonNeeds(new int[11], [-1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]));
    }

    /// <summary>Nobody under 18 in human years has the need Love or Status, whatever the working age or the stats, and a child none of work.</summary>
    [Fact]
    public void A_person_has_the_needs_of_its_age()
    {
        var working = SharedWorld.Parameters.People.WorkingAge;
        var ages = new HashSet<int>();
        foreach (var kingdom in Kingdoms)
            foreach (var (_, person, _, needs) in Everybody(kingdom))
            {
                ages.Add(person.HumanAge);
                if (person.HumanAge < 18) Assert.Equal((0, 0), (needs.WeightOf(Need.Love), needs.WeightOf(Need.Status)));
                if (person.HumanAge < working) Assert.Equal((0, 0), (needs.WeightOf(Need.Income), needs.WeightOf(Need.Purpose)));
                Assert.True(needs.WeightOf(Need.Food) >= 30 && needs.WeightOf(Need.Drink) >= 30);
            }
        Assert.Contains(17, ages);
        Assert.Contains(18, ages);
        Assert.False(Rules.HasAt(Need.Love, 17));
        Assert.True(Rules.HasAt(Need.Love, 18));
        Assert.False(Rules.HasAt(Need.Status, 17));
        Assert.True(Rules.HasAt(Need.Status, 18));
        Assert.True(Rules.HasAt(Need.Shelter, 0) && Rules.HasAt(Need.Health, 0));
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
            var heads = person.Role == HouseholdRole.Head && home.Family >= 2 ? 10 : 0;
            var parents = person.HumanAge < 18 ? 8 * NeedRules.WorkingParents(home, person) : 0;
            var work = person.Vocation is not null ? 35 + 15 * person.Grade!.Index : person.HumanAge < 18 ? 35 : 20;
            Assert.Equal(work + (person.Belief is null ? 0 : 10) + heads + parents, needs.SatisfactionOf(Need.Purpose));

            var cold = Math.Clamp((10 - place.TemperatureC) / 15, 0, 1);
            Assert.Equal(Whole(45 + 30 * cold), needs.WeightOf(Need.Shelter));
            Assert.Equal(new[] { 20, 45, 70, 85, 95 }[home.Wealth.Value] - (person.Role == HouseholdRole.Servant ? 10 : 0), needs.SatisfactionOf(Need.Shelter));
            Assert.Equal(Whole(35 + 30 * Math.Clamp((person.HumanAge - 40) / 30.0, 0, 1)), needs.WeightOf(Need.Health));
            Assert.Equal(Whole(60 + Math.Clamp(3 * (stats.Grown(Ability.Endurance) - 7), -15, 15) - 30 * Math.Clamp((person.HumanAge - 45) / 30.0, 0, 1)
                + 4 * (home.Wealth.Value - 2) + Math.Min(10, 8 * place.Healers) - (NeedRules.WearsDown(person.Vocation) ? 8 : 0)), needs.SatisfactionOf(Need.Health));
            if (person.HumanAge >= 18)
            {
                Assert.Equal(Whole(35 + 0.5 * stats.Of(Conviction.Power) + 0.25 * (stats.Of(Facet.Boldness) - 50)), needs.WeightOf(Need.Status));
                var calling = person.Vocation == Vocation.Noble ? 15 : NeedRules.IsLearned(person.Vocation) ? 8 : NeedRules.IsOutcast(person.Vocation) ? -15 : 0;
                var faction = home.Faction is not { } side ? 0 : side == place.Ruling ? 15 : 5;
                Assert.Equal(Whole(20 + 10 * home.Wealth.Value + (person.Role == HouseholdRole.Head ? 10 : 0) - (person.Role == HouseholdRole.Servant ? 10 : 0)
                    + 5 * (person.Grade?.Index ?? 0) + faction + calling), needs.SatisfactionOf(Need.Status));
                var age = person.HumanAge;
                var byAge = age <= 25 ? 30 + 15 * (age - 18) / 7.0 : age <= 35 ? 45 : age >= 60 ? 20 : 45 - 25 * (age - 35) / 25.0;
                Assert.Equal(Whole(byAge + 0.25 * (stats.Of(Facet.Sociability) - stats.Of(Facet.Decency) + Math.Max(0, stats.Of(Conviction.Family)))), needs.WeightOf(Need.Love));
            }
            // A thief does not fear the thieves, and a place of thirty persons counts as one of a hundred.
            if (person.Vocation.In(Vocation.Thief, Vocation.Bandit))
                Assert.Equal(0, Rules.TermsOf(place, home, person, Need.Safety).Single(t => t.Cause == NeedCause.Outlaws).Value);
            if (needs.MostPressing is { } most) Assert.True(needs.UrgencyOf(most) > 0);
        }
    }

    /// <summary>The weight of Love by the age alone: the most from 25 to 35, less on both sides, and no step.</summary>
    [Fact]
    public void Love_weighs_the_most_from_25_to_35_and_moves_without_a_step()
    {
        var byAge = Enumerable.Range(18, 70).Select(Rules.LoveByAge).ToList();
        Assert.Equal((30, 45, 45, 20, 20), (byAge[0], byAge[25 - 18], byAge[35 - 18], byAge[60 - 18], byAge[^1]));
        Assert.All(Enumerable.Range(25, 11), age => Assert.Equal(byAge.Max(), Rules.LoveByAge(age)));
        Assert.All(byAge.Zip(byAge.Skip(1)), pair => Assert.True(Math.Abs(pair.First - pair.Second) <= 2.2));
    }

    /// <summary>The size of a settlement for Belonging: full from a small to a large community, nothing far outside.</summary>
    [Fact]
    public void A_settlement_of_a_middling_size_gives_the_most_of_belonging()
    {
        Assert.Equal((1, 1, 1), (Rules.CommunityOf(25), Rules.CommunityOf(36), Rules.CommunityOf(50)));
        Assert.Equal((0, 0, 0), (Rules.CommunityOf(0), Rules.CommunityOf(12), Rules.CommunityOf(100)));
        Assert.Equal(0.5, Rules.CommunityOf(18), 1);
        Assert.Equal(0.5, Rules.CommunityOf(71), 1);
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
