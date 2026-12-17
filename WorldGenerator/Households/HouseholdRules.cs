using model;
using WorldGenerator.Basics;
using WorldGenerator.Names;
using WorldGenerator.People;

namespace WorldGenerator.Households;

/// <summary>
/// The households of a kingdom (society-generation.md section 6): the households of the
/// factions first, then the other households of the cities, then those of the towns, then
/// those of the villages. The households of a settlement hold exactly its persons, race by
/// race. The wealth of a household of no faction is drawn by the weights of the kind of its
/// place, leaned by the Prosperity factor of its Prospect and the index wealth of its kingdom;
/// the vocation of its head is drawn from that wealth, and the land around the place then moves
/// the wealth a level up or down by how it fits that vocation. A pure function of the kingdom's
/// own factions, settlements and land; nothing is read from another kingdom.
/// </summary>
public sealed class HouseholdRules
{
    /// <summary>Hash purpose of the draws for a household of a faction.</summary>
    public const uint FactionPurpose = 0x4d01;
    /// <summary>Hash purpose of the draws for the other households of a settlement.</summary>
    public const uint SettlementPurpose = 0x4d02;
    /// <summary>Hash purpose of the draws for the surname of a household.</summary>
    public const uint SurnamePurpose = 0x4d03;

    /// <summary>The head of a household is at least this old, whatever the Parameter Set says.</summary>
    public const int MinHeadAge = 16;
    /// <summary>The head of a branch household that is a child of the head of the house is at least this much younger.</summary>
    public const int BranchAgeGap = 18;
    /// <summary>The head of a branch household that is a sibling of the head of the house is at most this much older or younger.</summary>
    public const int SiblingAgeSpread = 10;
    /// <summary>The chance that the head of a branch household is a child of the head of the house, where the ages allow it; a sibling otherwise.</summary>
    public const double BranchChildChance = 0.5;

    private readonly HousingParameters _parameters;
    private readonly VocationRules _vocations;
    private readonly uint _seed;

    /// <param name="seed">The seed of the foundation: it gives the draws.</param>
    public HouseholdRules(ParameterSet parameters, uint seed = 0)
    {
        _parameters = parameters.Housing;
        _vocations = new VocationRules(parameters);
        _seed = seed;
    }

    /// <summary>The youngest and the oldest head of a household, after the clamp.</summary>
    public (int Min, int Max) HeadAge
    {
        get
        {
            var min = Math.Max(MinHeadAge, _parameters.HeadAge.Min);
            return (min, Math.Max(min, _parameters.HeadAge.Max));
        }
    }

    /// <summary>The key of a draw inside a kingdom: the hash of the kingdom, hashed again with two numbers of the thing drawn for.</summary>
    internal static uint Key(uint seed, uint purpose, GridCoord kingdom, int a, int b) =>
        Hashing.Hash4(Hashing.Hash4(seed, purpose, kingdom.I, kingdom.J), purpose, a, b);

