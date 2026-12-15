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

    /// <summary>The seed of the words of a line of a talk: the draw is the try, as a line is asked for again when it does not keep to its facts.</summary>
    public const uint LinePurpose = 0x7c03;

    /// <summary>A draw of play as one number: a seed for something outside, such as the text model.</summary>
    public static uint SeedOf(uint playSeed, uint purpose, int action, int draw) =>
        WorldGenerator.Basics.Hashing.Hash4(playSeed, purpose, action, draw);

    public static WorldGenerator.Basics.Sfc32 Stream(uint playSeed, uint purpose, int action, int draw) =>
        new(WorldGenerator.Basics.Hashing.Hash4(playSeed, purpose, action, draw));

    /// <summary>A new playthrough seed: drawn once, when the playthrough is made.</summary>
    public static uint NewPlaySeed() => BitConverter.ToUInt32(System.Security.Cryptography.RandomNumberGenerator.GetBytes(4));
}

/// <summary>
/// The foundation a playthrough is played on, as a save names it: the seed text, the generator
/// version, and the image style and the image background of its pictures. The Parameter Set is
/// defined in code only and is not named.
/// </summary>
public sealed record FoundationRef(string Seed, int GeneratorVersion, ImageStyle ImageStyle, ImageBackground ImageBackground)
{
    public static FoundationRef Of(Foundation foundation) =>
        new(foundation.Seed.Text, foundation.GeneratorVersion.Number, foundation.ImageStyle, foundation.ImageBackground);

    /// <summary>
    /// Whether a playthrough of this foundation can be played on another: not on a world of
    /// another seed, and with a warning on a world of another generator version.
    /// </summary>
    public WorldFit FitOf(Foundation world) =>
        model.Seed.FromText(Seed).Value != world.Seed.Value ? WorldFit.OtherWorld
        : GeneratorVersion != world.GeneratorVersion.Number ? WorldFit.OtherVersion
        : WorldFit.Same;
}

/// <summary>How the foundation of a playthrough fits a world.</summary>
public enum WorldFit
{
    /// <summary>The world the playthrough was begun on.</summary>
    Same,
    /// <summary>The same seed, made by another version of the generator: it loads, with a warning.</summary>
    OtherVersion,
    /// <summary>A world of another seed: the playthrough does not load into it.</summary>
    OtherWorld,
}

/// <summary>
/// One game played on a foundation (readme, "Playthrough"): the player as it was created, and
/// everything that has changed since the start of play. It is the state itself, and a save holds
/// it as it is (docs/plans/first-play.md, "The playthrough and its save"). Only an action of
/// <c>Play</c> changes it.
/// </summary>
public sealed class Playthrough
{
    public Playthrough(FoundationRef foundation, uint seed, Creation creation, Position position, Knowledge knowledge, int hour = 0, int actions = 0,
        Memories? memories = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(hour);
        ArgumentOutOfRangeException.ThrowIfNegative(actions);
        (Foundation, Seed, Creation, Position, Knowledge, Hour, Actions) = (foundation, seed, creation, position, knowledge, hour, actions);
        Memories = memories ?? new Memories();
    }

    /// <summary>The foundation it is played on.</summary>
    public FoundationRef Foundation { get; }

    /// <summary>The playthrough seed: drawn once, when the playthrough is made.</summary>
    public uint Seed { get; }

    /// <summary>The player as it was created.</summary>
    public Creation Creation { get; }

    /// <summary>What the player knows of the world.</summary>
    public Knowledge Knowledge { get; }

    /// <summary>What the playthrough holds of the persons the player has met.</summary>
    public Memories Memories { get; }

    /// <summary>Where the player is.</summary>
    public Position Position { get; internal set; }

    /// <summary>The time of the playthrough: whole hours since the start of play.</summary>
    public int Hour { get; internal set; }

    /// <summary>How many actions the player has taken. A draw of play is a hash of the seed, this number and the number of the draw.</summary>
    public int Actions { get; internal set; }

    /// <summary>
    /// The name of the playthrough, and of its save: the name the player goes by and the
    /// playthrough seed, in small letters, digits and hyphens.
    /// </summary>
    public string Name
    {
        get
        {
            var words = new string([.. Creation.Name.ToLowerInvariant().Select(c => c is >= 'a' and <= 'z' or >= '0' and <= '9' ? c : ' ')])
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return $"{(words.Length == 0 ? "player" : string.Join('-', words))}-{Seed:x8}";
        }
    }

    /// <summary>
    /// A new playthrough at the start of play: hour 0, no action taken, a seed of its own, and
    /// the player at a settlement with what it knows there.
    /// </summary>
    public static Playthrough Begin(WorldGenerator.World world, Creation creation, Kingdom kingdom, Settlement settlement) =>
        new(FoundationRef.Of(world.Foundation), Draws.NewPlaySeed(), creation, new Position(kingdom.Id, settlement.Hamlet),
            KnownAtStart(world, kingdom, settlement, creation.Story));

    /// <summary>
    /// What the player knows at the start of play (docs/plans/first-play.md, "Knowledge and the
    /// map"). The start is an arrival (<see cref="Arrival"/>): the player sees the hamlet, the
    /// settlement and the kingdom it stands in, and hears of the hamlets around. Beside that it
    /// has heard of the ruling faction, of the routes of the travel network from where it stands
    /// with the settlements at their other ends, and of the settlements its story tells it the
    /// place of. The routes are those of the kingdom and of the kingdoms that border it, which
    /// are taken to Settled, so what the player knows does not depend on what the world held.
    /// </summary>
    public static Knowledge KnownAtStart(WorldGenerator.World world, Kingdom kingdom, Settlement settlement, Story story)
    {
        var known = new Knowledge();
        Arrival.Teach(known, world, new Position(kingdom.Id, settlement.Hamlet), 0);
        if (kingdom.Ruling is { } ruling) known.Learn(ruling.Id, Familiarity.HeardOf, 0);

        // A settlement is heard of with the hamlet it stands on, so that the map has land under its name.
        void HearOf(SettlementId id) => Arrival.HearOf(known, world, id, 0);

        foreach (var route in Network.RoutesAt(world, kingdom.Id, settlement.Hamlet))
        {
            known.Learn(RouteKey.Of(route), Familiarity.HeardOf, 0);
            var (otherKingdom, otherHamlet) = route.From == settlement.Hamlet ? (route.ToKingdom, route.To) : (route.FromKingdom, route.From);
            if (world.Advance(otherKingdom, KingdomStage.Settled).Settlements.FirstOrDefault(s => s.Hamlet == otherHamlet) is { } end) HearOf(end.Id);
        }
        foreach (var part in story.After)
            if (part is { PlaceKnown: true, Settlement: { } place }) HearOf(place);
        return known;
    }
}
