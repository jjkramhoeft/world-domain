namespace model;

/// <summary>A skill a person holds and how far it has learned it (society-generation.md section 12).</summary>
/// <param name="Skill">The skill.</param>
/// <param name="Rank">The rank: 0 to <see cref="Skill.HighestRank"/>.</param>
public readonly record struct SkillRank(Skill Skill, int Rank);
