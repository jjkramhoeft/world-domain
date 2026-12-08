namespace model;

/// <summary>
/// A stub for the bottom-level entity in the game world domain. A kingdom contains counties, which contain hamlets.
/// (In earlier versions the class Hamlet was named Cell)
/// </summary>
public class Hamlet
{
    public string? Name { get; set; }
    public Biome? Biome { get; set; }

    public Hamlet()
    {
        Name = null;
        Biome = null;
    }
}