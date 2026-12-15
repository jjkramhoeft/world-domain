using System.Diagnostics;
using System.Text.Json;
using Icons;
using model;
using Play;
using WorldGenerator;

namespace PlayDemo;

/// <summary>
/// Holds the one world and the one playthrough of the demo, and shows them. The world is not
/// thread-safe, so every use is serialised. The rules are those of <c>Play</c>: the host loads a
/// save, asks for the place and the steps, takes a step, writes the save after every action, and
/// evicts the kingdoms the player has left behind.
/// </summary>
public sealed class PlayHost(PlaythroughStore store)
{
    /// <summary>Past this many kingdoms held, the host evicts those that were read longest ago.</summary>
    public const int MaxHeldKingdoms = 400;
    /// <summary>The kingdoms an eviction keeps: those around the player, and the rings their stages asked for.</summary>
    public const int KeptKingdoms = 250;

    public static readonly JsonSerializerOptions Json = new()
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly object _gate = new();
    private World? _world;
    private PlayMap? _map;
    private Playthrough? _playthrough;
    private string? _warning;
    private double _lastSeconds;

    /// <summary>The icons of the lists and every glyph by its group and its id: the page shows one beside the word it stands for.</summary>
    public static object Icons() => new
    {
        Races = Race.All.ToDictionary(r => r.Id, r => IconSet.Svg(r)),
        Biomes = Biome.All.ToDictionary(b => b.Id, b => IconSet.Svg(b)),
        Resources = Resource.All.ToDictionary(r => r.Id, r => IconSet.Svg(r)),
        Abilities = Ability.All.ToDictionary(a => a.Id, a => IconSet.Svg(a)),
        Glyphs = IconSet.GlyphFiles.GroupBy(g => g.Group).ToDictionary(g => g.Key, g => g.ToDictionary(x => x.Id, x => IconSet.Glyph(x.Group, x.Id))),
    };

    public object Saves() => new
    {
        store.Folder,
        Loaded = _playthrough?.Name,
        Saves = store.List().Select(s => new { s.Name, s.Player, s.Race, s.Seed, s.Day, HourOfDay = Clock.HourOfDay(s.Hour), s.Written, s.Error }),
    };

    /// <summary>
    /// Loads a save. Where the host holds no world, or a world of another seed or of other
    /// pictures, it makes the world of the save. A save of another generator version loads with
    /// a warning: the world it was played in may have been another.
    /// </summary>
    public object? Load(string name)
    {
        lock (_gate)
        {
            var playthrough = store.Load(name);
            var foundation = playthrough.Foundation;
            if (_world is null || foundation != FoundationRef.Of(_world.Foundation) with { GeneratorVersion = foundation.GeneratorVersion })
                _world = World.Create(foundation.Seed, imageStyle: foundation.ImageStyle, imageBackground: foundation.ImageBackground);
            // The map is that of one playthrough: its tiles are kept by what that player knows.
            _map = new PlayMap(_world);
            _warning = foundation.FitOf(_world.Foundation) switch
            {
                WorldFit.Same => null,
                WorldFit.OtherVersion => $"This save was made with version {foundation.GeneratorVersion} of the generator, and this is version {_world.Foundation.GeneratorVersion}: the world may have changed under it.",
                _ => throw new SaveException($"The save is of the world '{foundation.Seed}', which could not be made."),
            };
            _playthrough = playthrough;
            return ViewOf(playthrough, _world, null);
        }
    }

    /// <summary>The game as it stands. Null before a save is loaded.</summary>
    public object? View()
    {
        lock (_gate) return _playthrough is { } playthrough && _world is { } world ? ViewOf(playthrough, world, null) : null;
    }

    /// <summary>
    /// A step to a neighbouring hamlet: the action, the save, and the eviction of the kingdoms
    /// left behind. Null before a save is loaded.
    /// </summary>
    public object? Step(int i, int j)
    {
        lock (_gate)
        {
            if (_playthrough is not { } playthrough || _world is not { } world) return null;
            var taken = Steps.Take(playthrough, world, new HamletId(i, j));
            store.Save(playthrough);
            if (world.HeldCount > MaxHeldKingdoms) world.EvictOldest(KeptKingdoms);
            world.Trim();
            return ViewOf(playthrough, world, taken);
        }
    }

