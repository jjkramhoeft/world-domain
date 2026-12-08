namespace model;

/// <summary>How a faction stands in its kingdom (society-generation.md section 4.2).</summary>
public sealed class FactionRole : StaticType<FactionRole>
{
    public static readonly FactionRole Ruling = new("ruling", "Ruling", "It governs the kingdom. A kingdom with persons has exactly one.");
    public static readonly FactionRole Opposition = new("opposition", "Opposition", "It wants the rule, or wants out of it. A kingdom has one or none.");
    public static readonly FactionRole Lesser = new("lesser", "Lesser", "It lives under the ruler: a guild, an order, a circle, a great house, a chartered town, an enclave.");

    public string Description { get; }

    private FactionRole(string id, string name, string description) : base(id, name) =>
        Description = description;
}
