using model;

namespace Play;

/// <summary>How a person regards the player, as one of five levels, from the worst to the best.</summary>
public enum RegardLevel
{
    Hostile,
    Wary,
    Neutral,
    Friendly,
    Trusting,
}

/// <summary>
/// What a person thinks of the player (docs/plans/talk-rework.md, "Regard"): a number from
/// −100 to 100, read as a <see cref="RegardLevel"/>. It is the first view, a rule of the person
/// and the player with no draw, and what play has gained on top. Nothing of it is stored: a
/// playthrough holds the memory of the person, and the regard follows from it.
/// </summary>
public readonly record struct Regard(int Value)
{
    public const int Lowest = -100, Highest = 100;

    public RegardLevel Level => LevelOf(Value);

    public static RegardLevel LevelOf(int value) =>
        value < Rules.WaryFrom ? RegardLevel.Hostile
        : value < Rules.NeutralFrom ? RegardLevel.Wary
        : value < Rules.FriendlyFrom ? RegardLevel.Neutral
        : value < Rules.TrustingFrom ? RegardLevel.Friendly
        : RegardLevel.Trusting;

    /// <summary>The lowest number of a level.</summary>
    public static int From(RegardLevel level) =>
        level == RegardLevel.Hostile ? Lowest
        : level == RegardLevel.Wary ? Rules.WaryFrom
        : level == RegardLevel.Neutral ? Rules.NeutralFrom
        : level == RegardLevel.Friendly ? Rules.FriendlyFrom
        : Rules.TrustingFrom;

    /// <summary>The level as the player sees it on the face of a person: "wary of you".</summary>
    public static string Words(RegardLevel level) =>
        level == RegardLevel.Hostile ? "hostile to you"
        : level == RegardLevel.Wary ? "wary of you"
        : level == RegardLevel.Neutral ? "neither warm nor cold to you"
        : level == RegardLevel.Friendly ? "friendly to you"
        : "trusting of you";
}

/// <summary>The rule of the regard: the first view of a person, and what play gains.</summary>
public static class Regards
{
    /// <summary>
    /// The first view a person has of the player, before anything was said: its own race, its
    /// own kin and town where the story of the player lets that be known, how open and how kind
    /// the person is, the Presence of the player, the wealth of the player against that of the
    /// household, a shared vocation, and the trust of a child. The numbers are in <see cref="Rules"/>.
    /// </summary>
    public static int FirstOf(Creation creation, Kingdom kingdom, Household household, Person person)
    {
        // Whole numbers throughout, each part rounded by itself: a part adds what its number says, whatever the others are.
        var view = 0;
        if (creation.Player.Race == person.Race) view += Rules.SameRaceRegard;
        // The home of the player is kept from it unless its story tells it: its kin know it where it knows them.
        if (creation.Home == household.Id && creation.Story.SurnameKnown) view += Rules.SameHouseholdRegard;
        else if (creation.Story.HometownKnown && creation.Home.Kingdom == kingdom.Id && creation.Home.Slot < kingdom.Households.Count
                 && kingdom.Households[creation.Home.Slot].Settlement == household.Settlement) view += Rules.SameSettlementRegard;
        if (person.Stats is { } stats)
        {
            view += (int)Math.Round((stats.Of(Facet.Sociability) - Facet.Middle) * Rules.SociabilityRegard / (double)Facet.Middle);
            view += (int)Math.Round((stats.Of(Facet.Compassion) - Facet.Middle) * Rules.CompassionRegard / (double)Facet.Middle);
        }
        view += Math.Clamp((creation.AbilityOf(Ability.Presence) - Rules.MiddlingPresence) * Rules.PresenceRegardAPoint, -Rules.MostPresenceRegard, Rules.MostPresenceRegard);
        var richer = creation.Player.Wealth.Value - household.Wealth.Value;
        view += Math.Clamp(richer * (richer < 0 ? Rules.PoorerRegardALevel : Rules.RicherRegardALevel), -Rules.MostWealthRegard, Rules.MostWealthRegard);
        if (person.Vocation is { } work && (work == creation.Sheet.Vocation || work == creation.Sheet.SecondVocation)) view += Rules.SameVocationRegard;
        if (person.HumanAge < Rules.SpeaksBrieflyUnderAge) view += Rules.ChildRegard;
        return Math.Clamp(view, Regard.Lowest, Regard.Highest);
    }

    /// <summary>
    /// What play has gained with a person, from its memory: the introduction, having asked of its
    /// work, and every later day the player came back, up to a limit. Nothing where they have not met.
    /// </summary>
    public static int GainedOf(Memory? memory) =>
        memory is null ? 0
        : (memory.Introduced is null ? 0 : Rules.IntroductionGain)
          + (memory.ToldOf(Topic.Vocation) > 0 ? Rules.VocationGain : 0)
          + (memory.Introduced is null ? 0 : Math.Min(Rules.MostReturnGain, (memory.Visits - 1) * Rules.ReturnGain));

    /// <summary>What a person thinks of the player now.</summary>
    public static Regard Of(Playthrough playthrough, Kingdom kingdom, Household household, Person person) =>
        new(Math.Clamp(FirstOf(playthrough.Creation, kingdom, household, person) + GainedOf(playthrough.Memories.Of(person.Id)), Regard.Lowest, Regard.Highest));
}
