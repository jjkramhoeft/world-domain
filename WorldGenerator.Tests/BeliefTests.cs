using model;
using WorldGenerator.Names;

namespace WorldGenerator.Tests;

/// <summary>
/// The beliefs (society-generation.md section 11): the list of aspects held to its rules
/// without a world, the beliefs of the squares and their shares without a kingdom at any
/// stage, and who holds a belief in the kingdoms of the settled world.
/// </summary>
[Collection(SettledWorld.Collection)]
public class BeliefTests(SettledWorld shared)
{
    private World SharedWorld => shared.World;

    private Kingdom[] Kingdoms =>
        new[] { (0, 0), (1, 0), (-2, 3), (-1, 0), (0, 1) }
            .Select(c => SharedWorld.Advance(new KingdomId(c.Item1, c.Item2), KingdomStage.Peopled)).ToArray();

    /// <summary>The 72 focuses of the notes the list is built from. Each is the name or a wording of an aspect.</summary>
    private static readonly string[] Focuses =
    [
        "Justice", "Honor", "Courage", "Wisdom", "Knowledge", "Love", "Compassion", "Mercy", "Forgiveness",
        "Patience", "Humility", "Selflessness", "Sacrifice", "Duty", "Loyalty", "Faithfulness", "Obedience",
        "Piety", "Devotion", "Worship", "Prayer", "Meditation", "Contemplation", "Asceticism", "Mysticism",
        "Magic", "Pleasure", "Sensuality", "Wealth", "Fertility", "Procreation", "Family", "Community", "Society",
        "Civilization", "Order", "Time", "Space", "Life", "Death", "Transformation", "Change",
        "Creation", "Nature", "Wilderness", "Animals", "Plants", "the Elements", "Weather", "the Seasons", "the Sun", "the Moon",
        "the Stars", "the Planets", "the Universe", "the Divine", "the Ocean", "the Sky", "the Earth", "the Mountains",
        "the Rivers", "the Forests", "the Deserts", "the Plains", "the Tundra", "the Swamps", "the Caves", "the Volcanoes",
        "the Winds", "the Rain", "the Snow", "the Ice",
    ];

    private static void AssertClean(string text, string where) =>
        Assert.False(BeliefNameGenerator.IsBarred(text), $"{where}: a barred word in \"{text}\"");

    [Fact]
    public void The_list_holds_forty_aspects_and_every_focus_of_the_notes()
    {
        Assert.Equal(40, Aspect.All.Count);
        var words = Aspect.All.SelectMany(a => a.Wordings).ToHashSet(StringComparer.OrdinalIgnoreCase);
        Assert.All(Focuses, focus => Assert.Contains(focus, words));
        // A wording belongs to one aspect only.
        Assert.Equal(Aspect.All.Sum(a => a.Wordings.Count), words.Count);
    }

    [Fact]
    public void Every_aspect_has_its_words_and_its_texts()
    {
        Assert.All(Aspect.All, aspect =>
        {
            // The first wording is the name of the aspect, as it stands after "of".
            Assert.Equal(aspect.Name, aspect.Wordings[0], ignoreCase: true);
            Assert.True(aspect.Wordings.Count >= 3, aspect.Id);
            Assert.True(aspect.Epithets.Count >= 2, aspect.Id);
            Assert.False(string.IsNullOrWhiteSpace(aspect.Symbol), aspect.Id);
            Assert.False(string.IsNullOrWhiteSpace(aspect.Faithful), aspect.Id);
            Assert.StartsWith("the ", aspect.Byname);
            Assert.False(string.IsNullOrWhiteSpace(aspect.Description), aspect.Id);
            Assert.False(string.IsNullOrWhiteSpace(aspect.Lore), aspect.Id);
            Assert.True(aspect.Land.Base > 0, aspect.Id);
            Assert.Contains(aspect.Group.BentWeights, w => w > 0);
        });
        // One thing stands for one aspect.
        Assert.Equal(Aspect.All.Count, Aspect.All.Select(a => a.Symbol).Distinct().Count());
        Assert.Equal(Aspect.All.Count, Aspect.All.Select(a => a.Byname).Distinct().Count());
        Assert.Equal(Aspect.All.Count, Aspect.All.Select(a => a.Faithful).Distinct().Count());
    }

