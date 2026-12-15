using System.Text.Json.Nodes;
using Portraits;

namespace Voices;

/// <summary>
/// A workflow of ComfyUI that writes a text, as <see cref="ImageWorkflow"/> is one that makes a
/// picture: the file ComfyUI exported in its API format, and where a line sets its inputs in it.
/// A new model is a new export and a new entry. Keep an export as exported.
/// </summary>
public sealed record TextWorkflow
{
    /// <summary>Qwen3-VL 4B as a text model, through the node that generates text from a CLIP model.</summary>
    public static readonly TextWorkflow Qwen3Vl = new()
    {
        Id = "qwen3vl-text",
        Template = "Qwen3-VL 4B: Generate Text",
        File = "llm_qwen3vl_text_gen.json",
        System = new("14", "value"),
        Prompt = new("13", "value"),
        Seed = new("16", "value"),
        Temperature = new("15", "value"),
        Output = "7",
    };

    public static readonly IReadOnlyList<TextWorkflow> All = [Qwen3Vl];

    /// <summary>The workflow of a line where none is named: the first.</summary>
    public static TextWorkflow Default => All[0];

    public static TextWorkflow? Find(string id) => All.FirstOrDefault(w => w.Id == id);

    public required string Id { get; init; }

    /// <summary>What the workflow is, in words.</summary>
    public required string Template { get; init; }

    /// <summary>The file of the export, embedded from <c>docs/</c>.</summary>
    public required string File { get; init; }

    /// <summary>Where the system text goes: who speaks, and how.</summary>
    public required NodeInput System { get; init; }

    /// <summary>Where the prompt goes: what is asked, and the facts to tell.</summary>
    public required NodeInput Prompt { get; init; }

    public required NodeInput Seed { get; init; }

    /// <summary>Where the temperature goes. Null for a workflow that has one of its own.</summary>
    public NodeInput? Temperature { get; init; }

    /// <summary>The node whose text is the answer.</summary>
    public required string Output { get; init; }

    public JsonObject Load()
    {
        var name = $"Voices.Workflows.{File}";
        using var stream = typeof(TextWorkflow).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"The workflow '{Id}' has no embedded file '{File}'.");
        return JsonNode.Parse(stream)!.AsObject();
    }

    /// <summary>The workflow with the texts and the seed of one line in it. The export is not changed.</summary>
    /// <param name="temperature">The temperature of the line, where it is not that of the export.</param>
    public JsonObject Fill(string system, string prompt, uint seed, double? temperature = null)
    {
        var workflow = Load();
        Set(workflow, System, system);
        Set(workflow, Prompt, prompt);
        Set(workflow, Seed, seed);
        if (temperature is { } t && Temperature is not null) Set(workflow, Temperature, t);
        return workflow;
    }

    /// <summary>The inputs and the node the entry names that its file does not have: empty for an entry that fits its export.</summary>
    public IReadOnlyList<string> Unknown()
    {
        var workflow = Load();
        var unknown = new[] { System, Prompt, Seed, Temperature }.OfType<NodeInput>()
            .Where(i => workflow[i.Node]?["inputs"]?.AsObject().ContainsKey(i.Input) != true).Select(i => $"{i.Node}.{i.Input}").ToList();
        if (!workflow.ContainsKey(Output)) unknown.Add(Output);
        return unknown;
    }

    /// <summary>Whether a line fills an input: its value in the export need not be one ComfyUI knows.</summary>
    public bool Fills(string node, string input) =>
        new[] { System, Prompt, Seed, Temperature }.OfType<NodeInput>().Contains(new NodeInput(node, input));

    private void Set(JsonObject workflow, NodeInput at, JsonNode? value)
    {
        if (workflow[at.Node]?["inputs"] is not JsonObject inputs || !inputs.ContainsKey(at.Input))
            throw new InvalidOperationException($"The workflow '{Id}' has no input '{at.Input}' on a node '{at.Node}'.");
        inputs[at.Input] = value;
    }
}
