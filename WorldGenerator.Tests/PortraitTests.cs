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
}
