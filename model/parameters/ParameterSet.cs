using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace model;

// Every parameter carries a [Description]: what it does, its unit and the section of
// docs/map-generation.md or docs/society-generation.md it belongs to. A parameter with a
// limit carries a [Range]. No code reads the two: they are the documentation of a parameter.

/// <summary>
/// The set of all map and world parameters, grouped by kingdom generation stage. Referenced by
/// a foundation. The defaults here are the defaults: docs/map-generation.md and
/// docs/society-generation.md quote them in their text. The races, the
/// bedrocks and the other lists the generation works with are not in it: they are the
/// reference types of model/static, which are defined in code.
/// </summary>
[Description("The set of all map and world parameters of a foundation, grouped by kingdom generation stage. Section numbers refer to docs/map-generation.md, and those marked society to docs/society-generation.md.")]
public sealed record ParameterSet
{
    [Description("Sited stage: the three levels of cells, the ocean seeds and the elevation types (§3, §4, §5.1, §8).")]
    public SitingParameters Siting { get; init; } = new();

    [Description("Outlined stage: ocean links, ocean expansion and county mergers (§5.2, §5.3, §6.1).")]
    public OutlineParameters Outline { get; init; } = new();

    [Description("Detailed stage: hamlet mergers, rivers and lakes, and how the Prosperity moves the resources (§6.3, §10, §11, §14.1).")]
    public DetailParameters Detail { get; init; } = new();

    [Description("Elevated stage: the height map and the biomes (§12, §13).")]
    public ElevationParameters Elevation { get; init; } = new();

    [Description("Planned stage: Prospects for cities, towns and villages, which of them are on show (§15), the potential population (society §3) and the factions (society §4).")]
    public PlanningParameters Planning { get; init; } = new();

    [Description("Settled stage: the cities, towns and villages of a kingdom, and how many of its persons live in them (society §5.2). The travel network of this stage has no parameters of its own: it connects the Prospects on show (§16).")]
    public SettlementParameters Settlement { get; init; } = new();

    [Description("Housed stage: the households of the cities, towns and villages of a kingdom, those of the factions first (society §6).")]
    public HousingParameters Housing { get; init; } = new();

    [Description("Peopled stage: the persons of every household, with their family relations and their vocations (society §7).")]
    public PeopleParameters People { get; init; } = new();

    [Description("The four Fields: noise maps that drive climate, biomes and resources. They have no stage (§9).")]
    public FieldsParameters Fields { get; init; } = new();

    public static ParameterSet Default => new();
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

    [Description("Resources: how far the Prosperity field moves whether a resource is in a hamlet and how much of it (§14.1).")]
    public ResourceParameters Resources { get; init; } = new();
}

/// <summary>How far the Prosperity field moves the resources of a hamlet (section 14.1).</summary>
public sealed record ResourceParameters
{
    [Description("The exponent of the prosperity boost of a resource with a trade value of 0. The boost, (2 · prosperity) to the power of the exponent, multiplies the chance of every deposit of the resource. The resources that keep the full boost (silver & lead, gold, gems & pearls, furs & ivory, dyes, spices, stimulants & sugar) have an exponent of 2 whatever this says, and the arcane materials have no boost. 0 with a span of 0 gives no other resource a boost (§14.1).")]
    [Range(0, 4)]
    public double PresenceBase { get; init; } = 0.5;

    [Description("What the trade value of a resource adds to the exponent of its prosperity boost: the exponent is the presence base plus this times the trade value, which runs from 0 to 1 (§14.1, §14.5).")]
    [Range(0, 4)]
    public double PresenceSpan { get; init; } = 1.5;

    [Description("How strongly the Prosperity bends the amount of a food resource (grain, produce, orchard, livestock, fish, wild food & game): the yield is 2 to the power of this at the highest Prosperity and its inverse at the lowest, and an amount a becomes a · yield / (1 + (yield − 1) · a), so 0 stays 0 and 1 stays 1. 0 turns it off (§14.1).")]
    [Range(0, 3)]
    public double FoodStrength { get; init; } = 0.5;

    [Description("How strongly the Prosperity bends the amount of a resource outside the food group with a trade value of 0, as the food strength does for food. The arcane materials are never bent. 0 with a span of 0 turns it off (§14.1).")]
    [Range(0, 3)]
    public double AmountBase { get; init; } = 0.25;

    [Description("What the trade value of a resource adds to the strength its amount is bent with: the strength is the amount base plus this times the trade value (§14.1, §14.5).")]
    [Range(0, 3)]
    public double AmountSpan { get; init; } = 0.5;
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

/// <summary>Parameters of the Planned stage (map-generation.md section 15, society-generation.md sections 3 and 4).</summary>
public sealed record PlanningParameters
{
    [Description("Prospects per kingdom. Kingdoms with little habitable land end up with fewer (§15.5).")]
    [Range(0, int.MaxValue)]
    public int ProspectsPerKingdom { get; init; } = 20;

    [Description("How many of a kingdom's Prospects are for cities, at most. The rest are for towns (§15.5).")]
    [Range(0, int.MaxValue)]
    public int CityProspectsPerKingdom { get; init; } = 4;

    [Description("Smallest distance between two Prospects, in km. Prospects for cities keep 2.5 × this from each other. When a kingdom cannot fit its Prospects the spacing is relaxed by 15 % at a time, down to one hamlet size (§15.5).")]
    public double SpacingKm { get; init; } = 20;

    [Description("Weights of the five factors in the score of a hamlet. Only their proportions matter. A negative weight counts as 0; if all are 0 the plain mean is used (§15.4).")]
    public ProspectWeights Weights { get; init; } = new();

    [Description("The sum of the scores of a kingdom's Prospects at or below which only 1 of them is on show. The number on show grows evenly with the sum from here to AllOnShowScoreSum. Prospects on show are drawn on a map and connected by roads, river routes and sea lanes. With the defaults about 1 kingdom in 20 shows a single Prospect and the median kingdom shows 13 of its 20 (§15.6, §16).")]
    [Range(0, double.MaxValue)]
    public double OneOnShowScoreSum { get; init; } = 700;

    [Description("The sum of the scores of a kingdom's Prospects at or above which all of them are on show. With the defaults about 1 kingdom in 10 shows all 20 (§15.6).")]
    [Range(0, double.MaxValue)]
    public double AllOnShowScoreSum { get; init; } = 1500;

    [Description("A Prospect with at least this score (0 to 100) is Rich: a map draws it in gold. With the defaults about a quarter of the Prospects on show are Rich (§15.6, §17).")]
    [Range(0, 100)]
    public double RichScore { get; init; } = 75;

    [Description("A kingdom gets one Prospect for a village for every this many persons of its potential population, and at least one where it has a person. The biomes of the kingdom share these Prospects by the persons that live in each, so the villages stand where the persons are. With a third of the persons in villages a village holds a third of this number on average (§15.7).")]
    [Range(1, double.MaxValue)]
    public double PersonsPerVillageProspect { get; init; } = 75;

    [Description("A biome of the kingdom whose land feeds at least this many persons of the potential population gets at least one Prospect for a village, so that no peopled biome is without a village (§15.7).")]
    [Range(0, double.MaxValue)]
    public double BiomePersonsForVillage { get; init; } = 20;

    [Description("Smallest distance between a Prospect for a village and any other Prospect, in km. It is halved where a biome cannot fit its villages otherwise, and a biome that still cannot fit them has fewer (§15.7).")]
    [Range(0, double.MaxValue)]
    public double VillageSpacingKm { get; init; } = 10;

    [Description("A Prospect with a score (0 to 100) below this is Poor: a map draws it in bronze. The ones between are Average, in silver. With the defaults about a fifth of the Prospects on show are Poor (§15.6, §17).")]
    [Range(0, 100)]
    public double PoorScore { get; init; } = 62;

    [Description("The potential population of a kingdom: how many persons its land can feed. The races share it (society §3).")]
    public PopulationParameters Population { get; init; } = new();

    [Description("The factions of a kingdom: its ruling faction, its opposition and its lesser factions, from the races, the biomes, the resources and the wealth of the kingdom (society §4).")]
    public FactionParameters Factions { get; init; } = new();

