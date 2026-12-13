using model;

namespace Portraits;

/// <summary>
/// The text a picture of a coat of arms is drawn from (society-generation.md section 4.11 and
/// section 9): the <see cref="ImageStyle"/> of its world, a shield seen straight on against the
/// <see cref="ImageBackground"/>, the field with its division and its colors, the band, and the
/// figure with its count and its color. A kind of fauna or flora, a tool, a figure and a wonder
/// are said with their description, word for word, so that an invented kind looks the same on
/// every coat. The colors are said by the names of <see cref="Color"/>. The text knows no image
/// model and no workflow, and the coat is the truth: a picture that contradicts it is made again.
/// </summary>
public static class CoatPrompt
{
    /// <summary>What the picture frames. The background of the picture closes the sentence.</summary>
    public const string Frame =
        "One heraldic shield, a coat of arms, seen straight on and upright, the whole shield in the frame and nothing else in the picture,";

    /// <summary>Where three long figures stand: three spears do not sit two above and one below.</summary>
    public const string ThreeTall = "standing upright side by side in one row, each whole and apart from the others, none above another";

    /// <summary>The last words of the text: what a coat is not.</summary>
    public const string Close =
        "The design is flat and bold like a painted shield, in these colors only, with no lettering, no motto, no helmet, no crest and no supporters.";

    /// <summary>The prompt of the picture of a coat in the style and against the background of a foundation.</summary>
    public static string Coat(CoatOfArms arms, Foundation foundation) => Coat(arms, foundation.ImageStyle, foundation.ImageBackground);

    /// <summary>The prompt of the picture of a coat in a style and against a background.</summary>
    public static string Coat(CoatOfArms arms, ImageStyle style, ImageBackground background) => Join(
    [
        style.Prompt,
        $"{Frame} {background.Prompt}",
        $"The shield has {string.Format(arms.Division.Picture, Name(arms.Field), Name(arms.SecondField))}",
        Band(arms),
        Figure(arms),
        arms.Charge?.Description is { } description
            ? $"The figure takes its shape from this, and stays {Name(arms.ChargeColor)} whatever colors it names: {description}" : null,
        Close,
    ]);

    private static string? Band(CoatOfArms arms)
    {
        if (arms.Ordinary is not { } band) return null;
        var text = $"On the field lies {string.Format(band.Picture, Name(arms.OrdinaryColor))}";
        return string.IsNullOrEmpty(arms.Line?.Picture) ? text : $"{text}, {arms.Line.Picture}";
    }

    private static string? Figure(CoatOfArms arms)
    {
        if (arms.Charge is not { } charge) return null;
        var color = Name(arms.ChargeColor);
        var where = arms.Ordinary is null ? "in the middle of the shield" : "on the field beside the band";
        return arms.ChargeCount > 1
            ? $"On the shield are exactly {Count(arms.ChargeCount)} figures of the same {charge.Word}, each all {color}, {(arms.Ordinary is not null ? "set around the band" : charge.Tall ? ThreeTall : "two above and one below")}"
            : $"The one figure {where} is a large {charge.Word}, all {color}";
    }

    private static string Count(int count) => count switch { 2 => "two", 3 => "three", _ => count.ToString(System.Globalization.CultureInfo.InvariantCulture) };

    private static string Name(Color? color) => color?.Name.ToLowerInvariant() ?? "";

    /// <summary>The texts as one paragraph, each closed as a sentence.</summary>
    private static string Join(IEnumerable<string?> texts) => string.Join(" ", texts
        .Where(t => !string.IsNullOrWhiteSpace(t))
        .Select(t => t!.Trim())
        .Select(t => t[^1] is '.' or '!' or '?' ? t : t + "."));
}
