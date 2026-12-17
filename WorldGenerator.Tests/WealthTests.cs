using System.Text;
using model;
using WorldGenerator.Households;
using WorldGenerator.People;
using WorldGenerator.Stages;
using Xunit.Abstractions;

namespace WorldGenerator.Tests;

/// <summary>
/// The wealth of a household from its place, its kingdom and the land around it, and the
/// resources of the vocations (society-generation.md sections 6 to 8).
/// </summary>
[Collection(SettledWorld.Collection)]
public class WealthTests(SettledWorld shared)
{
    private World SharedWorld => shared.World;

    private Kingdom[] Kingdoms =>
        new[] { (0, 0), (1, 0), (-2, 3) }.Select(c => SharedWorld.Advance(new KingdomId(c.Item1, c.Item2), KingdomStage.Peopled)).ToArray();

    [Fact]
    public void The_vocations_name_their_resources_as_the_table_says()
    {
        Assert.Equal(35, Vocation.All.Count(v => v.HasFit));
        Assert.Equal(30, Vocation.All.Count(v => v.MainResources.Count > 0));
        // The whole sector Trade and transport follows trade, and nothing else does.
        Assert.All(Vocation.All, v => Assert.Equal(v.Sector == VocationSector.TradeAndTransport, v.ByTrade));
        // The artist and the seer name other resources only: the land does not fit them.
        Assert.Equal(
            new[] { Vocation.Artist, Vocation.Seer },
            Vocation.All.Where(v => !v.HasFit && v.OtherResources.Count > 0));
        Assert.All(Vocation.All, v =>
        {
            Assert.Equal(v.MainResources.Count + v.OtherResources.Count, v.MainResources.Concat(v.OtherResources).Distinct().Count());
            if (v.ByTrade) Assert.Empty(v.MainResources);
        });
        // Every resource is somebody's main one but three that are grown beside others, and the
        // beasts of the carter, who follows trade.
        var main = Vocation.All.SelectMany(v => v.MainResources).ToHashSet();
        Assert.Equal(
            new[] { Resource.Spices, Resource.StimulantsAndSugar, Resource.Dyes, Resource.HorsesAndPackAnimals }.OrderBy(r => r.Index),
            Resource.All.Where(r => !main.Contains(r)).OrderBy(r => r.Index));
        Assert.Equal([Resource.Grain], Vocation.Farmer.MainResources);
        Assert.Equal([Resource.Fuel, Resource.CopperOre, Resource.Tin], Vocation.Smith.OtherResources);
    }

