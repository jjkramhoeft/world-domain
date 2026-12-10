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
/// and a glyph is named by an id of its own, unique over all groups. A group named by a list of the reference data
/// (<c>Vocations</c>, <c>Convictions</c>) holds values of that list, named by their ids, but need not hold all of them.
/// </para>
/// <para>
/// Every icon is drawn the same way: a size and a view box of 32 by 32, lines of width 2 with round caps and
/// joins, and <c>currentColor</c> as the only color, with a fill of 20 % of it as a tone. So an
/// icon takes the text color of the place it is shown in, and is tinted by setting that color.
/// The <c>title</c> of an icon is the name of its value.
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

    /// <summary>The SVG document of a glyph, by its id: the name of its file in its group, such as "household".</summary>
    public static string Glyph(string id) =>
        glyphGroups.TryGetValue(id, out var group)
            ? Read($"{Glyphs}.{group}", id)
            : throw new InvalidOperationException($"No glyph '{id}' in the Icons project.");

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
    /// Every glyph as its group and its id, such as ("Persons", "household"), in the order of the groups and then
    /// of the ids. It reads <see cref="Files"/>, so it stays after it: the static members are set in the order of
    /// the text.
    /// </summary>
    public static IReadOnlyList<(string Group, string Id)> GlyphFiles { get; } =
    [
        .. Files.Where(f => f.StartsWith(Glyphs + "/", StringComparison.Ordinal))
            .Select(f => f.Split('/'))
            .Select(parts => (parts[1], parts[2])),
    ];

    // The group of every glyph, by its id. Two glyphs with one id would fail here, when the set is first read.
    private static readonly Dictionary<string, string> glyphGroups = GlyphFiles.ToDictionary(g => g.Id, g => g.Group);

    private static string Read(string folder, string id) =>
        cache.GetOrAdd($"{Prefix}{folder}.{id}{Suffix}", static (name, key) =>
        {
            using var stream = assembly.GetManifestResourceStream(name)
                ?? throw new InvalidOperationException($"No icon '{key.folder}/{key.id}.svg' in the Icons project.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }, (folder, id));
}
