namespace model;

/// <summary>One control point of the height modifier of a race: the factor at a height.</summary>
/// <param name="HeightM">Height in metres above sea level.</param>
/// <param name="Factor">What the biome frequencies of the race are multiplied by at that height. 0
/// means the race does not live at that height; a negative number counts as 0.</param>
public sealed record HeightFactorPoint(double HeightM, double Factor);
