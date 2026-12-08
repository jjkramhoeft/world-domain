using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace model;

// Every parameter carries a [Description]: what it does, its unit and the section of
// docs/map-generation.md it belongs to. docs/parameter-set.schema.json is generated from these
// (ParameterSetSchema), so a description is written once, here.

/// <summary>
/// The set of all map and world parameters, grouped by kingdom generation stage. Referenced by
/// a foundation. The defaults are the same as
/// docs/default-parameter-set.json and the text of docs/map-generation.md. The races, the
/// bedrocks and the other lists the generation works with are not in it: they are the
/// reference types of model/static, which are defined in code.
/// </summary>
/// <remarks>
/// It holds the stages the generator has so far: Sited to Elevated. The parameters of the
/// Prospects, the potential population, the factions and the settlements come with their stages.
/// </remarks>
[Description("The set of all map and world parameters of a foundation, grouped by kingdom generation stage. A parameter that is left out keeps its default. Section numbers refer to docs/map-generation.md.")]
public sealed record ParameterSet
{
    [Description("Sited stage: the three levels of cells, the ocean seeds and the elevation types (§3, §4, §5.1, §8).")]
    public SitingParameters Siting { get; init; } = new();

    [Description("Outlined stage: ocean links, ocean expansion and county mergers (§5.2, §5.3, §6.1).")]
    public OutlineParameters Outline { get; init; } = new();

    [Description("Detailed stage: hamlet mergers, rivers and lakes (§6.3, §10, §11).")]
    public DetailParameters Detail { get; init; } = new();

    [Description("Elevated stage: the height map and the biomes (§12, §13).")]
    public ElevationParameters Elevation { get; init; } = new();

    [Description("The four Fields: noise maps that drive climate, biomes and resources. They have no stage (§9).")]
    public FieldsParameters Fields { get; init; } = new();

    public static ParameterSet Default => new();

    internal static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        IndentSize = 2,
        NewLine = "\n",
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        // Write ', & and § as they are: the descriptions and the lore are read and written by people.
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() },
    };

    public string ToJson() => JsonSerializer.Serialize(this, JsonOptions);

    public static ParameterSet FromJson(string json) =>
        JsonSerializer.Deserialize<ParameterSet>(json, JsonOptions)
        ?? throw new JsonException("The parameter set json is empty.");

    /// <summary>Writes the set to a file that points at its schema, so an editor shows help for it.</summary>
    public void Save(string path) =>
        File.WriteAllText(path, "{\n  \"$schema\": \"./" + ParameterSetSchema.FileName + "\"," + ToJson()[1..] + "\n");

    public static ParameterSet Load(string path) => FromJson(File.ReadAllText(path));
}

/// <summary>One value per land elevation.</summary>
public sealed record PerElevation<T>(
    [property: Description("Value for Flat Land counties.")] T FlatLand,
    [property: Description("Value for Lowland counties.")] T Lowland,
    [property: Description("Value for Hills counties.")] T Hills,
    [property: Description("Value for Mountains counties.")] T Mountains)
{
    public T this[Elevation elevation] =>
        elevation == Elevation.FlatLand ? FlatLand
        : elevation == Elevation.Lowland ? Lowland
        : elevation == Elevation.Hills ? Hills
        : elevation == Elevation.Mountains ? Mountains
        : throw new ArgumentOutOfRangeException(nameof(elevation), elevation, "Only land elevations carry a value.");
}

/// <summary>Parameters of the Sited stage (map-generation.md sections 3, 4, 5.1 and 8).</summary>
public sealed record SitingParameters
{
    [Description("Grid spacing of the kingdom level in km: the size of a kingdom (§4).")]
    public double KingdomGridSizeKm { get; init; } = 128;

    [Description("How far a kingdom site may lie from the centre of its grid square: 0 gives a square grid, 1 lets the site be anywhere in its square (§3.1).")]
    [Range(0, 1)]
    public double KingdomJitter { get; init; } = 1;

