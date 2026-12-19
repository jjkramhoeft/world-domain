using model;
using Portraits;

namespace WorldGenerator.Tests;

/// <summary>
/// The texts the pictures of a person are drawn from (society-generation.md section 9) and the
/// list of workflows, without ComfyUI: no test makes a picture.
/// </summary>
[Collection(SettledWorld.Collection)]
public class PortraitTests(SettledWorld settled)
{
    private IEnumerable<Person> Persons() =>
        settled.World.Advance(new KingdomId(0, 0), KingdomStage.Peopled).Persons;

    [Fact]
    public void APortraitHoldsThePersonItsRaceAndEveryComponentOfItsLooks()
    {
        var seen = 0;
        foreach (var person in Persons())
        {
            var looks = person.Looks!;
            var prompt = PicturePrompt.Portrait(person, Foundation);
            Assert.StartsWith(ImageStyle.Default.Prompt, prompt);
            Assert.Contains(ImageBackground.Default.Prompt + ".", prompt);
            Assert.Contains($"{person.HumanAge}-year-old", prompt);
            Assert.Contains(LifeStage.Of(person.HumanAge).Description, prompt);
            Assert.Contains(person.Race.PortraitPrompt, prompt);
            Assert.DoesNotContain(person.Race.FullBodyPrompt, prompt);
            foreach (var text in new[] { looks.SkinColor?.Description, looks.EyeColor?.Description, looks.HairColor?.Description, looks.Hairstyle?.Description })
                if (text is not null) Assert.Contains(text, prompt);
            if (looks.OutfitDescription is { } outfit)
                Assert.Contains(outfit.Split(PicturePrompt.BelowMark)[0], prompt);
            seen++;
        }
        Assert.True(seen > 100);
    }

    private Foundation Foundation => settled.World.Foundation;

    [Fact]
    public void APictureIsInTheStyleAndAgainstTheBackgroundOfItsFoundation()
    {
        Assert.Same(ImageStyle.Painted, Foundation.ImageStyle);
        Assert.Same(ImageBackground.Neutral, Foundation.ImageBackground);
        Assert.Equal(ImageStyle.All.Count, ImageStyle.All.Select(s => s.Prompt).Distinct().Count());
        Assert.Equal(ImageBackground.All.Count, ImageBackground.All.Select(b => b.Prompt).Distinct().Count());
        Assert.All(ImageStyle.All, s => Assert.EndsWith(".", s.Prompt));
        Assert.All(ImageBackground.All, b => Assert.StartsWith("against ", b.Prompt));

        var person = Persons().First();
        // The text of the default foundation is the one the stored pictures were made from.
        Assert.StartsWith("Oil painting in the manner of a realistic fantasy illustration, with visible brushwork. "
            + "Head-and-shoulders portrait of one person who faces the viewer, the whole face and the neck in the frame, "
            + "against a plain neutral background in soft even light. ", PicturePrompt.Portrait(person, Foundation));
        foreach (var style in ImageStyle.All)
            foreach (var background in ImageBackground.All)
            {
                var prompt = PicturePrompt.Portrait(person, Foundation with { ImageStyle = style, ImageBackground = background });
                Assert.StartsWith(style.Prompt, prompt);
                Assert.Contains(background.Prompt + ".", prompt);
                foreach (var other in ImageStyle.All.Where(s => s != style)) Assert.DoesNotContain(other.Prompt, prompt);
                foreach (var other in ImageBackground.All.Where(b => b != background)) Assert.DoesNotContain(other.Prompt, prompt);

                // The full-body picture says both again, after the frame that names the portrait.
                var whole = PicturePrompt.FullBody(person, Foundation with { ImageStyle = style, ImageBackground = background });
                Assert.StartsWith($"{PicturePrompt.FullBodyFrame} {background.Prompt}. {style.Prompt} ", whole);
                foreach (var other in ImageStyle.All.Where(s => s != style)) Assert.DoesNotContain(other.Prompt, whole);
                foreach (var other in ImageBackground.All.Where(b => b != background)) Assert.DoesNotContain(other.Prompt, whole);
            }
    }

