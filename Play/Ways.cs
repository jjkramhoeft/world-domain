using model;
using WorldGenerator.Travel;

namespace Play;

/// <summary>What one step of a way crosses.</summary>
public enum StepKind { Land, Road, RiverRoute, SeaLane }

/// <summary>Which of the ways to a hamlet the player takes.</summary>
public enum WayChoice { Cheapest, WithoutBarrier }

/// <summary>
/// One step of a way: a move between two neighbouring cells over the land, or a route of the
/// travel network from one of its ends or villages to the next.
/// </summary>
/// <param name="Points">The line the step runs along, from its start to its end.</param>
/// <param name="Cost">The travel cost of the step: over the land with the off-road factor.</param>
/// <param name="SeaShare">The share of a water route that is sea lane, by length: 0 for the rest.</param>
/// <param name="Kingdom">The kingdom the step ends in.</param>
/// <param name="Hamlet">The hamlet the step ends in.</param>
/// <param name="Biome">The biome of the cell a step over the land enters.</param>
/// <param name="Mountains">The cell a step over the land enters is in the mountains: of the elevation Mountains, or a volcano.</param>
/// <param name="Route">The route a step of the network runs along.</param>
public sealed record WayStep(
    StepKind Kind, IReadOnlyList<WorldPoint> Points, double Cost, double SeaShare, KingdomId Kingdom, HamletId Hamlet,
    Biome? Biome, bool Mountains, TravelRoute? Route)
{
    /// <summary>The hours of travel the step takes on land and on the rivers, and those on the sea, at a pace on the land.</summary>
    public (double Land, double Sea) Hours(Pace walk)
    {
        if (Kind == StepKind.Land || Kind == StepKind.Road) return (Cost / walk.CostADay * Rules.LandHoursADay, 0);
        var hours = Cost / Pace.ByBoat.CostADay * Rules.LandHoursADay;
        return (hours * (1 - SeaShare), hours * SeaShare);
    }
}

/// <summary>Ground that needs a skill, on a way: the step into it, and its check.</summary>
/// <param name="Step">The index of the step that goes into it: the player stands at the end of the step before.</param>
/// <param name="What">"the mountains", "a volcano", "a river" or "a lake".</param>
public sealed record Barrier(int Step, Skill Skill, int Difficulty, string What);

/// <summary>A way from the hamlet the player stands at to a hamlet of land.</summary>
public sealed class Way
{
    public required KingdomId FromKingdom { get; init; }
    public required HamletId From { get; init; }
    public required KingdomId ToKingdom { get; init; }
    public required HamletId To { get; init; }
    public required WayChoice Choice { get; init; }
    public required IReadOnlyList<WayStep> Steps { get; init; }
    public required IReadOnlyList<Barrier> Barriers { get; init; }

    /// <summary>The cell of the raster the way starts at, then the cell each step ends at: for a test.</summary>
    internal IReadOnlyList<int> Cells { get; init; } = [];

    /// <summary>The travel cost of the way.</summary>
    public double Cost => Steps.Sum(s => s.Cost);

    /// <summary>The hours of travel of the way on foot, without a failed check.</summary>
    public double TravelHours(Pace walk) => Steps.Sum(s => s.Hours(walk).Land + s.Hours(walk).Sea);

    /// <summary>The hours on the clock the way takes on foot, without a failed check: the travel and the rest.</summary>
    public int ClockHours(Pace walk) => Clock.Hours(Steps.Select(s => s.Hours(walk)));

