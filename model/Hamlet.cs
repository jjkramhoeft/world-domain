namespace model;

/// <summary>
/// The bottom-level entity in the game world domain (8 km by default): one or more hamlet cells
/// of the same county that have merged. A kingdom contains counties, which contain hamlets.
/// A land hamlet has one biome, a few kinds of flora and fauna that fit the biome, and an amount
/// of each resource. An ocean hamlet has no biome: it carries sea resources, and flora and fauna
/// of the sea.
/// (In earlier versions the class Hamlet was named Cell or Patch)
/// </summary>
/// <remarks>
/// The biome, the climate, the resources, the flora and the fauna exist in two forms. The
/// estimated form is calculated in the Detailed stage with a typical height per elevation, and
/// the final form in the Elevated stage with the height from the height map: see <see cref="IsFinal"/>.
/// </remarks>
public class Hamlet
{
    /// <summary>The identity of the root cell: the cell the others have merged into.</summary>
    public HamletId Id { get; set; }

    /// <summary>The county the hamlet belongs to.</summary>
    public CountyId County { get; set; }

    /// <summary>Not generated yet.</summary>
    public string? Name { get; set; }

    /// <summary>The site of the root cell.</summary>
    public WorldPoint Site { get; set; }

    /// <summary>All hamlet cells with this root, sorted by key.</summary>
    public List<HamletCellId> Cells { get; set; }

    /// <summary>The hamlet belongs to an ocean county.</summary>
    public bool IsOcean { get; set; }

    /// <summary>One of its hamlet cells has a neighbour on the other side of the coast.</summary>
    public bool IsCoastal { get; set; }

    /// <summary>The biome of a land hamlet; null for an ocean hamlet.</summary>
    public Biome? Biome { get; set; }

    /// <summary>The climate the biome came from; null for an ocean hamlet.</summary>
    public BiomeRecord? Climate { get; set; }

    /// <summary>The resources of the hamlet. An ocean hamlet only carries sea resources.</summary>
    public HamletResources Resources { get; set; }

    /// <summary>The kinds of flora of the hamlet, in the order of <see cref="model.Flora.All"/>. They fit its biome; an ocean hamlet holds flora of the sea.</summary>
    public List<Flora> Flora { get; set; }

    /// <summary>The kinds of fauna of the hamlet, in the order of <see cref="model.Fauna.All"/>. They fit its biome; an ocean hamlet holds fauna of the sea.</summary>
    public List<Fauna> Fauna { get; set; }

    /// <summary>The mean height of the land of the hamlet, in metres. Null before the Elevated stage, for an ocean hamlet and when no cell centre of the height map lies in it.</summary>
    public double? MeanHeightM { get; set; }

    /// <summary>
    /// The biome, the climate, the resources, the flora and the fauna are in their final form:
    /// calculated with the height from the height map. An ocean hamlet has one form only.
    /// </summary>
    public bool IsFinal { get; set; }

    public Hamlet()
    {
        Name = null;
        Biome = null;
        Climate = null;
        Cells = [];
        Resources = HamletResources.None;
        Flora = [];
        Fauna = [];
    }
}
