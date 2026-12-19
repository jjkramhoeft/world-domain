using model;
using WorldGenerator;

namespace Play;

/// <summary>
/// What the player asks a person about (docs/plans/first-play.md, "What a person tells is a rule",
/// and docs/plans/talk-rework.md, "Topics"). A list of play: the domain has no such concept yet.
/// A new topic goes last: <see cref="Shown"/> is the order a view shows them in.
/// </summary>
/// <param name="Question">The topic as the player asks it.</param>
public sealed record Topic(string Id, string Name, string Question)
{
    public static readonly Topic ThisPlace = new("thisPlace", "This place", "What is this place?");
    public static readonly Topic TheKingdom = new("theKingdom", "The kingdom", "Whose land is this?");
    public static readonly Topic TheRoads = new("theRoads", "The roads from here", "Where do the roads go from here?");
    public static readonly Topic TheKingdomsAround = new("theKingdomsAround", "The kingdoms around", "What lies beyond this kingdom?");

    /// <summary>What troubles the person. It was "How you fare" before the talk was reworked, and keeps that id: saves and the lines beside them hold it.</summary>
    public static readonly Topic Needs = new("howYouFare", "Needs", "How are you faring?");

    /// <summary>Who the person is. The other topics open with it.</summary>
    public static readonly Topic Introduction = new("introduction", "Introduction", "Who are you?");

    public static readonly Topic Vocation = new("vocation", "Vocation", "What is your work?");

    /// <summary>What the person has to offer: only who makes or sells something offers it.</summary>
    public static readonly Topic Business = new("business", "Business", "What do you have to offer?");

    public static readonly IReadOnlyList<Topic> All = [ThisPlace, TheKingdom, TheRoads, TheKingdomsAround, Needs, Introduction, Vocation, Business];

    /// <summary>The topics in the order a view shows them in: the introduction first.</summary>
    public static readonly IReadOnlyList<Topic> Shown = [Introduction, ThisPlace, TheKingdom, TheRoads, TheKingdomsAround, Vocation, Business, Needs];

    public static Topic? FromId(string? id) => All.FirstOrDefault(t => t.Id == id);
}

/// <summary>
/// How much a person tells in one answer (docs/plans/talk-rework.md, "Detail"): by its age, its
/// Wits, and whether the topic is of the field of its vocation. Never by what it thinks of the
/// player or by anything play changes, so the order of what a person tells is fixed.
/// </summary>
public enum Detail
{
    Brief = 1,
    Plain,
    Full,
}

/// <summary>Whether a person talks of a topic it offers, and why not where it does not.</summary>
public enum OfferState
{
    /// <summary>The player can ask.</summary>
    Open,
    /// <summary>The person has not introduced itself yet: until then it offers the introduction only.</summary>
    NotIntroduced,
    /// <summary>The person does not think well enough of the player.</summary>
    Regard,
}

/// <summary>A topic a person offers the player, open or closed.</summary>
public sealed record Offer(Topic Topic, OfferState State)
{
    public bool Open => State == OfferState.Open;
}

/// <summary>What a person answered to a topic.</summary>
/// <param name="Lines">The facts it told, each as a plain line. None where it told nothing.</param>
/// <param name="More">Whether it may have more to tell of the topic.</param>
/// <param name="Acted">Whether the asking was an action: something was told, or the playthrough learned that there is nothing to tell.</param>
public sealed record Told(Topic Topic, TalkResult Result, IReadOnlyList<string> Lines, bool More, bool Acted);

/// <summary>What a person of a hidden trade calls itself: the name with an article, and what it says of that work.</summary>
/// <param name="Name">The work it names, without an article: "traveller".</param>
/// <param name="Lines">What it says of that work, the first naming it: "I am a traveller."</param>
public sealed record Cover(string Name, IReadOnlyList<string> Lines);

