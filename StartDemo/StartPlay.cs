using model;
using Play;
using WorldGenerator;
using WorldGenerator.Rendering;

namespace StartDemo;

/// <summary>
/// The step On the road (docs/plans/playthrough-and-travel.md, "The page"): the playthrough of the
/// player made in the steps before it. Play begins with the creation as its first action; the
/// player picks a hamlet on the map, the game shows the ways there, and the player sets out and
/// arrives. A save is its log of actions, and a load plays the log again.
/// </summary>
public sealed partial class StartHost
{
    public const int RoadWidth = 900, RoadHeight = 700;
    /// <summary>How many kingdoms the map of the road shows across: the land a leg of a few days reaches.</summary>
    public const double KingdomsAcross = 1.6;

    private readonly SaveStore _saves = new(SaveStore.DefaultFolder());
    private Session? _session;
    /// <summary>The actions of the log when it was last saved.</summary>
    private int _savedActions;
    private ((KingdomId, HamletId) At, int Version, byte[] Png, MapView View)? _roadMap;

    /// <summary>
    /// Begins play with the player as it is made: the creation is the first action of a new
    /// playthrough, at the place of the start. Null before a home is found, or while the player
    /// has spent more than it has.
    /// </summary>
    public object? BeginPlay()
    {
        lock (_gate)
        {
            if (Home is not { } r) return null;
            var picks = VocationsOf(r);
            var drawn = DrawnStats(r, picks.Vocation);
            if (CostsOf(r, picks, drawn, SkillsOf(r, picks).Rows).Sum(c => c.Points) > Costs.Points) return null;
            var creation = new Creation(r.Player, ResolvedSheet(r), r.Home.Household.Id, r.Home.Relation, r.Home.Household.Surname,
                r.Parent, r.Story);
            var id = SaveStore.SafeId($"{r.Player.GivenName}-{DateTime.Now:yyyyMMdd-HHmmss}");
            _session = Session.Begin(_world, creation, r.Start.Id, r.StartSettlement.Hamlet, id, _gate);
            _savedActions = 0;
            return Road();
        }
    }

    /// <summary>The saves, the last saved first, with whether each is of the world the demo holds now.</summary>
    public object Saves()
    {
        var seed = _world.Foundation.Seed.Text;
        return _saves.List().Select(s => new { s.Id, s.Seed, Saved = s.Saved.ToString("yyyy-MM-dd HH:mm"), s.Actions, ThisWorld = s.Seed == seed });
    }

    /// <summary>Writes the playthrough. Null where there is none.</summary>
    public object? SavePlay()
    {
        lock (_gate)
        {
            if (_session is not { } s) return null;
            _saves.Write(s.Save);
            _savedActions = s.Save.Log.Count;
            return Road();
        }
    }

    /// <summary>
    /// Loads a save by playing its log again. A save of another foundation takes the demo to the
    /// world of that foundation first. Throws where the save cannot be played.
    /// </summary>
    public object LoadPlay(string id)
    {
        var save = _saves.Read(id) ?? throw new InvalidOperationException($"There is no save \"{id}\".");
        var f = _world.Foundation;
        if (save.Foundation.Seed != f.Seed.Text || save.Foundation.ImageStyle != f.ImageStyle.Id || save.Foundation.ImageBackground != f.ImageBackground.Id)
            Replace(save.Foundation.Seed, save.Foundation.ImageStyle, save.Foundation.ImageBackground);
        lock (_gate)
        {
            _session = Session.Load(_world, save, _gate);
            _savedActions = _session.Save.Log.Count;
            return Road()!;
        }
    }

    // ───────────────────────── What the player sees ─────────────────────────

    /// <summary>Where the player stands, or set out from: the spot of its hamlet.</summary>
    private static WorldPoint SpotOf(Session session, Position at)
    {
        var network = session.Around();
        return network.SpotOf(at.Kingdom, at.Hamlet) ?? network.Raster.CentreOf(network.Raster.CellAt(session.World.Cells.Kingdoms.Site(at.Kingdom.Coord)));
    }

    /// <summary>The map of the road around the player: the land only, so that the page draws what the player knows on it.</summary>
    private MapView RoadMapOf(Session session, Position at)
    {
        if (_roadMap is { } held && held.At == (at.Kingdom, at.Hamlet) && held.Version == _version) return held.View;
        var centre = SpotOf(session, at);
        var mpp = KingdomsAcross * _world.Cells.KingdomSize / RoadWidth;
        var view = new MapView(centre.X - mpp * RoadWidth / 2, centre.Y - mpp * RoadHeight / 2, mpp, RoadWidth, RoadHeight);
        var png = MapRenderer.Render(_world, view, MapMode.Atlas, new MapLayers { OtherBorders = false }).ToPng();
        _roadMap = ((at.Kingdom, at.Hamlet), _version, png, view);
        return view;
    }

