using model;
using WorldGenerator.Basics;
using WorldGenerator.Households;

namespace WorldGenerator.People;

/// <summary>
/// The age of a person in the years of its race (society-generation.md section 7). The
/// generator draws every age as a human age, and this makes the age of the race from it. The
/// human age a person keeps is then <see cref="Race.HumanAgeOf"/> of that age.
/// </summary>
public static class AgeRules
{
    /// <summary>Hash purpose of the draw for the age of a person in the years of its race.</summary>
    public const uint AgePurpose = 0x4e0a;

    /// <summary>
    /// The age of a person of a race from the human age that was drawn for it: one of the ages
    /// of the race that are this human age, evenly. Where the race ages faster than a human and
    /// has no such age, the age it has reached at the human age.
    /// </summary>
    /// <param name="u">A number in [0, 1).</param>
    public static int AgeOf(Race race, int drawnAge, double u)
    {
        var (first, last) = (race.FirstAgeOf(drawnAge), race.LastAgeOf(drawnAge));
        return first <= last ? Hashing.Between(first, last, u) : (int)Math.Floor(race.AgeAt(Math.Max(0, drawnAge)));
    }

    /// <summary>The age of the person in a slot of a household, from a stream of its own.</summary>
    public static int AgeOf(uint seed, GridCoord kingdom, int household, int slot, Race race, int drawnAge) =>
        AgeOf(race, drawnAge, Hashing.ToUnit(HouseholdRules.Key(seed, AgePurpose, kingdom, household, slot)));
}
