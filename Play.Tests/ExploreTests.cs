using model;
using WorldGenerator;

namespace Play.Tests;

/// <summary>
/// The map in four states (docs/plans/map-explored.md): the sea beside an arrival is heard of,
/// a survey explores the hamlet the player stands on, and a person who knows its county
/// explores the land of it as the last thing of its work.
/// </summary>
public sealed class ExploreTests(StepWorld shared) : IClassFixture<StepWorld>
{
    private World World => shared.World;
    private static readonly Creation Hero = PlaythroughTests.FullCreation();

    private Playthrough At(Position at, int hour = 3) =>
        new(FoundationRef.Of(World.Foundation), 1, Hero, at, new Knowledge(), hour: hour);

    private bool IsSea(HamletId hamlet) => World.Cells.HamletShapeOf(hamlet.Coord).Ocean;

    [Fact]
    public void An_arrival_by_the_sea_hears_of_the_sea_beside_it_alone()
    {
        var cells = World.Cells;
        // The first hamlet of land of the kingdoms around the center, by key, that has the sea beside it.
        var (kingdom, shape) = KingdomStageRules.KingdomsWithin(new KingdomId(0, 0), 2).OrderBy(k => k.Coord)
            .SelectMany(k => cells.HamletsOf(k.Coord).Hamlets.Where(h => !h.Ocean && h.Neighbours.Any(n => cells.HamletShapeOf(n).Ocean)).Select(h => (k, h)))
            .First();
        var at = new Position(kingdom, new HamletId(new HamletCellId(shape.Root)));
        var known = new Knowledge();
        Arrival.Teach(known, World, at, 5);

        var sea = shape.Neighbours.Where(n => cells.HamletShapeOf(n).Ocean).Select(n => new HamletId(new HamletCellId(n))).ToList();
        Assert.NotEmpty(sea);
        Assert.All(sea, h => Assert.Equal(new Learned(Familiarity.HeardOf, 5), known.Hamlets[h]));
        // Every hamlet learned is the place, a neighbour of land or a neighbour of the sea, and the sea teaches no kingdom of its own.
        Assert.Equal(shape.Neighbours.Append(shape.Root).ToHashSet(), known.Hamlets.Keys.Select(h => h.Coord).ToHashSet());
        var landKingdoms = shape.Neighbours.Append(shape.Root).Where(n => !cells.HamletShapeOf(n).Ocean).Select(n => new KingdomId(cells.HamletShapeOf(n).Kingdom)).ToHashSet();
        Assert.Equal(landKingdoms, known.Kingdoms.Keys.ToHashSet());
        // The sea is never on offer as a step.
        Assert.All(Steps.From(World, at), s => Assert.False(IsSea(s.To.Hamlet)));
    }

    [Fact]
    public void A_survey_explores_the_hamlet_it_stands_on_once()
    {
        var playthrough = new Playthrough(FoundationRef.Of(World.Foundation), 1, Hero, shared.Capital,
            Playthrough.KnownAtStart(World, shared.Kingdom, shared.Kingdom.Capital!, new Story([], [], true, true)));
        var known = playthrough.Knowledge;
        var (hour, actions) = (playthrough.Hour, playthrough.Actions);
        var (settlement, kingdom) = (known.Settlements[shared.Kingdom.Capital!.Id], known.Kingdoms[shared.Kingdom.Id]);
        var before = known.Hamlets.Where(h => h.Key != shared.Capital.Hamlet).ToList();
        Assert.True(Survey.CanTake(playthrough));

        Survey.Take(playthrough, World);
        Assert.Equal(hour + Rules.SurveyHours, playthrough.Hour);
        Assert.Equal(actions + 1, playthrough.Actions);
        Assert.Equal(new Learned(Familiarity.Explored, playthrough.Hour), known.Hamlets[shared.Capital.Hamlet]);
        // Nothing else changes: the settlement and the kingdom stay seen at the hour they were seen, and no other hamlet is explored.
        Assert.Equal(settlement, known.Settlements[shared.Kingdom.Capital!.Id]);
        Assert.Equal(kingdom, known.Kingdoms[shared.Kingdom.Id]);
        Assert.Equal(before, known.Hamlets.Where(h => h.Key != shared.Capital.Hamlet).ToList());

        Assert.False(Survey.CanTake(playthrough));
        Assert.Throws<InvalidOperationException>(() => Survey.Take(playthrough, World));
        Assert.Equal(hour + Rules.SurveyHours, playthrough.Hour);
    }

    [Fact]
    public void Who_knows_the_county_tells_it_last_and_explores_its_land()
    {
        var place = Place.Of(World, shared.Capital);
        var hamlet = shared.Capital.Hamlet;
        var asked = 0;
        foreach (var person in place.Persons.Where(p => Rules.KnowsTheCounty(p.Vocation) && Talks.CanTell(p, Topic.Vocation)))
        {
            // Introduced, and back on many days: every topic the regard can open is open.
            var playthrough = At(shared.Capital);
            playthrough.Memories.Put(person.Id, new Memory(0, 3, hamlet, introduced: 0, visits: 9, lastDay: Clock.DayOf(3)));
            var told = new List<Told>();
            for (var one = Talks.Ask(playthrough, World, person.Id, Topic.Vocation); one.Result == TalkResult.Told; one = Talks.Ask(playthrough, World, person.Id, Topic.Vocation))
                told.Add(one);
            if (told.Count == 0) continue;
            asked++;

            Assert.Equal($"I know every corner of {place.County.Name ?? "this county"}.", Assert.Single(told[^1].Lines));
            var land = place.County.Hamlets.Where(h => !IsSea(h.Id)).Select(h => h.Id).ToHashSet();
            Assert.NotEmpty(land);
            var known = playthrough.Knowledge;
            Assert.Equal(land, known.Hamlets.Where(h => h.Value.Familiarity == Familiarity.Explored).Select(h => h.Key).ToHashSet());
            Assert.All(known.Hamlets.Keys, h => Assert.False(IsSea(h)));
            // Being told of land is not being there: every settlement and wonder on it is heard of only.
            Assert.All(known.Settlements.Values, l => Assert.Equal(Familiarity.HeardOf, l.Familiarity));
            Assert.All(known.Wonders.Values, l => Assert.Equal(Familiarity.HeardOf, l.Familiarity));
            Assert.Equal(Familiarity.HeardOf, known.Kingdoms[shared.Kingdom.Id].Familiarity);
        }
        Assert.True(asked > 0, "Nobody at the capital who knows its county told of its work.");

        // Who does not know the county tells nothing of it, and explores nothing.
        var other = place.Persons.First(p => p.Vocation is not null && !Rules.KnowsTheCounty(p.Vocation) && !Covers.Keeps(p) && Talks.CanTell(p, Topic.Vocation));
        var plain = At(shared.Capital);
        plain.Memories.Put(other.Id, new Memory(0, 3, hamlet, introduced: 0, visits: 9, lastDay: Clock.DayOf(3)));
        while (Talks.Ask(plain, World, other.Id, Topic.Vocation).Result == TalkResult.Told) { }
        Assert.DoesNotContain(plain.Knowledge.Hamlets.Values, l => l.Familiarity == Familiarity.Explored);
    }
}