    [Description("The name of a kingdom: when a kingdom is small or large to the kingdom-name generator (society §4.10).")]
    public KingdomNameParameters Names { get; init; } = new();

    [Description("The wonders: how many kingdoms hold one, how far apart two of one type stand and how much a wonder does to the game play (§20).")]
    public WonderParameters Wonders { get; init; } = new();

    [Description("The beliefs: how large a region of kingdoms a belief is found in, how many beliefs a kingdom holds, and how the households and the persons take one (society §11).")]
    public BeliefParameters Beliefs { get; init; } = new();

    [Description("The coat of arms of a kingdom (society §4.11).")]
    public ArmsParameters Arms { get; init; } = new();
}

/// <summary>Parameters of the beliefs (society-generation.md section 11).</summary>
public sealed record BeliefParameters
{
    [Description("The side of a belief square, in kingdoms. The kingdoms are cut into squares, and each square draws its beliefs from the seed alone. It must be at least the largest reach, so that a kingdom finds every belief that reaches it in its own square and the eight around it (society §11.2).")]
    [Range(1, int.MaxValue)]
    public int SquareSize { get; init; } = 6;

    [Description("How many beliefs a square draws. A square holds fewer where a draw finds no aspect that is allowed in the square and fits the land of its kingdom of origin (society §11.2).")]
    public IntRange BeliefsPerSquare { get; init; } = new(2, 4);

    [Description("The shortest reach of a belief, in kingdoms from its kingdom of origin (society §11.2).")]
    [Range(0, double.MaxValue)]
    public double MinReach { get; init; } = 2;

    [Description("The longest reach of a belief, in kingdoms. Not more than the side of a belief square (society §11.2).")]
    [Range(0, double.MaxValue)]
    public double MaxReach { get; init; } = 5;

    [Description("The lowest strength of a belief. The strength is drawn between this and 1, and the presence of a belief in a kingdom is its strength times what its distance leaves (society §11.3).")]
    [Range(0, 1)]
    public double MinStrength { get; init; } = 0.5;

    [Description("An aspect is allowed in one square of every block of this many squares a side, so two beliefs of one aspect begin at least (this − 1) × the side of a square + 1 kingdoms apart. 1 allows every aspect everywhere (society §11.2).")]
    [Range(1, int.MaxValue)]
    public int AspectSpacing { get; init; } = 3;

    [Description("How much the presence of a belief differs from kingdom to kingdom: its factor runs from 1 − this to 1 + this. It makes the edge of a reach ragged. 0 gives a circle (society §11.3).")]
    [Range(0, 1)]
    public double ShareJitter { get; init; } = 0.4;

    [Description("The weight of holding no belief, beside the presences of the beliefs of a kingdom. 0 gives every household a belief (society §11.3).")]
    [Range(0, double.MaxValue)]
    public double UnboundWeight { get; init; } = 0.5;

    [Description("The presence of the nearest belief in a kingdom that no belief reaches, as a share of its strength (society §11.3).")]
    [Range(0, 1)]
    public double FarPresence { get; init; } = 0.1;

    [Description("The factor on the weight of a belief for a household in a settlement where a faction that holds the belief has its seat. 1 turns it off (society §11.6).")]
    [Range(0, double.MaxValue)]
    public double SeatFactor { get; init; } = 2;

    [Description("The chance that a person of the family, other than the head and the children below the working age, holds the belief of its household. In the other cases it draws as a household does (society §11.6).")]
    [Range(0, 1)]
    public double FamilyKeeps { get; init; } = 0.85;

    [Description("The share of the households of a city or a town a belief must hold to have a temple there. Below it the belief has a shrine (society §11.6).")]
    [Range(0, 1)]
    public double TempleShare { get; init; } = 0.25;

    [Description("How many households of a city or a town must hold a belief for it to have a shrine there (society §11.6).")]
    [Range(1, int.MaxValue)]
    public int ShrineHouseholds { get; init; } = 3;
}

/// <summary>Parameters of the wonders (map-generation.md section 20).</summary>
public sealed record WonderParameters
{
    [Description("The chance that a kingdom draws a wonder. A kingdom holds at most one, and a kingdom where no allowed type finds a hamlet has none, so fewer kingdoms hold a wonder than this. With the defaults 98.6 % of the kingdoms that draw one find one, so every second kingdom with land holds a wonder (§20.3).")]
    [Range(0, 1)]
    public double Chance { get; init; } = 0.51;

    [Description("A type of wonder is allowed in one kingdom of every square of this many kingdoms a side, so two wonders of one type stand at least this many kingdoms apart, less one. 1 allows every type everywhere (§20.3).")]
    [Range(1, int.MaxValue)]
    public int TypeSpacing { get; init; } = 4;

    [Description("The factor on the weight of the race a wonder favours, on the land hamlets of the county of the wonder. 1 turns the shift off (§20.5, society §3.2).")]
    [Range(0, double.MaxValue)]
    public double RaceShift { get; init; } = 3;

    [Description("The factor on the wealth weights of Comfortable and Rich for the households of no faction in a settlement in the hamlet of a wonder that raises wealth, or in a neighbouring hamlet. 1 turns it off (§20.5, society §6).")]
    [Range(0, double.MaxValue)]
    public double WealthFactor { get; init; } = 1.5;

    [Description("The amount of the resource a wonder gives its hamlet, 0 to 1 (§20.5).")]
    [Range(0, 1)]
    public double ResourceAmount { get; init; } = 0.5;
}

public sealed record PopulationParameters
{
    [Description("Persons per km² on land with a food supply of 1 at a middling Prosperity. The potential population of a hamlet is its area × this × its food supply × its Prosperity factor (society §3.1).")]
    [Range(0, double.PositiveInfinity)]
    public double PersonsPerKm2 { get; init; } = 0.3;

    [Description("How much the Prosperity field moves the potential population of a hamlet: the factor runs from 1 − this at the lowest Prosperity to 1 + this at the highest. 0 turns the effect of Prosperity off (society §3.1).")]
    [Range(0, 1)]
    public double ProsperityEffect { get; init; } = 0.5;

    [Description("The most races a kingdom holds: its main races and its minority races. Only they share the potential population of the kingdom. A number at or above the number of races, with no minority races, gives every race its plain share (society §3.3).")]
    [Range(0, int.MaxValue)]
    public int RacesPerKingdom { get; init; } = 7;

    [Description("How many of the races of a kingdom are minority races: the last places, which go to the race whose turn it is in the kingdom. The other places go to the main races, the largest by their plain shares. Every race has one turn per place in every 6 × 5 block of kingdoms with the default 28 races (society §3.3).")]
    [Range(0, int.MaxValue)]
    public int MinorityRacesPerKingdom { get; init; } = 3;

    [Description("The most races a city holds. They are races of its kingdom: the largest around the Prospect, and a last one drawn with the minority races weighted up (society §5.1).")]
    [Range(0, int.MaxValue)]
    public int RacesPerCity { get; init; } = 5;

    [Description("The most races a town holds. They are races of its kingdom: the largest around the Prospect, and a last one drawn with the minority races weighted up (society §5.1).")]
    [Range(0, int.MaxValue)]
    public int RacesPerTown { get; init; } = 4;

    [Description("The most races a village is open to. They are races of its kingdom: the largest around the Prospect, and a last one drawn with the minority races weighted up. A village lists those of them that live in it (society §5.1 and §5.2).")]
    [Range(0, int.MaxValue)]
    public int RacesPerVillage { get; init; } = 3;

    [Description("How many persons of a race the land of a kingdom must feed by the plain shares for the race to take a minority place there (society §3.3).")]
    [Range(0, double.PositiveInfinity)]
    public double MinorityMinPersons { get; init; } = 0.5;

    [Description("The share of the potential population of a kingdom that a minority race is lifted towards, 0 to 0.9. A minority race that already holds more keeps its share, and one that lives on a few hamlets only stays below it. 0 turns the lift off (society §3.4).")]
    [Range(0, 0.9)]
    public double MinorityShare { get; init; } = 0.05;

