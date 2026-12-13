using model;
using WorldGenerator.Basics;
using WorldGenerator.Biomes;
using WorldGenerator.Cells;
using WorldGenerator.Households;
using WorldGenerator.Names;

namespace WorldGenerator.Beliefs;

/// <summary>The beliefs of a kingdom: those that reach it, the largest share first, and the share that holds none.</summary>
public sealed class KingdomBeliefs
{
    public required IReadOnlyList<KingdomBelief> Beliefs { get; init; }

    /// <summary>The share of the kingdom that holds no belief. With the shares of the beliefs it sums to 1.</summary>
    public required double Unbound { get; init; }
}

/// <summary>What the land of a kingdom of origin says to the aspects, each 0 to 1. It reads what is Sited and the fields only.</summary>
public readonly record struct OriginLand(
    double Sea, double Rough, double Cold, double Hot, double Dry, double Wet, double Arcane, double Rich, Biome Biome)
{
    /// <summary>The weight of an aspect in this land.</summary>
    public double WeightOf(AspectLand land) =>
        land.Base + land.Sea * Sea + land.Rough * Rough + land.Cold * Cold + land.Hot * Hot + land.Dry * Dry + land.Wet * Wet
        + land.Arcane * Arcane + land.Rich * Rich + land.Poor * (1 - Rich);
}

/// <summary>
/// The beliefs (society-generation.md section 11). A belief is a pure function of the
/// foundation and has no stage: the kingdoms are cut into squares, and each square draws its
/// beliefs from the seed, the Sited kingdom of origin and the fields. So a kingdom finds the
/// beliefs that reach it without any other kingdom being generated, and the result does not
/// depend on the order the kingdoms are generated in.
/// </summary>
public sealed class BeliefRules
{
    /// <summary>Hash purpose of the beliefs of a square: how many, and the draws of each (sfc32).</summary>
    public const uint SquarePurpose = 0x4f01;
    /// <summary>Hash purpose of the names of a belief (sfc32).</summary>
    public const uint NamePurpose = 0x4f03;
    /// <summary>Hash purpose of the jitter of the presence of a belief in a kingdom.</summary>
    public const uint JitterPurpose = 0x4f04;
    /// <summary>Hash purpose of the beliefs of the factions of a kingdom (sfc32).</summary>
    public const uint FactionPurpose = 0x4f05;
    /// <summary>Hash purpose of the belief of a household.</summary>
    public const uint HouseholdPurpose = 0x4f06;
    /// <summary>Hash purpose of the belief of a person (sfc32).</summary>
    public const uint PersonPurpose = 0x4f07;
    /// <summary>Hash purpose of the order of the aspects: which squares each is allowed in.</summary>
    public const uint SpacingPurpose = 0x4f08;

    /// <summary>
    /// The least weight an aspect must have in the land of a kingdom to begin there. An aspect of
    /// a land has a low base, so it begins only where its land is: The Ocean where there are
    /// ocean seeds, The Cold where it is cold.
    /// </summary>
    public const double LandFit = 0.5;
    /// <summary>The weight every race has as a founder, beside its leaning to the type Belief.</summary>
    public const double FounderBase = 0.25;
    /// <summary>The frequency every race has in a biome as a founder, beside its own.</summary>
    public const double FounderAnywhere = 0.02;

    private readonly BeliefParameters _p;
    private readonly int _workingAge;
    private readonly uint _seed;
    private readonly CellMap _cells;
    private readonly Fields _fields;
    private readonly BiomeRules _biomes;
    private readonly int[] _aspectClass;
    private readonly Dictionary<long, Belief[]> _squares = new();

