namespace model;

/// <summary>
/// The middle-level entity in the game world domain (32 km by default): one or more county cells
/// that have merged. A kingdom contains counties, which contain hamlets. A county is the unit of
/// land and ocean. It takes everything from its root cell: ocean or land, the kingdom, the
/// elevation and the bedrock.
/// (In earlier versions the class County was named Zone or ElevationZone)
/// </summary>
public class County
{
    /// <summary>The identity of the root cell: the cell the others have merged into.</summary>
    public CountyId Id { get; init; }

    /// <summary>The kingdom that owns the root cell.</summary>
    public KingdomId Kingdom { get; init; }

    /// <summary>Not generated yet.</summary>
    public string? Name { get; init; }

    /// <summary>Ocean, or the land elevation of the root cell.</summary>
    public Elevation? Elevation { get; init; }

    /// <summary>The bedrock of the root cell; null for an ocean county.</summary>
    public Bedrock? Bedrock { get; init; }

    /// <summary>All county cells with this root, sorted by key. They can be owned by other kingdoms.</summary>
    public IReadOnlyList<CountyCellId> Cells { get; init; }

    /// <summary>The hamlets of the county, sorted by key. From the Detailed stage of the kingdom on.</summary>
    public IReadOnlyList<Hamlet> Hamlets { get; internal set; }

    public County()
    {
        Name = null;
        Elevation = null;
        Bedrock = null;
        Cells = [];
        Hamlets = [];
    }

    public bool IsOcean => Elevation == model.Elevation.Ocean;
}
