using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using Icons;
using MapDemo;
using model;
using WorldGenerator;
using WorldGenerator.Rendering;

// The map demo: a small map viewer on top of the generator. The browser pans and zooms a tiled
// map; the backend holds one foundation, generates kingdoms on demand and serves tiles and the
// kingdom, county and hamlet behind a point. Changing the seed replaces the foundation, which
// discards all derived data.

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<WorldHost>();
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/foundation", (WorldHost host) => Results.Json(host.DescribeFoundation(), WorldHost.Json));

app.MapPut("/api/foundation", async (HttpRequest request, WorldHost host) =>
{
    try
    {
        using var body = await JsonDocument.ParseAsync(request.Body);
        var seed = body.RootElement.TryGetProperty("Seed", out var s) ? s.GetString() ?? Seed.DefaultText : Seed.DefaultText;
        host.Replace(seed);
        return Results.Json(host.DescribeFoundation(), WorldHost.Json);
    }
    catch (Exception e) when (e is JsonException or InvalidOperationException)
    {
        return Results.BadRequest(new { error = e.Message });
    }
});

app.MapGet("/api/tiles/{version:int}/{z:int}/{x:int}/{y:int}.png",
    (int version, int z, int x, int y, string? mode, string? layers, WorldHost host, HttpResponse response) =>
    {
        if (z < 0 || z > WorldHost.MaxZoom) return Results.NotFound();
        if (version != host.Version) return Results.NotFound();
        if (!Enum.TryParse<MapMode>(mode ?? "Map", ignoreCase: true, out var mapMode)) return Results.BadRequest();
        var png = host.Tile(z, x, y, mapMode, WorldHost.ParseLayers(layers));
        response.Headers.CacheControl = "public, max-age=3600";
        return Results.Bytes(png, "image/png");
    });

// The legends: every elevation and biome with the color the renderer draws it in, and the bands of every field layer.
app.MapGet("/api/legend", () => Results.Json(new
{
    Elevations = Elevation.All.Select(e => new { e.Name, Color = WorldHost.Hex(MapRenderer.ElevationColor(e)) }),
    Biomes = Biome.All.Select(b => new { b.Name, Color = WorldHost.Hex(BiomeColor(b)) }),
    Fields = WorldHost.FieldLayers.Select(f => new
    {
        f.Layer,
        f.Name,
        f.Unit,
        Bands = MapRenderer.FieldBands(f.Kind).Select(b => new { b.From, b.To, Color = WorldHost.Hex(b.Color) }),
    }),
    Prospects = ProspectClass.All.Reverse().Select(c => new { c.Name, Color = WorldHost.Hex(MapRenderer.ProspectColor(c)) }),
    Travel = TravelLink.All.Select(t => new { t.Name, Color = WorldHost.Hex(MapRenderer.TravelColor(t)) }),
}, WorldHost.Json));

// The icon set: the icon of every race, biome, resource, ability and facet, with the color the gallery tints it in.
app.MapGet("/api/icons", () => Results.Json(new
{
    Races = Race.All.Select(r => new { r.Id, r.Name, Color = r.FavouriteColors.FirstOrDefault()?.Hex, Svg = IconSet.Svg(r) }),
    Biomes = Biome.All.Select(b => new { b.Id, b.Name, Color = WorldHost.Hex(BiomeColor(b)), Svg = IconSet.Svg(b) }),
    Resources = Resource.All.Select(r => new { r.Id, r.Name, Group = r.Group.Name, Svg = IconSet.Svg(r) }),
    Abilities = Ability.All.Select(a => new { a.Id, a.Name, Group = a.Group.Name, a.Description, Svg = IconSet.Svg(a) }),
    Facets = Facet.All.Select(f => new { f.Id, f.Name, f.LowEnd, f.HighEnd, f.Description, Svg = IconSet.Svg(f) }),
}, WorldHost.Json));

