using System.Diagnostics;
using model;
using WorldGenerator;
using Xunit.Abstractions;

namespace Play.Tests;

/// <summary>One world for the tests of the step: the kingdom (0, 0) of the default seed, Settled.</summary>
public sealed class StepWorld
{
    public World World { get; } = World.Create(Seed.DefaultText);
    public Kingdom Kingdom { get; }
    public Position Capital { get; }

    public StepWorld()
    {
        Kingdom = World.Advance(new KingdomId(0, 0), KingdomStage.Settled);
        Capital = new Position(Kingdom.Id, Kingdom.Capital!.Hamlet);
    }

    /// <summary>A land hamlet of the kingdom with a land hamlet of another kingdom beside it: the first by key.</summary>
    public static (Position Here, KingdomId Other) AtBorder(World world, KingdomId id)
    {
        var cells = world.Cells;
        foreach (var shape in cells.HamletsOf(id.Coord).Hamlets)
        {
            if (shape.Ocean) continue;
            foreach (var root in shape.Neighbours)
                if (cells.HamletShapeOf(root) is { Ocean: false } there && there.Kingdom != id.Coord)
                    return (new Position(id, new HamletId(new HamletCellId(shape.Root))), new KingdomId(there.Kingdom));
        }
        throw new InvalidOperationException($"{id} has no border on land.");
    }
}

/// <summary>Travel by steps (docs/plans/first-play.md, "Travel by steps"): where a step can go, what it costs, and the action.</summary>
public sealed class StepTests(StepWorld shared) : IClassFixture<StepWorld>
{
    private World World => shared.World;

    private static Hamlet HamletOf(World world, Position at) => world.Find(at.Kingdom)!.Hamlets.First(h => h.Id == at.Hamlet);

    [Fact]
    public void A_step_goes_to_every_neighbouring_hamlet_of_land_and_to_no_other()
    {
        var cells = World.Cells;
        foreach (var hamlet in shared.Kingdom.Hamlets.Where(h => !h.IsOcean).Take(40))
        {
            var from = new Position(shared.Kingdom.Id, hamlet.Id);
            var steps = Steps.From(World, from);
            var land = cells.HamletShapeOf(hamlet.Id.Coord).Neighbours.Where(n => !cells.HamletShapeOf(n).Ocean).ToList();
            Assert.Equal(land, steps.Select(s => s.To.Hamlet.Coord));
            Assert.DoesNotContain(from, steps.Select(s => s.To));
            Assert.All(steps, s => Assert.Equal(new KingdomId(cells.HamletShapeOf(s.To.Hamlet.Coord).Kingdom), s.To.Kingdom));
            Assert.All(steps, s => Assert.False(HamletOf(World, s.To).IsOcean));
        }
    }

    [Fact]
    public void A_step_costs_its_km_times_the_ground_and_the_biome_of_the_hamlet_entered_over_the_pace()
    {
        var checkedSteps = 0;
        foreach (var hamlet in shared.Kingdom.Hamlets.Where(h => !h.IsOcean).Take(40))
            foreach (var step in Steps.From(World, new Position(shared.Kingdom.Id, hamlet.Id)))
            {
                var there = HamletOf(World, step.To);
                var county = World.Find(step.To.Kingdom)!.Counties.First(c => c.Id == there.County);
                Assert.NotNull(there.Final);
                Assert.Equal(hamlet.Site.DistanceTo(there.Site) / 1000, step.Km, 9);
                var hours = step.Km * Rules.GroundFactor(county.Elevation!) * there.Final!.Biome!.Factors.RoadCost / Rules.PaceKmAnHour * (step.Road ? Rules.RoadShare : 1);
                Assert.Equal(Math.Max(1, (int)Math.Ceiling(hours - 1e-9)), step.Hours);
                checkedSteps++;
            }
        Assert.True(checkedSteps > 100);
    }

