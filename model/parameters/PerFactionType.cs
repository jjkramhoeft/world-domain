using System.ComponentModel;

namespace model;

/// <summary>One value per type of faction.</summary>
public sealed record PerFactionType<T>(
    [property: Description("Value for the type Family: a house and its household.")] T Family,
    [property: Description("Value for the type Race: a people.")] T Race,
    [property: Description("Value for the type Vocation: a trade.")] T Vocation,
    [property: Description("Value for the type Belief: a faith.")] T Belief,
    [property: Description("Value for the type Magic: the arcane.")] T Magic,
    [property: Description("Value for the type Place: a town or a valley that rules itself.")] T Place)
{
    public T this[FactionType type] =>
        type == FactionType.Family ? Family
        : type == FactionType.Race ? Race
        : type == FactionType.Vocation ? Vocation
        : type == FactionType.Belief ? Belief
        : type == FactionType.Magic ? Magic
        : type == FactionType.Place ? Place
        : throw new ArgumentOutOfRangeException(nameof(type), type, null);
}