    // ───────────────────────── The map ─────────────────────────

    /// <summary>A tile of the map of what the player knows. Null before a save is loaded, or for a zoom level there is none of.</summary>
    public byte[]? Tile(int z, int x, int y)
    {
        lock (_gate)
            return _playthrough is { } playthrough && _map is { } map && z >= 0 && z < PlayMap.MetresPerPixel.Length ? map.Tile(playthrough.Knowledge, z, x, y) : null;
    }

    /// <summary>
    /// What the map writes and draws on the tiles: every settlement and wonder the player knows
    /// of, with its name and where it is, and the resources of every hamlet it has seen.
    /// </summary>
    public object? KnownPlaces()
    {
        lock (_gate)
        {
            if (_playthrough is not { } playthrough || _world is not { } world || _map is not { } map) return null;
            var known = playthrough.Knowledge;
            var kingdoms = new Dictionary<KingdomId, Kingdom>();
            Kingdom Of(KingdomId id) => kingdoms.TryGetValue(id, out var k) ? k : kingdoms[id] = world.Advance(id, KingdomStage.Settled);
            Hamlet HamletOf(HamletId id) => Of(new KingdomId(world.Cells.HamletShapeOf(id.Coord).Kingdom)).Hamlets.First(h => h.Id == id);
            return new
            {
                Settlements = known.Settlements.Select(entry =>
                {
                    var settlement = Of(entry.Key.Kingdom).Settlements.First(s => s.Id == entry.Key);
                    var site = map.SiteOf(settlement.Hamlet);
                    return new { site.X, site.Y, settlement.Name, KindId = KindIdOf(settlement), Rank = settlement.Capital ? 0 : settlement.IsCity ? 1 : settlement.IsTown ? 2 : 3, Seen = entry.Value.Familiarity == Familiarity.Seen };
                }),
                Wonders = known.Wonders.Select(entry =>
                {
                    var wonder = Of(entry.Key.Kingdom).Wonder!;
                    var site = map.SiteOf(wonder.Hamlet);
                    return new { site.X, site.Y, wonder.Type.Name, Seen = entry.Value.Familiarity == Familiarity.Seen };
                }),
                // The three resources a hamlet the player has seen holds most of.
                Hamlets = known.Hamlets.Where(entry => entry.Value.Familiarity == Familiarity.Seen).Select(entry =>
                {
                    var site = map.SiteOf(entry.Key);
                    return new { site.X, site.Y, Resources = HamletOf(entry.Key).Resources.Listed.OrderByDescending(r => r.Amount.Amount).Take(3).Select(r => r.Resource.Id) };
                }),
            };
        }
    }

    /// <summary>
    /// A look at a point of the map: what the player knows of the hamlet there. Nothing of the sea
    /// and of a hamlet it knows nothing of; of a hamlet it has heard of what it heard; and of a
    /// hamlet it has seen the place, as it was told at the start of play.
    /// </summary>
    public object? Look(double x, double y)
    {
        lock (_gate)
        {
            if (_playthrough is not { } playthrough || _world is not { } world || _map is not { } map) return null;
            var cell = world.Cells.CellAt(x, y);
            var id = new HamletId(new HamletCellId(cell.Hamlet));
            if (cell.Ocean) return new { Known = "sea" };
            if (!playthrough.Knowledge.Hamlets.TryGetValue(id, out var learned)) return new { Known = "nothing" };
            var at = new Position(new KingdomId(cell.Kingdom), id);
            var site = map.SiteOf(id);
            var here = at == playthrough.Position;
            var step = here ? null : Steps.From(world, playthrough.Position).FirstOrDefault(s => s.To == at);
            var seen = learned.Familiarity == Familiarity.Seen;
            return new
            {
                Known = seen ? "seen" : "heardOf", Here = here, I = id.Coord.I, J = id.Coord.J, site.X, site.Y,
                Day = Clock.DayOf(learned.Hour),
                Heard = HeardView(world, at),
                Place = seen ? PlaceView(Place.Of(world, at)) : null,
                Step = step is null ? null : new { step.Hours, step.Road, Km = Math.Round(step.Km, 1) },
            };
        }
    }

