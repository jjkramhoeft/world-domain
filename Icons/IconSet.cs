using System.Collections.Concurrent;
using System.Reflection;
using model;

namespace Icons;

/// <summary>
/// The icons of the reference data: one SVG file for every <see cref="Race"/>, <see cref="Biome"/>,
/// <see cref="Resource"/>, <see cref="Ability"/> and <see cref="Facet"/>, in the folder of its list
/// and named by the id of the value (<c>Races/elf.svg</c>). The files are embedded in the assembly.
/// <para>
/// Beside them are the glyphs (<c>Glyphs/</c>): what a view shows that is not a value of one of those lists,
/// such as a household, a county or the temperature, and the values of other lists that a view shows, such
/// as a vocation or a conviction. The glyphs are in groups, one folder each (<c>Glyphs/Persons/household.svg</c>),
/// and a glyph is named by its group and an id of its own in it: two groups may each hold a "servant". A group
/// named by a list of the reference data (<see cref="GlyphLists"/>) holds values of that list, named by their
/// ids, but need not hold all of them. A glyph stands for one thing: a view that needs a picture for another
/// thing gets a glyph of its own. A picture stands for one thing too: no two icons of the set show the same
/// object, whatever their lists.
/// </para>
/// <para>
/// Every icon is drawn the same way: a size and a view box of 32 by 32, drawn on that grid and not scaled to it,
/// with its points on whole and half pixels where the drawing allows, lines of width 2 with round caps and joins,
/// and <c>currentColor</c> as the only color, with a fill of 20 % of it as the only tone. So an icon takes the text color of the place it is shown in, and is tinted by setting that
/// color. The <c>title</c> of an icon is the name of its value. An icon is drawn to be read at 20 pixels and
/// up: a view shows none smaller than <see cref="SmallestSize"/>.
/// </para>
/// </summary>
public static class IconSet
{
    public const string Races = "Races";
    public const string Biomes = "Biomes";
    public const string Resources = "Resources";
    public const string Abilities = "Abilities";
    public const string Facets = "Facets";
    public const string Glyphs = "Glyphs";

    /// <summary>The smallest size an icon is shown in, in pixels: below it a line of width 2 is thinner than one pixel.</summary>
    public const int SmallestSize = 20;

    private const string Prefix = "Icons.";
    private const string Suffix = ".svg";

    private static readonly Assembly assembly = typeof(IconSet).Assembly;
    private static readonly ConcurrentDictionary<string, string> cache = new();

    /// <summary>The SVG document of the icon of a race.</summary>
    public static string Svg(Race race) => Read(Races, race.Id);

    /// <summary>The SVG document of the icon of a biome.</summary>
    public static string Svg(Biome biome) => Read(Biomes, biome.Id);

    /// <summary>The SVG document of the icon of a resource.</summary>
    public static string Svg(Resource resource) => Read(Resources, resource.Id);

    /// <summary>The SVG document of the icon of an ability.</summary>
    public static string Svg(Ability ability) => Read(Abilities, ability.Id);

    /// <summary>The SVG document of the icon of a facet.</summary>
    public static string Svg(Facet facet) => Read(Facets, facet.Id);

    /// <summary>
    /// The SVG document of a glyph, by its group and its id: the folder and the name of its file, such as
    /// "Persons" and "household".
    /// </summary>
    public static string Glyph(string group, string id) => Read($"{Glyphs}.{group}", id);

    /// <summary>
    /// Every icon file of the set as "folder/id", such as "Races/elf" or "Glyphs/Persons/household": what the tests
    /// hold against the lists of the reference data.
    /// </summary>
    public static IReadOnlyList<string> Files { get; } =
    [
        .. assembly.GetManifestResourceNames()
            .Where(n => n.StartsWith(Prefix, StringComparison.Ordinal) && n.EndsWith(Suffix, StringComparison.Ordinal))
            .Select(n => n[Prefix.Length..^Suffix.Length].Replace('.', '/'))
            .Order(StringComparer.Ordinal),
    ];

    /// <summary>
    /// The groups of glyphs named by a list of the reference data, each with the ids and the names of the values
    /// of its list, in the order of the list. A glyph of such a group is one of these values.
    /// </summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<(string Id, string Name)>> GlyphLists { get; } =
        new Dictionary<string, IReadOnlyList<(string Id, string Name)>>
        {
            ["Elevations"] = Values(Elevation.All),
            ["SettlementKinds"] = Values(SettlementKind.All),
            ["FactionRoles"] = Values(FactionRole.All),
            ["FactionTypes"] = Values(FactionType.All),
            ["OppositionGrounds"] = Values(OppositionGround.All),
            ["Sexes"] = Values(Sex.All),
            ["HouseholdRoles"] = Values(HouseholdRole.All),
            ["Convictions"] = Values(Conviction.All),
            ["VocationSectors"] = Values(VocationSector.All),
            ["Vocations"] = Values(Vocation.All),
        };

    // The order the groups of glyphs are shown in. A group that is not named here comes after them, by its name.
    private static readonly string[] groupOrder =
    [
        "Map", "Elevations", "Kingdoms", "SettlementKinds", "Factions", "FactionRoles", "FactionTypes",
        "OppositionGrounds", "Persons", "Regards", "Sexes", "HouseholdRoles", "Convictions", "VocationSectors", "Vocations",
    ];

    /// <summary>
    /// Every glyph as its group and its id, such as ("Persons", "household"): the groups in the order they are
    /// shown in, a group named by a list in the order of its list, and another group by the ids. It reads
    /// <see cref="Files"/> and <see cref="GlyphLists"/>, so it stays after them: the static members are set in the
    /// order of the text.
    /// </summary>
    public static IReadOnlyList<(string Group, string Id)> GlyphFiles { get; } =
    [
        .. Files.Where(f => f.StartsWith(Glyphs + "/", StringComparison.Ordinal))
            .Select(f => f.Split('/'))
            .Select(parts => (Group: parts[1], Id: parts[2]))
            .OrderBy(g => Array.IndexOf(groupOrder, g.Group) is var at and >= 0 ? at : int.MaxValue)
            .ThenBy(g => g.Group, StringComparer.Ordinal)
            .ThenBy(g => GlyphLists.TryGetValue(g.Group, out var values) ? IndexOf(values, g.Id) : 0)
            .ThenBy(g => g.Id, StringComparer.Ordinal),
    ];

    private static (string Id, string Name)[] Values<T>(IReadOnlyList<T> all) where T : StaticType<T> =>
        [.. all.Select(v => (v.Id, v.Name))];

    // The place of a value in its list. A glyph that is no value of the list of its group goes last: a test fails on it.
    private static int IndexOf(IReadOnlyList<(string Id, string Name)> values, string id)
    {
        for (var i = 0; i < values.Count; i++)
            if (values[i].Id == id) return i;
        return int.MaxValue;
    }

    private static string Read(string folder, string id) =>
        cache.GetOrAdd($"{Prefix}{folder}.{id}{Suffix}", static (name, key) =>
        {
            using var stream = assembly.GetManifestResourceStream(name)
                ?? throw new InvalidOperationException($"No icon '{key.folder.Replace('.', '/')}/{key.id}.svg' in the Icons project.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }, (folder, id));
}
