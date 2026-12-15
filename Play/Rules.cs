namespace Play;

/// <summary>The numbers of the rules of play, all in one place so they can be measured and set.</summary>
public static class Rules
{
    /// <summary>
    /// The difficulties of skills.md, "What reads a skill". They are first values: an untrained
    /// ability of 7 makes Easy 42 % of the time and Normal 3 %, so they are to be set again when
    /// something in play asks for a check.
    /// </summary>
    public const int Easy = 8, Normal = 12, Hard = 16, VeryHard = 20, Legendary = 26;
}
