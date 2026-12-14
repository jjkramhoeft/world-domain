using model;
using WorldGenerator.Arms;
using WorldGenerator.Beliefs;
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
/// <remarks>
/// The world keeps two things of a kingdom apart. Its <b>stage</b> is how far it has been taken:
/// it only advances and is kept for good, a few bytes a kingdom. Its <b>data</b> is what the
/// stages made: the <see cref="Kingdom"/> and the working data of the builders. The data is
/// held while there is room for it. <see cref="Evict"/> drops it, and it is made again,
/// identical, when it is asked for. The policy for when to evict is the caller's.
/// </remarks>
public sealed class World
{
    /// <summary>The version of the generation algorithms in this library.</summary>
    public static readonly GeneratorVersion GeneratorVersion = new(1);

    /// <summary>
    /// The entries the caches of the cell map may hold before <see cref="Trim"/> clears them:
    /// about 77 MB, at 77 bytes an entry (measured, docs/plans/model-and-eviction.md).
    /// </summary>
    public const int DefaultCellLimit = 1_000_000;

    /// <summary>Everything the world holds for one kingdom: evicted as one.</summary>
    private sealed class Slot(Kingdom kingdom)
    {
        public Kingdom Kingdom { get; } = kingdom;
        public DetailWork? Detail;
        public ElevationWork? Elevation;
        public PlanWork? Plan;
        public SettlementWork? Settlement;
        public CostGrid? CostGrid;
        /// <summary>The tick of the last time the kingdom was asked for.</summary>
        public long LastUse;
    }

