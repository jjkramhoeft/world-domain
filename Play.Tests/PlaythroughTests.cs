using model;
using WorldGenerator;

namespace Play.Tests;

/// <summary>
/// The playthrough and its save (docs/plans/first-play.md, "The playthrough and its save"): the
/// state is the truth of a save, so a save comes back the same.
/// </summary>
public sealed class PlaythroughTests
{
    private static readonly KingdomId Home = new(2, -1);

    /// <summary>A creation with every part filled: a value of every list a save names, a parent that is added and a story with its places.</summary>
    internal static Creation FullCreation(string givenName = "Ada")
    {
        var race = Race.All[0];
        var player = new Player(race, Sex.Female, 31, 30, 168, 61, Reason.FromId("exile")!, WealthLevel.Comfortable,
            race.SkinColors[0], EyeColor.All[1], HairColor.All[2], Hairstyle.All[0], Outfit.All[0], Color.All[1], Color.All[2], Fabric.All[0],
            [Accessory.All[0], Accessory.All[1]], givenName, 9, 1);
        var sheet = new Sheet(Vocation.Smith, Vocation.Merchant, Grade.All[1],
            Ability.All.ToDictionary(a => a.Id, a => 6 + a.Index % 5), Facet.All.ToDictionary(f => f.Id, f => f.Index % 7 - 3),
            Conviction.All.ToDictionary(c => c.Id, c => c.Index % 5),
            new Dictionary<string, int> { [Skill.Haggling.Id] = 3, [Skill.Forgery.Id] = 0 });
        var story = new Story(["You were banished from Öst-Hallow."],
            [
                new Part("The judge", "The one who ruled against you.", "Mara Stone, an official.", new WorldPoint(1250.5, -80.25), "Öst-Hallow", true, new SettlementId(Home, 3)),
                new Part("The witness", "Somebody saw it.", "A guard of the gate."),
            ], true, false);
        return new Creation(player, sheet, new HouseholdId(Home, 17), Relation.Sibling, "Stone",
            new AddedPerson("Orla", "Stone", Sex.Female, 70, 64, "Mother", "dead"), story);
    }

    private static Playthrough FullPlaythrough()
    {
        var memories = new Memories();
        memories.Put(new PersonId(Home, 17, 2), new Memory(30, 44, new HamletId(40, -12), new Dictionary<string, int> { [Topic.ThisPlace.Id] = 2, [Topic.TheKingdomsAround.Id] = 0 },
            introduced: 31, visits: 2, lastDay: 2));
        var known = new Knowledge();
        known.Learn(Home, Familiarity.Seen, 0);
        known.Learn(new KingdomId(3, -1), Familiarity.HeardOf, 12);
        known.Learn(new HamletId(40, -12), Familiarity.Seen, 4);
        known.Learn(new HamletId(41, -12), Familiarity.HeardOf, 4);
        known.Learn(new HamletId(40, -13), Familiarity.Explored, 20);
        known.Learn(new SettlementId(Home, 3), Familiarity.Seen, 4);
        known.Learn(new WonderKey(new KingdomId(3, -1)), Familiarity.HeardOf, 12);
        known.Learn(new RouteKey(TravelLink.All[0], Home, new HamletId(40, -12), new KingdomId(3, -1), new HamletId(51, -9)), Familiarity.HeardOf, 4);
        known.Learn(new FactionId(Home, 0), Familiarity.HeardOf, 0);
        known.Learn(new HouseholdId(Home, 17), Familiarity.Seen, 30);
        known.Learn(new PersonId(Home, 17, 2), Familiarity.Seen, 30);
        var foundation = new FoundationRef("cellgen", 1, ImageStyle.All[^1], ImageBackground.All[^1]);
        return new Playthrough(foundation, 0xdeadbeef, FullCreation(), new Position(Home, new HamletId(40, -12)), known, hour: 30, actions: 7, memories);
    }

