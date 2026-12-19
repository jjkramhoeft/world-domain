using model;
using WorldGenerator;

namespace Play.Tests;

/// <summary>
/// Talk by topics (docs/plans/first-play.md, "What a person tells is a rule" and "The memory of
/// a person", and docs/plans/talk-rework.md): which topics a person offers and when they open,
/// what it thinks of the player, how much it tells, that it tells one thing at a time until it
/// has no more, what the knowledge gains, and what the memory keeps.
/// </summary>
public sealed class TalkTests(StepWorld shared) : IClassFixture<StepWorld>
{
    private World World => shared.World;
    private Place Capital => Place.Of(World, shared.Capital);
    private static readonly Creation Hero = PlaythroughTests.FullCreation();

    private Playthrough At(Position at, int hour = 3) =>
        new(FoundationRef.Of(World.Foundation), 1, Hero, at, new Knowledge(), hour: hour);

    private Household HomeOf(Person person) => World.Advance(person.Id.Kingdom, KingdomStage.Peopled).Households[person.Household.Slot];

    private int FirstView(Person person, Creation? creation = null) =>
        Regards.FirstOf(creation ?? Hero, World.Advance(person.Id.Kingdom, KingdomStage.Peopled), HomeOf(person), person);

    /// <summary>Whether a person talks of a topic to the player of the tests once it has introduced itself.</summary>
    private bool Willing(Person person, Topic topic) =>
        Talks.Offers(person, topic)
        && FirstView(person) + Rules.IntroductionGain >= Regard.From(Rules.RegardFor(topic, person.HumanAge < World.Parameters.People.WorkingAge));

    /// <summary>A grown person of a place that talks of a topic, at a detail where one is named.</summary>
    private Person Adult(Topic topic, Detail? detail = null, Func<Person, bool>? fits = null, Position? at = null) =>
        Place.Of(World, at ?? shared.Capital).Persons.First(p => p.HumanAge >= 20 && Willing(p, topic)
            && (detail is null || Talks.DetailOf(p, topic) == detail) && (fits?.Invoke(p) ?? true));

    /// <summary>The person introduces itself: the first thing of every talk.</summary>
    private Told Introduce(Playthrough playthrough, Person person, World? world = null)
    {
        var told = Talks.Ask(playthrough, world ?? World, person.Id, Topic.Introduction);
        Assert.Equal(TalkResult.Told, told.Result);
        return told;
    }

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

    private OfferState? StateOf(Playthrough playthrough, Person person, Topic topic) =>
        Talks.Offered(playthrough, World, person).FirstOrDefault(o => o.Topic == topic)?.State;

    private static string Article(string word) => "aeiou".Contains(char.ToLowerInvariant(word[0])) ? "an" : "a";

    /// <summary>How long a person says it has done its work, by the rule written out again: from the working age or the first age of the vocation, in the years of its race.</summary>
    private string YearsOf(Person person)
    {
        var began = Math.Max(World.Parameters.People.WorkingAge, person.Vocation!.FromAge);
        var human = Math.Max(0, person.HumanAge - began);
        var years = Math.Max(0, person.Age - person.Race.FirstAgeOf(person.HumanAge - human));
        return human < Rules.NewToWorkUnderYears || years < 1 ? "I took up this work only this year."
            : years == 1 ? "I have done this work for a year." : $"I have done this work for {years} years.";
    }

    /// <summary>What a person says its work is, by its grade from plain up.</summary>
    private static string WorkOf(Person person, Detail detail)
    {
        var name = person.Vocation!.Name.ToLowerInvariant();
        return detail >= Detail.Plain && person.Grade == Grade.Master ? $"I am a master {name}."
            : detail >= Detail.Plain && person.Grade == Grade.Apprentice ? $"I am learning to be {Article(name)} {name}."
            : $"I am {Article(name)} {name}.";
    }

    private static string Listed(IEnumerable<string> names)
    {
        var all = names.ToList();
        return all.Count <= 1 ? string.Concat(all) : $"{string.Join(", ", all.Take(all.Count - 1))} and {all[^1]}";
    }

    [Fact]
    public void A_person_introduces_itself_first_and_the_other_topics_open_with_it()
    {
        var (playthrough, person) = (At(shared.Capital), Adult(Topic.TheKingdom, Detail.Plain, p => p.Role == HouseholdRole.Spouse && p.Vocation is not null && Talks.DetailOf(p, Topic.Introduction) == Detail.Plain));
        var before = Talks.Offered(playthrough, World, person);
        Assert.Equal(Topic.Introduction, before[0].Topic);
        Assert.True(before[0].Open);
        Assert.All(before.Skip(1), o => Assert.Equal(OfferState.NotIntroduced, o.State));
        Assert.Equal(Topic.Shown.Where(t => Talks.Offers(person, t)), before.Select(o => o.Topic));

        // A topic that is not open is refused: the person is met by the asking, and nothing else changes.
        var refused = Talks.Ask(playthrough, World, person.Id, Topic.TheKingdom);
        Assert.Equal((TalkResult.Refused, false, true), (refused.Result, refused.More, refused.Acted));
        Assert.Empty(refused.Lines);
        Assert.Equal(1, playthrough.Actions);
        Assert.False(playthrough.Memories.Of(person.Id)!.Asked(Topic.TheKingdom));
        Assert.Empty(playthrough.Knowledge.Factions);
        Assert.False(Talks.Ask(playthrough, World, person.Id, Topic.TheKingdom).Acted);
        Assert.Equal(1, playthrough.Actions);

        // It says who it is: its name, what it is in its household, by its head, and its work.
        var head = HomeOf(person).Persons[0];
        var told = Introduce(playthrough, person);
        Assert.Equal($"I am {person.Name}.", told.Lines[0]);
        Assert.Equal($"I am the {(person.Sex == Sex.Male ? "husband" : "wife")} of {head.Name}.", told.Lines[1]);
        // Its work without its grade, and a hidden trade by its cover.
        var called = Covers.Of(person.Vocation)?.Name ?? person.Vocation!.Name.ToLowerInvariant();
        Assert.Equal($"I am {Article(called)} {called}.", told.Lines[2]);
        Assert.Equal(3, told.Lines.Count);
        Assert.False(told.More);
        Assert.Equal(Familiarity.HeardOf, playthrough.Knowledge.Persons[head.Id].Familiarity);
        Assert.Equal((2, 3), (playthrough.Actions, playthrough.Memories.Of(person.Id)!.Introduced));
        Assert.Equal(TalkResult.NoMore, Talks.Ask(playthrough, World, person.Id, Topic.Introduction).Result);

        Assert.Equal(OfferState.Open, StateOf(playthrough, person, Topic.TheKingdom));
        Assert.Equal(TalkResult.Told, Talks.Ask(playthrough, World, person.Id, Topic.TheKingdom).Result);

        // In full a person names the faction of its household too, and somebody brief only its name.
        var ofFaction = Adult(Topic.Introduction, Detail.Full, p => HomeOf(p).Faction is not null);
        var full = At(shared.Capital);
        Assert.StartsWith("My household belongs to the ", Introduce(full, ofFaction).Lines[^1]);
        Assert.Contains(HomeOf(ofFaction).Faction!.Value, full.Knowledge.Factions.Keys);
        var child = Capital.Persons.First(p => p.HumanAge is >= Rules.TalksFromAge and < Rules.SpeaksBrieflyUnderAge);
        Assert.Equal([$"I am {child.Name}."], Introduce(At(shared.Capital), child).Lines);
    }