    [Description("Grid spacing of the county level in km. The sizes are kept nested: it is clamped to between 1/16 and 1/1.5 of the kingdom size (§4).")]
    public double CountyGridSizeKm { get; init; } = 32;

    [Description("How far a county site may lie from the centre of its grid square: 0 gives a square grid, 1 lets the site be anywhere in its square (§3.1).")]
    [Range(0, 1)]
    public double CountyJitter { get; init; } = 1;

    [Description("Border warp of the county level, in cell sizes. 0 leaves the borders of county cells unwarped. It affects which county cell owns a hamlet cell (§3.2, §4).")]
    [Range(0, double.PositiveInfinity)]
    public double CountyWarp { get; init; } = 0;

    [Description("Warp noise cycles per county cell. Only used when CountyWarp is above 0 (§3.2).")]
    public double CountyWarpFrequency { get; init; } = 0.6;

    [Description("Grid spacing of the hamlet level in km. It is clamped to between 1/16 and 1/1.5 of the county size (§4).")]
    public double HamletGridSizeKm { get; init; } = 8;

    [Description("How far a hamlet site may lie from the centre of its grid square: 0 gives a square grid, 1 lets the site be anywhere in its square (§3.1).")]
    [Range(0, 1)]
    public double HamletJitter { get; init; } = 1;

    [Description("Border warp of the hamlet level, in cell sizes. Coastlines and county and kingdom borders run along hamlet borders, so this gives all of them their wavy shape. 0 gives straight borders (§3.2, §4).")]
    [Range(0, double.PositiveInfinity)]
    public double HamletWarp { get; init; } = 0.26;

    [Description("Warp noise cycles per hamlet cell: lower gives broader waves in the borders (§3.2).")]
    public double HamletWarpFrequency { get; init; } = 0.33;

    [Description("Classify a point through its hamlet only (point → hamlet → county → kingdom), so county borders, kingdom borders and coastlines all run along hamlet borders. Only true is supported: every later layer assumes nesting (§4).")]
    public bool NestLevels { get; init; } = true;

    [Description("How many of the county cells it owns each kingdom chooses as ocean seeds: a count drawn evenly from Min to Max. More seeds give more sea (§5.1).")]
    public IntRange OceanSeedsPerKingdom { get; init; } = new(0, 2);

    [Description("Relative weights of the four land elevation types, drawn per county cell. Whole numbers; with the defaults 5 of 13 county cells are Flat Land (§8).")]
    public PerElevation<int> ElevationWeights { get; init; } = new(5, 6, 1, 1);
}

public enum OceanExpansionFrom
{
    /// <summary>Pass 1 expands from every county cell on a link.</summary>
    Linked,
    /// <summary>Pass 1 expands from every ocean county cell, lone ocean seeds too.</summary>
    All,
}

/// <summary>Parameters of the Outlined stage (sections 5.2, 5.3 and 6.1).</summary>
public sealed record OutlineParameters
{
    [Description("Chance that an ocean seed makes one link, to its nearest other ocean seed. Tested when the seed does not make two links. Every county cell under a link becomes ocean (§5.2).")]
    [Range(0, 1)]
    public double OceanLinkChance { get; init; } = 0.4;

    [Description("Chance that an ocean seed makes two links, to its two nearest other ocean seeds. Tested first (§5.2).")]
    [Range(0, 1)]
    public double OceanDoubleLinkChance { get; init; } = 0.05;

    [Description("How many kingdoms away an ocean seed looks for seeds to link to: 2 is a 5 × 5 block of kingdoms. A kingdom can be Outlined when all kingdoms within this range + 5 rings are Sited, so a larger range makes every lookup reach further (§5.2).")]
    [Range(0, int.MaxValue)]
    public int OceanLinkRangeKingdoms { get; init; } = 2;

    [Description("Which ocean county cells expand in the first pass. Linked: every county cell on a link, so a lone ocean seed stays a sea of one county cell. All: every ocean county cell, lone seeds too (§5.3).")]
    public OceanExpansionFrom OceanExpansionFrom { get; init; } = OceanExpansionFrom.Linked;