    public BeliefRules(Foundation foundation, CellMap cells, Fields fields, BiomeRules biomes)
    {
        _p = foundation.Parameters.Planning.Beliefs;
        _workingAge = foundation.Parameters.People.WorkingAge;
        _seed = foundation.Seed.Value;
        _cells = cells;
        _fields = fields;
        _biomes = biomes;

        // The aspects in a seeded order, dealt out to the squares of a block one by one: every
        // square of a block gets its share of the aspects, and no aspect is in two of them.
        var classes = Math.Max(1, _p.AspectSpacing) * Math.Max(1, _p.AspectSpacing);
        var order = Aspect.All.OrderBy(a => Hashing.Hash4(_seed, SpacingPurpose, a.Index, 0)).ThenBy(a => a.Index).ToArray();
        _aspectClass = new int[Aspect.All.Count];
        for (var rank = 0; rank < order.Length; rank++) _aspectClass[order[rank].Index] = rank % classes;
    }

    /// <summary>How many squares the cache holds.</summary>
    public int CachedSquares => _squares.Count;

    /// <summary>Drops the cached squares. They are made again, identical, when asked for.</summary>
    public void ClearCache()
    {
        _squares.Clear();
        _squares.TrimExcess();
    }

    private static int Mod(int value, int modulus) => ((value % modulus) + modulus) % modulus;

    /// <summary>The belief square a kingdom lies in.</summary>
    public GridCoord SquareOf(GridCoord kingdom)
    {
        var n = Math.Max(1, _p.SquareSize);
        return new GridCoord((kingdom.I - Mod(kingdom.I, n)) / n, (kingdom.J - Mod(kingdom.J, n)) / n);
    }

    /// <summary>11.2 Whether an aspect is allowed in a square: in one square of every block of the aspect spacing a side.</summary>
    public bool Allowed(Aspect aspect, GridCoord square)
    {
        var m = Math.Max(1, _p.AspectSpacing);
        return _aspectClass[aspect.Index] == Mod(square.I, m) + m * Mod(square.J, m);
    }

    /// <summary>11.2 What the land of a kingdom says to the aspects: from the Sited kingdom and the fields at its site.</summary>
    public OriginLand LandOf(GridCoord kingdom)
    {
        var site = _cells.Kingdoms.Site(kingdom);
        var owned = _cells.OwnedCountyCells(kingdom);
        var seeds = _cells.OceanSeeds(kingdom).Length;
        var high = 0.0;
        foreach (var cell in owned)
        {
            var type = _cells.LandType(cell);
            if (type == Elevation.Hills) high += 1;
            else if (type == Elevation.Mountains) high += 1.5;
        }
        var t = _fields.InitialTemperature(site);
        var p = _fields.Precipitation(site);
        var biome = _biomes.Classify(t, p, BiomeRules.TypicalHeightM(Elevation.Lowland), Elevation.Lowland, false, false).Biome;
        return new OriginLand(
            Sea: Math.Min(1, seeds / 2.0),
            Rough: owned.Length == 0 ? 0 : Math.Clamp(high / owned.Length / 0.45, 0, 1),
            Cold: Math.Clamp((8 - t) / 12, 0, 1),
            Hot: Math.Clamp((t - 18) / 8, 0, 1),
            Dry: Math.Clamp((700 - p) / 500, 0, 1),
            Wet: Math.Clamp((p - 1200) / 1800, 0, 1),
            Arcane: Math.Clamp((_fields.Sample(FieldKind.Supernatural, site) - 60) / 30, 0, 1),
            Rich: _fields.Sample01(FieldKind.Prosperity, site),
            Biome: biome);
    }

