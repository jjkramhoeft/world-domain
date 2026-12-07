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

    protected StaticType(string id, string name)
    {
        if (!byId.TryAdd(id, (T)this))
            throw new InvalidOperationException($"Duplicate {typeof(T).Name} id '{id}'.");
        Id = id;
        Name = name;
        all.Add((T)this);
    }

    /// <summary>All values, in declaration order.</summary>
    public static IReadOnlyList<T> All => all;

    public static T FromId(string id) =>
        byId.TryGetValue(id, out var value)
            ? value
            : throw new KeyNotFoundException($"No {typeof(T).Name} with id '{id}'.");

    public static bool TryFromId(string id, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out T value) =>
        byId.TryGetValue(id, out value);

    public override string ToString() => Id;
}