    [Fact]
    public void EveryRaceHasATextForEachPictureAndNoPictureHoldsItsDescription()
    {
        foreach (var race in Race.All)
        {
            Assert.False(string.IsNullOrWhiteSpace(race.PortraitPrompt), race.Id);
            Assert.False(string.IsNullOrWhiteSpace(race.FullBodyPrompt), race.Id);
            Assert.NotEqual(race.PortraitPrompt, race.FullBodyPrompt);
        }
        Assert.Equal(Race.All.Count, Race.All.Select(r => r.PortraitPrompt).Distinct().Count());
        Assert.Equal(Race.All.Count, Race.All.Select(r => r.FullBodyPrompt).Distinct().Count());
        foreach (var person in Persons())
            foreach (var prompt in new[] { PicturePrompt.Portrait(person, Foundation), PicturePrompt.FullBody(person, Foundation) })
                Assert.DoesNotContain(person.Race.Description, prompt);
    }

    [Fact]
    public void APortraitShowsNothingBelowTheShoulders()
    {
        foreach (var person in Persons())
        {
            var prompt = PicturePrompt.Portrait(person, Foundation);
            Assert.DoesNotContain(PicturePrompt.BelowMark, prompt);
            foreach (var accessory in person.Looks!.Accessories.Where(a => a.Kind.In(AccessoryType.Ring, AccessoryType.Bracelet, AccessoryType.BodyJewellery)))
                Assert.DoesNotContain(accessory.Description, prompt);
        }
    }

    [Fact]
    public void AFacetSaysItsPartOfTheFaceByHowFarItIsFromTheMiddle()
    {
        // The twelve phrases are twelve, and the three facets are those of the mouth, the eyes and the brow.
        Assert.Equal([Facet.Compassion, Facet.Honesty, Facet.Greed], Expression.Facets);
        Assert.Equal(12, Expression.Facets.SelectMany(Expression.PhrasesOf).Append(Expression.Neutral).Distinct().Count() - 1);
        Assert.Throws<ArgumentException>(() => Expression.PhrasesOf(Facet.Temper));

        foreach (var facet in Expression.Facets)
        {
            var phrases = Expression.PhrasesOf(facet);
            for (var value = Facet.Lowest; value <= Facet.Highest; value++)
            {
                var expected = value <= 20 ? phrases[0] : value <= 35 ? phrases[1] : value < 65 ? null : value < 80 ? phrases[2] : phrases[3];
                Assert.Equal(expected, Expression.Phrase(facet, value, 40));
                // Before it is grown a person has the mild phrase at most.
                var mild = value <= 35 ? phrases[1] : value < 65 ? null : phrases[2];
                Assert.Equal(mild, Expression.Phrase(facet, value, 17));
            }
        }

        var race = Race.Midlanders;
        Assert.Equal(Expression.Neutral, Expression.Of(race, 40, 50, 36, 64));
        Assert.Equal("a soft, gentle smile", Expression.Of(race, 40, 65, 50, 50));
        Assert.Equal("a soft, gentle smile and a sly sidelong look from narrowed eyes", Expression.Of(race, 40, 70, 10, 50));
        Assert.Equal("a contemptuous sneer, the upper lip curled on one side, an open, frank look, the clear eyes meeting the viewer and a smooth, untroubled brow", Expression.Of(race, 40, 0, 70, 30));
        Assert.Equal("a guarded look, the eyes a little narrowed and low, drawn brows and a tight jaw, a hard, covetous face", Expression.Of(race, 18, 50, 30, 100));

        // No small child, and no race whose face is still.
        Assert.Null(Expression.Of(race, 4, 90, 90, 90));
        Assert.NotNull(Expression.Of(race, 5, 90, 90, 90));
        Assert.Equal([Race.Hoarkin, Race.Stillfaces], Race.All.Where(r => !r.ShowsExpression));
        Assert.Null(Expression.Of(Race.Stillfaces, 40, 90, 90, 90));
        Assert.Null(Expression.Of(Race.Hoarkin, 40, 10, 10, 10));
    }

