namespace model;

/// <summary>A variant of a vocation: a smaller trade it covers, such as the shepherd of the herder.</summary>
/// <param name="Name">The name of the variant. Unique among the variants of its vocation.</param>
/// <param name="Description">The work a person of the variant does, and what tells that person apart
/// from the others of the vocation. A picture of it is drawn from this text.</param>
/// <param name="Lore">The standing, the customs and the quarrels of the variant.</param>
public sealed record VocationVariant(string Name, string Description, string Lore);
