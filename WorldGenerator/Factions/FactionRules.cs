using model;
using WorldGenerator.Basics;
using WorldGenerator.Races;

namespace WorldGenerator.Factions;

/// <summary>A land hamlet as the factions read it: its final biome and resources, its county and the Supernatural field.</summary>
public readonly record struct FactionHamlet(
    double AreaKm2, Biome Biome, Elevation CountyElevation, HamletResources Resources, double Supernatural);

/// <summary>A Prospect as the factions read it.</summary>
/// <param name="Races">The races of a settlement on the Prospect, as indexes into <see cref="PopulationRules.Races"/>.</param>
/// <param name="Around">The hamlet of the Prospect and its neighbouring land hamlets of the kingdom, as indexes into the land hamlets.</param>
/// <param name="LocalPersons">Per race of the kingdom, in the order of <see cref="KingdomRaces.Races"/>: the persons of the race on the hamlets around the Prospect.</param>
public sealed record FactionProspect(Prospect Prospect, int[] Races, int[] Around, double[] LocalPersons);

/// <summary>
/// How the factions read a kingdom (society-generation.md section 4.3): the indices from 0 to 1,
/// and the plain numbers the fits of the lesser factions read.
/// </summary>
public sealed class FactionReading
{
    /// <summary>The area-weighted mean amount of each resource over the land, by resource index.</summary>
    public required double[] Mean { get; init; }
    /// <summary>The share of the land area with a listed amount of each resource, by resource index.</summary>
    public required double[] Listed { get; init; }
    /// <summary>The persons of the kingdom, not rounded.</summary>
    public required double Persons { get; init; }
    /// <summary>The Prospects on show with a harbour or a navigable river mouth.</summary>
    public required int Harbours { get; init; }
    /// <summary>The best Trade factor of a Prospect on show.</summary>
    public required double BestTradeFactor { get; init; }
    /// <summary>A Prospect for a city is on show.</summary>
    public required bool HasCity { get; init; }

    public required double Grain { get; init; }
    public required double Herd { get; init; }
    public required double Open { get; init; }
    public required double Forest { get; init; }
    public required double Cold { get; init; }
    public required double Dry { get; init; }
    public required double Rough { get; init; }
    public required double Trade { get; init; }
    public required double Wealth { get; init; }
    public required double Urban { get; init; }
    public required double Ore { get; init; }
    public required double Precious { get; init; }
    public required double Arcane { get; init; }
    public required double People { get; init; }
    public required double Small { get; init; }
    public required double Mixed { get; init; }
    public required double Poor { get; init; }
    public required double Uneven { get; init; }

    public double MeanOf(Resource resource) => Mean[resource.Index];
    public double ListedOf(Resource resource) => Listed[resource.Index];
}

/// <summary>The terms of the tension of a kingdom, each 0 to 1 (society-generation.md section 4.5).</summary>
public readonly record struct TensionTerms(double Contest, double RoughLand, double RivalSeat, double PreciousFinds, double PoorLand);

/// <summary>The working data behind the factions of a kingdom.</summary>
public sealed class FactionWork
{
    public static FactionWork None { get; } = new() { Reading = null, Fits = [], Terms = default, Tension = 0, Factions = [] };

    /// <summary>How the kingdom was read; null in a kingdom without persons.</summary>
    public required FactionReading? Reading { get; init; }
    /// <summary>The fit of each type as the ruler, by the index of the <see cref="FactionType"/>.</summary>
    public required double[] Fits { get; init; }
    public required TensionTerms Terms { get; init; }
    /// <summary>The tension of the kingdom, without its random part.</summary>
    public required double Tension { get; init; }
    /// <summary>The factions of the kingdom, by slot.</summary>
    public required IReadOnlyList<Faction> Factions { get; init; }

    /// <summary>The ruling faction; null in a kingdom without persons.</summary>
    public Faction? Ruling => Factions.FirstOrDefault(f => f.Role == FactionRole.Ruling);
}

/// <summary>A kind of lesser faction (society-generation.md section 4.7).</summary>
/// <param name="Vocations">The vocations the kind gathers.</param>
/// <param name="SeatResources">The resources that pull its seat to a Prospect.</param>
/// <param name="OnWater">Its seat wants a harbour, a river mouth or a navigable river.</param>
public sealed record LesserKind(
    string Id, string Name, FactionType Type, Vocation[] Vocations, Resource[] SeatResources, bool OnWater, Func<FactionReading, double> Fit);

/// <summary>
/// The factions of a kingdom (society-generation.md section 4): one ruling faction, an opposition
/// where the tension of the kingdom is high, and the lesser factions that fit it. A pure function
/// of the kingdom's own land, races and Prospects; nothing is read from another kingdom.
/// </summary>
public sealed class FactionRules
{
    /// <summary>Hash purpose of the draw for the ruling faction.</summary>
    public const uint RulingPurpose = 0x4b01;
    /// <summary>Hash purpose of the random part of the tension.</summary>
    public const uint TensionPurpose = 0x4b02;
    /// <summary>Hash purpose of the draw for the opposition.</summary>
    public const uint OppositionPurpose = 0x4b03;
    /// <summary>Hash purpose of the random part of the fits of the lesser factions.</summary>
    public const uint LesserPurpose = 0x4b04;
    /// <summary>Hash purpose of the draws for the lead races of the lesser factions.</summary>
    public const uint LesserRacePurpose = 0x4b05;
    /// <summary>Hash purpose of the draws for the colors of the factions.</summary>
    public const uint ColorPurpose = 0x4b06;

