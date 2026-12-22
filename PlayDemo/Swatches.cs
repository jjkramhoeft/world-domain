using System.Globalization;
using System.Security;
using System.Text;
using model;

namespace PlayDemo;

/// <summary>
/// The swatches of a person (docs/plans/sheet-elements.md, element 10): its outfit as two cut
/// pieces of cloth, a larger one in the main color and a smaller one in the accent color, both in
/// the weave of the fabric, and its skin, its hair and its eyes as dabs of paint, as SVG.
///
/// It is drawing only: it follows from the looks alone and no rule reads it. The reference data
/// has only words for the colors of skin, hair and eyes, so the paints are chosen here, each from
/// the description of its color. A color or a fabric that is not in a table is left out or left
/// plain. The sentences of the sheet say the same in words, so the drawing is hidden from a
/// screen reader.
/// </summary>
public static class Swatches
{
    /// <summary>The height of the drawing. Its width follows from what there is to show.</summary>
    public const int Height = 108;

    private const double Middle = 43, WordLine = 101, Margin = 5;
    private const string Warm = "#fffaf0", Deep = "#120d0a";

    /// <summary>The line around a piece and a dab. It takes a color of the page, since dark cloth lies on a dark panel in the dark theme and light cloth on a light one in the light theme.</summary>
    private const string Edge = "var(--muted, #7c7f83)";

    /// <summary>Cloth that has seen no dye vat, for a color the text of an outfit calls "undyed".</summary>
    private const string Undyed = "#d8cbae";

    // ───────────────────────── The paints ─────────────────────────

    /// <summary>What a dab shows beside its color, where the description of the color names it.</summary>
    private enum Mark
    {
        None,
        /// <summary>Skin: small spots in the second tone.</summary>
        Freckles,
        /// <summary>Skin: a flush of the second tone in the middle.</summary>
        Flush,
        /// <summary>Skin: a few fine creases, as at the corner of an eye.</summary>
        Creased,
        /// <summary>Skin: thick and deeply creased, like worked leather.</summary>
        Seamed,
        /// <summary>Skin: shading to the second tone at the edge.</summary>
        Shaded,
        /// <summary>Skin: a branching tracery in the second tone.</summary>
        Veins,
        /// <summary>Skin: patches in the second and the third tone.</summary>
        Patches,
        /// <summary>Skin and hair: a sheen in the second tone.</summary>
        Sheen,
        /// <summary>Skin: the faint colors of the inside of a shell, the second and the third tone.</summary>
        Pearl,
        /// <summary>Hair: streaks of the second tone, the most of them at the two sides.</summary>
        Temples,
        /// <summary>Hair: bands of the second tone across the strands.</summary>
        Rings,
        /// <summary>Hair: uneven streaks of the second tone all over.</summary>
        Brindle,
        /// <summary>Hair: uneven patches of the second tone.</summary>
        TwoColor,
        /// <summary>Eyes: the second tone around the pupil.</summary>
        Heart,
        /// <summary>Eyes: a rim of the second tone.</summary>
        Rim,
        /// <summary>Eyes: a narrow ring of the second tone, inside a dark edge.</summary>
        Ring,
        /// <summary>Eyes: a light of the second tone that shows from below.</summary>
        Ember,
        /// <summary>Eyes: light caught in the depth, like resin in the sun.</summary>
        Bead,
        /// <summary>Eyes: a pupil that is a level bar.</summary>
        Bar,
        /// <summary>Eyes: a pupil that is an upright slit.</summary>
        Slit,
        /// <summary>Eyes: one of each tone, both with an upright slit.</summary>
        Odd,
        /// <summary>Eyes: black and glossy as wet stone.</summary>
        Gloss,
    }

    private sealed record Paint(string Hex, Mark Mark = Mark.None, string? Second = null, string? Third = null);

    /// <summary>The paints of the skin colors. The first twelve are the human tones, in even steps from light to dark.</summary>
    private static readonly Dictionary<SkinColor, Paint> Skins = new()
    {
        [SkinColor.VeryFairCool] = new("#f5ded7", Mark.Freckles, "#c98d74"),
        [SkinColor.FairNeutral] = new("#efd6c0"),
        [SkinColor.RuddyFair] = new("#e9c8b5", Mark.Flush, "#d98b77"),
        [SkinColor.LightBeigeWarm] = new("#dbb68e"),
        [SkinColor.Olive] = new("#c1a47e"),
        [SkinColor.GoldenTan] = new("#c39460"),
        [SkinColor.WeatheredBronze] = new("#b17a54", Mark.Creased),
        [SkinColor.LightBrownGolden] = new("#9c6e44"),
        [SkinColor.RedBrown] = new("#90573d"),
        [SkinColor.MediumBrownNeutral] = new("#734f3d"),
        [SkinColor.DarkBrownWarm] = new("#5a3627"),
        [SkinColor.DeepBrownCool] = new("#35261f", Mark.Sheen, "#6d7f9b"),

        [SkinColor.DeepRedBrown] = new("#6b3828"),
        [SkinColor.DeepOlive] = new("#7b6b43"),
        [SkinColor.SeamedRuddy] = new("#b96f59", Mark.Seamed),
        [SkinColor.SeamedBrown] = new("#85593f", Mark.Seamed),
        [SkinColor.GreyGreen] = new("#76816f"),
        [SkinColor.DunBrown] = new("#857a6e"),
        [SkinColor.FrostPale] = new("#edf0f2", Mark.Shaded, "#8ea3b8"),
        [SkinColor.FlushedCopper] = new("#b7623f", Mark.Flush, "#c04a33"),
        [SkinColor.Tawny] = new("#c79e66"),
        [SkinColor.ResinFreckledGold] = new("#a0733a", Mark.Freckles, "#f0b443"),
        [SkinColor.ShellGreyWhite] = new("#dddcda", Mark.Pearl, "#eec6cb", "#b5d3dc"),
        [SkinColor.DeepBrownGrey] = new("#51443f"),
        [SkinColor.CopperBrownGreenVeined] = new("#a0633f", Mark.Veins, "#5f6d36"),
        [SkinColor.DeepOliveGreenVeined] = new("#7b6b43", Mark.Veins, "#444f22"),
        [SkinColor.GreyCastBrown] = new("#7c6a60", Mark.Sheen, "#c9beb5"),
        [SkinColor.GreenCastBrown] = new("#726844", Mark.Sheen, "#c3bf97"),
        [SkinColor.ClearPale] = new("#f3e9e3", Mark.Veins, "#92bcb8"),
        [SkinColor.TawnyGrey] = new("#ac9b80"),
        [SkinColor.OliveBrownBrightPatched] = new("#574c2f", Mark.Patches, "#62b6e4", "#e8d63c"),
        [SkinColor.SmokeGrey] = new("#8c949b"),
    };

