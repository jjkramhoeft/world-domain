using model;
using Portraits;
using Voices;
using WorldGenerator;

namespace Play.Tests;

/// <summary>
/// The words of a person (docs/plans/first-play.md, "The LLM"), without ComfyUI: the workflow of
/// text against its file, the text a line is written from, and the reading of a line against its
/// facts. No test writes a line.
/// </summary>
public sealed class VoiceTests(StepWorld shared) : IClassFixture<StepWorld>
{
    private (Person Person, Household Home, Settlement Settlement, Kingdom Kingdom) Somebody(Func<Person, bool> fits)
    {
        var place = Place.Of(shared.World, shared.Capital);
        var person = place.Persons.First(fits);
        return (person, place.Kingdom.Households[person.Household.Slot], place.Settlement!, place.Kingdom);
    }

    [Fact]
    public void Every_workflow_of_text_has_its_file_and_the_inputs_it_names()
    {
        Assert.Equal(TextWorkflow.All.Count, TextWorkflow.All.Select(w => w.Id).Distinct().Count());
        Assert.All(TextWorkflow.All, w => Assert.Empty(w.Unknown()));
        Assert.All(TextWorkflow.All, w => Assert.Same(w, TextWorkflow.Find(w.Id)));
        Assert.Same(TextWorkflow.All[0], TextWorkflow.Default);
    }

    [Fact]
    public void A_filled_workflow_holds_the_texts_the_seed_and_the_temperature()
    {
        var w = TextWorkflow.Default;
        var filled = w.Fill("who speaks", "what is asked", 4000000000, 0.5);
        string Text(NodeInput at) => filled[at.Node]!["inputs"]![at.Input]!.GetValue<string>();
        Assert.Equal(("who speaks", "what is asked"), (Text(w.System), Text(w.Prompt)));
        Assert.Equal(4000000000u, filled[w.Seed.Node]!["inputs"]![w.Seed.Input]!.GetValue<uint>());
        Assert.Equal(0.5, filled[w.Temperature!.Node]!["inputs"]![w.Temperature.Input]!.GetValue<double>());
        // The export is not changed by a line, and a line that names no temperature keeps that of the export.
        Assert.NotEqual("who speaks", w.Load()[w.System.Node]!["inputs"]![w.System.Input]!.GetValue<string>());
        Assert.Equal(w.Load()[w.Temperature.Node]!["inputs"]![w.Temperature.Input]!.GetValue<double>(),
            w.Fill("a", "b", 1)[w.Temperature.Node]!["inputs"]![w.Temperature.Input]!.GetValue<double>());
        Assert.True(w.Fills(w.Prompt.Node, w.Prompt.Input));
        Assert.False(w.Fills(w.Output, "source"));
    }

    [Fact]
    public void The_text_of_a_line_says_who_speaks_and_how()
    {
        var (person, home, settlement, kingdom) = Somebody(p => p.HumanAge >= 30 && p.Vocation is not null && p.Grade is not null);
        var speaker = Speaker.Of(person, home, settlement, kingdom);
        var text = TalkPrompt.System(speaker);

        Assert.StartsWith($"You are {person.Name}, a {person.HumanAge}-year-old {(person.Sex == Sex.Male ? "man" : "woman")} of the {person.Race.Name}.", text);
        Assert.Contains($" {person.Vocation!.Name.ToLowerInvariant()}, ", text);
        Assert.Contains($"{person.Grade!.Name.ToLowerInvariant()} of your trade.", text);
        Assert.Contains($"of the household {home.Surname}, which is {home.Wealth.Name.ToLowerInvariant()}.", text);
        Assert.Contains($"You live in {settlement.Name}, the capital of {kingdom.Name}.", text);
        Assert.Contains(TalkPrompt.Manner, text);
        Assert.EndsWith(TalkPrompt.Examples, text);
        foreach (var trait in speaker.Traits) Assert.Contains(trait, text);
        if (speaker.Holds is { } holds) Assert.Contains($"You hold this to be true: {holds}", text);
        // What the player is not shown of a person is in no number either: the text has words for the temper, and no stat.
        Assert.DoesNotContain(person.Stats!.Of(Ability.Wits).ToString() + " ", text.Replace($"{person.HumanAge}-year-old", ""));

        // A child is a boy or a girl, and has no trade.
        var (child, itsHome, _, _) = Somebody(p => p.HumanAge is >= 5 and < 13);
        var young = TalkPrompt.System(Speaker.Of(child, itsHome, settlement, kingdom));
        Assert.Contains(child.Sex == Sex.Male ? "-year-old boy of the" : "-year-old girl of the", young);
        Assert.DoesNotContain("of your trade", young);
    }