    [Fact]
    public void The_hours_of_a_step_are_whole_and_a_road_halves_them()
    {
        Assert.Equal(2, Steps.HoursOf(8, Elevation.FlatLand, Biome.TemperateGrassland, road: false));
        Assert.Equal(1, Steps.HoursOf(8, Elevation.FlatLand, Biome.TemperateGrassland, road: true));
        Assert.Equal(40, Steps.HoursOf(8, Elevation.Mountains, Biome.IceAndSnow, road: false));
        Assert.Equal(3, Steps.HoursOf(8.1, Elevation.FlatLand, Biome.TemperateGrassland, road: false));
        Assert.Equal(1, Steps.HoursOf(0.5, Elevation.FlatLand, Biome.TemperateGrassland, road: true));
        Assert.Equal((1, 1.15, 1.8, 4), (Rules.GroundFactor(Elevation.FlatLand), Rules.GroundFactor(Elevation.Lowland), Rules.GroundFactor(Elevation.Hills), Rules.GroundFactor(Elevation.Mountains)));
    }

    [Fact]
    public void A_step_back_is_on_offer_and_a_road_runs_both_ways()
    {
        foreach (var hamlet in shared.Kingdom.Hamlets.Where(h => !h.IsOcean).Take(40))
        {
            var from = new Position(shared.Kingdom.Id, hamlet.Id);
            foreach (var step in Steps.From(World, from))
            {
                var back = Steps.From(World, step.To).SingleOrDefault(s => s.To == from);
                Assert.NotNull(back);
                Assert.Equal((step.Km, step.Road), (back.Km, back.Road));
            }
        }
    }

    [Fact]
    public void The_roads_from_the_capital_are_those_of_the_travel_network()
    {
        var steps = Steps.From(World, shared.Capital);
        var roads = shared.Kingdom.Routes.Where(r => r.Kind == TravelLink.Road && (r.From == shared.Capital.Hamlet || r.To == shared.Capital.Hamlet)).ToList();
        Assert.NotEmpty(roads);
        Assert.Contains(steps, s => s.Road);
        // Every road that leaves the capital leaves it by a step on a road: the first hamlet its points reach.
        foreach (var route in roads)
        {
            var points = route.Stretches.Where(s => s.Kind == TravelLink.Road).SelectMany(s => s.Points).ToList();
            if (route.To == shared.Capital.Hamlet) points.Reverse();
            var first = points.Select(p => World.Cells.CellAt(p).Hamlet).FirstOrDefault(h => h != shared.Capital.Hamlet.Coord);
            if (first != default) Assert.Contains(steps, s => s.Road && s.To.Hamlet.Coord == first);
        }
        // And a hamlet no road touches has no step on one.
        var onRoads = shared.Kingdom.Routes.SelectMany(r => r.Stretches).Where(s => s.Kind == TravelLink.Road)
            .SelectMany(s => s.Points).Select(p => World.Cells.CellAt(p).Hamlet).ToHashSet();
        var off = shared.Kingdom.Hamlets.First(h => !h.IsOcean && !onRoads.Contains(h.Id.Coord) && World.Cells.HamletShapeOf(h.Id.Coord).Neighbours.All(n => World.Cells.HamletShapeOf(n).Kingdom == shared.Kingdom.Id.Coord));
        Assert.All(Steps.From(World, new Position(shared.Kingdom.Id, off.Id)), s => Assert.False(s.Road));
    }

    [Fact]
    public void A_step_at_a_border_leads_into_the_other_kingdom()
    {
        var (here, other) = StepWorld.AtBorder(World, shared.Kingdom.Id);
        var across = Steps.From(World, here).Where(s => s.To.Kingdom == other).ToList();
        Assert.NotEmpty(across);
        // The kingdom across is taken as far as the cost reads: its final biomes and its roads.
        Assert.True(World.StageOf(other) >= KingdomStage.Settled);
        Assert.All(across, s => Assert.NotNull(HamletOf(World, s.To).Final));
    }

    [Fact]
    public void The_steps_do_not_depend_on_which_kingdom_was_made_first()
    {
        var (here, other) = StepWorld.AtBorder(World, shared.Kingdom.Id);
        var expected = Steps.From(World, here);

        // Another world of the same seed: the kingdom across first and as far as it goes, then the steps.
        var second = WorldGenerator.World.Create(Seed.DefaultText);
        second.Advance(other, KingdomStage.Peopled);
        Assert.Equal(expected, Steps.From(second, here));
        // And once more after the kingdoms were dropped and made again.
        second.Evict(other);
        second.Evict(here.Kingdom);
        Assert.Equal(expected, Steps.From(second, here));
    }

