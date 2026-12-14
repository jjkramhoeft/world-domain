using model;
using WorldGenerator.Basics;
using WorldGenerator.Households;
using WorldGenerator.Names;

namespace WorldGenerator.People;

/// <summary>What the persons of a household read of its settlement.</summary>
/// <param name="Tier">The tier of the place: Countryside for a village, Town, City or Capital.</param>
/// <param name="OnWater">The place is on water: a harbour, a river mouth or a navigable river.</param>
/// <param name="Abilities">What a wonder in the county of the place adds to the abilities of its persons, fully grown; null without one.</param>
public readonly record struct HouseholdPlace(SettlementTier Tier, bool OnWater, IReadOnlyDictionary<Ability, int>? Abilities = null);

/// <summary>
/// The persons of the households of a kingdom (society-generation.md section 7): for every
/// household its head, the family around the head and the servants, each with a name, a sex, an
/// age, a position in the household, family links, a vocation, looks, stats, a grade and skills. A pure function of the
/// kingdom's own households, factions and settlements; a household is drawn from a stream of
/// its own, so no household depends on another.
/// </summary>
public sealed class PersonRules
{
    /// <summary>Hash purpose of the draws for the persons of a household: who they are, their ages and their vocations.</summary>
    public const uint HouseholdPurpose = 0x4e01;
    /// <summary>Hash purpose of the draws for the name of a person.</summary>
    public const uint NamePurpose = 0x4e02;

    /// <summary>A parent is at least this much older than its child.</summary>
    public const int ParentAgeGap = 16;
    /// <summary>A mother is at most this much older than a child of the head, and than the youngest of her children in the household.</summary>
    public const int MotherAgeSpan = 45;
    /// <summary>A parent of the head is at most this much older than the eldest of the head and its siblings.</summary>
    public const int ParentAgeSpan = 35;
    /// <summary>A husband or a wife is at least this old.</summary>
    public const int MinSpouseAge = 16;
    /// <summary>A husband is from this many years younger than his wife.</summary>
    public const int HusbandYounger = 3;
    /// <summary>A husband is up to this many years older than his wife.</summary>
    public const int HusbandOlder = 10;
    /// <summary>A sibling of the head is at most this much older or younger than the head.</summary>
    public const int SiblingAgeSpread = 10;
    /// <summary>A sibling of the head that lives in the household is at least this old.</summary>
    public const int MinSiblingAge = 14;
    /// <summary>Nobody is older than this.</summary>
    public const int MaxAge = 90;
    /// <summary>The youngest and the oldest servant.</summary>
    public const int MinServantAge = 12, MaxServantAge = 50;
    /// <summary>The weights of what a further person of the family is to the head.</summary>
    public const double ChildWeight = 6, ParentWeight = 1, SiblingWeight = 1;
    /// <summary>A given name that a person of the household already has is drawn again, this many times at most.</summary>
    public const int GivenNameAttempts = 5;

    /// <summary>
    /// The vocation of the head of a household of a faction that gathers no vocations, by the
    /// type of the faction: those who lead such a faction. Used when the vocation is on.
    /// </summary>
    private static readonly PerFactionType<Vocation> LeaderVocations =
        new(Family: Vocation.Noble, Race: Vocation.Noble, Vocation: Vocation.Merchant, Belief: Vocation.Priest,
            Magic: Vocation.Mage, Place: Vocation.Official);

    private readonly PeopleParameters _parameters;
    private readonly double _femaleShare;
    private readonly LooksRules _looks;
    private readonly StatsRules _stats;
    private readonly SkillRules _skills;
    private readonly Vocation[] _vocations;
    private readonly uint _seed;

