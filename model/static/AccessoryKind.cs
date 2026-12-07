namespace model;

/// <summary>What kind of accessory a piece is: where on the person it sits (society-generation.md section 9.5).</summary>
public sealed class AccessoryKind : StaticType<AccessoryKind>
{
    public static readonly AccessoryKind Necklace = new("necklace", "Necklace", "Worn around the neck or at the throat: a string of beads, a pendant, a neck ring, a collar.");
    public static readonly AccessoryKind Earrings = new("earrings", "Earrings", "Worn in or on the ears.");
    public static readonly AccessoryKind Bracelet = new("bracelet", "Bracelet", "Worn on the wrist or the upper arm: bracelets, bangles and arm bands.");
    public static readonly AccessoryKind Ring = new("ring", "Ring", "Worn on a finger or a thumb.");
    public static readonly AccessoryKind Brooch = new("brooch", "Brooch", "Pinned to the dress: brooches, badges and plaques.");
    public static readonly AccessoryKind Crown = new("crown", "Crown", "Worn on the head: crowns, circlets, diadems and wreaths.");
    public static readonly AccessoryKind BodyJewellery = new("bodyJewellery", "Body jewellery", "Worn anywhere else: on the nose, the ankle, a tusk or the brow, or hung from the belt.");
    public static readonly AccessoryKind HairJewellery = new("hairJewellery", "Hair jewellery", "Worn in the hair.");

    public string Description { get; }

    private AccessoryKind(string id, string name, string description) : base(id, name) =>
        Description = description;
}