    /// <summary>The paints of the hair colors.</summary>
    private static readonly Dictionary<HairColor, Paint> Hairs = new()
    {
        [HairColor.Black] = new("#16171c", Mark.Sheen, "#53688f"),
        [HairColor.SoftBlack] = new("#251e1b", Mark.Sheen, "#6b4a35"),
        [HairColor.DarkBrown] = new("#452b1d"),
        [HairColor.Chestnut] = new("#6f3f28", Mark.Sheen, "#b0623c"),
        [HairColor.LightBrown] = new("#8d755b"),
        [HairColor.Sandy] = new("#b39363"),
        [HairColor.GoldenBlond] = new("#dcae50"),
        [HairColor.Flaxen] = new("#e9d9a6"),
        [HairColor.CopperRed] = new("#c9592a"),
        [HairColor.Auburn] = new("#6b2a1c"),
        [HairColor.GreyingDark] = new("#3b322e", Mark.Temples, "#b4b3b0"),
        [HairColor.GreyingFair] = new("#c39f74", Mark.Temples, "#f0ece3"),
        [HairColor.IronGrey] = new("#777a7e"),
        [HairColor.White] = new("#eeebe3"),
        [HairColor.SilverWhite] = new("#d3d8de", Mark.Sheen, "#ffffff"),
        [HairColor.AshGrey] = new("#b5b3ae"),
        [HairColor.SnowWhite] = new("#fafcfe"),
        [HairColor.DarkRed] = new("#470f15", Mark.Sheen, "#a5283a"),
        [HairColor.BarkBrown] = new("#6b5f52"),
        [HairColor.SaltPale] = new("#e2dac3"),
        [HairColor.RingedDarkAndPale] = new("#4a3020", Mark.Rings, "#e3ca92"),
        [HairColor.BrindledBrownGrey] = new("#674730", Mark.Brindle, "#a3a19c"),
        [HairColor.PatchedTwoColor] = new("#1b1a1c", Mark.TwoColor, "#c86a2d"),
    };

    /// <summary>The paints of the eye colors. A pupil shows only where it is part of the color.</summary>
    private static readonly Dictionary<EyeColor, Paint> Eyes = new()
    {
        [EyeColor.Blue] = new("#4b8cc8"),
        [EyeColor.Grey] = new("#8d99a2"),
        [EyeColor.Green] = new("#4d8a4c"),
        [EyeColor.HazelGreen] = new("#75904c", Mark.Heart, "#8b572a"),
        [EyeColor.ClearBrown] = new("#a46d3a"),
        [EyeColor.EarthBrown] = new("#4c2d1b"),
        [EyeColor.Jet] = new("#14100f"),
        [EyeColor.Amber] = new("#c78528"),
        [EyeColor.Gold] = new("#dcb030"),
        [EyeColor.Yellow] = new("#f0d83e"),
        [EyeColor.RustBrown] = new("#8e4425"),
        [EyeColor.RimmedPaleGrey] = new("#cdd4d8", Mark.Rim, "#363d45"),
        [EyeColor.EmberDark] = new("#2c1c19", Mark.Ember, "#d2502a"),
        [EyeColor.BarPupilGold] = new("#e6cd80", Mark.Bar),
        [EyeColor.BeadAmber] = new("#d98f1f", Mark.Bead, "#ffe08c"),
        [EyeColor.VeryLightGrey] = new("#e2e6e7"),
        [EyeColor.VeryLightGreen] = new("#dbe9d6"),
        [EyeColor.AllBlack] = new("#07080a", Mark.Gloss),
        [EyeColor.SilverGrey] = new("#b8c1c7"),
        [EyeColor.LightGreyBlue] = new("#a1b8cb"),
        [EyeColor.YellowRingedDark] = new("#2a201c", Mark.Ring, "#ecc930"),
        [EyeColor.SlitPupilAmber] = new("#ec9c1f", Mark.Slit),
        [EyeColor.SlitPupilGold] = new("#f2c824", Mark.Slit),
        [EyeColor.SlitPupilCopper] = new("#d2632b", Mark.Slit),
        [EyeColor.SlitPupilGreen] = new("#62bd4b", Mark.Slit),
        [EyeColor.SlitPupilPaleBlue] = new("#93d1ee", Mark.Slit),
        [EyeColor.OddSlitPupilEyes] = new("#ec9c1f", Mark.Odd, "#93d1ee"),
    };

    // ───────────────────────── What is cut ─────────────────────────

    /// <summary>The outfits whose main color is that of iron rings or of beads, of which no piece can be cut.</summary>
    private static readonly HashSet<Outfit> NoMainPiece = [Outfit.RingHauberkAndMaskedHelm, Outfit.BeadNetDress];

    /// <summary>
    /// The outfits whose accent color is that of something no piece can be cut from: iron, silver
    /// clasps, beads, straw, a crest or a plume, or the paint around the eyes.
    /// </summary>
    private static readonly HashSet<Outfit> NoAccentPiece =
    [
        Outfit.PaddedCoatAndMailShirt, Outfit.PaddedJackAndKettleHat, Outfit.HideAndWonArmour, Outfit.BareChestAndWarHarness,
        Outfit.FurMantleAndBoneClasp, Outfit.DuskGreyHallRobe,
        Outfit.LinenSheathAndBroadCollar, Outfit.LinenKiltAndBroadCollar, Outfit.SplitSkirtAndBeadBelt, Outfit.BeadNetDress, Outfit.HalterTopAndShortSkirt,
        Outfit.FieldJacketAndStrawHat, Outfit.ScaleShirtAndCrestedHelm, Outfit.PlateHarness,
        Outfit.PaleWrappedLinen, Outfit.PanWorkersLoinWrap, Outfit.BleachedTunicAndStiffApron, Outfit.PleatedWhiteRobeAndShellHem,
    ];

    /// <summary>
    /// The outfits whose main color is on another fabric than the one the person holds: the text gives
    /// the drawn fabric to another part of the dress. A new outfit of that kind needs a line here.
    /// </summary>
    private static readonly Dictionary<Outfit, Fabric> OtherMain = new()
    {
        [Outfit.PinnedTunicAndWrap] = Fabric.Wool,
        [Outfit.GirlsPinaforeAndWoolHood] = Fabric.Wool,
    };

    /// <summary>The same for the accent color. Null where the material is no fabric of the list: felt, lace and ribbon.</summary>
    private static readonly Dictionary<Outfit, Fabric?> OtherAccent = new()
    {
        [Outfit.WrappedRidingCoat] = Fabric.Silk,
        [Outfit.StrapDressAndBrooches] = Fabric.Wool,
        [Outfit.ShoulderPinnedCloakAndTunic] = Fabric.Wool,
        [Outfit.BrightWaistcoatAndWideHat] = null,
        [Outfit.SlipDress] = null,
        [Outfit.ApronDressAndStrawBonnet] = null,
    };

    /// <summary>The fabrics of the two pieces: that of the person, unless the text of the outfit names another.</summary>
    private static (Fabric? Main, Fabric? Accent) FabricsOf(Looks looks) => looks.Outfit is not { } outfit ? (null, null)
        : (OtherMain.TryGetValue(outfit, out var main) ? main : looks.OutfitFabric, OtherAccent.TryGetValue(outfit, out var accent) ? accent : looks.OutfitFabric);

