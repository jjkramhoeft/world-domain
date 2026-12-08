using WorldGenerator.Settlements;

namespace WorldGenerator.Stages;

/// <summary>
/// The cities, towns and villages of a Planned kingdom (society-generation.md section 5.2). They belong
/// to the Settled stage, but they read the kingdom's own Planned data only: its Prospects on
/// show with their races and their names, its potential population and the seat of its ruling
/// faction.
/// </summary>
public static class SettlementBuilder
{
    public static KingdomSettlements Build(World world, PlanWork plan)
    {
        var sites = new List<SettlementSite>();
        for (var i = 0; i < plan.Prospects.Length; i++)
        {
            var prospect = plan.Prospects[i];
            if (!prospect.OnShow) continue;
            var place = plan.Places[i];
            sites.Add(new SettlementSite(
                i, plan.Names[i].Name, prospect.Hamlet, prospect.For, place.Races,
                world.PopulationRules.SettlementWeights(plan.Races, place.Around)));
        }
        var capital = plan.Factions.Ruling?.Seat;
        return world.SettlementRules.Build(plan.Kingdom, plan.Races, sites, capital);
    }
}
