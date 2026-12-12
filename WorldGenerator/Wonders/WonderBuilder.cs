using model;
using WorldGenerator.Basics;
using WorldGenerator.Resources;
using WorldGenerator.Stages;

namespace WorldGenerator.Wonders;

/// <summary>A wonder as it is placed, before the races of the kingdom are known: the type and the land hamlet.</summary>
/// <param name="Hamlet">The hamlet, as an index into the land hamlets of the kingdom, sorted by key.</param>
public sealed record WonderPlace(WonderType Type, int Hamlet);

/// <summary>
/// The wonder of a kingdom (map-generation.md section 20): whether the kingdom holds one, which
/// type and in which hamlet. A kingdom holds at most one. It is placed at the start of the
/// Planned stage, on the final biomes and the height map, before the races and the Prospects.
/// It reads the kingdom itself only, and of the land around it only what is Sited: the elevation
/// and the bedrock of the neighbouring counties. A wonder is told, not shaped: nothing an
/// earlier stage wrote is changed.
/// </summary>
internal static class WonderBuilder
{
    /// <summary>Hash purpose of the draws of a kingdom: whether it holds a wonder, and its type.</summary>
    public const uint KingdomPurpose = 0x10d1;
    /// <summary>Hash purpose of the offset of a type: which kingdoms it is allowed in.</summary>
    public const uint SpacingPurpose = 0x10d2;
    /// <summary>Hash purpose of the tie-break among the hamlets that fit a type.</summary>
    public const uint HamletPurpose = 0x10d3;
    /// <summary>Hash purpose of the draws for the variants of a wonder.</summary>
    public const uint VariantPurpose = 0x10d4;

    /// <summary>Two neighbours lie on opposite sides of a hamlet when the directions to them differ by more than 120°.</summary>
    private const double OppositeCos = -0.5;

    /// <summary>A land hamlet as the wonders read it.</summary>
    private sealed class Land
    {
        public required HamletFinal Final { get; init; }
        public HamletDetail Hamlet => Final.Hamlet;
        public double HeightM => Final.HeightM;
        /// <summary>The neighbouring land hamlets of the kingdom, as indexes.</summary>
        public required int[] Neighbours { get; init; }
        public required bool HasOceanNeighbour { get; init; }
        /// <summary>The hamlet touches the land of another kingdom: its height against that land is not known here.</summary>
        public required bool Border { get; init; }
        /// <summary>The land counties around the county of the hamlet.</summary>
        public required (Elevation Elevation, Bedrock? Bedrock)[] Beside { get; init; }
    }

    /// <summary>20.3 Whether a type is allowed in a kingdom: one kingdom of every square of <c>spacing</c> a side.</summary>
    public static bool Allowed(uint seed, WonderType type, GridCoord kingdom, int spacing)
    {
        if (spacing <= 1) return true;
        var a = (int)(Hashing.Hash4(seed, SpacingPurpose, type.Index, 0) % (uint)spacing);
        var b = (int)(Hashing.Hash4(seed, SpacingPurpose, type.Index, 1) % (uint)spacing);
        return Mod(kingdom.I + a, spacing) == 0 && Mod(kingdom.J + b, spacing) == 0;
    }

    /// <summary>20.3 The wonder of the kingdom as placed; null in a kingdom without one.</summary>
    public static WonderPlace? Place(World world, DetailWork detail, ElevationWork elevation)
    {
        var p = world.Parameters.Planning.Wonders;
        var seed = world.Foundation.Seed.Value;
        var kingdom = detail.Kingdom;

        // One generator per kingdom: the first number says whether, the second which type.
        var rng = new Sfc32(Hashing.Hash4(seed, KingdomPurpose, kingdom.I, kingdom.J));
        var (uChance, uType) = (rng.Next(), rng.Next());
        if (!(uChance < p.Chance)) return null;

        var land = LandOf(world, elevation);
        if (land.Length == 0) return null;

        // The types that are allowed here and fit at least one hamlet, in the order of the list.
        var candidates = new List<(WonderType Type, List<int> Hamlets)>();
        foreach (var type in WonderType.All)
        {
            if (!Allowed(seed, type, kingdom, p.TypeSpacing)) continue;
            var fits = new List<int>();
            for (var i = 0; i < land.Length; i++)
                if (Fits(type.Site, land, i)) fits.Add(i);
            if (fits.Count > 0) candidates.Add((type, fits));
        }
        if (candidates.Count == 0) return null;

        // The type, by the weight of its rarity.
        var total = candidates.Sum(c => (double)Math.Max(0, c.Type.Rarity.Weight));
        var chosen = candidates[^1];
        if (total > 0)
        {
            var target = uType * total;
            var sum = 0.0;
            foreach (var c in candidates)
            {
                var w = Math.Max(0, c.Type.Rarity.Weight);
                if (w <= 0) continue;
                sum += w;
                chosen = c;
                if (target < sum) break;
            }
        }

        // The hamlet: by the relief the type asks for, then by hash, then by key.
        var relief = ReliefOf(chosen.Type.Site);
        double Measure(int i) =>
            relief == WonderRelief.Highest ? land[i].HeightM
            : relief == WonderRelief.Steepest ? Drop(land, i)
            : 0;
        var hamlet = chosen.Hamlets
            .OrderByDescending(Measure)
            .ThenBy(i => Hashing.Hash4(seed, HamletPurpose, land[i].Hamlet.Root.I, land[i].Hamlet.Root.J))
            .ThenBy(i => land[i].Hamlet.Root.Key)
            .First();
        return new WonderPlace(chosen.Type, hamlet);
    }

