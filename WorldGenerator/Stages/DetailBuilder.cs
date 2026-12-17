using model;
using WorldGenerator.Biomes;
using WorldGenerator.Cells;
using WorldGenerator.Lakes;
using WorldGenerator.Resources;
using WorldGenerator.Rivers;

namespace WorldGenerator.Stages;

/// <summary>A hamlet of a Detailed kingdom with everything the later layers read from it.</summary>
public sealed class HamletDetail
{
    public required HamletShape Shape { get; init; }
    public GridCoord Root => Shape.Root;
    /// <summary>The elevation type of the hamlet's county; Ocean for an ocean hamlet.</summary>
    public required Elevation CountyElevation { get; init; }
    public required Bedrock? Bedrock { get; init; }
    /// <summary>The hamlet lies in a river-poor flat county.</summary>
    public required bool RiverPoor { get; init; }
    /// <summary>The Initial Temperature field at the hamlet's site.</summary>
    public required double SeaLevelTemperatureC { get; init; }
    /// <summary>The Precipitation field at the hamlet's site.</summary>
    public required double FieldPrecipitationMm { get; init; }
    /// <summary>The Prosperity field at the hamlet's site, rescaled to 0–1.</summary>
    public required double Prosperity { get; init; }
    /// <summary>The Supernatural field at the hamlet's site, 0–100.</summary>
    public required double Supernatural { get; init; }
    /// <summary>The estimated biome (typical height of the elevation type); null for an ocean hamlet.</summary>
    public BiomeRecord? Biome { get; init; }
    /// <summary>The biome computed without height cooling is hot or cold desert.</summary>
    public bool DesertAtSeaLevel { get; init; }
    public WaterSite Water { get; set; }
    /// <summary>The counting river nodes on the hamlet, in index order.</summary>
    public List<int> RiverNodes { get; } = new();
    /// <summary>The estimated resources.</summary>
    public HamletResources Resources { get; set; } = HamletResources.None;
    /// <summary>The kinds of flora of the estimated biome; of the sea for an ocean hamlet.</summary>
    public IReadOnlyList<Flora> Flora { get; set; } = [];
    /// <summary>The kinds of fauna of the estimated biome; of the sea for an ocean hamlet.</summary>
    public IReadOnlyList<Fauna> Fauna { get; set; } = [];

    /// <summary>A hamlet may not hold a lake if it is ocean, lies in a mountains county, is a desert at sea level or lies in a river-poor flat county.</summary>
    public bool MayHoldLake =>
        !Shape.Ocean && CountyElevation != Elevation.Mountains && !DesertAtSeaLevel && !RiverPoor;
}

/// <summary>The working data of a Detailed kingdom: what the Detailed stage adds, indexed for the later layers.</summary>
public sealed class DetailWork
{
    private readonly Dictionary<long, HamletDetail> _byRoot;

    public DetailWork(GridCoord kingdom, HamletDetail[] hamlets, RiverResult rivers, CellInfo[] nodeInfo, List<LakeShape> lakes)
    {
        Kingdom = kingdom;
        Hamlets = hamlets;
        Rivers = rivers;
        NodeInfo = nodeInfo;
        Lakes = lakes;
        _byRoot = hamlets.ToDictionary(p => p.Root.Key);
    }

    public GridCoord Kingdom { get; }
    /// <summary>All hamlets of the kingdom, land and ocean, sorted by key.</summary>
    public HamletDetail[] Hamlets { get; }
    public RiverResult Rivers { get; }
    /// <summary>The classification of every river node.</summary>
    public CellInfo[] NodeInfo { get; }
    public List<LakeShape> Lakes { get; }

    public HamletDetail? Find(GridCoord root) => _byRoot.GetValueOrDefault(root.Key);

    /// <summary>A river node that counts for the hamlets of this kingdom: not a root, not over the sea, on land of this kingdom.</summary>
    public bool Counts(int node)
    {
        var n = Rivers.Nodes[node];
        return !n.IsRoot && !n.Wet && NodeInfo[node].Kingdom == Kingdom;
    }

    public bool InLake(double x, double y)
    {
        foreach (var lake in Lakes)
            if (lake.Contains(x, y)) return true;
        return false;
    }

