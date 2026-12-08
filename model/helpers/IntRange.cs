using System.ComponentModel;

namespace model;

/// <summary>A range of whole numbers, both ends inclusive.</summary>
/// <param name="Min">Smallest value, inclusive.</param>
/// <param name="Max">Largest value, inclusive.</param>
public sealed record IntRange(
    [property: Description("Smallest count, inclusive.")] int Min,
    [property: Description("Largest count, inclusive.")] int Max)
{
    public bool Contains(int value) => value >= Min && value <= Max;
}