    [Description("Number of ocean expansion passes. Each pass after the first expands from the county cells the previous pass converted. More passes give more sea; 0 turns expansion off (§5.3).")]
    [Range(0, int.MaxValue)]
    public int OceanExpansionPasses { get; init; } = 1;

    [Description("Relative weights for an expanding county cell converting 0, 1, 2 or 3 of its nearest land neighbours to ocean: four numbers in that order. A negative weight counts as 0 (§5.3).")]
    public IReadOnlyList<double> OceanExpansionWeights { get; init; } = [23, 33, 33, 10];

    [Description("How many of the county cells it owns each kingdom chooses to merge into their nearest neighbour: a count drawn evenly from Min to Max. A merger that finds no neighbour on its side of the coast still counts (§6.1).")]
    public IntRange CountyMergersPerKingdom { get; init; } = new(2, 4);

    [Description("Let a county cell merge into its nearest neighbour even when one is land and the other ocean. Off by default: only land-land and ocean-ocean mergers are allowed (§6.1).")]
    public bool MergeAcrossCoast { get; init; } = false;
}

/// <summary>Parameters of the Detailed stage (sections 6.3, 10 and 11).</summary>
public sealed record DetailParameters
{
    [Description("How many of the hamlet cells it owns each county cell chooses to merge into their nearest neighbour hamlet cell in the same county: a count drawn evenly from Min to Max (§6.3).")]
    public IntRange HamletMergersPerCountyCell { get; init; } = new(2, 4);

    [Description("Rivers: grown per kingdom with space colonization, from the sea into the land (§10).")]
    public RiverParameters Rivers { get; init; } = new();

    [Description("Lakes: placed per kingdom on the rivers (§11).")]
    public LakeParameters Lakes { get; init; } = new();
}

/// <summary>The weight of one pull of an attractor at distance d, relative to the influence radius.</summary>
public enum PullPower
{
    /// <summary>Every pull has equal weight.</summary>
    Normal,
    /// <summary>(d / influence)².</summary>
    Squared,
    /// <summary>√(d / influence).</summary>
    Root,
}

public sealed record RiverParameters
{
    [Description("Attraction points scattered in every eligible hamlet cell. More give denser rivers. River sizes are flows divided by this number, so they read as hamlets drained (§10.1).")]
    [Range(1, int.MaxValue)]
    public int AttractorsPerHamletCell { get; init; } = 10;

    [Description("Length of one growth step, which is one river segment, in km (§10).")]
    public double StepKm { get; init; } = 1;

    [Description("An attractor pulls its nearest river node only within this radius, in km. Raised to at least 1.5 × the step. A large radius gives fewer, straighter rivers; a small one many independent branches (§10, §18.2).")]
    public double InfluenceKm { get; init; } = 47.8;

    [Description("An attractor is reached once a river node is this close, in km. Raised to at least 1.05 × the step (§10).")]
    public double KillKm { get; init; } = 5;

    [Description("Weight of a random unit vector added to the direction of every growth step. 0 gives straight runs towards the attractors (§10.3).")]
    [Range(0, double.PositiveInfinity)]
    public double RandomMotion { get; init; } = 0.4;

    [Description("How much of a step's random vector is inherited from the parent node, 0 to 1. Higher makes bends persist over several steps instead of wiggling (§10.3).")]
    [Range(0, 1)]
    public double Wander { get; init; } = 0.23;

    [Description("A river node is only pulled by attractors within ± half this angle of its heading, in degrees. It stops branches hooking back; 360 lets nodes see all round (§10.3).")]
    [Range(0, 360)]
    public double PerceptionConeDegrees { get; init; } = 120;

    [Description("A node that already has a child only sprouts a side branch if its own pulls are at least this share of the pulls on the stem beyond it. Higher removes more short side twigs; 0 turns it off (§10.5).")]
    [Range(0, double.PositiveInfinity)]
    public double MainStemDominance { get; init; } = 0.24;

