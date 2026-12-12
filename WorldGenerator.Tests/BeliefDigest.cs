using System.Security.Cryptography;
using System.Text;
using model;

namespace WorldGenerator.Tests;

/// <summary>
/// Everything the generator makes of the beliefs, written out as text: the beliefs of a block
/// of squares, and for one kingdom its beliefs with their shares, its holy places, the belief
/// of every faction, household and person, and its temples and shrines. Two worlds with the
/// same digest are the same in every value.
/// </summary>
/// <remarks>The hashes in <see cref="BeliefTests"/> are hashes of this text. Changing the form changes every hash.</remarks>
public static class BeliefDigest
{
    public static string Hash(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

    public static string Hash(World world, KingdomId id) => Hash(Text(world, id));

    private static string Id(BeliefId? id) => id is { } b ? $"{b.Square.I},{b.Square.J}/{b.Slot}" : "-";

    /// <summary>The beliefs of the squares (−<paramref name="rings"/>, −rings) to (rings, rings).</summary>
    public static string Squares(World world, int rings)
    {
        var o = new StringBuilder();
        for (var j = -rings; j <= rings; j++)
            for (var i = -rings; i <= rings; i++)
                foreach (var b in world.BeliefRules.BeliefsOf(new GridCoord(i, j)))
                    Line(o, $"BEL {Id(b.Id)} {b.Aspect.Id} {b.Bent.Id} origin {b.Origin.Coord.I},{b.Origin.Coord.J} reach {b.Reach:R} strength {b.Strength:R}"
                        + $" {b.FoundingRace.Id} {b.FounderSex.Id} {b.Founder} | {b.Name} | {b.ShortName} | {b.Faithful} | {b.Head} | {b.Epithet} | {b.Byname}"
                        + $" | {b.HolyPlace} | {b.Color.Id}");
        return o.ToString();
    }

    public static string Text(World world, KingdomId id)
    {
        var o = new StringBuilder();
        var kingdom = world.Advance(id, KingdomStage.Peopled);

        Line(o, $"== {world.Foundation.Seed.Text} kingdom {id.Coord.I},{id.Coord.J} unbound {kingdom.Unbound:R}");
        foreach (var b in kingdom.Beliefs) Line(o, $"KBE {Id(b.Belief.Id)} {b.Belief.Name} {b.Share:R}");
        foreach (var p in kingdom.HolyPlaces) Line(o, $"HOL {Id(p.Belief)} {p.Hamlet.Coord.I},{p.Hamlet.Coord.J} {(p.AtWonder ? "wonder" : "place")}");
        foreach (var f in kingdom.Factions) Line(o, $"FAC {f.Slot} {Id(f.Belief)}");
        foreach (var s in kingdom.Settlements)
            foreach (var t in s.Temples)
                Line(o, $"TEM {s.Slot} {Id(t.Belief)} {t.Kind.Id} {t.Name} {t.Households} {t.HolyPlace}");
        foreach (var h in kingdom.Households) Line(o, $"HOU {h.Slot} {Id(h.Belief)}");
        foreach (var p in kingdom.Persons) Line(o, $"PER {p.Household.Slot}/{p.Slot} {Id(p.Belief)}");
        return o.ToString();
    }

    private static void Line(StringBuilder o, string line) => o.Append(line).Append('\n');
}
