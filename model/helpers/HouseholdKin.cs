namespace model;

/// <summary>
/// How the head of a household is kin of the head of another household of the same house
/// (society-generation.md section 6).
/// </summary>
/// <param name="Household">The other household: the first household of the house.</param>
/// <param name="Relation">What the head of this household is to the head of the other: Child or Sibling.</param>
public sealed record HouseholdKin(HouseholdId Household, HouseholdRole Relation);
