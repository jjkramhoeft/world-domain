using System.Diagnostics;
using System.Text;
using model;
using WorldGenerator.Resources;
using Xunit.Abstractions;

namespace WorldGenerator.Tests;

/// <summary>
/// How the Prosperity field moves the resources of a hamlet (map-generation.md section 14.1):
/// the boost of a resource by its trade value, and the bend of an amount. Without a world.
/// </summary>
public class ProsperityTests
{
    private static readonly ResourceParameters Defaults = ParameterSet.Default.Detail.Resources;

    [Fact]
    public void The_trade_values_are_those_of_the_wealth_summary()
    {
        var expected = new Dictionary<Resource, double>
        {
            [Resource.Gold] = 1, [Resource.Tin] = 0.9, [Resource.SilverAndLead] = 0.9, [Resource.ArcaneMaterials] = 0.9,
            [Resource.GemsAndPearls] = 0.8, [Resource.Salt] = 0.7, [Resource.Spices] = 0.7, [Resource.CopperOre] = 0.6,
            [Resource.IronOre] = 0.5, [Resource.Reagents] = 0.5, [Resource.Crystal] = 0.4, [Resource.StimulantsAndSugar] = 0.4,
            [Resource.FursAndIvory] = 0.35, [Resource.Dyes] = 0.3, [Resource.HorsesAndPackAnimals] = 0.2,
            [Resource.Orchard] = 0.1, [Resource.Fibre] = 0.1,
        };
        foreach (var r in Resource.All)
        {
            Assert.Equal(expected.GetValueOrDefault(r), r.TradeValue);
            Assert.InRange(r.TradeValue, 0, 1);
        }
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(0.2)]
    [InlineData(0.5)]
    [InlineData(0.8)]
    [InlineData(1.0)]
    public void A_bend_keeps_nothing_and_everything_and_the_order_of_the_amounts(double prosperity)
    {
        foreach (var strength in new[] { 0.25, 0.5, 1, 2 })
        {
            Assert.Equal(0, ResourceRules.Bend(0, strength, prosperity));
            Assert.Equal(1, ResourceRules.Bend(1, strength, prosperity), 12);
            var last = 0.0;
            for (var a = 0.05; a < 1; a += 0.05)
            {
                var bent = ResourceRules.Bend(a, strength, prosperity);
                Assert.InRange(bent, 0, 1);
                Assert.True(bent > last, "a larger amount stays larger");
                if (prosperity > 0.5) Assert.True(bent > a, "rich land has more");
                if (prosperity < 0.5) Assert.True(bent < a, "poor land has less");
                if (prosperity == 0.5) Assert.Equal(a, bent, 12);
                last = bent;
            }
        }
    }

    [Fact]
    public void A_strength_of_nothing_leaves_an_amount_as_it_is()
    {
        for (var a = 0.0; a <= 1; a += 0.125)
            foreach (var p in new[] { 0.0, 0.3, 1.0 })
                Assert.Equal(a, ResourceRules.Bend(a, 0, p));
    }

    [Fact]
    public void A_bend_is_the_yield_of_the_rule()
    {
        // A half at a strength of a half: 0.41 at the lowest Prosperity and 0.59 at the highest.
        Assert.Equal(0.4142, ResourceRules.Bend(0.5, 0.5, 0), 4);
        Assert.Equal(0.5858, ResourceRules.Bend(0.5, 0.5, 1), 4);
        Assert.Equal(1.0 / 3, ResourceRules.Bend(0.5, 1, 0), 9);
        Assert.Equal(2.0 / 3, ResourceRules.Bend(0.5, 1, 1), 9);
    }

    [Fact]
    public void The_resources_that_took_the_boost_keep_it()
    {
        Resource[] kept =
        [
            Resource.SilverAndLead, Resource.Gold, Resource.GemsAndPearls, Resource.FursAndIvory, Resource.Dyes,
            Resource.Spices, Resource.StimulantsAndSugar,
        ];
        foreach (var r in Resource.All)
            Assert.Equal(kept.Contains(r), ResourceRules.KeepsFullBoost(r));
        foreach (var parameters in new[] { Defaults, new ResourceParameters(), new ResourceParameters { PresenceBase = 3, PresenceSpan = 1 } })
            foreach (var r in kept)
                foreach (var p in new[] { 0.0, 0.25, 0.5, 0.75, 1.0 })
                    Assert.Equal(4 * p * p, ResourceRules.Boost(r, p, parameters));
    }