    [Fact]
    public void A_save_comes_back_the_same()
    {
        var before = FullPlaythrough();
        var text = PlaythroughJson.Write(before);
        var after = PlaythroughJson.Read(text);

        Assert.Equal(text, PlaythroughJson.Write(after));
        Assert.Equal(before.Foundation, after.Foundation);
        Assert.Equal((before.Seed, before.Hour, before.Actions, before.Position), (after.Seed, after.Hour, after.Actions, after.Position));
        Assert.Equal(before.Name, after.Name);

        var (was, now) = (before.Creation, after.Creation);
        Assert.Equal(was.Player with { Accessories = [] }, now.Player with { Accessories = [] });
        Assert.Equal(was.Player.Accessories, now.Player.Accessories);
        Assert.Same(was.Player.Race, now.Player.Race);
        Assert.Same(was.Player.Reason, now.Player.Reason);
        Assert.Equal((was.Sheet.Vocation, was.Sheet.SecondVocation, was.Sheet.Grade), (now.Sheet.Vocation, now.Sheet.SecondVocation, now.Sheet.Grade));
        Assert.Equal(was.Sheet.Abilities, now.Sheet.Abilities);
        Assert.Equal(was.Sheet.Facets, now.Sheet.Facets);
        Assert.Equal(was.Sheet.Convictions, now.Sheet.Convictions);
        Assert.Equal(was.Sheet.Skills, now.Sheet.Skills);
        Assert.Equal((was.Home, was.Relation, was.Surname, was.Parent), (now.Home, now.Relation, now.Surname, now.Parent));
        Assert.Equal(was.Story.Knows, now.Story.Knows);
        Assert.Equal(was.Story.After, now.Story.After);
        Assert.Equal((was.Story.SurnameKnown, was.Story.HometownKnown), (now.Story.SurnameKnown, now.Story.HometownKnown));

        Assert.Equal(before.Knowledge.Kingdoms, after.Knowledge.Kingdoms);
        Assert.Equal(before.Knowledge.Hamlets, after.Knowledge.Hamlets);
        Assert.Equal(before.Knowledge.Settlements, after.Knowledge.Settlements);
        Assert.Equal(before.Knowledge.Wonders, after.Knowledge.Wonders);
        Assert.Equal(before.Knowledge.Routes, after.Knowledge.Routes);
        Assert.Equal(before.Knowledge.Factions, after.Knowledge.Factions);
        Assert.Equal(before.Knowledge.Households, after.Knowledge.Households);
        Assert.Equal(before.Knowledge.Persons, after.Knowledge.Persons);
        Assert.Equal(Familiarity.Explored, after.Knowledge.Hamlets[new HamletId(40, -13)].Familiarity);
        Assert.Equal(11, after.Knowledge.Count);

        var (remembered, again) = (before.Memories.Of(new PersonId(Home, 17, 2))!, after.Memories.Of(new PersonId(Home, 17, 2))!);
        Assert.Single(after.Memories.All);
        Assert.Equal((remembered.First, remembered.Last, remembered.Where), (again.First, again.Last, again.Where));
        Assert.Equal((30, 44), (again.First, again.Last));
        Assert.Equal(remembered.Told, again.Told);
        Assert.Equal((2, true, 0, false), (again.ToldOf(Topic.ThisPlace), again.Asked(Topic.TheKingdomsAround), again.ToldOf(Topic.TheRoads), again.Asked(Topic.TheRoads)));
    }

    [Fact]
    public void A_save_from_before_the_knowledge_held_hamlets_and_wonders_still_loads()
    {
        var before = FullPlaythrough();
        var save = System.Text.Json.Nodes.JsonNode.Parse(PlaythroughJson.Write(before))!;
        var knowledge = save["Knowledge"]!.AsObject();
        Assert.True(knowledge.Remove("Hamlets"));
        Assert.True(knowledge.Remove("Wonders"));
        Assert.True(save.AsObject().Remove("Memories"));

        var after = PlaythroughJson.Read(save.ToJsonString());
        Assert.Empty(after.Knowledge.Hamlets);
        Assert.Empty(after.Knowledge.Wonders);
        Assert.Empty(after.Memories.All);
        Assert.Equal(before.Knowledge.Settlements, after.Knowledge.Settlements);
        Assert.Equal(before.Knowledge.Persons, after.Knowledge.Persons);
    }