    /// <summary>What the player has heard of a hamlet: its biome, its ground, its settlement and its wonder.</summary>
    private static object HeardView(World world, Position at)
    {
        var kingdom = world.Advance(at.Kingdom, KingdomStage.Settled);
        var hamlet = kingdom.Hamlets.First(h => h.Id == at.Hamlet);
        var settlement = kingdom.Settlements.FirstOrDefault(s => s.Hamlet == hamlet.Id);
        return new
        {
            Kingdom = kingdom.Name,
            Biome = hamlet.Biome is { } biome ? new { biome.Id, biome.Name } : null,
            Elevation = kingdom.Counties.First(c => c.Id == hamlet.County).Elevation is { } elevation ? new { elevation.Id, elevation.Name } : null,
            Settlement = settlement is null ? null : new { settlement.Name, Kind = settlement.Capital ? "Capital" : settlement.Kind.Name, KindId = KindIdOf(settlement) },
            Wonder = kingdom.Wonder is { } wonder && wonder.Hamlet == hamlet.Id ? wonder.Type.Name : null,
        };
    }

    // ───────────────────────── The view ─────────────────────────

    private object ViewOf(Playthrough playthrough, World world, Step? taken)
    {
        var watch = Stopwatch.StartNew();
        var place = Place.Of(world, playthrough.Position);
        var steps = Steps.From(world, playthrough.Position);
        var view = new
        {
            playthrough.Name,
            World = new { playthrough.Foundation.Seed, Warning = _warning },
            Clock = new { playthrough.Hour, Day = Clock.DayOf(playthrough.Hour), HourOfDay = Clock.HourOfDay(playthrough.Hour), playthrough.Actions },
            Taken = taken is null ? null : new { taken.Hours, taken.Road, Km = Math.Round(taken.Km, 1) },
            Place = PlaceView(place),
            // The map: where the player is, the zoom levels, and a number that grows when the player learns something.
            Map = new
            {
                place.Hamlet.Site.X, place.Hamlet.Site.Y, PlayMap.TileSize, PlayMap.MetresPerPixel, Version = playthrough.Knowledge.Count,
                HamletSize = world.Cells.HamletSize, Drawn = _map?.Drawn, Kept = _map?.Kept,
            },
            Steps = steps.Select(step => StepView(world, playthrough, place, step)),
            Known = KnownView(playthrough.Knowledge),
            Player = PlayerView(playthrough.Creation),
            Held = world.HeldCount,
            Seconds = 0.0,
        };
        _lastSeconds = watch.Elapsed.TotalSeconds;
        return view with { Seconds = Math.Round(_lastSeconds, 2) };
    }

    private static string KindIdOf(Settlement settlement) => settlement.Capital ? "capital" : settlement.Kind.Id;

    private static object PlaceView(Place place)
    {
        var (hamlet, settlement, wonder) = (place.Hamlet, place.Settlement, place.Wonder);
        return new
        {
            place.Text,
            Kingdom = place.Kingdom.Name,
            Elevation = place.County.Elevation is { } elevation ? new { elevation.Id, elevation.Name } : null,
            Biome = hamlet.Biome is { } biome ? new { biome.Id, biome.Name, biome.Description } : null,
            hamlet.IsCoastal,
            Flora = hamlet.Flora.Select(f => f.Name),
            Fauna = hamlet.Fauna.Select(f => f.Name),
            Resources = hamlet.Resources.Listed.OrderByDescending(r => r.Amount.Amount)
                .Select(r => new { r.Resource.Id, r.Resource.Name, Variant = r.Amount.Variant, Amount = Math.Round(r.Amount.Amount, 2) }),
            Settlement = settlement is null ? null : new
            {
                settlement.Name, Kind = settlement.Capital ? "Capital" : settlement.Kind.Name, KindId = KindIdOf(settlement), settlement.Persons,
                Households = place.Kingdom.Households.Count(h => h.Settlement == settlement.Id),
                Races = settlement.Races.OrderByDescending(r => r.Persons).Select(r => new { r.Race.Id, r.Race.Name, r.Persons }),
                Temples = settlement.Temples.Select(t => new { t.Name, Kind = t.Kind.Name, t.HolyPlace }),
            },
            Wonder = wonder is null ? null : new { wonder.Type.Name, Kind = wonder.Type.Kind.Name, wonder.Type.Description, wonder.Type.Lore },
        };
    }

