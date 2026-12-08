using model;
using WorldGenerator.Basics;

namespace WorldGenerator.Cells;

/// <summary>The classification of a point: every point of a hamlet cell gives the same answer.</summary>
/// <param name="HamletCell">The hamlet cell that contains the point (warped borders).</param>
/// <param name="Hamlet">The root cell of the hamlet.</param>
/// <param name="CountyCell">The county cell that owns the hamlet, by the site of the hamlet's root cell.</param>
/// <param name="County">The root cell of the county.</param>
/// <param name="Kingdom">The kingdom that owns the county, by the site of the county's root cell.</param>
/// <param name="Ocean">The county is ocean after the last expansion pass.</param>
public readonly record struct CellInfo(
    GridCoord HamletCell,
    GridCoord Hamlet,
    GridCoord CountyCell,
    GridCoord County,
    GridCoord Kingdom,
    bool Ocean);

/// <summary>
/// "The map" in the narrow sense (map-generation.md sections 4–8): the three-level cell
/// hierarchy, the oceans, the county and hamlet mergers, the classification of a point and the
/// elevation type and bedrock of the counties. Every answer is a pure function of the foundation;
/// the dictionaries in here are only caches. Not thread-safe.
/// </summary>
public sealed partial class CellMap
{
    private const byte SeedFlag = 1;
    private const byte LinkedFlag = 2;
    private const long None = long.MinValue;

    private readonly uint _seed;
    private readonly ParameterSet _p;
    private readonly int _linkRange;
    private readonly int _passes;
    private readonly double[] _expansionCdf;
    private readonly int[] _elevationWeights;

    private readonly Dictionary<long, GridCoord> _countyOwner = new();
    private readonly Dictionary<long, GridCoord> _hamletOwner = new();
    private readonly Dictionary<long, GridCoord[]> _ownedCountyCells = new();
    private readonly Dictionary<long, GridCoord[]> _ownedHamletCells = new();
    private readonly Dictionary<long, GridCoord[]> _oceanSeeds = new();
    private readonly Dictionary<long, byte> _flags = new();
    private readonly HashSet<long> _linksProcessed = new();
    private readonly HashSet<long> _flagsReady = new();
    private readonly Dictionary<long, bool>[] _oceanAfter;
    private readonly Dictionary<long, GridCoord[]>[] _expansionPicks;
    private readonly Dictionary<long, HashSet<long>> _countyMergeChosen = new();
    private readonly Dictionary<long, long> _countyTarget = new();
    private readonly Dictionary<long, GridCoord> _countyRoot = new();
    private readonly Dictionary<long, HashSet<long>> _hamletMergeChosen = new();
    private readonly Dictionary<long, long> _hamletTarget = new();
    private readonly Dictionary<long, GridCoord> _hamletRoot = new();
    private readonly Dictionary<long, CellInfo> _info = new();
    private readonly Dictionary<long, GridCoord[]> _drawnCountyCells = new();
    private readonly Dictionary<long, bool> _coastalHamletCell = new();

    public CellMap(Foundation foundation)
    {
        _seed = foundation.Seed.Value;
        _p = foundation.Parameters;
        var s = _p.Siting;
        if (!s.NestLevels)
            throw new NotSupportedException(
                "NestLevels = false is not supported: every layer after the cell hierarchy assumes nesting.");

        // The sizes are kept nested.
        KingdomSize = s.KingdomGridSizeKm * 1000;
        CountySize = Math.Clamp(s.CountyGridSizeKm * 1000, KingdomSize / 16, KingdomSize / 1.5);
        HamletSize = Math.Clamp(s.HamletGridSizeKm * 1000, CountySize / 16, CountySize / 1.5);

        Kingdoms = new VoronoiLevel(_seed ^ 0x1b873593u, KingdomSize, s.KingdomJitter, 0, 0);
        Counties = new VoronoiLevel(_seed ^ 0x7f4a7c15u, CountySize, s.CountyJitter, s.CountyWarp, s.CountyWarpFrequency);
        Hamlets = new VoronoiLevel(_seed ^ 0x6c8e9cf5u, HamletSize, s.HamletJitter, s.HamletWarp, s.HamletWarpFrequency);

        _linkRange = Math.Max(0, _p.Outline.OceanLinkRangeKingdoms);
        _passes = Math.Max(0, _p.Outline.OceanExpansionPasses);
        _oceanAfter = new Dictionary<long, bool>[_passes + 1];
        _expansionPicks = new Dictionary<long, GridCoord[]>[_passes + 1];
        for (var i = 0; i <= _passes; i++)
        {
            _oceanAfter[i] = new Dictionary<long, bool>();
            _expansionPicks[i] = new Dictionary<long, GridCoord[]>();
        }

        // Normalised weights (negative → 0) as a cdf.
        var w = _p.Outline.OceanExpansionWeights.Take(4).Select(v => Math.Max(0, v)).ToArray();
        var total = w.Sum();
        _expansionCdf = new double[w.Length];
        var acc = 0.0;
        for (var k = 0; k < w.Length; k++)
        {
            acc += total > 0 ? w[k] / total : 0;
            _expansionCdf[k] = acc;
        }

        var ew = s.ElevationWeights;
        _elevationWeights = [Math.Max(0, ew.FlatLand), Math.Max(0, ew.Lowland), Math.Max(0, ew.Hills), Math.Max(0, ew.Mountains)];
    }

