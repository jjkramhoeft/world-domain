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
    [InlineData(0, 0, "58F342ABB8658AC8EEA22F5A4EF5FC76185B752645379E2A28B2E5FCCACABEEF")]
    [InlineData(1, 0, "3D94701F5D4792E0534596C05D50863717BFD8029A1FE2BD4F76BFF8849AD273")]
    [InlineData(-2, 3, "B1ADF860ED2C9E14AA13614C37114A196BF7A55FA77BEEEACA60D8B1DE889975")]
    [InlineData(2, 2, "E7002C01EDC56E3CC6F6F1115B894078373A9AE8CB55D10630C6A00C753F52E5")]
    [InlineData(-1, -1, "176C8F43B7BBBE3D400FF6944AF2937CA0236AB832DE5B55D1DF9E3EC90EE07E")]
    [InlineData(4, -3, "97EC62AA0D49891D99C9C2EC17C2DC0C31857A4701200BC236224A32F4348ABE")]
    // (−2, 3), (2, 2) and (4, −3) hold a wonder; the one of (2, 2) favours a race.
    public void A_planned_kingdom_is_what_the_reference_holds(int i, int j, string hash)
    {
        var world = World.Create(Seed.DefaultText);

        Assert.Equal(hash, PlanDigest.Hash(world, new KingdomId(i, j)));
    }

    [Theory]
    [InlineData(MapMode.Map, "97C2094DBF29BC97D4317F960F87E5AD1EB863670088A8249FFC4AAC3E8AA8DE")]
    [InlineData(MapMode.Biomes, "2FBFF07664BD0AFE9814CFB8D48E93BA5BB40A024B56ACA84E1CEE7E73A4702B")]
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
