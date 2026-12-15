using model;

namespace Play;

/// <summary>Where the player is: at a hamlet. Where a settlement stands on it, the player is at that settlement.</summary>
public sealed record Position(KingdomId Kingdom, HamletId Hamlet);

/// <summary>The time of a playthrough: a whole number of hours since the start of play. Day 1 begins at hour 0.</summary>
public static class Clock
{
    public const int HoursADay = 24;

    /// <summary>The day of an hour, from 1.</summary>
    public static int DayOf(int hour) => hour / HoursADay + 1;

    /// <summary>The hour of the day of an hour: 0 to 23.</summary>
    public static int HourOfDay(int hour) => hour % HoursADay;
}

/// <summary>
/// The draws of play (readme, "Playthrough"): a hash of the playthrough seed, a purpose of its own,
/// the number of the action of the player and the number of the draw within the action. No generation
/// rule draws from them.
/// </summary>
public static class Draws
{
    /// <summary>The dice of a check.</summary>
    public const uint CheckPurpose = 0x7c01;

    public static WorldGenerator.Basics.Sfc32 Stream(uint playSeed, uint purpose, int action, int draw) =>
        new(WorldGenerator.Basics.Hashing.Hash4(playSeed, purpose, action, draw));

    /// <summary>A new playthrough seed: drawn once, when the playthrough is made.</summary>
    public static uint NewPlaySeed() => BitConverter.ToUInt32(System.Security.Cryptography.RandomNumberGenerator.GetBytes(4));
}
