using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Icons;
using MapDemo;
using model;
using Portraits;
using WorldGenerator;
using WorldGenerator.Rendering;

// The map demo: a small map viewer on top of the generator. The browser pans and zooms a tiled
// map; the backend holds one foundation, generates kingdoms on demand and serves tiles and the
// kingdom, county and hamlet behind a point. Changing the seed replaces the foundation, which
// discards all derived data.

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<WorldHost>();
// The pictures of the persons: the address of ComfyUI is COMFYUI_URL, from the environment, the command line or
// the app settings. The store is the one the Portraits command fills.
builder.Services.AddSingleton(new PictureStore(
    new ComfyClient(builder.Configuration[ComfyClient.AddressVariable] ?? ComfyClient.DefaultAddress),
    builder.Configuration[PictureStore.FolderVariable] ?? PictureStore.DefaultFolder()));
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
    (int version, int z, int x, int y, string? mode, string? layers, string? race, string? belief, WorldHost host, HttpResponse response) =>
    {
        if (z < 0 || z > WorldHost.MaxZoom) return Results.NotFound();
        if (version != host.Version) return Results.NotFound();
        if (!Enum.TryParse<MapMode>(mode ?? "Map", ignoreCase: true, out var mapMode)) return Results.BadRequest();
        var png = host.Tile(z, x, y, mapMode, WorldHost.ParseLayers(layers, race, belief));
        response.Headers.CacheControl = "public, max-age=3600";
        return Results.Bytes(png, "image/png");
    });

// The legends: every elevation and biome with the color the renderer draws it in, the bands of every field layer,
// and the convictions.
app.MapGet("/api/legend", () => Results.Json(new
{
    Elevations = Elevation.All.Select(e => new { e.Id, e.Name, Color = WorldHost.Hex(MapRenderer.ElevationColor(e)) }),
    Biomes = Biome.All.Select(b => new { b.Id, b.Name, Color = WorldHost.Hex(BiomeColor(b)), AtlasColor = WorldHost.Hex(AtlasColor(b)) }),
    Fields = WorldHost.FieldLayers.Select(f => new
    {
        f.Layer,
        f.Name,
        f.Unit,
        Bands = MapRenderer.FieldBands(f.Kind).Select(b => new { b.From, b.To, Color = WorldHost.Hex(b.Color) }),
    }),
    Prospects = ProspectClass.All.Reverse().Select(c => new { c.Name, Color = WorldHost.Hex(MapRenderer.ProspectColor(c)) }),
    Wonder = WorldHost.Hex(MapRenderer.WonderColor),
    Travel = TravelLink.All.Select(t => new { t.Name, Color = WorldHost.Hex(MapRenderer.TravelColor(t)) }),
    // The population layer: how many persons a dot stands for, and the color of the dots of every race.
    Population = new
    {
        MapRenderer.PersonsPerDot,
        Races = Race.All.Select(r => new { r.Id, r.Name, Color = WorldHost.Hex(MapRenderer.RaceColor(r)) }),
    },
    // Not a legend of the map: what the convictions of a person stand for, in the order they are sent in.
    Convictions = Conviction.All.Select(c => new { c.Id, c.Name, c.Description }),
}, WorldHost.Json));

