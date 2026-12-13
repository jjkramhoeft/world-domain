using System.Globalization;

namespace model;

/// <summary>
/// The seed for all the generation algorithms: the seed text and the number made from it.
/// A text of 1–9 digits is used as a number, anything else is hashed (xmur3).
/// </summary>
public readonly record struct Seed
{
    public const string DefaultText = "cellgen";

    public string Text { get; }
    public uint Value { get; }

    private Seed(string text, uint value)
    {
        Text = text;
        Value = value;
    }

    public static Seed Default => FromText(DefaultText);

    public static Seed FromText(string text)
    {
        var trimmed = (text ?? string.Empty).Trim();
        if (trimmed.Length is >= 1 and <= 9 && trimmed.All(c => c is >= '0' and <= '9'))
            return new Seed(trimmed, uint.Parse(trimmed, CultureInfo.InvariantCulture));
        return new Seed(trimmed, HashString(trimmed));
    }

    /// <summary>xmur3 over the UTF-16 code units of the text.</summary>
    private static uint HashString(string s)
    {
        unchecked
        {
            uint h = 1779033703u ^ (uint)s.Length;
            foreach (var c in s)
            {
                h = (h ^ c) * 3432918353u;
                h = (h << 13) | (h >> 19);
            }
            h = (h ^ (h >> 16)) * 2246822507u;
            h = (h ^ (h >> 13)) * 3266489909u;
            return h ^ (h >> 16);
        }
    }

    public override string ToString() => Text;
}

/// <summary>
/// Versions the generation algorithms only - not the parameters and not the storage schema.
/// </summary>
public readonly record struct GeneratorVersion(int Number)
{
    public override string ToString() => Number.ToString(CultureInfo.InvariantCulture);
}

/// <summary>
/// The root of the game world: the seed, the generator version and exactly one Parameter Set,
/// and how its pictures are made. All derived data is a pure function of the first three.
/// </summary>
/// <remarks>
/// A foundation is a value: another Parameter Set makes another foundation, whose derived data
/// is computed anew. The image style and the image background are read by the pictures only:
/// another style makes the same world, with other pictures.
/// </remarks>
public sealed record Foundation(Seed Seed, GeneratorVersion GeneratorVersion, ParameterSet Parameters)
{
    /// <summary>The style of every picture of the world.</summary>
    public ImageStyle ImageStyle { get; init; } = ImageStyle.Default;

    /// <summary>What every picture of the world shows behind the person.</summary>
    public ImageBackground ImageBackground { get; init; } = ImageBackground.Default;
}
