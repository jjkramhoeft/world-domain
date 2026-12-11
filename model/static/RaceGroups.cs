namespace model;

/// <summary>
/// Groups of races that dress alike, the short forms the default lists of hairstyles, outfits
/// and accessories are written in (society-generation.md section 9.3).
/// </summary>
public static class RaceGroups
{
    /// <summary>The races that grow hair, whose babies have the down of a baby: every race but the Noonfolk. A new race is one of them.</summary>
    public static readonly IReadOnlyList<Race> Haired = [.. Race.All.Except([Race.Noonfolk])];

    /// <summary>The races whose small children wear the hair as it grows: those that grow hair, without the Widegaze, who bind it back before a child can walk.</summary>
    public static readonly IReadOnlyList<Race> LooseHaired = [.. Haired.Except([Race.Widegaze])];

    /// <summary>The races that swaddle a baby: every race but the two that never cover the body, the Noonfolk and the Hearthbloods. A new race is one of them.</summary>
    public static readonly IReadOnlyList<Race> Swaddling = [.. Race.All.Except([Race.Noonfolk, Race.Hearthbloods])];

    /// <summary>The races whose small children wear the common smock: those that swaddle, without the three whose dress a child wears from the start, the Twofold, the Lanternkin and the Duskreaders.</summary>
    public static readonly IReadOnlyList<Race> Smocked = [.. Swaddling.Except([Race.Twofold, Race.Lanternkin, Race.Duskreaders])];

    /// <summary>The races that dress as the Midlanders do: the Midlanders and the races whose entry in races-basis.md names no dress of its own.</summary>
    public static readonly IReadOnlyList<Race> Midland = [Race.Midlanders, Race.Flinchless, Race.Stillfaces, Race.Amberbloods];

    /// <summary>The races that wear the dress of a trade of the ploughed lands: the habit, the apron, the mail.</summary>
    public static readonly IReadOnlyList<Race> Trades = [Race.Northmen, Race.Midlanders, Race.Flinchless, Race.Stillfaces, Race.Amberbloods, Race.Swiftborn];

    /// <summary>The races whose entry in races-basis.md names no hairstyle: they wear the plain ones.</summary>
    public static readonly IReadOnlyList<Race> PlainHair = [Race.Amberbloods, Race.Brinefolk, Race.Duskreaders, Race.Flinchless, Race.Lanternkin, Race.Stillfaces, Race.Catfolk];

    /// <summary>The races whose destitute wear rags: those whose dress is not the mark of the race.</summary>
    public static readonly IReadOnlyList<Race> Ragged = [Race.Northmen, Race.Midlanders, Race.SaltroadFolk, Race.Sunlanders, Race.GrassRiders, Race.Rainkeepers, Race.CanalFolk, Race.Halfling, Race.Gnome, Race.Orc, Race.Amberbloods, Race.Swiftborn, Race.Flinchless, Race.Stillfaces, Race.Catfolk];
}