    /// <summary>11.2 The beliefs that are drawn in a square, by slot.</summary>
    public IReadOnlyList<Belief> BeliefsOf(GridCoord square)
    {
        if (_squares.TryGetValue(square.Key, out var known)) return known;

        var n = Math.Max(1, _p.SquareSize);
        var rng = new Sfc32(Hashing.Hash4(_seed, SquarePurpose, square.I, square.J));
        var allowed = Aspect.All.Where(a => Allowed(a, square)).ToList();
        var count = Math.Min(allowed.Count, Hashing.Between(_p.BeliefsPerSquare.Min, _p.BeliefsPerSquare.Max, rng.Next()));

        var beliefs = new List<Belief>();
        for (var draw = 0; draw < count; draw++)
        {
            var slot = beliefs.Count;
            var origin = new GridCoord(
                square.I * n + Math.Min(n - 1, (int)(rng.Next() * n)),
                square.J * n + Math.Min(n - 1, (int)(rng.Next() * n)));
            var reach = _p.MinReach + rng.Next() * Math.Max(0, _p.MaxReach - _p.MinReach);
            var strength = _p.MinStrength + rng.Next() * Math.Max(0, 1 - _p.MinStrength);
            var land = LandOf(origin);

            // Every draw takes its numbers, also one that finds no aspect for its land and makes no belief.
            var aspectDraw = rng.Next();
            var bentDraw = rng.Next();
            var raceDraw = rng.Next();
            var sexDraw = rng.Next();
            var colorDraw = rng.Next();
            var fitting = allowed.Where(a => land.WeightOf(a.Land) >= LandFit).ToArray();
            if (fitting.Length == 0) continue;

            var aspect = ByWeight(fitting, a => land.WeightOf(a.Land), aspectDraw);
            allowed.Remove(aspect);
            var bent = ByWeight(BeliefBent.All, b => aspect.Group.BentWeights[b.Index], bentDraw);
            var race = ByWeight(
                Race.All,
                r => (Math.Max(0, r.FactionLeaning.GetValueOrDefault(FactionType.Belief)) + FounderBase) * (r.FrequencyIn(land.Biome) + FounderAnywhere),
                raceDraw);
            var sex = sexDraw < 0.5 ? Sex.Male : Sex.Female;
            var color = Color.All[Math.Min(Color.All.Count - 1, (int)(colorDraw * Color.All.Count))];

            var names = BeliefNameGenerator.Draw(
                new Sfc32(Hashing.Hash4(Hashing.Hash4(_seed, NamePurpose, square.I, square.J), NamePurpose, slot, 0)),
                aspect, bent, race, sex);

            beliefs.Add(new Belief
            {
                Id = new BeliefId(square, slot),
                Aspect = aspect,
                Bent = bent,
                Origin = new KingdomId(origin),
                Reach = reach,
                Strength = strength,
                FoundingRace = race,
                FounderSex = sex,
                Founder = names.Founder,
                Name = names.Name,
                ShortName = names.ShortName,
                Faithful = names.Faithful,
                Head = names.Head,
                Epithet = names.Epithet,
                Byname = bent == BeliefBent.Doctrine ? "the Godless" : aspect.Byname,
                HolyPlaceKind = aspect.HolyPlace,
                HolyPlaceName = names.HolyPlaceName,
                Color = color,
            });
        }
        var made = beliefs.ToArray();
        _squares[square.Key] = made;
        return made;
    }

    /// <summary>A belief by its identity; null when its square draws no such slot.</summary>
    public Belief? Find(BeliefId id)
    {
        var beliefs = BeliefsOf(id.Square);
        return id.Slot >= 0 && id.Slot < beliefs.Count ? beliefs[id.Slot] : null;
    }

    /// <summary>The distance between the sites of two kingdoms, in kingdoms.</summary>
    public double Distance(GridCoord a, GridCoord b)
    {
        var p = _cells.Kingdoms.Site(a);
        var q = _cells.Kingdoms.Site(b);
        var dx = p.X - q.X;
        var dy = p.Y - q.Y;
        return Math.Sqrt(dx * dx + dy * dy) / _cells.KingdomSize;
    }

