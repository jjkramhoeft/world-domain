using System.Globalization;
using Play;
using PlayDemo;
using Portraits;
using Voices;

// The play demo: the game of docs/plans/first-play.md as a web app. It loads a playthrough that the
// start demo began, shows the place the player is at and the steps from it, and takes a step. The
// rules are those of Play: this project holds one world and one playthrough and shows them. It
// writes no entity of the model.

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);
// The saves of the playthroughs: the folder is PLAYTHROUGHS_FOLDER, or playthroughs beside the solution. It is the
// folder the start demo writes to.
builder.Services.AddSingleton(new PlaythroughStore(builder.Configuration[PlaythroughStore.FolderVariable] ?? PlaythroughStore.DefaultFolder()));
// The pictures: the address of ComfyUI is COMFYUI_URL, from the environment, the command line or the app settings.
// The store is the one of the Portraits command and the other demos.
builder.Services.AddSingleton(new PictureStore(
    new ComfyClient(builder.Configuration[ComfyClient.AddressVariable] ?? ComfyClient.DefaultAddress),
    builder.Configuration[PictureStore.FolderVariable] ?? PictureStore.DefaultFolder()));
// The words of a person: the facts of an answer are worded on the same ComfyUI, by a workflow of text.
builder.Services.AddSingleton(new Voice(new ComfyClient(builder.Configuration[ComfyClient.AddressVariable] ?? ComfyClient.DefaultAddress)));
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

// The persons of the settlement the player is at: everybody, those it has met first.
app.MapGet("/api/persons", (PlayHost host, PictureStore pictures) => host.Persons(pictures) is { } persons ? Results.Json(persons, PlayHost.Json) : Results.NoContent());

// The player meets a person of the settlement it is at, by its household and its slot: what it sees of it. The
// first meeting is an action, and the save is written before the answer.
app.MapPost("/api/meet", (int household, int slot, PlayHost host) => Guarded(() => host.Meet(household, slot)));

// The player asks a person of the settlement it is at about a topic: what the person tells, as plain lines. The
// save is written and the lines are kept beside it before the answer.
app.MapPost("/api/ask", async (int household, int slot, string topic, bool? plain, PlayHost host, Voice voice, CancellationToken stop) =>
{
    try
    {
        return await host.AskAsync(household, slot, topic, plain == true ? null : voice, stop) is { } told ? Results.Json(told, PlayHost.Json) : Results.NotFound();
    }
    catch (Exception e) when (e is SaveException or InvalidOperationException or ArgumentException)
    {
        return Results.BadRequest(new { error = e.Message });
    }
});

// The pictures. Each answers with the stored picture at once, and with no content where there is none. With
// make=true a picture that is not stored is made by ComfyUI, which takes some seconds, and with again=true it is made
// even when it is stored: so looking at a place or a person asks nothing of ComfyUI.
app.MapGet("/api/place/picture", (bool? make, bool? again, PlayHost host, PictureStore pictures, HttpResponse response, CancellationToken stop) =>
    Picture(response, stop, host.PlacePicture() is { } p
        ? () => pictures.PlaceAsync(p.Foundation, p.Hamlet, p.Label, p.Prompt, again ?? false, (make ?? false) || (again ?? false), stop) : null));

app.MapGet("/api/person/portrait", (int household, int slot, bool? make, bool? again, PlayHost host, PictureStore pictures, HttpResponse response, CancellationToken stop) =>
    Picture(response, stop, host.PersonPicture(household, slot) is { } p
        ? async () => (make ?? false) || (again ?? false) || File.Exists(pictures.FileOf(p.Foundation.Seed.Text, p.Person.Id, PictureKind.Portrait))
            ? await pictures.GetAsync(p.Foundation, p.Person, PictureKind.Portrait, again ?? false, stop: stop) : null
        : null));

// The portrait of the player is kept under the name of its playthrough. Another roll is another picture of the same looks.
app.MapGet("/api/player/portrait", (bool? make, int? roll, PlayHost host, PictureStore pictures, HttpResponse response, CancellationToken stop) =>
    Picture(response, stop, host.PlayerPicture() is { } p
        ? async () => make ?? false
            ? await pictures.PortraitOfAsync(p.Foundation, p.Name, p.Label, p.Sitter, roll ?? 0, true, stop)
            : File.Exists(Path.Combine(pictures.Folder, p.Foundation.Seed.Text, $"{p.Name}-portrait.png"))
                ? new StoredPicture(Path.Combine(pictures.Folder, p.Foundation.Seed.Text, $"{p.Name}-portrait.png"), false, null) : null
        : null));

app.Run();

// A picture of the store as an answer: the file, no content where there is none, not found where there is nothing
// to picture, and the reason where ComfyUI cannot make it.
static async Task<IResult> Picture(HttpResponse response, CancellationToken stop, Func<Task<StoredPicture?>>? get)
{
    if (get is null) return Results.NotFound();
    try
    {
        if (await get() is not { } picture) return Results.NoContent();
        // The address of a picture does not change when the picture is made again.
        response.Headers.CacheControl = "no-store";
        return Results.Bytes(await File.ReadAllBytesAsync(picture.File, stop), "image/png");
    }
    catch (Exception e) when (e is PictureUnavailableException or InvalidOperationException or TimeoutException or HttpRequestException)
    {
        return Results.Json(new { error = e.Message }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}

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
