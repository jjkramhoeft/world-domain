using model;

namespace MapDemo;

/// <summary>
/// The name of a kingdom on the map, written along a gentle curve through the middle of its land, as on an old
/// atlas. The curve is a parabola in world metres: from its vertex (<see cref="X"/>, <see cref="Y"/>) a point
/// <c>t</c> metres along the direction <see cref="Angle"/> lies <c>Bend · t²</c> metres off it, to the right of
/// the direction (down on the map for a direction that points right), so a positive bend arches up. The browser
/// chooses the size and the spacing of the letters, and how much of the curve the name takes up.
/// </summary>
/// <param name="I">The kingdom.</param>
/// <param name="J">The kingdom.</param>
/// <param name="Angle">The direction of the curve at its vertex, in radians, clockwise from east on the map.
/// It points right, and never tilts more than <see cref="KingdomLabels.MostTilt"/>.</param>
/// <param name="Bend">The bend of the curve, in 1/m.</param>
/// <param name="Half">Half the length of the land along the curve, in metres: the name spreads over part of it.</param>
/// <param name="Land">The land cells of the kingdom: the larger kingdom has its name laid out first.</param>
public sealed record KingdomLabel(int I, int J, string Name, double X, double Y, double Angle, double Bend, double Half, int Land);

/// <summary>Fits the curve of the name of a kingdom to its land. Drawing only: no generation rule reads it.</summary>
public static class KingdomLabels
{
    /// <summary>The most a name tilts from the horizontal, in radians: a steeper name is hard to read.</summary>
    public const double MostTilt = 35 * Math.PI / 180;

    // The height of the arch over the length of the land: at least this, so that every name curves, and at
    // most this, so that it stays readable.
    private const double LeastBow = 0.04, MostBow = 0.11;

    // The share of the land cells left out at each end of the land, so that a cape does not stretch the name.
    private const double EndShare = 0.08;

    // The land is cut into this many stretches along the direction to find where its middle runs.
    private const int Stretches = 8;

    /// <summary>The curve of the name over the given land cells, or null without land.</summary>
    public static KingdomLabel? Fit(int i, int j, string name, IReadOnlyList<WorldPoint> land)
    {
        var n = land.Count;
        if (n == 0) return null;
        double cx = 0, cy = 0;
        foreach (var p in land) { cx += p.X; cy += p.Y; }
        cx /= n; cy /= n;
        double sxx = 0, syy = 0, sxy = 0;
        foreach (var p in land)
        {
            var dx = p.X - cx; var dy = p.Y - cy;
            sxx += dx * dx; syy += dy * dy; sxy += dx * dy;
        }

        // The long axis of the land. It is in (-90°, 90°], so it points right. A land that is about as wide as
        // it is long has no axis to speak of: its name tilts less, down to none for a round land.
        var angle = 0.5 * Math.Atan2(2 * sxy, sxx - syy);
        var spread = Math.Sqrt((sxx - syy) * (sxx - syy) + 4 * sxy * sxy);
        var elongation = sxx + syy > 0 ? spread / (sxx + syy) : 0;
        angle = Math.Clamp(angle * Math.Min(1, 2 * elongation), -MostTilt, MostTilt);
        double ux = Math.Cos(angle), uy = Math.Sin(angle), vx = -uy, vy = ux;

        // Every cell along the direction (t) and across it (s).
        var cells = land.Select(p => (T: (p.X - cx) * ux + (p.Y - cy) * uy, S: (p.X - cx) * vx + (p.Y - cy) * vy))
            .OrderBy(c => c.T).ToArray();
        var cut = (int)(n * EndShare);
        var t0 = cells[cut].T;
        var t1 = cells[n - 1 - cut].T;
        var mid = (t0 + t1) / 2;
        var half = Math.Max((t1 - t0) / 2, 1);

        // The middle of the land in each stretch, and a parabola through them, weighted by the cells of each.
        var spine = new List<(double T, double S, double W)>();
        for (var k = 0; k < Stretches; k++)
        {
            var from = t0 + (t1 - t0) * k / Stretches;
            var to = t0 + (t1 - t0) * (k + 1) / Stretches;
            var across = cells.Where(c => c.T >= from && (c.T < to || k == Stretches - 1 && c.T <= to)).Select(c => c.S).ToArray();
            if (across.Length == 0) continue;
            Array.Sort(across);
            // Along the direction in halves of the land, so that the sums of the fit stay of one size.
            spine.Add((((from + to) / 2 - mid) / half, across[across.Length / 2], across.Length));
        }
        var (offset, bend) = spine.Count >= 3 ? FitParabola(spine) : (Median(cells.Select(c => c.S)), 0.0);
        bend /= half * half;

        // The height of the arch over the length of the land is clamped; a land that does not bend arches up.
        var bow = bend * half / 2;
        var sign = bow < 0 ? -1 : 1;
        bow = sign * Math.Clamp(Math.Abs(bow), LeastBow, MostBow);
        bend = 2 * bow / half;

        return new KingdomLabel(i, j, name,
            cx + ux * mid + vx * offset, cy + uy * mid + vy * offset,
            angle, bend, half, n);
    }

    // s = a + b·t + c·t² by weighted least squares; gives a and c. The tilt b is left to the direction.
    private static (double A, double C) FitParabola(List<(double T, double S, double W)> points)
    {
        // The normal equations of the three unknowns.
        double w = 0, wt = 0, wt2 = 0, wt3 = 0, wt4 = 0, ws = 0, wts = 0, wt2s = 0;
        foreach (var (t, s, weight) in points)
        {
            var t2 = t * t;
            w += weight; wt += weight * t; wt2 += weight * t2; wt3 += weight * t2 * t; wt4 += weight * t2 * t2;
            ws += weight * s; wts += weight * t * s; wt2s += weight * t2 * s;
        }
        double[,] m = { { w, wt, wt2 }, { wt, wt2, wt3 }, { wt2, wt3, wt4 } };
        double[] r = { ws, wts, wt2s };
        var det = Det(m);
        if (Math.Abs(det) < 1e-9 * w * w * w) return (ws / w, 0);
        double Solve(int col)
        {
            var c = (double[,])m.Clone();
            for (var row = 0; row < 3; row++) c[row, col] = r[row];
            return Det(c) / det;
        }
        return (Solve(0), Solve(2));
    }

    private static double Det(double[,] m) =>
        m[0, 0] * (m[1, 1] * m[2, 2] - m[1, 2] * m[2, 1])
        - m[0, 1] * (m[1, 0] * m[2, 2] - m[1, 2] * m[2, 0])
        + m[0, 2] * (m[1, 0] * m[2, 1] - m[1, 1] * m[2, 0]);

    private static double Median(IEnumerable<double> values)
    {
        var sorted = values.Order().ToArray();
        return sorted[sorted.Length / 2];
    }
}
