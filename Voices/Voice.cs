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
/// "The LLM"). It decides nothing: the facts are the rule's. A line chats: it may hold small
/// talk of the person beside its facts. A line is taken only where it keeps
/// to its facts as far as that can be read off it (<see cref="Keeps"/>); otherwise it is asked for
/// again with another seed, up to <see cref="Tries"/> lines in all, and then there is no line and the facts stand as they are.
/// </summary>
public sealed partial class Voice(ComfyClient comfy, TextWorkflow? workflow = null)
{
    /// <summary>How many lines are written at the most for one answer.</summary>
    public const int Tries = 3;

    /// <summary>The longest a line may be: three sentences are well under it.</summary>
    public const int LongestLine = 500;

    /// <summary>How many words in a row a line may share with what the speaker said before, beside the words of its facts.</summary>
    public const int LongestRepeat = 5;

    /// <summary>How warm the model writes: as the export, since a line is to chat.</summary>
    public const double Temperature = 0.9;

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
        var (system, prompt) = (TalkPrompt.System(speaker), TalkPrompt.Prompt(question, facts, more, speaker.Asker, speaker.Before));
        // A small model says again what it is shown of its own words: after a line that did, it is asked without them.
        var alone = TalkPrompt.Prompt(question, facts, more, speaker.Asker);
        // The names the speaker may say beside those of the facts: its own, that of the one who asks where it knows it,
        // and those of what it said before, which came from facts the player was told then.
        IReadOnlyList<string> known = [speaker.Name, speaker.Surname, speaker.Settlement, speaker.Kingdom, speaker.Race.Name, .. speaker.Asker is { } asker ? new[] { asker } : [],
            .. speaker.Before];
        try
        {
            var recited = string.Join(" ", facts);
            string? again = null;
            var repeated = false;
            for (var n = 0; n < Tries; n++)
            {
                // A later try, after a line that was no good, says what was wrong with it.
                var line = Tidy(await Comfy.TextAsync(Workflow.Fill(system, again is null ? prompt : $"{(repeated ? alone : prompt)}\n{again}", seedOf(n), Temperature), Workflow.Output, Wait, stop));
                if (line == recited)
                {
                    // The facts word for word are no words of the person: they are shown as the facts they are.
                    Why = "The model recited the facts.";
                    again = TalkPrompt.Again;
                    continue;
                }
                _thereUntil = DateTime.UtcNow + Away;
                var fault = Keeps(facts, line, known);
                if (fault is null && Repeats(facts, line, speaker.Before) is { } run) (fault, repeated) = ($"it says '{run}', which you said before", true);
                again = fault is null ? null : TalkPrompt.AgainAfter(fault);
                if (fault is null)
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
    /// vocation), it adds no word that would put something on the map (<see cref="Barred"/>: a
    /// direction, a kind of route), and it is speech of a fitting length without
    /// stage directions. What the line says in other common words is not read: it may chat, and a
    /// line that adds "the old mill" or "the baker" passes.
    /// </summary>
    /// <param name="known">The names the speaker may say beside those of the facts: its own, its settlement, its kingdom, and what it said before.</param>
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

        // The words that say what something is: those of the facts are in the line.
        foreach (var term in Terms)
            if (Has(told, term) && !Has(line, term)) return $"it leaves out '{term}'";
        // The words that put something on the map: the line has none the facts do not have. A vocation or a wealth it may add.
        foreach (var term in Barred)
            if (Has(line, term) && !Has(told, term) && !Has(string.Join(" ", known), term)) return $"it adds '{term}'";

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

    /// <summary>
    /// What a line says again of what the speaker said before: words it shares with an earlier
    /// line, more than <see cref="LongestRepeat"/> in a row. Null where it has none. The words of
    /// its facts are not counted: two roads to one place are told alike.
    /// </summary>
    public static string? Repeats(IReadOnlyList<string> facts, string line, IReadOnlyList<string> before)
    {
        if (before.Count == 0) return null;
        static List<string> Words(string text) => Word().Matches(text.ToLowerInvariant()).Select(m => m.Value).ToList();
        static IEnumerable<string> Runs(List<string> words, int length)
        {
            for (var i = 0; i + length <= words.Count; i++) yield return string.Join(" ", words.Skip(i).Take(length));
        }
        // The words of the line that are words of its facts: those in three words in a row that the facts have too. A run that holds one is not counted.
        var (words, ofFacts) = (Words(line), Runs(Words(string.Join(" ", facts)), 3).ToHashSet());
        var fact = new bool[words.Count];
        for (var i = 0; i + 3 <= words.Count; i++)
            if (ofFacts.Contains(string.Join(" ", words.Skip(i).Take(3)))) fact[i] = fact[i + 1] = fact[i + 2] = true;
        var said = before.SelectMany(b => Runs(Words(b), LongestRepeat + 1)).ToHashSet();
        for (var i = 0; i + LongestRepeat < words.Count; i++)
            if (!fact.Skip(i).Take(LongestRepeat + 1).Any(f => f) && string.Join(" ", words.Skip(i).Take(LongestRepeat + 1)) is var run && said.Contains(run)) return run;
        return null;
    }

    /// <summary>
    /// Whether a line says a fact in the words it is written in: a fact of more than
    /// <see cref="LongestRepeat"/> words is in it as it stands. Such a line is true and stiff. It
    /// is taken all the same: asked again for other words, the model more often wrote no line
    /// that kept to its facts (measured on 2026-12-19). The command counts them.
    /// </summary>
    public static bool Recites(IReadOnlyList<string> facts, string line)
    {
        static string Plain(string text) => string.Join(" ", Word().Matches(text.ToLowerInvariant()).Select(m => m.Value));
        var said = $" {Plain(line)} ";
        return facts.Select(Plain).Any(f => f.Count(c => c == ' ') >= LongestRepeat && said.Contains($" {f} "));
    }

    private static bool Has(string text, string term) => Regex.IsMatch(text, $@"(?<![\p{{L}}-]){Regex.Escape(term)}(?![\p{{L}}-])", RegexOptions.IgnoreCase);

    /// <summary>
    /// The words a line may not add of its own (ruled by the user on 2026-12-19: colour, no new
    /// names): the eight directions, the kinds of a route and "capital". With one of them a line
    /// would put a road or a place on the map that the facts do not hold. The kind of a
    /// settlement is not among them, nor is "wonder": "in town" and "I wonder" are everyday talk.
    /// </summary>
    public static readonly IReadOnlyList<string> Barred =
    [
        "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west",
        "road", "river route", "sea lane", "capital",
    ];

    /// <summary>
    /// The words that say what something is in a fact, and that a line may not drop: those of
    /// <see cref="Barred"/>, the levels of wealth and the vocations.
    /// </summary>
    public static readonly IReadOnlyList<string> Terms =
    [
        .. Barred, "wonder",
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

    [GeneratedRegex(@"[\p{L}\d']+")]
    private static partial Regex Word();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();
}
