using model;
using WorldGenerator;

namespace Play;

/// <summary>
/// Meeting a person (docs/plans/first-play.md, "Knowledge and the map"): the player opens a
/// person of the settlement it is at. The person and its household are seen from then on. An
/// arrival teaches nobody: a settlement lists every person, and the player has met those it has
/// looked at.
/// </summary>
public static class Meetings
{
    /// <summary>
    /// The player meets a person of the place it is at. The first meeting is an action: the
    /// person and its household are learned as seen at the hour it is. It costs no time. A
    /// person the player has met already is met again without an action. Either way the memory
    /// of the person holds the meeting.
    /// </summary>
    /// <returns>Whether it was the first meeting.</returns>
    /// <exception cref="InvalidOperationException">The person does not live in the settlement the player is at.</exception>
    public static bool Meet(Playthrough playthrough, World world, PersonId id)
    {
        var place = Place.Of(world, playthrough.Position);
        if (place.Persons.All(p => p.Id != id))
            throw new InvalidOperationException($"{id} does not live where the player is.");
        // The memory of the person: new, or with this hour as the last. One met before the memories were kept gets its first hour from the knowledge.
        var before = playthrough.Knowledge.Persons.TryGetValue(id, out var met) && met.Familiarity == Familiarity.Seen;
        playthrough.Memories.Meet(id, playthrough.Hour, playthrough.Position.Hamlet, before ? met.Hour : null);
        if (before) return false;
        playthrough.Knowledge.Learn(id, Familiarity.Seen, playthrough.Hour);
        playthrough.Knowledge.Learn(id.Household, Familiarity.Seen, playthrough.Hour);
        playthrough.Actions++;
        return true;
    }
}