    [Fact]
    public void An_opposite_names_its_aspect_back()
    {
        Assert.All(Aspect.All.Where(a => a.Opposite != null), aspect =>
        {
            Assert.NotSame(aspect, aspect.Opposite);
            Assert.Same(aspect, aspect.Opposite!.Opposite);
        });
        Assert.Equal(22, Aspect.All.Count(a => a.Opposite != null));
    }

    [Fact]
    public void No_word_of_the_lists_belongs_to_a_faith_of_the_real_world()
    {
        foreach (var aspect in Aspect.All)
        {
            foreach (var text in aspect.Wordings.Concat(aspect.Epithets).Concat([aspect.Name, aspect.Symbol, aspect.Faithful, aspect.Byname, aspect.Description, aspect.Lore]))
                AssertClean(text, aspect.Id);
        }
        foreach (var word in BeliefNameGenerator.Words) AssertClean(word, "the name lists");
        foreach (var text in BeliefBent.All.Select(b => b.Description).Concat(HolyPlaceKind.All.Select(k => k.Description)).Concat(TempleKind.All.Select(k => k.Description)))
            AssertClean(text, "the lists");
    }

    private static IEnumerable<Belief> Block(World world, int rings) =>
        from j in Enumerable.Range(-rings, 2 * rings + 1)
        from i in Enumerable.Range(-rings, 2 * rings + 1)
        from belief in world.BeliefRules.BeliefsOf(new GridCoord(i, j))
        select belief;

    [Fact]
    public void A_belief_needs_no_kingdom_at_any_stage()
    {
        var world = World.Create(Seed.DefaultText);

        var beliefs = Block(world, 3).ToArray();
        var here = world.BeliefsIn(new KingdomId(0, 0));

        Assert.NotEmpty(beliefs);
        Assert.NotEmpty(here.Beliefs);
        Assert.Equal(0, world.HeldCount);
        Assert.Equal(KingdomStage.Sited, world.StageOf(new KingdomId(0, 0)));
    }

    [Fact]
    public void The_beliefs_of_a_square_keep_to_the_parameters()
    {
        var world = World.Create(Seed.DefaultText);
        var p = world.Parameters.Planning.Beliefs;

        for (var j = -4; j <= 4; j++)
            for (var i = -4; i <= 4; i++)
            {
                var square = new GridCoord(i, j);
                var beliefs = world.BeliefRules.BeliefsOf(square);
                Assert.InRange(beliefs.Count, 0, p.BeliefsPerSquare.Max);
                Assert.Equal(beliefs.Count, beliefs.Select(b => b.Aspect).Distinct().Count());
                for (var slot = 0; slot < beliefs.Count; slot++)
                {
                    var b = beliefs[slot];
                    Assert.Equal(new BeliefId(square, slot), b.Id);
                    Assert.Same(b, world.BeliefOf(b.Id));
                    Assert.Equal(square, world.BeliefRules.SquareOf(b.Origin.Coord));
                    Assert.InRange(b.Reach, p.MinReach, p.MaxReach);
                    Assert.InRange(b.Strength, p.MinStrength, 1);
                    Assert.True(world.BeliefRules.Allowed(b.Aspect, square));
                    Assert.True(b.Aspect.Group.BentWeights[b.Bent.Index] > 0, $"{b.Id}: {b.Aspect.Id} as a {b.Bent.Id}");
                    // An aspect of a land begins only where its land is.
                    Assert.True(world.BeliefRules.LandOf(b.Origin.Coord).WeightOf(b.Aspect.Land) >= Beliefs.BeliefRules.LandFit, $"{b.Id}: {b.Aspect.Id}");
                }
                Assert.Null(world.BeliefOf(new BeliefId(square, beliefs.Count)));
            }
    }

