namespace model;

/// <summary>What an opposition stands on: the largest weighted term of the tension (society-generation.md section 4.6).</summary>
public sealed class OppositionGround : StaticType<OppositionGround>
{
    public static readonly OppositionGround Contest = new("contest", "Contest", "The land and the races would as well carry another kind of ruler.");
    public static readonly OppositionGround RoughLand = new("roughLand", "Rough land", "Hills and mountains shelter those who do not obey.");
    public static readonly OppositionGround RivalSeat = new("rivalSeat", "Rival seat", "A second city nearly as good as the first, and far from it.");
    public static readonly OppositionGround PreciousFinds = new("preciousFinds", "Precious finds", "Silver, gold and gems pay for a rising and are worth one.");
    public static readonly OppositionGround PoorLand = new("poorLand", "Poor land", "Poor Prospects, and rich and poor Prospects side by side.");

    public string Description { get; }

    private OppositionGround(string id, string name, string description) : base(id, name) =>
        Description = description;
}