    [Description("Weight of one pull by its distance d relative to the influence radius. Normal: every pull has equal weight. Squared: (d / influence)², far attractors pull harder. Root: √(d / influence) (§10.3).")]
    public PullPower PullPower { get; init; } = PullPower.Normal;

    [Description("Weight of the node's current heading in the direction of its next step. 0 is no inertia; higher gives straighter rivers (§10.3).")]
    public double Inertia { get; init; } = 0;

    [Description("Put no attractors in coastal hamlet cells. It keeps river mouths apart and gives the rivers a clear run from the coast into the interior (§10.1).")]
    public bool SkipCoastalHamletCells { get; init; } = true;

    [Description("A flat county whose site gets less precipitation than this, in mm/yr, is river-poor: its hamlet cells get 0 or 1 attractor instead of the full number, it is drier for the biomes and it holds no lakes. Higher makes more of the flat counties dry plains (§10.1).")]
    public double RiverPoorPrecipitationCutoffMm { get; init; } = 1470;
}

public sealed record LakeParameters
{
    [Description("Chance that a hamlet cell with a suitable river node gets a lake (§11).")]
    [Range(0, 1)]
    public double Frequency { get; init; } = 0.06;

    [Description("Smallest lake in km, measured as the diameter of a circle of equal area (§11).")]
    public double MinSizeKm { get; init; } = 1.5;

    [Description("Largest lake in km, measured as the diameter of a circle of equal area. Sizes are skewed towards small lakes (§11).")]
    public double MaxSizeKm { get; init; } = 5;
}

/// <summary>Parameters of the Elevated stage (sections 12 and 13).</summary>
public sealed record ElevationParameters
{
    [Description("The height map: a raster per kingdom, fitted to the rivers and the coast (§12).")]
    public HeightMapParameters HeightMap { get; init; } = new();

    [Description("Biomes: one per land hamlet, from temperature and aridity, and the flora and fauna of a hamlet (§13).")]
    public BiomeParameters Biomes { get; init; } = new();
}

public sealed record HeightMapParameters
{
    [Description("Raster cell size in metres (§12.1).")]
    public double ResolutionM { get; init; } = 1000;

    [Description("River gradient at a flow of 1, in m/m. Higher gives steeper rivers, and with them higher land, since the land rises from the river beds (§12.2).")]
    public double ChannelSlope { get; init; } = 0.01;

    [Description("Rivers flatten downstream as flow to the power −concavity: higher gives flatter large rivers. The default is 7/16; multiples of 1/16 are computed exactly (§12.2).")]
    public double Concavity { get; init; } = 0.4375;

    [Description("Scales the hillslope of every elevation type (§12).")]
    public double HillslopeMultiplier { get; init; } = 1;

    [Description("How strongly counties with a river gradient factor below 1 (flat counties by default) are levelled towards the height of their lowest river entry, so they read as a plain at roughly one level. 0 turns levelling off (§12.2).")]
    public double LevelFlatCounties { get; init; } = 1;

    [Description("Strength of the kingdom-scale relief field, which makes groups of neighbouring counties rugged or gentle together. 0 turns it off (§12.1).")]
    public double MountainBelts { get; init; } = 0.5;

    [Description("Ridge height along kingdom borders, in metres. Kingdom borders are watersheds (§12.5).")]
    public double KingdomRidgeM { get; init; } = 80;

    [Description("Ridge height between two river systems, in metres (§12.5).")]
    public double BasinDivideM { get; init; } = 30;

    [Description("Multiplier on the surface detail noise. 0 gives a smooth surface (§12.5).")]
    public double DetailNoise { get; init; } = 1;

    [Description("How deep rivers are cut below their bed profile, in metres (§12.6).")]
    public double ChannelDepthM { get; init; } = 3;

    [Description("Sea depth 40 km or more from the coast, in metres (§12.5).")]
    public double SeaDepthM { get; init; } = 300;