    [Fact]
    public void Two_beliefs_of_one_aspect_never_meet()
    {
        var world = World.Create(Seed.DefaultText);
        var beliefs = Block(world, 5).ToArray();

        foreach (var group in beliefs.GroupBy(b => b.Aspect))
        {
            var same = group.ToArray();
            for (var a = 0; a < same.Length; a++)
                for (var b = a + 1; b < same.Length; b++)
                    Assert.True(
                        world.BeliefRules.Distance(same[a].Origin.Coord, same[b].Origin.Coord) > same[a].Reach + same[b].Reach,
                        $"{same[a].Id} and {same[b].Id} are both of {group.Key.Id}");
        }
    }

    [Fact]
    public void Every_belief_has_its_names()
    {
        var world = World.Create(Seed.DefaultText);

        Assert.All(Block(world, 5), b =>
        {
            foreach (var name in new[] { b.Name, b.ShortName, b.Faithful, b.Head, b.Epithet, b.Byname, b.Founder, b.HolyPlaceName })
            {
                Assert.False(string.IsNullOrWhiteSpace(name), b.Id.ToString());
                AssertClean(name, b.Id.ToString());
            }
            Assert.InRange(b.Name.Length, 4, BeliefNameGenerator.MaxLength);
            Assert.StartsWith("the ", b.Faithful);
            Assert.StartsWith("the ", b.Head);
            Assert.Equal($"the {b.HolyPlaceKind.Name} of {b.HolyPlaceName}", b.HolyPlace);
            Assert.Same(b.Aspect.HolyPlace, b.HolyPlaceKind);
        });
    }

    [Fact]
    public void Every_kingdom_holds_a_belief_and_its_shares_sum_to_one()
    {
        var world = World.Create(Seed.DefaultText);

        for (var j = -10; j < 10; j++)
            for (var i = -10; i < 10; i++)
            {
                var here = world.BeliefsIn(new KingdomId(i, j));
                Assert.NotEmpty(here.Beliefs);
                Assert.All(here.Beliefs, b => Assert.True(b.Share > 0));
                Assert.Equal(1, here.Beliefs.Sum(b => b.Share) + here.Unbound, 9);
                Assert.Equal(here.Beliefs.OrderByDescending(b => b.Share).Select(b => b.Belief), here.Beliefs.Select(b => b.Belief));
                Assert.Equal(here.Beliefs.Count, here.Beliefs.Select(b => b.Belief.Id).Distinct().Count());
            }
    }

    [Fact]
    public void A_belief_has_a_share_in_its_kingdom_of_origin()
    {
        var world = World.Create(Seed.DefaultText);

        Assert.All(Block(world, 3), b => Assert.Contains(world.BeliefsIn(b.Origin).Beliefs, x => x.Belief == b));
    }

    private static string Shares(World world, KingdomId id) =>
        string.Join(";", world.BeliefsIn(id).Beliefs.Select(b => $"{b.Belief.Id} {b.Belief.Name} {b.Share:R}"));

    [Fact]
    public void The_beliefs_do_not_depend_on_the_order_they_are_asked_for_in()
    {
        var near = new KingdomId(0, 0);
        var far = new KingdomId(17, -9);

        var one = World.Create(Seed.DefaultText);
        var nearFirst = (Shares(one, near), Shares(one, far), BeliefDigest.Squares(one, 2));

        var other = World.Create(Seed.DefaultText);
        var squares = BeliefDigest.Squares(other, 2);
        var farFirst = Shares(other, far);
        other.BeliefRules.ClearCache();

        Assert.Equal(nearFirst, (Shares(other, near), farFirst, squares));
        Assert.Equal(nearFirst.Item3, BeliefDigest.Squares(other, 2));
    }

