using model;
using WorldGenerator.Biomes;
using WorldGenerator.Cells;
using WorldGenerator.Factions;
using WorldGenerator.Heights;
using WorldGenerator.Households;
using WorldGenerator.Names;
using WorldGenerator.People;
using WorldGenerator.Races;
using WorldGenerator.Settlements;
using WorldGenerator.Stages;
using WorldGenerator.Travel;

namespace WorldGenerator;

/// <summary>
/// The generated world of one foundation. Everything in here is derived data: a pure function
/// of the foundation that is computed on demand and cached. The world is unbounded and kingdoms
/// come into existence lazily. Not thread-safe.
/// </summary>
public sealed class World
{
    /// <summary>The version of the generation algorithms in this library.</summary>
    public static readonly GeneratorVersion GeneratorVersion = new(1);

    private readonly Dictionary<KingdomId, Kingdom> _kingdoms = new();
    private readonly Dictionary<KingdomId, DetailWork> _detail = new();
    private readonly Dictionary<KingdomId, ElevationWork> _elevation = new();
    private readonly Dictionary<KingdomId, PlanWork> _plan = new();
    private readonly Dictionary<KingdomId, SettlementWork> _settlement = new();
    private readonly Dictionary<KingdomId, CostGrid> _costGrids = new();
    private readonly Dictionary<long, bool> _riverPoor = new();

    public World(Foundation foundation)
    {
        if (foundation.GeneratorVersion != GeneratorVersion)
            throw new ArgumentException(
                $"The foundation is for generator version {foundation.GeneratorVersion}; this generator is version {GeneratorVersion}.",
                nameof(foundation));
        Foundation = foundation;
        Cells = new CellMap(foundation);
        Fields = new Fields(foundation);
        BiomeRules = new BiomeRules(foundation.Parameters.Elevation.Biomes);
        FloraFaunaRules = new FloraFaunaRules(foundation.Parameters);
        PopulationRules = new PopulationRules(foundation.Parameters, foundation.Seed.Value);
        FactionRules = new FactionRules(foundation.Parameters, foundation.Seed.Value);
        KingdomNameRules = new KingdomNameRules(foundation.Parameters, foundation.Seed.Value);
        SettlementNameRules = new SettlementNameRules(foundation.Seed.Value);
        SettlementRules = new SettlementRules(foundation.Parameters, PopulationRules);
        HouseholdRules = new HouseholdRules(foundation.Parameters, foundation.Seed.Value);
        LooksRules = new LooksRules(foundation.Seed.Value);
        PersonRules = new PersonRules(foundation.Parameters, LooksRules, foundation.Seed.Value);
        RiverBeds = new RiverBeds(this);
    }

    /// <summary>A world for a seed text and a Parameter Set, at the current generator version.</summary>
    public static World Create(string seedText, ParameterSet? parameters = null) =>
        new(new Foundation(Seed.FromText(seedText), GeneratorVersion, parameters ?? ParameterSet.Default));

    public Foundation Foundation { get; }
    public ParameterSet Parameters => Foundation.Parameters;

    public CellMap Cells { get; }
    public Fields Fields { get; }
    public BiomeRules BiomeRules { get; }
    public FloraFaunaRules FloraFaunaRules { get; }
    public PopulationRules PopulationRules { get; }
    public FactionRules FactionRules { get; }
    public KingdomNameRules KingdomNameRules { get; }
    public SettlementNameRules SettlementNameRules { get; }
    public SettlementRules SettlementRules { get; }
    public HouseholdRules HouseholdRules { get; }
    public PersonRules PersonRules { get; }
    public LooksRules LooksRules { get; }

    /// <summary>
    /// The river bed profiles of the height maps (map-generation.md section 12.2), cached per
    /// kingdom for the whole world: every height map that a kingdom's rivers cross reads the same beds.
    /// </summary>
    internal RiverBeds RiverBeds { get; }

