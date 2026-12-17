using model;
using WorldGenerator;

namespace Play.Tests;

/// <summary>
/// Talk by topics (docs/plans/first-play.md, "What a person tells is a rule" and "The memory of
/// a person"): who can tell of what, that a person tells one thing at a time until it has no
/// more, what the knowledge gains, and what the memory keeps.
/// </summary>
public sealed class TalkTests(StepWorld shared) : IClassFixture<StepWorld>
{
    private World World => shared.World;
    private Place Capital => Place.Of(World, shared.Capital);

    private Playthrough At(Position at, int hour = 3) =>
        new(FoundationRef.Of(World.Foundation), 1, PlaythroughTests.FullCreation(), at, new Knowledge(), hour: hour);

    private Person Adult(Func<Person, bool>? fits = null) => Capital.Persons.First(p => p.HumanAge >= 20 && (fits?.Invoke(p) ?? true));

    /// <summary>Asks until the person has no more to tell, and gives what it told.</summary>
    private List<Told> AskAll(Playthrough playthrough, PersonId id, Topic topic)
    {
        var told = new List<Told>();
        for (var asked = 0; asked < 40; asked++)
        {
            var one = Talks.Ask(playthrough, World, id, topic);
            if (one.Result != TalkResult.Told) return told;
            told.Add(one);
        }
        throw new InvalidOperationException("The person never came to an end.");
    }

    [Fact]
    public void A_person_tells_of_its_place_one_thing_at_a_time_until_it_has_no_more()
    {
        var (playthrough, person, place) = (At(shared.Capital), Adult(), Capital);
        var settlement = place.Settlement!;
        var standing = place.Kingdom.Households.Where(h => h.Settlement == settlement.Id && (h.Faction is not null || h.Wealth == WealthLevel.Rich))
            .OrderByDescending(h => h.Wealth.Value).ThenBy(h => h.Slot).Take(Rules.HouseholdsOfStandingTold).ToList();
        Assert.NotEmpty(standing);

        var first = Talks.Ask(playthrough, World, person.Id, Topic.ThisPlace);
        Assert.Equal((TalkResult.Told, true, true), (first.Result, first.More, first.Acted));
        Assert.StartsWith($"{settlement.Name} is the capital of {place.Kingdom.Name}, with {settlement.Persons} persons in ", first.Lines[0]);
        Assert.Equal(settlement.Temples.Count > 0 ? 2 : 1, first.Lines.Count);
        // Asking is meeting: the person is seen, and the two are one action. A talk costs no time.
        Assert.Equal(Familiarity.Seen, playthrough.Knowledge.Persons[person.Id].Familiarity);
        Assert.Equal((1, 3), (playthrough.Actions, playthrough.Hour));

        var rest = AskAll(playthrough, person.Id, Topic.ThisPlace);
        Assert.Equal(standing.Count, rest.Count);
        Assert.Equal(1 + standing.Count, playthrough.Actions);
        for (var n = 0; n < standing.Count; n++)
        {
            Assert.StartsWith($"One of the leading households here is the household {standing[n].Surname}: it is {standing[n].Wealth.Name.ToLowerInvariant()}", rest[n].Lines[0]);
            Assert.StartsWith($"Its head is {standing[n].Persons[0].Name}", rest[n].Lines[1]);
            Assert.Equal(n < standing.Count - 1, rest[n].More);
            if (standing[n].Id != person.Household) Assert.Equal(new Learned(Familiarity.HeardOf, 3), playthrough.Knowledge.Households[standing[n].Id]);
            if (standing[n].Persons[0].Id != person.Id) Assert.Equal(Familiarity.HeardOf, playthrough.Knowledge.Persons[standing[n].Persons[0].Id].Familiarity);
        }

        // It has no more: asked again it tells nothing, and that is no action.
        var done = Talks.Ask(playthrough, World, person.Id, Topic.ThisPlace);
        Assert.Equal((TalkResult.NoMore, false, false), (done.Result, done.More, done.Acted));
        Assert.Empty(done.Lines);
        Assert.Equal((1 + standing.Count, 3), (playthrough.Actions, playthrough.Hour));
        Assert.Equal(1 + standing.Count, playthrough.Memories.Of(person.Id)!.ToldOf(Topic.ThisPlace));
    }

