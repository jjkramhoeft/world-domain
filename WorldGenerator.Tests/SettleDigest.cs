using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using model;

namespace WorldGenerator.Tests;

/// <summary>
/// Everything the Settled stage makes for one kingdom, written out as text: its cities, towns and
/// villages with their persons, the persons outside them, and the routes of the travel network
/// that the kingdom decides, point by point. Two kingdoms with the same digest are the same in
/// every value.
/// </summary>
/// <remarks>
/// The text has the form the generator of the gameworld repo was compared in when the Settled
/// stage was brought over (2026-12-08), so the hashes in <see cref="ReferenceTests"/> are those
/// of that generator. Changing the form changes every hash.
/// </remarks>
public static class SettleDigest
{
    public static string Hash(World world, KingdomId id) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Text(world, id))));

    public static string Text(World world, KingdomId id)
    {
        var o = new StringBuilder();
        var kingdom = world.Advance(id, KingdomStage.Settled);

        Line(o, $"== {world.Foundation.Seed.Text} kingdom {id.Coord.I},{id.Coord.J} city {kingdom.CityPersons} town {kingdom.TownPersons} village {kingdom.VillagePersons} rural {kingdom.RuralPersons}");
        foreach (var s in kingdom.Settlements)
            Line(o, $"SET {s.Slot} {s.Name} {s.Kind.Id} {s.Capital} {s.Hamlet.Coord.I},{s.Hamlet.Coord.J} rank {s.Rank} persons {s.Persons} | {Races(s.Races)}");
        Line(o, $"RUR {Races(kingdom.Rural)}");
        foreach (var r in kingdom.Routes)
        {
            Line(o, $"LNK {r.Kind.Id} {r.FromKingdom.Coord.I},{r.FromKingdom.Coord.J}/{r.From.Coord.I},{r.From.Coord.J}"
                + $" -> {r.ToKingdom.Coord.I},{r.ToKingdom.Coord.J}/{r.To.Coord.I},{r.To.Coord.J} cost {D(r.Cost)} stretches {r.Stretches.Count}");
            foreach (var stretch in r.Stretches)
                Line(o, $"STR {stretch.Kind.Id} {string.Join(";", stretch.Points.Select(p => $"{D(p.X)},{D(p.Y)}"))}");
        }
        return o.ToString();
    }

    private static string Races(IEnumerable<RacePersons> races) =>
        string.Join(",", races.Select(r => $"{r.Race.Id}:{r.Persons}"));

    private static void Line(StringBuilder o, string line) => o.Append(line).Append('\n');

    private static string D(double v) => v.ToString("R", CultureInfo.InvariantCulture);
}