    /// <summary>
    /// The colors of the two pieces, as <see cref="Looks.OutfitDescription"/> reads them. A person
    /// holds two colors whatever it wears, but the text of its outfit may name only one or none:
    /// a color counts where the outfit fixes it, for then the text is written with it, and where
    /// the text has its mark. A color that is marked and not given is called undyed there.
    /// </summary>
    private static (string? Main, string? Accent) PiecesOf(Looks looks)
    {
        if (looks.Outfit is not { } outfit) return (null, null);
        // The text read with a color and without one differs only where it has the mark of that color.
        string? Piece(Color? own, Color? drawn, bool marked) => (own ?? (marked ? drawn : null))?.Hex ?? (marked ? Undyed : null);
        var none = outfit.DescriptionIn(null, null, looks.OutfitFabric);
        bool Marks(Color? main, Color? accent) => outfit.DescriptionIn(main, accent, looks.OutfitFabric) != none;
        return (NoMainPiece.Contains(outfit) ? null : Piece(outfit.MainColor, looks.OutfitMainColor, Marks(Color.White, null)),
                NoAccentPiece.Contains(outfit) ? null : Piece(outfit.AccentColor, looks.OutfitAccentColor, Marks(null, Color.White)));
    }

    // ───────────────────────── The drawing ─────────────────────────

    /// <summary>The swatches of the looks of a person. Null where there is nothing to draw.</summary>
    public static string? Of(Looks? looks)
    {
        if (looks is null) return null;
        var pen = new Pen();
        var x = Margin;
        var (main, accent) = PiecesOf(looks);
        if (main is not null || accent is not null) x = DrawPieces(pen, x, main, accent, FabricsOf(looks)) + 14;
        if (looks.SkinColor is { } skin && Skins.TryGetValue(skin, out var paint)) x = DrawDab(pen, x, "Skin", skin.Id, paint, hair: false);
        if (looks.HairColor is { } hair && Hairs.TryGetValue(hair, out paint)) x = DrawDab(pen, x, "Hair", hair.Id, paint, hair: true);
        if (looks.EyeColor is { } eye && Eyes.TryGetValue(eye, out paint)) x = DrawDab(pen, x, "Eyes", eye.Id, paint, hair: false);
        if (x == Margin) return null;
        var width = N(Math.Ceiling(x));
        return $"<svg xmlns=\"http://www.w3.org/2000/svg\" class=\"swatches\" viewBox=\"0 0 {width} {Height}\" width=\"{width}\" height=\"{Height}\" "
            + $"stroke-linejoin=\"round\" stroke-linecap=\"round\" aria-hidden=\"true\">{pen}</svg>";
    }

    // ───────────────────────── The cloth ─────────────────────────

    /// <summary>
    /// The two pieces, the smaller one laid over a corner of the larger and pinned to it, and the
    /// name of the fabric under them, or of both where they differ. An outfit that names its material only in its text may be of
    /// hide or fur, so there the word is "Outfit" and the pieces have no weave. Gives where the pieces end.
    /// </summary>
    private static double DrawPieces(Pen pen, double x, string? main, string? accent, (Fabric? Main, Fabric? Accent) fabrics)
    {
        double left = x + 3, right;
        if (main is not null)
        {
            DrawPiece(pen, left, 8, 102, 70, -2.5, main, fabrics.Main, null);
            right = left + 105;
            if (accent is not null)
            {
                DrawPiece(pen, left + 80, 27, 68, 54, 3, accent, fabrics.Accent, Sheer(fabrics.Accent) ? main : null);
                right = left + 149;
            }
        }
        else
        {
            DrawPiece(pen, left, 20, 68, 54, 3, accent!, fabrics.Accent, null);
            right = left + 71;
        }
        DrawPin(pen, main is null || accent is null ? left + (right - left) / 2 - 3 : left + 86, main is null ? 27 : accent is null ? 14 : 34);
        string?[] names = [main is null ? null : fabrics.Main?.Name, accent is null ? null : fabrics.Accent?.Name];
        var said = names.OfType<string>().Distinct().ToList();
        pen.Word((left + right) / 2, said.Count == 0 ? "Outfit" : said.Count == 1 ? said[0] : $"{said[0]} and {said[1].ToLowerInvariant()}");
        return right;
    }

    private static bool Sheer(Fabric? fabric) => fabric is not null && (fabric == Fabric.FineLinen || fabric == Fabric.FineCotton);

    /// <summary>
    /// One piece: its cloth, its weave, the way it falls and its pinked edge. Through a sheer
    /// cloth the edge of the piece under it shows, in the color <paramref name="under"/>.
    /// </summary>
    private static void DrawPiece(Pen pen, double x, double y, double w, double h, double turn, string hex, Fabric? fabric, string? under)
    {
        var (dark, light) = Tones(hex);
        var outline = Pinked(w, h);
        // The same piece has the same id, so two of them on one page say the same thing.
        var id = $"swatch-{(fabric is null ? "plain" : fabric.Id)}-{hex[1..]}-{N(w)}";
        pen.Open($"translate({N(x)} {N(y)}) rotate({N(turn)} {N(w / 2)} {N(h / 2)})");
        pen.Raw($"<defs><clipPath id=\"{id}-c\"><path d=\"{outline}\"/></clipPath>{(fabric is not null && Weaves.TryGetValue(fabric, out var weave) ? weave(id, hex, dark, light) : "")}{Falls(id, fabric, w, h, dark, light)}</defs>");
        pen.Fill(outline, hex);
        pen.Raw($"<g clip-path=\"url(#{id}-c)\">");
        if (under is not null) pen.Raw($"<path d=\"M-4 -30L20 -30L23.5 50.5L-4 51.5z\" fill=\"{under}\" opacity=\"0.22\"/>");
        if (fabric is not null && Weaves.ContainsKey(fabric)) pen.Raw($"<rect x=\"-4\" y=\"-4\" width=\"{N(w + 8)}\" height=\"{N(h + 8)}\" fill=\"url(#{id}-w)\"/>");
        DrawFall(pen, id, fabric, w, h, dark, light);
        pen.Close();
        pen.Path(outline, "none", Edge, 1.1);
        pen.Close();
    }

    /// <summary>The outline of a piece cut with pinking shears, a little out of square, as a hand cuts it.</summary>
    private static string Pinked(double w, double h)
    {
        const double Tooth = 4.6, Depth = 2.6;
        (double X, double Y)[] corners = [(0, 1), (w, -1), (w - 1.5, h + 0.5), (1, h - 1)];
        var path = new StringBuilder();
        for (var side = 0; side < 4; side++)
        {
            var (a, b) = (corners[side], corners[(side + 1) % 4]);
            double dx = b.X - a.X, dy = b.Y - a.Y, length = Math.Sqrt(dx * dx + dy * dy);
            var teeth = (int)Math.Round(length / Tooth);
            for (var i = 0; i < teeth; i++)
            {
                double at = (double)i / teeth, tip = (i + 0.5) / teeth;
                path.Append(side == 0 && i == 0 ? 'M' : 'L').Append($"{N(a.X + dx * at)} {N(a.Y + dy * at)}");
                path.Append($"L{N(a.X + dx * tip + dy / length * Depth)} {N(a.Y + dy * tip - dx / length * Depth)}");
            }
        }
        return path.Append('z').ToString();
    }

    /// <summary>A dressmaker's pin with a brass head, stuck through the cloth: the part under the cloth does not show.</summary>
    private static void DrawPin(Pen pen, double x, double y)
    {
        foreach (var (color, width) in (ReadOnlySpan<(string, double)>)[("#2a241c", 2.6), ("#e4e6e8", 1.3)])
            pen.Line($"M{N(x)} {N(y)}l5 4.6M{N(x + 9)} {N(y + 8.3)}l4 3.7", color, width);
        pen.Raw($"<circle cx=\"{N(x)}\" cy=\"{N(y)}\" r=\"2.6\" fill=\"#d2a548\" stroke=\"#2a241c\" stroke-width=\"0.8\"/>");
    }