    /// <summary>The id of the kind Enclave: its fit comes from the races, not from the land.</summary>
    public const string EnclaveKind = "enclave";

    /// <summary>A river mouth this large, in hamlets drained, counts as a harbour: the river is navigable.</summary>
    private const double NavigableMouth = 8;

    private static readonly int Types = FactionType.All.Count;

    private static readonly Biome[] OpenBiomes =
        [Biome.ColdSteppe, Biome.TemperateGrassland, Biome.Savanna, Biome.ColdDesert, Biome.HotDesert, Biome.ThornScrub, Biome.Tundra];
    private static readonly Biome[] ForestBiomes =
    [
        Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest,
        Biome.TropicalDryForest, Biome.TropicalRainForest, Biome.Mangrove, Biome.WoodlandAndShrubland,
    ];
    private static readonly Biome[] ColdBiomes = [Biome.IceAndSnow, Biome.Tundra, Biome.BorealForest];
    private static readonly Biome[] DryBiomes = [Biome.HotDesert, Biome.ColdDesert, Biome.ColdSteppe, Biome.ThornScrub];

    private static readonly Resource[] OreResources =
    [
        Resource.IronOre, Resource.CopperOre, Resource.Tin, Resource.SilverAndLead, Resource.Gold,
        Resource.GemsAndPearls, Resource.Salt,
    ];
    private static readonly Resource[] PreciousResources = [Resource.SilverAndLead, Resource.Gold, Resource.GemsAndPearls];

    /// <summary>
    /// The kinds of lesser faction, in the order their random numbers are taken in. Fifteen are
    /// guilds of one trade. The merchants have a floor in a kingdom with a city and the four
    /// trades of primary production a factor of 0.9.
    /// </summary>
    public static IReadOnlyList<LesserKind> Kinds { get; } =
    [
        new("merchants", "Merchants' guild", FactionType.Vocation, [Vocation.Merchant, Vocation.Shopkeeper, Vocation.Carter], [], false,
            r => (0.4 + 0.6 * (0.65 * r.Trade + 0.35 * r.Wealth)) * City(r)),
        new("miners", "Miners' guild", FactionType.Vocation, [Vocation.Miner, Vocation.Quarryman, Vocation.Smelter],
            [Resource.IronOre, Resource.CopperOre, Resource.Tin, Resource.SilverAndLead, Resource.Gold, Resource.GemsAndPearls], false,
            r => 0.9 * r.Ore),
        new("smiths", "Smiths' guild", FactionType.Vocation, [Vocation.Smith, Vocation.Artificer], [Resource.IronOre], false,
            r => Ramp(r.ListedOf(Resource.IronOre), 0.02, 0.08) * (0.5 + 0.5 * Ramp(r.MeanOf(Resource.Fuel), 0.33, 0.6)) * City(r)),
        new("mariners", "Mariners' guild", FactionType.Vocation, [Vocation.Sailor, Vocation.Fisher, Vocation.Shipwright], [Resource.Fish], true,
            r => Ramp(r.Harbours, 0, 3) * (0.5 + 0.5 * Ramp(r.MeanOf(Resource.Fish), 0.28, 0.41))),
        new("clothiers", "Clothiers' guild", FactionType.Vocation, [Vocation.Weaver, Vocation.Tailor, Vocation.Tanner, Vocation.Leatherworker],
            [Resource.Fibre, Resource.Dyes], false,
            r => (0.5 * Ramp(r.MeanOf(Resource.Fibre), 0.2, 0.47) + 0.3 * Ramp(r.MeanOf(Resource.Dyes), 0.03, 0.17)
                  + 0.2 * Ramp(r.MeanOf(Resource.Livestock), 0.33, 0.53)) * City(r)),
        new("builders", "Builders' guild", FactionType.Vocation, [Vocation.Mason, Vocation.Carpenter], [Resource.Stone, Resource.Timber], false,
            r => (0.6 * Ramp(r.MeanOf(Resource.Stone), 0.04, 0.22) + 0.4 * Ramp(r.MeanOf(Resource.Timber), 0.3, 0.65))
                 * City(r) * (0.5 + 0.5 * r.Urban)),
        new("salters", "Salters' guild", FactionType.Vocation, [Vocation.Salter], [Resource.Salt], false,
            r => 0.9 * Ramp(r.ListedOf(Resource.Salt), 0, 0.04)),
        new("caravaneers", "Caravan company", FactionType.Vocation, [Vocation.Carter, Vocation.Merchant, Vocation.Innkeeper],
            [Resource.HorsesAndPackAnimals], false,
            r => r.Dry * Ramp(r.MeanOf(Resource.HorsesAndPackAnimals), 0.22, 0.4) * (0.5 + 0.5 * Ramp(r.BestTradeFactor, 0.5, 1))),
        new("foresters", "Foresters' guild", FactionType.Vocation, [Vocation.Forester, Vocation.Hunter, Vocation.CharcoalBurner],
            [Resource.Timber, Resource.FursAndIvory], false,
            r => 0.9 * (0.5 * Ramp(r.MeanOf(Resource.Timber), 0.3, 0.65) + 0.5 * Ramp(r.MeanOf(Resource.FursAndIvory), 0.02, 0.21))),
        new("drovers", "Drovers' guild", FactionType.Vocation, [Vocation.Herder, Vocation.Butcher],
            [Resource.Livestock, Resource.HorsesAndPackAnimals], false,
            r => 0.9 * r.Herd * r.Open),
        new("apothecaries", "Apothecaries' guild", FactionType.Vocation, [Vocation.Healer, Vocation.Alchemist],
            [Resource.Herbs, Resource.Reagents, Resource.Spices], false,
            r => 0.4 * Ramp(r.MeanOf(Resource.Herbs), 0.3, 0.52) + 0.3 * Ramp(r.MeanOf(Resource.Reagents), 0, 0.015)
                 + 0.3 * Ramp(r.MeanOf(Resource.Spices), 0, 0.12)),
        new("victuallers", "Victuallers' guild", FactionType.Vocation, [Vocation.Miller, Vocation.Baker, Vocation.Brewer, Vocation.Innkeeper],
            [Resource.Grain, Resource.Orchard], false,
            r => (0.5 * r.Grain + 0.5 * Ramp(r.MeanOf(Resource.Orchard), 0.22, 0.56)) * r.Urban * City(r)),
        new("goldsmiths", "Goldsmiths' guild", FactionType.Vocation, [Vocation.Jeweller],
            [Resource.Gold, Resource.SilverAndLead, Resource.GemsAndPearls], false,
            r => r.Precious * (0.5 + 0.5 * r.Wealth) * City(r)),
        new("freeCompany", "Free company", FactionType.Vocation, [Vocation.Soldier, Vocation.Guard], [], false,
            r => 0.5 * r.Rough + 0.5 * r.Poor),
        new("thieves", "Thieves' guild", FactionType.Vocation, [Vocation.Thief, Vocation.Beggar], [], false,
            r => r.Wealth * r.Urban * (0.5 + 0.5 * r.Uneven) * City(r)),
        new("order", "Order", FactionType.Belief, [Vocation.Priest, Vocation.Scribe, Vocation.Healer], [], false,
            r => 0.35 + 0.65 * Math.Max(r.Arcane, 0.6 * r.Poor)),
        new("circle", "Circle", FactionType.Magic, [Vocation.Mage, Vocation.Alchemist, Vocation.Seer], [Resource.ArcaneMaterials], false,
            r => r.Arcane),
        new("greatHouse", "Great house", FactionType.Family, [Vocation.Noble], [], false,
            r => 0.8 * (0.6 * r.Grain + 0.4 * r.People)),
        new("charteredTown", "Chartered town", FactionType.Place, [], [], false,
            r => r.Urban * (0.4 + 0.6 * r.Trade)),
        new(EnclaveKind, "Enclave", FactionType.Race, [], [], false, _ => 0),
    ];