    [Fact]
    public void A_speaker_has_a_few_traits_from_the_facets_it_is_furthest_out_on()
    {
        var place = Place.Of(shared.World, shared.Capital);
        var ends = Facet.All.SelectMany(f => new[] { f.LowEnd, f.HighEnd }).ToHashSet();
        var (withTraits, withHolds) = (0, 0);
        foreach (var person in place.Persons)
        {
            var speaker = Speaker.Of(person, place.Kingdom.Households[person.Household.Slot], place.Settlement!, place.Kingdom);
            Assert.True(speaker.Traits.Count <= Speaker.MostTraits);
            Assert.All(speaker.Traits, t => Assert.Contains(t, ends));
            Assert.DoesNotContain(Facet.Decency.LowEnd, speaker.Traits);
            Assert.DoesNotContain(Facet.Decency.HighEnd, speaker.Traits);
            // A trait is the end of a facet the person is at least that far out on, and the furthest come first.
            var off = Facet.All.Where(f => f != Facet.Decency).Select(f => Math.Abs(person.Stats!.Of(f) - Facet.Middle)).OrderByDescending(x => x).ToList();
            Assert.Equal(Math.Min(Speaker.MostTraits, off.Count(x => x >= Speaker.TraitFrom)), speaker.Traits.Count);
            Assert.Equal(Conviction.All.Any(c => person.Stats!.Of(c) >= Speaker.HoldsFrom), speaker.Holds is not null);
            if (speaker.Traits.Count > 0) withTraits++;
            if (speaker.Holds is not null) withHolds++;
        }
        Assert.True(withTraits > 0 && withHolds > 0);
    }

    [Fact]
    public void The_prompt_holds_the_question_and_every_fact()
    {
        string[] facts = ["A road leads to Dimmdal, to the north-east.", "Its capital is Haverminster."];
        var first = TalkPrompt.Prompt(Topic.TheRoads.Question, facts);
        Assert.StartsWith($"The stranger asks: {Topic.TheRoads.Question}\n", first);
        Assert.EndsWith("- A road leads to Dimmdal, to the north-east.\n- Its capital is Haverminster.", first);
        // A person that goes on telling is not asked the question again: the model would bend the facts into an answer to it.
        var more = TalkPrompt.Prompt(Topic.TheRoads.Question, facts, more: true);
        Assert.DoesNotContain(Topic.TheRoads.Question, more);
        Assert.EndsWith("- A road leads to Dimmdal, to the north-east.\n- Its capital is Haverminster.", more);

        // What the person said before opens the prompt, the oldest first, and nothing of it is there without.
        Assert.DoesNotContain("Earlier", first);
        var after = TalkPrompt.Prompt(Topic.TheRoads.Question, facts, asker: "Ada", before: ["I bake before dawn.", "My back aches."]);
        Assert.StartsWith($"Earlier you told Ada this, which you do not say again:\n- I bake before dawn.\n- My back aches.\n\nAda asks: {Topic.TheRoads.Question}\n", after);
        Assert.StartsWith("Earlier you told the stranger this, which you do not say again:\n", TalkPrompt.Prompt("Who?", facts, before: ["I bake."]));
        Assert.DoesNotContain("Earlier", TalkPrompt.Prompt("Who?", facts, before: []));
    }