    [Fact]
    public void The_topics_a_person_offers_follow_its_age_and_its_vocation()
    {
        var playthrough = At(shared.Capital);
        var (babies, children, sellers) = (0, 0, 0);
        foreach (var person in Capital.Persons)
        {
            var offered = Talks.Offered(playthrough, World, person).Select(o => o.Topic).ToList();
            if (person.HumanAge < Rules.TalksFromAge)
            {
                // Nobody talks to a baby.
                Assert.Empty(offered);
                Assert.All(Topic.All, t => Assert.False(Talks.CanTell(person, t)));
                babies++;
                continue;
            }
            Assert.Contains(Topic.Introduction, offered);
            Assert.Contains(Topic.ThisPlace, offered);
            Assert.Contains(Topic.Needs, offered);
            Assert.Equal(person.HumanAge >= Rules.KnowsTheKingdomFromAge, offered.Contains(Topic.TheKingdom));
            Assert.Equal(person.HumanAge >= Rules.KnowsTheKingdomFromAge, offered.Contains(Topic.TheRoads));
            Assert.Equal(person.HumanAge >= Rules.KnowsTheKingdomFromAge, offered.Contains(Topic.TheKingdomsAround));
            Assert.Equal(person.Vocation is not null, offered.Contains(Topic.Vocation));
            var sells = person.Vocation is { } work && person.Grade != Grade.Apprentice
                && (work.Sector == VocationSector.Craft || work.Sector == VocationSector.Processing || work.In(Vocation.Merchant, Vocation.Shopkeeper, Vocation.Innkeeper));
            Assert.Equal(sells, offered.Contains(Topic.Business));
            if (person.HumanAge < Rules.KnowsTheKingdomFromAge) children++;
            if (sells) sellers++;
        }
        Assert.True(babies > 0 && children > 0 && sellers > 0, $"babies {babies}, children {children}, sellers {sellers}");

        // A small child is met, and refuses whatever it is asked.
        var small = Capital.Persons.First(p => p.HumanAge < Rules.TalksFromAge);
        Assert.Equal(TalkResult.Refused, Talks.Ask(playthrough, World, small.Id, Topic.Introduction).Result);
        Assert.Equal(Familiarity.Seen, playthrough.Knowledge.Persons[small.Id].Familiarity);
        // A child tells of its place, briefly, and nothing of the kingdom.
        var child = Capital.Persons.First(p => p.HumanAge >= Rules.TalksFromAge && p.HumanAge < Rules.KnowsTheKingdomFromAge && Willing(p, Topic.ThisPlace));
        Introduce(playthrough, child);
        Assert.Equal([$"This is {Capital.Settlement!.Name}."], Talks.Ask(playthrough, World, child.Id, Topic.ThisPlace).Lines);
        Assert.Equal(TalkResult.Refused, Talks.Ask(playthrough, World, child.Id, Topic.TheKingdom).Result);
    }

    [Fact]
    public void What_a_person_thinks_of_the_player_follows_the_rule_and_what_play_gains()
    {
        var kingdom = Capital.Kingdom;
        var levels = new HashSet<RegardLevel>();
        foreach (var person in Capital.Persons.Where(p => p.HumanAge >= Rules.TalksFromAge))
        {
            var (home, first) = (HomeOf(person), FirstView(person));
            levels.Add(Regard.LevelOf(first));
            // One more of its own race, of its own trade, and its own kin where the story of the player lets that be known.
            var other = Race.All.First(r => r != person.Race);
            int With(Player player, Sheet? sheet = null, HouseholdId? at = null, Story? story = null) => FirstView(person,
                Hero with { Player = player, Sheet = sheet ?? Hero.Sheet, Home = at ?? Hero.Home, Story = story ?? Hero.Story });
            Assert.Equal(Rules.SameRaceRegard, With(Hero.Player with { Race = person.Race }) - With(Hero.Player with { Race = other }));
            if (person.Vocation is { } work)
                Assert.Equal(Rules.SameVocationRegard, With(Hero.Player, Hero.Sheet with { Vocation = work, SecondVocation = null })
                    - With(Hero.Player, Hero.Sheet with { Vocation = null, SecondVocation = null }));
            Assert.Equal(Rules.SameHouseholdRegard, With(Hero.Player, at: home.Id) - first);
            Assert.Equal(0, With(Hero.Player, at: home.Id, story: Hero.Story with { SurnameKnown = false }) - first);
            var neighbour = kingdom.Households.First(h => h.Settlement == home.Settlement && h.Id != home.Id);
            Assert.Equal(Rules.SameSettlementRegard, With(Hero.Player, at: neighbour.Id, story: Hero.Story with { HometownKnown = true }) - first);
            // A poorer player is thought less of than a richer one.
            Assert.True(With(Hero.Player with { Wealth = WealthLevel.Destitute }) <= With(Hero.Player with { Wealth = WealthLevel.Rich }));
            Assert.InRange(first, Regard.Lowest, Regard.Highest);
        }
        Assert.Contains(RegardLevel.Neutral, levels);
        Assert.True(levels.Count >= 2);

        // What play gains: the introduction, asking of its work, and every later day, up to a limit.
        var hamlet = shared.Capital.Hamlet;
        Assert.Equal(0, Regards.GainedOf(null));
        Assert.Equal(0, Regards.GainedOf(new Memory(0, 80, hamlet, visits: 4)));
        Assert.Equal(Rules.IntroductionGain, Regards.GainedOf(new Memory(0, 0, hamlet, introduced: 0)));
        Assert.Equal(Rules.IntroductionGain + Rules.ReturnGain, Regards.GainedOf(new Memory(0, 30, hamlet, introduced: 0, visits: 2)));
        Assert.Equal(Rules.IntroductionGain + Rules.MostReturnGain, Regards.GainedOf(new Memory(0, 900, hamlet, introduced: 0, visits: 30)));
        Assert.Equal(Rules.IntroductionGain + Rules.VocationGain,
            Regards.GainedOf(new Memory(0, 0, hamlet, new Dictionary<string, int> { [Topic.Vocation.Id] = 1 }, introduced: 0)));

        // And the levels are read off the number.
        Assert.Equal(RegardLevel.Hostile, new Regard(Rules.WaryFrom - 1).Level);
        Assert.Equal(RegardLevel.Wary, new Regard(Rules.WaryFrom).Level);
        Assert.Equal(RegardLevel.Neutral, new Regard(Rules.NeutralFrom).Level);
        Assert.Equal(RegardLevel.Friendly, new Regard(Rules.FriendlyFrom).Level);
        Assert.Equal(RegardLevel.Trusting, new Regard(Rules.TrustingFrom).Level);
        Assert.All(Enum.GetValues<RegardLevel>(), l => Assert.Equal(l, new Regard(Regard.From(l)).Level));
    }

