using model;
using WorldGenerator;

namespace Play;

/// <summary>Where the player is: at a hamlet, or on a leg to one.</summary>
/// <param name="Leg">The leg the player is on, from the hamlet before; null when it stands at the hamlet.</param>
public sealed record Position(KingdomId Kingdom, HamletId Hamlet, Leg? Leg = null)
{
    public bool OnALeg => Leg is not null;
}

/// <summary>A leg as the player travels it: the way, the part of it travelled, and what came of it.</summary>
public sealed record Leg(Way Way, IReadOnlyList<WayStep> Travelled, LegResult Result);

/// <summary>The state of a playthrough: replayed from the log, never written.</summary>
public sealed class PlayState
{
    /// <summary>Hours since the start of play.</summary>
    public int Clock { get; internal set; }

    /// <summary>The player as it was created.</summary>
    public Creation? Player { get; internal set; }

    /// <summary>The household the player comes from, where it still is.</summary>
    public Household? Home { get; internal set; }

    public Position? Position { get; internal set; }

    public Knowledge Knowledge { get; } = new();

    /// <summary>The legs the player has travelled, in order.</summary>
    public List<Leg> Legs { get; } = [];

    /// <summary>The same state, one line each: for a test to compare two states by.</summary>
    public string Digest() =>
        $"clock {Clock}\nposition {Position?.Kingdom}/{Position?.Hamlet} {(Position?.OnALeg == true ? "on a leg" : "at the hamlet")}\n"
        + string.Join("", Legs.Select(l => $"leg {PlayJsonText(l.Result)}\n")) + Knowledge.Digest();

    private static string PlayJsonText(LegResult result) => System.Text.Json.JsonSerializer.Serialize(result, PlayJson.Compact);
}

/// <summary>
/// One playthrough being played (docs/plans/playthrough-and-travel.md): the world of its
/// foundation, the save and the state. It plays an action by adding it to the log with what it
/// produced, and loads a save by playing its log again. The world is not thread-safe: every use of
/// it locks the gate the session is given, which the caller shares for its own use of the world.
/// </summary>
public sealed class Session
{
    private readonly object _gate;
    private readonly List<string> _warnings = [];
    private Network? _network;
    private WayFinder? _finder;
    private bool _replaying;

    private Session(World world, Playthrough save, object gate)
    {
        World = world;
        Save = save;
        _gate = gate;
    }

    public World World { get; }
    public Playthrough Save { get; }
    public PlayState State { get; } = new();

    /// <summary>What the load found: an action whose result differs from what the save holds, another version.</summary>
    public IReadOnlyList<string> Warnings => _warnings;

    /// <summary>The way on foot: nothing gives the player a mount or a cart yet.</summary>
    public Pace Walk => Pace.OnFoot;

    /// <summary>The advance of the kingdoms ahead of the player that play started; null when none runs.</summary>
    public Task? Preparing { get; private set; }

    /// <summary>A new playthrough: its first action is the creation. The player stands at the start.</summary>
    public static Session Begin(World world, Creation creation, KingdomId startKingdom, HamletId startHamlet, string id, object? gate = null, uint? playSeed = null)
    {
        var save = new Playthrough
        {
            Id = id, Foundation = SavedFoundation.Of(world.Foundation), PlaySeed = playSeed ?? Draws.NewPlaySeed(), Saved = DateTimeOffset.Now,
        };
        var session = new Session(world, save, gate ?? new object());
        session.Play(new CreateAction(creation, startKingdom, startHamlet));
        return session;
    }

    /// <summary>
    /// A save played again from its log. It refuses a save of a world of another seed. Another
    /// generator version or another version of the rules of play loads with a warning, and so does
    /// the first action whose result differs from what the save holds: the load goes on with what
    /// the replay gets.
    /// </summary>
    public static Session Load(World world, Playthrough save, object? gate = null)
    {
        if (save.Foundation.Seed != world.Foundation.Seed.Text)
            throw new InvalidOperationException($"The save \"{save.Id}\" is of the world \"{save.Foundation.Seed}\", and this world is \"{world.Foundation.Seed.Text}\".");
        var log = save.Log.ToList();
        var replay = new Playthrough
        {
            Id = save.Id, Foundation = save.Foundation, PlayVersion = save.PlayVersion, PlaySeed = save.PlaySeed, Saved = save.Saved,
        };
        var session = new Session(world, replay, gate ?? new object()) { _replaying = true };
        if (save.Foundation.GeneratorVersion != World.GeneratorVersion.Number)
            session._warnings.Add($"The save was played with generator version {save.Foundation.GeneratorVersion}, and this is version {World.GeneratorVersion.Number}: the world may have changed.");
        if (save.PlayVersion != Rules.PlayVersion)
            session._warnings.Add($"The save was played with version {save.PlayVersion} of the rules of play, and these are version {Rules.PlayVersion}.");
        if (log.Count == 0 || log[0] is not CreateAction)
            throw new InvalidOperationException($"The save \"{save.Id}\" does not start with the creation of the player.");
        try
        {
            foreach (var action in log) session.Play(action);
        }
        finally
        {
            session._replaying = false;
        }
        return session;
    }

