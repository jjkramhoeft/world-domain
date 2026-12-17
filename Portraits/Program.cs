using model;
using Portraits;
using WorldGenerator;

// The pictures of a person: its portrait, and a full-body picture made from the portrait. And the picture of the
// coat of arms of a kingdom.
//   check                                        is ComfyUI up, and can it run each workflow
//   prompt   <kingdom i> <j> <household> [slot]  the two texts of a person, without ComfyUI
//   portrait <kingdom i> <j> <household> [slot]  the portrait: the stored one, or a new one
//   fullbody <kingdom i> <j> <household> [slot]  the full-body picture, made from the portrait: the stored one, or a new one
//   coat     <kingdom i> <j>                     the coat of arms of the kingdom: the stored picture, or a new one
//   prompt   <kingdom i> <j>                     the blazon and the text of the coat of arms, without ComfyUI
// Options: --seed <world seed>  --host <address>  --out <folder>  --workflow <id>  --picture-seed <number>
//          --style <id>  --background <id>  the image style and the image background of the foundation
//          --again makes the picture even when it is stored
//          --facets <compassion>,<honesty>,<greed>  on prompt and portrait: the person with another face, to try the
//          words of an expression. The portrait is kept under a name of its own and is not the portrait of the person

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
World? world = null;

switch (words[0])
{
    case "check":
        return await Check(ImageWorkflow.All) ? 0 : 1;
    case "prompt" when words.Count == 3:
    {
        if (Coat() is not { } coat) return 1;
        Console.WriteLine($"{coat.Kingdom.Name} ({coat.Kingdom.Id})\n{coat.Arms.Blazon}\n\nCoat of arms:\n{CoatPrompt.Coat(coat.Arms, world!.Foundation)}");
        return 0;
    }
    case "coat":
    {
        var workflow = options.TryGetValue("workflow", out var id) ? ImageWorkflow.Find(id) : ImageWorkflow.ForPortrait;
        if (workflow is null) return Fail($"There is no workflow '{id}'. The workflows: {string.Join(", ", ImageWorkflow.All.Select(w => w.Id))}.");
        if (workflow.NeedsPortrait) return Fail($"The workflow '{workflow.Id}' needs a portrait.");
        if (Coat() is not { } coat) return 1;

        var store = new PictureStore(comfy, options.GetValueOrDefault("out") ?? PictureStore.DefaultFolder());
        var started = DateTime.UtcNow;
        try
        {
            var picture = (await store.CoatAsync(world!.Foundation, coat.Kingdom.Id, coat.Kingdom.Name ?? "", coat.Arms,
                options.ContainsKey("again"), workflow, options.TryGetValue("picture-seed", out var given) ? uint.Parse(given) : null))!;
            Console.WriteLine($"{coat.Kingdom.Name}, {coat.Arms.Blazon}: {Path.GetFullPath(picture.File)} ({(picture.Made ? $"made, {picture.Why}, {(DateTime.UtcNow - started).TotalSeconds:0} s" : "stored")})");
            return 0;
        }
        catch (PictureUnavailableException e)
        {
            return Fail($"{e.Message} Give the address of ComfyUI with --host or in {ComfyClient.AddressVariable}.");
        }
    }
    case "prompt":
    {
        if (Person() is not { } person) return 1;
        if (!Facets(person, out var sitter)) return 1;
        Console.WriteLine($"{person.Name} ({person.Id})\n\nPortrait:\n{PicturePrompt.Portrait(sitter, world!.Foundation)}\n\nFull body:\n{PicturePrompt.FullBody(sitter, world.Foundation)}");
        return 0;
    }
    case "portrait" when options.ContainsKey("facets"):
    {
        // The person with another face, to try the words of an expression: kept under a name of its own and made with
        // the same seed whatever the three numbers are, so that two of them differ by their text alone.
        if (Person() is not { } person) return 1;
        if (!Facets(person, out var sitter)) return 1;
        var store = new PictureStore(comfy, options.GetValueOrDefault("out") ?? PictureStore.DefaultFolder());
        var name = $"try-{person.Id.Kingdom.Coord.I}-{person.Id.Kingdom.Coord.J}-{person.Id.Household.Slot}-{person.Id.Slot}-{sitter.Compassion}-{sitter.Honesty}-{sitter.Greed}"
            .Replace("--", "-m");
        var started = DateTime.UtcNow;
        try
        {
            var picture = (await store.PortraitOfAsync(world!.Foundation, name, $"{person.Name}, with the facets {options["facets"]}", sitter))!;
            Console.WriteLine($"{person.Name}: {Path.GetFullPath(picture.File)} ({(picture.Made ? $"made, {picture.Why}, {(DateTime.UtcNow - started).TotalSeconds:0} s" : "stored")})");
            return 0;
        }
        catch (PictureUnavailableException e)
        {
            return Fail($"{e.Message} Give the address of ComfyUI with --host or in {ComfyClient.AddressVariable}.");
        }
    }
    case "portrait":
    case "fullbody":
    {
        var full = words[0] == "fullbody";
        var workflow = options.TryGetValue("workflow", out var id) ? ImageWorkflow.Find(id) : full ? ImageWorkflow.ForFullBody : ImageWorkflow.ForPortrait;
        if (workflow is null) return Fail($"There is no workflow '{id}'. The workflows: {string.Join(", ", ImageWorkflow.All.Select(w => w.Id))}.");
        if (workflow.NeedsPortrait != full) return Fail($"The workflow '{workflow.Id}' {(full ? "takes no portrait" : "needs a portrait")}.");
        if (Person() is not { } person) return 1;

        var store = new PictureStore(comfy, options.GetValueOrDefault("out") ?? PictureStore.DefaultFolder());
        var started = DateTime.UtcNow;
        try
        {
            var picture = await store.GetAsync(world!.Foundation, person, full ? PictureKind.FullBody : PictureKind.Portrait,
                options.ContainsKey("again"), workflow, options.TryGetValue("picture-seed", out var given) ? uint.Parse(given) : null);
            Console.WriteLine($"{person.Name}: {Path.GetFullPath(picture.File)} ({(picture.Made ? $"made, {picture.Why}, {(DateTime.UtcNow - started).TotalSeconds:0} s" : "stored")})");
            return 0;
        }
        catch (PictureUnavailableException e)
        {
            return Fail($"{e.Message} Give the address of ComfyUI with --host or in {ComfyClient.AddressVariable}.");
        }
    }
    default:
        return Usage();
}

