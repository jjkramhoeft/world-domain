using System.Globalization;
using model;
using Play;
using Portraits;
using Voices;
using WorldGenerator;

// The lines of a talk in the words of a person, written on ComfyUI (docs/plans/first-play.md, "The LLM").
//   check                                              is ComfyUI up, and can it run each workflow of text
//   prompt  <kingdom i> <j> <household> [slot]         the text a line of the person is written from, without ComfyUI
//   talk    <kingdom i> <j> <household> [slot] [topic] what the person tells of a topic, as facts and in its words
//   measure [persons]                                  every topic asked of some persons of the capital of the kingdom (0, 0)
// Options: --seed <world seed>  --host <address>  --workflow <id>  --tellings <number> for talk: how many times the topic is asked
// The topics: introduction, thisPlace, theKingdom, theRoads, theKingdomsAround, vocation, business, howYouFare (the needs).
// The person has introduced itself and the stranger has come back often, so that every topic is open that the regard can open.

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var words = new List<string>();
var options = new Dictionary<string, string>();
for (var n = 0; n < args.Length; n++)
{
    if (!args[n].StartsWith("--", StringComparison.Ordinal)) words.Add(args[n]);
    else if (n + 1 < args.Length) options[args[n][2..]] = args[++n];
    else return Fail($"The option {args[n]} needs a value.");
}
if (words.Count == 0) return Usage();

var address = options.GetValueOrDefault("host") ?? Environment.GetEnvironmentVariable(ComfyClient.AddressVariable) ?? ComfyClient.DefaultAddress;
using var comfy = new ComfyClient(address);
var workflow = options.TryGetValue("workflow", out var named) ? TextWorkflow.Find(named) : TextWorkflow.Default;
if (workflow is null) return Fail($"There is no workflow '{named}'. The workflows: {string.Join(", ", TextWorkflow.All.Select(w => w.Id))}.");
var voice = new Voice(comfy, workflow);
var world = World.Create(options.GetValueOrDefault("seed") ?? Seed.DefaultText);

switch (words[0])
{
    case "check":
    {
        if (await comfy.VersionAsync() is not { } version) return Fail($"ComfyUI does not answer at {comfy.Address}.");
        Console.WriteLine($"ComfyUI {version} is up at {comfy.Address}.");
        var ready = true;
        foreach (var one in TextWorkflow.All)
        {
            var missing = one.Unknown().Select(u => $"the input or node {u} in its file")
                .Concat(await comfy.MissingAsync(one.Load(), one.Fills)).ToList();
            Console.WriteLine($"  {one.Id}: {(missing.Count == 0 ? "ready" : "lacks " + string.Join(", ", missing))}");
            ready &= missing.Count == 0;
        }
        return ready ? 0 : 1;
    }
    case "prompt":
    {
        if (Find() is not { } found) return 1;
        Console.WriteLine($"{found.Person.Name} ({found.Person.Id})\n\nThe system text:\n{TalkPrompt.System(found.Speaker)}\n\nThe prompt, with a fact:\n"
            + TalkPrompt.Prompt(Topic.TheKingdom.Question, [$"This is {found.Kingdom.Name}."]));
        return 0;
    }
    case "talk":
    {
        if (Find() is not { } found) return 1;
        var topic = Topic.FromId(words.ElementAtOrDefault(5)) ?? Topic.ThisPlace;
        var tellings = options.TryGetValue("tellings", out var given) ? int.Parse(given, CultureInfo.InvariantCulture) : 1;
        var playthrough = PlaythroughAt(found.Kingdom, found.Settlement, found.Person);
        var speaker = found.Speaker with { Detail = Talks.DetailOf(found.Person, topic) };
        var before = new List<string>();
        Console.WriteLine($"{found.Person.Name}, {found.Person.Age}, {found.Person.Vocation?.Name.ToLowerInvariant() ?? "no vocation"}, in {found.Settlement.Name}, tells {speaker.Detail.ToString().ToLowerInvariant()}\nThe stranger asks: {topic.Question}\n");
        for (var n = 0; n < tellings; n++)
        {
            var told = Talks.Ask(playthrough, world, found.Person.Id, topic);
            if (told.Result != TalkResult.Told)
            {
                Console.WriteLine(told.Result == TalkResult.Unknown ? "It knows nothing of that." : told.Result == TalkResult.Refused ? "It does not talk of that with the stranger." : "It has no more to tell of that.");
                break;
            }
            var worded = await voice.SayAsync(speaker with { Before = before.TakeLast(Speaker.MostBefore).ToList() }, topic.Question, told.Lines,
                t => Draws.SeedOf(playthrough.Seed, Draws.LinePurpose, playthrough.Actions, t), n > 0);
            if (worded is not null) before.Add(worded.Line);
            Console.WriteLine($"The facts: {string.Join(" ", told.Lines)}");
            Console.WriteLine(worded is null ? $"No line: {voice.Why}\n" : $"The line:  {worded.Line}\n           ({worded.Seconds:0.0} s, {(worded.Tries == 1 ? "the first try" : $"try {worded.Tries}")})\n");
        }
        return 0;
    }
    case "measure":
    {
        var kingdom = world.Advance(new KingdomId(0, 0), KingdomStage.Peopled);
        var capital = kingdom.Capital!;
        var most = words.Count > 1 ? int.Parse(words[1], CultureInfo.InvariantCulture) : 12;
        // Persons of as many vocations as there are, and one who knows of the kingdoms around first.
        var persons = kingdom.Households.Where(h => h.Settlement == capital.Id).SelectMany(h => h.Persons).Where(p => p.HumanAge >= Rules.TalksFromAge)
            .GroupBy(p => p.Vocation).Select(g => g.First()).OrderBy(p => Rules.KnowsTheKingdomsAround(p) ? 0 : 1).ThenBy(p => p.Id.Household.Slot).Take(most).ToList();
        var (lines, first, second, none, seconds, word, stiff) = (0, 0, 0, 0, new List<double>(), 0, 0);
        foreach (var person in persons)
        {
            var home = kingdom.Households[person.Household.Slot];
            var who = Speaker.Of(person, home, capital, kingdom);
            var playthrough = PlaythroughAt(kingdom, capital, person);
            // What the person said before goes with every line, as in the game.
            var before = new List<string>();
            Console.WriteLine($"── {person.Name}, {person.HumanAge}, {person.Vocation?.Name.ToLowerInvariant() ?? "no vocation"}: {string.Join(", ", who.Traits)}{(who.Holds is null ? "" : $"; holds: {who.Holds}")}");
            foreach (var topic in Topic.Shown)
            {
                var speaker = who with { Detail = Talks.DetailOf(person, topic) };
                for (Told told; (told = Talks.Ask(playthrough, world, person.Id, topic)).Result == TalkResult.Told;)
                {
                    var more = playthrough.Memories.Of(person.Id)!.ToldOf(topic) > 1;
                    var worded = await voice.SayAsync(speaker with { Before = before.TakeLast(Speaker.MostBefore).ToList() }, topic.Question, told.Lines,
                        t => Draws.SeedOf(playthrough.Seed, Draws.LinePurpose, playthrough.Actions, t), more);
                    if (worded is not null) before.Add(worded.Line);
                    lines++;
                    Console.WriteLine($"   facts: {string.Join(" ", told.Lines)}");
                    if (worded is null)
                    {
                        none++;
                        Console.WriteLine($"   NONE:  {voice.Why}");
                        if (voice.Why?.StartsWith("ComfyUI does not answer", StringComparison.Ordinal) == true) return Fail(voice.Why);
                        continue;
                    }
                    if (worded.Tries == 1) first++; else second++;
                    seconds.Add(worded.Seconds);
                    if (worded.Line == string.Join(" ", told.Lines)) word++;
                    if (Voice.Recites(told.Lines, worded.Line)) stiff++;
                    Console.WriteLine($"   line{(worded.Tries == 1 ? " " : worded.Tries.ToString())}: {worded.Line}");
                }
            }
        }
        seconds.Sort();
        Console.WriteLine($"\n{lines} answers of {persons.Count} persons: {first} lines at the first try, {second} at a later one, {none} without a line. {word} lines are the facts word for word, {stiff} hold a fact as it is written.");
        if (seconds.Count > 0) Console.WriteLine($"Seconds for a line: least {seconds[0]:0.0}, median {seconds[seconds.Count / 2]:0.0}, most {seconds[^1]:0.0}.");
        return 0;
    }
    default:
        return Usage();
}