    /// <summary>The households of a kingdom.</summary>
    /// <param name="kingdom">The kingdom: the identity the draws are seeded from.</param>
    /// <param name="factions">The factions of the kingdom, by slot.</param>
    /// <param name="settlements">The cities, towns and villages of the kingdom, by rank.</param>
    /// <param name="rulingHouse">The surname of the ruling house; null when the ruling faction is not of the type Family.</param>
    /// <param name="richer">The hamlets where a wonder raises the wealth of the households of no faction, by the key of the root cell; null without one.</param>
    /// <param name="wealthFactor">The factor on the weights of Comfortable and Rich there.</param>
    /// <param name="places">What the households read of each settlement: its tier, its water and its land. Null, or a settlement it does not hold: a place of the tier of the settlement, away from water, whose land is not known.</param>
    /// <param name="kingdomWealth">The index wealth of the kingdom, 0 to 1 (section 4.3). A half leans nothing.</param>
    public List<Household> Build(
        GridCoord kingdom, IReadOnlyList<Faction> factions, IReadOnlyList<Settlement> settlements, string? rulingHouse,
        IReadOnlySet<long>? richer = null, double wealthFactor = 1,
        IReadOnlyDictionary<SettlementId, HouseholdPlace>? places = null, double kingdomWealth = 0.5)
    {
        // The persons of each settlement that are not yet in a household, per race of its list.
        var left = settlements.Select(s => s.Races.Select(r => Math.Max(0, r.Persons)).ToArray()).ToArray();

        // Step 1: the heads of the households of the factions. Each takes one person.
        var heads = Heads(factions, settlements, left);

        var households = new List<Household>();
        var surnames = new HashSet<string>(StringComparer.Ordinal);
        if (rulingHouse != null) surnames.Add(rulingHouse);
        var (minAge, maxAge) = HeadAge;

        // Step 1, continued: the households of the factions are filled, by faction and round.
        for (var f = 0; f < factions.Count; f++)
        {
            var faction = factions[f];
            var house = faction.Type == FactionType.Family;
            Household? first = null;
            for (var round = 0; round < heads[f].Count; round++)
            {
                var (s, r) = heads[f][round];
                var settlement = settlements[s];
                var race = settlement.Races[r].Race;

                var rng = new Sfc32(Key(_seed, FactionPurpose, kingdom, faction.Slot, round));
                var (uWealth, uFamily, uServants, uSex, uAge, uKin, uKinAge) =
                    (rng.Next(), rng.Next(), rng.Next(), rng.Next(), rng.Next(), rng.Next(), rng.Next());

                var wealth = faction.Role == FactionRole.Ruling && round == 0
                    ? WealthLevel.Rich
                    : WealthOf(_parameters.FactionWealth, uWealth);
                var more = (int)Math.Min(FamilySize(uFamily) - 1, left[s][r]);
                left[s][r] -= more;
                var servants = Servants(settlement, left[s], wealth, uServants, faction.Type == FactionType.Race ? r : -1);

                var sex = HeadSex(1 + more, uSex);
                var age = Hashing.Between(minAge, maxAge, uAge);
                HouseholdKin? kin = null;
                if (house && first != null)
                {
                    // A branch of the house: its head is a child or a sibling of the head of the first household.
                    if (first.HeadHumanAge - BranchAgeGap >= minAge && uKin < BranchChildChance)
                    {
                        kin = new HouseholdKin(first.Id, HouseholdRole.Child);
                        age = Hashing.Between(minAge, first.HeadHumanAge - BranchAgeGap, uKinAge);
                    }
                    else
                    {
                        kin = new HouseholdKin(first.Id, HouseholdRole.Sibling);
                        age = Math.Clamp(first.HeadHumanAge + Hashing.Between(-SiblingAgeSpread, SiblingAgeSpread, uKinAge), minAge, maxAge);
                    }
                }

                var slot = households.Count;
                var headAge = AgeRules.AgeOf(_seed, kingdom, slot, 0, race, age);
                var humanAge = race.HumanAgeOf(headAge);
                var vocation = _vocations.OfFactionHead(faction, sex, humanAge, HeadVocationNumber(kingdom, slot));
                var surname = house && first != null ? first.Surname
                    : house && faction.Role == FactionRole.Ruling && rulingHouse != null ? rulingHouse
                    : Surname(kingdom, slot, race, surnames);
                surnames.Add(surname);

                var household = new Household
                {
                    Id = new HouseholdId(new KingdomId(kingdom), slot),
                    Settlement = settlement.Id,
                    Faction = faction.Id,
                    Race = race,
                    Wealth = wealth,
                    HeadVocation = vocation,
                    Surname = surname,
                    HeadSex = sex,
                    HeadAge = headAge,
                    HeadHumanAge = humanAge,
                    Family = 1 + more,
                    Servants = servants,
                    Kin = kin,
                };
                households.Add(household);
                first ??= household;
            }
        }

        // Steps 2 to 4: the other households, city by city, then town by town, then village by village, by rank.
        for (var s = 0; s < settlements.Count; s++)
        {
            var settlement = settlements[s];
            var levels = settlement.IsCity ? _parameters.CityWealth
                : settlement.IsTown ? _parameters.TownWealth
                : _parameters.VillageWealth;
            var hamlet = settlement.Hamlet.Coord;
            // map-generation.md 20.5: a wonder near the settlement makes more of its households well off.
            if (richer != null && richer.Contains(hamlet.Key))
            {
                var factor = Math.Max(0, wealthFactor);
                levels = levels with { Comfortable = levels.Comfortable * factor, Rich = levels.Rich * factor };
            }
            var place = places != null && places.TryGetValue(settlement.Id, out var known)
                ? known : new HouseholdPlace(VocationRules.TierOf(settlement), false);
            // The Prosperity of the Prospect and the wealth of the kingdom lean the weights.
            levels = Leaned(levels, LeanOf(place.Land?.Prosperity, kingdomWealth));
            var rng = new Sfc32(Hashing.Hash4(_seed, SettlementPurpose, hamlet.I, hamlet.J));
            while (left[s].Sum() > 0)
            {
                var (uRace, uWealth, uFamily, uServants, uSex, uAge, uShift) =
                    (rng.Next(), rng.Next(), rng.Next(), rng.Next(), rng.Next(), rng.Next(), rng.Next());

                var r = RaceOf(left[s], uRace);
                var race = settlement.Races[r].Race;
                var family = (int)Math.Min(FamilySize(uFamily), left[s][r]);
                left[s][r] -= family;
                var sex = HeadSex(family, uSex);
                var age = Hashing.Between(minAge, maxAge, uAge);

                var slot = households.Count;
                var headAge = AgeRules.AgeOf(_seed, kingdom, slot, 0, race, age);
                var humanAge = race.HumanAgeOf(headAge);

                // A first wealth, the vocation of the head from it, and the wealth as the land
                // around the place leaves it.
                var first = WealthOf(levels, uWealth);
                var vocation = _vocations.Fitting(first, place, sex, humanAge, HeadVocationNumber(kingdom, slot));
                var (wealth, fortune) = Shifted(first, vocation, place.Land, uShift);
                var servants = Servants(settlement, left[s], wealth, uServants, -1);
                var surname = Surname(kingdom, slot, race, surnames);
                surnames.Add(surname);
                households.Add(new Household
                {
                    Id = new HouseholdId(new KingdomId(kingdom), slot),
                    Settlement = settlement.Id,
                    Race = race,
                    Wealth = wealth,
                    HeadVocation = vocation,
                    Fortune = fortune,
                    Surname = surname,
                    HeadSex = sex,
                    HeadAge = headAge,
                    HeadHumanAge = humanAge,
                    Family = family,
                    Servants = servants,
                });
            }
        }

        return households;
    }