/// <summary>
/// The vocations that are not socially accepted, and the work a person of one of them names
/// instead (docs/plans/talk-covers.md). The thief and the bandit are hanged by the law, and the
/// courtesan is tolerated and despised at once: each tells a cover until it likes the player
/// (<see cref="Rules.CandidFrom"/>), and then the truth, of its work only. The beggar has to be
/// seen to beg and keeps none. A new acquaintance hears the cover: the truth is told from a
/// later day than the first meeting on (<see cref="Rules.CandidFromVisit"/>). The words are made up, as the goods of <see cref="Business"/> are,
/// and no cover is the name of a vocation.
/// </summary>
public static class Covers
{
    private static readonly IReadOnlyDictionary<Vocation, Cover> ByVocation = new Dictionary<Vocation, Cover>
    {
        [Vocation.Thief] = new("traveller", ["I am a traveller.", "I have a knack for coming by things that are hard to find."]),
        [Vocation.Bandit] = new("woodsman", ["I am a woodsman.", "I know the wild country and the trails through it, and who passes along them."]),
        [Vocation.Courtesan] = new("companion", ["I am a companion.", "I keep good company for those who can afford it: music, wit and conversation."]),
    };

    /// <summary>The vocations that keep a cover.</summary>
    public static IEnumerable<Vocation> Vocations => ByVocation.Keys;

    /// <summary>The cover of a vocation. Null for one that is socially accepted, and for none.</summary>
    public static Cover? Of(Vocation? vocation) => vocation is not null && ByVocation.TryGetValue(vocation, out var cover) ? cover : null;

    /// <summary>Whether a person keeps a cover over its work.</summary>
    public static bool Keeps(Person person) => Of(person.Vocation) is not null;

    /// <summary>
    /// Whether a person of a hidden trade has told the player the truth of its work: it has told
    /// of its work past the cover. It follows from the memory: nothing of it is stored.
    /// </summary>
    public static bool Confided(Person person, Memory? memory) => Keeps(person) && memory is not null && memory.ToldOf(Topic.Vocation) >= 2;

    /// <summary>
    /// The work of a person as the player knows it: its cover until it has confided, else the
    /// name of its vocation, in lower case. Null for a person without a vocation. A view and the
    /// words of a person read it, so that nothing shows the truth before the person told it.
    /// </summary>
    public static string? Shown(Person person, Memory? memory) =>
        person.Vocation is not { } work ? null
        : Of(work) is { } cover && !Confided(person, memory) ? cover.Name
        : work.Name.ToLowerInvariant();
}

/// <summary>
/// Talk by topics: the player asks a person of the settlement it is at about a topic, the rule
/// decides the facts, and the knowledge gains them as heard of. The facts are plain lines: an LLM
/// may put them into the words of the person, and decides nothing. A talk costs no time.
/// </summary>
/// <remarks>
/// A person offers the topics of its age and its vocation (<see cref="Offers"/>), and talks of
/// one where it has introduced itself and thinks well enough of the player (<see cref="Offered"/>).
/// It tells one thing of a topic at a time, in a fixed order, until it has no more: its memory
/// keeps how far it has come. How much one thing holds, and how many things a topic has, follow
/// the detail of the person (<see cref="DetailOf"/>): only what is told is learned. A person of a
/// hidden trade tells its cover first, and the truth of its work only once it likes the player
/// and they met on an earlier day (<see cref="Covers"/>): its list of its work grows at its end with the regard, and never
/// changes before it, so the memory stays a place in it. What a telling
/// reads of another kingdom takes that kingdom to Settled, so what the player learns does not
/// depend on what the world held.
/// </remarks>
public static class Talks
{
    /// <summary>One thing a person has to tell: the facts as plain lines, and what they teach.</summary>
    private sealed record Telling(IReadOnlyList<string> Lines, Action<Knowledge, int> Teach);

    private static readonly Action<Knowledge, int> Nothing = (_, _) => { };