// The kingdom, county and hamlet at a point. Looking takes the kingdom to Detailed; with final=true to Elevated,
// with plan=true to Planned, with settle=true to Settled and with people=true to Peopled.
app.MapGet("/api/inspect", (double x, double y, bool? final, bool? plan, bool? settle, bool? people, WorldHost host) =>
    double.IsFinite(x + y)
        ? Results.Json(host.Inspect(new WorldPoint(x, y), final ?? false, plan ?? false, settle ?? false, people ?? false), WorldHost.Json)
        : Results.BadRequest());

// The names of the Prospects on show in a rectangle of the world, which the browser sets to the current view.
app.MapGet("/api/places", (double left, double top, double width, double height, WorldHost host) =>
{
    if (!(width > 0 && height > 0) || !double.IsFinite(left + top + width + height)) return Results.BadRequest();
    return host.PlaceLabels(left, top, width, height) is { } labels
        ? Results.Json(labels, WorldHost.Json)
        : Results.BadRequest();
});

app.Run();

static Rgb BiomeColor(Biome biome)
{
    var (r, g, b) = WorldGenerator.Biomes.BiomeRules.Color(biome);
    return new Rgb(r, g, b);
}

namespace MapDemo
{
    /// <summary>The label of a Prospect on show: where it is placed, the name of a settlement on it and what it is for.</summary>
    /// <param name="Kind">Capital, City, Town or Village. The capital is the seat of the ruling faction, whatever its Prospect is for.</param>
    /// <param name="Realm">On a capital: the name of the kingdom. Null elsewhere.</param>
    public sealed record PlaceLabel(double X, double Y, string Name, string Kind, string? Realm);

    /// <summary>
    /// Holds the one foundation of the demo and its generated world. The world is not thread-safe,
    /// so every use is serialised. The world is unbounded and the memory is not: after every use
    /// the host evicts the kingdoms that were asked for longest ago, down to a cap.
    /// </summary>
    public sealed class WorldHost
    {
        /// <summary>
        /// The most kingdoms the world holds between two uses. The widest view draws about 600
        /// kingdoms, so a view never evicts what it draws. A held kingdom is 0.8 MB on average
        /// where every kingdom in view is Peopled, and less at the earlier stages.
        /// </summary>
        public const int MaxHeldKingdoms = 1000;

        /// <summary>The kingdoms that stay when the cap is passed: the three quarters asked for last.</summary>
        public const int KeptKingdoms = MaxHeldKingdoms * 3 / 4;

        public const int TileSize = 256;
        public const int MaxZoom = 6;
        public const double BaseMetresPerPixel = 2000;

