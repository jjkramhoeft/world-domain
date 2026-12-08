namespace model;

/// <summary>One stretch of a route of the travel network: a line of points of one kind.</summary>
public sealed record TravelStretch(TravelLink Kind, IReadOnlyList<WorldPoint> Points);