    [Fact]
    public void APortraitSaysTheExpressionOfItsPersonAndAFullBodyPictureDoesNot()
    {
        var words = Expression.Facets.SelectMany(Expression.PhrasesOf).Append(Expression.Neutral).ToList();
        int with = 0, neutral = 0, without = 0;
        foreach (var person in Persons())
        {
            var stats = person.Stats!;
            var expression = Expression.Of(person.Race, person.HumanAge, stats.Of(Facet.Compassion), stats.Of(Facet.Honesty), stats.Of(Facet.Greed));
            var prompt = PicturePrompt.Portrait(person, Foundation);
            if (expression is null)
            {
                Assert.True(person.HumanAge < 5 || !person.Race.ShowsExpression);
                Assert.All(words, w => Assert.DoesNotContain(w, prompt));
                without++;
            }
            else
            {
                Assert.Contains($" {(person.Sex == Sex.Male ? "He" : "She")} has {expression}.", prompt);
                // Only the phrases of this person, each once.
                Assert.All(words, w => Assert.Equal(expression.Contains(w) ? 1 : 0, prompt.Split(w).Length - 1));
                if (expression == Expression.Neutral) neutral++;
                else with++;
            }
            var whole = PicturePrompt.FullBody(person, Foundation);
            Assert.All(words, w => Assert.DoesNotContain(w, whole));
        }
        Assert.True(with > 100 && neutral > 50 && without > 10, $"{with} with a phrase, {neutral} neutral, {without} without");

        // A sitter that does not say its facets has no expression: the player.
        var sitter = Sitter.Of(Persons().First(p => p.HumanAge >= 18 && p.Race.ShowsExpression)) with { Compassion = 90, Honesty = 90, Greed = 90 };
        Assert.Contains(Expression.PhrasesOf(Facet.Compassion)[3], PicturePrompt.Portrait(sitter, Foundation));
        Assert.All(words, w => Assert.DoesNotContain(w, PicturePrompt.Portrait(sitter with { Greed = null }, Foundation)));
    }

    [Fact]
    public void AFullBodyPictureHoldsTheRaceTheWholeOutfitAndEveryAccessory()
    {
        foreach (var person in Persons())
        {
            var looks = person.Looks!;
            var prompt = PicturePrompt.FullBody(person, Foundation);
            Assert.Contains(PicturePrompt.PortraitMark, prompt);
            Assert.Contains(person.Race.PortraitPrompt, prompt);
            Assert.Contains(person.Race.FullBodyPrompt, prompt);
            if (looks.OutfitDescription is { } outfit) Assert.Contains(outfit, prompt);
            foreach (var accessory in looks.Accessories) Assert.Contains(accessory.Description, prompt);
        }
    }

    [Fact]
    public void NoPromptHoldsAMarkOfAnOutfitColor()
    {
        foreach (var person in Persons())
            foreach (var prompt in new[] { PicturePrompt.Portrait(person, Foundation), PicturePrompt.FullBody(person, Foundation) })
            {
                Assert.DoesNotContain(Outfit.MainColorMark, prompt);
                Assert.DoesNotContain(Outfit.AccentColorMark, prompt);
                Assert.DoesNotContain(Outfit.FabricMark, prompt);
            }
    }

    [Fact]
    public void EveryWorkflowHasItsFileAndTheInputsItNames()
    {
        Assert.Equal(ImageWorkflow.All.Count, ImageWorkflow.All.Select(w => w.Id).Distinct().Count());
        foreach (var workflow in ImageWorkflow.All)
        {
            Assert.Empty(workflow.Unknown());
            Assert.Equal(workflow.NeedsPortrait, workflow.PortraitWord is not null);
        }
        Assert.False(ImageWorkflow.ForPortrait.NeedsPortrait);
        Assert.True(ImageWorkflow.ForFullBody.NeedsPortrait);
    }