    [Fact]
    public void A_person_tells_what_troubles_it_only_to_somebody_it_likes()
    {
        // A grown person that is neither warm nor cold to the player at first, and friendly once the player has come back often enough.
        var person = Capital.Persons.First(p => p.HumanAge >= 20 && p.Vocation is not null
            && FirstView(p) + Rules.IntroductionGain >= Rules.NeutralFrom
            && FirstView(p) + Rules.IntroductionGain + Rules.VocationGain < Rules.FriendlyFrom
            && FirstView(p) + Rules.IntroductionGain + Rules.VocationGain + Rules.MostReturnGain >= Rules.FriendlyFrom);
        var playthrough = At(shared.Capital);
        Introduce(playthrough, person);
        Assert.Equal(OfferState.Regard, StateOf(playthrough, person, Topic.Needs));
        Assert.Equal(TalkResult.Refused, Talks.Ask(playthrough, World, person.Id, Topic.Needs).Result);
        Assert.False(playthrough.Memories.Of(person.Id)!.Asked(Topic.Needs));

        // Asked of its work it thinks a little better of the player, and still not well enough.
        var before = Regards.Of(playthrough, Capital.Kingdom, HomeOf(person), person).Value;
        Assert.Equal(TalkResult.Told, Talks.Ask(playthrough, World, person.Id, Topic.Vocation).Result);
        Assert.Equal(before + Rules.VocationGain, Regards.Of(playthrough, Capital.Kingdom, HomeOf(person), person).Value);
        Assert.Equal(OfferState.Regard, StateOf(playthrough, person, Topic.Needs));

        // The player has come back on three later days: the topic opens.
        var memory = playthrough.Memories.Of(person.Id)!;
        var later = new Playthrough(playthrough.Foundation, 1, Hero, shared.Capital, playthrough.Knowledge, hour: 3 + 3 * Clock.HoursADay, memories: playthrough.Memories);
        playthrough.Memories.Put(person.Id, new Memory(memory.First, 3 + 3 * Clock.HoursADay, memory.Where, memory.Told, memory.Introduced, visits: 4, lastDay: 4));
        Assert.Equal(OfferState.Open, StateOf(later, person, Topic.Needs));
        Assert.NotEqual(TalkResult.Refused, Talks.Ask(later, World, person.Id, Topic.Needs).Result);
        // A meeting on the same day is no visit more, and one on the next day is.
        Assert.Equal((4, 4), (later.Memories.Of(person.Id)!.Visits, later.Memories.Of(person.Id)!.LastDay));
        var next = new Playthrough(playthrough.Foundation, 1, Hero, shared.Capital, playthrough.Knowledge, hour: 3 + 4 * Clock.HoursADay, memories: playthrough.Memories);
        Meetings.Meet(next, World, person.Id);
        Meetings.Meet(next, World, person.Id);
        Assert.Equal((5, 5), (next.Memories.Of(person.Id)!.Visits, next.Memories.Of(person.Id)!.LastDay));

        // A child is not that careful.
        var child = Capital.Persons.First(p => p.HumanAge >= Rules.TalksFromAge && p.HumanAge < World.Parameters.People.WorkingAge
            && Regard.LevelOf(FirstView(p) + Rules.IntroductionGain) == RegardLevel.Neutral);
        Introduce(playthrough, child);
        Assert.Equal(OfferState.Open, StateOf(playthrough, child, Topic.Needs));
    }

    [Fact]
    public void How_much_a_person_tells_follows_its_age_its_wits_and_its_vocation()
    {
        var seen = new Dictionary<Detail, int> { [Detail.Brief] = 0, [Detail.Plain] = 0, [Detail.Full] = 0 };
        foreach (var person in Capital.Persons.Where(p => p.HumanAge >= Rules.TalksFromAge))
            foreach (var topic in Topic.All)
            {
                var detail = Talks.DetailOf(person, topic);
                seen[detail]++;
                var wits = person.Stats!.Of(Ability.Wits);
                if (person.HumanAge < Rules.SpeaksBrieflyUnderAge) Assert.Equal(Detail.Brief, detail);
                if (person.HumanAge < Rules.SpeaksInFullFromAge) Assert.NotEqual(Detail.Full, detail);
                if (person.HumanAge < Rules.SpeaksInFullFromAge) continue;
                var ofWork = topic == Topic.Vocation || topic == Topic.Business;
                var level = 2 + (wits >= Rules.SharpWits ? 1 : wits <= Rules.DullWits ? -1 : 0) + (Rules.KnowsWell(person.Vocation, topic) ? 1 : 0)
                    + (!ofWork ? 0 : person.Grade == Grade.Master ? 1 : person.Grade == Grade.Apprentice ? -1 : 0);
                Assert.Equal((Detail)Math.Clamp(level, 1, 3), detail);
            }
        Assert.All(seen, s => Assert.True(s.Value > 0, $"Nobody tells {s.Key}."));
        Assert.True(Rules.KnowsWell(Vocation.Innkeeper, Topic.ThisPlace) && Rules.KnowsWell(Vocation.Carter, Topic.TheRoads) && !Rules.KnowsWell(Vocation.Farmer, Topic.TheKingdom));

        // What somebody brief teaches of the place is part of what somebody tells in full, and less.
        var (brief, full) = (At(shared.Capital), At(shared.Capital));
        var (terse, wordy) = (Adult(Topic.ThisPlace, Detail.Brief), Adult(Topic.ThisPlace, Detail.Full));
        Introduce(brief, terse);
        Introduce(full, wordy);
        var (few, many) = (AskAll(brief, terse.Id, Topic.ThisPlace), AskAll(full, wordy.Id, Topic.ThisPlace));
        Assert.Equal(1 + Rules.HouseholdsOfStandingAt(Detail.Brief), few.Count);
        Assert.True(few.Count < many.Count);
        Assert.All(few, t => Assert.Single(t.Lines));
        Assert.Equal($"This is {Capital.Settlement!.Name}.", few[0].Lines[0]);
        Assert.Subset(full.Knowledge.Households.Keys.Append(terse.Household).ToHashSet(), brief.Knowledge.Households.Keys.ToHashSet());
        Assert.True(brief.Knowledge.Households.Count < full.Knowledge.Households.Count);
    }