    public byte[]? RoadMapPng()
    {
        lock (_gate)
        {
            if (_session is not { } s || s.State.Position is not { } at) return null;
            RoadMapOf(s, at);
            return _roadMap?.Png;
        }
    }

    private string KingdomName(KingdomId id) => _world.Advance(id, KingdomStage.Planned).Name ?? "a kingdom without a name";

    /// <summary>A settlement by its identity, from its Prospect: it needs its kingdom Planned only.</summary>
    private (string Name, string KindId, string Kind, WorldPoint Spot, HamletId Hamlet) PlaceOf(SettlementId id)
    {
        var kingdom = _world.Advance(id.Kingdom, KingdomStage.Planned);
        var prospect = kingdom.Prospects[id.Slot];
        var capital = kingdom.Seat?.Hamlet == prospect.Hamlet;
        return (prospect.Name ?? "a place without a name", capital ? "capital" : prospect.For.Id,
            capital ? "capital" : prospect.For.Name.ToLowerInvariant(), prospect.Spot, prospect.Hamlet);
    }

    /// <summary>A hamlet in words: its settlement, or the open land of its biome.</summary>
    private string PlaceName(KingdomId kingdom, HamletId hamlet)
    {
        if (Learning.SettlementOn(_world, kingdom, hamlet) is { } id) return PlaceOf(id).Name;
        var biome = _world.Advance(kingdom, KingdomStage.Planned).Hamlets.FirstOrDefault(h => h.Id == hamlet)?.Biome;
        return biome is null ? "open land" : $"open {biome.Name.ToLowerInvariant()}";
    }

    private static string Time(int hour) => $"day {Clock.DayOf(hour)}, {Clock.HourOfDay(hour):00}:00";

    /// <summary>The chance in percent that two dice of six less 7 make up what a score lacks of a difficulty.</summary>
    private static int Chance(int score, int difficulty)
    {
        var made = 0;
        for (var a = 1; a <= 6; a++)
            for (var b = 1; b <= 6; b++)
                if (score + a + b - 7 >= difficulty) made++;
        return (int)Math.Round(made * 100 / 36.0);
    }

    private static object CheckAhead(Creation player, Skill skill, int difficulty, string what)
    {
        var canTry = player.CanTry(skill);
        var score = player.AbilityOf(skill.Ability) + 2 * player.RankOf(skill);
        return new
        {
            What = what, Skill = skill.Name, Difficulty = difficulty, CanTry = canTry,
            Score = canTry ? score : (int?)null, Chance = canTry ? Chance(score, difficulty) : 0,
        };
    }

    /// <summary>A check that was made, in words.</summary>
    private static string CheckWords(Creation player, CheckResult c)
    {
        var at = c.What == "the way" ? "The way" : $"At {c.What}";
        if (!player.CanTry(c.Skill))
            return $"{at}: {c.Skill.Name.ToLowerInvariant()} against {c.Difficulty}. It is a locked skill you cannot try: failed.";
        var dice = c.Roll >= 0 ? $"+ {c.Roll}" : $"− {-c.Roll}";
        var outcome = c.Success ? "made it" : "failed" + (c.Words is null ? "" : $": {c.Words}");
        return $"{at}: {c.Skill.Name.ToLowerInvariant()} against {c.Difficulty}. Ability {c.Ability} + {2 * c.Rank} for rank {c.Rank} {dice} on the dice = {c.Score + c.Roll}: {outcome}.";
    }

    /// <summary>A line through points, in the pixels of the map, as the points of an SVG polyline.</summary>
    private static string Line(MapView view, IEnumerable<WorldPoint> points)
    {
        var parts = new List<string>();
        string? last = null;
        foreach (var p in points)
        {
            var xy = FormattableString.Invariant($"{view.ToPixelX(p.X):0.#},{view.ToPixelY(p.Y):0.#}");
            if (xy != last) parts.Add(xy);
            last = xy;
        }
        return string.Join(' ', parts);
    }

