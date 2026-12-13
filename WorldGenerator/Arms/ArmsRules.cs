using model;
using WorldGenerator.Basics;
using WorldGenerator.Factions;

namespace WorldGenerator.Arms;

/// <summary>A land hamlet as the coat of arms reads it: its kinds in their final form, and whether it lies in the county of the seat.</summary>
public sealed record ArmsHamlet(IReadOnlyList<Fauna> Fauna, IReadOnlyList<Flora> Flora, bool SeatCounty);

/// <summary>What the coat of arms of a kingdom is made from (society-generation.md section 4.11).</summary>
/// <param name="Ruling">The ruling faction: its colors, its lead race, its type, its form and its vocations.</param>
/// <param name="Land">The land hamlets of the kingdom.</param>
/// <param name="Belief">The aspect of the belief the ruling faction holds; null when it holds none.</param>
/// <param name="Wonder">The type of the wonder of the kingdom; null without one.</param>
/// <param name="Water">The seat lies on a coast, a harbour, a river mouth or a great river.</param>
/// <param name="Height">A large share of the land hamlets lies in counties of hills or mountains.</param>
public sealed record ArmsInput(
    Faction Ruling, IReadOnlyList<ArmsHamlet> Land, Aspect? Belief, WonderType? Wonder, bool Water, bool Height);

/// <summary>
/// The coat of arms of a kingdom (society-generation.md section 4.11): the field in the main
/// color of the ruling faction, the figure in its secondary color, the figure mostly from the
/// kinds and the figures its lead race holds dear and the kinds of its land, and a band the land leans. It
/// reads its own kingdom only.
/// </summary>
public sealed class ArmsRules
{
    /// <summary>Hash purpose of the draws for the coat of arms of a kingdom.</summary>
    public const uint ArmsPurpose = 0x5001;

    private enum Layout { OneFigure, BandAndFigures, ThreeFigures, PartedOneFigure, BandAlone, PartedAlone }

    private static readonly Ordinary[] WaterBands = [Ordinary.Fess, Ordinary.Bend, Ordinary.Base];
    private static readonly FactionForm[] WalledForms =
        [FactionForm.Hold, FactionForm.MerchantRepublic, FactionForm.FreeCity, FactionForm.CharteredTown];

    private readonly ArmsParameters _p;
    private readonly FactionParameters _colorParameters;
    private readonly uint _seed;
    /// <summary>The colors with a lightness, in the order of <see cref="Color.All"/>.</summary>
    private readonly (Color Color, double Lightness)[] _colors;

    /// <param name="seed">The seed of the foundation: it gives the draws.</param>
    public ArmsRules(ParameterSet parameters, uint seed = 0)
    {
        _p = parameters.Planning.Arms;
        _colorParameters = parameters.Planning.Factions;
        _seed = seed;
        _colors = Color.All
            .Select(c => (Color: c, Known: FactionRules.TryLightness(c.Hex, out var lightness), Lightness: lightness))
            .Where(c => c.Known)
            .Select(c => (c.Color, c.Lightness))
            .ToArray();
    }

    /// <summary>A candidate for the figure of a coat, with its weight and what gave it.</summary>
    public sealed record Candidate(ArmsCharge Charge, double Weight, ArmsSource Source);

