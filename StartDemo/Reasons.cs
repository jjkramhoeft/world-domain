using model;

namespace StartDemo;

/// <summary>
/// A reason to be adventuring (docs/plans/player-start.md, "The reasons"): why the player has left
/// its home. The list and the texts are those of the character creation project. It is a list of the
/// prototype: the domain has no such concept yet.
/// </summary>
/// <param name="FamilyKnown">Whether the player knows its family at the start. Where it does not, the home is wholly secret.</param>
/// <param name="Estate">What has become of the estate, as the source says it. Nothing reads it: a household has no property.</param>
/// <param name="FixedWealth">The wealth the reason leaves the player with whatever its household has. Null where the household decides.</param>
/// <param name="WealthDrop">How many levels below the wealth of its household the player is.</param>
/// <param name="Text">The text of the reason, said to the player.</param>
/// <param name="Knows">The locked skills the reason unlocks: what the player learned on the way it tells of (docs/plans/skills.md, "The player"). Made up.</param>
public sealed record Reason(string Id, string Name, bool FamilyKnown, string Estate, WealthLevel? FixedWealth, int WealthDrop, string Text,
    IReadOnlyList<Skill>? Knows = null)
{
    /// <summary>The locked skills the reason unlocks, none where it names none.</summary>
    public IReadOnlyList<Skill> Unlocks => Knows ?? [];

    public static readonly IReadOnlyList<Reason> All =
    [
        new("amnesia", "Amnesia", false, "Undefined", WealthLevel.Destitute, 0,
            "You woke at a roadside with a half-healed head wound, a stranger's coat and nothing before that morning. Even your name is a guess. Somewhere there may be a family searching for you, or one relieved that you are gone."),
        new("orphan", "Orphan", false, "Undefined", WealthLevel.Poor, 0,
            "You never knew your parents. A temple, a guild house or the back streets of your hometown raised you, and when you came of age there was no longer a bed for you. Nobody is waiting for you and nothing holds you back, so the road is as good a home as any.",
            Knows: [Skill.PickPockets]),
        new("stolen", "Stolen", false, "Undefined", WealthLevel.Poor, 0,
            "You were taken as a small child, by raiders, slavers or someone who simply wanted a child, and raised far from where you were born, perhaps among another race. You remember being carried away but not from where. Now you are free to go looking for the people you were taken from.",
            Knows: [Skill.LipReading]),
        new("famine", "Famine", true, "No impact", WealthLevel.Destitute, 0,
            "The harvest failed for the third year running and the family could not feed every mouth through the winter. The ones strong enough to fend for themselves were sent away so the rest could live. Home is still there, and it expects you back with coin, or at least one mouth fewer until the fields recover."),
        new("tradition", "Tradition", true, "No impact", null, 1,
            "Every third generation the firstborn of your family is sent out to explore the world, and may not return without a deed worth adding to the family chronicle. Your grandparent's journey is still told at the table. Now it is your turn, and the family is watching how you measure up.",
            Knows: [Skill.ReadingAndWriting]),
        new("exile", "Exile", true, "Barred", null, 2,
            "You were banished from your hometown for a crime, one you committed or one that was pinned on you. Your family still lives there and the estate still stands, but the guards have your description and you will be seized if you return. Only a pardon, or proof of who was really guilty, opens the gates again.",
            Knows: [Skill.Forgery]),
        new("debt", "Debt", true, "Mortgaged", null, 2,
            "Your family borrowed against the estate and cannot pay. The lender has set a final date, and after it the house and land are theirs. Wages at home will never cover it, so you left to find the kind of money that only danger pays."),
        new("landless", "Landless", true, "No claim", null, 1,
            "By custom the estate goes whole to the eldest. As a younger child you were given a blessing, a small purse and the family name, and nothing else. You are welcome at the table as a guest, but whatever you are going to own in this life you will have to win yourself."),
        new("razed", "Razed", true, "Destroyed", null, 2,
            "You came home to smoke. The estate was burned and your family killed or scattered in a single night, and you only lived because you were away. There is nothing left to go back to, but there is someone who gave the order, and you intend to learn who."),
        new("usurped", "Usurped", true, "Seized", null, 2,
            "A rival family took your estate, by forged deed, a bought judge or plain force, and yours now lives on the charity of relatives. The law has already ruled against you. You left to gather the coin, the allies or the evidence it will take to get it back.",
            Knows: [Skill.ReadingAndWriting]),
        new("pilgrimage", "Pilgrimage", true, "No impact", null, 1,
            "You made a vow before your god: in thanks for a prayer answered, or in penance for something you did. The vow sends you to holy places far from home, and you may not settle until it is fulfilled. Your family respects the oath, even if they would rather have you at the plough.",
            Knows: [Skill.Rites]),
        new("journeyman", "Journeyman", true, "No impact", null, 1,
            "Your apprenticeship is finished, and your guild does not make a master of anyone who has only worked in one town. You must travel for some years, work under foreign masters and bring back something you could not have learned at home. Until then the guild will not let you open a workshop of your own."),
        new("betrothal", "Betrothal", true, "No impact", null, 1,
            "Your family arranged a marriage that would have joined two estates, and you slipped away before the wedding. Two families now consider themselves insulted, yours not least. You can go home whenever you like, provided you are ready to marry a stranger or to face what your refusal has cost them."),
        new("missingKin", "Missing kin", true, "No impact", null, 1,
            "Someone close to you, a parent, sibling or spouse, left on an errand and never came back. The rest of the family has begun to speak of them as dead. You do not believe it, and you have their last letter, the name of a town and no intention of stopping until you know."),
        new("runaway", "Runaway", false, "Undefined", WealthLevel.Destitute, 0,
            "You were born into bondage, or sold into it so young that it makes no difference. You know your owner's name far better than your parents'. One night you ran, and you have been running since. Somewhere behind you is a bill of sale with your description on it, and people paid to return you.",
            Knows: [Skill.PickLocks]),
        new("curse", "Curse", true, "No impact", null, 1,
            "Something follows your bloodline: a sickness, bad luck or a thing that comes at night, and in your generation it has settled on you. The healers and priests at home have done what they can. Whoever can lift it lives somewhere else, and you would rather look for them than wait for it to take you.",
            Knows: [Skill.Ritual]),
    ];

    public static Reason? FromId(string? id) => All.FirstOrDefault(r => r.Id == id);

    private static WealthLevel Level(int value) => WealthLevel.All.First(w => w.Value == Math.Clamp(value, 0, WealthLevel.Rich.Value));

    /// <summary>
    /// The wealth the reason leaves the player with at no cost: its fixed level, or that of a
    /// common household less the drop. The player picks its wealth from here, and pays for a level above it.
    /// </summary>
    public WealthLevel FreeWealth => FixedWealth ?? Level(WealthLevel.Common.Value - WealthDrop);

    /// <summary>
    /// The wealth of the household a player of a wealth would have left: its own and the drop.
    /// Null where the reason fixes the wealth, and so says nothing of the household.
    /// </summary>
    public WealthLevel? HomeWealth(WealthLevel player) => FixedWealth is null ? Level(player.Value + WealthDrop) : null;
}

/// <summary>
/// The costs of the creation in creation points, all in one place so they can be tried
/// (docs/plans/player-start.md, "The steps of the creation"). They are those of the character
/// creation project.
/// </summary>
public static class Costs
{
    /// <summary>The creation points a player has.</summary>
    public const int Points = 10;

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