    /// <summary>
    /// A river-poor flat county: a flat county whose site (the site of its root cell) gets less
    /// precipitation than the cutoff. It gets few rivers, is drier for the biomes and holds no lakes.
    /// </summary>
    public bool IsRiverPoorCounty(GridCoord countyCell)
    {
        var root = Cells.CountyRoot(countyCell);
        if (_riverPoor.TryGetValue(root.Key, out var poor)) return poor;
        poor = Cells.CountyElevation(root) == Elevation.FlatLand
            && Fields.Precipitation(Cells.Counties.Site(root)) < Parameters.Detail.Rivers.RiverPoorPrecipitationCutoffMm;
        _riverPoor[root.Key] = poor;
        return poor;
    }

    /// <summary>The stored kingdoms.</summary>
    public IReadOnlyCollection<Kingdom> Kingdoms => _kingdoms.Values;

    /// <summary>The kingdom whose land or sea contains a point.</summary>
    public KingdomId KingdomAt(WorldPoint p) => new(Cells.CellAt(p).Kingdom);

    /// <summary>The stage of a kingdom. A kingdom that is not stored is Sited.</summary>
    public KingdomStage StageOf(KingdomId id) =>
        _kingdoms.TryGetValue(id, out var kingdom) ? kingdom.Stage : KingdomStage.Sited;

    /// <summary>Sited is a pure function of the foundation: it is calculated, never stored.</summary>
    public SitedKingdom Sited(KingdomId id) => OutlineBuilder.Sited(Cells, id.Coord);

    /// <summary>The stored kingdom, or null when it is only Sited.</summary>
    public Kingdom? Find(KingdomId id) => _kingdoms.GetValueOrDefault(id);

    /// <summary>
    /// The kingdom at <paramref name="stage"/> or later. The kingdom advances stage by stage, and
    /// the kingdoms around it advance first as far as each stage needs.
    /// </summary>
    public Kingdom Advance(KingdomId id, KingdomStage stage)
    {
        if (stage == KingdomStage.Sited) stage = KingdomStage.Outlined; // stored kingdoms start at Outlined
        if (!_kingdoms.TryGetValue(id, out var kingdom))
        {
            kingdom = OutlineBuilder.Outline(Cells, id.Coord);
            _kingdoms[id] = kingdom;
        }

        while (kingdom.Stage < stage)
        {
            var next = kingdom.Stage + 1;
            if (KingdomStageRules.NeedOf(next, Parameters) is { } need && need.Stage > KingdomStage.Sited)
                foreach (var other in KingdomStageRules.KingdomsWithin(id, need.Rings))
                    if (other != id)
                        Advance(other, need.Stage);

            if (!KingdomStageRules.CanAdvance(id, kingdom.Stage, StageOf, Parameters))
                throw new InvalidOperationException($"Kingdom {id} cannot advance from {kingdom.Stage}.");

            AdvanceOne(kingdom, next);
        }
        return kingdom;
    }

    /// <summary>
    /// The Detailed working data of a kingdom. Asking for it takes the kingdom to the Detailed
    /// stage first, as every layer accessor does for its own stage: the stages are strictly
    /// linear, so no layer of a kingdom exists before the kingdom has reached the layer's stage.
    /// </summary>
    public DetailWork DetailOf(KingdomId id)
    {
        Advance(id, KingdomStage.Detailed);
        return _detail[id];
    }

    /// <summary>
    /// The Elevated working data of a kingdom: the height map and the final biomes and resources.
    /// The kingdom is taken to the Elevated stage first.
    /// </summary>
    public ElevationWork ElevationOf(KingdomId id)
    {
        Advance(id, KingdomStage.Elevated);
        return _elevation[id];
    }

    /// <summary>The Elevated working data of a kingdom if the kingdom is Elevated or later; null otherwise.</summary>
    public ElevationWork? FindElevation(KingdomId id) => _elevation.GetValueOrDefault(id);

    /// <summary>
    /// The Planned working data of a kingdom: its Prospects, its races, its factions and its names.
    /// The kingdom is taken to the Planned stage first, through Elevated.
    /// </summary>
    public PlanWork PlanOf(KingdomId id)
    {
        Advance(id, KingdomStage.Planned);
        return _plan[id];
    }