    [Fact]
    public void The_fit_of_the_land_is_the_best_main_resource_and_a_quarter_of_the_best_other()
    {
        var rules = new VocationRules(ParameterSet.Default);
        double[] Land(params (Resource Resource, double Amount)[] has)
        {
            var amounts = new double[Resource.All.Count];
            foreach (var (resource, amount) in has) amounts[resource.Index] = amount;
            return amounts;
        }

        // A place beside the places of its kingdom: a half with their mean, all with twice it,
        // nothing in a kingdom without the resource.
        Assert.Equal(0.5, rules.ResourceFit(0.3, 0.3), 12);
        Assert.Equal(1, rules.ResourceFit(0.6, 0.3), 12);
        Assert.Equal(1, rules.ResourceFit(0.9, 0.3), 12);
        Assert.Equal(0.25, rules.ResourceFit(0.15, 0.3), 12);
        Assert.Equal(0, rules.ResourceFit(0, 0.3));
        Assert.Equal(0, rules.ResourceFit(0, 0));
        var land = rules.LandOf(Land((Resource.Grain, 0.2), (Resource.Gold, 0.1)), Land((Resource.Grain, 0.4), (Resource.Gold, 0.01)), 0, 0.5);
        Assert.Equal(0.25, land.ResourceFits[Resource.Grain.Index], 12);
        Assert.Equal(1, land.ResourceFits[Resource.Gold.Index], 12);
        Assert.Equal(1, land.FitOf(Vocation.Jeweller)!.Value, 12);
        Assert.Null(land.FitOf(Vocation.Servant));

        // What follows takes how well off the place is in each resource, 0 to 1.
        // No resource and no trade: nothing fits.
        Assert.Null(rules.FitOf(Vocation.Servant, Land(), 1));
        Assert.Null(rules.FitOf(Vocation.Artist, Land((Resource.Stone, 1)), 1));
        // A main resource alone.
        Assert.Equal(0, rules.FitOf(Vocation.Miller, Land(), 1));
        Assert.Equal(1, rules.FitOf(Vocation.Miller, Land((Resource.Grain, 1)), 0));
        Assert.Equal(0.4, rules.FitOf(Vocation.Miller, Land((Resource.Grain, 0.4)), 0)!.Value, 12);
        // The best of several main resources.
        Assert.Equal(0.9, rules.FitOf(Vocation.Miner, Land((Resource.Tin, 0.3), (Resource.Gold, 0.9)), 0));
        // The other resources give a quarter.
        Assert.Equal(0.75, rules.FitOf(Vocation.Smith, Land((Resource.IronOre, 1)), 0)!.Value, 12);
        Assert.Equal(0.25, rules.FitOf(Vocation.Smith, Land((Resource.Fuel, 1)), 0)!.Value, 12);
        Assert.Equal(1, rules.FitOf(Vocation.Smith, Land((Resource.IronOre, 1), (Resource.Tin, 1)), 0)!.Value, 12);
        // Trade stands where a main resource would.
        Assert.Equal(0, rules.FitOf(Vocation.Merchant, Land((Resource.Gold, 1)), 0.5));
        Assert.Equal(1, rules.FitOf(Vocation.Merchant, Land(), 1));
        Assert.Equal(0.5, rules.FitOf(Vocation.Innkeeper, Land(), 0.75)!.Value, 12);
        Assert.Equal(0.75 * 0.5 + 0.25, rules.FitOf(Vocation.Carter, Land((Resource.HorsesAndPackAnimals, 1)), 0.75)!.Value, 12);

        Assert.Same(Resource.Gold, VocationRules.BestMain(Vocation.Miner, Land((Resource.Tin, 0.3), (Resource.Gold, 0.9))));
        Assert.Same(Resource.IronOre, VocationRules.BestMain(Vocation.Miner, Land()));
        Assert.Null(VocationRules.BestMain(Vocation.Merchant, Land()));
    }

    [Fact]
    public void The_land_leans_the_weight_of_a_vocation_in_a_place()
    {
        var rules = new VocationRules(ParameterSet.Default);
        var people = ParameterSet.Default.People;
        HouseholdPlace Village(double grain, double iron) =>
            new(SettlementTier.Countryside, false, null, rules.LandOf(
                Resource.All.Select(r => r == Resource.Grain ? grain : r == Resource.IronOre ? iron : 0.0).ToArray(),
                Resource.All.Select(_ => 0.5).ToArray(), 0, 0.5));

        var bare = new HouseholdPlace(SettlementTier.Countryside, false);
        Assert.Equal(Vocation.Miner.SharePercent, rules.WeightIn(Vocation.Miner, bare));
        Assert.Equal(Vocation.Miner.SharePercent * people.LandWorkLeastFit, rules.WeightIn(Vocation.Miner, Village(0, 0)), 12);
        Assert.Equal(Vocation.Miner.SharePercent * people.LandWorkMostFit, rules.WeightIn(Vocation.Miner, Village(0, 1)), 12);
        // The smith of another sector: three quarters of its fit from the iron.
        Assert.Equal(Vocation.Smith.SharePercent * people.OtherWorkLeastFit, rules.WeightIn(Vocation.Smith, Village(0, 0)), 12);
        Assert.Equal(
            Vocation.Smith.SharePercent * (people.OtherWorkLeastFit + (people.OtherWorkMostFit - people.OtherWorkLeastFit) * 0.75),
            rules.WeightIn(Vocation.Smith, Village(0, 1)), 12);
        // A vocation without a fit is not moved, and the tier still holds.
        Assert.Equal(Vocation.Servant.SharePercent, rules.WeightIn(Vocation.Servant, Village(1, 1)));
        Assert.Equal(0, rules.WeightIn(Vocation.Merchant, Village(1, 1)));
    }

