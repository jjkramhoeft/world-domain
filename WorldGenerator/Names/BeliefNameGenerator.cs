using model;
using WorldGenerator.Basics;

namespace WorldGenerator.Names;

/// <summary>The names of a belief, as the generator draws them.</summary>
public sealed record BeliefNames(
    string Founder, string HolyPlaceName, string Name, string ShortName, string Faithful, string Head, string Epithet);

/// <summary>
/// The names of a belief (society-generation.md section 11.7): from its aspect, its founder or
/// its holy place. The lists are data: adding, removing or reordering a word changes the names
/// of the beliefs of every world.
/// </summary>
public static class BeliefNameGenerator
{
    /// <summary>A founder of more letters is drawn again.</summary>
    public const int FounderMaxLength = 10;
    public const int FounderAttempts = 10;
    public const int PlaceAttempts = 20;
    /// <summary>A name of more characters falls back to the first pattern, and then to its symbol.</summary>
    public const int MaxLength = 36;

    /// <summary>
    /// Words no name of a belief holds: church and religion, the words of one faith of the real
    /// world, and names of real gods and faiths. The lists of the names are written without
    /// them. A founder comes from a name model, which can give one: such a founder is drawn again.
    /// A word of five letters or more bars every word that starts with it.
    /// </summary>
    public static readonly IReadOnlyList<string> Barred =
    [
        "church", "religion", "cathedral", "abbey", "monastery", "parish", "bishop", "christen", "mosque", "synagogue",
        "pope", "saint", "gospel", "cult", "islam", "hindu", "buddh", "christ", "thor", "athena", "zeus", "odin", "allah",
        "jesus", "mohammed", "muhammad", "krishna", "shiva", "vishnu", "jehovah", "yahweh", "satan",
    ];

    /// <summary>Whether a text holds a barred word.</summary>
    public static bool IsBarred(string text)
    {
        foreach (var word in text.Split([' ', '-', '\'', ',', '.', ':'], StringSplitOptions.RemoveEmptyEntries))
            foreach (var barred in Barred)
                if (word.StartsWith(barred, StringComparison.OrdinalIgnoreCase) && (barred.Length > 4 || word.Length == barred.Length))
                    return true;
        return false;
    }

    /// <summary>What kind of thing a belief is, by the index of its bent. The word shows the bent at a glance.</summary>
    public static readonly IReadOnlyList<IReadOnlyList<string>> Bodies =
    [
        ["Mystery", "Faith", "Vigil", "Presence", "Revelation", "Calling"],
        ["Way", "Path", "Rule", "Rite", "Vow", "Observance", "Discipline"],
        ["Doctrine", "Teaching", "Measure", "Reckoning", "Accord", "Cause", "Charter"],
    ];

    /// <summary>The words for the faithful of any belief.</summary>
    public static readonly IReadOnlyList<string> FaithfulWords = ["Keepers", "Children", "Witnesses", "Servants", "Watchers", "Heirs"];

    /// <summary>
    /// The weights of the eight patterns of a name, by the index of the bent: the body of a
    /// wording, the body of the epithet, the symbol, the founder's body, the founder as an
    /// adjective, the body of the holy place, the faithful of the epithet, a coined word.
    /// </summary>
    public static readonly IReadOnlyList<IReadOnlyList<double>> PatternWeights =
    [
        [4, 4, 2, 0.5, 0.5, 1.5, 2, 1],
        [3, 2, 1, 4, 2, 2, 1, 1],
        [3, 1, 1, 3, 3, 2, 0.5, 0.5],
    ];

    /// <summary>The words of every list a name is built from: what the rule of words is held against.</summary>
    public static IEnumerable<string> Words => Bodies.SelectMany(b => b).Concat(FaithfulWords).Concat(["Voice", "Warden", "Chair"]);

