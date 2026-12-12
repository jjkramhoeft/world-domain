using System.Globalization;
using model;

namespace WorldGenerator.Rendering;

public static partial class MapRenderer
{
    /// <summary>How strongly the land of a kingdom is tinted in the color of its largest belief: this, plus the slope times its share.</summary>
    private const double LargestTintBase = 0.3, LargestTintSlope = 0.6;

    /// <summary>How strongly the land of a kingdom is tinted in the color of the one belief shown: this, plus the slope times its share, and not more than the most.</summary>
    private const double OneTintBase = 0.15, OneTintSlope = 1.5, OneTintMost = 0.9;

    /// <summary>The color the belief layer draws a belief in: its own color (society-generation.md section 11.2).</summary>
    public static Rgb BeliefColor(Belief belief) => FromHex(belief.Color.Hex);

    /// <summary>The identity of a belief as a tile address and a page write it: the square and the slot, "I.J.S".</summary>
    public static string BeliefKey(BeliefId id) =>
        string.Create(CultureInfo.InvariantCulture, $"{id.Square.I}.{id.Square.J}.{id.Slot}");

    /// <summary>The identity a key stands for; null for a text that is no key.</summary>
    public static BeliefId? ParseBeliefKey(string? key)
    {
        var parts = key?.Split('.');
        return parts is { Length: 3 }
            && int.TryParse(parts[0], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var i)
            && int.TryParse(parts[1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var j)
            && int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out var slot)
            ? new BeliefId(new GridCoord(i, j), slot)
            : null;
    }

    /// <summary>
    /// The tint of the land of a kingdom in the belief layer: the color of its largest belief,
    /// stronger with its share, or of the one belief shown, where it reaches the kingdom. The
    /// beliefs need the foundation only, so the layer takes no kingdom to a stage.
    /// </summary>
    private static (Rgb Color, double Strength)? BeliefTint(World world, GridCoord kingdom, BeliefId? shown)
    {
        var beliefs = world.BeliefsIn(new KingdomId(kingdom)).Beliefs;
        if (shown is { } one)
            return beliefs.FirstOrDefault(b => b.Belief.Id == one) is { } found
                ? (BeliefColor(found.Belief), Math.Min(OneTintMost, OneTintBase + OneTintSlope * found.Share))
                : null;
        return beliefs.Count > 0
            ? (BeliefColor(beliefs[0].Belief), LargestTintBase + LargestTintSlope * beliefs[0].Share)
            : null;
    }
}