        /// <summary>The names as the code spells them, and no escaping of &amp; and ' in the texts.</summary>
        public static readonly JsonSerializerOptions Json = new()
        {
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        private readonly object _gate = new();
        private readonly ConcurrentDictionary<string, byte[]> _tiles = new();
        private World _world = World.Create(Seed.DefaultText);

        /// <summary>
        /// Part of every tile address, so the browser never shows a tile of an earlier foundation.
        /// It starts at the clock, not at 1, so tiles cached from an earlier run of the app are not reused either.
        /// </summary>
        public int Version { get; private set; } = (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() % 1_000_000_000);

        public static double MetresPerPixel(int zoom) => BaseMetresPerPixel / (1 << zoom);

        public static string Hex(Rgb color) => $"#{color.R:x2}{color.G:x2}{color.B:x2}";

        /// <summary>The seed can be changed. All derived data is then discarded.</summary>
        public void Replace(string seedText)
        {
            var world = World.Create(seedText);
            lock (_gate)
            {
                _world = world;
                _tiles.Clear();
                Version++;
            }
        }

        public object DescribeFoundation()
        {
            lock (_gate)
            {
                var f = _world.Foundation;
                return new
                {
                    Version,
                    Seed = f.Seed.Text,
                    SeedValue = f.Seed.Value,
                    GeneratorVersion = f.GeneratorVersion.Number,
                    TileSize,
                    MaxZoom,
                    BaseMetresPerPixel,
                    KingdomSizeM = _world.Cells.KingdomSize,
                    HeldKingdoms = _world.HeldCount,
                    MaxHeldKingdoms,
                };
            }
        }

        /// <summary>
        /// Keeps the memory bounded. Over the cap the kingdoms asked for longest ago are evicted, and
        /// the caches of the cell map are cleared when they have grown too large. What is evicted
        /// is made again, identical, when a view asks for it. Called between two uses of the
        /// world, never inside one.
        /// </summary>
        private void Relieve()
        {
            if (_world.HeldCount > MaxHeldKingdoms) _world.EvictOldest(KeptKingdoms);
            _world.Trim();
        }

        /// <summary>The field layers: the name of the layer in a tile address, and the name and unit its legend shows.</summary>
        public static readonly (FieldKind Kind, string Layer, string Name, string Unit)[] FieldLayers =
        [
            (FieldKind.InitialTemperature, "temperature", "Initial temperature", "°C"),
            (FieldKind.Precipitation, "precipitation", "Precipitation", "mm/yr"),
            (FieldKind.Prosperity, "prosperity", "Prosperity", "index"),
            (FieldKind.Supernatural, "supernatural", "Supernatural", "index"),
        ];

        public static MapLayers ParseLayers(string? layers)
        {
            var set = (layers ?? "mainborders,otherborders,rivers,lakes").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            return new MapLayers
            {
                MainBorders = set.Contains("mainborders"),
                OtherBorders = set.Contains("otherborders"),
                Rivers = set.Contains("rivers"),
                Lakes = set.Contains("lakes"),
                Prospects = set.Contains("prospects"),
                Travel = set.Contains("travel"),
                Hillshade = set.Contains("hillshade"),
                FinalBiomes = set.Contains("final"),
                InitialTemperature = set.Contains("temperature"),
                Precipitation = set.Contains("precipitation"),
                Prosperity = set.Contains("prosperity"),
                Supernatural = set.Contains("supernatural"),
            };
        }

        public byte[] Tile(int zoom, int x, int y, MapMode mode, MapLayers layers)
        {
            var key = $"{zoom}/{x}/{y}/{mode}/{layers}";
            if (_tiles.TryGetValue(key, out var cached)) return cached;
            lock (_gate)
            {
                if (_tiles.TryGetValue(key, out cached)) return cached;
                var mpp = MetresPerPixel(zoom);
                var view = new MapView(x * TileSize * mpp, y * TileSize * mpp, mpp, TileSize, TileSize);
                var png = MapRenderer.Render(_world, view, mode, layers).ToPng();
                Relieve();
                if (_tiles.Count > 4000) _tiles.Clear();
                _tiles[key] = png;
                return png;
            }
        }

        /// <summary>The most households of a settlement the inspection lists.</summary>
        public const int MaxHouseholdsShown = 25;

        /// <summary>A facet this far from the middle is also named by the word of its end in the line of a person.</summary>
        private const int MarkedFacet = 25;

        /// <summary>The body and the abilities of a person as one line: its height, its weight and its ten abilities at its age.</summary>
        private static string DescribeAbilities(Stats stats) =>
            $"{stats.HeightCm} cm, {stats.WeightKg} kg; " + string.Join(", ", Ability.All.Select(a => $"{a.Name.ToLowerInvariant()} {stats.Of(a)}"));

        /// <summary>
        /// How a person acts as one line: its ten facets, each 0 to 100. A facet that stands far
        /// from the middle also has the word of its end.
        /// </summary>
        private static string DescribeFacets(Stats stats) =>
            string.Join(", ", Facet.All.Select(f =>
            {
                var value = stats.Of(f);
                var end = Math.Abs(value - Facet.Middle) < MarkedFacet ? "" : $" ({(value < Facet.Middle ? f.LowEnd : f.HighEnd)})";
                return $"{f.Name.ToLowerInvariant()} {value}{end}";
            }));

        /// <summary>What a person believes as one line: its ten convictions, each −50 to 50, with the sign.</summary>
        private static string DescribeConvictions(Stats stats) =>
            string.Join(", ", Conviction.All.Select(c =>
            {
                var value = stats.Of(c);
                return $"{c.Name.ToLowerInvariant()} {(value > 0 ? "+" : value < 0 ? "−" : "")}{Math.Abs(value)}";
            }));

        /// <summary>The looks of a person as one line: what a portrait is to show.</summary>
        private static string DescribeLooks(Looks looks)
        {
            var parts = new List<string?>
            {
                looks.SkinColor?.Description,
                looks.EyeColor?.Description,
                looks.HairColor?.Description,
                looks.Hairstyle is { } hairstyle ? "hair: " + hairstyle.Name.ToLowerInvariant() : null,
                looks.Outfit is { } outfit
                    ? $"{outfit.Name.ToLowerInvariant()} in {(outfit.MainColor ?? looks.OutfitMainColor)?.Name.ToLowerInvariant() ?? "undyed"} and {(outfit.AccentColor ?? looks.OutfitAccentColor)?.Name.ToLowerInvariant() ?? "undyed"}"
                    : null,
                looks.Accessories.Count > 0 ? string.Join(", ", looks.Accessories.Select(a => a.Name.ToLowerInvariant())) : null,
            };
            return string.Join("; ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
        }

        /// <summary>
        /// The names of the Prospects on show whose spot lies in a rectangle of the world, for the
        /// labels of the map. The label of a capital also carries the name of the kingdom. It takes
        /// the kingdoms in the rectangle to Planned, as the Prospects layer of the tiles does. Null
        /// when the rectangle holds too many kingdoms: the labels are not for the widest view.
        /// </summary>
        public PlaceLabel[]? PlaceLabels(double left, double top, double width, double height)
        {
            const int MaxKingdoms = 240;
            lock (_gate)
            {
                var cells = _world.Cells;

                // The kingdoms with land or sea in the rectangle: kingdom borders follow the hamlets, so they are sampled.
                var step = cells.KingdomSize / 8;
                if ((width / step + 3) * (height / step + 3) > 40_000) return null;
                var kingdoms = new HashSet<GridCoord>();
                for (var y = top - step; y <= top + height + step; y += step)
                    for (var x = left - step; x <= left + width + step; x += step)
                        kingdoms.Add(cells.CellAt(new WorldPoint(x, y)).Kingdom);
                if (kingdoms.Count > MaxKingdoms) return null;

                var labels = new List<PlaceLabel>();
                foreach (var coord in kingdoms.OrderBy(k => k.Key))
                {
                    var kingdom = _world.Advance(new KingdomId(coord), KingdomStage.Planned);
                    var capital = kingdom.Seat;
                    foreach (var prospect in kingdom.Prospects)
                    {
                        if (!prospect.OnShow || prospect.Name is null) continue;
                        var spot = prospect.Spot;
                        if (spot.X < left || spot.X > left + width || spot.Y < top || spot.Y > top + height) continue;
                        var isCapital = ReferenceEquals(prospect, capital);
                        labels.Add(new PlaceLabel(
                            spot.X, spot.Y, prospect.Name,
                            isCapital ? "Capital" : prospect.For.Name,
                            isCapital ? kingdom.Name : null));
                    }
                }
                Relieve();
                return labels.ToArray();
            }
        }

        /// <summary>
        /// The kingdom, the county and the hamlet at a point, read off the domain model. The kingdom
        /// is taken to Detailed, to Elevated when the final form is asked for, to Planned when its
        /// Prospects and factions are, to Settled when its settlements are, or to Peopled when
        /// its households and persons are.
        /// </summary>
        public object Inspect(WorldPoint point, bool final, bool plan, bool settle, bool people)
        {
            lock (_gate)
            {
                var id = _world.KingdomAt(point);
                var wanted = people ? KingdomStage.Peopled : settle ? KingdomStage.Settled : plan ? KingdomStage.Planned : final ? KingdomStage.Elevated : KingdomStage.Detailed;
                // A kingdom that is held further than wanted is shown as far as it is held.
                var kingdom = _world.Advance(id, wanted);

                var cell = _world.Cells.CellAt(point);
                var county = kingdom.Counties.First(c => c.Id.Coord == cell.County);
                var hamlet = county.Hamlets.First(h => h.Id.Coord == cell.Hamlet);
                var climate = hamlet.Climate;
                double? height = kingdom.HeightMap is { } map && !hamlet.IsOcean ? Math.Round(map.Sample(point)) : null;
                var planned = kingdom.Stage >= KingdomStage.Planned;
                var prospect = kingdom.Prospects.FirstOrDefault(p => p.Hamlet == hamlet.Id);
                var capital = kingdom.Seat;
                var settled = kingdom.Stage >= KingdomStage.Settled;
                var settlement = kingdom.Settlements.FirstOrDefault(s => s.Hamlet == hamlet.Id);
                var households = settlement is null || kingdom.Stage < KingdomStage.Peopled
                    ? null
                    : kingdom.Households.Where(h => h.Settlement == settlement.Id).ToList();

                // What is read below is held by the answer itself, so it can be evicted now.
                Relieve();
                return new
                {
                    Point = new { point.X, point.Y },
                    Kingdom = new
                    {
                        Id = kingdom.Id.ToString(),
                        kingdom.Name,
                        Stage = kingdom.Stage.ToString(),
                        kingdom.HasSeaAccess,
                        Counties = kingdom.Counties.Count,
                        LandCounties = kingdom.LandCounties.Count(),
                        Hamlets = kingdom.Hamlets.Count(),
                        Lakes = kingdom.Lakes.Count,
                        Persons = kingdom.Population?.Total,
                        Capital = capital?.Name,
                        Races = kingdom.Population?.Races
                            .Where(r => r.Standing != RaceStanding.Absent)
                            .OrderByDescending(r => r.Persons)
                            .Select(r => new { r.Race.Name, r.Persons, Minority = r.Standing == RaceStanding.Minority }),
                        Prospects = planned
                            ? new
                            {
                                // Once settled, the settlements are counted: the capital is a city whatever its Prospect is for.
                                Cities = settled ? kingdom.Settlements.Count(s => s.IsCity) : kingdom.Prospects.Count(p => p.OnShow && p.ForCity),
                                Towns = settled ? kingdom.Settlements.Count(s => s.IsTown) : kingdom.Prospects.Count(p => p.OnShow && p.ForTown),
                                Villages = settled ? kingdom.Settlements.Count(s => s.IsVillage) : kingdom.Prospects.Count(p => p.OnShow && p.ForVillage),
                                Hidden = kingdom.Prospects.Count(p => !p.OnShow),
                            }
                            : null,
                        Living = settled
                            ? new
                            {
                                Cities = kingdom.CityPersons,
                                Towns = kingdom.TownPersons,
                                Villages = kingdom.VillagePersons,
                                Rural = kingdom.RuralPersons,
                                Routes = kingdom.Routes.Count,
                                Households = kingdom.Stage >= KingdomStage.Housed ? kingdom.Households.Count : (int?)null,
                            }
                            : null,
                        Factions = planned
                            ? kingdom.Factions.Select(f => new
                            {
                                Role = f.Role.Name,
                                Form = f.Form.Name,
                                Type = f.Type.Name,
                                Kind = f.Kind is { } kind ? WorldGenerator.Factions.FactionRules.KindName(kind) : null,
                                LeadRace = f.LeadRace.Name,
                                Seat = f.Seat is { } seat ? kingdom.Prospects.FirstOrDefault(p => p.Hamlet == seat)?.Name : null,
                                Ground = f.Ground?.Name,
                                Grip = Math.Round(f.Grip, 2),
                                MainColor = f.MainColor?.Hex,
                                SecondaryColor = f.SecondaryColor?.Hex,
                            })
                            : null,
                    },
                    County = new
                    {
                        Id = county.Id.ToString(),
                        Elevation = county.Elevation?.Name,
                        Bedrock = county.Bedrock?.Name,
                        Hamlets = county.Hamlets.Count,
                    },
                    Hamlet = new
                    {
                        Id = hamlet.Id.ToString(),
                        hamlet.IsOcean,
                        hamlet.IsCoastal,
                        hamlet.IsFinal,
                        Biome = hamlet.Biome?.Name,
                        Belt = climate?.Belt.Name,
                        TemperatureC = climate is null ? (double?)null : Math.Round(climate.TemperatureC, 1),
                        PrecipitationMm = climate is null ? (double?)null : Math.Round(climate.PrecipitationMm),
                        MeanHeightM = hamlet.MeanHeightM is { } mean ? Math.Round(mean) : (double?)null,
                        HeightAtPointM = height,
                        Food = Math.Round(hamlet.Resources.Food, 2),
                        Wealth = Math.Round(hamlet.Resources.Wealth, 2),
                        Resources = hamlet.Resources.Listed
                            .OrderByDescending(r => r.Amount.Amount)
                            .Select(r => new
                            {
                                r.Resource.Name,
                                r.Resource.Abbreviation,
                                r.Amount.Variant,
                                Amount = Math.Round(r.Amount.Amount, 2),
                                Deposit = r.Amount.Origin == ResourceOrigin.Deposit,
                            }),
                        Flora = hamlet.Flora.Select(f => f.Name),
                        Fauna = hamlet.Fauna.Select(f => f.Name),
                    },
                    Prospect = prospect is null
                        ? null
                        : new
                        {
                            prospect.Name,
                            For = ReferenceEquals(prospect, capital) ? "Capital" : prospect.For.Name,
                            Class = prospect.Class.Name,
                            Score = Math.Round(prospect.Score),
                            prospect.OnShow,
                            Races = prospect.Races.Select(r => r.Name),
                        },
                    Settlement = settlement is null
                        ? null
                        : new
                        {
                            settlement.Name,
                            Kind = settlement.Capital ? "Capital" : settlement.Kind.Name,
                            settlement.Rank,
                            settlement.Persons,
                            Races = settlement.Races.Where(r => r.Persons > 0).Select(r => new { r.Race.Name, r.Persons }),
                        },
                    // The households of the settlement, the first ones only: a city holds hundreds.
                    Households = households is null
                        ? null
                        : new
                        {
                            households.Count,
                            Shown = households.Take(MaxHouseholdsShown).Select(h => new
                            {
                                h.Surname,
                                Race = h.Race.Name,
                                Wealth = h.Wealth.Name,
                                Faction = h.Faction is { } fid && kingdom.Factions.FirstOrDefault(f => f.Id == fid) is { } faction
                                    ? faction.Kind is { } kind ? WorldGenerator.Factions.FactionRules.KindName(kind) : faction.Form.Name
                                    : null,
                                Persons = h.Persons.Select(p => new
                                {
                                    p.Name,
                                    p.Age,
                                    Sex = p.Sex.Name,
                                    Role = p.Role.Name,
                                    Race = p.Race.Name,
                                    Vocation = p.Vocation?.Name,
                                    Looks = p.Looks is null ? null : DescribeLooks(p.Looks),
                                    Abilities = p.Stats is null ? null : DescribeAbilities(p.Stats),
                                    Facets = p.Stats is null ? null : DescribeFacets(p.Stats),
                                    Convictions = p.Stats is null ? null : DescribeConvictions(p.Stats),
                                }),
                            }),
                        },
                };
            }
        }
    }
}
