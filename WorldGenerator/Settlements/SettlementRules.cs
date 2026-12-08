using model;
using WorldGenerator.Basics;
using WorldGenerator.Races;

namespace WorldGenerator.Settlements;

/// <summary>A Prospect on show as the settlements read it.</summary>
/// <param name="Slot">The index of the Prospect among the Prospects of the kingdom.</param>
/// <param name="Name">The name of a settlement on the Prospect.</param>
/// <param name="Hamlet">The hamlet of the Prospect.</param>
/// <param name="For">What the Prospect is for: a city, a town or a village.</param>
/// <param name="Races">The races of a settlement on the Prospect, as indexes into <see cref="PopulationRules.Races"/>, the largest first and the drawn one last.</param>
/// <param name="Weights">Per race of the kingdom, in the order of <see cref="KingdomRaces.Races"/>: its weight in a settlement on the Prospect.</param>
public readonly record struct SettlementSite(int Slot, string Name, HamletId Hamlet, SettlementKind For, int[] Races, double[] Weights);

/// <summary>The settlements of one kingdom, and the persons that live outside them.</summary>
public sealed class KingdomSettlements
{
    /// <summary>The cities, towns and villages of the kingdom, by rank.</summary>
    public required Settlement[] Settlements { get; init; }
    /// <summary>The persons outside every settlement: one entry for every race, in the order of <see cref="Race.All"/>.</summary>
    public required RacePersons[] Rural { get; init; }

    public long CityPersons => Settlements.Where(s => s.Kind == SettlementKind.City).Sum(s => s.Persons);
    public long TownPersons => Settlements.Where(s => s.Kind == SettlementKind.Town).Sum(s => s.Persons);
    public long VillagePersons => Settlements.Where(s => s.Kind == SettlementKind.Village).Sum(s => s.Persons);
    public long RuralPersons => Rural.Sum(r => r.Persons);
}

/// <summary>
/// The settlements of a kingdom (society-generation.md section 5.2): a city, a town or a village
/// on every Prospect on show, the persons of the kingdom that live in each, and their races. A
/// third of the persons live in the cities, a third in the towns and a third in the villages.
/// A pure function of the kingdom's own Prospects, races and capital: it holds no random choice
/// and reads nothing from another kingdom.
/// </summary>
public sealed class SettlementRules
{
    private readonly SettlementParameters _parameters;
    private readonly PopulationRules _population;

    public SettlementRules(ParameterSet parameters, PopulationRules population)
    {
        _parameters = parameters.Settlement;
        _population = population;
    }

    /// <summary>The share of the persons of a kingdom in its cities, after the clamp and the scaling of the two shares.</summary>
    public double CityShare => Shares().City;

    /// <summary>The share of the persons of a kingdom in its towns, after the clamp and the scaling of the two shares.</summary>
    public double TownShare => Shares().Town;

    /// <summary>The share of the persons of a kingdom in its villages, after the clamp and the scaling of the three shares.</summary>
    public double VillageShare => Shares().Village;

    /// <summary>The three shares sum to this or more: the villages take every person the cities and towns leave.</summary>
    private const double WholeKingdom = 1 - 1e-9;

    /// <summary>Each share is clamped to 0–1, and all three are scaled down when they sum to more than 1.</summary>
    private (double City, double Town, double Village) Shares()
    {
        static double Clean(double share) => double.IsFinite(share) ? Math.Clamp(share, 0, 1) : 0;
        var (city, town, village) = (Clean(_parameters.CityShare), Clean(_parameters.TownShare), Clean(_parameters.VillageShare));
        var sum = city + town + village;
        return sum > 1 ? (city / sum, town / sum, village / sum) : (city, town, village);
    }

    /// <summary>The weight of a rank: the rank raised to minus the rank exponent. 1/rank for an exponent of 1.</summary>
    public double RankWeight(int rank)
    {
        var exponent = double.IsFinite(_parameters.RankExponent) ? Math.Max(0, _parameters.RankExponent) : 0;
        if (exponent == 0 || rank <= 1) return 1;
        return exponent == 1 ? 1.0 / rank : DetMath.Exp(-exponent * DetMath.Ln(rank));
    }