    /// <summary>
    /// The tile of the weave of each fabric, from its description, as a pattern with the id of the
    /// piece and "-w". It is drawn in a darker and a lighter tone of the cloth, so that it shows on
    /// black as on white.
    /// </summary>
    private static readonly Dictionary<Fabric, Func<string, string, string, string, string>> Weaves = new()
    {
        // A rough, open weave: thick threads over and under each other, with holes between them.
        [Fabric.Hemp] = (id, hex, dark, light) => Tile(id, 9, 9,
            Stroke("M0 2.2h9M0 6.8h9M2.2 0v9M6.8 0v9", Mix(hex, light, 0.35), 2.7)
            + Stroke("M3.9 2.2h5.8M0 6.8h5.1M8.8 6.8h.2M2.2 3.9v5.1M6.8 0v5M6.8 8.6v.4", light, 0.7)
            + Stroke("M3.7 .8v2.8M8.3 5.4v2.8M.8 5.3h2.8M5.4 .7h2.8", dark, 0.9)
            + $"<path d=\"M3.7 3.7h1.6v1.6h-1.6zM0 0h.8v.8h-.8zM8.2 0h.8v.8h-.8zM0 8.2h.8v.8h-.8zM8.2 8.2h.8v.8h-.8zM3.7 0h1.6v.8h-1.6zM3.7 8.2h1.6v.8h-1.6zM0 3.7h.8v1.6h-.8zM8.2 3.7h.8v1.6h-.8z\" fill=\"{Mix(dark, Deep, 0.35)}\"/>"),
        // The same weave beaten tight: small even blocks, without a hole.
        [Fabric.Canvas] = (id, hex, dark, light) => Tile(id, 5, 5,
            $"<path d=\"M0 0h2.5v2.5h-2.5zM2.5 2.5h2.5v2.5h-2.5z\" fill=\"{dark}\" opacity=\"0.6\"/>"
            + Stroke("M.5 .7h1.5M3 3.2h1.5", light, 0.5) + Stroke("M3.1 .5v1.5M.6 3v1.5", light, 0.5, 0.6)),
        // Thick yarn with hairs that stand off it in every direction.
        [Fabric.CoarseWool] = (id, hex, dark, light) => Tile(id, 40, 40, StrayHairs(dark, light)),
        // Fine threads both ways, some of them thicker for a stretch, as flax is.
        [Fabric.Linen] = (id, hex, dark, light) => Tile(id, 24, 24,
            Stroke("M0 1.5h24M0 4.5h24M0 7.5h24M0 10.5h24M0 13.5h24M0 16.5h24M0 19.5h24M0 22.5h24", dark, 0.6, 0.7)
            + Stroke("M1.5 0v24M4.5 0v24M7.5 0v24M10.5 0v24M13.5 0v24M16.5 0v24M19.5 0v24M22.5 0v24", light, 0.6, 0.7)
            + Stroke("M3 7.5h8M14 16.5h7M16 4.5h4", dark, 1.3, 0.8) + Stroke("M19.5 7v7M7.5 14v7", light, 1.4, 0.8)),
        // Small, even and matte.
        [Fabric.Cotton] = (id, hex, dark, light) => Tile(id, 4, 4,
            $"<path d=\"M.5 1h1v1h-1zM2.5 3h1v1h-1z\" fill=\"{dark}\" opacity=\"0.75\"/><path d=\"M2.5 1h1v1h-1zM.5 3h1v1h-1z\" fill=\"{light}\" opacity=\"0.5\"/>"),
        // The slant of a twill, softened by the fulling.
        [Fabric.Wool] = (id, hex, dark, light) => Tile(id, 7, 7,
            Stroke("M-1 1l2 -2M-1 8l9 -9M6 8l2 -2", dark, 2.2, 0.75) + Stroke("M-1 4.5l5.5 -5.5M2.5 8l5.5 -5.5", light, 0.9, 0.65)),
        // Threads so fine that they are only a tone.
        [Fabric.FineLinen] = (id, hex, dark, light) => Tile(id, 2.4, 2.4,
            Stroke("M0 .6h2.4", dark, 0.4, 0.5) + Stroke("M.6 0v2.4", light, 0.4, 0.6)),
        // Running water: long threads that waver.
        [Fabric.FineCotton] = (id, hex, dark, light) => Tile(id, 24, 9,
            Stroke("M0 2q6 -2.5 12 0t12 0", dark, 0.7, 0.55) + Stroke("M0 6.5q6 2.5 12 0t12 0", light, 0.8, 0.8)),
        // The tips of a short, thick pile.
        [Fabric.Velvet] = (id, hex, dark, light) => Tile(id, 5, 5,
            Stroke("M.7 .6v1.2M3.2 1.8v1.2M1.8 3.4v1.2M4.4 4v.9", dark, 0.7, 0.6) + Stroke("M2 .6v1M4.4 1.4v1M.6 2.8v1M3.3 3.9v1", light, 0.6, 0.55)),
        // Flowers and birds with leaves between them, woven in gold.
        [Fabric.Brocade] = (id, hex, dark, light) => Tile(id, 34, 34, Figures(hex, dark)),
    };

    private static string Tile(string id, double w, double h, string body) =>
        $"<pattern id=\"{id}-w\" width=\"{N(w)}\" height=\"{N(h)}\" patternUnits=\"userSpaceOnUse\">{body}</pattern>";