    /// <summary>The name of a kind of lesser faction; the id itself for an id that is not a kind.</summary>
    public static string KindName(string id) => Kinds.FirstOrDefault(k => k.Id == id)?.Name ?? id;

    private readonly FactionParameters _parameters;
    private readonly double _minorityBoost;
    private readonly Race[] _races;
    /// <summary>The colors, in the order of <see cref="Color.All"/>, with their lightness.</summary>
    private readonly (Color Color, double Lightness)[] _colors;
    /// <summary>Per race, per color of <see cref="_colors"/>: the place of the color among the favourite colors of the race from 1, or 0.</summary>
    private readonly int[][] _favourite;
    private readonly uint _seed;

    /// <param name="seed">The seed of the foundation: it gives the draws.</param>
    public FactionRules(ParameterSet parameters, uint seed = 0)
    {
        _parameters = parameters.Planning.Factions;
        _minorityBoost = Math.Max(0, parameters.Planning.Population.MinorityBoost);
        _races = [.. Race.All];
        // A color whose hex is not #rrggbb has no lightness and is left out.
        _colors = Color.All
            .Select(c => (Color: c, Known: TryLightness(c.Hex, out var lightness), Lightness: lightness))
            .Where(c => c.Known)
            .Select(c => (c.Color, c.Lightness))
            .ToArray();
        _favourite = _races
            .Select(r =>
            {
                // The place of a color that is listed twice is its first one.
                var favourites = r.FavouriteColors.Where(f => Array.Exists(_colors, c => c.Color == f)).Distinct().ToArray();
                return _colors.Select(c => Array.IndexOf(favourites, c.Color) + 1).ToArray();
            })
            .ToArray();
        _seed = seed;
    }