    [Fact]
    public void The_step_moves_the_player_and_the_clock_and_is_one_action()
    {
        var foundation = FoundationRef.Of(World.Foundation);
        var playthrough = new Playthrough(foundation, 1, PlaythroughTests.FullCreation(), shared.Capital, new Knowledge(), hour: 5, actions: 2);
        var offered = Steps.From(World, shared.Capital)[0];

        var taken = Steps.Take(playthrough, World, offered.To.Hamlet);
        Assert.Equal(offered, taken);
        Assert.Equal((5 + offered.Hours, offered.To, 3), (playthrough.Hour, playthrough.Position, playthrough.Actions));
        Assert.Equal(KingdomStage.Peopled, World.StageOf(offered.To.Kingdom));

        // A hamlet that is no neighbour, and the hamlet the player is at, are no step: nothing changes.
        var far = shared.Kingdom.Hamlets.First(h => !h.IsOcean && h.Id != playthrough.Position.Hamlet
            && Steps.From(World, playthrough.Position).All(s => s.To.Hamlet != h.Id));
        Assert.Throws<InvalidOperationException>(() => Steps.Take(playthrough, World, far.Id));
        Assert.Throws<InvalidOperationException>(() => Steps.Take(playthrough, World, playthrough.Position.Hamlet));
        Assert.Equal((5 + offered.Hours, offered.To, 3), (playthrough.Hour, playthrough.Position, playthrough.Actions));

        // The save holds the step.
        var loaded = PlaythroughJson.Read(PlaythroughJson.Write(playthrough));
        Assert.Equal((playthrough.Hour, playthrough.Position, playthrough.Actions), (loaded.Hour, loaded.Position, loaded.Actions));
    }

    [Fact]
    public void A_position_that_names_the_wrong_kingdom_is_refused()
    {
        Assert.Throws<ArgumentException>(() => Steps.From(World, new Position(new KingdomId(9, 9), shared.Capital.Hamlet)));
        Assert.Throws<ArgumentException>(() => Arrival.Teach(new Knowledge(), World, new Position(new KingdomId(9, 9), shared.Capital.Hamlet), 0));
    }

    private static Settlement? SettlementAt(World world, Position at) => world.Find(at.Kingdom)!.Settlements.FirstOrDefault(s => s.Hamlet == at.Hamlet);

    [Fact]
    public void An_arrival_teaches_the_place_as_seen_and_the_hamlets_around_as_heard_of()
    {
        var playthrough = new Playthrough(FoundationRef.Of(World.Foundation), 1, PlaythroughTests.FullCreation(), shared.Capital,
            Playthrough.KnownAtStart(World, shared.Kingdom, shared.Kingdom.Capital!, new Story([], [], true, true)));
        var known = playthrough.Knowledge;
        var from = playthrough.Position;

        // Walk five steps, each to the first hamlet not seen yet.
        for (var walked = 0; walked < 5; walked++)
        {
            var next = Steps.From(World, playthrough.Position).First(s => known.Hamlets[s.To.Hamlet].Familiarity == Familiarity.HeardOf);
            var before = known.Hamlets[next.To.Hamlet];
            Steps.Take(playthrough, World, next.To.Hamlet);
            var (at, hour) = (playthrough.Position, playthrough.Hour);

            Assert.Equal(new Learned(Familiarity.Seen, hour), known.Hamlets[at.Hamlet]);
            Assert.Equal(Familiarity.Seen, known.Kingdoms[at.Kingdom].Familiarity);
            if (SettlementAt(World, at) is { } settlement) Assert.Equal(new Learned(Familiarity.Seen, hour), known.Settlements[settlement.Id]);
            // It was heard of at the hour of an earlier arrival, and every hamlet of land around is known now.
            Assert.True(before.Hour < hour);
            foreach (var step in Steps.From(World, at))
            {
                Assert.True(known.Hamlets.ContainsKey(step.To.Hamlet));
                Assert.True(known.Kingdoms.ContainsKey(step.To.Kingdom));
                if (SettlementAt(World, step.To) is { } beside) Assert.True(known.Settlements.ContainsKey(beside.Id));
            }
        }
        // What was seen stays seen at the hour it was seen, and nobody is learned by walking past.
        Assert.Equal(new Learned(Familiarity.Seen, 0), known.Hamlets[from.Hamlet]);
        Assert.Equal(6, known.Hamlets.Values.Count(l => l.Familiarity == Familiarity.Seen));
        Assert.Empty(known.Persons);
        Assert.Empty(known.Households);
        // No ocean hamlet is learned.
        Assert.All(known.Hamlets.Keys, h => Assert.False(World.Cells.HamletShapeOf(h.Coord).Ocean));
    }

