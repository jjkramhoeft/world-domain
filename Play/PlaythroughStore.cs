using System.Text.RegularExpressions;

namespace Play;

/// <summary>A save as the list of saves shows it. Where the file cannot be read, the error says why and the rest is empty.</summary>
/// <param name="Name">The name of the playthrough: the name of its file without the ending.</param>
/// <param name="Written">When the file was written last, in universal time.</param>
public sealed record SaveInfo(string Name, string Player, string Race, string Seed, int Hour, DateTime Written, string? Error = null)
{
    public int Day => Clock.DayOf(Hour);
}

/// <summary>
/// The saves of the playthroughs (docs/plans/first-play.md, "The playthrough and its save"): one
/// JSON file for each playthrough, named by it, in one folder. The state is the truth of a save:
/// a file holds the playthrough as it is, and a load reads it back.
/// </summary>
public sealed partial class PlaythroughStore(string folder)
{
    /// <summary>The environment variable that names the folder of the store.</summary>
    public const string FolderVariable = "PLAYTHROUGHS_FOLDER";

    public string Folder { get; } = Path.GetFullPath(folder);

    /// <summary>
    /// The folder of the store where none is given: the one <see cref="FolderVariable"/> names,
    /// or <c>playthroughs</c> beside the solution, found from the current folder upwards, or in
    /// the current folder.
    /// </summary>
    public static string DefaultFolder()
    {
        if (Environment.GetEnvironmentVariable(FolderVariable) is { Length: > 0 } named) return named;
        for (var at = new DirectoryInfo(Directory.GetCurrentDirectory()); at is not null; at = at.Parent)
            if (at.EnumerateFiles("*.slnx").Any()) return Path.Combine(at.FullName, "playthroughs");
        return Path.GetFullPath("playthroughs");
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex NamePattern();

    /// <summary>The file of a playthrough, whether it is there or not. A name is small letters, digits and hyphens: nothing of a path.</summary>
    public string FileOf(string name) =>
        NamePattern().IsMatch(name) ? Path.Combine(Folder, name + ".json") : throw new SaveException($"'{name}' is no name of a playthrough.");

    /// <summary>
    /// Writes the save of a playthrough over the one that was there, and gives its file. The
    /// text is written to a file beside it first and moved in place, so a save is whole or the old one.
    /// </summary>
    public string Save(Playthrough playthrough)
    {
        var file = FileOf(playthrough.Name);
        Directory.CreateDirectory(Folder);
        var beside = file + ".writing";
        File.WriteAllText(beside, PlaythroughJson.Write(playthrough));
        File.Move(beside, file, overwrite: true);
        return file;
    }

    /// <summary>The file of the lines of a playthrough: what was said in its talks, one answer a line. It lies beside the save.</summary>
    public string LinesFileOf(string name) => Path.ChangeExtension(FileOf(name), ".talks");

    /// <summary>
    /// Keeps the lines of an answer: they are added to the file of the lines of the playthrough,
    /// and never written again.
    /// </summary>
    public void Keep(Playthrough playthrough, Said said)
    {
        Directory.CreateDirectory(Folder);
        File.AppendAllText(LinesFileOf(playthrough.Name), PlaythroughJson.Write(said) + "\n");
    }

    /// <summary>What a person has said to the player of a playthrough, the oldest first. A line that cannot be read is left out.</summary>
    public IReadOnlyList<Said> SaidBy(string name, model.PersonId person)
    {
        var file = LinesFileOf(name);
        if (!File.Exists(file)) return [];
        var said = new List<Said>();
        foreach (var line in File.ReadLines(file))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            try
            {
                if (PlaythroughJson.ReadSaid(line) is { } one && one.Person == person) said.Add(one);
            }
            catch (SaveException)
            {
            }
        }
        return said;
    }

    /// <summary>The playthrough of a save.</summary>
    /// <exception cref="SaveException">There is no such save, or it cannot be read.</exception>
    public Playthrough Load(string name)
    {
        var file = FileOf(name);
        if (!File.Exists(file)) throw new SaveException($"There is no save of the playthrough '{name}'.");
        return PlaythroughJson.Read(File.ReadAllText(file));
    }

    /// <summary>The saves of the folder, the one written last first. A file that cannot be read is listed with its error.</summary>
    public IReadOnlyList<SaveInfo> List()
    {
        if (!Directory.Exists(Folder)) return [];
        var saves = new List<SaveInfo>();
        foreach (var file in Directory.EnumerateFiles(Folder, "*.json"))
        {
            var (name, written) = (Path.GetFileNameWithoutExtension(file), File.GetLastWriteTimeUtc(file));
            try
            {
                var p = PlaythroughJson.Read(File.ReadAllText(file));
                saves.Add(new SaveInfo(name, p.Creation.Name, p.Creation.Player.Race.Name, p.Foundation.Seed, p.Hour, written));
            }
            catch (Exception e) when (e is SaveException or IOException)
            {
                saves.Add(new SaveInfo(name, "", "", "", 0, written, e.Message));
            }
        }
        return [.. saves.OrderByDescending(s => s.Written).ThenBy(s => s.Name, StringComparer.Ordinal)];
    }
}