    /// <summary>4.3 How the factions read a kingdom.</summary>
    public FactionReading Read(IReadOnlyList<FactionHamlet> land, KingdomRaces races, IReadOnlyList<FactionProspect> prospects)
    {
        var ranges = _parameters.Indices;
        var mean = new double[Resource.All.Count];
        var listed = new double[Resource.All.Count];
        double area = 0, open = 0, forest = 0, cold = 0, dry = 0, hills = 0, mountains = 0, arcane = 0;
        foreach (var hamlet in land)
        {
            var a = Math.Max(0, hamlet.AreaKm2);
            area += a;
            for (var k = 0; k < mean.Length; k++)
            {
                var amount = hamlet.Resources.Amounts[k].Amount;
                mean[k] += a * amount;
                if (amount >= ResourceAmount.ListedAmount) listed[k] += a;
            }
            if (Array.IndexOf(OpenBiomes, hamlet.Biome) >= 0) open += a;
            if (Array.IndexOf(ForestBiomes, hamlet.Biome) >= 0) forest += a;
            if (Array.IndexOf(ColdBiomes, hamlet.Biome) >= 0) cold += a;
            if (Array.IndexOf(DryBiomes, hamlet.Biome) >= 0) dry += a;
            if (hamlet.CountyElevation == Elevation.Hills) hills += a;
            if (hamlet.CountyElevation == Elevation.Mountains) mountains += a;
            arcane += a * Math.Clamp((hamlet.Supernatural - 60) / 40, 0, 1);
        }
        if (area > 0)
        {
            for (var k = 0; k < mean.Length; k++)
            {
                mean[k] /= area;
                listed[k] /= area;
            }
            open /= area; forest /= area; cold /= area; dry /= area; hills /= area; mountains /= area; arcane /= area;
        }

        var persons = races.Persons.Sum();
        var largest = persons > 0 ? races.Persons.Max() / persons : 1;

        int onShow = 0, rich = 0, poor = 0, harbours = 0;
        double bestTrade = 0, prosperitySum = 0, highest = double.NegativeInfinity, lowest = double.PositiveInfinity;
        var city = false;
        foreach (var p in prospects)
        {
            var prospect = p.Prospect;
            prosperitySum += prospect.Factors.Prosperity;
            if (!prospect.OnShow) continue;
            onShow++;
            if (prospect.Class == ProspectClass.Rich) rich++;
            if (prospect.Class == ProspectClass.Poor) poor++;
            if (OnHarbour(prospect)) harbours++;
            if (prospect.ForCity) city = true;
            bestTrade = Math.Max(bestTrade, prospect.Factors.Trade);
            highest = Math.Max(highest, prospect.Factors.Prosperity);
            lowest = Math.Min(lowest, prospect.Factors.Prosperity);
        }
        var prosperity = prospects.Count > 0 ? prosperitySum / prospects.Count : 0;

        double ListedSum(Resource[] resources)
        {
            var sum = 0.0;
            foreach (var r in resources) sum += listed[r.Index];
            return sum;
        }

        return new FactionReading
        {
            Mean = mean,
            Listed = listed,
            Persons = persons,
            Harbours = harbours,
            BestTradeFactor = bestTrade,
            HasCity = city,
            Grain = Ramp(mean[Resource.Grain.Index], ranges.Grain),
            Herd = 0.5 * Ramp(mean[Resource.Livestock.Index], ranges.Livestock)
                 + 0.5 * Ramp(mean[Resource.HorsesAndPackAnimals.Index], ranges.Horses),
            Open = Ramp(open, ranges.OpenLand),
            Forest = Ramp(forest, ranges.Forest),
            Cold = Ramp(cold, ranges.ColdLand),
            Dry = Ramp(dry, ranges.DryLand),
            Rough = Ramp(hills + 1.5 * mountains, ranges.RoughLand),
            Trade = 0.5 * Ramp(bestTrade, ranges.TradeFactor) + 0.5 * Ramp(harbours, ranges.Harbours),
            Wealth = 0.5 * Ramp(prosperity, ranges.Prosperity) + 0.5 * Ramp(rich, ranges.RichProspects),
            Urban = Ramp(onShow, ranges.ProspectsOnShow),
            Ore = Ramp(ListedSum(OreResources), ranges.Ore),
            Precious = Ramp(ListedSum(PreciousResources), ranges.Precious),
            Arcane = Ramp(arcane, ranges.Supernatural),
            People = Ramp(persons, ranges.Persons),
            Small = 1 - Ramp(persons, ranges.SmallKingdom),
            Mixed = 1 - Ramp(largest, ranges.LargestRace),
            Poor = onShow > 0 ? Ramp((double)poor / onShow, ranges.PoorProspects) : 0,
            Uneven = onShow > 1 ? Ramp(highest - lowest, ranges.UnevenProsperity) : 0,
        };
    }

    /// <summary>4.4 The fit of the land for each type as the ruler, by <see cref="FactionType"/>, each 0 to 1.</summary>
    public double[] Fits(FactionReading r)
    {
        var b = _parameters.BaseFit;
        static double From(double baseFit, double land) => Math.Clamp(baseFit, 0, 1) + (1 - Math.Clamp(baseFit, 0, 1)) * Math.Clamp(land, 0, 1);

        var fits = new double[Types];
        fits[FactionType.Family.Index] = From(b.Family, 0.5 * r.Grain + 0.3 * r.People + 0.2 * (1 - r.Rough));
        fits[FactionType.Race.Index] = From(b.Race,
            Max(r.Herd * r.Open, 0.6 * r.Rough + 0.4 * r.Forest * (1 - r.Grain), 0.8 * r.Small));
        fits[FactionType.Vocation.Index] = From(b.Vocation, r.Trade * (0.4 + 0.6 * r.Wealth) * (0.5 + 0.5 * r.Urban));
        fits[FactionType.Belief.Index] = From(b.Belief, 0.5 * r.Arcane + 0.15 * r.Mixed + 0.3 * r.Poor * (1 - r.Trade));
        fits[FactionType.Magic.Index] = From(b.Magic, 0.8 * r.Arcane * r.Arcane * r.Arcane);
        fits[FactionType.Place.Index] = From(b.Place,
            Math.Max(Max(r.Urban * r.Trade, 0.8 * r.Small, 0.7 * r.Rough * (1 - r.People)), 0.6 * r.Cold));
        return fits;
    }

