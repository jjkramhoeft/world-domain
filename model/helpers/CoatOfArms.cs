namespace model;

/// <summary>
/// The figure on a coat of arms: exactly one of a kind of fauna, a kind of flora, a tool, the
/// aspect of a belief, a figure or the type of a wonder (society-generation.md section 4.11).
/// </summary>
public sealed record ArmsCharge
{
    public Fauna? Fauna { get; private init; }
    public Flora? Flora { get; private init; }
    public Tool? Tool { get; private init; }
    public Aspect? Aspect { get; private init; }
    public Figure? Figure { get; private init; }
    public WonderType? Wonder { get; private init; }

    private ArmsCharge() { }

    /// <summary>A kind of fauna as a figure. The kind must have an emblem.</summary>
    public static ArmsCharge Of(Fauna fauna) => new() { Fauna = fauna, Word = Emblem(fauna.Emblem, fauna.Id), Description = fauna.Description };
    /// <summary>A kind of flora as a figure. The kind must have an emblem.</summary>
    public static ArmsCharge Of(Flora flora) => new() { Flora = flora, Word = Emblem(flora.Emblem, flora.Id), Description = flora.Description };
    public static ArmsCharge Of(Tool tool) => new() { Tool = tool, Word = tool.Name.ToLowerInvariant(), Description = tool.Description };
    /// <summary>The symbol of an aspect as a figure.</summary>
    public static ArmsCharge Of(Aspect aspect) => new() { Aspect = aspect, Word = aspect.Symbol.ToLowerInvariant(), Description = null };
    public static ArmsCharge Of(Figure figure) => new() { Figure = figure, Word = figure.Name.ToLowerInvariant(), Description = figure.Description };
    public static ArmsCharge Of(WonderType wonder) => new() { Wonder = wonder, Word = wonder.Name.ToLowerInvariant(), Description = wonder.Description };

    /// <summary>The figure in the words of a blazon: "stag", "hammer", "open hand".</summary>
    public string Word { get; private init; } = "";

    /// <summary>What the figure looks like: the text a picture of it is drawn from. Null for the symbol of an aspect.</summary>
    public string? Description { get; private init; }

    /// <summary>
    /// Whether the figure is long and stands upright: a tall figure of the list of figures, and
    /// every tool. Only the picture reads it: three of them stand side by side.
    /// </summary>
    public bool Tall => Figure?.Tall ?? Tool != null;

    /// <summary>The id of what the figure is, with its list: "fauna:redDeer".</summary>
    public string Id =>
        Fauna != null ? $"fauna:{Fauna.Id}" : Flora != null ? $"flora:{Flora.Id}" : Tool != null ? $"tool:{Tool.Id}"
        : Aspect != null ? $"aspect:{Aspect.Id}" : Figure != null ? $"figure:{Figure.Id}" : $"wonder:{Wonder!.Id}";

    private static string Emblem(string? emblem, string id) =>
        emblem ?? throw new ArgumentException($"The kind '{id}' has no emblem: it is no figure of a coat of arms.");
}

/// <summary>
/// A coat of arms (society-generation.md section 4.11): a field of one or two colors, on it a
/// band or none, and one or three of one figure or none. It says what is on the coat and
/// where each part came from, not where a part is drawn. Derived data.
/// </summary>
/// <param name="Division">How the field is parted.</param>
/// <param name="Field">The color of the field: the main color of the bearer.</param>
/// <param name="SecondField">The second color of a parted field; null on a plain field.</param>
/// <param name="Ordinary">The band; null without one.</param>
/// <param name="Line">The edge of the band; null without a band.</param>
/// <param name="OrdinaryColor">The color of the band; null without a band.</param>
/// <param name="OrdinarySource">What gave the band or its line; null without a band, and for a band nothing of the bearer gave.</param>
/// <param name="Charge">The figure; null without one.</param>
/// <param name="ChargeCount">How many of the figure: 1 or 3, and 0 without one.</param>
/// <param name="ChargeColor">The color of the figure: the secondary color of the bearer. Null without a figure.</param>
/// <param name="ChargeSource">What gave the figure; null without one.</param>
public sealed record CoatOfArms(
    FieldDivision Division, Color Field, Color? SecondField,
    Ordinary? Ordinary, OrdinaryLine? Line, Color? OrdinaryColor, ArmsSource? OrdinarySource,
    ArmsCharge? Charge, int ChargeCount, Color? ChargeColor, ArmsSource? ChargeSource)
{
    /// <summary>
    /// The coat in plain words: "Red, a gold bear", "Blue, a white wavy bar between three gold
    /// ships". The count is said, the place is not.
    /// </summary>
    public string Blazon
    {
        get
        {
            var ground = string.Format(Division.Blazon, Field.Name, SecondField?.Name.ToLowerInvariant());
            var band = Ordinary == null ? null : string.Format(Ordinary.Blazon, BandWords());
            var figure = Charge == null ? null
                : ChargeCount > 1 ? $"{CountWord(ChargeCount)} {ColorWord(ChargeColor)} {Plural(Charge.Word)}"
                : WithArticle($"{ColorWord(ChargeColor)} {Charge.Word}");
            return (band, figure) switch
            {
                (null, null) => ground,
                (null, _) => $"{ground}, {figure}",
                (_, null) => $"{ground}, {band}",
                _ => ChargeCount > 1 ? $"{ground}, {band} between {figure}" : $"{ground}, {band} and {figure}",
            };
        }
    }

    private string BandWords() =>
        string.IsNullOrEmpty(Line?.Blazon) ? ColorWord(OrdinaryColor) : $"{ColorWord(OrdinaryColor)} {Line.Blazon}";

    private static string ColorWord(Color? color) => color?.Name.ToLowerInvariant() ?? "";

    private static string CountWord(int count) => count switch { 2 => "two", 3 => "three", 4 => "four", 5 => "five", 6 => "six", _ => count.ToString(System.Globalization.CultureInfo.InvariantCulture) };

    private static string WithArticle(string words) =>
        words.Length > 0 && "aeiou".Contains(words[0]) ? $"an {words}" : $"a {words}";

    /// <summary>Words that are the same in the plural.</summary>
    private static readonly string[] Unchanged =
        ["moose", "reindeer", "deer", "salmon", "herring", "sturgeon", "tuna", "bison", "aurochs", "saiga", "bamboo", "papyrus", "ibex", "kelp", "eelgrass", "hands"];

    /// <summary>The plural of the word of a figure: its last word is the one that changes.</summary>
    internal static string Plural(string word)
    {
        var cut = word.LastIndexOf(' ') + 1;
        var (head, last) = (word[..cut], word[cut..]);
        if (Array.IndexOf(Unchanged, last) >= 0) return word;
        if (last.EndsWith("wolf") || last.EndsWith("leaf") || last.EndsWith("sheaf")) return head + last[..^1] + "ves";
        if (last == "ox") return head + "oxen";
        if (last.EndsWith('s') || last.EndsWith('x') || last.EndsWith("ch") || last.EndsWith("sh")) return head + last + "es";
        if (last.EndsWith('y') && last.Length > 1 && !"aeiou".Contains(last[^2])) return head + last[..^1] + "ies";
        return head + last + "s";
    }
}
