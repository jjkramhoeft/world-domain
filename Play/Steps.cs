using model;
using WorldGenerator;

namespace Play;

/// <summary>
/// A step on offer (docs/plans/first-play.md, "Travel by steps"): a move of the player from the
/// hamlet it is at to a neighbouring land hamlet.
/// </summary>
/// <param name="To">The hamlet the step enters, with its kingdom.</param>
/// <param name="Km">The distance between the sites of the two hamlets.</param>
/// <param name="Road">Whether a road of the travel network runs between the two hamlets.</param>
/// <param name="Hours">What the step costs: whole hours, at least one.</param>
public sealed record Step(Position To, double Km, bool Road, int Hours);

/// <summary>
/// Travel by steps: where the player can go from a hamlet, what a step costs, and the step itself,
/// the first action of play. A step asks no check and always arrives.
/// </summary>
/// <remarks>
/// The neighbours of a hamlet are those of the cell map (<see cref="WorldGenerator.Cells.HamletShape.Neighbours"/>):
/// they need no stage. The cost reads the final biome of the hamlet entered and the roads of the
/// travel network, so the kingdom of every hamlet on offer is taken to Settled. That happens only
/// where the player stands at a border.
/// </remarks>
public static class Steps
{
    /// <summary>
    /// The steps on offer from a position, in the order of the cell map: every neighbouring
    /// hamlet of land. An ocean hamlet takes a boat and is not on offer.
    /// </summary>
    public static IReadOnlyList<Step> From(World world, Position from)
    {
        var cells = world.Cells;
        var here = cells.HamletShapeOf(from.Hamlet.Coord);
        if (new KingdomId(here.Kingdom) != from.Kingdom)
            throw new ArgumentException($"{from.Hamlet} is a hamlet of {new KingdomId(here.Kingdom)}, not of {from.Kingdom}.", nameof(from));

        var steps = new List<Step>();
        HashSet<GridCoord>? byRoad = null;
        foreach (var root in here.Neighbours)
        {
            var there = cells.HamletShapeOf(root);
            if (there.Ocean) continue;
            var kingdom = world.Advance(new KingdomId(there.Kingdom), KingdomStage.Settled);
            var hamlet = kingdom.Hamlets.First(h => h.Id.Coord == root);
            // The roads between the two: those of the kingdoms of both ends. A road of a third kingdom that only passes is not read.
            byRoad ??= RoadNeighbours(world, world.Advance(from.Kingdom, KingdomStage.Settled), here.Root);
            var road = byRoad.Contains(root)
                || (there.Kingdom != here.Kingdom && RoadNeighbours(world, kingdom, here.Root).Contains(root));
            var km = here.Site.DistanceTo(there.Site) / 1000;
            steps.Add(new Step(new Position(kingdom.Id, hamlet.Id), km, road, HoursOf(km, cells.CountyElevation(there.County), hamlet.Biome, road)));
        }
        return steps;
    }

    /// <summary>
    /// The hours of a step: the km between the two sites, times the factor of the ground and of
    /// the biome of the hamlet entered, over the pace on foot, and the road share of it on a road.
    /// Rounded up to whole hours.
    /// </summary>
    public static int HoursOf(double km, Elevation elevation, Biome? biome, bool road)
    {
        var hours = km * Rules.GroundFactor(elevation) * (biome?.Factors.RoadCost ?? 1) / Rules.PaceKmAnHour;
        return Math.Max(1, (int)Math.Ceiling((road ? hours * Rules.RoadShare : hours) - 1e-9));
    }

    /// <summary>
    /// The step: the player moves to a neighbouring hamlet. The clock moves by the hours of the
    /// step, the position changes, it is one action more, and the player learns of the place it
    /// arrives at (<see cref="Arrival"/>). A step into another kingdom peoples it, so the wait is
    /// in the step.
    /// </summary>
    /// <exception cref="InvalidOperationException">No step leads from where the player is to that hamlet.</exception>
    public static Step Take(Playthrough playthrough, World world, HamletId to)
    {
        var step = From(world, playthrough.Position).FirstOrDefault(s => s.To.Hamlet == to)
            ?? throw new InvalidOperationException($"No step leads from {playthrough.Position.Hamlet} to {to}.");
        world.Advance(step.To.Kingdom, KingdomStage.Peopled);
        playthrough.Hour += step.Hours;
        playthrough.Position = step.To;
        playthrough.Actions++;
        Arrival.Teach(playthrough.Knowledge, world, step.To, playthrough.Hour);
        return step;
    }

    /// <summary>
    /// The hamlets a road of the routes of a kingdom leads to from a hamlet, directly: where two
    /// points of a road stretch that follow each other lie in the hamlet and in the other.
    /// </summary>
    private static HashSet<GridCoord> RoadNeighbours(World world, Kingdom kingdom, GridCoord hamlet)
    {
        var others = new HashSet<GridCoord>();
        foreach (var route in kingdom.Routes)
            foreach (var stretch in route.Stretches)
            {
                if (stretch.Kind != TravelLink.Road) continue;
                GridCoord? last = null;
                foreach (var point in stretch.Points)
                {
                    var at = world.Cells.CellAt(point).Hamlet;
                    if (last is { } before && before != at)
                    {
                        if (before == hamlet) others.Add(at);
                        else if (at == hamlet) others.Add(before);
                    }
                    last = at;
                }
            }
        return others;
    }
}