    /// <summary>
    /// The names of one belief. The numbers are taken from <paramref name="rng"/> in a fixed
    /// order: the founder, the holy place, the wording, the epithet, the body, the word for
    /// the faithful, the pattern, and a coined word where the pattern asks for one.
    /// </summary>
    public static BeliefNames Draw(Sfc32 rng, Aspect aspect, BeliefBent bent, Race race, Sex sex)
    {
        var lexicon = SettlementNameRules.LexiconOf(race);

        var founder = "";
        for (var attempt = 0; attempt < FounderAttempts; attempt++)
        {
            founder = NameGenerator.Default.Generate(race.NameStyle, sex == Sex.Male ? NameKind.Male : NameKind.Female, rng);
            if (founder.Length <= FounderMaxLength && !IsBarred(founder)) break;
        }

        var sites = SitesOf(aspect.HolyPlace);
        var place = "";
        for (var attempt = 0; attempt < PlaceAttempts; attempt++)
        {
            var drawn = SettlementNameGenerator.Draw(rng, lexicon, sites);
            place = drawn.Name;
            if (drawn.Valid && !HolyPlaceKind.All.Any(k => string.Equals(k.Name, place, StringComparison.OrdinalIgnoreCase))) break;
        }

        var wording = Pick(aspect.Wordings, rng.Next());
        var epithet = Pick(aspect.Epithets, rng.Next());
        var body = Pick(Bodies[bent.Index], rng.Next());
        var faithfulWord = Pick(FaithfulWords, rng.Next());

        var weights = PatternWeights[bent.Index];
        var canCoin = lexicon.Tongues.Any(t => t.Syllables is not null);
        var x = rng.Next() * weights.Where((_, i) => i != 7 || canCoin).Sum();
        var pattern = 0;
        for (var i = 0; i < weights.Count; i++)
        {
            if (i == 7 && !canCoin) continue;
            pattern = i;
            x -= weights[i];
            if (x < 0) break;
        }

        var coined = pattern == 7 ? SettlementNameGenerator.Coined(rng, lexicon) : null;
        if (pattern == 7 && (coined is null || coined.Length is < SettlementNameGenerator.MinLength or > SettlementNameGenerator.MaxLength))
            pattern = 0;

        var adjective = Adjective(founder);
        var name = pattern switch
        {
            1 => $"the {body} of the {epithet}",
            2 => $"the {aspect.Symbol}",
            3 => $"{NameGenerator.Genitive(founder)} {body}",
            4 => $"the {adjective} {body}",
            5 => $"the {body} of {place}",
            6 => $"the {faithfulWord} of the {epithet}",
            7 => coined!,
            _ => $"the {body} of {wording}",
        };
        if (name.Length > MaxLength)
        {
            pattern = 0;
            name = $"the {body} of {wording}";
            if (name.Length > MaxLength)
            {
                pattern = 2;
                name = $"the {aspect.Symbol}";
            }
        }

        var shortName = pattern switch
        {
            3 or 4 => NameGenerator.Genitive(founder),
            5 => place,
            7 => coined!,
            _ => $"the {aspect.Symbol}",
        };
        var faithful = pattern switch
        {
            3 or 4 => $"the {adjective}s",
            6 => $"the {faithfulWord}",
            _ => $"the {aspect.Faithful}",
        };
        var head = bent == BeliefBent.Mystery ? $"the Voice of the {epithet}"
            : bent == BeliefBent.Practice ? $"the Warden of the {body}"
            : $"the Chair of the {body}";

        return new BeliefNames(founder, place, name, shortName, faithful, head, $"the {epithet}");
    }

    /// <summary>The site classes the name of a holy place is drawn with: a place of the land, never a town.</summary>
    public static SiteClass[] SitesOf(HolyPlaceKind kind) =>
        kind == HolyPlaceKind.Cave ? [SiteClass.Hill, SiteClass.Delve]
        : kind == HolyPlaceKind.Peak ? [SiteClass.Hill]
        : kind == HolyPlaceKind.Grove ? [SiteClass.Wood]
        : kind == HolyPlaceKind.Spring ? [SiteClass.Mere, SiteClass.Ford, SiteClass.Meeting]
        : [SiteClass.Hill, SiteClass.Wood, SiteClass.Field, SiteClass.Mere, SiteClass.Ford, SiteClass.Waste];

    /// <summary>The founder as an adjective: "Edrithine", "Vorzakite", "Noran", and a name on -an or -en as it stands.</summary>
    public static string Adjective(string founder)
    {
        if (founder.Length < 3) return founder + "ine";
        if (founder.EndsWith("an", StringComparison.OrdinalIgnoreCase) || founder.EndsWith("en", StringComparison.OrdinalIgnoreCase)) return founder;
        var last = char.ToLowerInvariant(founder[^1]);
        return last switch
        {
            'a' => founder + "n",
            'e' or 'i' or 'y' => founder.TrimEnd('e', 'i', 'y') is { Length: >= 2 } stem ? stem + "ine" : founder + "ne",
            'o' or 'u' => founder + "an",
            'k' or 'g' or 't' or 'd' or 'p' or 'b' or 'z' or 'x' or 'c' => founder + "ite",
            _ => founder + "ine",
        };
    }

    private static string Pick(IReadOnlyList<string> words, double u) => words[Math.Min(words.Count - 1, (int)(u * words.Count))];
}