    [Fact]
    public void A_child_knows_nothing_of_the_kingdom_and_a_small_child_tells_nothing()
    {
        var playthrough = At(shared.Capital);
        var child = Capital.Persons.First(p => p.HumanAge >= Rules.TalksFromAge && p.HumanAge < Rules.KnowsTheKingdomFromAge);
        var small = Capital.Persons.First(p => p.HumanAge < Rules.TalksFromAge);
        Assert.True(Talks.CanTell(child, Topic.ThisPlace));
        Assert.True(Talks.CanTell(child, Topic.HowYouFare));
        Assert.All(Topic.All.Where(t => t != Topic.ThisPlace && t != Topic.HowYouFare), t => Assert.False(Talks.CanTell(child, t)));
        Assert.All(Topic.All, t => Assert.False(Talks.CanTell(small, t)));

        var asked = Talks.Ask(playthrough, World, child.Id, Topic.TheKingdom);
        Assert.Equal((TalkResult.Unknown, false, true), (asked.Result, asked.More, asked.Acted));
        Assert.Empty(asked.Lines);
        Assert.Equal(1, playthrough.Actions);
        // The memory holds that it was asked. Asked again, nothing changes.
        Assert.True(playthrough.Memories.Of(child.Id)!.Asked(Topic.TheKingdom));
        Assert.False(Talks.Ask(playthrough, World, child.Id, Topic.TheKingdom).Acted);
        Assert.Equal(1, playthrough.Actions);
        // What the child does know, it tells.
        Assert.Equal(TalkResult.Told, Talks.Ask(playthrough, World, child.Id, Topic.ThisPlace).Result);
        Assert.Equal(TalkResult.Unknown, Talks.Ask(playthrough, World, small.Id, Topic.ThisPlace).Result);
    }

    [Fact]
    public void Of_the_kingdom_a_person_tells_who_rules_it_its_capital_and_its_wonder()
    {
        var kingdom = Capital.Kingdom;
        // In the capital, and in a town that is not the capital: there the capital lies somewhere.
        var town = kingdom.Settlements.First(s => !s.Capital);
        var from = new Position(kingdom.Id, town.Hamlet);
        var playthrough = At(from);
        var person = Place.Of(World, from).Persons.First(p => p.HumanAge >= 20);
        var told = AskAll(playthrough, person.Id, Topic.TheKingdom);

        Assert.Equal(kingdom.Wonder is null ? 2 : 3, told.Count);
        Assert.StartsWith($"This is {kingdom.Name}, ruled by the {kingdom.Ruling!.Form.Name.ToLowerInvariant()} of the {kingdom.Ruling.LeadRace.Name}", told[0].Lines[0]);
        Assert.Equal(new Learned(Familiarity.HeardOf, 3), playthrough.Knowledge.Factions[kingdom.Ruling.Id]);
        Assert.StartsWith($"Its capital is {kingdom.Capital!.Name}, to the ", told[1].Lines[0]);
        Assert.Equal(Familiarity.HeardOf, playthrough.Knowledge.Settlements[kingdom.Capital.Id].Familiarity);
        Assert.Equal(Familiarity.HeardOf, playthrough.Knowledge.Hamlets[kingdom.Capital.Hamlet].Familiarity);
        if (kingdom.Wonder is { } wonder)
        {
            Assert.StartsWith($"It holds a wonder, {wonder.Type.Name}, ", told[2].Lines[0]);
            Assert.Contains(new WonderKey(kingdom.Id), playthrough.Knowledge.Wonders.Keys);
            Assert.Contains(wonder.Hamlet, playthrough.Knowledge.Hamlets.Keys);
        }

        var atHome = AskAll(At(shared.Capital), Adult().Id, Topic.TheKingdom);
        Assert.Equal($"{kingdom.Capital.Name} is its capital.", atHome[1].Lines[0]);
    }

