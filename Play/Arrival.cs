using model;
using WorldGenerator;

namespace Play;

/// <summary>
/// What the player learns on arriving at a hamlet (docs/plans/first-play.md, "Knowledge and the
/// map"). Seen: the hamlet, its kingdom, and its settlement and its wonder where it has them.
/// Heard of: every neighbouring hamlet of land, with its kingdom, its settlement and its wonder.
/// The persons of a settlement are not learned on arrival: a person is seen when the player opens
/// it or talks to it.
/// </summary>
/// <remarks>
/// A settlement and a wonder are read from the kingdom at the Settled stage, so the kingdom of the
/// hamlet and of every neighbour of land is taken there: what the player learns does not depend
/// on what the world held.
/// </remarks>
public static class Arrival
{
    public static void Teach(Knowledge known, World world, Position at, int hour)
    {
        var cells = world.Cells;
        var here = cells.HamletShapeOf(at.Hamlet.Coord);
        if (new KingdomId(here.Kingdom) != at.Kingdom)
            throw new ArgumentException($"{at.Hamlet} is a hamlet of {new KingdomId(here.Kingdom)}, not of {at.Kingdom}.", nameof(at));

        Learn(known, world.Advance(at.Kingdom, KingdomStage.Settled), at.Hamlet, Familiarity.Seen, hour);
        foreach (var root in here.Neighbours)
        {
            var there = cells.HamletShapeOf(root);
            if (there.Ocean) continue;
            Learn(known, world.Advance(new KingdomId(there.Kingdom), KingdomStage.Settled), new HamletId(new HamletCellId(root)), Familiarity.HeardOf, hour);
        }
    }

    /// <summary>A hamlet with its kingdom, and its settlement and its wonder where it has them, all as well as each other.</summary>
    private static void Learn(Knowledge known, Kingdom kingdom, HamletId hamlet, Familiarity familiarity, int hour)
    {
        known.Learn(kingdom.Id, familiarity, hour);
        known.Learn(hamlet, familiarity, hour);
        if (kingdom.Settlements.FirstOrDefault(s => s.Hamlet == hamlet) is { } settlement) known.Learn(settlement.Id, familiarity, hour);
        if (kingdom.Wonder is { } wonder && wonder.Hamlet == hamlet) known.Learn(new WonderKey(kingdom.Id), familiarity, hour);
    }
}
