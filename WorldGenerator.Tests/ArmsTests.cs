using System.Security.Cryptography;
using System.Text;
using model;
using Portraits;

namespace WorldGenerator.Tests;

/// <summary>
/// The coat of arms of a kingdom (society-generation.md section 4.11): the lists it is made
/// from held to their rules without a world, and the coat on a block of kingdoms of the
/// default seed, with a reference hash of them.
/// </summary>
public class ArmsTests
{
    /// <summary>The kingdoms (−3, −2) to (2, 1) of the default seed, Planned: 24 kingdoms, with what each coat was made from.</summary>
    private static readonly Lazy<(World World, Kingdom[] Kingdoms)> Shared = new(() =>
    {
        var world = World.Create(Seed.DefaultText);
        return (world, (from j in Enumerable.Range(-2, 4) from i in Enumerable.Range(-3, 6) select world.Advance(new KingdomId(i, j), KingdomStage.Planned))
            .ToArray());
    });

    private static Kingdom[] Kingdoms => Shared.Value.Kingdoms;

    private static double Lightness(Color color)
    {
        var rgb = int.Parse(color.Hex.AsSpan(1), System.Globalization.NumberStyles.AllowHexSpecifier, System.Globalization.CultureInfo.InvariantCulture);
        return (0.299 * ((rgb >> 16) & 0xff) + 0.587 * ((rgb >> 8) & 0xff) + 0.114 * (rgb & 0xff)) / 255;
    }

    [Fact]
    public void Every_race_holds_a_kind_dear_that_can_be_a_figure()
    {
        Assert.All(Race.All, race =>
        {
            Assert.True(race.FavouredFauna.Any(f => f.Emblem != null) || race.FavouredFlora.Any(f => f.Emblem != null), race.Id);
            Assert.Equal(race.FavouredFauna.Count, race.FavouredFauna.Distinct().Count());
            Assert.Equal(race.FavouredFlora.Count, race.FavouredFlora.Distinct().Count());
            // A favoured kind without an emblem would never be seen.
            Assert.All(race.FavouredFauna, kind => Assert.True(kind.Emblem != null, $"{race.Id}: {kind.Id}"));
            Assert.All(race.FavouredFlora, kind => Assert.True(kind.Emblem != null, $"{race.Id}: {kind.Id}"));
        });
    }

    [Fact]
    public void No_two_kinds_share_an_emblem()
    {
        var words = Fauna.All.Select(f => f.Emblem).Concat(Flora.All.Select(f => f.Emblem)).OfType<string>().ToList();
        Assert.All(words, word => Assert.False(string.IsNullOrWhiteSpace(word)));
        Assert.All(words, word => Assert.Equal(word.ToLowerInvariant(), word));
        Assert.Equal(words.Count, words.Distinct().Count());
    }

    [Fact]
    public void Every_figure_names_a_form_and_every_form_has_a_figure()
    {
        Assert.All(Figure.All, figure =>
        {
            // A figure nothing could show would never be seen.
            Assert.True(figure.Forms.Count > 0 || Race.All.Any(r => r.FavouredFigures.Contains(figure)), figure.Id);
            Assert.False(string.IsNullOrWhiteSpace(figure.Description), figure.Id);
        });
        Assert.All(FactionForm.All, form => Assert.Contains(Figure.All, figure => figure.Forms.Contains(form)));
        Assert.Equal(Figure.All.Count, Figure.All.Select(f => f.Name).Distinct().Count());
        Assert.All(Race.All, race => Assert.Equal(race.FavouredFigures.Count, race.FavouredFigures.Distinct().Count()));
    }

    [Fact]
    public void A_kingdom_with_a_ruling_faction_has_a_coat_in_its_colors()
    {
        Assert.Contains(Kingdoms, k => k.Arms != null);
        Assert.All(Kingdoms, kingdom =>
        {
            if (kingdom.Ruling is not { MainColor: not null, SecondaryColor: not null } ruling)
            {
                Assert.Null(kingdom.Arms);
                return;
            }
            var arms = kingdom.Arms;
            Assert.NotNull(arms);
            Assert.Same(ruling.MainColor, arms.Field);
            if (arms.Charge != null) Assert.Same(ruling.SecondaryColor, arms.ChargeColor);
        });
    }

