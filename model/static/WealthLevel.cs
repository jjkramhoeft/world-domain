namespace model;

/// <summary>
/// The wealth of a household, lowest first (society-generation.md section 6). A household shares
/// its wealth. A level fits the standing of a vocation: Destitute 1, Poor 2, Common 3,
/// Comfortable 4 and Rich 5 and 6.
/// </summary>
public sealed class WealthLevel : StaticType<WealthLevel>
{
    public static readonly WealthLevel Destitute = new("destitute", "Destitute", 0, "Lives on alms or outside the law.");
    public static readonly WealthLevel Poor = new("poor", "Poor", 1, "Sells unskilled labour and owns no tools of a trade.");
    public static readonly WealthLevel Common = new("common", "Common", 2, "Holds land or a simple trade.");
    public static readonly WealthLevel Comfortable = new("comfortable", "Comfortable", 3, "A skilled trade, a shop or a small office.");
    public static readonly WealthLevel Rich = new("rich", "Rich", 4, "Capital, learning, high office or rule.");

    /// <summary>The place of the level, from 0 (Destitute) up: a higher value is a wealthier household.</summary>
    public int Value { get; }

    public string Description { get; }

    private WealthLevel(string id, string name, int value, string description) : base(id, name) =>
        (Value, Description) = (value, description);
}
