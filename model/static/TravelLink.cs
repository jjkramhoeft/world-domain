namespace model;

/// <summary>What a link of the travel network is (map-generation.md section 16).</summary>
public sealed class TravelLink : StaticType<TravelLink>
{
    public static readonly TravelLink Road = new("road", "Road");
    public static readonly TravelLink RiverRoute = new("riverRoute", "River route");
    public static readonly TravelLink SeaLane = new("seaLane", "Sea lane");

    private TravelLink(string id, string name) : base(id, name) { }
}
