using System.Text.Json.Serialization;
using model;
using WorldGenerator.People;

namespace Play;

/// <summary>What the player has chosen of itself, with every choice resolved: the first part of the creation.</summary>
/// <param name="Age">The age in the years of its race.</param>
/// <param name="HumanAge">The age in human years: the find, the looks and the stats read it.</param>
public sealed record Player(
    Race Race, Sex Sex, int Age, int HumanAge, int GrownHeightCm, int GrownWeightKg, Reason Reason, WealthLevel Wealth,
    SkinColor? Skin, EyeColor? Eyes, HairColor? Hair, Hairstyle? Hairstyle, Outfit? Outfit, Color? MainColor, Color? AccentColor, Fabric? Fabric,
    IReadOnlyList<Accessory> Accessories, string GivenName, int Spent, int PresenceBonus)
{
    [JsonIgnore]
    public LifeStage Stage => LifeStage.Of(HumanAge);
}

/// <summary>What the player is to the head of its home household.</summary>
public enum Relation { Child, Sibling }

/// <summary>
/// A person the playthrough adds to the family of the player, beside the player: a parent the
/// household does not hold. It is played data, and no person of the world.
/// </summary>
/// <param name="Age">The age in the years of its race.</param>
/// <param name="HumanAge">The age in human years.</param>
/// <param name="State">Where the person is at the start of play: dead or missing.</param>
public sealed record AddedPerson(string GivenName, string Surname, Sex Sex, int Age, int HumanAge, string Role, string State)
{
    [JsonIgnore]
    public string Name => GivenName + " " + Surname;
}

/// <summary>One part of the story of a reason: somebody or something of the world the player is after.</summary>
/// <param name="Known">What the player is told of it at the start.</param>
/// <param name="Secret">Who or what it is in the world: for the one who tunes the find, not for the player.</param>
/// <param name="PlaceKnown">Whether the player knows where it is.</param>
/// <param name="Settlement">The settlement it is at, where the story names one.</param>
public sealed record Part(string Role, string Known, string Secret, WorldPoint? Where = null, string? Place = null, bool PlaceKnown = false,
    SettlementId? Settlement = null);

/// <summary>The story of the player at the start: what it knows of its home, and what it is after.</summary>
public sealed record Story(IReadOnlyList<string> Knows, IReadOnlyList<Part> After, bool SurnameKnown, bool HometownKnown);

/// <summary>
/// The sheet as the player left it (docs/plans/player-start.md, part three): the vocations, the
/// abilities fully grown, the facets, the convictions and the skills it holds with their ranks,
/// each by the id of its value. It is what the creation produced, so a replay reads it and does
/// not draw it again.
/// </summary>
/// <param name="Skills">The rank of every skill the player holds, by id: a locked skill it can try is there at 0, an open skill it has no rank in is not.</param>
public sealed record Sheet(
    Vocation? Vocation, Vocation? SecondVocation, Grade? Grade,
    IReadOnlyDictionary<string, int> Abilities, IReadOnlyDictionary<string, int> Facets, IReadOnlyDictionary<string, int> Convictions,
    IReadOnlyDictionary<string, int> Skills);

/// <summary>
/// The creation of the player as the first action of a playthrough holds it: the choices, the
/// sheet, and what the find produced: the home household by its identity, what the player is to
/// its head, a parent the playthrough adds and the story of its reason.
/// </summary>
/// <param name="Surname">The surname of the home household: the player's, whether it knows it or not.</param>
public sealed record Creation(Player Player, Sheet Sheet, HouseholdId Home, Relation Relation, string Surname, AddedPerson? Parent, Story Story)
    : ICheckTaker
{
    /// <summary>The name the player goes by: with its surname where its story lets it know it.</summary>
    [JsonIgnore]
    public string Name => Story.SurnameKnown ? $"{Player.GivenName} {Surname}" : Player.GivenName;

    /// <summary>An ability at the age of the player, from the sheet fully grown.</summary>
    public int AbilityOf(Ability ability) =>
        StatsRules.AbilityAt(ability, Sheet.Abilities.GetValueOrDefault(ability.Id), Player.Stage);

    public int RankOf(Skill skill) => Sheet.Skills.GetValueOrDefault(skill.Id);

    public bool CanTry(Skill skill) => !skill.Locked || Sheet.Skills.ContainsKey(skill.Id);
}
