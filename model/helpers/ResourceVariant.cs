namespace model;

/// <summary>A variant of a resource, such as rye for grain or star metal for the arcane materials.</summary>
/// <param name="Name">The name of the variant, exactly as the resource rules give it: the variant is
/// found by it. Unique among the variants of its resource.</param>
/// <param name="Description">What the variant looks like, raw and as it is traded (§14). A picture of it
/// is drawn from this text.</param>
/// <param name="Lore">What the peoples of the world make of the variant and tell about it (§14).</param>
public sealed record ResourceVariant(string Name, string Description, string Lore);
