using System.Net.Http.Json;
using System.Text.Json.Nodes;

namespace Portraits;

/// <summary>
/// The ComfyUI machine: whether it is up, whether it can run a workflow, and the making of one
/// picture. It knows nothing of persons or prompts, and of a workflow only what ComfyUI itself
/// says of its nodes.
/// </summary>
public sealed class ComfyClient(string address) : IDisposable
{
    /// <summary>
    /// The address when none is given: the ComfyUI machine of the local network. ComfyUI listens
    /// there on 0.0.0.0, which is every address of that machine and not one a client can call.
    /// </summary>
    public const string DefaultAddress = "http://192.168.0.191:8188";

    /// <summary>The environment variable that names the address.</summary>
    public const string AddressVariable = "COMFYUI_URL";

    private readonly HttpClient http = new() { BaseAddress = new Uri(address.TrimEnd('/') + "/"), Timeout = TimeSpan.FromSeconds(30) };

    public string Address { get; } = address.TrimEnd('/');

    public void Dispose() => http.Dispose();

    /// <summary>The version of ComfyUI when it is up and answers. Null when it does not.</summary>
    public async Task<string?> VersionAsync(CancellationToken stop = default)
    {
        try
        {
            using var quick = CancellationTokenSource.CreateLinkedTokenSource(stop);
            quick.CancelAfter(TimeSpan.FromSeconds(5));
            var stats = await http.GetFromJsonAsync<JsonObject>("system_stats", quick.Token);
            return stats?["system"]?["comfyui_version"]?.GetValue<string>() ?? "unknown";
        }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException or System.Text.Json.JsonException)
        {
            stop.ThrowIfCancellationRequested();
            return null;
        }
    }

    /// <summary>How many pictures ComfyUI is making or has waiting.</summary>
    public async Task<int> QueuedAsync(CancellationToken stop = default)
    {
        var queue = await http.GetFromJsonAsync<JsonObject>("queue", stop);
        return (queue?["queue_running"]?.AsArray().Count ?? 0) + (queue?["queue_pending"]?.AsArray().Count ?? 0);
    }

    /// <summary>
    /// What a workflow needs that this ComfyUI does not have: a type of node that is not
    /// installed, or a value that is not among the choices of its input, which for a loader is
    /// a model file. Empty when the workflow can run. It says that the models are installed,
    /// not that they are in memory: ComfyUI loads a model with the first picture that needs it.
    /// </summary>
    public Task<IReadOnlyList<string>> MissingAsync(ImageWorkflow workflow, CancellationToken stop = default) =>
        // The portrait is uploaded with the picture: the file the export names need not be there.
        MissingAsync(workflow.Load(), (id, name) => workflow.Portrait == new NodeInput(id, name), stop);

    /// <summary>What an exported workflow needs that this ComfyUI does not have, whatever it makes: a picture or a text.</summary>
    /// <param name="given">The inputs a run fills in: the value the export holds for them need not be there.</param>
    public async Task<IReadOnlyList<string>> MissingAsync(JsonObject workflow, Func<string, string, bool>? given = null, CancellationToken stop = default)
    {
        var missing = new List<string>();
        var types = new Dictionary<string, JsonObject?>();
        foreach (var (id, node) in workflow)
        {
            var type = node!["class_type"]!.GetValue<string>();
            if (!types.TryGetValue(type, out var info))
            {
                var answer = await http.GetFromJsonAsync<JsonObject>($"object_info/{Uri.EscapeDataString(type)}", stop);
                types[type] = info = answer?[type] as JsonObject;
                if (info is null) missing.Add($"the node type {type}");
            }
            if (info is null) continue;

            foreach (var (name, value) in node["inputs"]!.AsObject())
            {
                if (given?.Invoke(id, name) == true) continue;
                if (value is not JsonValue held || !held.TryGetValue<string>(out var text)) continue;
                if (Choices(info, name) is { Count: > 0 } choices && !choices.Contains(text))
                    missing.Add($"'{text}' for the input {name} of the node {id} ({type})");
            }
        }
        return missing;
    }

    /// <summary>The values an input of a node type can take. Null when it takes any.</summary>
    private static HashSet<string>? Choices(JsonObject info, string input)
    {
        var spec = (info["input"]?["required"]?[input] ?? info["input"]?["optional"]?[input]) as JsonArray;
        if (spec is null || spec.Count == 0) return null;
        // ComfyUI writes a choice as [[values]] or as ["COMBO", { "options": [values] }].
        var values = spec[0] as JsonArray ?? (spec.Count > 1 ? spec[1]?["options"] as JsonArray : null);
        return values?.Where(v => v is JsonValue).Select(v => v!.ToString()).ToHashSet();
    }

    /// <summary>Gives ComfyUI a picture to make another from. The answer is the name ComfyUI holds it under.</summary>
    public async Task<string> UploadAsync(byte[] png, string name, CancellationToken stop = default)
    {
        using var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(png);
        file.Headers.ContentType = new("image/png");
        form.Add(file, "image", name);
        form.Add(new StringContent("true"), "overwrite");
        using var response = await http.PostAsync("upload/image", form, stop);
        response.EnsureSuccessStatusCode();
        var answer = await response.Content.ReadFromJsonAsync<JsonObject>(stop);
        var held = answer!["name"]!.GetValue<string>();
        return answer["subfolder"]?.GetValue<string>() is { Length: > 0 } folder ? $"{folder}/{held}" : held;
    }

    /// <summary>
    /// Makes one picture: queues the filled workflow, waits until ComfyUI is done with it and
    /// fetches the picture. Throws when ComfyUI refuses the workflow, fails at it or takes
    /// longer than the wait.
    /// </summary>
    public async Task<byte[]> MakeAsync(JsonObject workflow, TimeSpan wait, CancellationToken stop = default)
    {
        var done = await RunAsync(workflow, wait, TimeSpan.FromSeconds(1), stop);
        var image = done["outputs"]!.AsObject()
            .SelectMany(o => o.Value?["images"]?.AsArray() ?? [])
            .FirstOrDefault() ?? throw new InvalidOperationException("ComfyUI made no picture.");
        var query = string.Join("&", new[] { "filename", "subfolder", "type" }
            .Select(k => $"{k}={Uri.EscapeDataString(image![k]?.GetValue<string>() ?? "")}"));
        return await http.GetByteArrayAsync($"view?{query}", stop);
    }

    /// <summary>
    /// Makes one text: queues the filled workflow, waits until ComfyUI is done with it and gives
    /// the text of one of its nodes. Throws as <see cref="MakeAsync"/> does. A text takes under
    /// a second, so ComfyUI is asked often.
    /// </summary>
    /// <param name="output">The node whose text is the answer.</param>
    public async Task<string> TextAsync(JsonObject workflow, string output, TimeSpan wait, CancellationToken stop = default)
    {
        var done = await RunAsync(workflow, wait, TimeSpan.FromMilliseconds(120), stop);
        return (done["outputs"]?[output]?["text"] as JsonArray)?.FirstOrDefault()?.GetValue<string>()
            ?? throw new InvalidOperationException($"ComfyUI gave no text at the node {output}.");
    }

    /// <summary>Queues a workflow and waits until ComfyUI is done with it: what its history holds of the run.</summary>
    private async Task<JsonObject> RunAsync(JsonObject workflow, TimeSpan wait, TimeSpan between, CancellationToken stop)
    {
        using var queued = await http.PostAsJsonAsync("prompt", new JsonObject { ["prompt"] = workflow }, stop);
        var answer = await queued.Content.ReadAsStringAsync(stop);
        if (!queued.IsSuccessStatusCode)
            throw new InvalidOperationException($"ComfyUI refused the workflow: {answer}");
        var id = JsonNode.Parse(answer)!["prompt_id"]!.GetValue<string>();

        var until = DateTime.UtcNow + wait;
        try
        {
            while (DateTime.UtcNow < until)
            {
                await Task.Delay(between, stop);
                var history = await http.GetFromJsonAsync<JsonObject>($"history/{id}", stop);
                if (history?[id] is not JsonObject done) continue;
                if (done["status"]?["status_str"]?.GetValue<string>() != "success")
                    throw new InvalidOperationException($"ComfyUI failed at the workflow: {done["status"]?.ToJsonString()}");
                return done;
            }
        }
        catch (OperationCanceledException)
        {
            // Given up: ComfyUI is not left working on what nobody waits for.
            await DropAsync(id);
            throw;
        }
        await DropAsync(id);
        throw new TimeoutException($"ComfyUI was not done with the workflow after {wait.TotalSeconds:0} seconds.");
    }

    /// <summary>
    /// Takes a workflow that was queued off ComfyUI: out of its queue where it waits, and
    /// interrupted where it is the one that runs. The queue is read first, so that the work of
    /// somebody else is never interrupted. It does its best and never throws.
    /// </summary>
    private async Task DropAsync(string id)
    {
        try
        {
            using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var queue = await http.GetFromJsonAsync<JsonObject>("queue", limit.Token);
            // An entry of the queue is a list: its number, the id of its prompt, and the workflow.
            bool Holds(string list) => queue?[list]?.AsArray().Any(e => e is JsonArray { Count: > 1 } entry && entry[1]?.GetValue<string>() == id) ?? false;
            if (Holds("queue_pending"))
                (await http.PostAsJsonAsync("queue", new JsonObject { ["delete"] = new JsonArray(id) }, limit.Token)).Dispose();
            else if (Holds("queue_running"))
                (await http.PostAsJsonAsync("interrupt", new JsonObject { ["prompt_id"] = id }, limit.Token)).Dispose();
        }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException or System.Text.Json.JsonException or InvalidOperationException)
        {
        }
    }
}
