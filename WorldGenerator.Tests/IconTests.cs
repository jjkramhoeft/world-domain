using System.Net;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Icons;
using model;

namespace WorldGenerator.Tests;

/// <summary>
/// The icon set holds exactly one well-formed icon for every race, biome, resource, ability and facet. Its glyphs
/// are drawn by the same rules, and a group of glyphs named by a list holds values of that list. The gallery of
/// the demo shows the glyphs in the order of the set.
/// </summary>
public class IconTests
{
    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

    public static TheoryData<string, string, string> Icons()
    {
        var data = new TheoryData<string, string, string>();
        foreach (var race in Race.All) data.Add(IconSet.Races, race.Id, race.Name);
        foreach (var biome in Biome.All) data.Add(IconSet.Biomes, biome.Id, biome.Name);
        foreach (var resource in Resource.All) data.Add(IconSet.Resources, resource.Id, resource.Name);
        foreach (var ability in Ability.All) data.Add(IconSet.Abilities, ability.Id, ability.Name);
        foreach (var facet in Facet.All) data.Add(IconSet.Facets, facet.Id, facet.Name);
        return data;
    }

    /// <summary>The group and the id of every glyph.</summary>
    public static TheoryData<string, string> Glyphs()
    {
        var data = new TheoryData<string, string>();
        foreach (var (group, id) in IconSet.GlyphFiles) data.Add(group, id);
        return data;
    }

    private static string Title(string svg) => XDocument.Parse(svg).Root!.Element(Svg + "title")?.Value ?? "";

    private static string Read(string folder, string id) =>
        folder == IconSet.Races ? IconSet.Svg(Race.FromId(id))
        : folder == IconSet.Biomes ? IconSet.Svg(Biome.FromId(id))
        : folder == IconSet.Resources ? IconSet.Svg(Resource.FromId(id))
        : folder == IconSet.Abilities ? IconSet.Svg(Ability.FromId(id))
        : IconSet.Svg(Facet.FromId(id));

    [Fact]
    public void TheFilesAreTheValuesOfTheLists()
    {
        var expected = Race.All.Select(r => $"{IconSet.Races}/{r.Id}")
            .Concat(Biome.All.Select(b => $"{IconSet.Biomes}/{b.Id}"))
            .Concat(Resource.All.Select(r => $"{IconSet.Resources}/{r.Id}"))
            .Concat(Ability.All.Select(a => $"{IconSet.Abilities}/{a.Id}"))
            .Concat(Facet.All.Select(f => $"{IconSet.Facets}/{f.Id}"))
            .Order(StringComparer.Ordinal);

        Assert.Equal(expected, IconSet.Files.Where(f => !f.StartsWith(IconSet.Glyphs + "/", StringComparison.Ordinal)));
    }

    [Theory]
    [MemberData(nameof(Icons))]
    public void AnIconIsDrawnByTheRulesOfTheSet(string folder, string id, string name) =>
        AssertDrawnByTheRules(Read(folder, id), name);

    [Theory]
    [MemberData(nameof(Glyphs))]
    public void AGlyphIsDrawnByTheRulesOfTheSet(string group, string id)
    {
        var svg = IconSet.Glyph(group, id);
        var title = Title(svg);
        Assert.False(string.IsNullOrWhiteSpace(title), $"The glyph '{group}/{id}' has no title.");
        AssertDrawnByTheRules(svg, title);
    }

    /// <summary>A glyph in a group named by a list is a value of that list, with the name of the value as its title.</summary>
    [Theory]
    [MemberData(nameof(Glyphs))]
    public void AGlyphOfAListIsAValueOfIt(string group, string id)
    {
        if (!IconSet.GlyphLists.TryGetValue(group, out var values)) return;
        var value = values.SingleOrDefault(v => v.Id == id);
        Assert.True(value.Id is not null, $"The glyph '{group}/{id}' is no value of its list.");
        Assert.Equal(value.Name, Title(IconSet.Glyph(group, id)));
    }