    /// <summary>11.3 The beliefs that reach a kingdom, with their shares. A kingdom no belief reaches takes the nearest.</summary>
    public KingdomBeliefs In(GridCoord kingdom)
    {
        var n = Math.Max(1, _p.SquareSize);
        var rings = Math.Max(1, (int)Math.Ceiling(_p.MaxReach / n));
        var home = SquareOf(kingdom);

        var present = new List<(Belief Belief, double Presence)>();
        (Belief Belief, double Distance)? nearest = null;
        for (var dj = -rings; dj <= rings; dj++)
            for (var di = -rings; di <= rings; di++)
                foreach (var belief in BeliefsOf(home.Offset(di, dj)))
                {
                    var d = Distance(kingdom, belief.Origin.Coord);
                    if (nearest is null || d < nearest.Value.Distance) nearest = (belief, d);
                    if (belief.Reach <= 0 || d >= belief.Reach) continue;
                    var u = Hashing.ToUnit(Hashing.Hash4(
                        Hashing.Hash4(_seed, JitterPurpose, belief.Id.Square.I, belief.Id.Square.J) + (uint)belief.Id.Slot,
                        JitterPurpose, kingdom.I, kingdom.J));
                    var fall = 1 - d / belief.Reach * (d / belief.Reach);
                    present.Add((belief, belief.Strength * fall * (1 - _p.ShareJitter + 2 * _p.ShareJitter * u)));
                }

        if (present.Count == 0 && nearest is { } far)
            present.Add((far.Belief, far.Belief.Strength * _p.FarPresence));

        var total = present.Sum(x => x.Presence) + _p.UnboundWeight;
        if (total <= 0) return new KingdomBeliefs { Beliefs = [], Unbound = 1 };
        return new KingdomBeliefs
        {
            Beliefs = present
                .OrderByDescending(x => x.Presence).ThenBy(x => x.Belief.Id.Square.Key).ThenBy(x => x.Belief.Id.Slot)
                .Select(x => new KingdomBelief(x.Belief, x.Presence / total)).ToArray(),
            Unbound = _p.UnboundWeight / total,
        };
    }

    /// <summary>
    /// 11.5 The beliefs of the factions of a kingdom: every faction of the type Belief takes one
    /// of the beliefs of the kingdom. A ruling faction is drawn by share squared. An opposition
    /// under a ruler of the type Belief takes a belief opposed to the ruler's where the kingdom
    /// has one, else a rival, else another. A lesser faction takes one no faction holds yet.
    /// </summary>
    public void HoldFactions(GridCoord kingdom, KingdomBeliefs beliefs, IReadOnlyList<Faction> factions)
    {
        if (beliefs.Beliefs.Count == 0) return;
        var rng = new Sfc32(Hashing.Hash4(_seed, FactionPurpose, kingdom.I, kingdom.J));
        Belief? ruler = null;
        var taken = new List<Belief>();
        foreach (var faction in factions.Where(f => f.Type == FactionType.Belief).OrderBy(f => f.Slot))
        {
            var u = rng.Next();
            var all = beliefs.Beliefs;
            Belief belief;
            if (faction.Role == FactionRole.Ruling)
                belief = ByWeight(all, b => b.Share * b.Share, u).Belief;
            else if (faction.Role == FactionRole.Opposition && ruler is not null)
            {
                var others = all.Where(b => b.Belief != ruler).ToArray();
                var opposed = others.Where(b => b.Belief.RelationTo(ruler) == BeliefRelation.Opposed).ToArray();
                var rival = others.Where(b => b.Belief.RelationTo(ruler) == BeliefRelation.Rival).ToArray();
                var from = opposed.Length > 0 ? opposed : rival.Length > 0 ? rival : others.Length > 0 ? others : all;
                belief = ByWeight(from, b => b.Share, u).Belief;
            }
            else
            {
                var free = all.Where(b => !taken.Contains(b.Belief)).ToArray();
                belief = ByWeight(free.Length > 0 ? free : all, b => b.Share, u).Belief;
            }
            faction.Belief = belief.Id;
            taken.Add(belief);
            if (faction.Role == FactionRole.Ruling) ruler = belief;
        }
    }

