using model;
using Play;

namespace Voices;

/// <summary>
/// Who speaks: what <see cref="TalkPrompt"/> reads of a person. A person of the world is one
/// (<see cref="Of"/>), with its household, its settlement and its kingdom.
/// </summary>
/// <param name="HumanAge">The age in human years: how old the person seems.</param>
/// <param name="Traits">What the person is like, in a few words: the ends of the facets it is furthest out on.</param>
/// <param name="Holds">What the person holds to be true: its strongest conviction. Null where none is strong.</param>
public sealed record Speaker(
    string Name, Race Race, Sex Sex, int HumanAge, Vocation? Vocation, Grade? Grade, HouseholdRole Role, string Surname, WealthLevel Wealth,
    string Settlement, string SettlementKind, string Kingdom, IReadOnlyList<string> Traits, string? Holds)
{
    /// <summary>How far from the middle a facet is before it is a trait of the speaker.</summary>
    public const int TraitFrom = 20;

    /// <summary>How strong a conviction is before the speaker holds to it in its words.</summary>
    public const int HoldsFrom = 20;

    /// <summary>The most traits a speaker has.</summary>
    public const int MostTraits = 3;

    /// <summary>What the speaker thinks of the one who asks (docs/plans/talk-rework.md, "Regard"). Null where the text is to say nothing of it.</summary>
    public RegardLevel? Regard { get; init; }

    /// <summary>The name of the one who asks, once the two have said who they are. Null for a stranger.</summary>
    public string? Asker { get; init; }

    /// <summary>Whether the two have talked on an earlier day.</summary>
    public bool MetBefore { get; init; }

    /// <summary>How much the speaker tells in one answer: somebody brief says it in one sentence.</summary>
    public Detail Detail { get; init; } = Detail.Plain;

    /// <summary>A person of the world as a speaker.</summary>
    public static Speaker Of(Person person, Household household, Settlement settlement, Kingdom kingdom)
    {
        // The facets it is furthest out on, by the word for that end. Decency is about its bed and has no place in a talk with a stranger.
        var traits = person.Stats is { } stats
            ? Facet.All.Where(f => f != Facet.Decency).Select(f => (Facet: f, Off: stats.Of(f) - Facet.Middle))
                .Where(x => Math.Abs(x.Off) >= TraitFrom).OrderByDescending(x => Math.Abs(x.Off)).ThenBy(x => x.Facet.Index).Take(MostTraits)
                .Select(x => x.Off < 0 ? x.Facet.LowEnd : x.Facet.HighEnd).ToList()
            : [];
        var holds = person.Stats is { } s
            ? Conviction.All.Select(c => (Conviction: c, Value: s.Of(c))).Where(x => x.Value >= HoldsFrom)
                .OrderByDescending(x => x.Value).ThenBy(x => x.Conviction.Index).Select(x => x.Conviction.Description).FirstOrDefault()
            : null;
        return new Speaker(person.Name, person.Race, person.Sex, person.HumanAge, person.Vocation, person.Grade, person.Role, household.Surname, household.Wealth,
            settlement.Name, settlement.Capital ? "the capital" : $"a {settlement.Kind.Name.ToLowerInvariant()}", kingdom.Name ?? "a kingdom without a name", traits, holds);
    }
}

/// <summary>
/// The text a line of a talk is written from (docs/plans/first-play.md, "The LLM"): who speaks,
/// how it is to speak, the question and the facts of the rule. The facts decide what the player
/// learns: the model only finds the words. The text knows no model and no workflow: a
/// <see cref="TextWorkflow"/> says where it goes.
/// </summary>
public static class TalkPrompt
{
    /// <summary>
    /// Who asks, and how long the answer is: a stranger, or the player by its name once the two
    /// have said who they are; one sentence from somebody brief; and what the speaker thinks of
    /// the one who asks, where it is not indifferent.
    /// </summary>
    public static string Asked(Speaker speaker)
    {
        var (a, the) = speaker.Asker is { } name ? ($"{name}, a traveller,", name) : ("A stranger", "the stranger");
        var text = $"{a} asks you something, and you tell {the} the facts you are given, in your own way of talking: plain everyday speech, "
            + (speaker.Detail == Detail.Brief ? "one short sentence." : "one to three short sentences.");
        if (speaker.MetBefore) text += $" You have talked with {the} on an earlier day.";
        return text + (speaker.Regard == RegardLevel.Hostile ? $" You dislike {the}, and it shows in how you speak."
            : speaker.Regard == RegardLevel.Wary ? $" You are wary of {the}, and it shows in how you speak."
            : speaker.Regard == RegardLevel.Friendly ? $" You like {the}, and it shows in how you speak."
            : speaker.Regard == RegardLevel.Trusting ? $" You trust {the} as a friend, and it shows in how you speak."
            : "");
    }

