using System.Security.Cryptography;
using model;
using WorldGenerator.Rendering;

namespace WorldGenerator.Tests;

/// <summary>
/// The reference of the generator: the hashes below are what it gave on 2026-12-08, for the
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
    [InlineData(-2, 3, "CA8E2CFCA40442728EDEE027F5309050CF9A2A5EE3F956F202C467738CF0BBD1")]
    [InlineData(2, 2, "FFBAFC0762BC978E4DF3E8C93180DBA40C9B1480623625F875C467285239CE27")]
    [InlineData(-1, -1, "9D449C9D155DF5C6DACCC09D4DAAB0D40C4B57F6794561001A80D4C1CF2030FC")]
    [InlineData(4, -3, "217117D18F356DBFCA40AE54AD4E99254B71B4E7AE08BDEB43ACC3CDCD3513BD")]
    public void A_planned_kingdom_is_what_the_reference_holds(int i, int j, string hash)
    {
        var world = World.Create(Seed.DefaultText);

        Assert.Equal(hash, PlanDigest.Hash(world, new KingdomId(i, j)));
    }

    [Theory]
    [InlineData(MapMode.Map, "9B86C309FC30F0C961D8E2738D98C6F3A761E496FF88537DFED2424279734800")]
    [InlineData(MapMode.Biomes, "3EDF4ECAA57BAA6FEE17054CAC7DA00AD4487CE65730A144377BAB7FF6E7AA2B")]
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