    /// <summary>
    /// The candidates for the figure, in the order they are walked: the fauna, the flora, the
    /// tools, the symbol of the belief, the figures, the wonder. Only those with a weight.
    /// </summary>
    public IReadOnlyList<Candidate> Pool(ArmsInput input)
    {
        var ruling = input.Ruling;
        var race = ruling.LeadRace;
        var pool = new List<Candidate>();

        // The share of the land hamlets that hold a kind; a hamlet of the county of the seat counts more.
        var faunaShare = new double[Fauna.All.Count];
        var floraShare = new double[Flora.All.Count];
        var seatFactor = Math.Max(1, _p.SeatCountyFactor);
        var total = 0.0;
        foreach (var hamlet in input.Land)
        {
            var w = hamlet.SeatCounty ? seatFactor : 1;
            total += w;
            foreach (var kind in hamlet.Fauna) faunaShare[kind.Index] += w;
            foreach (var kind in hamlet.Flora) floraShare[kind.Index] += w;
        }

        double Favoured(int place, bool lives, double factor) =>
            place <= 0 ? 0 : Math.Max(0, _p.FavouredWeight) * factor / place * (lives ? Math.Max(0, _p.HomeFactor) : 1);

        foreach (var kind in Fauna.All)
        {
            if (kind.Emblem == null) continue;
            var share = total > 0 ? faunaShare[kind.Index] / total : 0;
            var favoured = Favoured(IndexOf(race.FavouredFauna, kind) + 1, share > 0, 1);
            var weight = favoured + Math.Max(0, _p.LandWeight) * share * TypeWeight(kind.Type);
            if (weight > 0) pool.Add(new Candidate(ArmsCharge.Of(kind), weight, favoured > 0 ? ArmsSource.Race : ArmsSource.Land));
        }
        foreach (var kind in Flora.All)
        {
            if (kind.Emblem == null) continue;
            var share = total > 0 ? floraShare[kind.Index] / total : 0;
            var favoured = Favoured(IndexOf(race.FavouredFlora, kind) + 1, share > 0, Math.Max(0, _p.FavouredFloraFactor));
            var weight = favoured + Math.Max(0, _p.LandWeight) * share * TypeWeight(kind.Type);
            if (weight > 0) pool.Add(new Candidate(ArmsCharge.Of(kind), weight, favoured > 0 ? ArmsSource.Race : ArmsSource.Land));
        }

        // The tools of the vocations the faction gathers share one weight by their emblem weights.
        if (ruling.Vocations.Count > 0)
        {
            var tools = Tool.All.Where(t => t.EmblemWeight > 0 && t.Vocations.Any(v => ruling.Vocations.Contains(v))).ToArray();
            var sum = tools.Sum(t => t.EmblemWeight);
            foreach (var tool in tools)
            {
                var weight = Math.Max(0, _p.VocationWeight) * tool.EmblemWeight / sum;
                if (weight > 0) pool.Add(new Candidate(ArmsCharge.Of(tool), weight, ArmsSource.Vocation));
            }
        }

        if (ruling.Type == FactionType.Belief && input.Belief is { } aspect && _p.BeliefWeight > 0)
            pool.Add(new Candidate(ArmsCharge.Of(aspect), _p.BeliefWeight, ArmsSource.Belief));

        // The figures: those the lead race holds dear, and those that name the form, which share one weight alike.
        var ofForm = Figure.All.Count(f => f.Forms.Contains(ruling.Form));
        foreach (var figure in Figure.All)
        {
            var favoured = Favoured(IndexOf(race.FavouredFigures, figure) + 1, false, Math.Max(0, _p.FavouredFigureFactor));
            var weight = favoured + (figure.Forms.Contains(ruling.Form) ? Math.Max(0, _p.FormWeight) / ofForm : 0);
            if (weight > 0) pool.Add(new Candidate(ArmsCharge.Of(figure), weight, favoured > 0 ? ArmsSource.Race : ArmsSource.Form));
        }

        if (input.Wonder is { } wonder && _p.WonderWeight > 0)
            pool.Add(new Candidate(
                ArmsCharge.Of(wonder), _p.WonderWeight * WonderRarity.Uncommon.Weight / Math.Max(1, wonder.Rarity.Weight), ArmsSource.Wonder));

        return pool;
    }

