namespace model;

/// <summary>The amount of one resource in a hamlet, in [0, 1], with its variant ("grain: rye").</summary>
/// <param name="Amount">The amount, in [0, 1].</param>
/// <param name="Variant">The name of the variant of the resource, as <see cref="Resource.Variant"/> finds it; null without one.</param>
public readonly record struct ResourceAmount(double Amount, string? Variant)
{
    /// <summary>A resource is listed for a hamlet when its amount is at least this.</summary>
    public const double ListedAmount = 0.25;

    private readonly ResourceOrigin? origin;

    public ResourceAmount(double amount, string? variant, ResourceOrigin origin) : this(amount, variant) =>
        this.origin = origin;

    /// <summary>A potential or a deposit. An amount that was never set is a potential of 0.</summary>
    public ResourceOrigin Origin => origin ?? ResourceOrigin.Potential;

    public bool IsListed => Amount >= ListedAmount;
}

/// <summary>
/// The resources of one hamlet: an amount and a variant for each of the 27 raw resources, in the
/// order of <see cref="Resource.All"/>, and the two summary numbers (map-generation.md section 14.5).
/// </summary>
public sealed record HamletResources(IReadOnlyList<ResourceAmount> Amounts, double Food, double Wealth)
{
    public static HamletResources None { get; } =
        new(new ResourceAmount[Resource.All.Count], 0, 0);

    public ResourceAmount this[Resource resource] => Amounts[resource.Index];

    public double AmountOf(Resource resource) => Amounts[resource.Index].Amount;

    /// <summary>The resources with an amount of at least 0.25.</summary>
    public IEnumerable<(Resource Resource, ResourceAmount Amount)> Listed =>
        Resource.All.Select(r => (r, Amounts[r.Index])).Where(x => x.Item2.IsListed);
}