    /// <summary>docs/plans/talk-covers.md: a speaker with a cover is told its cover, and nothing of its trade or its grade.</summary>
    [Fact]
    public void A_speaker_with_a_cover_is_told_the_cover_and_not_the_trade()
    {
        var (person, home, settlement, kingdom) = Somebody(p => p.Vocation is not null && p.Grade is not null);
        var speaker = Speaker.Of(person, home, settlement, kingdom);
        var covered = TalkPrompt.System(speaker with { Vocation = null, Grade = null, Cover = "traveller" });
        Assert.Contains("You are a traveller", covered);
        Assert.DoesNotContain(person.Vocation!.Name.ToLowerInvariant(), covered.ToLowerInvariant());
        Assert.DoesNotContain("of your trade", covered);
        Assert.Contains($"{person.Vocation.Name.ToLowerInvariant()}", TalkPrompt.System(speaker).ToLowerInvariant());
    }

    /// <summary>docs/plans/talk-rework.md, "The words": who asks, what the speaker thinks of it, and how much it tells.</summary>
    [Fact]
    public void The_text_says_who_asks_what_the_speaker_thinks_of_it_and_how_much_it_tells()
    {
        var (person, home, settlement, kingdom) = Somebody(p => p.HumanAge >= 30);
        var stranger = Speaker.Of(person, home, settlement, kingdom);
        var text = TalkPrompt.System(stranger);
        Assert.Contains("A stranger asks you something, and you chat with the stranger: you tell the facts you are given", text);
        Assert.Contains("add a remark of your own. You say two or three sentences.", text);
        Assert.DoesNotContain("it shows in how you speak", text);
        Assert.DoesNotContain("earlier day", text);

        var known = TalkPrompt.System(stranger with { Asker = "Ada", Regard = RegardLevel.Wary, MetBefore = true, Detail = Detail.Brief });
        Assert.Contains("Ada, a traveller, asks you something, and you chat with Ada: you tell the facts you are given", known);
        Assert.Contains("You say little: one or two short sentences.", known);
        Assert.Contains("You have talked with Ada on an earlier day.", known);
        Assert.Contains("You are wary of Ada, and it shows in how you speak.", known);
        Assert.All(Enum.GetValues<RegardLevel>().Where(l => l != RegardLevel.Neutral),
            l => Assert.Contains("it shows in how you speak", TalkPrompt.System(stranger with { Regard = l })));
        Assert.DoesNotContain("it shows in how you speak", TalkPrompt.System(stranger with { Regard = RegardLevel.Neutral }));
        Assert.StartsWith("Ada asks: Who?\n", TalkPrompt.Prompt("Who?", ["A fact."], asker: "Ada"));
        Assert.StartsWith("Ada wants to hear more", TalkPrompt.Prompt("Who?", ["A fact."], more: true, asker: "Ada"));

        // A line may name the one who asks where the speaker knows the name, and not otherwise.
        string[] facts = ["I sell bread."];
        Assert.Null(Voice.Keeps(facts, "Well, Ada, I sell bread.", ["Ada"]));
        Assert.NotNull(Voice.Keeps(facts, "Well, Ada, I sell bread.", []));
        // A name of what the speaker said before is one it may say again.
        Assert.Null(Voice.Keeps(facts, "I sell bread, as far as Dimmdal.", ["There's a road to Dimmdal."]));
    }

    private static readonly string[] Known = ["Wen Barburgess", "Barburgess", "Torvtorg", "Qajar Territory", "Northmen"];