    private static string Stroke(string d, string color, double width, double opacity = 1) =>
        $"<path d=\"{d}\" fill=\"none\" stroke=\"{color}\" stroke-width=\"{N(width)}\"{(opacity < 1 ? $" opacity=\"{N2(opacity)}\"" : "")}/>";

    /// <summary>The surface of coarse wool: a loose slant of thick yarn under curled hairs. A hair that crosses the side of the tile comes in again at the other.</summary>
    private static string StrayHairs(string dark, string light)
    {
        const int Side = 40;
        var vary = new Vary("coarseWool");
        var (darks, lights) = (new StringBuilder(), new StringBuilder());
        for (var i = 0; i < 150; i++)
        {
            // Set out in rows with a shake, so that the hairs are thick everywhere and in no line.
            double x = i % 13 * (Side / 13.0) + vary.Next() * 5, y = i / 13 * (Side / 11.5) + vary.Next() * 5;
            double turn = vary.Next() * Math.Tau, l = 2.5 + vary.Next() * 3, bend = (vary.Next() - 0.5) * 3;
            var (dx, dy) = (Math.Cos(turn) * l, Math.Sin(turn) * l);
            foreach (var ox in (ReadOnlySpan<int>)[-Side, 0, Side])
                foreach (var oy in (ReadOnlySpan<int>)[-Side, 0, Side])
                    if (x + ox is > -6 and < Side + 6 && y + oy is > -6 and < Side + 6)
                        (i % 2 == 0 ? darks : lights).Append($"M{N(x + ox)} {N(y + oy)}q{N(dx / 2 - dy / l * bend)} {N(dy / 2 + dx / l * bend)} {N(dx)} {N(dy)}");
        }
        return Stroke("M-2 12L12 -2M-2 22L22 -2M-2 32L32 -2M-2 42L42 -2M8 42L42 8M18 42L42 18M28 42L42 28M38 42L42 38M-2 2L2 -2", dark, 3.2, 0.4)
            + Stroke(darks.ToString(), dark, 0.8, 0.9) + Stroke(lights.ToString(), light, 0.7, 0.8);
    }

    /// <summary>The raised figures of a brocade, each with a shadow at its lower side. On a cloth that is near to gold itself the thread is paler.</summary>
    private static string Figures(string hex, string dark)
    {
        var gold = Distance(hex, "#d9ac3f") < 120 ? "#fff0b8" : "#e0b548";
        const string Leaves = "M17 0q4 5 0 9q-4 -4 0 -9zM17 34q4 -5 0 -9q-4 4 0 9zM0 17q4 -3 7 0q-3 3 -7 0zM34 17q-4 -3 -7 0q3 3 7 0z";
        const string Flower = "M0 0q-3.5 -3 0 -6.5q3.5 3.5 0 6.5q3 -3.5 6.5 0q-3.5 3.5 -6.5 0q3.5 3 0 6.5q-3.5 -3.5 0 -6.5q-3 3.5 -6.5 0q3.5 -3.5 6.5 0z";
        const string Bird = "M-7 1q3 -1 5 -3q3 -3.5 5 -3.5q2 0 2.5 1.8l2 .7l-2 .8q0 4.2 -4.5 4.7q-4 .3 -8 -1.5z";
        string At(string d, double x, double y, string color) => $"<path transform=\"translate({N(x)} {N(y)})\" d=\"{d}\" fill=\"{color}\"/>";
        var body = new StringBuilder();
        foreach (var (offset, color) in (ReadOnlySpan<(double, string)>)[(0.9, Mix(dark, Deep, 0.3)), (0, gold)])
        {
            body.Append(At(Leaves, offset, offset, color)).Append(At(Bird, 17 + offset, 17 + offset, color));
            foreach (var (x, y) in (ReadOnlySpan<(double, double)>)[(0, 0), (34, 0), (0, 34), (34, 34)]) body.Append(At(Flower, x + offset, y + offset, color));
        }
        return body.Append($"<path d=\"M14 17.8q2.5 .5 4.5 -1.8M16 21v2.2M19 20.8v2.2\" fill=\"none\" stroke=\"{hex}\" stroke-width=\"0.8\"/>").ToString();
    }

    /// <summary>The gradients of the fabrics that are known by the light on them and not by their threads.</summary>
    private static string Falls(string id, Fabric? fabric, double w, double h, string dark, string light)
    {
        string Stop(double at, string color, double opacity) => $"<stop offset=\"{N2(at)}\" stop-color=\"{color}\" stop-opacity=\"{N2(opacity)}\"/>";
        if (fabric is null) return "";
        if (fabric == Fabric.Silk || fabric == Fabric.Brocade)
        {
            var full = fabric == Fabric.Silk ? 1 : 0.35;
            return $"<linearGradient id=\"{id}-f\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"0\" x2=\"{N(w * 0.8)}\" y2=\"{N(h * 0.75)}\">"
                + Stop(0, dark, 0.7 * full) + Stop(0.2, light, 0.2 * full) + Stop(0.3, Warm, 0.75 * full) + Stop(0.4, light, 0.2 * full) + Stop(0.6, dark, 0.8 * full)
                + Stop(0.8, light, 0.9 * full) + Stop(1, dark, 0.6 * full) + "</linearGradient>";
        }
        if (fabric == Fabric.FineWool)
            return $"<linearGradient id=\"{id}-f\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"0\" x2=\"{N(w)}\" y2=\"0\">"
                + Stop(0, dark, 0.5) + Stop(0.2, light, 0.7) + Stop(0.4, dark, 0.75) + Stop(0.6, light, 0.65) + Stop(0.8, dark, 0.7) + Stop(1, light, 0.5) + "</linearGradient>";
        if (fabric == Fabric.Velvet)
            return $"<radialGradient id=\"{id}-f\">{Stop(0, light, 0.95)}{Stop(0.5, light, 0.6)}{Stop(1, light, 0)}</radialGradient>"
                + $"<radialGradient id=\"{id}-g\">{Stop(0, dark, 1)}{Stop(0.4, dark, 0.8)}{Stop(1, dark, 0)}</radialGradient>";
        return "";
    }

    /// <summary>How the cloth falls and takes the light, over its weave.</summary>
    private static void DrawFall(Pen pen, string id, Fabric? fabric, double w, double h, string dark, string light)
    {
        if (fabric is null) return;
        if (fabric == Fabric.Silk)
        {
            // The light runs along bent folds, as on water.
            pen.Raw($"<rect x=\"-4\" y=\"-4\" width=\"{N(w + 8)}\" height=\"{N(h + 8)}\" fill=\"url(#{id}-f)\"/>");
            pen.Line($"M{N(w * 0.5)} -4C{N(w * 0.42)} {N(h * 0.3)} {N(w * 0.2)} {N(h * 0.6)} -4 {N(h * 0.78)}", Warm, 1.6, 0.55);
            pen.Line($"M{N(w * 0.95)} -4C{N(w * 0.9)} {N(h * 0.4)} {N(w * 0.62)} {N(h * 0.75)} {N(w * 0.45)} {N(h + 4)}", light, 2.2, 0.8);
        }
        else if (fabric == Fabric.Brocade || fabric == Fabric.FineWool)
            pen.Raw($"<rect x=\"-4\" y=\"-4\" width=\"{N(w + 8)}\" height=\"{N(h + 8)}\" fill=\"url(#{id}-f)\"{(fabric == Fabric.FineWool ? " transform=\"skewX(-8)\"" : "")}/>");
        else if (fabric == Fabric.Velvet)
        {
            // The pile is bright where a hand has brushed it one way, and drinks the light where it stands.
            foreach (var (x, y, rx, ry, g) in (ReadOnlySpan<(double, double, double, double, string)>)
                [(0.1, 0.75, 0.75, 0.26, "g"), (0.75, 0.22, 0.6, 0.24, "g"), (0.9, 0.95, 0.5, 0.25, "g"), (0.25, 0.3, 0.5, 0.2, "f"), (0.6, 0.62, 0.62, 0.17, "f"), (0.95, 0.42, 0.35, 0.12, "f")])
                pen.Raw($"<ellipse cx=\"{N(w * x)}\" cy=\"{N(h * y)}\" rx=\"{N(w * rx)}\" ry=\"{N(h * ry)}\" fill=\"url(#{id}-{g})\" transform=\"rotate(-24 {N(w * x)} {N(h * y)})\"/>");
        }
        else if (fabric == Fabric.Linen)
        {
            // Creased sharply where it lay folded.
            var (cx, cy) = (w * 0.46, h * 0.52);
            pen.Line($"M{N(cx)} -4L{N(cx + 1.5)} {N(h + 4)}M-4 {N(cy)}L{N(w + 4)} {N(cy - 1.5)}", dark, 1.3);
            pen.Line($"M{N(cx + 1.2)} -4L{N(cx + 2.7)} {N(h + 4)}M-4 {N(cy + 1.2)}L{N(w + 4)} {N(cy - 0.3)}", light, 1);
        }
        else if (fabric == Fabric.FineLinen)
            // Small soft folds, close together.
            foreach (var (at, bend) in (ReadOnlySpan<(double, double)>)[(0.12, 5), (0.27, -3), (0.41, 5), (0.58, -4), (0.73, 4), (0.89, -3)])
            {
                pen.Line($"M{N(w * at)} -4q{N(bend)} {N(h * 0.3)} 0 {N(h * 0.55)}t{N(-bend * 0.5)} {N(h * 0.6)}", dark, 2.4, 0.45);
                pen.Line($"M{N(w * at + 2.4)} -4q{N(bend)} {N(h * 0.3)} 0 {N(h * 0.55)}t{N(-bend * 0.5)} {N(h * 0.6)}", light, 1.8, 0.7);
            }
    }

    // ───────────────────────── The dabs ─────────────────────────

    /// <summary>One dab with its word under it. Gives where the next one starts.</summary>
    private static double DrawDab(Pen pen, double x, string word, string color, Paint paint, bool hair)
    {
        const double R = 20;
        var cx = x + R + 1;
        if (paint.Mark == Mark.Odd)
        {
            // A dab for each eye, the second over the edge of the first.
            DrawBlob(pen, cx - 6, Middle - 8, 13.5, color + "A", paint with { Mark = Mark.Slit }, hair);
            DrawBlob(pen, cx + 7, Middle + 8, 13.5, color + "B", new Paint(paint.Second!, Mark.Slit), hair);
        }
        else DrawBlob(pen, cx, Middle, R, color, paint, hair);
        pen.Word(cx, word);
        return x + 2 * R + 11;
    }

    private static void DrawBlob(Pen pen, double cx, double cy, double r, string color, Paint paint, bool hair)
    {
        var id = $"swatch-dab-{(hair ? "hair-" : "")}{color}";
        var vary = new Vary(color);
        var blob = Blob(r, vary.Next() * Math.Tau);
        var (dark, light) = Tones(paint.Hex);
        pen.Open($"translate({N(cx)} {N(cy)})");
        pen.Raw($"<defs><clipPath id=\"{id}\"><path d=\"{blob}\"/></clipPath></defs>");
        pen.Fill(blob, paint.Hex);
        pen.Raw($"<g clip-path=\"url(#{id})\">");
        if (hair) DrawStrands(pen, r, paint, dark, light, vary);
        else DrawMark(pen, id, blob, r, paint, dark, light, vary);
        // Thick paint: a shadow along the lower edge and a wet light on the upper one.
        pen.Raw($"<path d=\"{blob}\" fill=\"none\" stroke=\"{dark}\" stroke-width=\"5\" opacity=\"0.4\" transform=\"translate(-1.5 -2)\"/>");
        pen.Close();
        if (paint.Mark == Mark.Gloss)
        {
            pen.Raw($"<ellipse cx=\"{N(-r * 0.34)}\" cy=\"{N(-r * 0.4)}\" rx=\"{N(r * 0.28)}\" ry=\"{N(r * 0.17)}\" fill=\"#ffffff\" opacity=\"0.9\" transform=\"rotate(-32 {N(-r * 0.34)} {N(-r * 0.4)})\"/>");
            pen.Line($"M{N(r * 0.1)} {N(r * 0.68)}q{N(r * 0.4)} {N(-r * 0.05)} {N(r * 0.56)} {N(-r * 0.42)}", "#9fb4c4", 1.6, 0.8);
        }
        else pen.Line($"M{N(-r * 0.62)} {N(-r * 0.4)}Q{N(-r * 0.4)} {N(-r * 0.74)} {N(r * 0.02)} {N(-r * 0.74)}", Warm, r * 0.11, Lightness(paint.Hex) > 0.8 ? 0.95 : 0.6);
        pen.Path(blob, "none", Edge, 1.1);
        pen.Close();
    }

    /// <summary>The outline of a dab: a circle that a brush has pressed a little out of shape.</summary>
    private static string Blob(double r, double phase)
    {
        const int Points = 12;
        var at = new (double X, double Y)[Points];
        for (var i = 0; i < Points; i++)
        {
            var a = Math.Tau * i / Points;
            var length = r * (0.96 + 0.035 * Math.Sin(2 * a + phase) + 0.03 * Math.Sin(3 * a + 2 * phase));
            at[i] = (Math.Cos(a) * length * 1.02, Math.Sin(a) * length);
        }
        (double X, double Y) Half(int i) => ((at[i % Points].X + at[(i + 1) % Points].X) / 2, (at[i % Points].Y + at[(i + 1) % Points].Y) / 2);
        var path = new StringBuilder($"M{N(Half(0).X)} {N(Half(0).Y)}");
        for (var i = 1; i <= Points; i++) path.Append($"Q{N(at[i % Points].X)} {N(at[i % Points].Y)} {N(Half(i).X)} {N(Half(i).Y)}");
        return path.Append('z').ToString();
    }

    /// <summary>What the skin or the eyes show beside their color.</summary>
    private static void DrawMark(Pen pen, string id, string blob, double r, Paint paint, string dark, string light, Vary vary)
    {
        var second = paint.Second ?? dark;
        void Glow(string name, string color, double x, double y, double rx, double ry, double from, double to, double opacity) => pen.Raw(
            $"<defs><radialGradient id=\"{id}-{name}\"><stop offset=\"{N2(from)}\" stop-color=\"{color}\" stop-opacity=\"{N2(from < to ? opacity : 0)}\"/>"
            + $"<stop offset=\"1\" stop-color=\"{color}\" stop-opacity=\"{N2(from < to ? 0 : opacity)}\"/></radialGradient></defs>"
            + $"<ellipse cx=\"{N(x)}\" cy=\"{N(y)}\" rx=\"{N(rx)}\" ry=\"{N(ry)}\" fill=\"url(#{id}-{name})\"/>");
        switch (paint.Mark)
        {
            case Mark.Freckles:
                for (var i = 0; i < 26; i++)
                {
                    // Set out along a spiral, so that they are scattered and none lies on another.
                    double a = i * 2.4 + vary.Next() * 0.5, d = r * 0.17 * Math.Sqrt(i + 0.6);
                    pen.Raw($"<circle cx=\"{N(Math.Cos(a) * d)}\" cy=\"{N(Math.Sin(a) * d)}\" r=\"{N(0.6 + vary.Next() * 0.7)}\" fill=\"{second}\" opacity=\"0.8\"/>");
                }
                break;
            case Mark.Flush:
                Glow("m", second, 0, r * 0.12, r * 0.95, r * 0.62, 0, 1, 0.85);
                break;
            case Mark.Creased:
                pen.Line($"M{N(r)} {N(-r * 0.15)}q{N(-r * 0.5)} {N(-r * 0.12)} {N(-r * 0.95)} {N(r * 0.08)}M{N(r)} {N(r * 0.15)}q{N(-r * 0.5)} {N(-r * 0.05)} {N(-r * 1.05)} {N(r * 0.05)}M{N(r)} {N(r * 0.45)}q{N(-r * 0.5)} {N(r * 0.02)} {N(-r * 0.9)} {N(-r * 0.1)}", dark, 0.9, 0.9);
                break;
            case Mark.Seamed:
                foreach (var (color, off, width) in (ReadOnlySpan<(string, double, double)>)[(dark, 0, 1.5), (light, 1.4, 0.8)])
                    pen.Line($"M{N(-r)} {N(-r * 0.42 + off)}q{N(r * 0.5)} {N(r * 0.28)} {N(r * 0.95)} {N(r * 0.08)}t{N(r)} {N(r * 0.02)}"
                        + $"M{N(-r)} {N(r * 0.06 + off)}q{N(r * 0.6)} {N(r * 0.2)} {N(r * 1.05)} {N(r * 0.02)}t{N(r)} {N(r * 0.08)}"
                        + $"M{N(-r)} {N(r * 0.5 + off)}q{N(r * 0.4)} {N(-r * 0.12)} {N(r * 0.8)} {N(r * 0.08)}t{N(r * 1.1)} {N(-r * 0.06)}"
                        + $"M{N(-r * 0.2)} {N(-r * 0.24 + off)}q{N(r * 0.12)} {N(r * 0.2)} {N(r * 0.05)} {N(r * 0.38)}M{N(r * 0.35)} {N(r * 0.12 + off)}q{N(r * 0.1)} {N(r * 0.2)} 0 {N(r * 0.4)}", color, width, 0.9);
                break;
            case Mark.Shaded:
                Glow("m", second, 0, 0, r * 1.05, r * 1.05, 0.5, 0, 1);
                break;
            case Mark.Veins:
                // A stem that branches, as in a leaf.
                pen.Line($"M{N(-r * 0.85)} {N(r * 0.6)}Q{N(-r * 0.1)} {N(r * 0.3)} {N(r * 0.85)} {N(-r * 0.62)}", second, 1.3, 0.9);
                pen.Line($"M{N(-r * 0.42)} {N(r * 0.4)}q{N(r * 0.02)} {N(-r * 0.42)} {N(-r * 0.2)} {N(-r * 0.75)}M{N(-r * 0.02)} {N(r * 0.14)}q{N(r * 0.02)} {N(-r * 0.4)} {N(-r * 0.12)} {N(-r * 0.8)}M{N(r * 0.38)} {N(-r * 0.2)}q{N(r * 0.02)} {N(-r * 0.3)} {N(-r * 0.06)} {N(-r * 0.6)}"
                    + $"M{N(-r * 0.25)} {N(r * 0.3)}q{N(r * 0.4)} {N(r * 0.05)} {N(r * 0.6)} {N(r * 0.5)}M{N(r * 0.16)} {N(-r * 0.01)}q{N(r * 0.4)} {N(r * 0.04)} {N(r * 0.68)} {N(r * 0.4)}M{N(-r * 0.46)} {N(-r * 0.02)}l{N(-r * 0.3)} {N(-r * 0.12)}M{N(r * 0.16)} {N(r * 0.44)}l{N(r * 0.02)} {N(r * 0.36)}M{N(r * 0.55)} {N(r * 0.14)}l{N(r * 0.35)} {N(-r * 0.1)}", second, 0.8, 0.85);
                break;
            case Mark.Patches:
                pen.Fill($"M{N(-r)} {N(-r * 0.3)}q{N(r * 0.3)} {N(-r * 0.3)} {N(r * 0.62)} {N(-r * 0.06)}q{N(r * 0.24)} {N(r * 0.3)} {N(-r * 0.06)} {N(r * 0.5)}q{N(-r * 0.2)} {N(r * 0.1)} {N(-r * 0.36)} {N(-r * 0.08)}q{N(-r * 0.2)} 0 {N(-r * 0.3)} {N(-r * 0.2)}z", second);
                pen.Fill($"M{N(r * 0.1)} {N(-r * 0.62)}q{N(r * 0.35)} {N(-r * 0.2)} {N(r * 0.58)} {N(r * 0.12)}q{N(r * 0.1)} {N(r * 0.34)} {N(-r * 0.2)} {N(r * 0.38)}q{N(-r * 0.4)} {N(-r * 0.05)} {N(-r * 0.38)} {N(-r * 0.5)}z", paint.Third!);
                pen.Fill($"M{N(-r * 0.05)} {N(r * 0.45)}q{N(r * 0.3)} {N(-r * 0.2)} {N(r * 0.6)} {N(-r * 0.02)}q{N(r * 0.14)} {N(r * 0.24)} {N(-r * 0.12)} {N(r * 0.36)}q{N(-r * 0.36)} {N(r * 0.1)} {N(-r * 0.48)} {N(-r * 0.34)}z", second);
                pen.Fill($"M{N(-r * 0.5)} {N(r * 0.52)}q{N(r * 0.2)} {N(-r * 0.1)} {N(r * 0.24)} {N(r * 0.14)}q{N(-r * 0.04)} {N(r * 0.2)} {N(-r * 0.22)} {N(r * 0.14)}z", paint.Third!);
                break;
            case Mark.Sheen:
                Glow("m", second, -r * 0.2, -r * 0.3, r * 0.75, r * 0.5, 0, 1, 0.8);
                break;
            case Mark.Pearl:
                Glow("m", second, r * 0.25, r * 0.35, r * 0.8, r * 0.6, 0, 1, 0.9);
                Glow("n", paint.Third!, -r * 0.35, -r * 0.1, r * 0.7, r * 0.6, 0, 1, 0.9);
                break;
            case Mark.Heart:
                Glow("m", second, 0, 0, r * 0.66, r * 0.66, 0.45, 1, 1);
                pen.Raw($"<circle r=\"{N(r * 0.24)}\" fill=\"#0d0b0b\"/>");
                break;
            case Mark.Rim:
                pen.Raw($"<path d=\"{blob}\" fill=\"none\" stroke=\"{second}\" stroke-width=\"{N(r * 0.46)}\"/>");
                break;
            case Mark.Ring:
                pen.Raw($"<circle r=\"{N(r * 0.68)}\" fill=\"none\" stroke=\"{second}\" stroke-width=\"{N(r * 0.13)}\"/>");
                break;
            case Mark.Ember:
                Glow("m", second, 0, r * 0.3, r * 0.9, r * 0.62, 0, 1, 0.9);
                break;
            case Mark.Bead:
                Glow("m", second, r * 0.2, r * 0.3, r * 0.7, r * 0.55, 0, 1, 1);
                break;
            case Mark.Bar:
                pen.Raw($"<rect x=\"{N(-r * 0.6)}\" y=\"{N(-r * 0.15)}\" width=\"{N(r * 1.2)}\" height=\"{N(r * 0.32)}\" rx=\"{N(r * 0.14)}\" fill=\"#17120d\"/>");
                break;
            case Mark.Slit:
                pen.Fill($"M0 {N(-r * 0.72)}Q{N(r * 0.24)} 0 0 {N(r * 0.72)}Q{N(-r * 0.24)} 0 0 {N(-r * 0.72)}z", "#130f0c");
                break;
        }
    }

    /// <summary>Hair as strokes of a bristle brush in tones of its color, with the second color as its description has it.</summary>
    private static void DrawStrands(Pen pen, double r, Paint paint, string dark, string light, Vary vary)
    {
        const int Count = 17;
        string Strand(int i, double from = -1.05, double to = 1.05)
        {
            // Every stroke bends the same way, so that a band can lie across all of them.
            var x = -r * 1.05 + 2.1 * r * (i + 0.5) / Count;
            return $"M{N(x + Bend(from))} {N(r * from)}Q{N(x + 2 * Bend((from + to) / 2) - (Bend(from) + Bend(to)) / 2)} {N(r * (from + to) / 2)} {N(x + Bend(to))} {N(r * to)}";
        }
        double Bend(double at) => r * 0.16 * (1 - at * at);
        void Strands(Func<int, bool> which, string color, double width, double opacity)
        {
            var d = string.Concat(Enumerable.Range(0, Count).Where(which).Select(i => Strand(i)));
            if (d.Length > 0) pen.Line(d, color, width, opacity);
        }
        var second = paint.Second ?? light;
        var phase = vary.Next() < 0.5 ? 0 : 1;
        if (paint.Mark == Mark.TwoColor)
        {
            pen.Fill($"M{N(-r)} {N(-r * 0.75)}q{N(r * 0.5)} {N(-r * 0.2)} {N(r * 0.72)} {N(r * 0.2)}q{N(r * 0.1)} {N(r * 0.5)} {N(-r * 0.12)} {N(r * 0.72)}q{N(-r * 0.36)} {N(-r * 0.1)} {N(-r * 0.6)} {N(r * 0.02)}z", second);
            pen.Fill($"M{N(r * 0.12)} {N(-r * 0.2)}q{N(r * 0.4)} {N(-r * 0.1)} {N(r * 0.9)} {N(r * 0.02)}v{N(r * 0.56)}q{N(-r * 0.4)} {N(r * 0.2)} {N(-r * 0.76)} {N(r * 0.02)}q{N(-r * 0.24)} {N(-r * 0.24)} {N(-r * 0.14)} {N(-r * 0.6)}z", second);
            pen.Line(Strand(4, 0.35, 1) + Strand(5, 0.5, 1) + Strand(11, -1, -0.45) + Strand(12, -1, -0.6), second, 2);
        }
        if (paint.Mark == Mark.Rings)
            foreach (var at in (ReadOnlySpan<double>)[-0.62, 0.06, 0.74])
                pen.Line($"M{N(-r * 1.1)} {N(r * at - r * 0.1)}Q0 {N(r * at + r * 0.14)} {N(r * 1.1)} {N(r * at - r * 0.1)}", second, r * 0.34);
        Strands(i => i % 4 == phase, dark, 1.6, 0.75);
        Strands(i => i % 4 == phase + 2, paint.Mark is Mark.Rings or Mark.TwoColor ? Mix(light, second, 0.4) : light, 1.2, paint.Mark is Mark.Rings or Mark.TwoColor ? 0.4 : 0.8);
        if (paint.Mark == Mark.Temples)
        {
            Strands(i => i is 0 or 1 or 2 or 13 or 14 or 15, second, 2, 0.95);
            Strands(i => i is 5 or 8 or 11, second, 1, 0.9);
        }
        if (paint.Mark == Mark.Brindle)
        {
            var d = new StringBuilder();
            for (var i = 0; i < Count; i++)
            {
                var from = -1.05 + vary.Next() * 0.5;
                d.Append(Strand(i, from, from + 0.4 + vary.Next() * 0.5));
                if (i % 2 == 0) d.Append(Strand(i, 0.35 + vary.Next() * 0.2, 1.05));
            }
            pen.Line(d.ToString(), second, 1.7, 0.95);
        }
        if (paint.Mark == Mark.Sheen)
            foreach (var (i, from, to) in (ReadOnlySpan<(int, double, double)>)[(3, -0.5, 0), (4, -0.62, 0.1), (5, -0.66, 0.05), (6, -0.7, 0.14), (7, -0.68, 0.02), (8, -0.7, 0.12), (9, -0.66, 0.04), (10, -0.6, 0.1), (11, -0.56, 0)])
                pen.Line(Strand(i, from, to), second, 1.7, 0.6);
    }

    // ───────────────────────── Colors, numbers and the pen ─────────────────────────

    /// <summary>
    /// A darker and a lighter tone of a color, for the threads of its cloth and the strokes of its
    /// paint. A dark color moves further towards the light and a light one further towards the dark,
    /// since the other way there is no room left to show anything.
    /// </summary>
    private static (string Dark, string Light) Tones(string hex)
    {
        var l = Lightness(hex);
        return (Mix(hex, Deep, 0.24 + 0.2 * (1 - l)), Mix(hex, Warm, 0.2 + 0.4 * l));
    }

    private static (double R, double G, double B) Parts(string hex)
    {
        var value = int.Parse(hex.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return (value >> 16, value >> 8 & 255, value & 255);
    }

    private static string Mix(string from, string to, double share)
    {
        var (a, b) = (Parts(from), Parts(to));
        int Between(double x, double y) => (int)Math.Round(x + (y - x) * share);
        return $"#{Between(a.R, b.R):x2}{Between(a.G, b.G):x2}{Between(a.B, b.B):x2}";
    }

    private static double Lightness(string hex)
    {
        var (r, g, b) = Parts(hex);
        return (0.299 * r + 0.587 * g + 0.114 * b) / 255;
    }

    private static double Distance(string one, string other)
    {
        var (a, b) = (Parts(one), Parts(other));
        return Math.Abs(a.R - b.R) + Math.Abs(a.G - b.G) + Math.Abs(a.B - b.B);
    }

    private static string N(double value) => Math.Round(value, 1).ToString(CultureInfo.InvariantCulture);
    private static string N2(double value) => Math.Round(value, 2).ToString(CultureInfo.InvariantCulture);

    /// <summary>Writes the elements of a drawing.</summary>
    private sealed class Pen
    {
        private readonly StringBuilder _out = new();

        public void Path(string d, string fill, string stroke, double width) =>
            _out.Append($"<path d=\"{d}\" fill=\"{fill}\" stroke=\"{stroke}\" stroke-width=\"{N(width)}\"/>");
        public void Fill(string d, string fill) => _out.Append($"<path d=\"{d}\" fill=\"{fill}\"/>");
        public void Line(string d, string stroke, double width, double opacity = 1) =>
            _out.Append($"<path d=\"{d}\" fill=\"none\" stroke=\"{stroke}\" stroke-width=\"{N(width)}\"{(opacity < 1 ? $" opacity=\"{N2(opacity)}\"" : "")}/>");

        /// <summary>A word under what it names, in the ink of the page.</summary>
        public void Word(double x, string text) =>
            _out.Append($"<text x=\"{N(x)}\" y=\"{N(WordLine)}\" text-anchor=\"middle\" font-size=\"12\" fill=\"var(--ink, #2a241c)\">{SecurityElement.Escape(text)}</text>");
        public void Raw(string element) => _out.Append(element);
        public void Open(string transform) => _out.Append($"<g transform=\"{transform}\">");
        public void Close() => _out.Append("</g>");
        public override string ToString() => _out.ToString();
    }

    /// <summary>The numbers a dab varies by, from 0 to 1: the same for the same color.</summary>
    private sealed class Vary
    {
        private uint _state = 2166136261u;

        public Vary(string of)
        {
            foreach (var letter in of) _state = unchecked((_state ^ letter) * 16777619u);
            _state |= 1u;
        }

        public double Next()
        {
            _state ^= _state << 13;
            _state ^= _state >> 17;
            _state ^= _state << 5;
            return _state / 4294967296.0;
        }
    }
}