    // ───────────────────────── What the player can do ─────────────────────────

    /// <summary>The network around the kingdom the player stands in.</summary>
    private Network NetworkAround(KingdomId kingdom)
    {
        if (_network?.Centre == kingdom) return _network;
        _network = new Network(World, kingdom);
        _finder = null;
        return _network;
    }

    private WayFinder Finder()
    {
        var at = State.Position ?? throw new InvalidOperationException("The player is nowhere yet.");
        var network = NetworkAround(at.Kingdom);
        return _finder ??= new WayFinder(network);
    }

    /// <summary>The network around the kingdom the player stands in: the nine kingdoms Settled.</summary>
    public Network Around()
    {
        lock (_gate) return Finder().Network;
    }

    /// <summary>The hamlet of land at a point within the nine kingdoms around the player; null elsewhere.</summary>
    public (KingdomId Kingdom, HamletId Hamlet)? HamletAt(WorldPoint p)
    {
        lock (_gate) return Finder().HamletAt(p);
    }

    /// <summary>The ways the player can take to a hamlet: the cheapest, and the cheapest without a barrier where it differs.</summary>
    public IReadOnlyList<Way> WaysTo(KingdomId kingdom, HamletId hamlet)
    {
        lock (_gate)
        {
            var at = State.Position;
            if (at is null || at.OnALeg) return [];
            return Finder().WaysTo(at.Kingdom, at.Hamlet, kingdom, hamlet);
        }
    }

    /// <summary>Sets out to a hamlet by a way. Null where there is no such way from where the player stands.</summary>
    public Leg? SetOut(KingdomId kingdom, HamletId hamlet, WayChoice choice)
    {
        lock (_gate)
        {
            if (State.Position is not { OnALeg: false }) return null;
            Play(new SetOutAction(kingdom, hamlet, choice));
            return State.Position?.Leg;
        }
    }

    /// <summary>Arrives at the end of the leg the player is on. False where it is on none.</summary>
    public bool Arrive()
    {
        lock (_gate)
        {
            if (State.Position is not { OnALeg: true }) return false;
            Play(new ArriveAction());
            return true;
        }
    }

    // ───────────────────────── The actions ─────────────────────────

    private void Warn(int number, string what)
    {
        if (_warnings.Any(w => w.StartsWith("Action ", StringComparison.Ordinal))) return; // the first that differs is reported
        _warnings.Add($"Action {number} ({what}) gave another result than the save holds: the load goes on with what the replay gets.");
    }

    /// <summary>Plays an action: a new one, or one of a log being played again. It is added to the log with what it produced.</summary>
    private void Play(PlayAction action)
    {
        lock (_gate)
        {
            var number = Save.Log.Count;
            var played = action switch
            {
                CreateAction create => Create(create, number),
                SetOutAction setOut => SetOutAt(setOut, number),
                ArriveAction arrive => ArriveAt(arrive, number),
                _ => throw new InvalidOperationException($"An unknown action: {action.GetType().Name}."),
            };
            Save.Log.Add(played);
        }
    }

    private PlayAction Create(CreateAction action, int number)
    {
        if (number != 0) throw new InvalidOperationException("The creation is the first action of a playthrough.");
        var creation = action.Creation;
        // The find is not run again: the home is taken from the creation, and only checked.
        var homeKingdom = World.Advance(creation.Home.Kingdom, KingdomStage.Housed);
        var home = creation.Home.Slot < homeKingdom.Households.Count ? homeKingdom.Households[creation.Home.Slot] : null;
        if (home is null || home.Race != creation.Player.Race)
            _warnings.Add($"The home of the player, household {creation.Home}, is not a {creation.Player.Race.Name} household of this world.");
        State.Player = creation;
        State.Home = home is not null && home.Race == creation.Player.Race ? home : null;
        State.Clock = 0;
        State.Position = new Position(action.StartKingdom, action.StartHamlet);
        Learning.AtStart(State.Knowledge, World, NetworkAround(action.StartKingdom), action.StartKingdom, action.StartHamlet, creation, State.Home);
        Prepare(action.StartKingdom, now: false);
        return action;
    }

    /// <summary>The words that tell why the check of the way failed.</summary>
    private static readonly string[] Delays =
    [
        "a wrong turn cost the better part of a day", "a day was lost to the weather", "the way was washed out and had to be gone around",
        "a lame foot slowed every step", "a guide pointed the wrong way", "a ford was too high to cross until the water fell",
    ];