    public double KingdomSize { get; }
    public double CountySize { get; }
    public double HamletSize { get; }
    public VoronoiLevel Kingdoms { get; }
    public VoronoiLevel Counties { get; }
    public VoronoiLevel Hamlets { get; }
    public int ExpansionPasses => _passes;

    // ───────────────────────── Ownership (section 4) ─────────────────────────

    /// <summary>The kingdom that contains the site of a county cell.</summary>
    public GridCoord KingdomOfCountyCell(GridCoord countyCell)
    {
        if (_countyOwner.TryGetValue(countyCell.Key, out var r)) return r;
        r = Kingdoms.Query(Counties.SiteX(countyCell.I, countyCell.J), Counties.SiteY(countyCell.I, countyCell.J));
        _countyOwner[countyCell.Key] = r;
        return r;
    }

    /// <summary>The county cell that contains the site of a hamlet cell.</summary>
    public GridCoord CountyCellOfHamletCell(GridCoord hamletCell)
    {
        if (_hamletOwner.TryGetValue(hamletCell.Key, out var z)) return z;
        z = Counties.Query(Hamlets.SiteX(hamletCell.I, hamletCell.J), Hamlets.SiteY(hamletCell.I, hamletCell.J));
        _hamletOwner[hamletCell.Key] = z;
        return z;
    }

    /// <summary>The county cells a kingdom owns, in grid order (row by row: j outer, i inner).</summary>
    public GridCoord[] OwnedCountyCells(GridCoord kingdom)
    {
        if (_ownedCountyCells.TryGetValue(kingdom.Key, out var cells)) return cells;
        var i0 = (int)Math.Floor((kingdom.I - 1) * KingdomSize / CountySize);
        var i1 = (int)Math.Floor((kingdom.I + 2) * KingdomSize / CountySize);
        var j0 = (int)Math.Floor((kingdom.J - 1) * KingdomSize / CountySize);
        var j1 = (int)Math.Floor((kingdom.J + 2) * KingdomSize / CountySize);
        var list = new List<GridCoord>();
        for (var j = j0; j <= j1; j++)
            for (var i = i0; i <= i1; i++)
            {
                var c = new GridCoord(i, j);
                if (KingdomOfCountyCell(c) == kingdom) list.Add(c);
            }
        cells = list.ToArray();
        _ownedCountyCells[kingdom.Key] = cells;
        return cells;
    }

    /// <summary>The hamlet cells a county cell owns, in grid order.</summary>
    public GridCoord[] OwnedHamletCells(GridCoord countyCell)
    {
        if (_ownedHamletCells.TryGetValue(countyCell.Key, out var cells)) return cells;
        var m = (int)Math.Ceiling(Counties.Warp) + 1;
        var i0 = (int)Math.Floor((countyCell.I - m) * CountySize / HamletSize);
        var i1 = (int)Math.Floor((countyCell.I + 1 + m) * CountySize / HamletSize);
        var j0 = (int)Math.Floor((countyCell.J - m) * CountySize / HamletSize);
        var j1 = (int)Math.Floor((countyCell.J + 1 + m) * CountySize / HamletSize);
        var list = new List<GridCoord>();
        for (var j = j0; j <= j1; j++)
            for (var i = i0; i <= i1; i++)
            {
                var c = new GridCoord(i, j);
                if (CountyCellOfHamletCell(c) == countyCell) list.Add(c);
            }
        cells = list.ToArray();
        _ownedHamletCells[countyCell.Key] = cells;
        return cells;
    }

