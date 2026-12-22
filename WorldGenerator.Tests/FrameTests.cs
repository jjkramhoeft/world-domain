using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Frames;

namespace WorldGenerator.Tests;

/// <summary>The decorative frames: the drawings are those of the frames repository, and a page can color them.</summary>
public class FrameTests
{
    private static string Svg(string style, int width, int height, string seed) =>
        FrameGenerator.GenerateSvg(new FrameOptions { Style = style, Width = width, Height = height, Seed = seed });

    private static string Hash(string svg) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(svg)))[..16];

    /// <summary>Reference hashes of the frames repository at commit 00380b8, seed "1": 168 by 168 and 800 by 600.</summary>
    [Theory]
    [InlineData("art-deco", "17d452498458fad9", "2be6549209fefb6c")]
    [InlineData("botanical", "527deba911557107", "973a5c6b31d4bfde")]
    [InlineData("whiplash", "4d95ebe4f2f95db6", "5fe432c40c3cc187")]
    [InlineData("art-nouveau", "66b3184103615478", "f7d28c29d72b0ed1")]
    [InlineData("victorian", "ca2309cc477a0cf9", "9a96567613fea4e3")]
    [InlineData("geometric", "4f06d3b181dc4064", "7a0e341318abde4e")]
    [InlineData("engraved", "937a1db2b7717d97", "002ad3b1ee3a652f")]
    [InlineData("organic", "039ce7ebe2f48a0a", "1337a2407850fb28")]
    [InlineData("calligraphic", "f928acee2357061b", "d3895f780d41e89b")]
    [InlineData("modern", "5649f987fed080f4", "a0b5df9d1aff0c3d")]
    [InlineData("classic", "7c9a68380e650a8f", "b86da9d3a2db5066")]
    public void AFrameIsTheDrawingOfTheSourceRepository(string style, string small, string large)
    {
        Assert.Equal(small, Hash(Svg(style, 168, 168, "1")));
        Assert.Equal(large, Hash(Svg(style, 800, 600, "1")));
    }

    public static TheoryData<string> Styles() => new(FrameGenerator.Styles.Select(s => s.Id));

    /// <summary>The page swaps the two colors for its own, so there may be no third.</summary>
    [Theory]
    [MemberData(nameof(Styles))]
    public void AFrameHasTwoColorsOnly(string style)
    {
        for (var seed = 1; seed <= 20; seed++)
            foreach (Match paint in Regex.Matches(Svg(style, 168, 168, seed.ToString()), "(?:fill|stroke)=\"([^\"]*)\""))
                Assert.Contains(paint.Groups[1].Value, new[] { "none", Geom.INK, Geom.PAPER });
    }

    [Theory]
    [MemberData(nameof(Styles))]
    public void ASeedGivesOneFrameAndAnotherSeedAnother(string style)
    {
        Assert.Equal(Svg(style, 512, 512, "11"), Svg(style, 512, 512, "11"));
        Assert.Equal(5, Enumerable.Range(1, 5).Select(seed => Svg(style, 512, 512, seed.ToString())).Distinct().Count());
    }

    [Fact]
    public void BadInputIsRefusedWithAReason()
    {
        Assert.Contains("Unknown style", Assert.Throws<FrameException>(() => Svg("nope", 512, 512, "1")).Message);
        Assert.Contains("width must be", Assert.Throws<FrameException>(() => Svg("classic", 95, 512, "1")).Message);
    }
}
