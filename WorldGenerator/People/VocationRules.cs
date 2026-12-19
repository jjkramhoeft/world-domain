using model;

namespace WorldGenerator.People;

/// <summary>What the households and the persons of a settlement read of it.</summary>
/// <param name="Tier">The tier of the place: Countryside for a village, Town, City or Capital.</param>
/// <param name="OnWater">The place is on water: a harbour, a river mouth or a navigable river.</param>
/// <param name="Abilities">What a wonder in the county of the place adds to the abilities of its persons, fully grown; null without one.</param>
/// <param name="Land">The land around the place and how it fits each vocation; null where it is not known: no vocation and no wealth is then moved by it.</param>
public readonly record struct HouseholdPlace(
    SettlementTier Tier, bool OnWater, IReadOnlyDictionary<Ability, int>? Abilities = null, PlaceLand? Land = null);

/// <summary>
/// The land around a settlement (society-generation.md section 7): its hamlet and the
/// neighbouring land hamlets of its kingdom, with the trade and the prosperity of its Prospect.
/// </summary>
public sealed class PlaceLand
{
    /// <summary>The mean amount of each resource over the land of the place, in the final form, by the index of the resource.</summary>
    public required IReadOnlyList<double> Amounts { get; init; }
    /// <summary>
    /// How well off the place is in each resource beside the other places of its kingdom, 0 to
    /// 1, by the index of the resource: a half where it has the mean of them, 0 in a kingdom
    /// whose places have none.
    /// </summary>
    public required IReadOnlyList<double> ResourceFits { get; init; }
    /// <summary>The Trade factor of the Prospect of the place.</summary>
    public required double Trade { get; init; }
    /// <summary>The Prosperity factor of the Prospect of the place.</summary>
    public required double Prosperity { get; init; }
    /// <summary>The fit of the land for each vocation, 0 to 1, by the index of the vocation; null for a vocation without a fit.</summary>
    public required IReadOnlyList<double?> Fits { get; init; }

    /// <summary>The fit of the land for a vocation; null for a vocation without one.</summary>
    public double? FitOf(Vocation vocation) => Fits[vocation.Index];
}

/// <summary>
/// The vocation of a person by its place and the wealth of its household
/// (society-generation.md section 7, "The vocation"), and the fit of the land around a place for
/// a vocation. The Housed stage draws the vocation of the head of every household with it,
/// because the wealth of a household reads that vocation (section 6), and the Peopled stage the
/// vocations of the others.
/// </summary>
public sealed class VocationRules
{
    /// <summary>
    /// The vocation of the head of a household of a faction that gathers no vocations, by the
    /// type of the faction: those who lead such a faction.
    /// </summary>
    private static readonly PerFactionType<Vocation> LeaderVocations =
        new(Family: Vocation.Noble, Race: Vocation.Noble, Vocation: Vocation.Merchant, Belief: Vocation.Priest,
            Magic: Vocation.Mage, Place: Vocation.Official);

    private readonly PeopleParameters _parameters;
    private readonly Vocation[] _vocations;

    public VocationRules(ParameterSet parameters)
    {
        _parameters = parameters.People;
        _vocations = [.. Vocation.All];
    }

    /// <summary>The lowest and the highest standing a wealth level fits.</summary>
    public static (int Min, int Max) StandingOf(WealthLevel wealth) =>
        wealth == WealthLevel.Destitute ? (1, 1)
        : wealth == WealthLevel.Poor ? (2, 2)
        : wealth == WealthLevel.Common ? (3, 3)
        : wealth == WealthLevel.Comfortable ? (4, 4)
        : (5, 6);

    /// <summary>Whether the standing of a vocation fits a wealth level.</summary>
    public static bool Fits(Vocation vocation, WealthLevel wealth)
    {
        var (min, max) = StandingOf(wealth);
        return vocation.Standing.Min <= max && vocation.Standing.Max >= min;
    }

    /// <summary>The tier of a settlement. A village is of the countryside.</summary>
    public static SettlementTier TierOf(Settlement settlement) =>
        settlement.Capital ? SettlementTier.Capital
        : settlement.Kind == SettlementKind.City ? SettlementTier.City
        : settlement.Kind == SettlementKind.Town ? SettlementTier.Town
        : SettlementTier.Countryside;

    /// <summary>The land around a place, with its fit for every vocation.</summary>
    /// <param name="amounts">The mean amount of each resource over the hamlet of the place and its neighbouring land hamlets of the kingdom, by the index of the resource.</param>
    /// <param name="kingdom">The mean of those amounts over the settlements of the kingdom, by the index of the resource.</param>
    /// <param name="trade">The Trade factor of the Prospect of the place.</param>
    /// <param name="prosperity">The Prosperity factor of the Prospect of the place.</param>
    public PlaceLand LandOf(IReadOnlyList<double> amounts, IReadOnlyList<double> kingdom, double trade, double prosperity)
    {
        var resourceFits = amounts.Select((amount, r) => ResourceFit(amount, kingdom[r])).ToArray();
        return new()
        {
            Amounts = amounts,
            ResourceFits = resourceFits,
            Trade = trade,
            Prosperity = prosperity,
            Fits = _vocations.Select(v => FitOf(v, resourceFits, trade)).ToArray(),
        };
    }

    /// <summary>
    /// How well off a place is in a resource beside the other places of its kingdom, 0 to 1: its
    /// amount over the mean of the places, read through the resource fit range. With the default
    /// range a place with the mean has a half and one with twice the mean or more has 1. 0 in a
    /// kingdom whose places have none of it.
    /// </summary>
    public double ResourceFit(double amount, double kingdom) =>
        kingdom > 0 && double.IsFinite(amount) ? Ramp(amount / kingdom, _parameters.ResourceFitRange) : 0;