    [Description("The factor on a minority race of the kingdom in the draw for the last race of a settlement. 1 gives it no advantage (society §5.1).")]
    [Range(0, double.PositiveInfinity)]
    public double MinorityBoost { get; init; } = 5;

    [Description("How much of the potential population of the whole kingdom a settlement draws on, beside the hamlet of its Prospect and the land hamlets around it, 0 to 1. It lets a race of the kingdom that does not live nearby into the settlement (society §5.1).")]
    [Range(0, 1)]
    public double HinterlandShare { get; init; } = 0.02;
}

/// <summary>Parameters of the name of a kingdom (society-generation.md section 4.10).</summary>
public sealed record KingdomNameParameters
{
    [Description("A kingdom with fewer persons than this is small. When the lead race of its ruling faction is human, its name can end in Duchy, Province, Len or County. With the defaults about 1 kingdom in 4 is small (society §4.10).")]
    [Range(0, double.PositiveInfinity)]
    public double SmallKingdomPersons { get; init; } = 1250;

    [Description("A kingdom with more persons than this is large. When the lead race of its ruling faction is human, its name can start with Gran, Grand or Great. With the defaults about 1 kingdom in 5 is large (society §4.10).")]
    [Range(0, double.PositiveInfinity)]
    public double LargeKingdomPersons { get; init; } = 2500;
}

/// <summary>Parameters of the Settled stage: the cities, towns and villages of a kingdom (society-generation.md section 5.2).</summary>
public sealed record SettlementParameters
{
    [Description("The share of the persons of a kingdom that live in its cities, 0 to 1: a third by default. A city stands on every Prospect on show for a city and on the capital of the kingdom, and the cities share these persons by their rank. A kingdom without a city leaves the share to its villages, and every city holds at least one person where the kingdom has one for it, so the share of a whole world lies near this number, not exactly on it. If the city and the town share sum to more than 1, both are scaled down. The villages take the persons the cities and towns leave, and a kingdom without a village has its cities and towns take them, by their shares (society §5.2).")]
    [Range(0, 1)]
    public double CityShare { get; init; } = 1.0 / 3;

    [Description("The share of the persons of a kingdom that live in its towns, 0 to 1: a third by default. A town stands on every other Prospect on show for a city or a town, and the towns share these persons by their rank. A kingdom without a town leaves the share to its villages, and every town holds at least one person where the kingdom has one for it (society §5.2).")]
    [Range(0, 1)]
    public double TownShare { get; init; } = 1.0 / 3;

    [Description("How unequal the cities and towns of a kingdom are: the weight of a city or a town is its rank in the kingdom raised to minus this. The capital has rank 1, then come the other cities, then the towns. With 1 the second city holds half the persons of the capital and the third a third; 0 gives all cities the same size and all towns the same size. The villages do not share by rank: each holds the persons around it (society §5.2).")]
    [Range(0, double.PositiveInfinity)]
    public double RankExponent { get; init; } = 1;
}

/// <summary>Parameters of the Housed stage: the households of the cities, towns and villages of a kingdom (society-generation.md section 6).</summary>
public sealed record HousingParameters
{
    [Description("How many households a faction gets where the settlements of its kingdom hold persons for them: at its seat first, then in the other settlements by rank. A faction has fewer where no fitting person is left (society §6).")]
    [Range(0, int.MaxValue)]
    public int FactionHouseholds { get; init; } = 2;

    [Description("The relative weight of each family size: the first number is for a family of 1 person, the second for 2 and so on. A family is never larger than the persons of its race that are left in its settlement (society §6).")]
    public IReadOnlyList<double> FamilySizeWeights { get; init; } = [2, 3, 3, 3, 2, 1, 0.5, 0.25];

    [Description("The relative weight of each wealth level for a household of no faction in a village (society §6).")]
    public PerWealthLevel<double> VillageWealth { get; init; } = new(0.2, 3, 5, 1, 0.1);

    [Description("The relative weight of each wealth level for a household of no faction in a town (society §6).")]
    public PerWealthLevel<double> TownWealth { get; init; } = new(1, 3, 4, 2, 0.3);

    [Description("The relative weight of each wealth level for a household of no faction in a city (society §6).")]
    public PerWealthLevel<double> CityWealth { get; init; } = new(1.5, 3, 3.5, 2.5, 0.8);

    [Description("The relative weight of each wealth level for a household of a faction. The first household of the ruling faction is always Rich (society §6).")]
    public PerWealthLevel<double> FactionWealth { get; init; } = new(0, 0, 1, 3, 2);

    [Description("How far the Prosperity factor of the Prospect of a settlement leans the wealth weights of its households of no faction: the lean runs from minus this at the low end of the prosperity lean range to plus this at the high end. A lean of 1 doubles the weight of each level for every level above Common and halves it for every level below. 0 turns it off (society §6).")]
    [Range(0, double.PositiveInfinity)]
    public double ProsperityLean { get; init; } = 0.5;

    [Description("The Prosperity factors of a Prospect between which the prosperity lean runs from its lowest to its highest (society §6).")]
    public IndexRange ProsperityLeanRange { get; init; } = new(0.14, 0.93);

    [Description("How far the index wealth of the kingdom leans the wealth weights of its households of no faction, as the prosperity lean does: from minus this in the poorest kingdom to plus this in the richest. 0 turns it off (society §6, §4.3).")]
    [Range(0, double.PositiveInfinity)]
    public double KingdomLean { get; init; } = 0.2;

    [Description("The chance that a household of no faction is one wealth level richer than it was first drawn, where the land around its place fits the vocation of its head fully: the chance is this × max(0, 2 × fit − 1). 0 turns it off (society §6).")]
    [Range(0, 1)]
    public double WealthUpChance { get; init; } = 0.5;

    [Description("The chance that a household of no faction is one wealth level poorer than it was first drawn, where the land around its place does not fit the vocation of its head at all: the chance is this × max(0, 1 − 2 × fit). 0 turns it off (society §6).")]
    [Range(0, 1)]
    public double WealthDownChance { get; init; } = 0.25;

    [Description("How many servants a household of each wealth level wants. It gets fewer where its settlement has too few persons left (society §6).")]
    public PerWealthLevel<IntRange> Servants { get; init; } = new(new(0, 0), new(0, 0), new(0, 0), new(0, 1), new(1, 3));

    [Description("The age of the head of a household, in years: drawn evenly from this range (society §6).")]
    public IntRange HeadAge { get; init; } = new(20, 65);

    [Description("The chance that the head of a family of two or more persons is a man, 0 to 1. Only a man who heads a household has a wife in it (society §6 and §7). A person who is alone in its family is a woman by the female share (society §6).")]
    [Range(0, 1)]
    public double MaleHeadChance { get; init; } = 0.75;

    [Description("The chance that a person whose sex is drawn is a woman, 0 to 1: the head who is alone in its family, and a child, a sibling, a parent and a servant of a household where nothing else decides it (society §6 and §7).")]
    [Range(0, 1)]
    public double FemaleShare { get; init; } = 0.56;
}

/// <summary>Parameters of the Peopled stage: the persons of the households of a kingdom (society-generation.md section 7).</summary>
public sealed record PeopleParameters
{
    [Description("The chance that a man who heads a family of two or more persons has his wife in the household, 0 to 1. A woman who heads a household has no husband in it (society §7).")]
    [Range(0, 1)]
    public double SpouseChance { get; init; } = 0.95;

    [Description("The age from which a person holds a vocation, in years. A younger person has none (society §7).")]
    [Range(0, int.MaxValue)]
    public int WorkingAge { get; init; } = 14;

    [Description("The factor on the share of a vocation of the sector Land and water inside a city or a town: farmers, herders and fishers mostly live in the villages, where their share counts in full. 1 gives them their full share in a city or a town too, 0 keeps them out (society §7).")]
    [Range(0, double.PositiveInfinity)]
    public double LandWorkFactor { get; init; } = 0.1;

    [Description("The chance that a person of the family other than the head holds the vocation of the head, 0 to 1. Otherwise the person gets a vocation of its own that fits the wealth of the household (society §7).")]
    [Range(0, 1)]
    public double SameVocationChance { get; init; } = 0.6;