    private static void AssertDrawnByTheRules(string svg, string name)
    {
        var root = XDocument.Parse(svg).Root!;

        Assert.Equal(Svg + "svg", root.Name);
        Assert.Equal("0 0 32 32", root.Attribute("viewBox")?.Value);
        Assert.Equal("32", root.Attribute("width")?.Value);
        Assert.Equal("32", root.Attribute("height")?.Value);
        Assert.Equal("none", root.Attribute("fill")?.Value);
        Assert.Equal("currentColor", root.Attribute("stroke")?.Value);
        Assert.Equal("2", root.Attribute("stroke-width")?.Value);
        Assert.Equal("round", root.Attribute("stroke-linecap")?.Value);
        Assert.Equal("round", root.Attribute("stroke-linejoin")?.Value);
        Assert.Equal(name, root.Element(Svg + "title")?.Value);

        foreach (var element in root.DescendantsAndSelf())
        {
            // The only color is currentColor, so the icon takes the color of the place it is shown in.
            Assert.Null(element.Attribute("style"));
            foreach (var paint in new[] { "fill", "stroke" })
                if (element.Attribute(paint) is { } attribute)
                    Assert.Contains(attribute.Value, new[] { "none", "currentColor" });

            // The only tone is a fill of 20 % of that color: nothing else is faint.
            Assert.Null(element.Attribute("opacity"));
            Assert.Null(element.Attribute("stroke-opacity"));
            if (element.Attribute("fill-opacity") is { } tone)
            {
                Assert.Equal(".2", tone.Value);
                Assert.Equal("currentColor", element.Attribute("fill")?.Value);
            }

            // Every line is drawn as the root says: no part of an icon has a line of its own width or ends.
            if (element == root) continue;
            foreach (var line in new[] { "stroke-width", "stroke-linecap", "stroke-linejoin", "stroke-dasharray" })
                Assert.Null(element.Attribute(line));
        }
    }

    /// <summary>
    /// A drawing stands for one thing in the whole set, not only in its list: a race and a vocation never share one.
    /// That two icons are not the same picture drawn twice by hand, such as two hourglasses, no test can hold:
    /// it is looked for in Icons/index.html when an icon is drawn.
    /// </summary>
    [Fact]
    public void NoTwoIconsOfTheSetAreTheSameDrawing()
    {
        var drawings = Icons().Select(row => (File: $"{row[0]}/{row[1]}", Svg: Read((string)row[0], (string)row[1])))
            .Concat(IconSet.GlyphFiles.Select(g => (File: $"{IconSet.Glyphs}/{g.Group}/{g.Id}", Svg: IconSet.Glyph(g.Group, g.Id))))
            .Select(icon =>
            {
                var root = XDocument.Parse(icon.Svg).Root!;
                root.Element(Svg + "title")?.Remove();
                return (icon.File, Drawing: root.ToString(SaveOptions.DisableFormatting));
            });

        var twice = drawings.GroupBy(d => d.Drawing).Where(same => same.Count() > 1)
            .Select(same => string.Join(" = ", same.Select(d => d.File)));
        Assert.Empty(twice);
    }

    /// <summary>
    /// Icons/index.html is written by hand: it shows every icon once, with its name, in the order of the lists. Then
    /// it shows every glyph once, with its title, a group in one piece, and a group named by a list in the order of it.
    /// </summary>
    [Fact]
    public void ThePageShowsEveryIconInTheOrderOfTheLists()
    {
        var page = File.ReadAllText(Path.Combine(RepositoryRoot(), "Icons", "index.html"));

        var shown = Regex.Matches(page, """<img src="([^"]+)\.svg"[^>]*><figcaption>([^<]+)<""")
            .Select(m => $"{m.Groups[1].Value}: {WebUtility.HtmlDecode(m.Groups[2].Value)}").ToList();
        var glyphs = shown.Where(line => line.StartsWith(IconSet.Glyphs + "/", StringComparison.Ordinal)).ToList();
        var expected = Icons().Select(row => $"{row[0]}/{row[1]}: {row[2]}");
        var expectedGlyphs = IconSet.GlyphFiles
            .Select(g => $"{IconSet.Glyphs}/{g.Group}/{g.Id}: {Title(IconSet.Glyph(g.Group, g.Id))}")
            .Order(StringComparer.Ordinal);

        Assert.Equal(expected, shown.Take(shown.Count - glyphs.Count));
        Assert.Equal(expectedGlyphs, glyphs.Order(StringComparer.Ordinal));
        Assert.Equal(glyphs, shown.TakeLast(glyphs.Count));

        // "Glyphs/Vocations/farmer: Farmer" is the group "Vocations" and the id "farmer".
        var files = glyphs.Select(line => line[..line.IndexOf(':')].Split('/')).Select(p => (Group: p[1], Id: p[2])).ToList();
        var groups = files.Select(f => f.Group).Where((group, i) => i == 0 || group != files[i - 1].Group).ToList();
        Assert.Equal(groups.Distinct(), groups);
        foreach (var (group, values) in IconSet.GlyphLists)
        {
            var ids = files.Where(f => f.Group == group).Select(f => f.Id).ToList();
            Assert.Equal(values.Select(v => v.Id).Where(ids.Contains), ids);
        }
    }

    private static string RepositoryRoot()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
            if (File.Exists(Path.Combine(folder.FullName, "world-domain.slnx")))
                return folder.FullName;
        throw new InvalidOperationException("The tests do not run inside the repository: world-domain.slnx was not found.");
    }
}
