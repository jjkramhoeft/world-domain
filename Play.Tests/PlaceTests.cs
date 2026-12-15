using model;
using WorldGenerator;

namespace Play.Tests;

/// <summary>The place (docs/plans/first-play.md, "The place"): a hamlet as the player meets it, and its text.</summary>
public sealed class PlaceTests(StepWorld shared) : IClassFixture<StepWorld>
{
    private World World => shared.World;

    [Fact]
    public void The_place_of_the_capital_holds_its_land_its_settlement_and_its_persons()
    {
        var place = Place.Of(World, shared.Capital);
        var capital = shared.Kingdom.Capital!;

        Assert.Equal(KingdomStage.Peopled, World.StageOf(shared.Capital.Kingdom));
        Assert.Equal((shared.Capital, capital.Hamlet, capital.Id), (place.At, place.Hamlet.Id, place.Settlement!.Id));
        Assert.Equal(place.Hamlet.County, place.County.Id);
        Assert.NotNull(place.Hamlet.Final);
        // The persons of the place are those of the households of its settlement.
        Assert.Equal(capital.Persons, place.Persons.Count());
        Assert.All(place.Persons, p => Assert.Equal(capital.Id, place.Kingdom.Households[p.Household.Slot].Settlement));

        var text = place.Text;
        Assert.Equal(2, text.Count);
        Assert.StartsWith(place.Hamlet.Biome!.Name, text[0]);
        Assert.Contains($"of {place.Kingdom.Name}", text[0]);
        Assert.Equal($"{capital.Name} stands here, the capital of {place.Kingdom.Name}, with {capital.Persons} persons.", text[1]);
    }

    [Fact]
    public void A_hamlet_without_a_settlement_has_nobody()
    {
        var kingdom = World.Advance(shared.Kingdom.Id, KingdomStage.Settled);
        var empty = kingdom.Hamlets.First(h => !h.IsOcean && kingdom.Settlements.All(s => s.Hamlet != h.Id) && kingdom.Wonder?.Hamlet != h.Id);
        var place = Place.Of(World, new Position(kingdom.Id, empty.Id));
        Assert.Null(place.Settlement);
        Assert.Null(place.Wonder);
        Assert.Empty(place.Persons);
        Assert.Equal("Nobody lives here.", place.Text[1]);
        Assert.Equal(2, place.Text.Count);
    }

    [Fact]
    public void A_town_and_a_village_are_named_by_their_kind()
    {
        var kingdom = World.Advance(shared.Kingdom.Id, KingdomStage.Settled);
        foreach (var settlement in kingdom.Settlements.Where(s => !s.Capital).GroupBy(s => s.Kind).Select(g => g.First()))
        {
            var place = Place.Of(World, new Position(kingdom.Id, settlement.Hamlet));
            Assert.Contains($"{settlement.Name} stands here, a {settlement.Kind.Name.ToLowerInvariant()} of ", place.Text[1]);
        }
    }

    [Fact]
    public void The_place_of_a_wonder_holds_it_and_says_so()
    {
        var (kingdom, wonder) = KingdomStageRules.KingdomsWithin(new KingdomId(0, 0), 2)
            .OrderBy(k => Math.Abs(k.Coord.I) + Math.Abs(k.Coord.J)).ThenBy(k => k.Coord)
            .Select(k => World.Advance(k, KingdomStage.Planned)).Where(k => k.Wonder is not null).Select(k => (k, k.Wonder!)).First();
        var place = Place.Of(World, new Position(kingdom.Id, wonder.Hamlet));
        Assert.Same(wonder.Type, place.Wonder!.Type);
        Assert.Equal($"Here is a wonder: {wonder.Type.Name}.", place.Text[^1]);

        // The hamlet beside it holds no wonder.
        var beside = Steps.From(World, place.At).First().To;
        Assert.Null(Place.Of(World, beside).Wonder);
    }

    [Fact]
    public void A_position_that_names_the_wrong_kingdom_is_no_place()
    {
        Assert.Throws<ArgumentException>(() => Place.Of(World, new Position(new KingdomId(9, 9), shared.Capital.Hamlet)));
    }
}
