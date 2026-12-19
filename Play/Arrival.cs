using model;
using WorldGenerator;

namespace Play;

/// <summary>
/// What the player learns on arriving at a hamlet (docs/plans/first-play.md, "Knowledge and the
/// map"). Seen: the hamlet, its kingdom, and its settlement and its wonder where it has them.
/// Heard of: every neighbouring hamlet of land, with its kingdom, its settlement and its wonder,
/// and every neighbouring hamlet of the sea, alone (docs/plans/map-explored.md).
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
            // The sea beside: its hamlet alone, which advances no kingdom.
            if (there.Ocean) { known.Learn(new HamletId(new HamletCellId(root)), Familiarity.HeardOf, hour); continue; }
            Learn(known, world.Advance(new KingdomId(there.Kingdom), KingdomStage.Settled), new HamletId(new HamletCellId(root)), Familiarity.HeardOf, hour);
        }
    }

    /// <summary>
    /// The player hears of a hamlet, by a talk or at the start: the hamlet with its kingdom, its
    /// settlement and its wonder, as it hears of a hamlet beside the one it arrives at.
    /// </summary>
    public static void HearOf(Knowledge known, World world, Position of, int hour) =>
        Learn(known, world.Advance(of.Kingdom, KingdomStage.Settled), of.Hamlet, Familiarity.HeardOf, hour);

    /// <summary>The player hears of a settlement: of its hamlet, so that a settlement is never known without the land it stands on.</summary>
    public static void HearOf(Knowledge known, World world, SettlementId id, int hour)
    {
        var kingdom = world.Advance(id.Kingdom, KingdomStage.Settled);
        Learn(known, kingdom, kingdom.Settlements.First(s => s.Id == id).Hamlet, Familiarity.HeardOf, hour);
    }

    /// <summary>
    /// The player learns what a hamlet of land holds, by a survey or from somebody who knows its
    /// county (docs/plans/map-explored.md): the hamlet is explored, and its kingdom, its
    /// settlement and its wonder are heard of, since being told of land is not being there.
    /// </summary>
    public static void Explore(Knowledge known, World world, Position of, int hour)
    {
        if (world.Cells.HamletShapeOf(of.Hamlet.Coord).Ocean) throw new ArgumentException($"{of.Hamlet} is a hamlet of the sea.", nameof(of));
        Learn(known, world.Advance(of.Kingdom, KingdomStage.Settled), of.Hamlet, Familiarity.HeardOf, hour);
        known.Learn(of.Hamlet, Familiarity.Explored, hour);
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
