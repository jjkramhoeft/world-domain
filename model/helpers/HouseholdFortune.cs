namespace model;

/// <summary>
/// Why the wealth of a household is one level off the wealth it was first drawn with
/// (society-generation.md section 6): the land around its place fits the vocation of its head
/// well, or badly.
/// </summary>
/// <param name="Up">The wealth went up a level; down otherwise.</param>
/// <param name="Resource">
/// The main resource of the vocation of the head that the land has most of: plenty of it raised
/// the household, the lack of it lowered it. Null for a vocation that follows trade: the Trade
/// factor of the Prospect did it.
/// </param>
public sealed record HouseholdFortune(bool Up, Resource? Resource)
{
    /// <summary>The trade of the place moved the wealth, not a resource.</summary>
    public bool ByTrade => Resource == null;
}