    /// <summary>
    /// Whether a person ever offers a topic: by its age and its vocation. Nobody under the age of
    /// talking offers anything, a child nothing of the kingdom and beyond, only who has a
    /// vocation tells of it, and only who makes or sells something does business.
    /// </summary>
    public static bool Offers(Person person, Topic topic) =>
        person.HumanAge >= Rules.TalksFromAge
        && (topic == Topic.TheKingdom || topic == Topic.TheRoads || topic == Topic.TheKingdomsAround ? person.HumanAge >= Rules.KnowsTheKingdomFromAge
            : topic == Topic.Vocation ? person.Vocation is not null
            : topic != Topic.Business || Business.Does(person));

    /// <summary>
    /// Whether a person can tell anything of a topic it offers. Of the kingdoms around only who
    /// deals with far places can: the others are asked and say that they know nothing.
    /// </summary>
    public static bool CanTell(Person person, Topic topic) =>
        Offers(person, topic) && (topic != Topic.TheKingdomsAround || Rules.KnowsTheKingdomsAround(person));

    /// <summary>
    /// The topics a person offers the player now, in the order they are shown in, each open or
    /// closed: only the introduction is open until the person has introduced itself, and a topic
    /// is closed to somebody the person does not think well enough of (<see cref="Rules.RegardFor"/>).
    /// None for a person too young to talk.
    /// </summary>
    public static IReadOnlyList<Offer> Offered(Playthrough playthrough, World world, Person person)
    {
        var kingdom = world.Advance(person.Id.Kingdom, KingdomStage.Peopled);
        var level = Regards.Of(playthrough, kingdom, kingdom.Households[person.Household.Slot], person).Level;
        var introduced = playthrough.Memories.Of(person.Id)?.Introduced is not null;
        var child = person.HumanAge < world.Parameters.People.WorkingAge;
        return [.. Topic.Shown.Where(t => Offers(person, t)).Select(t => new Offer(t,
            t != Topic.Introduction && !introduced ? OfferState.NotIntroduced
            : level < Rules.RegardFor(t, child) ? OfferState.Regard
            : OfferState.Open))];
    }

    /// <summary>
    /// How much a person tells of a topic in one answer. It starts plain; dull Wits take a level
    /// and sharp Wits give one, and so does a topic of the field of its vocation. Of its work a
    /// master tells more and an apprentice less. A child is always brief, and nobody under 18
    /// tells in full.
    /// </summary>
    public static Detail DetailOf(Person person, Topic topic)
    {
        if (person.HumanAge < Rules.SpeaksBrieflyUnderAge) return Detail.Brief;
        var level = (int)Detail.Plain;
        if (person.Stats is { } stats)
        {
            var wits = stats.Of(Ability.Wits);
            level += wits >= Rules.SharpWits ? 1 : wits <= Rules.DullWits ? -1 : 0;
        }
        if (Rules.KnowsWell(person.Vocation, topic)) level++;
        if (topic == Topic.Vocation || topic == Topic.Business)
            level += person.Grade == Grade.Master ? 1 : person.Grade == Grade.Apprentice ? -1 : 0;
        return (Detail)Math.Clamp(level, (int)Detail.Brief, (int)(person.HumanAge < Rules.SpeaksInFullFromAge ? Detail.Plain : Detail.Full));
    }

    /// <summary>
    /// The player asks a person of the place it is at about a topic. The person is met by it.
    /// Where the topic is not open, the person refuses and nothing else changes. Where it has
    /// something more to tell, it tells the next thing: the knowledge gains it, and the memory of
    /// the person moves on. It is an action where the playthrough changed.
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

        if (Offered(playthrough, world, person).FirstOrDefault(o => o.Topic == topic) is not { Open: true }) return Answer(TalkResult.Refused, [], false, false);
        if (!CanTell(person, topic)) return Answer(TalkResult.Unknown, [], false, memory.Tell(topic, 0));

