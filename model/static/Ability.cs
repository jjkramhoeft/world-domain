namespace model;

/// <summary>
/// An ability: what a person can do (society-generation.md section 10). Ten abilities, each from
/// 1 to 20, where the average grown person of a human race has 7. The stats of a person hold one
/// number for each, in the order of the list.
/// </summary>
public sealed class Ability : StaticType<Ability>
{
    public static readonly Ability Might = new("might", "Might", AbilityGroup.Body, "Strength and force.");
    public static readonly Ability Agility = new("agility", "Agility", AbilityGroup.Body, "Speed and coordination of the whole body.");
    public static readonly Ability Dexterity = new("dexterity", "Dexterity", AbilityGroup.Body, "Precise, controlled work of the hands and the fingers.");
    public static readonly Ability Endurance = new("endurance", "Endurance", AbilityGroup.Body, "Stamina, health and toughness.");
    public static readonly Ability Magic = new("magic", "Magic", AbilityGroup.Mind, "The power to work magic, and how fast it comes back.");
    public static readonly Ability Wits = new("wits", "Wits", AbilityGroup.Mind, "Reasoning, memory and learning.");
    public static readonly Ability Attunement = new("attunement", "Attunement", AbilityGroup.Mind, "The bond with beasts, and the feel for land, weather and living things.");
    public static readonly Ability Insight = new("insight", "Insight", AbilityGroup.Mind, "Perception, reading people and intuition.");
    public static readonly Ability Presence = new("presence", "Presence", AbilityGroup.Bearing, "Charm, authority and force of personality.");
    public static readonly Ability Beauty = new("beauty", "Beauty", AbilityGroup.Bearing, "Looks, build and posture.");

    /// <summary>The lowest and the highest number an ability can have.</summary>
    public const int Lowest = 1, Highest = 20;

    /// <summary>The group of the ability: it picks the factor of a life stage.</summary>
    public AbilityGroup Group { get; }

    /// <summary>What the ability covers.</summary>
    public string Description { get; }

    private Ability(string id, string name, AbilityGroup group, string description) : base(id, name) =>
        (Group, Description) = (group, description);
}