    [Description("The id of the vocation of a servant of a household. A servant has no vocation when no vocation has that id (society §7).")]
    public string ServantVocation { get; init; } = "servant";

    [Description("How well off a place is in a resource, from not at all to fully: read from its amount over the mean amount of the settlements of its kingdom, between these two. The amount of a place is the mean of the hamlet of the place and its neighbouring land hamlets of the kingdom, in the final form. With 0 and 2 a place with the mean of its kingdom is half way (society §7).")]
    public IndexRange ResourceFitRange { get; init; } = new(0, 2);

    [Description("The Trade factors of a Prospect between which a place fits a vocation that follows trade from not at all to fully (society §7).")]
    public IndexRange TradeFitRange { get; init; } = new(0.5, 1);

    [Description("The share of the fit of a vocation that its other resources give, where it names any, 0 to 1: its main resources or the trade give the rest (society §7).")]
    [Range(0, 1)]
    public double OtherResourceShare { get; init; } = 0.25;

    [Description("The factor on the weight of a vocation of the sector Land and water in a place whose land does not fit it at all. 1 with the most turns the lean of the vocations by the land off for the sector (society §7).")]
    [Range(0, double.PositiveInfinity)]
    public double LandWorkLeastFit { get; init; } = 0.25;

    [Description("The factor on the weight of a vocation of the sector Land and water in a place whose land fits it fully (society §7).")]
    [Range(0, double.PositiveInfinity)]
    public double LandWorkMostFit { get; init; } = 3;

    [Description("The factor on the weight of a vocation of another sector in a place whose land or trade does not fit it at all. A vocation without a fit is not moved (society §7).")]
    [Range(0, double.PositiveInfinity)]
    public double OtherWorkLeastFit { get; init; } = 0.5;

    [Description("The factor on the weight of a vocation of another sector in a place whose land or trade fits it fully (society §7).")]
    [Range(0, double.PositiveInfinity)]
    public double OtherWorkMostFit { get; init; } = 2;

    [Description("The ability of a grown person before its race, its sex, its vocation and its own draw move it: what the average grown person of a human race has (society §10).")]
    [Range(1, 20)]
    public double AbilityAverage { get; init; } = 7;

    [Description("How far the draw of a person moves a grown ability, as a standard deviation. The draw reaches three times as far at the most (society §10).")]
    [Range(0, double.PositiveInfinity)]
    public double AbilitySpread { get; init; } = 2;

    [Description("How far the draw of a person moves a facet from the middle, as a standard deviation. The draw reaches three times as far at the most (society §10).")]
    [Range(0, double.PositiveInfinity)]
    public double FacetSpread { get; init; } = 15;

    [Description("How far the draw moves a conviction from the middle, as a standard deviation. The draw reaches three times as far at the most for a servant, and a little further for a person of the family (society §10).")]
    [Range(0, double.PositiveInfinity)]
    public double ConvictionSpread { get; init; } = 20;

    [Description("The share of the draw of a conviction that a person of the family has in common with its household, 0 to 1: how alike two persons of a family are in what they believe. 0 gives every person a draw of its own, 1 gives a family one draw. A servant always has its own (society §10).")]
    [Range(0, 1)]
    public double HouseholdConvictionShare { get; init; } = 0.5;

    [Description("What a vocation adds to its main ability in a grown person who holds it (society §10).")]
    [Range(0, double.PositiveInfinity)]
    public double MainAbilityBonus { get; init; } = 2;

    [Description("What a vocation adds to its secondary ability in a grown person who holds it (society §10).")]
    [Range(0, double.PositiveInfinity)]
    public double SecondaryAbilityBonus { get; init; } = 1;

    [Description("What the faction of a household adds to the conviction of its type in every person of the household (society §10).")]
    [Range(0, 50)]
    public double FactionConviction { get; init; } = 15;

    [Description("What a grown man has more of Might than a grown woman. It is the only ability the sex moves (society §10).")]
    [Range(0, double.PositiveInfinity)]
    public double MaleMight { get; init; } = 1;

    [Description("The height of a grown woman as a share of the height of a grown man of her race (society §10).")]
    [Range(0, double.PositiveInfinity)]
    public double FemaleHeight { get; init; } = 0.93;

    [Description("How far the draw of a person moves its grown height, as a standard deviation and a share of the height (society §10).")]
    [Range(0, 0.3)]
    public double HeightSpread { get; init; } = 0.04;

    [Description("How far the draw of a person moves its build, as a standard deviation and a share of the build of its race (society §10).")]
    [Range(0, 0.3)]
    public double BuildSpread { get; init; } = 0.1;

    [Description("How far the draw of a person moves a rank it has from its vocation or its race, as a standard deviation in ranks. The draw reaches three times as far at the most. A skill that nothing lists takes no draw (society §12).")]
    [Range(0, 10)]
    public double SkillSpread { get; init; } = 0.5;

    [Description("The human age from which a child has the skills of its race, in part: a younger child holds no skill (society §12).")]
    [Range(0, int.MaxValue)]
    public int RaceSkillChildAge { get; init; } = 5;

    [Description("The share of the boosts of its race that a child has from the age above until the working age, 0 to 1. From the working age it has them in full (society §12).")]
    [Range(0, 1)]
    public double RaceSkillChildShare { get; init; } = 0.5;

    [Description("The highest chance that a journeyman is a master, 0 to 1. The chance is nothing below the first year of a master on the list of grades (16 years in the vocation, a human age of 30), and rises evenly from there to this height over the years below (society §12.4).")]
    [Range(0, 1)]
    public double MasterChance { get; init; } = 0.5;

    [Description("The years in the vocation over which the chance to be a master rises from nothing to its height, counted from the year before the first year of a master (society §12.4).")]
    [Range(1, int.MaxValue)]
    public int MasterChanceYears { get; init; } = 20;

    [Description("The least wealth level of a household in which a race that lists Reading and writing unlocks it for its persons: 0 Destitute, 1 Poor, 2 Common, 3 Comfortable, 4 Rich. A vocation that lists it unlocks it at any wealth (society §12.4).")]
    [Range(0, 4)]
    public int RaceReadingWealth { get; init; } = 3;

    [Description("The needs of a person: what weighs each, and what meets it at the start of play (society §13).")]
    public NeedParameters Needs { get; init; } = new();
}

/// <summary>
/// Parameters of the needs of a person (society-generation.md section 13). A weight and a
/// satisfaction run from 0 to 100. They move nothing the generator stores.
/// </summary>
public sealed record NeedParameters
{
    [Description("The weight of Food before the Endurance of the person moves it (society §13).")]
    [Range(0, 100)]
    public double FoodWeight { get; init; } = 70;

    [Description("The weight of Drink before the Endurance of the person and the heat of the land move it (society §13).")]
    [Range(0, 100)]
    public double DrinkWeight { get; init; } = 60;

    [Description("The weight of Rest before the Endurance and the Discipline of the person move it (society §13).")]
    [Range(0, 100)]
    public double RestWeight { get; init; } = 50;

    [Description("The weight of Safety before the Boldness of the person moves it (society §13).")]
    [Range(0, 100)]
    public double SafetyWeight { get; init; } = 50;

    [Description("The weight of Income before the Greed of the person and its conviction Wealth move it (society §13).")]
    [Range(0, 100)]
    public double IncomeWeight { get; init; } = 40;

    [Description("The weight of Belonging before the Sociability of the person and its conviction Family move it (society §13).")]
    [Range(0, 100)]
    public double BelongingWeight { get; init; } = 50;

    [Description("The weight of Purpose before the facets and the convictions of the person move it (society §13).")]
    [Range(0, 100)]
    public double PurposeWeight { get; init; } = 40;

    [Description("The weight of Love at the age of 18, before the facets of the person move it: it rises from here to its most (society §13).")]
    [Range(0, 100)]
    public double YoungLoveWeight { get; init; } = 30;

    [Description("The weight of Love where it is the most, between the two ages below, before the facets of the person move it (society §13).")]
    [Range(0, 100)]
    public double LoveWeight { get; init; } = 45;

    [Description("The weight of Love from the old age below on, before the facets of the person move it (society §13).")]
    [Range(0, 100)]
    public double OldLoveWeight { get; init; } = 20;

