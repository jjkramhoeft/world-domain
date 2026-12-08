using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using model;

namespace WorldGenerator.Tests;

/// <summary>
/// Everything the generator makes for one kingdom, written out as text: its counties, its
/// hamlets in the estimated and in the final form, its rivers, its lakes and its height map.
/// Two kingdoms with the same digest are the same in every value.
/// </summary>
/// <remarks>
/// The text has the form the generator of the gameworld repo was compared in when the
/// algorithms were brought over (2026-12-08), so the hashes in <see cref="ReferenceTests"/> are
/// those of that generator. Changing the form changes every hash.
/// </remarks>
public static class KingdomDigest
{
    public static string Hash(World world, KingdomId id) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Text(world, id))));

    public static string Text(World world, KingdomId id)
    {
        var o = new StringBuilder();
        var kingdom = world.Advance(id, KingdomStage.Detailed);
        if (kingdom.Stage != KingdomStage.Detailed)
            throw new InvalidOperationException($"{id} is already {kingdom.Stage}: its estimated form is gone.");

        Line(o, $"== {world.Foundation.Seed.Text} kingdom {id.Coord.I},{id.Coord.J} sea {kingdom.HasSeaAccess}");
        foreach (var c in kingdom.Counties)
            Line(o, $"C {c.Id.Coord.I},{c.Id.Coord.J} {c.Elevation!.Id} {c.Bedrock?.Id ?? "-"} cells {string.Join(";", c.Cells.Select(x => $"{x.Coord.I},{x.Coord.J}"))}");
        foreach (var h in kingdom.Hamlets.OrderBy(h => h.Id.Coord.Key))
            Line(o, $"H {h.Id.Coord.I},{h.Id.Coord.J} county {h.County.Coord.I},{h.County.Coord.J} site {D(h.Site.X)},{D(h.Site.Y)} cells {h.Cells.Count} ocean {h.IsOcean} coastal {h.IsCoastal} | {Form(h)}");

        kingdom = world.Advance(id, KingdomStage.Elevated);
        foreach (var h in kingdom.Hamlets.Where(h => !h.IsOcean).OrderBy(h => h.Id.Coord.Key))
            Line(o, $"F {h.Id.Coord.I},{h.Id.Coord.J} mean {(h.MeanHeightM is { } m ? D(m) : "-")} | {Form(h)}");

        var rivers = kingdom.Rivers!;
        Line(o, $"R {rivers.Nodes.Count} crosses {rivers.CrossesNeighbours}");
        foreach (var n in rivers.Nodes)
            Line(o, $"N {D(n.Position.X)},{D(n.Position.Y)} {n.Parent} {n.Flow} {n.Wet} {n.Tree}");
        foreach (var l in kingdom.Lakes)
            Line(o, $"L {l.Hamlet.Coord.I},{l.Hamlet.Coord.J} {D(l.Centre.X)},{D(l.Centre.Y)} {D(l.AreaM2)} {l.Outline.Count}");

        var map = kingdom.HeightMap!;
        Line(o, $"M {map.OriginI},{map.OriginJ} {map.Width}x{map.Height} {D(map.ResolutionM)} {HeightHash(map)}");
        return o.ToString();
    }

    public static string HeightHash(HeightMap map)
    {
        var bytes = new byte[map.Heights.Length * sizeof(float)];
        Buffer.BlockCopy(map.Heights, 0, bytes, 0, bytes.Length);
        return Convert.ToHexString(SHA256.HashData(bytes));
    }

    private static void Line(StringBuilder o, string line) => o.Append(line).Append('\n');

    private static string D(double v) => v.ToString("R", CultureInfo.InvariantCulture);

    /// <summary>The biome with its climate, the resources, the flora and the fauna of a hamlet, in the form it holds now.</summary>
    private static string Form(Hamlet h) =>
        $"{Climate(h.Climate)} | {Resources(h.Resources)} | {string.Join(",", h.Flora.Select(f => f.Id))} | {string.Join(",", h.Fauna.Select(f => f.Id))}";

    private static string Climate(BiomeRecord? b) =>
        b is null ? "-" : $"{b.Biome.Id} {b.Belt.Id} {D(b.TemperatureC)} {D(b.SeaLevelTemperatureC)} {D(b.PrecipitationMm)} {D(b.Aridity)}";

    private static string Resources(HamletResources r) =>
        string.Join(" ", r.Amounts.Select((a, i) => a.Amount > 0 ? $"{i}:{D(a.Amount)}:{a.Variant}:{a.Origin.Id}" : null).Where(x => x != null))
        + $" | food {D(r.Food)} wealth {D(r.Wealth)}";
}
