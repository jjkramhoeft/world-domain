using System.Diagnostics;
using System.Text.Json;
using model;
using WorldGenerator;
using WorldGenerator.Travel;
using Xunit.Abstractions;

namespace Play.Tests;

/// <summary>
/// The playthrough (docs/plans/playthrough-and-travel.md, step 7): a save replays to the same
/// state, the same save and the same action give the same result, two playthrough seeds give
/// different checks, a replay that differs warns at the first action it changes, and knowledge only
/// gains.
/// </summary>
[Collection(PlayWorld.Collection)]
public sealed class PlaythroughTests(PlayWorld play, ITestOutputHelper output)
{
    private const int Legs = 8;

    private static string Json(Playthrough save) => JsonSerializer.Serialize(save, PlayJson.Options);

    [Fact]
    public void A_save_replays_to_the_same_state()
    {
        var session = play.Begin(1234);
        Tour.Play(session, Legs);
        var json = Json(session.Save);

        var loaded = Session.Load(play.World, SaveStore.Parse(json), play.Gate);

        Assert.Empty(loaded.Warnings);
        Assert.Equal(session.State.Digest(), loaded.State.Digest());
        Assert.Equal(json, Json(loaded.Save));
        output.WriteLine(session.State.Digest());
    }

    [Fact]
    public void A_save_replays_the_same_in_a_new_world()
    {
        var session = play.Begin(99);
        Tour.Play(session, 4);
        var json = Json(session.Save);

        var watch = Stopwatch.StartNew();
        var fresh = World.Create(model.Seed.DefaultText);
        var loaded = Session.Load(fresh, SaveStore.Parse(json));
        output.WriteLine($"Replay of {session.Save.Log.Count} actions in a new world: {watch.Elapsed.TotalSeconds:0.0} s, {fresh.HeldCount} kingdoms held.");

        Assert.Empty(loaded.Warnings);
        Assert.Equal(session.State.Digest(), loaded.State.Digest());
    }

    [Fact]
    public void Two_playthrough_seeds_give_other_checks_and_warn_at_the_first_that_differs()
    {
        var session = play.Begin(1);
        Tour.Play(session, Legs);
        var save = SaveStore.Parse(Json(session.Save));
        var other = new Playthrough { Id = save.Id, Foundation = save.Foundation, PlaySeed = 2, Log = save.Log };

        var replayed = Session.Load(play.World, other, play.Gate);

        var rolls = session.Save.Log.OfType<SetOutAction>().SelectMany(a => a.Result!.Checks).Select(c => c.Roll).ToList();
        var otherRolls = replayed.Save.Log.OfType<SetOutAction>().SelectMany(a => a.Result?.Checks ?? []).Select(c => c.Roll).ToList();
        Assert.NotEqual(rolls, otherRolls);
        var warning = Assert.Single(replayed.Warnings);
        var first = session.Save.Log.FindIndex(a => a is SetOutAction s && s.Result!.Checks.Count > 0);
        Assert.StartsWith($"Action {first} ", warning);
    }

    [Fact]
    public void A_changed_result_warns_at_the_first_action_it_changes()
    {
        var session = play.Begin(7);
        Tour.Play(session, 4);
        var save = SaveStore.Parse(Json(session.Save));
        // The arrival of action 4 is said to be an hour later: as a change of a rule of the clock would make it.
        var arrive = (ArriveAction)save.Log[4];
        save.Log[4] = arrive with { Hour = arrive.Hour + 1 };
        var setOut = (SetOutAction)save.Log[5];
        save.Log[5] = setOut with { Result = setOut.Result! with { TravelHours = setOut.Result.TravelHours + 1 } };

        var loaded = Session.Load(play.World, save, play.Gate);

        var warning = Assert.Single(loaded.Warnings);
        Assert.StartsWith("Action 4 ", warning);
        Assert.Equal(session.State.Digest(), loaded.State.Digest());
    }

    [Fact]
    public void A_save_of_another_world_is_refused()
    {
        var session = play.Begin(3);
        var save = SaveStore.Parse(Json(session.Save));
        var other = new Playthrough { Id = save.Id, Foundation = save.Foundation with { Seed = "another" }, PlaySeed = save.PlaySeed, Log = save.Log };

        Assert.Throws<InvalidOperationException>(() => Session.Load(play.World, other, play.Gate));
    }