    [Fact]
    public void The_prosperity_and_the_kingdom_lean_the_wealth_weights()
    {
        var rules = new HouseholdRules(ParameterSet.Default);
        var housing = ParameterSet.Default.Housing;

        Assert.Equal(0, rules.LeanOf(null, 0.5));
        var range = housing.ProsperityLeanRange;
        Assert.Equal(0, rules.LeanOf((range.Low + range.High) / 2, 0.5), 12);
        Assert.Equal(housing.ProsperityLean + housing.KingdomLean, rules.LeanOf(range.High, 1), 12);
        Assert.Equal(-housing.ProsperityLean - housing.KingdomLean, rules.LeanOf(range.Low, 0), 12);
        Assert.Equal(housing.KingdomLean, rules.LeanOf(null, 1), 12);

        var town = housing.TownWealth;
        Assert.Same(town, HouseholdRules.Leaned(town, 0));
        var rich = HouseholdRules.Leaned(town, 0.7);
        Assert.Equal(town.Common, rich.Common);
        Assert.Equal(town.Rich * Math.Pow(2, 1.4), rich.Rich, 12);
        Assert.Equal(town.Comfortable * Math.Pow(2, 0.7), rich.Comfortable, 12);
        Assert.Equal(town.Poor / Math.Pow(2, 0.7), rich.Poor, 12);
        Assert.Equal(town.Destitute / Math.Pow(2, 1.4), rich.Destitute, 12);
        // The shares of the plan: a town on a rich Prospect in a rich kingdom, and on a poor one in a poor kingdom.
        double Share(PerWealthLevel<double> w, WealthLevel level) => w[level] / WealthLevel.All.Sum(l => w[l]);
        Assert.Equal(0.077, Share(rich, WealthLevel.Rich), 3);
        Assert.Equal(0.037, Share(rich, WealthLevel.Destitute), 3);
        var poor = HouseholdRules.Leaned(town, -0.7);
        Assert.Equal(0.205, Share(poor, WealthLevel.Destitute), 3);
        Assert.Equal(0.009, Share(poor, WealthLevel.Rich), 3);
    }

    [Fact]
    public void The_land_moves_the_wealth_one_level_by_the_fit_of_the_vocation_of_the_head()
    {
        var parameters = ParameterSet.Default;
        var rules = new HouseholdRules(parameters);
        var vocations = new VocationRules(parameters);
        // The places of the kingdom have a half of everything, so an amount is a fit.
        PlaceLand Land(double grain, double trade = 0) => vocations.LandOf(
            Resource.All.Select(r => r == Resource.Grain ? grain : 0.0).ToArray(), Resource.All.Select(_ => 0.5).ToArray(), trade, 0.5);
        var (up, down) = (parameters.Housing.WealthUpChance, parameters.Housing.WealthDownChance);

        // Rich grain land: up below the chance, and never down.
        var raised = rules.Shifted(WealthLevel.Common, Vocation.Miller, Land(1), up - 0.01);
        Assert.Same(WealthLevel.Comfortable, raised.Wealth);
        Assert.Equal(new HouseholdFortune(true, Resource.Grain), raised.Fortune);
        Assert.Equal((WealthLevel.Common, (HouseholdFortune?)null), rules.Shifted(WealthLevel.Common, Vocation.Miller, Land(1), up + 0.01));
        Assert.Equal((WealthLevel.Common, (HouseholdFortune?)null), rules.Shifted(WealthLevel.Common, Vocation.Miller, Land(1), 0.999));
        // Land without grain: down above one less the chance, and never up.
        var lowered = rules.Shifted(WealthLevel.Common, Vocation.Miller, Land(0), 1 - down + 0.01);
        Assert.Same(WealthLevel.Poor, lowered.Wealth);
        Assert.Equal(new HouseholdFortune(false, Resource.Grain), lowered.Fortune);
        Assert.Equal((WealthLevel.Common, (HouseholdFortune?)null), rules.Shifted(WealthLevel.Common, Vocation.Miller, Land(0), 0));
        // A fit of a half moves nobody.
        var half = Land(0.5);
        Assert.Equal(0.5, half.FitOf(Vocation.Miller)!.Value, 12);
        Assert.All(new[] { 0, 0.5, 0.999 }, u => Assert.Null(rules.Shifted(WealthLevel.Common, Vocation.Miller, half, u).Fortune));
        // Never above Rich or below Destitute.
        Assert.Equal((WealthLevel.Rich, (HouseholdFortune?)null), rules.Shifted(WealthLevel.Rich, Vocation.Miller, Land(1), 0));
        Assert.Equal((WealthLevel.Destitute, (HouseholdFortune?)null), rules.Shifted(WealthLevel.Destitute, Vocation.Miller, Land(0), 0.999));
        // Trade moves a vocation of trade, and is named by no resource.
        var trader = rules.Shifted(WealthLevel.Rich, Vocation.Merchant, Land(0, trade: 0.5), 0.999);
        Assert.Same(WealthLevel.Comfortable, trader.Wealth);
        Assert.True(trader.Fortune!.ByTrade);
        Assert.False(trader.Fortune.Up);
        // Nothing moves a head without a vocation, a vocation without a fit, or a place whose land is not known.
        Assert.Equal((WealthLevel.Common, (HouseholdFortune?)null), rules.Shifted(WealthLevel.Common, null, Land(1), 0));
        Assert.Equal((WealthLevel.Poor, (HouseholdFortune?)null), rules.Shifted(WealthLevel.Poor, Vocation.Servant, Land(1), 0));
        Assert.Equal((WealthLevel.Common, (HouseholdFortune?)null), rules.Shifted(WealthLevel.Common, Vocation.Miller, null, 0));
    }