    [Fact]
    public void AFilledWorkflowHoldsTheTextTheSeedAndThePortrait()
    {
        var edit = ImageWorkflow.ForFullBody;
        var filled = edit.Fill($"The person in {PicturePrompt.PortraitMark} stands.", 7, "name", "portrait.png");
        Assert.Equal($"The person in {edit.PortraitWord} stands.", filled[edit.Prompt.Node]!["inputs"]![edit.Prompt.Input]!.GetValue<string>());
        Assert.Equal(7u, filled[edit.Seed.Node]!["inputs"]![edit.Seed.Input]!.GetValue<uint>());
        Assert.Equal("portrait.png", filled[edit.Portrait!.Node]!["inputs"]![edit.Portrait.Input]!.GetValue<string>());
        // The export is not changed by a picture.
        Assert.NotEqual("name", edit.Load()[edit.FilePrefix.Node]!["inputs"]![edit.FilePrefix.Input]!.GetValue<string>());
        Assert.Throws<ArgumentException>(() => edit.Fill("text", 7, "name"));
        Assert.Throws<ArgumentException>(() => ImageWorkflow.ForPortrait.Fill("text", 7, "name", "portrait.png"));
    }

    [Fact]
    public void OnlyAWorkflowThatNamesTheShapeOfItsPicturesMakesAWideOne()
    {
        var wide = ImageWorkflow.ForPortrait;
        Assert.NotNull(wide.AspectRatio);
        var filled = wide.Fill("text", 7, "name", aspectRatio: ImageWorkflow.Wide);
        Assert.Equal(ImageWorkflow.Wide, filled[wide.AspectRatio!.Node]!["inputs"]![wide.AspectRatio.Input]!.GetValue<string>());
        // A picture that names no shape keeps the one of the export.
        Assert.Equal(wide.Load()[wide.AspectRatio.Node]!["inputs"]![wide.AspectRatio.Input]!.GetValue<string>(),
            wide.Fill("text", 7, "name")[wide.AspectRatio.Node]!["inputs"]![wide.AspectRatio.Input]!.GetValue<string>());
        Assert.Null(ImageWorkflow.ForFullBody.AspectRatio);
        Assert.Throws<ArgumentException>(() => ImageWorkflow.ForFullBody.Fill("text", 7, "name", "portrait.png", ImageWorkflow.Wide));
    }

    [Fact]
    public void ThePictureOfAPlaceHoldsItsLandItsSettlementAndItsWonder()
    {
        var kingdom = settled.World.Advance(new KingdomId(0, 0), KingdomStage.Housed);
        County CountyOf(Hamlet hamlet) => kingdom.Counties.First(c => c.Id == hamlet.County);
        foreach (var settlement in kingdom.Settlements)
        {
            var hamlet = kingdom.Hamlets.First(h => h.Id == settlement.Hamlet);
            var households = kingdom.Households.Count(h => h.Settlement == settlement.Id);
            var prompt = PlacePrompt.Place(hamlet, CountyOf(hamlet), settlement, households, null, Foundation);

            Assert.StartsWith(Foundation.ImageStyle.Prompt, prompt);
            Assert.Contains(PlacePrompt.Frame, prompt);
            Assert.Contains(hamlet.Biome!.Description, prompt);
            Assert.Contains(CountyOf(hamlet).Elevation!.Description, prompt);
            Assert.Contains(settlement.Kind.Description, prompt);
            Assert.Contains($"of about {households} houses", prompt);
            Assert.Contains($"the home of the {settlement.Races.MaxBy(r => r.Persons)!.Race.Name}", prompt);
            Assert.Contains(settlement.Capital ? "the capital of a kingdom" : $"a {settlement.Kind.Name.ToLowerInvariant()}", prompt);
            Assert.EndsWith(PlacePrompt.Close, prompt);
            // A place has no background of a portrait, and its name is in no picture: the image model would write it.
            Assert.DoesNotContain(Foundation.ImageBackground.Prompt, prompt);
            Assert.DoesNotContain(settlement.Name, prompt);
            Assert.DoesNotContain(PlacePrompt.Empty, prompt);
            foreach (var flora in hamlet.Flora.Where(f => !f.Sea)) Assert.Contains(flora.Name.ToLowerInvariant(), prompt);
        }

        // Where nobody lives the picture says so, and by the sea it says that.
        var empty = kingdom.Hamlets.First(h => !h.IsOcean && kingdom.Settlements.All(s => s.Hamlet != h.Id));
        Assert.Contains(PlacePrompt.Empty, PlacePrompt.Place(empty, CountyOf(empty), null, null, null, Foundation));
        if (kingdom.Hamlets.FirstOrDefault(h => !h.IsOcean && h.IsCoastal) is { } coastal)
            Assert.Contains("The sea is in sight", PlacePrompt.Place(coastal, CountyOf(coastal), null, null, null, Foundation));
        Assert.DoesNotContain("The sea is in sight", PlacePrompt.Place(kingdom.Hamlets.First(h => !h.IsOcean && !h.IsCoastal), CountyOf(empty), null, null, null, Foundation));

        // A wonder is in the picture by what one sees of it, word for word.
        var wonder = new Wonder { Type = WonderType.All[0], Hamlet = empty.Id, County = empty.County, Spot = empty.Site };
        Assert.Contains(WonderType.All[0].Description, PlacePrompt.Place(empty, CountyOf(empty), null, null, wonder, Foundation));

        // Another style gives another picture of the same place.
        var other = ImageStyle.All.First(s => s != Foundation.ImageStyle);
        Assert.StartsWith(other.Prompt, PlacePrompt.Place(empty, CountyOf(empty), null, null, null, other));
    }