// A playthrough that stands in a settlement, for the rule of the talk: who plays it does not matter to what a person tells.
Playthrough PlaythroughAt(Kingdom kingdom, Settlement settlement, Person person)
{
    var player = new Player(Race.All[0], Sex.Female, 30, 30, 170, 65, Reason.All[0], WealthLevel.Common, null, null, null, null, null, null, null, null, [], "Stranger", 0, 0);
    var sheet = new Sheet(null, null, null, new Dictionary<string, int>(), new Dictionary<string, int>(), new Dictionary<string, int>(), new Dictionary<string, int>());
    var creation = new Creation(player, sheet, new HouseholdId(kingdom.Id, 0), Relation.Child, "Nobody", null, new Story([], [], false, false));
    var playthrough = new Playthrough(FoundationRef.Of(world.Foundation), 1, creation, new Position(kingdom.Id, settlement.Hamlet), new Knowledge());
    // The person knows the stranger well by now: it has said who it is, and the stranger has come back on many days.
    playthrough.Memories.Put(person.Id, new Memory(0, 0, settlement.Hamlet, new Dictionary<string, int> { [Topic.Vocation.Id] = 0 }, introduced: 0, visits: 9, lastDay: 1));
    return playthrough;
}

(Person Person, Speaker Speaker, Kingdom Kingdom, Settlement Settlement)? Find()
{
    if (words.Count < 4 || !int.TryParse(words[1], out var i) || !int.TryParse(words[2], out var j) || !int.TryParse(words[3], out var household))
    {
        Usage();
        return null;
    }
    var slot = words.Count > 4 && int.TryParse(words[4], out var s) ? s : 0;
    var kingdom = world.Advance(new KingdomId(i, j), KingdomStage.Peopled);
    if (household < 0 || household >= kingdom.Households.Count || slot < 0 || slot >= kingdom.Households[household].Persons.Count)
    {
        Fail($"{kingdom.Name} has no person {slot} in a household {household}: it has {kingdom.Households.Count} households.");
        return null;
    }
    var home = kingdom.Households[household];
    var settlement = kingdom.Settlements.First(x => x.Id == home.Settlement);
    return (home.Persons[slot], Speaker.Of(home.Persons[slot], home, settlement, kingdom), kingdom, settlement);
}

static int Usage()
{
    Console.Error.WriteLine("check | prompt <kingdom i> <j> <household> [slot] | talk <kingdom i> <j> <household> [slot] [topic] | measure [persons]");
    Console.Error.WriteLine("Options: --seed <world seed>  --host <address>  --workflow <id>  --tellings <number>");
    return 2;
}

static int Fail(string message)
{
    Console.Error.WriteLine(message);
    return 1;
}