    /// <summary>
    /// The fit of the land for a vocation, 0 to 1: the best of its main resources, or the trade
    /// of the place for a vocation that follows trade, and a share of the best of its other
    /// resources where it names any. Null for a vocation with neither a main resource nor trade.
    /// </summary>
    /// <param name="resourceFits">How well off the place is in each resource, 0 to 1, by the index of the resource.</param>
    public double? FitOf(Vocation vocation, IReadOnlyList<double> resourceFits, double trade)
    {
        if (!vocation.HasFit) return null;
        var main = vocation.ByTrade
            ? Ramp(trade, _parameters.TradeFitRange)
            : vocation.MainResources.Max(r => resourceFits[r.Index]);
        if (vocation.OtherResources.Count == 0) return main;
        var share = Math.Clamp(_parameters.OtherResourceShare, 0, 1);
        var other = vocation.OtherResources.Max(r => resourceFits[r.Index]);
        return (1 - share) * main + share * other;
    }

    /// <summary>
    /// The main resource of a vocation that the place is best off in, the first of equals: what
    /// a fortune is named by. Null for a vocation without a main resource.
    /// </summary>
    public static Resource? BestMain(Vocation vocation, IReadOnlyList<double> resourceFits)
    {
        Resource? best = null;
        foreach (var r in vocation.MainResources)
            if (best == null || resourceFits[r.Index] > resourceFits[best.Index]) best = r;
        return best;
    }

    /// <summary>
    /// The vocation of the head of a household of a faction: one the faction gathers that the sex
    /// and the human age of the head allow, by share, or else the one of those who lead a faction
    /// of its type. The tier and the water of the place do not bind it. A vocation drawn past its
    /// highest age is the one held past it (<see cref="Vocation.HeldAt"/>).
    /// </summary>
    public Vocation OfFactionHead(Faction faction, Sex sex, int humanAge, double u)
    {
        var own = faction.Vocations.Where(v => v.IsDrawnFor(sex, humanAge)).ToList();
        if (own.Count == 0) own.Add(LeaderVocations[faction.Type]);
        return (Draw(own, v => Math.Max(0, v.SharePercent), u) ?? own[0]).HeldAt(humanAge);
    }

    /// <summary>
    /// A vocation found in the place whose standing fits the wealth level and that the sex and
    /// the human age of the person allow, by its weight in the place. Where none fits, the
    /// nearest lower level that has one, then the nearest higher; null when the place has no
    /// vocation at all. A vocation drawn past its highest age is the one held past it
    /// (<see cref="Vocation.HeldAt"/>), whatever its standing: the draw is the same.
    /// </summary>
    public Vocation? Fitting(WealthLevel wealth, HouseholdPlace place, Sex sex, int humanAge, double u)
    {
        var levels = WealthLevel.All;
        var order = levels.Where(l => l.Value <= wealth.Value).OrderByDescending(l => l.Value).Concat(levels.Where(l => l.Value > wealth.Value));
        foreach (var level in order)
        {
            var found = Draw(_vocations.Where(v => Fits(v, level) && v.IsDrawnFor(sex, humanAge)).ToList(), v => WeightIn(v, place), u);
            if (found != null) return found.HeldAt(humanAge);
        }
        return null;
    }

    /// <summary>
    /// The weight of a vocation in a place: its share, less for the work of the land and the
    /// water inside a city or a town, and in full in a village; none below its lowest tier, and
    /// none away from water for a vocation on water. Where the land of the place is known, the
    /// weight of a vocation with a fit is leaned by it: less where the land does not fit the
    /// vocation, more where it does.
    /// </summary>
    public double WeightIn(Vocation vocation, HouseholdPlace place)
    {
        if (vocation.LowestTier.Index > place.Tier.Index) return 0;
        if (vocation.OnWater && !place.OnWater) return 0;
        var share = double.IsFinite(vocation.SharePercent) ? Math.Max(0, vocation.SharePercent) : 0;
        var land = vocation.Sector == VocationSector.LandAndWater;
        var factor = land && place.Tier != SettlementTier.Countryside ? Math.Max(0, _parameters.LandWorkFactor) : 1;
        if (place.Land?.FitOf(vocation) is { } fit)
        {
            var least = Math.Max(0, land ? _parameters.LandWorkLeastFit : _parameters.OtherWorkLeastFit);
            var most = Math.Max(0, land ? _parameters.LandWorkMostFit : _parameters.OtherWorkMostFit);
            factor *= least + (most - least) * fit;
        }
        return share * factor;
    }

    /// <summary>0 at the low end of the range and below, 1 at the high end and above, a straight line between.</summary>
    public static double Ramp(double value, IndexRange range) =>
        range.High > range.Low ? Math.Clamp((value - range.Low) / (range.High - range.Low), 0, 1)
        : value >= range.High ? 1 : 0;

    /// <summary>One of the candidates by weight; null when none has a weight.</summary>
    private static Vocation? Draw(IReadOnlyList<Vocation> candidates, Func<Vocation, double> weight, double u)
    {
        var total = 0.0;
        foreach (var c in candidates) total += weight(c);
        if (!(total > 0)) return null;
        var target = u * total;
        var sum = 0.0;
        Vocation? last = null;
        foreach (var c in candidates)
        {
            var w = weight(c);
            if (!(w > 0)) continue;
            sum += w;
            last = c;
            if (target < sum) return c;
        }
        return last;
    }
}