    /// <summary>
    /// The number that draws the vocation of the head of a household: the first number of the
    /// stream of its persons (section 7), which drew it when the persons were made.
    /// </summary>
    public double HeadVocationNumber(GridCoord kingdom, int slot) =>
        new Sfc32(Key(_seed, PersonRules.HouseholdPurpose, kingdom, slot, 0)).Next();

    /// <summary>
    /// How far the wealth weights of the households of no faction of a place lean: up on a
    /// Prospect of high Prosperity and in a rich kingdom, down on a poor one.
    /// </summary>
    /// <param name="prosperity">The Prosperity factor of the Prospect of the place; null where it is not known.</param>
    /// <param name="kingdomWealth">The index wealth of the kingdom, 0 to 1.</param>
    public double LeanOf(double? prosperity, double kingdomWealth)
    {
        var lean = 0.0;
        if (prosperity is { } p && double.IsFinite(p))
            lean += Math.Max(0, _parameters.ProsperityLean) * (2 * VocationRules.Ramp(p, _parameters.ProsperityLeanRange) - 1);
        if (double.IsFinite(kingdomWealth))
            lean += Math.Max(0, _parameters.KingdomLean) * (2 * Math.Clamp(kingdomWealth, 0, 1) - 1);
        return lean;
    }

    /// <summary>
    /// Wealth weights leaned: the weight of Common stays, each level above it is multiplied by
    /// 2^lean for every level it is above, and each level below it divided the same way.
    /// </summary>
    public static PerWealthLevel<double> Leaned(PerWealthLevel<double> weights, double lean)
    {
        if (lean == 0) return weights;
        double At(WealthLevel level) => weights[level] * Math.Pow(2, lean * (level.Value - WealthLevel.Common.Value));
        return new(At(WealthLevel.Destitute), At(WealthLevel.Poor), At(WealthLevel.Common), At(WealthLevel.Comfortable), At(WealthLevel.Rich));
    }

