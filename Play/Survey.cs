using model;
using WorldGenerator;

namespace Play;

/// <summary>
/// The player surveys the land of the hamlet it stands on (docs/plans/map-explored.md): it takes
/// <see cref="Rules.SurveyHours"/>, is one action more, and the hamlet is explored, so the player
/// knows what it holds.
/// </summary>
public static class Survey
{
    /// <summary>Whether the player can survey where it stands: not where it has explored the land already.</summary>
    public static bool CanTake(Playthrough playthrough) =>
        !(playthrough.Knowledge.Hamlets.TryGetValue(playthrough.Position.Hamlet, out var learned) && learned.Familiarity >= Familiarity.Explored);

    /// <exception cref="InvalidOperationException">The player has explored the land where it stands already.</exception>
    public static void Take(Playthrough playthrough, World world)
    {
        if (!CanTake(playthrough)) throw new InvalidOperationException($"The land of {playthrough.Position.Hamlet} is explored already.");
        playthrough.Hour += Rules.SurveyHours;
        playthrough.Actions++;
        Arrival.Explore(playthrough.Knowledge, world, playthrough.Position, playthrough.Hour);
    }
}
