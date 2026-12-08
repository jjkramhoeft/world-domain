namespace model;

/// <summary>
/// A lake. It always sits on a river, so it has a river running in and out. Lakes do not
/// change the height map; they count as fresh water for resources and Prospects.
/// </summary>
/// <param name="Hamlet">The hamlet the lake is placed in.</param>
/// <param name="Centre">The river node position the lake is centred on.</param>
/// <param name="Outline">The outline polygon, star-shaped around the centre.</param>
/// <param name="AreaM2">The area of the outline.</param>
public sealed record Lake(HamletId Hamlet, WorldPoint Centre, IReadOnlyList<WorldPoint> Outline, double AreaM2);