    [Description("How steeply the land rises away from rivers and the coast, in m/m, per elevation type. This is what makes the land between the rivers a plain or a range (§12).")]
    public PerElevation<double> Hillslope { get; init; } = new(0.006, 0.06, 0.15, 0.277);

    [Description("Multiplier on the river gradient, per elevation type. A type with a factor below 1 is levelled, see LevelFlatCounties (§12.2).")]
    public PerElevation<double> RiverGradientFactor { get; init; } = new(0.7, 1, 1.8, 3);

    [Description("Floodplain half-width as a function of the river bed height (§12).")]
    public FloodplainParameters Floodplain { get; init; } = new();
}

[Description("One control point: the floodplain half-width at a river bed height.")]
public sealed record FloodplainPoint(
    [property: Description("River bed height in metres.")] double BedHeightM,
    [property: Description("Floodplain half-width in metres at that bed height.")] double HalfWidthM);

public sealed record FloodplainParameters
{
    [Description("Control points of a monotone spline from river bed height to floodplain half-width. The half-width is constant beyond the end points and never less than 0.75 × the raster cell size (§12).")]
    public IReadOnlyList<FloodplainPoint> Points { get; init; } =
    [
        new(0, 400),
        new(100, 200),
        new(400, 90),
        new(1000, 30),
    ];

    [Description("When on, the points give the half-width at a flow of 100 and other flows get × √(flow / 100), so big rivers get wide floodplains (§12).")]
    public bool ScaleWithRiverSize { get; init; } = true;
}

[Description("One control point: the cooling at a height.")]
public sealed record CoolingPoint(
    [property: Description("Height in metres.")] double HeightM,
    [property: Description("Cooling in °C at that height.")] double CoolingC);

public sealed record BiomeParameters
{
    [Description("Control points of a monotone spline from height to the cooling of the Initial Temperature. Constant below the first point; above the last it continues along the last segment's slope. The defaults are much steeper than the real atmosphere, so land below 1000 m still gets cold highlands (§13.1).")]
    public IReadOnlyList<CoolingPoint> Cooling { get; init; } =
    [
        new(0, 0),
        new(200, 1),
        new(400, 5),
        new(900, 11),
        new(1250, 20),
    ];

    [Description("The precipitation of a hamlet in a river-poor flat county is multiplied by this for the biomes. Lower makes the dry plains drier (§13.1).")]
    [Range(0, double.PositiveInfinity)]
    public double RiverPoorPrecipitationFactor { get; init; } = 0.2;

    [Description("A coastal hamlet in a flat or lowland county becomes Mangrove when it is at least this warm, in °C, and at least as wet as MangroveMinAridity (§13.2).")]
    public double MangroveMinTemperatureC { get; init; } = 20;

    [Description("The smallest aridity (precipitation ÷ the dryness threshold of the temperature) at which a warm low coast becomes Mangrove. Below 0.5 is desert, 0.5 to 1 steppe, above 1 humid (§13.2).")]
    public double MangroveMinAridity { get; init; } = 0.5;

    [Description("The chance that a hamlet in a mountains county is a Volcano, whatever its climate. 0 gives no volcanoes. The default gives about one Volcano in nine kingdoms (§13.2).")]
    [Range(0, 1)]
    public double VolcanoChance { get; init; } = 0.0067;

    [Description("How many kinds of flora a hamlet gets: a count drawn evenly from Min to Max. A hamlet gets fewer when fewer kinds fit it (§13.4).")]
    public IntRange FloraPerHamlet { get; init; } = new(3, 6);

    [Description("How many kinds of fauna a hamlet gets: a count drawn evenly from Min to Max. A hamlet gets fewer when fewer kinds fit it (§13.4).")]
    public IntRange FaunaPerHamlet { get; init; } = new(3, 6);
}

