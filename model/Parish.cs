namespace model;

/// <summary>
/// A stub for the bottom-level entity in the game world domain. A kingdom contains counties, which contain parishes.
/// </summary>
public class Parish
{
    public string Name { get; set; }
    public Biome? Biome { get; set; }

    public Parish()
    {
        Name = "unnamed";
        Biome = null;
    }
}