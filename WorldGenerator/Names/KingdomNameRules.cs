using model;
using WorldGenerator.Basics;

namespace WorldGenerator.Names;

/// <summary>The name of a kingdom and what it was drawn from.</summary>
/// <param name="Name">The name of the kingdom.</param>
/// <param name="RulingHouse">The surname of the ruling house; null when the ruling faction is not of the type Family.</param>
/// <param name="Human">The lead race of the ruling faction is human: the name comes from the word lists of the human races.</param>
/// <param name="Size">How large the kingdom is to the generator.</param>
public sealed record KingdomNaming(string Name, string? RulingHouse, bool Human, KingdomNameSize Size);

/// <summary>
/// The name of a kingdom (society-generation.md section 4.10): what the kingdom-name generator
/// is given for a kingdom. The lead race of the ruling faction picks the word lists, the persons
/// of the kingdom its size, and a ruling faction of the type Family is a house: it brings its
/// surname, in the name style of its lead race, and the suffixes of a house. A pure function of the kingdom's own ruling faction and
/// persons.
/// </summary>
public sealed class KingdomNameRules
{
    /// <summary>Hash purpose of the draws for the name of a kingdom.</summary>
    public const uint NamePurpose = 0x4b07;
    /// <summary>Hash purpose of the draws for the surname of the ruling house.</summary>
    public const uint HousePurpose = 0x4b08;

    /// <summary>A surname longer than this is drawn again.</summary>
    public const int HouseNameMaxLength = 12;
    /// <summary>How many surnames are drawn at most; the last one is kept whatever its length.</summary>
    public const int HouseNameAttempts = 10;

    private readonly KingdomNameParameters _parameters;
    private readonly uint _seed;

    /// <param name="seed">The seed of the foundation: it gives the draws.</param>
    public KingdomNameRules(ParameterSet parameters, uint seed = 0)
    {
        _parameters = parameters.Planning.Names;
        _seed = seed;
    }

    /// <summary>Small below the small limit, large above the large limit, middling between. Small wins where the limits cross.</summary>
    public KingdomNameSize SizeOf(long persons) =>
        persons < _parameters.SmallKingdomPersons ? KingdomNameSize.Small
        : persons > _parameters.LargeKingdomPersons ? KingdomNameSize.Large
        : KingdomNameSize.Middling;

    /// <summary>Whether a race is human.</summary>
    public static bool IsHuman(Race race) => race.Human;

    /// <summary>The name style of a race.</summary>
    public static NameStyle StyleOf(Race race) => race.NameStyle;

    /// <summary>
    /// The surname of the house that rules a kingdom, from the surname model of a name style:
    /// the style of the lead race of the house. A surname of more than
    /// <see cref="HouseNameMaxLength"/> characters is drawn again from the same stream.
    /// </summary>
    public string RulingHouse(GridCoord kingdom, NameStyle style) =>
        Surname(style, new Sfc32(Hashing.Hash4(_seed, HousePurpose, kingdom.I, kingdom.J)));

    /// <summary>
    /// A surname from the surname model of a name style. A surname of more than
    /// <see cref="HouseNameMaxLength"/> characters, or one that is <paramref name="taken"/>, is
    /// drawn again from the same stream, <see cref="HouseNameAttempts"/> times at most: the last
    /// one is kept whatever it is.
    /// </summary>
    public static string Surname(NameStyle style, Sfc32 rng, Func<string, bool>? taken = null)
    {
        var name = "";
        for (var attempt = 0; attempt < HouseNameAttempts; attempt++)
        {
            name = NameGenerator.Default.Generate(style, NameKind.Surname, rng);
            if (name.Length <= HouseNameMaxLength && taken?.Invoke(name) != true) break;
        }
        return name;
    }

    /// <summary>The name of a kingdom; null for a kingdom without a ruling faction.</summary>
    /// <param name="kingdom">The kingdom: the identity the draws are seeded from.</param>
    /// <param name="ruling">The ruling faction of the kingdom, or null.</param>
    /// <param name="persons">The potential population of the kingdom.</param>
    public KingdomNaming? Name(GridCoord kingdom, Faction? ruling, long persons)
    {
        if (ruling is null) return null;
        var human = IsHuman(ruling.LeadRace);
        var size = SizeOf(persons);
        var house = ruling.Type == FactionType.Family ? RulingHouse(kingdom, StyleOf(ruling.LeadRace)) : null;
        var ruler = house is null ? KingdomNameRuler.Other : KingdomNameRuler.House;
        var rng = new Sfc32(Hashing.Hash4(_seed, NamePurpose, kingdom.I, kingdom.J));
        return new KingdomNaming(KingdomNameGenerator.Generate(rng, human, size, ruler, house), house, human, size);
    }
}