    [Theory]
    [InlineData("A road leads to Dimmdal, to the north-east.", "There's a road north-east of here, runs to Dimmdal, if you must go.")]
    [InlineData("A road leads to Dimmdal, to the north-east.", "A road leads to Dimmdal, to the north-east.")]
    [InlineData("Haverminster is the capital of Qajar Territory, with 338 persons in 87 households.", "Haverminster's the capital of Qajar Territory, 338 persons in 87 households.")]
    [InlineData("One of the leading households here is the household Baine: it is rich. Its head is Farzena Baine, an official.", "The Baine household is rich. Farzena Baine is its head, and she's an official.")]
    [InlineData("This is Qajar Territory, ruled by the temple state of the Midlanders.", "Well, I can tell you that much. This is Qajar Territory, and the temple state of the Midlanders rules it.")]
    [InlineData("Its capital is Haverminster, to the east.", "Haverminster's our capital, off to the east. I'm from Torvtorg myself.")]
    [InlineData("My household is short of food: it is destitute.", "We're destitute, stranger. There's never enough food in the house.")]
    [InlineData("There is not enough to eat at home.", "We don't have enough to eat at home.")]
    // A line chats: small talk of its own that names nothing and counts nothing, a vocation and a wealth among it.
    [InlineData("A road leads to Dimmdal, to the north-east.", "There's a road north-east to Dimmdal. All mud after the rain, mind, and the baker lost a cart on it.")]
    [InlineData("Its capital is Haverminster.", "Haverminster is the capital. Full of rich folk, I hear, not that a poor servant like me would know.")]
    [InlineData("Its head is Farzena Baine, an official.", "Farzena Baine is its head, an official. I wonder she ever leaves town, with all she has to do.")]
    public void A_line_that_keeps_to_its_facts_is_taken(string fact, string line) =>
        Assert.Null(Voice.Keeps([fact], line, Known));

    [Theory]
    [InlineData("A road leads to Dimmdal, to the north-east.", "A road leads to Ashcombe, to the north-east.", "leaves out Dimmdal")]
    [InlineData("A road leads to Dimmdal, to the north-east.", "A road leads to Dimmdal and on to Lubeck, to the north-east.", "adds the name Lubeck")]
    [InlineData("A road leads to Dimmdal, to the north-east.", "A road leads to Dimmdal.", "leaves out 'north-east'")]
    [InlineData("A road leads to Dimmdal, to the north-east.", "A road leads north-east to Dimmdal, two days on foot, 30 miles.", "adds the number 30")]
    [InlineData("A road leads to Dimmdal, to the north-east.", "A river route leads to Dimmdal, to the north-east.", "leaves out 'road'")]
    [InlineData("A road leads to Dimmdal, to the north-east.", "A road leads to Dimmdal, to the north-east, and a sea lane too.", "adds 'sea lane'")]
    [InlineData("Its capital is Haverminster.", "Haverminster is the capital, a good way south.", "adds 'south'")]
    [InlineData("Its head is Farzena Baine, an official.", "Farzena Baine is its head, an official. Her man Orrin drinks.", "adds the name Orrin")]
    [InlineData("A road leads to Dimmdal, to the north-east.", "The road goes north-east to Dimmdal. That's all there is to it.", "says 'that's all'")]
    [InlineData("A road leads to Dimmdal, to the north-east.", "The road goes north-east to Dimmdal. *She points along it.*", "stage directions")]
    [InlineData("Haverminster is the capital, with 338 persons in 87 households.", "Haverminster is the capital, some 300 persons in 87 households.", "leaves out 338")]
    [InlineData("One of the leading households here is the household Baine: it is rich. Its head is Farzena Baine, an official.", "The Baine household lives here. Farzena Baine is in charge.", "leaves out 'rich'")]
    [InlineData("Its capital is Haverminster.", "", "it is empty")]
    [InlineData("My household is short of food: it is destitute.", "We're poor, and there's never enough food.", "leaves out 'destitute'")]
    public void A_line_that_does_not_keep_to_its_facts_is_not(string fact, string line, string fault) =>
        Assert.Contains(fault, Voice.Keeps([fact], line, Known));

