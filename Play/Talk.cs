using model;
using WorldGenerator;

namespace Play;

/// <summary>
/// What the player asks a person about (docs/plans/first-play.md, "What a person tells is a rule").
/// A list of play: the domain has no such concept yet. A new topic goes last.
/// </summary>
/// <param name="Question">The topic as the player asks it.</param>
public sealed record Topic(string Id, string Name, string Question)
{
    public static readonly Topic ThisPlace = new("thisPlace", "This place", "What is this place?");
    public static readonly Topic TheKingdom = new("theKingdom", "The kingdom", "Whose land is this?");
    public static readonly Topic TheRoads = new("theRoads", "The roads from here", "Where do the roads go from here?");
    public static readonly Topic TheKingdomsAround = new("theKingdomsAround", "The kingdoms around", "What lies beyond this kingdom?");

    public static readonly Topic HowYouFare = new("howYouFare", "How you fare", "How are you faring?");

    public static readonly IReadOnlyList<Topic> All = [ThisPlace, TheKingdom, TheRoads, TheKingdomsAround, HowYouFare];

    public static Topic? FromId(string? id) => All.FirstOrDefault(t => t.Id == id);
}

/// <summary>What a person answered to a topic.</summary>
/// <param name="Lines">The facts it told, each as a plain line. None where it told nothing.</param>
/// <param name="More">Whether it may have more to tell of the topic.</param>
/// <param name="Acted">Whether the asking was an action: something was told, or the playthrough learned that there is nothing to tell.</param>
public sealed record Told(Topic Topic, TalkResult Result, IReadOnlyList<string> Lines, bool More, bool Acted);

/// <summary>
/// Talk by topics: the player asks a person of the settlement it is at about a topic, the rule
/// decides the facts, and the knowledge gains them as heard of. The facts are plain lines: an LLM
/// may put them into the words of the person, and decides nothing. A talk costs no time.
/// </summary>
/// <remarks>
/// A person tells one thing of a topic at a time, in a fixed order, until it has no more: its
/// memory keeps how far it has come. What a telling reads of another kingdom takes that kingdom
/// to Settled, so what the player learns does not depend on what the world held.
/// </remarks>
public static class Talks
{
    /// <summary>One thing a person has to tell: the facts as plain lines, and what they teach.</summary>
    private sealed record Telling(IReadOnlyList<string> Lines, Action<Knowledge, int> Teach);

    /// <summary>Whether a person can tell anything of a topic: by its age, its vocation and its skills.</summary>
    public static bool CanTell(Person person, Topic topic) =>
        person.HumanAge >= Rules.TalksFromAge
        && (topic == Topic.ThisPlace || topic == Topic.HowYouFare
            || (person.HumanAge >= Rules.KnowsTheKingdomFromAge && (topic != Topic.TheKingdomsAround || Rules.KnowsTheKingdomsAround(person))));

    /// <summary>
    /// The player asks a person of the place it is at about a topic. The person is met by it.
    /// Where it has something more to tell, it tells the next thing: the knowledge gains it, and
    /// the memory of the person moves on. It is an action where the playthrough changed.
    /// </summary>
    /// <exception cref="InvalidOperationException">The person does not live in the settlement the player is at.</exception>
    public static Told Ask(Playthrough playthrough, World world, PersonId id, Topic topic)
    {
        var place = Place.Of(world, playthrough.Position);
        var person = place.Persons.FirstOrDefault(p => p.Id == id)
            ?? throw new InvalidOperationException($"{id} does not live where the player is.");
        var met = Meetings.Meet(playthrough, world, id);
        var memory = playthrough.Memories.Of(id)!;
        // The first meeting was counted as an action of its own: the asking adds none to it.
        Told Answer(TalkResult result, IReadOnlyList<string> lines, bool more, bool changed)
        {
            if (changed && !met) playthrough.Actions++;
            return new Told(topic, result, lines, more, changed || met);
        }

        if (!CanTell(person, topic)) return Answer(TalkResult.Unknown, [], false, memory.Tell(topic, 0));

        var tellings = Tellings(world, place, person, topic);
        var at = memory.ToldOf(topic);
        while (at < tellings.Count)
        {
            if (tellings[at++]() is not { } telling) continue;
            telling.Teach(playthrough.Knowledge, playthrough.Hour);
            memory.Tell(topic, at);
            return Answer(TalkResult.Told, telling.Lines, at < tellings.Count, true);
        }
        return Answer(TalkResult.NoMore, [], false, memory.Tell(topic, tellings.Count));
    }

