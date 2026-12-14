namespace model;

/// <summary>
/// The kind of play a skill serves (society-generation.md section 12): nine groups. A view
/// shows the skills of a person by group.
/// </summary>
public sealed class SkillGroup : StaticType<SkillGroup>
{
    public static readonly SkillGroup Travel = new("travel", "Travel",
        "Moving across the map: mounts, carts, boats, ships, the land of each biome.",
        "A journey: speed, cost, the dangers of a route.");
    public static readonly SkillGroup Wilderness = new("wilderness", "Wilderness",
        "Living off the land and dealing with beasts.",
        "A journey off the roads, a hunt.");
    public static readonly SkillGroup Body = new("body", "Body",
        "What a trained body can do: lift, climb, swim, tumble.",
        "Quest actions, travel.");
    public static readonly SkillGroup Combat = new("combat", "Combat",
        "Fighting, by kind of weapon.",
        "Combat, when it is designed.");
    public static readonly SkillGroup Stealth = new("stealth", "Stealth",
        "Not being seen, and seeing those who try.",
        "Quest actions.");
    public static readonly SkillGroup Interaction = new("interaction", "Interaction",
        "Dealing with people.",
        "Dialogue, trade, a faction.");
    public static readonly SkillGroup Knowledge = new("knowledge", "Knowledge",
        "What a person knows and can read.",
        "Dialogue, quest clues.");
    public static readonly SkillGroup Care = new("care", "Care",
        "Keeping bodies and gear going.",
        "Travel, after a fight.");
    public static readonly SkillGroup Supernatural = new("supernatural", "Supernatural",
        "Magic and the holy.",
        "Quest actions, when magic is designed.");

    /// <summary>What the skills of the group cover.</summary>
    public string Description { get; }

    /// <summary>What play reads the skills of the group in.</summary>
    public string ReadIn { get; }

    /// <summary>The skills of the group, in the order of <see cref="Skill.All"/>.</summary>
    public IEnumerable<Skill> Skills => Skill.All.Where(s => s.Group == this);

    private SkillGroup(string id, string name, string description, string readIn) : base(id, name) =>
        (Description, ReadIn) = (description, readIn);
}
