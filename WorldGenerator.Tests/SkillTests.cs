using model;
using WorldGenerator.People;

namespace WorldGenerator.Tests;

/// <summary>
/// The skills (society-generation.md section 12): the lists of skills, skill groups and grades
/// and what the vocations and the races give, without a world, and the grade and the skills of
/// the persons of three Peopled kingdoms against the rule.
/// </summary>
[Collection(SettledWorld.Collection)]
public class SkillTests(SettledWorld shared)
{
    private World SharedWorld => shared.World;

    private Kingdom[] Kingdoms =>
        new[] { (0, 0), (1, 0), (-2, 3) }.Select(c => SharedWorld.Advance(new KingdomId(c.Item1, c.Item2), KingdomStage.Peopled)).ToArray();

    /// <summary>A rule reads the index of a skill, a group and a grade: the lists keep their order, and a new entry goes last.</summary>
    [Fact]
    public void The_three_lists_keep_their_order()
    {
        Assert.Equal(
            ["travel", "wilderness", "body", "combat", "stealth", "interaction", "knowledge", "care", "supernatural"],
            SkillGroup.All.Select(g => g.Id));
        Assert.Equal([Grade.Apprentice, Grade.Journeyman, Grade.Master], Grade.All);

        Assert.Equal(92, Skill.All.Count);
        Assert.Equal(20, Skill.All.Count(s => s.Locked));
        Assert.Same(Skill.Riding, Skill.All[0]);
        Assert.Same(Skill.Running, Skill.All[13]);
        Assert.Same(Skill.Survival, Skill.All[14]);
        Assert.Same(Skill.PickLocks, Skill.All[45]);
        Assert.Same(Skill.ReadingAndWriting, Skill.All[70]);
        Assert.Same(Skill.Rites, Skill.All[^1]);
        // The skills of a group stand together, in the order of the groups.
        Assert.Equal(Skill.All.Select(s => s.Group.Index).Order(), Skill.All.Select(s => s.Group.Index));
        Assert.All(SkillGroup.All, g => Assert.NotEmpty(g.Skills));
        Assert.Equal(Skill.All.Count, Skill.All.Select(s => s.Name).Distinct().Count());
    }

    /// <summary>
    /// Apprentice for the first 7 years, journeyman after, and master from 16 years by a chance
    /// that rises evenly to a half at 35 years and stays there.
    /// </summary>
    [Fact]
    public void The_grade_follows_the_years_and_a_master_is_drawn()
    {
        Assert.Equal([0, 7, 16], Grade.All.Select(g => g.FirstYear));
        Assert.Equal([0.5, 1, 1.5], Grade.All.Select(g => g.Factor));

        var rules = SharedWorld.SkillRules;
        var w = SharedWorld.Parameters.People.WorkingAge;
        Assert.Null(rules.GradeOf(null, 40, 0));
        Assert.Same(Grade.Apprentice, rules.GradeOf(Vocation.Smith, w - 2, 0));
        Assert.Same(Grade.Apprentice, rules.GradeOf(Vocation.Smith, w + 6, 0));
        Assert.Same(Grade.Journeyman, rules.GradeOf(Vocation.Smith, w + 7, 0));
        // Nobody is a master below 16 years, a human age of 30, whatever its draw.
        Assert.Same(Grade.Journeyman, rules.GradeOf(Vocation.Smith, w + 15, 0));
        Assert.Same(Grade.Master, rules.GradeOf(Vocation.Smith, w + 16, 0));
        Assert.Equal(0, rules.MasterChanceAt(15));
        Assert.Equal(0.025, rules.MasterChanceAt(16), 9);
        Assert.Equal(0.5, rules.MasterChanceAt(35), 9);
        Assert.Equal(0.5, rules.MasterChanceAt(80), 9);
        Assert.Same(Grade.Journeyman, rules.GradeOf(Vocation.Smith, w + 80, 0.5));

        // The chance never falls, so a master stays one as it grows older.
        for (var u = 0.0; u < 1; u += 0.01)
        {
            var wasMaster = false;
            for (var age = w; age < 120; age++)
            {
                var master = rules.GradeOf(Vocation.Smith, age, u) == Grade.Master;
                Assert.False(wasMaster && !master);
                wasMaster = master;
            }
        }
    }

