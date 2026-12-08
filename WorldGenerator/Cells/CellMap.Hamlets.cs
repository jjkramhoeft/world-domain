using model;

namespace WorldGenerator.Cells;

/// <summary>A hamlet as the cell map knows it: its member cells and its neighbours.</summary>
public sealed class HamletShape
{
    /// <summary>The root cell: the identity of the hamlet.</summary>
    public required GridCoord Root { get; init; }
    /// <summary>The county cell that owns the root cell.</summary>
    public required GridCoord CountyCell { get; init; }
    /// <summary>The root cell of the hamlet's county.</summary>
    public required GridCoord County { get; init; }
    public required GridCoord Kingdom { get; init; }
    /// <summary>The site of the root cell: "the hamlet's site".</summary>
    public required WorldPoint Site { get; init; }
    /// <summary>The member hamlet cells, sorted by key.</summary>
    public required GridCoord[] Cells { get; init; }
    public required bool Ocean { get; init; }
    /// <summary>One of the member cells has a neighbour hamlet cell on the other side of the coast.</summary>
    public required bool Coastal { get; init; }
    /// <summary>The neighbouring hamlets (via the member cells' Gabriel neighbours), sorted by key.</summary>
    public required GridCoord[] Neighbours { get; init; }
}

/// <summary>The hamlets of one kingdom: the hamlets of the counties whose root cell the kingdom owns.</summary>
public sealed class KingdomHamlets
{
    private readonly Dictionary<long, HamletShape> _byRoot;

    public KingdomHamlets(GridCoord kingdom, HamletShape[] hamlets)
    {
        Kingdom = kingdom;
        Hamlets = hamlets;
        _byRoot = hamlets.ToDictionary(p => p.Root.Key);
    }

    public GridCoord Kingdom { get; }
    /// <summary>Sorted by key.</summary>
    public HamletShape[] Hamlets { get; }
    public HamletShape? Find(GridCoord root) => _byRoot.GetValueOrDefault(root.Key);
}

public sealed partial class CellMap
{
    private readonly Dictionary<long, KingdomHamlets> _kingdomHamlets = new();
    private readonly Dictionary<long, bool> _bay = new();

    /// <summary>The hamlets of a kingdom. They depend on the cell map only, not on any later layer.</summary>
    public KingdomHamlets HamletsOf(GridCoord kingdom)
    {
        if (_kingdomHamlets.TryGetValue(kingdom.Key, out var cached)) return cached;

        var members = new Dictionary<long, List<GridCoord>>();
        foreach (var countyCell in CountyCellsDrawnIn(kingdom))
            foreach (var pc in OwnedHamletCells(countyCell))
            {
                var root = HamletRoot(pc);
                if (!members.TryGetValue(root.Key, out var list))
                {
                    list = new List<GridCoord>();
                    members[root.Key] = list;
                }
                list.Add(pc);
            }

        var shapes = new List<HamletShape>(members.Count);
        foreach (var (rootKey, list) in members)
        {
            var root = GridCoord.FromKey(rootKey);
            var info = InfoOf(root);
            list.Sort();
            var coastal = false;
            var neighbours = new SortedSet<GridCoord>();
            foreach (var pc in list)
            {
                coastal |= IsCoastalHamletCell(pc);
                foreach (var nb in Hamlets.Neighbours(pc))
                {
                    var other = HamletRoot(nb);
                    if (other != root) neighbours.Add(other);
                }
            }
            shapes.Add(new HamletShape
            {
                Root = root,
                CountyCell = info.CountyCell,
                County = info.County,
                Kingdom = info.Kingdom,
                Site = Hamlets.Site(root),
                Cells = list.ToArray(),
                Ocean = info.Ocean,
                Coastal = coastal,
                Neighbours = neighbours.ToArray(),
            });
        }
        shapes.Sort((a, b) => a.Root.Key.CompareTo(b.Root.Key));
        cached = new KingdomHamlets(kingdom, shapes.ToArray());
        _kingdomHamlets[kingdom.Key] = cached;
        return cached;
    }

    /// <summary>The shape of any hamlet, by its root cell.</summary>
    public HamletShape HamletShapeOf(GridCoord hamletRoot)
    {
        var kingdom = InfoOf(hamletRoot).Kingdom;
        return HamletsOf(kingdom).Find(hamletRoot)
            ?? throw new InvalidOperationException($"Hamlet {hamletRoot} is not a hamlet root of kingdom {kingdom}.");
    }

    /// <summary>A bay: an ocean hamlet with at least 3 land neighbours and more land than ocean neighbours.</summary>
    public bool IsBay(GridCoord oceanHamletRoot)
    {
        if (_bay.TryGetValue(oceanHamletRoot.Key, out var bay)) return bay;
        var shape = HamletShapeOf(oceanHamletRoot);
        bay = false;
        if (shape.Ocean)
        {
            int land = 0, ocean = 0;
            foreach (var nb in shape.Neighbours)
                if (InfoOf(nb).Ocean) ocean++; else land++;
            bay = land >= 3 && land > ocean;
        }
        _bay[oceanHamletRoot.Key] = bay;
        return bay;
    }

    /// <summary>The land hamlet borders a bay.</summary>
    public bool HasHarbour(HamletShape landHamlet)
    {
        if (landHamlet.Ocean) return false;
        foreach (var nb in landHamlet.Neighbours)
            if (InfoOf(nb).Ocean && IsBay(nb)) return true;
        return false;
    }
}