    // ───────────────────────── Oceans (section 5) ─────────────────────────

    /// <summary>The county cells a kingdom chose as ocean seeds.</summary>
    public GridCoord[] OceanSeeds(GridCoord kingdom)
    {
        if (_oceanSeeds.TryGetValue(kingdom.Key, out var seeds)) return seeds;
        var rng = new Sfc32(Hashing.Hash4(_seed, 0x5e01, kingdom.I, kingdom.J));
        var range = _p.Siting.OceanSeedsPerKingdom;
        var n = Hashing.Between(range.Min, range.Max, rng.Next());
        seeds = Hashing.Pick(OwnedCountyCells(kingdom), n, rng);
        _oceanSeeds[kingdom.Key] = seeds;
        return seeds;
    }

    public bool IsOceanSeed(GridCoord countyCell) =>
        Array.IndexOf(OceanSeeds(KingdomOfCountyCell(countyCell)), countyCell) >= 0;

    /// <summary>How many links an ocean seed makes: 0, 1 or 2.</summary>
    public int LinkCount(GridCoord seedCell)
    {
        if (Hashing.Unit(_seed, 0x5e05, seedCell.I, seedCell.J) < _p.Outline.OceanDoubleLinkChance) return 2;
        if (Hashing.Unit(_seed, 0x5e03, seedCell.I, seedCell.J) < _p.Outline.OceanLinkChance) return 1;
        return 0;
    }

    private void ProcessLinks(GridCoord kingdom)
    {
        foreach (var s in OceanSeeds(kingdom))
        {
            Flag(s, SeedFlag);
            var n = LinkCount(s);
            if (n == 0) continue;

            var sx = Counties.SiteX(s.I, s.J);
            var sy = Counties.SiteY(s.I, s.J);
            var others = new List<(double D, long Key, GridCoord Cell)>();
            for (var dj = -_linkRange; dj <= _linkRange; dj++)
                for (var di = -_linkRange; di <= _linkRange; di++)
                    foreach (var o in OceanSeeds(kingdom.Offset(di, dj)))
                    {
                        if (o == s) continue;
                        var dx = Counties.SiteX(o.I, o.J) - sx;
                        var dy = Counties.SiteY(o.I, o.J) - sy;
                        others.Add((dx * dx + dy * dy, o.Key, o));
                    }
            others.Sort((a, b) => a.D != b.D ? a.D.CompareTo(b.D) : a.Key.CompareTo(b.Key));

            foreach (var (_, _, t) in others.Take(n))
            {
                Flag(s, LinkedFlag);
                Flag(t, LinkedFlag);
                var tx = Counties.SiteX(t.I, t.J);
                var ty = Counties.SiteY(t.I, t.J);
                var length = Math.Sqrt((tx - sx) * (tx - sx) + (ty - sy) * (ty - sy));
                var parts = Math.Max(1, (int)Math.Ceiling(length / (0.12 * CountySize)));
                for (var k = 1; k < parts; k++)
                {
                    var f = (double)k / parts;
                    Flag(Counties.Query(sx + (tx - sx) * f, sy + (ty - sy) * f), LinkedFlag);
                }
            }
        }
    }

    private void Flag(GridCoord countyCell, byte flag)
    {
        _flags.TryGetValue(countyCell.Key, out var f);
        _flags[countyCell.Key] = (byte)(f | flag);
    }

    /// <summary>
    /// The SEED and LINKED flags of a county cell. A county cell can be flagged by links that start
    /// several kingdoms away, so the seeds and links of every kingdom within link range + 5 grid
    /// squares of its kingdom are processed first.
    /// </summary>
    private byte Flags(GridCoord countyCell)
    {
        var kingdom = KingdomOfCountyCell(countyCell);
        if (_flagsReady.Add(kingdom.Key))
        {
            var reach = _linkRange + KingdomStageRules.OutlineRingsBeyondLinkRange;
            for (var dj = -reach; dj <= reach; dj++)
                for (var di = -reach; di <= reach; di++)
                {
                    var r = kingdom.Offset(di, dj);
                    if (_linksProcessed.Add(r.Key)) ProcessLinks(r);
                }
        }
        return _flags.TryGetValue(countyCell.Key, out var f) ? f : (byte)0;
    }