    /// <summary>
    /// 11.4 The holy places of the beliefs that began in a kingdom: at its wonder where it holds
    /// one, else at the seat of a faction that holds the belief, else at the city or the town on
    /// show with the highest Supernatural field. A kingdom with none of them places none.
    /// </summary>
    public IReadOnlyList<HolyPlace> HolyPlaces(GridCoord kingdom, IReadOnlyList<Faction> factions, IReadOnlyList<Prospect> prospects, Wonder? wonder)
    {
        var places = new List<HolyPlace>();
        Prospect? arcane = null;
        var best = double.NegativeInfinity;
        foreach (var prospect in prospects)
        {
            if (!prospect.OnShow || prospect.ForVillage) continue;
            var power = _fields.Sample(FieldKind.Supernatural, prospect.Spot);
            if (power > best) (arcane, best) = (prospect, power);
        }
        foreach (var belief in BeliefsOf(SquareOf(kingdom)))
        {
            if (belief.Origin.Coord != kingdom) continue;
            if (wonder is not null)
                places.Add(new HolyPlace(belief.Id, wonder.Hamlet, true));
            else if (factions.FirstOrDefault(f => f.Belief == belief.Id && f.Seat is not null) is { } faction)
                places.Add(new HolyPlace(belief.Id, faction.Seat!.Value, false));
            else if (arcane is not null)
                places.Add(new HolyPlace(belief.Id, arcane.Hamlet, false));
        }
        return places;
    }

    /// <summary>The beliefs of the factions that sit in each hamlet: a household there takes one of them more often.</summary>
    private static Dictionary<HamletId, List<BeliefId>> Seated(IReadOnlyList<Faction> factions)
    {
        var seated = new Dictionary<HamletId, List<BeliefId>>();
        foreach (var faction in factions)
            if (faction is { Belief: { } belief, Seat: { } seat })
            {
                if (!seated.TryGetValue(seat, out var list)) seated[seat] = list = [];
                list.Add(belief);
            }
        return seated;
    }

    /// <summary>One draw of a belief, or of none: by share, with the seat factor for a belief that has a seat in the place.</summary>
    private BeliefId? Draw(KingdomBeliefs beliefs, List<BeliefId>? seated, double u, bool allowNone)
    {
        double Weight(KingdomBelief b) => b.Share * (seated is not null && seated.Contains(b.Belief.Id) ? _p.SeatFactor : 1);
        var none = allowNone ? beliefs.Unbound : 0;
        var x = u * (none + beliefs.Beliefs.Sum(Weight));
        if (x < none) return null;
        x -= none;
        foreach (var b in beliefs.Beliefs)
        {
            x -= Weight(b);
            if (x < 0) return b.Belief.Id;
        }
        return beliefs.Beliefs.Count > 0 ? beliefs.Beliefs[^1].Belief.Id : null;
    }

    /// <summary>
    /// 11.6 The belief of every household of a kingdom. A household of a faction that holds a
    /// belief holds it. Any other draws one of the beliefs of the kingdom by share, or none.
    /// </summary>
    public void HoldHouseholds(
        GridCoord kingdom, KingdomBeliefs beliefs, IReadOnlyList<Faction> factions, IReadOnlyList<Settlement> settlements,
        IReadOnlyList<Household> households)
    {
        var seated = Seated(factions);
        var hamletOf = settlements.ToDictionary(s => s.Id, s => s.Hamlet);
        foreach (var household in households)
        {
            if (household.Faction is { } id && factions.FirstOrDefault(f => f.Id == id) is { Belief: { } own })
            {
                household.Belief = own;
                continue;
            }
            var u = Hashing.ToUnit(HouseholdRules.Key(_seed, HouseholdPurpose, kingdom, household.Slot, 0));
            household.Belief = Draw(beliefs, seated.GetValueOrDefault(hamletOf[household.Settlement]), u, allowNone: true);
        }
    }