    [Description("The human age from which Love weighs the most (society §13).")]
    [Range(18, int.MaxValue)]
    public int LovePeakFromAge { get; init; } = 25;

    [Description("The human age up to which Love weighs the most: it falls from here to the old age (society §13).")]
    [Range(18, int.MaxValue)]
    public int LovePeakToAge { get; init; } = 35;

    [Description("The human age from which Love weighs the least (society §13).")]
    [Range(18, int.MaxValue)]
    public int OldLoveAge { get; init; } = 60;

    [Description("What a point of Sociability adds to the weight of Love, a point of Decency takes from it, and a point of the conviction Family adds where it is held (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double LoveFacetWeight { get; init; } = 0.25;

    [Description("The weight of Shelter in a land that is not cold (society §13).")]
    [Range(0, 100)]
    public double ShelterWeight { get; init; } = 45;

    [Description("What the coldest land adds to the weight of Shelter (society §13).")]
    [Range(0, 100)]
    public double ColdWeight { get; init; } = 30;

    [Description("The temperature of a hamlet in °C below which its cold counts (society §13).")]
    public double CoolC { get; init; } = 10;

    [Description("The temperature of a hamlet in °C at which its cold counts in full (society §13).")]
    public double ColdC { get; init; } = -5;

    [Description("The weight of Health of a person below the age from which it rises (society §13).")]
    [Range(0, 100)]
    public double HealthWeight { get; init; } = 35;

    [Description("What old age adds to the weight of Health at the most (society §13).")]
    [Range(0, 100)]
    public double OldHealthWeight { get; init; } = 30;

    [Description("The human age from which the weight of Health rises (society §13).")]
    [Range(0, int.MaxValue)]
    public int HealthWeightFromAge { get; init; } = 40;

    [Description("The human age at which the weight of Health is the most (society §13).")]
    [Range(0, int.MaxValue)]
    public int HealthWeightToAge { get; init; } = 70;

    [Description("The weight of Status before the conviction Power and the Boldness of the person move it (society §13).")]
    [Range(0, 100)]
    public double StatusWeight { get; init; } = 35;

    [Description("What a point of Boldness adds to the weight of Status (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double StatusBoldnessWeight { get; init; } = 0.25;

    [Description("The least weight of Food and of Drink: nobody does without (society §13).")]
    [Range(0, 100)]
    public double LeastBodyWeight { get; init; } = 30;

    [Description("What a point of Endurance above or below the average adds to the weight of Food and takes from that of Drink and of Rest (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double EnduranceWeight { get; init; } = 2;

    [Description("What the hottest land adds to the weight of Drink (society §13).")]
    [Range(0, 100)]
    public double HeatWeight { get; init; } = 20;

    [Description("The temperature of a hamlet in °C from which its heat counts (society §13).")]
    public double WarmC { get; init; } = 20;

    [Description("The temperature of a hamlet in °C at which its heat counts in full (society §13).")]
    public double HotC { get; init; } = 30;

    [Description("What a point of a facet moves the weight of the need that follows it: Boldness that of Safety, Greed of Income and Sociability of Belonging (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double FacetWeight { get; init; } = 0.5;

    [Description("What a point of Discipline takes from the weight of Rest (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double DisciplineRestWeight { get; init; } = 0.2;

    [Description("What a point of Discipline, and one of Curiosity, adds to the weight of Purpose (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double PurposeFacetWeight { get; init; } = 0.25;

    [Description("What a point of a conviction adds to the weight of the need that follows it: Wealth to Income, Family to Belonging, Power to Status, and the stronger of Faith and Knowledge to Purpose where it is held (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double ConvictionWeight { get; init; } = 0.5;

    [Description("How well a household of each wealth level is fed on land of a middling food supply (society §13).")]
    public PerWealthLevel<double> Food { get; init; } = new(25, 45, 70, 85, 95);

    [Description("How far the food supply of the hamlet moves the satisfaction of Food, from no supply to a full one: half of it down and half of it up (society §13).")]
    [Range(0, 100)]
    public double LandFood { get; init; } = 40;

    [Description("The satisfaction of Drink in a place without river, lake or rain (society §13).")]
    [Range(0, 100)]
    public double DryDrink { get; init; } = 55;

    [Description("What a river, a lake or a wet land adds to the satisfaction of Drink at the most (society §13).")]
    [Range(0, 100)]
    public double WaterDrink { get; init; } = 45;

    [Description("How well a household of each wealth level is housed (society §13).")]
    public PerWealthLevel<double> Rest { get; init; } = new(25, 50, 70, 85, 90);

    [Description("What a servant has less of Rest than the family it serves (society §13).")]
    [Range(0, 100)]
    public double ServantRest { get; init; } = 10;

    [Description("How safe a village, a town and a city is without guards or outlaws (society §13).")]
    public PerSettlementKind<double> Safety { get; init; } = new(62, 66, 70);

    [Description("What a guard or a soldier in a hundred persons of a settlement adds to its Safety (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double GuardSafety { get; init; } = 4;

    [Description("The most the guards and the soldiers of a settlement add to its Safety (society §13).")]
    [Range(0, 100)]
    public double MostGuardSafety { get; init; } = 20;

    [Description("What a thief or a bandit in a hundred persons of a settlement takes from its Safety (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double OutlawSafety { get; init; } = 5;

    [Description("The most the thieves and the bandits of a settlement take from its Safety (society §13).")]
    [Range(0, 100)]
    public double MostOutlawSafety { get; init; } = 30;

    [Description("The fewest persons the guards, the outlaws and the healers of a settlement are counted among: a smaller place counts as one of this size, so one bandit does not frighten a whole hamlet (society §13).")]
    [Range(1, int.MaxValue)]
    public int SmallPlacePersons { get; init; } = 50;

    [Description("What an opposition in the kingdom takes from the Safety of a household of the ruling faction or of the opposition (society §13).")]
    [Range(0, 100)]
    public double OppositionSafety { get; init; } = 10;

    [Description("What an opposition in the kingdom takes from the Safety of a household of neither side (society §13).")]
    [Range(0, 100)]
    public double BystanderSafety { get; init; } = 4;

    [Description("What a wealth level above or below Common adds to the Safety of a household or takes from it (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double WealthSafety { get; init; } = 5;

    [Description("How well a household of each wealth level lives by what it earns (society §13).")]
    public PerWealthLevel<double> Income { get; init; } = new(10, 35, 60, 80, 90);

    [Description("What a grown person without a vocation has less of Income (society §13).")]
    [Range(0, 100)]
    public double IdleIncome { get; init; } = 15;

    [Description("The satisfaction of Belonging of a person of the family who is alone in it (society §13).")]
    [Range(0, 100)]
    public double AloneBelonging { get; init; } = 40;

    [Description("The satisfaction of Belonging of a servant: its own family is elsewhere (society §13).")]
    [Range(0, 100)]
    public double ServantBelonging { get; init; } = 45;

    [Description("What a husband or a wife in the household adds to Belonging, and for a person under 18 a father or a mother (society §13).")]
    [Range(0, 100)]
    public double CloseBelonging { get; init; } = 20;

    [Description("What each other person of the family in the household adds to Belonging (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double KinBelonging { get; init; } = 8;

    [Description("The most persons of the family that count for Belonging (society §13).")]
    [Range(0, int.MaxValue)]
    public int MostKin { get; init; } = 4;

    [Description("What the faction of a household adds to the Belonging of its persons (society §13).")]
    [Range(0, 100)]
    public double FactionBelonging { get; init; } = 5;

    [Description("What a father or a mother in the household still adds to the Belonging of a person without a husband or a wife from the age below on: it falls to this from 18 (society §13).")]
    [Range(0, 100)]
    public double GrownChildBelonging { get; init; } = 10;

    [Description("The human age from which a father or a mother in the household adds the least to Belonging (society §13).")]
    [Range(18, int.MaxValue)]
    public int GrownChildAge { get; init; } = 25;

    [Description("What a settlement of the best size adds to the Belonging of its persons: large enough for company and small enough to be known in (society §13).")]
    [Range(0, 100)]
    public double CommunityBelonging { get; init; } = 10;

    [Description("The persons of a settlement from which it is of the best size for Belonging (society §13).")]
    [Range(1, double.PositiveInfinity)]
    public double SmallCommunity { get; init; } = 25;

    [Description("The persons of a settlement up to which it is of the best size for Belonging (society §13).")]
    [Range(1, double.PositiveInfinity)]
    public double LargeCommunity { get; init; } = 50;

    [Description("How far the size of a settlement counts for Belonging beyond the best: nothing at the smaller number divided by this and at the larger times this (society §13).")]
    [Range(1, double.PositiveInfinity)]
    public double CommunitySpread { get; init; } = 2;

    [Description("The satisfaction of Purpose of a person of 18 or older without a vocation (society §13).")]
    [Range(0, 100)]
    public double IdlePurpose { get; init; } = 20;

    [Description("The satisfaction of Purpose of an apprentice (society §13).")]
    [Range(0, 100)]
    public double WorkPurpose { get; init; } = 35;

    [Description("What each grade above apprentice adds to the Purpose of a person (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double GradePurpose { get; init; } = 15;

    [Description("The satisfaction of Purpose of a person under 18 without a vocation: it is learning (society §13).")]
    [Range(0, 100)]
    public double LearningPurpose { get; init; } = 35;

    [Description("What a father, and a mother, in the household with a vocation adds to the Purpose of a person under 18 (society §13).")]
    [Range(0, 100)]
    public double ParentPurpose { get; init; } = 8;

    [Description("What heading a household with a family of two or more adds to the Purpose of its head (society §13).")]
    [Range(0, 100)]
    public double HeadPurpose { get; init; } = 10;

    [Description("What a belief adds to the Purpose of a person that holds one (society §13).")]
    [Range(0, 100)]
    public double BeliefPurpose { get; init; } = 10;

    [Description("The satisfaction of Love of a person without a husband or a wife in the household (society §13).")]
    [Range(0, 100)]
    public double SingleLove { get; init; } = 25;

    [Description("The satisfaction of Love of a person with a husband or a wife in the household (society §13).")]
    [Range(0, 100)]
    public double MarriedLove { get; init; } = 80;

    [Description("How well a household of each wealth level is sheltered (society §13).")]
    public PerWealthLevel<double> Shelter { get; init; } = new(20, 45, 70, 85, 95);

    [Description("What a servant has less of Shelter than the family it serves (society §13).")]
    [Range(0, 100)]
    public double ServantShelter { get; init; } = 10;

    [Description("The satisfaction of Health of a person of an average body, in its best years, of a Common household, in a place without a healer (society §13).")]
    [Range(0, 100)]
    public double Health { get; init; } = 60;

    [Description("What a point of Endurance, fully grown, above or below the average adds to Health or takes from it (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double BodyHealth { get; init; } = 3;

    [Description("The most the body of a person adds to its Health or takes from it (society §13).")]
    [Range(0, 100)]
    public double MostBodyHealth { get; init; } = 15;

    [Description("What old age takes from Health at the most (society §13).")]
    [Range(0, 100)]
    public double AgeHealth { get; init; } = 30;

    [Description("The human age from which Health falls (society §13).")]
    [Range(0, int.MaxValue)]
    public int AgeHealthFrom { get; init; } = 45;

    [Description("The human age at which old age takes the most from Health (society §13).")]
    [Range(0, int.MaxValue)]
    public int AgeHealthTo { get; init; } = 75;

    [Description("What a wealth level above or below Common adds to the Health of a household or takes from it (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double WealthHealth { get; init; } = 4;

    [Description("What a healer in a hundred persons of a settlement adds to its Health (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double HealerHealth { get; init; } = 8;

    [Description("The most the healers of a settlement add to its Health (society §13).")]
    [Range(0, 100)]
    public double MostHealerHealth { get; init; } = 10;

    [Description("What a vocation that wears a person down takes from its Health (society §13).")]
    [Range(0, 100)]
    public double HazardHealth { get; init; } = 8;

    [Description("The satisfaction of Status of a destitute person of no standing (society §13).")]
    [Range(0, 100)]
    public double Status { get; init; } = 20;

    [Description("What each wealth level above Destitute adds to the Status of a household (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double WealthStatus { get; init; } = 10;

    [Description("What heading a household adds to the Status of its head (society §13).")]
    [Range(0, 100)]
    public double HeadStatus { get; init; } = 10;

    [Description("What serving in a household takes from the Status of a servant (society §13).")]
    [Range(0, 100)]
    public double ServantStatus { get; init; } = 10;

    [Description("What each grade above apprentice adds to the Status of a person (society §13).")]
    [Range(0, double.PositiveInfinity)]
    public double GradeStatus { get; init; } = 5;

    [Description("What the faction of a household adds to the Status of its persons (society §13).")]
    [Range(0, 100)]
    public double FactionStatus { get; init; } = 5;

    [Description("What the ruling faction adds to the Status of the persons of its households, beyond that of any faction (society §13).")]
    [Range(0, 100)]
    public double RulingStatus { get; init; } = 10;

    [Description("What the vocation Noble adds to Status (society §13).")]
    [Range(0, 100)]
    public double NobleStatus { get; init; } = 15;

    [Description("What the vocation Official, Priest, Mage or Scholar adds to Status (society §13).")]
    [Range(0, 100)]
    public double LearnedStatus { get; init; } = 8;

    [Description("What the vocation Beggar, Thief or Bandit takes from Status (society §13).")]
    [Range(0, 100)]
    public double OutcastStatus { get; init; } = 15;

    [Description("The urgency from which a need is pressing: the person speaks of it when it is asked (society §13).")]
    [Range(0, 100)]
    public double PressingUrgency { get; init; } = 40;
}

/// <summary>Parameters of the factions of a kingdom (society-generation.md section 4).</summary>
public sealed record FactionParameters
{
    [Description("How much the size of a race counts when the lead race of the ruling faction is drawn: the share of the race in the persons of the kingdom is raised to this power. With the default the largest race leads in about 6 kingdoms in 10 and a minority race in 1 in 100. A higher number makes the largest race lead more often (society §4.4).")]
    [Range(0, double.PositiveInfinity)]
    public double RacePower { get; init; } = 5;

    [Description("How much the land decides the type of the ruling faction: the fit of each type is raised to this power. 1 lets the leaning of the races decide more; a high number makes the type with the best fit rule nearly always (society §4.4).")]
    [Range(0, double.PositiveInfinity)]
    public double Sharpness { get; init; } = 2;

    [Description("The fit of each type as the ruler in a land that says nothing for it, 0 to 1. The land moves the fit from here up to 1. A higher base makes the type rule more kingdoms (society §4.4).")]
    public PerFactionType<double> BaseFit { get; init; } = new(0.35, 0.12, 0.05, 0.05, 0, 0.10);

    [Description("The weights of the five terms of the tension of a kingdom. The tension runs from 0 to their sum, 1 with the defaults (society §4.5).")]
    public TensionWeights Tension { get; init; } = new();

    [Description("The tension from which a kingdom has an opposition. With the default about 4 kingdoms in 10 have an opposition; 0.4 gives 6 in 10 and 0.6 gives 2 in 10 (society §4.5).")]
    [Range(0, double.PositiveInfinity)]
    public double OppositionTension { get; init; } = 0.5;

    [Description("The width of the random part of the tension: a number from minus half this to plus half this is added, drawn per kingdom. 0 makes the tension alone decide (society §4.5).")]
    [Range(0, double.PositiveInfinity)]
    public double TensionJitter { get; init; } = 0.2;

    [Description("The persons a kingdom needs to hold an opposition (society §4.5).")]
    [Range(0, double.PositiveInfinity)]
    public double OppositionMinPersons { get; init; } = 400;

    [Description("Which type opposes which ruler: for each type of the ruling faction, the weight of each type as its opposition. A crown is opposed by a rival house first, a people by another people, a guild by a rival guild, a faith by a sect or by the mages, a free town by a lord who wants it (society §4.6).")]
    public PerFactionType<PerFactionType<double>> Cleavage { get; init; } = new(
        Family: new(3, 2, 2, 2, 1, 2),
        Race: new(2, 3, 1, 1, 1, 1),
        Vocation: new(2, 1, 3, 1, 1, 2),
        Belief: new(2, 1, 1, 3, 3, 1),
        Magic: new(2, 1, 1, 3, 2, 2),
        Place: new(3, 2, 2, 1, 1, 1));

    [Description("Which type of opposition each term of the tension feeds, 0 to 2. The contest has no entry: it feeds every type by its fit (society §4.6).")]
    public TensionFavour Favour { get; init; } = new();

    [Description("The persons a kingdom needs for each lesser faction: a kingdom holds at most its persons divided by this, rounded down (society §4.7).")]
    [Range(1, double.PositiveInfinity)]
    public double PersonsPerLesserFaction { get; init; } = 750;

    [Description("The most lesser factions a kingdom holds (society §4.7).")]
    [Range(0, int.MaxValue)]
    public int MaxLesserFactions { get; init; } = 4;

    [Description("The lowest fit, 0 to 1, with which a kind of lesser faction is taken. A lower number gives more lesser factions (society §4.7).")]
    [Range(0, 1)]
    public double LesserFit { get; init; } = 0.75;

    [Description("The width of the random part of the fit of a kind of lesser faction: a number from minus half this to plus half this is added, drawn per kingdom and kind (society §4.7).")]
    [Range(0, double.PositiveInfinity)]
    public double LesserJitter { get; init; } = 0.1;

    [Description("The weight of the first favourite color of the lead race when a color of a faction is drawn. The second favourite has half of it, the third a third and so on (society §4.9).")]
    [Range(0, double.PositiveInfinity)]
    public double FavouriteColorWeight { get; init; } = 4;

    [Description("The weight of a color that is not a favourite color of the lead race when a color of a faction is drawn. 0 keeps a faction to the favourite colors of its lead race; a higher number gives more factions a color of their own (society §4.9).")]
    [Range(0, double.PositiveInfinity)]
    public double OtherColorWeight { get; init; } = 0.05;

    [Description("What the weight of a color is multiplied by in the draw for the main color when a faction in a lower slot of the kingdom already has it as its main color. With the default 0 no two factions of a kingdom share a main color while there are colors left, so a ruler and its opposition never fly the same banner. 1 lets them share a main color freely (society §4.9).")]
    [Range(0, 1)]
    public double TakenColorFactor { get; init; } = 0;

    [Description("How much the lightness of the secondary color must differ from that of the main color, 0 to 1, so that the one stands out on the other. The lightness of a color is (0.299 R + 0.587 G + 0.114 B) / 255. When no color differs that much, the secondary color is drawn from every other color (society §4.9).")]
    [Range(0, 1)]
    public double ColorContrast { get; init; } = 0.25;

    [Description("The ranges the indices of a kingdom are read through: each index runs from 0 at Low to 1 at High. The defaults are about the 10th and the 90th percentile of generated kingdoms, so a change to the map parameters can call for new ranges (society §4.3).")]
    public FactionIndexRanges Indices { get; init; } = new();
}

[Description("The coat of arms of a kingdom: where its figure comes from, how it is laid out and what the land leans (society §4.11). The colors of a coat use the color weights of the factions.")]
public sealed record ArmsParameters
{
    [Description("The weight of the first favoured kind of fauna of the lead race when the figure of a coat is drawn. The second has half of it, the third a third and so on (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double FavouredWeight { get; init; } = 4;

    [Description("What the weight of a favoured kind of flora is multiplied by, beside a favoured kind of fauna in the same place of its list: most figures on arms are animals (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double FavouredFloraFactor { get; init; } = 0.5;

    [Description("What the weight of a favoured figure of the lead race is multiplied by, beside a favoured kind of fauna in the same place of its list. A figure has no home factor: the sun lives nowhere (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double FavouredFigureFactor { get; init; } = 1;

    [Description("What the weight of a favoured kind is multiplied by when the kind also lives in the kingdom: it is on one or more of its land hamlets in their final form (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double HomeFactor { get; init; } = 2;

    [Description("The weight of a kind of fauna or flora that every land hamlet of the kingdom holds, before the weight of its type. A kind on a tenth of the hamlets has a tenth of it (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double LandWeight { get; init; } = 1.5;

    [Description("How many times a land hamlet of the county of the seat of the ruling faction counts when the share of the hamlets that hold a kind is taken (society §4.11).")]
    [Range(1, double.PositiveInfinity)]
    public double SeatCountyFactor { get; init; } = 2;

    [Description("The weight of the type Critter in the land part of the figure draw (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double CritterWeight { get; init; } = 0.3;

    [Description("The weight of the type Animal in the land part of the figure draw (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double AnimalWeight { get; init; } = 1;

    [Description("The weight of the type Beast in the land part of the figure draw. A beast is on half as many hamlets as an animal (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double BeastWeight { get; init; } = 3;

    [Description("The weight of the type Monster in the land part of the figure draw. A monster is on a quarter as many hamlets as an animal, and only where the Supernatural is high (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double MonsterWeight { get; init; } = 6;

    [Description("The weight of the type Tree in the land part of the figure draw (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double TreeWeight { get; init; } = 0.6;

    [Description("The weight of the type Flower in the land part of the figure draw (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double FlowerWeight { get; init; } = 0.8;

    [Description("The weight of the type Arcane in the land part of the figure draw (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double ArcaneWeight { get; init; } = 3;

    [Description("The weight of every other type of flora in the land part of the figure draw (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double OtherFloraWeight { get; init; } = 0.25;

    [Description("The weight of the symbol of the belief of the ruling faction in the figure draw, when the faction is of the type Belief (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double BeliefWeight { get; init; } = 8;

    [Description("The weight of all the tools of the vocations of the ruling faction together in the figure draw; they share it by their emblem weights (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double VocationWeight { get; init; } = 6;

    [Description("The weight of the wonder of the kingdom in the figure draw, for an uncommon type. A rare type has it times the wonder weight of an uncommon type over its own (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double WonderWeight { get; init; } = 2;

    [Description("The weight of all the figures that name the form of the ruling faction together in the figure draw; they share it alike (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double FormWeight { get; init; } = 3;

    [Description("The weight of the layout with a plain field and one figure (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double OneFigureWeight { get; init; } = 40;

    [Description("The weight of the layout with a plain field, a band and one or three figures (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double BandAndFiguresWeight { get; init; } = 20;

    [Description("The weight of the layout with a plain field and three of one figure (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double ThreeFiguresWeight { get; init; } = 15;

    [Description("The weight of the layout with a parted field and one figure (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double PartedOneFigureWeight { get; init; } = 15;

    [Description("The weight of the layout with a plain field and a band alone (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double BandAloneWeight { get; init; } = 7;

    [Description("The weight of the layout with a parted field alone (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double PartedAloneWeight { get; init; } = 3;

    [Description("The chance that a band has three figures beside it and not one (society §4.11).")]
    [Range(0, 1)]
    public double ThreeBesideBandChance { get; init; } = 0.5;

    [Description("The weight of a straight edge when the line of a band is drawn. Every other line weighs the plain line weight, or its lean where the bearer leans to it (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double StraightLineWeight { get; init; } = 4;

    [Description("The weight of a wavy, a saw-toothed and a battlemented edge that nothing of the bearer leans to (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double PlainLineWeight { get; init; } = 0.3;

    [Description("What water at the seat (a coast, a harbour, a river mouth or a great river) multiplies the weight of a bar, a slanting stripe and a band at the foot by, and the weight of a wavy edge in the place of the plain line weight (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double WaterLean { get; init; } = 4;

    [Description("What high land multiplies the weight of a chevron by, and the weight of a saw-toothed edge in the place of the plain line weight (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double HeightLean { get; init; } = 4;

    [Description("The weight of a battlemented edge, in the place of the plain line weight, when the ruling faction is one of walls (a hold, a merchant republic, a free city, a chartered town) (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double WallLean { get; init; } = 3;

    [Description("A river this large at the seat of the ruling faction, in hamlets drained, counts as water, as a coast, a harbour and a river mouth do. Nearly every seat lies on a navigable river, so the default asks for a great one (society §4.11).")]
    [Range(0, double.PositiveInfinity)]
    public double GreatRiver { get; init; } = 30;

    [Description("The share of the land hamlets of the kingdom in counties of hills or mountains from which the kingdom counts as high land (society §4.11).")]
    [Range(0, 1)]
    public double RoughShare { get; init; } = 0.25;

    [Description("How far the second color of a parted field must be from the first, 0 to 1: the distance of their red, green and blue over the distance from black to white. When no color is that far, the second color is drawn without it (society §4.11).")]
    [Range(0, 1)]
    public double FieldColorDistance { get; init; } = 0.3;
}

[Description("A range an index is read through: 0 at Low and below, 1 at High and above, a straight line between.")]
public sealed record IndexRange(
    [property: Description("The value at and below which the index is 0.")] double Low,
    [property: Description("The value at and above which the index is 1.")] double High);

public sealed record TensionWeights
{
    [Description("Weight of the contest: the land and the races would as well carry another kind of ruler (society §4.5).")]
    [Range(0, double.PositiveInfinity)]
    public double Contest { get; init; } = 0.25;

    [Description("Weight of rough land: hills and mountains shelter those who do not obey (society §4.5).")]
    [Range(0, double.PositiveInfinity)]
    public double RoughLand { get; init; } = 0.20;

    [Description("Weight of a rival seat: a second Prospect on show nearly as good as the best, and far from it (society §4.5).")]
    [Range(0, double.PositiveInfinity)]
    public double RivalSeat { get; init; } = 0.20;

    [Description("Weight of precious finds: silver and lead, gold, gems and pearls (society §4.5).")]
    [Range(0, double.PositiveInfinity)]
    public double PreciousFinds { get; init; } = 0.15;

    [Description("Weight of poor land: Poor Prospects, and rich and poor Prospects side by side (society §4.5).")]
    [Range(0, double.PositiveInfinity)]
    public double PoorLand { get; init; } = 0.20;
}

public sealed record TensionFavour
{
    [Description("Rough land feeds a people and a commune first, then a hill lord and a faith (society §4.6).")]
    public PerFactionType<double> RoughLand { get; init; } = new(1, 2, 0, 1, 0, 2);

    [Description("A rival seat feeds a rival house, the guilds of the second city and its council (society §4.6).")]
    public PerFactionType<double> RivalSeat { get; init; } = new(2, 0, 2, 0, 0, 2);

    [Description("Precious finds feed a rival house and a guild (society §4.6).")]
    public PerFactionType<double> PreciousFinds { get; init; } = new(2, 0, 2, 0, 0, 0);

    [Description("Poor land feeds a sect and a commune first, then a subject people (society §4.6).")]
    public PerFactionType<double> PoorLand { get; init; } = new(0, 1, 0, 2, 0, 2);
}

public sealed record FactionIndexRanges
{
    [Description("Grain: the mean amount of grain on the land of the kingdom (society §4.3).")]
    public IndexRange Grain { get; init; } = new(0.17, 0.45);

    [Description("Half of the index herd: the mean amount of livestock (society §4.3).")]
    public IndexRange Livestock { get; init; } = new(0.33, 0.53);

    [Description("Half of the index herd: the mean amount of horses and pack animals (society §4.3).")]
    public IndexRange Horses { get; init; } = new(0.22, 0.40);

    [Description("Open: the share of the land in Cold steppe, Temperate grassland, Savanna, Cold desert, Hot desert, Thorn scrub and Tundra (society §4.3).")]
    public IndexRange OpenLand { get; init; } = new(0.25, 0.66);

    [Description("Forest: the share of the land in the six forest biomes, Mangrove and Woodland & shrubland (society §4.3).")]
    public IndexRange Forest { get; init; } = new(0.29, 0.69);

    [Description("Cold: the share of the land in Ice & snow, Tundra and Boreal forest (society §4.3).")]
    public IndexRange ColdLand { get; init; } = new(0.1, 0.6);

    [Description("Dry: the share of the land in Hot desert, Cold desert, Cold steppe and Thorn scrub (society §4.3).")]
    public IndexRange DryLand { get; init; } = new(0.1, 0.6);

    [Description("Rough: the share of the land in Hills counties plus 1.5 times the share in Mountains counties (society §4.3).")]
    public IndexRange RoughLand { get; init; } = new(0, 0.45);

    [Description("Half of the index trade: the best Trade factor of a Prospect on show (society §4.3).")]
    public IndexRange TradeFactor { get; init; } = new(0.5, 1);

    [Description("Half of the index trade: the number of Prospects on show with a harbour or a navigable river mouth (society §4.3).")]
    public IndexRange Harbours { get; init; } = new(0, 4);

    [Description("Half of the index wealth: the mean Prosperity factor of the Prospects of the kingdom (society §4.3).")]
    public IndexRange Prosperity { get; init; } = new(0.20, 0.80);

    [Description("Half of the index wealth: the number of Rich Prospects on show (society §4.3).")]
    public IndexRange RichProspects { get; init; } = new(0, 9);

    [Description("Urban: the number of Prospects on show (society §4.3).")]
    public IndexRange ProspectsOnShow { get; init; } = new(6, 19);

    [Description("Ore: the shares of the land with a listed amount of iron ore, copper ore, tin, silver and lead, gold, gems and pearls and salt, added (society §4.3).")]
    public IndexRange Ore { get; init; } = new(0.02, 0.21);

    [Description("Precious: the shares of the land with a listed amount of silver and lead, gold and gems and pearls, added (society §4.3).")]
    public IndexRange Precious { get; init; } = new(0, 0.08);

    [Description("Arcane: the mean over the land of how far the Supernatural field lies above 60, from 0 at 60 to 1 at 100 (society §4.3).")]
    public IndexRange Supernatural { get; init; } = new(0.014, 0.032);

    [Description("People: the persons of the kingdom (society §4.3).")]
    public IndexRange Persons { get; init; } = new(800, 3300);

    [Description("Small: the persons of the kingdom, read the other way round: the index is 1 at Low and below and 0 at High and above (society §4.3).")]
    public IndexRange SmallKingdom { get; init; } = new(300, 1300);

    [Description("Mixed: the share of the largest race in the persons of the kingdom, read the other way round: the index is 1 at Low and below and 0 at High and above (society §4.3).")]
    public IndexRange LargestRace { get; init; } = new(0.24, 0.32);

    [Description("Poor: the share of the Prospects on show that are Poor (society §4.3).")]
    public IndexRange PoorProspects { get; init; } = new(0, 0.5);

    [Description("Uneven: the highest Prosperity factor of a Prospect on show minus the lowest (society §4.3).")]
    public IndexRange UnevenProsperity { get; init; } = new(0.35, 0.89);
}

public sealed record ProspectWeights
{
    [Description("Weight of the resources factor: food, fresh water, building materials and fuel, fish and trade goods on and around the hamlet (§15.3).")]
    public double Resources { get; init; } = 0.3;

    [Description("Weight of the geography factor: buildable ground, waterside and defence (§15.3).")]
    public double Geography { get; init; } = 0.15;

    [Description("Weight of the trade factor: gateways (river mouths, harbours, heads of navigation, confluences) and how much of the kingdom's food is within reach (§15.3).")]
    public double Trade { get; init; } = 0.25;

    [Description("Weight of the climate factor: a comfortable temperature and enough moisture (§15.3).")]
    public double Climate { get; init; } = 0.15;

    [Description("Weight of the prosperity factor: the Prosperity field at the spot (§15.3).")]
    public double Prosperity { get; init; } = 0.15;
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

    [Description("Prosperity index, on a linear scale. Its Distribution is flat: a fifth of the map lies in each of the five bands the field is drawn in, so rich and poor land are as common as middling land. Feeds the resources (whether a resource is there and how much of it, the food too), the Prospect scores, the potential population, the beliefs and the wealth of the households (§9, §14.1, society §3.1, §6).")]
    public FieldParameters Prosperity { get; init; } = new(200, 3, 2, 0.5, 1, 100)
    {
        Distribution = [new(0.2, 20), new(0.4, 40), new(0.6, 60), new(0.8, 80)],
    };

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