    [Fact]
    public void The_arcane_materials_follow_no_prosperity()
    {
        foreach (var p in new[] { 0.0, 0.25, 0.5, 1.0 })
            Assert.Equal(1, ResourceRules.Boost(Resource.ArcaneMaterials, p, Defaults));
        Assert.Equal(0, ResourceRules.Strength(Resource.ArcaneMaterials, Defaults));
    }

    [Fact]
    public void A_boost_rises_with_the_trade_value()
    {
        var others = Resource.All.Where(r => !ResourceRules.KeepsFullBoost(r) && r != Resource.ArcaneMaterials).ToList();
        foreach (var r in others)
        {
            Assert.Equal(1, ResourceRules.Boost(r, 0.5, Defaults), 12);
            var exponent = Defaults.PresenceBase + Defaults.PresenceSpan * r.TradeValue;
            Assert.Equal(Math.Pow(1.5, exponent), ResourceRules.Boost(r, 0.75, Defaults), 9);
            Assert.Equal(Math.Pow(0.5, exponent), ResourceRules.Boost(r, 0.25, Defaults), 9);
        }
        foreach (var a in others)
            foreach (var b in others.Where(b => b.TradeValue > a.TradeValue))
            {
                Assert.True(ResourceRules.Boost(b, 0.8, Defaults) > ResourceRules.Boost(a, 0.8, Defaults));
                Assert.True(ResourceRules.Boost(b, 0.2, Defaults) < ResourceRules.Boost(a, 0.2, Defaults));
            }
    }

    [Fact]
    public void Neutral_parameters_boost_only_what_was_boosted_and_bend_nothing()
    {
        var neutral = ProsperityMeasures.Neutral(ParameterSet.Default).Detail.Resources;
        foreach (var r in Resource.All)
        {
            Assert.Equal(0, ResourceRules.Strength(r, neutral));
            if (!ResourceRules.KeepsFullBoost(r))
                foreach (var p in new[] { 0.0, 0.3, 0.9 })
                    Assert.Equal(1, ResourceRules.Boost(r, p, neutral));
        }
    }

    [Fact]
    public void Food_is_bent_by_the_food_strength_and_the_others_by_their_trade_value()
    {
        foreach (var r in Resource.All)
        {
            var expected = r == Resource.ArcaneMaterials ? 0
                : r.Group == ResourceGroup.Food ? Defaults.FoodStrength
                : Defaults.AmountBase + Defaults.AmountSpan * r.TradeValue;
            Assert.Equal(expected, ResourceRules.Strength(r, Defaults));
        }
    }

    [Theory]
    [InlineData(0, 0, "05D9EB1020BFDB1BA4A2423BA2E21E1A193C8701A3B9BB3BC85FC44EC39B5992", "58F342ABB8658AC8EEA22F5A4EF5FC76185B752645379E2A28B2E5FCCACABEEF")]
    [InlineData(-2, 3, "7D846A767F6FA1A0C4918FE4B8E4B5E7F53F7F26CF95CE983937CAB815D695E1", "B1ADF860ED2C9E14AA13614C37114A196BF7A55FA77BEEEACA60D8B1DE889975")]
    public void The_neutral_parameters_give_the_world_of_before(int i, int j, string map, string plan)
    {
        // The reference hashes of the default seed as they stood until 2026-12-17.
        var world = World.Create(Seed.DefaultText, ProsperityMeasures.Neutral(ParameterSet.Default));

        Assert.Equal(map, KingdomDigest.Hash(world, new KingdomId(i, j)));
        Assert.Equal(plan, PlanDigest.Hash(world, new KingdomId(i, j)));
    }

    [Fact]
    public void A_fifth_of_the_map_lies_in_each_band_of_the_prosperity()
    {
        var points = ParameterSet.Default.Fields.Prosperity.Distribution;
        Assert.Equal([(0.2, 20.0), (0.4, 40.0), (0.6, 60.0), (0.8, 80.0)], points.Select(p => (p.Share, p.Value)));
    }
}

