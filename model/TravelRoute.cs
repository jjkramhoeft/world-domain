namespace model;

/// <summary>
/// A route of the travel network: a link between two Prospects for cities or towns on show
/// (map-generation.md section 16). The Prospects can be in two kingdoms; the link is decided by
/// exactly one kingdom, so the network does not depend on the order the kingdoms are generated in.
/// </summary>
public class TravelRoute
{
    /// <summary>Road, or a water link named a river route or a sea lane after its longer part.</summary>
    public required TravelLink Kind { get; set; }

    /// <summary>The kingdom of the first Prospect.</summary>
    public KingdomId FromKingdom { get; set; }

    /// <summary>The hamlet of the first Prospect.</summary>
    public HamletId From { get; set; }

    /// <summary>The kingdom of the second Prospect.</summary>
    public KingdomId ToKingdom { get; set; }

    /// <summary>The hamlet of the second Prospect.</summary>
    public HamletId To { get; set; }

    /// <summary>The travel cost of the link.</summary>
    public double Cost { get; set; }

    /// <summary>The way the route runs, stretch by stretch. A water link can mix river and sea stretches.</summary>
    public List<TravelStretch> Stretches { get; set; }

    public TravelRoute()
    {
        Stretches = [];
    }
}
