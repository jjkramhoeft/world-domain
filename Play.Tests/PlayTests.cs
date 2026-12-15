using model;

namespace Play.Tests;

/// <summary>The check of skills.md ("What reads a skill"), for anybody and for a player of a creation.</summary>
public sealed class CheckTests
{
    private sealed class Taker(int ability, int rank, bool canTry = true) : ICheckTaker
    {
        public int AbilityOf(Ability a) => ability;
        public int RankOf(Skill s) => rank;
        public bool CanTry(Skill s) => canTry;
    }

    [Fact]
    public void The_dice_run_from_minus_5_to_5_and_seven_is_most_often()
    {
        var counts = new int[11];
        for (var draw = 0; draw < 36000; draw++)
            counts[Checks.Make(new Taker(10, 0), Skill.Running, Rules.Easy, "a race", Draws.Stream(1, Draws.CheckPurpose, 1, draw)).Roll + 5]++;
        Assert.All(counts, c => Assert.True(c > 0));
        Assert.Equal(5, Array.IndexOf(counts, counts.Max()));
    }

    [Fact]
    public void A_check_adds_the_ability_and_twice_the_rank()
    {
        for (var draw = 0; draw < 50; draw++)
        {
            var result = Checks.Make(new Taker(8, 2), Skill.Pathfinding, Rules.Normal, "a trail", Draws.Stream(9, Draws.CheckPurpose, 3, draw));
            Assert.Equal(12, result.Score);
            Assert.Equal(result.Score + result.Roll >= Rules.Normal, result.Success);
        }
    }

    [Fact]
    public void A_locked_skill_that_is_not_held_fails()
    {
        for (var draw = 0; draw < 50; draw++)
            Assert.False(Checks.Make(new Taker(20, 5, canTry: false), Skill.PickLocks, Rules.Easy, "a lock", Draws.Stream(1, Draws.CheckPurpose, 1, draw)).Success);
    }

    [Fact]
    public void The_same_playthrough_seed_gives_the_same_dice_and_another_gives_others()
    {
        int[] Rolls(uint seed) => [.. Enumerable.Range(0, 50).Select(i =>
            Checks.Make(new Taker(10, 0), Skill.Running, Rules.Easy, "a race", Draws.Stream(seed, Draws.CheckPurpose, i, 0)).Roll)];
        Assert.Equal(Rolls(1), Rolls(1));
        Assert.NotEqual(Rolls(1), Rolls(2));
    }

    [Fact]
    public void A_player_checks_with_its_sheet()
    {
        var player = new Player(Race.All[0], Sex.Male, 30, 30, 175, 70, Reason.FromId("exile")!, WealthLevel.Common,
            null, null, null, null, null, null, null, null, [], "Ada", 0, 0);
        var sheet = new Sheet(null, null, null, Ability.All.ToDictionary(a => a.Id, _ => 9), new Dictionary<string, int>(), new Dictionary<string, int>(),
            new Dictionary<string, int> { [Skill.Running.Id] = 3, [Skill.Forgery.Id] = 0 });
        Creation Known(bool surname) => new(player, sheet, new HouseholdId(new KingdomId(0, 0), 4), Relation.Child, "Stone", null, new Story([], [], surname, true));
        var creation = Known(true);
        Assert.Equal(3, creation.RankOf(Skill.Running));
        Assert.Equal(0, creation.RankOf(Skill.Pathfinding));
        Assert.True(creation.CanTry(Skill.Pathfinding)); // an open skill: anybody can
        Assert.True(creation.CanTry(Skill.Forgery)); // a locked one it holds at 0
        Assert.False(creation.CanTry(Skill.PickLocks));
        Assert.Equal("Ada Stone", creation.Name);
        Assert.Equal("Ada", Known(false).Name);
        Assert.Equal(WorldGenerator.People.StatsRules.AbilityAt(Skill.Running.Ability, 9, player.Stage), creation.AbilityOf(Skill.Running.Ability));
    }
}

public sealed class KnowledgeTests
{
    [Fact]
    public void Knowledge_only_gains_and_keeps_the_hour_it_was_learned()
    {
        var known = new Knowledge();
        var kingdom = new KingdomId(1, 2);
        known.Learn(kingdom, Familiarity.HeardOf, 3);
        known.Learn(kingdom, Familiarity.HeardOf, 8);
        Assert.Equal(new Learned(Familiarity.HeardOf, 3), known.Kingdoms[kingdom]);
        known.Learn(kingdom, Familiarity.Seen, 10);
        known.Learn(kingdom, Familiarity.HeardOf, 12);
        known.Learn(kingdom, Familiarity.Seen, 14);
        Assert.Equal(new Learned(Familiarity.Seen, 10), known.Kingdoms[kingdom]);
        Assert.Equal(1, known.Count);
    }

    [Fact]
    public void Knowledge_holds_hamlets_and_wonders_beside_the_rest()
    {
        var known = new Knowledge();
        var (hamlet, wonder) = (new HamletId(7, -3), new WonderKey(new KingdomId(1, 2)));
        known.Learn(hamlet, Familiarity.HeardOf, 2);
        known.Learn(wonder, Familiarity.HeardOf, 2);
        known.Learn(hamlet, Familiarity.Seen, 9);
        Assert.Equal(new Learned(Familiarity.Seen, 9), known.Hamlets[hamlet]);
        Assert.Equal(new Learned(Familiarity.HeardOf, 2), known.Wonders[wonder]);
        // A wonder is known by its kingdom, and knowing it is not knowing the kingdom.
        Assert.Empty(known.Kingdoms);
        Assert.Equal(2, known.Count);
    }
}

public sealed class ClockTests
{
    [Fact]
    public void Day_1_begins_at_hour_0()
    {
        Assert.Equal((1, 0), (Clock.DayOf(0), Clock.HourOfDay(0)));
        Assert.Equal((1, 23), (Clock.DayOf(23), Clock.HourOfDay(23)));
        Assert.Equal((2, 6), (Clock.DayOf(30), Clock.HourOfDay(30)));
    }
}
