using model;

namespace Play;

/// <summary>
/// How well the player knows something, the least first, so that a familiarity compares.
/// Explored is for a hamlet only (docs/plans/map-explored.md): the player has surveyed its land
/// or been told of it by somebody who knows it, and knows what it holds. It gives all that Seen
/// gives: read "has been seen" as <c>&gt;= Seen</c>.
/// </summary>
public enum Familiarity { HeardOf, Seen, Explored }

/// <summary>When and how well the player learned of something.</summary>
public readonly record struct Learned(Familiarity Familiarity, int Hour);

/// <summary>
/// A route of the travel network by its two ends and its kind: a route has no identity of its
/// own, and no two routes of one kind link the same two Prospects.
/// </summary>
public readonly record struct RouteKey(TravelLink Kind, KingdomId FromKingdom, HamletId From, KingdomId ToKingdom, HamletId To)
{
    public static RouteKey Of(TravelRoute route) => new(route.Kind, route.FromKingdom, route.From, route.ToKingdom, route.To);

    public override string ToString() => $"{Kind.Id} {FromKingdom}/{From} {ToKingdom}/{To}";
}

/// <summary>
/// A wonder by its kingdom: a wonder has no identity of its own, and a kingdom holds at most one.
/// </summary>
public readonly record struct WonderKey(KingdomId Kingdom)
{
    public override string ToString() => $"{Kingdom}/W";
}

/// <summary>
/// What the player knows (readme, "Playthrough"): identities of kingdoms, hamlets, settlements,
/// wonders, routes, factions, households and persons, each heard of or seen, and a hamlet also
/// explored, with the hour it was learned. A hamlet of the sea is heard of beside an arrival.
/// It only gains: what is seen stays seen. <see cref="Arrival"/> and
/// <see cref="Playthrough.KnownAtStart"/> say when the player learns something.
/// </summary>
public sealed class Knowledge
{
    private readonly Dictionary<KingdomId, Learned> _kingdoms = new();
    private readonly Dictionary<HamletId, Learned> _hamlets = new();
    private readonly Dictionary<SettlementId, Learned> _settlements = new();
    private readonly Dictionary<WonderKey, Learned> _wonders = new();
    private readonly Dictionary<RouteKey, Learned> _routes = new();
    private readonly Dictionary<FactionId, Learned> _factions = new();
    private readonly Dictionary<HouseholdId, Learned> _households = new();
    private readonly Dictionary<PersonId, Learned> _persons = new();

    public IReadOnlyDictionary<KingdomId, Learned> Kingdoms => _kingdoms;
    public IReadOnlyDictionary<HamletId, Learned> Hamlets => _hamlets;
    public IReadOnlyDictionary<SettlementId, Learned> Settlements => _settlements;
    public IReadOnlyDictionary<WonderKey, Learned> Wonders => _wonders;
    public IReadOnlyDictionary<RouteKey, Learned> Routes => _routes;
    public IReadOnlyDictionary<FactionId, Learned> Factions => _factions;
    public IReadOnlyDictionary<HouseholdId, Learned> Households => _households;
    public IReadOnlyDictionary<PersonId, Learned> Persons => _persons;

    /// <summary>How many things the player knows of.</summary>
    public int Count => _kingdoms.Count + _hamlets.Count + _settlements.Count + _wonders.Count + _routes.Count + _factions.Count
        + _households.Count + _persons.Count;

    public void Learn(KingdomId id, Familiarity f, int hour) => Learn(_kingdoms, id, f, hour);
    public void Learn(HamletId id, Familiarity f, int hour) => Learn(_hamlets, id, f, hour);
    public void Learn(SettlementId id, Familiarity f, int hour) => Learn(_settlements, id, f, hour);
    public void Learn(WonderKey id, Familiarity f, int hour) => Learn(_wonders, id, f, hour);
    public void Learn(RouteKey id, Familiarity f, int hour) => Learn(_routes, id, f, hour);
    public void Learn(FactionId id, Familiarity f, int hour) => Learn(_factions, id, f, hour);
    public void Learn(HouseholdId id, Familiarity f, int hour) => Learn(_households, id, f, hour);
    public void Learn(PersonId id, Familiarity f, int hour) => Learn(_persons, id, f, hour);

    /// <summary>Only gains: something new is learned, and something heard of becomes seen. The hour is the one it was first learned at that familiarity.</summary>
    private static void Learn<T>(Dictionary<T, Learned> known, T id, Familiarity f, int hour) where T : notnull
    {
        if (known.TryGetValue(id, out var was) && was.Familiarity >= f) return;
        known[id] = new Learned(f, hour);
    }
}
