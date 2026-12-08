namespace model;

/// <summary>
/// A stub for the middle-level entity in the game world domain. A kingdom contains counties, which contain hamlets.
/// (In earlier versions the class County was named Zone or ElevationZone)
/// </summary>
public class County
{
    public string? Name { get; set; }
    public Elevation? Elevation { get; set; }
    public List<Hamlet> Hamlets { get; set; }

    public County()
    {
        Name = null;
        Elevation = null;
        Hamlets = [];
    }
}