    [Fact]
    public void Knowledge_only_gains()
    {
        var session = play.Begin(5);
        var before = Snapshot(session.State.Knowledge);
        Assert.NotEmpty(before);
        Tour.Play(session, Legs, () =>
        {
            var now = Snapshot(session.State.Knowledge);
            foreach (var (key, learned) in before)
            {
                Assert.True(now.TryGetValue(key, out var still), $"{key} was forgotten.");
                Assert.True(still >= learned, $"{key} went from {learned} to {still}.");
            }
            before = now;
        });
        output.WriteLine($"After {Legs} legs the player knows of {session.State.Knowledge.Settlements.Count} settlements, "
            + $"{session.State.Knowledge.Settlements.Count(s => s.Value.Familiarity == Familiarity.Seen)} seen, and of {session.State.Knowledge.Kingdoms.Count} kingdoms.");
    }

    private static Dictionary<string, Familiarity> Snapshot(Knowledge known)
    {
        var all = new Dictionary<string, Familiarity>();
        foreach (var (k, v) in known.Kingdoms) all[$"k {k}"] = v.Familiarity;
        foreach (var (k, v) in known.Settlements) all[$"s {k}"] = v.Familiarity;
        foreach (var (k, v) in known.Routes) all[$"r {k}"] = v.Familiarity;
        foreach (var (k, v) in known.Factions) all[$"f {k}"] = v.Familiarity;
        return all;
    }

    [Fact]
    public void The_tour_crosses_borders_on_roads_water_and_the_land()
    {
        var session = play.Begin(42);
        Tour.Play(session, 10);
        var legs = session.State.Legs;
        foreach (var leg in legs)
        {
            var r = leg.Result;
            var kinds = string.Join(", ", leg.Travelled.GroupBy(s => s.Kind).Select(g => $"{g.Key} {g.Sum(s => s.Hours(Pace.OnFoot).Land + s.Hours(Pace.OnFoot).Sea):0.#} h"));
            var checks = string.Join("; ", r.Checks.Select(c => $"{c.What}: {c.Skill.Name} {c.Score}{c.Roll:+0;-0;+0} against {c.Difficulty}, {(c.Success ? "made" : "failed")}"));
            output.WriteLine($"Hour {r.SetOutHour} to {r.ArriveHour}: {(r.Reached ? "reached" : "turned back at")} {r.EndKingdom}/{r.EndHamlet} by {leg.Way.Choice}: {kinds}. {checks}");
        }
        Assert.True(legs.Select(l => l.Result.EndKingdom).Distinct().Count() >= 3, "The tour stays within fewer than three kingdoms.");
        Assert.Contains(legs, l => l.Travelled.Any(s => s.Kind == StepKind.Road));
        Assert.Contains(legs, l => l.Travelled.Any(s => s.Kind == StepKind.Land));
    }
}

