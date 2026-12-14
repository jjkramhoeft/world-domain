using model;

namespace Play;

/// <summary>
/// The numbers of the rules of play (docs/plans/playthrough-and-travel.md), all in one place so
/// they can be measured and set. They are first values: section "To measure" of the plan says
/// how each is to be set.
/// </summary>
public static class Rules
{
    /// <summary>
    /// The version of the rules of play a log is played with. Raise it by hand when a rule of
    /// play changes: a save of an older version replays with a warning.
    /// </summary>
    public const int PlayVersion = 1;

    /// <summary>What a step over the land off the routes costs, as a multiple of a road over the same cells.</summary>
    public const double OffRoad = 2;

    /// <summary>The hours of travel in a day on land and on the rivers: the rest of the day the traveller rests.</summary>
    public const int LandHoursADay = 8;

    /// <summary>The hours of travel in a day on a sea lane: the ship sails on through the night.</summary>
    public const int SeaHoursADay = 24;

    /// <summary>A failed check of the way makes the leg take this much as long.</summary>
    public const double FailedWay = 1.5;

    /// <summary>A leg is over the mountains, and its check of the way one step harder, when this share of its hours or more is in them.</summary>
    public const double MountainShare = 0.25;

    /// <summary>The difficulties of skills.md, "What reads a skill".</summary>
    public const int Easy = 8, Normal = 12, Hard = 16, VeryHard = 20, Legendary = 26;

    /// <summary>The check of the way on a road, on foot, on a mount or with a cart.</summary>
    public const int RoadDifficulty = Easy;

    /// <summary>The check of the way on a river route, and off the routes.</summary>
    public const int RiverDifficulty = Normal, LandDifficulty = Normal;

    /// <summary>A leg over the mountains is this much harder.</summary>
    public const int MountainStep = Hard - Normal;

    /// <summary>The checks of the barriers.</summary>
    public const int MountainBarrier = Hard, RiverBarrier = Normal, LakeBarrier = Hard;

    /// <summary>How many kingdoms play keeps the data of: the nearest to the player are asked for last.</summary>
    public const int KeptKingdoms = 300;
}

/// <summary>
/// How fast a way goes, in travel cost a day of travel: on foot, on a mount, with a cart and by
/// boat (docs/plans/playthrough-and-travel.md, "The pace"). The player walks until something
/// gives it a mount or a cart.
/// </summary>
public sealed record Pace(string Id, string Name, double CostADay)
{
    public static readonly Pace OnFoot = new("onFoot", "On foot", 30);
    public static readonly Pace OnAMount = new("onAMount", "On a mount", 45);
    public static readonly Pace WithACart = new("withACart", "With a cart", 25);
    public static readonly Pace ByBoat = new("byBoat", "By boat", 30);

    public static readonly IReadOnlyList<Pace> All = [OnFoot, OnAMount, WithACart, ByBoat];

    /// <summary>The skill of the check of the way on a road at this pace.</summary>
    public Skill RoadSkill => this == OnAMount ? Skill.Riding : this == WithACart ? Skill.Driving : Skill.Running;
}

/// <summary>
/// The draws of play (docs/plans/playthrough-and-travel.md, point 7): a hash of the playthrough
/// seed, a purpose of its own, the number of the action in the log and the number of the draw
/// within the action. No generation rule draws from them.
/// </summary>
public static class Draws
{
    /// <summary>The dice of a check.</summary>
    public const uint CheckPurpose = 0x7c01;

    /// <summary>The words that tell why a check of the way failed.</summary>
    public const uint WordsPurpose = 0x7c02;

    public static WorldGenerator.Basics.Sfc32 Stream(uint playSeed, uint purpose, int action, int draw) =>
        new(WorldGenerator.Basics.Hashing.Hash4(playSeed, purpose, action, draw));

    /// <summary>A new playthrough seed: drawn once, when the playthrough is made.</summary>
    public static uint NewPlaySeed() => BitConverter.ToUInt32(System.Security.Cryptography.RandomNumberGenerator.GetBytes(4));
}
