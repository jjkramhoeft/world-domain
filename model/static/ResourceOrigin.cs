namespace model;

/// <summary>Where the amount of a resource in a hamlet comes from.</summary>
public sealed class ResourceOrigin : StaticType<ResourceOrigin>
{
    public static readonly ResourceOrigin Potential = new("potential", "Potential", "What the land can yield.");
    public static readonly ResourceOrigin Deposit = new("deposit", "Deposit", "A rare find that often needs to be mined.");

    public string Description { get; }

    private ResourceOrigin(string id, string name, string description) : base(id, name) =>
        Description = description;
}