    /// <summary>
    /// Outlined → Detailed: gives the kingdom its rivers and lakes, and every county of it its
    /// hamlets with the estimated form of their biome, resources, flora and fauna.
    /// </summary>
    public void ApplyTo(Kingdom kingdom)
    {
        // The hamlets of each county, in the order of the hamlets of the kingdom: sorted by key.
        var hamlets = kingdom.Counties.ToDictionary(c => c.Id.Coord.Key, c => (County: c, Hamlets: new List<Hamlet>()));
        foreach (var p in Hamlets)
        {
            if (!hamlets.TryGetValue(p.Shape.County.Key, out var county))
                throw new InvalidOperationException($"Hamlet {p.Root} lies in county {p.Shape.County}, which is not a county of kingdom {kingdom.Id}.");
            county.Hamlets.Add(new Hamlet
            {
                Id = new HamletId(new HamletCellId(p.Root)),
                County = county.County.Id,
                Site = p.Shape.Site,
                Cells = Array.AsReadOnly(p.Shape.Cells.Select(c => new HamletCellId(c)).ToArray()),
                IsOcean = p.Shape.Ocean,
                IsCoastal = p.Shape.Coastal,
                // The model shares the climate, the resources and the lists of the working data.
                Estimated = new HamletForm(p.Biome, p.Resources, p.Flora, p.Fauna),
            });
        }
        foreach (var (county, list) in hamlets.Values) county.Hamlets = list.AsReadOnly();
        kingdom.Rivers = Rivers.Rivers;
        kingdom.Lakes = Array.AsReadOnly(Lakes.Select(l => l.ToDomain()).ToArray());
        kingdom.Stage = KingdomStage.Detailed;
    }
}

/// <summary>
/// The Detailed stage: hamlet mergers, rivers, lakes and the estimated biomes and resources,
/// with the flora and fauna of the estimated biomes (map-generation.md sections 6.3, 10, 11,
/// 13 and 14).
/// </summary>
internal static class DetailBuilder
{
    public static DetailWork Build(World world, GridCoord kingdom)
    {
        var cells = world.Cells;
        var p = world.Parameters;
        var seed = world.Foundation.Seed.Value;
        var biomes = world.BiomeRules;

        // Hamlets with their climate and estimated biome.
        var shapes = cells.HamletsOf(kingdom);
        var hamlets = new HamletDetail[shapes.Hamlets.Length];
        for (var i = 0; i < hamlets.Length; i++)
        {
            var shape = shapes.Hamlets[i];
            var t0 = world.Fields.InitialTemperature(shape.Site);
            var p0 = world.Fields.Precipitation(shape.Site);
            var prosperity = world.Fields.Sample01(FieldKind.Prosperity, shape.Site);
            var supernatural = world.Fields.Sample(FieldKind.Supernatural, shape.Site);
            if (shape.Ocean)
            {
                hamlets[i] = new HamletDetail
                {
                    Shape = shape,
                    CountyElevation = Elevation.Ocean,
                    Bedrock = null,
                    RiverPoor = false,
                    SeaLevelTemperatureC = t0,
                    FieldPrecipitationMm = p0,
                    Prosperity = prosperity,
                    Supernatural = supernatural,
                };
                continue;
            }

            var type = cells.CountyElevation(shape.County);
            var riverPoor = world.IsRiverPoorCounty(shape.County);
            var volcano = biomes.IsVolcano(seed, shape.Root, type);
            var seaLevel = biomes.Classify(t0, p0, 0, type, shape.Coastal, riverPoor, volcano);
            hamlets[i] = new HamletDetail
            {
                Shape = shape,
                CountyElevation = type,
                Bedrock = cells.CountyBedrock(shape.County),
                RiverPoor = riverPoor,
                SeaLevelTemperatureC = t0,
                FieldPrecipitationMm = p0,
                Prosperity = prosperity,
                Supernatural = supernatural,
                Biome = biomes.Classify(t0, p0, BiomeRules.TypicalHeightM(type), type, shape.Coastal, riverPoor, volcano),
                DesertAtSeaLevel = seaLevel.Biome.In(Biome.HotDesert, Biome.ColdDesert),
            };
        }
        var byRoot = hamlets.ToDictionary(x => x.Root.Key);

        // Rivers, then lakes on them.
        var rivers = RiverBuilder.Build(cells, kingdom, seed, p.Detail.Rivers, world.IsRiverPoorCounty);
        var nodes = rivers.Nodes;
        var nodeInfo = new CellInfo[nodes.Count];
        for (var k = 0; k < nodes.Count; k++) nodeInfo[k] = cells.CellAt(nodes[k].Position);

        var lakes = LakeBuilder.Build(cells, kingdom, seed, p.Detail.Lakes, nodes,
            root => byRoot.TryGetValue(root.Key, out var pd) && pd.MayHoldLake);

        var work = new DetailWork(kingdom, hamlets, rivers, nodeInfo, lakes);
        WaterSites(world, work);

        // Estimated resources, and the flora and fauna of the estimated biome.
        foreach (var hamlet in hamlets)
        {
            hamlet.Resources = ResourcesOf(world, hamlet, hamlet.Biome);
            hamlet.Flora = world.FloraFaunaRules.Flora(seed, hamlet.Root, hamlet.Biome?.Biome, hamlet.Supernatural);
            hamlet.Fauna = world.FloraFaunaRules.Fauna(seed, hamlet.Root, hamlet.Biome?.Biome, hamlet.Supernatural);
        }
        return work;
    }

