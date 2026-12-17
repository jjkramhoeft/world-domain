namespace model;

/// <summary>
/// The needs of one person (society-generation.md section 13): the weight and the satisfaction
/// of every <see cref="Need"/>, and what follows from them. It is calculated when it is asked
/// for and no entity holds it.
/// </summary>
public sealed class PersonNeeds
{
    private readonly byte[] weights, satisfactions;

    /// <summary>The lowest and the highest a weight, a satisfaction, an urgency and a stress can be.</summary>
    public const int Lowest = 0, Highest = 100;

    /// <param name="weights">The weight of every need, in the order of <see cref="Need.All"/>: 0 for a need the person does not have.</param>
    /// <param name="satisfactions">The satisfaction of every need, in the same order.</param>
    public PersonNeeds(IReadOnlyList<int> weights, IReadOnlyList<int> satisfactions)
    {
        if (weights.Count != Need.All.Count || satisfactions.Count != Need.All.Count)
            throw new ArgumentException("The needs of a person hold a weight and a satisfaction for every need.");
        if (weights.Concat(satisfactions).Any(v => v is < Lowest or > Highest))
            throw new ArgumentException($"A weight and a satisfaction are {Lowest} to {Highest}.");
        this.weights = weights.Select(v => (byte)v).ToArray();
        this.satisfactions = satisfactions.Select(v => (byte)v).ToArray();

        double urgency = 0, weight = 0;
        foreach (var need in Need.All)
        {
            weight += WeightOf(need);
            urgency += UrgencyOf(need);
            if (UrgencyOf(need) > 0 && (MostPressing is null || UrgencyOf(need) > UrgencyOf(MostPressing))) MostPressing = need;
        }
        Stress = weight > 0 ? Highest * urgency / weight : 0;
    }

    /// <summary>How much the need matters to the person, 0 to 100. 0 where it does not have the need.</summary>
    public int WeightOf(Need need) => weights[need.Index];

    /// <summary>How well the need is met, 0 to 100.</summary>
    public int SatisfactionOf(Need need) => satisfactions[need.Index];

    /// <summary>Whether the person has the need at all: a child has no need to earn.</summary>
    public bool Has(Need need) => WeightOf(need) > 0;

    /// <summary>The weight times what is missing of the satisfaction, 0 to 100.</summary>
    public double UrgencyOf(Need need) => WeightOf(need) * (Highest - SatisfactionOf(need)) / (double)Highest;

    /// <summary>The need of the highest urgency, the first of the list where two are equal. Null for a person without any, and for one with every need met.</summary>
    public Need? MostPressing { get; }

    /// <summary>The share of the needs of the person that is not met, by their weights: 0 nothing is wanting, 100 everything.</summary>
    public double Stress { get; }

    /// <summary>The needs with an urgency of at least a number, the most urgent first.</summary>
    public IReadOnlyList<Need> From(double urgency) =>
        Need.All.Where(n => Has(n) && UrgencyOf(n) >= urgency).OrderByDescending(UrgencyOf).ThenBy(n => n.Index).ToList();
}
