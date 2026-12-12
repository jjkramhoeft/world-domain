namespace model;

/// <summary>
/// How two beliefs stand to each other (society-generation.md section 11.1). The relation is a
/// function of the two beliefs and is not stored. No relation excludes the other belief.
/// </summary>
public sealed class BeliefRelation : StaticType<BeliefRelation>
{
    public static readonly BeliefRelation Opposed = new(
        "opposed", "Opposed", "Their aspects are opposites: each is what the other denies.");
    public static readonly BeliefRelation Rival = new(
        "rival", "Rival", "Their aspects are of one group, or both are a Doctrine: they claim the same ground, and each calls the other a half truth.");
    public static readonly BeliefRelation Indifferent = new(
        "indifferent", "Indifferent", "They share a town without much notice.");

    public string Description { get; }

    private BeliefRelation(string id, string name, string description) : base(id, name) => Description = description;
}