    [Fact]
    public void Of_the_roads_a_person_tells_every_route_from_its_settlement_and_where_it_leads()
    {
        var (playthrough, person, kingdom) = (At(shared.Capital), Adult(), Capital.Kingdom);
        var routes = Network.RoutesAt(World, kingdom.Id, shared.Capital.Hamlet);
        Assert.NotEmpty(routes);

        var told = AskAll(playthrough, person.Id, Topic.TheRoads);
        Assert.Equal(routes.Count, told.Count);
        Assert.Equal(routes.Select(RouteKey.Of).ToHashSet(), playthrough.Knowledge.Routes.Keys.ToHashSet());
        for (var n = 0; n < routes.Count; n++)
        {
            var (otherKingdom, otherHamlet) = routes[n].From == shared.Capital.Hamlet ? (routes[n].ToKingdom, routes[n].To) : (routes[n].FromKingdom, routes[n].From);
            var end = World.Find(otherKingdom)!.Settlements.First(s => s.Hamlet == otherHamlet);
            var kind = routes[n].Kind == TravelLink.Road ? "A road" : routes[n].Kind == TravelLink.RiverRoute ? "A river route" : "A sea lane";
            Assert.StartsWith($"{kind} leads to {end.Name}", told[n].Lines[0]);
            Assert.Contains(", to the ", told[n].Lines[0]);
            Assert.Equal(Familiarity.HeardOf, playthrough.Knowledge.Settlements[end.Id].Familiarity);
            Assert.Contains(end.Hamlet, playthrough.Knowledge.Hamlets.Keys);
        }

        // A route between two kingdoms is decided by one of them: a person tells of a route to its settlement that the kingdom across decided.
        var across = KingdomStageRules.Bordering(kingdom.Id).SelectMany(k => World.Advance(k, KingdomStage.Settled).Routes)
            .First(r => r.FromKingdom == kingdom.Id || r.ToKingdom == kingdom.Id);
        var ours = across.FromKingdom == kingdom.Id ? across.From : across.To;
        Assert.DoesNotContain(across, kingdom.Routes);
        Assert.Contains(across, Network.RoutesAt(World, kingdom.Id, ours));
        var border = At(new Position(kingdom.Id, ours));
        AskAll(border, Place.Of(World, border.Position).Persons.First(p => p.HumanAge >= 20).Id, Topic.TheRoads);
        Assert.Contains(RouteKey.Of(across), border.Knowledge.Routes.Keys);
        Assert.Contains(across.FromKingdom == kingdom.Id ? across.ToKingdom : across.FromKingdom, border.Knowledge.Kingdoms.Keys);

        // A village is no end of a route: there a person says so, once.
        var village = kingdom.Settlements.First(s => s.IsVillage && Network.RoutesAt(World, kingdom.Id, s.Hamlet).Count == 0);
        var away = At(new Position(kingdom.Id, village.Hamlet));
        var villager = Place.Of(World, away.Position).Persons.First(p => p.HumanAge >= 20);
        var none = Assert.Single(AskAll(away, villager.Id, Topic.TheRoads));
        Assert.Equal("No road, river route or sea lane starts here.", none.Lines[0]);
        Assert.Empty(away.Knowledge.Routes);
    }

