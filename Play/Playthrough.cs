using System.Text.Json.Serialization;
using model;

namespace Play;

/// <summary>The foundation a save is played on, as the save writes it: the seed text, the generator version, the image style and the image background by their ids.</summary>
public sealed record SavedFoundation(string Seed, int GeneratorVersion, string ImageStyle, string ImageBackground)
{
    public static SavedFoundation Of(Foundation f) => new(f.Seed.Text, f.GeneratorVersion.Number, f.ImageStyle.Id, f.ImageBackground.Id);
}

/// <summary>
/// A playthrough as it is saved (docs/plans/playthrough-and-travel.md, "The playthrough"): the
/// foundation, the version of the rules of play, the playthrough seed and the log of actions. The
/// log is the truth: the state is replayed from it.
/// </summary>
public sealed class Playthrough
{
    /// <summary>A short name of the save: chosen by the player, or made from its name.</summary>
    public required string Id { get; init; }
    public required SavedFoundation Foundation { get; init; }
    /// <summary>The version of the rules of play the log was played with.</summary>
    public int PlayVersion { get; init; } = Rules.PlayVersion;
    /// <summary>Drawn when the playthrough is made: every draw of play is a hash of it.</summary>
    public uint PlaySeed { get; init; }
    /// <summary>When the save was last written.</summary>
    public DateTimeOffset Saved { get; set; }
    /// <summary>The actions, in order: the creation first. The number of an action is its place in the log.</summary>
    public List<PlayAction> Log { get; init; } = [];
}

/// <summary>One thing the player does: a record in the log, with what it produced.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "Action")]
[JsonDerivedType(typeof(CreateAction), "create")]
[JsonDerivedType(typeof(SetOutAction), "setOut")]
[JsonDerivedType(typeof(ArriveAction), "arrive")]
public abstract record PlayAction;

/// <summary>The creation of the player and its home. The player stands at the start: the capital of the kingdom (0, 0).</summary>
public sealed record CreateAction(Creation Creation, KingdomId StartKingdom, HamletId StartHamlet) : PlayAction;

/// <summary>Setting out to a hamlet by one of the ways the page offers: the checks are made, and the position becomes the leg.</summary>
/// <param name="Result">What it produced: null until it is played.</param>
public sealed record SetOutAction(KingdomId ToKingdom, HamletId To, WayChoice Way, LegResult? Result = null) : PlayAction;

/// <summary>Arriving at the end of the leg: the clock moves to the hour of the arrival, the position becomes the hamlet, the knowledge grows.</summary>
/// <param name="Hour">The hour of the arrival, as it was played.</param>
public sealed record ArriveAction(int? Hour = null, KingdomId? Kingdom = null, HamletId? Hamlet = null) : PlayAction;

/// <summary>What a leg produced.</summary>
/// <param name="Reached">The player got to the hamlet it set out to; false where it turned back at a barrier.</param>
/// <param name="EndKingdom">Where the leg ends: the destination, or the hamlet before the barrier it failed.</param>
/// <param name="Steps">How many steps of the way the player travelled.</param>
/// <param name="Checks">The check of the way first, where there is one, then one for each barrier it reached.</param>
/// <param name="TravelHours">The hours of travel, a failed check of the way counted, to a tenth.</param>
public sealed record LegResult(int SetOutHour, int ArriveHour, KingdomId EndKingdom, HamletId EndHamlet, bool Reached, int Steps,
    IReadOnlyList<CheckResult> Checks, double TravelHours);
