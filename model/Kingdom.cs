namespace model;

/// <summary>
/// The top-level entity in the game world domain, the size of a Middle Ages European kingdom
/// (128 km by 128 km by default). A kingdom contains counties, which contain hamlets.
/// (In earlier versions the class Kingdom was named Region)
/// </summary>
/// <remarks>
/// The kingdom is the generation unit of the map: rivers, lakes and the height map are calculated
/// one kingdom at a time, and the kingdom is what moves through the stages. Everything it holds
/// is derived data: a pure function of the foundation, which can be evicted and recomputed.
/// </remarks>
public class Kingdom
{
    /// <summary>The coordinate of the kingdom in the kingdom grid.</summary>
    public KingdomId Id { get; set; }

    /// <summary>How far the generation has taken the kingdom. A stored kingdom starts at Outlined.</summary>
    public KingdomStage Stage { get; set; }

    /// <summary>Not generated yet.</summary>
    public string? Name { get; set; }

    /// <summary>Not generated yet.</summary>
    public Color? Color { get; set; }

    /// <summary>
    /// The counties whose root cell the kingdom owns, land and ocean, sorted by key. From the
    /// Outlined stage on.
    /// </summary>
    public List<County> Counties { get; set; }

    /// <summary>
    /// An ocean county touches the land of the kingdom. The ocean county can belong to a
    /// neighbouring kingdom. A kingdom without sea access is landlocked.
    /// </summary>
    public bool HasSeaAccess { get; set; }

    /// <summary>The rivers of the kingdom. From the Detailed stage on.</summary>
    public Rivers? Rivers { get; set; }

    /// <summary>The lakes of the kingdom. From the Detailed stage on.</summary>
    public List<Lake> Lakes { get; set; }

    /// <summary>The height map of the kingdom. From the Elevated stage on.</summary>
    public HeightMap? HeightMap { get; set; }

    public Kingdom()
    {
        Stage = KingdomStage.Outlined;
        Name = null;
        Counties = [];
        Color = null;
        Lakes = [];
    }

    public IEnumerable<County> LandCounties => Counties.Where(c => !c.IsOcean);
    public IEnumerable<County> OceanCounties => Counties.Where(c => c.IsOcean);

    /// <summary>The hamlets of all counties of the kingdom, land and ocean. Empty before the Detailed stage.</summary>
    public IEnumerable<Hamlet> Hamlets => Counties.SelectMany(c => c.Hamlets);
}
