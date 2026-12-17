using model;

namespace Portraits;

/// <summary>
/// Who a picture shows: what <see cref="PicturePrompt"/> reads of a person. A person of the
/// world is one (<see cref="Of"/>), and so is somebody who is no <see cref="Person"/> of the
/// model, such as the player of the start demo.
/// </summary>
/// <param name="HumanAge">The age in human years.</param>
/// <param name="Outfit">The description of the outfit with the names of its colors. Null without an outfit.</param>
/// <param name="HeightCm">The height at its age. Null when it is not known: a full-body picture then does not say it.</param>
/// <param name="WeightKg">The weight at its age. Null when it is not known.</param>
/// <param name="Compassion">The facet Compassion, which moves the mouth (<see cref="Expression"/>). Null when it is not said: a portrait then says no expression.</param>
/// <param name="Honesty">The facet Honesty, which moves the eyes. Null when it is not said.</param>
/// <param name="Greed">The facet Greed, which moves the brow. Null when it is not said.</param>
public sealed record Sitter(
    Race Race, Sex Sex, int HumanAge, SkinColor? Skin, EyeColor? Eyes, HairColor? Hair, Hairstyle? Hairstyle, string? Outfit,
    IReadOnlyList<Accessory> Accessories, int? HeightCm = null, int? WeightKg = null,
    int? Compassion = null, int? Honesty = null, int? Greed = null)
{
    /// <summary>A person of the world as the sitter of its pictures.</summary>
    public static Sitter Of(Person person) => new(
        person.Race, person.Sex, person.HumanAge, person.Looks?.SkinColor, person.Looks?.EyeColor, person.Looks?.HairColor,
        person.Looks?.Hairstyle, person.Looks?.OutfitDescription, person.Looks?.Accessories ?? [], person.Stats?.HeightCm, person.Stats?.WeightKg,
        person.Stats?.Of(Facet.Compassion), person.Stats?.Of(Facet.Honesty), person.Stats?.Of(Facet.Greed));
}
