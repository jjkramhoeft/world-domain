namespace model;

/// <summary>
/// A Person (society-generation.md section 7). Its identity is its household and its slot in it.
/// Everything in it is derived data: the person as it is at the start of play.
/// </summary>
public class Person
{
    /// <summary>
    /// The identity: the household and the slot in it, 0 the head, then the family, then the
    /// servants. It says where the person was generated and never changes.
    /// </summary>
    public PersonId Id { get; init; }

    /// <summary>The given name, from the name generator in the name style of the race.</summary>
    public required string GivenName { get; init; }

    /// <summary>The surname: that of the household for the family, its own for a servant.</summary>
    public required string Surname { get; init; }

    /// <summary>The race of the person.</summary>
    public required Race Race { get; init; }

    public required Sex Sex { get; init; }

    /// <summary>The age in the years of its race, at the start of play.</summary>
    public int Age { get; init; }

    /// <summary>
    /// The age in human years: how old a human is who is as far into its life. It is
    /// <see cref="Race.HumanAgeOf"/> of the age, and the age itself for a person of a human race.
    /// The looks, the stats and the pictures of the person read it (society-generation.md section 7).
    /// </summary>
    public int HumanAge { get; init; }

    /// <summary>The position of the person in the household.</summary>
    public required HouseholdRole Role { get; init; }

    /// <summary>The vocation of the person. Null below the working age and where no vocation fits.</summary>
    public Vocation? Vocation { get; init; }

    /// <summary>
    /// The belief of the person: one of the beliefs of its kingdom (society-generation.md section
    /// 11.6). A person holds one belief at most. Null for a person that holds none.
    /// </summary>
    public BeliefId? Belief { get; internal set; }

    /// <summary>The husband or the wife. Null without one in the household.</summary>
    public PersonId? Spouse { get; init; }

    /// <summary>The father. Null when he does not live in the household.</summary>
    public PersonId? Father { get; init; }

    /// <summary>The mother. Null when she does not live in the household.</summary>
    public PersonId? Mother { get; init; }

    /// <summary>The looks of the person: its portrait components (society-generation.md section 9), drawn with the person.</summary>
    public Looks? Looks { get; init; }

    /// <summary>The stats of the person: its abilities, facets, convictions, height and weight (society-generation.md section 10), drawn with the person.</summary>
    public Stats? Stats { get; init; }

    /// <summary>
    /// How far the person is in its vocation, from its years since the working age
    /// (society-generation.md section 12). Null without a vocation.
    /// </summary>
    public Grade? Grade { get; init; }

    /// <summary>
    /// The skills the person holds (society-generation.md section 12): every skill its vocation
    /// or its race lists, with its rank, in the order of <see cref="Skill.All"/>. An open skill
    /// that is missing is rank 0; a locked skill that is missing is not held. Drawn with the person.
    /// </summary>
    public IReadOnlyList<SkillRank> Skills
    {
        get => skills;
        init => skills = value as SkillRanks ?? (value.Count == 0 ? SkillRanks.None : new SkillRanks(value));
    }

    private readonly SkillRanks skills = SkillRanks.None;

    /// <summary>The rank of the person in a skill: 0 where it holds no rank in it, and for a locked skill it does not hold.</summary>
    public int Rank(Skill skill)
    {
        foreach (var held in Skills)
            if (held.Skill == skill) return held.Rank;
        return Skill.LowestRank;
    }

    /// <summary>Whether the person can try a skill: every open skill, and a locked one that its vocation or its race unlocks.</summary>
    public bool Holds(Skill skill) => !skill.Locked || Skills.Any(held => held.Skill == skill);

    /// <summary>The given name and the surname.</summary>
    public string Name => GivenName + " " + Surname;

    /// <summary>The household the person was generated in.</summary>
    public HouseholdId Household => Id.Household;

    /// <summary>The slot of the person in its household.</summary>
    public int Slot => Id.Slot;
}