    /// <summary>A race reads where it can pay for it: only in a Comfortable or richer household. A vocation that writes reads at any wealth.</summary>
    [Fact]
    public void A_race_unlocks_reading_only_in_a_comfortable_household()
    {
        var rules = SharedWorld.SkillRules;
        Assert.Null(rules.RaceBoost(Race.Lanternkin, Skill.ReadingAndWriting, WealthLevel.Common));
        Assert.Equal(0, rules.RaceBoost(Race.Lanternkin, Skill.ReadingAndWriting, WealthLevel.Comfortable));
        Assert.Equal(0, rules.RaceBoost(Race.Lanternkin, Skill.ReadingAndWriting, WealthLevel.Rich));
        // The other unlocks of a race hold at any wealth.
        Assert.Equal(0, rules.RaceBoost(Race.CanalFolk, Skill.Engineering, WealthLevel.Destitute));
        Assert.Equal(-2, rules.RaceBoost(Race.Dwarf, Skill.Swimming, WealthLevel.Poor));
        Assert.Null(rules.RaceBoost(Race.Midlanders, Skill.ReadingAndWriting, WealthLevel.Rich));

        var persons = Kingdoms.SelectMany(k => k.Households.SelectMany(h => h.Persons.Select(p => (p, h)))).ToList();
        Assert.All(persons.Where(x => x.h.Wealth.Value < WealthLevel.Comfortable.Value), x =>
            Assert.Equal(x.p.Vocation?.SkillBoosts.ContainsKey(Skill.ReadingAndWriting) == true, x.p.Holds(Skill.ReadingAndWriting)));
    }

    [Fact]
    public void Every_locked_skill_is_unlocked_by_a_vocation_and_every_open_one_but_ice_craft_is_boosted_by_one()
    {
        var byVocation = Vocation.All.SelectMany(v => v.SkillBoosts.Keys).ToHashSet();
        Assert.All(Skill.All.Where(s => s.Locked), s => Assert.Contains(s, byVocation));
        Assert.Equal([Skill.IceCraft], Skill.All.Where(s => !byVocation.Contains(s)));
        // Ice craft is the race's: the Hoarkin and the Hearthbloods have it.
        Assert.Equal([Race.Hoarkin, Race.Hearthbloods], Race.All.Where(r => r.SkillBoosts.GetValueOrDefault(Skill.IceCraft) > 0));
    }

    [Fact]
    public void The_boosts_of_the_lists_are_within_their_ranges()
    {
        Assert.All(Vocation.All, v =>
        {
            Assert.NotEmpty(v.SkillBoosts);
            Assert.All(v.SkillBoosts.Values, b => Assert.InRange(b, 0, Vocation.MostSkillBoost));
            Assert.Equal(v.SkillBoosts.Keys.OrderBy(s => s.Index), v.SkillBoosts.Keys);
        });
        Assert.All(Race.All, r =>
        {
            Assert.NotEmpty(r.SkillBoosts);
            Assert.All(r.SkillBoosts.Values, b => Assert.InRange(b, Race.LeastSkillBoost, r.Human ? Race.MostHumanSkillBoost : Race.MostSkillBoost));
            // A negative boost never unlocks, so no list puts one on a locked skill.
            Assert.All(r.SkillBoosts, kv => Assert.False(kv.Value < 0 && kv.Key.Locked, $"{r.Id} {kv.Key.Id}"));
            Assert.Equal(r.SkillBoosts.Keys.OrderBy(s => s.Index), r.SkillBoosts.Keys);
        });
    }

    [Fact]
    public void Every_person_has_its_grade_and_skills_by_the_rule()
    {
        var p = SharedWorld.Parameters.People;
        var rules = SharedWorld.SkillRules;
        Assert.All(Kingdoms, kingdom =>
            Assert.All(kingdom.Households.SelectMany(h => h.Persons.Select(person => (person, h))), x =>
            {
                var (person, household) = x;
                // The grade follows from the years since the working age; none without a vocation.
                if (person.Vocation == null) Assert.Null(person.Grade);
                else
                {
                    var years = Math.Max(0, person.HumanAge - p.WorkingAge);
                    if (years < Grade.Journeyman.FirstYear) Assert.Same(Grade.Apprentice, person.Grade);
                    else if (years < Grade.Master.FirstYear) Assert.Same(Grade.Journeyman, person.Grade);
                    else Assert.True(person.Grade == Grade.Journeyman || person.Grade == Grade.Master);
                }

                // The skills are in the order of the list, once each, every rank within 0 to 10.
                Assert.Equal(person.Skills.Select(r => r.Skill.Index).Order(), person.Skills.Select(r => r.Skill.Index));
                Assert.Equal(person.Skills.Count, person.Skills.Select(r => r.Skill).Distinct().Count());
                Assert.All(person.Skills, r => Assert.InRange(r.Rank, Skill.LowestRank, Skill.HighestRank));

                // A person holds exactly what its vocation lists and, from the age the race gives
                // skills, what its race lists with a boost of 0 or more, Reading and writing only
                // in a household of the wealth the race reads at.
                var raceGives = person.HumanAge >= p.RaceSkillChildAge;
                var listed = Skill.All.Where(s =>
                    person.Vocation?.SkillBoosts.ContainsKey(s) == true
                    || (raceGives && rules.RaceBoost(person.Race, s, household.Wealth) >= 0));
                Assert.Equal(listed, person.Skills.Select(r => r.Skill));

                // A locked skill is held only where a list unlocks it.
                Assert.All(Skill.All.Where(s => s.Locked), s =>
                    Assert.Equal(person.Skills.Any(r => r.Skill == s), person.Holds(s)));
                Assert.All(Skill.All.Where(s => !s.Locked), s => Assert.True(person.Holds(s)));

                if (person.HumanAge < p.RaceSkillChildAge) Assert.Empty(person.Skills);
            }));
    }