    /// <summary>The hashes are reference hashes: see <see cref="ReferenceTests"/>. A failure means the beliefs of every world have changed.</summary>
    [Fact]
    public void The_beliefs_of_the_default_seed_are_what_the_reference_holds()
    {
        Assert.Equal("1C49EA82F8C0B3FC2811594B025D619A6FD554C30501B8A844A59FCBB07478F9", BeliefDigest.Hash(BeliefDigest.Squares(World.Create(Seed.DefaultText), 2)));
    }

    [Theory]
    [InlineData(0, 0, "C7C843DB6C186BDD722D87E6C6B10C7BFB4C6A35CF190100987A0667326586F3")]
    [InlineData(1, 0, "A55BAF4B2B00EB236AE776C6EFBD82A136CAB8EE0865F9D2F27FEA700BDFA4E6")]
    [InlineData(-2, 3, "DD1A1B63D0B04F370C7EE6885C3DD301F8E9F8294573312AD78B71ED0C253AF5")]
    public void The_beliefs_of_a_peopled_kingdom_are_what_the_reference_holds(int i, int j, string hash)
    {
        Assert.Equal(hash, BeliefDigest.Hash(SharedWorld, new KingdomId(i, j)));
    }

    [Fact]
    public void A_kingdom_holds_the_beliefs_that_reach_it()
    {
        Assert.All(Kingdoms, kingdom =>
        {
            var here = SharedWorld.BeliefsIn(kingdom.Id);
            Assert.Equal(here.Beliefs.Select(b => (b.Belief.Id, b.Share)), kingdom.Beliefs.Select(b => (b.Belief.Id, b.Share)));
            Assert.Equal(here.Unbound, kingdom.Unbound);
        });
    }

    [Fact]
    public void A_faction_of_the_type_Belief_holds_a_belief_of_its_kingdom_and_no_other_faction_holds_one()
    {
        Assert.All(Kingdoms.SelectMany(k => k.Factions.Select(f => (Kingdom: k, Faction: f))), x =>
        {
            if (x.Faction.Type == FactionType.Belief) Assert.NotNull(x.Kingdom.BeliefOf(x.Faction.Belief));
            else Assert.Null(x.Faction.Belief);
        });
    }

    [Fact]
    public void A_holy_place_stands_in_the_kingdom_its_belief_began_in()
    {
        Assert.All(Kingdoms, kingdom =>
        {
            var began = kingdom.Beliefs.Select(b => b.Belief).Where(b => b.Origin == kingdom.Id).ToArray();
            Assert.All(kingdom.HolyPlaces, place =>
            {
                Assert.Contains(began, b => b.Id == place.Belief);
                if (place.AtWonder) Assert.Equal(kingdom.Wonder!.Hamlet, place.Hamlet);
                else Assert.Contains(kingdom.Settlements, s => !s.IsVillage && s.Hamlet == place.Hamlet);
            });
            if (kingdom.Wonder != null || kingdom.Settlements.Any(s => !s.IsVillage))
                Assert.Equal(began.Length, kingdom.HolyPlaces.Count);
        });
    }

    [Fact]
    public void A_belief_has_its_holy_place_where_it_began()
    {
        // The kingdom the largest belief of the home kingdom began in.
        var belief = SharedWorld.BeliefsIn(new KingdomId(0, 0)).Beliefs[0].Belief;
        var origin = SharedWorld.Advance(belief.Origin, KingdomStage.Housed);

        var place = Assert.Single(origin.HolyPlaces, p => p.Belief == belief.Id);
        var temples = origin.Settlements.SelectMany(s => s.Temples.Select(t => (Settlement: s, Temple: t))).Where(x => x.Temple.HolyPlace).ToArray();
        if (place.AtWonder) Assert.DoesNotContain(temples, x => x.Temple.Belief == belief.Id);
        else
        {
            var holy = Assert.Single(temples, x => x.Temple.Belief == belief.Id);
            Assert.Equal(place.Hamlet, holy.Settlement.Hamlet);
            Assert.Same(TempleKind.Temple, holy.Temple.Kind);
            Assert.Equal(belief.HolyPlace, holy.Temple.Name);
        }
    }

