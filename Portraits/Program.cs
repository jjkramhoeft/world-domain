using model;
using Portraits;
using WorldGenerator;
using WorldGenerator.Basics;

// The pictures of a person: its portrait, and a full-body picture made from the portrait.
//   check                                        is ComfyUI up, and can it run each workflow
//   prompt   <kingdom i> <j> <household> [slot]  the two texts of a person, without ComfyUI
//   portrait <kingdom i> <j> <household> [slot]  the portrait: the stored one, or a new one
//   fullbody <kingdom i> <j> <household> [slot]  the full-body picture, made from the portrait: the stored one, or a new one
// Options: --seed <world seed>  --host <address>  --out <folder>  --workflow <id>  --picture-seed <number>
//          --again makes the picture even when it is stored

// A full-body picture made with the seed of its portrait comes out as the portrait again: each has its own.
const uint PortraitSeedPurpose = 0x7b01;
const uint FullBodySeedPurpose = 0x7b02;

var words = new List<string>();
var options = new Dictionary<string, string>();
for (var n = 0; n < args.Length; n++)
{
    if (!args[n].StartsWith("--", StringComparison.Ordinal)) words.Add(args[n]);
    else if (args[n] == "--again") options["again"] = "";
    else if (n + 1 < args.Length) options[args[n][2..]] = args[++n];
    else return Fail($"The option {args[n]} needs a value.");
}
if (words.Count == 0) return Usage();

var address = options.GetValueOrDefault("host") ?? Environment.GetEnvironmentVariable(ComfyClient.AddressVariable) ?? ComfyClient.DefaultAddress;
using var comfy = new ComfyClient(address);

switch (words[0])
{
    case "check":
        return await Check(ImageWorkflow.All) ? 0 : 1;
    case "prompt":
    {
        if (Person() is not { } person) return 1;
        Console.WriteLine($"{person.Name} ({person.Id})\n\nPortrait:\n{PicturePrompt.Portrait(person)}\n\nFull body:\n{PicturePrompt.FullBody(person)}");
        return 0;
    }
    case "portrait":
    case "fullbody":
    {
        var full = words[0] == "fullbody";
        var workflow = options.TryGetValue("workflow", out var id) ? ImageWorkflow.Find(id) : full ? ImageWorkflow.ForFullBody : ImageWorkflow.ForPortrait;
        if (workflow is null) return Fail($"There is no workflow '{id}'. The workflows: {string.Join(", ", ImageWorkflow.All.Select(w => w.Id))}.");
        if (workflow.NeedsPortrait != full) return Fail($"The workflow '{workflow.Id}' {(full ? "takes no portrait" : "needs a portrait")}.");
        if (Person() is not { } person) return 1;

        var portrait = full ? await Picture(person, ImageWorkflow.ForPortrait, false, null) : null;
        if (full && portrait is null) return 1;
        return await Picture(person, workflow, full, portrait) is null ? 1 : 0;
    }
    default:
        return Usage();
}

