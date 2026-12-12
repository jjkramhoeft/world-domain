namespace model;

/// <summary>A belief in a kingdom: how much of the kingdom it could hold.</summary>
/// <param name="Belief">The belief.</param>
/// <param name="Share">Its share of the kingdom, 0 to 1. The shares of a kingdom and its unbound share sum to 1.</param>
public sealed record KingdomBelief(Belief Belief, double Share);

/// <summary>
/// The holy place of a belief, in its kingdom of origin (society-generation.md section 11.4).
/// It is told, not shaped: it is laid onto a wonder, a city or a town, and renames nothing.
/// </summary>
/// <param name="Belief">The belief.</param>
/// <param name="Hamlet">The hamlet it stands in.</param>
/// <param name="AtWonder">It stands at the wonder of the kingdom. Otherwise at the city or the town of the hamlet.</param>
public sealed record HolyPlace(BeliefId Belief, HamletId Hamlet, bool AtWonder);

/// <summary>A temple or a shrine of a belief in a city or a town (society-generation.md section 11.6).</summary>
/// <param name="Belief">The belief.</param>
/// <param name="Kind">A temple or a shrine.</param>
/// <param name="Name">Its name, as it stands in a sentence: "the Temple of the Even Scale".</param>
/// <param name="Households">How many households of the place hold the belief.</param>
/// <param name="HolyPlace">It is the holy place of the belief.</param>
public sealed record Temple(BeliefId Belief, TempleKind Kind, string Name, int Households, bool HolyPlace);
