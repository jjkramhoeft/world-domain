using model;

namespace Portraits;

/// <summary>
/// The text a picture of a person is drawn from (society-generation.md section 9): the human age and
/// the sex of the person, the description of its life stage, the text its race has for the
/// picture (<see cref="Race.PortraitPrompt"/>, and <see cref="Race.FullBodyPrompt"/> beside it
/// for the whole figure) and the description of each component of its looks, word for word, so
/// that every picture of the person repeats them. The description of the race is for a reader
/// and is in no picture. The text knows no image model and no workflow: an <see cref="ImageWorkflow"/> says where
/// it goes.
/// </summary>
public static class PicturePrompt
{
    /// <summary>How every picture is made: the first words of a prompt.</summary>
    public const string Style = "Oil painting in the manner of a realistic fantasy illustration, with visible brushwork.";

    /// <summary>What a portrait frames.</summary>
    public const string PortraitFrame =
        "Head-and-shoulders portrait of one person who faces the viewer, the whole face and the neck in the frame, against a plain neutral background in soft even light.";

    /// <summary>
    /// What a full-body picture frames. <see cref="PortraitMark"/> stands where the workflow
    /// names the portrait the picture takes the person from. It comes first, as the
    /// template of the image-edit workflow writes it.
    /// </summary>
    public const string FullBodyFrame =
        "The person in " + PortraitMark + " is shown in a full-body shot, standing, facing the viewer, the whole figure from the top of the head to the feet in the frame.";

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

    /// <summary>The prompt of the portrait of a person: the outfit down to the shoulders, and the accessories a portrait shows.</summary>
    public static string Portrait(Person person)
    {
        var looks = person.Looks;
        var outfit = looks?.OutfitDescription;
        if (outfit?.IndexOf(BelowMark, StringComparison.Ordinal) is { } cut and >= 0) outfit = outfit[..cut];
        return Join([Style, PortraitFrame, .. Person(person), Wears(person, outfit),
            .. looks?.Accessories.Where(ShownInPortrait).Select(a => a.Description) ?? []]);
    }

    /// <summary>
    /// The prompt of a full-body picture of a person, made from its portrait: its height and
    /// its weight, the two texts of its race, the whole outfit and every accessory. The text of
    /// the portrait is said again because the portrait alone does not hold the face of a race
    /// that is far from human, such as the Catfolk: the model draws a human face on the whole
    /// figure without it. The text of the full-body picture adds the body. The colors and the hair are those of the portrait and are not said again.
    /// </summary>
    public static string FullBody(Person person)
    {
        var looks = person.Looks;
        var who = $"{Pronoun(person)} is a {person.HumanAge}-year-old {Noun(person)} of the {person.Race.Name}";
        return Join([FullBodyFrame,
            person.Stats is { } stats ? $"{who}, {stats.HeightCm} cm tall and {stats.WeightKg} kg in weight" : who,
            person.Race.PortraitPrompt,
            person.Race.FullBodyPrompt,
            Wears(person, looks?.OutfitDescription),
            .. looks?.Accessories.Select(a => a.Description) ?? [],
            FullBodyClose]);
    }

    /// <summary>What a portrait says of the person itself: who it is, its life stage, its race, its colors and its hair.</summary>
    private static IEnumerable<string?> Person(Person person)
    {
        var looks = person.Looks;
        var he = Pronoun(person);
        yield return $"A {person.HumanAge}-year-old {Noun(person)} of the {person.Race.Name}.";
        yield return LifeStage.Of(person.HumanAge).Description;
        yield return person.Race.PortraitPrompt;
        if (looks?.SkinColor is { } skin) yield return $"{he} has {skin.Description}.";
        if (looks?.EyeColor is { } eyes) yield return $"{he} has {eyes.Description}.";
        if (looks?.HairColor is { } hair) yield return $"{he} has {hair.Description}.";
        yield return looks?.Hairstyle?.Description;
    }

    private static string? Wears(Person person, string? outfit) =>
        string.IsNullOrWhiteSpace(outfit) ? null : $"{Pronoun(person)} wears this: {outfit.Trim()}";

    private static string Pronoun(Person person) => person.Sex == Sex.Male ? "He" : "She";

    private static string Noun(Person person) =>
        person.HumanAge < LifeStage.Young.FirstAge ? (person.Sex == Sex.Male ? "boy" : "girl") : (person.Sex == Sex.Male ? "man" : "woman");

    /// <summary>The texts as one paragraph, each closed as a sentence.</summary>
    private static string Join(IEnumerable<string?> texts) => string.Join(" ", texts
        .Where(t => !string.IsNullOrWhiteSpace(t))
        .Select(t => t!.Trim())
        .Select(t => t[^1] is '.' or '!' or '?' ? t : t + "."));
}
