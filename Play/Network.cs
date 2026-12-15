using model;
using WorldGenerator;

namespace Play;

/// <summary>The travel network as play reads it.</summary>
public static class Network
{
    /// <summary>
    /// The routes of the travel network that start or end at a hamlet: those its kingdom decides
    /// first, in their order, then those a bordering kingdom decides, by the coordinate of the
    /// kingdom. A route between two kingdoms is decided by one of them, so the routes of the
    /// kingdom alone are not all. The bordering kingdoms are taken to Settled for theirs.
    /// </summary>
    public static IReadOnlyList<TravelRoute> RoutesAt(World world, KingdomId kingdom, HamletId hamlet)
    {
        var routes = world.Advance(kingdom, KingdomStage.Settled).Routes.Where(r => r.From == hamlet || r.To == hamlet).ToList();
        foreach (var other in KingdomStageRules.Bordering(kingdom).OrderBy(k => k.Coord.Key))
            routes.AddRange(world.Advance(other, KingdomStage.Settled).Routes.Where(r => r.From == hamlet || r.To == hamlet));
        return routes;
    }
}
