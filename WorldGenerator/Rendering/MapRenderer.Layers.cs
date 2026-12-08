using model;
using WorldGenerator.Cells;

namespace WorldGenerator.Rendering;

public static partial class MapRenderer
{
    private static readonly (double HeightM, Rgb Colour)[] HypsometricStops =
    [
        (0, new Rgb(72, 128, 76)),
        (60, new Rgb(104, 152, 84)),
        (180, new Rgb(150, 176, 98)),
        (400, new Rgb(206, 194, 122)),
        (700, new Rgb(182, 142, 94)),
        (1100, new Rgb(150, 120, 98)),
        (1600, new Rgb(168, 160, 156)),
        (2400, new Rgb(246, 246, 246)),
    ];

    /// <summary>The biome of a land hamlet: the estimated one of the Detailed stage, or the final one of the Elevated stage.</summary>
    private static Biome? BiomeOf(World world, CellInfo c, bool finalBiomes)
    {
        var kingdom = new KingdomId(c.Kingdom);
        if (finalBiomes && world.ElevationOf(kingdom).Find(c.Hamlet) is { } final) return final.Biome.Biome;
        return world.DetailOf(kingdom).Find(c.Hamlet)?.Biome?.Biome;
    }

    /// <summary>The height of every pixel of the classified buffer, read from the height map of the pixel's kingdom.</summary>
    private static float[] HeightBuffer(World world, MapView view, CellInfo[] info, int bw, int bh, int margin)
    {
        var heights = new float[bw * bh];
        var mpp = view.MetresPerPixel;
        GridCoord? lastKingdom = null;
        HeightMap? map = null;
        for (var y = 0; y < bh; y++)
        {
            var wy = view.Top + (y - margin + 0.5) * mpp;
            for (var x = 0; x < bw; x++)
            {
                var kingdom = info[y * bw + x].Kingdom;
                if (kingdom != lastKingdom)
                {
                    map = world.ElevationOf(new KingdomId(kingdom)).Heights.Map;
                    lastKingdom = kingdom;
                }
                heights[y * bw + x] = (float)map!.Sample(new WorldPoint(view.Left + (x - margin + 0.5) * mpp, wy));
            }
        }
        return heights;
    }

    /// <summary>A hypsometric tint, linear between the stops; the sea from the shore colour to the colour at 1200 m depth.</summary>
    private static Rgb HeightColour(float h)
    {
        if (h < 0) return Rgb.Lerp(new Rgb(84, 150, 200), new Rgb(22, 46, 100), -h / 1200.0);
        for (var i = 1; i < HypsometricStops.Length; i++)
            if (h <= HypsometricStops[i].HeightM)
            {
                var (h0, c0) = HypsometricStops[i - 1];
                var (h1, c1) = HypsometricStops[i];
                return Rgb.Lerp(c0, c1, (h - h0) / (h1 - h0));
            }
        return HypsometricStops[^1].Colour;
    }

    /// <summary>
    /// Hillshade from the height differences to the left and upper pixel, exaggerated 4 ×, lit
    /// from the north-west at 45°: the factor the pixel is scaled by.
    /// </summary>
    private static double Shade(float[] heights, int bw, int x, int y, double mpp)
    {
        var h = heights[y * bw + x];
        var dzdx = (h - heights[y * bw + x - 1]) * 4 / mpp;
        var dzdy = (h - heights[(y - 1) * bw + x]) * 4 / mpp;
        var length = Math.Sqrt(dzdx * dzdx + dzdy * dzdy + 1);
        // The light comes from (−1, −1, √2) / 2: north-west, 45° above the horizon.
        var shade = (0.5 * dzdx + 0.5 * dzdy + 0.7071067811865476) / length;
        return Math.Clamp(1 + 1.25 * (shade - 0.7071067811865476), 0.35, 1.45);
    }
}