    /// <summary>How the speaker is to answer: with every fact and nothing beside them.</summary>
    public const string Manner =
        "Every fact goes into what you say, with all it says, and nothing else about the world does. "
        + "Add no name, place, number, person, thing or event of your own, change nothing a fact says, and do not say whether there is more to tell or nothing more. "
        + "Keep every name and every number exactly as it is written. "
        + "Write only the words you speak: no stage directions, no asterisks, no brackets and no quotation marks.";

    /// <summary>
    /// Two answers as a pattern: the facts, and how somebody says them without changing them.
    /// A small model recites the facts without one. Their names are in no world: a line that
    /// repeats one of them does not keep to its facts.
    /// </summary>
    public const string Examples =
        "Two examples of how it is done. "
        + "Facts: A road leads to Ashcombe, to the west. A gruff smith says: There's a road west of here, runs to Ashcombe, if you must go. "
        + "Facts: Marrowby is a village of Tessaly, with 60 persons in 14 households. A cheerful girl says: Oh, this is Marrowby! We're a village of Tessaly, 60 persons in 14 households.";

    /// <summary>What the prompt of a second try ends with, after a line that was the facts word for word.</summary>
    public const string Again = "Say it in your own words this time, the way you talk: not in the words the facts are written in.";

    /// <summary>The system text: who the speaker is, and how it is to answer.</summary>
    public static string System(Speaker speaker)
    {
        var he = speaker.Sex == Sex.Male;
        var noun = speaker.HumanAge < LifeStage.Young.FirstAge ? (he ? "boy" : "girl") : (he ? "man" : "woman");
        var role = speaker.Role == HouseholdRole.Head ? "the head"
            : speaker.Role == HouseholdRole.Spouse ? (he ? "the husband of the head" : "the wife of the head")
            : speaker.Role == HouseholdRole.Child ? "a child"
            : speaker.Role == HouseholdRole.Parent ? (he ? "the father of the head" : "the mother of the head")
            : speaker.Role == HouseholdRole.Sibling ? (he ? "a brother of the head" : "a sister of the head")
            : "a servant";
        return Join(
        [
            $"You are {speaker.Name}, a {speaker.HumanAge}-year-old {noun} of the {speaker.Race.Name}",
            speaker.Vocation is { } work
                ? $"You are {Article(work.Name)} {work.Name.ToLowerInvariant()}{(speaker.Grade is { } grade ? $", {Article(grade.Name)} {grade.Name.ToLowerInvariant()} of your trade" : "")}"
                : null,
            $"You are {role} of the household {speaker.Surname}, which is {speaker.Wealth.Name.ToLowerInvariant()}",
            $"You live in {speaker.Settlement}, {speaker.SettlementKind} of {speaker.Kingdom}",
            speaker.Traits.Count > 0 ? $"You are {Listed(speaker.Traits)}" : null,
            speaker.Holds is { } holds ? $"You hold this to be true: {holds}" : null,
            Asked(speaker),
            Manner,
            Examples,
        ]);
    }

    /// <summary>
    /// The prompt: the question as the stranger asks it, and the facts to tell, one a line. A
    /// person tells one thing of a topic at a time: where it has told of the topic before, the
    /// prompt says so, or the model bends what it tells now into an answer to the question.
    /// </summary>
    /// <param name="more">Whether the person has told of the topic before and goes on now.</param>
    /// <param name="asker">The name of the one who asks, where the speaker knows it.</param>
    public static string Prompt(string question, IReadOnlyList<string> facts, bool more = false, string? asker = null) =>
        (more ? $"{asker ?? "The stranger"} wants to hear more of what you were telling. The facts you tell now:\n" : $"{asker ?? "The stranger"} asks: {question}\nThe facts you tell:\n")
        + string.Join("\n", facts.Select(f => $"- {f}"));

    private static string Article(string word) => word.Length > 0 && "AEIOUaeiou".Contains(word[0]) ? "an" : "a";

    private static string Listed(IReadOnlyList<string> words) =>
        words.Count <= 1 ? string.Concat(words) : $"{string.Join(", ", words.Take(words.Count - 1))} and {words[^1]}";

    /// <summary>The texts as one paragraph, each closed as a sentence.</summary>
    private static string Join(IEnumerable<string?> texts) => string.Join(" ", texts
        .Where(t => !string.IsNullOrWhiteSpace(t))
        .Select(t => t!.Trim())
        .Select(t => t[^1] is '.' or '!' or '?' ? t : t + "."));
}
