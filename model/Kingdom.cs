namespace model;

/// <summary>
/// A stub for the top-level entity in the game world domain. A kingdom contains counties, which contain hamlets.
/// (In earlier versions the class Kingdom was named Region)
/// </summary>
public class Kingdom
{
    public string? Name { get; set; }
    public List<County> Counties { get; set; }
    public Color? Color { get; set; }

    public Kingdom()
    {
        Name = null;
        Counties = [];
        Color = null;
    }
}