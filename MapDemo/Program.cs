using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using MapDemo;
using model;
using WorldGenerator;
using WorldGenerator.Rendering;

// The map demo: a small map viewer on top of the generator. The browser pans and zooms a tiled
// map; the backend holds one foundation, generates kingdoms on demand and serves tiles and the
// kingdom, county and hamlet behind a point. Changing the seed replaces the foundation, which
// discards all derived data.

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

// The two files of docs/ that are written from the code: `dotnet run --project MapDemo -- --export-parameters <path>`.
if (args is ["--export-parameters", var parametersPath])
{
    ParameterSet.Default.Save(parametersPath);
    Console.WriteLine($"Wrote the default Parameter Set to {parametersPath}");
    return;
}
if (args is ["--export-schema", var schemaPath])
{
    ParameterSetSchema.Save(schemaPath);
    Console.WriteLine($"Wrote the schema of the Parameter Set to {schemaPath}");
    return;
}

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

// The legends: every elevation and biome with the colour the renderer draws it in, and the bands of every field layer.
app.MapGet("/api/legend", () => Results.Json(new
{
    Elevations = Elevation.All.Select(e => new { e.Name, Colour = WorldHost.Hex(MapRenderer.ElevationColour(e)) }),
    Biomes = Biome.All.Select(b => new { b.Name, Colour = WorldHost.Hex(BiomeColour(b)) }),
    Fields = WorldHost.FieldLayers.Select(f => new
    {
        f.Layer,
        f.Name,
        f.Unit,
        Bands = MapRenderer.FieldBands(f.Kind).Select(b => new { b.From, b.To, Colour = WorldHost.Hex(b.Colour) }),
    }),
}, WorldHost.Json));

// The kingdom, county and hamlet at a point. Looking takes the kingdom to Detailed; with final=true to Elevated.
app.MapGet("/api/inspect", (double x, double y, bool? final, WorldHost host) =>
    double.IsFinite(x + y)
        ? Results.Json(host.Inspect(new WorldPoint(x, y), final ?? false), WorldHost.Json)
        : Results.BadRequest());

app.Run();

static Rgb BiomeColour(Biome biome)
{
    var (r, g, b) = WorldGenerator.Biomes.BiomeRules.Colour(biome);
    return new Rgb(r, g, b);
}

namespace MapDemo
{
    /// <summary>Holds the one foundation of the demo and its generated world. The world is not thread-safe, so every use is serialised.</summary>
    public sealed class WorldHost
    {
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

        public static string Hex(Rgb colour) => $"#{colour.R:x2}{colour.G:x2}{colour.B:x2}";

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
                };
            }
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
                if (_tiles.Count > 4000) _tiles.Clear();
                _tiles[key] = png;
                return png;
            }
        }

        /// <summary>
        /// The kingdom, the county and the hamlet at a point, read off the domain model. The kingdom
        /// is taken to Detailed, or to Elevated when the final form is asked for.
        /// </summary>
        public object Inspect(WorldPoint point, bool final)
        {
            lock (_gate)
            {
                var id = _world.KingdomAt(point);
                var stage = _world.StageOf(id);
                var wanted = final ? KingdomStage.Elevated : KingdomStage.Detailed;
                var kingdom = _world.Advance(id, stage > wanted ? stage : wanted);

                var cell = _world.Cells.CellAt(point);
                var county = kingdom.Counties.First(c => c.Id.Coord == cell.County);
                var hamlet = county.Hamlets.First(h => h.Id.Coord == cell.Hamlet);
                var climate = hamlet.Climate;
                double? height = kingdom.HeightMap is { } map && !hamlet.IsOcean ? Math.Round(map.Sample(point)) : null;

                return new
                {
                    Point = new { point.X, point.Y },
                    Kingdom = new
                    {
                        Id = kingdom.Id.ToString(),
                        Stage = kingdom.Stage.ToString(),
                        kingdom.HasSeaAccess,
                        Counties = kingdom.Counties.Count,
                        LandCounties = kingdom.LandCounties.Count(),
                        Hamlets = kingdom.Hamlets.Count(),
                        Lakes = kingdom.Lakes.Count,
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
                };
            }
        }
    }
}