    [Fact]
    public void A_wonder_is_heard_of_from_the_hamlet_beside_it_and_seen_at_its_own()
    {
        // The nearest kingdom to the center that holds a wonder with a hamlet of land beside it.
        var (kingdom, wonder) = KingdomStageRules.KingdomsWithin(new KingdomId(0, 0), 2)
            .OrderBy(k => Math.Abs(k.Coord.I) + Math.Abs(k.Coord.J)).ThenBy(k => k.Coord)
            .Select(k => World.Advance(k, KingdomStage.Planned)).Where(k => k.Wonder is not null).Select(k => (k, k.Wonder!)).First();
        var at = new Position(kingdom.Id, wonder.Hamlet);
        var beside = Steps.From(World, at).First().To;
        var key = new WonderKey(kingdom.Id);

        var known = new Knowledge();
        Arrival.Teach(known, World, beside, 3);
        Assert.Equal(new Learned(Familiarity.HeardOf, 3), known.Wonders[key]);
        Arrival.Teach(known, World, at, 9);
        Assert.Equal(new Learned(Familiarity.Seen, 9), known.Wonders[key]);
        Assert.Single(known.Wonders);

        // A hamlet with no wonder on it or beside it teaches none.
        var far = World.Find(kingdom.Id)!.Hamlets.First(h => !h.IsOcean && h.Id != wonder.Hamlet
            && !World.Cells.HamletShapeOf(h.Id.Coord).Neighbours.Contains(wonder.Hamlet.Coord));
        var elsewhere = new Knowledge();
        Arrival.Teach(elsewhere, World, new Position(kingdom.Id, far.Id), 0);
        Assert.Empty(elsewhere.Wonders);
    }

    [Fact]
    public void What_an_arrival_teaches_does_not_depend_on_which_kingdom_was_made_first()
    {
        var (here, other) = StepWorld.AtBorder(World, shared.Kingdom.Id);
        string Taught(World world)
        {
            var known = new Knowledge();
            Arrival.Teach(known, world, here, 4);
            return PlaythroughJson.Write(new Playthrough(FoundationRef.Of(world.Foundation), 1, PlaythroughTests.FullCreation(), here, known));
        }
        var expected = Taught(World);
        Assert.Contains(other, PlaythroughJson.Read(expected).Knowledge.Kingdoms.Keys);

        // A world that holds nothing, and one that holds the kingdom across as far as it goes.
        Assert.Equal(expected, Taught(WorldGenerator.World.Create(Seed.DefaultText)));
        var second = WorldGenerator.World.Create(Seed.DefaultText);
        second.Advance(other, KingdomStage.Peopled);
        Assert.Equal(expected, Taught(second));
    }
}

