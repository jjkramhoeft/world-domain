namespace model;

/// <summary>
/// How far a person is in its vocation (society-generation.md section 12): apprentice,
/// journeyman or master, by the years since the working age, and for a master by chance. It
/// scales the skills the vocation gives. A first cut of the role of a person in its vocation
/// (section 8), which a list of roles can replace. Three grades, the youngest first.
/// </summary>
public sealed class Grade : StaticType<Grade>
{
    public static readonly Grade Apprentice = new("apprentice", "Apprentice", 0, 0.5);
    public static readonly Grade Journeyman = new("journeyman", "Journeyman", 7, 1);
    public static readonly Grade Master = new("master", "Master", 16, 1.5);

    /// <summary>
    /// The fewest years in the vocation a person of the grade has. An apprentice becomes a
    /// journeyman at its first year; a journeyman can become a master from its first year, by a
    /// chance that rises with the years (<see cref="PeopleParameters.MasterChance"/>).
    /// </summary>
    public int FirstYear { get; }

    /// <summary>What the boosts of the vocation are multiplied by at the grade: 1 is the boost of the list.</summary>
    public double Factor { get; }

    private Grade(string id, string name, int firstYear, double factor) : base(id, name)
    {
        var after = Index == 0 ? -1 : All[Index - 1].FirstYear;
        if (Index == 0 ? firstYear != 0 : firstYear <= after)
            throw new ArgumentException($"Grade '{id}' does not follow the grade before it.", nameof(firstYear));
        if (!(factor > 0))
            throw new ArgumentException($"Grade '{id}' needs a factor above 0.", nameof(factor));
        (FirstYear, Factor) = (firstYear, factor);
    }
}