    /// <summary>
    /// The skill and the difficulty of the check of the way (docs/plans/playthrough-and-travel.md,
    /// "The checks"): by what the way mostly crosses, by hours. None where that is a sea lane: the
    /// player is a passenger. A way with a quarter of its hours or more in the mountains is one
    /// step harder.
    /// </summary>
    public (Skill Skill, int Difficulty)? Check(Pace walk)
    {
        var hours = new Dictionary<string, double>();
        var mountains = 0.0;
        void Add(string what, double h) => hours[what] = hours.GetValueOrDefault(what) + h;
        foreach (var step in Steps)
        {
            var (land, sea) = step.Hours(walk);
            switch (step.Kind)
            {
                case StepKind.Land:
                    Add(Ground(step.Biome), land);
                    if (step.Mountains) mountains += land;
                    break;
                case StepKind.Road:
                    Add("road", land);
                    break;
                default:
                    Add("river", land);
                    Add("sea", sea);
                    break;
            }
        }
        if (hours.Count == 0) return null;
        var total = hours.Values.Sum();
        // The most hours; a tie to the first in this order.
        string[] order = ["road", "river", "sea", "forest", "desert", "ice", "marsh", "land"];
        var most = order.Where(hours.ContainsKey).OrderByDescending(k => hours[k]).First();
        var harder = total > 0 && mountains / total >= Rules.MountainShare ? Rules.MountainStep : 0;
        return most switch
        {
            "sea" => null,
            "road" => (walk.RoadSkill, Rules.RoadDifficulty + harder),
            "river" => (Skill.Boating, Rules.RiverDifficulty + harder),
            "forest" => (Skill.ForestCraft, Rules.LandDifficulty + harder),
            "desert" => (Skill.DesertCraft, Rules.LandDifficulty + harder),
            "ice" => (Skill.IceCraft, Rules.LandDifficulty + harder),
            "marsh" => (Skill.MarshCraft, Rules.LandDifficulty + harder),
            _ => (Skill.Pathfinding, Rules.LandDifficulty + harder),
        };
    }

    /// <summary>The ground of a biome for the check of the way: the biomes of the skills table of skills.md.</summary>
    public static string Ground(Biome? biome) =>
        biome is null ? "land"
        : biome.In(Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest,
            Biome.TropicalDryForest, Biome.TropicalRainForest) ? "forest"
        : biome.In(Biome.ColdDesert, Biome.HotDesert, Biome.ThornScrub) ? "desert"
        : biome.In(Biome.IceAndSnow, Biome.Tundra) ? "ice"
        : biome == Biome.Mangrove ? "marsh"
        : "land";
}

/// <summary>The clock of a journey: the hours of travel, and the rest of a day on land.</summary>
public static class Clock
{
    /// <summary>
    /// The hours on the clock a journey takes, part by part in order: on land and on the rivers a
    /// day holds 8 hours of travel and the traveller rests the other 16, on a sea lane the ship
    /// sails on through the night. Rounded up to a whole hour.
    /// </summary>
    public static int Hours(IEnumerable<(double Land, double Sea)> parts)
    {
        double clock = 0, today = 0;
        foreach (var (land, sea) in parts)
        {
            var left = land;
            while (left > 1e-9)
            {
                if (today >= Rules.LandHoursADay)
                {
                    clock += 24 - Rules.LandHoursADay;
                    today = 0;
                }
                var take = Math.Min(Rules.LandHoursADay - today, left);
                clock += take;
                today += take;
                left -= take;
            }
            clock += sea;
        }
        return (int)Math.Ceiling(clock - 1e-9);
    }

    /// <summary>The day of an hour, from 1.</summary>
    public static int DayOf(int hour) => hour / 24 + 1;

    /// <summary>The hour of the day of an hour: 0 to 23.</summary>
    public static int HourOfDay(int hour) => hour % 24;
}

/// <summary>
/// The ways from the hamlet the player stands at (docs/plans/playthrough-and-travel.md, "The
/// way"): Dijkstra over the 2 km cells of the nine kingdoms around the player and the routes of
/// the travel network. A step over the land costs what a road over the same cells costs, times
/// the off-road factor, and never goes into the sea. A route is a step from one of its ends or
/// villages to the next.
/// </summary>
public sealed class WayFinder
{
    private sealed record Edge(int A, int B, double Cost, StepKind Kind, double SeaShare, TravelRoute Route,
        IReadOnlyList<WorldPoint> Points, KingdomId Kingdom, HamletId Hamlet);

