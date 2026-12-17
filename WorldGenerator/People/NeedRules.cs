using model;
using WorldGenerator.Races;

namespace WorldGenerator.People;

/// <summary>What of a settlement the needs of its persons read: it is taken once for all of them (<see cref="NeedRules.PlaceOf"/>).</summary>
/// <param name="FoodSupply">The food supply of its hamlet, 0 to 1 (section 3.1).</param>
/// <param name="Water">How much water the place has, 0 to 1: a river, a lake or a wet land.</param>
/// <param name="TemperatureC">The temperature of its hamlet.</param>
/// <param name="Guards">The guards and the soldiers in a hundred of its persons.</param>
/// <param name="Outlaws">The thieves and the bandits in a hundred of its persons.</param>
/// <param name="Opposition">The kingdom holds an opposition.</param>
public sealed record NeedPlace(SettlementKind Kind, double FoodSupply, double Water, double TemperatureC, double Guards, double Outlaws, bool Opposition);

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

        int persons = 0, guards = 0, outlaws = 0;
        foreach (var person in kingdom.Households.Where(h => h.Settlement == settlement.Id).SelectMany(h => h.Persons))
        {
            persons++;
            if (person.Vocation.In(Vocation.Guard, Vocation.Soldier)) guards++;
            if (person.Vocation.In(Vocation.Thief, Vocation.Bandit)) outlaws++;
        }
        double InAHundred(int count) => persons > 0 ? 100.0 * count / persons : 0;
        return new NeedPlace(settlement.Kind, PopulationRules.FoodSupply(hamlet.Resources), water, climate.TemperatureC,
            InAHundred(guards), InAHundred(outlaws), kingdom.Opposition is not null);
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

    /// <summary>Whether a person of a human age has a need: one of work from the working age, Love from 18.</summary>
    public bool HasAt(Need need, int humanAge) => humanAge >= need.FirstAge && (!need.OfWork || humanAge >= _people.WorkingAge);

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
            : need == Need.Love ? (person.HumanAge < _needs.OldLoveAge ? _needs.LoveWeight : _needs.OldLoveWeight) - _needs.FacetWeight * F(Facet.Decency)
            : throw new ArgumentOutOfRangeException(nameof(need), need, "The rule does not know this need.");
        return Rounded(weight);
    }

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
                new(NeedCause.Outlaws, -Math.Min(_needs.MostOutlawSafety, _needs.OutlawSafety * place.Outlaws), 0),
                new(NeedCause.Opposition, place.Opposition ? -_needs.OppositionSafety : 0, 0),
                new(NeedCause.Wealth, _needs.WealthSafety * (wealth.Value - WealthLevel.Common.Value), _needs.WealthSafety * (WealthLevel.Rich.Value - WealthLevel.Common.Value)),
            ];
        if (need == Need.Income)
            return [ByWealth(_needs.Income), new(NeedCause.Work, grown && person.Vocation is null ? -_needs.IdleIncome : 0, 0)];
        if (need == Need.Belonging)
        {
            var close = _needs.CloseBelonging;
            var most = _needs.KinBelonging * _needs.MostKin;
            var faction = new NeedTerm(NeedCause.Faction, household.Faction is null ? 0 : _needs.FactionBelonging, _needs.FactionBelonging);
            if (servant) return [new(NeedCause.Service, _needs.ServantBelonging, _needs.AloneBelonging + close + most), faction];
            return
            [
                new(NeedCause.Base, _needs.AloneBelonging, _needs.AloneBelonging),
                grown
                    ? new(NeedCause.Partner, person.Spouse is null ? 0 : close, close)
                    : new(NeedCause.Parents, person.Father is null && person.Mother is null ? 0 : close, close),
                new(NeedCause.Family, _needs.KinBelonging * Math.Clamp(household.Family - 1, 0, _needs.MostKin), most),
                faction,
            ];
        }
        if (need == Need.Purpose)
            return
            [
                new(NeedCause.Work, person.Vocation is null ? _needs.IdlePurpose : _needs.WorkPurpose + _needs.GradePurpose * (person.Grade?.Index ?? 0),
                    _needs.WorkPurpose + _needs.GradePurpose * Grade.Master.Index),
                new(NeedCause.Belief, person.Belief is null ? 0 : _needs.BeliefPurpose, _needs.BeliefPurpose),
            ];
        if (need == Need.Love)
            return [new(NeedCause.Partner, person.Spouse is null ? _needs.SingleLove : _needs.MarriedLove, _needs.MarriedLove)];
        throw new ArgumentOutOfRangeException(nameof(need), need, "The rule does not know this need.");

        NeedTerm ByWealth(PerWealthLevel<double> levels) => new(NeedCause.Wealth, levels[wealth], levels[WealthLevel.Rich]);
    }

    private static double Ramp(double value, double low, double high) => high > low ? Math.Clamp((value - low) / (high - low), 0, 1) : value >= high ? 1 : 0;

    private static int Rounded(double value) => Math.Clamp((int)Math.Floor(value + 0.5), PersonNeeds.Lowest, PersonNeeds.Highest);
}
