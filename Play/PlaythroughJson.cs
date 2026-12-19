using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using model;

namespace Play;

/// <summary>A save that cannot be read: another format, a text that is no save, or a value this version does not have.</summary>
public sealed class SaveException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>
/// A playthrough as the text of its save (docs/plans/first-play.md, "The playthrough and its
/// save"): the state itself, as JSON. A value of a list of <c>model/static</c> and a reason are
/// written by their id, and an entity by its identity: a kingdom and a hamlet as "i,j", and a
/// faction, a settlement, a household and a person with their slots behind it, as "i,j/slot".
/// </summary>
public static class PlaythroughJson
{
    /// <summary>The version of the format of a save. Another one is not read.</summary>
    public const int Format = 1;

    private sealed record Entry<T>(T Id, Familiarity As, int Hour);

    // A list that is not in a save is read as empty: a save from before the knowledge held hamlets and wonders still loads.
    private sealed record Known(
        List<Entry<KingdomId>>? Kingdoms, List<Entry<HamletId>>? Hamlets, List<Entry<SettlementId>>? Settlements, List<Entry<WonderKey>>? Wonders,
        List<Entry<RouteKey>>? Routes, List<Entry<FactionId>>? Factions, List<Entry<HouseholdId>>? Households, List<Entry<PersonId>>? Persons);

    // The introduction and the visits are not in a save from before the talk was reworked (docs/plans/talk-rework.md, "Memory").
    private sealed record Remembered(PersonId Person, int First, int Last, HamletId Where, Dictionary<string, int>? Told,
        int? Introduced = null, int? Visits = null, int? LastDay = null);

