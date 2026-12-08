using model;
using WorldGenerator.Cells;

namespace WorldGenerator.Stages;

/// <summary>The Sited function and the Outlined stage, as domain records read off the cell map.</summary>
internal static class OutlineBuilder
{
    /// <summary>What the Sited function yields for a kingdom. It needs the foundation only.</summary>
    public static SitedKingdom Sited(CellMap cells, GridCoord kingdom)
    {
        var countyCells = new List<CountyCell>();
        var hamletCells = new List<HamletCell>();
        foreach (var z in cells.OwnedCountyCells(kingdom))
        {
            var seed = cells.IsOceanSeed(z);
            var expansions = new int[cells.ExpansionPasses];
            for (var p = 1; p <= cells.ExpansionPasses; p++) expansions[p - 1] = cells.ExpansionCount(z, p);
            countyCells.Add(new CountyCell(
                new CountyCellId(z),
                cells.Counties.Site(z),
                new KingdomId(kingdom),
                seed ? Elevation.Ocean : cells.LandType(z),
                seed ? null : cells.BedrockOfCell(z),
                seed,
                seed ? cells.LinkCount(z) : 0,
                expansions,
                cells.IsChosenForCountyMerger(z)));

            foreach (var p in cells.OwnedHamletCells(z))
                hamletCells.Add(new HamletCell(
                    new HamletCellId(p),
                    cells.Hamlets.Site(p),
                    new CountyCellId(z),
                    cells.IsChosenForHamletMerger(p)));
        }
        return new SitedKingdom(
            new KingdomId(kingdom),
            cells.Kingdoms.Site(kingdom),
            countyCells,
            hamletCells,
            cells.CountyMergerCount(kingdom));
    }

    /// <summary>A kingdom at the Outlined stage: its counties linked, expanded and merged, and its sea access.</summary>
    public static Kingdom Outline(CellMap cells, GridCoord kingdom)
    {
        var drawn = cells.CountyCellsDrawnIn(kingdom);
        var counties = drawn
            .GroupBy(cells.CountyRoot)
            .OrderBy(g => g.Key.Key)
            .Select(g => new County
            {
                Id = new CountyId(new CountyCellId(g.Key)),
                Kingdom = new KingdomId(kingdom),
                Cells = g.OrderBy(c => c.Key).Select(c => new CountyCellId(c)).ToList(),
                Elevation = cells.CountyElevation(g.Key),
                Bedrock = cells.CountyBedrock(g.Key),
            })
            .ToList();
        return new Kingdom
        {
            Id = new KingdomId(kingdom),
            Stage = KingdomStage.Outlined,
            Counties = counties,
            HasSeaAccess = HasSeaAccess(cells, kingdom),
        };
    }

    /// <summary>An ocean county touches the land of the kingdom. The ocean county can belong to a neighbouring kingdom.</summary>
    public static bool HasSeaAccess(CellMap cells, GridCoord kingdom)
    {
        foreach (var z in cells.CountyCellsDrawnIn(kingdom))
        {
            if (cells.IsOceanCounty(z)) continue;
            foreach (var nb in cells.Counties.Neighbours(z))
                if (cells.IsOceanCounty(nb)) return true;
        }
        return false;
    }
}
