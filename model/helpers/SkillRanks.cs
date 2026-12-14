using System.Collections;

namespace model;

/// <summary>
/// The skills a person holds with their ranks, in the order of <see cref="Skill.All"/>, kept in
/// two bytes each: the index of the skill and the rank. A kingdom holds the skills of every person.
/// </summary>
public sealed class SkillRanks : IReadOnlyList<SkillRank>
{
    /// <summary>No skill: a child below the age its race gives skills from.</summary>
    public static readonly SkillRanks None = new([]);

    private readonly byte[] values;

    /// <param name="ranks">The skills and their ranks, in the order of the list of skills, each once.</param>
    public SkillRanks(IEnumerable<SkillRank> ranks)
    {
        var list = ranks.ToList();
        values = new byte[2 * list.Count];
        for (var k = 0; k < list.Count; k++)
        {
            var (skill, rank) = (list[k].Skill, list[k].Rank);
            if (k > 0 && skill.Index <= list[k - 1].Skill.Index)
                throw new ArgumentException("The skills of a person are in the order of the list, each once.", nameof(ranks));
            if (rank is < Skill.LowestRank or > Skill.HighestRank)
                throw new ArgumentException($"The rank of '{skill.Id}' is outside {Skill.LowestRank} to {Skill.HighestRank}.", nameof(ranks));
            values[2 * k] = checked((byte)skill.Index);
            values[2 * k + 1] = (byte)rank;
        }
    }

    public int Count => values.Length / 2;

    public SkillRank this[int index] =>
        (uint)index < (uint)Count
            ? new SkillRank(Skill.All[values[2 * index]], values[2 * index + 1])
            : throw new ArgumentOutOfRangeException(nameof(index));

    public IEnumerator<SkillRank> GetEnumerator()
    {
        for (var k = 0; k < Count; k++) yield return this[k];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
