using System.Runtime.CompilerServices;

namespace model;

/// <summary>
/// Base for a closed set of reference values (a "smart enum"): a sealed subclass with a private
/// constructor and one <c>public static readonly</c> field per value. Every value registers itself,
/// so <see cref="All"/> and <see cref="FromId"/> work without a hand-kept list.
/// </summary>
public abstract class StaticType<T> where T : StaticType<T>
{
    private static readonly List<T> all = [];
    private static readonly Dictionary<string, T> byId = [];

    // Reading T.All compiles to StaticType<T>.All, which does not by itself run T's static
    // initializers. Force them here so All is never seen empty.
    static StaticType() => RuntimeHelpers.RunClassConstructor(typeof(T).TypeHandle);

    public string Id { get; }
    public string Name { get; }

    /// <summary>
    /// The place of the value in <see cref="All"/>, from 0. The generation reads it where a value
    /// is part of a hash or indexes a table, so a new value goes last.
    /// </summary>
    public int Index { get; }

    protected StaticType(string id, string name)
    {
        if (!byId.TryAdd(id, (T)this))
            throw new InvalidOperationException($"Duplicate {typeof(T).Name} id '{id}'.");
        Id = id;
        Name = name;
        Index = all.Count;
        all.Add((T)this);
    }

    /// <summary>All values, in declaration order.</summary>
    public static IReadOnlyList<T> All
    {
        get
        {
            if (!complete) Complete();
            return all;
        }
    }

    // Whether every value of T is registered. The static constructor above can end while T's own
    // is still running: when T is touched first, its first value runs the constructor above from
    // inside T's, which cannot wait for itself. A second thread that read All then saw a part of
    // the list. So All waits for T's static constructor until the list is whole: another thread
    // blocks here until T is done, and the thread that is making T gets the part it has made.
    private static volatile bool complete;

    private static void Complete()
    {
        RuntimeHelpers.RunClassConstructor(typeof(T).TypeHandle);
        var declared = typeof(T)
            .GetFields(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly)
            .Count(f => f.FieldType == typeof(T));
        if (all.Count >= declared) complete = true;
    }

    public static T FromId(string id) =>
        byId.TryGetValue(id, out var value)
            ? value
            : throw new KeyNotFoundException($"No {typeof(T).Name} with id '{id}'.");

    public static bool TryFromId(string id, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out T value) =>
        byId.TryGetValue(id, out value);

    public override string ToString() => Id;
}

public static class StaticTypeExtensions
{
    /// <summary>Whether the value is one of <paramref name="values"/>. A null value is none of them.</summary>
    public static bool In<T>(this T? value, params ReadOnlySpan<T> values) where T : StaticType<T>
    {
        foreach (var candidate in values)
            if (ReferenceEquals(value, candidate)) return true;
        return false;
    }
}