    /// <summary>The coat of arms of a kingdom; null when its ruling faction has no two colors.</summary>
    public CoatOfArms? Build(GridCoord kingdom, ArmsInput input)
    {
        // One generator per kingdom, and the same six numbers in the same order whatever the coat.
        var rng = new Sfc32(Hashing.Hash4(_seed, ArmsPurpose, kingdom.I, kingdom.J));
        double uLayout = rng.Next(), uCharge = rng.Next(), uCount = rng.Next(), uBand = rng.Next(), uLine = rng.Next(), uColor = rng.Next();

        var ruling = input.Ruling;
        if (ruling.MainColor is not { } main || ruling.SecondaryColor is not { } secondary) return null;

        var pool = Pool(input);
        var third = ThirdColors(ruling.LeadRace, main, secondary);

        // 2. The layout. One without a figure when nothing can be the figure, and one without a
        // third color when the list of colors has no third.
        bool Allowed(Layout layout) =>
            (pool.Count > 0 || layout is Layout.BandAlone or Layout.PartedAlone) &&
            (third.Any || layout is Layout.OneFigure or Layout.ThreeFigures);
        double[] layoutWeights =
            [_p.OneFigureWeight, _p.BandAndFiguresWeight, _p.ThreeFiguresWeight, _p.PartedOneFigureWeight, _p.BandAloneWeight, _p.PartedAloneWeight];
        var layoutAt = Draw(layoutWeights.Length, i => Allowed((Layout)i) ? layoutWeights[i] : 0, uLayout);
        if (layoutAt < 0)
            // Neither a figure nor a third color: the field alone, in the main color.
            return new CoatOfArms(FieldDivision.Plain, main, null, null, null, null, null, null, 0, null, null);
        var layout = (Layout)layoutAt;

        // 3. The figure.
        Candidate? charge = null;
        var count = 0;
        if (layout is not (Layout.BandAlone or Layout.PartedAlone))
        {
            charge = pool[Draw(pool.Count, i => pool[i].Weight, uCharge)];
            count = layout == Layout.ThreeFigures || (layout == Layout.BandAndFigures && uCount < _p.ThreeBesideBandChance) ? 3 : 1;
        }

        // 4. The band: the land leans its kind and its line.
        Ordinary? band = null;
        OrdinaryLine? line = null;
        ArmsSource? bandSource = null;
        if (layout is Layout.BandAndFigures or Layout.BandAlone)
        {
            var walled = ruling.Form.In(WalledForms);
            band = Ordinary.All[Draw(Ordinary.All.Count, i =>
            {
                var o = Ordinary.All[i];
                return (input.Water && o.In(WaterBands) ? Math.Max(0, _p.WaterLean) : 1) * (input.Height && o == Ordinary.Chevron ? Math.Max(0, _p.HeightLean) : 1);
            }, uBand)];
            line = OrdinaryLine.All[Draw(OrdinaryLine.All.Count, i =>
            {
                var l = OrdinaryLine.All[i];
                if (l == OrdinaryLine.Straight) return Math.Max(0, _p.StraightLineWeight);
                var plain = Math.Max(0, _p.PlainLineWeight);
                if (l == OrdinaryLine.Wavy) return input.Water ? Math.Max(0, _p.WaterLean) : plain;
                if (l == OrdinaryLine.Indented) return input.Height ? Math.Max(0, _p.HeightLean) : plain;
                if (l == OrdinaryLine.Embattled) return walled ? Math.Max(0, _p.WallLean) : plain;
                return plain;
            }, uLine)];
            // A lean that took gives the source: the line first, then the kind.
            bandSource =
                line == OrdinaryLine.Wavy && input.Water ? ArmsSource.Water
                : line == OrdinaryLine.Indented && input.Height ? ArmsSource.Height
                : line == OrdinaryLine.Embattled && walled ? ArmsSource.Form
                : band == Ordinary.Chevron && input.Height ? ArmsSource.Height
                : band.In(WaterBands) && input.Water ? ArmsSource.Water
                : null;
        }

        // 5. The colors: the field is the main color and the figure the secondary color. A band
        // lies on the field and stands out against it; the second half of a parted field lies
        // under the figure and stands out against the figure.
        var division = FieldDivision.Plain;
        Color? secondField = null, bandColor = null;
        if (band != null) bandColor = third.Draw(main, uColor);
        if (layout is Layout.PartedOneFigure or Layout.PartedAlone)
        {
            // The divisions weigh alike; the number of the band is free in these layouts.
            var parted = FieldDivision.All.Where(d => d.Parted).ToArray();
            division = parted[Math.Min(parted.Length - 1, (int)(uBand * parted.Length))];
            secondField = layout == Layout.PartedAlone ? secondary : third.Draw(secondary, uColor, main);
        }

        return new CoatOfArms(
            division, main, secondField, band, line, bandColor, bandSource,
            charge?.Charge, count, charge == null ? null : secondary, charge?.Source);
    }

    private double TypeWeight(FaunaType type) => Math.Max(0,
        type == FaunaType.Critter ? _p.CritterWeight
        : type == FaunaType.Beast ? _p.BeastWeight
        : type == FaunaType.Monster ? _p.MonsterWeight
        : _p.AnimalWeight);

