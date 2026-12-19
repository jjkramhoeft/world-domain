using model;

namespace Play;

/// <summary>
/// What a playthrough holds of one person the player has met (docs/plans/first-play.md, "The
/// memory of a person", and docs/plans/talk-rework.md, "Memory"): the hour it met it first and
/// last, where, on how many days, the hour the person introduced itself, and how far the person
/// has told of each topic. The lines that were said are not here: they are kept beside the save.
/// </summary>
public sealed class Memory
{
    private readonly Dictionary<string, int> _told = new();

    /// <param name="introduced">The hour the person introduced itself. Null where it has not.</param>
    /// <param name="visits">On how many days they met. Null for a memory from before the days were counted: one.</param>
    /// <param name="lastDay">The day they met last. Null for such a memory: the day of the last hour.</param>
    public Memory(int first, int last, HamletId where, IEnumerable<KeyValuePair<string, int>>? told = null, int? introduced = null,
        int? visits = null, int? lastDay = null)
    {
        (First, Last, Where) = (first, Math.Max(first, last), where);
        foreach (var (topic, tellings) in told ?? []) _told[topic] = Math.Max(0, tellings);
        (Introduced, Visits, LastDay) = (introduced, Math.Max(1, visits ?? 1), lastDay ?? Clock.DayOf(Last));
    }

    /// <summary>The hour the player met the person first.</summary>
    public int First { get; }

    /// <summary>The hour the player met the person last.</summary>
    public int Last { get; internal set; }

    /// <summary>The hamlet they met in last.</summary>
    public HamletId Where { get; internal set; }

    /// <summary>The hour the person introduced itself to the player. Null where it has not: then it offers the introduction only.</summary>
    public int? Introduced { get; internal set; }

    /// <summary>On how many days the player met the person: the first, and every later day it came back.</summary>
    public int Visits { get; internal set; }

    /// <summary>The day the player met the person last.</summary>
    public int LastDay { get; internal set; }

    /// <summary>
    /// How far the person has told of each topic it was asked about, by the id of the topic: how
    /// many of the things it has to tell of it are behind it. A topic it knows nothing of is there at 0.
    /// </summary>
    public IReadOnlyDictionary<string, int> Told => _told;

    /// <summary>Whether the person was asked about a topic.</summary>
    public bool Asked(Topic topic) => _told.ContainsKey(topic.Id);

    /// <summary>How far the person has told of a topic: 0 where it was not asked.</summary>
    public int ToldOf(Topic topic) => _told.GetValueOrDefault(topic.Id);

    /// <summary>The person has told of a topic that far. False where nothing changed.</summary>
    internal bool Tell(Topic topic, int tellings)
    {
        if (_told.TryGetValue(topic.Id, out var was) && was == tellings) return false;
        _told[topic.Id] = tellings;
        return true;
    }
}

/// <summary>The memories of a playthrough: one for every person the player has met since they are kept.</summary>
public sealed class Memories
{
    private readonly Dictionary<PersonId, Memory> _of = new();

    public IReadOnlyDictionary<PersonId, Memory> All => _of;

    public Memory? Of(PersonId id) => _of.GetValueOrDefault(id);

    /// <summary>A memory read from a save.</summary>
    public void Put(PersonId id, Memory memory) => _of[id] = memory;

    /// <summary>The player meets a person now: its memory, new or with this hour and place as the last.</summary>
    /// <param name="first">The hour they met first, where the memory is new and that was before now.</param>
    internal Memory Meet(PersonId id, int hour, HamletId where, int? first = null)
    {
        if (!_of.TryGetValue(id, out var memory)) return _of[id] = new Memory(first ?? hour, hour, where);
        (memory.Last, memory.Where) = (Math.Max(memory.Last, hour), where);
        // A later day is one more visit: the person thinks a little better of somebody who comes back.
        if (Clock.DayOf(hour) > memory.LastDay) (memory.Visits, memory.LastDay) = (memory.Visits + 1, Clock.DayOf(hour));
        return memory;
    }
}

/// <summary>What came of asking a person about a topic.</summary>
public enum TalkResult
{
    /// <summary>The person told something.</summary>
    Told,
    /// <summary>The person knows nothing of the topic.</summary>
    Unknown,
    /// <summary>The person has told all it knows of the topic.</summary>
    NoMore,
    /// <summary>The person does not talk of the topic with the player, or not yet: the topic is not open. Nothing changed.</summary>
    Refused,
}

/// <summary>
/// The lines of one answer, as they are kept beside the save: who said them, when, to which topic,
/// and who put them into words. They are stored and never written again.
/// </summary>
/// <param name="Topic">The id of the topic.</param>
/// <param name="Lines">The lines: the facts as plain lines, or the words of the person. None where it told nothing.</param>
/// <param name="By">Who worded the lines: "facts" for the plain lines of the rule, the id of a workflow of text for those of a model.</param>
/// <param name="Told">The facts of the rule, where a model worded the lines: what the player learned, whatever the words say. Null where the lines are the facts.</param>
public sealed record Said(PersonId Person, int Hour, string Topic, TalkResult Result, IReadOnlyList<string> Lines, string By = Said.Facts,
    IReadOnlyList<string>? Told = null)
{
    public const string Facts = "facts";
}