/// <summary>
/// The measurements of docs/plans/prosperity-and-resources.md, "To measure". They run only where
/// PROSPERITY_MEASURE names a world: "today" (the bell and the boost of before the plan), "flat"
/// (the flat field alone) or "rule" (the flat field with the rule, as the defaults have it). They
/// write what they find to the file PROSPERITY_MEASURE_OUT names where it is set:
/// <c>dotnet test WorldGenerator.Tests -c Release --filter ProsperityMeasures --logger "console;verbosity=detailed"</c>.
/// </summary>
public sealed class ProsperityMeasures(ITestOutputHelper output)
{
    /// <summary>
    /// The Parameter Set of before the plan: the bell of the field, the boost of the seven, no
    /// bend, and the ranges that were set on that world.
    /// </summary>
    public static ParameterSet Neutral(ParameterSet p) => p with
    {
        Detail = p.Detail with { Resources = new ResourceParameters { PresenceBase = 0, PresenceSpan = 0, FoodStrength = 0, AmountBase = 0, AmountSpan = 0 } },
        Fields = p.Fields with { Prosperity = p.Fields.Prosperity with { Distribution = [] } },
        Housing = p.Housing with { ProsperityLeanRange = new(0.25, 0.75) },
        Planning = p.Planning with
        {
            Factions = p.Planning.Factions with
            {
                Indices = p.Planning.Factions.Indices with
                {
                    Prosperity = new(0.33, 0.69), Ore = new(0.03, 0.18), Precious = new(0, 0.06),
                    Persons = new(800, 3000), UnevenProsperity = new(0.1, 0.5),
                },
            },
        },
    };

    /// <summary>The flat field alone, with the resources and the ranges of before the plan.</summary>
    public static ParameterSet Flat(ParameterSet p) => Neutral(p) with
    {
        Fields = p.Fields with { Prosperity = p.Fields.Prosperity with { Distribution = FlatField } },
    };

    /// <summary>The flat field with the first values of the plan, and the ranges of before it.</summary>
    public static ParameterSet Rule(ParameterSet p) => Flat(p) with
    {
        Detail = p.Detail with { Resources = new ResourceParameters { PresenceBase = 0.5, PresenceSpan = 1.5, FoodStrength = 0.5, AmountBase = 0.25, AmountSpan = 0.5 } },
    };

    public static readonly IReadOnlyList<FieldShare> FlatField = [new(0.2, 20), new(0.4, 40), new(0.6, 60), new(0.8, 80)];