    /// <summary>
    /// 4.4 to 4.7 The factions of a kingdom: its ruling faction, its opposition when the tension is
    /// high enough, and its lesser factions. A kingdom without persons has none.
    /// </summary>
    /// <param name="kingdom">The kingdom: the identity the draws are seeded from.</param>
    /// <param name="land">The land hamlets of the kingdom in their final form.</param>
    /// <param name="races">The races of the kingdom and how they share its land.</param>
    /// <param name="prospects">The Prospects of the kingdom, in their order.</param>
    public FactionWork Build(
        GridCoord kingdom, IReadOnlyList<FactionHamlet> land, KingdomRaces races, IReadOnlyList<FactionProspect> prospects)
    {
        var persons = races.Persons.Sum();
        if (races.Races.Length == 0 || !(persons > 0)) return FactionWork.None;

        var reading = Read(land, races, prospects);
        var fits = Fits(reading);

        // The races of the kingdom in the order of the list of races, with their share and their standing.
        var members = races.Races.OrderBy(k => k).ToArray();
        int Largest() => members.OrderByDescending(k => races.Persons[k]).ThenBy(k => k).First();
        double Share(int race) => races.Persons[race] / persons;
        double Lean(int race, FactionType type) => Math.Max(0, _races[race].FactionLeaning[type]) / 3;

        // 4.4 The ruling faction: the lead race and the type are drawn together.
        var weights = new double[members.Length, Types];
        var typeWeight = new double[Types];
        var total = 0.0;
        for (var m = 0; m < members.Length; m++)
            for (var t = 0; t < Types; t++)
            {
                var w = Pow(Share(members[m]), _parameters.RacePower) * Lean(members[m], FactionType.All[t]) * Pow(fits[t], _parameters.Sharpness);
                weights[m, t] = w;
                typeWeight[t] += w;
                total += w;
            }

        int leadRace;
        FactionType rulingType;
        if (total > 0)
        {
            var at = Draw(weights, total, Hashing.Unit(_seed, RulingPurpose, kingdom.I, kingdom.J));
            leadRace = members[at / Types];
            rulingType = FactionType.All[at % Types];
        }
        else
        {
            // No race leans to any type: the largest race and the type with the best fit.
            leadRace = Largest();
            rulingType = FactionType.All[Array.IndexOf(fits, fits.Max())];
        }

        // 4.5 The tension.
        var onShow = prospects.Where(p => p.Prospect.OnShow).ToArray();
        var best = Best(onShow, p => p.Prospect.Score);
        var rivalSeat = 0.0;
        if (best != null && best.Prospect.Score > 0)
            foreach (var p in onShow)
            {
                if (ReferenceEquals(p, best)) continue;
                var km = p.Prospect.Spot.DistanceTo(best.Prospect.Spot) / 1000;
                rivalSeat = Math.Max(rivalSeat, Ramp(p.Prospect.Score / best.Prospect.Score, 0.8, 1) * Ramp(km, 40, 100));
            }
        var terms = new TensionTerms(
            Contest: total > 0 ? Ramp(1 - typeWeight[rulingType.Index] / total, 0.4, 0.9) : 0,
            RoughLand: reading.Rough,
            RivalSeat: rivalSeat,
            PreciousFinds: reading.Precious,
            PoorLand: 0.5 * reading.Poor + 0.5 * reading.Uneven);
        var tw = _parameters.Tension;
        double[] weighted =
        [
            Math.Max(0, tw.Contest) * terms.Contest,
            Math.Max(0, tw.RoughLand) * terms.RoughLand,
            Math.Max(0, tw.RivalSeat) * terms.RivalSeat,
            Math.Max(0, tw.PreciousFinds) * terms.PreciousFinds,
            Math.Max(0, tw.PoorLand) * terms.PoorLand,
        ];
        var tension = weighted.Sum();

        var rulingSeat = Best(onShow.Where(p => Array.IndexOf(p.Races, leadRace) >= 0), p => p.Prospect.Score) ?? best;
        // 4.9 Every faction takes its colors as it is made, so the colors are drawn in the order of the slots.
        var colors = new ColorDraw(this, kingdom);
        var rulingColors = colors.Next(_races[leadRace]);
        var factions = new List<Faction>
        {
            new()
            {
                Id = new FactionId(new KingdomId(kingdom), Faction.RulingSlot),
                Role = FactionRole.Ruling,
                Type = rulingType,
                Form = FormOf(rulingType, FactionRole.Ruling, reading),
                LeadRace = _races[leadRace],
                Seat = SeatOf(rulingSeat),
                Grip = Math.Clamp(1 - tension, 0, 1),
                MainColor = rulingColors.Main,
                SecondaryColor = rulingColors.Secondary,
            },
        };

        // 4.6 The opposition.
        string? oppositionKind = null;
        var jitter = (Hashing.Unit(_seed, TensionPurpose, kingdom.I, kingdom.J) - 0.5) * Math.Max(0, _parameters.TensionJitter);
        if (persons >= _parameters.OppositionMinPersons && tension + jitter >= _parameters.OppositionTension)
        {
            var favour = _parameters.Favour;
            var against = new double[members.Length, Types];
            var sum = 0.0;
            for (var t = 0; t < Types; t++)
            {
                var type = FactionType.All[t];
                if (type == FactionType.Magic && reading.Arcane < 0.3) continue;
                var ground = weighted[0] * fits[t]
                    + weighted[1] * favour.RoughLand[type] / 2
                    + weighted[2] * favour.RivalSeat[type] / 2
                    + weighted[3] * favour.PreciousFinds[type] / 2
                    + weighted[4] * favour.PoorLand[type] / 2;
                var cleavage = Math.Max(0, _parameters.Cleavage[rulingType][type]);
                for (var m = 0; m < members.Length; m++)
                {
                    // A people does not oppose a ruler of its own people as a people.
                    if (type == FactionType.Race && members[m] == leadRace) continue;
                    var w = Share(members[m]) * Lean(members[m], type) * cleavage * Math.Max(0, ground);
                    against[m, t] = w;
                    sum += w;
                }
            }
            if (sum > 0)
            {
                var at = Draw(against, sum, Hashing.Unit(_seed, OppositionPurpose, kingdom.I, kingdom.J));
                var race = members[at / Types];
                var type = FactionType.All[at % Types];

                // A guild in opposition is the guild of the trade that fits the kingdom best.
                LesserKind? trade = null;
                if (type == FactionType.Vocation)
                {
                    var bestFit = double.NegativeInfinity;
                    foreach (var kind in Kinds)
                    {
                        if (kind.Type != FactionType.Vocation || !Exists(kind)) continue;
                        var fit = kind.Fit(reading);
                        if (fit > bestFit) (bestFit, trade) = (fit, kind);
                    }
                    oppositionKind = trade?.Id;
                }

                var rulingSpot = rulingSeat?.Prospect.Spot;
                double Far(FactionProspect p) => p.Prospect.Score
                    * (0.5 + 0.5 * Ramp(rulingSpot is { } spot ? p.Prospect.Spot.DistanceTo(spot) / 1000 : 0, 20, 80));
                var others = onShow.Where(p => !ReferenceEquals(p, rulingSeat)).ToArray();
                var seat = Best(others.Where(p => Array.IndexOf(p.Races, race) >= 0), Far) ?? Best(others, Far) ?? rulingSeat;

                var ground = OppositionGround.All[Array.IndexOf(weighted, weighted.Max())];
                var oppositionColors = colors.Next(_races[race]);
                factions.Add(new Faction
                {
                    Id = new FactionId(new KingdomId(kingdom), Faction.OppositionSlot),
                    Role = FactionRole.Opposition,
                    Type = type,
                    Form = FormOf(type, FactionRole.Opposition, reading),
                    LeadRace = _races[race],
                    Seat = SeatOf(seat),
                    Kind = trade?.Id,
                    Vocations = VocationsOf(trade),
                    Ground = ground,
                    Grip = Math.Clamp(tension, 0, 1),
                    MainColor = oppositionColors.Main,
                    SecondaryColor = oppositionColors.Secondary,
                });
            }
        }

        // 4.7 The lesser factions.
        var slots = Math.Min(Math.Max(0, _parameters.MaxLesserFactions),
            (int)Math.Floor(persons / Math.Max(1, _parameters.PersonsPerLesserFaction)));
        var enclave = EnclaveOf(members, races, leadRace);
        var rng = new Sfc32(Hashing.Hash4(_seed, LesserPurpose, kingdom.I, kingdom.J));
        var candidates = new List<(LesserKind Kind, double Fit, double Jittered, int Order)>();
        for (var k = 0; k < Kinds.Count; k++)
        {
            // One number per kind, also for a kind that cannot be taken.
            var u = rng.Next();
            var kind = Kinds[k];
            if (!Exists(kind)) continue;
            var fit = kind.Id == EnclaveKind ? enclave.Fit : kind.Fit(reading);
            candidates.Add((kind, fit, fit + (u - 0.5) * Math.Max(0, _parameters.LesserJitter), k));
        }

        var raceRng = new Sfc32(Hashing.Hash4(_seed, LesserRacePurpose, kingdom.I, kingdom.J));
        var seen = new HashSet<FactionType>();
        var slot = Faction.FirstLesserSlot;
        foreach (var (kind, fit, jittered, _) in candidates.OrderByDescending(c => c.Jittered).ThenBy(c => c.Order))
        {
            if (slot - Faction.FirstLesserSlot >= slots || jittered < _parameters.LesserFit) break;
            // One lesser faction of each type but Vocation.
            if (kind.Type != FactionType.Vocation && seen.Contains(kind.Type)) continue;
            // The ruler is that council or that circle already.
            if (kind.Type == rulingType && kind.Type.In(FactionType.Place, FactionType.Magic)) continue;
            // The guild in opposition is not also a lesser faction.
            if (kind.Id == oppositionKind) continue;
            if (kind.Id == EnclaveKind && enclave.Race < 0) continue;
            seen.Add(kind.Type);

            int race;
            FactionProspect? seat;
            if (kind.Id == EnclaveKind)
            {
                race = enclave.Race;
                var at = Array.IndexOf(races.Races, race);
                double Local(FactionProspect p) => p.LocalPersons[at];
                var held = onShow.Where(p => Array.IndexOf(p.Races, race) >= 0).ToArray();
                seat = Best(held.Where(p => !ReferenceEquals(p, rulingSeat)), Local) ?? Best(held, Local) ?? rulingSeat;
            }
            else
            {
                // The lead race: by size and leaning, with the minority races weighted up.
                var u = raceRng.Next();
                var w = new double[members.Length, 1];
                var sum = 0.0;
                for (var m = 0; m < members.Length; m++)
                {
                    w[m, 0] = Share(members[m]) * Lean(members[m], kind.Type) * (races.IsMinority(members[m]) ? _minorityBoost : 1);
                    sum += w[m, 0];
                }
                race = sum > 0 ? members[Draw(w, sum, u)] : Largest();

                double Pull(FactionProspect p)
                {
                    var local = 0.0;
                    foreach (var hamlet in p.Around)
                        foreach (var resource in kind.SeatResources)
                            local = Math.Max(local, land[hamlet].Resources.AmountOf(resource));
                    return p.Prospect.Score * (1 + local) * (kind.OnWater && !OnWater(p.Prospect) ? 0.25 : 1);
                }
                seat = Best(onShow.Where(p => Array.IndexOf(p.Races, race) >= 0), Pull) ?? Best(onShow, Pull);
            }

            var lesserColors = colors.Next(_races[race]);
            factions.Add(new Faction
            {
                Id = new FactionId(new KingdomId(kingdom), slot++),
                Role = FactionRole.Lesser,
                Type = kind.Type,
                Form = FormOf(kind.Type, FactionRole.Lesser, reading),
                LeadRace = _races[race],
                Seat = SeatOf(seat),
                Kind = kind.Id,
                Vocations = VocationsOf(kind),
                Grip = Math.Clamp(fit, 0, 1),
                MainColor = lesserColors.Main,
                SecondaryColor = lesserColors.Secondary,
            });
        }

        return new FactionWork { Reading = reading, Fits = fits, Terms = terms, Tension = tension, Factions = factions };
    }

