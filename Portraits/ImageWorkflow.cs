using System.Text.Json.Nodes;

namespace Portraits;

/// <summary>One input of one node of a workflow: where a value of a picture is set.</summary>
public sealed record NodeInput(string Node, string Input);

/// <summary>
/// A ComfyUI workflow a picture can be made with, and the list of them. A workflow is a file as
/// ComfyUI exports it in its API format, with its models and its settings, kept as exported: an
/// entry only names the inputs a picture sets in it. To change the model, export another workflow
/// and add an entry; no other code names a node or a model.
/// </summary>
public sealed record ImageWorkflow
{
    /// <summary>The portrait of a person, from the text alone.</summary>
    public static readonly ImageWorkflow Flux3KleinTextToImage = new()
    {
        Id = "flux3-klein-t2i",
        Template = "FLUX 3 Image Klein Distilled: Text to Image",
        File = "image_flux3_klein_distilled_t2i.json",
        Prompt = new("28", "value"),
        Seed = new("18:7", "seed"),
        FilePrefix = new("9", "filename_prefix"),
        AspectRatio = new("19", "aspect_ratio"),
    };

    /// <summary>A full-body picture of a person, from the text and its portrait.</summary>
    public static readonly ImageWorkflow Flux3KleinImageEdit = new()
    {
        Id = "flux3-klein-edit",
        Template = "FLUX 3 Image Klein Distilled: Image Edit",
        File = "image_flux3_klein_distilled_image_edit.json",
        Prompt = new("4", "text"),
        Seed = new("7", "seed"),
        FilePrefix = new("9", "filename_prefix"),
        Portrait = new("11", "image"),
        PortraitWord = "<ref_image_0>",
    };

    /// <summary>Every workflow. The first that fits a picture is the one it is made with by default.</summary>
    public static readonly IReadOnlyList<ImageWorkflow> All = [Flux3KleinTextToImage, Flux3KleinImageEdit];

    /// <summary>The first workflow for a portrait: one that needs no picture.</summary>
    public static ImageWorkflow ForPortrait => All.First(w => !w.NeedsPortrait);

    /// <summary>The first workflow for a full-body picture: one that is given the portrait.</summary>
    public static ImageWorkflow ForFullBody => All.First(w => w.NeedsPortrait);

    public static ImageWorkflow? Find(string id) => All.FirstOrDefault(w => w.Id == id);

    /// <summary>The name the workflow is asked for by.</summary>
    public required string Id { get; init; }

    /// <summary>The ComfyUI template the file was exported from.</summary>
    public required string Template { get; init; }

    /// <summary>The file of the workflow, embedded in the assembly.</summary>
    public required string File { get; init; }

    /// <summary>Where the text of the picture goes.</summary>
    public required NodeInput Prompt { get; init; }

    /// <summary>Where the seed of the picture goes.</summary>
    public required NodeInput Seed { get; init; }

    /// <summary>Where the name ComfyUI saves the picture under goes.</summary>
    public required NodeInput FilePrefix { get; init; }

    /// <summary>Where the name of the portrait goes, as ComfyUI holds it after the upload. Null for a workflow that takes none.</summary>
    public NodeInput? Portrait { get; init; }

    /// <summary>The word the model of the workflow knows the portrait by in the text. Null for a workflow that takes none.</summary>
    public string? PortraitWord { get; init; }

    /// <summary>Whether the workflow makes its picture from a portrait.</summary>
    public bool NeedsPortrait => Portrait is not null;

    /// <summary>
    /// Where the shape of the picture goes, by the words ComfyUI has for it: null for a workflow
    /// whose pictures have one shape. A picture that names no shape keeps the one of the export.
    /// </summary>
    public NodeInput? AspectRatio { get; init; }

    /// <summary>The shape of a wide picture, as the resolution node of ComfyUI names it.</summary>
    public const string Wide = "16:9 (Widescreen)";

    /// <summary>The workflow as it was exported.</summary>
    public JsonObject Load()
    {
        var name = $"Portraits.Workflows.{File}";
        using var stream = typeof(ImageWorkflow).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"The workflow '{Id}' has no embedded file '{File}'.");
        return JsonNode.Parse(stream)!.AsObject();
    }

    /// <summary>
    /// The workflow of one picture: the exported workflow with the text, the seed and the name
    /// to save under, and the name of the uploaded portrait where the workflow takes one.
    /// </summary>
    /// <param name="aspectRatio">The shape of the picture, where it is not that of the export: <see cref="Wide"/>.</param>
    public JsonObject Fill(string prompt, uint seed, string filePrefix, string? portrait = null, string? aspectRatio = null)
    {
        if (aspectRatio is not null && AspectRatio is null)
            throw new ArgumentException($"The workflow '{Id}' makes pictures of one shape.", nameof(aspectRatio));
        if (NeedsPortrait != portrait is not null)
            throw new ArgumentException($"The workflow '{Id}' {(NeedsPortrait ? "needs" : "takes no")} portrait.", nameof(portrait));
        var workflow = Load();
        Set(workflow, Prompt, PortraitWord is null ? prompt : prompt.Replace(PicturePrompt.PortraitMark, PortraitWord, StringComparison.Ordinal));
        Set(workflow, Seed, seed);
        Set(workflow, FilePrefix, filePrefix);
        if (Portrait is not null) Set(workflow, Portrait, portrait);
        if (aspectRatio is not null) Set(workflow, AspectRatio!, aspectRatio);
        return workflow;
    }

    /// <summary>The inputs the entry names that the exported workflow does not have. Empty for a sound entry.</summary>
    public IReadOnlyList<NodeInput> Unknown()
    {
        var workflow = Load();
        return new[] { Prompt, Seed, FilePrefix, Portrait, AspectRatio }.OfType<NodeInput>()
            .Where(i => workflow[i.Node]?["inputs"]?.AsObject().ContainsKey(i.Input) != true).ToList();
    }

    private void Set(JsonObject workflow, NodeInput at, JsonNode? value)
    {
        if (workflow[at.Node]?["inputs"] is not JsonObject inputs || !inputs.ContainsKey(at.Input))
            throw new InvalidOperationException($"The workflow '{Id}' has no input '{at.Input}' on a node '{at.Node}'.");
        inputs[at.Input] = value;
    }
}
