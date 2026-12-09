namespace WorldGenerator.Cells;

public sealed partial class CellMap
{
    /// <summary>
    /// How many entries the caches of the cell map hold, over all of them. The caches are keyed
    /// by cell, at the three levels, so they grow with the land that was looked at.
    /// </summary>
    internal int CachedEntries =>
        _countyOwner.Count + _hamletOwner.Count + _ownedCountyCells.Count + _ownedHamletCells.Count
        + _oceanSeeds.Count + _flags.Count + _linksProcessed.Count + _flagsReady.Count
        + _oceanAfter.Sum(d => d.Count) + _expansionPicks.Sum(d => d.Count)
        + _countyMergeChosen.Count + _countyTarget.Count + _countyRoot.Count
        + _hamletMergeChosen.Count + _hamletTarget.Count + _hamletRoot.Count
        + _info.Count + _drawnCountyCells.Count + _coastalHamletCell.Count
        + _kingdomHamlets.Count + _bay.Count
        + Kingdoms.CachedEntries + Counties.CachedEntries + Hamlets.CachedEntries;

    /// <summary>
    /// Clears every cache. They are cleared as one, never one by one: the flags of the oceans are
    /// filled kingdom by kingdom, and a half-cleared set would say a kingdom is done when its
    /// cells are gone. Every answer is a pure function of the foundation, so it is made again.
    /// A cleared dictionary keeps its storage, so each is trimmed too: the storage is more than half of the memory.
    /// </summary>
    internal void ClearCaches()
    {
        _countyOwner.Clear();
        _countyOwner.TrimExcess();
        _hamletOwner.Clear();
        _hamletOwner.TrimExcess();
        _ownedCountyCells.Clear();
        _ownedCountyCells.TrimExcess();
        _ownedHamletCells.Clear();
        _ownedHamletCells.TrimExcess();
        _oceanSeeds.Clear();
        _oceanSeeds.TrimExcess();
        _flags.Clear();
        _flags.TrimExcess();
        _linksProcessed.Clear();
        _linksProcessed.TrimExcess();
        _flagsReady.Clear();
        _flagsReady.TrimExcess();
        foreach (var d in _oceanAfter)
        {
            d.Clear();
            d.TrimExcess();
        }
        foreach (var d in _expansionPicks)
        {
            d.Clear();
            d.TrimExcess();
        }
        _countyMergeChosen.Clear();
        _countyMergeChosen.TrimExcess();
        _countyTarget.Clear();
        _countyTarget.TrimExcess();
        _countyRoot.Clear();
        _countyRoot.TrimExcess();
        _hamletMergeChosen.Clear();
        _hamletMergeChosen.TrimExcess();
        _hamletTarget.Clear();
        _hamletTarget.TrimExcess();
        _hamletRoot.Clear();
        _hamletRoot.TrimExcess();
        _info.Clear();
        _info.TrimExcess();
        _drawnCountyCells.Clear();
        _drawnCountyCells.TrimExcess();
        _coastalHamletCell.Clear();
        _coastalHamletCell.TrimExcess();
        _kingdomHamlets.Clear();
        _kingdomHamlets.TrimExcess();
        _bay.Clear();
        _bay.TrimExcess();
        Kingdoms.ClearCache();
        Counties.ClearCache();
        Hamlets.ClearCache();
    }
}