string SeedText() => options.GetValueOrDefault("seed") ?? Seed.DefaultText;

Person? Person()
{
    if (words.Count is < 4 or > 5 || words.Skip(1).Any(w => !int.TryParse(w, out _)))
    {
        Usage();
        return null;
    }
    var at = words.Skip(1).Select(int.Parse).ToList();
    if (TheWorld() is not { } made) return null;
    var kingdom = made.Advance(new KingdomId(at[0], at[1]), KingdomStage.Peopled);
    var slot = at.Count > 3 ? at[3] : 0;
    var person = kingdom.Households.ElementAtOrDefault(at[2])?.Persons.ElementAtOrDefault(slot);
    if (at[2] < 0 || slot < 0 || person is null)
        Fail($"{kingdom.Name} has {kingdom.Households.Count} households, and no person {slot} in a household {at[2]}.");
    return person;
}

// The sitter of a person, with the three facets of --facets in place of its own: Compassion, Honesty and Greed.
bool Facets(Person person, out Sitter sitter)
{
    sitter = Sitter.Of(person);
    if (!options.TryGetValue("facets", out var given)) return true;
    var parts = given.Split(',');
    if (parts.Length != 3 || parts.Any(p => !int.TryParse(p, out var v) || v < Facet.Lowest || v > Facet.Highest))
    {
        Fail($"--facets takes three numbers from {Facet.Lowest} to {Facet.Highest}: Compassion, Honesty and Greed, as in --facets 80,50,20.");
        return false;
    }
    sitter = sitter with { Compassion = int.Parse(parts[0]), Honesty = int.Parse(parts[1]), Greed = int.Parse(parts[2]) };
    return true;
}

// The kingdom the words name, with its coat of arms. The coat is a fact of the Planned stage.
(Kingdom Kingdom, CoatOfArms Arms)? Coat()
{
    if (words.Count != 3 || words.Skip(1).Any(w => !int.TryParse(w, out _)))
    {
        Usage();
        return null;
    }
    if (TheWorld() is not { } made) return null;
    var kingdom = made.Advance(new KingdomId(int.Parse(words[1]), int.Parse(words[2])), KingdomStage.Planned);
    if (kingdom.Arms is { } arms) return (kingdom, arms);
    Fail($"The kingdom {kingdom.Id} has no ruling faction and no coat of arms.");
    return null;
}

// The world of the seed, with the image style and the image background the options name.
World? TheWorld()
{
    if (world is not null) return world;
    ImageStyle? style = null;
    ImageBackground? background = null;
    if (options.TryGetValue("style", out var styleId) && !ImageStyle.TryFromId(styleId, out style))
    {
        Fail($"There is no image style '{styleId}'. The image styles: {string.Join(", ", ImageStyle.All.Select(s => s.Id))}.");
        return null;
    }
    if (options.TryGetValue("background", out var backgroundId) && !ImageBackground.TryFromId(backgroundId, out background))
    {
        Fail($"There is no image background '{backgroundId}'. The image backgrounds: {string.Join(", ", ImageBackground.All.Select(b => b.Id))}.");
        return null;
    }
    return world = World.Create(SeedText(), imageStyle: style, imageBackground: background);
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
        Portraits coat     <kingdom i> <kingdom j>
        Portraits prompt   <kingdom i> <kingdom j>
        Options: --seed <world seed>  --host <ComfyUI address>  --out <folder>  --workflow <id>  --picture-seed <number>  --again
                 --style <image style id>  --background <image background id>
                 --facets <compassion>,<honesty>,<greed>  the person with another face (prompt and portrait)
        """);
    return 2;
}

int Fail(string why)
{
    Console.Error.WriteLine(why);
    return 1;
}
