using model;
using WorldGenerator.Races;

namespace WorldGenerator.People;

/// <summary>What of a settlement the needs of its persons read: it is taken once for all of them (<see cref="NeedRules.PlaceOf"/>).</summary>
/// <param name="FoodSupply">The food supply of its hamlet, 0 to 1 (section 3.1).</param>
/// <param name="Water">How much water the place has, 0 to 1: a river, a lake or a wet land.</param>
/// <param name="TemperatureC">The temperature of its hamlet.</param>
/// <param name="Persons">How many persons live in it.</param>
/// <param name="Guards">The guards and the soldiers in a hundred of its persons.</param>
/// <param name="Outlaws">The thieves and the bandits in a hundred of its persons.</param>
/// <param name="Healers">The healers in a hundred of its persons.</param>
/// <param name="Ruling">The ruling faction of the kingdom.</param>
/// <param name="Opposing">The opposition of the kingdom. Null where it holds none.</param>
public sealed record NeedPlace(SettlementKind Kind, double FoodSupply, double Water, double TemperatureC, long Persons,
    double Guards, double Outlaws, double Healers, FactionId? Ruling, FactionId? Opposing)
{
    /// <summary>The kingdom holds an opposition.</summary>
    public bool Opposition => Opposing is not null;
}

/// <summary>What the satisfaction of a need is made of, and so why a need is not met.</summary>
public enum NeedCause
{
    /// <summary>Where the satisfaction starts from: no reason for anything.</summary>
    Base,
    /// <summary>The wealth of the household.</summary>
    Wealth,
    /// <summary>The food supply of the land.</summary>
    Land,
    /// <summary>The river, the lake and the rain of the place.</summary>
    Water,
    /// <summary>The person is a servant.</summary>
    Service,
    /// <summary>The kind of the settlement.</summary>
    Settlement,
    /// <summary>The guards and the soldiers of the settlement.</summary>
    Guards,
    /// <summary>The thieves and the bandits of the settlement.</summary>
    Outlaws,
    /// <summary>The opposition of the kingdom.</summary>
    Opposition,
    /// <summary>Whether the person has a vocation, and its grade in it.</summary>
    Work,
    /// <summary>The husband or the wife of a grown person.</summary>
    Partner,
    /// <summary>The father or the mother of a person under 18.</summary>
    Parents,
    /// <summary>The others of the family in the household.</summary>
    Family,
    /// <summary>The faction of the household.</summary>
    Faction,
    /// <summary>The belief of the person.</summary>
    Belief,
    /// <summary>Whether the person heads its household.</summary>
    Head,
    /// <summary>The size of the settlement: enough persons for company, few enough to be known.</summary>
    Community,
    /// <summary>The body of the person: its Endurance fully grown.</summary>
    Body,
    /// <summary>The age of the person.</summary>
    Age,
    /// <summary>The healers of the settlement.</summary>
    Healers,
    /// <summary>A vocation that wears a person down.</summary>
    Hazard,
    /// <summary>What others think of the vocation of the person.</summary>
    Calling,
}

/// <summary>One part of the satisfaction of a need: what it gives, and the most it could give.</summary>
public readonly record struct NeedTerm(NeedCause Cause, double Value, double Best)
{
    /// <summary>What the cause takes from the satisfaction.</summary>
    public double Loss => Best - Value;
}

/// <summary>
/// The needs of a person at the start of play (society-generation.md section 13): the weight
/// and the satisfaction of each, calculated from the person, its household, its settlement and
/// its kingdom. There is no draw in it and nothing of it is stored: two persons differ in their
/// needs by what else they are, so every need has a reason (<see cref="TermsOf"/>).
/// </summary>
public sealed class NeedRules
{
    private readonly NeedParameters _needs;
    private readonly PeopleParameters _people;

    public NeedRules(ParameterSet parameters) => (_people, _needs) = (parameters.People, parameters.People.Needs);

