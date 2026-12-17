using model;
using WorldGenerator;
using WorldGenerator.People;

namespace Play;

/// <summary>
/// What troubles a person, in plain lines of its own (docs/plans/needs.md, "The first reader: a
/// topic"): its pressing needs at the start of play, the most urgent first, each with the reason
/// the rule of the needs gives. Love is never told, to nobody and by nobody: the next need is.
/// </summary>
public static class Troubles
{
    /// <summary>The pressing needs a person tells of, the most urgent first.</summary>
    public static IReadOnlyList<Need> NeedsToldBy(World world, PersonNeeds needs, Person person)
    {
        var child = person.HumanAge < world.Parameters.People.WorkingAge;
        return needs.From(world.Parameters.People.Needs.PressingUrgency).Where(n => n != Need.Love && (!child || Rules.ChildTellsOf(n))).ToList();
    }

    /// <summary>One line for every need the person tells of. None where nothing presses.</summary>
    public static IReadOnlyList<string> Of(World world, Kingdom kingdom, Settlement settlement, Household household, Person person)
    {
        var rules = world.NeedRules;
        var place = rules.PlaceOf(kingdom, settlement);
        var told = NeedsToldBy(world, rules.NeedsOf(place, household, person), person);
        // A child says it simply, and gives no reason.
        if (person.HumanAge < world.Parameters.People.WorkingAge) return told.Select(ChildLine).ToList();
        return told.Select(need =>
        {
            var reasons = rules.TermsOf(place, household, person, need).Where(t => t.Loss > 0 && IsReason(t, person)).OrderByDescending(t => t.Loss)
                .Where((t, n) => n == 0 || t.Loss > Rules.SecondReasonFrom).Take(2)
                .Select(t => Reason(need, t.Cause, household, person)).Where(r => r is not null).Distinct().ToList();
            return Line(need) + (reasons.Count > 0 ? ": " + string.Join(", and ", reasons) : "") + ".";
        }).ToList();
    }

    /// <summary>
    /// Whether a person may name a cause. What a cause takes is counted from the best there is, so
    /// land of a middling food supply takes something too: it is a reason only where it feeds
    /// fewer than that. And an outlaw does not complain of the outlaws.
    /// </summary>
    private static bool IsReason(NeedTerm term, Person person) =>
        (term.Cause != NeedCause.Land || term.Value < 0)
        && (term.Cause != NeedCause.Outlaws || !person.Vocation.In(Vocation.Thief, Vocation.Bandit));

    private static string ChildLine(Need need) =>
        need == Need.Food ? "There is not enough to eat at home."
        : need == Need.Rest ? "I do not sleep well at home."
        : need == Need.Belonging ? "I am often alone."
        : throw new ArgumentOutOfRangeException(nameof(need), need, "A child does not tell of this need.");

    private static string Line(Need need) =>
        need == Need.Food ? "My household is short of food"
        : need == Need.Drink ? "I do not have enough clean water"
        : need == Need.Rest ? "I do not get the rest I need"
        : need == Need.Safety ? "I do not feel safe here"
        : need == Need.Income ? "I do not earn what I need"
        : need == Need.Belonging ? "I am lonely"
        : need == Need.Purpose ? "I do not know what my days are for"
        : throw new ArgumentOutOfRangeException(nameof(need), need, "Nobody tells of this need.");

    /// <summary>A cause in words that are true of the household, the person or the place. Null for one that is no reason.</summary>
    private static string? Reason(Need need, NeedCause cause, Household household, Person person) => cause switch
    {
        NeedCause.Wealth => (need == Need.Food ? "it " : "my household ")
            + (household.Wealth.Value <= WealthLevel.Poor.Value ? $"is {household.Wealth.Name.ToLowerInvariant()}" : "has little to spare"),
        NeedCause.Land => "the land here feeds few",
        NeedCause.Water => "the land here is dry",
        NeedCause.Service => need == Need.Belonging ? "I serve in a house that is not my own" : "I work late in the house of others",
        NeedCause.Settlement => "the place is small",
        NeedCause.Guards => "few keep watch here",
        NeedCause.Outlaws => "outlaws live among us",
        NeedCause.Opposition => "there is strife over who rules the kingdom",
        NeedCause.Work => person.Vocation is null ? "I have no work"
            : person.Grade == Grade.Apprentice ? "I am still learning my work" : "my work is not enough for me",
        NeedCause.Partner => person.Sex == Sex.Male ? "I have no wife" : "I have no husband",
        NeedCause.Parents => "I have no father or mother here",
        NeedCause.Family => household.Family <= 1 ? "I have no family in the house" : "I have little family in the house",
        NeedCause.Belief => "I hold no belief",
        _ => null,
    };
}