    [Fact]
    public void A_save_names_a_value_by_its_id_and_an_entity_by_its_identity()
    {
        var text = PlaythroughJson.Write(FullPlaythrough());
        Assert.Contains($"\"Race\": \"{Race.All[0].Id}\"", text);
        Assert.Contains("\"Reason\": \"exile\"", text);
        Assert.Contains("\"Vocation\": \"smith\"", text);
        Assert.Contains("\"Home\": \"2,-1/17\"", text);
        Assert.Contains("\"Id\": \"2,-1/17/2\"", text);
        Assert.Contains("\"Hamlet\": \"40,-12\"", text);
        Assert.Contains("\"Id\": \"41,-12\"", text);
        Assert.Contains("\"Kingdom\": \"3,-1\"", text);
        Assert.Contains("\"As\": \"HeardOf\"", text);
        // What follows from the rest is not written, and neither is a list of the reference data.
        Assert.DoesNotContain("\"Stage\"", text);
        Assert.DoesNotContain("\"Description\"", text);
    }

    [Fact]
    public void A_save_that_is_not_of_this_format_is_refused()
    {
        var text = PlaythroughJson.Write(FullPlaythrough());
        Assert.Contains("format 99", Assert.Throws<SaveException>(() => PlaythroughJson.Read(text.Replace($"\"Format\": {PlaythroughJson.Format}", "\"Format\": 99"))).Message);
        Assert.Throws<SaveException>(() => PlaythroughJson.Read("{ \"Name\": \"not a save\" }"));
        Assert.Throws<SaveException>(() => PlaythroughJson.Read("[1, 2, 3]"));
        Assert.Throws<SaveException>(() => PlaythroughJson.Read("not json"));
        Assert.Throws<SaveException>(() => PlaythroughJson.Read(text[..(text.Length / 2)]));
    }

    [Fact]
    public void A_save_that_names_what_this_version_does_not_have_is_refused()
    {
        var text = PlaythroughJson.Write(FullPlaythrough());
        Assert.Contains("Race", Assert.Throws<SaveException>(() => PlaythroughJson.Read(text.Replace($"\"Race\": \"{Race.All[0].Id}\"", "\"Race\": \"nobody\""))).Message);
        Assert.Throws<SaveException>(() => PlaythroughJson.Read(text.Replace("\"Reason\": \"exile\"", "\"Reason\": \"boredom\"")));
        Assert.Throws<SaveException>(() => PlaythroughJson.Read(text.Replace("\"Home\": \"2,-1/17\"", "\"Home\": \"2,-1\"")));
        Assert.Throws<SaveException>(() => PlaythroughJson.Read(text.Replace("\"Hour\": 30,", "\"Hour\": -30,")));
    }

    [Fact]
    public void The_name_of_a_playthrough_is_the_name_of_the_player_and_its_seed()
    {
        Assert.Equal("ada-stone-deadbeef", FullPlaythrough().Name);
        // A name of no plain letter still names a file.
        var other = new Playthrough(FullPlaythrough().Foundation, 7, FullCreation("Ærø Ö"), new Position(Home, new HamletId(0, 0)), new Knowledge());
        Assert.Equal("r-stone-00000007", other.Name);
        var none = new Playthrough(other.Foundation, 7, FullCreation("Ø") with { Story = new Story([], [], false, false) }, other.Position, new Knowledge());
        Assert.Equal("player-00000007", none.Name);
    }