    /// <summary>What of a settlement the needs of its persons read. The kingdom is Peopled.</summary>
    public NeedPlace PlaceOf(Kingdom kingdom, Settlement settlement)
    {
        if (kingdom.Stage < KingdomStage.Peopled)
            throw new ArgumentException($"The needs of the persons of {kingdom.Id} need it Peopled.", nameof(kingdom));
        var hamlet = kingdom.Hamlets.First(h => h.Id == settlement.Hamlet);
        var facts = kingdom.Prospects[settlement.Slot].Facts;
        var climate = hamlet.Climate!;
        var water = Math.Max(Math.Clamp(facts.River / 2, 0, 1), facts.LakeAreaM2 > 0 ? 1 : Ramp(climate.Aridity, 0.5, 1.5));

        int persons = 0, guards = 0, outlaws = 0, healers = 0;
        foreach (var person in kingdom.Households.Where(h => h.Settlement == settlement.Id).SelectMany(h => h.Persons))
        {
            persons++;
            if (person.Vocation.In(Vocation.Guard, Vocation.Soldier)) guards++;
            if (person.Vocation.In(Vocation.Thief, Vocation.Bandit)) outlaws++;
            if (person.Vocation == Vocation.Healer) healers++;
        }
        // A place of fewer persons than a small place counts as one of that size: one bandit is not a tenth of a hamlet.
        double InAHundred(int count) => 100.0 * count / Math.Max(persons, _needs.SmallPlacePersons);
        return new NeedPlace(settlement.Kind, PopulationRules.FoodSupply(hamlet.Resources), water, climate.TemperatureC, persons,
            InAHundred(guards), InAHundred(outlaws), InAHundred(healers), kingdom.Ruling?.Id, kingdom.Opposition?.Id);
    }

    /// <summary>The needs of a person of a household in a place.</summary>
    public PersonNeeds NeedsOf(NeedPlace place, Household household, Person person)
    {
        var (weights, satisfactions) = (new int[Need.All.Count], new int[Need.All.Count]);
        foreach (var need in Need.All)
        {
            weights[need.Index] = WeightOf(place, person, need);
            satisfactions[need.Index] = Rounded(TermsOf(place, household, person, need).Sum(t => t.Value));
        }
        return new PersonNeeds(weights, satisfactions);
    }

    /// <summary>The needs of one person of a kingdom that is Peopled.</summary>
    public PersonNeeds NeedsOf(Kingdom kingdom, Person person)
    {
        var household = kingdom.Households[person.Household.Slot];
        return NeedsOf(PlaceOf(kingdom, kingdom.Settlements.First(s => s.Id == household.Settlement)), household, person);
    }

    /// <summary>The stress of a household or a settlement: the mean of its grown persons, 0 where it has none.</summary>
    public static double StressOf(IEnumerable<(Person Person, PersonNeeds Needs)> persons) =>
        persons.Where(p => p.Person.HumanAge >= Need.GrownAge).Select(p => p.Needs.Stress).DefaultIfEmpty(0).Average();

    /// <summary>Whether a person of a human age has a need: one of work from the working age, Love and Status from 18.</summary>
    public bool HasAt(Need need, int humanAge) => humanAge >= need.FirstAge && (!need.OfWork || humanAge >= _people.WorkingAge);

    /// <summary>How cold a place is, 0 to 1: what raises the weight of Shelter.</summary>
    public double ColdOf(NeedPlace place) => Ramp(_needs.CoolC - place.TemperatureC, 0, _needs.CoolC - _needs.ColdC);

    /// <summary>How far the size of a settlement is the best for Belonging, 0 to 1: full between a small and a large community, and falling on the logarithm of its persons on both sides.</summary>
    public double CommunityOf(long persons)
    {
        if (persons <= 0) return 0;
        var spread = Math.Log(Math.Max(_needs.CommunitySpread, 1 + 1e-9));
        var below = Math.Log(_needs.SmallCommunity / persons) / spread;
        var above = Math.Log(persons / _needs.LargeCommunity) / spread;
        return Math.Clamp(1 - Math.Max(0, Math.Max(below, above)), 0, 1);
    }

    /// <summary>The vocations that wear a person down: they take from its Health.</summary>
    public static bool WearsDown(Vocation? vocation) =>
        vocation.In(Vocation.Miner, Vocation.Quarryman, Vocation.Smelter, Vocation.Tanner, Vocation.CharcoalBurner, Vocation.Soldier);