        var home = place.Kingdom.Households[person.Household.Slot];
        // A person of a hidden trade tells the truth of its work to somebody it likes, and not on the day they met.
        bool Candid() => memory.Visits >= Rules.CandidFromVisit && Regards.Of(playthrough, place.Kingdom, home, person).Level >= Rules.CandidFrom;
        var candid = Candid();
        // Nor does it hint at its trade elsewhere before it has been candid, or has told it.
        var tellsTrade = !Covers.Keeps(person) || candid || Covers.Confided(person, memory);
        var tellings = Tellings(world, place, person, topic, DetailOf(person, topic), candid, tellsTrade);
        var at = memory.ToldOf(topic);
        while (at < tellings.Count)
        {
            if (tellings[at++]() is not { } telling) continue;
            telling.Teach(playthrough.Knowledge, playthrough.Hour);
            memory.Tell(topic, at);
            if (topic == Topic.Introduction) memory.Introduced ??= playthrough.Hour;
            // Telling its cover gains regard: where that makes the person candid, the truth follows.
            var more = at < tellings.Count || (topic == Topic.Vocation && !candid && Covers.Keeps(person) && Candid());
            return Answer(TalkResult.Told, telling.Lines, more, true);
        }
        // The list of a person of a hidden trade is shorter while it is not candid: the memory never goes back.
        return Answer(TalkResult.NoMore, [], false, memory.Tell(topic, Math.Max(at, tellings.Count)));
    }

    /// <summary>
    /// What a person has to tell of a topic at a detail, in the order it tells it. A thing is made
    /// when it is told, and may turn out to be nothing: a kingdom across the border without a capital.
    /// Of its work a person of a hidden trade has its cover alone to tell until it is candid, and
    /// then the truth, its tools and its land after the cover.
    /// </summary>
    private static IReadOnlyList<Func<Telling?>> Tellings(World world, Place place, Person person, Topic topic, Detail detail, bool candid, bool tellsTrade)
    {
        var (kingdom, settlement, here) = (place.Kingdom, place.Settlement!, place.Hamlet.Site);
        var home = kingdom.Households[person.Household.Slot];
        var things = new List<Func<Telling?>>();
        string To(WorldPoint there) => $"to the {Compass.Of(here, there)}";
        WorldPoint SiteOf(HamletId hamlet) => world.Cells.Hamlets.Site(hamlet.Coord);
        Settlement? At(Kingdom k, HamletId hamlet) => k.Settlements.FirstOrDefault(s => s.Hamlet == hamlet);
        Faction? FactionOf(Household household) => household.Faction is { } of ? kingdom.Factions.FirstOrDefault(f => f.Id == of) : null;

        if (topic == Topic.Introduction)
        {
            things.Add(() =>
            {
                var lines = new List<string> { $"I am {person.Name}." };
                var (head, faction) = (home.Persons[0], detail == Detail.Full ? FactionOf(home) : null);
                var named = detail >= Detail.Plain && person.Role != HouseholdRole.Head && person.Role != HouseholdRole.Servant;
                if (detail >= Detail.Plain)
                {
                    lines.Add(RoleOf(person, head, home));
                    // A person of a hidden trade names its cover: the player is a new acquaintance here.
                    if (person.Vocation is { } work) lines.Add($"I am {Called(work)}.");
                }
                if (faction is not null) lines.Add($"My household belongs to {Words(faction)}.");
                return new Telling(lines, (known, hour) =>
                {
                    if (named) known.Learn(head.Id, Familiarity.HeardOf, hour);
                    if (faction is not null) known.Learn(faction.Id, Familiarity.HeardOf, hour);
                });
            });
        }
        else if (topic == Topic.ThisPlace)
        {
            var homes = kingdom.Households.Count(h => h.Settlement == settlement.Id);
            var lines = new List<string>
            {
                detail == Detail.Brief ? $"This is {settlement.Name}."
                : detail == Detail.Plain ? $"{settlement.Name} is {KindOf(settlement)} of {kingdom.Name}."
                : $"{settlement.Name} is {KindOf(settlement)} of {kingdom.Name}, with {settlement.Persons} persons in {homes} households.",
            };
            if (detail >= Detail.Plain && settlement.Temples.Count > 0) lines.Add($"It has {Listed(settlement.Temples.Select(t => t.Name))}.");
            things.Add(() => new Telling(lines, Nothing));
            // The households of standing: those of a faction and the rich ones, the richest first.
            foreach (var one in kingdom.Households.Where(h => h.Settlement == settlement.Id && (h.Faction is not null || h.Wealth == WealthLevel.Rich))
                         .OrderByDescending(h => h.Wealth.Value).ThenBy(h => h.Slot).Take(Rules.HouseholdsOfStandingAt(detail)))
            {
                var head = one.Persons[0];
                var faction = FactionOf(one);
                if (detail == Detail.Brief)
                    things.Add(() => new Telling([$"One of the leading households here is the household {one.Surname}."],
                        (known, hour) => known.Learn(one.Id, Familiarity.HeardOf, hour)));
                else
                    things.Add(() => new Telling(
                        [
                            $"One of the leading households here is the household {one.Surname}: it is {one.Wealth.Name.ToLowerInvariant()}{(faction is null ? "" : $", and belongs to {Words(faction)}")}.",
                            // Of a head of a hidden trade the town knows its cover.
                            $"Its head is {head.Name}{(head.Vocation is { } work ? $", {Called(work)}" : "")}.",
                        ],
                        (known, hour) =>
                        {
                            known.Learn(one.Id, Familiarity.HeardOf, hour);
                            known.Learn(head.Id, Familiarity.HeardOf, hour);
                        }));
            }
        }
        else if (topic == Topic.TheKingdom)
        {
            // Who rules is not told by somebody who is brief.
            var ruling = detail == Detail.Brief ? null : kingdom.Ruling;
            things.Add(() => new Telling([ruling is null ? $"This is {kingdom.Name}." : $"This is {kingdom.Name}, ruled by {Words(ruling)}."],
                (known, hour) =>
                {
                    if (ruling is not null) known.Learn(ruling.Id, Familiarity.HeardOf, hour);
                }));
            if (kingdom.Capital is { } capital)
                things.Add(() => new Telling([capital.Id == settlement.Id ? $"{capital.Name} is its capital." : $"Its capital is {capital.Name}, {To(SiteOf(capital.Hamlet))}."],
                    (known, hour) => Arrival.HearOf(known, world, capital.Id, hour)));
            if (detail >= Detail.Plain && kingdom.Wonder is { } wonder)
                things.Add(() => new Telling([$"It holds a wonder, {wonder.Type.Name}, {(wonder.Hamlet == place.Hamlet.Id ? "here" : To(SiteOf(wonder.Hamlet)))}."],
                    (known, hour) => Arrival.HearOf(known, world, new Position(kingdom.Id, wonder.Hamlet), hour)));
        }
        else if (topic == Topic.TheRoads)
        {
            foreach (var route in Network.RoutesAt(world, kingdom.Id, settlement.Hamlet).Take(Rules.RoutesAt(detail)))
                things.Add(() =>
                {
                    var (otherKingdom, otherHamlet) = route.From == settlement.Hamlet ? (route.ToKingdom, route.To) : (route.FromKingdom, route.From);
                    var there = world.Advance(otherKingdom, KingdomStage.Settled);
                    if (At(there, otherHamlet) is not { } end) return null;
                    return new Telling(
                        [detail == Detail.Brief ? $"{KindOf(route.Kind)} leads to {end.Name}."
                            : $"{KindOf(route.Kind)} leads to {end.Name}{(there.Id == kingdom.Id ? "" : $" in {there.Name}")}, {To(SiteOf(end.Hamlet))}."],
                        (known, hour) =>
                        {
                            known.Learn(RouteKey.Of(route), Familiarity.HeardOf, hour);
                            Arrival.HearOf(known, world, end.Id, hour);
                        });
                });
            if (things.Count == 0) things.Add(() => new Telling(["No road, river route or sea lane starts here."], Nothing));
        }
        else if (topic == Topic.TheKingdomsAround)
        {
            // The kingdoms a route of this kingdom leads into first, in the order of its routes, then the others that border it.
            var linked = kingdom.Routes.SelectMany(r => new[] { r.FromKingdom, r.ToKingdom }).Where(k => k != kingdom.Id).Distinct().ToList();
            foreach (var id in linked.Concat(KingdomStageRules.Bordering(kingdom.Id).Where(k => !linked.Contains(k)).OrderBy(k => k.Coord.Key)).Take(Rules.RoutesAt(detail)))
                things.Add(() =>
                {
                    var there = world.Advance(id, KingdomStage.Settled);
                    if (there.Capital is not { } capital || there.Name is null) return null;
                    var lines = new List<string> { $"{Capitalised(To(SiteOf(capital.Hamlet)))} lies {there.Name}." };
                    if (detail >= Detail.Plain) lines.Add($"Its capital is {capital.Name}.");
                    // The route across the border is told in full only.
                    var route = detail < Detail.Full ? null : kingdom.Routes.Concat(there.Routes).FirstOrDefault(r =>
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
                        if (detail >= Detail.Plain) Arrival.HearOf(known, world, capital.Id, hour);
                        if (ends is not [{ } a, { } b]) return;
                        known.Learn(RouteKey.Of(route!), Familiarity.HeardOf, hour);
                        Arrival.HearOf(known, world, a.Id, hour);
                        Arrival.HearOf(known, world, b.Id, hour);
                    });
                });
        }
        else if (topic == Topic.Vocation)
        {
            var work = person.Vocation!;
            var name = work.Name.ToLowerInvariant();
            // The work as it is: by its grade and its years, and in full what the vocation is, as the list of vocations says it.
            List<string> Truth(string opening)
            {
                var lines = new List<string> { opening };
                if (detail >= Detail.Plain) lines.Add(YearsLine(world, person, work));
                if (detail == Detail.Full) lines.Add($"{Capitalised(Article(name))} {name} {char.ToLowerInvariant(work.Description[0])}{work.Description[1..]}");
                return lines;
            }
            if (Covers.Of(work) is { } cover)
            {
                things.Add(() => new Telling(detail == Detail.Brief ? [cover.Lines[0]] : cover.Lines, Nothing));
                // Until it likes the player, the cover is all it has to tell of its work.
                if (!candid) return things;
                things.Add(() => new Telling(Truth($"I am in truth {WorkLine(person, work, detail)[5..]}"), Nothing));
            }
            else things.Add(() => new Telling(Truth(WorkLine(person, work, detail)), Nothing));
            var tools = work.Tools.Take(Rules.ToolsAt(detail)).Select(t => $"the {t.Name.ToLowerInvariant()}").ToList();
            if (tools.Count > 0) things.Add(() => new Telling([$"I work with {Listed(tools)}."], Nothing));
            // The land: what made the household richer or poorer where the person holds the vocation of its head, or else what the work needs.
            var land = person.Vocation == home.HeadVocation && home.Fortune is { } fortune
                ? fortune.Resource is { } found
                    ? fortune.Up ? $"There is plenty of {found.Name.ToLowerInvariant()} around here, which is good for my work."
                        : $"There is little {found.Name.ToLowerInvariant()} around here, which is hard on my work."
                    : fortune.Up ? "Trade is good here, which is good for my work." : "Trade is poor here, which is hard on my work."
                : work.MainResources.Count > 0 ? $"My work needs {Listed(work.MainResources.Select(r => r.Name.ToLowerInvariant()))}."
                : work.ByTrade ? "My work lives off the trade of the place."
                : null;
            if (detail >= Detail.Plain && land is not null) things.Add(() => new Telling([land], Nothing));
            // Last, so that a memory keeps its place: who knows the county tells it, and its land is explored (docs/plans/map-explored.md).
            if (Rules.KnowsTheCounty(work))
                things.Add(() => new Telling([$"I know every corner of {(place.County.Name is { } county ? county : "this county")}."], (known, hour) =>
                {
                    foreach (var hamlet in place.County.Hamlets)
                        if (!world.Cells.HamletShapeOf(hamlet.Id.Coord).Ocean)
                            Arrival.Explore(known, world, new Position(kingdom.Id, hamlet.Id), hour);
                }));
        }
        else if (topic == Topic.Business)
        {
            var goods = Business.GoodsOf(person.Vocation)!;
            things.Add(() => new Telling(detail == Detail.Brief ? [$"I sell {goods}."] : [$"I sell {goods}.", "I would gladly do business with you."], Nothing));
            if (detail == Detail.Full && Business.HasWorkshop(person)) things.Add(() => new Telling(["You could work in my workshop, for a fee."], Nothing));
        }
        else if (topic == Topic.Needs)
        {
            foreach (var line in Troubles.Of(world, kingdom, settlement, home, person, detail, tellsTrade))
                things.Add(() => new Telling([line], Nothing));
            if (things.Count == 0) things.Add(() => new Telling(["I have nothing to complain of."], Nothing));
        }
        return things;
    }

    /// <summary>What a person is in its household, as it says it: by the head, whom it names, unless it is the head or serves there.</summary>
    private static string RoleOf(Person person, Person head, Household home)
    {
        var he = person.Sex == Sex.Male;
        return person.Role == HouseholdRole.Head ? "I am the head of my household."
            : person.Role == HouseholdRole.Spouse ? $"I am the {(he ? "husband" : "wife")} of {head.Name}."
            : person.Role == HouseholdRole.Child ? $"I am a {(he ? "son" : "daughter")} of {head.Name}."
            : person.Role == HouseholdRole.Parent ? $"I am the {(he ? "father" : "mother")} of {head.Name}."
            : person.Role == HouseholdRole.Sibling ? $"I am a {(he ? "brother" : "sister")} of {head.Name}."
            : $"I serve in the household {home.Surname}.";
    }

    /// <summary>A vocation as a person names it to a stranger, with an article: its cover where it keeps one, "a traveller", else "a smith".</summary>
    private static string Called(Vocation work)
    {
        var name = Covers.Of(work)?.Name ?? work.Name.ToLowerInvariant();
        return $"{Article(name)} {name}";
    }

    /// <summary>
    /// What a person says its work is: "I am a smith.", and from plain up by its grade: "I am a
    /// master smith." or "I am learning to be a smith.". Never "journeyman": the years say how
    /// long it has done the work (<see cref="YearsLine"/>).
    /// </summary>
    private static string WorkLine(Person person, Vocation work, Detail detail)
    {
        var name = work.Name.ToLowerInvariant();
        return detail >= Detail.Plain && person.Grade == Grade.Master ? $"I am a master {name}."
            : detail >= Detail.Plain && person.Grade == Grade.Apprentice ? $"I am learning to be {Article(name)} {name}."
            : $"I am {Article(name)} {name}.";
    }

    /// <summary>How long a person has done its work, in the years of its race, or that it took the work up only this year.</summary>
    private static string YearsLine(World world, Person person, Vocation work)
    {
        var (human, race) = YearsOfWork(world, person, work);
        return human < Rules.NewToWorkUnderYears || race < 1 ? "I took up this work only this year."
            : race == 1 ? "I have done this work for a year."
            : $"I have done this work for {race} years.";
    }

    /// <summary>
    /// The years a person has done its work: in human years since the working age or the first
    /// age of the vocation, whichever is later, and in the years of its race, which a person says:
    /// its age less the first age of its race at the human age it began at.
    /// </summary>
    public static (int Human, int Race) YearsOfWork(World world, Person person, Vocation work)
    {
        var began = Math.Max(world.Parameters.People.WorkingAge, work.FromAge);
        var human = Math.Max(0, person.HumanAge - began);
        return (human, Math.Max(0, person.Age - person.Race.FirstAgeOf(person.HumanAge - human)));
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