    [Fact]
    public async Task ThePictureOfAPlaceIsKeptByItsWorldAndItsHamletAndNamesItsShape()
    {
        // No ComfyUI answers at the address, so the store fails exactly where it would make a picture.
        var folder = Path.Combine(Path.GetTempPath(), $"world-domain-store-{Guid.NewGuid():N}");
        var store = new PictureStore(new ComfyClient("http://127.0.0.1:9"), folder);
        var (hamlet, seed) = (new HamletId(11, -3), Foundation.Seed.Text);
        try
        {
            var file = store.PlaceFileOf(seed, hamlet);
            Assert.Equal(Path.Combine(folder, seed, "H11_-3-place.png"), file);
            Assert.NotEqual(PictureStore.PlaceSeedOf(seed, hamlet), PictureStore.PlaceSeedOf(seed, new HamletId(-3, 11)));

            // Nothing is stored: asked for the stored one there is none, and to make one ComfyUI is asked.
            Assert.Null(await store.PlaceAsync(Foundation, hamlet, "a place", "the text", make: false));
            await Assert.ThrowsAsync<PictureUnavailableException>(() => store.PlaceAsync(Foundation, hamlet, "a place", "the text"));

            // A stored picture of this text, this seed and this shape is the picture of the place: one of another text is not.
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllBytes(file, [1]);
            File.WriteAllText(Path.ChangeExtension(file, ".txt"),
                $"a place\nworkflow {ImageWorkflow.ForPortrait.Id}, picture seed {PictureStore.PlaceSeedOf(seed, hamlet)}, {ImageWorkflow.Wide}\n\nthe text\n");
            Assert.False((await store.PlaceAsync(Foundation, hamlet, "a place", "the text", make: false))!.Made);
            Assert.Null(await store.PlaceAsync(Foundation, hamlet, "a place", "another text", make: false));
        }
        finally
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }

