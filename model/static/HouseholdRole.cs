namespace model;

/// <summary>The position of a person in its household (society-generation.md section 7).</summary>
public sealed class HouseholdRole : StaticType<HouseholdRole>
{
    public static readonly HouseholdRole Head = new("head", "Head", "The head of the household. Every household has exactly one.");
    public static readonly HouseholdRole Spouse = new("spouse", "Spouse", "The husband or the wife of the head.");
    public static readonly HouseholdRole Child = new("child", "Child", "A child of the head.");
    public static readonly HouseholdRole Parent = new("parent", "Parent", "The father or the mother of the head.");
    public static readonly HouseholdRole Sibling = new("sibling", "Sibling", "A brother or a sister of the head.");
    public static readonly HouseholdRole Servant = new("servant", "Servant", "A servant: of the household, not of the family.");

    public string Description { get; }

    private HouseholdRole(string id, string name, string description) : base(id, name) =>
        Description = description;
}