    /// <summary>
    /// 4.9 The colors of the factions of one kingdom: every faction gets a main and a secondary
    /// color, mostly from the favourite colors of its lead race. The factions ask in the order
    /// of the slots, and two numbers are drawn for each.
    /// </summary>
    private sealed class ColorDraw(FactionRules rules, GridCoord kingdom)
    {
        private readonly Sfc32 _rng = new(Hashing.Hash4(rules._seed, ColorPurpose, kingdom.I, kingdom.J));
        private readonly bool[] _taken = new bool[rules._colors.Length];
        private readonly double[] _weights = new double[rules._colors.Length];

        /// <summary>The colors of the next faction, by its lead race. No color where the list of colors is empty.</summary>
        public (Color? Main, Color? Secondary) Next(Race leadRace)
        {
            var colors = rules._colors;
            var parameters = rules._parameters;
            double uMain = _rng.Next(), uSecondary = _rng.Next();
            if (colors.Length == 0) return (null, null);
            var race = leadRace.Index;
            double Weight(int c)
            {
                var place = race < 0 ? 0 : rules._favourite[race][c];
                return place > 0 ? Math.Max(0, parameters.FavouriteColorWeight) / place : Math.Max(0, parameters.OtherColorWeight);
            }

            // The main color: a color that a faction in a lower slot has taken is seldom taken again.
            for (var c = 0; c < _weights.Length; c++)
                _weights[c] = Weight(c) * (_taken[c] ? Math.Clamp(parameters.TakenColorFactor, 0, 1) : 1);
            var main = DrawColor(_weights, uMain, c => true);
            _taken[main] = true;

            // The secondary color: another color, one that stands out against the main color when there is one.
            for (var c = 0; c < _weights.Length; c++) _weights[c] = Weight(c);
            bool Other(int c) => c != main;
            bool StandsOut(int c) => Other(c) && Math.Abs(colors[c].Lightness - colors[main].Lightness) >= parameters.ColorContrast;
            var secondary = colors.Length < 2 ? -1
                : DrawColor(_weights, uSecondary, Enumerable.Range(0, colors.Length).Any(StandsOut) ? StandsOut : Other);

            return (colors[main].Color, secondary < 0 ? null : colors[secondary].Color);
        }
    }