    /// <summary>The county cell is on a link: an end seed or a chain cell.</summary>
    public bool IsLinked(GridCoord countyCell) => (Flags(countyCell) & LinkedFlag) != 0;

    /// <summary>How many land neighbours an expanding county cell converts in a pass (1-based).</summary>
    public int ExpansionCount(GridCoord countyCell, int pass)
    {
        var u = Hashing.Unit(_seed, unchecked((uint)(0x5e10 + pass)), countyCell.I, countyCell.J);
        for (var k = 0; k < _expansionCdf.Length; k++)
            if (u < _expansionCdf[k]) return k;
        return _expansionCdf.Length > 0 && _expansionCdf[^1] > 0 ? _expansionCdf.Length - 1 : 0;
    }

    private bool Expands(GridCoord countyCell, int pass)
    {
        if (pass == 1)
        {
            var f = Flags(countyCell);
            return _p.Outline.OceanExpansionFrom == OceanExpansionFrom.All ? f != 0 : (f & LinkedFlag) != 0;
        }
        return OceanAfter(countyCell, pass - 1) && !OceanAfter(countyCell, pass - 2);
    }

    private GridCoord[] ExpansionPicks(GridCoord countyCell, int pass)
    {
        var memo = _expansionPicks[pass];
        if (memo.TryGetValue(countyCell.Key, out var picks)) return picks;
        picks = [];
        if (Expands(countyCell, pass))
        {
            var n = ExpansionCount(countyCell, pass);
            if (n > 0)
                picks = Counties.Neighbours(countyCell).Where(nb => !OceanAfter(nb, pass - 1)).Take(n).ToArray();
        }
        memo[countyCell.Key] = picks;
        return picks;
    }

    /// <summary>The county cell is ocean after an expansion pass (0 = seeds and links only).</summary>
    public bool OceanAfter(GridCoord countyCell, int pass)
    {
        var memo = _oceanAfter[pass];
        if (memo.TryGetValue(countyCell.Key, out var ocean)) return ocean;
        if (pass == 0)
        {
            ocean = Flags(countyCell) != 0;
        }
        else
        {
            ocean = OceanAfter(countyCell, pass - 1);
            if (!ocean)
                foreach (var g in Counties.Neighbours(countyCell))
                    if (Array.IndexOf(ExpansionPicks(g, pass), countyCell) >= 0)
                    {
                        ocean = true;
                        break;
                    }
        }
        memo[countyCell.Key] = ocean;
        return ocean;
    }

    /// <summary>The county cell is ocean after the last expansion pass, before the mergers.</summary>
    public bool IsOceanCell(GridCoord countyCell) => OceanAfter(countyCell, _passes);

    // ───────────────────────── Mergers (section 6) ─────────────────────────

    /// <summary>The determined number of county mergers of a kingdom.</summary>
    public int CountyMergerCount(GridCoord kingdom) => CountyMergeChosen(kingdom).Count;

    private HashSet<long> CountyMergeChosen(GridCoord kingdom)
    {
        if (_countyMergeChosen.TryGetValue(kingdom.Key, out var chosen)) return chosen;
        var rng = new Sfc32(Hashing.Hash4(_seed, 0x5e02, kingdom.I, kingdom.J));
        var range = _p.Outline.CountyMergersPerKingdom;
        var n = Hashing.Between(range.Min, range.Max, rng.Next());
        chosen = Hashing.Pick(OwnedCountyCells(kingdom), n, rng).Select(c => c.Key).ToHashSet();
        _countyMergeChosen[kingdom.Key] = chosen;
        return chosen;
    }

    /// <summary>The county cell is one of the cells its kingdom chose to merge away.</summary>
    public bool IsChosenForCountyMerger(GridCoord countyCell) =>
        CountyMergeChosen(KingdomOfCountyCell(countyCell)).Contains(countyCell.Key);

    /// <summary>The county cell a county cell merges into, or null when it does not merge.</summary>
    public GridCoord? CountyMergeTarget(GridCoord countyCell)
    {
        if (!_countyTarget.TryGetValue(countyCell.Key, out var target))
        {
            target = None;
            if (IsChosenForCountyMerger(countyCell))
            {
                var ocean = IsOceanCell(countyCell);
                foreach (var nb in Counties.Neighbours(countyCell))
                    if (_p.Outline.MergeAcrossCoast || IsOceanCell(nb) == ocean)
                    {
                        target = nb.Key;
                        break;
                    }
            }
            _countyTarget[countyCell.Key] = target;
        }
        return target == None ? null : GridCoord.FromKey(target);
    }

