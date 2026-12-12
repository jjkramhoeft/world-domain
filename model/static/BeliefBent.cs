namespace model;

/// <summary>
/// What a belief is about (society-generation.md section 11.1): what God is, how a person is to
/// live, or how people are to be ordered.
/// </summary>
public sealed class BeliefBent : StaticType<BeliefBent>
{
    public static readonly BeliefBent Mystery = new(
        "mystery", "Mystery",
        "The belief is about what God is. It has temples, rites and seers, and its quarrels are about the nature of God.");
    public static readonly BeliefBent Practice = new(
        "practice", "Practice",
        "The belief is about how a person is to live. It has rules, vows, fasts and teachers, and God is honoured by what one does.");
    public static readonly BeliefBent Doctrine = new(
        "doctrine", "Doctrine",
        "The belief is about how people are to be ordered. It has halls and schools more than temples. God is a word for the idea, or is not spoken of, and the belief could be taken for a party.");

    public string Description { get; }

    private BeliefBent(string id, string name, string description) : base(id, name) => Description = description;
}
