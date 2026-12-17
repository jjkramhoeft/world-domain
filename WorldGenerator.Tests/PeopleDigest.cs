using System.Security.Cryptography;
using System.Text;
using model;

namespace WorldGenerator.Tests;

/// <summary>
/// Everything the Housed and the Peopled stage make for one kingdom, written out as text: its
/// households, and every person of them with its family links, its looks, its stats, its grade and its skills. Two kingdoms with
/// the same digest are the same in every value.
/// </summary>
/// <remarks>
/// The hashes in <see cref="PeopleTests"/> are hashes of this text. Changing the form
/// changes every hash.
/// </remarks>
public static class PeopleDigest
{
    public static string Hash(World world, KingdomId id) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Text(world, id))));

    public static string Text(World world, KingdomId id)
    {
        var o = new StringBuilder();
        var kingdom = world.Advance(id, KingdomStage.Peopled);

        Line(o, $"== {world.Foundation.Seed.Text} kingdom {id.Coord.I},{id.Coord.J} households {kingdom.Households.Count} persons {kingdom.Persons.Count()}");
        foreach (var h in kingdom.Households)
            Line(o, $"HOU {h.Slot} in {h.Settlement.Slot} faction {(h.Faction is { } f ? f.Slot.ToString() : "-")} {h.Race.Id} {h.Wealth.Id} {h.HeadVocation?.Id ?? "-"} {(h.Fortune is { } t ? $"{(t.Up ? "up" : "down")}:{t.Resource?.Id ?? "trade"}" : "-")} {h.Surname} {h.HeadSex.Id} {h.HeadAge} {h.HeadHumanAge}"
                + $" family {h.Family} servants {string.Join(",", h.Servants.Select(r => $"{r.Race.Id}:{r.Persons}"))}"
                + $" kin {(h.Kin is { } k ? $"{k.Household.Slot}:{k.Relation.Id}" : "-")}");
        foreach (var p in kingdom.Persons)
        {
            var l = p.Looks!;
            var s = p.Stats!;
            Line(o, $"PER {p.Household.Slot}/{p.Slot} {p.GivenName} {p.Surname} {p.Race.Id} {p.Sex.Id} {p.Age} {p.HumanAge} {p.Role.Id} {p.Vocation?.Id ?? "-"}"
                + $" {Slot(p.Spouse)} {Slot(p.Father)} {Slot(p.Mother)}"
                + $" | {l.SkinColor?.Id ?? "-"} {l.EyeColor?.Id ?? "-"} {l.HairColor?.Id ?? "-"} {l.NaturalHairColor?.Id ?? "-"}"
                + $" {l.Hairstyle?.Id ?? "-"} {l.Outfit?.Id ?? "-"} {l.OutfitMainColor?.Id ?? "-"} {l.OutfitAccentColor?.Id ?? "-"} {l.OutfitFabric?.Id ?? "-"}"
                + $" [{string.Join(",", l.Accessories.Select(a => a.Id))}]"
                + $" | {s.LifeStage.Id} {s.GrownHeightCm}/{s.HeightCm}cm {s.GrownWeightKg}/{s.WeightKg}kg"
                + $" A {string.Join(",", Ability.All.Select(a => $"{s.Grown(a)}/{s.Of(a)}"))}"
                + $" F {string.Join(",", Facet.All.Select(s.Of))}"
                + $" C {string.Join(",", Conviction.All.Select(s.Of))}"
                + $" | {p.Grade?.Id ?? "-"} S {string.Join(",", p.Skills.Select(r => $"{r.Skill.Id}:{r.Rank}"))}");
        }
        return o.ToString();
    }

    private static int Slot(PersonId? person) => person?.Slot ?? -1;

    private static void Line(StringBuilder o, string line) => o.Append(line).Append('\n');
}