    private readonly Network _net;
    private readonly TravelRaster _raster;
    private readonly List<Edge> _edges = [];
    private readonly Dictionary<int, List<int>> _from = new();
    private readonly Biome?[] _biome;

    public WayFinder(Network network)
    {
        _net = network;
        _raster = network.Raster;
        _biome = new Biome?[_raster.Count];
        for (var c = 0; c < _raster.Count; c++)
            if (_raster.Kind(c) == TravelRaster.Land && _raster.KingdomOf(c) is { } k && _raster.HamletOf(c) is { } h)
                _biome[c] = network.HamletOf(k, h)?.Biome;
        foreach (var route in network.Routes) AddRoute(route);
    }

    public Network Network => _net;

    /// <summary>The cell a way to or from a point starts at: the cell of the point where it is land, else the nearest land cell within 2 cells.</summary>
    public int CellOf(WorldPoint spot)
    {
        var at = _raster.CellAt(spot);
        if (at >= 0 && _raster.Kind(at) == TravelRaster.Land) return at;
        var (px, py) = ((int)Math.Floor(spot.X / TravelRaster.CellSize) - _raster.I0, (int)Math.Floor(spot.Y / TravelRaster.CellSize) - _raster.J0);
        var (best, bestD) = (-1, double.PositiveInfinity);
        for (var y = Math.Max(0, py - 2); y <= Math.Min(_raster.Height - 1, py + 2); y++)
            for (var x = Math.Max(0, px - 2); x <= Math.Min(_raster.Width - 1, px + 2); x++)
            {
                var c = y * _raster.Width + x;
                if (_raster.Kind(c) != TravelRaster.Land) continue;
                var d = _raster.CentreOf(c).DistanceTo(spot);
                if (d < bestD) (best, bestD) = (c, d);
            }
        return best;
    }

    /// <summary>The hamlet of land at a point, within the nine kingdoms; null at sea and past them.</summary>
    public (KingdomId Kingdom, HamletId Hamlet)? HamletAt(WorldPoint p)
    {
        var c = _raster.CellAt(p);
        if (c < 0 || _raster.Kind(c) != TravelRaster.Land) return null;
        return (_raster.KingdomOf(c)!.Value, _raster.HamletOf(c)!.Value);
    }

    private void AddRoute(TravelRoute route)
    {
        if (_net.EndSpot(route.FromKingdom, route.From) is not { } fromSpot || _net.EndSpot(route.ToKingdom, route.To) is not { } toSpot) return;
        var a = CellOf(fromSpot);
        var b = CellOf(toSpot);
        if (a < 0 || b < 0) return;

        if (route.Kind == TravelLink.Road)
        {
            var points = route.Stretches.Count > 0 ? route.Stretches[0].Points : [fromSpot, toSpot];
            var stops = new List<(double Along, int Cell, KingdomId Kingdom, HamletId Hamlet)> { (0, a, route.FromKingdom, route.From) };
            foreach (var stop in _net.StopsOn(route))
            {
                var cell = CellOf(stop.Village.Spot);
                if (cell >= 0) stops.Add((stop.Along, cell, stop.Village.Kingdom.Id, stop.Village.Settlement.Hamlet));
            }
            stops.Add((1, b, route.ToKingdom, route.To));
            for (var s = 1; s < stops.Count; s++)
            {
                var (p, q) = (stops[s - 1], stops[s]);
                var part = Slice(points, p.Along, q.Along);
                var cost = route.Cost * (q.Along - p.Along);
                Add(new Edge(p.Cell, q.Cell, cost, StepKind.Road, 0, route, part, q.Kingdom, q.Hamlet));
                Add(new Edge(q.Cell, p.Cell, cost, StepKind.Road, 0, route, [.. Enumerable.Reverse(part)], p.Kingdom, p.Hamlet));
            }
            return;
        }

        var all = route.Stretches.SelectMany(s => s.Points).ToList();
        var length = Network.Length(all);
        var sea = route.Stretches.Where(s => s.Kind == TravelLink.SeaLane).Sum(s => Network.Length(s.Points));
        var share = length > 0 ? sea / length : route.Kind == TravelLink.SeaLane ? 1 : 0;
        var kind = route.Kind == TravelLink.SeaLane ? StepKind.SeaLane : StepKind.RiverRoute;
        Add(new Edge(a, b, route.Cost, kind, share, route, all, route.ToKingdom, route.To));
        all.Reverse();
        Add(new Edge(b, a, route.Cost, kind, share, route, all, route.FromKingdom, route.From));
    }