    /// <summary>The cities, towns and villages of a kingdom.</summary>
    /// <param name="kingdom">The kingdom: the parent of the identity of each city or town.</param>
    /// <param name="races">The races of the kingdom and its potential population.</param>
    /// <param name="sites">The Prospects on show of the kingdom, in the order of its Prospects.</param>
    /// <param name="capital">The hamlet of the seat of the ruling faction; null in a kingdom without one.</param>
    public KingdomSettlements Build(GridCoord kingdom, KingdomRaces races, IReadOnlyList<SettlementSite> sites, HamletId? capital)
    {
        // The persons of the kingdom that are not yet placed in a city or a town, per race.
        var left = races.Population.Races.Select(r => r.Persons).ToArray();
        var total = left.Sum();

        // The order: the capital, the other cities, then the towns, each in the order of the
        // Prospects. The villages follow, by their persons.
        var capitalAt = -1;
        if (capital is { } seat)
            for (var i = 0; i < sites.Count && capitalAt < 0; i++)
                if (sites[i].Hamlet == seat) capitalAt = i;
        var cities = new List<int>();
        var towns = new List<int>();
        var villages = new List<int>();
        if (capitalAt >= 0) cities.Add(capitalAt);
        for (var i = 0; i < sites.Count; i++)
        {
            if (i == capitalAt) continue;
            (sites[i].For == SettlementKind.City ? cities : sites[i].For == SettlementKind.Town ? towns : villages).Add(i);
        }

        // The persons of the cities and of the towns: a share of the kingdom, and one person
        // for each where the kingdom has one. Together never more than the kingdom holds.
        var (cityShare, townShare, villageShare) = Shares();
        var cityPool = Pool(cityShare, cities.Count, total);
        var townPool = Pool(townShare, towns.Count, total);
        if (cityPool + townPool > total)
        {
            cityPool = Math.Min(cityPool, total);
            townPool = total - cityPool;
        }

        // The cities share their persons by rank, and so do the towns.
        var cityPersons = Apportion(cityPool, cities.Select((_, k) => RankWeight(k + 1)).ToArray());
        var townPersons = Apportion(townPool, towns.Select((_, k) => RankWeight(cities.Count + k + 1)).ToArray());

        var settlements = new List<Settlement>(sites.Count);
        for (var k = 0; k < cities.Count + towns.Count; k++)
        {
            var isCity = k < cities.Count;
            var at = isCity ? cities[k] : towns[k - cities.Count];
            var persons = isCity ? cityPersons[k] : townPersons[k - cities.Count];
            var site = sites[at];
            settlements.Add(new Settlement
            {
                Id = new SettlementId(new KingdomId(kingdom), site.Slot),
                Name = site.Name,
                Kind = isCity ? SettlementKind.City : SettlementKind.Town,
                Capital = at == capitalAt,
                Hamlet = site.Hamlet,
                Rank = k + 1,
                Persons = persons,
                Races = [.. RacesOf(races, site, persons, left)],
            });
        }

        // The persons of the villages: their share of the kingdom, and the share of a kind that
        // has no place in the kingdom. Where the three shares cover the kingdom the villages
        // take every person the cities and towns leave.
        if (villages.Count > 0)
        {
            var rest = left.Sum();
            var wanted = Whole(villageShare, total)
                + Math.Max(0, Whole(cityShare, total) - cityPool) + Math.Max(0, Whole(townShare, total) - townPool);
            if (cityShare + townShare + villageShare >= WholeKingdom) wanted = rest;
            settlements.AddRange(Villages(kingdom, races, sites, villages, Math.Min(wanted, rest), left, settlements.Count));
        }

        return new KingdomSettlements
        {
            Settlements = settlements.ToArray(),
            Rural = _population.Races.Select((race, k) => new RacePersons(race, left[k])).ToArray(),
        };
    }

    /// <summary>A share of the kingdom in whole persons, half up.</summary>
    private static long Whole(double share, long total) => share <= 0 ? 0 : (long)Math.Floor(share * total + 0.5);

    /// <summary>The persons of a kind: its share of the kingdom, half up, and not fewer than its cities or towns. None without a city or town, or with a share of 0.</summary>
    private static long Pool(double share, int count, long total) =>
        count == 0 || share <= 0 ? 0 : Math.Max(Whole(share, total), count);

