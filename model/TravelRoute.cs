namespace model;

/// <summary>
/// A route of the travel network: a link between two Prospects for cities or towns on show
/// (map-generation.md section 16). The Prospects can be in two kingdoms; the link is decided by
/// exactly one kingdom, so the network does not depend on the order the kingdoms are generated in.
/// </summary>
public class TravelRoute
{
    /// <summary>Road, or a water link named a river route or a sea lane after its longer part.</summary>
    public required TravelLink Kind { get; init; }

    /// <summary>The kingdom of the first Prospect.</summary>
    public KingdomId FromKingdom { get; init; }

    /// <summary>The hamlet of the first Prospect.</summary>
    public HamletId From { get; init; }

    /// <summary>The kingdom of the second Prospect.</summary>
    public KingdomId ToKingdom { get; init; }

    /// <summary>The hamlet of the second Prospect.</summary>
    public HamletId To { get; init; }

    /// <summary>The travel cost of the link.</summary>
    public double Cost { get; init; }

    /// <summary>The way the route runs, stretch by stretch. A water link can mix river and sea stretches.</summary>
    public IReadOnlyList<TravelStretch> Stretches { get; init; }

    public TravelRoute()
    {
        Stretches = [];
    }
}
