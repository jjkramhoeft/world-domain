using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using model;

namespace Play;

/// <summary>
/// How a save is written (docs/plans/playthrough-and-travel.md, point 10): a value of a list of
/// <c>model/static</c> by its id, an entity by its identity, a reason by its id.
/// </summary>
public static class PlayJson
{
    public static readonly JsonSerializerOptions Options = Make(indented: true);

    /// <summary>The same on one line: what a replay compares the results of an action by.</summary>
    public static readonly JsonSerializerOptions Compact = Make(indented: false);

    private static JsonSerializerOptions Make(bool indented)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = indented,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
        };
        options.Converters.Add(new JsonStringEnumConverter());
        options.Converters.Add(new StaticTypeConverterFactory());
        options.Converters.Add(new ReasonConverter());
        options.Converters.Add(new IdentityConverter<KingdomId>(k => Coord(k.Coord), t => new KingdomId(ParseCoord(t))));
        options.Converters.Add(new IdentityConverter<HamletId>(h => Coord(h.Coord), t => new HamletId(new HamletCellId(ParseCoord(t)))));
        options.Converters.Add(new IdentityConverter<SettlementId>(s => $"{Coord(s.Kingdom.Coord)}/{s.Slot}", t => Slotted(t, (k, n) => new SettlementId(k, n))));
        options.Converters.Add(new IdentityConverter<FactionId>(f => $"{Coord(f.Kingdom.Coord)}/{f.Slot}", t => Slotted(t, (k, n) => new FactionId(k, n))));
        options.Converters.Add(new IdentityConverter<HouseholdId>(h => $"{Coord(h.Kingdom.Coord)}/{h.Slot}", t => Slotted(t, (k, n) => new HouseholdId(k, n))));
        options.Converters.Add(new IdentityConverter<PersonId>(p => $"{Coord(p.Kingdom.Coord)}/{p.Household.Slot}/{p.Slot}", t =>
        {
            var parts = t.Split('/');
            return new PersonId(new KingdomId(ParseCoord(parts[0])), int.Parse(parts[1], CultureInfo.InvariantCulture), int.Parse(parts[2], CultureInfo.InvariantCulture));
        }));
        return options;
    }

    /// <summary>A grid coordinate as text: "i,j".</summary>
    public static string Coord(GridCoord c) => $"{c.I.ToString(CultureInfo.InvariantCulture)},{c.J.ToString(CultureInfo.InvariantCulture)}";

    public static GridCoord ParseCoord(string text)
    {
        var parts = text.Split(',');
        if (parts.Length != 2) throw new JsonException($"Not a coordinate: '{text}'.");
        return new GridCoord(int.Parse(parts[0], CultureInfo.InvariantCulture), int.Parse(parts[1], CultureInfo.InvariantCulture));
    }

    private static T Slotted<T>(string text, Func<KingdomId, int, T> make)
    {
        var parts = text.Split('/');
        if (parts.Length != 2) throw new JsonException($"Not a slotted identity: '{text}'.");
        return make(new KingdomId(ParseCoord(parts[0])), int.Parse(parts[1], CultureInfo.InvariantCulture));
    }

    /// <summary>An identity as one string, both as a value and as the key of a dictionary.</summary>
    private sealed class IdentityConverter<T>(Func<T, string> write, Func<string, T> read) : JsonConverter<T> where T : struct
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            read(reader.GetString() ?? throw new JsonException($"A {typeof(T).Name} is a string."));

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) => writer.WriteStringValue(write(value));

        public override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            read(reader.GetString()!);

        public override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
            writer.WritePropertyName(write(value));
    }

    private sealed class ReasonConverter : JsonConverter<Reason>
    {
        public override Reason Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            Reason.FromId(reader.GetString()) ?? throw new JsonException($"No reason '{reader.GetString()}'.");

        public override void Write(Utf8JsonWriter writer, Reason value, JsonSerializerOptions options) => writer.WriteStringValue(value.Id);
    }

    /// <summary>A value of a list of the reference data, by its id.</summary>
    private sealed class StaticTypeConverterFactory : JsonConverterFactory
    {
        public override bool CanConvert(Type typeToConvert) => StaticBase(typeToConvert) is not null;

        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) =>
            (JsonConverter)Activator.CreateInstance(typeof(StaticTypeConverter<>).MakeGenericType(typeToConvert))!;

        private static Type? StaticBase(Type type)
        {
            for (var t = type.BaseType; t is not null; t = t.BaseType)
                if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(StaticType<>) && t.GetGenericArguments()[0] == type) return t;
            return null;
        }
    }

    private sealed class StaticTypeConverter<T> : JsonConverter<T> where T : StaticType<T>
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            StaticType<T>.TryFromId(reader.GetString() ?? "", out var value) ? value : throw new JsonException($"No {typeof(T).Name} '{reader.GetString()}'.");

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) => writer.WriteStringValue(value.Id);
    }
}