    [Fact]
    public void A_master_is_better_than_an_apprentice_of_the_same_vocation()
    {
        var persons = Kingdoms.SelectMany(k => k.Persons).Where(p => p.Vocation != null).ToList();
        double Mean(Grade grade) => persons.Where(p => p.Grade == grade)
            .SelectMany(p => p.Skills.Where(r => p.Vocation!.SkillBoosts.GetValueOrDefault(r.Skill) >= 3).Select(r => r.Rank))
            .DefaultIfEmpty().Average();
        Assert.True(Mean(Grade.Apprentice) < Mean(Grade.Journeyman));
        Assert.True(Mean(Grade.Journeyman) < Mean(Grade.Master));
    }

    /// <summary>
    /// The skills have a stream of their own. A world whose persons draw no rank has the same
    /// persons with the same stats, each with the ranks its vocation, its grade and its race give.
    /// </summary>
    [Fact]
    public void Without_a_draw_the_ranks_are_what_the_lists_and_the_grade_say()
    {
        var parameters = ParameterSet.Default;
        parameters = parameters with { People = parameters.People with { SkillSpread = 0 } };
        var id = new KingdomId(0, 0);
        var plain = World.Create(Seed.DefaultText, parameters).Advance(id, KingdomStage.Peopled);
        var reference = SharedWorld.Advance(id, KingdomStage.Peopled);

        Assert.Equal(
            reference.Persons.Select(p => (p.Id, p.Name, p.Vocation, p.Grade, p.Stats!.Of(Ability.Wits), p.Looks!.Outfit)),
            plain.Persons.Select(p => (p.Id, p.Name, p.Vocation, p.Grade, p.Stats!.Of(Ability.Wits), p.Looks!.Outfit)));
        Assert.All(plain.Persons, person =>
        {
            var factor = person.Grade?.Factor ?? 0;
            var raceShare = SharedWorld.SkillRules.RaceShareAt(person.HumanAge);
            Assert.All(person.Skills, r =>
            {
                var value = person.Vocation?.SkillBoosts.GetValueOrDefault(r.Skill) * factor ?? 0;
                value += person.Race.SkillBoosts.GetValueOrDefault(r.Skill) * raceShare;
                Assert.Equal(Math.Clamp((int)Math.Floor(value + 0.5), 0, 10), r.Rank);
            });
        });
    }

    [Fact]
    public void One_more_person_draws_from_a_slot_past_the_household_and_a_second_vocation_unlocks()
    {
        var kingdom = SharedWorld.Advance(new KingdomId(0, 0), KingdomStage.Peopled);
        var household = kingdom.Households.First(h => h.Persons.Count > 1);
        var rules = SharedWorld.SkillRules;

        var once = rules.SkillsOfOneMore(household, 0, Race.Midlanders, 25, Vocation.Farmer);
        Assert.Equal(once, rules.SkillsOfOneMore(household, 0, Race.Midlanders, 25, Vocation.Farmer), PersonSkillsComparer.Instance);
        Assert.Same(Grade.Journeyman, once.Grade);
        Assert.DoesNotContain(once.Skills, r => r.Skill == Skill.PickLocks);

        var thief = rules.SkillsOfOneMore(household, 0, Race.Midlanders, 25, Vocation.Farmer, Vocation.Thief);
        Assert.Contains(thief.Skills, r => r.Skill == Skill.PickLocks);
        // The second vocation gives half its boosts: Pick locks 4 at a journeyman is 2.
        Assert.InRange(thief.Skills.Single(r => r.Skill == Skill.PickLocks).Rank, 1, 3);
        // What the first vocation gives does not change with the second.
        Assert.Equal(
            once.Skills.Where(r => !Vocation.Thief.SkillBoosts.ContainsKey(r.Skill)),
            thief.Skills.Where(r => !Vocation.Thief.SkillBoosts.ContainsKey(r.Skill)));
    }

    private sealed class PersonSkillsComparer : IEqualityComparer<PersonSkills>
    {
        public static readonly PersonSkillsComparer Instance = new();
        public bool Equals(PersonSkills a, PersonSkills b) => a.Grade == b.Grade && a.Skills.SequenceEqual(b.Skills);
        public int GetHashCode(PersonSkills s) => s.Skills.Count;
    }
}