    /// <summary>The root cell of the county a county cell belongs to.</summary>
    public GridCoord CountyRoot(GridCoord countyCell) => Root(countyCell, _countyRoot, CountyMergeTarget);

    private HashSet<long> HamletMergeChosen(GridCoord countyCell)
    {
        if (_hamletMergeChosen.TryGetValue(countyCell.Key, out var chosen)) return chosen;
        var rng = new Sfc32(Hashing.Hash4(_seed, 0x5e04, countyCell.I, countyCell.J));
        var range = _p.Detail.HamletMergersPerCountyCell;
        var n = Hashing.Between(range.Min, range.Max, rng.Next());
        chosen = Hashing.Pick(OwnedHamletCells(countyCell), n, rng).Select(c => c.Key).ToHashSet();
        _hamletMergeChosen[countyCell.Key] = chosen;
        return chosen;
    }

    /// <summary>The hamlet cell is one of the cells its county cell chose to merge away.</summary>
    public bool IsChosenForHamletMerger(GridCoord hamletCell) =>
        HamletMergeChosen(CountyCellOfHamletCell(hamletCell)).Contains(hamletCell.Key);

    /// <summary>The hamlet cell a hamlet cell merges into, or null when it does not merge.</summary>
    public GridCoord? HamletMergeTarget(GridCoord hamletCell)
    {
        if (!_hamletTarget.TryGetValue(hamletCell.Key, out var target))
        {
            target = None;
            if (IsChosenForHamletMerger(hamletCell))
            {
                var county = CountyRoot(CountyCellOfHamletCell(hamletCell));
                foreach (var nb in Hamlets.Neighbours(hamletCell))
                    if (CountyRoot(CountyCellOfHamletCell(nb)) == county)
                    {
                        target = nb.Key;
                        break;
                    }
            }
            _hamletTarget[hamletCell.Key] = target;
        }
        return target == None ? null : GridCoord.FromKey(target);
    }

    /// <summary>The root cell of the hamlet a hamlet cell belongs to.</summary>
    public GridCoord HamletRoot(GridCoord hamletCell) => Root(hamletCell, _hamletRoot, HamletMergeTarget);

    /// <summary>
    /// Follow the targets until a cell that has not merged. If the chain loops, the root is the
    /// cell with the smallest key in the loop. Give up after 64 steps.
    /// </summary>
    private static GridCoord Root(GridCoord cell, Dictionary<long, GridCoord> memo, Func<GridCoord, GridCoord?> targetOf)
    {
        if (memo.TryGetValue(cell.Key, out var root)) return root;
        var path = new List<GridCoord>();
        var cur = cell;
        while (true)
        {
            if (memo.TryGetValue(cur.Key, out root)) break;
            var target = targetOf(cur);
            if (target is null)
            {
                root = cur;
                break;
            }
            path.Add(cur);
            var loopStart = path.IndexOf(target.Value);
            if (loopStart >= 0)
            {
                root = path[loopStart];
                for (var k = loopStart + 1; k < path.Count; k++)
                    if (path[k].Key < root.Key) root = path[k];
                break;
            }
            if (path.Count >= 64)
            {
                root = target.Value;
                break;
            }
            cur = target.Value;
        }
        foreach (var c in path) memo[c.Key] = root;
        memo[cell.Key] = root;
        return root;
    }

    // ───────────────────────── Classifying a point (section 7) ─────────────────────────

    public CellInfo CellAt(double x, double y) => InfoOf(Hamlets.Query(x, y));

    public CellInfo CellAt(WorldPoint p) => InfoOf(Hamlets.Query(p.X, p.Y));

    /// <summary>The classification of every point of a hamlet cell.</summary>
    public CellInfo InfoOf(GridCoord hamletCell)
    {
        if (_info.TryGetValue(hamletCell.Key, out var info)) return info;
        var hamlet = HamletRoot(hamletCell);
        var countyCell = CountyCellOfHamletCell(hamlet);
        var county = CountyRoot(countyCell);
        info = new CellInfo(hamletCell, hamlet, countyCell, county, KingdomOfCountyCell(county), IsOceanCell(county));
        _info[hamletCell.Key] = info;
        return info;
    }

