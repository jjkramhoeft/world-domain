using System.Text.Json;

namespace Play;

/// <summary>A save as the list of saves shows it.</summary>
public sealed record SaveInfo(string Id, string Seed, DateTimeOffset Saved, int Actions);

/// <summary>
/// The saves of the playthroughs (docs/plans/playthrough-and-travel.md, point 10): a JSON file each
/// in <c>playthroughs/</c> beside the solution, or the folder <c>PLAYTHROUGHS_FOLDER</c> names.
/// Git ignores the folder, as it does the pictures.
/// </summary>
public sealed class SaveStore(string folder)
{
    /// <summary>The environment variable that names another folder for the saves.</summary>
    public const string FolderVariable = "PLAYTHROUGHS_FOLDER";

    public string Folder { get; } = folder;

    /// <summary>The folder <c>PLAYTHROUGHS_FOLDER</c> names, or <c>playthroughs</c> beside the solution.</summary>
    public static string DefaultFolder()
    {
        if (Environment.GetEnvironmentVariable(FolderVariable) is { Length: > 0 } named) return named;
        for (var at = new DirectoryInfo(Directory.GetCurrentDirectory()); at is not null; at = at.Parent)
            if (at.EnumerateFiles("*.slnx").Any()) return Path.Combine(at.FullName, "playthroughs");
        return Path.GetFullPath("playthroughs");
    }

    /// <summary>An id that is safe as the name of a file: letters, digits, '-' and '_', at most 60.</summary>
    public static string SafeId(string id)
    {
        var safe = new string([.. id.Trim().Select(c => char.IsLetterOrDigit(c) || c is '-' or '_' ? c : '-')]).Trim('-');
        if (safe.Length > 60) safe = safe[..60];
        return safe.Length == 0 ? "playthrough" : safe;
    }

    private string FileOf(string id) => Path.Combine(Folder, SafeId(id) + ".json");

    /// <summary>Writes a save, over one of the same id.</summary>
    public void Write(Playthrough save)
    {
        Directory.CreateDirectory(Folder);
        save.Saved = DateTimeOffset.Now;
        File.WriteAllText(FileOf(save.Id), JsonSerializer.Serialize(save, PlayJson.Options));
    }

    /// <summary>A save by its id; null where there is none.</summary>
    public Playthrough? Read(string id)
    {
        var file = FileOf(id);
        return File.Exists(file) ? Parse(File.ReadAllText(file)) : null;
    }

    public static Playthrough Parse(string json) =>
        JsonSerializer.Deserialize<Playthrough>(json, PlayJson.Options) ?? throw new JsonException("The save is empty.");

    /// <summary>The saves, the last saved first. A file that is no save is left out.</summary>
    public IReadOnlyList<SaveInfo> List()
    {
        if (!Directory.Exists(Folder)) return [];
        var saves = new List<SaveInfo>();
        foreach (var file in Directory.EnumerateFiles(Folder, "*.json"))
        {
            try
            {
                var save = Parse(File.ReadAllText(file));
                saves.Add(new SaveInfo(save.Id, save.Foundation.Seed, save.Saved, save.Log.Count));
            }
            catch (Exception e) when (e is JsonException or NotSupportedException or InvalidOperationException)
            {
                // Not a save.
            }
        }
        return [.. saves.OrderByDescending(s => s.Saved)];
    }
}
