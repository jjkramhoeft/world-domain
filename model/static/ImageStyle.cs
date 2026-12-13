namespace model;

/// <summary>
/// How the pictures of a world are made: its <see cref="Prompt"/> is the first words of the text
/// of a picture, written for the image model. A foundation holds one, so every picture of a
/// world is in one style. No generation rule reads it.
/// </summary>
public sealed class ImageStyle : StaticType<ImageStyle>
{
    public static readonly ImageStyle RealisticPhotography = new("realisticPhotography", "Realistic Photography",
        "Realistic photograph, taken with a portrait lens in natural light, with sharp focus and lifelike detail.");
    public static readonly ImageStyle Cartoon = new("cartoon", "Cartoon",
        "Cartoon illustration with bold clean outlines, simplified shapes and flat bright colors.");
    public static readonly ImageStyle Anime = new("anime", "Anime",
        "Anime illustration with clean line art, cel shading and large expressive eyes.");
    public static readonly ImageStyle Painted = new("painted", "Painted",
        "Oil painting in the manner of a realistic fantasy illustration, with visible brushwork.");

    /// <summary>The style of a foundation that names none.</summary>
    public static ImageStyle Default => Painted;

    /// <summary>The first words of the text of a picture: one sentence.</summary>
    public string Prompt { get; }

    private ImageStyle(string id, string name, string prompt) : base(id, name) => Prompt = prompt;
}