// The icon set: the icon of every race, biome, resource, ability and facet, with the color the gallery tints it in,
// and the glyphs in the order of the set, each with its group and named by the title of its file.
app.MapGet("/api/icons", () => Results.Json(new
{
    Races = Race.All.Select(r => new { r.Id, r.Name, Color = r.FavouriteColors.FirstOrDefault()?.Hex, Svg = IconSet.Svg(r) }),
    Biomes = Biome.All.Select(b => new { b.Id, b.Name, Color = WorldHost.Hex(BiomeColor(b)), Svg = IconSet.Svg(b) }),
    Resources = Resource.All.Select(r => new { r.Id, r.Name, Group = r.Group.Name, Svg = IconSet.Svg(r) }),
    Abilities = Ability.All.Select(a => new { a.Id, a.Name, Group = a.Group.Name, a.Description, Svg = IconSet.Svg(a) }),
    Facets = Facet.All.Select(f => new { f.Id, f.Name, f.LowEnd, f.HighEnd, f.Description, Svg = IconSet.Svg(f) }),
    Glyphs = IconSet.GlyphFiles.Select(g => (g.Group, g.Id, Svg: IconSet.Glyph(g.Group, g.Id))).Select(g => new
    {
        g.Id,
        g.Group,
        Name = System.Net.WebUtility.HtmlDecode(Regex.Match(g.Svg, "<title>(.*?)</title>").Groups[1].Value),
        g.Svg,
    }),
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

// The biome and the listed resources of every hamlet with a cell site in a rectangle of the world, for the icons
// of the map. With final=true the kingdoms are taken to Elevated, as the tiles of the final biomes do.
app.MapGet("/api/hamlets", (double left, double top, double width, double height, bool? final, WorldHost host) =>
{
    if (!(width > 0 && height > 0) || !double.IsFinite(left + top + width + height)) return Results.BadRequest();
    return host.HamletIcons(left, top, width, height, final ?? false) is { } hamlets
        ? Results.Json(hamlets, WorldHost.Json)
        : Results.BadRequest();
});

// A person for its own page, by its kingdom, its household and its slot in the household.
app.MapGet("/api/person", (int i, int j, int household, int slot, WorldHost host) =>
    host.DescribePerson(i, j, household, slot) is { } person ? Results.Json(person, WorldHost.Json) : Results.NotFound());

// A picture of a person: the stored one, or a new one from ComfyUI, which takes some seconds. With again=true it is
// made even when it is stored. Without ComfyUI a picture that is not stored cannot be had: the answer says why.
app.MapGet("/api/person/picture/{kind}", async (string kind, int i, int j, int household, int slot, bool? again,
    WorldHost host, PictureStore store, HttpResponse response, CancellationToken stop) =>
{
    PictureKind? wanted = kind switch { "portrait" => PictureKind.Portrait, "fullbody" => PictureKind.FullBody, _ => null };
    if (wanted is null || host.FindPerson(i, j, household, slot) is not { } found) return Results.NotFound();
    try
    {
        var picture = await store.GetAsync(found.Foundation, found.Person, wanted.Value, again ?? false, stop: stop);
        // The address of a picture does not change when the picture is made again.
        response.Headers.CacheControl = "no-store";
        return Results.Bytes(await File.ReadAllBytesAsync(picture.File, stop), "image/png");
    }
    catch (Exception e) when (e is PictureUnavailableException or InvalidOperationException or TimeoutException or HttpRequestException)
    {
        return Results.Json(new { error = e.Message }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

// The picture of the coat of arms of a kingdom: the stored one at once. With make=true a picture that is not stored
// is made by ComfyUI, and with again=true it is made even when it is stored. Without make a kingdom whose coat has no
// stored picture answers 404, so that looking at the map asks nothing of ComfyUI.
app.MapGet("/api/kingdom/picture/coat", async (int i, int j, bool? make, bool? again,
    WorldHost host, PictureStore store, HttpResponse response, CancellationToken stop) =>
{
    if (host.FindArms(i, j) is not { } found) return Results.NotFound();
    try
    {
        var picture = await store.CoatAsync(found.Foundation, new KingdomId(i, j), found.Name, found.Arms,
            again ?? false, make: (make ?? false) || (again ?? false), stop: stop);
        if (picture is null) return Results.NotFound();
        response.Headers.CacheControl = "no-store";
        return Results.Bytes(await File.ReadAllBytesAsync(picture.File, stop), "image/png");
    }
    catch (Exception e) when (e is PictureUnavailableException or InvalidOperationException or TimeoutException or HttpRequestException)
    {
        return Results.Json(new { error = e.Message }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

app.Run();

static Rgb BiomeColor(Biome biome)
{
    var (r, g, b) = WorldGenerator.Biomes.BiomeRules.Color(biome);
    return new Rgb(r, g, b);
}

static Rgb AtlasColor(Biome biome)
{
    var (r, g, b) = WorldGenerator.Biomes.BiomeRules.AtlasColor(biome);
    return new Rgb(r, g, b);
}

namespace MapDemo
{
    /// <summary>
    /// The label of a Prospect on show: where it is placed, the name of a settlement on it and what it is for.
    /// The wonder of a kingdom has a label too: the name of its type.
    /// </summary>
    /// <param name="Kind">Capital, City, Town, Village or Wonder. The capital is the seat of the ruling faction, whatever its Prospect is for.</param>
    public sealed record PlaceLabel(double X, double Y, string Name, string Kind);

    /// <summary>The names on show: of the Prospects and the wonders, and of the kingdoms along their curves.</summary>
    public sealed record PlaceLabels(IReadOnlyList<PlaceLabel> Places, IReadOnlyList<KingdomLabel> Kingdoms);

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
                    ImageStyle = f.ImageStyle.Name,
                    ImageBackground = f.ImageBackground.Name,
                    TileSize,
                    MaxZoom,
                    BaseMetresPerPixel,
                    KingdomSizeM = _world.Cells.KingdomSize,
                    HamletSizeM = _world.Cells.HamletSize,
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

        /// <param name="race">The id of the one race the population layer shows; null or unknown for every race.</param>
        /// <param name="belief">The key of the one belief the belief layer shows; null or no key for the largest belief of every kingdom.</param>
        public static MapLayers ParseLayers(string? layers, string? race = null, string? belief = null)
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
                Population = set.Contains("population"),
                // Only where it is drawn and names a race, so the tiles of the other layers are cached once.
                PopulationRace = set.Contains("population") ? Race.All.FirstOrDefault(r => r.Id == race)?.Id : null,
                Beliefs = set.Contains("beliefs"),
                // Written anew from what was read, so one belief has one tile address.
                Belief = set.Contains("beliefs") && MapRenderer.ParseBeliefKey(belief) is { } shown ? MapRenderer.BeliefKey(shown) : null,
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

        /// <summary>A facet this far from the middle is also named by the word of its end.</summary>
        private const int MarkedFacet = 25;

        /// <summary>
        /// One facet of a person, 0 to 100, for its icon. A facet that stands far from the middle also has
        /// the word of its end.
        /// </summary>
        /// <summary>The skills a person holds, by group in the order of the groups, each with its rank.</summary>
        private static object SkillsByGroup(Person p) =>
            SkillGroup.All
                .Select(g => new
                {
                    g.Name,
                    Skills = p.Skills.Where(r => r.Skill.Group == g)
                        .Select(r => new { r.Skill.Name, r.Skill.Description, Ability = r.Skill.Ability.Name, r.Skill.Locked, r.Rank })
                        .ToList(),
                })
                .Where(g => g.Skills.Count > 0)
                .ToList();

        /// <summary>The needs a person has, each with its three numbers, and its stress.</summary>
        private static object DescribeNeeds(PersonNeeds needs) => new
        {
            Stress = Math.Round(needs.Stress),
            MostPressing = needs.MostPressing?.Name,
            List = Need.All.Where(needs.Has).Select(n => new
            {
                n.Name, n.Description, Weight = needs.WeightOf(n), Satisfaction = needs.SatisfactionOf(n), Urgency = Math.Round(needs.UrgencyOf(n)),
            }),
        };

        /// <summary>
        /// The needs of a settlement: the mean stress of its grown persons, and how many of them have
        /// each need as their most pressing one, the most first.
        /// </summary>
        private object? DescribeNeeds(Kingdom kingdom, Settlement settlement, IReadOnlyList<Household> households)
        {
            var place = _world.NeedRules.PlaceOf(kingdom, settlement);
            var grown = households.SelectMany(h => h.Persons.Where(p => p.HumanAge >= Need.GrownAge).Select(p => (Person: p, Needs: _world.NeedRules.NeedsOf(place, h, p)))).ToList();
            return grown.Count == 0 ? null : new
            {
                Stress = Math.Round(WorldGenerator.People.NeedRules.StressOf(grown)),
                MostPressing = grown.Where(x => x.Needs.MostPressing is not null).GroupBy(x => x.Needs.MostPressing!).OrderByDescending(g => g.Count()).ThenBy(g => g.Key.Index)
                    .Select(g => new { g.Key.Name, g.Key.Description, Persons = g.Count() }),
            };
        }

        private static object DescribeFacet(Stats stats, Facet facet)
        {
            var value = stats.Of(facet);
            return new
            {
                Value = value,
                End = Math.Abs(value - Facet.Middle) < MarkedFacet ? null : value < Facet.Middle ? facet.LowEnd : facet.HighEnd,
            };
        }

        /// <summary>
        /// The looks of a person, for the icons of its line: what a portrait is to show of its skin, its
        /// eyes, its hair, its outfit with the two colors, and its accessories.
        /// </summary>
        private static object DescribeLooks(Looks looks)
        {
            var main = looks.Outfit is null ? null : looks.Outfit.MainColor ?? looks.OutfitMainColor;
            var accent = looks.Outfit is null ? null : looks.Outfit.AccentColor ?? looks.OutfitAccentColor;
            var hair = new[] { looks.HairColor?.Description, looks.Hairstyle?.Name.ToLowerInvariant() };
            return new
            {
                Skin = looks.SkinColor?.Description,
                Eyes = looks.EyeColor?.Description,
                Hair = hair.Any(h => !string.IsNullOrWhiteSpace(h)) ? string.Join("; ", hair.Where(h => !string.IsNullOrWhiteSpace(h))) : null,
                Outfit = looks.Outfit is { } outfit
                    ? new
                    {
                        Text = $"{outfit.Name.ToLowerInvariant()} in {main?.Name.ToLowerInvariant() ?? "undyed"} and {accent?.Name.ToLowerInvariant() ?? "undyed"}"
                            + (looks.OutfitFabric is { } fabric ? $", of {fabric.Word}" : ""),
                        Main = main?.Hex,
                        Accent = accent?.Hex,
                    }
                    : null,
                Accessories = looks.Accessories.Select(a => a.Name.ToLowerInvariant()),
            };
        }

        /// <summary>
        /// The names of the Prospects on show whose spot lies in a rectangle of the world, for the
        /// labels of the map, and the name of every kingdom with land in or near it, along the curve
        /// of its land. It takes the kingdoms in the rectangle to Planned, as the Prospects layer of
        /// the tiles does. Null when the rectangle holds too many kingdoms: the labels are not for
        /// the widest view.
        /// </summary>
        public PlaceLabels? PlaceLabels(double left, double top, double width, double height)
        {
            lock (_gate)
            {
                if (KingdomsIn(left, top, width, height, 240) is not { } kingdoms) return null;

                var labels = new List<PlaceLabel>();
                var realms = new List<KingdomLabel>();
                foreach (var coord in kingdoms.OrderBy(k => k.Key))
                {
                    var kingdom = _world.Advance(new KingdomId(coord), KingdomStage.Planned);
                    if (kingdom.Name is { } realm)
                    {
                        var land = kingdom.Hamlets.Where(h => !h.IsOcean).SelectMany(h => h.Cells)
                            .Select(c => _world.Cells.Hamlets.Site(c.Coord)).ToList();
                        if (KingdomLabels.Fit(coord.I, coord.J, realm, land) is { } curve) realms.Add(curve);
                    }
                    var capital = kingdom.Seat;
                    foreach (var prospect in kingdom.Prospects)
                    {
                        if (!prospect.OnShow || prospect.Name is null) continue;
                        var spot = prospect.Spot;
                        if (spot.X < left || spot.X > left + width || spot.Y < top || spot.Y > top + height) continue;
                        var isCapital = ReferenceEquals(prospect, capital);
                        labels.Add(new PlaceLabel(spot.X, spot.Y, prospect.Name, isCapital ? "Capital" : prospect.For.Name));
                    }
                    if (kingdom.Wonder is { } wonder
                        && wonder.Spot.X >= left && wonder.Spot.X <= left + width && wonder.Spot.Y >= top && wonder.Spot.Y <= top + height)
                        labels.Add(new PlaceLabel(wonder.Spot.X, wonder.Spot.Y, wonder.Type.Name, "Wonder"));
                }
                Relieve();
                return new PlaceLabels(labels, realms);
            }
        }

        /// <summary>
        /// The kingdoms with land or sea in a rectangle of the world: kingdom borders follow the hamlets, so
        /// they are sampled. Null when the rectangle holds more than <paramref name="most"/>. Called inside the gate.
        /// </summary>
        private HashSet<GridCoord>? KingdomsIn(double left, double top, double width, double height, int most)
        {
            var cells = _world.Cells;
            var step = cells.KingdomSize / 8;
            if ((width / step + 3) * (height / step + 3) > 40_000) return null;
            var kingdoms = new HashSet<GridCoord>();
            for (var y = top - step; y <= top + height + step; y += step)
                for (var x = left - step; x <= left + width + step; x += step)
                    kingdoms.Add(cells.CellAt(new WorldPoint(x, y)).Kingdom);
            return kingdoms.Count > most ? null : kingdoms;
        }

        /// <summary>
        /// What the icons of the map show of every hamlet with a cell site in a rectangle of the world: its
        /// biome, its listed resources, the largest amount first, and the sites of its cells in the
        /// rectangle. The map shows the icons of a hamlet once, on one of these sites: a hamlet of several
        /// merged cells has several, so a view that is zoomed in on a wide hamlet has a site in it to show
        /// them on. An ocean hamlet has no biome. It is
        /// the form the tiles draw: the estimated one, or the final one when it is asked for, which takes
        /// the kingdoms in the rectangle to Elevated. Null when the rectangle holds too many kingdoms: the
        /// icons are for a view that is zoomed in.
        /// </summary>
        public object? HamletIcons(double left, double top, double width, double height, bool final)
        {
            lock (_gate)
            {
                if (KingdomsIn(left, top, width, height, 120) is not { } kingdoms) return null;

                var hamlets = new List<object>();
                foreach (var coord in kingdoms.OrderBy(k => k.Key))
                {
                    var kingdom = _world.Advance(new KingdomId(coord), final ? KingdomStage.Elevated : KingdomStage.Detailed);
                    foreach (var hamlet in kingdom.Hamlets)
                    {
                        var sites = hamlet.Cells
                            .Select(c => _world.Cells.Hamlets.Site(c.Coord))
                            .Where(s => s.X >= left && s.X <= left + width && s.Y >= top && s.Y <= top + height)
                            .Select(s => new[] { Math.Round(s.X), Math.Round(s.Y) })
                            .ToList();
                        if (sites.Count == 0) continue;
                        var form = final ? hamlet.Form : hamlet.Estimated;
                        hamlets.Add(new
                        {
                            Sites = sites,
                            Biome = form.Biome?.Id,
                            Final = ReferenceEquals(form, hamlet.Final),
                            Resources = form.Resources.Listed
                                .OrderByDescending(r => r.Amount.Amount)
                                .Select(r => new
                                {
                                    r.Resource.Id,
                                    Amount = Math.Round(r.Amount.Amount, 2),
                                    r.Amount.Variant,
                                    Deposit = r.Amount.Origin == ResourceOrigin.Deposit,
                                })
                                .ToList(),
                        });
                    }
                }
                Relieve();
                return hamlets;
            }
        }

        /// <summary>
        /// The kingdom, the county and the hamlet at a point, read off the domain model. The kingdom
        /// is taken to Detailed, to Elevated when the final form is asked for, to Planned when its
        /// Prospects and factions are, to Settled when its settlements are, or to Peopled when
        /// its households and persons are.
        /// </summary>
        /// <summary>
        /// The coat of arms of a kingdom, with its name and the foundation of its world. Looking takes
        /// the kingdom to Planned. Null in a kingdom without a coat.
        /// </summary>
        public (Foundation Foundation, string Name, CoatOfArms Arms)? FindArms(int i, int j)
        {
            lock (_gate)
            {
                var kingdom = _world.Advance(new KingdomId(i, j), KingdomStage.Planned);
                Relieve();
                return kingdom.Arms is { } arms ? (_world.Foundation, kingdom.Name ?? "", arms) : null;
            }
        }

        /// <summary>
        /// A person by its identity, with the foundation of its world. Looking takes its kingdom to
        /// Peopled. Null when the kingdom has no such household or the household no such person.
        /// </summary>
        public (Foundation Foundation, Person Person)? FindPerson(int i, int j, int household, int slot)
        {
            lock (_gate)
            {
                var kingdom = _world.Advance(new KingdomId(i, j), KingdomStage.Peopled);
                var person = household < 0 || slot < 0 ? null : kingdom.Households.ElementAtOrDefault(household)?.Persons.ElementAtOrDefault(slot);
                Relieve();
                return person is null ? null : (_world.Foundation, person);
            }
        }

        /// <summary>
        /// A person for its own page: who it is, its household and the others in it, its looks in the words a
        /// picture is drawn from, its stats, and the two texts of its pictures. Null when there is no such person.
        /// </summary>
        public object? DescribePerson(int i, int j, int household, int slot)
        {
            lock (_gate)
            {
                var kingdom = _world.Advance(new KingdomId(i, j), KingdomStage.Peopled);
                var home = household < 0 ? null : kingdom.Households.ElementAtOrDefault(household);
                var p = slot < 0 ? null : home?.Persons.ElementAtOrDefault(slot);
                if (home is null || p is null) return null;

                var beliefs = _world.BeliefsIn(kingdom.Id);
                object? BeliefRef(BeliefId? held) =>
                    held is { } known && beliefs.Beliefs.FirstOrDefault(b => b.Belief.Id == known) is { } own
                        ? new { own.Belief.Name, Color = own.Belief.Color.Hex }
                        : null;
                object? Kin(PersonId? id) =>
                    id is { } known && home.Persons.FirstOrDefault(q => q.Id == known) is { } kin ? new { kin.Slot, kin.Name } : null;
                var settlement = kingdom.Settlements.FirstOrDefault(t => t.Id == home.Settlement);
                var faction = home.Faction is { } fid ? kingdom.Factions.FirstOrDefault(f => f.Id == fid) : null;
                var looks = p.Looks;
                var main = looks?.Outfit is null ? null : looks.Outfit.MainColor ?? looks.OutfitMainColor;
                var accent = looks?.Outfit is null ? null : looks.Outfit.AccentColor ?? looks.OutfitAccentColor;
                var foundation = _world.Foundation;
                var seed = foundation.Seed.Text;
                Relieve();
                return new
                {
                    Seed = seed,
                    Id = p.Id.ToString(),
                    Kingdom = new { kingdom.Id.Coord.I, kingdom.Id.Coord.J, kingdom.Name },
                    Settlement = settlement is null ? null : new { settlement.Name, Kind = settlement.Kind.Name, settlement.Capital },
                    Household = new
                    {
                        home.Slot,
                        home.Surname,
                        Race = home.Race.Name,
                        Wealth = new { home.Wealth.Name, home.Wealth.Description, Fortune = Fortunes.Of(home) },
                        Faction = faction is null ? null : faction.Kind is { } kind ? WorldGenerator.Factions.FactionRules.KindName(kind) : faction.Form.Name,
                        Belief = BeliefRef(home.Belief),
                        Persons = home.Persons.Select(q => new { q.Slot, q.Name, q.Age, Role = q.Role.Name }),
                    },
                    p.Slot,
                    p.Name,
                    p.Age,
                    // The age in human years: the life stage and the pictures follow it.
                    p.HumanAge,
                    Sex = p.Sex.Name,
                    Role = new { p.Role.Name, p.Role.Description },
                    Race = new { p.Race.Id, p.Race.Name, p.Race.Description, p.Race.Human, p.Race.GrownAge, p.Race.Lifespan },
                    LifeStage = new { LifeStage.Of(p.HumanAge).Name, LifeStage.Of(p.HumanAge).Description },
                    Vocation = p.Vocation is { } vocation ? new { vocation.Name, vocation.Description, Sector = vocation.Sector.Name } : null,
                    Belief = BeliefRef(p.Belief),
                    Spouse = Kin(p.Spouse),
                    Father = Kin(p.Father),
                    Mother = Kin(p.Mother),
                    Looks = looks is null ? null : new
                    {
                        Skin = looks.SkinColor?.Description,
                        Eyes = looks.EyeColor?.Description,
                        HairColor = looks.HairColor?.Description,
                        Hairstyle = looks.Hairstyle is { } hairstyle ? new { hairstyle.Name, hairstyle.Description } : null,
                        Outfit = looks.Outfit is { } outfit
                            ? new { outfit.Name, Description = looks.OutfitDescription, Main = main is null ? null : new { main.Name, main.Hex }, Accent = accent is null ? null : new { accent.Name, accent.Hex },
                                Fabric = looks.OutfitFabric is { } fabric ? new { fabric.Name, fabric.Description } : null }
                            : null,
                        Accessories = looks.Accessories.Select(a => new { a.Name, Kind = a.Kind.Name, a.Description }),
                    },
                    p.Stats?.HeightCm,
                    p.Stats?.WeightKg,
                    Abilities = p.Stats is { } abilities ? Ability.All.Select(a => new { a.Name, a.Description, Value = abilities.Of(a) }) : null,
                    Facets = p.Stats is { } facets ? Facet.All.Select(f => new { f.Name, f.LowEnd, f.HighEnd, f.Description, Value = facets.Of(f) }) : null,
                    Convictions = p.Stats is { } convictions ? Conviction.All.Select(c => new { c.Name, c.Description, Value = convictions.Of(c) }) : null,
                    // The grade in the vocation and the skills the person holds, by group (society-generation.md section 12).
                    Grade = p.Grade?.Name,
                    Skills = SkillsByGroup(p),
                    // The needs of the person at the start of play: calculated here, and held by nothing (society-generation.md section 13).
                    Needs = settlement is null ? null : DescribeNeeds(_world.NeedRules.NeedsOf(_world.NeedRules.PlaceOf(kingdom, settlement), home, p)),
                    Texts = new { Portrait = Portraits.PicturePrompt.Portrait(p, foundation), FullBody = Portraits.PicturePrompt.FullBody(p, foundation) },
                };
            }
        }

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

                // The beliefs need no stage: they are shown for every kingdom, with what its stage adds.
                var beliefs = _world.BeliefsIn(id);
                object? BeliefRef(BeliefId? held) =>
                    held is { } known && beliefs.Beliefs.FirstOrDefault(b => b.Belief.Id == known) is { } own
                        ? new { Key = MapRenderer.BeliefKey(known), own.Belief.Name, Color = own.Belief.Color.Hex }
                        : null;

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
                        // Which of the stages it is, counted from 1, and how many there are.
                        StageNumber = (int)kingdom.Stage + 1,
                        Stages = Enum.GetValues<KingdomStage>().Length,
                        kingdom.HasSeaAccess,
                        Counties = kingdom.Counties.Count,
                        LandCounties = kingdom.LandCounties.Count(),
                        Hamlets = kingdom.Hamlets.Count(),
                        Lakes = kingdom.Lakes.Count,
                        Persons = kingdom.Population?.Total,
                        Capital = capital?.Name,
                        Wonder = kingdom.Wonder?.Type.Name,
                        // The coat of arms: its words, its colors in the order field, second half, band, figure, and where each part came from.
                        Arms = kingdom.Arms is { } arms ? new
                        {
                            kingdom.Id.Coord.I,
                            kingdom.Id.Coord.J,
                            arms.Blazon,
                            Colors = new[] { arms.Field, arms.SecondField, arms.OrdinaryColor, arms.ChargeColor }.OfType<Color>().Distinct().Select(c => new { c.Name, c.Hex }),
                            Figure = arms.Charge is { } charge ? $"{charge.Word}: {arms.ChargeSource!.Description}" : null,
                            Band = arms.Ordinary is { } band ? $"{band.Name.ToLowerInvariant()}: {arms.OrdinarySource?.Description ?? "Nothing of the kingdom gave it."}" : null,
                            Text = Portraits.CoatPrompt.Coat(arms, _world.Foundation),
                        } : null,
                        Unbound = Math.Round(beliefs.Unbound, 3),
                        Beliefs = beliefs.Beliefs.Select(b => new
                        {
                            Key = MapRenderer.BeliefKey(b.Belief.Id),
                            b.Belief.Name,
                            b.Belief.ShortName,
                            Share = Math.Round(b.Share, 3),
                            Color = b.Belief.Color.Hex,
                            Aspect = new { b.Belief.Aspect.Id, b.Belief.Aspect.Name, b.Belief.Aspect.Description, b.Belief.Aspect.Lore, Group = b.Belief.Aspect.Group.Name },
                            Bent = new { b.Belief.Bent.Id, b.Belief.Bent.Name, b.Belief.Bent.Description },
                            b.Belief.Epithet,
                            b.Belief.Faithful,
                            b.Belief.Head,
                            b.Belief.Byname,
                            b.Belief.Founder,
                            FoundingRace = new { b.Belief.FoundingRace.Id, b.Belief.FoundingRace.Name },
                            b.Belief.HolyPlace,
                            Origin = b.Belief.Origin.ToString(),
                            BeganHere = b.Belief.Origin == id,
                            Reach = Math.Round(b.Belief.Reach, 1),
                            // Where its holy place stands, once the kingdom it began in is planned and is this one.
                            HolyPlaceAt = kingdom.HolyPlaces.FirstOrDefault(p => p.Belief == b.Belief.Id) is { } place
                                ? place.AtWonder ? "at the wonder of the kingdom"
                                    : "in " + (kingdom.Prospects.FirstOrDefault(p => p.Hamlet == place.Hamlet)?.Name ?? place.Hamlet.ToString())
                                : null,
                        }),
                        Races = kingdom.Population?.Races
                            .Where(r => r.Standing != RaceStanding.Absent)
                            .OrderByDescending(r => r.Persons)
                            .Select(r => new { r.Race.Id, r.Race.Name, r.Persons, Minority = r.Standing == RaceStanding.Minority }),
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
                                Routes = kingdom.Routes.Count,
                                Households = kingdom.Stage >= KingdomStage.Housed ? kingdom.Households.Count : (int?)null,
                            }
                            : null,
                        Factions = planned
                            ? kingdom.Factions.Select(f => new
                            {
                                Role = new { f.Role.Id, f.Role.Name, f.Role.Description },
                                Form = f.Form.Name,
                                Type = new { f.Type.Id, f.Type.Name, f.Type.Description },
                                Kind = f.Kind is { } kind ? WorldGenerator.Factions.FactionRules.KindName(kind) : null,
                                LeadRace = new { f.LeadRace.Id, f.LeadRace.Name },
                                Seat = f.Seat is { } seat ? kingdom.Prospects.FirstOrDefault(p => p.Hamlet == seat)?.Name : null,
                                Ground = f.Ground is { } ground ? new { ground.Id, ground.Name, ground.Description } : null,
                                Grip = Math.Round(f.Grip, 2),
                                Belief = BeliefRef(f.Belief),
                                MainColor = f.MainColor?.Hex,
                                SecondaryColor = f.SecondaryColor?.Hex,
                            })
                            : null,
                    },
                    County = new
                    {
                        Id = county.Id.ToString(),
                        Elevation = county.Elevation is { } elevation ? new { elevation.Id, elevation.Name } : null,
                        Bedrock = county.Bedrock?.Name,
                        Hamlets = county.Hamlets.Count,
                    },
                    Hamlet = new
                    {
                        Id = hamlet.Id.ToString(),
                        hamlet.IsOcean,
                        hamlet.IsCoastal,
                        hamlet.IsFinal,
                        Biome = hamlet.Biome is { } biome ? new { biome.Id, biome.Name } : null,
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
                                r.Resource.Id,
                                r.Resource.Name,
                                r.Amount.Variant,
                                Amount = Math.Round(r.Amount.Amount, 2),
                                Deposit = r.Amount.Origin == ResourceOrigin.Deposit,
                            }),
                        Flora = hamlet.Flora.Select(f => f.Name),
                        Fauna = hamlet.Fauna.Select(f => f.Name),
                    },
                    // The wonder of the kingdom, wherever in the kingdom the point lies.
                    Wonder = kingdom.Wonder is { } wonder
                        ? new
                        {
                            wonder.Type.Name,
                            // Whether it stands in the hamlet at the point, and where it stands.
                            Here = wonder.Hamlet == hamlet.Id,
                            Hamlet = wonder.Hamlet.ToString(),
                            County = wonder.County.ToString(),
                            InCounty = wonder.County == county.Id,
                            wonder.Type.Placement,
                            Kind = wonder.Type.Kind.Name,
                            Rarity = wonder.Type.Rarity.Name,
                            wonder.Type.Description,
                            wonder.Type.Lore,
                            Variants = wonder.Variants.Select(v => new { v.Name, v.Option }),
                            wonder.Type.Influence,
                            wonder.RaisesWealth,
                            Resource = wonder.Resource is { } given
                                ? new { given.Resource.Id, given.Resource.Name, given.Variant, given.Amount }
                                : null,
                            Abilities = wonder.Type.Abilities.Select(a => new { a.Key.Id, a.Key.Name, Change = a.Value }),
                            Race = wonder.Race is { } favoured ? new { favoured.Id, favoured.Name } : null,
                            wonder.Type.Quest,
                        }
                        : null,
                    Prospect = prospect is null
                        ? null
                        : new
                        {
                            prospect.Name,
                            For = ReferenceEquals(prospect, capital) ? "Capital" : prospect.For.Name,
                            Class = prospect.Class.Name,
                            ClassValue = prospect.Class.Value,
                            Score = Math.Round(prospect.Score),
                            prospect.OnShow,
                            Races = prospect.Races.Select(r => new { r.Id, r.Name }),
                        },
                    Settlement = settlement is null
                        ? null
                        : new
                        {
                            settlement.Name,
                            Kind = settlement.Capital ? "Capital" : settlement.Kind.Name,
                            settlement.Rank,
                            settlement.Persons,
                            Races = settlement.Races.Where(r => r.Persons > 0).Select(r => new { r.Race.Id, r.Race.Name, r.Persons }),
                            // From the Peopled stage on: the persons of the settlement by vocation, the most first, and
                            // those without one (a child, or a person no vocation fits).
                            Vocations = households?
                                .SelectMany(h => h.Persons)
                                .Where(p => p.Vocation is not null)
                                .GroupBy(p => p.Vocation!)
                                .OrderByDescending(g => g.Count()).ThenBy(g => g.Key.Index)
                                .Select(g => new { g.Key.Id, g.Key.Name, g.Key.Description, Sector = g.Key.Sector.Name, Persons = g.Count() }),
                            NoVocation = households?.Sum(h => h.Persons.Count(p => p.Vocation is null)),
                            // From the Peopled stage on: the stress of the settlement and what its grown persons need most.
                            Needs = households is null ? null : DescribeNeeds(kingdom, settlement, households),
                            // From the Housed stage on: the temples and the shrines of a city or a town.
                            Temples = kingdom.Stage >= KingdomStage.Housed
                                ? settlement.Temples.Select(t => new { t.Name, Kind = t.Kind.Name, t.Households, t.HolyPlace, Belief = BeliefRef(t.Belief) })
                                : null,
                        },
                    // The households of the settlement, the first ones only: a city holds hundreds.
                    Households = households is null
                        ? null
                        : new
                        {
                            households.Count,
                            Shown = households.Take(MaxHouseholdsShown).Select(h => new
                            {
                                // Where the page of a person of the household is found.
                                Kingdom = new { h.Id.Kingdom.Coord.I, h.Id.Kingdom.Coord.J },
                                h.Slot,
                                h.Surname,
                                Race = new { h.Race.Id, h.Race.Name },
                                Wealth = new { h.Wealth.Name, h.Wealth.Value, h.Wealth.Description, Fortune = Fortunes.Of(h) },
                                Belief = BeliefRef(h.Belief),
                                Faction = h.Faction is { } fid && kingdom.Factions.FirstOrDefault(f => f.Id == fid) is { } faction
                                    ? faction.Kind is { } kind ? WorldGenerator.Factions.FactionRules.KindName(kind) : faction.Form.Name
                                    : null,
                                Persons = h.Persons.Select(p => new
                                {
                                    p.Slot,
                                    p.Name,
                                    p.Age,
                                    p.HumanAge,
                                    Sex = new { p.Sex.Id, p.Sex.Name },
                                    Role = new { p.Role.Id, p.Role.Name, p.Role.Description },
                                    Race = new { p.Race.Id, p.Race.Name },
                                    Belief = BeliefRef(p.Belief),
                                    Vocation = p.Vocation is { } vocation
                                        ? new { vocation.Id, vocation.Name, vocation.Description, Sector = new { vocation.Sector.Id, vocation.Sector.Name } }
                                        : null,
                                    Looks = p.Looks is null ? null : DescribeLooks(p.Looks),
                                    p.Stats?.HeightCm,
                                    p.Stats?.WeightKg,
                                    Abilities = p.Stats is { } abilities ? Ability.All.Select(a => abilities.Of(a)) : null,
                                    Facets = p.Stats is { } facets ? Facet.All.Select(f => DescribeFacet(facets, f)) : null,
                                    Convictions = p.Stats is { } convictions ? Conviction.All.Select(c => convictions.Of(c)) : null,
                                    Grade = p.Grade?.Name,
                                    Skills = SkillsByGroup(p),
                                }),
                            }),
                        },
                };
            }
        }
    }
}