    /// <summary>The vocations of learning and office, which others look up to.</summary>
    public static bool IsLearned(Vocation? vocation) => vocation.In(Vocation.Official, Vocation.Priest, Vocation.Mage, Vocation.Scholar);

    /// <summary>The vocations others look down on.</summary>
    public static bool IsOutcast(Vocation? vocation) => vocation.In(Vocation.Beggar, Vocation.Thief, Vocation.Bandit);

    /// <summary>The father and the mother of a person who live in its household and have a vocation.</summary>
    public static int WorkingParents(Household household, Person person)
    {
        int Working(PersonId? parent) => parent is { } id && id.Household == household.Id && id.Slot < household.Persons.Count
            && household.Persons[id.Slot].Vocation is not null ? 1 : 0;
        return Working(person.Father) + Working(person.Mother);
    }

    /// <summary>The weight of a need for a person, 0 to 100: 0 where it is too young for it.</summary>
    public int WeightOf(NeedPlace place, Person person, Need need)
    {
        if (!HasAt(need, person.HumanAge)) return 0;
        var stats = person.Stats ?? throw new ArgumentException($"{person.Id} has no stats.", nameof(person));
        double F(Facet facet) => stats.Of(facet) - Facet.Middle;
        double V(Conviction conviction) => stats.Of(conviction);
        var endurance = _needs.EnduranceWeight * (stats.Of(Ability.Endurance) - _people.AbilityAverage);

        var weight =
            need == Need.Food ? Math.Max(_needs.LeastBodyWeight, _needs.FoodWeight + endurance)
            : need == Need.Drink ? Math.Max(_needs.LeastBodyWeight, _needs.DrinkWeight - endurance + _needs.HeatWeight * Ramp(place.TemperatureC, _needs.WarmC, _needs.HotC))
            : need == Need.Rest ? _needs.RestWeight - endurance - _needs.DisciplineRestWeight * F(Facet.Discipline)
            : need == Need.Safety ? _needs.SafetyWeight - _needs.FacetWeight * F(Facet.Boldness)
            : need == Need.Income ? _needs.IncomeWeight + _needs.FacetWeight * F(Facet.Greed) + _needs.ConvictionWeight * V(Conviction.Wealth)
            : need == Need.Belonging ? _needs.BelongingWeight + _needs.FacetWeight * F(Facet.Sociability) + _needs.ConvictionWeight * V(Conviction.Family)
            : need == Need.Purpose ? _needs.PurposeWeight + _needs.PurposeFacetWeight * (F(Facet.Discipline) + F(Facet.Curiosity))
                + _needs.ConvictionWeight * Math.Max(0, Math.Max(V(Conviction.Faith), V(Conviction.Knowledge)))
            : need == Need.Love ? LoveByAge(person.HumanAge)
                + _needs.LoveFacetWeight * (F(Facet.Sociability) - F(Facet.Decency) + Math.Max(0, V(Conviction.Family)))
            : need == Need.Shelter ? _needs.ShelterWeight + _needs.ColdWeight * ColdOf(place)
            : need == Need.Health ? _needs.HealthWeight + _needs.OldHealthWeight * Ramp(person.HumanAge, _needs.HealthWeightFromAge, _needs.HealthWeightToAge)
            : need == Need.Status ? _needs.StatusWeight + _needs.ConvictionWeight * V(Conviction.Power) + _needs.StatusBoldnessWeight * F(Facet.Boldness)
            : throw new ArgumentOutOfRangeException(nameof(need), need, "The rule does not know this need.");
        return Rounded(weight);
    }

    /// <summary>The weight of Love by the human age alone: it rises from 18 to its most, holds it, and falls to old age, without a step.</summary>
    public double LoveByAge(int humanAge) =>
        humanAge <= _needs.LovePeakToAge
            ? _needs.YoungLoveWeight + (_needs.LoveWeight - _needs.YoungLoveWeight) * Ramp(humanAge, Need.GrownAge, _needs.LovePeakFromAge)
            : _needs.LoveWeight + (_needs.OldLoveWeight - _needs.LoveWeight) * Ramp(humanAge, _needs.LovePeakToAge, _needs.OldLoveAge);

