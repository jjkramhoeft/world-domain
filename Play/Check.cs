using model;

namespace Play;

/// <summary>
/// Whoever makes a check: the player, or a person of the world, for the plans after this one.
/// </summary>
public interface ICheckTaker
{
    /// <summary>An ability at the age of the one who checks.</summary>
    int AbilityOf(Ability ability);

    /// <summary>The rank in a skill: 0 for one it holds no rank in.</summary>
    int RankOf(Skill skill);

    /// <summary>Whether it can try a skill: an open one, or a locked one it holds.</summary>
    bool CanTry(Skill skill);
}

/// <summary>A person of the world as one who checks: its stats at its age, its skills.</summary>
public sealed class PersonTaker(Person person) : ICheckTaker
{
    public int AbilityOf(Ability ability) => person.Stats?.Of(ability) ?? 0;
    public int RankOf(Skill skill) => person.Rank(skill);
    public bool CanTry(Skill skill) => person.Holds(skill);
}

/// <summary>One check, and what came of it.</summary>
/// <param name="What">What was checked, in words: "the way", "a river".</param>
/// <param name="Ability">The ability of the skill at the age of the one who checked.</param>
/// <param name="Roll">Two dice of six less 7: −5 to 5.</param>
/// <param name="Words">Why it failed, in words, where it did.</param>
public sealed record CheckResult(string What, Skill Skill, int Difficulty, int Ability, int Rank, int Roll, bool Success, string? Words = null)
{
    /// <summary>The ability plus twice the rank.</summary>
    public int Score => Ability + 2 * Rank;
}

/// <summary>
/// The check of skills.md, "What reads a skill": the ability of the skill at the age of the one
/// who checks, plus twice its rank, plus two dice of six less 7, against the difficulty. A locked
/// skill it does not hold is no check: it fails.
/// </summary>
public static class Checks
{
    public static CheckResult Make(ICheckTaker taker, Skill skill, int difficulty, string what, WorldGenerator.Basics.Sfc32 dice)
    {
        var first = 1 + (int)Math.Floor(dice.Next() * 6);
        var second = 1 + (int)Math.Floor(dice.Next() * 6);
        if (!taker.CanTry(skill)) return new CheckResult(what, skill, difficulty, taker.AbilityOf(skill.Ability), 0, 0, false);
        var (ability, rank, roll) = (taker.AbilityOf(skill.Ability), taker.RankOf(skill), first + second - 7);
        return new CheckResult(what, skill, difficulty, ability, rank, roll, ability + 2 * rank + roll >= difficulty);
    }
}
