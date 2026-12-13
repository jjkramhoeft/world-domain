namespace model;

/// <summary>
/// A fabric: the woven or felted cloth an outfit is made of, where the outfit leaves it to the
/// person (society-generation.md section 9.4). A fabric is worn by the households of some levels
/// of wealth, so the same outfit is hemp in a poor house and silk in a rich one. Hide, fur and
/// metal are no fabrics: an outfit of them names them in its text.
/// </summary>
public sealed class Fabric : StaticType<Fabric>
{
    public static readonly Fabric Hemp = new(
        "hemp", "Hemp", "hemp", WealthLevel.Destitute, WealthLevel.Common,
        description: "Coarse, stiff cloth of hemp fibre, grey-brown where it is undyed, with a rough open weave that softens only after years of washing.",
        lore: "Hemp grows on any ditch bank and is retted, beaten and spun at home. It dresses those who buy no cloth at all. It outlasts its wearer, and a hemp shirt is handed down until it is a sack.");

    public static readonly Fabric Canvas = new(
        "canvas", "Canvas", "canvas", WealthLevel.Destitute, WealthLevel.Comfortable,
        description: "Heavy, tightly woven cloth of hemp or flax, stiff and plain, that holds a shape and turns wind and rain.",
        lore: "The cloth of sails, tents and sacks, cut into clothes by those whose work would tear anything finer. A sailmaker's offcuts dress a harbour. It is sold by weight and never by the look of it.");

    public static readonly Fabric CoarseWool = new(
        "coarseWool", "Coarse wool", "coarse wool", WealthLevel.Destitute, WealthLevel.Common,
        description: "Thick, hairy wool cloth spun from the outer fleece, loosely woven and felted by wear, scratchy against the skin.",
        lore: "Woven at home from the fleece that the wool merchant will not take. It is warm when wet, which is all that is asked of it. A lord's steward counts a household poor when its feast-day cloth is this.");

    public static readonly Fabric Linen = new(
        "linen", "Linen", "linen", WealthLevel.Poor, WealthLevel.Comfortable,
        description: "Smooth, cool cloth of flax with a dry hand and a slight sheen, creasing sharply at every fold.",
        lore: "Flax is pulled, rotted in a pond, broken and combed before it is spun, and each step is a woman's winter. Linen whitens with every wash and every summer on the grass. It is the cloth next to the skin in every house that can afford a second layer.");

    public static readonly Fabric Cotton = new(
        "cotton", "Cotton", "cotton", WealthLevel.Poor, WealthLevel.Comfortable,
        description: "Soft, matte cloth of cotton, light and plain in weave, that takes dye evenly and hangs loosely.",
        lore: "The cloth of the hot lands, picked, ginned and spun in every village between the deserts and the rains. It breathes where wool would kill. North of the mountains it comes by caravan and is priced like a spice.");

    public static readonly Fabric Wool = new(
        "wool", "Wool", "wool", WealthLevel.Poor, WealthLevel.Comfortable,
        description: "Evenly spun wool cloth, fulled to a close, warm surface, with a soft drape and a little weight.",
        lore: "The cloth that towns are built on: a fuller, a dyer and a shearman stand behind every bolt, and each has a guild. Its width and its weight are fixed by law, and a short bolt is burned in the market. Most people of the ploughed lands are born, married and buried in it.");

    public static readonly Fabric FineLinen = new(
        "fineLinen", "Fine linen", "fine linen", WealthLevel.Comfortable, WealthLevel.Rich,
        description: "Very thin, even linen, bleached white and half sheer, that falls in small soft folds and lets the light through.",
        lore: "Spun from the longest flax in a damp cellar, so that the thread does not break, by spinners who lose their sight at it. The best is called woven air. A length of it folds into a walnut shell, and is sold that way to those who doubt it.");

    public static readonly Fabric FineCotton = new(
        "fineCotton", "Fine cotton", "fine cotton", WealthLevel.Comfortable, WealthLevel.Rich,
        description: "Feather-light cotton of a very fine thread, soft and faintly sheer, that floats when the wearer moves.",
        lore: "Woven in a few river towns of the wet lands, in the rainy months when the thread holds. Courts order it a year ahead. Poets call it running water and evening dew, and the weavers are paid in neither.");

    public static readonly Fabric FineWool = new(
        "fineWool", "Fine wool", "fine wool", WealthLevel.Comfortable, WealthLevel.Rich,
        description: "Smooth, dense wool cloth of the finest fleece, shorn close so that no weave shows, with a soft glow and a heavy fall.",
        lore: "The fleece comes from one breed of sheep on a few downs, and kings have gone to war over the flocks. It is shorn of its nap four times and pressed between hot boards. A coat of it is left by will, and named in the will.");

    public static readonly Fabric Silk = new(
        "silk", "Silk", "silk", WealthLevel.Comfortable, WealthLevel.Rich,
        description: "Lustrous, smooth cloth of silk that catches the light along every fold and moves like liquid.",
        lore: "The Canal folk keep the worm and the secret, and everyone else pays the road. A bolt changes hands a dozen times before it reaches the cold coasts, and doubles in price each time. Laws in many towns say who may wear it, and are broken by those who can pay the fine.");

    public static readonly Fabric Velvet = new(
        "velvet", "Velvet", "velvet", WealthLevel.Rich, WealthLevel.Rich,
        description: "Thick silk cloth with a deep, soft pile that drinks the light, dark in the folds and bright where it is brushed.",
        lore: "A velvet loom makes a hand's width in a day, and the weaver cuts each loop of the pile with a blade. One slip ruins a month. It is worn by those who wish it known that they have never carried anything.");

    public static readonly Fabric Brocade = new(
        "brocade", "Brocade", "brocade", WealthLevel.Rich, WealthLevel.Rich,
        description: "Heavy silk cloth with a raised pattern of flowers and beasts woven into it in gold and colored thread, stiff enough to stand in folds.",
        lore: "Two people work a brocade loom, one weaving and one perched above to lift the pattern threads. The patterns belong to the workshop and are guarded like coin dies. A robe of it is given by a ruler more often than it is bought.");

    /// <summary>What a description says in the place of the mark of the fabric, in small letters.</summary>
    public string Word { get; }

    /// <summary>The lowest wealth of the households that wear it.</summary>
    public WealthLevel LowestWealth { get; }

    /// <summary>The highest wealth of the households that wear it.</summary>
    public WealthLevel HighestWealth { get; }

    public string Description { get; }
    public string Lore { get; }

    /// <summary>Whether a household of a wealth wears it.</summary>
    public bool WornAt(WealthLevel wealth) => LowestWealth.Value <= wealth.Value && wealth.Value <= HighestWealth.Value;

    private Fabric(string id, string name, string word, WealthLevel from, WealthLevel to, string description, string lore) : base(id, name) =>
        (Word, LowestWealth, HighestWealth, Description, Lore) = (word, from, to, description, lore);
}
