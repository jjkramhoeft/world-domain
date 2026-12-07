namespace model;

/// <summary>
/// The types of fauna.
/// </summary>
public sealed class FaunaType : StaticType<FaunaType>
{
    public static readonly FaunaType Critter = new("critter", "Critter", "Small animals: harmless, a nuisance, or useful in a small way.");

    public static readonly FaunaType Animal = new("animal", "Animal", "Ordinary wildlife and livestock, fish included.");

    public static readonly FaunaType Beast = new("beast", "Beast", "Large or dangerous natural creatures.");

    public static readonly FaunaType Monster = new("monster", "Monster", "Supernatural or legendary creatures.");

    public string Description { get; }

    private FaunaType(string id, string name, string description) : base(id, name) =>
        Description = description;
}
