using System.Globalization;
using System.Text.Json;
using model;
using Play;
using Portraits;
using StartDemo;

// The start demo: a prototype of the creation of the player and of the start of play
// (docs/plans/player-start.md). The player chooses who it is, the game finds the household it
// comes from in the generated world and keeps it mostly secret, the game gives the player its
// stats and the player adjusts them. It writes no entity of the model: the player and what the
// playthrough adds to the world are types of Play.

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<StartHost>();
// The portrait of the player: the address of ComfyUI is COMFYUI_URL, from the environment, the command line or the
// app settings. The store is the one of the Portraits command and the map demo.
builder.Services.AddSingleton(new PictureStore(
    new ComfyClient(builder.Configuration[ComfyClient.AddressVariable] ?? ComfyClient.DefaultAddress),
    builder.Configuration[PictureStore.FolderVariable] ?? PictureStore.DefaultFolder()));
// The saves of the playthroughs: "Begin" writes the first save of one. The folder is PLAYTHROUGHS_FOLDER, or
// playthroughs beside the solution.
builder.Services.AddSingleton(new PlaythroughStore(builder.Configuration[PlaythroughStore.FolderVariable] ?? PlaythroughStore.DefaultFolder()));
// The pictures of places made ahead once the world is chosen (docs/plans/start-demo-changes.md). PICTURES_AHEAD=false turns them off.
builder.Services.AddSingleton<Ahead>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Ahead>());
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// The player leaves the first page: the world is chosen, and the pictures of its places are made ahead. A new world takes it back.
app.MapPost("/api/world/chosen", (StartHost host, Ahead ahead) =>
{
    host.WorldChosen();
    return Results.Json(AheadView(ahead), StartHost.Json);
});

// How the pictures ahead stand: whether they are on, why none are made, what is made now and how many are done.
app.MapGet("/api/ahead", (Ahead ahead) => Results.Json(AheadView(ahead), StartHost.Json));

// The lists the page chooses from, and the costs.
app.MapGet("/api/reference", (StartHost host) => Results.Json(host.Reference(), StartHost.Json));

// Another foundation: its seed, its image style and its image background. Another world, and the player starts over.
app.MapPut("/api/world", async (HttpRequest request, StartHost host) =>
{
    try
    {
        using var body = await JsonDocument.ParseAsync(request.Body);
        string? Text(string name) => body.RootElement.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        host.Replace(Text("Seed") ?? Seed.DefaultText, Text("ImageStyle"), Text("ImageBackground"));
        return Results.Json(host.Reference(), StartHost.Json);
    }
    catch (Exception e) when (e is JsonException or InvalidOperationException)
    {
        return Results.BadRequest(new { error = e.Message });
    }
});

// Before the creation: what the player has unlocked in earlier playthroughs. Another set starts the player over.
app.MapPut("/api/unlocked", async (HttpRequest request, StartHost host) =>
    await Read<Unlocked>(request) is { } unlocked ? Results.Json(host.Unlock(unlocked), StartHost.Json) : Results.BadRequest());

// Part one: the choices of the player, held to what can be chosen, with what there is to choose from and the costs.
app.MapPost("/api/choices", async (HttpRequest request, StartHost host) =>
    await Read<Choices>(request) is { } choices ? Results.Json(host.Choose(choices), StartHost.Json) : Results.BadRequest());

// The portrait of the player as it is chosen now: the stored one, or with make=true a new one from ComfyUI, which
// takes some seconds. Another roll is another picture of the same looks. No content when it is not stored and not
// to be made; without ComfyUI the answer says why there is none.
app.MapGet("/api/player/portrait", async (int? roll, bool? make, StartHost host, PictureStore store, Ahead ahead, HttpResponse response, CancellationToken stop) =>
{
    if (host.PlayerSitter() is not { } found) return Results.NotFound();
    try
    {
        // A portrait the player asks to be made comes before every picture made ahead.
        using var hold = make == true ? await ahead.YieldAsync() : null;
        var picture = await store.PortraitOfAsync(found.Foundation, "player", found.Label, found.Sitter, roll ?? 0, make ?? false, stop);
        if (picture is null) return Results.NoContent();
        response.Headers.CacheControl = "no-store";
        return Results.Bytes(await File.ReadAllBytesAsync(picture.File, stop), "image/png");
    }
    catch (Exception e) when (e is PictureUnavailableException or InvalidOperationException or TimeoutException or HttpRequestException)
    {
        return Results.Json(new { error = e.Message }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

// Part two: the find. It runs on its own, and the page reads how far it has come.
app.MapPost("/api/find", (StartHost host) => host.StartFind() ? Results.Json(host.FindStatus(), StartHost.Json) : Results.BadRequest());
app.MapGet("/api/find", (StartHost host) => Results.Json(host.FindStatus(), StartHost.Json));

// Part three: the sheet. A body holds what the player has moved; without one the sheet is as it was left.
app.MapPost("/api/sheet", async (HttpRequest request, StartHost host) =>
    host.Sheet(await Read<SheetInput>(request)) is { } sheet ? Results.Json(sheet, StartHost.Json) : Results.NotFound());

// The start of play, and the map of it.
app.MapGet("/api/start", (StartHost host) => host.Start() is { } start ? Results.Json(start, StartHost.Json) : Results.NotFound());
app.MapGet("/api/map.png", (StartHost host) => host.MapPng() is { } png ? Results.Bytes(png, "image/png") : Results.NotFound());

// Begin: the playthrough of the player as it is created, and its first save. Not found before a home is found, and
// a bad request while the creation costs more points than there are.
app.MapPost("/api/begin", (StartHost host, PlaythroughStore store, PictureStore pictures) =>
{
    try
    {
        return host.Begin(store, pictures) is { } begun ? Results.Json(begun, StartHost.Json) : Results.NotFound();
    }
    catch (InvalidOperationException e)
    {
        return Results.BadRequest(new { error = e.Message });
    }
});

app.Run();

static object AheadView(Ahead ahead) => new { ahead.On, ahead.Why, ahead.Making, ahead.Made };

static async Task<T?> Read<T>(HttpRequest request) where T : class
{
    try
    {
        return request.ContentLength is 0 or null ? null : await JsonSerializer.DeserializeAsync<T>(request.Body, StartHost.Json);
    }
    catch (JsonException)
    {
        return null;
    }
}
