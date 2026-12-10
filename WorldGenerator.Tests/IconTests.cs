using System.Net;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Icons;
using model;

namespace WorldGenerator.Tests;

/// <summary>The icon set holds exactly one well-formed icon for every race, biome, resource, ability and facet.</summary>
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

        Assert.Equal(expected, IconSet.Files);
    }

    [Theory]
    [MemberData(nameof(Icons))]
    public void AnIconIsDrawnByTheRulesOfTheSet(string folder, string id, string name)
    {
        var root = XDocument.Parse(Read(folder, id)).Root!;

        Assert.Equal(Svg + "svg", root.Name);
        Assert.Equal("0 0 32 32", root.Attribute("viewBox")?.Value);
        Assert.Equal("32", root.Attribute("width")?.Value);
        Assert.Equal("32", root.Attribute("height")?.Value);
        Assert.Equal("none", root.Attribute("fill")?.Value);
        Assert.Equal("currentColor", root.Attribute("stroke")?.Value);
        Assert.Equal(name, root.Element(Svg + "title")?.Value);

        // The only color is currentColor, so the icon takes the color of the place it is shown in.
        foreach (var element in root.DescendantsAndSelf())
        {
            Assert.Null(element.Attribute("style"));
            foreach (var paint in new[] { "fill", "stroke" })
                if (element.Attribute(paint) is { } attribute)
                    Assert.Contains(attribute.Value, new[] { "none", "currentColor" });
        }
    }

    [Fact]
    public void NoTwoIconsOfAListAreTheSameDrawing()
    {
        foreach (var list in Icons().GroupBy(row => (string)row[0]))
        {
            var drawings = list.Select(row =>
            {
                var root = XDocument.Parse(Read((string)row[0], (string)row[1])).Root!;
                root.Element(Svg + "title")?.Remove();
                return root.ToString(SaveOptions.DisableFormatting);
            }).ToList();

            Assert.Equal(drawings.Count, drawings.Distinct().Count());
        }
    }

    /// <summary>Icons/index.html is written by hand: it shows every icon once, with its name, in the order of the lists.</summary>
    [Fact]
    public void ThePageShowsEveryIconInTheOrderOfTheLists()
    {
        var page = File.ReadAllText(Path.Combine(RepositoryRoot(), "Icons", "index.html"));

        var shown = Regex.Matches(page, """<img src="([^"]+)\.svg"[^>]*><figcaption>([^<]+)<""")
            .Select(m => $"{m.Groups[1].Value}: {WebUtility.HtmlDecode(m.Groups[2].Value)}");
        var expected = Icons().Select(row => $"{row[0]}/{row[1]}: {row[2]}");

        Assert.Equal(expected, shown);
    }

    private static string RepositoryRoot()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
            if (File.Exists(Path.Combine(folder.FullName, "world-domain.slnx")))
                return folder.FullName;
        throw new InvalidOperationException("The tests do not run inside the repository: world-domain.slnx was not found.");
    }
}
