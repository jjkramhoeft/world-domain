namespace model;

/// <summary>
/// A stub for the middle-level entity in the game world domain. A kingdom contains counties, which contain parishes.
/// </summary>
public class County
{
    public string Name { get; set; }
    public Elevation? Elevation { get; set; }
    public List<Parish> Parishes { get; set; }

    public County()
    {
        Name = "unnamed";
        Elevation = null;
        Parishes = [];
    }
}