    /// <summary>
    /// The villages of a kingdom. Each race gives the villages its part of their persons, and the
    /// villages that are open to the race share it by the weight of the race around each. So a
    /// village holds the persons that live around it, and the villages are ranked by their persons.
    /// </summary>
    /// <param name="at">The Prospects for villages, as indexes into <paramref name="sites"/>.</param>
    /// <param name="pool">The persons of the villages: never more than the persons that are left.</param>
    /// <param name="left">The persons of each race, in the order of the list of races, that live in no city and no town. The persons of the villages are taken from it.</param>
    /// <param name="ranked">How many cities and towns the kingdom has: the villages continue their ranks.</param>
    private List<Settlement> Villages(
        GridCoord kingdom, KingdomRaces races, IReadOnlyList<SettlementSite> sites, List<int> at, long pool, long[] left, int ranked)
    {
        // The part of each race that lives in the villages: the largest remainders first.
        var take = LargestRemainder(pool, left.Select(n => (double)n).ToArray());
        var persons = new long[at.Count][];
        for (var v = 0; v < at.Count; v++) persons[v] = new long[left.Length];

        for (var race = 0; race < left.Length; race++)
        {
            take[race] = Math.Min(take[race], left[race]);
            if (take[race] <= 0) continue;
            var position = Array.IndexOf(races.Races, race);
            double Weight(int v) =>
                position >= 0 && position < sites[at[v]].Weights.Length ? Math.Max(0, sites[at[v]].Weights[position]) : 0;

            // The villages that are open to the race; where none is, every village.
            var weights = new double[at.Count];
            for (var v = 0; v < at.Count; v++)
                if (Array.IndexOf(sites[at[v]].Races, race) >= 0) weights[v] = Weight(v);
            if (!(weights.Sum() > 0))
                for (var v = 0; v < at.Count; v++) weights[v] = Weight(v);
            if (!(weights.Sum() > 0)) Array.Fill(weights, 1);

            var shared = LargestRemainder(take[race], weights);
            for (var v = 0; v < at.Count; v++) persons[v][race] = shared[v];
            left[race] -= take[race];
        }

        // No village stands empty where another holds two or more: it takes one person of the
        // largest race of the largest village.
        for (var v = 0; v < at.Count; v++)
        {
            if (persons[v].Sum() > 0) continue;
            var donor = 0;
            for (var k = 1; k < at.Count; k++)
                if (persons[k].Sum() > persons[donor].Sum()) donor = k;
            if (persons[donor].Sum() < 2) break;
            var race = 0;
            for (var r = 1; r < left.Length; r++)
                if (persons[donor][r] > persons[donor][race]) race = r;
            persons[donor][race]--;
            persons[v][race]++;
        }

        // By rank: the village with the most persons first, ties in the order of the Prospects.
        var result = new List<Settlement>(at.Count);
        foreach (var v in Enumerable.Range(0, at.Count).OrderByDescending(v => persons[v].Sum()).ThenBy(v => v))
        {
            var site = sites[at[v]];
            // The races that live in the village: those of its Prospect in their order, then any other.
            var held = new List<RacePersons>();
            foreach (var race in site.Races)
                if (persons[v][race] > 0) held.Add(new RacePersons(_population.Races[race], persons[v][race]));
            for (var race = 0; race < left.Length; race++)
                if (persons[v][race] > 0 && Array.IndexOf(site.Races, race) < 0)
                    held.Add(new RacePersons(_population.Races[race], persons[v][race]));
            result.Add(new Settlement
            {
                Id = new SettlementId(new KingdomId(kingdom), site.Slot),
                Name = site.Name,
                Kind = SettlementKind.Village,
                Capital = false,
                Hamlet = site.Hamlet,
                Rank = ranked + result.Count + 1,
                Persons = persons[v].Sum(),
                Races = held,
            });
        }
        return result;
    }

