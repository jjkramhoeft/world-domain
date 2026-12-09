namespace model;

/// <summary>
/// The kingdom generation stages. Stages only advance - a kingdom never moves backwards.
/// Evicting derived data from storage and recomputing it is not a stage change.
/// </summary>
/// <remarks>
/// Sited is not a state a stored kingdom is in: it needs only the foundation, so it is a pure
/// function that can be calculated for any kingdom at any time, and it is never persisted.
/// Stored kingdoms start at <see cref="Outlined"/>.
/// </remarks>
public enum KingdomStage
{
    /// <summary>Kingdom, county and hamlet cell location, county cells initial type and bedrock, ocean seeds, the determined number of links, expansions and mergers.</summary>
    Sited,
    /// <summary>Counties linked, expanded and merged. Sea access.</summary>
    Outlined,
    /// <summary>Hamlet mergers, rivers, lakes. Estimated biomes and resources.</summary>
    Detailed,
    /// <summary>Height map. Final biomes and resources.</summary>
    Elevated,
    /// <summary>Prospects for cities, towns and villages, the potential population, the factions and the name of the kingdom.</summary>
    Planned,
    /// <summary>Travel network. Actual cities, towns and villages.</summary>
    Settled,
    /// <summary>The households of the settlements: those of the factions first, then the others.</summary>
    Housed,
    /// <summary>The persons of every household: name, sex, age, vocation, family relations and looks.</summary>
    Peopled,
}

/// <summary>
/// What a stage needs: every kingdom within <paramref name="Rings"/> grid rings of the kingdom
/// (the kingdom itself included, 0 rings = the kingdom only) must be at least at
/// <paramref name="Stage"/>.
/// </summary>
public readonly record struct StageNeed(KingdomStage Stage, int Rings);

/// <summary>
/// The stage preconditions of the readme. The policy for when a kingdom advances is not part
/// of the domain model - the model only knows the stage and its preconditions.
/// </summary>
public static class KingdomStageRules
{
    /// <summary>The rings beyond the link range that must be Sited before a kingdom can be Outlined.</summary>
    public const int OutlineRingsBeyondLinkRange = 5;

    /// <summary>
    /// "Bordering kingdoms" are taken as the 8 grid neighbours (1 ring), which is the
    /// neighbourhood map-generation.md works with (sections 7 and 16).
    /// </summary>
    public const int BorderingRings = 1;

    /// <summary>The last stage: a kingdom that has reached it advances no further.</summary>
    public const KingdomStage Last = KingdomStage.Peopled;

    /// <summary>The stage that follows, or null after the last stage.</summary>
    public static KingdomStage? Next(KingdomStage stage) =>
        stage >= Last ? null : stage + 1;

    /// <summary>What must hold around a kingdom before it can be at <paramref name="stage"/>.</summary>
    public static StageNeed? NeedOf(KingdomStage stage, ParameterSet parameters) => stage switch
    {
        // Foundation only.
        KingdomStage.Sited => null,
        // All kingdoms within the link range + 5 rings Sited (7 rings at the defaults).
        KingdomStage.Outlined => new StageNeed(
            KingdomStage.Sited,
            parameters.Outline.OceanLinkRangeKingdoms + OutlineRingsBeyondLinkRange),
        // All bordering kingdoms Outlined.
        KingdomStage.Detailed => new StageNeed(KingdomStage.Outlined, BorderingRings),
        // All bordering kingdoms Detailed. The height map asks for more kingdoms while it is built, up to
        // 3 rings out: the generator takes them to Detailed then (readme, "Kingdom generation stage").
        KingdomStage.Elevated => new StageNeed(KingdomStage.Detailed, BorderingRings),
        // The kingdom Elevated. (The Prospects for cities and towns read the Detailed data only, but the stages are linear.)
        KingdomStage.Planned => new StageNeed(KingdomStage.Elevated, 0),
        // The kingdom and all bordering kingdoms Planned.
        KingdomStage.Settled => new StageNeed(KingdomStage.Planned, BorderingRings),
        // The kingdom Settled: the households read its own factions and settlements only.
        KingdomStage.Housed => new StageNeed(KingdomStage.Settled, 0),
        // The kingdom Housed: the persons read its own households only.
        KingdomStage.Peopled => new StageNeed(KingdomStage.Housed, 0),
        _ => throw new ArgumentOutOfRangeException(nameof(stage)),
    };

    /// <summary>All kingdoms within <paramref name="rings"/> grid rings, the kingdom itself included, row by row.</summary>
    public static IEnumerable<KingdomId> KingdomsWithin(KingdomId kingdom, int rings)
    {
        for (var dj = -rings; dj <= rings; dj++)
            for (var di = -rings; di <= rings; di++)
                yield return new KingdomId(kingdom.Coord.Offset(di, dj));
    }

    /// <summary>The 8 bordering kingdoms.</summary>
    public static IEnumerable<KingdomId> Bordering(KingdomId kingdom) =>
        KingdomsWithin(kingdom, BorderingRings).Where(r => r != kingdom);

    /// <summary>
    /// True when the kingdom can advance from <paramref name="current"/> to the next stage.
    /// <paramref name="stageOf"/> gives the stage of any kingdom; a kingdom that is not stored is Sited.
    /// </summary>
    public static bool CanAdvance(
        KingdomId kingdom,
        KingdomStage current,
        Func<KingdomId, KingdomStage> stageOf,
        ParameterSet parameters)
    {
        if (Next(current) is not { } next)
            return false;
        if (NeedOf(next, parameters) is not { } need)
            return true;
        if (need.Stage == KingdomStage.Sited)
            return true; // Sited can be calculated for any kingdom at any time.
        return KingdomsWithin(kingdom, need.Rings).All(r => r == kingdom
            ? current >= need.Stage
            : stageOf(r) >= need.Stage);
    }
}
