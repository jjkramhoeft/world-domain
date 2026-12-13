namespace model;

/// <summary>
/// What gave a part of a coat of arms: the answer to "why does it have a ship?"
/// (society-generation.md section 4.11).
/// </summary>
public sealed class ArmsSource : StaticType<ArmsSource>
{
    public static readonly ArmsSource Race = new("race", "Race", "A kind of fauna or flora, or a figure, that the lead race of the bearer holds dear.");
    public static readonly ArmsSource Land = new("land", "Land", "A kind of fauna or flora that lives in the land of the bearer.");
    public static readonly ArmsSource Belief = new("belief", "Belief", "The symbol of the belief the bearer holds.");
    public static readonly ArmsSource Vocation = new("vocation", "Vocation", "A tool of the vocations the bearer gathers.");
    public static readonly ArmsSource Wonder = new("wonder", "Wonder", "The wonder of the kingdom.");
    public static readonly ArmsSource Form = new("form", "Form", "What the bearer is: a crown, a hold, a merchant republic.");
    public static readonly ArmsSource Water = new("water", "Water", "The sea or the river the seat of the bearer lies on.");
    public static readonly ArmsSource Height = new("height", "Height", "The hills or the mountains the seat of the bearer lies in.");

    public string Description { get; }

    private ArmsSource(string id, string name, string description) : base(id, name) =>
        Description = description;
}
