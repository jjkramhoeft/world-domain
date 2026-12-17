using model;

namespace Portraits;

/// <summary>
/// The text a picture of a person is drawn from (society-generation.md section 9): the
/// <see cref="ImageStyle"/> and the <see cref="ImageBackground"/> of its world, the human age and
/// the sex of the person, the description of its life stage, the text its race has for the
/// picture (<see cref="Race.PortraitPrompt"/>, and <see cref="Race.FullBodyPrompt"/> beside it
/// for the whole figure) and the description of each component of its looks, word for word, so
/// that every picture of the person repeats them. A portrait also says the expression of the
/// face, from three facets of the person (<see cref="Expression"/>). The description of the race is for a reader
/// and is in no picture. The text knows no image model and no workflow: an <see cref="ImageWorkflow"/> says where
/// it goes.
/// </summary>
public static class PicturePrompt
{
    /// <summary>The prompt of the portrait of a person in the style and against the background of a foundation.</summary>
    public static string Portrait(Person person, Foundation foundation) => Portrait(Sitter.Of(person), foundation);

    /// <summary>The prompt of the portrait of a person in a style and against a background.</summary>
    public static string Portrait(Person person, ImageStyle style, ImageBackground background) => Portrait(Sitter.Of(person), style, background);

    /// <summary>The prompt of a full-body picture of a person in the style and against the background of a foundation.</summary>
    public static string FullBody(Person person, Foundation foundation) => FullBody(Sitter.Of(person), foundation);

    /// <summary>The prompt of a full-body picture of a person in a style and against a background.</summary>
    public static string FullBody(Person person, ImageStyle style, ImageBackground background) => FullBody(Sitter.Of(person), style, background);

    /// <summary>What a portrait frames. The background of the picture closes the sentence.</summary>
    public const string PortraitFrame =
        "Head-and-shoulders portrait of one person who faces the viewer, the whole face and the neck in the frame,";

    /// <summary>
    /// What a full-body picture frames. <see cref="PortraitMark"/> stands where the workflow
    /// names the portrait the picture takes the person from. It comes first, as the
    /// template of the image-edit workflow writes it. The background of the picture closes
    /// the sentence, and the style follows it.
    /// </summary>
    public const string FullBodyFrame =
        "The person in " + PortraitMark + " is shown in a full-body shot, standing, facing the viewer, the whole figure from the top of the head to the feet in the frame,";

    /// <summary>
    /// The last words of a full-body picture: the frame once more. After the text of the race
    /// for the portrait, which is about the head, the model otherwise repeats the portrait.
    /// </summary>
    public const string FullBodyClose =
        "The picture is a full-body shot taken from a distance: the whole standing figure is in the frame, with the legs and the feet on the ground and empty space above the head.";

    /// <summary>Stands in a prompt for the portrait a picture is made from. The workflow has its own word for it.</summary>
    public const string PortraitMark = "{portrait}";

    /// <summary>What separates the part of an outfit a head-and-shoulders picture shows from the rest (society-generation.md section 9.4).</summary>
    public const string BelowMark = " Below:";

    /// <summary>The kinds of accessory a head-and-shoulders picture shows: the others are worn on a hand, an arm or the belt.</summary>
    private static bool ShownInPortrait(Accessory accessory) =>
        accessory.Kind.In(AccessoryType.Necklace, AccessoryType.Earrings, AccessoryType.Brooch, AccessoryType.Crown, AccessoryType.HairJewellery);

    /// <summary>The prompt of the portrait of a sitter in the style and against the background of a foundation.</summary>
    public static string Portrait(Sitter sitter, Foundation foundation) =>
        Portrait(sitter, foundation.ImageStyle, foundation.ImageBackground);

    /// <summary>
    /// The prompt of the portrait of a person: the style first, then the frame with the
    /// background, the outfit down to the shoulders, and the accessories a portrait shows.
    /// </summary>
    public static string Portrait(Sitter sitter, ImageStyle style, ImageBackground background)
    {
        var outfit = sitter.Outfit;
        if (outfit?.IndexOf(BelowMark, StringComparison.Ordinal) is { } cut and >= 0) outfit = outfit[..cut];
        return Join([style.Prompt, $"{PortraitFrame} {background.Prompt}", .. Person(sitter), Wears(sitter, outfit),
            .. sitter.Accessories.Where(ShownInPortrait).Select(a => a.Description)]);
    }

    /// <summary>The prompt of a full-body picture of a sitter in the style and against the background of a foundation.</summary>
    public static string FullBody(Sitter sitter, Foundation foundation) =>
        FullBody(sitter, foundation.ImageStyle, foundation.ImageBackground);

    /// <summary>
    /// The prompt of a full-body picture of a person, made from its portrait: its height and
    /// its weight, the two texts of its race, the whole outfit and every accessory. The text of
    /// the portrait is said again because the portrait alone does not hold the face of a race
    /// that is far from human, such as the Catfolk: the model draws a human face on the whole
    /// figure without it. The text of the full-body picture adds the body. The style and the
    /// background are said again, after the frame, so that the whole figure is in them too. The
    /// colors and the hair are those of the portrait and are not said again.
    /// </summary>
    public static string FullBody(Sitter sitter, ImageStyle style, ImageBackground background)
    {
        var who = $"{Pronoun(sitter)} is a {sitter.HumanAge}-year-old {Noun(sitter)} of the {sitter.Race.Name}";
        return Join([$"{FullBodyFrame} {background.Prompt}", style.Prompt,
            sitter is { HeightCm: { } height, WeightKg: { } weight } ? $"{who}, {height} cm tall and {weight} kg in weight" : who,
            sitter.Race.PortraitPrompt,
            sitter.Race.FullBodyPrompt,
            Wears(sitter, sitter.Outfit),
            .. sitter.Accessories.Select(a => a.Description),
            FullBodyClose]);
    }

    /// <summary>What a portrait says of the person itself: who it is, its life stage, its race, its colors, its hair and its expression.</summary>
    private static IEnumerable<string?> Person(Sitter sitter)
    {
        var he = Pronoun(sitter);
        yield return $"A {sitter.HumanAge}-year-old {Noun(sitter)} of the {sitter.Race.Name}.";
        yield return LifeStage.Of(sitter.HumanAge).Description;
        yield return sitter.Race.PortraitPrompt;
        if (sitter.Skin is { } skin) yield return $"{he} has {skin.Description}.";
        if (sitter.Eyes is { } eyes) yield return $"{he} has {eyes.Description}.";
        if (sitter.Hair is { } hair) yield return $"{he} has {hair.Description}.";
        yield return sitter.Hairstyle?.Description;
        if (Expression.Of(sitter) is { } expression) yield return $"{he} has {expression}.";
    }

    private static string? Wears(Sitter sitter, string? outfit) =>
        string.IsNullOrWhiteSpace(outfit) ? null : $"{Pronoun(sitter)} wears this: {outfit.Trim()}";

    private static string Pronoun(Sitter sitter) => sitter.Sex == Sex.Male ? "He" : "She";

    private static string Noun(Sitter sitter) =>
        sitter.HumanAge < LifeStage.Young.FirstAge ? (sitter.Sex == Sex.Male ? "boy" : "girl") : (sitter.Sex == Sex.Male ? "man" : "woman");

    /// <summary>The texts as one paragraph, each closed as a sentence.</summary>
    private static string Join(IEnumerable<string?> texts) => string.Join(" ", texts
        .Where(t => !string.IsNullOrWhiteSpace(t))
        .Select(t => t!.Trim())
        .Select(t => t[^1] is '.' or '!' or '?' ? t : t + "."));
}
