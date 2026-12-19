using model;
using WorldGenerator.Basics;

namespace Portraits;

/// <summary>The two pictures of a person.</summary>
public enum PictureKind
{
    /// <summary>The head and the shoulders, from the text alone.</summary>
    Portrait,

    /// <summary>The whole figure, made from the portrait.</summary>
    FullBody,
}

/// <summary>A picture in the store: its file, and why it was made now. <see cref="Made"/> is false for one that was found.</summary>
public sealed record StoredPicture(string File, bool Made, string? Why);

/// <summary>ComfyUI is not there, or lacks what a workflow needs: the picture cannot be made now.</summary>
public sealed class PictureUnavailableException(string message) : Exception(message);

/// <summary>
/// The pictures of the persons, kept as files: a folder per world seed, and in it a picture
/// per person and kind with a text file beside it that says what it was made from. The
/// picture of the coat of arms of a kingdom is kept the same way. A picture
/// is made once. It is made again only when what it would be made from has changed, when its
/// portrait is new, or when it is asked for again. Pictures are made one at a time, and a stored
/// picture is found at once, also while another is being made.
/// </summary>
public sealed partial class PictureStore(ComfyClient comfy, string folder)
{
    /// <summary>The environment variable that names the folder of the store.</summary>
    public const string FolderVariable = "PICTURES_FOLDER";

    // A full-body picture made with the seed of its portrait comes out as the portrait again: each has its own.
    private const uint PortraitSeedPurpose = 0x7b01;
    private const uint FullBodySeedPurpose = 0x7b02;
    // The portrait of a sitter that is no person of the world.
    private const uint SitterSeedPurpose = 0x7b03;
    // The coat of arms of a kingdom.
    private const uint CoatSeedPurpose = 0x7b04;
    // The picture of a place: a hamlet.
    private const uint PlaceSeedPurpose = 0x7b05;
    // The full-body picture of a sitter that is no person of the world: not the seed of its portrait.
    private const uint SitterFullBodySeedPurpose = 0x7b06;

    private static readonly TimeSpan Wait = TimeSpan.FromMinutes(10);

    private readonly SemaphoreSlim one = new(1, 1);

    public ComfyClient Comfy { get; } = comfy;

    public string Folder { get; } = folder;

    /// <summary>
    /// The folder of the store when none is given: the one the environment names, or
    /// <c>pictures</c> beside the solution, found from the current folder upwards, so that
    /// every project of the solution shares one store. Without a solution, <c>pictures</c> in
    /// the current folder.
    /// </summary>
    public static string DefaultFolder()
    {
        if (Environment.GetEnvironmentVariable(FolderVariable) is { Length: > 0 } named) return named;
        for (var at = new DirectoryInfo(Directory.GetCurrentDirectory()); at is not null; at = at.Parent)
            if (at.EnumerateFiles("*.slnx").Any()) return Path.Combine(at.FullName, "pictures");
        return Path.GetFullPath("pictures");
    }

    /// <summary>The file a picture of a person is kept in, whether it is there or not.</summary>
    public string FileOf(string worldSeed, PersonId id, PictureKind kind) =>
        Path.Combine(Folder, Seed.FromText(worldSeed).Text,
            $"K{id.Kingdom.Coord.I}_{id.Kingdom.Coord.J}-H{id.Household.Slot}-P{id.Slot}-{(kind == PictureKind.FullBody ? "fullbody" : "portrait")}.png");

    /// <summary>
    /// The seed a picture of a person is made with: it follows from the world and the identity
    /// of the person, so the same person gets the same picture.
    /// </summary>
    public static uint SeedOf(string worldSeed, PersonId id, PictureKind kind)
    {
        var purpose = kind == PictureKind.FullBody ? FullBodySeedPurpose : PortraitSeedPurpose;
        var kingdom = Hashing.Hash4(Seed.FromText(worldSeed).Value, purpose, id.Kingdom.Coord.I, id.Kingdom.Coord.J);
        return Hashing.Hash4(kingdom, purpose, id.Household.Slot, id.Slot);
    }