    [Fact]
    public void The_head_holds_the_vocation_of_its_household_and_a_fortune_follows_from_it()
    {
        Assert.All(Kingdoms, kingdom =>
        {
            var plan = SharedWorld.PlanOf(kingdom.Id);
            var places = PeopleBuilder.PlacesOf(SharedWorld, plan, kingdom.Settlements);
            Assert.All(kingdom.Households, household =>
            {
                Assert.Same(household.HeadVocation, household.Persons[0].Vocation);
                if (household.Fortune is not { } fortune) return;

                // Only the land moves a wealth, and only that of a household of no faction.
                Assert.Null(household.Faction);
                var vocation = household.HeadVocation!;
                var land = places[household.Settlement].Land!;
                var fit = land.FitOf(vocation)!.Value;
                Assert.True(fortune.Up ? fit > 0.5 : fit < 0.5);
                Assert.True(fortune.Up ? household.Wealth.Value > 0 : household.Wealth.Value < WealthLevel.Rich.Value);
                Assert.Equal(vocation.ByTrade, fortune.ByTrade);
                if (!vocation.ByTrade) Assert.Same(VocationRules.BestMain(vocation, land.ResourceFits), fortune.Resource);
                // The standing of the vocation fits the wealth the household was first drawn
                // with, or the nearest level that has a vocation in the place.
                var first = WealthLevel.All.Single(l => l.Value == household.Wealth.Value + (fortune.Up ? -1 : 1));
                Assert.Same(vocation, SharedWorld.VocationRules.Fitting(first, places[household.Settlement],
                    household.HeadSex, household.HeadHumanAge, SharedWorld.HouseholdRules.HeadVocationNumber(kingdom.Id.Coord, household.Slot)));
            });
        });
        var all = Kingdoms.SelectMany(k => k.Households).ToList();
        Assert.Contains(all, h => h.Fortune is { Up: true, Resource: not null });
        Assert.Contains(all, h => h.Fortune is { Up: false, Resource: not null });
        Assert.Contains(all, h => h.Fortune is { ByTrade: true });
    }

    [Fact]
    public void With_neutral_parameters_the_wealth_is_that_of_the_weights_of_the_place_alone()
    {
        Assert.All(Kingdoms, kingdom =>
        {
            var plan = SharedWorld.PlanOf(kingdom.Id);
            var rules = new HouseholdRules(WealthMeasures.Neutral(SharedWorld.Parameters), SharedWorld.Foundation.Seed.Value);
            var richer = plan.WealthHamlets.Count > 0 ? plan.WealthHamlets : null;
            var factor = SharedWorld.Parameters.Planning.Wonders.WealthFactor;

            var bare = rules.Build(kingdom.Id.Coord, kingdom.Factions, kingdom.Settlements, plan.Naming?.RulingHouse, richer, factor);
            var onLand = rules.Build(kingdom.Id.Coord, kingdom.Factions, kingdom.Settlements, plan.Naming?.RulingHouse, richer, factor,
                PeopleBuilder.PlacesOf(SharedWorld, plan, kingdom.Settlements), 1);

            Assert.Equal(bare.Select(h => h.Wealth), onLand.Select(h => h.Wealth));
            Assert.All(onLand, h => Assert.Null(h.Fortune));
            // And the rule as it is moves some of them.
            Assert.NotEqual(bare.Select(h => h.Wealth), kingdom.Households.Select(h => h.Wealth));
        });
    }
}

