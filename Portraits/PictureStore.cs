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
/// per person and kind with a text file beside it that says what it was made from. A picture
/// is made once. It is made again only when what it would be made from has changed, when its
/// portrait is new, or when it is asked for again. Pictures are made one at a time.
/// </summary>
public sealed class PictureStore(ComfyClient comfy, string folder)
{
    /// <summary>The environment variable that names the folder of the store.</summary>
    public const string FolderVariable = "PICTURES_FOLDER";

    // A full-body picture made with the seed of its portrait comes out as the portrait again: each has its own.
    private const uint PortraitSeedPurpose = 0x7b01;
    private const uint FullBodySeedPurpose = 0x7b02;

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
    /// <param name="again">Make the picture even when it is stored. The portrait of a full-body picture is not made again.</param>
    /// <param name="workflow">The workflow, when not the first of its kind.</param>
    /// <param name="pictureSeed">The seed of the picture, when not the one of the person.</param>
    /// <exception cref="PictureUnavailableException">ComfyUI is not there or cannot run the workflow.</exception>
    public async Task<StoredPicture> GetAsync(string worldSeed, Person person, PictureKind kind,
        bool again = false, ImageWorkflow? workflow = null, uint? pictureSeed = null, CancellationToken stop = default)
    {
        var full = kind == PictureKind.FullBody;
        workflow ??= full ? ImageWorkflow.ForFullBody : ImageWorkflow.ForPortrait;
        if (workflow.NeedsPortrait != full)
            throw new ArgumentException($"The workflow '{workflow.Id}' {(full ? "takes no portrait" : "needs a portrait")}.", nameof(workflow));

        await one.WaitAsync(stop);
        try
        {
            var portrait = full ? await OneAsync(worldSeed, person, PictureKind.Portrait, ImageWorkflow.ForPortrait, null, false, null, stop) : null;
            return await OneAsync(worldSeed, person, kind, workflow, pictureSeed, again, portrait, stop);
        }
        finally
        {
            one.Release();
        }
    }

    private async Task<StoredPicture> OneAsync(string worldSeed, Person person, PictureKind kind, ImageWorkflow workflow,
        uint? pictureSeed, bool again, StoredPicture? portrait, CancellationToken stop)
    {
        var file = FileOf(worldSeed, person.Id, kind);
        var textFile = Path.ChangeExtension(file, ".txt");
        var prompt = kind == PictureKind.FullBody ? PicturePrompt.FullBody(person) : PicturePrompt.Portrait(person);
        var seed = pictureSeed ?? SeedOf(worldSeed, person.Id, kind);
        // The text file says what the picture was made from: the picture is reused while that is what it would be made from now.
        var text = $"{person.Name} ({person.Id})\nworkflow {workflow.Id}, picture seed {seed}\n\n{prompt}\n";

        var why = again ? "asked for again"
            : !File.Exists(file) ? "not stored"
            : portrait is { Made: true } ? "its portrait is new"
            : !File.Exists(textFile) || await File.ReadAllTextAsync(textFile, stop) != text ? "its text, workflow or seed has changed"
            : null;
        if (why is null) return new(file, false, null);

        if (await Comfy.VersionAsync(stop) is null)
            throw new PictureUnavailableException($"ComfyUI does not answer at {Comfy.Address}.");
        if (await Comfy.MissingAsync(workflow, stop) is { Count: > 0 } missing)
            throw new PictureUnavailableException($"ComfyUI at {Comfy.Address} cannot run the workflow {workflow.Id}. It lacks {string.Join(", ", missing)}.");

        var name = Path.GetFileNameWithoutExtension(file);
        var uploaded = portrait is null ? null
            : await Comfy.UploadAsync(await File.ReadAllBytesAsync(portrait.File, stop), $"world-domain-{Seed.FromText(worldSeed).Text}-{Path.GetFileName(portrait.File)}", stop);
        var picture = await Comfy.MakeAsync(workflow.Fill(prompt, seed, $"world-domain/{name}", uploaded), Wait, stop);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        await File.WriteAllBytesAsync(file, picture, stop);
        await File.WriteAllTextAsync(textFile, text, stop);
        return new(file, true, why);
    }
}