    private void Add(Edge edge)
    {
        if (!_from.TryGetValue(edge.A, out var list)) _from[edge.A] = list = [];
        list.Add(_edges.Count);
        _edges.Add(edge);
    }

    /// <summary>The part of a line between two shares of its length.</summary>
    private static List<WorldPoint> Slice(IReadOnlyList<WorldPoint> points, double from, double to)
    {
        var length = Network.Length(points);
        var (start, end) = (from * length, to * length);
        var result = new List<WorldPoint>();
        var along = 0.0;
        for (var i = 0; i < points.Count; i++)
        {
            if (i > 0) along += points[i - 1].DistanceTo(points[i]);
            if (along >= start - 1e-6 && along <= end + 1e-6) result.Add(points[i]);
        }
        if (result.Count < 2) result = [points[0], points[^1]];
        return result;
    }

    private bool Wet(int c) => _raster.HasRiver(c) || _raster.InLake(c);

    /// <summary>The barriers of a step over the land from one cell into a neighbour (points 5 and 13).</summary>
    private IEnumerable<(Skill Skill, int Difficulty, string What)> BarriersOf(int a, int b, int destination)
    {
        // A river or a lake: a step from dry land into a cell a navigable river passes through or
        // a lake covers. A run of such cells is one barrier, and the cell of the destination is none:
        // the player arrives at its bank.
        if (!Wet(a) && Wet(b) && b != destination)
            yield return _raster.InLake(b) ? (Skill.Swimming, Rules.LakeBarrier, "a lake") : (Skill.Swimming, Rules.RiverBarrier, "a river");
        // The mountains: from a lower elevation into the Mountains, or from another biome into a volcano.
        if (_raster.ElevationOf(b) == Elevation.Mountains && _raster.ElevationOf(a) != Elevation.Mountains)
            yield return (Skill.Mountaineering, Rules.MountainBarrier, "the mountains");
        else if (_biome[b] == Biome.Volcano && _biome[a] != Biome.Volcano)
            yield return (Skill.Mountaineering, Rules.MountainBarrier, "a volcano");
    }

    /// <summary>The cheapest way, and the cheapest without a barrier where it differs: none when there is no way.</summary>
    public IReadOnlyList<Way> WaysTo(KingdomId fromKingdom, HamletId from, KingdomId toKingdom, HamletId to)
    {
        var cheapest = Find(fromKingdom, from, toKingdom, to, WayChoice.Cheapest);
        if (cheapest is null) return [];
        if (cheapest.Barriers.Count == 0) return [cheapest];
        var without = Find(fromKingdom, from, toKingdom, to, WayChoice.WithoutBarrier);
        return without is null ? [cheapest] : [cheapest, without];
    }

    /// <summary>The way of a choice; null where there is none.</summary>
    public Way? Find(KingdomId fromKingdom, HamletId from, KingdomId toKingdom, HamletId to, WayChoice choice) =>
        Find(fromKingdom, from, toKingdom, to, choice, landOnly: false);

