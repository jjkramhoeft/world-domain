namespace model;

/// <summary>
/// A county cell as it is when its kingdom is Sited: the Voronoi site of one square of the county
/// grid, with the facts drawn for it from the foundation alone.
/// </summary>
/// <param name="Id">The coordinate in the county grid. It never changes.</param>
/// <param name="Site">The Voronoi site.</param>
/// <param name="Owner">The kingdom that contains the site. Derived, not part of the identity.</param>
/// <param name="Elevation">The initial type: Ocean for an ocean seed, else the land type drawn by weight.</param>
/// <param name="Bedrock">The bedrock drawn by the weights of the elevation type; null for an ocean seed.</param>
/// <param name="IsOceanSeed">One of the county cells its kingdom chose as ocean seeds.</param>
/// <param name="Links">The determined number of ocean links (0, 1 or 2). 0 for a cell that is not an ocean seed.</param>
/// <param name="Expansions">The determined number of land neighbours the cell converts in each expansion pass, if it expands in that pass.</param>
/// <param name="MergesAway">One of the county cells its kingdom chose to merge into a neighbour.</param>
public sealed record CountyCell(
    CountyCellId Id,
    WorldPoint Site,
    KingdomId Owner,
    Elevation Elevation,
    Bedrock? Bedrock,
    bool IsOceanSeed,
    int Links,
    IReadOnlyList<int> Expansions,
    bool MergesAway);

/// <summary>A hamlet cell as it is when its kingdom is Sited.</summary>
/// <param name="Id">The coordinate in the hamlet grid. It never changes.</param>
/// <param name="Site">The Voronoi site.</param>
/// <param name="Owner">The county cell that contains the site. Derived, not part of the identity.</param>
/// <param name="MergesAway">One of the hamlet cells its county cell chose to merge into a neighbour.</param>
public sealed record HamletCell(
    HamletCellId Id,
    WorldPoint Site,
    CountyCellId Owner,
    bool MergesAway);

/// <summary>
/// What the Sited function yields for a kingdom. It needs the foundation only and is never persisted.
/// </summary>
/// <param name="Id">The coordinate in the kingdom grid.</param>
/// <param name="Site">The Voronoi site of the kingdom.</param>
/// <param name="CountyCells">The county cells the kingdom owns, in grid order.</param>
/// <param name="HamletCells">The hamlet cells owned by those county cells, per county cell in grid order.</param>
/// <param name="CountyMergers">The determined number of county mergers of the kingdom.</param>
public sealed record SitedKingdom(
    KingdomId Id,
    WorldPoint Site,
    IReadOnlyList<CountyCell> CountyCells,
    IReadOnlyList<HamletCell> HamletCells,
    int CountyMergers)
{
    public IEnumerable<CountyCell> OceanSeeds => CountyCells.Where(c => c.IsOceanSeed);
}