    /// <summary>A step as the player sees it: what it has heard of the hamlet it leads to, the way there and what it costs.</summary>
    private static object StepView(World world, Playthrough playthrough, Place from, Step step)
    {
        var kingdom = world.Advance(step.To.Kingdom, KingdomStage.Settled);
        var hamlet = kingdom.Hamlets.First(h => h.Id == step.To.Hamlet);
        var settlement = kingdom.Settlements.FirstOrDefault(s => s.Hamlet == hamlet.Id);
        var county = kingdom.Counties.First(c => c.Id == hamlet.County);
        var learned = playthrough.Knowledge.Hamlets.GetValueOrDefault(step.To.Hamlet);
        return new
        {
            I = step.To.Hamlet.Coord.I, J = step.To.Hamlet.Coord.J, hamlet.Site.X, hamlet.Site.Y,
            step.Hours, step.Road, Km = Math.Round(step.Km, 1),
            Direction = Direction(from.Hamlet.Site, hamlet.Site),
            Biome = hamlet.Biome is { } biome ? new { biome.Id, biome.Name } : null,
            Elevation = county.Elevation is { } elevation ? new { elevation.Id, elevation.Name } : null,
            Settlement = settlement is null ? null : new { settlement.Name, Kind = settlement.Capital ? "Capital" : settlement.Kind.Name, KindId = KindIdOf(settlement) },
            Wonder = kingdom.Wonder is { } wonder && wonder.Hamlet == hamlet.Id ? wonder.Type.Name : null,
            // Another kingdom than the one the player is in, by its name.
            Kingdom = kingdom.Id == from.Kingdom.Id ? null : kingdom.Name,
            Seen = learned.Familiarity == Familiarity.Seen && playthrough.Knowledge.Hamlets.ContainsKey(step.To.Hamlet),
            SeenDay = learned.Familiarity == Familiarity.Seen ? Clock.DayOf(learned.Hour) : (int?)null,
        };
    }

    /// <summary>The direction of one site from another, as one of eight. Y runs south.</summary>
    private static string Direction(WorldPoint from, WorldPoint to)
    {
        string[] names = ["east", "south-east", "south", "south-west", "west", "north-west", "north", "north-east"];
        var turn = Math.Atan2(to.Y - from.Y, to.X - from.X) / (Math.PI / 4);
        return names[((int)Math.Round(turn) % 8 + 8) % 8];
    }

    private static object KnownView(Knowledge known)
    {
        static object Of<T>(IReadOnlyDictionary<T, Learned> of) =>
            new { Seen = of.Values.Count(l => l.Familiarity == Familiarity.Seen), HeardOf = of.Values.Count(l => l.Familiarity == Familiarity.HeardOf) };
        return new
        {
            known.Count,
            Kingdoms = Of(known.Kingdoms), Hamlets = Of(known.Hamlets), Settlements = Of(known.Settlements), Wonders = Of(known.Wonders),
            Routes = Of(known.Routes), Factions = Of(known.Factions), Persons = Of(known.Persons),
        };
    }

    private static object PlayerView(Creation creation)
    {
        var (player, sheet, story) = (creation.Player, creation.Sheet, creation.Story);
        return new
        {
            creation.Name,
            Race = new { player.Race.Id, player.Race.Name }, Sex = player.Sex.Name, player.Age, Stage = player.Stage.Name,
            Vocation = sheet.Vocation is { } vocation ? new { vocation.Id, vocation.Name } : null,
            SecondVocation = sheet.SecondVocation is { } second ? new { second.Id, second.Name } : null,
            Grade = sheet.Grade?.Name,
            Wealth = player.Wealth.Name,
            Reason = new { player.Reason.Name, player.Reason.Text },
            Abilities = Ability.All.Select(a => new { a.Id, a.Name, Now = creation.AbilityOf(a) }),
            // The skills the player holds a rank in, and the locked ones it can try at 0.
            Skills = SkillGroup.All.Select(g => new
            {
                g.Name,
                Skills = Skill.All.Where(s => s.Group == g && sheet.Skills.ContainsKey(s.Id)).Select(s => new { s.Name, s.Locked, Rank = creation.RankOf(s) }),
            }).Where(g => g.Skills.Any()),
            story.Knows,
            After = story.After.Select(p => new { p.Role, p.Known }),
        };
    }
}