    /// <summary>The way of a choice; with <paramref name="landOnly"/>, over the land alone, off the network: for a test.</summary>
    internal Way? Find(KingdomId fromKingdom, HamletId from, KingdomId toKingdom, HamletId to, WayChoice choice, bool landOnly)
    {
        if (_net.SpotOf(fromKingdom, from) is not { } fromSpot || _net.SpotOf(toKingdom, to) is not { } toSpot) return null;
        if (_net.HamletOf(toKingdom, to) is not { IsOcean: false }) return null;
        var start = CellOf(fromSpot);
        var goal = CellOf(toSpot);
        if (start < 0 || goal < 0 || (fromKingdom == toKingdom && from == to)) return null;
        var avoid = choice == WayChoice.WithoutBarrier;

        var n = _raster.Count;
        var dist = new double[n];
        Array.Fill(dist, double.PositiveInfinity);
        var prev = new int[n];
        var via = new int[n]; // 0..7 a move over the land, 8 + an edge of the network
        Array.Fill(prev, -1);
        dist[start] = 0;
        var queue = new PriorityQueue<int, double>();
        queue.Enqueue(start, 0);
        while (queue.TryDequeue(out var a, out var d))
        {
            if (d > dist[a]) continue;
            if (a == goal) break;
            for (var m = 0; m < 8; m++)
            {
                var step = _raster.LandStep(a, m);
                if (step < 0) continue;
                var b = _raster.Neighbour(a, m);
                if (avoid && BarriersOf(a, b, goal).Any()) continue;
                var nd = d + step * Rules.OffRoad;
                if (nd < dist[b])
                {
                    (dist[b], prev[b], via[b]) = (nd, a, m);
                    queue.Enqueue(b, nd);
                }
            }
            if (!landOnly && _from.TryGetValue(a, out var edges))
                foreach (var e in edges)
                {
                    var edge = _edges[e];
                    var nd = d + edge.Cost;
                    if (nd < dist[edge.B])
                    {
                        (dist[edge.B], prev[edge.B], via[edge.B]) = (nd, a, 8 + e);
                        queue.Enqueue(edge.B, nd);
                    }
                }
        }
        if (double.IsPositiveInfinity(dist[goal])) return null;

        var cells = new List<int>();
        for (var c = goal; c != start; c = prev[c]) cells.Add(c);
        cells.Reverse();
        var steps = new List<WayStep>();
        var barriers = new List<Barrier>();
        var at = start;
        foreach (var c in cells)
        {
            if (via[c] < 8)
            {
                var land = _raster.LandStep(at, via[c]) * Rules.OffRoad;
                foreach (var (skill, difficulty, what) in BarriersOf(at, c, goal))
                    barriers.Add(new Barrier(steps.Count, skill, difficulty, what));
                var last = c == goal;
                steps.Add(new WayStep(StepKind.Land, [_raster.CentreOf(at), last ? toSpot : _raster.CentreOf(c)], land, 0,
                    last ? toKingdom : _raster.KingdomOf(c)!.Value, last ? to : _raster.HamletOf(c)!.Value,
                    _biome[c], _raster.ElevationOf(c) == Elevation.Mountains || _biome[c] == Biome.Volcano, null));
            }
            else
            {
                var edge = _edges[via[c] - 8];
                var last = c == goal;
                steps.Add(new WayStep(edge.Kind, edge.Points, edge.Cost, edge.SeaShare, last ? toKingdom : edge.Kingdom, last ? to : edge.Hamlet,
                    null, false, edge.Route));
            }
            at = c;
        }
        // The way runs from the spot the player stands at.
        if (steps.Count > 0 && steps[0].Kind == StepKind.Land)
            steps[0] = steps[0] with { Points = [fromSpot, .. steps[0].Points.Skip(1)] };
        return new Way
        {
            FromKingdom = fromKingdom, From = from, ToKingdom = toKingdom, To = to, Choice = choice, Steps = steps, Barriers = barriers,
            Cells = [start, .. cells],
        };
    }
}