    /// <summary>20.4 and 20.5 The wonder, complete: its variants, its resource and the race it favours.</summary>
    /// <param name="spot">Where in the hamlet the wonder stands.</param>
    /// <param name="favours">The race of the type is a race of the kingdom.</param>
    public static Wonder Make(World world, WonderPlace place, HamletFinal hamlet, WorldPoint spot, bool favours)
    {
        var p = world.Parameters.Planning.Wonders;
        var seed = world.Foundation.Seed.Value;
        var root = hamlet.Hamlet.Root;
        var type = place.Type;

        // One generator per wonder: one number per slot, in the order of the slots.
        var rng = new Sfc32(Hashing.Hash4(seed, VariantPurpose, root.I, root.J));
        var variants = type.Variants
            .Select(slot => new WonderVariant(slot.Name, slot.Options[Hashing.Between(0, slot.Options.Count - 1, rng.Next())]))
            .ToArray();

        var amount = Math.Clamp(p.ResourceAmount, 0, 1);
        WonderResource? resource =
            type.ArcaneVariant != null && ResourceRules.Power(hamlet.Hamlet.Supernatural) > 0
                ? new WonderResource(Resource.ArcaneMaterials, type.ArcaneVariant, amount)
            : type.Resource != null ? new WonderResource(type.Resource, type.ResourceVariant, amount)
            : null;

        return new Wonder
        {
            Hamlet = new HamletId(new HamletCellId(root)),
            County = new CountyId(new CountyCellId(hamlet.Hamlet.Shape.County)),
            Spot = spot,
            Type = type,
            Variants = Array.AsReadOnly(variants),
            Resource = resource,
            Race = favours ? type.Race : null,
        };
    }

    /// <summary>The relief a site asks for: its own, or that of its other site.</summary>
    private static WonderRelief ReliefOf(WonderSite site) =>
        site.Relief != WonderRelief.None ? site.Relief : site.Or?.Relief ?? WonderRelief.None;

    /// <summary>How far a hamlet stands over its lowest neighbour: a neighbouring ocean hamlet lies at 0.</summary>
    private static double Drop(Land[] land, int i)
    {
        var lowest = land[i].HasOceanNeighbour ? 0 : double.PositiveInfinity;
        foreach (var k in land[i].Neighbours) lowest = Math.Min(lowest, land[k].HeightM);
        return double.IsPositiveInfinity(lowest) ? 0 : land[i].HeightM - lowest;
    }

    /// <summary>20.2 Whether a hamlet fits a site, or the other site of it.</summary>
    private static bool Fits(WonderSite site, Land[] land, int i) =>
        FitsOne(site, land, i) || (site.Or != null && Fits(site.Or, land, i));

