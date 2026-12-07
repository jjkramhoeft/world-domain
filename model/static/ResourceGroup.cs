namespace model;

/// <summary>
/// The group a resource belongs to. Resources are split in groups to make trade and the
/// calculation of needs more manageable. Five groups hold only produced goods: nothing in them is
/// generated with the map.
/// </summary>
public sealed class ResourceGroup : StaticType<ResourceGroup>
{
    public static readonly ResourceGroup Food = new("food", "Food");
    public static readonly ResourceGroup Materials = new("materials", "Materials");
    public static readonly ResourceGroup Fuel = new("fuel", "Fuel");
    public static readonly ResourceGroup Luxuries = new("luxuries", "Luxuries");
    public static readonly ResourceGroup Metals = new("metals", "Metals");
    public static readonly ResourceGroup Animals = new("animals", "Animals");
    public static readonly ResourceGroup Building = new("building", "Building", isOnlyProduced: true);
    public static readonly ResourceGroup Tools = new("tools", "Tools", isOnlyProduced: true);
    public static readonly ResourceGroup Gear = new("gear", "Gear", isOnlyProduced: true);
    public static readonly ResourceGroup Weapons = new("weapons", "Weapons", isOnlyProduced: true);
    public static readonly ResourceGroup Clothing = new("clothing", "Clothing", isOnlyProduced: true);

    /// <summary>True when the group holds only produced goods: no <see cref="Resource"/> is in it.</summary>
    public bool IsOnlyProduced { get; }

    private ResourceGroup(string id, string name, bool isOnlyProduced = false) : base(id, name) =>
        IsOnlyProduced = isOnlyProduced;
}
