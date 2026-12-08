using System.ComponentModel;

namespace model;

/// <summary>One value per wealth level.</summary>
public sealed record PerWealthLevel<T>(
    [property: Description("Value for a Destitute household: it lives on alms or outside the law.")] T Destitute,
    [property: Description("Value for a Poor household: unskilled labour.")] T Poor,
    [property: Description("Value for a Common household: land or a simple trade.")] T Common,
    [property: Description("Value for a Comfortable household: a skilled trade, a shop or a small office.")] T Comfortable,
    [property: Description("Value for a Rich household: capital, learning, high office or rule.")] T Rich)
{
    public T this[WealthLevel level] =>
        level == WealthLevel.Destitute ? Destitute
        : level == WealthLevel.Poor ? Poor
        : level == WealthLevel.Common ? Common
        : level == WealthLevel.Comfortable ? Comfortable
        : level == WealthLevel.Rich ? Rich
        : throw new ArgumentOutOfRangeException(nameof(level), level, null);
}