/// <summary>
/// The measurements of the plan ("To measure") that take minutes: a tour of 100 legs in a world of
/// its own, how often its checks fail, how long its legs are, and the replay of its save in a fresh
/// world. It runs only where the environment variable PLAY_MEASURE is 1.
/// </summary>
public sealed class PlayMeasureTests(ITestOutputHelper output)
{
    [Fact]
    public void A_tour_of_100_legs_and_its_replay()
    {
        if (Environment.GetEnvironmentVariable("PLAY_MEASURE") != "1") return;
        var world = World.Create(model.Seed.DefaultText);
        var kingdom = world.Advance(PlayWorld.Start, KingdomStage.Peopled);
        var start = kingdom.Capital ?? kingdom.Settlements[0];
        var creation = PlayWorld.CreationOf(kingdom.Households.First(h => h.Head is { Vocation: not null, Stats: not null } && h.Settlement != start.Id));
        var watch = Stopwatch.StartNew();
        var session = Session.Begin(world, creation, PlayWorld.Start, start.Hamlet, "measure", playSeed: 7);
        var heardAfter10 = 0;
        for (var leg = 0; leg < 100; leg++)
        {
            Tour.Play(session, 1, null, leg);
            if (leg == 9) heardAfter10 = session.State.Knowledge.Settlements.Count;
            session.Preparing?.Wait();
        }
        output.WriteLine($"100 legs played in {watch.Elapsed.TotalSeconds:0} s; {session.Save.Log.Count} actions; {world.HeldCount} kingdoms held.");
        output.WriteLine($"Settlements known after 10 legs: {heardAfter10}; after 100: {session.State.Knowledge.Settlements.Count}, in {session.State.Knowledge.Kingdoms.Count} kingdoms.");

        var legs = session.State.Legs;
        var days = legs.Select(l => (l.Result.ArriveHour - l.Result.SetOutHour) / 24.0).OrderBy(d => d).ToList();
        output.WriteLine($"Days a leg: median {days[days.Count / 2]:0.0}, longest {days[^1]:0.0}, over 10 days {days.Count(d => d > 10)} of {days.Count}.");
        var wayChecks = legs.SelectMany(l => l.Result.Checks.Where(c => c.What == "the way")).ToList();
        foreach (var g in wayChecks.GroupBy(c => (c.Skill.Name, c.Difficulty)).OrderBy(g => g.Key.Difficulty))
            output.WriteLine($"The way, {g.Key.Name} {g.Key.Difficulty}: {g.Count(c => !c.Success)} failed of {g.Count()}.");
        var barriers = legs.SelectMany(l => l.Result.Checks.Where(c => c.What != "the way")).ToList();
        foreach (var g in barriers.GroupBy(c => (c.What, c.Skill.Name, c.Difficulty)))
            output.WriteLine($"A barrier, {g.Key.What}, {g.Key.Name} {g.Key.Difficulty}: {g.Count(c => !c.Success)} failed of {g.Count()}.");
        output.WriteLine($"Legs turned back: {legs.Count(l => !l.Result.Reached)} of {legs.Count}.");

        var json = JsonSerializer.Serialize(session.Save, PlayJson.Options);
        watch.Restart();
        var fresh = World.Create(model.Seed.DefaultText);
        var loaded = Session.Load(fresh, SaveStore.Parse(json));
        output.WriteLine($"Replay of {session.Save.Log.Count} actions in a new world: {watch.Elapsed.TotalSeconds:0.0} s, {fresh.HeldCount} kingdoms held; the save is {json.Length / 1024} KB.");
        Assert.Empty(loaded.Warnings);
        Assert.Equal(session.State.Digest(), loaded.State.Digest());
    }
}

/// <summary>The ways: never into the sea, a road cheaper than the land beside it, the same way each time.</summary>
[Collection(PlayWorld.Collection)]
public sealed class WayTests(PlayWorld play, ITestOutputHelper output)
{
    private WayFinder Finder()
    {
        lock (play.Gate) return new WayFinder(new Network(play.World, PlayWorld.Start));
    }

    [Fact]
    public void A_way_never_steps_into_the_sea()
    {
        var finder = Finder();
        var raster = finder.Network.Raster;
        var ways = 0;
        lock (play.Gate)
            foreach (var place in finder.Network.Places.OrderBy(p => p.Settlement.Id.Kingdom.Coord).ThenBy(p => p.Settlement.Id.Slot).Take(60))
                foreach (var way in finder.WaysTo(PlayWorld.Start, play.StartHamlet, place.Kingdom.Id, place.Settlement.Hamlet))
                {
                    ways++;
                    for (var s = 0; s < way.Steps.Count; s++)
                        if (way.Steps[s].Kind == StepKind.Land)
                        {
                            Assert.Equal(TravelRaster.Land, raster.Kind(way.Cells[s]));
                            Assert.Equal(TravelRaster.Land, raster.Kind(way.Cells[s + 1]));
                        }
                }
        Assert.True(ways > 20, $"Only {ways} ways were found.");
    }

    [Fact]
    public void A_road_is_cheaper_than_the_land_beside_it()
    {
        var finder = Finder();
        var network = finder.Network;
        var roads = 0;
        lock (play.Gate)
            foreach (var route in network.Routes.Where(r => r.Kind == TravelLink.Road && network.Holds(r.FromKingdom) && network.Holds(r.ToKingdom)).Take(12))
            {
                var land = finder.Find(route.FromKingdom, route.From, route.ToKingdom, route.To, WayChoice.Cheapest, landOnly: true);
                if (land is null) continue;
                roads++;
                output.WriteLine($"Road {route.Cost:0.0}, the land beside it {land.Cost:0.0}");
                Assert.True(route.Cost < land.Cost, $"A road costs {route.Cost:0.0} and the land beside it {land.Cost:0.0}.");
            }
        Assert.True(roads >= 5, $"Only {roads} roads were compared.");
    }

