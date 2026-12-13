using model;
using WorldGenerator.Basics;

namespace WorldGenerator.Biomes;

/// <summary>The moisture classes of the biome table, by aridity m = P / P_th.</summary>
public enum MoistureClass
{
    /// <summary>m &lt; 0.5.</summary>
    Desert,
    /// <summary>0.5 ≤ m &lt; 1.</summary>
    Steppe,
    /// <summary>1 ≤ m &lt; 2.</summary>
    SubHumid,
    /// <summary>2 ≤ m &lt; wet bound.</summary>
    Humid,
    /// <summary>m ≥ wet bound (6 temperate, 4 tropical).</summary>
    Wet,
}

/// <summary>Biomes (map-generation.md section 13): one biome per land hamlet from temperature and aridity.</summary>
public sealed class BiomeRules
{
    private readonly MonotoneSpline _cooling;
    private readonly BiomeParameters _p;

    public BiomeRules(BiomeParameters parameters)
    {
        _p = parameters;
        _cooling = new MonotoneSpline(
            parameters.Cooling.Select(c => (c.HeightM, c.CoolingC)),
            extendLastSlope: true);
    }

    /// <summary>The typical height per elevation type, used by the layers that must not depend on the height map.</summary>
    public static double TypicalHeightM(Elevation type) =>
        type == Elevation.FlatLand ? 70
        : type == Elevation.Lowland ? 140
        : type == Elevation.Hills ? 270
        : type == Elevation.Mountains ? 470
        : 0;

    /// <summary>The cooling in °C at a height: constant below the first point, along the last segment's slope above the last.</summary>
    public double Cooling(double heightM) => _cooling.Evaluate(Math.Max(0, heightM));

    /// <summary>Precipitation relative to Köppen's dryness threshold, which grows with temperature.</summary>
    public static double Aridity(double temperatureC, double precipitationMm) =>
        precipitationMm / Math.Max(40, 20 * temperatureC + 140);

    public static ThermalBelt BeltOf(double temperatureC) => temperatureC switch
    {
        < -10 => ThermalBelt.Polar,
        < -3 => ThermalBelt.Subpolar,
        < 3 => ThermalBelt.Boreal,
        < 18 => ThermalBelt.Temperate,
        _ => ThermalBelt.Tropical,
    };

    public static MoistureClass MoistureOf(ThermalBelt belt, double aridity)
    {
        if (aridity < 0.5) return MoistureClass.Desert;
        if (aridity < 1) return MoistureClass.Steppe;
        if (aridity < 2) return MoistureClass.SubHumid;
        var wetBound = belt == ThermalBelt.Tropical ? 4 : 6;
        return aridity < wetBound ? MoistureClass.Humid : MoistureClass.Wet;
    }

    /// <summary>The purpose of the Volcano draw of a hamlet (section 13.2).</summary>
    public const uint VolcanoPurpose = 0xb101;

    /// <summary>
    /// Whether a hamlet is a Volcano: a hamlet of a mountains county, by a chance drawn for its root
    /// cell. The draw reads neither the climate nor the height, so the estimated and the final
    /// biome agree on it.
    /// </summary>
    public bool IsVolcano(uint seed, GridCoord root, Elevation countyElevation) =>
        countyElevation == Elevation.Mountains
        && Hashing.Unit(seed, VolcanoPurpose, root.I, root.J) < _p.VolcanoChance;

    /// <summary>
    /// The biome of a land hamlet.
    /// </summary>
    /// <param name="seaLevelTemperatureC">The Initial Temperature field at the hamlet's site.</param>
    /// <param name="fieldPrecipitationMm">The Precipitation field at the hamlet's site.</param>
    /// <param name="heightM">The mean height of the hamlet's land, or the typical height of its elevation type.</param>
    /// <param name="countyElevation">The elevation type of the hamlet's county.</param>
    /// <param name="coastal">One of the hamlet's cells has an ocean hamlet cell as neighbour.</param>
    /// <param name="riverPoor">The hamlet lies in a river-poor flat county.</param>
    /// <param name="volcano">The Volcano draw of the hamlet came out (<see cref="IsVolcano"/>).</param>
    public BiomeRecord Classify(
        double seaLevelTemperatureC,
        double fieldPrecipitationMm,
        double heightM,
        Elevation countyElevation,
        bool coastal,
        bool riverPoor,
        bool volcano = false)
    {
        var t = seaLevelTemperatureC - Cooling(heightM);
        var p = riverPoor ? fieldPrecipitationMm * _p.RiverPoorPrecipitationFactor : fieldPrecipitationMm;
        var m = Aridity(t, p);
        var belt = BeltOf(t);
        var biome = Table(belt, MoistureOf(belt, m), t);

        // Mangrove overrides the table on warm, wet and low coasts.
        if (coastal
            && countyElevation.In(Elevation.FlatLand, Elevation.Lowland)
            && t >= _p.MangroveMinTemperatureC
            && m >= _p.MangroveMinAridity)
            biome = Biome.Mangrove;

        // Volcano overrides the table on rare hamlets of the mountains, whatever the climate.
        if (volcano && countyElevation == Elevation.Mountains) biome = Biome.Volcano;

        return new BiomeRecord(biome, belt, t, seaLevelTemperatureC, p, m);
    }