    /// <summary>The resources of a hamlet for a biome record (estimated or final).</summary>
    public static HamletResources ResourcesOf(World world, HamletDetail hamlet, BiomeRecord? biome)
    {
        var seed = world.Foundation.Seed.Value;
        if (hamlet.Shape.Ocean)
            return ResourceRules.Ocean(new OceanResourceInput(
                seed, hamlet.Root, hamlet.Shape.Coastal, hamlet.SeaLevelTemperatureC, hamlet.Prosperity,
                world.Parameters.Detail.Resources));
        // The rock of a Volcano is volcanic, whatever the bedrock of its county (section 14.1).
        var bedrock = biome!.Biome == Biome.Volcano ? Bedrock.Volcanic : hamlet.Bedrock;
        return ResourceRules.Land(new LandResourceInput(
            seed, hamlet.Root, hamlet.Shape.County, biome, hamlet.CountyElevation, bedrock,
            hamlet.Shape.Coastal, hamlet.RiverPoor, hamlet.Water, hamlet.Prosperity, hamlet.Supernatural,
            world.Parameters.Detail.Resources));
    }

    /// <summary>The water site of every land hamlet (section 14.1).</summary>
    private static void WaterSites(World world, DetailWork work)
    {
        var cells = world.Cells;
        var nodes = work.Rivers.Nodes;
        var perHamlet = (double)Math.Max(1, world.Parameters.Detail.Rivers.AttractorsPerHamletCell);

        // What every node carries down: the land nodes at and upstream of it, and how many of
        // them lie in hills or mountains counties on gold-bearing bedrock and on granite.
        var land = new int[nodes.Count];
        var gold = new int[nodes.Count];
        var tin = new int[nodes.Count];
        for (var k = 0; k < nodes.Count; k++)
        {
            if (nodes[k].Wet) continue;
            land[k] = 1;
            var county = work.NodeInfo[k].County;
            if (!cells.CountyElevation(county).In(Elevation.Hills, Elevation.Mountains)) continue;
            var bedrock = cells.CountyBedrock(county);
            if (bedrock.In(Bedrock.FoldBelt, Bedrock.Volcanic, Bedrock.Shield)) gold[k] = 1;
            else if (bedrock == Bedrock.Granite) tin[k] = 1;
        }
        for (var k = nodes.Count - 1; k >= 0; k--)
        {
            var parent = nodes[k].Parent;
            if (parent < 0) continue;
            land[parent] += land[k];
            gold[parent] += gold[k];
            tin[parent] += tin[k];
        }

        for (var k = 0; k < nodes.Count; k++)
            if (work.Counts(k) && work.Find(work.NodeInfo[k].Hamlet) is { } hamlet)
                hamlet.RiverNodes.Add(k);

        foreach (var hamlet in work.Hamlets)
        {
            if (hamlet.Shape.Ocean) continue;
            int largest = -1, river = 0, mouth = 0;
            foreach (var k in hamlet.RiverNodes)
            {
                var n = nodes[k];
                if (n.Flow > river)
                {
                    river = n.Flow;
                    largest = k;
                }
                var parent = nodes[n.Parent];
                if ((parent.IsRoot || parent.Wet) && n.Flow > mouth) mouth = n.Flow;
            }
            var lakeArea = 0.0;
            foreach (var lake in work.Lakes)
                if (lake.Hamlet == hamlet.Root && lake.AreaM2 > lakeArea) lakeArea = lake.AreaM2;

            hamlet.Water = new WaterSite(
                river / perHamlet,
                mouth / perHamlet,
                lakeArea,
                cells.HasHarbour(hamlet.Shape),
                largest >= 0 && land[largest] > 0 ? (double)gold[largest] / land[largest] : 0,
                largest >= 0 && land[largest] > 0 ? (double)tin[largest] / land[largest] : 0);
        }
    }
}