    private readonly Dictionary<KingdomId, Slot> _held = new();
    private readonly Dictionary<KingdomId, KingdomStage> _stage = new();
    private readonly Dictionary<long, bool> _riverPoor = new();
    private long _clock;
    private int _advancing;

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
        ArmsRules = new ArmsRules(foundation.Parameters, foundation.Seed.Value);
        SettlementNameRules = new SettlementNameRules(foundation.Seed.Value);
        SettlementRules = new SettlementRules(foundation.Parameters, PopulationRules);
        HouseholdRules = new HouseholdRules(foundation.Parameters, foundation.Seed.Value);
        LooksRules = new LooksRules(foundation.Seed.Value);
        StatsRules = new StatsRules(foundation.Parameters, foundation.Seed.Value);
        SkillRules = new SkillRules(foundation.Parameters, foundation.Seed.Value);
        PersonRules = new PersonRules(foundation.Parameters, LooksRules, StatsRules, SkillRules, foundation.Seed.Value);
        BeliefRules = new BeliefRules(foundation, Cells, Fields, BiomeRules);
        RiverBeds = new RiverBeds(this);
    }

    /// <summary>
    /// A world for a seed text and a Parameter Set, at the current generator version. The image
    /// style and the image background are those of its pictures: the world is the same with any.
    /// </summary>
    public static World Create(string seedText, ParameterSet? parameters = null,
        ImageStyle? imageStyle = null, ImageBackground? imageBackground = null) =>
        new(new Foundation(Seed.FromText(seedText), GeneratorVersion, parameters ?? ParameterSet.Default)
        {
            ImageStyle = imageStyle ?? ImageStyle.Default,
            ImageBackground = imageBackground ?? ImageBackground.Default,
        });

    public Foundation Foundation { get; }
    public ParameterSet Parameters => Foundation.Parameters;

    public CellMap Cells { get; }
    public Fields Fields { get; }
    public BiomeRules BiomeRules { get; }
    public FloraFaunaRules FloraFaunaRules { get; }
    public PopulationRules PopulationRules { get; }
    public FactionRules FactionRules { get; }
    public KingdomNameRules KingdomNameRules { get; }
    public ArmsRules ArmsRules { get; }
    public SettlementNameRules SettlementNameRules { get; }
    public SettlementRules SettlementRules { get; }
    public HouseholdRules HouseholdRules { get; }
    public PersonRules PersonRules { get; }
    public LooksRules LooksRules { get; }
    public StatsRules StatsRules { get; }
    public SkillRules SkillRules { get; }
    public BeliefRules BeliefRules { get; }

    /// <summary>
    /// A belief by its identity (society-generation.md section 11); null when its square draws
    /// no such slot. A belief has no stage: it needs the foundation only.
    /// </summary>
    public Belief? BeliefOf(BeliefId id) => BeliefRules.Find(id);

    /// <summary>
    /// The beliefs that reach a kingdom, with their shares. It needs the foundation only, so it
    /// can be asked for any kingdom at any time, and it takes no kingdom to a stage.
    /// </summary>
    public KingdomBeliefs BeliefsIn(KingdomId id) => BeliefRules.In(id.Coord);

    /// <summary>
    /// The river bed profiles of the height maps (map-generation.md section 12.2), cached per
    /// kingdom: every height map that a kingdom's rivers cross reads the same beds. They are
    /// dropped with the kingdom.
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

    /// <summary>The kingdoms the world holds now.</summary>
    public IReadOnlyCollection<Kingdom> Kingdoms => _held.Values.Select(slot => slot.Kingdom).ToList();

    /// <summary>How many kingdoms the world holds now.</summary>
    public int HeldCount => _held.Count;

    /// <summary>The kingdom whose land or sea contains a point.</summary>
    public KingdomId KingdomAt(WorldPoint p) => new(Cells.CellAt(p).Kingdom);

    /// <summary>
    /// The stage of a kingdom: how far it has been taken. It only advances, and it stays when
    /// the data of the kingdom is evicted. A kingdom that was never asked for is Sited.
    /// </summary>
    public KingdomStage StageOf(KingdomId id) => _stage.GetValueOrDefault(id, KingdomStage.Sited);

    /// <summary>Sited is a pure function of the foundation: it is calculated, never stored.</summary>
    public SitedKingdom Sited(KingdomId id) => OutlineBuilder.Sited(Cells, id.Coord);

    /// <summary>
    /// The kingdom as the world holds it now, or null when it holds none: the kingdom was never
    /// asked for, or its data was evicted. A held kingdom can be at an earlier stage than
    /// <see cref="StageOf"/> gives, where it was evicted and asked for again at that stage.
    /// </summary>
    public Kingdom? Find(KingdomId id) => _held.GetValueOrDefault(id)?.Kingdom;

    /// <summary>
    /// The kingdom with its data at <paramref name="stage"/> or later. The kingdom advances stage
    /// by stage, and the kingdoms around it advance first as far as each stage needs. Data that
    /// was evicted is made again: that is not a stage change.
    /// </summary>
    public Kingdom Advance(KingdomId id, KingdomStage stage) => Hold(id, stage).Kingdom;

    private Slot Hold(KingdomId id, KingdomStage stage)
    {
        _advancing++;
        try
        {
            if (stage == KingdomStage.Sited) stage = KingdomStage.Outlined; // held kingdoms start at Outlined
            if (!_held.TryGetValue(id, out var slot))
            {
                slot = new Slot(OutlineBuilder.Outline(Cells, id.Coord));
                _held[id] = slot;
                Reached(id, KingdomStage.Outlined);
            }
            slot.LastUse = ++_clock;

            var kingdom = slot.Kingdom;
            while (kingdom.Stage < stage)
            {
                var next = kingdom.Stage + 1;
                if (KingdomStageRules.NeedOf(next, Parameters) is { } need && need.Stage > KingdomStage.Sited)
                    foreach (var other in KingdomStageRules.KingdomsWithin(id, need.Rings))
                        if (other != id)
                            Hold(other, need.Stage);

                if (!KingdomStageRules.CanAdvance(id, kingdom.Stage, StageOf, Parameters))
                    throw new InvalidOperationException($"Kingdom {id} cannot advance from {kingdom.Stage}.");

                AdvanceOne(slot, next);
                Reached(id, next);
            }
            return slot;
        }
        finally
        {
            _advancing--;
        }
    }

    private void Reached(KingdomId id, KingdomStage stage)
    {
        if (StageOf(id) < stage) _stage[id] = stage;
    }

    /// <summary>
    /// Drops everything the world holds for one kingdom: the <see cref="Kingdom"/>, the working
    /// data of its stages, its travel cost grid and its river beds. Its stage stays, and so does
    /// every kingdom that was made with its data: the kingdom made again is the same kingdom.
    /// A caller that still holds the <see cref="Kingdom"/> keeps a complete kingdom that the
    /// world no longer knows.
    /// </summary>
    /// <returns>False when the world held nothing for the kingdom.</returns>
    public bool Evict(KingdomId id)
    {
        NotWhileAdvancing();
        if (!_held.Remove(id)) return false;
        RiverBeds.Forget(id.Coord);
        return true;
    }

    /// <summary>
    /// Evicts the kingdoms that were asked for longest ago, until the world holds
    /// <paramref name="keep"/> of them. A kingdom is asked for when it is advanced, drawn or
    /// read by a stage of another kingdom.
    /// </summary>
    /// <returns>How many kingdoms were evicted.</returns>
    public int EvictOldest(int keep)
    {
        NotWhileAdvancing();
        var over = _held.Count - Math.Max(0, keep);
        if (over <= 0) return 0;
        foreach (var id in _held.OrderBy(kv => kv.Value.LastUse).Take(over).Select(kv => kv.Key).ToList())
            Evict(id);
        return over;
    }

    /// <summary>
    /// Clears the caches of the cell map when they hold more than <paramref name="cellLimit"/>
    /// entries. They are keyed by cell, not by kingdom, so they are cleared as one: what a held
    /// kingdom or a new one needs of them is made again. The belief squares are cleared with them.
    /// </summary>
    /// <returns>True when the caches were cleared.</returns>
    public bool Trim(int cellLimit = DefaultCellLimit)
    {
        NotWhileAdvancing();
        if (Cells.CachedEntries + _riverPoor.Count <= cellLimit) return false;
        Cells.ClearCaches();
        _riverPoor.Clear();
        _riverPoor.TrimExcess();
        BeliefRules.ClearCache();
        return true;
    }

    /// <summary>A builder reads the held data and the caches while it runs: they are dropped between two calls only.</summary>
    private void NotWhileAdvancing()
    {
        if (_advancing > 0) throw new InvalidOperationException("The world cannot evict while a kingdom is advancing.");
    }

    /// <summary>
    /// The Detailed working data of a kingdom. Asking for it takes the kingdom to the Detailed
    /// stage first, as every layer accessor does for its own stage: the stages are strictly
    /// linear, so no layer of a kingdom exists before the kingdom has reached the layer's stage.
    /// </summary>
    public DetailWork DetailOf(KingdomId id) => Hold(id, KingdomStage.Detailed).Detail!;

    /// <summary>
    /// The Elevated working data of a kingdom: the height map and the final biomes and resources.
    /// The kingdom is taken to the Elevated stage first.
    /// </summary>
    public ElevationWork ElevationOf(KingdomId id) => Hold(id, KingdomStage.Elevated).Elevation!;

    /// <summary>The Elevated working data of a kingdom if the world holds it; null otherwise.</summary>
    public ElevationWork? FindElevation(KingdomId id) => _held.GetValueOrDefault(id)?.Elevation;

    /// <summary>
    /// The Planned working data of a kingdom: its Prospects, its races, its factions and its names.
    /// The kingdom is taken to the Planned stage first, through Elevated.
    /// </summary>
    public PlanWork PlanOf(KingdomId id) => Hold(id, KingdomStage.Planned).Plan!;

    /// <summary>The Planned working data of a kingdom if the world holds it; null otherwise.</summary>
    public PlanWork? FindPlan(KingdomId id) => _held.GetValueOrDefault(id)?.Plan;

    /// <summary>
    /// The Settled working data of a kingdom: the routes the kingdom decides and its cities,
    /// towns and villages. The kingdom is taken to the Settled stage first, which takes the
    /// kingdoms around it to Planned.
    /// </summary>
    public SettlementWork SettlementOf(KingdomId id) => Hold(id, KingdomStage.Settled).Settlement!;

    /// <summary>The Settled working data of a kingdom if the world holds it; null otherwise.</summary>
    public SettlementWork? FindSettlement(KingdomId id) => _held.GetValueOrDefault(id)?.Settlement;

    /// <summary>The travel cost grid of a kingdom. It reads the kingdom's Detailed data only.</summary>
    internal CostGrid CostGridOf(KingdomId id)
    {
        var slot = Hold(id, KingdomStage.Detailed);
        return slot.CostGrid ??= CostGrid.Build(this, slot.Detail!);
    }

    /// <summary>
    /// The travel cost grids of the 3 × 3 kingdoms around a kingdom on one raster: a read-only
    /// copy, made each time it is asked for. It takes the nine kingdoms to the Detailed stage and
    /// reads their cost grids, which the world holds with their data.
    /// </summary>
    public TravelRaster TravelRasterAround(KingdomId id) => TravelRaster.Around(this, id);

    /// <summary>
    /// Whether two ocean counties are on the same sea: a sea is a connected set of ocean counties. This
    /// is not stored as a kingdom fact, because the world is unbounded; it is answered by a search
    /// over the kingdoms that are Outlined or later, held or not, so a sea that connects only
    /// through kingdoms that are not yet Outlined is not found.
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
                if (!_stage.ContainsKey(new KingdomId(Cells.KingdomOfCounty(nb)))) continue;
                queue.Enqueue(nb);
            }
        }
        return false;
    }

    private void AdvanceOne(Slot slot, KingdomStage next)
    {
        var kingdom = slot.Kingdom;
        var id = kingdom.Id;
        switch (next)
        {
            case KingdomStage.Detailed:
                slot.Detail = DetailBuilder.Build(this, id.Coord);
                slot.Detail.ApplyTo(kingdom);
                break;
            case KingdomStage.Elevated:
                slot.Elevation = ElevationBuilder.Build(this, slot.Detail!);
                slot.Elevation.ApplyTo(kingdom);
                break;
            case KingdomStage.Planned:
                slot.Plan = PlanBuilder.Build(this, slot.Detail!, slot.Elevation!);
                slot.Plan.ApplyTo(kingdom);
                break;
            case KingdomStage.Settled:
                var places = SettlementBuilder.Build(this, slot.Plan!);
                slot.Settlement = TravelBuilder.Build(this, id.Coord, places);
                slot.Settlement.ApplyTo(kingdom);
                break;
            case KingdomStage.Housed:
                var households = HouseholdBuilder.Build(this, slot.Plan!, kingdom.Settlements);
                BeliefRules.HoldHouseholds(id.Coord, slot.Plan!.Beliefs, kingdom.Factions, kingdom.Settlements, households);
                BeliefRules.BuildTemples(slot.Plan!.Beliefs, kingdom.Factions, slot.Plan!.HolyPlaces, kingdom.Settlements, households);
                kingdom.Households = households;
                kingdom.Stage = KingdomStage.Housed;
                break;
            case KingdomStage.Peopled:
                var people = PeopleBuilder.Build(this, slot.Plan!, kingdom.Settlements, kingdom.Households);
                for (var h = 0; h < people.Count; h++) kingdom.Households[h].Persons = [.. people[h]];
                BeliefRules.HoldPersons(id.Coord, slot.Plan!.Beliefs, kingdom.Factions, kingdom.Settlements, kingdom.Households);
                kingdom.Stage = KingdomStage.Peopled;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(next), next, null);
        }
    }
}
