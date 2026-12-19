using model;
using Play;

namespace StartDemo;

/// <summary>
/// The costs of the creation in creation points, all in one place so they can be tried
/// (docs/plans/player-start.md, "The steps of the creation"). They are those of the character
/// creation project.
/// </summary>
public static class Costs
{
    /// <summary>The creation points a player has: 20 since 2026-12-19 (docs/plans/start-demo-changes.md), 10 before. The other costs stayed.</summary>
    public const int Points = 20;

    public const int HumanRace = 1, ClassicRace = 2, NewRace = 3;

    /// <summary>The races the source calls classic. `Race` has no such mark.</summary>
    public static readonly IReadOnlyList<Race> ClassicRaces = [Race.Elf, Race.Dwarf, Race.Halfling, Race.Gnome, Race.Orc];

    public const int Sex = 1;

    /// <summary>A color of the hair, of the eyes or of the outfit that is not one of the race.</summary>
    public const int OtherColor = 1;

    /// <summary>What a hair or an eye color that is not of the race adds to the grown Presence.</summary>
    public const int OtherColorPresence = 1;

    /// <summary>One more in an ability.</summary>
    public const int AbilityStep = 1;

    /// <summary>One level of wealth above what the reason leaves the player with.</summary>
    public const int WealthStep = 1;

    /// <summary>A vocation, for a player whose age does not come with one.</summary>
    public const int Vocation = 1;

    /// <summary>A second vocation.</summary>
    public const int SecondVocation = 1;

    /// <summary>What a second vocation adds to its main ability, fully grown.</summary>
    public const int SecondVocationAbility = 1;
    /// <summary>One more rank in a skill the player can try.</summary>
    public const int SkillStep = 1;
    /// <summary>The highest rank a player buys a skill up to at the creation. A rank the game gives can be higher.</summary>
    public const int MostBoughtRank = 6;

    public static int Of(Race race) => race.Human ? HumanRace : ClassicRaces.Contains(race) ? ClassicRace : NewRace;

    public static string GroupOf(Race race) => race.Human ? "Human" : ClassicRaces.Contains(race) ? "Classic" : "New";

    /// <summary>
    /// The life stages a player can start in, with the cost of each, how many vocations it has to
    /// choose from, and whether it starts with one: an adult has a vocation already, which the
    /// player can change. The numbers are made up.
    /// </summary>
    public static readonly IReadOnlyList<(LifeStage Stage, int Cost, int Vocations, bool HasVocation)> Ages =
    [
        (LifeStage.Teenager, 1, 3, false), (LifeStage.Young, 1, 5, false), (LifeStage.Adult, 2, 7, true), (LifeStage.MiddleAged, 3, 9, true),
    ];

    public static (LifeStage Stage, int Cost, int Vocations, bool HasVocation) Of(LifeStage stage) => Ages.First(a => a.Stage == stage);
}

/// <summary>
/// What the player has unlocked in earlier playthroughs: the races, the reasons and the vocations
/// that are on offer in the creation, and the locked skills it can buy ranks in, by id. A list of the prototype: what unlocks an entry is not decided.
/// </summary>
public sealed class Unlocked
{
    public List<string> Races { get; set; } = [];
    public List<string> Reasons { get; set; } = [];
    public List<string> Vocations { get; set; } = [];
    /// <summary>The locked skills the player has unlocked: it can buy ranks in them without a vocation, a race or a reason that unlocks them.</summary>
    public List<string> Skills { get; set; } = [];

    /// <summary>What a player has before its first playthrough. Made up: a few of each, with a vocation for every wealth.</summary>
    public static Unlocked FirstPlaythrough => new()
    {
        Races = [.. new[] { Race.Northmen, Race.Midlanders, Race.Sunlanders, Race.Elf, Race.Dwarf }.Select(r => r.Id)],
        Reasons = ["famine", "tradition", "landless", "journeyman", "orphan", "missingKin"],
        Vocations =
        [
            .. new[]
            {
                model.Vocation.Farmer, model.Vocation.Herder, model.Vocation.Fisher, model.Vocation.Hunter, model.Vocation.Miller,
                model.Vocation.Baker, model.Vocation.Weaver, model.Vocation.Smith, model.Vocation.Carpenter, model.Vocation.Merchant,
                model.Vocation.Carter, model.Vocation.Healer, model.Vocation.Servant, model.Vocation.Soldier, model.Vocation.Guard,
                model.Vocation.Priest, model.Vocation.Scribe, model.Vocation.Labourer, model.Vocation.Beggar, model.Vocation.Thief,
            }.Select(v => v.Id),
        ],
    };

    public static Unlocked Everything => new()
    {
        Races = [.. Race.All.Select(r => r.Id)], Reasons = [.. Reason.All.Select(r => r.Id)], Vocations = [.. model.Vocation.All.Select(v => v.Id)],
        Skills = [.. Skill.All.Where(s => s.Locked).Select(s => s.Id)],
    };

    /// <summary>The same with only the ids that exist, each once, in the order of its list.</summary>
    public Unlocked Held() => new()
    {
        Races = [.. Race.All.Select(r => r.Id).Where(Races.Contains)],
        Reasons = [.. Reason.All.Select(r => r.Id).Where(Reasons.Contains)],
        Vocations = [.. model.Vocation.All.Select(v => v.Id).Where(Vocations.Contains)],
        Skills = [.. Skill.All.Where(s => s.Locked).Select(s => s.Id).Where((Skills ?? []).Contains)],
    };
}
