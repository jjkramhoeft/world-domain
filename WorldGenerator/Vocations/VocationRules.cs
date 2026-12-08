using model;

namespace WorldGenerator.Vocations;

/// <summary>
/// The vocations and their tools (society-generation.md sections 8 and 8.1). It answers which tools a vocation works with. Nothing is drawn here: the vocations of a place and a person, and the emblems of a coat
/// of arms, are later steps that read these answers.
/// </summary>
public static class VocationRules
{
    /// <summary>
    /// The tools a vocation works with, in the order of <see cref="Tool.All"/>: the tools that
    /// list the vocation.
    /// </summary>
    public static IReadOnlyList<Tool> ToolsOf(Vocation vocation) => vocation.Tools.ToArray();

    /// <summary>
    /// The tools of a vocation that can stand for it as an emblem: those of <see cref="ToolsOf"/>
    /// with an emblem weight above 0, in the order of <see cref="Tool.All"/>. A draw of an emblem
    /// weighs them by <see cref="Tool.EmblemWeight"/>.
    /// </summary>
    public static IReadOnlyList<Tool> EmblemsOf(Vocation vocation) =>
        vocation.Tools.Where(t => t.EmblemWeight > 0).ToArray();
}