    /// <summary>
    /// 11.6 The temples and the shrines of the cities and the towns of a kingdom, from the
    /// beliefs of their households. A belief has a temple where a faction that holds it has its
    /// seat, where its holy place stands, or where it holds the temple share of the households.
    /// It has a shrine where fewer households hold it. A village has neither.
    /// </summary>
    public void BuildTemples(
        KingdomBeliefs beliefs, IReadOnlyList<Faction> factions, IReadOnlyList<HolyPlace> holyPlaces,
        IReadOnlyList<Settlement> settlements, IReadOnlyList<Household> households)
    {
        var seated = Seated(factions);
        var byId = beliefs.Beliefs.ToDictionary(b => b.Belief.Id, b => b.Belief);
        foreach (var settlement in settlements)
        {
            if (settlement.IsVillage)
            {
                settlement.Temples = [];
                continue;
            }
            var homes = households.Where(h => h.Settlement == settlement.Id).ToArray();
            var seats = seated.GetValueOrDefault(settlement.Hamlet);
            var temples = new List<Temple>();
            foreach (var belief in beliefs.Beliefs.Select(b => b.Belief))
            {
                var count = homes.Count(h => h.Belief == belief.Id);
                var holy = holyPlaces.Any(p => !p.AtWonder && p.Belief == belief.Id && p.Hamlet == settlement.Hamlet);
                var seat = seats is not null && seats.Contains(belief.Id);
                var enough = count >= _p.ShrineHouseholds;
                var kind = holy || seat || (enough && count >= _p.TempleShare * homes.Length) ? TempleKind.Temple
                    : enough ? TempleKind.Shrine
                    : null;
                if (kind is null) continue;
                var name = holy ? belief.HolyPlace : $"the {kind.Name} of {belief.Epithet}";
                temples.Add(new Temple(belief.Id, kind, name, count, holy));
            }
            // A holy place of a belief that no longer reaches its own kingdom cannot happen: a belief has a share in its kingdom of origin.
            settlement.Temples = temples
                .OrderByDescending(t => t.Households).ThenBy(t => byId[t.Belief].Id.Square.Key).ThenBy(t => t.Belief.Slot)
                .ToArray();
        }
    }

    /// <summary>
    /// 11.6 The belief of every person of a kingdom. The head and a child below the working age
    /// hold the belief of the household. Another person of the family holds it in most cases
    /// and draws its own in the others, and a servant draws its own. A person holds one belief
    /// at most. A Priest and a Seer always hold one.
    /// </summary>
    public void HoldPersons(
        GridCoord kingdom, KingdomBeliefs beliefs, IReadOnlyList<Faction> factions, IReadOnlyList<Settlement> settlements,
        IReadOnlyList<Household> households)
    {
        var seated = Seated(factions);
        var hamletOf = settlements.ToDictionary(s => s.Id, s => s.Hamlet);
        foreach (var household in households)
        {
            var seats = seated.GetValueOrDefault(hamletOf[household.Settlement]);
            foreach (var person in household.Persons)
            {
                var rng = new Sfc32(HouseholdRules.Key(_seed, PersonPurpose, kingdom, household.Slot, person.Slot));
                var keeps = rng.Next();
                var own = rng.Next();
                var again = rng.Next();

                BeliefId? belief;
                if (person.Role == HouseholdRole.Servant) belief = Draw(beliefs, seats, own, allowNone: true);
                else if (person.Role == HouseholdRole.Head || person.HumanAge < _workingAge || keeps < _p.FamilyKeeps) belief = household.Belief;
                else belief = Draw(beliefs, seats, own, allowNone: true);

                if (belief is null && person.Vocation.In(Vocation.Priest, Vocation.Seer))
                    belief = Draw(beliefs, seats, again, allowNone: false);
                person.Belief = belief;
            }
        }
    }

    private static T ByWeight<T>(IReadOnlyList<T> items, Func<T, double> weight, double u)
    {
        var total = 0.0;
        foreach (var item in items) total += Math.Max(0, weight(item));
        var x = u * total;
        foreach (var item in items)
        {
            x -= Math.Max(0, weight(item));
            if (x < 0) return item;
        }
        return items[^1];
    }
}
