using System.Security.Cryptography;
using model;
using WorldGenerator.Rendering;

namespace WorldGenerator.Tests;

/// <summary>
/// The reference of the generator: the hashes below are what it gave on 2026-12-17, for the
/// default seed and the default Parameter Set. A test that fails here means the map of every
/// world has changed. When that is meant, it is a new generator version: write the new hashes in.
/// </summary>
public class ReferenceTests
{
    [Theory]
    [InlineData(0, 0, "2EBF61C3B26AEFF9DAEAEB48C2DF8F301F03CE74E6F613B4779EE56902DC799F")]
    [InlineData(1, 0, "F3D59B1DA50072EA2F383A1F2024B1AA81C661FED3B7865257217EFEFA8F82DC")]
    [InlineData(-2, 3, "00AF4F82A59090D4B4B423BA3E02FD09973F835E97808309D48E5C0843BFEAE2")]
    public void A_kingdom_is_what_the_reference_holds(int i, int j, string hash)
    {
        var world = World.Create(Seed.DefaultText);

        Assert.Equal(hash, KingdomDigest.Hash(world, new KingdomId(i, j)));
    }

    [Theory]
    [InlineData(0, 0, "8A8755DA78CA672C99ACBDD0EAFB76119F24735374D7B38FC517E8A5A2B824C0")]
    [InlineData(1, 0, "CA61851D9C6B40BD61BD7FC221B9E1A4CB32C1D5CB6B12B024AA5980A0727B93")]
    [InlineData(-2, 3, "2A76FEBB0FECA760D72071B02DDDBC0C166AB71FB3D5DB8DCFD005DDAF5638C6")]
    [InlineData(2, 2, "46D032481B4197E74E47F73D020C2B38CE09A5975129F39CE806440C8E709BCE")]
    [InlineData(-1, -1, "DE11CAD14FA658994FDBB848400DD252474C7064AAB93FE1C3608361D3952724")]
    [InlineData(4, -3, "DE2842DCE4F740779474378C90A73E9C8884A41F96D47FED948F09722F574BF5")]
    // (−2, 3), (2, 2) and (4, −3) hold a wonder; the one of (2, 2) favours a race.
    public void A_planned_kingdom_is_what_the_reference_holds(int i, int j, string hash)
    {
        var world = World.Create(Seed.DefaultText);

        Assert.Equal(hash, PlanDigest.Hash(world, new KingdomId(i, j)));
    }

    [Theory]
    [InlineData(MapMode.Map, "EB036EE87FAE3046D84397957CB43B92A22A9DE5BE9F46588AEA432EAB07330E")]
    [InlineData(MapMode.Biomes, "D2D77B5B5E160D9C699F719AAA8EDA9EEC4B9FADFBC3BF73921BD07D33FB3ED3")]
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
