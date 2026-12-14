using model;
using WorldGenerator;
using WorldGenerator.Travel;

namespace Play;

/// <summary>A settlement with its kingdom.</summary>
public sealed record Place(Kingdom Kingdom, Settlement Settlement, WorldPoint Spot);

/// <summary>A village a road passes through, with how far along the road it is: 0 at its first end, 1 at its other.</summary>
public sealed record RoadStop(double Along, Place Village);

/// <summary>
/// What play reads of the 3 × 3 kingdoms around the kingdom the player stands in: the kingdoms
/// Settled, their settlements by hamlet, the spots, the routes of the travel network that the nine
/// decide, and the villages each road passes through. Every route that starts or ends in the kingdom
/// in the middle is among them: a route is decided by one of the kingdoms of its two ends, or by
/// the kingdom between them. It takes the nine kingdoms to the Settled stage.
/// </summary>
public sealed class Network
{
    private readonly World _world;
    private readonly Dictionary<KingdomId, Kingdom> _kingdoms = new();
    private readonly Dictionary<(KingdomId, HamletId), Place> _places = new();
    private readonly Dictionary<(KingdomId, HamletId), Hamlet> _hamlets = new();
    private readonly Dictionary<WorldPoint, Place> _villages = new();
    private readonly Dictionary<TravelRoute, IReadOnlyList<RoadStop>> _stops = new(ReferenceEqualityComparer.Instance);

    public Network(World world, KingdomId centre)
    {
        _world = world;
        Centre = centre;
        for (var dj = -1; dj <= 1; dj++)
            for (var di = -1; di <= 1; di++)
            {
                var id = new KingdomId(centre.Coord.Offset(di, dj));
                _kingdoms[id] = world.Advance(id, KingdomStage.Settled);
            }
        foreach (var kingdom in _kingdoms.Values.OrderBy(k => k.Id.Coord))
        {
            foreach (var hamlet in kingdom.Hamlets) _hamlets[(kingdom.Id, hamlet.Id)] = hamlet;
            foreach (var settlement in kingdom.Settlements)
                if (kingdom.Prospects.FirstOrDefault(p => p.Hamlet == settlement.Hamlet) is { } prospect)
                {
                    var place = new Place(kingdom, settlement, prospect.Spot);
                    _places[(kingdom.Id, settlement.Hamlet)] = place;
                    if (settlement.IsVillage) _villages.TryAdd(prospect.Spot, place);
                }
        }
        Routes = [.. _kingdoms.Values.OrderBy(k => k.Id.Coord).SelectMany(k => k.Routes)];
        Raster = world.TravelRasterAround(centre);
    }

    public KingdomId Centre { get; }

    /// <summary>The nine kingdoms, Settled, by their identity.</summary>
    public IReadOnlyDictionary<KingdomId, Kingdom> Kingdoms => _kingdoms;

    /// <summary>The routes the nine kingdoms decide, in the order of the kingdoms and of their routes.</summary>
    public IReadOnlyList<TravelRoute> Routes { get; }

    /// <summary>The cost grids of the nine kingdoms on one raster.</summary>
    public TravelRaster Raster { get; }

    /// <summary>Whether a kingdom is one of the nine.</summary>
    public bool Holds(KingdomId id) => _kingdoms.ContainsKey(id);

    /// <summary>The settlement on a hamlet of one of the nine kingdoms; null where none stands.</summary>
    public Place? PlaceAt(KingdomId kingdom, HamletId hamlet) => _places.GetValueOrDefault((kingdom, hamlet));

    /// <summary>A hamlet of one of the nine kingdoms.</summary>
    public Hamlet? HamletOf(KingdomId kingdom, HamletId hamlet) => _hamlets.GetValueOrDefault((kingdom, hamlet));

    /// <summary>The settlements of the nine kingdoms.</summary>
    public IEnumerable<Place> Places => _places.Values;

    /// <summary>
    /// Where a way to or from a hamlet starts (point 12): the spot of its settlement where it has
    /// one, else the site of the hamlet. Null for a hamlet of none of the nine.
    /// </summary>
    public WorldPoint? SpotOf(KingdomId kingdom, HamletId hamlet) =>
        PlaceAt(kingdom, hamlet)?.Spot ?? HamletOf(kingdom, hamlet)?.Site;

    /// <summary>The kingdom and the prospect spot of one end of a route: its own, or of a kingdom past the nine, which is Planned.</summary>
    public WorldPoint? EndSpot(KingdomId kingdom, HamletId hamlet)
    {
        if (PlaceAt(kingdom, hamlet) is { } place) return place.Spot;
        var k = _kingdoms.GetValueOrDefault(kingdom) ?? _world.Advance(kingdom, KingdomStage.Planned);
        return k.Prospects.FirstOrDefault(p => p.Hamlet == hamlet)?.Spot;
    }

    /// <summary>The routes that start or end at a hamlet.</summary>
    public IEnumerable<TravelRoute> RoutesAt(KingdomId kingdom, HamletId hamlet) =>
        Routes.Where(r => (r.FromKingdom == kingdom && r.From == hamlet) || (r.ToKingdom == kingdom && r.To == hamlet));

    /// <summary>The other end of a route from a hamlet at one of its ends.</summary>
    public static (KingdomId Kingdom, HamletId Hamlet) OtherEnd(TravelRoute route, KingdomId kingdom, HamletId hamlet) =>
        route.FromKingdom == kingdom && route.From == hamlet ? (route.ToKingdom, route.To) : (route.FromKingdom, route.From);

    /// <summary>
    /// The villages a road passes through, in the order along it: a road goes through a village by
    /// a point of it that stands on the spot of the village (map-generation.md section 16.4).
    /// None for a river route or a sea lane.
    /// </summary>
    public IReadOnlyList<RoadStop> StopsOn(TravelRoute route)
    {
        if (_stops.TryGetValue(route, out var held)) return held;
        var stops = new List<RoadStop>();
        if (route.Kind == TravelLink.Road && route.Stretches.Count > 0)
        {
            var points = route.Stretches[0].Points;
            var length = Length(points);
            var along = 0.0;
            for (var i = 1; i < points.Count - 1; i++)
            {
                along += points[i - 1].DistanceTo(points[i]);
                if (_villages.TryGetValue(points[i], out var village))
                    stops.Add(new RoadStop(length > 0 ? along / length : 0, village));
            }
        }
        _stops[route] = stops;
        return stops;
    }

    public static double Length(IReadOnlyList<WorldPoint> points)
    {
        var sum = 0.0;
        for (var i = 1; i < points.Count; i++) sum += points[i - 1].DistanceTo(points[i]);
        return sum;
    }
}