    [Fact]
    public void A_coat_is_whole()
    {
        Assert.All(Kingdoms.Where(k => k.Arms != null), kingdom =>
        {
            var arms = kingdom.Arms!;
            var id = kingdom.Id.ToString();
            // The figure: one or three, with its color and its source, or none of the three.
            if (arms.Charge is { } charge)
            {
                Assert.True(arms.ChargeCount is 1 or 3, id);
                Assert.NotNull(arms.ChargeColor);
                Assert.NotNull(arms.ChargeSource);
                Assert.Equal(1, new object?[] { charge.Fauna, charge.Flora, charge.Tool, charge.Aspect, charge.Figure, charge.Wonder }.Count(x => x != null));
                Assert.False(string.IsNullOrWhiteSpace(charge.Word), id);
            }
            else
            {
                Assert.Equal(0, arms.ChargeCount);
                Assert.Null(arms.ChargeColor);
                Assert.Null(arms.ChargeSource);
            }
            // The band: with its line and its color, or none of them.
            Assert.Equal(arms.Ordinary != null, arms.Line != null);
            Assert.Equal(arms.Ordinary != null, arms.OrdinaryColor != null);
            if (arms.Ordinary == null) Assert.Null(arms.OrdinarySource);
            // A parted field has a second color, and no band beside it.
            Assert.Equal(arms.Division.Parted, arms.SecondField != null);
            if (arms.Division.Parted) Assert.Null(arms.Ordinary);
            // No two parts that touch share a color.
            Assert.NotSame(arms.Field, arms.SecondField);
            Assert.NotSame(arms.Field, arms.OrdinaryColor);
            Assert.NotSame(arms.Field, arms.ChargeColor);
            if (arms.Charge != null) Assert.NotSame(arms.SecondField, arms.ChargeColor);
            Assert.False(string.IsNullOrWhiteSpace(arms.Blazon), id);
            Assert.DoesNotContain("  ", arms.Blazon);
        });
    }

    [Fact]
    public void A_band_and_a_second_half_stand_out()
    {
        var contrast = Shared.Value.World.Parameters.Planning.Factions.ColorContrast;
        Assert.All(Kingdoms.Where(k => k.Arms != null), kingdom =>
        {
            var arms = kingdom.Arms!;
            // The default colors always hold a third that stands out, so the rule never falls back.
            if (arms.OrdinaryColor is { } band)
                Assert.True(Math.Abs(Lightness(band) - Lightness(arms.Field)) >= contrast, $"{kingdom.Id}: {arms.Blazon}");
            if (arms is { SecondField: { } second, Charge: not null, ChargeColor: { } figure })
                Assert.True(Math.Abs(Lightness(second) - Lightness(figure)) >= contrast, $"{kingdom.Id}: {arms.Blazon}");
        });
    }

    [Fact]
    public void The_source_of_a_part_is_one_the_kingdom_can_give()
    {
        var world = Shared.Value.World;
        Assert.All(Kingdoms.Where(k => k.Arms != null), kingdom =>
        {
            var arms = kingdom.Arms!;
            var ruling = kingdom.Ruling!;
            var input = world.PlanOf(kingdom.Id).ArmsInput!;
            if (arms.Charge is { } charge)
            {
                var source = arms.ChargeSource!;
                Assert.Contains(world.ArmsRules.Pool(input), c => c.Charge.Id == charge.Id && c.Source == source);
                if (source == ArmsSource.Race)
                    Assert.True(ruling.LeadRace.FavouredFauna.Contains(charge.Fauna) || ruling.LeadRace.FavouredFlora.Contains(charge.Flora)
                        || ruling.LeadRace.FavouredFigures.Contains(charge.Figure));
                if (source == ArmsSource.Land)
                    Assert.Contains(kingdom.Hamlets, h => h.Final is { } form && (form.Fauna.Contains(charge.Fauna) || form.Flora.Contains(charge.Flora)));
                if (source == ArmsSource.Belief) Assert.Same(kingdom.BeliefOf(ruling.Belief)!.Aspect, charge.Aspect);
                if (source == ArmsSource.Vocation) Assert.Contains(charge.Tool!.Vocations, v => ruling.Vocations.Contains(v));
                if (source == ArmsSource.Wonder) Assert.Same(kingdom.Wonder!.Type, charge.Wonder);
                if (source == ArmsSource.Form) Assert.Contains(ruling.Form, charge.Figure!.Forms);
            }
            if (arms.OrdinarySource is { } bandSource)
            {
                Assert.True(bandSource.In(ArmsSource.Water, ArmsSource.Height, ArmsSource.Form), kingdom.Id.ToString());
                if (bandSource == ArmsSource.Water) Assert.True(input.Water);
                if (bandSource == ArmsSource.Height) Assert.True(input.Height);
            }
        });
    }

    [Fact]
    public void The_words_of_a_coat_say_its_parts()
    {
        var stag = new CoatOfArms(FieldDivision.Plain, Color.Blue, null, null, null, null, null, ArmsCharge.Of(Fauna.RedDeer), 1, Color.Gold, ArmsSource.Race);
        Assert.Equal("Blue, a gold stag", stag.Blazon);
        var ships = new CoatOfArms(FieldDivision.Plain, Color.Blue, null, Ordinary.Fess, OrdinaryLine.Wavy, Color.White, ArmsSource.Water,
            ArmsCharge.Of(Figure.Ship), 3, Color.Gold, ArmsSource.Form);
        Assert.Equal("Blue, a white wavy bar between three gold ships", ships.Blazon);
        var wolves = new CoatOfArms(FieldDivision.PerPale, Color.Black, Color.Blue, null, null, null, null, ArmsCharge.Of(Fauna.GreyWolf), 3, Color.Gold, ArmsSource.Land);
        Assert.Equal("Halved down the middle Black and blue, three gold wolves", wolves.Blazon);
        var plain = new CoatOfArms(FieldDivision.Quarterly, Color.Red, Color.White, null, null, null, null, null, 0, null, null);
        Assert.Equal("Quartered Red and white", plain.Blazon);
        var eagle = new CoatOfArms(FieldDivision.Plain, Color.Red, null, Ordinary.Chevron, OrdinaryLine.Straight, Color.White, null,
            ArmsCharge.Of(Fauna.GoldenEagle), 1, Color.Ochre, ArmsSource.Land);
        Assert.Equal("Red, a white chevron and an ochre eagle", eagle.Blazon);
        var suns = new CoatOfArms(FieldDivision.Plain, Color.Red, null, null, null, null, null, ArmsCharge.Of(Figure.Sun), 3, Color.Gold, ArmsSource.Race);
        Assert.Equal("Red, three gold suns", suns.Blazon);
        Assert.Throws<ArgumentException>(() => ArmsCharge.Of(Fauna.Lemming));
    }