    [Fact]
    public void Of_its_work_a_person_tells_what_it_is_its_tools_and_the_land()
    {
        var playthrough = At(shared.Capital);
        // A head whose household the land made richer or poorer: it holds the vocation the fortune is of.
        var person = Adult(Topic.Vocation, Detail.Full, p => p.Role == HouseholdRole.Head && HomeOf(p).Fortune is not null && p.Vocation == HomeOf(p).HeadVocation && !Covers.Keeps(p) && !Rules.KnowsTheCounty(p.Vocation));
        var (work, fortune) = (person.Vocation!, HomeOf(person).Fortune!);
        Introduce(playthrough, person);
        var known = playthrough.Knowledge.Count;
        var told = AskAll(playthrough, person.Id, Topic.Vocation);
        Assert.Equal(3, told.Count);
        Assert.Equal([WorkOf(person, Detail.Full), YearsOf(person)], told[0].Lines.Take(2));
        Assert.Equal(3, told[0].Lines.Count);
        Assert.EndsWith(work.Description[1..], told[0].Lines[2]);
        Assert.Equal("I work with " + Listed(work.Tools.Take(6).Select(t => "the " + t.Name.ToLowerInvariant())) + ".", told[1].Lines[0]);
        var land = Assert.Single(told[2].Lines);
        if (fortune.Resource is { } resource)
            Assert.Equal($"There is {(fortune.Up ? "plenty" : "little")} of {resource.Name.ToLowerInvariant()} around here, which is {(fortune.Up ? "good for" : "hard on")} my work.", land);
        else Assert.Equal($"Trade is {(fortune.Up ? "good" : "poor")} here, which is {(fortune.Up ? "good for" : "hard on")} my work.", land);
        // It teaches nothing, and the person thinks a little better of who asks.
        Assert.Equal(known, playthrough.Knowledge.Count);
        Assert.Equal(Rules.IntroductionGain + Rules.VocationGain, Regards.GainedOf(playthrough.Memories.Of(person.Id)));

        // Every vocation has tools to name, and who does business sells something.
        Assert.All(Vocation.All, v => Assert.NotEmpty(v.Tools));
        Assert.All(Vocation.All.Where(v => v.Sector == VocationSector.Craft || v.Sector == VocationSector.Processing), v => Assert.NotNull(Business.GoodsOf(v)));
        Assert.Null(Business.GoodsOf(Vocation.Courtesan));
        Assert.Null(Business.GoodsOf(null));

        var seller = Adult(Topic.Business, Detail.Plain);
        Introduce(playthrough, seller);
        Assert.Equal([$"I sell {Business.GoodsOf(seller.Vocation)}.", "I would gladly do business with you."], Assert.Single(AskAll(playthrough, seller.Id, Topic.Business)).Lines);
        // Who sells nothing does not offer it, and refuses.
        var other = Adult(Topic.Vocation, null, p => !Business.Does(p));
        Introduce(playthrough, other);
        Assert.Null(StateOf(playthrough, other, Topic.Business));
        Assert.Equal(TalkResult.Refused, Talks.Ask(playthrough, World, other.Id, Topic.Business).Result);
    }

    [Fact]
    public void Of_its_work_a_person_names_its_years_and_never_its_journeymanship()
    {
        var hamlet = shared.Capital.Hamlet;
        var (masters, novices, briefs, asked) = (0, 0, 0, 0);
        foreach (var person in Capital.Persons.Where(p => Talks.CanTell(p, Topic.Vocation)))
        {
            // Introduced, and back on many days: every topic the regard can open is open.
            var playthrough = At(shared.Capital);
            playthrough.Memories.Put(person.Id, new Memory(0, 3, hamlet, introduced: 0, visits: 9, lastDay: Clock.DayOf(3)));
            var told = AskAll(playthrough, person.Id, Topic.Vocation);
            if (told.Count == 0) continue;
            asked++;
            var detail = Talks.DetailOf(person, Topic.Vocation);
            Assert.All(told.SelectMany(t => t.Lines), l => Assert.DoesNotContain("journeyman", l, StringComparison.OrdinalIgnoreCase));
            if (Covers.Keeps(person)) continue;
            var first = told[0].Lines;
            Assert.Equal(WorkOf(person, detail), first[0]);
            if (detail == Detail.Brief)
            {
                Assert.Single(first);
                briefs++;
                continue;
            }
            Assert.Equal(YearsOf(person), first[1]);
            if (person.Grade == Grade.Master) Assert.StartsWith("I am a master ", first[0]);
            if (person.Grade == Grade.Master) masters++;
            if (first[1] == "I took up this work only this year.") novices++;
        }
        Assert.True(asked > 0 && masters > 0 && briefs > 0, $"asked {asked}, masters {masters}, brief {briefs}");
        // Who is at the first age of its work says that it is new to it.
        var young = Capital.Persons.FirstOrDefault(p => p.Vocation is { } v && !Covers.Keeps(p) && p.HumanAge == Math.Max(World.Parameters.People.WorkingAge, v.FromAge));
        if (young is not null) Assert.Equal("I took up this work only this year.", YearsOf(young));
    }

