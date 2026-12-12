using model;
using WorldGenerator.Factions;
using WorldGenerator.People;

namespace WorldGenerator.Stages;

/// <summary>
/// The households of a Settled kingdom (society-generation.md section 6): the Housed stage. It
/// reads the kingdom's own Planned and Settled data only: its factions, the surname of its
/// ruling house and its cities, towns and villages.
/// </summary>
public static class HouseholdBuilder
{
    /// <param name="settlements">The cities, towns and villages of the kingdom, by rank.</param>
    public static List<Household> Build(World world, PlanWork plan, IReadOnlyList<Settlement> settlements) =>
        world.HouseholdRules.Build(
            plan.Kingdom, plan.Factions.Factions, settlements, plan.Naming?.RulingHouse,
            plan.WealthHamlets.Count > 0 ? plan.WealthHamlets : null, world.Parameters.Planning.Wonders.WealthFactor);
}

/// <summary>
/// The persons of a Housed kingdom (society-generation.md section 7): the Peopled stage. It
/// reads the kingdom's own households, factions and settlements, and of the Prospect of each
/// settlement whether it is on water.
/// </summary>
public static class PeopleBuilder
{
    /// <param name="settlements">The cities, towns and villages of the kingdom, by rank.</param>
    /// <returns>The persons of each household, in the order of the households.</returns>
    public static IReadOnlyList<IReadOnlyList<Person>> Build(
        World world, PlanWork plan, IReadOnlyList<Settlement> settlements, IReadOnlyList<Household> households) =>
        world.PersonRules.Build(households, plan.Factions.Factions, PlacesOf(plan, settlements));

    /// <summary>What the persons read of each settlement of the kingdom.</summary>
    public static IReadOnlyDictionary<SettlementId, HouseholdPlace> PlacesOf(PlanWork plan, IReadOnlyList<Settlement> settlements) =>
        settlements.ToDictionary(
            s => s.Id,
            s => new HouseholdPlace(
                PersonRules.TierOf(s), FactionRules.OnWater(plan.Prospects[s.Slot]), WonderAbilitiesAt(plan, s.Hamlet)));

    /// <summary>
    /// What the wonder of the kingdom adds to the abilities of the persons living in a hamlet
    /// (map-generation.md section 20.5): those of its type in the county of the wonder, null elsewhere.
    /// </summary>
    public static IReadOnlyDictionary<Ability, int>? WonderAbilitiesAt(PlanWork plan, HamletId hamlet) =>
        plan.Wonder is { Type.Abilities.Count: > 0 } wonder
        && plan.CountyOfHamlet.TryGetValue(hamlet.Coord.Key, out var county) && county == wonder.County.Coord
            ? wonder.Type.Abilities
            : null;
}
