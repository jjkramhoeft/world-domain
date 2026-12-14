using model;
using WorldGenerator.Basics;
using WorldGenerator.Households;

namespace WorldGenerator.People;

/// <summary>What one person has of the skills: its grade in its vocation and the skills it holds, by rank.</summary>
/// <param name="Grade">The grade in the vocation; null without one.</param>
/// <param name="Skills">The skills the person holds, in the order of <see cref="Skill.All"/>.</param>
public readonly record struct PersonSkills(Grade? Grade, IReadOnlyList<SkillRank> Skills);

/// <summary>
/// The skills and the grade of the persons of a household (society-generation.md section 12).
/// A pure function of the household, its wealth and the race, the vocation and the human age of
/// each person: it changes none of them. Each person draws from a stream of its own, one bell for
/// every skill of the list in its order, whether the person holds the skill or not, so a change
/// of what a vocation lists moves no other rank, and a new skill moves nothing. Whether a
/// journeyman is a master is drawn from a second stream, so the grade moves no bell.
/// </summary>
public sealed class SkillRules
{
    /// <summary>Hash purpose of the draws for the skills of a person.</summary>
    public const uint SkillPurpose = 0x4e0b;

    /// <summary>Hash purpose of the draw that makes a journeyman a master.</summary>
    public const uint MasterPurpose = 0x4e0c;

    /// <summary>What a second vocation of the player gives of its boosts: it unlocks its locked skills and gives half.</summary>
    public const double SecondVocationShare = 0.5;

    private readonly PeopleParameters _parameters;
    private readonly uint _seed;

    /// <param name="seed">The seed of the foundation: it gives the draws.</param>
    public SkillRules(ParameterSet parameters, uint seed = 0)
    {
        _parameters = parameters.People;
        _seed = seed;
    }

    /// <summary>The years of a person in its vocation at a human age: those since the working age, at least 0.</summary>
    public int YearsAt(int humanAge) => Math.Max(0, humanAge - _parameters.WorkingAge);

    /// <summary>
    /// The chance that a journeyman is a master after a number of years in its vocation: nothing
    /// below the first year of <see cref="Grade.Master"/>, then rising evenly to
    /// <see cref="PeopleParameters.MasterChance"/> over <see cref="PeopleParameters.MasterChanceYears"/>.
    /// </summary>
    public double MasterChanceAt(int years)
    {
        if (years < Grade.Master.FirstYear) return 0;
        var rise = (years - (Grade.Master.FirstYear - 1)) / (double)Math.Max(1, _parameters.MasterChanceYears);
        return Math.Clamp(_parameters.MasterChance, 0, 1) * Math.Min(1, rise);
    }

    /// <summary>
    /// The grade of a person in its vocation, from the years since the working age and the draw
    /// of the person, 0 to 1: a master where the draw is below the chance of its years. Null
    /// without a vocation. The chance only rises with the years, so a master stays one.
    /// </summary>
    public Grade? GradeOf(Vocation? vocation, int humanAge, double u)
    {
        if (vocation == null) return null;
        var years = YearsAt(humanAge);
        if (years < Grade.Journeyman.FirstYear) return Grade.Apprentice;
        return u < MasterChanceAt(years) ? Grade.Master : Grade.Journeyman;
    }

    /// <summary>
    /// The boost a race gives a skill in a household, null where it gives none. A race that lists
    /// Reading and writing gives it only in a household of
    /// <see cref="PeopleParameters.RaceReadingWealth"/> or wealthier: a people reads where it can pay
    /// for the schooling.
    /// </summary>
    public int? RaceBoost(Race race, Skill skill, WealthLevel wealth) =>
        !race.SkillBoosts.TryGetValue(skill, out var boost) ? null
        : skill == Skill.ReadingAndWriting && wealth.Value < _parameters.RaceReadingWealth ? null
        : boost;