    /// <summary>The Planned working data of a kingdom if the kingdom is Planned or later; null otherwise.</summary>
    public PlanWork? FindPlan(KingdomId id) => _plan.GetValueOrDefault(id);

    /// <summary>
    /// The Settled working data of a kingdom: the routes the kingdom decides and its cities,
    /// towns and villages. The kingdom is taken to the Settled stage first, which takes the
    /// kingdoms around it to Planned.
    /// </summary>
    public SettlementWork SettlementOf(KingdomId id)
    {
        Advance(id, KingdomStage.Settled);
        return _settlement[id];
    }

    /// <summary>The Settled working data of a kingdom if the kingdom is Settled or later; null otherwise.</summary>
    public SettlementWork? FindSettlement(KingdomId id) => _settlement.GetValueOrDefault(id);

    /// <summary>The travel cost grid of a kingdom. It reads the kingdom's Detailed data only.</summary>
    internal CostGrid CostGridOf(KingdomId id)
    {
        if (!_costGrids.TryGetValue(id, out var grid))
        {
            grid = CostGrid.Build(this, DetailOf(id));
            _costGrids[id] = grid;
        }
        return grid;
    }

    /// <summary>
    /// Whether two ocean counties are on the same sea: a sea is a connected set of ocean counties. This
    /// is not stored as a kingdom fact, because the world is unbounded; it is answered by a search
    /// over the kingdoms that are Outlined (stored) now, so a sea that connects only through
    /// kingdoms that are not yet Outlined is not found.
    /// </summary>
    public bool AreOnSameSea(CountyId a, CountyId b)
    {
        var start = Cells.CountyRoot(a.Coord);
        var goal = Cells.CountyRoot(b.Coord);
        if (!Cells.IsOceanCell(start) || !Cells.IsOceanCell(goal)) return false;
        if (start == goal) return true;

        var seen = new HashSet<long> { start.Key };
        var queue = new Queue<GridCoord>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var cell = queue.Dequeue();
            foreach (var nb in Cells.Counties.Neighbours(cell))
            {
                if (!seen.Add(nb.Key)) continue;
                if (!Cells.IsOceanCounty(nb)) continue;
                if (Cells.CountyRoot(nb) == goal) return true;
                if (!_kingdoms.ContainsKey(new KingdomId(Cells.KingdomOfCounty(nb)))) continue;
                queue.Enqueue(nb);
            }
        }
        return false;
    }

    private void AdvanceOne(Kingdom kingdom, KingdomStage next)
    {
        var id = kingdom.Id;
        switch (next)
        {
            case KingdomStage.Detailed:
                var detail = DetailBuilder.Build(this, id.Coord);
                _detail[id] = detail;
                detail.ApplyTo(kingdom);
                break;
            case KingdomStage.Elevated:
                var elevation = ElevationBuilder.Build(this, _detail[id]);
                _elevation[id] = elevation;
                elevation.ApplyTo(kingdom);
                break;
            case KingdomStage.Planned:
                var plan = PlanBuilder.Build(this, _detail[id], _elevation[id]);
                _plan[id] = plan;
                plan.ApplyTo(kingdom);
                break;
            case KingdomStage.Settled:
                var places = SettlementBuilder.Build(this, _plan[id]);
                var settlement = TravelBuilder.Build(this, id.Coord, places);
                _settlement[id] = settlement;
                settlement.ApplyTo(kingdom);
                break;
            case KingdomStage.Housed:
                kingdom.Households = HouseholdBuilder.Build(this, _plan[id], kingdom.Settlements);
                kingdom.Stage = KingdomStage.Housed;
                break;
            case KingdomStage.Peopled:
                var people = PeopleBuilder.Build(this, _plan[id], kingdom.Settlements, kingdom.Households);
                for (var h = 0; h < people.Count; h++) kingdom.Households[h].Persons = [.. people[h]];
                kingdom.Stage = KingdomStage.Peopled;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(next), next, null);
        }
    }
}