    [Fact]
    public async Task AFullBodyPictureIsOldOnceItsPortraitIsNew()
    {
        // No ComfyUI answers at the address, so the store fails exactly where it would make a picture.
        var folder = Path.Combine(Path.GetTempPath(), $"world-domain-store-{Guid.NewGuid():N}");
        var store = new PictureStore(new ComfyClient("http://127.0.0.1:9"), folder);
        var person = Persons().First();
        var seed = Foundation.Seed.Text;
        var label = $"{person.Name} ({person.Id})";
        string Text(PictureKind kind, string? portraitMark) =>
            $"{label}\nworkflow {(kind == PictureKind.FullBody ? ImageWorkflow.ForFullBody : ImageWorkflow.ForPortrait).Id}, "
            + $"picture seed {PictureStore.SeedOf(seed, person.Id, kind)}{portraitMark}\n\n"
            + $"{(kind == PictureKind.FullBody ? PicturePrompt.FullBody(person, Foundation) : PicturePrompt.Portrait(person, Foundation))}\n";
        void Put(PictureKind kind, byte content, string text, DateTime written)
        {
            var file = store.FileOf(seed, person.Id, kind);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllBytes(file, [content]);
            File.WriteAllText(Path.ChangeExtension(file, ".txt"), text);
            File.SetLastWriteTimeUtc(file, written);
        }
        try
        {
            var then = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
            Put(PictureKind.Portrait, 1, Text(PictureKind.Portrait, null), then);
            // A full-body picture stored before its text named its portrait, and made after the portrait: kept, and its portrait named.
            Put(PictureKind.FullBody, 2, Text(PictureKind.FullBody, null), then.AddMinutes(1));
            Assert.False((await store.GetAsync(Foundation, person, PictureKind.FullBody)).Made);
            var named = File.ReadAllText(Path.ChangeExtension(store.FileOf(seed, person.Id, PictureKind.FullBody), ".txt"));
            Assert.Contains(", portrait ", named);
            Assert.False((await store.GetAsync(Foundation, person, PictureKind.FullBody)).Made);

            // The portrait is made again: the full-body picture is made from the new one.
            Put(PictureKind.Portrait, 3, Text(PictureKind.Portrait, null), then.AddMinutes(2));
            await Assert.ThrowsAsync<PictureUnavailableException>(() => store.GetAsync(Foundation, person, PictureKind.FullBody));

            // A full-body picture of the old form that is older than its portrait is made again too.
            Put(PictureKind.FullBody, 2, Text(PictureKind.FullBody, null), then);
            await Assert.ThrowsAsync<PictureUnavailableException>(() => store.GetAsync(Foundation, person, PictureKind.FullBody));
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    [Fact]
    public async Task TheFullBodyPictureOfASitterIsMadeFromItsStoredPortraitAndIsOldOnceThatIsNew()
    {
        // No ComfyUI answers at the address, so the store fails exactly where it would make a picture.
        var folder = Path.Combine(Path.GetTempPath(), $"world-domain-store-{Guid.NewGuid():N}");
        var store = new PictureStore(new ComfyClient("http://127.0.0.1:9"), folder);
        var sitter = Sitter.Of(Persons().First());
        var (name, label, seed) = ("player-test", "the player", Foundation.Seed.Text);
        var portraitFile = store.FileOfSitter(seed, name, PictureKind.Portrait);
        var file = store.FileOfSitter(seed, name, PictureKind.FullBody);
        Assert.Equal(Path.Combine(folder, seed, $"{name}-portrait.png"), portraitFile);
        Assert.Equal(Path.Combine(folder, seed, $"{name}-fullbody.png"), file);
        string Fingerprint() =>
            Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(portraitFile)))[..16];
        // The seed is its own (0x7b06), not that of the portrait (0x7b03).
        var pictureSeed = WorldGenerator.Basics.Hashing.Hash4(Foundation.Seed.Value, 0x7b06, 0, 0);
        Assert.NotEqual(WorldGenerator.Basics.Hashing.Hash4(Foundation.Seed.Value, 0x7b03, 0, 0), pictureSeed);
        string Text() =>
            $"{label}, full body\nworkflow {ImageWorkflow.ForFullBody.Id}, picture seed {pictureSeed}, portrait {Fingerprint()}\n\n"
            + $"{PicturePrompt.FullBody(sitter, Foundation)}\n";
        try
        {
            // Without a stored portrait there is no full-body picture, and none is made: ComfyUI is not asked.
            Assert.Null(await store.FullBodyOfAsync(Foundation, name, label, sitter, make: false));
            Assert.Null(await store.FullBodyOfAsync(Foundation, name, label, sitter));

            // With a portrait and nothing else, asked for the stored one there is none, and to make one ComfyUI is asked.
            Directory.CreateDirectory(Path.GetDirectoryName(portraitFile)!);
            File.WriteAllBytes(portraitFile, [1]);
            Assert.Null(await store.FullBodyOfAsync(Foundation, name, label, sitter, make: false));
            await Assert.ThrowsAsync<PictureUnavailableException>(() => store.FullBodyOfAsync(Foundation, name, label, sitter));

            // A stored picture whose text names this portrait is the full-body picture of the sitter.
            File.WriteAllBytes(file, [2]);
            File.WriteAllText(Path.ChangeExtension(file, ".txt"), Text());
            var found = await store.FullBodyOfAsync(Foundation, name, label, sitter, make: false);
            Assert.NotNull(found);
            Assert.False(found.Made);
            Assert.Equal(file, found.File);

            // A new portrait, as the start demo copies one under the name of a playthrough: the picture is old.
            File.WriteAllBytes(portraitFile, [3]);
            Assert.Null(await store.FullBodyOfAsync(Foundation, name, label, sitter, make: false));
            await Assert.ThrowsAsync<PictureUnavailableException>(() => store.FullBodyOfAsync(Foundation, name, label, sitter));
        }
        finally
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }
}