    /// <summary>
    /// One of the colors that are allowed, by weight. When none of them has a weight, they
    /// weigh alike. At least one color must be allowed.
    /// </summary>
    private static int DrawColor(double[] weights, double u, Func<int, bool> allowed)
    {
        var total = 0.0;
        var count = 0;
        for (var c = 0; c < weights.Length; c++)
            if (allowed(c))
            {
                count++;
                if (weights[c] > 0) total += weights[c];
            }
        var even = !(total > 0);
        var target = u * (even ? count : total);
        var sum = 0.0;
        var last = -1;
        for (var c = 0; c < weights.Length; c++)
        {
            if (!allowed(c)) continue;
            var w = even ? 1 : weights[c];
            if (!(w > 0)) continue;
            sum += w;
            last = c;
            if (target < sum) return c;
        }
        return last;
    }

    /// <summary>
    /// 4.7 The race of an enclave and its fit: the race of the kingdom, other than the lead race of
    /// the ruling faction, that leans most to being a people, a minority race before a main race.
    /// </summary>
    private (int Race, double Fit) EnclaveOf(int[] members, KingdomRaces races, int rulingRace)
    {
        var race = -1;
        var best = 0.0;
        foreach (var k in members)
        {
            if (k == rulingRace) continue;
            var value = Math.Max(0, _races[k].FactionLeaning[FactionType.Race]) / 3 * (races.IsMinority(k) ? 1 : 0.6);
            if (value > best) (best, race) = (value, k);
        }
        return (race, 0.85 * best);
    }

