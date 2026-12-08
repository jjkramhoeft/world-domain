using System.Security.Cryptography;
using model;
using WorldGenerator.Rendering;

namespace WorldGenerator.Tests;

/// <summary>
/// The generator gives what the generator of the gameworld repo gave when the algorithms were
/// brought over (2026-12-08): the hashes below are those of that generator, for the default
/// seed and the default Parameter Set. A test that fails here means the map of every world has
/// changed. When that is meant, it is a new generator version: write the new hashes in.
/// </summary>
public class ReferenceTests
{
    [Theory]
    [InlineData(0, 0, "86CAA89030D4DD4F1572F91E64A80A7C2F50C9AEAEE70880D07A03773DD50636")]
    [InlineData(1, 0, "E4E0D7021591E5E9644550BB5076CCAF902DF4DA7B9FFF90A48DA382F5F6DA3E")]
    [InlineData(-2, 3, "E3E4ADEE2CAF1CE68F92C06A568A09193D9337D9BAC8546111AE1DFCB47A2621")]
    public void A_kingdom_is_what_the_gameworld_generator_made(int i, int j, string hash)
    {
        var world = World.Create(Seed.DefaultText);

        Assert.Equal(hash, KingdomDigest.Hash(world, new KingdomId(i, j)));
    }

    [Theory]
    [InlineData(MapMode.Map, false, "013B798523DDDC87025A23144A921D4DF64BB970A455DE89466475D47FD18BAD")]
    [InlineData(MapMode.Biomes, false, "128EFD3E7CDF39020CEF6067759CFDDF6EA3F92EDF33DC3328A9A59CF7D6D2CA")]
    [InlineData(MapMode.Biomes, true, "A80D620C1B148E9E310E840384622688D48C46C21465853F0AB821223090B241")]
    [InlineData(MapMode.Height, true, "DB3F620E2640AC2F4128FA7F73A48110E4340C76FEE9DDBD3071F654D2831D96")]
    public void A_view_is_drawn_as_the_gameworld_generator_drew_it(MapMode mode, bool hillshade, string hash)
    {
        var world = World.Create(Seed.DefaultText);
        var view = new MapView(-150_000, -120_000, 1000, 512, 384);

        var canvas = MapRenderer.Render(world, view, mode, new MapLayers { Hillshade = hillshade });

        Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(canvas.Pixels)));
    }
}
