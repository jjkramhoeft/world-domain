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
/// the final form in the Elevated stage with the height from the height map. A hamlet keeps
/// both: <see cref="Estimated"/> and <see cref="Final"/>. <see cref="Biome"/>,
/// <see cref="Climate"/>, <see cref="Resources"/>, <see cref="Flora"/> and <see cref="Fauna"/>
/// give the final form where there is one.
/// </remarks>
public class Hamlet
{
    /// <summary>The identity of the root cell: the cell the others have merged into.</summary>
    public HamletId Id { get; init; }

    /// <summary>The county the hamlet belongs to.</summary>
    public CountyId County { get; init; }

    /// <summary>Not generated yet.</summary>
    public string? Name { get; init; }

    /// <summary>The site of the root cell.</summary>
    public WorldPoint Site { get; init; }

    /// <summary>All hamlet cells with this root, sorted by key.</summary>
    public IReadOnlyList<HamletCellId> Cells { get; init; }

    /// <summary>The hamlet belongs to an ocean county.</summary>
    public bool IsOcean { get; init; }

    /// <summary>One of its hamlet cells has a neighbour on the other side of the coast.</summary>
    public bool IsCoastal { get; init; }

    /// <summary>The estimated form: calculated in the Detailed stage with a typical height per elevation. The only form of an ocean hamlet.</summary>
    public HamletForm Estimated { get; init; }

    /// <summary>The final form: calculated with the height from the height map. From the Elevated stage on; null before it and for an ocean hamlet.</summary>
    public HamletForm? Final { get; internal set; }

    /// <summary>The mean height of the land of the hamlet, in metres. Null before the Elevated stage, for an ocean hamlet and when no cell centre of the height map lies in it.</summary>
    public double? MeanHeightM { get; internal set; }

    public Hamlet()
    {
        Name = null;
        Cells = [];
        Estimated = HamletForm.None;
    }

    /// <summary>The form the hamlet holds now: the final one where there is one, the estimated one before.</summary>
    public HamletForm Form => Final ?? Estimated;

    /// <summary>The biome of a land hamlet; null for an ocean hamlet.</summary>
    public Biome? Biome => Form.Biome;

    /// <summary>The climate the biome came from; null for an ocean hamlet.</summary>
    public BiomeRecord? Climate => Form.Climate;

    /// <summary>The resources of the hamlet. An ocean hamlet only carries sea resources.</summary>
    public HamletResources Resources => Form.Resources;

    /// <summary>The kinds of flora of the hamlet, in the order of <see cref="model.Flora.All"/>. They fit its biome; an ocean hamlet holds flora of the sea.</summary>
    public IReadOnlyList<Flora> Flora => Form.Flora;

    /// <summary>The kinds of fauna of the hamlet, in the order of <see cref="model.Fauna.All"/>. They fit its biome; an ocean hamlet holds fauna of the sea.</summary>
    public IReadOnlyList<Fauna> Fauna => Form.Fauna;

    /// <summary>
    /// <see cref="Form"/> is the final form: the hamlet has one, or it is an ocean hamlet,
    /// which has one form only.
    /// </summary>
    public bool IsFinal => Final != null || IsOcean;
}