    private static Biome Table(ThermalBelt belt, MoistureClass moisture, double t)
    {
        if (belt == ThermalBelt.Polar) return Biome.IceAndSnow;
        if (belt == ThermalBelt.Subpolar) return Biome.Tundra;
        if (belt == ThermalBelt.Boreal)
            return moisture switch
            {
                MoistureClass.Desert => Biome.ColdDesert,
                MoistureClass.Steppe or MoistureClass.SubHumid => Biome.ColdSteppe,
                _ => Biome.BorealForest,
            };
        if (belt == ThermalBelt.Temperate)
            return moisture switch
            {
                MoistureClass.Desert => Biome.ColdDesert,
                MoistureClass.Steppe => Biome.TemperateGrassland,
                MoistureClass.SubHumid => Biome.WoodlandAndShrubland,
                MoistureClass.Humid => t < 10 ? Biome.TemperateMixedForest : Biome.TemperateBroadleafForest,
                _ => Biome.TemperateRainForest,
            };
        return moisture switch
        {
            MoistureClass.Desert => Biome.HotDesert,
            MoistureClass.Steppe => Biome.ThornScrub,
            MoistureClass.SubHumid => Biome.Savanna,
            MoistureClass.Humid => Biome.TropicalDryForest,
            _ => Biome.TropicalRainForest,
        };
    }

    /// <summary>The map color of a biome (section 13.3).</summary>
    public static (byte R, byte G, byte B) Color(Biome biome) =>
        Colors.TryGetValue(biome, out var color) ? color : ((byte)38, (byte)84, (byte)132);

    private static readonly Dictionary<Biome, (byte R, byte G, byte B)> Colors = new()
    {
        [Biome.IceAndSnow] = (242, 246, 250),
        [Biome.Tundra] = (168, 160, 208),
        [Biome.ColdSteppe] = (176, 170, 130),
        [Biome.BorealForest] = (20, 88, 80),
        [Biome.ColdDesert] = (216, 184, 184),
        [Biome.TemperateGrassland] = (184, 222, 84),
        [Biome.WoodlandAndShrubland] = (150, 104, 70),
        [Biome.TemperateMixedForest] = (76, 148, 84),
        [Biome.TemperateBroadleafForest] = (96, 190, 56),
        [Biome.TemperateRainForest] = (0, 176, 170),
        [Biome.HotDesert] = (255, 234, 150),
        [Biome.ThornScrub] = (214, 112, 48),
        [Biome.Savanna] = (240, 176, 40),
        [Biome.TropicalDryForest] = (136, 136, 24),
        [Biome.TropicalRainForest] = (0, 92, 36),
        [Biome.Mangrove] = (168, 70, 150),
        [Biome.Volcano] = (196, 30, 30),
    };

    /// <summary>
    /// The atlas color of a biome (section 13.3): a muted, earthy palette for a map to be read as a land, not to
    /// count biomes on. Forests are dark greens from blue-green in the cold to yellow-green in the warm, open land
    /// is straw and olive, dry land sand and ochre.
    /// </summary>
    public static (byte R, byte G, byte B) AtlasColor(Biome biome) =>
        AtlasColors.TryGetValue(biome, out var color) ? color : ((byte)132, (byte)162, (byte)172);

    private static readonly Dictionary<Biome, (byte R, byte G, byte B)> AtlasColors = new()
    {
        [Biome.IceAndSnow] = (238, 239, 234),
        [Biome.Tundra] = (184, 182, 160),
        [Biome.ColdSteppe] = (194, 186, 146),
        [Biome.BorealForest] = (80, 102, 84),
        [Biome.ColdDesert] = (202, 190, 164),
        [Biome.TemperateGrassland] = (178, 182, 118),
        [Biome.WoodlandAndShrubland] = (150, 152, 102),
        [Biome.TemperateMixedForest] = (104, 126, 84),
        [Biome.TemperateBroadleafForest] = (118, 142, 82),
        [Biome.TemperateRainForest] = (76, 110, 90),
        [Biome.HotDesert] = (228, 208, 162),
        [Biome.ThornScrub] = (196, 172, 118),
        [Biome.Savanna] = (204, 186, 114),
        [Biome.TropicalDryForest] = (140, 144, 86),
        [Biome.TropicalRainForest] = (66, 104, 66),
        [Biome.Mangrove] = (100, 118, 98),
        [Biome.Volcano] = (96, 80, 74),
    };
}