// The picture of a person, from the folder of the world seed when it is there and still the picture that would be
// made now, and from ComfyUI when not. A picture that was made is told from one that was found by its second value.
// Null when ComfyUI cannot make it.
async Task<(string File, bool Made)?> Picture(Person person, ImageWorkflow workflow, bool full, (string File, bool Made)? portrait)
{
    var folder = Path.Combine(options.GetValueOrDefault("out") ?? "pictures", SeedText());
    var name = $"K{person.Id.Kingdom.Coord.I}_{person.Id.Kingdom.Coord.J}-H{person.Id.Household.Slot}-P{person.Slot}";
    var file = Path.Combine(folder, $"{name}-{(full ? "fullbody" : "portrait")}.png");
    var textFile = Path.ChangeExtension(file, ".txt");

    var prompt = full ? PicturePrompt.FullBody(person) : PicturePrompt.Portrait(person);
    var seed = options.TryGetValue("picture-seed", out var given) ? uint.Parse(given) : PictureSeed(person.Id, full ? FullBodySeedPurpose : PortraitSeedPurpose);
    // The text file says what the picture was made from: the picture is reused while that is what it would be made from now.
    var text = $"{person.Name} ({person.Id})\nworkflow {workflow.Id}, picture seed {seed}\n\n{prompt}\n";

    var why = options.ContainsKey("again") && full == (words[0] == "fullbody") ? "asked for again"
        : !File.Exists(file) ? null
        : portrait is { Made: true } ? "its portrait is new"
        : !File.Exists(textFile) || await File.ReadAllTextAsync(textFile) != text ? "its text, workflow or seed has changed"
        : "";
    if (why == "")
    {
        Console.WriteLine($"{person.Name}: {Path.GetFullPath(file)} (stored)");
        return (file, false);
    }

    if (!await Check([workflow])) return null;
    var uploaded = portrait is { } from ? await comfy.UploadAsync(await File.ReadAllBytesAsync(from.File), $"world-domain-{SeedText()}-{name}-portrait.png") : null;
    var started = DateTime.UtcNow;
    var picture = await comfy.MakeAsync(workflow.Fill(prompt, seed, $"world-domain/{name}-{(full ? "fullbody" : "portrait")}", uploaded), TimeSpan.FromMinutes(10));
    Directory.CreateDirectory(folder);
    await File.WriteAllBytesAsync(file, picture);
    await File.WriteAllTextAsync(textFile, text);
    Console.WriteLine($"{person.Name}: {Path.GetFullPath(file)} ({(why is null ? "made" : $"made again: {why}")}, {(DateTime.UtcNow - started).TotalSeconds:0} s)");
    return (file, true);
}

string SeedText() => options.GetValueOrDefault("seed") ?? Seed.DefaultText;

// The same person gets the same picture: the seed of a picture follows from the world and the identity of the person.
uint PictureSeed(PersonId id, uint purpose)
{
    var world = Seed.FromText(SeedText()).Value;
    var kingdom = Hashing.Hash4(world, purpose, id.Kingdom.Coord.I, id.Kingdom.Coord.J);
    return Hashing.Hash4(kingdom, purpose, id.Household.Slot, id.Slot);
}

Person? Person()
{
    if (words.Count is < 4 or > 5 || words.Skip(1).Any(w => !int.TryParse(w, out _)))
    {
        Usage();
        return null;
    }
    var at = words.Skip(1).Select(int.Parse).ToList();
    var kingdom = World.Create(SeedText()).Advance(new KingdomId(at[0], at[1]), KingdomStage.Peopled);
    var slot = at.Count > 3 ? at[3] : 0;
    var person = kingdom.Households.ElementAtOrDefault(at[2])?.Persons.ElementAtOrDefault(slot);
    if (at[2] < 0 || slot < 0 || person is null)
        Fail($"{kingdom.Name} has {kingdom.Households.Count} households, and no person {slot} in a household {at[2]}.");
    return person;
}

async Task<bool> Check(IReadOnlyList<ImageWorkflow> workflows)
{
    if (await comfy.VersionAsync() is not { } version)
    {
        Fail($"ComfyUI does not answer at {comfy.Address}. Give its address with --host or in {ComfyClient.AddressVariable}.");
        return false;
    }
    Console.WriteLine($"ComfyUI {version} is up at {comfy.Address}, with {await comfy.QueuedAsync()} pictures queued.");
    var ready = true;
    foreach (var workflow in workflows)
    {
        var missing = await comfy.MissingAsync(workflow);
        Console.WriteLine(missing.Count == 0 ? $"  {workflow.Id}: ready" : $"  {workflow.Id}: not ready, ComfyUI lacks");
        foreach (var m in missing) Console.WriteLine($"    {m}");
        ready &= missing.Count == 0;
    }
    return ready;
}

int Usage()
{
    Console.Error.WriteLine("""
        Portraits check
        Portraits prompt   <kingdom i> <kingdom j> <household> [person slot]
        Portraits portrait <kingdom i> <kingdom j> <household> [person slot]
        Portraits fullbody <kingdom i> <kingdom j> <household> [person slot]
        Options: --seed <world seed>  --host <ComfyUI address>  --out <folder>  --workflow <id>  --picture-seed <number>  --again
        """);
    return 2;
}

int Fail(string why)
{
    Console.Error.WriteLine(why);
    return 1;
}