    /// <summary>
    /// The picture of a person: the stored one, or a new one from ComfyUI. A full-body picture
    /// is made from the portrait, which is made first when it is not there.
    /// </summary>
    /// <param name="foundation">The foundation of the world of the person: its seed, and the style and the background of its pictures.</param>
    /// <param name="again">Make the picture even when it is stored. The portrait of a full-body picture is not made again.</param>
    /// <param name="workflow">The workflow, when not the first of its kind.</param>
    /// <param name="pictureSeed">The seed of the picture, when not the one of the person.</param>
    /// <exception cref="PictureUnavailableException">ComfyUI is not there or cannot run the workflow.</exception>
    public async Task<StoredPicture> GetAsync(Foundation foundation, Person person, PictureKind kind,
        bool again = false, ImageWorkflow? workflow = null, uint? pictureSeed = null, CancellationToken stop = default)
    {
        var full = kind == PictureKind.FullBody;
        workflow ??= full ? ImageWorkflow.ForFullBody : ImageWorkflow.ForPortrait;
        if (workflow.NeedsPortrait != full)
            throw new ArgumentException($"The workflow '{workflow.Id}' {(full ? "takes no portrait" : "needs a portrait")}.", nameof(workflow));

        // A stored portrait is found without waiting for the picture that is being made.
        if (!full && await OneAsync(foundation, person, kind, workflow, pictureSeed, again, null, false, stop) is { } found) return found;
        await one.WaitAsync(stop);
        try
        {
            var portrait = full ? await OneAsync(foundation, person, PictureKind.Portrait, ImageWorkflow.ForPortrait, null, false, null, true, stop) : null;
            return (await OneAsync(foundation, person, kind, workflow, pictureSeed, again, portrait, true, stop))!;
        }
        finally
        {
            one.Release();
        }
    }

    /// <summary>
    /// One picture at a time: a stored picture is found at once, also while another is being
    /// made, and only a picture that must be made waits its turn.
    /// </summary>
    /// <param name="store">The picture, found only (false) or made where it must be (true).</param>
    private async Task<StoredPicture?> InTurnAsync(bool make, Func<bool, Task<StoredPicture?>> store, CancellationToken stop)
    {
        if (await store(false) is { } found) return found;
        if (!make) return null;
        await one.WaitAsync(stop);
        try
        {
            return await store(true);
        }
        finally
        {
            one.Release();
        }
    }

