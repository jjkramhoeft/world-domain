namespace model;

/// <summary>
/// Who wears a hairstyle, an outfit or an accessory (society-generation.md section 9.3). Every
/// value is a limit: a person wears the thing only when all of them hold for the person. A value
/// that is not given limits nothing.
/// </summary>
public sealed record WornBy
{
    /// <param name="sex">The sex it is worn by. Null: both sexes wear it.</param>
    /// <param name="races">The races that wear it. Empty or null: every race wears it.</param>
    /// <param name="from">The lowest wealth of the household of a person who wears it. Null: Destitute.</param>
    /// <param name="to">The highest wealth of the household of a person who wears it. Null: Rich.</param>
    /// <param name="vocations">The vocations it is the dress or the mark of: only a person with one of
    /// them wears it. Empty or null: the vocation does not matter.</param>
    /// <param name="fromAge">The lowest age it is worn at, in years. Null: no lower limit.</param>
    /// <param name="toAge">The highest age it is worn at, in years. Null: no upper limit.</param>
    /// <param name="married">True: worn by the married only. False: by the unmarried only. Null: both.</param>
    public WornBy(
        Sex? sex = null, IEnumerable<Race>? races = null, WealthLevel? from = null, WealthLevel? to = null,
        IEnumerable<Vocation>? vocations = null, int? fromAge = null, int? toAge = null, bool? married = null)
    {
        Sex = sex;
        Races = Array.AsReadOnly((races ?? []).ToArray());
        LowestWealth = from ?? WealthLevel.Destitute;
        HighestWealth = to ?? WealthLevel.Rich;
        Vocations = Array.AsReadOnly((vocations ?? []).ToArray());
        LowestAge = fromAge;
        HighestAge = toAge;
        Married = married;
        if (HighestWealth.Value < LowestWealth.Value)
            throw new ArgumentException($"The highest wealth {HighestWealth} is below the lowest {LowestWealth}.", nameof(to));
        if (HighestAge < LowestAge)
            throw new ArgumentException($"The highest age {HighestAge} is below the lowest {LowestAge}.", nameof(toAge));
    }

    /// <summary>The sex it is worn by. Null when both sexes wear it.</summary>
    public Sex? Sex { get; }

    /// <summary>The races that wear it. When empty, every race wears it.</summary>
    public IReadOnlyList<Race> Races { get; }

    /// <summary>The lowest wealth of the household of a person who wears it.</summary>
    public WealthLevel LowestWealth { get; }

    /// <summary>The highest wealth of the household of a person who wears it. Not below <see cref="LowestWealth"/>.</summary>
    public WealthLevel HighestWealth { get; }

    /// <summary>The vocations it is the dress or the mark of. When empty, the vocation does not matter.</summary>
    public IReadOnlyList<Vocation> Vocations { get; }

    /// <summary>The lowest age it is worn at, in years. Null for no lower limit.</summary>
    public int? LowestAge { get; }

    /// <summary>The highest age it is worn at, in years. Null for no upper limit.</summary>
    public int? HighestAge { get; }

    /// <summary>True when worn by the married only, false when by the unmarried only, null when by both.</summary>
    public bool? Married { get; }
}
