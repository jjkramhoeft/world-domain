namespace model;

/// <summary>How a race stands in a region.</summary>
public sealed class RaceStanding : StaticType<RaceStanding>
{
    public static readonly RaceStanding Absent = new("absent", "Absent", "The race is not a race of the region: it holds none of its potential population.");
    public static readonly RaceStanding Main = new("main", "Main", "One of the largest races of the region by the plain shares.");
    public static readonly RaceStanding Minority = new("minority", "Minority", "A race that holds one of the last places of the region, by its turn or by a draw.");

    public string Description { get; }

    private RaceStanding(string id, string name, string description) : base(id, name) =>
        Description = description;
}
