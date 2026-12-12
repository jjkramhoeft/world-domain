using System.Globalization;
using System.Text.Json;
using model;
using StartDemo;

// The start demo: a prototype of the creation of the player and of the start of play
// (docs/plans/player-start.md). The player chooses who it is, the game finds the household it
// comes from in the generated world and keeps it mostly secret, the game gives the player its
// stats and the player adjusts them. It writes no entity of the model: the player and what the
// playthrough adds to the world are types of the demo.

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<StartHost>();
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// The lists the page chooses from, and the costs.
app.MapGet("/api/reference", (StartHost host) => Results.Json(host.Reference(), StartHost.Json));

// A new seed: another world, and the player starts over.
app.MapPut("/api/seed", async (HttpRequest request, StartHost host) =>
{
    try
    {
        using var body = await JsonDocument.ParseAsync(request.Body);
        host.Replace(body.RootElement.TryGetProperty("Seed", out var s) ? s.GetString() ?? Seed.DefaultText : Seed.DefaultText);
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

// Part two: the find. It runs on its own, and the page reads how far it has come.
app.MapPost("/api/find", (StartHost host) => host.StartFind() ? Results.Json(host.FindStatus(), StartHost.Json) : Results.BadRequest());
app.MapGet("/api/find", (StartHost host) => Results.Json(host.FindStatus(), StartHost.Json));

// Part three: the sheet. A body holds what the player has moved; without one the sheet is as it was left.
app.MapPost("/api/sheet", async (HttpRequest request, StartHost host) =>
    host.Sheet(await Read<SheetInput>(request)) is { } sheet ? Results.Json(sheet, StartHost.Json) : Results.NotFound());

// The start of play, and the map of it.
app.MapGet("/api/start", (StartHost host) => host.Start() is { } start ? Results.Json(start, StartHost.Json) : Results.NotFound());
app.MapGet("/api/map.png", (StartHost host) => host.MapPng() is { } png ? Results.Bytes(png, "image/png") : Results.NotFound());

app.Run();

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
