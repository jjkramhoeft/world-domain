using model;
using WorldGenerator;

namespace Play.Tests;

/// <summary>
/// The default world, shared by the tests of play, with a player made by hand: the head of a
/// household of the kingdom (0, 0), as if it were a sibling of itself. The start demo makes the
/// player with the find; the tests need only a sheet and a home.
/// </summary>
public sealed class PlayWorld
{
    public const string Collection = "the play world";

    public static readonly KingdomId Start = new(0, 0);

    public PlayWorld()
    {
        var kingdom = World.Advance(Start, KingdomStage.Peopled);
        StartHamlet = (kingdom.Capital ?? kingdom.Settlements[0]).Hamlet;
        var household = kingdom.Households.First(h => h.Head is { Vocation: not null, Stats: not null } && h.Settlement != (kingdom.Capital ?? kingdom.Settlements[0]).Id);
        Creation = CreationOf(household);
    }

    public World World { get; } = World.Create(model.Seed.DefaultText);

    /// <summary>The gate every use of the shared world goes through.</summary>
    public object Gate { get; } = new();

    public HamletId StartHamlet { get; }

    public Creation Creation { get; }

    /// <summary>A player with the stats, the skills and the household of the head of a household.</summary>
    public static Creation CreationOf(Household household)
    {
        var head = household.Head!;
        var stats = head.Stats!;
        var player = new Player(head.Race, head.Sex, head.Age, head.HumanAge, stats.GrownHeightCm, stats.GrownWeightKg, Reason.FromId("journeyman")!,
            household.Wealth, null, null, null, null, null, null, null, null, [], head.GivenName, 0, 0);
        var sheet = new Sheet(head.Vocation, null, head.Grade,
            Ability.All.ToDictionary(a => a.Id, a => stats.Grown(a)),
            Facet.All.ToDictionary(f => f.Id, f => stats.Of(f)),
            Conviction.All.ToDictionary(c => c.Id, c => stats.Of(c)),
            head.Skills.ToDictionary(s => s.Skill.Id, s => s.Rank));
        return new Creation(player, sheet, household.Id, Relation.Sibling, household.Surname, null, new Story([], [], true, false));
    }

    /// <summary>A new playthrough on the shared world, with a playthrough seed of the test's.</summary>
    public Session Begin(uint playSeed) => Session.Begin(World, Creation, Start, StartHamlet, "test", Gate, playSeed);
}

[CollectionDefinition(PlayWorld.Collection)]
public sealed class PlayWorldCollection : ICollectionFixture<PlayWorld>;

/// <summary>
/// A tour of legs that every test plays the same way: each leg goes to the first place of a rule
/// that has a way, the rules taken in turn. It reaches a road, a village on no road, another
/// kingdom and a water route where there is one.
/// </summary>
public static class Tour
{
    /// <summary>The destination of leg <paramref name="leg"/> from where the player stands; null where no place has a way.</summary>
    public static (KingdomId Kingdom, HamletId Hamlet)? Next(Session session, int leg)
    {
        var at = session.State.Position!;
        var network = session.Around();
        var here = network.SpotOf(at.Kingdom, at.Hamlet) ?? default;
        var places = network.Places.Where(p => !(p.Kingdom.Id == at.Kingdom && p.Settlement.Hamlet == at.Hamlet)).ToList();
        var onRoads = network.Routes.SelectMany(network.StopsOn).Select(s => s.Village.Settlement.Id).ToHashSet();
        IEnumerable<Place> Nearest(IEnumerable<Place> among) => among.OrderBy(p => p.Spot.DistanceTo(here)).ThenBy(p => p.Settlement.Id.Slot);
        var routes = network.RoutesAt(at.Kingdom, at.Hamlet).ToList();
        Place? End(TravelLink kind) => routes.Where(r => r.Kind == kind)
            .Select(r => Network.OtherEnd(r, at.Kingdom, at.Hamlet)).Select(e => network.PlaceAt(e.Kingdom, e.Hamlet)).FirstOrDefault(p => p is not null);

        var choices = (leg % 4) switch
        {
            0 => [End(TravelLink.Road), .. Nearest(places.Where(p => !p.Settlement.IsVillage))],
            1 => Nearest(places.Where(p => p.Settlement.IsVillage && !onRoads.Contains(p.Settlement.Id))).Cast<Place?>(),
            2 => Nearest(places.Where(p => p.Kingdom.Id != at.Kingdom)).Cast<Place?>(),
            _ => [End(TravelLink.RiverRoute), End(TravelLink.SeaLane), .. Nearest(places.Where(p => p.Kingdom.Id != at.Kingdom)).Reverse()],
        };
        foreach (var place in choices)
            if (place is not null && session.WaysTo(place.Kingdom.Id, place.Settlement.Hamlet).Count > 0)
                return (place.Kingdom.Id, place.Settlement.Hamlet);
        return null;
    }

    /// <summary>Plays <paramref name="legs"/> legs of the tour from leg <paramref name="first"/>: set out by the cheapest way, and arrive.</summary>
    public static void Play(Session session, int legs, Action? afterEach = null, int first = 0)
    {
        for (var leg = first; leg < first + legs; leg++)
        {
            if (Next(session, leg) is not { } to) continue;
            Assert.NotNull(session.SetOut(to.Kingdom, to.Hamlet, WayChoice.Cheapest));
            afterEach?.Invoke();
            Assert.True(session.Arrive());
            afterEach?.Invoke();
        }
    }
}
