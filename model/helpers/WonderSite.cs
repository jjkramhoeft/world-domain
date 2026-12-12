namespace model;

/// <summary>What a wonder asks of the height of its hamlet against the hamlets around it (map-generation.md section 20.2).</summary>
public enum WonderRelief
{
    /// <summary>Nothing.</summary>
    None,
    /// <summary>Of the hamlets that fit, the highest is taken.</summary>
    Highest,
    /// <summary>Of the hamlets that fit, the one that stands highest over its lowest neighbour is taken.</summary>
    Steepest,
    /// <summary>The hamlet is higher than every neighbouring land hamlet.</summary>
    Summit,
    /// <summary>The hamlet is lower than two neighbouring land hamlets on opposite sides of it.</summary>
    Pass,
}

/// <summary>
/// What a type of wonder needs of a hamlet (map-generation.md section 20.2): the biome of the
/// hamlet, the elevation and the bedrock of its county, its water and its height. A list that is
/// empty asks for nothing. A hamlet fits when it meets every need, or every need of <see cref="Or"/>.
/// </summary>
public sealed record WonderSite
{
    /// <summary>The bedrock of the county is one of these.</summary>
    public IReadOnlyList<Bedrock> Bedrocks { get; init; } = [];
    /// <summary>The bedrock of the county is none of these.</summary>
    public IReadOnlyList<Bedrock> NotBedrocks { get; init; } = [];
    /// <summary>The elevation of the county is one of these.</summary>
    public IReadOnlyList<Elevation> Elevations { get; init; } = [];
    /// <summary>The final biome of the hamlet is one of these.</summary>
    public IReadOnlyList<Biome> Biomes { get; init; } = [];
    /// <summary>The final biome of the hamlet is none of these.</summary>
    public IReadOnlyList<Biome> NotBiomes { get; init; } = [];

    /// <summary>True: a coastal hamlet. False: not a coastal hamlet. Null: either.</summary>
    public bool? Coastal { get; init; }
    /// <summary>The hamlet borders a bay.</summary>
    public bool Harbour { get; init; }
    /// <summary>The hamlet holds a lake.</summary>
    public bool Lake { get; init; }
    /// <summary>The river of the hamlet drains at least this many hamlets: any river with a number just above 0, 8 a navigable one, 80 a large one.</summary>
    public double RiverAtLeast { get; init; }
    /// <summary>The river of the hamlet drains fewer hamlets than this; null for no limit.</summary>
    public double? RiverBelow { get; init; }
    /// <summary>The hamlet has no river.</summary>
    public bool NoRiver { get; init; }
    /// <summary>A river that drains at least this many hamlets reaches the sea in the hamlet.</summary>
    public double MouthAtLeast { get; init; }

    /// <summary>The supernatural power of the hamlet (0 to 1) is above this; null for no need.</summary>
    public double? PowerAbove { get; init; }
    /// <summary>The supernatural power of the hamlet is 1.</summary>
    public bool FullPower { get; init; }
    /// <summary>The Prosperity of the hamlet (0 to 1) is below this: land that people have left alone.</summary>
    public double? ProsperityBelow { get; init; }
    /// <summary>The Prosperity of the hamlet (0 to 1) is above this: land that people have kept.</summary>
    public double? ProsperityAbove { get; init; }

    /// <summary>The county borders a land county with one of these elevations.</summary>
    public IReadOnlyList<Elevation> BesideElevations { get; init; } = [];
    /// <summary>The county borders no land county with one of these elevations.</summary>
    public IReadOnlyList<Elevation> NotBesideElevations { get; init; } = [];
    /// <summary>The county borders a land county on this bedrock.</summary>
    public Bedrock? BesideBedrock { get; init; }

    /// <summary>What the wonder asks of the height of the hamlet.</summary>
    public WonderRelief Relief { get; init; }
    /// <summary>A tropical highland: warm at sea level and temperate after the cooling by height.</summary>
    public bool TropicalHighland { get; init; }

    /// <summary>Another site the wonder takes as well.</summary>
    public WonderSite? Or { get; init; }
}

/// <summary>One way the places of a type of wonder differ: a name and what an instance draws from.</summary>
/// <param name="Name">What varies, such as "The stone".</param>
/// <param name="Options">What it can be. A place draws one.</param>
public sealed record WonderVariantSlot(string Name, IReadOnlyList<string> Options);

/// <summary>What a wonder has drawn for one of the variant slots of its type.</summary>
public readonly record struct WonderVariant(string Name, string Option);

/// <summary>A resource a wonder gives its hamlet. It is the wonder's own: the resources of the hamlet are not changed.</summary>
/// <param name="Variant">The name of the variant, as <see cref="Resource.Variant"/> finds it; null without one.</param>
public readonly record struct WonderResource(Resource Resource, string? Variant, double Amount);
