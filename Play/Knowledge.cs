using System.Text;
using model;
using WorldGenerator;

namespace Play;

/// <summary>How well the player knows something.</summary>
public enum Familiarity { HeardOf, Seen }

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
/// What the player knows (docs/plans/playthrough-and-travel.md, point 8): identities of
/// kingdoms, settlements, routes, factions, households and persons, each heard of or seen, with
/// the hour it was learned. It only gains: what is seen stays seen.
/// </summary>
public sealed class Knowledge
{
    private readonly Dictionary<KingdomId, Learned> _kingdoms = new();
    private readonly Dictionary<SettlementId, Learned> _settlements = new();
    private readonly Dictionary<RouteKey, Learned> _routes = new();
    private readonly Dictionary<FactionId, Learned> _factions = new();
    private readonly Dictionary<HouseholdId, Learned> _households = new();
    private readonly Dictionary<PersonId, Learned> _persons = new();

    public IReadOnlyDictionary<KingdomId, Learned> Kingdoms => _kingdoms;
    public IReadOnlyDictionary<SettlementId, Learned> Settlements => _settlements;
    public IReadOnlyDictionary<RouteKey, Learned> Routes => _routes;
    public IReadOnlyDictionary<FactionId, Learned> Factions => _factions;
    public IReadOnlyDictionary<HouseholdId, Learned> Households => _households;
    public IReadOnlyDictionary<PersonId, Learned> Persons => _persons;

    /// <summary>How many things the player knows of.</summary>
    public int Count => _kingdoms.Count + _settlements.Count + _routes.Count + _factions.Count + _households.Count + _persons.Count;

    public void Learn(KingdomId id, Familiarity f, int hour) => Learn(_kingdoms, id, f, hour);
    public void Learn(SettlementId id, Familiarity f, int hour) => Learn(_settlements, id, f, hour);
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

    /// <summary>Everything known, one line each in a fixed order: for a test to compare two states by.</summary>
    public string Digest()
    {
        var text = new StringBuilder();
        void Lines<T>(string kind, IReadOnlyDictionary<T, Learned> known) where T : notnull
        {
            foreach (var line in known.Select(kv => $"{kind} {kv.Key} {kv.Value.Familiarity} {kv.Value.Hour}").Order(StringComparer.Ordinal))
                text.AppendLine(line);
        }
        Lines("kingdom", _kingdoms);
        Lines("settlement", _settlements);
        Lines("route", _routes);
        Lines("faction", _factions);
        Lines("household", _households);
        Lines("person", _persons);
        return text.ToString();
    }
}

/// <summary>
/// What the player learns (docs/plans/playthrough-and-travel.md, "What the player learns"): at the
/// start, on a leg and on arriving. The persons and the households of a settlement are not learned
/// here: meeting them is the next plan.
/// </summary>
public static class Learning
{
    /// <summary>
    /// The settlement of a hamlet of a kingdom, by its identity: the kingdom and the index of its
    /// Prospect among the Prospects of the kingdom. It needs the kingdom Planned only. Null where
    /// no Prospect on show stands on the hamlet.
    /// </summary>
    public static SettlementId? SettlementOn(World world, KingdomId kingdom, HamletId hamlet)
    {
        var prospects = world.Advance(kingdom, KingdomStage.Planned).Prospects;
        for (var i = 0; i < prospects.Count; i++)
            if (prospects[i].Hamlet == hamlet) return prospects[i].OnShow ? new SettlementId(kingdom, i) : null;
        return null;
    }

    private static void HeardOfPlace(Knowledge known, World world, KingdomId kingdom, HamletId hamlet, int hour)
    {
        if (SettlementOn(world, kingdom, hamlet) is not { } id) return;
        known.Learn(id, Familiarity.HeardOf, hour);
        known.Learn(kingdom, Familiarity.HeardOf, hour);
    }

    /// <summary>
    /// The routes of a settlement, the settlements at their other ends and the villages on those
    /// routes: heard of. The network is the one around the kingdom of the settlement.
    /// </summary>
    private static void RoutesFrom(Knowledge known, World world, Network network, KingdomId kingdom, HamletId hamlet, int hour)
    {
        foreach (var route in network.RoutesAt(kingdom, hamlet))
        {
            known.Learn(RouteKey.Of(route), Familiarity.HeardOf, hour);
            var (k, h) = Network.OtherEnd(route, kingdom, hamlet);
            HeardOfPlace(known, world, k, h, hour);
            foreach (var stop in network.StopsOn(route))
                HeardOfPlace(known, world, stop.Village.Kingdom.Id, stop.Village.Settlement.Hamlet, hour);
        }
    }

    /// <summary>
    /// At the start: the player has seen the settlement it stands in and its kingdom, and has heard
    /// of the ruling faction of the kingdom, the routes from where it stands and the settlements at
    /// their other ends, and what its story says it knows: its hometown where it knows it, and the
    /// places of its story it knows.
    /// </summary>
    public static void AtStart(Knowledge known, World world, Network network, KingdomId kingdom, HamletId hamlet, Creation creation, Household? home)
    {
        const int hour = 0;
        if (SettlementOn(world, kingdom, hamlet) is { } here) known.Learn(here, Familiarity.Seen, hour);
        known.Learn(kingdom, Familiarity.Seen, hour);
        if (network.Kingdoms[kingdom].Ruling is { } ruling) known.Learn(ruling.Id, Familiarity.HeardOf, hour);
        RoutesFrom(known, world, network, kingdom, hamlet, hour);
        if (creation.Story.HometownKnown && home is not null)
        {
            known.Learn(home.Settlement, Familiarity.HeardOf, hour);
            known.Learn(home.Settlement.Kingdom, Familiarity.HeardOf, hour);
        }
        foreach (var part in creation.Story.After)
            if (part.PlaceKnown && part.Settlement is { } place)
            {
                known.Learn(place, Familiarity.HeardOf, hour);
                known.Learn(place.Kingdom, Familiarity.HeardOf, hour);
            }
    }

    /// <summary>
    /// On a leg: the player has seen the routes it travels and the settlements of the hamlets the
    /// way passes through, and has heard of the kingdom of a new border it crosses.
    /// </summary>
    public static void OnLeg(Knowledge known, World world, IEnumerable<WayStep> travelled, int hour)
    {
        foreach (var step in travelled)
        {
            if (step.Route is { } route) known.Learn(RouteKey.Of(route), Familiarity.Seen, hour);
            known.Learn(step.Kingdom, Familiarity.HeardOf, hour);
            if (SettlementOn(world, step.Kingdom, step.Hamlet) is { } passed) known.Learn(passed, Familiarity.Seen, hour);
        }
    }

    /// <summary>
    /// On arriving: the player has seen the settlement it arrives at, and the kingdom if it is new,
    /// and has heard of the ruling faction of a new kingdom, the routes from the settlement, the
    /// settlements at their other ends and the villages on those routes. The network is the one
    /// around the kingdom it arrives in.
    /// </summary>
    public static void OnArrival(Knowledge known, World world, Network network, KingdomId kingdom, HamletId hamlet, int hour)
    {
        var isNew = !known.Kingdoms.TryGetValue(kingdom, out var was) || was.Familiarity != Familiarity.Seen;
        known.Learn(kingdom, Familiarity.Seen, hour);
        if (isNew && network.Kingdoms[kingdom].Ruling is { } ruling) known.Learn(ruling.Id, Familiarity.HeardOf, hour);
        if (SettlementOn(world, kingdom, hamlet) is not { } here) return;
        known.Learn(here, Familiarity.Seen, hour);
        RoutesFrom(known, world, network, kingdom, hamlet, hour);
    }
}
