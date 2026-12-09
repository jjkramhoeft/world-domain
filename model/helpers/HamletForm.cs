namespace model;

/// <summary>
/// One form of what a hamlet holds: its climate with the biome, its resources, its flora and
/// its fauna. A land hamlet has two forms, the estimated one of the Detailed stage and the
/// final one of the Elevated stage (see <see cref="Hamlet"/>). An ocean hamlet has one.
/// </summary>
/// <param name="Climate">The climate the biome came from; null for an ocean hamlet.</param>
/// <param name="Resources">The resources. An ocean hamlet only carries sea resources.</param>
/// <param name="Flora">The kinds of flora, in the order of <see cref="model.Flora.All"/>. They fit the biome; an ocean hamlet holds flora of the sea.</param>
/// <param name="Fauna">The kinds of fauna, in the order of <see cref="model.Fauna.All"/>. They fit the biome; an ocean hamlet holds fauna of the sea.</param>
public sealed record HamletForm(
    BiomeRecord? Climate, HamletResources Resources, IReadOnlyList<Flora> Flora, IReadOnlyList<Fauna> Fauna)
{
    /// <summary>The form of a hamlet that holds nothing.</summary>
    public static HamletForm None { get; } = new(null, HamletResources.None, [], []);

    /// <summary>The biome of a land hamlet; null for an ocean hamlet.</summary>
    public Biome? Biome => Climate?.Biome;
}