    /// <summary>
    /// What a person has to tell of a topic, in the order it tells it. A thing is made when it is
    /// told, and may turn out to be nothing: a kingdom across the border without a capital.
    /// </summary>
    private static IReadOnlyList<Func<Telling?>> Tellings(World world, Place place, Person person, Topic topic)
    {
        var (kingdom, settlement, here) = (place.Kingdom, place.Settlement!, place.Hamlet.Site);
        var things = new List<Func<Telling?>>();
        string To(WorldPoint there) => $"to the {Compass.Of(here, there)}";
        WorldPoint SiteOf(HamletId hamlet) => world.Cells.Hamlets.Site(hamlet.Coord);
        Settlement? At(Kingdom k, HamletId hamlet) => k.Settlements.FirstOrDefault(s => s.Hamlet == hamlet);

        if (topic == Topic.ThisPlace)
        {
            var homes = kingdom.Households.Count(h => h.Settlement == settlement.Id);
            var lines = new List<string> { $"{settlement.Name} is {KindOf(settlement)} of {kingdom.Name}, with {settlement.Persons} persons in {homes} households." };
            if (settlement.Temples.Count > 0) lines.Add($"It has {Listed(settlement.Temples.Select(t => t.Name))}.");
            things.Add(() => new Telling(lines, (_, _) => { }));
            // The households of standing: those of a faction and the rich ones, the richest first.
            foreach (var home in kingdom.Households.Where(h => h.Settlement == settlement.Id && (h.Faction is not null || h.Wealth == WealthLevel.Rich))
                         .OrderByDescending(h => h.Wealth.Value).ThenBy(h => h.Slot).Take(Rules.HouseholdsOfStandingTold))
            {
                var head = home.Persons[0];
                var faction = home.Faction is { } of ? kingdom.Factions.FirstOrDefault(f => f.Id == of) : null;
                things.Add(() => new Telling(
                    [
                        $"One of the leading households here is the household {home.Surname}: it is {home.Wealth.Name.ToLowerInvariant()}{(faction is null ? "" : $", and belongs to {Words(faction)}")}.",
                        $"Its head is {head.Name}{(head.Vocation is { } work ? $", {Article(work.Name)} {work.Name.ToLowerInvariant()}" : "")}.",
                    ],
                    (known, hour) =>
                    {
                        known.Learn(home.Id, Familiarity.HeardOf, hour);
                        known.Learn(head.Id, Familiarity.HeardOf, hour);
                    }));
            }
        }
        else if (topic == Topic.TheKingdom)
        {
            var ruling = kingdom.Ruling;
            things.Add(() => new Telling([ruling is null ? $"This is {kingdom.Name}." : $"This is {kingdom.Name}, ruled by {Words(ruling)}."],
                (known, hour) =>
                {
                    if (ruling is not null) known.Learn(ruling.Id, Familiarity.HeardOf, hour);
                }));
            if (kingdom.Capital is { } capital)
                things.Add(() => new Telling([capital.Id == settlement.Id ? $"{capital.Name} is its capital." : $"Its capital is {capital.Name}, {To(SiteOf(capital.Hamlet))}."],
                    (known, hour) => Arrival.HearOf(known, world, capital.Id, hour)));
            if (kingdom.Wonder is { } wonder)
                things.Add(() => new Telling([$"It holds a wonder, {wonder.Type.Name}, {(wonder.Hamlet == place.Hamlet.Id ? "here" : To(SiteOf(wonder.Hamlet)))}."],
                    (known, hour) => Arrival.HearOf(known, world, new Position(kingdom.Id, wonder.Hamlet), hour)));
        }
        else if (topic == Topic.TheRoads)
        {
            foreach (var route in Network.RoutesAt(world, kingdom.Id, settlement.Hamlet))
                things.Add(() =>
                {
                    var (otherKingdom, otherHamlet) = route.From == settlement.Hamlet ? (route.ToKingdom, route.To) : (route.FromKingdom, route.From);
                    var there = world.Advance(otherKingdom, KingdomStage.Settled);
                    if (At(there, otherHamlet) is not { } end) return null;
                    return new Telling([$"{KindOf(route.Kind)} leads to {end.Name}{(there.Id == kingdom.Id ? "" : $" in {there.Name}")}, {To(SiteOf(end.Hamlet))}."],
                        (known, hour) =>
                        {
                            known.Learn(RouteKey.Of(route), Familiarity.HeardOf, hour);
                            Arrival.HearOf(known, world, end.Id, hour);
                        });
                });
            if (things.Count == 0) things.Add(() => new Telling(["No road, river route or sea lane starts here."], (_, _) => { }));
        }
        else if (topic == Topic.TheKingdomsAround)
        {
            // The kingdoms a route of this kingdom leads into first, in the order of its routes, then the others that border it.
            var linked = kingdom.Routes.SelectMany(r => new[] { r.FromKingdom, r.ToKingdom }).Where(k => k != kingdom.Id).Distinct().ToList();
            foreach (var id in linked.Concat(KingdomStageRules.Bordering(kingdom.Id).Where(k => !linked.Contains(k)).OrderBy(k => k.Coord.Key)))
                things.Add(() =>
                {
                    var there = world.Advance(id, KingdomStage.Settled);
                    if (there.Capital is not { } capital || there.Name is null) return null;
                    var lines = new List<string> { $"{Capitalised(To(SiteOf(capital.Hamlet)))} lies {there.Name}.", $"Its capital is {capital.Name}." };
                    var route = kingdom.Routes.Concat(there.Routes).FirstOrDefault(r =>
                        (r.FromKingdom == kingdom.Id && r.ToKingdom == there.Id) || (r.FromKingdom == there.Id && r.ToKingdom == kingdom.Id));
                    var ends = route is null ? null : new[] { At(world.Advance(route.FromKingdom, KingdomStage.Settled), route.From), At(world.Advance(route.ToKingdom, KingdomStage.Settled), route.To) };
                    if (ends is [{ } from, { } to])
                    {
                        var (ours, theirs) = from.Id.Kingdom == kingdom.Id ? (from, to) : (to, from);
                        lines.Add($"{KindOf(route!.Kind)} leads there, from {ours.Name} to {theirs.Name}.");
                    }
                    return new Telling(lines, (known, hour) =>
                    {
                        known.Learn(there.Id, Familiarity.HeardOf, hour);
                        Arrival.HearOf(known, world, capital.Id, hour);
                        if (ends is not [{ } a, { } b]) return;
                        known.Learn(RouteKey.Of(route!), Familiarity.HeardOf, hour);
                        Arrival.HearOf(known, world, a.Id, hour);
                        Arrival.HearOf(known, world, b.Id, hour);
                    });
                });
        }
        else if (topic == Topic.HowYouFare)
        {
            var home = kingdom.Households[person.Household.Slot];
            foreach (var line in Troubles.Of(world, kingdom, settlement, home, person))
                things.Add(() => new Telling([line], (_, _) => { }));
            if (things.Count == 0) things.Add(() => new Telling(["I have nothing to complain of."], (_, _) => { }));
        }
        return things;
    }