    /// <summary>
    /// The wealth of a household of no faction after the land around its place: one level above
    /// the first wealth by a chance that rises with the fit of the land for the vocation of its
    /// head above a half, one level below by a chance that rises as the fit falls under a half.
    /// Never above Rich or below Destitute, and not moved for a head without a vocation, for a
    /// vocation without a fit and where the land is not known.
    /// </summary>
    public (WealthLevel Wealth, HouseholdFortune? Fortune) Shifted(WealthLevel first, Vocation? vocation, PlaceLand? land, double u)
    {
        if (vocation == null || land?.FitOf(vocation) is not { } fit) return (first, null);
        var up = Math.Clamp(_parameters.WealthUpChance, 0, 1) * Math.Max(0, 2 * fit - 1);
        var down = Math.Clamp(_parameters.WealthDownChance, 0, 1) * Math.Max(0, 1 - 2 * fit);
        var step = u < up ? 1 : u >= 1 - down ? -1 : 0;
        var levels = WealthLevel.All;
        var to = levels.FirstOrDefault(l => l.Value == first.Value + step);
        if (step == 0 || to == null) return (first, null);
        return (to, new HouseholdFortune(step > 0, VocationRules.BestMain(vocation, land.ResourceFits)));
    }

    /// <summary>
    /// The heads of the households of the factions: for each faction, the settlement and the
    /// race of each of its households, as indexes. A faction looks at its seat for its lead race
    /// first, then in the other settlements by rank; then, unless it is of the type Race,
    /// for any race the same way. Every faction gets its first head before any gets a second in
    /// the same pass, and a later household of a house keeps the race of the first.
    /// </summary>
    private List<(int Settlement, int Race)>[] Heads(
        IReadOnlyList<Faction> factions, IReadOnlyList<Settlement> settlements, long[][] left)
    {
        var heads = new List<(int Settlement, int Race)>[factions.Count];
        var seats = new int[factions.Count];
        for (var f = 0; f < factions.Count; f++)
        {
            heads[f] = [];
            seats[f] = -1;
            if (factions[f].Seat is { } seat)
                for (var s = 0; s < settlements.Count && seats[f] < 0; s++)
                    if (settlements[s].Hamlet == seat) seats[f] = s;
        }

        var rounds = Math.Max(0, _parameters.FactionHouseholds);
        foreach (var (atSeat, leadRace) in new[] { (true, true), (false, true), (true, false), (false, false) })
            for (var round = 0; round < rounds; round++)
                for (var f = 0; f < factions.Count; f++)
                {
                    if (heads[f].Count != round) continue;
                    var faction = factions[f];
                    var kept = round > 0 && faction.Type == FactionType.Family
                        ? settlements[heads[f][0].Settlement].Races[heads[f][0].Race].Race
                        : null;
                    if (!leadRace && (kept != null || faction.Type == FactionType.Race)) continue;
                    var wanted = leadRace ? kept ?? faction.LeadRace : null;

                    for (var s = 0; s < settlements.Count; s++)
                    {
                        if (atSeat != (s == seats[f])) continue;
                        var r = wanted is { } race ? IndexOf(settlements[s], race, left[s]) : MostLeft(left[s]);
                        if (r < 0) continue;
                        left[s][r]--;
                        heads[f].Add((s, r));
                        break;
                    }
                }
        return heads;
    }

    /// <summary>The index of a race in the list of a settlement when a person of it is left; −1 otherwise.</summary>
    private static int IndexOf(Settlement settlement, Race race, long[] left)
    {
        for (var r = 0; r < settlement.Races.Count; r++)
            if (left[r] > 0 && settlement.Races[r].Race == race) return r;
        return -1;
    }