    /// <summary>
    /// The share of the boosts of its race a person has at a human age: none below
    /// <see cref="PeopleParameters.RaceSkillChildAge"/>, a part until the working age, and all from it.
    /// </summary>
    public double RaceShareAt(int humanAge) =>
        humanAge < _parameters.RaceSkillChildAge ? 0
        : humanAge < _parameters.WorkingAge ? Math.Clamp(_parameters.RaceSkillChildShare, 0, 1)
        : 1;

    /// <summary>The skills and the grade of the persons of one household, by slot.</summary>
    /// <param name="household">The household: the identity the draws are seeded from.</param>
    /// <param name="persons">The persons of the household, by slot. Their race, human age and vocation are read.</param>
    public IReadOnlyList<PersonSkills> SkillsOf(Household household, IReadOnlyList<Person> persons)
    {
        var skills = new PersonSkills[persons.Count];
        for (var slot = 0; slot < persons.Count; slot++)
        {
            var person = persons[slot];
            skills[slot] = Draw(household, slot, person.Race, person.HumanAge, person.Vocation, null);
        }
        return skills;
    }

    /// <summary>
    /// The skills one more person of a household would have: a person the household does not
    /// hold, such as the player of a playthrough, from the stream of a slot past the persons of the
    /// household, as <see cref="StatsRules.StatsOfOneMore"/> draws its stats. So it draws nothing
    /// that a person of the world has.
    /// </summary>
    /// <param name="extra">Which of the persons that are added: 0 the first.</param>
    /// <param name="humanAge">The human age of the person.</param>
    /// <param name="second">A second vocation: it unlocks its locked skills and gives <see cref="SecondVocationShare"/> of its boosts. Null for none.</param>
    public PersonSkills SkillsOfOneMore(Household household, int extra, Race race, int humanAge, Vocation? vocation, Vocation? second = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(extra);
        var slot = checked((int)Math.Max(household.Size, household.Persons.Count)) + extra;
        return Draw(household, slot, race, humanAge, vocation, second == vocation ? null : second);
    }

    private PersonSkills Draw(Household household, int slot, Race race, int humanAge, Vocation? vocation, Vocation? second)
    {
        var kingdom = household.Id.Kingdom.Coord;
        var rng = new Sfc32(HouseholdRules.Key(_seed, SkillPurpose, kingdom, household.Slot, slot));
        var uMaster = Hashing.ToUnit(HouseholdRules.Key(_seed, MasterPurpose, kingdom, household.Slot, slot));
        var grade = GradeOf(vocation ?? second, humanAge, uMaster);
        var factor = grade?.Factor ?? 0;
        var raceShare = RaceShareAt(humanAge);
        var spread = _parameters.SkillSpread;
        var held = new List<SkillRank>();
        foreach (var skill in Skill.All)
        {
            // One bell for every skill, held or not, so that no rank moves another.
            var bell = StatsRules.Bell(rng);
            var byVocation = vocation != null && vocation.SkillBoosts.TryGetValue(skill, out var v) ? v : (int?)null;
            var bySecond = second != null && second.SkillBoosts.TryGetValue(skill, out var w) ? w : (int?)null;
            var byRace = raceShare > 0 ? RaceBoost(race, skill, household.Wealth) : null;
            // A race that lists a skill below 0 makes the person worse at it and unlocks nothing:
            // alone it gives no line, and the skill stays at 0 as any open skill.
            var listed = byVocation != null || bySecond != null || byRace >= 0;
            if (!listed) continue;
            var value = (byVocation ?? 0) * factor
                + (bySecond ?? 0) * factor * SecondVocationShare
                + (byRace ?? 0) * raceShare
                + spread * 2 * bell;
            held.Add(new SkillRank(skill, Math.Clamp(Rounded(value), Skill.LowestRank, Skill.HighestRank)));
        }
        return new PersonSkills(grade, held.Count == 0 ? SkillRanks.None : new SkillRanks(held));
    }

    /// <summary>The nearest whole number; a half goes up.</summary>
    private static int Rounded(double value) => (int)Math.Floor(value + 0.5);
}
