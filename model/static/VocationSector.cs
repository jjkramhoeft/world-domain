namespace model;

/// <summary>The nine sectors the vocations are grouped in (society-generation.md section 8).</summary>
public sealed class VocationSector : StaticType<VocationSector>
{
    public static readonly VocationSector LandAndWater = new("landAndWater", "Land and water");
    public static readonly VocationSector Processing = new("processing", "Processing");
    public static readonly VocationSector Craft = new("craft", "Craft");
    public static readonly VocationSector TradeAndTransport = new("tradeAndTransport", "Trade and transport");
    public static readonly VocationSector Service = new("service", "Service");
    public static readonly VocationSector GovernanceAndWar = new("governanceAndWar", "Governance and war");
    public static readonly VocationSector FaithAndLearning = new("faithAndLearning", "Faith and learning");
    public static readonly VocationSector Supernatural = new("supernatural", "Supernatural");
    public static readonly VocationSector Margins = new("margins", "Margins");

    private VocationSector(string id, string name) : base(id, name) { }
}