    private object LegView(Creation player, Leg leg, MapView view)
    {
        var (way, result) = (leg.Way, leg.Result);
        var from = PlaceName(way.FromKingdom, way.From);
        var to = PlaceName(way.ToKingdom, way.To);
        var end = PlaceName(result.EndKingdom, result.EndHamlet);
        var how = way.Choice == WayChoice.Cheapest ? "the cheapest way" : "the way without a barrier";
        return new
        {
            Set = $"{char.ToUpperInvariant(Time(result.SetOutHour)[0])}{Time(result.SetOutHour)[1..]}: set out from {from} to {to} by {how}.",
            Checks = result.Checks.Select(c => CheckWords(player, c)),
            End = result.Reached
                ? $"Arrives at {to} on {Time(result.ArriveHour)}, after {result.TravelHours} hours of travel."
                : $"Turned back, and comes to {end} on {Time(result.ArriveHour)}, after {result.TravelHours} hours of travel.",
            result.Reached,
            Line = Line(view, leg.Travelled.SelectMany(s => s.Points)),
        };
    }

    /// <summary>The playthrough as the page shows it: the clock, where the player is, what it knows and the legs it has travelled.</summary>
    public object? Road()
    {
        lock (_gate)
        {
            if (_session is not { } s || s.State.Player is not { } player || s.State.Position is not { } at) return null;
            var state = s.State;
            var known = state.Knowledge;
            var view = RoadMapOf(s, at);
            var network = s.Around();
            double X(WorldPoint p) => Math.Round(view.ToPixelX(p.X), 1);
            double Y(WorldPoint p) => Math.Round(view.ToPixelY(p.Y), 1);

            var places = known.Settlements.Select(kv =>
            {
                var p = PlaceOf(kv.Key);
                return new
                {
                    p.Name, p.KindId, p.Kind, Kingdom = KingdomName(kv.Key.Kingdom), KingdomId = PlayJson.Coord(kv.Key.Kingdom.Coord),
                    Hamlet = PlayJson.Coord(p.Hamlet.Coord), Seen = kv.Value.Familiarity == Familiarity.Seen, Since = kv.Value.Hour,
                    Here = kv.Key.Kingdom == at.Kingdom && p.Hamlet == at.Hamlet && !at.OnALeg,
                    X = X(p.Spot), Y = Y(p.Spot),
                };
            }).OrderByDescending(p => p.Seen).ThenBy(p => p.Kingdom).ThenBy(p => p.Name).ToList();

            var routes = network.Routes
                .Select(route => (route, learned: known.Routes.TryGetValue(RouteKey.Of(route), out var l) ? l : (Learned?)null))
                .Where(x => x.learned is not null)
                .Select(x => new
                {
                    Kind = x.route.Kind.Id, Seen = x.learned!.Value.Familiarity == Familiarity.Seen,
                    Line = Line(view, x.route.Stretches.SelectMany(st => st.Points)),
                });

            var here = SpotOf(s, at);
            var story = player.Story;
            return new
            {
                s.Save.Id, Unsaved = s.Save.Log.Count - _savedActions, Actions = s.Save.Log.Count,
                Warnings = s.Warnings,
                Preparing = s.Preparing is { IsCompleted: false },
                Clock = new { Day = Clock.DayOf(state.Clock), Hour = Clock.HourOfDay(state.Clock), Text = Time(state.Clock) },
                Player = new
                {
                    player.Name, Race = player.Player.Race.Name, RaceSvg = Icons.IconSet.Svg(player.Player.Race), player.Player.Age,
                    Vocation = player.Sheet.Vocation?.Name, VocationId = player.Sheet.Vocation?.Id, Reason = player.Player.Reason.Name,
                    After = story.After.Select(p => new { p.Role, p.Known }),
                },
                Where = new
                {
                    Place = PlaceName(at.Kingdom, at.Hamlet), Kingdom = KingdomName(at.Kingdom),
                    Settlement = Learning.SettlementOn(_world, at.Kingdom, at.Hamlet) is { } sid ? PlaceOf(sid).KindId : null,
                    OnALeg = at.OnALeg, X = X(here), Y = Y(here),
                },
                Leg = at.Leg is { } leg ? LegView(player, leg, view) : null,
                Legs = state.Legs.Select(l => LegView(player, l, view)).Reverse().ToList(),
                Places = places, Routes = routes,
                Known = new
                {
                    Kingdoms = known.Kingdoms.Select(kv => new { Name = KingdomName(kv.Key), Seen = kv.Value.Familiarity == Familiarity.Seen })
                        .OrderByDescending(k => k.Seen).ThenBy(k => k.Name),
                    Settlements = new { Seen = places.Count(p => p.Seen), HeardOf = places.Count(p => !p.Seen) },
                    Routes = new { Seen = known.Routes.Values.Count(l => l.Familiarity == Familiarity.Seen), HeardOf = known.Routes.Values.Count(l => l.Familiarity == Familiarity.HeardOf) },
                    Factions = known.Factions.Count,
                },
                Map = new { Width = RoadWidth, Height = RoadHeight, At = $"{PlayJson.Coord(at.Kingdom.Coord)}-{PlayJson.Coord(at.Hamlet.Coord)}", Version = _version, KmPerPixel = Math.Round(view.MetresPerPixel / 1000, 2) },
            };
        }
    }