    [Fact]
    public void Only_who_deals_with_far_places_tells_of_the_kingdoms_around()
    {
        var knows = Adult(Rules.KnowsTheKingdomsAround);
        var not = Adult(p => !Rules.KnowsTheKingdomsAround(p));
        Assert.True(Rules.KnowsTheKingdomsAround(Adult(p => p.Vocation == Vocation.Merchant || p.Vocation == Vocation.Official || p.Vocation == Vocation.Noble)));

        var playthrough = At(shared.Capital);
        Assert.Equal(TalkResult.Unknown, Talks.Ask(playthrough, World, not.Id, Topic.TheKingdomsAround).Result);
        Assert.DoesNotContain(playthrough.Knowledge.Kingdoms.Keys, k => k != shared.Kingdom.Id);

        var told = AskAll(playthrough, knows.Id, Topic.TheKingdomsAround);
        Assert.NotEmpty(told);
        Assert.True(told.Count <= 8);
        var around = playthrough.Knowledge.Kingdoms.Keys.Where(k => k != shared.Kingdom.Id).ToList();
        Assert.Equal(told.Count, around.Count);
        Assert.All(around, k => Assert.Contains(k, KingdomStageRules.Bordering(shared.Kingdom.Id)));
        foreach (var (one, id) in told.Zip(around))
        {
            var there = World.Find(id)!;
            Assert.Matches($"^To the [a-z-]+ lies {System.Text.RegularExpressions.Regex.Escape(there.Name!)}\\.$", one.Lines[0]);
            Assert.Equal($"Its capital is {there.Capital!.Name}.", one.Lines[1]);
            Assert.Equal(new Learned(Familiarity.HeardOf, 3), playthrough.Knowledge.Kingdoms[id]);
            Assert.Equal(Familiarity.HeardOf, playthrough.Knowledge.Settlements[there.Capital.Id].Familiarity);
            Assert.Contains(there.Capital.Hamlet, playthrough.Knowledge.Hamlets.Keys);
        }
        // Where a route links the two kingdoms, the person names it, and the player has heard of the route.
        Assert.Equal(told.Count(t => t.Lines.Count == 3), playthrough.Knowledge.Routes.Count);

        // In a world that held nothing the same person tells the same.
        var fresh = WorldGenerator.World.Create(Seed.DefaultText);
        var there2 = new Playthrough(FoundationRef.Of(fresh.Foundation), 1, PlaythroughTests.FullCreation(), shared.Capital, new Knowledge(), hour: 3);
        var again = new List<IReadOnlyList<string>>();
        for (Told one; (one = Talks.Ask(there2, fresh, knows.Id, Topic.TheKingdomsAround)).Result == TalkResult.Told;) again.Add(one.Lines);
        Assert.Equal(told.Select(t => t.Lines), again);
    }

