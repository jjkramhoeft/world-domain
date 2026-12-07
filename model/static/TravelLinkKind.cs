namespace model;

/// <summary>What a link of the travel network is (map-generation.md section 16).</summary>
public sealed class TravelLinkKind : StaticType<TravelLinkKind>
{
    public static readonly TravelLinkKind Road = new("road", "Road");
    public static readonly TravelLinkKind RiverRoute = new("riverRoute", "River route");
    public static readonly TravelLinkKind SeaLane = new("seaLane", "Sea lane");

    private TravelLinkKind(string id, string name) : base(id, name) { }
}
