using model;

namespace Portraits;

/// <summary>
/// The text the picture of a place is drawn from (docs/plans/first-play.md, "The place"): the
/// <see cref="ImageStyle"/> of its world, a wide view of the land, the biome and the elevation of
/// the hamlet with what grows there, the settlement that stands on it with its kind, its size
/// and the race most of its persons are of, and the wonder, said by what one sees of it, word for
/// word. A place has no <see cref="ImageBackground"/>: that is what stands behind a person. The
/// text knows no image model and no workflow.
/// </summary>
public static class PlacePrompt
{
    /// <summary>What the picture frames.</summary>
    public const string Frame =
        "A wide view of a landscape in daylight, seen from a rise in the land, with the horizon in the upper third of the picture and nobody in the foreground.";

    /// <summary>What a place without a settlement shows of people: nothing.</summary>
    public const string Empty = "Nobody lives here: there is no house, no field and no fence in the picture.";

    /// <summary>The last words of the text: what the picture is not.</summary>
    public const string Close = "The picture has no lettering, no border and no map.";

    /// <summary>The prompt of the picture of a place in the style of a foundation.</summary>
    /// <param name="households">How many households the settlement has: the houses of the picture. Null where it is not known.</param>
    public static string Place(Hamlet hamlet, County county, Settlement? settlement, int? households, Wonder? wonder, Foundation foundation) =>
        Place(hamlet, county, settlement, households, wonder, foundation.ImageStyle);

    /// <summary>The prompt of the picture of a place in a style.</summary>
    public static string Place(Hamlet hamlet, County county, Settlement? settlement, int? households, Wonder? wonder, ImageStyle style) => Join(
    [
        style.Prompt,
        Frame,
        hamlet.Biome is { } biome ? $"The land is {biome.Name.ToLowerInvariant()}: {biome.Description}" : null,
        county.Elevation?.Description,
        hamlet.IsCoastal ? "The sea is in sight at the edge of the land." : null,
        Grows(hamlet),
        wonder is null ? null : $"The picture shows this, large and in the middle distance: {wonder.Type.Description}",
        settlement is null ? Empty : Stands(settlement, households),
        Close,
    ]);

    /// <summary>The kinds of flora of the hamlet that are of the land: what grows in the picture.</summary>
    private static string? Grows(Hamlet hamlet)
    {
        var names = hamlet.Flora.Where(f => !f.Sea).Select(f => f.Name.ToLowerInvariant()).ToList();
        return names.Count == 0 ? null : $"Among what grows here: {string.Join(", ", names)}.";
    }

    /// <summary>The settlement in the picture: its kind, its size, the race most of its persons are of, and the description of its kind, word for word.</summary>
    private static string Stands(Settlement settlement, int? households)
    {
        var what = settlement.Capital ? "the capital of a kingdom" : $"a {settlement.Kind.Name.ToLowerInvariant()}";
        var size = households is { } count ? $" of about {count} houses" : "";
        var race = settlement.Races.OrderByDescending(r => r.Persons).FirstOrDefault()?.Race;
        var who = race is null ? "" : $", the home of the {race.Name}";
        return $"In the middle distance stands {what}{size}{who}. {settlement.Kind.Description}";
    }

    /// <summary>The texts as one paragraph, each closed as a sentence.</summary>
    private static string Join(IEnumerable<string?> texts) => string.Join(" ", texts
        .Where(t => !string.IsNullOrWhiteSpace(t))
        .Select(t => t!.Trim())
        .Select(t => t[^1] is '.' or '!' or '?' ? t : t + "."));
}