    /// <summary>The index of the race with the most persons left, the first of equals; −1 when nobody is left.</summary>
    private static int MostLeft(long[] left)
    {
        var best = -1;
        for (var r = 0; r < left.Length; r++)
            if (left[r] > 0 && (best < 0 || left[r] > left[best])) best = r;
        return best;
    }

    /// <summary>A race by the persons it has left. Somebody must be left.</summary>
    private static int RaceOf(long[] left, double u)
    {
        var target = u * left.Sum();
        var sum = 0.0;
        var last = 0;
        for (var r = 0; r < left.Length; r++)
        {
            if (left[r] <= 0) continue;
            sum += left[r];
            last = r;
            if (target < sum) return r;
        }
        return last;
    }

    /// <summary>The size of a family by the weights of the Parameter Set: 1 when no size has a weight.</summary>
    public int FamilySize(double u)
    {
        var weights = _parameters.FamilySizeWeights;
        var total = 0.0;
        foreach (var w in weights) total += Weight(w);
        if (!(total > 0)) return 1;
        var target = u * total;
        var sum = 0.0;
        var last = 1;
        for (var i = 0; i < weights.Count; i++)
        {
            var w = Weight(weights[i]);
            if (!(w > 0)) continue;
            sum += w;
            last = i + 1;
            if (target < sum) return last;
        }
        return last;
    }

    /// <summary>A wealth level by its weights: Common when no level has a weight.</summary>
    public static WealthLevel WealthOf(PerWealthLevel<double> weights, double u)
    {
        var levels = WealthLevel.All;
        var total = 0.0;
        foreach (var level in levels) total += Weight(weights[level]);
        if (!(total > 0)) return WealthLevel.Common;
        var target = u * total;
        var sum = 0.0;
        var last = WealthLevel.Common;
        foreach (var level in levels)
        {
            var w = Weight(weights[level]);
            if (!(w > 0)) continue;
            sum += w;
            last = level;
            if (target < sum) return level;
        }
        return last;
    }

    private static double Weight(double w) => double.IsFinite(w) && w > 0 ? w : 0;

    /// <summary>
    /// The sex of the head of a household: a man by the male head chance in a family of two or
    /// more. A person who is alone in its family is a woman by the female share.
    /// </summary>
    public Sex HeadSex(int family, double u) =>
        family >= 2 ? (u < _parameters.MaleHeadChance ? Sex.Male : Sex.Female) : SexOf(u, _parameters.FemaleShare);

    /// <summary>A sex that is drawn: a woman below the female share, a man above it.</summary>
    public static Sex SexOf(double u, double femaleShare) => u < femaleShare ? Sex.Female : Sex.Male;

    /// <summary>
    /// The servants of a household: as many as its wealth wants and the settlement has left,
    /// each from the race with the most persons left, or from one race only.
    /// </summary>
    private List<RacePersons> Servants(Settlement settlement, long[] left, WealthLevel wealth, double u, int onlyRace)
    {
        var range = _parameters.Servants[wealth];
        var wanted = Hashing.Between(Math.Max(0, range.Min), Math.Max(0, range.Max), u);
        if (wanted == 0) return [];
        var taken = new long[left.Length];
        for (var i = 0; i < wanted; i++)
        {
            var r = onlyRace >= 0 ? (left[onlyRace] > 0 ? onlyRace : -1) : MostLeft(left);
            if (r < 0) break;
            left[r]--;
            taken[r]++;
        }
        var servants = new List<RacePersons>();
        for (var r = 0; r < taken.Length; r++)
            if (taken[r] > 0) servants.Add(new RacePersons(settlement.Races[r].Race, taken[r]));
        return servants;
    }

    /// <summary>The name style of a race.</summary>
    public static NameStyle StyleOf(Race race) => race.NameStyle;

    /// <summary>The surname of a household, in the name style of its race: one that no earlier household of the kingdom has, where the stream gives one.</summary>
    private string Surname(GridCoord kingdom, int slot, Race race, HashSet<string> taken) =>
        KingdomNameRules.Surname(StyleOf(race), new Sfc32(Key(_seed, SurnamePurpose, kingdom, slot, 0)), taken.Contains);
}