    // The memories are not in a save from before they were kept: such a save loads without them.
    private sealed record Save(int Format, FoundationRef Foundation, uint Seed, int Actions, int Hour, Position Position, Creation Creation, Known Knowledge,
        List<Remembered>? Memories = null);

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        // What follows from the rest is not written: the name and the life stage of the player.
        IgnoreReadOnlyProperties = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters =
        {
            new StaticConverters(), new ReasonConverter(), new JsonStringEnumConverter(),
            new IdConverter<KingdomId>(1, v => new KingdomId(v[0], v[1]), id => [id.Coord.I, id.Coord.J]),
            new IdConverter<HamletId>(1, v => new HamletId(v[0], v[1]), id => [id.Coord.I, id.Coord.J]),
            new IdConverter<FactionId>(2, v => new FactionId(new KingdomId(v[0], v[1]), v[2]), id => [id.Kingdom.Coord.I, id.Kingdom.Coord.J, id.Slot]),
            new IdConverter<SettlementId>(2, v => new SettlementId(new KingdomId(v[0], v[1]), v[2]), id => [id.Kingdom.Coord.I, id.Kingdom.Coord.J, id.Slot]),
            new IdConverter<HouseholdId>(2, v => new HouseholdId(new KingdomId(v[0], v[1]), v[2]), id => [id.Kingdom.Coord.I, id.Kingdom.Coord.J, id.Slot]),
            new IdConverter<PersonId>(3, v => new PersonId(new KingdomId(v[0], v[1]), v[2], v[3]),
                id => [id.Kingdom.Coord.I, id.Kingdom.Coord.J, id.Household.Slot, id.Slot]),
        },
    };

    /// <summary>The text of the save of a playthrough.</summary>
    public static string Write(Playthrough playthrough)
    {
        static List<Entry<T>> Entries<T>(IReadOnlyDictionary<T, Learned> known) =>
            [.. known.Select(k => new Entry<T>(k.Key, k.Value.Familiarity, k.Value.Hour))];

        var k = playthrough.Knowledge;
        return JsonSerializer.Serialize(new Save(Format, playthrough.Foundation, playthrough.Seed, playthrough.Actions, playthrough.Hour,
            playthrough.Position, playthrough.Creation,
            new Known(Entries(k.Kingdoms), Entries(k.Hamlets), Entries(k.Settlements), Entries(k.Wonders), Entries(k.Routes), Entries(k.Factions),
                Entries(k.Households), Entries(k.Persons)),
            [.. playthrough.Memories.All.Select(m => new Remembered(m.Key, m.Value.First, m.Value.Last, m.Value.Where, new(m.Value.Told),
                m.Value.Introduced, m.Value.Visits, m.Value.LastDay))]), Options);
    }

    private static readonly JsonSerializerOptions LineOptions = new(Options) { WriteIndented = false };

    /// <summary>The lines of one answer as one line of text: the file of the lines holds one answer a line.</summary>
    public static string Write(Said said) => JsonSerializer.Serialize(said, LineOptions);

    /// <summary>The lines of one answer from a line of the file of the lines.</summary>
    /// <exception cref="SaveException">The line is no answer.</exception>
    public static Said ReadSaid(string line)
    {
        try
        {
            return JsonSerializer.Deserialize<Said>(line, LineOptions) is { Topic: not null, Lines: not null } said ? said
                : throw new SaveException("A line of the talks cannot be read: a part of it is missing.");
        }
        catch (Exception e) when (e is JsonException or FormatException or InvalidOperationException or ArgumentException)
        {
            throw new SaveException("A line of the talks cannot be read: " + e.Message, e);
        }
    }

    /// <summary>The creation of a player as text: two creations are the same where their texts are.</summary>
    public static string Write(Creation creation) => JsonSerializer.Serialize(creation, Options);

    /// <summary>The playthrough of the text of a save.</summary>
    /// <exception cref="SaveException">The text is no save of this format, or it names a value this version does not have.</exception>
    public static Playthrough Read(string text)
    {
        Save? save;
        try
        {
            using (var document = JsonDocument.Parse(text))
            {
                var format = document.RootElement.ValueKind == JsonValueKind.Object && document.RootElement.TryGetProperty(nameof(Save.Format), out var named)
                    && named.TryGetInt32(out var number) ? number : (int?)null;
                if (format != Format)
                    throw new SaveException(format is null ? "The file is not a save of a playthrough." : $"The save is of format {format}, and this version reads format {Format}.");
            }
            save = JsonSerializer.Deserialize<Save>(text, Options);
        }
        catch (Exception e) when (e is JsonException or FormatException or KeyNotFoundException or InvalidOperationException or ArgumentException)
        {
            throw new SaveException("The save cannot be read: " + e.Message, e);
        }
        if (save is not { Foundation: not null, Position: not null, Creation: { Player: not null, Sheet: not null, Story: not null }, Knowledge: not null })
            throw new SaveException("The save cannot be read: a part of it is missing.");

        var knowledge = new Knowledge();
        foreach (var e in save.Knowledge.Kingdoms ?? []) knowledge.Learn(e.Id, e.As, e.Hour);
        foreach (var e in save.Knowledge.Hamlets ?? []) knowledge.Learn(e.Id, e.As, e.Hour);
        foreach (var e in save.Knowledge.Settlements ?? []) knowledge.Learn(e.Id, e.As, e.Hour);
        foreach (var e in save.Knowledge.Wonders ?? []) knowledge.Learn(e.Id, e.As, e.Hour);
        foreach (var e in save.Knowledge.Routes ?? []) knowledge.Learn(e.Id, e.As, e.Hour);
        foreach (var e in save.Knowledge.Factions ?? []) knowledge.Learn(e.Id, e.As, e.Hour);
        foreach (var e in save.Knowledge.Households ?? []) knowledge.Learn(e.Id, e.As, e.Hour);
        foreach (var e in save.Knowledge.Persons ?? []) knowledge.Learn(e.Id, e.As, e.Hour);
        var memories = new Memories();
        // A person that told of a topic before a person introduced itself has done so by then: at the first hour.
        foreach (var m in save.Memories ?? [])
            memories.Put(m.Person, new Memory(m.First, m.Last, m.Where, m.Told, m.Introduced ?? (m.Told is { Count: > 0 } ? m.First : null), m.Visits, m.LastDay));
        try
        {
            return new Playthrough(save.Foundation, save.Seed, save.Creation, save.Position, knowledge, save.Hour, save.Actions, memories);
        }
        catch (ArgumentOutOfRangeException e)
        {
            throw new SaveException("The save cannot be read: " + e.Message, e);
        }
    }

    /// <summary>A value of a list of <c>model/static</c>, by its id.</summary>
    private sealed class StaticConverters : JsonConverterFactory
    {
        public override bool CanConvert(Type type) => ListOf(type) is not null;

        public override JsonConverter CreateConverter(Type type, JsonSerializerOptions options) =>
            (JsonConverter)Activator.CreateInstance(typeof(StaticConverter<>).MakeGenericType(type))!;

        /// <summary>The list a type is a value of: <c>StaticType&lt;T&gt;</c> for a T that is the type itself.</summary>
        private static Type? ListOf(Type type)
        {
            for (var at = type.BaseType; at is not null; at = at.BaseType)
                if (at.IsGenericType && at.GetGenericTypeDefinition() == typeof(StaticType<>) && at.GetGenericArguments()[0] == type) return at;
            return null;
        }
    }

    private sealed class StaticConverter<T> : JsonConverter<T> where T : StaticType<T>
    {
        public override T Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options) =>
            reader.GetString() is { } id && StaticType<T>.TryFromId(id, out var value) ? value
                : throw new JsonException($"No {typeof(T).Name} has the id '{reader.GetString()}'.");

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) => writer.WriteStringValue(value.Id);
    }

    /// <summary>A reason to be adventuring, by its id.</summary>
    private sealed class ReasonConverter : JsonConverter<Reason>
    {
        public override Reason Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options) =>
            Reason.FromId(reader.GetString()) ?? throw new JsonException($"No reason has the id '{reader.GetString()}'.");

        public override void Write(Utf8JsonWriter writer, Reason value, JsonSerializerOptions options) => writer.WriteStringValue(value.Id);
    }

    /// <summary>An identity as a text: the coordinate of its kingdom or its hamlet as "i,j", and its slots behind it, each after a "/".</summary>
    /// <param name="parts">How many parts the text has: the coordinate, and one for each slot.</param>
    private sealed class IdConverter<T>(int parts, Func<int[], T> make, Func<T, int[]> numbers) : JsonConverter<T> where T : struct
    {
        public override T Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
        {
            var text = reader.GetString() ?? "";
            var split = text.Split('/');
            var coord = split[0].Split(',');
            if (split.Length != parts || coord.Length != 2) throw new JsonException($"'{text}' is no {typeof(T).Name}.");
            try
            {
                return make([.. coord.Concat(split.Skip(1)).Select(n => int.Parse(n, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture))]);
            }
            catch (Exception e) when (e is FormatException or OverflowException)
            {
                throw new JsonException($"'{text}' is no {typeof(T).Name}.", e);
            }
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            var v = numbers(value);
            writer.WriteStringValue(string.Create(CultureInfo.InvariantCulture, $"{v[0]},{v[1]}") + string.Concat(v.Skip(2).Select(n => "/" + n.ToString(CultureInfo.InvariantCulture))));
        }
    }
}