    private static string KindOf(Settlement settlement) => settlement.Capital ? "the capital" : $"{Article(settlement.Kind.Name)} {settlement.Kind.Name.ToLowerInvariant()}";

    private static string KindOf(TravelLink kind) => kind == TravelLink.Road ? "A road" : kind == TravelLink.RiverRoute ? "A river route" : "A sea lane";

    /// <summary>A faction in words: the factions have no names yet.</summary>
    private static string Words(Faction faction) => faction.Name ?? $"the {faction.Form.Name.ToLowerInvariant()} of the {faction.LeadRace.Name}";

    private static string Article(string word) => word.Length > 0 && "AEIOUaeiou".Contains(word[0]) ? "an" : "a";

    private static string Capitalised(string text) => char.ToUpperInvariant(text[0]) + text[1..];

    private static string Listed(IEnumerable<string> names)
    {
        var all = names.ToList();
        return all.Count <= 1 ? string.Concat(all) : $"{string.Join(", ", all.Take(all.Count - 1))} and {all[^1]}";
    }
}

/// <summary>The direction of one point from another, as one of eight. Y runs south.</summary>
public static class Compass
{
    private static readonly string[] Names = ["east", "south-east", "south", "south-west", "west", "north-west", "north", "north-east"];

    public static string Of(WorldPoint from, WorldPoint to) =>
        Names[((int)Math.Round(Math.Atan2(to.Y - from.Y, to.X - from.X) / (Math.PI / 4)) % 8 + 8) % 8];
}
