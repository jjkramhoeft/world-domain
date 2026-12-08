namespace model;

/// <summary>
/// The height map of a kingdom: a world-aligned raster. Cell (i, j) has its centre at
/// ((i + 0.5)·ResolutionM, (j + 0.5)·ResolutionM). Heights are metres above sea level, negative in the sea.
/// </summary>
public sealed record HeightMap(int OriginI, int OriginJ, int Width, int Height, double ResolutionM, float[] Heights)
{
    public bool Contains(int i, int j) =>
        i >= OriginI && j >= OriginJ && i < OriginI + Width && j < OriginJ + Height;

    public float At(int i, int j) => Heights[(j - OriginJ) * Width + (i - OriginI)];

    /// <summary>The height at a point, read with bilinear interpolation between cell centres.</summary>
    public double Sample(WorldPoint p)
    {
        var fx = p.X / ResolutionM - 0.5 - OriginI;
        var fy = p.Y / ResolutionM - 0.5 - OriginJ;
        fx = Math.Clamp(fx, 0, Width - 1);
        fy = Math.Clamp(fy, 0, Height - 1);
        var x0 = Math.Min((int)fx, Width - 2 < 0 ? 0 : Width - 2);
        var y0 = Math.Min((int)fy, Height - 2 < 0 ? 0 : Height - 2);
        var x1 = Math.Min(x0 + 1, Width - 1);
        var y1 = Math.Min(y0 + 1, Height - 1);
        var tx = fx - x0;
        var ty = fy - y0;
        var a = Heights[y0 * Width + x0] + tx * (Heights[y0 * Width + x1] - Heights[y0 * Width + x0]);
        var b = Heights[y1 * Width + x0] + tx * (Heights[y1 * Width + x1] - Heights[y1 * Width + x0]);
        return a + ty * (b - a);
    }
}