    /// <summary>Every kind exists: its vocations are values of <see cref="Vocation"/>, which are all in the game.</summary>
    private static bool Exists(LesserKind kind) => true;

    private static List<Vocation> VocationsOf(LesserKind? kind) => kind == null ? [] : [.. kind.Vocations];

    /// <summary>4.2 The form: the name of a type in a role.</summary>
    private static FactionForm FormOf(FactionType type, FactionRole role, FactionReading r)
    {
        if (type == FactionType.Family)
            return role == FactionRole.Ruling ? FactionForm.Crown : FactionForm.House;
        if (type == FactionType.Race)
            return role == FactionRole.Lesser ? FactionForm.Enclave
                : r.Herd * r.Open >= Math.Max(0.6 * r.Rough, 0.35) ? FactionForm.Horde
                : r.Rough >= 0.5 && r.Ore >= 0.4 ? FactionForm.Hold
                : FactionForm.Clan;
        if (type == FactionType.Vocation)
            return role == FactionRole.Ruling ? FactionForm.MerchantRepublic : FactionForm.Guild;
        if (type == FactionType.Belief)
            return role == FactionRole.Ruling ? FactionForm.TempleState
                : role == FactionRole.Opposition && r.Poor > 0.4 ? FactionForm.Sect
                : FactionForm.Order;
        if (type == FactionType.Magic)
            return role == FactionRole.Ruling ? FactionForm.Magocracy
                : role == FactionRole.Opposition ? FactionForm.Cabal
                : FactionForm.Circle;
        if (type == FactionType.Place)
            return role == FactionRole.Lesser ? FactionForm.CharteredTown
                : r.Urban * r.Trade >= 0.35 ? FactionForm.FreeCity
                : FactionForm.Commune;
        throw new ArgumentOutOfRangeException(nameof(type), type, null);
    }

    /// <summary>The lightness of a color #rrggbb, 0 to 1: (0.299 R + 0.587 G + 0.114 B) / 255.</summary>
    internal static bool TryLightness(string? hex, out double lightness)
    {
        lightness = 0;
        if (hex is null || hex.Length != 7 || hex[0] != '#') return false;
        if (!int.TryParse(hex.AsSpan(1), System.Globalization.NumberStyles.AllowHexSpecifier, System.Globalization.CultureInfo.InvariantCulture, out var rgb)) return false;
        lightness = (0.299 * ((rgb >> 16) & 0xff) + 0.587 * ((rgb >> 8) & 0xff) + 0.114 * (rgb & 0xff)) / 255;
        return true;
    }

    private static HamletId? SeatOf(FactionProspect? prospect) => prospect?.Prospect.Hamlet;

    private static bool OnHarbour(Prospect p) => p.Facts.Harbour || p.Facts.Mouth >= NavigableMouth;

    /// <summary>The Prospect is on water: a harbour, a river mouth or a navigable river.</summary>
    internal static bool OnWater(Prospect p) => OnHarbour(p) || p.Facts.River >= NavigableMouth;

    private static double City(FactionReading r) => r.HasCity ? 1 : 0.4;

    /// <summary>The first of the candidates with the highest value; null when there is none.</summary>
    private static FactionProspect? Best(IEnumerable<FactionProspect> candidates, Func<FactionProspect, double> value)
    {
        FactionProspect? best = null;
        var highest = double.NegativeInfinity;
        foreach (var c in candidates)
        {
            var v = value(c);
            if (v > highest) (highest, best) = (v, c);
        }
        return best;
    }

    /// <summary>One cell of the table by weight, walked row by row; the index is row · columns + column.</summary>
    private static int Draw(double[,] weights, double total, double u)
    {
        var target = u * total;
        var sum = 0.0;
        var last = 0;
        var columns = weights.GetLength(1);
        for (var row = 0; row < weights.GetLength(0); row++)
            for (var column = 0; column < columns; column++)
            {
                var w = weights[row, column];
                if (!(w > 0)) continue;
                sum += w;
                last = row * columns + column;
                if (target < sum) return last;
            }
        return last;
    }

    private static double Ramp(double value, IndexRange range) => Ramp(value, range.Low, range.High);

    private static double Ramp(double value, double low, double high) =>
        high > low ? Math.Clamp((value - low) / (high - low), 0, 1) : value >= high ? 1 : 0;

    private static double Max(double a, double b, double c) => Math.Max(a, Math.Max(b, c));

    /// <summary>x to the power y through the deterministic exponential and logarithm; 0 for x at or below 0.</summary>
    private static double Pow(double x, double y) => y == 0 ? 1 : x > 0 ? DetMath.Exp(y * DetMath.Ln(x)) : 0;
}
