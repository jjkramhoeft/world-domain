namespace model;

public sealed class Color
{
    public static readonly Color White => new("white", "White", "#F2F0E6");
    public static readonly Color Cream => new("cream", "Cream", "#E8DCC0");
    public static readonly Color Silver => new("silver", "Silver", "#C0C4C8");
    public static readonly Color Grey => new("grey", "Grey", "#8A8D8F");
    public static readonly Color Black => new("black", "Black", "#1E1E22");
    public static readonly Color Tan => new("tan", "Tan", "#C8A977");
    public static readonly Color Brown => new("brown", "Brown", "#6B4423");
    public static readonly Color Russet => new("russet", "Russet", "#8B3A1E");
    public static readonly Color Ochre => new("ochre", "Ochre", "#C98A2B");
    public static readonly Color Gold => new("gold", "Gold", "#D4A017");
    public static readonly Color Yellow => new("yellow", "Yellow", "#F2CB05");
    public static readonly Color Saffron => new("saffron", "Saffron", "#F28C0F");
    public static readonly Color Orange => new("orange", "Orange", "#E0651A");
    public static readonly Color Red => new("red", "Red", "#C1272D");
    public static readonly Color Crimson => new("crimson", "Crimson", "#8C1127");
    public static readonly Color Rose => new("rose", "Rose", "#D9778B");
    public static readonly Color Purple => new("purple", "Purple", "#6A2C8C");
    public static readonly Color Indigo => new("indigo", "Indigo", "#2B2D6E");
    public static readonly Color Blue => new("blue", "Blue", "#1F5FA8");
    public static readonly Color SkyBlue => new("skyBlue", "Sky blue", "#7FB6DE");
    public static readonly Color Teal => new("teal", "Teal", "#1F7A7A");
    public static readonly Color Green => new("green", "Green", "#2E8B3D");
    public static readonly Color ForestGreen => new("forestGreen", "Forest green", "#1F4D2B");
    public static readonly Color Olive => new("olive", "Olive", "#6B7A2A");

    public string Id { get; }
    public string Name { get; }
    public string Hex { get; }

    private Color(string id, string name, string hex) => 
        (Id, Name, Hex) = 
        (id, name, hex);
}