    /// <summary>docs/plans/needs.md: the pressing needs, the most urgent first, each with its reason; Love never, and a child of three needs only.</summary>
    [Fact]
    public void Asked_how_it_fares_a_person_tells_its_pressing_needs_and_never_love()
    {
        var kingdom = Capital.Kingdom;
        var working = World.Parameters.People.WorkingAge;
        int silent = 0, loving = 0, children = 0, destitute = 0;
        foreach (var settlement in kingdom.Settlements.Where(s => s.Capital || s.Rank % 5 == 0))
        {
            var place = World.NeedRules.PlaceOf(kingdom, settlement);
            foreach (var home in kingdom.Households.Where(h => h.Settlement == settlement.Id))
                foreach (var person in home.Persons.Where(p => p.HumanAge >= Rules.TalksFromAge))
                {
                    var needs = World.NeedRules.NeedsOf(place, home, person);
                    var told = Troubles.NeedsToldBy(World, needs, person);
                    var lines = Troubles.Of(World, kingdom, settlement, home, person);
                    Assert.Equal(told.Count, lines.Count);
                    Assert.Equal(lines.Count, lines.Distinct().Count());
                    Assert.DoesNotContain(Need.Love, told);
                    Assert.All(lines, l => Assert.DoesNotMatch("(?i)\\b(love|lover|partner|bed)\\b", l));
                    Assert.Equal(told.OrderByDescending(needs.UrgencyOf), told);
                    Assert.All(told, n => Assert.True(needs.UrgencyOf(n) >= 40));
                    if (needs.UrgencyOf(Need.Love) >= 40) loving++;
                    if (lines.Count == 0) silent++;
                    if (person.HumanAge < working)
                    {
                        children += lines.Count;
                        Assert.All(told, n => Assert.True(Rules.ChildTellsOf(n)));
                        Assert.All(lines, l => Assert.DoesNotContain(":", l));
                    }
                    else Assert.All(lines, l => Assert.Matches("^(My|I|Nobody) .+: .+\\.$", l));
                    // The reason is true of the household: one that says it is poor is poor.
                    foreach (var wealth in WealthLevel.All.Where(w => w != home.Wealth))
                        Assert.All(lines, l => Assert.DoesNotContain($" is {wealth.Name.ToLowerInvariant()}", l));
                    if (place.FoodSupply >= 0.5) Assert.All(lines, l => Assert.DoesNotContain("the land here feeds few", l));
                    if (place.Outlaws == 0 || person.Vocation.In(Vocation.Thief, Vocation.Bandit)) Assert.All(lines, l => Assert.DoesNotContain("outlaws", l));
                    if (person.Spouse is not null) Assert.All(lines, l => Assert.DoesNotMatch("I have no (husband|wife)", l));
                    // The reasons of the needs that were added are true of the person, its household and its place too.
                    var all = string.Join(" ", lines);
                    if (place.Healers > 0) Assert.DoesNotContain("there is no healer here", all);
                    if (person.HumanAge < 45) Assert.DoesNotContain("I am old", all);
                    if (person.Stats!.Grown(Ability.Endurance) >= 7) Assert.DoesNotContain("I was never strong", all);
                    if (!WorldGenerator.People.NeedRules.WearsDown(person.Vocation)) Assert.DoesNotContain("my work wears me down", all);
                    if (!WorldGenerator.People.NeedRules.IsOutcast(person.Vocation)) Assert.DoesNotContain("my trade is looked down on", all);
                    if (person.Role != HouseholdRole.Servant) Assert.DoesNotMatch("I serve|I sleep where", all);
                    if (place.Persons >= 18) Assert.DoesNotContain("few live here", all);
                    if (place.Persons <= 70) Assert.DoesNotContain("the place is too large to know everybody", all);
                    if (place.TemperatureC > 2.5) Assert.DoesNotContain("the winters here are cold", all);
                    if (home.Faction is not null) Assert.DoesNotContain("my house stands with no faction", all);
                    if (home.Faction is null || home.Faction == place.Ruling) Assert.DoesNotContain("my faction does not rule", all);
                    if (person.Father is null || home.Persons[person.Father.Value.Slot].Vocation is not null) Assert.DoesNotMatch("my father (and my mother )?ha(s|ve) no work", all);
                    if (person.Grade == Grade.Master || person.Vocation is null) Assert.DoesNotContain("I am no master of my work", all);
                    if (home.Wealth == WealthLevel.Destitute && person.HumanAge >= working && lines.Count > 0) destitute++;
                }
        }
        Assert.All(new[] { silent, loving, children, destitute }, n => Assert.True(n > 0, $"silent {silent}, loving {loving}, children {children}, destitute {destitute}"));
    }