    private double TypeWeight(FloraType type) => Math.Max(0,
        type == FloraType.Tree ? _p.TreeWeight
        : type == FloraType.Flower ? _p.FlowerWeight
        : type == FloraType.Arcane ? _p.ArcaneWeight
        : _p.OtherFloraWeight);

    private static int IndexOf<T>(IReadOnlyList<T> list, T value) where T : class
    {
        for (var i = 0; i < list.Count; i++)
            if (ReferenceEquals(list[i], value)) return i;
        return -1;
    }

    /// <summary>
    /// One of <paramref name="count"/> by weight, walked in order: the first where the running
    /// sum passes <paramref name="u"/> times the total. −1 when none has a weight.
    /// </summary>
    private static int Draw(int count, Func<int, double> weight, double u)
    {
        var total = 0.0;
        for (var i = 0; i < count; i++) total += Math.Max(0, weight(i));
        if (!(total > 0)) return -1;
        var target = u * total;
        var sum = 0.0;
        var last = -1;
        for (var i = 0; i < count; i++)
        {
            var w = Math.Max(0, weight(i));
            if (!(w > 0)) continue;
            sum += w;
            last = i;
            if (sum > target) return i;
        }
        return last;
    }

    /// <summary>How far two colors are apart, 0 to 1: the distance of their red, green and blue over the longest there is.</summary>
    internal static double Distance(Color a, Color b)
    {
        static (int R, int G, int B) Rgb(Color c) =>
            c.Hex.Length == 7 && int.TryParse(c.Hex.AsSpan(1), System.Globalization.NumberStyles.AllowHexSpecifier, System.Globalization.CultureInfo.InvariantCulture, out var v)
                ? ((v >> 16) & 0xff, (v >> 8) & 0xff, v & 0xff) : (0, 0, 0);
        var (x, y) = (Rgb(a), Rgb(b));
        double dr = x.R - y.R, dg = x.G - y.G, db = x.B - y.B;
        return Math.Sqrt(dr * dr + dg * dg + db * db) / (255 * Math.Sqrt(3));
    }

    /// <summary>The colors a coat can take beside the two of its bearer, by the weights of the factions (section 4.9).</summary>
    private Third ThirdColors(Race leadRace, Color main, Color secondary) => new(this, leadRace, main, secondary);

    private sealed class Third(ArmsRules rules, Race leadRace, Color main, Color secondary)
    {
        private readonly int[] _others = Enumerable.Range(0, rules._colors.Length)
            .Where(c => rules._colors[c].Color != main && rules._colors[c].Color != secondary).ToArray();

        public bool Any => _others.Length > 0;

        /// <summary>A third color that stands out against <paramref name="against"/>; any third color when none does.</summary>
        public Color Draw(Color against, double u, Color? apartFrom = null)
        {
            var colors = rules._colors;
            var p = rules._colorParameters;
            var at = Array.FindIndex(colors, c => c.Color == against);
            var lightness = at < 0 ? 0.5 : colors[at].Lightness;
            var standing = _others.Where(c => Math.Abs(colors[c].Lightness - lightness) >= p.ColorContrast).ToArray();
            var allowed = standing.Length > 0 ? standing : _others;
            // The second half of a parted field must also be told from the first: not yellow beside saffron.
            if (apartFrom != null)
            {
                var apart = allowed.Where(c => Distance(colors[c].Color, apartFrom) >= rules._p.FieldColorDistance).ToArray();
                if (apart.Length > 0) allowed = apart;
            }
            double Weight(int i)
            {
                var place = IndexOf(leadRace.FavouriteColors, colors[allowed[i]].Color) + 1;
                return place > 0 ? Math.Max(0, p.FavouriteColorWeight) / place : Math.Max(0, p.OtherColorWeight);
            }
            var drawn = ArmsRules.Draw(allowed.Length, Weight, u);
            // When no color that is allowed has a weight, they weigh alike.
            if (drawn < 0) drawn = Math.Min(allowed.Length - 1, (int)(u * allowed.Length));
            return colors[allowed[drawn]].Color;
        }
    }
}
