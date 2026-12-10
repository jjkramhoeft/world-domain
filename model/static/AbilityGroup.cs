namespace model;

/// <summary>
/// The three groups the abilities are in (society-generation.md section 10). A life stage has a
/// factor for each: the body of a child is weaker than its bearing, and the mind of an old
/// person holds longer than its body.
/// </summary>
public sealed class AbilityGroup : StaticType<AbilityGroup>
{
    public static readonly AbilityGroup Body = new("body", "Body", "What the body does: strength, speed, the work of the hands and stamina.");
    public static readonly AbilityGroup Mind = new("mind", "Mind", "What the mind does: reasoning, perception, the feel for living things and for magic.");
    public static readonly AbilityGroup Bearing = new("bearing", "Bearing", "How a person stands before others: its force of personality and its looks.");

    public string Description { get; }

    private AbilityGroup(string id, string name, string description) : base(id, name) =>
        Description = description;
}
