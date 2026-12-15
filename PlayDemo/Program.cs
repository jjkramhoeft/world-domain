using System.Globalization;
using Play;
using PlayDemo;

// The play demo: the game of docs/plans/first-play.md as a web app. It loads a playthrough that the
// start demo began, shows the place the player is at and the steps from it, and takes a step. The
// rules are those of Play: this project holds one world and one playthrough and shows them. It
// writes no entity of the model.

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);
// The saves of the playthroughs: the folder is PLAYTHROUGHS_FOLDER, or playthroughs beside the solution. It is the
// folder the start demo writes to.
builder.Services.AddSingleton(new PlaythroughStore(builder.Configuration[PlaythroughStore.FolderVariable] ?? PlaythroughStore.DefaultFolder()));
builder.Services.AddSingleton<PlayHost>();
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// The icons and the glyphs the page shows beside their words, once.
app.MapGet("/api/icons", () => Results.Json(PlayHost.Icons(), PlayHost.Json));

// The saves there are to load, the one written last first.
app.MapGet("/api/saves", (PlayHost host) => Results.Json(host.Saves(), PlayHost.Json));

// Loads a save, and makes its world where the host holds another. The first load of a world takes some seconds.
app.MapPost("/api/load", (string name, PlayHost host) => Guarded(() => host.Load(name)));

// The game as it stands: the player, the clock, the place and the steps from it. No content before a save is loaded.
app.MapGet("/api/play", (PlayHost host) => host.View() is { } view ? Results.Json(view, PlayHost.Json) : Results.NoContent());

// The map of what the player knows: a tile of a zoom level. The name and the version are in the address so that a
// browser asks again when the player has learned something; the host draws a tile again only when it has changed.
app.MapGet("/api/tiles/{name}/{version:int}/{z:int}/{x:int}/{y:int}.png", (int z, int x, int y, PlayHost host, HttpResponse response) =>
{
    if (host.Tile(z, x, y) is not { } png) return Results.NotFound();
    response.Headers.CacheControl = "private, max-age=86400";
    return Results.Bytes(png, "image/png");
});

// What the map writes on the tiles: the settlements and the wonders the player knows of, and the resources of the hamlets it has seen.
app.MapGet("/api/known", (PlayHost host) => host.KnownPlaces() is { } known ? Results.Json(known, PlayHost.Json) : Results.NoContent());

// A look at a point of the map: what the player knows of the hamlet there.
app.MapGet("/api/look", (double x, double y, PlayHost host) =>
    double.IsFinite(x + y) && host.Look(x, y) is { } look ? Results.Json(look, PlayHost.Json) : Results.NoContent());

// A step to the neighbouring hamlet (i, j). The save is written before the answer.
app.MapPost("/api/step", (int i, int j, PlayHost host) => Guarded(() => host.Step(i, j)));

app.Run();

// What a rule or the store refuses is a bad request with the reason.
static IResult Guarded(Func<object?> act)
{
    try
    {
        return act() is { } view ? Results.Json(view, PlayHost.Json) : Results.NotFound();
    }
    catch (Exception e) when (e is SaveException or InvalidOperationException or ArgumentException)
    {
        return Results.BadRequest(new { error = e.Message });
    }
}
