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
    /// <summary>The pressing needs a person tells of, the most urgent first: all of them in full, and fewer at a lower detail.</summary>
    public static IReadOnlyList<Need> NeedsToldBy(World world, PersonNeeds needs, Person person, Detail detail = Detail.Full)
    {
        var child = person.HumanAge < world.Parameters.People.WorkingAge;
        return needs.From(world.Parameters.People.Needs.PressingUrgency).Where(n => n != Need.Love && (!child || Rules.ChildTellsOf(n)))
            .Take(Rules.NeedsAt(detail)).ToList();
    }

    /// <summary>
    /// One line for every need the person tells of. None where nothing presses. The detail
    /// (docs/plans/talk-rework.md, "Detail") cuts how many needs are told and how many reasons
    /// each has: none where the person is brief. A person of a hidden trade that has not been
    /// candid with the player (docs/plans/talk-covers.md) does not say that its trade is looked
    /// down on: <paramref name="tellsTrade"/> is false, and the next reason takes its place.
    /// </summary>
    public static IReadOnlyList<string> Of(World world, Kingdom kingdom, Settlement settlement, Household household, Person person, Detail detail = Detail.Full,
        bool tellsTrade = true)
    {
        var rules = world.NeedRules;
        var place = rules.PlaceOf(kingdom, settlement);
        var told = NeedsToldBy(world, rules.NeedsOf(place, household, person), person, detail);
        var most = Rules.ReasonsAt(detail);
        // A child says it simply, and gives no reason.
        if (person.HumanAge < world.Parameters.People.WorkingAge) return told.Select(ChildLine).ToList();
        return told.Select(need =>
        {
            // Only a cause the person has words for is a reason: the first that takes the most, and a second that takes much.
            var reasons = rules.TermsOf(place, household, person, need).Where(t => t.Loss > 0 && IsReason(need, t))
                .Select(t => (Term: t, Words: t.Cause == NeedCause.Calling && !tellsTrade ? null : Reason(need, t, place, household, person, world))).Where(r => r.Words is not null)
                .OrderByDescending(r => r.Term.Loss).Where((r, n) => n == 0 || r.Term.Loss > Rules.SecondReasonFrom).Take(most)
                .Select(r => r.Words!).Distinct().ToList();
            // The cold raises the need and takes nothing from the house, so it is no term: it is told beside one where the land is cold.
            if (need == Need.Shelter && rules.ColdOf(place) >= Rules.ColdToldFrom && reasons.Count < most) reasons.Add("the winters here are cold");
            return Line(need) + (reasons.Count > 0 ? ": " + string.Join(", and ", reasons) : "") + ".";
        }).ToList();
    }

    /// <summary>
    /// Whether a person may name a cause. What a cause takes is counted from the best there is, so
    /// land of a middling food supply takes something too: it is a reason only where it feeds
    /// fewer than that, a body only where it is weaker than most, and a vocation only where
    /// others look down on it. A grown person names a parent for its Belonging never: what it
    /// lacks there is a husband or a wife.
    /// </summary>
    private static bool IsReason(Need need, NeedTerm term) =>
        (!(term.Cause is NeedCause.Land or NeedCause.Body or NeedCause.Calling) || term.Value < 0)
        && (term.Cause != NeedCause.Parents || need != Need.Belonging || term.Value == 0);

    private static string ChildLine(Need need) =>
        need == Need.Food ? "There is not enough to eat at home."
        : need == Need.Rest ? "I do not sleep well at home."
        : need == Need.Belonging ? "I am often alone."
        : need == Need.Shelter ? "Our house is cold."
        : throw new ArgumentOutOfRangeException(nameof(need), need, "A child does not tell of this need.");

    private static string Line(Need need) =>
        need == Need.Food ? "My household is short of food"
        : need == Need.Drink ? "I do not have enough clean water"
        : need == Need.Rest ? "I do not get the rest I need"
        : need == Need.Safety ? "I do not feel safe here"
        : need == Need.Income ? "I do not earn what I need"
        : need == Need.Belonging ? "I am lonely"
        : need == Need.Purpose ? "I do not know what my days are for"
        : need == Need.Shelter ? "My house does not keep the weather out"
        : need == Need.Health ? "My health is failing"
        : need == Need.Status ? "Nobody here thinks much of me"
        : throw new ArgumentOutOfRangeException(nameof(need), need, "Nobody tells of this need.");

    /// <summary>A cause in words that are true of the household, the person or the place. Null for one that is no reason.</summary>
    private static string? Reason(Need need, NeedTerm term, NeedPlace place, Household household, Person person, World world) => term.Cause switch
    {
        NeedCause.Wealth => (need == Need.Food ? "it " : "my household ")
            + (household.Wealth.Value <= WealthLevel.Poor.Value ? $"is {household.Wealth.Name.ToLowerInvariant()}" : "has little to spare"),
        NeedCause.Land => "the land here feeds few",
        NeedCause.Water => "the land here is dry",
        NeedCause.Service => need == Need.Belonging ? "I serve in a house that is not my own"
            : need == Need.Shelter ? "I sleep where the house has room for me"
            : need == Need.Status ? "I serve in the house of others" : "I work late in the house of others",
        NeedCause.Settlement => "the place is small",
        NeedCause.Guards => "few keep watch here",
        NeedCause.Outlaws => "outlaws live among us",
        NeedCause.Opposition => "there is strife over who rules the kingdom",
        NeedCause.Work => person.Vocation is null ? (person.HumanAge < Need.GrownAge ? "I have no work yet" : "I have no work")
            : person.Grade == Grade.Apprentice ? "I am still learning my work"
            : need == Need.Status ? "I am no master of my work" : "my work is not enough for me",
        NeedCause.Partner => person.Sex == Sex.Male ? "I have no wife" : "I have no husband",
        NeedCause.Parents => need == Need.Purpose ? IdleParents(household, person) : "I have no father or mother here",
        NeedCause.Family => household.Family <= 1 ? "I have no family in the house" : "I have little family in the house",
        NeedCause.Belief => "I hold no belief",
        NeedCause.Faction => need != Need.Status ? null : household.Faction is null ? "my house stands with no faction" : "my faction does not rule",
        // Only where the size of the place takes half or more of what it could give.
        NeedCause.Community => term.Value > term.Best / 2 ? null
            : place.Persons < world.Parameters.People.Needs.SmallCommunity ? "few live here" : "the place is too large to know everybody",
        NeedCause.Body => "I was never strong",
        NeedCause.Age => "I am old",
        NeedCause.Healers => place.Healers == 0 ? "there is no healer here" : "there are few healers here",
        NeedCause.Hazard => "my work wears me down",
        NeedCause.Calling => "my trade is looked down on",
        _ => null,
    };

    /// <summary>Why the parents of a person under 18 give it less of Purpose than they could: the ones at home without work, or else the ones who are not there.</summary>
    private static string? IdleParents(Household household, Person person)
    {
        bool Idle(PersonId? parent) => parent is { } id && id.Slot < household.Persons.Count && household.Persons[id.Slot].Vocation is null;
        var (father, mother) = (Idle(person.Father), Idle(person.Mother));
        if (father || mother) return father && mother ? "my father and my mother have no work" : father ? "my father has no work" : "my mother has no work";
        return person.Father is null && person.Mother is null ? "I have no father or mother here"
            : person.Father is null ? "my father is not here" : person.Mother is null ? "my mother is not here" : null;
    }
}
