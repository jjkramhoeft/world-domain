using model;
using WorldGenerator;

namespace Play;

/// <summary>
/// A place (docs/plans/first-play.md, "The place"): a hamlet as the player meets it. The land:
/// its kingdom, its county and the hamlet itself; the settlement that stands on it, where one
/// does; and the wonder of the kingdom, where the hamlet holds it. It is derived data read for a
/// position: a playthrough holds nothing of it.
/// </summary>
public sealed record Place(Position At, Kingdom Kingdom, County County, Hamlet Hamlet, Settlement? Settlement, Wonder? Wonder)
{
    /// <summary>
    /// The place at a position. The kingdom is taken to Peopled: the kingdom the player is in
    /// holds its persons.
    /// </summary>
    public static Place Of(World world, Position at)
    {
        var shape = world.Cells.HamletShapeOf(at.Hamlet.Coord);
        if (new KingdomId(shape.Kingdom) != at.Kingdom)
            throw new ArgumentException($"{at.Hamlet} is a hamlet of {new KingdomId(shape.Kingdom)}, not of {at.Kingdom}.", nameof(at));
        var kingdom = world.Advance(at.Kingdom, KingdomStage.Peopled);
        var hamlet = kingdom.Hamlets.First(h => h.Id == at.Hamlet);
        return new Place(at, kingdom, kingdom.Counties.First(c => c.Id == hamlet.County), hamlet,
            kingdom.Settlements.FirstOrDefault(s => s.Hamlet == hamlet.Id),
            kingdom.Wonder is { } wonder && wonder.Hamlet == hamlet.Id ? wonder : null);
    }

    /// <summary>The persons of the settlement: those of its households. Nobody where no settlement stands.</summary>
    public IEnumerable<Person> Persons =>
        Settlement is { } settlement ? Kingdom.Households.Where(h => h.Settlement == settlement.Id).SelectMany(h => h.Persons) : [];

    /// <summary>
    /// The place in words, built from the data: a sentence for the land, one for the settlement
    /// or for its absence, and one for the wonder where there is one.
    /// </summary>
    public IReadOnlyList<string> Text
    {
        get
        {
            var realm = Kingdom.Name ?? "a kingdom without a name";
            var where = County.Elevation == Elevation.FlatLand ? "on the flat land"
                : County.Elevation == Elevation.Lowland ? "in the lowland"
                : County.Elevation == Elevation.Hills ? "in the hills"
                : "in the mountains";
            var text = new List<string> { $"{Hamlet.Biome?.Name ?? "Land"} {where} of {realm}{(Hamlet.IsCoastal ? ", by the sea" : "")}." };
            text.Add(Settlement is { } s
                ? $"{s.Name} stands here, {(s.Capital ? "the capital" : "a " + s.Kind.Name.ToLowerInvariant())} of {realm}, with {s.Persons} persons."
                : "Nobody lives here.");
            if (Wonder is { } wonder) text.Add($"Here is a wonder: {wonder.Type.Name}.");
            return text;
        }
    }
}
