namespace model;

/// <summary>
/// A stub for a Faction. An organized group of people with a common purpose, typically in a political context.
/// </summary>
public class Faction
{
    public string? Name { get; set; }
    public FactionForm? Form { get; set; }
    public FactionType? Type { get; set; }
    public FactionRole? Role { get; set; }

    public Faction()
    {
        Name = null;
        Form = null;
        Type = null;
        Role = null;
    }
}