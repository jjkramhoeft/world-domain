namespace model;

/// <summary>
/// Groups of races that dress alike, the short forms the default lists of hairstyles, outfits
/// and accessories are written in (society-generation.md section 9.3).
/// </summary>
public static class RaceGroups
{
    /// <summary>The races that dress as the Midlanders do: the Midlanders and the races whose entry in races-basis.md names no dress of its own.</summary>
    public static readonly IReadOnlyList<Race> Midland = [Race.Midlanders, Race.Flinchless, Race.Stillfaces, Race.Amberbloods];

    /// <summary>The races that wear the dress of a trade of the ploughed lands: the habit, the apron, the mail.</summary>
    public static readonly IReadOnlyList<Race> Trades = [Race.Northmen, Race.Midlanders, Race.Flinchless, Race.Stillfaces, Race.Amberbloods, Race.Swiftborn];

    /// <summary>The races whose entry in races-basis.md names no hairstyle: they wear the plain ones.</summary>
    public static readonly IReadOnlyList<Race> PlainHair = [Race.Amberbloods, Race.Brinefolk, Race.Duskreaders, Race.Flinchless, Race.Lanternkin, Race.Stillfaces, Race.Catfolk];

    /// <summary>The races whose destitute wear rags: those whose dress is not the mark of the race.</summary>
    public static readonly IReadOnlyList<Race> Ragged = [Race.Northmen, Race.Midlanders, Race.SaltroadFolk, Race.Sunlanders, Race.GrassRiders, Race.Rainkeepers, Race.CanalFolk, Race.Halfling, Race.Gnome, Race.Orc, Race.Amberbloods, Race.Swiftborn, Race.Flinchless, Race.Stillfaces, Race.Catfolk];
}