    // ───────────────────────── What the player does ─────────────────────────

    /// <summary>
    /// The ways to the hamlet at a pixel of the map of the road: the cheapest, and the cheapest
    /// without a barrier where it differs, with the checks each asks and the player's chance.
    /// </summary>
    public object? Ways(double x, double y)
    {
        lock (_gate)
        {
            if (_session is not { } s || s.State.Player is not { } player || s.State.Position is not { } at) return null;
            var view = RoadMapOf(s, at);
            var point = new WorldPoint(view.Left + x * view.MetresPerPixel, view.Top + y * view.MetresPerPixel);
            if (at.OnALeg) return new { Message = "You are on a leg: arrive first." };
            if (s.HamletAt(point) is not { } target)
                return new { Message = "There is no land of the kingdoms around you there: the sea, or too far for one leg." };
            if (target == (at.Kingdom, at.Hamlet)) return new { Message = "You are there." };

            var walk = s.Walk;
            var ways = s.WaysTo(target.Kingdom, target.Hamlet).Select(w =>
            {
                var hours = new Dictionary<string, double>();
                foreach (var step in w.Steps)
                {
                    var (land, sea) = step.Hours(walk);
                    var what = step.Kind == StepKind.Land ? "over the land" : step.Kind == StepKind.Road ? "on roads" : "on rivers";
                    hours[what] = hours.GetValueOrDefault(what) + land;
                    if (sea > 0) hours["at sea"] = hours.GetValueOrDefault("at sea") + sea;
                }
                return new
                {
                    Choice = w.Choice.ToString(),
                    Name = w.Choice == WayChoice.Cheapest ? "The cheapest way" : "The way without a barrier",
                    TravelHours = Math.Round(w.TravelHours(walk), 1), ClockHours = w.ClockHours(walk),
                    Arrive = Time(s.State.Clock + Math.Max(1, w.ClockHours(walk))),
                    Hours = hours.Where(h => h.Value >= 0.05).Select(h => new { What = h.Key, Hours = Math.Round(h.Value, 1) }),
                    Check = w.Check(walk) is { } check ? CheckAhead(player, check.Skill, check.Difficulty, "the way") : null,
                    Barriers = w.Barriers.Select(b => CheckAhead(player, b.Skill, b.Difficulty, b.What)),
                    Line = Line(view, w.Steps.SelectMany(st => st.Points)),
                };
            }).ToList();
            var settlement = Learning.SettlementOn(_world, target.Kingdom, target.Hamlet);
            return new
            {
                Kingdom = PlayJson.Coord(target.Kingdom.Coord), Hamlet = PlayJson.Coord(target.Hamlet.Coord),
                Place = PlaceName(target.Kingdom, target.Hamlet), KingdomName = KingdomName(target.Kingdom),
                // Whether the player knows the place: a settlement it has seen or heard of; open land it knows nothing of.
                Known = settlement is { } id && s.State.Knowledge.Settlements.ContainsKey(id),
                Settlement = settlement is not null,
                Ways = ways,
                Message = ways.Count == 0 ? "No way leads there from here." : null,
            };
        }
    }

    /// <summary>Sets out to a hamlet by a way: the action, with its checks. Null where the player cannot.</summary>
    public object? SetOut(string kingdom, string hamlet, string choice)
    {
        lock (_gate)
        {
            if (_session is not { } s) return null;
            var way = Enum.TryParse<WayChoice>(choice, out var c) ? c : WayChoice.Cheapest;
            var leg = s.SetOut(new KingdomId(PlayJson.ParseCoord(kingdom)), new HamletId(new HamletCellId(PlayJson.ParseCoord(hamlet))), way);
            return leg is null ? null : Road();
        }
    }

    /// <summary>Arrives at the end of the leg the player is on.</summary>
    public object? Arrive()
    {
        lock (_gate)
        {
            if (_session is not { } s || !s.Arrive()) return null;
            return Road();
        }
    }
}