/// <summary>
/// The measurements of docs/plans/first-play.md, "To measure", for the step. They run only with
/// PLAY_MEASURE=1, and write what they find:
/// <c>dotnet test Play.Tests -c Release --filter StepMeasures --logger "console;verbosity=detailed"</c>.
/// </summary>
public sealed class StepMeasures(ITestOutputHelper output)
{
    [Fact]
    public void The_hours_across_a_kingdom_and_the_wait_at_a_border()
    {
        if (Environment.GetEnvironmentVariable("PLAY_MEASURE") != "1") return;

        var world = World.Create(Seed.DefaultText);
        var watch = Stopwatch.StartNew();
        var kingdom = world.Advance(new KingdomId(0, 0), KingdomStage.Peopled);
        output.WriteLine($"The kingdom (0, 0) Peopled: {watch.Elapsed.TotalSeconds:0.0} s");
        var capital = new Position(kingdom.Id, kingdom.Capital!.Hamlet);

        // The fewest hours from the capital to every land hamlet of the kingdom, by steps within it.
        var own = kingdom.Hamlets.Where(h => !h.IsOcean).Select(h => h.Id).ToHashSet();
        var best = new Dictionary<HamletId, (int Hours, int Steps)> { [capital.Hamlet] = (0, 0) };
        var queue = new PriorityQueue<HamletId, int>();
        queue.Enqueue(capital.Hamlet, 0);
        var all = new List<Step>();
        var offered = new List<double>();
        watch.Restart();
        var asked = 0;
        while (queue.TryDequeue(out var at, out var hours))
        {
            if (best[at].Hours < hours) continue;
            var steps = Steps.From(world, new Position(kingdom.Id, at));
            asked++;
            all.AddRange(steps);
            offered.Add(steps.Count);
            foreach (var step in steps.Where(s => own.Contains(s.To.Hamlet)))
                if (!best.TryGetValue(step.To.Hamlet, out var was) || hours + step.Hours < was.Hours)
                {
                    best[step.To.Hamlet] = (hours + step.Hours, best[at].Steps + 1);
                    queue.Enqueue(step.To.Hamlet, hours + step.Hours);
                }
        }
        output.WriteLine($"The steps of {asked} hamlets asked for in {watch.Elapsed.TotalSeconds:0.0} s, the kingdoms around settled on the way: {world.HeldCount} kingdoms held");

        static double Median(IEnumerable<double> values)
        {
            var sorted = values.Order().ToList();
            return sorted.Count == 0 ? double.NaN : sorted[sorted.Count / 2];
        }
        string Days(int hours) => $"{hours} h ({hours / 8.0:0.0} days of 8 h)";

        output.WriteLine($"Land hamlets of the kingdom: {own.Count}, reached by steps from the capital: {best.Count}");
        output.WriteLine($"Steps on offer from a hamlet: least {offered.Min():0}, median {Median(offered):0}, most {offered.Max():0}");
        output.WriteLine($"Steps: {all.Count}, on a road {all.Count(s => s.Road)} ({100.0 * all.Count(s => s.Road) / all.Count:0} %)");
        output.WriteLine($"Km of a step: least {all.Min(s => s.Km):0.0}, median {Median(all.Select(s => s.Km)):0.0}, most {all.Max(s => s.Km):0.0}");
        output.WriteLine($"Hours of a step off a road: least {all.Where(s => !s.Road).Min(s => s.Hours)}, median {Median(all.Where(s => !s.Road).Select(s => (double)s.Hours)):0}, most {all.Where(s => !s.Road).Max(s => s.Hours)}");
        output.WriteLine($"Hours of a step on a road: least {all.Where(s => s.Road).Min(s => s.Hours)}, median {Median(all.Where(s => s.Road).Select(s => (double)s.Hours)):0}, most {all.Where(s => s.Road).Max(s => s.Hours)}");
        foreach (var group in all.GroupBy(s => s.Hours switch { <= 2 => "1 to 2 h", <= 4 => "3 to 4 h", <= 8 => "5 to 8 h", <= 16 => "9 to 16 h", _ => "more than 16 h" }).OrderBy(g => g.Min(s => s.Hours)))
            output.WriteLine($"  steps of {group.Key}: {100.0 * group.Count() / all.Count:0} %");

        var farthest = best.MaxBy(b => b.Value.Hours);
        output.WriteLine($"The farthest hamlet from the capital: {Days(farthest.Value.Hours)}, {farthest.Value.Steps} steps");
        output.WriteLine($"To a hamlet of the kingdom, median: {Days((int)Median(best.Values.Select(b => (double)b.Hours)))}, {Median(best.Values.Select(b => (double)b.Steps)):0} steps");
        foreach (var settlement in kingdom.Settlements.Where(s => s.Hamlet != capital.Hamlet).OrderBy(s => best[s.Hamlet].Hours))
            output.WriteLine($"  to {settlement.Name} ({settlement.Kind.Name.ToLowerInvariant()}): {Days(best[settlement.Hamlet].Hours)}, {best[settlement.Hamlet].Steps} steps");

        // The wait at a border, in a world that holds the kingdom of the player only as far as play has taken it.
        var fresh = World.Create(Seed.DefaultText);
        fresh.Advance(kingdom.Id, KingdomStage.Peopled);
        var (here, other) = StepWorld.AtBorder(fresh, kingdom.Id);
        watch.Restart();
        var across = Steps.From(fresh, here).First(s => s.To.Kingdom == other);
        output.WriteLine($"The steps at a border, which settle the kingdom across: {watch.Elapsed.TotalSeconds:0.0} s");
        var playthrough = new Playthrough(FoundationRef.Of(fresh.Foundation), 1, PlaythroughTests.FullCreation(), here, new Knowledge());
        watch.Restart();
        Steps.Take(playthrough, fresh, across.To.Hamlet);
        output.WriteLine($"The step across, which peoples it: {watch.Elapsed.TotalSeconds:0.0} s");
        watch.Restart();
        Steps.From(fresh, playthrough.Position);
        output.WriteLine($"The steps from there: {watch.Elapsed.TotalMilliseconds:0} ms");
    }