    [Fact]
    public void The_land_of_196_kingdoms()
    {
        var which = Environment.GetEnvironmentVariable("PROSPERITY_MEASURE");
        Func<ParameterSet, ParameterSet>? make = which switch
        {
            "today" => Neutral,
            "flat" => Flat,
            "rule" => Rule,
            "default" => p => p,
            _ => null,
        };
        if (make is null) return;
        var reach = int.TryParse(Environment.GetEnvironmentVariable("PROSPERITY_MEASURE_REACH"), out var n) ? n : 3;

        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        var clock = Stopwatch.StartNew();
        var o = new StringBuilder();
        void W(string line = "") => o.AppendLine(line);
        static string Pct(double part, double whole) => whole > 0 ? $"{100 * part / whole:0.0} %" : "-";
        static double At(List<double> sorted, double q) => sorted.Count == 0 ? double.NaN : sorted[(int)Math.Min(sorted.Count - 1, q * sorted.Count)];
        static string Three(IEnumerable<double> values, string format = "0.000")
        {
            var sorted = values.OrderBy(v => v).ToList();
            return $"{At(sorted, 0.1).ToString(format)} / {At(sorted, 0.5).ToString(format)} / {At(sorted, 0.9).ToString(format)}  (n {sorted.Count})";
        }

        // Every land hamlet: its Prosperity, its amounts, its summaries.
        var hamlets = new List<(double Prosperity, double[] Amounts, double Food, double Wealth, double Supply)>();
        var bands = new int[5];
        var elderwood = 0;
        // Every kingdom.
        var persons = new List<double>();
        var scoreSums = new List<double>();
        var onShowPerKingdom = new List<double>();
        var onShowScores = new List<double>();
        var classes = new Dictionary<string, int[]> { ["City"] = new int[3], ["Town"] = new int[3], ["Village"] = new int[3] };
        var settlementsByKind = new Dictionary<string, List<double>> { ["City"] = [], ["Town"] = [], ["Village"] = [] };
        var raw = new Dictionary<string, List<double>>();
        void Raw(string name, double value) { if (!raw.TryGetValue(name, out var l)) raw[name] = l = []; l.Add(value); }
        var indices = new Dictionary<string, List<double>>();
        void Index(string name, double value) { if (!indices.TryGetValue(name, out var l)) indices[name] = l = []; l.Add(value); }
        var placeProsperity = new List<double>();
        var ruling = new Dictionary<string, int>();
        int wonders = 0, wondersByProsperity = 0, kingdoms = 0;
        // Households and persons.
        var wealth = new int[5];
        long servants = 0, households = 0, people = 0;
        var held = new int[Vocation.All.Count];
        long grown = 0, foodPressing = 0;
        double foodSatisfaction = 0, stress = 0;

        foreach (var seed in new[] { "cellgen", "atlas", "ember", "tide" })
        {
            var world = World.Create(seed, make(ParameterSet.Default));
            for (var i = -reach; i <= reach; i++)
                for (var j = -reach; j <= reach; j++)
                {
                    var id = new KingdomId(i, j);
                    var kingdom = world.Advance(id, KingdomStage.Peopled);
                    var plan = world.PlanOf(id);
                    kingdoms++;

                    foreach (var h in kingdom.Hamlets.Where(h => !h.IsOcean))
                    {
                        var p = world.Fields.Sample01(FieldKind.Prosperity, h.Site);
                        var value = world.Parameters.Fields.Prosperity.Min + p * (world.Parameters.Fields.Prosperity.Max - world.Parameters.Fields.Prosperity.Min);
                        bands[value < 20 ? 0 : value < 40 ? 1 : value < 60 ? 2 : value < 80 ? 3 : 4]++;
                        var res = h.Resources;
                        hamlets.Add((p, res.Amounts.Select(a => a.Amount).ToArray(), res.Food, res.Wealth,
                            Math.Clamp(res.Food + 0.2 * res.AmountOf(Resource.Fish), 0, 1)));
                        if (res[Resource.ArcaneMaterials] is { IsListed: true, Variant: "elderwood" }) elderwood++;
                    }

                    persons.Add(kingdom.Population?.Total ?? 0);
                    var cityTown = kingdom.Prospects.Where(p => !p.ForVillage).ToList();
                    scoreSums.Add(cityTown.Sum(p => p.Score));
                    var shown = kingdom.Prospects.Where(p => p.OnShow).ToList();
                    onShowPerKingdom.Add(shown.Count(p => !p.ForVillage));
                    foreach (var p in shown)
                    {
                        classes[p.ForCity ? "City" : p.ForTown ? "Town" : "Village"][p.Class.Index]++;
                        if (!p.ForVillage) onShowScores.Add(p.Score);
                    }
                    settlementsByKind["City"].Add(kingdom.Settlements.Count(s => s.IsCity));
                    settlementsByKind["Town"].Add(kingdom.Settlements.Count(s => s.IsTown));
                    settlementsByKind["Village"].Add(kingdom.Settlements.Count(s => s.IsVillage));

                    if (plan.Factions.Reading is { } r)
                    {
                        Raw("mean Grain", r.MeanOf(Resource.Grain));
                        Raw("mean Livestock", r.MeanOf(Resource.Livestock));
                        Raw("mean Horses & pack animals", r.MeanOf(Resource.HorsesAndPackAnimals));
                        Raw("listed ore (7 resources)", new[] { Resource.IronOre, Resource.CopperOre, Resource.Tin, Resource.SilverAndLead, Resource.Gold, Resource.GemsAndPearls, Resource.Salt }.Sum(r.ListedOf));
                        Raw("listed precious (3 resources)", new[] { Resource.SilverAndLead, Resource.Gold, Resource.GemsAndPearls }.Sum(r.ListedOf));
                        Raw("persons", r.Persons);
                        Raw("best Trade factor on show", r.BestTradeFactor);
                        Raw("harbours", r.Harbours);
                        if (kingdom.Prospects.Count > 0) Raw("mean Prosperity of all Prospects", kingdom.Prospects.Average(p => p.Factors.Prosperity));
                        Raw("Rich Prospects on show", shown.Count(p => p.Class == ProspectClass.Rich));
                        Raw("Prospects on show (all kinds)", shown.Count);
                        if (shown.Count > 0) Raw("Poor share on show", shown.Count(p => p.Class == ProspectClass.Poor) / (double)shown.Count);
                        if (shown.Count > 1) Raw("highest - lowest Prosperity on show", shown.Max(p => p.Factors.Prosperity) - shown.Min(p => p.Factors.Prosperity));
                        Index("grain", r.Grain); Index("herd", r.Herd); Index("trade", r.Trade); Index("wealth", r.Wealth);
                        Index("urban", r.Urban); Index("ore", r.Ore); Index("precious", r.Precious); Index("people", r.People);
                        Index("small", r.Small); Index("poor", r.Poor); Index("uneven", r.Uneven);
                    }
                    if (kingdom.Ruling is { } ruler) ruling[ruler.Type.Name] = ruling.GetValueOrDefault(ruler.Type.Name) + 1;
                    if (kingdom.Wonder is { } wonder)
                    {
                        wonders++;
                        if (wonder.Type.Site.ProsperityBelow != null || wonder.Type.Site.ProsperityAbove != null) wondersByProsperity++;
                    }

                    var prospectOf = kingdom.Prospects.ToDictionary(p => p.Hamlet);
                    foreach (var s in kingdom.Settlements)
                        if (prospectOf.TryGetValue(s.Hamlet, out var prospect)) placeProsperity.Add(prospect.Factors.Prosperity);

                    foreach (var h in kingdom.Households)
                    {
                        households++;
                        servants += h.ServantCount;
                        if (h.Faction == null) wealth[h.Wealth.Value]++;
                        foreach (var p in h.Persons)
                        {
                            people++;
                            if (p.Vocation is { } v) held[v.Index]++;
                        }
                    }

                    // The needs of every fifth kingdom.
                    if (kingdoms % 5 == 0)
                        foreach (var s in kingdom.Settlements)
                        {
                            var place = world.NeedRules.PlaceOf(kingdom, s);
                            foreach (var h in kingdom.Households.Where(h => h.Settlement == s.Id))
                                foreach (var p in h.Persons.Where(p => p.HumanAge >= 18))
                                {
                                    var needs = world.NeedRules.NeedsOf(place, h, p);
                                    grown++;
                                    foodSatisfaction += needs.SatisfactionOf(Need.Food);
                                    if (needs.UrgencyOf(Need.Food) >= 40) foodPressing++;
                                    stress += needs.Stress;
                                }
                        }
                    world.Evict(id);
                    world.Trim();
                }
        }

        W($"World: {which}. Kingdoms {kingdoms}, land hamlets {hamlets.Count}, households {households}, persons {people}. {clock.Elapsed.TotalSeconds:0} s");
        W();
        W("The land hamlets by band of the Prosperity (below 20, 40, 60, 80, and above):");
        W("  " + string.Join(", ", bands.Select(b => Pct(b, hamlets.Count))));
        W("  Rescaled Prosperity at the site, 10th / 50th / 90th: " + Three(hamlets.Select(h => h.Prosperity)));
        W($"  Below 0.25: {Pct(hamlets.Count(h => h.Prosperity < 0.25), hamlets.Count)}, above 0.75: {Pct(hamlets.Count(h => h.Prosperity > 0.75), hamlets.Count)}, below 0.4: {Pct(hamlets.Count(h => h.Prosperity < 0.4), hamlets.Count)}");

        hamlets.Sort((a, b) => a.Prosperity.CompareTo(b.Prosperity));
        var fifth = hamlets.Count / 5;
        var parts = new[] { hamlets.Take(fifth).ToList(), hamlets.Skip(2 * fifth).Take(fifth).ToList(), hamlets.Skip(hamlets.Count - fifth).ToList() };
        W();
        W("Each resource: listed in all land hamlets; then on the poorest, the middle and the richest fifth: listed, mean amount");
        foreach (var r in Resource.All)
        {
            var line = $"  {r.Name} (value {r.TradeValue:0.##}): {Pct(hamlets.Count(h => h.Amounts[r.Index] >= 0.25), hamlets.Count)};";
            foreach (var part in parts)
                line += $"  {Pct(part.Count(h => h.Amounts[r.Index] >= 0.25), part.Count)}, {part.Average(h => h.Amounts[r.Index]):0.000};";
            W(line);
        }
        W();
        W("A hamlet on the poorest, the middle and the richest fifth: resources listed, food, wealth, food supply");
        foreach (var part in parts)
            W($"  {part.Average(h => h.Amounts.Count(a => a >= 0.25)):0.00}, {part.Average(h => h.Food):0.000}, {part.Average(h => h.Wealth):0.000}, {part.Average(h => h.Supply):0.000}");
        W($"  All: {hamlets.Average(h => h.Amounts.Count(a => a >= 0.25)):0.00}, {hamlets.Average(h => h.Food):0.000}, {hamlets.Average(h => h.Wealth):0.000}, {hamlets.Average(h => h.Supply):0.000}");
        W();
        W("An amount of a food resource above 0.9, of the land hamlets:");
        W("  " + string.Join(", ", Resource.All.Where(r => r.Group == ResourceGroup.Food).Select(r => $"{r.Name} {Pct(hamlets.Count(h => h.Amounts[r.Index] > 0.9), hamlets.Count)}")));
        W($"  Food summary at 1: {Pct(hamlets.Count(h => h.Food >= 0.999), hamlets.Count)}, food supply at 1: {Pct(hamlets.Count(h => h.Supply >= 0.999), hamlets.Count)}");
        W($"Hamlets with elderwood listed: {elderwood} ({Pct(elderwood, hamlets.Count)})");
        W();
        W("The persons of a kingdom, 10th / 50th / 90th: " + Three(persons, "0"));
        W($"  Mean {persons.Average():0}. Fewer than 300: {persons.Count(p => p < 300)}, more than 3,000: {persons.Count(p => p > 3000)}, of {persons.Count}");
        W();
        W("The Prospects for cities and towns of a kingdom: the sum of their scores, 10th / 50th / 90th: " + Three(scoreSums, "0"));
        W("  On show per kingdom (cities and towns), 10th / 50th / 90th: " + Three(onShowPerKingdom, "0") + $", mean {onShowPerKingdom.Average():0.00}");
        var sortedScores = onShowScores.OrderBy(s => s).ToList();
        W($"  The score of one on show: 10th {At(sortedScores, 0.1):0.0}, 25th {At(sortedScores, 0.25):0.0}, 50th {At(sortedScores, 0.5):0.0}, 75th {At(sortedScores, 0.75):0.0}, 90th {At(sortedScores, 0.9):0.0}");
        foreach (var (kind, c) in classes) W($"  On show for a {kind}: {c.Sum()}: Poor {Pct(c[0], c.Sum())}, Average {Pct(c[1], c.Sum())}, Rich {Pct(c[2], c.Sum())}");
        foreach (var (kind, l) in settlementsByKind) W($"  Settlements of a kingdom, {kind}: mean {l.Average():0.00}, 10th / 50th / 90th: {Three(l, "0")}");
        W();
        W("What the indices of a kingdom read, 10th / 50th / 90th:");
        foreach (var (name, l) in raw) W($"  {name}: {Three(l)}");
        W("The indices, 10th / 50th / 90th, and how many kingdoms are at 0 and at 1:");
        foreach (var (name, l) in indices) W($"  {name}: {Three(l)}; at 0 {Pct(l.Count(v => v <= 0), l.Count)}, at 1 {Pct(l.Count(v => v >= 1), l.Count)}");
        W();
        W("The Prosperity factor of the Prospect of a settlement, 10th / 50th / 90th: " + Three(placeProsperity));
        W("The ruling faction by type: " + string.Join(", ", ruling.OrderByDescending(k => k.Value).Select(k => $"{k.Key} {k.Value}")));
        W($"Kingdoms with a wonder: {wonders} of {kingdoms}; of a type that reads the Prosperity: {wondersByProsperity}");
        W();
        W("The wealth of the households of no faction: " + string.Join(", ", WealthLevel.All.Select(l => $"{l.Name} {Pct(wealth[l.Value], wealth.Sum())}")));
        W($"Servants {servants}");
        var working = held.Sum();
        W("Vocations, of the persons with one: " + string.Join(", ", new[]
        {
            Vocation.Farmer, Vocation.Herder, Vocation.Miner, Vocation.Smelter, Vocation.Smith, Vocation.Salter, Vocation.Jeweller,
            Vocation.Glassmaker, Vocation.Alchemist, Vocation.Mage, Vocation.Artificer, Vocation.Merchant,
        }.Select(v => $"{v.Name} {held[v.Index]} ({Pct(held[v.Index], working)})")));
        W($"The need Food of {grown} grown persons: mean satisfaction {(grown > 0 ? foodSatisfaction / grown : 0):0.0}, pressing for {Pct(foodPressing, grown)}; mean stress {(grown > 0 ? stress / grown : 0):0.0}");

        output.WriteLine(o.ToString());
        if (Environment.GetEnvironmentVariable("PROSPERITY_MEASURE_OUT") is { Length: > 0 } file) File.WriteAllText(file, o.ToString());
    }
}