/// <summary>The four Fields. They have no generation stage.</summary>
public sealed record FieldsParameters
{
    [Description("Precipitation in mm/yr, on a logarithmic scale. Its Distribution spreads the moisture classes of the biomes evenly: the points lie near the bounds between desert, steppe, sub-humid, humid and wet. Warped into belts. Feeds the biomes and thins the rivers of dry flat counties (§9, §13.2).")]
    public FieldParameters Precipitation { get; init; } = new(80, 2, 2.2, 0.55, 100, 12000, 200, 500)
    {
        Distribution = [new(0.05, 150), new(0.12, 350), new(0.43, 700), new(0.66, 1400), new(0.88, 2800)],
    };

    [Description("Initial Temperature in °C at sea level, on a linear scale, warped into belts. It is cooled by the height of the hamlet for the biomes. Its Distribution has one point at each bound between two thermal belts, so the shares are the shares of the belts at sea level (§9, §13.1, §13.2).")]
    public FieldParameters InitialTemperature { get; init; } = new(110, 2, 2, 0.5, -16, 30, 300, 800)
    {
        Distribution = [new(0.055, -10), new(0.09, -3), new(0.21, 3), new(0.59, 18)],
    };

    [Description("Prosperity index, on a linear scale. Feeds the resources: it boosts the valuable ones (§9).")]
    public FieldParameters Prosperity { get; init; } = new(200, 3, 2, 0.5, 1, 100);

    [Description("Supernatural index, on a linear scale. Its Distribution keeps the supernatural rare: most of the map is low and 1 % lies above 80. It feeds the arcane materials of the resources, which lie only where it is above 60 (§14.1).")]
    public FieldParameters Supernatural { get; init; } = new(10, 3, 2, 0.5, 0, 100)
    {
        Distribution = [new(0.4, 20), new(0.7, 40), new(0.9, 60), new(0.99, 80)],
    };

    public FieldParameters this[FieldKind kind] => kind switch
    {
        FieldKind.Precipitation => Precipitation,
        FieldKind.InitialTemperature => InitialTemperature,
        FieldKind.Prosperity => Prosperity,
        FieldKind.Supernatural => Supernatural,
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };
}

public sealed record FieldParameters(
    [property: Description("Size of the features of the noise in km: larger gives slower changes across the map.")] double FeatureSizeKm,
    [property: Description("Number of noise octaves: a whole number, at least 1. More octaves add finer detail.")] double Octaves,
    [property: Description("Frequency multiplier from one octave to the next.")] double Lacunarity,
    [property: Description("Amplitude multiplier from one octave to the next: lower makes the finer octaves weaker.")] double Gain,
    [property: Description("The value at the strongest lows of the noise. At least 1 for the logarithmic Precipitation field.")] double Min,
    [property: Description("The value at the strongest highs of the noise. Only the strongest highs and lows reach Min and Max.")] double Max,
    [property: Description("Strength of the warp in km: about the furthest the position the field is read at is moved. A warp of a few feature sizes draws the round features of the noise out into winding belts. 0 turns the warp off.")] double WarpKm = 0,
    [property: Description("Size of the features of the warp noise in km: larger gives longer, straighter belts. Only used when WarpKm is above 0.")] double WarpFeatureSizeKm = 200)
{
    [Description("How the values are spread over the map: each point gives the share of the map that lies below a value. Min is the point at share 0 and Max the point at share 1, and a monotone spline runs through the points (through the logarithm of the values for Precipitation). The shares hold over a large area; a single view of the map can differ. Empty gives the bell shape of the noise: half the map lies in the middle quarter of the range between Min and Max (§9).")]
    public IReadOnlyList<FieldShare> Distribution { get; init; } = [];
}

[Description("One point of the distribution of a field: the share of the map that lies below a value.")]
public sealed record FieldShare(
    [property: Description("Share of the map that lies below the value: above 0 and below 1. A point outside that is ignored.")][property: Range(0, 1)] double Share,
    [property: Description("The value, in the unit of the field. Between Min and Max, and the values rise with the shares.")] double Value);