    [Fact]
    public void A_playthrough_fits_the_world_of_its_seed_only()
    {
        var foundation = FullPlaythrough().Foundation;
        Foundation World(string seed, int version) => new(Seed.FromText(seed), new GeneratorVersion(version), ParameterSet.Default);
        Assert.Equal(WorldFit.Same, foundation.FitOf(World("cellgen", 1)));
        Assert.Equal(WorldFit.Same, foundation.FitOf(World(" cellgen ", 1)));
        Assert.Equal(WorldFit.OtherVersion, foundation.FitOf(World("cellgen", 2)));
        Assert.Equal(WorldFit.OtherWorld, foundation.FitOf(World("another", 1)));
    }

    [Fact]
    public void The_store_saves_lists_and_loads()
    {
        var folder = Path.Combine(Path.GetTempPath(), "play-tests-" + Guid.NewGuid().ToString("n"));
        try
        {
            var store = new PlaythroughStore(folder);
            Assert.Empty(store.List());

            var playthrough = FullPlaythrough();
            var file = store.Save(playthrough);
            Assert.Equal(Path.Combine(folder, "ada-stone-deadbeef.json"), file);
            // A save over the one that was there: one file, and nothing left beside it.
            store.Save(playthrough);
            Assert.Equal([file], Directory.GetFiles(folder));

            var listed = Assert.Single(store.List());
            Assert.Equal(("ada-stone-deadbeef", "Ada Stone", Race.All[0].Name, "cellgen", 30, 2), (listed.Name, listed.Player, listed.Race, listed.Seed, listed.Hour, listed.Day));
            Assert.Null(listed.Error);
            Assert.Equal(PlaythroughJson.Write(playthrough), PlaythroughJson.Write(store.Load(listed.Name)));

            // A file that is no save is listed with its error, and does not hide the others.
            File.WriteAllText(Path.Combine(folder, "broken.json"), "{}");
            Assert.Equal(2, store.List().Count);
            Assert.NotNull(store.List().Single(s => s.Name == "broken").Error);

            // The lines of the talks lie beside the save, one answer a line, and are no save of their own.
            var (who, other) = (new PersonId(Home, 17, 2), new PersonId(Home, 17, 0));
            Assert.Empty(store.SaidBy(playthrough.Name, who));
            store.Keep(playthrough, new Said(who, 30, Topic.ThisPlace.Id, TalkResult.Told, ["Öst-Hallow is a town.", "It has a temple."]));
            store.Keep(playthrough, new Said(other, 31, Topic.TheKingdom.Id, TalkResult.Unknown, []));
            store.Keep(playthrough, new Said(who, 32, Topic.ThisPlace.Id, TalkResult.NoMore, [], "llm"));
            File.AppendAllText(store.LinesFileOf(playthrough.Name), "not a line\n");
            var said = store.SaidBy(playthrough.Name, who);
            Assert.Equal([30, 32], said.Select(s => s.Hour));
            Assert.Equal(["Öst-Hallow is a town.", "It has a temple."], said[0].Lines);
            Assert.Equal((Topic.ThisPlace.Id, TalkResult.Told, Said.Facts, "llm"), (said[0].Topic, said[0].Result, said[0].By, said[1].By));
            Assert.Equal(TalkResult.Unknown, Assert.Single(store.SaidBy(playthrough.Name, other)).Result);
            Assert.Equal(3, File.ReadAllLines(store.LinesFileOf(playthrough.Name)).Length - 1);
            Assert.Equal(2, store.List().Count);

            Assert.Throws<SaveException>(() => store.Load("nobody-00000000"));
            Assert.Throws<SaveException>(() => store.Load("../ada-stone-deadbeef"));
        }
        finally
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }

    [Fact]
    public void The_start_teaches_where_the_player_stands_and_what_leads_from_there()
    {
        var world = World.Create(Seed.DefaultText);
        var kingdom = world.Advance(new KingdomId(0, 0), KingdomStage.Settled);
        var capital = kingdom.Capital!;
        var elsewhere = kingdom.Settlements.First(s => s.Id != capital.Id && kingdom.Routes.All(r => r.From != s.Hamlet && r.To != s.Hamlet || (r.From != capital.Hamlet && r.To != capital.Hamlet)));
        var story = new Story([], [new Part("A place you know", "", "", Settlement: elsewhere.Id, PlaceKnown: true), new Part("A place you do not", "", "", Settlement: new SettlementId(new KingdomId(5, 5), 0))], true, true);

        var playthrough = Playthrough.Begin(world, FullCreation() with { Story = story }, kingdom, capital);
        Assert.Equal((0, 0, new Position(kingdom.Id, capital.Hamlet)), (playthrough.Hour, playthrough.Actions, playthrough.Position));
        Assert.Equal(WorldFit.Same, playthrough.Foundation.FitOf(world.Foundation));

        var known = playthrough.Knowledge;
        Assert.Equal(new Learned(Familiarity.Seen, 0), known.Kingdoms[kingdom.Id]);
        Assert.Equal(new Learned(Familiarity.Seen, 0), known.Settlements[capital.Id]);
        // The start is an arrival: the hamlet is seen, and the hamlets of land around it are heard of.
        Assert.Equal(new Learned(Familiarity.Seen, 0), known.Hamlets[capital.Hamlet]);
        var around = Steps.From(world, playthrough.Position).Select(s => s.To.Hamlet).ToList();
        Assert.NotEmpty(around);
        Assert.All(around, h => Assert.Equal(new Learned(Familiarity.HeardOf, 0), known.Hamlets[h]));
        // A settlement is never known without the hamlet it stands on: the ends of the routes and the place of the story too.
        var settlements = world.Kingdoms.SelectMany(k => k.Settlements).ToDictionary(s => s.Id);
        Assert.All(known.Settlements.Keys, id => Assert.Contains(settlements[id].Hamlet, known.Hamlets.Keys));
        Assert.Equal(around.Append(capital.Hamlet).Concat(known.Settlements.Keys.Select(id => settlements[id].Hamlet)).ToHashSet(), known.Hamlets.Keys.ToHashSet());
        Assert.Equal(new Learned(Familiarity.HeardOf, 0), known.Factions[kingdom.Ruling!.Id]);
        Assert.Equal(Familiarity.HeardOf, known.Settlements[elsewhere.Id].Familiarity);
        Assert.DoesNotContain(new KingdomId(5, 5), known.Kingdoms.Keys);

        // Every route from the capital is heard of, with the settlement at its other end.
        var routes = Network.RoutesAt(world, kingdom.Id, capital.Hamlet);
        Assert.NotEmpty(routes);
        Assert.Superset(kingdom.Routes.Where(r => r.From == capital.Hamlet || r.To == capital.Hamlet).Select(RouteKey.Of).ToHashSet(), routes.Select(RouteKey.Of).ToHashSet());
        Assert.Equal(routes.Select(RouteKey.Of).ToHashSet(), known.Routes.Keys.ToHashSet());
        foreach (var route in routes)
        {
            var (otherKingdom, otherHamlet) = route.From == capital.Hamlet ? (route.ToKingdom, route.To) : (route.FromKingdom, route.From);
            Assert.True(world.StageOf(otherKingdom) >= KingdomStage.Settled);
            if (world.Find(otherKingdom)!.Settlements.FirstOrDefault(s => s.Hamlet == otherHamlet) is { } end)
                Assert.Equal(Familiarity.HeardOf, known.Settlements[end.Id].Familiarity);
        }
        // Nothing else: what it sees, the hamlets around, the ends of the routes and the place of its story.
        Assert.All(known.Settlements.Where(s => s.Key != capital.Id), s => Assert.Equal(new Learned(Familiarity.HeardOf, 0), s.Value));
        Assert.Empty(known.Households);
        Assert.Empty(known.Persons);

        // Two playthroughs of one world have seeds of their own.
        Assert.NotEqual(playthrough.Seed, Playthrough.Begin(world, FullCreation(), kingdom, capital).Seed);
        // And the first save of it comes back the same.
        Assert.Equal(PlaythroughJson.Write(playthrough), PlaythroughJson.Write(PlaythroughJson.Read(PlaythroughJson.Write(playthrough))));
    }
}
