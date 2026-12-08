namespace model;

/// <summary>
/// A trapezoid over one growing condition (map-generation.md section 14.2): 0 at and outside the
/// absolute limits, 1 on the optimum range, linear in between.
/// </summary>
/// <param name="Min">The absolute minimum: at or below it the crop does not grow.</param>
/// <param name="OptMin">The low end of the optimum range.</param>
/// <param name="OptMax">The high end of the optimum range.</param>
/// <param name="Max">The absolute maximum: at or above it the crop does not grow.</param>
public readonly record struct Trapezoid(double Min, double OptMin, double OptMax, double Max)
{
    /// <summary>trap(v): 0 outside (Min, Max), 1 on [OptMin, OptMax], linear in between.</summary>
    public double At(double v)
    {
        if (v <= Min || v >= Max) return 0;
        if (v < OptMin) return (v - Min) / (OptMin - Min);
        if (v <= OptMax) return 1;
        return (Max - v) / (Max - OptMax);
    }
}
