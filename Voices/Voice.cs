using System.Diagnostics;
using System.Text.RegularExpressions;
using Portraits;

namespace Voices;

/// <summary>A line in the words of a person.</summary>
/// <param name="By">The id of the workflow that wrote it.</param>
/// <param name="Tries">How many lines were written before this one kept to its facts.</param>
public sealed record Worded(string Line, string By, int Tries, double Seconds);

/// <summary>
/// Puts the facts of an answer into the words of a person, on ComfyUI (docs/plans/first-play.md,
/// "The LLM"). It decides nothing: the facts are the rule's. A line is taken only where it keeps
/// to its facts as far as that can be read off it (<see cref="Keeps"/>); otherwise it is asked for
/// once more with another seed, and then there is no line and the facts stand as they are.
/// </summary>
public sealed partial class Voice(ComfyClient comfy, TextWorkflow? workflow = null)
{
    /// <summary>How many lines are written at the most for one answer.</summary>
    public const int Tries = 2;

    /// <summary>The longest a line may be: three short sentences are well under it.</summary>
    public const int LongestLine = 420;

    /// <summary>How warm the model writes. Lower than the export: a line is to keep to its facts.</summary>
    public const double Temperature = 0.8;

    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(40);
    private static readonly TimeSpan Away = TimeSpan.FromSeconds(60);

    private DateTime _awayUntil;
    private DateTime _thereUntil;

    public ComfyClient Comfy { get; } = comfy;

    public TextWorkflow Workflow { get; } = workflow ?? TextWorkflow.Default;

    /// <summary>Why the last answer had no line. Null where it had one.</summary>
    public string? Why { get; private set; }

    /// <summary>
    /// The facts in the words of the speaker. Null where there is no line: ComfyUI is not there
    /// or fails, no line kept to its facts, or the model only recited them. After ComfyUI did not answer it is not asked
    /// again for a minute, so a talk without it does not wait.
    /// </summary>
    /// <param name="seedOf">The seed of a try, from 0.</param>
    /// <param name="more">Whether the person has told of the topic before and goes on now.</param>
    public async Task<Worded?> SayAsync(Speaker speaker, string question, IReadOnlyList<string> facts, Func<int, uint> seedOf, bool more = false, CancellationToken stop = default)
    {
        if (facts.Count == 0) return null;
        if (DateTime.UtcNow < _awayUntil) return null;
        var watch = Stopwatch.StartNew();
        // A ComfyUI that is up but hangs would hold a line for half a minute: it is asked first whether it answers,
        // which takes five seconds at the most, unless it wrote a line within the last minute.
        if (DateTime.UtcNow >= _thereUntil && await Comfy.VersionAsync(stop) is null)
        {
            _awayUntil = DateTime.UtcNow + Away;
            Why = $"ComfyUI does not answer at {Comfy.Address}.";
            return null;
        }
        var (system, prompt) = (TalkPrompt.System(speaker), TalkPrompt.Prompt(question, facts, more, speaker.Asker));
        // The names the speaker may say beside those of the facts: its own, and that of the one who asks where it knows it.
        IReadOnlyList<string> known = [speaker.Name, speaker.Surname, speaker.Settlement, speaker.Kingdom, speaker.Race.Name, .. speaker.Asker is { } asker ? new[] { asker } : []];
        try
        {
            var recited = string.Join(" ", facts);
            for (var n = 0; n < Tries; n++)
            {
                // A second try, after a line that was no good, asks for other words than those of the facts.
                var line = Tidy(await Comfy.TextAsync(Workflow.Fill(system, n == 0 ? prompt : $"{prompt}\n{TalkPrompt.Again}", seedOf(n), Temperature), Workflow.Output, Wait, stop));
                if (line == recited)
                {
                    // The facts word for word are no words of the person: they are shown as the facts they are.
                    Why = "The model recited the facts.";
                    continue;
                }
                _thereUntil = DateTime.UtcNow + Away;
                if (Keeps(facts, line, known) is not { } fault)
                {
                    Why = null;
                    return new Worded(line, Workflow.Id, n + 1, watch.Elapsed.TotalSeconds);
                }
                Why = $"The line did not keep to its facts: {fault}.";
            }
            return null;
        }
        catch (Exception e) when (e is HttpRequestException or TimeoutException or InvalidOperationException or TaskCanceledException && !stop.IsCancellationRequested)
        {
            if (e is not InvalidOperationException) _awayUntil = DateTime.UtcNow + Away;
            Why = e is HttpRequestException or TaskCanceledException ? $"ComfyUI does not answer at {Comfy.Address}." : e.Message;
            return null;
        }
    }

    /// <summary>A line as it is kept: one paragraph, without the marks a model puts around speech.</summary>
    public static string Tidy(string text) =>
        Spaces().Replace(text.Replace('’', '\'').Replace('‘', '\'').Replace("“", "").Replace("”", ""), " ").Trim().Trim('"').Trim();