    [Fact]
    public void The_text_of_a_picture_holds_the_coat()
    {
        var world = Shared.Value.World;
        Assert.All(Kingdoms.Where(k => k.Arms != null), kingdom =>
        {
            var arms = kingdom.Arms!;
            var text = CoatPrompt.Coat(arms, world.Foundation);
            Assert.StartsWith(world.Foundation.ImageStyle.Prompt, text);
            Assert.Contains(world.Foundation.ImageBackground.Prompt, text);
            foreach (var color in new[] { arms.Field, arms.SecondField, arms.OrdinaryColor, arms.ChargeColor }.OfType<Color>())
                Assert.Contains(color.Name.ToLowerInvariant(), text);
            if (arms.Charge is { } charge)
            {
                Assert.Contains(charge.Word, text);
                if (charge.Description is { } description) Assert.Contains(description, text);
                Assert.Contains(arms.ChargeCount == 3 ? "exactly three" : "The one figure", text);
            }
            if (arms.Line is { Picture.Length: > 0 } line) Assert.Contains(line.Picture, text);
            Assert.DoesNotContain("{", text);
        });
        // Three long figures stand side by side, and three of another figure two above and one below.
        CoatOfArms Three(ArmsCharge charge) => new(FieldDivision.Plain, Color.Yellow, null, null, null, null, null, charge, 3, Color.Red, ArmsSource.Race);
        Assert.Contains(CoatPrompt.ThreeTall, CoatPrompt.Coat(Three(ArmsCharge.Of(Figure.Spear)), world.Foundation));
        Assert.Contains(CoatPrompt.ThreeTall, CoatPrompt.Coat(Three(ArmsCharge.Of(Tool.All[0])), world.Foundation));
        Assert.Contains("two above and one below", CoatPrompt.Coat(Three(ArmsCharge.Of(Figure.Sun)), world.Foundation));
        Assert.DoesNotContain(CoatPrompt.ThreeTall, CoatPrompt.Coat(Three(ArmsCharge.Of(Fauna.Lion)), world.Foundation));
        // Another style and another background give another text.
        var some = Kingdoms.First(k => k.Arms != null).Arms!;
        Assert.NotEqual(CoatPrompt.Coat(some, ImageStyle.Painted, ImageBackground.Neutral), CoatPrompt.Coat(some, ImageStyle.Cartoon, ImageBackground.White));
    }

    [Fact]
    public void The_seed_of_the_picture_of_a_coat_is_its_own()
    {
        var id = new KingdomId(0, 0);
        Assert.Equal(PictureStore.CoatSeedOf(Seed.DefaultText, id), PictureStore.CoatSeedOf(Seed.DefaultText, id));
        Assert.NotEqual(PictureStore.CoatSeedOf(Seed.DefaultText, id), PictureStore.CoatSeedOf(Seed.DefaultText, new KingdomId(1, 0)));
        Assert.NotEqual(PictureStore.CoatSeedOf(Seed.DefaultText, id), PictureStore.CoatSeedOf("atlas", id));
    }

    /// <summary>The coats of the 24 kingdoms as text. A change here means the coat of every kingdom of every world has changed.</summary>
    [Fact]
    public void The_coats_of_the_default_seed_are_the_reference()
    {
        var text = new StringBuilder();
        foreach (var kingdom in Kingdoms)
        {
            var a = kingdom.Arms;
            text.Append($"{kingdom.Id.Coord.I},{kingdom.Id.Coord.J} ");
            text.Append(a == null ? "-" : $"{a.Division.Id} {a.Field.Id} {a.SecondField?.Id ?? "-"} | {a.Ordinary?.Id ?? "-"} {a.Line?.Id ?? "-"} {a.OrdinaryColor?.Id ?? "-"} {a.OrdinarySource?.Id ?? "-"}"
                + $" | {a.Charge?.Id ?? "-"} {a.ChargeCount} {a.ChargeColor?.Id ?? "-"} {a.ChargeSource?.Id ?? "-"} | {a.Blazon}");
            text.Append('\n');
        }
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString())));
        Assert.True(Reference == hash, $"The coats hash to {hash}");
    }

    private const string Reference = "8D9AC9D95A77BF35365EC1FD2A84485226148D1F20D521C5D8589483CE10E1C1";
}
