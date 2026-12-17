using model;

/// <summary>The fortune of a household in words, for the info of the map demo. No rule reads it.</summary>
public static class Fortunes
{
    /// <summary>What moved the wealth of a household a level, in a line; null for a household whose wealth was not moved.</summary>
    public static string? Of(Household household)
    {
        if (household.Fortune is not { } fortune) return null;
        var trade = household.HeadVocation?.Name.ToLowerInvariant() ?? "head";
        var what = fortune.Resource is { } resource ? resource.Name.ToLowerInvariant() : "trade";
        return fortune.Up
            ? $"A level richer: the place is good in {what} for a {trade}"
            : $"A level poorer: the place is short of {what} for a {trade}";
    }
}
