namespace model;

/// <summary>
/// The land a belief of an aspect begins in (society-generation.md section 11.2): the weight of
/// the aspect in a kingdom of origin is <see cref="Base"/> plus each factor times its index of
/// the kingdom, 0 to 1. An aspect of no land has a base of 1 and no factor.
/// </summary>
/// <param name="Base">The weight where no index counts.</param>
/// <param name="Sea">Ocean seeds among the county cells of the kingdom.</param>
/// <param name="Rough">Hills and mountains among its county cells.</param>
/// <param name="Cold">A low Initial Temperature at its site.</param>
/// <param name="Hot">A high Initial Temperature at its site.</param>
/// <param name="Dry">A low Precipitation at its site.</param>
/// <param name="Wet">A high Precipitation at its site.</param>
/// <param name="Arcane">A high Supernatural field at its site.</param>
/// <param name="Rich">A high Prosperity field at its site.</param>
/// <param name="Poor">A low Prosperity field at its site.</param>
public sealed record AspectLand(
    double Base = 1, double Sea = 0, double Rough = 0, double Cold = 0, double Hot = 0, double Dry = 0, double Wet = 0,
    double Arcane = 0, double Rich = 0, double Poor = 0)
{
    public static AspectLand Anywhere { get; } = new();
}
