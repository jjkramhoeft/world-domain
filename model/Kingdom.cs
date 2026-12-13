namespace model;

/// <summary>
/// The top-level entity in the game world domain, the size of a Middle Ages European kingdom
/// (128 km by 128 km by default). A kingdom contains counties, which contain hamlets.
/// (In earlier versions the class Kingdom was named Region)
/// </summary>
/// <remarks>
/// The kingdom is the generation unit of the map: rivers, lakes and the height map are calculated
/// one kingdom at a time, and the kingdom is what moves through the stages. Everything it holds
/// is derived data: a pure function of the foundation, which can be evicted and recomputed.
/// </remarks>
public class Kingdom
{
    /// <summary>The coordinate of the kingdom in the kingdom grid.</summary>
    public KingdomId Id { get; init; }

    /// <summary>How far the generation has taken the kingdom. A stored kingdom starts at Outlined.</summary>
    public KingdomStage Stage { get; internal set; }

    /// <summary>
    /// The name of the kingdom, from the kingdom-name generator (society-generation.md section
    /// 4.10). From the Planned stage on; null in a kingdom without a ruling faction.
    /// </summary>
    public string? Name { get; internal set; }

    /// <summary>
    /// The coat of arms of the kingdom: that of the realm of its ruling faction, in the colors
    /// of that faction (society-generation.md section 4.11). From the Planned stage on; null in
    /// a kingdom without a ruling faction, and where the ruling faction has no two colors.
    /// </summary>
    public CoatOfArms? Arms { get; internal set; }

    /// <summary>Not generated yet.</summary>
    public Color? Color { get; init; }

    /// <summary>
    /// The counties whose root cell the kingdom owns, land and ocean, sorted by key. From the
    /// Outlined stage on.
    /// </summary>
    public IReadOnlyList<County> Counties { get; init; }

    /// <summary>
    /// An ocean county touches the land of the kingdom. The ocean county can belong to a
    /// neighbouring kingdom. A kingdom without sea access is landlocked.
    /// </summary>
    public bool HasSeaAccess { get; init; }

    /// <summary>The rivers of the kingdom. From the Detailed stage on.</summary>
    public Rivers? Rivers { get; internal set; }

    /// <summary>The lakes of the kingdom. From the Detailed stage on.</summary>
    public IReadOnlyList<Lake> Lakes { get; internal set; }

    /// <summary>The height map of the kingdom. From the Elevated stage on.</summary>
    public HeightMap? HeightMap { get; internal set; }

    /// <summary>
    /// The Prospects of the kingdom: those for cities first, then those for towns, then those
    /// for villages. From the Planned stage on.
    /// </summary>
    public IReadOnlyList<Prospect> Prospects { get; internal set; }

    /// <summary>
    /// The wonder of the kingdom (map-generation.md section 20). From the Planned stage on; null
    /// in a kingdom without one: about every second kingdom holds a wonder, and none holds two.
    /// </summary>
    public Wonder? Wonder { get; internal set; }

    /// <summary>
    /// The beliefs that reach the kingdom, the largest share first (society-generation.md
    /// section 11.3). From the Planned stage on. Every kingdom holds at least one.
    /// </summary>
    public IReadOnlyList<KingdomBelief> Beliefs { get; internal set; }

    /// <summary>The share of the kingdom that holds no belief, 0 to 1. From the Planned stage on.</summary>
    public double Unbound { get; internal set; }

    /// <summary>
    /// The holy places of the beliefs that began in the kingdom, where it has a wonder, a city
    /// or a town for them to stand in. From the Planned stage on.
    /// </summary>
    public IReadOnlyList<HolyPlace> HolyPlaces { get; internal set; }

    /// <summary>The potential population of the kingdom, per race. From the Planned stage on.</summary>
    public PotentialPopulation? Population { get; internal set; }

    /// <summary>
    /// The factions of the kingdom, by slot: the ruling faction, the opposition when there is
    /// one, then the lesser factions. From the Planned stage on; empty in a kingdom without persons.
    /// </summary>
    public IReadOnlyList<Faction> Factions { get; internal set; }

    /// <summary>
    /// The cities, towns and villages of the kingdom, by rank: one on every Prospect on show.
    /// From the Settled stage on.
    /// </summary>
    public IReadOnlyList<Settlement> Settlements { get; internal set; }

    /// <summary>
    /// The routes of the travel network that this kingdom decides: roads, river routes and sea
    /// lanes between the Prospects for cities and towns on show. A route can run to a Prospect
    /// of another kingdom. From the Settled stage on.
    /// </summary>
    public IReadOnlyList<TravelRoute> Routes { get; internal set; }

    /// <summary>
    /// The households of the settlements of the kingdom, by slot: those of the factions first,
    /// then the others by the rank of their settlement. From the Housed stage on. A household
    /// holds its persons from the Peopled stage on.
    /// </summary>
    public IReadOnlyList<Household> Households { get; internal set; }

    public Kingdom()
    {
        Stage = KingdomStage.Outlined;
        Name = null;
        Counties = [];
        Color = null;
        Lakes = [];
        Prospects = [];
        Population = null;
        Beliefs = [];
        HolyPlaces = [];
        Factions = [];
        Settlements = [];
        Routes = [];
        Households = [];
    }

    /// <summary>The persons of every household of the kingdom, by household and by slot in it. Empty before the Peopled stage.</summary>
    public IEnumerable<Person> Persons => Households.SelectMany(h => h.Persons);

    /// <summary>A belief of the kingdom by its identity; null when the belief does not reach the kingdom.</summary>
    public Belief? BeliefOf(BeliefId? id) => id is { } known ? Beliefs.FirstOrDefault(b => b.Belief.Id == known)?.Belief : null;

    /// <summary>The capital of the kingdom; null in a kingdom without a ruling faction or without a Prospect on show.</summary>
    public Settlement? Capital => Settlements.FirstOrDefault(s => s.Capital);

    /// <summary>The persons that live in the cities of the kingdom.</summary>
    public long CityPersons => Settlements.Where(s => s.IsCity).Sum(s => s.Persons);

    /// <summary>The persons that live in the towns of the kingdom.</summary>
    public long TownPersons => Settlements.Where(s => s.IsTown).Sum(s => s.Persons);

    /// <summary>The persons that live in the villages of the kingdom.</summary>
    public long VillagePersons => Settlements.Where(s => s.IsVillage).Sum(s => s.Persons);

    /// <summary>The ruling faction; null in a kingdom without persons.</summary>
    public Faction? Ruling => Factions.FirstOrDefault(f => f.Role == FactionRole.Ruling);

    /// <summary>The opposition; null when the kingdom has none.</summary>
    public Faction? Opposition => Factions.FirstOrDefault(f => f.Role == FactionRole.Opposition);

    /// <summary>The lesser factions, by slot.</summary>
    public IEnumerable<Faction> Lesser => Factions.Where(f => f.Role == FactionRole.Lesser);

    /// <summary>The capital-to-be: the Prospect the ruling faction sits on; null without one.</summary>
    public Prospect? Seat => Ruling?.Seat is { } seat ? Prospects.FirstOrDefault(p => p.Hamlet == seat) : null;

    public IEnumerable<County> LandCounties => Counties.Where(c => !c.IsOcean);
    public IEnumerable<County> OceanCounties => Counties.Where(c => c.IsOcean);

    /// <summary>The hamlets of all counties of the kingdom, land and ocean. Empty before the Detailed stage.</summary>
    public IEnumerable<Hamlet> Hamlets => Counties.SelectMany(c => c.Hamlets);
}
