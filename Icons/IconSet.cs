using System.Collections.Concurrent;
using System.Reflection;
using model;

namespace Icons;

/// <summary>
/// The icons of the reference data: one SVG file for every <see cref="Race"/>, <see cref="Biome"/>,
/// <see cref="Resource"/>, <see cref="Ability"/> and <see cref="Facet"/>, in the folder of its list
/// and named by the id of the value (<c>Races/elf.svg</c>). The files are embedded in the assembly.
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
    /// Every icon file of the set as "folder/id", such as "Races/elf": what the tests hold against
    /// the lists of the reference data.
    /// </summary>
    public static IReadOnlyList<string> Files { get; } =
    [
        .. assembly.GetManifestResourceNames()
            .Where(n => n.StartsWith(Prefix, StringComparison.Ordinal) && n.EndsWith(Suffix, StringComparison.Ordinal))
            .Select(n => n[Prefix.Length..^Suffix.Length].Replace('.', '/'))
            .Order(StringComparer.Ordinal),
    ];

    private static string Read(string folder, string id) =>
        cache.GetOrAdd($"{Prefix}{folder}.{id}{Suffix}", static (name, key) =>
        {
            using var stream = assembly.GetManifestResourceStream(name)
                ?? throw new InvalidOperationException($"No icon '{key.folder}/{key.id}.svg' in the Icons project.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }, (folder, id));
}