/// <summary>
/// The measurements of docs/plans/portrait-expression.md, "To measure". They run only with
/// EXPRESSION_MEASURE=1, and write what they find, to the file EXPRESSION_MEASURE_OUT names where it is set:
/// <c>dotnet test WorldGenerator.Tests -c Release --filter ExpressionMeasures --logger "console;verbosity=detailed"</c>.
/// </summary>
public sealed class ExpressionMeasures(Xunit.Abstractions.ITestOutputHelper output)
{
    [Fact]
    public void The_expressions_of_the_persons_of_25_kingdoms()
    {
        if (Environment.GetEnvironmentVariable("EXPRESSION_MEASURE") != "1") return;

        var o = new System.Text.StringBuilder();
        void W(string line = "") => o.AppendLine(line);
        static string Pct(double part, double whole) => whole > 0 ? $"{100 * part / whole:0.0} %" : "-";

        var world = World.Create(Seed.DefaultText);
        var phrases = Expression.Facets.SelectMany(Expression.PhrasesOf).ToList();
        int all = 0, none = 0, neutral = 0;
        var said = new int[4];
        var byPhrase = phrases.ToDictionary(p => p, _ => 0);
        // Per race: the persons with a sentence, the neutral ones, and those with each phrase.
        var races = Race.All.ToDictionary(r => r, _ => (Count: new int[2], Phrases: phrases.ToDictionary(p => p, _ => 0)));
        for (var i = -2; i <= 2; i++)
            for (var j = -2; j <= 2; j++)
            {
                var id = new KingdomId(i, j);
                foreach (var person in world.Advance(id, KingdomStage.Peopled).Persons)
                {
                    all++;
                    var stats = person.Stats!;
                    var mine = Expression.Facets.Select(f => Expression.Phrase(f, stats.Of(f), person.HumanAge)).OfType<string>().ToList();
                    if (Expression.Of(Sitter.Of(person)) is not { } expression)
                    {
                        none++;
                        continue;
                    }
                    var race = races[person.Race];
                    race.Count[0]++;
                    said[mine.Count]++;
                    if (expression == Expression.Neutral)
                    {
                        neutral++;
                        race.Count[1]++;
                    }
                    foreach (var phrase in mine)
                    {
                        byPhrase[phrase]++;
                        race.Phrases[phrase]++;
                    }
                }
                world.Evict(id);
            }

        var with = all - none;
        W($"{all} persons, {none} without a sentence ({Pct(none, all)}): under {Expression.FirstAge}, or of a race with a still face.");
        W($"Of the {with} with a sentence: neutral {Pct(neutral, with)}, one phrase {Pct(said[1], with)}, two {Pct(said[2], with)}, three {Pct(said[3], with)}.");
        W();
        foreach (var facet in Expression.Facets)
            foreach (var phrase in Expression.PhrasesOf(facet))
                W($"  {facet.Name,-11} {Pct(byPhrase[phrase], with),7}  {phrase}");
        W();
        W("Per race, of its persons with a sentence: neutral, then the four phrases of each facet (far below, below, above, far above).");
        foreach (var (race, r) in races.Where(r => r.Value.Count[0] > 0).OrderByDescending(r => r.Value.Count[0]))
            W($"  {race.Name,-14} n {r.Count[0],6}  neutral {Pct(r.Count[1], r.Count[0]),7}  "
                + string.Join("  ", Expression.Facets.Select(f => $"{f.Name}: " + string.Join(" / ", Expression.PhrasesOf(f).Select(p => Pct(r.Phrases[p], r.Count[0]))))));

        output.WriteLine(o.ToString());
        if (Environment.GetEnvironmentVariable("EXPRESSION_MEASURE_OUT") is { Length: > 0 } file) File.WriteAllText(file, o.ToString());
    }
}
