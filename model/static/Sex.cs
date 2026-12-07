namespace model;

/// <summary>The sex of a person.</summary>
public sealed class Sex : StaticType<Sex>
{
    public static readonly Sex Male = new("male", "Male");
    public static readonly Sex Female = new("female", "Female");

    private Sex(string id, string name) : base(id, name) { }
}