    private static bool FitsOne(WonderSite site, Land[] land, int i)
    {
        var at = land[i];
        var hamlet = at.Hamlet;
        var biome = at.Final.Biome;
        var water = hamlet.Water;

        if (site.Bedrocks.Count > 0 && !site.Bedrocks.Contains(hamlet.Bedrock!)) return false;
        if (hamlet.Bedrock != null && site.NotBedrocks.Contains(hamlet.Bedrock)) return false;
        if (site.Elevations.Count > 0 && !site.Elevations.Contains(hamlet.CountyElevation)) return false;
        if (site.Biomes.Count > 0 && !site.Biomes.Contains(biome.Biome)) return false;
        if (site.NotBiomes.Contains(biome.Biome)) return false;

        if (site.Coastal is { } coastal && coastal != hamlet.Shape.Coastal) return false;
        if (site.Harbour && !water.Harbour) return false;
        if (site.Lake && !water.HasLake) return false;
        if (site.RiverAtLeast > 0 && !(water.River >= site.RiverAtLeast)) return false;
        if (site.RiverBelow is { } below && !(water.River < below)) return false;
        if (site.NoRiver && water.River > 0) return false;
        if (site.MouthAtLeast > 0 && !(water.Mouth >= site.MouthAtLeast)) return false;

        var power = ResourceRules.Power(hamlet.Supernatural);
        if (site.FullPower && !(power >= 1)) return false;
        if (site.PowerAbove is { } above && !(power > above)) return false;
        if (site.ProsperityBelow is { } low && !(hamlet.Prosperity < low)) return false;
        if (site.ProsperityAbove is { } high && !(hamlet.Prosperity > high)) return false;

        if (site.BesideElevations.Count > 0 && !at.Beside.Any(c => site.BesideElevations.Contains(c.Elevation))) return false;
        if (site.NotBesideElevations.Count > 0 && at.Beside.Any(c => site.NotBesideElevations.Contains(c.Elevation))) return false;
        if (site.BesideBedrock != null && !at.Beside.Any(c => c.Bedrock == site.BesideBedrock)) return false;

        if (site.TropicalHighland && !(hamlet.SeaLevelTemperatureC >= 18 && biome.Belt == ThermalBelt.Temperate)) return false;

        // A wonder that reads the height stands clear of the land of another kingdom: the
        // heights across the border are not known here, and the border carries a ridge.
        if (site.Relief != WonderRelief.None && at.Border) return false;
        if (site.Relief == WonderRelief.Summit)
        {
            if (at.Neighbours.Length == 0) return false;
            foreach (var k in at.Neighbours)
                if (!(land[k].HeightM < at.HeightM)) return false;
        }
        if (site.Relief == WonderRelief.Pass && !IsPass(land, i)) return false;
        return true;
    }

    /// <summary>Two higher neighbours on opposite sides of the hamlet.</summary>
    private static bool IsPass(Land[] land, int i)
    {
        var at = land[i];
        var site = at.Hamlet.Shape.Site;
        var higher = new List<(double X, double Y)>();
        foreach (var k in at.Neighbours)
        {
            if (!(land[k].HeightM > at.HeightM)) continue;
            var other = land[k].Hamlet.Shape.Site;
            var (dx, dy) = (other.X - site.X, other.Y - site.Y);
            var d = Math.Sqrt(dx * dx + dy * dy);
            if (d > 0) higher.Add((dx / d, dy / d));
        }
        for (var a = 0; a < higher.Count; a++)
            for (var b = a + 1; b < higher.Count; b++)
                if (higher[a].X * higher[b].X + higher[a].Y * higher[b].Y < OppositeCos) return true;
        return false;
    }

    /// <summary>The land hamlets of the kingdom in their final form, sorted by key, with what lies around each.</summary>
    private static Land[] LandOf(World world, ElevationWork elevation)
    {
        var cells = world.Cells;
        var kingdom = elevation.Kingdom;
        var hamlets = elevation.Hamlets;
        var index = new Dictionary<long, int>();
        for (var i = 0; i < hamlets.Length; i++) index[hamlets[i].Hamlet.Root.Key] = i;

        // The land counties around each county of the kingdom, through the county cells that hold a hamlet of it.
        var countyCells = new Dictionary<long, HashSet<GridCoord>>();
        foreach (var h in hamlets)
        {
            if (!countyCells.TryGetValue(h.Hamlet.Shape.County.Key, out var set))
                countyCells[h.Hamlet.Shape.County.Key] = set = new HashSet<GridCoord>();
            set.Add(h.Hamlet.Shape.CountyCell);
        }
        var beside = new Dictionary<long, (Elevation, Bedrock?)[]>();
        foreach (var (county, members) in countyCells)
        {
            var around = new Dictionary<long, (Elevation, Bedrock?)>();
            foreach (var cell in members.OrderBy(c => c.Key))
                foreach (var nb in cells.Counties.Neighbours(cell))
                {
                    var root = cells.CountyRoot(nb);
                    if (root.Key == county || around.ContainsKey(root.Key) || cells.IsOceanCell(root)) continue;
                    around[root.Key] = (cells.CountyElevation(root), cells.CountyBedrock(root));
                }
            beside[county] = around.OrderBy(kv => kv.Key).Select(kv => kv.Value).ToArray();
        }

        var land = new Land[hamlets.Length];
        for (var i = 0; i < hamlets.Length; i++)
        {
            var shape = hamlets[i].Hamlet.Shape;
            var own = new List<int>();
            var ocean = false;
            var border = false;
            foreach (var nb in shape.Neighbours)
            {
                var info = cells.InfoOf(nb);
                if (info.Ocean) ocean = true;
                else if (info.Kingdom == kingdom && index.TryGetValue(nb.Key, out var k)) own.Add(k);
                else border = true;
            }
            land[i] = new Land
            {
                Final = hamlets[i],
                Neighbours = own.ToArray(),
                HasOceanNeighbour = ocean,
                Border = border,
                Beside = beside[shape.County.Key],
            };
        }
        return land;
    }

    private static int Mod(int value, int modulus) => ((value % modulus) + modulus) % modulus;
}
