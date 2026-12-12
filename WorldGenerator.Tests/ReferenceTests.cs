using System.Security.Cryptography;
using model;
using WorldGenerator.Rendering;

namespace WorldGenerator.Tests;

/// <summary>
/// The reference of the generator: the hashes below are what it gave on 2026-12-12, for the
/// default seed and the default Parameter Set. A test that fails here means the map of every
/// world has changed. When that is meant, it is a new generator version: write the new hashes in.
/// </summary>
public class ReferenceTests
{
    [Theory]
    [InlineData(0, 0, "05D9EB1020BFDB1BA4A2423BA2E21E1A193C8701A3B9BB3BC85FC44EC39B5992")]
    [InlineData(1, 0, "6234FB21F9D0F04183AB6A025197787BFB2B0A07BB2778699463704BD80E0243")]
    [InlineData(-2, 3, "7D846A767F6FA1A0C4918FE4B8E4B5E7F53F7F26CF95CE983937CAB815D695E1")]
    public void A_kingdom_is_what_the_reference_holds(int i, int j, string hash)
    {
        var world = World.Create(Seed.DefaultText);

        Assert.Equal(hash, KingdomDigest.Hash(world, new KingdomId(i, j)));
    }

    [Theory]
    [InlineData(0, 0, "64568C6DC6E8106000A8B28460CD26739937DC3F3D2D870D754323AC1A242CB0")]
    [InlineData(1, 0, "8141644FF9B85AB20CB82D42C47283C202067D14171C71E9DFD76EBB82FE846E")]
    [InlineData(-2, 3, "153F5DA28B4A149621E5248C1E4669456CA2DF1E5A704441C7D7A95DA6E71348")]
    [InlineData(2, 2, "119B95F89FFAAEBFE2DBE179D51B4D2EB35D87E1B9D0D71C2E1B1B4A6BE7CF67")]
    [InlineData(-1, -1, "9D449C9D155DF5C6DACCC09D4DAAB0D40C4B57F6794561001A80D4C1CF2030FC")]
    [InlineData(4, -3, "F84867AECFAACADFD7BA7832E44B7F54F65C950215175340DDAD5252F7BE0573")]
    // (−2, 3), (2, 2) and (4, −3) hold a wonder; the one of (2, 2) favours a race.
    public void A_planned_kingdom_is_what_the_reference_holds(int i, int j, string hash)
    {
        var world = World.Create(Seed.DefaultText);

        Assert.Equal(hash, PlanDigest.Hash(world, new KingdomId(i, j)));
    }

    [Theory]
    [InlineData(MapMode.Map, "51B857DF1AED3CFED15610765A439AC59E41878B26D0B81311B400627C35DF40")]
    [InlineData(MapMode.Biomes, "B243449CBD7D53E403D45A6E8A187330518FE973585FEA7A3FA361D7B7C4CC8D")]
    public void The_prospects_are_drawn_as_the_reference_holds(MapMode mode, string hash)
    {
        var world = World.Create(Seed.DefaultText);
        var view = new MapView(-150_000, -120_000, 1000, 512, 384);

        var canvas = MapRenderer.Render(world, view, mode, new MapLayers { Prospects = true });

        Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(canvas.Pixels)));
    }

    [Theory]
    [InlineData(MapMode.Map, false, "013B798523DDDC87025A23144A921D4DF64BB970A455DE89466475D47FD18BAD")]
    [InlineData(MapMode.Biomes, false, "128EFD3E7CDF39020CEF6067759CFDDF6EA3F92EDF33DC3328A9A59CF7D6D2CA")]
    [InlineData(MapMode.Biomes, true, "A80D620C1B148E9E310E840384622688D48C46C21465853F0AB821223090B241")]
    [InlineData(MapMode.Height, true, "DB3F620E2640AC2F4128FA7F73A48110E4340C76FEE9DDBD3071F654D2831D96")]
    public void A_view_is_drawn_as_the_reference_holds(MapMode mode, bool hillshade, string hash)
    {
        var world = World.Create(Seed.DefaultText);
        var view = new MapView(-150_000, -120_000, 1000, 512, 384);

        var canvas = MapRenderer.Render(world, view, mode, new MapLayers { Hillshade = hillshade });

        Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(canvas.Pixels)));
    }
}