    [Fact]
    public void How_a_person_fares_is_told_one_need_at_a_time_and_teaches_nothing()
    {
        IReadOnlyList<string> Troubled(Person p) => Troubles.Of(World, Capital.Kingdom, Capital.Settlement!, Capital.Kingdom.Households[p.Household.Slot], p);
        var playthrough = At(shared.Capital);
        var person = Adult(p => Troubled(p).Count >= 2);
        var told = AskAll(playthrough, person.Id, Topic.HowYouFare);
        Assert.Equal(Troubled(person), told.Select(t => Assert.Single(t.Lines)));
        Assert.Equal(told.Count, playthrough.Memories.Of(person.Id)!.ToldOf(Topic.HowYouFare));
        // Only the meeting is learned: the person and its household. A talk costs no time.
        Assert.Equal([person.Id], playthrough.Knowledge.Persons.Keys);
        Assert.Empty(playthrough.Knowledge.Factions);
        Assert.Equal(3, playthrough.Hour);

        var content = Adult(p => Troubled(p).Count == 0);
        Assert.Equal("I have nothing to complain of.", Assert.Single(Assert.Single(AskAll(playthrough, content.Id, Topic.HowYouFare)).Lines));
        var small = Capital.Persons.First(p => p.HumanAge < Rules.TalksFromAge);
        Assert.Equal(TalkResult.Unknown, Talks.Ask(playthrough, World, small.Id, Topic.HowYouFare).Result);
    }

    [Fact]
    public void The_memory_of_a_person_keeps_when_and_where_they_met_and_how_far_it_has_told()
    {
        var (playthrough, person) = (At(shared.Capital, hour: 5), Adult());
        Assert.Null(playthrough.Memories.Of(person.Id));
        Meetings.Meet(playthrough, World, person.Id);
        var memory = playthrough.Memories.Of(person.Id)!;
        Assert.Equal((5, 5, shared.Capital.Hamlet), (memory.First, memory.Last, memory.Where));
        Assert.Empty(memory.Told);

        Talks.Ask(playthrough, World, person.Id, Topic.ThisPlace);
        Talks.Ask(playthrough, World, person.Id, Topic.TheKingdom);
        Talks.Ask(playthrough, World, person.Id, Topic.TheKingdom);
        Assert.Equal((1, 2, false), (memory.ToldOf(Topic.ThisPlace), memory.ToldOf(Topic.TheKingdom), memory.Asked(Topic.TheRoads)));

        // The player walks away and comes back: the last hour moves, the first stays, and the person goes on where it stopped.
        var back = playthrough.Position;
        Steps.Take(playthrough, World, Steps.From(World, back)[0].To.Hamlet);
        Steps.Take(playthrough, World, back.Hamlet);
        var actions = playthrough.Actions;
        Assert.False(Meetings.Meet(playthrough, World, person.Id));
        Assert.Equal((5, playthrough.Hour, actions), (memory.First, memory.Last, playthrough.Actions));
        Assert.True(playthrough.Hour > 5);
        Assert.Single(playthrough.Memories.All);

        // And the save holds it all: loaded, the person tells the next thing, not the first again.
        var loaded = PlaythroughJson.Read(PlaythroughJson.Write(playthrough));
        var kept = loaded.Memories.Of(person.Id)!;
        Assert.Equal((memory.First, memory.Last, memory.Where), (kept.First, kept.Last, kept.Where));
        Assert.Equal(memory.Told, kept.Told);
        Assert.Equal(Talks.Ask(playthrough, World, person.Id, Topic.ThisPlace).Lines, Talks.Ask(loaded, World, person.Id, Topic.ThisPlace).Lines);
    }

    [Fact]
    public void Nobody_is_asked_who_does_not_live_where_the_player_is()
    {
        var kingdom = World.Advance(shared.Kingdom.Id, KingdomStage.Peopled);
        var elsewhere = kingdom.Households.First(h => h.Settlement != kingdom.Capital!.Id).Persons[0];
        var playthrough = At(shared.Capital);
        Assert.Throws<InvalidOperationException>(() => Talks.Ask(playthrough, World, elsewhere.Id, Topic.ThisPlace));
        Assert.Empty(playthrough.Memories.All);
        Assert.Equal(0, playthrough.Actions);
    }

    [Fact]
    public void The_topics_have_ids_of_their_own()
    {
        Assert.Equal(Topic.All.Count, Topic.All.Select(t => t.Id).Distinct().Count());
        Assert.All(Topic.All, t => Assert.Same(t, Topic.FromId(t.Id)));
        Assert.Null(Topic.FromId("the weather"));
    }
}
