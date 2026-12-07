namespace model;

/// <summary>
/// The form of a faction: the name of a type in a role (society-generation.md section 4.2). It is a label for the authoring; it is race-neutral: a crown of the Northmen is a jarldom.
/// </summary>
public sealed class FactionForm : StaticType<FactionForm>
{
    public static readonly FactionForm Crown = new(
        "crown", "Crown",
        description: "A ruling house.",
        lore: "Each kingdom is sure that it is the heir of an Old Realm. A crown reaches as far as its court can ride, and is disputed at every death.");

    public static readonly FactionForm House = new(
        "house", "House",
        description: "A rival house in opposition, or a great house under the ruler.",
        lore: "A great house keeps its own hall, its own colours and its own list of wrongs. It serves the crown until the day it sees a better claim, which is often its own.");

    public static readonly FactionForm Horde = new(
        "horde", "Horde",
        description: "A herding people of open land.",
        lore: "The herding peoples are a scatter of camps until one khan is raised over all. Then they are a single army, and the settled lands learn its name.");

    public static readonly FactionForm Clan = new(
        "clan", "Clan",
        description: "A people under its chiefs.",
        lore: "Everyone in it is kin, and the chief is the first among cousins. He rules by the consent of the elders, and they remind him of it.");

    public static readonly FactionForm Hold = new(
        "hold", "Hold",
        description: "A people in rough land with ore.",
        lore: "A gate, a granary and a ledger. The hold keeps seven years of grain and every contract it ever signed, and has never yet opened to a siege.");

    public static readonly FactionForm Enclave = new(
        "enclave", "Enclave",
        description: "A people that lives under the ruler of another.",
        lore: "A people living by its own law inside another's land, by an old grant. It pays for the grant in each reign, and keeps the parchment safe.");

    public static readonly FactionForm MerchantRepublic = new(
        "merchantRepublic", "Merchant republic",
        description: "Rule by the guilds of the trading towns.",
        lore: "Ruled by those with ships and warehouses, who elect one of themselves and watch him closely. It fights its wars with hired soldiers and its ledgers.");

    public static readonly FactionForm Guild = new(
        "guild", "Guild",
        description: "A guild of one trade, in opposition or under the ruler.",
        lore: "The masters of one trade, sworn together. They fix the price, the wage and the number of shops, bury their dead and feast their saint.");

    public static readonly FactionForm TempleState = new(
        "templeState", "Temple state",
        description: "Rule by a faith.",
        lore: "The god is the ruler and the high priest the steward. The tithe is the tax, the temple granary is the treasury, and heresy is treason.");

    public static readonly FactionForm Sect = new(
        "sect", "Sect",
        description: "A faith of the poor against the ruler.",
        lore: "It begins with a preacher and the poor. The temple calls it heresy and the crown calls it rebellion, and it thinks little of either.");

    public static readonly FactionForm Order = new(
        "order", "Order",
        description: "A faith with a rule of its own, in opposition or under the ruler.",
        lore: "Sworn men and women under a rule and a master, with houses in many lands. An order answers to its own head and outlives the kings who gave it land.");

    public static readonly FactionForm Magocracy = new(
        "magocracy", "Magocracy",
        description: "Rule by the mages.",
        lore: "The sorcerer-kings come again, its neighbours say. The mages answer that those who understand the world should govern it, as they said the last time.");

    public static readonly FactionForm Cabal = new(
        "cabal", "Cabal",
        description: "The mages against the ruler.",
        lore: "Mages who took no oath to a college or broke the one they took. They meet masked, and want what the sorcerer-kings had.");

    public static readonly FactionForm Circle = new(
        "circle", "Circle",
        description: "The mages under the ruler.",
        lore: "The licensed mages of a realm, sworn to the ruler and to each other. They police their own, which is the price of being left alone.");

    public static readonly FactionForm FreeCity = new(
        "freeCity", "Free city",
        description: "Towns that rule themselves, as the ruler or against it.",
        lore: "It owes no lord anything but a yearly gift. The citizens man the walls themselves, ring the great bell in danger, and shut the gates on princes.");

    public static readonly FactionForm Commune = new(
        "commune", "Commune",
        description: "Free farmers that rule themselves, as the ruler or against it.",
        lore: "Farmers who swore an oath together and kept it. They meet under a tree, vote by raised hands, and have beaten armies of knights with pikes.");

    public static readonly FactionForm CharteredTown = new(
        "charteredTown", "Chartered town",
        description: "A town with a charter of its own under the ruler.",
        lore: "Its freedoms are written in a charter kept in a chest with three locks. Each new ruler confirms it, for a fee.");

    public string Description { get; }
    public string Lore { get; }

    private FactionForm(string id, string name, string description, string lore) : base(id, name) =>
        (Description, Lore) = (description, lore);
}
