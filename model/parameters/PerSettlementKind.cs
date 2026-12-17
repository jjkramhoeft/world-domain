using System.ComponentModel;

namespace model;

/// <summary>One value per kind of settlement.</summary>
public sealed record PerSettlementKind<T>(
    [property: Description("Value for a village.")] T Village,
    [property: Description("Value for a town.")] T Town,
    [property: Description("Value for a city. The capital is one.")] T City)
{
    public T this[SettlementKind kind] =>
        kind == SettlementKind.Village ? Village
        : kind == SettlementKind.Town ? Town
        : kind == SettlementKind.City ? City
        : throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
}
