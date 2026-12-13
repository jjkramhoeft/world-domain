namespace model;

/// <summary>
/// What the pictures of a world show behind the person: its <see cref="Prompt"/> closes the
/// sentence that frames a picture, written for the image model. A foundation holds one, so
/// every picture of a world has one background. No generation rule reads it.
/// </summary>
public sealed class ImageBackground : StaticType<ImageBackground>
{
    public static readonly ImageBackground GreenField = new("greenField", "Green field",
        "against a green field under a blue sky with some clouds");
    public static readonly ImageBackground White = new("white", "White",
        "against a plain white background in soft even light");
    public static readonly ImageBackground Black = new("black", "Black",
        "against a plain black background in soft even light");
    public static readonly ImageBackground Neutral = new("neutral", "Neutral",
        "against a plain neutral background in soft even light");

    /// <summary>The background of a foundation that names none.</summary>
    public static ImageBackground Default => Neutral;

    /// <summary>The last words of the sentence that frames a picture, from "against" on, without the full stop.</summary>
    public string Prompt { get; }

    private ImageBackground(string id, string name, string prompt) : base(id, name) => Prompt = prompt;
}