    /// <summary>
    /// How many grid rings of kingdoms are searched for the county cells drawn in a kingdom.
    /// map-generation.md section 7 says the 8 grid neighbours (1 ring), but with jitter 1 two
    /// kingdoms can share a border while their grid squares are 2 apart, and a county cell that
    /// merges across such a border would be drawn in a kingdom that never lists it.
    /// </summary>
    public const int DrawnSearchRings = 2;

    /// <summary>
    /// The county cells drawn in a kingdom: the county cells whose root cell belongs to the kingdom,
    /// sorted by key. This differs from the county cells the kingdom owns because of mergers
    /// across kingdom borders.
    /// </summary>
    public GridCoord[] CountyCellsDrawnIn(GridCoord kingdom)
    {
        if (_drawnCountyCells.TryGetValue(kingdom.Key, out var cells)) return cells;
        var list = new List<GridCoord>();
        for (var dj = -DrawnSearchRings; dj <= DrawnSearchRings; dj++)
            for (var di = -DrawnSearchRings; di <= DrawnSearchRings; di++)
                foreach (var c in OwnedCountyCells(kingdom.Offset(di, dj)))
                    if (KingdomOfCounty(c) == kingdom)
                        list.Add(c);
        list.Sort();
        cells = list.ToArray();
        _drawnCountyCells[kingdom.Key] = cells;
        return cells;
    }

    /// <summary>The kingdom a county cell is drawn in: the kingdom that owns its root cell.</summary>
    public GridCoord KingdomOfCounty(GridCoord countyCell) => KingdomOfCountyCell(CountyRoot(countyCell));

    /// <summary>The county cell belongs to an ocean county.</summary>
    public bool IsOceanCounty(GridCoord countyCell) => IsOceanCell(CountyRoot(countyCell));

    /// <summary>A hamlet cell with at least one neighbour hamlet cell on the other side of the coast.</summary>
    public bool IsCoastalHamletCell(GridCoord hamletCell)
    {
        if (_coastalHamletCell.TryGetValue(hamletCell.Key, out var coastal)) return coastal;
        var ocean = InfoOf(hamletCell).Ocean;
        coastal = false;
        foreach (var nb in Hamlets.Neighbours(hamletCell))
            if (InfoOf(nb).Ocean != ocean)
            {
                coastal = true;
                break;
            }
        _coastalHamletCell[hamletCell.Key] = coastal;
        return coastal;
    }

    // ───────────────────────── Elevation types and bedrock (sections 8 and 14.1) ─────────────────────────

    /// <summary>The land type drawn by weight for a county cell, whether or not the cell is ocean.</summary>
    public Elevation LandType(GridCoord countyCell)
    {
        var total = _elevationWeights.Sum();
        if (total <= 0) return Elevation.FlatLand;
        var h = (int)(Hashing.Hash4(_seed, 0x0c01, countyCell.I, countyCell.J) % (uint)total);
        for (var k = 0; k < 4; k++)
        {
            h -= _elevationWeights[k];
            if (h < 0) return Elevation.All[Elevation.FlatLand.Index + k];
        }
        return Elevation.Mountains;
    }

    /// <summary>The elevation type of the county a county cell belongs to: the type of its root cell, or Ocean.</summary>
    public Elevation CountyElevation(GridCoord countyCell)
    {
        var root = CountyRoot(countyCell);
        return IsOceanCell(root) ? Elevation.Ocean : LandType(root);
    }

    /// <summary>The bedrock drawn for a county cell by the weights of its land type; null when all weights are 0.</summary>
    public Bedrock? BedrockOfCell(GridCoord countyCell)
    {
        var type = LandType(countyCell);
        var total = 0;
        foreach (var b in Bedrock.All) total += Math.Max(0, b.Weights.GetValueOrDefault(type));
        if (total <= 0) return null;
        var h = (int)(Hashing.Hash4(_seed, 0x5e01, countyCell.I, countyCell.J) % (uint)total);
        foreach (var b in Bedrock.All)
        {
            h -= Math.Max(0, b.Weights[type]);
            if (h < 0) return b;
        }
        return null;
    }

    /// <summary>The bedrock of the county a county cell belongs to: the bedrock of its root cell; null for an ocean county.</summary>
    public Bedrock? CountyBedrock(GridCoord countyCell)
    {
        var root = CountyRoot(countyCell);
        return IsOceanCell(root) ? null : BedrockOfCell(root);
    }
}