/// <summary>
/// The measurements of docs/plans/wealth-and-vocation.md, "To measure". They run only with
/// WEALTH_MEASURE=1, and write what they find, to the file WEALTH_MEASURE_OUT names where it is set:
/// <c>dotnet test WorldGenerator.Tests -c Release --filter WealthMeasures --logger "console;verbosity=detailed"</c>.
/// </summary>
public sealed class WealthMeasures(ITestOutputHelper output)
{
    /// <summary>The Parameter Set with the land, the Prosperity and the kingdom turned off: the wealth of the weights of the place alone.</summary>
    public static ParameterSet Neutral(ParameterSet p) => p with
    {
        Housing = p.Housing with { ProsperityLean = 0, KingdomLean = 0, WealthUpChance = 0, WealthDownChance = 0 },
        People = p.People with { LandWorkLeastFit = 1, LandWorkMostFit = 1, OtherWorkLeastFit = 1, OtherWorkMostFit = 1 },
    };

    [Fact]
    public void The_wealth_and_the_vocations_of_196_kingdoms()
    {
        if (Environment.GetEnvironmentVariable("WEALTH_MEASURE") != "1") return;

        var o = new StringBuilder();
        void W(string line = "") => o.AppendLine(line);
        static string Pct(double part, double whole) => whole > 0 ? $"{100 * part / whole:0.0} %" : "-";
        static double At(List<double> sorted, double q) => sorted.Count == 0 ? double.NaN : sorted[(int)Math.Min(sorted.Count - 1, q * sorted.Count)];
        static string Three(IEnumerable<double> values)
        {
            var sorted = values.OrderBy(v => v).ToList();
            return $"{At(sorted, 0.1):0.000} / {At(sorted, 0.5):0.000} / {At(sorted, 0.9):0.000}  (n {sorted.Count})";
        }
        static string KindOf(Settlement s) => s.IsCity ? "City" : s.IsTown ? "Town" : "Village";
        string[] kinds = ["City", "Town", "Village"];

        var prosperity = kinds.ToDictionary(k => k, _ => new List<double>());
        var kingdomWealth = new List<double>();
        var leans = kinds.ToDictionary(k => k, _ => new List<double>());
        var atListed = new int[Resource.All.Count];
        var atFull = new int[Resource.All.Count];
        var amountsOf = Resource.All.Select(_ => new List<double>()).ToArray();
        var placeCount = 0;
        var heads = new int[Vocation.All.Count];
        var headsBefore = new int[Vocation.All.Count];
        var fitSum = new double[Vocation.All.Count];
        var ups = new int[Vocation.All.Count];
        var downs = new int[Vocation.All.Count];
        var wealth = kinds.ToDictionary(k => k, _ => new int[5]);
        var wealthBefore = kinds.ToDictionary(k => k, _ => new int[5]);
        var byTenth = new[] { new int[5], new int[5] };       // the poorest and the richest tenth of the places
        var held = kinds.ToDictionary(k => k, _ => new int[Vocation.All.Count]);
        var working = kinds.ToDictionary(k => k, _ => 0);
        long servants = 0, servantsBefore = 0, households = 0, persons = 0, grown = 0, readers = 0, factionHouseholds = 0;
        double stress = 0;
        long needed = 0;
        var fortunes = new Dictionary<string, (int Up, int Down)>();
        var all = new List<(double Prosperity, int[] Wealth)>();

        foreach (var seed in new[] { "cellgen", "atlas", "ember", "tide" })
        {
            var world = World.Create(seed);
            var neutral = new HouseholdRules(Neutral(world.Parameters), world.Foundation.Seed.Value);
            for (var i = -3; i <= 3; i++)
                for (var j = -3; j <= 3; j++)
                {
                    var id = new KingdomId(i, j);
                    var kingdom = world.Advance(id, KingdomStage.Peopled);
                    var plan = world.PlanOf(id);
                    var places = PeopleBuilder.PlacesOf(world, plan, kingdom.Settlements);
                    var k = plan.Factions.Reading?.Wealth ?? 0.5;
                    if (plan.Factions.Reading != null) kingdomWealth.Add(k);
                    var settlements = kingdom.Settlements.ToDictionary(s => s.Id);
                    var perPlace = kingdom.Settlements.ToDictionary(s => s.Id, _ => new int[5]);

                    foreach (var s in kingdom.Settlements)
                    {
                        var land = places[s.Id].Land!;
                        prosperity[KindOf(s)].Add(land.Prosperity);
                        leans[KindOf(s)].Add(world.HouseholdRules.LeanOf(land.Prosperity, k));
                        placeCount++;
                        foreach (var r in Resource.All)
                        {
                            if (land.ResourceFits[r.Index] <= 0.25) atListed[r.Index]++;
                            if (land.ResourceFits[r.Index] >= 0.75) atFull[r.Index]++;
                            amountsOf[r.Index].Add(land.ResourceFits[r.Index]);
                        }
                    }

                    var before = neutral.Build(id.Coord, kingdom.Factions, kingdom.Settlements, plan.Naming?.RulingHouse,
                        plan.WealthHamlets.Count > 0 ? plan.WealthHamlets : null, world.Parameters.Planning.Wonders.WealthFactor, places, k);
                    foreach (var h in before)
                    {
                        servantsBefore += h.ServantCount;
                        if (h.Faction != null) continue;
                        wealthBefore[KindOf(settlements[h.Settlement])][h.Wealth.Value]++;
                        if (h.HeadVocation is { } v) headsBefore[v.Index]++;
                    }

                    foreach (var h in kingdom.Households)
                    {
                        households++;
                        servants += h.ServantCount;
                        var settlement = settlements[h.Settlement];
                        var kind = KindOf(settlement);
                        foreach (var p in h.Persons)
                        {
                            persons++;
                            if (p.Vocation is { } pv) { held[kind][pv.Index]++; working[kind]++; }
                            if (p.HumanAge >= 18)
                            {
                                grown++;
                                if (p.Holds(Skill.ReadingAndWriting)) readers++;
                            }
                        }
                        if (h.Faction != null) { factionHouseholds++; continue; }
                        wealth[kind][h.Wealth.Value]++;
                        perPlace[h.Settlement][h.Wealth.Value]++;
                        if (h.HeadVocation is not { } v) continue;
                        heads[v.Index]++;
                        if (places[h.Settlement].Land!.FitOf(v) is { } fit) fitSum[v.Index] += fit;
                        if (h.Fortune is { } f)
                        {
                            if (f.Up) ups[v.Index]++; else downs[v.Index]++;
                            var name = f.Resource?.Name ?? "Trade";
                            var (u, d) = fortunes.GetValueOrDefault(name);
                            fortunes[name] = f.Up ? (u + 1, d) : (u, d + 1);
                        }
                    }
                    foreach (var s in kingdom.Settlements) all.Add((places[s.Id].Land!.Prosperity, perPlace[s.Id]));

                    // The needs of every tenth kingdom: they read the wealth.
                    if ((i * 7 + j) % 10 == 0)
                        foreach (var s in kingdom.Settlements)
                        {
                            var place = world.NeedRules.PlaceOf(kingdom, s);
                            foreach (var h in kingdom.Households.Where(h => h.Settlement == s.Id))
                                foreach (var p in h.Persons)
                                {
                                    stress += world.NeedRules.NeedsOf(place, h, p).Stress;
                                    needed++;
                                }
                        }
                    world.Evict(id);
                }
        }

        all.Sort((a, b) => a.Prosperity.CompareTo(b.Prosperity));
        var tenth = all.Count / 10;
        foreach (var (_, w) in all.Take(tenth)) for (var l = 0; l < 5; l++) byTenth[0][l] += w[l];
        foreach (var (_, w) in all.Skip(all.Count - tenth)) for (var l = 0; l < 5; l++) byTenth[1][l] += w[l];

        string Shares(int[] w) => string.Join(", ", WealthLevel.All.Select(l => $"{l.Name} {Pct(w[l.Value], w.Sum())}"));
        int[] Sum(Dictionary<string, int[]> by) => Enumerable.Range(0, 5).Select(l => kinds.Sum(kd => by[kd][l])).ToArray();

        W($"Households {households}, of a faction {factionHouseholds}, persons {persons}, places {placeCount}");
        W();
        W("The Prosperity factor of the Prospect of a place: 10th / 50th / 90th percentile");
        foreach (var kd in kinds) W($"  {kd}: {Three(prosperity[kd])}");
        W($"  All: {Three(kinds.SelectMany(kd => prosperity[kd]))}");
        W($"The index wealth of a kingdom: {Three(kingdomWealth)}");
        W("The lean of the weights of a place");
        foreach (var kd in kinds) W($"  {kd}: {Three(leans[kd])}  mean {leans[kd].Average():0.000}");
        W();
        W("How well off a place is in a resource beside its kingdom: places at 0.25 and less, at 0.75 and more");
        foreach (var r in Resource.All)
        {
            var sorted = amountsOf[r.Index].OrderBy(a => a).ToList();
            W($"  {r.Name}: {Pct(atListed[r.Index], placeCount)}, {Pct(atFull[r.Index], placeCount)}; percentiles 10/25/50/75/90: {At(sorted, 0.1):0.00} {At(sorted, 0.25):0.00} {At(sorted, 0.5):0.00} {At(sorted, 0.75):0.00} {At(sorted, 0.9):0.00}");
        }
        W();
        W("The heads of the households of no faction, by vocation with a fit: heads before, heads, mean fit, up, down");
        foreach (var v in Vocation.All.Where(v => v.HasFit))
            W($"  {v.Name}: {headsBefore[v.Index]}, {heads[v.Index]}, {(heads[v.Index] > 0 ? fitSum[v.Index] / heads[v.Index] : 0):0.00}, {Pct(ups[v.Index], heads[v.Index])}, {Pct(downs[v.Index], heads[v.Index])}");
        var fitted = Vocation.All.Where(v => v.HasFit).ToList();
        var noFaction = heads.Sum();
        W($"  All heads with a fit: {Pct(fitted.Sum(v => heads[v.Index]), noFaction)} of the heads with a vocation; up {Pct(ups.Sum(), noFaction)}, down {Pct(downs.Sum(), noFaction)} of them");
        W("What moved a wealth: up, down");
        foreach (var (name, (u, d)) in fortunes.OrderByDescending(f => f.Value.Up + f.Value.Down)) W($"  {name}: {u}, {d}");
        W();
        W("The wealth of the households of no faction, before and now");
        foreach (var kd in kinds)
        {
            W($"  {kd} before: {Shares(wealthBefore[kd])}");
            W($"  {kd} now:    {Shares(wealth[kd])}");
        }
        W($"  All before: {Shares(Sum(wealthBefore))}");
        W($"  All now:    {Shares(Sum(wealth))}");
        W($"  On the poorest tenth of the places by Prosperity: {Shares(byTenth[0])}");
        W($"  On the richest tenth: {Shares(byTenth[1])}");
        W();
        W("The most held vocations, of the persons with one");
        foreach (var kd in kinds)
            W($"  {kd}: " + string.Join(", ", Vocation.All.OrderByDescending(v => held[kd][v.Index]).Take(12).Select(v => $"{v.Name} {Pct(held[kd][v.Index], working[kd])}")));
        var total = kinds.Sum(kd => working[kd]);
        W("  All: " + string.Join(", ", Vocation.All.OrderByDescending(v => kinds.Sum(kd => held[kd][v.Index])).Take(14).Select(v => $"{v.Name} {Pct(kinds.Sum(kd => held[kd][v.Index]), total)}")));
        W("  Not held by anybody: " + string.Join(", ", Vocation.All.Where(v => kinds.Sum(kd => held[kd][v.Index]) == 0).Select(v => v.Name)));
        W();
        W($"Servants before {servantsBefore}, now {servants}");
        W($"Grown readers: {Pct(readers, grown)}");
        W($"Mean stress of {needed} persons: {(needed > 0 ? stress / needed : 0):0.000}");

        output.WriteLine(o.ToString());
        if (Environment.GetEnvironmentVariable("WEALTH_MEASURE_OUT") is { Length: > 0 } file) File.WriteAllText(file, o.ToString());
    }
}