    /// <summary>
    /// What the satisfaction of a need is made of: the satisfaction is their sum, kept to 0 to
    /// 100. The part that takes the most is the reason a need is not met.
    /// </summary>
    public IReadOnlyList<NeedTerm> TermsOf(NeedPlace place, Household household, Person person, Need need)
    {
        var wealth = household.Wealth;
        var servant = person.Role == HouseholdRole.Servant;
        var grown = person.HumanAge >= Need.GrownAge;

        if (need == Need.Food)
            return [ByWealth(_needs.Food), new(NeedCause.Land, _needs.LandFood * (place.FoodSupply - 0.5), _needs.LandFood / 2)];
        if (need == Need.Drink)
            return [new(NeedCause.Water, _needs.DryDrink + _needs.WaterDrink * place.Water, _needs.DryDrink + _needs.WaterDrink)];
        if (need == Need.Rest)
            return [ByWealth(_needs.Rest), new(NeedCause.Service, servant ? -_needs.ServantRest : 0, 0)];
        if (need == Need.Safety)
            return
            [
                new(NeedCause.Settlement, _needs.Safety[place.Kind], SettlementKind.All.Max(k => _needs.Safety[k])),
                new(NeedCause.Guards, Math.Min(_needs.MostGuardSafety, _needs.GuardSafety * place.Guards), _needs.MostGuardSafety),
                // An outlaw does not fear the outlaws.
                new(NeedCause.Outlaws, person.Vocation.In(Vocation.Thief, Vocation.Bandit) ? 0 : -Math.Min(_needs.MostOutlawSafety, _needs.OutlawSafety * place.Outlaws), 0),
                // The strife is between the two sides: a household of neither has less to fear from it.
                new(NeedCause.Opposition, !place.Opposition ? 0
                    : household.Faction is { } side && (side == place.Ruling || side == place.Opposing) ? -_needs.OppositionSafety : -_needs.BystanderSafety, 0),
                new(NeedCause.Wealth, _needs.WealthSafety * (wealth.Value - WealthLevel.Common.Value), _needs.WealthSafety * (WealthLevel.Rich.Value - WealthLevel.Common.Value)),
            ];
        if (need == Need.Income)
            return [ByWealth(_needs.Income), new(NeedCause.Work, grown && person.Vocation is null ? -_needs.IdleIncome : 0, 0)];
        if (need == Need.Belonging)
        {
            var close = _needs.CloseBelonging;
            var most = _needs.KinBelonging * _needs.MostKin;
            var faction = new NeedTerm(NeedCause.Faction, household.Faction is null ? 0 : _needs.FactionBelonging, _needs.FactionBelonging);
            var community = new NeedTerm(NeedCause.Community, _needs.CommunityBelonging * CommunityOf(place.Persons), _needs.CommunityBelonging);
            if (servant) return [new(NeedCause.Service, _needs.ServantBelonging, _needs.AloneBelonging + close + most), faction, community];
            var parent = person.Father is not null || person.Mother is not null;
            // A grown person without a husband or a wife keeps something of a parent in the house: it falls from 18 and does not end.
            var ofParent = !parent ? 0 : close + (_needs.GrownChildBelonging - close) * Ramp(person.HumanAge, Need.GrownAge, _needs.GrownChildAge);
            return
            [
                new(NeedCause.Base, _needs.AloneBelonging, _needs.AloneBelonging),
                grown
                    ? new(NeedCause.Partner, person.Spouse is null ? ofParent : close, close)
                    : new(NeedCause.Parents, parent ? close : 0, close),
                new(NeedCause.Family, _needs.KinBelonging * Math.Clamp(household.Family - 1, 0, _needs.MostKin), most),
                faction,
                community,
            ];
        }
        if (need == Need.Purpose)
        {
            // One under 18 without a vocation is learning; a grown person without one is idle.
            var work = person.Vocation is not null ? _needs.WorkPurpose + _needs.GradePurpose * (person.Grade?.Index ?? 0)
                : grown ? _needs.IdlePurpose : _needs.LearningPurpose;
            var terms = new List<NeedTerm>
            {
                new(NeedCause.Work, work, _needs.WorkPurpose + _needs.GradePurpose * Grade.Master.Index),
                new(NeedCause.Belief, person.Belief is null ? 0 : _needs.BeliefPurpose, _needs.BeliefPurpose),
                new(NeedCause.Head, person.Role == HouseholdRole.Head && household.Family >= 2 ? _needs.HeadPurpose : 0, _needs.HeadPurpose),
            };
            if (!grown) terms.Add(new(NeedCause.Parents, _needs.ParentPurpose * WorkingParents(household, person), 2 * _needs.ParentPurpose));
            return terms;
        }
        if (need == Need.Love)
            return [new(NeedCause.Partner, person.Spouse is null ? _needs.SingleLove : _needs.MarriedLove, _needs.MarriedLove)];
        if (need == Need.Shelter)
            return [ByWealth(_needs.Shelter), new(NeedCause.Service, servant ? -_needs.ServantShelter : 0, 0)];
        if (need == Need.Health)
        {
            // The Endurance fully grown: the age has its own term, and the ability at its age would count it twice.
            var body = person.Stats is { } stats ? _needs.BodyHealth * (stats.Grown(Ability.Endurance) - _people.AbilityAverage) : 0;
            return
            [
                new(NeedCause.Base, _needs.Health, _needs.Health),
                new(NeedCause.Body, Math.Clamp(body, -_needs.MostBodyHealth, _needs.MostBodyHealth), _needs.MostBodyHealth),
                new(NeedCause.Age, -_needs.AgeHealth * Ramp(person.HumanAge, _needs.AgeHealthFrom, _needs.AgeHealthTo), 0),
                new(NeedCause.Wealth, _needs.WealthHealth * (wealth.Value - WealthLevel.Common.Value), _needs.WealthHealth * (WealthLevel.Rich.Value - WealthLevel.Common.Value)),
                new(NeedCause.Healers, Math.Min(_needs.MostHealerHealth, _needs.HealerHealth * place.Healers), _needs.MostHealerHealth),
                new(NeedCause.Hazard, WearsDown(person.Vocation) ? -_needs.HazardHealth : 0, 0),
            ];
        }
        if (need == Need.Status)
        {
            var calling = person.Vocation == Vocation.Noble ? _needs.NobleStatus
                : IsLearned(person.Vocation) ? _needs.LearnedStatus : IsOutcast(person.Vocation) ? -_needs.OutcastStatus : 0;
            var standing = household.Faction is not { } side ? 0 : _needs.FactionStatus + (side == place.Ruling ? _needs.RulingStatus : 0);
            return
            [
                new(NeedCause.Base, _needs.Status, _needs.Status),
                new(NeedCause.Wealth, _needs.WealthStatus * wealth.Value, _needs.WealthStatus * WealthLevel.Rich.Value),
                new(NeedCause.Head, person.Role == HouseholdRole.Head ? _needs.HeadStatus : 0, _needs.HeadStatus),
                new(NeedCause.Service, servant ? -_needs.ServantStatus : 0, 0),
                new(NeedCause.Work, _needs.GradeStatus * (person.Grade?.Index ?? 0), _needs.GradeStatus * Grade.Master.Index),
                new(NeedCause.Faction, standing, _needs.FactionStatus + _needs.RulingStatus),
                new(NeedCause.Calling, calling, Math.Max(_needs.NobleStatus, _needs.LearnedStatus)),
            ];
        }
        throw new ArgumentOutOfRangeException(nameof(need), need, "The rule does not know this need.");

        NeedTerm ByWealth(PerWealthLevel<double> levels) => new(NeedCause.Wealth, levels[wealth], levels[WealthLevel.Rich]);
    }

    private static double Ramp(double value, double low, double high) => high > low ? Math.Clamp((value - low) / (high - low), 0, 1) : value >= high ? 1 : 0;

    private static int Rounded(double value) => Math.Clamp((int)Math.Floor(value + 0.5), PersonNeeds.Lowest, PersonNeeds.Highest);
}