    [Fact]
    public void A_household_and_a_person_hold_one_belief_of_the_kingdom_or_none()
    {
        Assert.All(Kingdoms, kingdom =>
        {
            Assert.All(kingdom.Households, h =>
            {
                if (h.Belief != null) Assert.NotNull(kingdom.BeliefOf(h.Belief));
                // A household of a faction that holds a belief holds it.
                if (h.Faction is { } id && kingdom.Factions.First(f => f.Id == id).Belief is { } own) Assert.Equal(own, h.Belief);
                Assert.Equal(h.Belief, h.Head!.Vocation.In(Vocation.Priest, Vocation.Seer) && h.Belief is null ? null : h.Head.Belief);
            });
            Assert.All(kingdom.Persons, p =>
            {
                if (p.Belief != null) Assert.NotNull(kingdom.BeliefOf(p.Belief));
            });
            Assert.Contains(kingdom.Households, h => h.Belief != null);
            Assert.Contains(kingdom.Households, h => h.Belief == null);
        });
    }

    [Fact]
    public void A_child_holds_the_belief_of_its_household_and_a_priest_always_holds_one()
    {
        var workingAge = SharedWorld.Parameters.People.WorkingAge;
        Assert.All(Kingdoms, kingdom =>
        {
            foreach (var household in kingdom.Households)
                foreach (var person in household.Persons)
                {
                    if (person.Role != HouseholdRole.Servant && person.HumanAge < workingAge) Assert.Equal(household.Belief, person.Belief);
                    if (person.Vocation.In(Vocation.Priest, Vocation.Seer)) Assert.NotNull(person.Belief);
                }
        });
    }

    [Fact]
    public void Temples_and_shrines_stand_in_cities_and_towns_only()
    {
        var p = SharedWorld.Parameters.Planning.Beliefs;
        Assert.All(Kingdoms, kingdom =>
        {
            Assert.All(kingdom.Settlements.Where(s => s.IsVillage), s => Assert.Empty(s.Temples));
            foreach (var settlement in kingdom.Settlements.Where(s => !s.IsVillage))
            {
                var homes = kingdom.Households.Where(h => h.Settlement == settlement.Id).ToArray();
                Assert.Equal(settlement.Temples.Count, settlement.Temples.Select(t => t.Belief).Distinct().Count());
                Assert.All(settlement.Temples, temple =>
                {
                    var belief = kingdom.BeliefOf(temple.Belief);
                    Assert.NotNull(belief);
                    Assert.Equal(homes.Count(h => h.Belief == temple.Belief), temple.Households);
                    Assert.Equal(temple.HolyPlace, kingdom.HolyPlaces.Any(x => !x.AtWonder && x.Belief == temple.Belief && x.Hamlet == settlement.Hamlet));
                    Assert.Equal(temple.HolyPlace ? belief!.HolyPlace : $"the {temple.Kind.Name} of {belief!.Epithet}", temple.Name);
                    if (temple.Kind == TempleKind.Shrine) Assert.InRange(temple.Households, p.ShrineHouseholds, int.MaxValue);
                });
                // Every belief that enough households of the place hold has built there.
                foreach (var group in homes.Where(h => h.Belief != null).GroupBy(h => h.Belief))
                    if (group.Count() >= p.ShrineHouseholds)
                        Assert.Contains(settlement.Temples, t => t.Belief == group.Key);
            }
            Assert.Contains(kingdom.Settlements, s => s.Temples.Count > 0);
        });
    }
}
