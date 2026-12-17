using model;

namespace Portraits;

/// <summary>
/// The facial expression a portrait says of a person (society-generation.md section 9, "The
/// expression"), from three of its facets. Each facet moves one part of the face, so the three
/// never say two things of the same part: Compassion the mouth, Honesty the eyes and Greed the
/// brow. A facet near the middle says nothing. No generation rule reads this: it is a part of
/// the text of a picture. The phrases are also the table of that section: change them together.
/// </summary>
public static class Expression
{
    /// <summary>How far from the middle a facet says its mild phrase, and how far its strong one.</summary>
    public const int MildFrom = 15, StrongFrom = 30;

    /// <summary>The first human age a portrait says an expression at: a smaller child has the face of a small child.</summary>
    public static readonly int FirstAge = LifeStage.Child.FirstAge;

    /// <summary>The first human age a strong phrase is said at. Before it a strong facet has its mild phrase.</summary>
    public static readonly int StrongFirstAge = LifeStage.Young.FirstAge;

    /// <summary>What is said of a person whose three facets are all near the middle.</summary>
    public const string Neutral = "a calm, neutral expression";

    /// <summary>The facets that move the face, in the order their parts are said in: the mouth, the eyes, the brow.</summary>
    public static readonly IReadOnlyList<Facet> Facets = [Facet.Compassion, Facet.Honesty, Facet.Greed];

    // For each facet: far below the middle, below it, above it, far above it.
    private static readonly string[] Mouth =
    [
        "a contemptuous sneer, the upper lip curled on one side",
        "a hard, unsmiling mouth",
        "a soft, gentle smile",
        "a warm, kind smile that creases the cheeks",
    ];

    private static readonly string[] Eyes =
    [
        "a sly sidelong look from narrowed eyes",
        "a guarded look, the eyes a little narrowed",
        "an open, frank look, the clear eyes meeting the viewer",
        "wide, open eyes that look straight at the viewer",
    ];

    private static readonly string[] Brow =
    [
        "high, relaxed brows and an open, easy, good-humoured face",
        "a smooth, untroubled brow",
        "one eyebrow raised in an appraising look",
        "low, drawn brows and a tight jaw, a hard, covetous face",
    ];

    /// <summary>The four phrases of a facet: far below the middle, below it, above it and far above it.</summary>
    public static IReadOnlyList<string> PhrasesOf(Facet facet) =>
        facet == Facet.Compassion ? Mouth : facet == Facet.Honesty ? Eyes : facet == Facet.Greed ? Brow
        : throw new ArgumentException($"The facet {facet.Name} does not move the face.", nameof(facet));

    /// <summary>What a facet at a value says of its part of the face at a human age. Null near the middle.</summary>
    public static string? Phrase(Facet facet, int value, int humanAge)
    {
        var off = value - Facet.Middle;
        if (Math.Abs(off) < MildFrom) return null;
        var strong = Math.Abs(off) >= StrongFrom && humanAge >= StrongFirstAge;
        return PhrasesOf(facet)[off < 0 ? (strong ? 0 : 1) : (strong ? 3 : 2)];
    }

    /// <summary>
    /// The expression of a person, as what follows "He has": the phrases of the mouth, the eyes
    /// and the brow, or <see cref="Neutral"/> without any. Null for a child under
    /// <see cref="FirstAge"/> and for a race whose face shows no expression.
    /// </summary>
    public static string? Of(Race race, int humanAge, int compassion, int honesty, int greed)
    {
        if (!race.ShowsExpression || humanAge < FirstAge) return null;
        List<string> said = [];
        if (Phrase(Facet.Compassion, compassion, humanAge) is { } mouth) said.Add(mouth);
        if (Phrase(Facet.Honesty, honesty, humanAge) is { } eyes) said.Add(eyes);
        if (Phrase(Facet.Greed, greed, humanAge) is { } brow) said.Add(brow);
        return said.Count switch
        {
            0 => Neutral,
            1 => said[0],
            2 => $"{said[0]} and {said[1]}",
            _ => $"{said[0]}, {said[1]} and {said[2]}",
        };
    }

    /// <summary>The expression of a sitter. Null where the sitter does not say its three facets.</summary>
    public static string? Of(Sitter sitter) =>
        sitter is { Compassion: { } compassion, Honesty: { } honesty, Greed: { } greed }
            ? Of(sitter.Race, sitter.HumanAge, compassion, honesty, greed) : null;
}