    [Fact]
    public void A_line_is_one_paragraph_of_fitting_length_without_marks()
    {
        Assert.Equal("He's not kind but he is in charge. Mind him.", Voice.Tidy("  “He’s not kind but he is in charge.  \n Mind him.” "));
        Assert.Contains("characters long", Voice.Keeps(["Its capital is Haverminster."], "Its capital is Haverminster. " + new string('a', Voice.LongestLine), Known));
        // The example of the text for the model has names of no world: a line that repeats one is not taken.
        Assert.Contains("adds the name Ashcombe", Voice.Keeps(["Its capital is Haverminster."], "Its capital is Haverminster, past Ashcombe.", Known));
    }

    [Fact]
    public void A_line_does_not_say_again_what_was_said_before()
    {
        string[] facts = ["A road leads to Myrkgruva, to the south."];
        string[] before = ["A river route leads to Myrkgruva, to the south. I'm still sipping my tea and counting the coins, mind."];
        Assert.Null(Voice.Repeats(facts, "There's a road to Myrkgruva, to the south. Mud to the axles this week.", before));
        // The words of the facts are not counted, nor is a word or two after them.
        Assert.Null(Voice.Repeats(facts, "A road leads to Myrkgruva, to the south. I'm not going that way.", before));
        Assert.Equal("i'm still sipping my tea and", Voice.Repeats(facts, "A road leads to Myrkgruva, to the south. I'm still sipping my tea and minding my own.", before));
        Assert.Null(Voice.Repeats(facts, "I'm still sipping my tea and minding my own.", []));

        // A line that says a fact as it is written is stiff: a short fact is not counted.
        Assert.True(Voice.Recites(facts, "A road leads to Myrkgruva, to the south. Mud to the axles this week."));
        Assert.False(Voice.Recites(facts, "There's a road south to Myrkgruva. Mud to the axles this week."));
        Assert.False(Voice.Recites(["Its capital is Haverminster."], "Its capital is Haverminster. A fine place."));
    }

    [Fact]
    public async Task Without_ComfyUI_there_is_no_line_and_the_voice_does_not_ask_again_at_once()
    {
        // No ComfyUI answers at the address.
        using var comfy = new ComfyClient("http://127.0.0.1:9");
        var voice = new Voice(comfy);
        var (person, home, settlement, kingdom) = Somebody(p => p.HumanAge >= 30);
        var speaker = Speaker.Of(person, home, settlement, kingdom);
        string[] facts = ["Its capital is Haverminster."];

        Assert.Null(await voice.SayAsync(speaker, Topic.TheKingdom.Question, facts, n => (uint)n));
        Assert.Contains("does not answer", voice.Why);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        Assert.Null(await voice.SayAsync(speaker, Topic.TheKingdom.Question, facts, n => (uint)n));
        Assert.True(watch.Elapsed.TotalSeconds < 1);
        // An answer without facts is never asked for: that a person knows nothing is said by the rule.
        Assert.Null(await new Voice(comfy).SayAsync(speaker, Topic.TheKingdom.Question, [], n => (uint)n));
    }

    [Fact]
    public void The_seed_of_a_line_follows_from_the_playthrough_the_action_and_the_try()
    {
        Assert.Equal(Draws.SeedOf(7, Draws.LinePurpose, 12, 0), Draws.SeedOf(7, Draws.LinePurpose, 12, 0));
        Assert.Equal(4, new[] { Draws.SeedOf(7, Draws.LinePurpose, 12, 0), Draws.SeedOf(7, Draws.LinePurpose, 12, 1), Draws.SeedOf(7, Draws.LinePurpose, 13, 0),
            Draws.SeedOf(8, Draws.LinePurpose, 12, 0) }.Distinct().Count());
        Assert.NotEqual(Draws.CheckPurpose, Draws.LinePurpose);
    }
}