    /// <summary>Shares a number of persons by weight: the whole part of each quota, then one more to the largest remainders, ties to the first.</summary>
    internal static long[] LargestRemainder(long persons, double[] weights)
    {
        var result = new long[weights.Length];
        var sum = 0.0;
        foreach (var w in weights) sum += Math.Max(0, w);
        if (persons <= 0 || weights.Length == 0 || !(sum > 0)) return result;

        var remainder = new double[weights.Length];
        var rest = persons;
        for (var i = 0; i < weights.Length; i++)
        {
            var quota = persons * Math.Max(0, weights[i]) / sum;
            result[i] = (long)Math.Floor(quota);
            remainder[i] = quota - result[i];
            rest -= result[i];
        }
        foreach (var i in Enumerable.Range(0, weights.Length).OrderByDescending(i => remainder[i]).ThenBy(i => i))
        {
            if (rest <= 0) break;
            if (!(weights[i] > 0)) continue;
            result[i]++;
            rest--;
        }
        return result;
    }

    /// <summary>
    /// Shares a number of persons by weight: the whole part of each quota, then one more to the
    /// largest remainders, ties to the first. A city or a town left with nobody then takes one
    /// person from the largest that holds two or more.
    /// </summary>
    internal static long[] Apportion(long persons, double[] weights)
    {
        var result = new long[weights.Length];
        var sum = weights.Sum();
        if (persons <= 0 || weights.Length == 0 || !(sum > 0)) return result;

        var remainder = new double[weights.Length];
        var rest = persons;
        for (var i = 0; i < weights.Length; i++)
        {
            var quota = persons * weights[i] / sum;
            result[i] = (long)Math.Floor(quota);
            remainder[i] = quota - result[i];
            rest -= result[i];
        }
        foreach (var i in Enumerable.Range(0, weights.Length).OrderByDescending(i => remainder[i]).ThenBy(i => i))
        {
            if (rest <= 0) break;
            result[i]++;
            rest--;
        }

        for (var i = 0; i < result.Length; i++)
        {
            if (result[i] > 0) continue;
            var donor = 0;
            for (var k = 1; k < result.Length; k++)
                if (result[k] > result[donor]) donor = k;
            if (result[donor] < 2) break;
            result[donor]--;
            result[i] = 1;
        }
        return result;
    }

    /// <summary>
    /// The persons of each race of a city or a town: its persons shared between the races of
    /// its Prospect by their weight, a race never above the persons it has left in the kingdom.
    /// What the races of the list cannot fill goes to the other races of the kingdom, which
    /// join the list at its end.
    /// </summary>
    private RacePersons[] RacesOf(KingdomRaces kingdom, SettlementSite site, long persons, long[] left)
    {
        var list = site.Races;
        var weight = new double[list.Length];
        for (var j = 0; j < list.Length; j++)
        {
            var at = Array.IndexOf(kingdom.Races, list[j]);
            weight[j] = at >= 0 && at < site.Weights.Length ? Math.Max(0, site.Weights[at]) : 0;
        }
        var sum = weight.Sum();

        var held = new long[list.Length];
        var quota = new double[list.Length];
        var rest = persons;
        for (var j = 0; j < list.Length; j++)
        {
            quota[j] = sum > 0 ? persons * weight[j] / sum : (double)persons / list.Length;
            held[j] = Math.Min((long)Math.Floor(quota[j]), left[list[j]]);
            rest -= held[j];
        }
        while (rest > 0)
        {
            var best = -1;
            for (var j = 0; j < list.Length; j++)
                if (left[list[j]] > held[j] && (best < 0 || quota[j] - held[j] > quota[best] - held[best])) best = j;
            if (best < 0) break;
            held[best]++;
            rest--;
        }

        var result = new List<RacePersons>(list.Length);
        for (var j = 0; j < list.Length; j++)
        {
            left[list[j]] -= held[j];
            result.Add(new RacePersons(_population.Races[list[j]], held[j]));
        }

        // The list is used up: the other races of the kingdom, the one with the most persons left first.
        while (rest > 0)
        {
            var best = -1;
            for (var k = 0; k < left.Length; k++)
                if (left[k] > 0 && (best < 0 || left[k] > left[best])) best = k;
            if (best < 0) break;
            var take = Math.Min(rest, left[best]);
            left[best] -= take;
            rest -= take;
            result.Add(new RacePersons(_population.Races[best], take));
        }
        return result.ToArray();
    }
}