    /// <summary>
    /// The portrait of a sitter that is no person of the world, such as the player of the start
    /// demo: the stored one, or a new one from ComfyUI. It is kept in the folder of the world
    /// under its name, one picture per name: a sitter that has changed takes the place of the
    /// one before.
    /// </summary>
    /// <param name="name">What the file is named by: letters, digits and hyphens.</param>
    /// <param name="label">Who the sitter is, for the text file.</param>
    /// <param name="roll">Which picture of the sitter: another number gives another picture of the same text.</param>
    /// <param name="make">False to get the stored picture only: null when there is none of this sitter and roll.</param>
    /// <exception cref="PictureUnavailableException">ComfyUI is not there or cannot run the workflow.</exception>
    public async Task<StoredPicture?> PortraitOfAsync(Foundation foundation, string name, string label, Sitter sitter,
        int roll = 0, bool make = true, CancellationToken stop = default)
    {
        if (name.Length == 0 || name.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-'))
            throw new ArgumentException("The name of a picture holds letters, digits and hyphens only.", nameof(name));
        var file = Path.Combine(Folder, foundation.Seed.Text, $"{name}-portrait.png");
        var seed = Hashing.Hash4(foundation.Seed.Value, SitterSeedPurpose, roll, 0);
        return await InTurnAsync(make, making => StoreAsync(foundation, file, label, PicturePrompt.Portrait(sitter, foundation), seed, ImageWorkflow.ForPortrait, false, null, making, stop), stop);
    }

    /// <summary>The file a picture of a sitter that is no person of the world is kept in under its name, whether it is there or not.</summary>
    public string FileOfSitter(string worldSeed, string name, PictureKind kind) =>
        Path.Combine(Folder, Seed.FromText(worldSeed).Text, $"{name}-{(kind == PictureKind.FullBody ? "fullbody" : "portrait")}.png");

    /// <summary>
    /// The full-body picture of a sitter that is no person of the world, made from its stored
    /// portrait (<see cref="PortraitOfAsync"/>): the stored one, or a new one from ComfyUI. It is
    /// kept under the name of the portrait, one per world, and is made again once that portrait
    /// is new. A portrait is never made here.
    /// </summary>
    /// <param name="name">The name the portrait is kept under: letters, digits and hyphens.</param>
    /// <param name="label">Who the sitter is, for the text file.</param>
    /// <param name="make">False to get the stored picture only: null when there is none, or it is older than its portrait.</param>
    /// <returns>Null also where the sitter has no stored portrait.</returns>
    /// <exception cref="PictureUnavailableException">ComfyUI is not there or cannot run the workflow.</exception>
    public async Task<StoredPicture?> FullBodyOfAsync(Foundation foundation, string name, string label, Sitter sitter,
        bool make = true, CancellationToken stop = default)
    {
        if (name.Length == 0 || name.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-'))
            throw new ArgumentException("The name of a picture holds letters, digits and hyphens only.", nameof(name));
        var worldSeed = foundation.Seed.Text;
        var portraitFile = FileOfSitter(worldSeed, name, PictureKind.Portrait);
        if (!File.Exists(portraitFile)) return null;
        var file = FileOfSitter(worldSeed, name, PictureKind.FullBody);
        var seed = Hashing.Hash4(foundation.Seed.Value, SitterFullBodySeedPurpose, 0, 0);
        var portrait = new StoredPicture(portraitFile, false, null);
        return await InTurnAsync(make, making => StoreAsync(foundation, file, $"{label}, full body", PicturePrompt.FullBody(sitter, foundation), seed,
            ImageWorkflow.ForFullBody, false, portrait, making, stop), stop);
    }

    /// <summary>
    /// The stored picture of a person, found without waiting for the picture that is being made
    /// and never made: null where it is not stored, or where it is no longer what it would be
    /// made from now. A full-body picture is found only beside its stored portrait.
    /// </summary>
    public async Task<StoredPicture?> StoredAsync(Foundation foundation, Person person, PictureKind kind, CancellationToken stop = default)
    {
        var portrait = await OneAsync(foundation, person, PictureKind.Portrait, ImageWorkflow.ForPortrait, null, false, null, false, stop);
        if (kind == PictureKind.Portrait || portrait is null) return portrait;
        return await OneAsync(foundation, person, PictureKind.FullBody, ImageWorkflow.ForFullBody, null, false, portrait, false, stop);
    }

    /// <summary>The file the picture of the coat of arms of a kingdom is kept in, whether it is there or not.</summary>
    public string CoatFileOf(string worldSeed, KingdomId id) =>
        Path.Combine(Folder, Seed.FromText(worldSeed).Text, $"K{id.Coord.I}_{id.Coord.J}-coat.png");

    /// <summary>The seed the picture of the coat of arms of a kingdom is made with: it follows from the world and the kingdom.</summary>
    public static uint CoatSeedOf(string worldSeed, KingdomId id) =>
        Hashing.Hash4(Seed.FromText(worldSeed).Value, CoatSeedPurpose, id.Coord.I, id.Coord.J);

    /// <summary>
    /// The picture of the coat of arms of a kingdom: the stored one, or a new one from ComfyUI,
    /// made from the text alone with the workflow of a portrait.
    /// </summary>
    /// <param name="foundation">The foundation of the world of the kingdom: its seed, and the style and the background of its pictures.</param>
    /// <param name="label">Whose coat it is, for the text file.</param>
    /// <param name="again">Make the picture even when it is stored.</param>
    /// <param name="workflow">The workflow, when not the first that takes no portrait.</param>
    /// <param name="pictureSeed">The seed of the picture, when not the one of the kingdom.</param>
    /// <param name="make">False to get the stored picture only: null when there is none of this coat.</param>
    /// <exception cref="PictureUnavailableException">ComfyUI is not there or cannot run the workflow.</exception>
    public async Task<StoredPicture?> CoatAsync(Foundation foundation, KingdomId id, string label, CoatOfArms arms,
        bool again = false, ImageWorkflow? workflow = null, uint? pictureSeed = null, bool make = true, CancellationToken stop = default)
    {
        workflow ??= ImageWorkflow.ForPortrait;
        if (workflow.NeedsPortrait)
            throw new ArgumentException($"The workflow '{workflow.Id}' needs a portrait.", nameof(workflow));
        var worldSeed = foundation.Seed.Text;
        return await InTurnAsync(make, making => StoreAsync(foundation, CoatFileOf(worldSeed, id), $"{label}: {arms.Blazon}", CoatPrompt.Coat(arms, foundation),
                pictureSeed ?? CoatSeedOf(worldSeed, id), workflow, again, null, making, stop), stop);
    }

    /// <summary>The file the picture of a place is kept in, whether it is there or not.</summary>
    public string PlaceFileOf(string worldSeed, HamletId hamlet) =>
        Path.Combine(Folder, Seed.FromText(worldSeed).Text, $"H{hamlet.Coord.I}_{hamlet.Coord.J}-place.png");

    /// <summary>The seed the picture of a place is made with: it follows from the world and the hamlet.</summary>
    public static uint PlaceSeedOf(string worldSeed, HamletId hamlet) =>
        Hashing.Hash4(Seed.FromText(worldSeed).Value, PlaceSeedPurpose, hamlet.Coord.I, hamlet.Coord.J);

    /// <summary>
    /// The picture of a place: the stored one, or a new one from ComfyUI, made from the text alone
    /// as a wide picture. It is kept by the world and the hamlet, so every playthrough of a
    /// world shares it.
    /// </summary>
    /// <param name="label">What the place is, for the text file.</param>
    /// <param name="prompt">The text of the picture: <see cref="PlacePrompt"/>.</param>
    /// <param name="again">Make the picture even when it is stored.</param>
    /// <param name="make">False to get the stored picture only: null when there is none of this place.</param>
    /// <exception cref="PictureUnavailableException">ComfyUI is not there or cannot run the workflow.</exception>
    public async Task<StoredPicture?> PlaceAsync(Foundation foundation, HamletId hamlet, string label, string prompt,
        bool again = false, bool make = true, CancellationToken stop = default)
    {
        var workflow = ImageWorkflow.All.First(w => !w.NeedsPortrait && w.AspectRatio is not null);
        var worldSeed = foundation.Seed.Text;
        return await InTurnAsync(make, making => StoreAsync(foundation, PlaceFileOf(worldSeed, hamlet), label, prompt, PlaceSeedOf(worldSeed, hamlet), workflow, again, null, making, stop,
                ImageWorkflow.Wide), stop);
    }

    private async Task<StoredPicture?> OneAsync(Foundation foundation, Person person, PictureKind kind, ImageWorkflow workflow,
        uint? pictureSeed, bool again, StoredPicture? portrait, bool make, CancellationToken stop)
    {
        var worldSeed = foundation.Seed.Text;
        var prompt = kind == PictureKind.FullBody ? PicturePrompt.FullBody(person, foundation) : PicturePrompt.Portrait(person, foundation);
        var seed = pictureSeed ?? SeedOf(worldSeed, person.Id, kind);
        return await StoreAsync(foundation, FileOf(worldSeed, person.Id, kind), $"{person.Name} ({person.Id})", prompt, seed, workflow, again, portrait, make, stop);
    }

    /// <summary>The picture in a file: the stored one while it is what it would be made from now, a new one otherwise. Null when it would be made and <paramref name="make"/> is false.</summary>
    /// <param name="aspectRatio">The shape of the picture, where it is not that of the workflow. The text file names it.</param>
    private async Task<StoredPicture?> StoreAsync(Foundation foundation, string file, string label, string prompt, uint seed, ImageWorkflow workflow,
        bool again, StoredPicture? portrait, bool make, CancellationToken stop, string? aspectRatio = null)
    {
        var worldSeed = foundation.Seed.Text;
        var textFile = Path.ChangeExtension(file, ".txt");
        // The text file says what the picture was made from: the picture is reused while that is what it would be made from now.
        // A full-body picture names the portrait it was made from by a fingerprint of its file, so a new portrait makes it old.
        var made = $"{label}\nworkflow {workflow.Id}, picture seed {seed}{(aspectRatio is null ? "" : $", {aspectRatio}")}";
        var text = portrait is null ? $"{made}\n\n{prompt}\n" : $"{made}, portrait {await FingerprintAsync(portrait.File, stop)}\n\n{prompt}\n";
        var stored = File.Exists(file) && File.Exists(textFile) ? await File.ReadAllTextAsync(textFile, stop) : null;

        // A full-body picture stored before its portrait was named in its text file: made from this portrait when it is not older.
        var unnamed = $"{made}\n\n{prompt}\n";
        if (portrait is { Made: false } && stored == unnamed && File.GetLastWriteTimeUtc(file) >= File.GetLastWriteTimeUtc(portrait.File))
        {
            await File.WriteAllTextAsync(textFile, text, stop);
            stored = text;
        }

        var why = again ? "asked for again"
            : !File.Exists(file) ? "not stored"
            : portrait is { Made: true } ? "its portrait is new"
            : stored == text ? null
            : portrait is not null && stored is not null && PortraitMark().Replace(stored, "", 1) == unnamed ? "its portrait is new"
            : "its text, workflow or seed has changed";
        if (why is null) return new(file, false, null);
        if (!make) return null;

        if (await Comfy.VersionAsync(stop) is null)
            throw new PictureUnavailableException($"ComfyUI does not answer at {Comfy.Address}.");
        if (await Comfy.MissingAsync(workflow, stop) is { Count: > 0 } missing)
            throw new PictureUnavailableException($"ComfyUI at {Comfy.Address} cannot run the workflow {workflow.Id}. It lacks {string.Join(", ", missing)}.");

        var name = Path.GetFileNameWithoutExtension(file);
        var uploaded = portrait is null ? null
            : await Comfy.UploadAsync(await File.ReadAllBytesAsync(portrait.File, stop), $"world-domain-{Seed.FromText(worldSeed).Text}-{Path.GetFileName(portrait.File)}", stop);
        var picture = await Comfy.MakeAsync(workflow.Fill(prompt, seed, $"world-domain/{name}", uploaded, aspectRatio), Wait, stop);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        // The picture takes its place whole: a stored picture is read without waiting for the one that is being made.
        await File.WriteAllBytesAsync(file + ".new", picture, stop);
        File.Move(file + ".new", file, true);
        await File.WriteAllTextAsync(textFile, text, stop);
        return new(file, true, why);
    }

    /// <summary>What a text file names the portrait by: the first 16 hex digits of the SHA-256 of its file.</summary>
    private static async Task<string> FingerprintAsync(string file, CancellationToken stop)
    {
        await using var stream = File.OpenRead(file);
        return Convert.ToHexStringLower(await System.Security.Cryptography.SHA256.HashDataAsync(stream, stop))[..16];
    }

    [System.Text.RegularExpressions.GeneratedRegex(", portrait [0-9a-f]+")]
    private static partial System.Text.RegularExpressions.Regex PortraitMark();
}