    [Fact]
    public void How_the_map_fills_and_the_save_grows_on_a_walk()
    {
        if (Environment.GetEnvironmentVariable("PLAY_MEASURE") != "1") return;

        var world = World.Create(Seed.DefaultText);
        var kingdom = world.Advance(new KingdomId(0, 0), KingdomStage.Peopled);
        var playthrough = Playthrough.Begin(world, PlaythroughTests.FullCreation(), kingdom, kingdom.Capital!);
        var known = playthrough.Knowledge;
        // An explorer: a hamlet it has not seen where there is one, the one it saw longest ago otherwise. A draw breaks a tie.
        var draw = new Random(1);
        var folder = Path.Combine(Path.GetTempPath(), "play-measure-" + Guid.NewGuid().ToString("n"));
        var store = new PlaythroughStore(folder);
        var watch = Stopwatch.StartNew();
        double slowest = 0;
        try
        {
            for (var walked = 1; walked <= 1000; walked++)
            {
                var steps = Steps.From(world, playthrough.Position);
                var next = steps.OrderBy(s => known.Hamlets[s.To.Hamlet].Familiarity == Familiarity.HeardOf ? -1 : known.Hamlets[s.To.Hamlet].Hour)
                    .ThenBy(_ => draw.Next()).First();
                var one = Stopwatch.StartNew();
                Steps.Take(playthrough, world, next.To.Hamlet);
                slowest = Math.Max(slowest, one.Elapsed.TotalSeconds);
                if (walked is not (10 or 100 or 1000)) continue;

                var walk = watch.Elapsed.TotalSeconds;
                one.Restart();
                var file = store.Save(playthrough);
                var write = one.Elapsed.TotalMilliseconds;
                one.Restart();
                store.Load(playthrough.Name);
                var read = one.Elapsed.TotalMilliseconds;
                int Seen<T>(IReadOnlyDictionary<T, Learned> of) => of.Values.Count(l => l.Familiarity == Familiarity.Seen);
                output.WriteLine($"After {walked} steps: day {Clock.DayOf(playthrough.Hour)} ({playthrough.Hour} h), walked in {walk:0.0} s, the slowest step {slowest:0.00} s, {world.HeldCount} kingdoms held");
                output.WriteLine($"  hamlets {Seen(known.Hamlets)} seen and {known.Hamlets.Count - Seen(known.Hamlets)} heard of, settlements {Seen(known.Settlements)} and {known.Settlements.Count - Seen(known.Settlements)}, "
                    + $"kingdoms {Seen(known.Kingdoms)} and {known.Kingdoms.Count - Seen(known.Kingdoms)}, wonders {Seen(known.Wonders)} and {known.Wonders.Count - Seen(known.Wonders)}: {known.Count} things known");
                output.WriteLine($"  the save: {new FileInfo(file).Length / 1024.0:0.0} KB, written in {write:0} ms, read in {read:0} ms");
            }
        }
        finally
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }
}
