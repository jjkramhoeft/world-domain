namespace model;

/// <summary>A position on the unbounded map plane, in metres. X runs east and Y runs south.</summary>
public readonly record struct WorldPoint(double X, double Y)
{
    public double DistanceTo(WorldPoint other)
    {
        var dx = X - other.X;
        var dy = Y - other.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}