    private PlayAction SetOutAt(SetOutAction action, int number)
    {
        var player = State.Player ?? throw new InvalidOperationException("No player yet.");
        var at = State.Position;
        if (at is null || at.OnALeg)
        {
            Warn(number, "set out");
            return action with { Result = null };
        }
        var way = Finder().Find(at.Kingdom, at.Hamlet, action.ToKingdom, action.To, action.Way);
        if (way is null)
        {
            if (_replaying) Warn(number, $"set out to {action.To}");
            else throw new InvalidOperationException($"There is no way to {action.To} of {action.ToKingdom}.");
            return action with { Result = null };
        }

        // The check of the way first, then a check at each barrier as the player reaches it.
        var draw = 0;
        var checks = new List<CheckResult>();
        var factor = 1.0;
        if (way.Check(Walk) is { } check)
        {
            var result = Checks.Make(player, check.Skill, check.Difficulty, "the way", Draws.Stream(Save.PlaySeed, Draws.CheckPurpose, number, draw++));
            if (!result.Success)
            {
                factor = Rules.FailedWay;
                var words = Draws.Stream(Save.PlaySeed, Draws.WordsPurpose, number, 0).Next();
                result = result with { Words = Delays[(int)Math.Floor(words * Delays.Length)] };
            }
            checks.Add(result);
        }
        var steps = way.Steps.Count;
        foreach (var barrier in way.Barriers)
        {
            var result = Checks.Make(player, barrier.Skill, barrier.Difficulty, barrier.What, Draws.Stream(Save.PlaySeed, Draws.CheckPurpose, number, draw++));
            checks.Add(result);
            if (result.Success) continue;
            steps = barrier.Step; // the player turns back at the end of the step before it
            break;
        }

        var travelled = way.Steps.Take(steps).ToList();
        var parts = travelled.Select(s => s.Hours(Walk)).Select(h => (h.Land * factor, h.Sea * factor)).ToList();
        var hours = Math.Max(1, Clock.Hours(parts));
        var (endKingdom, endHamlet) = steps == 0 ? (at.Kingdom, at.Hamlet) : (travelled[^1].Kingdom, travelled[^1].Hamlet);
        var leg = new LegResult(State.Clock, State.Clock + hours, endKingdom, endHamlet, steps == way.Steps.Count, steps, checks,
            Math.Round(parts.Sum(p => p.Item1 + p.Item2), 1));

        if (action.Result is { } held && !Same(held, leg)) Warn(number, $"set out to {action.To}");
        State.Position = at with { Leg = new Leg(way, travelled, leg) };
        // The journey hides the wait: the advance of the kingdom ahead starts as the player sets out.
        if (endKingdom != at.Kingdom) Prepare(endKingdom, now: false);
        return action with { Result = leg };
    }

    private PlayAction ArriveAt(ArriveAction action, int number)
    {
        if (State.Position?.Leg is not { } leg)
        {
            Warn(number, "arrive");
            return action;
        }
        var result = leg.Result;
        State.Clock = result.ArriveHour;
        State.Position = new Position(result.EndKingdom, result.EndHamlet);
        State.Legs.Add(leg);
        Learning.OnLeg(State.Knowledge, World, leg.Travelled, State.Clock);
        Learning.OnArrival(State.Knowledge, World, NetworkAround(result.EndKingdom), result.EndKingdom, result.EndHamlet, State.Clock);
        if (action.Hour is { } hour && (hour != result.ArriveHour || action.Kingdom != result.EndKingdom || action.Hamlet != result.EndHamlet))
            Warn(number, "arrive");
        Prepare(result.EndKingdom, now: false);
        return new ArriveAction(result.ArriveHour, result.EndKingdom, result.EndHamlet);
    }

    private static bool Same(LegResult a, LegResult b) =>
        System.Text.Json.JsonSerializer.Serialize(a, PlayJson.Compact) == System.Text.Json.JsonSerializer.Serialize(b, PlayJson.Compact);

    // ───────────────────────── The kingdoms ahead ─────────────────────────

    /// <summary>
    /// The advance of the kingdoms around the player (point 9): the kingdom it stands in, or sets out
    /// to, Peopled, and the kingdoms that border it Settled. It runs apart from the action, so the
    /// journey hides the wait, and keeps the data of the kingdoms near the player. A replay asks
    /// only the stages each action reads, so it starts none.
    /// </summary>
    private void Prepare(KingdomId kingdom, bool now)
    {
        if (_replaying) return;
        void Run()
        {
            lock (_gate)
            {
                World.Advance(kingdom, KingdomStage.Peopled);
                for (var dj = -1; dj <= 1; dj++)
                    for (var di = -1; di <= 1; di++)
                        World.Advance(new KingdomId(kingdom.Coord.Offset(di, dj)), KingdomStage.Settled);
                World.EvictOldest(Rules.KeptKingdoms);
            }
        }
        if (now) Run();
        else Preparing = Task.Run(Run);
    }
}
