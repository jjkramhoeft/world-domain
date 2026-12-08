using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using model;

namespace WorldGenerator.Tests;

/// <summary>
/// Everything the Planned stage makes for one kingdom, written out as text: its name, its
/// potential population per race, its Prospects with their names and races, and its factions.
/// Two kingdoms with the same digest are the same in every value.
/// </summary>
/// <remarks>
/// The text has the form the generator of the gameworld repo was compared in when the Planned
/// stage was brought over (2026-12-08), so the hashes in <see cref="ReferenceTests"/> are those
/// of that generator. Changing the form changes every hash.
/// </remarks>
public static class PlanDigest
{
    public static string Hash(World world, KingdomId id) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Text(world, id))));

    public static string Text(World world, KingdomId id)
    {
        var o = new StringBuilder();
        var kingdom = world.Advance(id, KingdomStage.Planned);

        Line(o, $"== {world.Foundation.Seed.Text} kingdom {id.Coord.I},{id.Coord.J} name {kingdom.Name ?? "-"}");
        foreach (var r in kingdom.Population!.Races)
            Line(o, $"POP {r.Race.Id} {r.Persons} {r.Standing.Id}");
        foreach (var p in kingdom.Prospects)
        {
            var f = p.Factors;
            var a = p.Facts;
            Line(o, $"PRO {p.Hamlet.Coord.I},{p.Hamlet.Coord.J} {D(p.Spot.X)},{D(p.Spot.Y)} {p.For.Id} {D(p.Score)} {p.Class.Id} {p.OnShow}"
                + $" | {D(f.Resources)} {D(f.Geography)} {D(f.Trade)} {D(f.Climate)} {D(f.Prosperity)}"
                + $" | {a.Coast} {a.Harbour} {D(a.River)} {D(a.Mouth)} {D(a.Confluence)} {a.HeadOfNavigation} {D(a.LakeAreaM2)} {a.Depth}"
                + $" | {string.Join(",", p.Races.Select(x => x.Id))} | {p.Name}");
        }
        foreach (var f in kingdom.Factions)
            Line(o, $"FAC {f.Slot} {f.Role.Id} {f.Type.Id} {f.Form.Id} {f.LeadRace.Id}"
                + $" seat {(f.Seat is { } s ? $"{s.Coord.I},{s.Coord.J}" : "-")} kind {f.Kind ?? "-"}"
                + $" voc {string.Join(",", f.Vocations.Select(v => v.Id))} ground {f.Ground?.Id ?? "-"} grip {D(f.Grip)}"
                + $" {f.MainColor?.Id ?? "-"} {f.SecondaryColor?.Id ?? "-"}");
        return o.ToString();
    }

    private static void Line(StringBuilder o, string line) => o.Append(line).Append('\n');

    private static string D(double v) => v.ToString("R", CultureInfo.InvariantCulture);
}