    /// <param name="looks">The rules of the looks: they draw the looks of every person (section 9.7).</param>
    /// <param name="stats">The rules of the stats: they draw the stats of every person (section 10).</param>
    /// <param name="skills">The rules of the skills: they draw the grade and the skills of every person (section 12).</param>
    /// <param name="seed">The seed of the foundation: it gives the draws.</param>
    public PersonRules(ParameterSet parameters, LooksRules looks, StatsRules stats, SkillRules skills, uint seed = 0)
    {
        _skills = skills;
        _parameters = parameters.People;
        _femaleShare = parameters.Housing.FemaleShare;
        _looks = looks;
        _stats = stats;
        _vocations = [.. Vocation.All];
        _seed = seed;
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

    /// <summary>The persons of the households of a kingdom.</summary>
    /// <param name="households">The households of the kingdom, by slot. The draws of each are seeded from its identity: its kingdom and its slot.</param>
    /// <param name="factions">The factions of the kingdom, by slot.</param>
    /// <param name="places">What the persons read of each settlement.</param>
    /// <returns>The persons of each household, in the order of the households.</returns>
    public IReadOnlyList<IReadOnlyList<Person>> Build(
        IReadOnlyList<Household> households,
        IReadOnlyList<Faction> factions,
        IReadOnlyDictionary<SettlementId, HouseholdPlace> places)
    {
        var persons = new List<IReadOnlyList<Person>>(households.Count);
        foreach (var household in households)
        {
            var faction = household.Faction is { } id ? factions.FirstOrDefault(f => f.Id == id) : null;
            var place = places.TryGetValue(household.Settlement, out var p) ? p : new HouseholdPlace(SettlementTier.Town, false);
            persons.Add(PersonsOf(household, faction, place));
        }
        return persons;
    }

    /// <summary>A person as it is drawn. Its age is the drawn age: a human age (section 7).</summary>
    private sealed class Draft(HouseholdRole role, Sex sex, int age, Race race)
    {
        public HouseholdRole Role { get; } = role;
        public Sex Sex { get; } = sex;
        public int Age { get; } = age;
        public Race Race { get; } = race;
        public Vocation? Vocation { get; set; }
        public Draft? Spouse { get; set; }
        public Draft? Father { get; set; }
        public Draft? Mother { get; set; }
    }

    /// <summary>
    /// The persons of one household: the head, the family and the servants. The draws are seeded
    /// from the identity of the household: its kingdom and its slot.
    /// </summary>
    public IReadOnlyList<Person> PersonsOf(Household household, Faction? faction, HouseholdPlace place)
    {
        var kingdom = household.Id.Kingdom.Coord;
        var rng = new Sfc32(HouseholdRules.Key(_seed, HouseholdPurpose, kingdom, household.Slot, 0));
        var (uHeadVocation, uSpouse, uGap, uSpouseSame, uSpouseVocation) =
            (rng.Next(), rng.Next(), rng.Next(), rng.Next(), rng.Next());

        var drafts = new List<Draft>();
        var head = new Draft(HouseholdRole.Head, household.HeadSex, household.HeadHumanAge, household.Race)
        {
            Vocation = HeadVocation(household, faction, place, uHeadVocation),
        };
        drafts.Add(head);
        var family = Math.Max(1, household.Family);

        // The wife of the head: only a man who heads a household has a spouse in it.
        Draft? spouse = null;
        if (family >= 2 && head.Sex == Sex.Male && uSpouse < _parameters.SpouseChance)
        {
            var gap = Hashing.Between(-HusbandYounger, HusbandOlder, uGap); // the husband's age minus the wife's
            spouse = new Draft(HouseholdRole.Spouse, Sex.Female,
                Math.Clamp(head.Age - gap, MinSpouseAge, MaxAge), household.Race) { Spouse = head };
            spouse.Vocation = OtherVocation(spouse, HumanAgeAt(drafts.Count, spouse), head, household.Wealth, place, uSpouseSame, uSpouseVocation);
            head.Spouse = spouse;
            drafts.Add(spouse);
        }
        var couple = spouse == null ? new[] { head } : [head, spouse];
        var father = couple.FirstOrDefault(d => d.Sex == Sex.Male);
        var mother = couple.FirstOrDefault(d => d.Sex == Sex.Female);

        // The rest of the family: children of the head, its parents and its siblings.
        var born = new List<Draft> { head }; // the head and its siblings: the children of the parents of the head
        Draft? headFather = null, headMother = null;
        while (drafts.Count < family)
        {
            var (uRole, uSex, uAge, uSame, uVocation) = (rng.Next(), rng.Next(), rng.Next(), rng.Next(), rng.Next());
            var eldest = born.Max(d => d.Age);
            var youngest = born.Min(d => d.Age);

            var childLow = mother != null ? Math.Max(0, mother.Age - MotherAgeSpan) : 0;
            var childHigh = couple.Min(d => d.Age) - ParentAgeGap;
            var child = childHigh >= childLow ? ChildWeight : 0;
            var parent = household.Kin == null && (headFather == null || headMother == null) && eldest + ParentAgeGap <= MaxAge
                ? ParentWeight : 0;
            var pick = uRole * (child + parent + SiblingWeight);

            Draft draft;
            if (pick < child)
            {
                draft = new Draft(HouseholdRole.Child, SexOf(uSex),
                    Hashing.Between(childLow, childHigh, uAge), household.Race) { Father = father, Mother = mother };
            }
            else if (pick < child + parent)
            {
                var sex = headFather != null ? Sex.Female : headMother != null ? Sex.Male : SexOf(uSex);
                var low = eldest + ParentAgeGap;
                var high = Math.Min(MaxAge, sex == Sex.Female ? youngest + MotherAgeSpan : eldest + ParentAgeSpan);
                draft = new Draft(HouseholdRole.Parent, sex, Hashing.Between(low, Math.Max(low, high), uAge), household.Race);
                if (sex == Sex.Male) headFather = draft; else headMother = draft;
            }
            else
            {
                var low = Math.Max(MinSiblingAge, head.Age - SiblingAgeSpread);
                var high = head.Age + SiblingAgeSpread;
                if (headFather != null) high = Math.Min(high, headFather.Age - ParentAgeGap);
                if (headMother != null)
                {
                    high = Math.Min(high, headMother.Age - ParentAgeGap);
                    low = Math.Max(low, headMother.Age - MotherAgeSpan);
                }
                // The head itself fits every bound but the youngest age, so the range holds an age.
                var age = low <= high ? Hashing.Between(low, high, uAge) : head.Age;
                draft = new Draft(HouseholdRole.Sibling, SexOf(uSex), age, household.Race);
                born.Add(draft);
            }
            draft.Vocation = OtherVocation(draft, HumanAgeAt(drafts.Count, draft), head, household.Wealth, place, uSame, uVocation);
            drafts.Add(draft);
        }

        // The parents of the head are the parents of its siblings, and husband and wife.
        foreach (var d in born)
        {
            d.Father = headFather;
            d.Mother = headMother;
        }
        if (headFather != null && headMother != null)
        {
            headFather.Spouse = headMother;
            headMother.Spouse = headFather;
        }

        // The servants.
        var servantVocation = Vocation.TryFromId(_parameters.ServantVocation, out var servant) ? servant : null;
        foreach (var group in household.Servants)
            for (var i = 0; i < group.Persons; i++)
            {
                var (uSex, uAge) = (rng.Next(), rng.Next());
                drafts.Add(new Draft(HouseholdRole.Servant, SexOf(uSex),
                    Hashing.Between(MinServantAge, MaxServantAge, uAge), group.Race) { Vocation = servantVocation });
            }

        // The names, each from a stream of its own.
        var given = new HashSet<string>(StringComparer.Ordinal);
        var givenNames = new string[drafts.Count];
        var surnames = new string[drafts.Count];
        for (var slot = 0; slot < drafts.Count; slot++)
        {
            var d = drafts[slot];
            var style = d.Race.NameStyle;
            var names = new Sfc32(HouseholdRules.Key(_seed, NamePurpose, kingdom, household.Slot, slot));
            var name = "";
            for (var attempt = 0; attempt < GivenNameAttempts; attempt++)
            {
                name = NameGenerator.Default.Generate(style, d.Sex == Sex.Male ? NameKind.Male : NameKind.Female, names);
                if (!given.Contains(name)) break;
            }
            given.Add(name);
            givenNames[slot] = name;
            surnames[slot] = d.Role == HouseholdRole.Servant ? KingdomNameRules.Surname(style, names) : household.Surname;
        }

        // The age of each in the years of its race, from a stream of its own. That of the head
        // is in the Stub of the household.
        var ages = new int[drafts.Count];
        for (var slot = 0; slot < drafts.Count; slot++)
            ages[slot] = slot == 0 ? household.HeadAge : AgeAt(slot, drafts[slot]);

        // The looks, the stats and the skills, each from streams of their own: they read the
        // persons without them. A person is then made once more, complete, and never changed.
        var bare = Enumerable.Range(0, drafts.Count).Select(slot => Make(slot, null, null, default)).ToList();
        var looks = _looks.LooksOf(household, faction, bare);
        var stats = _stats.StatsOf(household, faction, bare, place.Abilities);
        var skills = _skills.SkillsOf(household, bare);
        return Enumerable.Range(0, drafts.Count).Select(slot => Make(slot, looks[slot], stats[slot], skills[slot])).ToList();

        Person Make(int slot, Looks? ofPerson, Stats? statsOfPerson, PersonSkills skillsOfPerson)
        {
            var d = drafts[slot];
            return new Person
            {
                Id = new PersonId(household.Id, slot),
                GivenName = givenNames[slot],
                Surname = surnames[slot],
                Race = d.Race,
                Sex = d.Sex,
                Age = ages[slot],
                HumanAge = d.Race.HumanAgeOf(ages[slot]),
                Role = d.Role,
                Vocation = d.Vocation,
                Spouse = IdOf(d.Spouse),
                Father = IdOf(d.Father),
                Mother = IdOf(d.Mother),
                Looks = ofPerson,
                Stats = statsOfPerson,
                Grade = skillsOfPerson.Grade,
                Skills = skillsOfPerson.Skills ?? [],
            };
        }

        // The age in the years of the race of a person of the family or a servant at its slot,
        // and its human age, which a vocation reads.
        int AgeAt(int slot, Draft d) => AgeRules.AgeOf(_seed, kingdom, household.Slot, slot, d.Race, d.Age);
        int HumanAgeAt(int slot, Draft d) => d.Race.HumanAgeOf(AgeAt(slot, d));

        PersonId? IdOf(Draft? other) => other == null ? null : new PersonId(household.Id, drafts.IndexOf(other));
    }

    /// <summary>A sex that is drawn: a woman by the female share of the Parameter Set.</summary>
    private Sex SexOf(double u) => HouseholdRules.SexOf(u, _femaleShare);

    /// <summary>
    /// The vocation of the head of a household. The head of a household of a faction holds a
    /// vocation of the faction that its sex and age allow: one it gathers, or else the one of
    /// those who lead a faction of its type. Any other head holds a vocation whose standing fits
    /// the wealth of the household.
    /// </summary>
    private Vocation? HeadVocation(Household household, Faction? faction, HouseholdPlace place, double u)
    {
        var (sex, age) = (household.HeadSex, household.HeadHumanAge);
        if (faction != null)
        {
            var own = faction.Vocations.Where(v => v.Allows(sex, age)).ToList();
            if (own.Count == 0) own.Add(LeaderVocations[faction.Type]);
            return Draw(own, v => Math.Max(0, v.SharePercent), u) ?? own[0];
        }
        return FittingVocation(household.Wealth, place, sex, age, u);
    }

    /// <summary>
    /// The vocation of a person of the family other than the head: none below the working age,
    /// which holds on the drawn age; the vocation of the head by chance where the sex and the
    /// human age of the person allow it; otherwise one that fits the wealth of the household.
    /// </summary>
    private Vocation? OtherVocation(Draft person, int humanAge, Draft head, WealthLevel wealth, HouseholdPlace place, double uSame, double uVocation)
    {
        if (person.Age < _parameters.WorkingAge) return null;
        if (head.Vocation != null && head.Vocation.Allows(person.Sex, humanAge) && uSame < _parameters.SameVocationChance) return head.Vocation;
        return FittingVocation(wealth, place, person.Sex, humanAge, uVocation);
    }

    /// <summary>
    /// A vocation found in the place whose standing fits the wealth level and that the sex and
    /// the human age of the person allow, by its share. Where none fits, the nearest lower level
    /// that has one, then the nearest higher; null when the place has no vocation at all.
    /// </summary>
    public Vocation? FittingVocation(WealthLevel wealth, HouseholdPlace place, Sex sex, int age, double u)
    {
        var levels = WealthLevel.All;
        var order = levels.Where(l => l.Value <= wealth.Value).OrderByDescending(l => l.Value).Concat(levels.Where(l => l.Value > wealth.Value));
        foreach (var level in order)
        {
            var found = Draw(_vocations.Where(v => Fits(v, level) && v.Allows(sex, age)).ToList(), v => WeightIn(v, place), u);
            if (found != null) return found;
        }
        return null;
    }

    /// <summary>
    /// The weight of a vocation in a place: its share, less for the work of the land and the
    /// water inside a city or a town, and in full in a village; none below its lowest tier, and
    /// none away from water for a vocation on water.
    /// </summary>
    public double WeightIn(Vocation vocation, HouseholdPlace place)
    {
        if (vocation.LowestTier.Index > place.Tier.Index) return 0;
        if (vocation.OnWater && !place.OnWater) return 0;
        var share = double.IsFinite(vocation.SharePercent) ? Math.Max(0, vocation.SharePercent) : 0;
        var factor = vocation.Sector == VocationSector.LandAndWater && place.Tier != SettlementTier.Countryside
            ? Math.Max(0, _parameters.LandWorkFactor) : 1;
        return share * factor;
    }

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