    [Fact]
    public void A_person_of_a_hidden_trade_keeps_a_cover_until_it_likes_the_player()
    {
        // The hidden trades, and their covers: none is the name of a vocation or says a word a line of the model may not add.
        Assert.Equal(new[] { Vocation.Thief, Vocation.Bandit, Vocation.Courtesan }.ToHashSet(), Covers.Vocations.ToHashSet());
        Assert.Null(Covers.Of(null));
        Assert.Null(Covers.Of(Vocation.Beggar));
        foreach (var each in Covers.Vocations.Select(v => Covers.Of(v)!))
        {
            Assert.DoesNotContain(each.Name, Vocation.All.Select(v => v.Name.ToLowerInvariant()));
            Assert.Equal($"I am {Article(each.Name)} {each.Name}.", each.Lines[0]);
            Assert.All(each.Lines, l => Assert.DoesNotContain(Voices.Voice.Terms, t => System.Text.RegularExpressions.Regex.IsMatch(l, $@"(?<![\p{{L}}-]){System.Text.RegularExpressions.Regex.Escape(t)}(?![\p{{L}}-])", System.Text.RegularExpressions.RegexOptions.IgnoreCase)));
        }

        // A grown person of a hidden trade of the kingdom, and a player it is neither warm nor cold to after the cover, and friendly once the player has come back often enough.
        var kingdom = World.Advance(shared.Kingdom.Id, KingdomStage.Peopled);
        var creations = (from race in new[] { Race.All[0], Race.All[^1] }
                         from wealth in WealthLevel.All
                         from trade in new Vocation?[] { Hero.Sheet.Vocation, Vocation.Thief, Vocation.Bandit, Vocation.Courtesan }
                         select Hero with { Player = Hero.Player with { Race = race, Wealth = wealth }, Sheet = Hero.Sheet with { Vocation = trade, SecondVocation = null } }).ToList();
        var found = (from home in kingdom.Households
                     from p in home.Persons
                     where Covers.Keeps(p) && p.HumanAge >= 20
                     from c in creations
                     let after = FirstView(p, c) + Rules.IntroductionGain + Rules.VocationGain
                     where after - Rules.VocationGain >= Rules.NeutralFrom && after < Rules.FriendlyFrom && after + Rules.MostReturnGain >= Rules.FriendlyFrom
                     select (Person: p, Creation: c)).FirstOrDefault();
        Assert.True(found.Person is not null, $"The kingdom has {kingdom.Households.SelectMany(h => h.Persons).Count(Covers.Keeps)} persons of a hidden trade, and none fits.");
        var (person, creation) = found;
        var (work, cover, detail) = (person.Vocation!, Covers.Of(person.Vocation)!, Talks.DetailOf(person, Topic.Vocation));
        var at = new Position(kingdom.Id, kingdom.Settlements.First(s => s.Id == HomeOf(person).Settlement).Hamlet);
        var playthrough = new Playthrough(FoundationRef.Of(World.Foundation), 1, creation, at, new Knowledge(), hour: 3);
        bool Names(string line) => System.Text.RegularExpressions.Regex.IsMatch(line, $@"\b{work.Name}\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        // To a new acquaintance it names its cover.
        var introduced = Introduce(playthrough, person);
        if (Talks.DetailOf(person, Topic.Introduction) >= Detail.Plain) Assert.Contains(cover.Lines[0], introduced.Lines);
        Assert.DoesNotContain(introduced.Lines, Names);
        var known = playthrough.Knowledge.Count;

        // Asked of its work it tells the cover, and has no more to tell.
        var told = Talks.Ask(playthrough, World, person.Id, Topic.Vocation);
        Assert.Equal(TalkResult.Told, told.Result);
        Assert.Equal(detail == Detail.Brief ? [cover.Lines[0]] : cover.Lines, told.Lines);
        Assert.False(told.More);
        Assert.Equal(TalkResult.NoMore, Talks.Ask(playthrough, World, person.Id, Topic.Vocation).Result);
        var memory = playthrough.Memories.Of(person.Id)!;
        Assert.Equal(1, memory.ToldOf(Topic.Vocation));
        Assert.False(Covers.Confided(person, memory));
        Assert.Equal(cover.Name, Covers.Shown(person, memory));

        // The player has come back on three later days: it likes the player, and tells the truth after the cover.
        playthrough.Memories.Put(person.Id, new Memory(memory.First, 3 + 3 * Clock.HoursADay, memory.Where, memory.Told, memory.Introduced, visits: 4, lastDay: 4));
        var later = new Playthrough(playthrough.Foundation, 1, creation, at, playthrough.Knowledge, hour: 3 + 3 * Clock.HoursADay, memories: playthrough.Memories);
        Assert.True(Regards.Of(later, kingdom, HomeOf(person), person).Level >= Rules.CandidFrom);
        var truth = Talks.Ask(later, World, person.Id, Topic.Vocation);
        Assert.Equal(TalkResult.Told, truth.Result);
        Assert.Equal("I am in truth " + WorkOf(person, detail)[5..], truth.Lines[0]);
        if (detail >= Detail.Plain) Assert.Equal(YearsOf(person), truth.Lines[1]);
        Assert.True(truth.More);
        var rest = AskAll(later, person.Id, Topic.Vocation);
        Assert.StartsWith("I work with ", rest[0].Lines[0]);
        memory = later.Memories.Of(person.Id)!;
        Assert.True(Covers.Confided(person, memory));
        Assert.Equal(work.Name.ToLowerInvariant(), Covers.Shown(person, memory));
        // Neither the cover nor the truth teaches anything.
        Assert.Equal(known, later.Knowledge.Count);

        // Where it thinks less of the player again, it does not take back what it told.
        var far = memory.ToldOf(Topic.Vocation);
        playthrough.Memories.Put(person.Id, new Memory(memory.First, 3, memory.Where, memory.Told, memory.Introduced, visits: 1, lastDay: Clock.DayOf(3)));
        Assert.Equal(TalkResult.NoMore, Talks.Ask(playthrough, World, person.Id, Topic.Vocation).Result);
        Assert.Equal(far, playthrough.Memories.Of(person.Id)!.ToldOf(Topic.Vocation));
        Assert.True(Covers.Confided(person, playthrough.Memories.Of(person.Id)));

        // Where telling its cover makes it like the player on the day they met, it keeps the cover all the same: the player is a new acquaintance.
        var won = (from home in kingdom.Households
                   from p in home.Persons
                   where Covers.Keeps(p) && p.HumanAge >= 20
                   from c in creations
                   let introducedView = FirstView(p, c) + Rules.IntroductionGain
                   where introducedView >= Rules.NeutralFrom && introducedView < Rules.FriendlyFrom && introducedView + Rules.VocationGain >= Rules.FriendlyFrom
                   select (Person: p, Creation: c)).FirstOrDefault();
        if (won.Person is not null)
        {
            var there = new Position(kingdom.Id, kingdom.Settlements.First(s => s.Id == HomeOf(won.Person).Settlement).Hamlet);
            var winning = new Playthrough(FoundationRef.Of(World.Foundation), 1, won.Creation, there, new Knowledge(), hour: 3);
            Introduce(winning, won.Person);
            Assert.False(Talks.Ask(winning, World, won.Person.Id, Topic.Vocation).More);
            Assert.True(Regards.Of(winning, kingdom, HomeOf(won.Person), won.Person).Level >= Rules.CandidFrom);
            Assert.Equal(TalkResult.NoMore, Talks.Ask(winning, World, won.Person.Id, Topic.Vocation).Result);
            // On the next day it tells the truth.
            var next = new Playthrough(winning.Foundation, 1, won.Creation, there, winning.Knowledge, hour: 3 + Clock.HoursADay, memories: winning.Memories);
            Assert.StartsWith("I am in truth ", Talks.Ask(next, World, won.Person.Id, Topic.Vocation).Lines[0]);
        }

        // Of the households of standing the town names the cover of a head, never its trade.
        foreach (var settlement in kingdom.Settlements)
        {
            var here = new Position(kingdom.Id, settlement.Hamlet);
            if (Place.Of(World, here).Persons.FirstOrDefault(p => p.HumanAge >= 20 && Talks.DetailOf(p, Topic.ThisPlace) == Detail.Full && Willing(p, Topic.ThisPlace)) is not { } teller) continue;
            var asking = At(here);
            Introduce(asking, teller);
            var lines = AskAll(asking, teller.Id, Topic.ThisPlace).SelectMany(t => t.Lines).ToList();
            Assert.DoesNotContain(lines, l => Covers.Vocations.Any(v => System.Text.RegularExpressions.Regex.IsMatch(l, $@"\b{v.Name}\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase)));
        }
    }

    [Fact]
    public void A_person_of_a_hidden_trade_does_not_say_its_trade_is_looked_down_on_before_it_is_candid()
    {
        const string Trade = "my trade is looked down on";
        var creations = (from race in new[] { Race.All[0], Race.All[^1] }
                         from wealth in WealthLevel.All
                         from trade in new Vocation?[] { Hero.Sheet.Vocation, Vocation.Thief, Vocation.Bandit, Vocation.Courtesan }
                         select Hero with { Player = Hero.Player with { Race = race, Wealth = wealth }, Sheet = Hero.Sheet with { Vocation = trade, SecondVocation = null } }).ToList();
        // A thief or a bandit that would name its trade among what troubles it, and a player it likes on the day they met.
        var kingdoms = new[] { shared.Kingdom.Id, new KingdomId(1, 0), new KingdomId(0, 1) };
        var found = (from id in kingdoms
                     let kingdom = World.Advance(id, KingdomStage.Peopled)
                     from home in kingdom.Households
                     from p in home.Persons
                     where Covers.Keeps(p) && p.HumanAge >= 20 && Talks.DetailOf(p, Topic.Needs) >= Detail.Plain
                     let settlement = kingdom.Settlements.First(s => s.Id == home.Settlement)
                     where Troubles.Of(World, kingdom, settlement, home, p, Talks.DetailOf(p, Topic.Needs)).Any(l => l.Contains(Trade))
                     from c in creations
                     where FirstView(p, c) + Rules.IntroductionGain >= Rules.FriendlyFrom
                     select (Person: p, Creation: c, At: new Position(kingdom.Id, settlement.Hamlet))).FirstOrDefault();
        Assert.True(found.Person is not null, "No thief or bandit of three kingdoms names its trade and likes a player on the day they met.");
        var (person, creation, at) = found;

        // On the day they met it likes the player and tells what troubles it, but not its trade.
        var playthrough = new Playthrough(FoundationRef.Of(World.Foundation), 1, creation, at, new Knowledge(), hour: 3);
        Introduce(playthrough, person);
        Assert.True(Regards.Of(playthrough, World.Advance(at.Kingdom, KingdomStage.Peopled), HomeOf(person), person).Level >= Rules.RegardFor(Topic.Needs, false));
        var first = AskAll(playthrough, person.Id, Topic.Needs).SelectMany(t => t.Lines).ToList();
        Assert.NotEmpty(first);
        Assert.All(first, l => Assert.DoesNotContain(Trade, l));

        // On a later day, candid, it names it.
        var later = new Playthrough(FoundationRef.Of(World.Foundation), 1, creation, at, new Knowledge(), hour: 3 + Clock.HoursADay);
        Introduce(later, person);
        later.Memories.Put(person.Id, new Memory(3, 3 + Clock.HoursADay, at.Hamlet, later.Memories.Of(person.Id)!.Told, 3, visits: 2, lastDay: Clock.DayOf(3 + Clock.HoursADay)));
        Assert.Contains(AskAll(later, person.Id, Topic.Needs).SelectMany(t => t.Lines), l => l.Contains(Trade));
    }

    [Fact]
    public void A_person_tells_of_its_place_one_thing_at_a_time_until_it_has_no_more()
    {
        var (playthrough, person, place) = (At(shared.Capital), Adult(Topic.ThisPlace, Detail.Full), Capital);
        var settlement = place.Settlement!;
        var standing = place.Kingdom.Households.Where(h => h.Settlement == settlement.Id && (h.Faction is not null || h.Wealth == WealthLevel.Rich))
            .OrderByDescending(h => h.Wealth.Value).ThenBy(h => h.Slot).Take(Rules.HouseholdsOfStandingTold).ToList();
        Assert.NotEmpty(standing);

        // Asking is meeting: the person is seen, and the two are one action. A talk costs no time.
        Introduce(playthrough, person);
        Assert.Equal(Familiarity.Seen, playthrough.Knowledge.Persons[person.Id].Familiarity);
        Assert.Equal((1, 3), (playthrough.Actions, playthrough.Hour));

        var first = Talks.Ask(playthrough, World, person.Id, Topic.ThisPlace);
        Assert.Equal((TalkResult.Told, true, true), (first.Result, first.More, first.Acted));
        Assert.StartsWith($"{settlement.Name} is the capital of {place.Kingdom.Name}, with {settlement.Persons} persons in ", first.Lines[0]);
        Assert.Equal(settlement.Temples.Count > 0 ? 2 : 1, first.Lines.Count);
        Assert.Equal((2, 3), (playthrough.Actions, playthrough.Hour));

        var rest = AskAll(playthrough, person.Id, Topic.ThisPlace);
        Assert.Equal(standing.Count, rest.Count);
        Assert.Equal(2 + standing.Count, playthrough.Actions);
        for (var n = 0; n < standing.Count; n++)
        {
            Assert.StartsWith($"One of the leading households here is the household {standing[n].Surname}: it is {standing[n].Wealth.Name.ToLowerInvariant()}", rest[n].Lines[0]);
            Assert.StartsWith($"Its head is {standing[n].Persons[0].Name}", rest[n].Lines[1]);
            Assert.Equal(n < standing.Count - 1, rest[n].More);
            if (standing[n].Id != person.Household) Assert.Equal(new Learned(Familiarity.HeardOf, 3), playthrough.Knowledge.Households[standing[n].Id]);
            if (standing[n].Persons[0].Id != person.Id) Assert.Contains(standing[n].Persons[0].Id, playthrough.Knowledge.Persons.Keys);
        }

        // It has no more: asked again it tells nothing, and that is no action.
        var done = Talks.Ask(playthrough, World, person.Id, Topic.ThisPlace);
        Assert.Equal((TalkResult.NoMore, false, false), (done.Result, done.More, done.Acted));
        Assert.Empty(done.Lines);
        Assert.Equal((2 + standing.Count, 3), (playthrough.Actions, playthrough.Hour));
        Assert.Equal(1 + standing.Count, playthrough.Memories.Of(person.Id)!.ToldOf(Topic.ThisPlace));

        // Somebody plain leaves out the count, and tells of fewer households.
        var plain = Adult(Topic.ThisPlace, Detail.Plain);
        var other = At(shared.Capital);
        Introduce(other, plain);
        var fewer = AskAll(other, plain.Id, Topic.ThisPlace);
        Assert.Equal($"{settlement.Name} is the capital of {place.Kingdom.Name}.", fewer[0].Lines[0]);
        Assert.Equal(1 + Math.Min(standing.Count, Rules.HouseholdsOfStandingAt(Detail.Plain)), fewer.Count);
    }

    [Fact]
    public void Of_the_kingdom_a_person_tells_who_rules_it_its_capital_and_its_wonder()
    {
        var kingdom = Capital.Kingdom;
        bool Tells(Person p) => p.HumanAge >= 20 && Willing(p, Topic.TheKingdom) && Talks.DetailOf(p, Topic.TheKingdom) >= Detail.Plain;
        // In the capital, and in a town that is not the capital: there the capital lies somewhere.
        var town = kingdom.Settlements.First(s => !s.Capital && Place.Of(World, new Position(kingdom.Id, s.Hamlet)).Persons.Any(Tells));
        var from = new Position(kingdom.Id, town.Hamlet);
        var playthrough = At(from);
        var person = Place.Of(World, from).Persons.First(Tells);
        Introduce(playthrough, person);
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

        var home = At(shared.Capital);
        var citizen = Adult(Topic.TheKingdom, Detail.Plain);
        Introduce(home, citizen);
        Assert.Equal($"{kingdom.Capital.Name} is its capital.", AskAll(home, citizen.Id, Topic.TheKingdom)[1].Lines[0]);

        // Somebody brief says the name of the kingdom and its capital: not who rules it, and nothing of a wonder.
        var terse = Adult(Topic.TheKingdom, Detail.Brief, p => HomeOf(p).Faction is null);
        var brief = At(shared.Capital);
        Introduce(brief, terse);
        var little = AskAll(brief, terse.Id, Topic.TheKingdom);
        Assert.Equal([$"This is {kingdom.Name}.", $"{kingdom.Capital.Name} is its capital."], little.Select(t => Assert.Single(t.Lines)));
        Assert.Empty(brief.Knowledge.Factions);
        Assert.Empty(brief.Knowledge.Wonders);
    }

    [Fact]
    public void Of_the_roads_a_person_tells_the_routes_from_its_settlement_and_where_they_lead()
    {
        var (playthrough, person, kingdom) = (At(shared.Capital), Adult(Topic.TheRoads, Detail.Full), Capital.Kingdom);
        var routes = Network.RoutesAt(World, kingdom.Id, shared.Capital.Hamlet);
        Assert.NotEmpty(routes);

        Introduce(playthrough, person);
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

        // Somebody brief knows of the first routes only, and not where they lie.
        var terse = Adult(Topic.TheRoads, Detail.Brief);
        var brief = At(shared.Capital);
        Introduce(brief, terse);
        var few = AskAll(brief, terse.Id, Topic.TheRoads);
        Assert.Equal(Math.Min(routes.Count, Rules.RoutesAt(Detail.Brief)), few.Count);
        Assert.All(few, t => Assert.DoesNotContain(", to the ", Assert.Single(t.Lines)));
        Assert.Equal(routes.Take(few.Count).Select(RouteKey.Of).ToHashSet(), brief.Knowledge.Routes.Keys.ToHashSet());

        // A route between two kingdoms is decided by one of them: a person tells of a route to its settlement that the kingdom across decided.
        Person? Teller(HamletId hamlet) => Place.Of(World, new Position(kingdom.Id, hamlet)).Persons
            .FirstOrDefault(p => p.HumanAge >= 20 && Willing(p, Topic.TheRoads) && Talks.DetailOf(p, Topic.TheRoads) == Detail.Full);
        var across = KingdomStageRules.Bordering(kingdom.Id).SelectMany(k => World.Advance(k, KingdomStage.Settled).Routes)
            .First(r => (r.FromKingdom == kingdom.Id || r.ToKingdom == kingdom.Id) && Teller(r.FromKingdom == kingdom.Id ? r.From : r.To) is not null);
        var ours = across.FromKingdom == kingdom.Id ? across.From : across.To;
        Assert.DoesNotContain(across, kingdom.Routes);
        Assert.Contains(across, Network.RoutesAt(World, kingdom.Id, ours));
        var border = At(new Position(kingdom.Id, ours));
        Introduce(border, Teller(ours)!);
        AskAll(border, Teller(ours)!.Id, Topic.TheRoads);
        Assert.Contains(RouteKey.Of(across), border.Knowledge.Routes.Keys);
        Assert.Contains(across.FromKingdom == kingdom.Id ? across.ToKingdom : across.FromKingdom, border.Knowledge.Kingdoms.Keys);

        // A village is no end of a route: there a person says so, once.
        var village = kingdom.Settlements.First(s => s.IsVillage && Network.RoutesAt(World, kingdom.Id, s.Hamlet).Count == 0
            && Place.Of(World, new Position(kingdom.Id, s.Hamlet)).Persons.Any(p => p.HumanAge >= 20 && Willing(p, Topic.TheRoads)));
        var away = At(new Position(kingdom.Id, village.Hamlet));
        var villager = Adult(Topic.TheRoads, at: away.Position);
        Introduce(away, villager);
        var none = Assert.Single(AskAll(away, villager.Id, Topic.TheRoads));
        Assert.Equal("No road, river route or sea lane starts here.", none.Lines[0]);
        Assert.Empty(away.Knowledge.Routes);
    }

    [Fact]
    public void Only_who_deals_with_far_places_tells_of_the_kingdoms_around()
    {
        var knows = Adult(Topic.TheKingdomsAround, Detail.Full, Rules.KnowsTheKingdomsAround);
        var not = Adult(Topic.TheKingdomsAround, null, p => !Rules.KnowsTheKingdomsAround(p));
        Assert.True(Rules.KnowsTheKingdomsAround(Capital.Persons.First(p => p.Vocation == Vocation.Merchant || p.Vocation == Vocation.Official || p.Vocation == Vocation.Noble)));

        // Who does not know is asked all the same, and says so: finding who knows is play.
        var playthrough = At(shared.Capital);
        Introduce(playthrough, not);
        Assert.Equal(OfferState.Open, StateOf(playthrough, not, Topic.TheKingdomsAround));
        var asked = Talks.Ask(playthrough, World, not.Id, Topic.TheKingdomsAround);
        Assert.Equal((TalkResult.Unknown, false, true), (asked.Result, asked.More, asked.Acted));
        Assert.True(playthrough.Memories.Of(not.Id)!.Asked(Topic.TheKingdomsAround));
        Assert.False(Talks.Ask(playthrough, World, not.Id, Topic.TheKingdomsAround).Acted);
        Assert.DoesNotContain(playthrough.Knowledge.Kingdoms.Keys, k => k != shared.Kingdom.Id);

        var factions = playthrough.Knowledge.Factions.Count;
        Introduce(playthrough, knows);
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
        var there2 = new Playthrough(FoundationRef.Of(fresh.Foundation), 1, Hero, shared.Capital, new Knowledge(), hour: 3);
        Assert.Equal(Introduce(At(shared.Capital), knows).Lines, Introduce(there2, knows, fresh).Lines);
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
        IReadOnlyList<string> Troubled(Person p, Detail detail = Detail.Full) =>
            Troubles.Of(World, Capital.Kingdom, Capital.Settlement!, Capital.Kingdom.Households[p.Household.Slot], p, detail);
        var playthrough = At(shared.Capital);
        // A head of no faction, who names nobody when it says who it is.
        var person = Adult(Topic.Needs, Detail.Full, p => Troubled(p).Count >= 2 && p.Role == HouseholdRole.Head && HomeOf(p).Faction is null);
        Introduce(playthrough, person);
        var told = AskAll(playthrough, person.Id, Topic.Needs);
        Assert.Equal(Troubled(person), told.Select(t => Assert.Single(t.Lines)));
        Assert.Equal(told.Count, playthrough.Memories.Of(person.Id)!.ToldOf(Topic.Needs));
        // Only the meeting is learned: the person and its household. A talk costs no time.
        Assert.Equal([person.Id], playthrough.Knowledge.Persons.Keys);
        Assert.Empty(playthrough.Knowledge.Factions);
        Assert.Equal(3, playthrough.Hour);

        var content = Adult(Topic.Needs, null, p => Troubled(p).Count == 0);
        Introduce(playthrough, content);
        Assert.Equal("I have nothing to complain of.", Assert.Single(Assert.Single(AskAll(playthrough, content.Id, Topic.Needs)).Lines));

        // The detail cuts it: somebody brief names its first need without a reason, somebody plain two with a reason each.
        var (cut, reasons) = (0, 0);
        foreach (var one in Capital.Persons.Where(p => p.HumanAge >= World.Parameters.People.WorkingAge))
        {
            var (all, plain, brief) = (Troubled(one), Troubled(one, Detail.Plain), Troubled(one, Detail.Brief));
            Assert.Equal(Math.Min(all.Count, 2), plain.Count);
            Assert.Equal(Math.Min(all.Count, 1), brief.Count);
            Assert.All(brief, l => Assert.DoesNotContain(":", l));
            Assert.All(plain, l => Assert.DoesNotContain(", and ", l));
            // The same needs in the same order, each said in fewer words.
            Assert.All(plain.Zip(all), x => Assert.StartsWith(x.First.TrimEnd('.'), x.Second));
            Assert.All(brief.Zip(all), x => Assert.StartsWith(x.First.TrimEnd('.'), x.Second));
            if (all.Count > 2) cut++;
            if (all.Any(l => l.Contains(", and "))) reasons++;
        }
        Assert.True(cut > 0 && reasons > 0, $"cut {cut}, reasons {reasons}");
        var terse = Adult(Topic.Needs, Detail.Brief, p => Troubled(p).Count >= 2);
        Introduce(playthrough, terse);
        Assert.Equal(Troubled(terse, Detail.Brief), AskAll(playthrough, terse.Id, Topic.Needs).Select(t => Assert.Single(t.Lines)));
    }

    [Fact]
    public void The_memory_of_a_person_keeps_when_and_where_they_met_and_how_far_it_has_told()
    {
        var (playthrough, person) = (At(shared.Capital, hour: 5), Adult(Topic.TheKingdom, Detail.Plain));
        Assert.Null(playthrough.Memories.Of(person.Id));
        Meetings.Meet(playthrough, World, person.Id);
        var memory = playthrough.Memories.Of(person.Id)!;
        Assert.Equal((5, 5, shared.Capital.Hamlet), (memory.First, memory.Last, memory.Where));
        Assert.Equal((null, 1, 1), (memory.Introduced, memory.Visits, memory.LastDay));
        Assert.Empty(memory.Told);

        Introduce(playthrough, person);
        Assert.Equal(5, memory.Introduced);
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
        // A later day is one more visit, and the day of the last meeting moves with it.
        Assert.Equal((Clock.DayOf(playthrough.Hour), Clock.DayOf(playthrough.Hour) > 1 ? 2 : 1, 5), (memory.LastDay, memory.Visits, memory.Introduced));

        // And the save holds it all: loaded, the person tells the next thing, not the first again.
        var text = PlaythroughJson.Write(playthrough);
        var loaded = PlaythroughJson.Read(text);
        var kept = loaded.Memories.Of(person.Id)!;
        Assert.Equal((memory.First, memory.Last, memory.Where), (kept.First, kept.Last, kept.Where));
        Assert.Equal(memory.Told, kept.Told);
        Assert.Equal((memory.Introduced, memory.Visits, memory.LastDay), (kept.Introduced, kept.Visits, kept.LastDay));
        Assert.Equal(Talks.Offered(playthrough, World, person), Talks.Offered(loaded, World, person));

        // A save from before a person introduced itself: one that told of a topic has done so, at the first hour, and was met on one day.
        var old = System.Text.RegularExpressions.Regex.Replace(text, "\"(Introduced|Visits|LastDay)\": \\d+", "\"$1\": null");
        Assert.NotEqual(text, old);
        var before = PlaythroughJson.Read(old).Memories.Of(person.Id)!;
        Assert.Equal((memory.First, 1, Clock.DayOf(memory.Last)), (before.Introduced, before.Visits, before.LastDay));
        Assert.Equal(memory.Told, before.Told);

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
        // A view shows every topic, the introduction first, and the needs keep the id the saves hold.
        Assert.Equal(Topic.All.ToHashSet(), Topic.Shown.ToHashSet());
        Assert.Equal(Topic.All.Count, Topic.Shown.Count);
        Assert.Equal((Topic.Introduction, "howYouFare"), (Topic.Shown[0], Topic.Needs.Id));
    }
}
