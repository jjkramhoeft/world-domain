namespace model;

/// <summary>
/// A wonder: a place of the map that is worth a journey and is remembered, such as a stone
/// forest, a great waterfall or a ring of standing stones (map-generation.md section 20). A
/// wonder is natural, ancient or magical. It fits in one hamlet, and a kingdom holds at most one.
/// It is not a Prospect: it is not a location for a settlement.
/// </summary>
/// <remarks>
/// A wonder is told, not shaped: it is laid onto land that already fits it, and it changes
/// neither the height map, the rivers, the lakes nor the resources of its hamlet. What it gives
/// is its own: <see cref="Resource"/>, and the influence of its type on the households and the
/// persons around it.
/// </remarks>
public class Wonder
{
    /// <summary>The hamlet the wonder stands in: a land hamlet of the kingdom. It is the identity of the wonder.</summary>
    public HamletId Hamlet { get; init; }

    /// <summary>The county of the hamlet: where the wonder changes the abilities of the persons and favours its race.</summary>
    public CountyId County { get; init; }

    /// <summary>Where in the hamlet the wonder stands.</summary>
    public WorldPoint Spot { get; init; }

    /// <summary>What the wonder is.</summary>
    public required WonderType Type { get; init; }

    /// <summary>What this place has drawn for each variant slot of its type, in the order of the slots.</summary>
    public IReadOnlyList<WonderVariant> Variants { get; init; }

    /// <summary>The resource the wonder gives its hamlet; null when its type gives none here.</summary>
    public WonderResource? Resource { get; init; }

    /// <summary>
    /// The race the wonder favours in its county: the race of its type, where it is a race of
    /// the kingdom. Null when the type favours none, or the race did not find a place in the kingdom.
    /// </summary>
    public Race? Race { get; init; }

    public Wonder()
    {
        Variants = [];
    }

    /// <summary>The wonder raises the wealth of the households of a settlement in its hamlet or a neighbouring one.</summary>
    public bool RaisesWealth => Type.RaisesWealth;
}