    [Fact]
    public void The_ways_to_every_settlement_around_the_start()
    {
        var finder = Finder();
        var watch = Stopwatch.StartNew();
        var (found, withBarrier, without, longer) = (0, 0, 0, new List<double>());
        var days = new List<double>();
        lock (play.Gate)
            foreach (var place in finder.Network.Places)
            {
                var ways = finder.WaysTo(PlayWorld.Start, play.StartHamlet, place.Kingdom.Id, place.Settlement.Hamlet);
                if (ways.Count == 0) continue;
                found++;
                days.Add(ways[0].ClockHours(Pace.OnFoot) / 24.0);
                if (ways[0].Barriers.Count == 0) continue;
                withBarrier++;
                if (ways.Count < 2) continue;
                without++;
                longer.Add(ways[1].Cost / ways[0].Cost);
            }
        var seconds = watch.Elapsed.TotalSeconds;
        output.WriteLine($"{found} of {finder.Network.Places.Count()} settlements have a way, in {seconds:0.0} s ({1000 * seconds / Math.Max(1, found):0} ms a settlement, with up to two searches).");
        output.WriteLine($"Days on foot: median {Median(days):0.0}, longest {days.DefaultIfEmpty().Max():0.0}.");
        output.WriteLine($"{withBarrier} cheapest ways have a barrier; {without} of them have a way without one, {Median(longer):0.00} times the cost in the middle.");
        Assert.True(found > 0);
    }

    private static double Median(List<double> values) =>
        values.Count == 0 ? 0 : values.Order().ElementAt(values.Count / 2);

    [Fact]
    public void The_same_way_each_time()
    {
        var a = Finder();
        var b = Finder();
        var place = a.Network.Places.Where(p => p.Kingdom.Id != PlayWorld.Start).OrderBy(p => p.Settlement.Id.Kingdom.Coord).ThenBy(p => p.Settlement.Id.Slot).First();
        lock (play.Gate)
        {
            var one = a.Find(PlayWorld.Start, play.StartHamlet, place.Kingdom.Id, place.Settlement.Hamlet, WayChoice.Cheapest);
            var two = b.Find(PlayWorld.Start, play.StartHamlet, place.Kingdom.Id, place.Settlement.Hamlet, WayChoice.Cheapest);
            Assert.NotNull(one);
            Assert.Equal(one.Cells, two!.Cells);
        }
    }
}

/// <summary>The check of skills.md and the clock.</summary>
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
            counts[Checks.Make(new Taker(10, 0), Skill.Running, 8, "the way", Draws.Stream(1, Draws.CheckPurpose, 1, draw)).Roll + 5]++;
        Assert.All(counts, c => Assert.True(c > 0));
        Assert.Equal(5, Array.IndexOf(counts, counts.Max()));
    }

    [Fact]
    public void A_check_adds_the_ability_and_twice_the_rank()
    {
        var result = Checks.Make(new Taker(8, 2), Skill.Pathfinding, 12, "the way", Draws.Stream(9, Draws.CheckPurpose, 3, 0));
        Assert.Equal(12, result.Score);
        Assert.Equal(result.Score + result.Roll >= 12, result.Success);
    }

    [Fact]
    public void A_locked_skill_that_is_not_held_fails()
    {
        for (var draw = 0; draw < 50; draw++)
            Assert.False(Checks.Make(new Taker(20, 5, canTry: false), Skill.PickLocks, 8, "a lock", Draws.Stream(1, Draws.CheckPurpose, 1, draw)).Success);
    }

    [Fact]
    public void A_day_on_land_holds_8_hours_of_travel_and_the_sea_24()
    {
        Assert.Equal(8, Clock.Hours([(8, 0)]));
        Assert.Equal(24 + 4, Clock.Hours([(12, 0)]));
        Assert.Equal(30, Clock.Hours([(0, 30)]));
        Assert.Equal(2, Clock.DayOf(30));
        Assert.Equal(6, Clock.HourOfDay(30));
    }
}