    /// <summary>
    /// Whether a line keeps to its facts, as far as that can be read off it: null where it does,
    /// and what is wrong where it does not. Every name and every number of the facts is in the
    /// line, the line has no name and no number of its own, it holds every word of the facts
    /// that says what something is (<see cref="Terms"/>: a direction, a kind of route, a wealth, a
    /// vocation) and none of those of its own, and it is speech of a fitting length without stage
    /// directions. What the line says in other common words is not read: a line that adds "the
    /// old mill" passes.
    /// </summary>
    /// <param name="known">The names the speaker may say beside those of the facts: its own, its settlement, its kingdom.</param>
    public static string? Keeps(IReadOnlyList<string> facts, string line, IReadOnlyList<string> known)
    {
        if (line.Length == 0) return "it is empty";
        if (line.Length > LongestLine) return $"it is {line.Length} characters long";
        if (line.IndexOfAny(['*', '(', ')', '[', ']', '"']) >= 0) return "it has stage directions or marks";

        // The rule says when a person has no more to tell: a line that says so of itself says something the facts do not hold.
        if (Closings.FirstOrDefault(c => line.Contains(c, StringComparison.OrdinalIgnoreCase)) is { } closing) return $"it says '{closing}'";

        var told = string.Join(" ", facts);
        foreach (var number in Number().Matches(told).Select(m => m.Value).Distinct())
            if (!Number().Matches(line).Any(m => m.Value == number)) return $"it leaves out {number}";
        foreach (var number in Number().Matches(line).Select(m => m.Value).Distinct())
            if (!Number().Matches(told).Any(m => m.Value == number)) return $"it adds the number {number}";

        // The words that say what something is: those of the facts are in the line, and the line has no other.
        foreach (var term in Terms)
        {
            var (inFacts, inLine) = (Has(told, term), Has(line, term));
            if (inFacts && !inLine) return $"it leaves out '{term}'";
            if (inLine && !inFacts && !Has(string.Join(" ", known), term)) return $"it adds '{term}'";
        }

        // The names of the facts: every word with a capital that is not one of the words a fact opens with.
        var names = Capital().Matches(told).Select(m => m.Value).Where(w => !Openers.Contains(w)).ToHashSet();
        foreach (var name in names)
            if (!Regex.IsMatch(line, $@"\b{Regex.Escape(name)}\b")) return $"it leaves out {name}";
        // The names of the line: a word with a capital inside a sentence. The first word of a sentence may be anything.
        var may = names.Concat(known.SelectMany(k => Capital().Matches(k).Select(m => m.Value))).ToHashSet();
        foreach (Match word in Capital().Matches(line))
        {
            // "Haverminster's" is Haverminster.
            var name = word.Value.EndsWith("'s", StringComparison.Ordinal) ? word.Value[..^2] : word.Value.TrimEnd('\'');
            if (may.Contains(name) || name == "I" || word.Value.StartsWith("I'", StringComparison.Ordinal)) continue;
            var before = line[..word.Index].TrimEnd();
            if (before.Length == 0 || before[^1] is '.' or '!' or '?' or ':' or ';') continue;
            return $"it adds the name {word.Value}";
        }
        return null;
    }

    private static bool Has(string text, string term) => Regex.IsMatch(text, $@"(?<![\p{{L}}-]){Regex.Escape(term)}(?![\p{{L}}-])", RegexOptions.IgnoreCase);

    /// <summary>
    /// The words that say what something is in a fact, and that a line may neither drop nor add:
    /// the eight directions, the kinds of a route, the kinds of a settlement, the levels of
    /// wealth and the vocations.
    /// </summary>
    public static readonly IReadOnlyList<string> Terms =
    [
        "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west",
        "road", "river route", "sea lane", "capital", "wonder",
        .. model.SettlementKind.All.Select(k => k.Name.ToLowerInvariant()),
        .. model.WealthLevel.All.Select(w => w.Name.ToLowerInvariant()),
        .. model.Vocation.All.Select(v => v.Name.ToLowerInvariant()),
    ];

    /// <summary>Words by which a line says that there is no more to tell, or that what it tells is all there is.</summary>
    private static readonly string[] Closings =
        ["that's all", "that is all", "all i know", "all there is", "nothing more", "nothing else", "no more", "the only", "only way", "only road"];

    /// <summary>The words a fact of the rule opens with, which are no names.</summary>
    private static readonly HashSet<string> Openers = ["This", "Its", "It", "To", "A", "An", "The", "No", "One", "I", "My", "There", "Nobody", "Our"];

    [GeneratedRegex(@"\d+")]
    private static partial Regex Number();

    [GeneratedRegex(@"\b\p{Lu}[\p{L}'-]*")]
    private static partial Regex Capital();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();
}
