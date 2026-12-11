namespace model;

/// <summary>
/// An outfit: what a person wears, from the head covering to the shoes (society-generation.md
/// section 9.4). 77 outfits; every race has one for each sex at each wealth and every age. The outfit of a
/// person has a main and an accent color: an outfit either fixes them or leaves them to the
/// person. In the description the marks {main} and {accent} stand for those two colors.
/// </summary>
public sealed class Outfit : StaticType<Outfit>
{
    // Women
    public static readonly Outfit KirtleAndApron = new(
        "kirtleAndApron", "Kirtle and apron",
        new(Sex.Female, RaceGroups.Midland, from: WealthLevel.Poor, to: WealthLevel.Common, fromAge: 5),
        main: Color.Grey, accent: Color.White,
        description: "Fitted gown of undyed grey wool laced at the front over a white linen shift that shows at the neck and wrists, sleeves pushed up, a knotted linen kerchief on the head. Below: a linen apron tied at the waist and an ankle-length skirt tucked up for work.",
        lore: "The dress of every farm and kitchen of the ploughed lands. A girl sews her first one herself, and the apron is the only part she owns more than one of. Cloth that has never seen a dye vat shows honest work, the peasants say. The townsfolk say it shows an empty purse.");

    public static readonly Outfit StrapDressAndBrooches = new(
        "strapDressAndBrooches", "Strap dress and brooches",
        new(Sex.Female, [Race.Northmen], from: WealthLevel.Poor, fromAge: 5),
        description: "Tube dress of coarse {main} wool hung from a strap over each shoulder, each strap fastened at the front with a domed oval bronze brooch, a string of glass and amber beads slung between the two brooches, over a long-sleeved linen shift; a {accent} wool cloak pinned at the chest. Below: a belt with a small leather purse.",
        lore: "The dress of the mistress of a farm on the cold coasts, who carries its keys at her belt. The brooches are the first thing a bride is given and the last thing a widow sells, and a woman is buried in hers. Blue is the dear dye, so a blue dress says that the last voyage went well.");

    public static readonly Outfit SidelessSurcoat = new(
        "sidelessSurcoat", "Sideless surcoat",
        new(Sex.Female, RaceGroups.Midland, from: WealthLevel.Rich, fromAge: 13),
        description: "Floor-length sleeveless overgown of {main} cloth with armholes cut open from shoulder to hip and a narrow front panel edged in white fur, showing a tight-sleeved {accent} gown and a jewelled hip belt beneath.",
        lore: "Court dress of the kingdoms that claim the Realm. Priests preach against the open sides, which they call the windows of hell, and every noblewoman owns one all the same. It is worn at court and at ceremony, and never at work.");

    public static readonly Outfit HighBeltedGown = new(
        "highBeltedGown", "High-belted gown",
        new(Sex.Female, RaceGroups.Midland, from: WealthLevel.Comfortable, fromAge: 5),
        description: "Voluminous gown of heavy {main} wool with a high standing collar and wide funnel sleeves lined with fur, belted just under the bust, the sleeve edges cut into scallops and lined in {accent}. Below: the skirt falls in deep folds to the floor.",
        lore: "The winter and feast-day gown of a merchant's wife or a lady of the gentry. The cloth in the sleeves alone would dress a peasant family, which is the point of them. Town councils pass laws on how much fur a guild wife may wear, and fine her husband when she wears more.");

    public static readonly Outfit QueensMantle = new(
        "queensMantle", "Queen's mantle",
        new(Sex.Female, RaceGroups.Midland, from: WealthLevel.Rich, vocations: [Vocation.Noble]),
        description: "Semicircular mantle of {main} cloth lined with white fur and fastened across the chest with a jewelled clasp, over a gown embroidered with {accent} thread, and a gold crown set with stones. Below: the mantle trails behind as a train.",
        lore: "The mantle is put on a queen at her crowning and is worn when the court sits. It belongs to the crown and not to the woman: a queen who is set aside leaves it on the chair. The length of the train is fixed by custom, and a duchess whose own train comes near it is asking a question.");

    public static readonly Outfit NunsHabit = new(
        "nunsHabit", "Nun's habit",
        new(Sex.Female, RaceGroups.Trades, vocations: [Vocation.Priest]),
        main: Color.Black, accent: Color.White,
        description: "Loose tunic of black wool, a long plain panel hanging from the shoulders front and back, a white linen wimple covering the throat and cheeks, and a black veil over a white under-veil. Below: a knotted cord at the waist and a hem to the ground.",
        lore: "A woman who enters a temple house gives up her own clothes at the gate and is given these. A novice wears a white veil until her vows, and the black one is put on her by the eldest sister. The knots in the cord are her vows, and she is buried in it.");

    public static readonly Outfit FurParka = new(
        "furParka", "Fur parka",
        new(races: [Race.Northmen], vocations: [Vocation.Hunter, Vocation.Fisher]),
        main: Color.Brown, accent: Color.Cream,
        description: "Hooded pullover coat of brown caribou hide worn fur outward over an inner coat with the fur turned in, the hood edged with a ruff of long wolf fur around the face, bands of pale fur set in at the shoulders. Below: long rounded flaps front and back, fur trousers and sealskin boots.",
        lore: "The coat of those who hunt and fish at the edge of the ice. It is sewn by the women of the house, with sinew, in stitches so small that water cannot find them, and a hunter's life hangs on his wife's needle. A coat is made for one body and is not lent.");

    public static readonly Outfit BandedHerderTunic = new(
        "bandedHerderTunic", "Banded herder tunic",
        new(races: [Race.Northmen], vocations: [Vocation.Herder]),
        description: "High-collared pullover tunic of {main} cloth with bands of {accent} at the collar, shoulders and cuffs, the collar embroidered in pewter thread, a fringed scarf at the neck and silver jewellery. Below: a belt set with silver buttons, a flared hem to the knee, hide leggings and boots.",
        lore: "The tunic of those who follow the herds across the tundra and the northern forest. The bands tell the valley a herder comes from, and the buttons of the belt tell whether to ask after a wife or a husband: square for the married, round for the unmarried. Hide is for work and cloth for feasts.");

    public static readonly Outfit PinnedTunicAndWrap = new(
        "pinnedTunicAndWrap", "Pinned tunic and wrap",
        new(Sex.Female, [Race.Swiftborn], fromAge: 5),
        description: "Ankle-length tunic of fine pleated white linen pinned along the shoulders and upper arms with small brooches to make elbow sleeves, belted and bloused at the waist, with a large rectangular {main} wool wrap draped over the left shoulder and around the body; a key-pattern border in {accent} at the hems.",
        lore: "The dress of the women of the warm-coast towns, of every rank. The finer the linen, the richer the house, and the wrap is drawn over the head out of doors. It is woven at home, and a bride brings the loom with her.");

    public static readonly Outfit PriestessWhites = new(
        "priestessWhites", "Priestess whites",
        new(Sex.Female, [Race.Swiftborn], vocations: [Vocation.Priest]),
        main: Color.White, accent: Color.Purple,
        description: "White wool gown falling in long straight folds from shoulder straps, a white linen mantle over it, a white woollen band wound around the head with red and white ribbons hanging in loops over each shoulder, and a short white veil with a purple border over the head when outdoors.",
        lore: "The dress of the women who tend a sacred fire. They are chosen as children and serve for thirty years, and the fire must not go out in that time. Even a magistrate gives way to them in the street, and a condemned man who meets one by chance on his way to the block goes free.");

    public static readonly Outfit JewelledCourtCollar = new(
        "jewelledCourtCollar", "Jewelled court collar",
        new(Sex.Female, [Race.SaltroadFolk], from: WealthLevel.Rich, fromAge: 5),
        accent: Color.Gold,
        description: "Tight-sleeved silk tunic in {main} under a wide collar of cloth of gold that covers both shoulders, thick with gems and edged with rows of pearls, a long gold-embroidered panel hanging down the front, and a crown with strings of pearls hanging at the temples.",
        lore: "Court dress of the old cities on the salt road, kept from before the Ashen Years. The collar is so heavy that a lady of the court learns to stand in it as a child, and it is handed down from mother to daughter. Its pearls are counted when it is put on and again when it is taken off.");

    public static readonly Outfit LinenSheathAndBroadCollar = new(
        "linenSheathAndBroadCollar", "Linen sheath and broad collar",
        new(Sex.Female, [Race.SaltroadFolk], from: WealthLevel.Comfortable, fromAge: 5),
        main: Color.White, accent: Color.Blue,
        description: "Close-fitting sheath of white linen held up by two shoulder straps, a sheer pleated linen shawl over the shoulders, a broad collar of rows of blue, green and red beads lying on the chest, and black lines of kohl around the eyes. Below: the sheath reaches the ankle.",
        lore: "The dress of the women of rank in the hot river towns. The sheerer the linen, the higher the house, and the best is called woven air. The collar is laid on the chest of the dead as well, so that they are known for who they were.");

    public static readonly Outfit DesertBodyWrap = new(
        "desertBodyWrap", "Desert body wrap",
        new(Sex.Female, [Race.SaltroadFolk], fromAge: 5),
        description: "One long cotton cloth, about four metres, dyed {main}, wrapped around the whole body over a shirt and drawn up over the head as a hood, the face left open.",
        lore: "One cloth is a woman's whole wardrobe in the dry country: dress, hood, blanket and shade for a child. It is plain for every day and bright for a feast. A woman can tell a friend at half a mile by the way she has thrown hers.");

    public static readonly Outfit CourtKaftan = new(
        "courtKaftan", "Court kaftan",
        new(races: [Race.SaltroadFolk], from: WealthLevel.Rich, fromAge: 18),
        description: "Front-opening robe of patterned {main} silk velvet woven with gold thread, closed down the chest by a row of small buttons, over a fine shirt, with a wide {accent} sash at the waist.",
        lore: "A kaftan is the gift of a ruler: a governor, an envoy or a merchant who has pleased the court is sent one as a robe of honour, and wears it at every audience after. To be seen in a better one than one's patron is unwise. They are stored flat, wrapped in cloth, and left by will.");

    public static readonly Outfit WrappedRidingCoat = new(
        "wrappedRidingCoat", "Wrapped riding coat",
        new(races: [Race.GrassRiders], fromAge: 5),
        description: "Long coat of wool or cotton in {main}, the left flap wrapped over the right and fastened with clasps at the right shoulder and under the arm, bound at the waist with a broad {accent} silk sash, and a fur-trimmed hat. Below: the coat flares to below the knee over felt boots.",
        lore: "Both sexes of the Grass riders wear the same coat, and sleep in it. The fold over the chest is a pocket that holds a bowl, a flint and sometimes a lamb. Silk is for feasts and plain wool for every day, and the sash is taken off only among kin.");

    public static readonly Outfit DrapedSari = new(
        "drapedSari", "Draped sari",
        new(Sex.Female, [Race.Rainkeepers], fromAge: 13),
        description: "One unsewn {main} cloth, wrapped and pleated at the waist, its decorated end carried across the chest and over the left shoulder, with a border in {accent}, over a short fitted bodice. Below: the pleats fall to the feet.",
        lore: "A Rainkeeper woman of every rank wears one unsewn cloth, and its colors tell her community as surely as a name. It is cotton for most and silk with a gold-thread border for the rich. A bride's is red, and she keeps it for life.");

    public static readonly Outfit JacketAndHighSkirt = new(
        "jacketAndHighSkirt", "Jacket and high skirt",
        new(Sex.Female, [Race.CanalFolk], from: WealthLevel.Comfortable, fromAge: 5),
        description: "Short cross-collared jacket of thin {accent} silk with long sleeves, tucked under a long {main} pleated skirt that is tied high above the bust with a ribbon, and a long sheer scarf draped over both arms.",
        lore: "The dress of the gentry women of the Canal folk. The skirt is tied higher or lower as the fashion of the capital changes, and a province is judged by how many years behind it is. Ordinary women wear the same cut in plain cloth, with the skirt tied at the waist.");

    public static readonly Outfit LayeredCourtRobes = new(
        "layeredCourtRobes", "Layered court robes",
        new(Sex.Female, [Race.CanalFolk], from: WealthLevel.Rich, fromAge: 13),
        description: "Many unlined silk robes worn one over another, each a different shade, so that bands of color show in steps at the neck and at the wide sleeve openings, with a short patterned {main} silk jacket on top. Below: long {accent} pleated trousers and a white train trailing behind.",
        lore: "A lady of a great house chooses the colors of her layers by the season and the day, and is judged on the choice. A set that is one shade wrong is remembered for years. The whole weighs as much as armour, and its wearer does no work of any kind.");

    public static readonly Outfit FieldJacketAndStrawHat = new(
        "fieldJacketAndStrawHat", "Field jacket and straw hat",
        new(races: [Race.CanalFolk], to: WealthLevel.Common, fromAge: 5),
        main: Color.Cream, accent: Color.Tan,
        description: "Plain hip-length jacket of undyed hemp with the sleeves rolled, and a wide conical hat of woven straw tied under the chin with a cloth strap. Below: loose trousers rolled to the knee, bare feet.",
        lore: "The dress of those who grow the rice and carry the loads of the Canal folk, men and women alike. The hat is sun shade, rain cover and basket. Officials are taught that the whole realm stands on these bare feet.");

    public static readonly Outfit BreastClothAndSarong = new(
        "breastClothAndSarong", "Breast cloth and sarong",
        new(Sex.Female, [Race.Rainkeepers], fromAge: 5),
        description: "A long patterned cloth in {main} wound tightly around the torso from the armpits to the waist, the shoulders bare, held by a {accent} sash at the midriff. Below: a second patterned cloth wrapped as an ankle-length skirt.",
        lore: "The dress of the women of the wet coasts and the islands, from the dyers and weavers to the ladies of a court, who wear it in finer cloth. The patterns are drawn in wax before the dyeing. Some of them belong to one family, and to wear another's is theft.");

    public static readonly Outfit WrapperAndBlouse = new(
        "wrapperAndBlouse", "Wrapper and blouse",
        new(Sex.Female, [Race.Sunlanders], from: WealthLevel.Poor, to: WealthLevel.Comfortable, fromAge: 5),
        description: "Loose wide-sleeved blouse of {main} tie-dyed cotton, a matching cloth tied as a head wrap, and a second cloth in {accent} folded over one shoulder. Below: a large rectangular cloth wrapped around the waist to the ankle.",
        lore: "The dress of the market women of the Sunlander towns, who hold the trade in cloth and in food. A trader wears her best to market, since nobody buys from a woman who looks as if she needs the sale. Hand-woven strip cloth is kept for feasts.");

    public static readonly Outfit StripWovenRoyalCloth = new(
        "stripWovenRoyalCloth", "Strip-woven royal cloth",
        new(races: [Race.Sunlanders], from: WealthLevel.Rich, fromAge: 18),
        description: "A great cloth made of narrow hand-woven strips sewn edge to edge, in blocks of {main} and {accent} geometric pattern, wrapped around the body and over the left shoulder, with heavy gold jewellery.",
        lore: "The cloth of Sunlander kings, queen mothers and title-holders. Every pattern has a name and a proverb, and a king answers a petitioner by the cloth he puts on that morning. The weavers are men of one town, and they weave nothing else.");

    public static readonly Outfit RedHerderCloth = new(
        "redHerderCloth", "Red herder cloth",
        new(races: [Race.Sunlanders], to: WealthLevel.Common, fromAge: 5),
        main: Color.Red,
        description: "A sheet of red cloth, or of softened hide rubbed red, wrapped around the body and knotted over one shoulder, a second sheet worn as a cape, stacked flat collars of colored beads around the neck and metal hoops in stretched earlobes.",
        lore: "The cattle herders of the open grass wear red, the color that lions are said to fear. The bead collars are made by the women, and their colors give the age set and whether the wearer is married. Before cloth came up the trade roads the sheet was hide.");

    public static readonly Outfit HealersGownAndSatchel = new(
        "healersGownAndSatchel", "Healer's gown and satchel",
        new(Sex.Female, RaceGroups.Trades, vocations: [Vocation.Healer]),
        main: Color.Cream, accent: Color.White,
        description: "Plain long-sleeved gown of undyed linen with the sleeves tied back, a clean white apron and head cloth, a leather satchel on a shoulder strap and bundles of dried herbs at the belt.",
        lore: "A healer or a midwife is known by her clean apron and her satchel, and is let through any door at any hour. The satchel passes from a woman to the girl she has taught. What is in it is not shown to the temple.");

    public static readonly Outfit HuntersHoodAndJerkin = new(
        "huntersHoodAndJerkin", "Hunter's hood and jerkin",
        new(races: RaceGroups.Trades, vocations: [Vocation.Hunter, Vocation.Forester]),
        main: Color.Olive, accent: Color.Brown,
        description: "Deep hood with a short shoulder cape of olive-green wool, a sleeveless jerkin of brown leather laced at the front over a rough linen shirt, a quiver strap across the chest and a leather bracer on the left forearm. Below: a belt with a long knife, wool hose and soft high boots.",
        lore: "The dress of those who live by the forest: hunters, trappers and a lord's foresters. The green is boiled from weld and woad until it is the color of nothing in particular. A forester's hood is his warrant, and a poacher caught in one pays double.");

    public static readonly Outfit SorceressRobe = new(
        "sorceressRobe", "Sorceress robe",
        new(Sex.Female, RaceGroups.Trades, from: WealthLevel.Common, vocations: [Vocation.Mage, Vocation.Seer]),
        description: "Floor-length robe of {main} wool with wide sleeves and a deep hood, clasped at the throat with a silver brooch, the hems embroidered with small symbols in {accent}, an amulet on a long chain and a girdle hung with pouches.",
        lore: "A woman who works the arcane dresses so that she is known before she speaks: half of the craft is being believed. The symbols on the hem are her own and are stitched by nobody else. A hedge witch wears the same cut in undyed cloth and says the color makes no difference.");

    public static readonly Outfit PaddedCoatAndMailShirt = new(
        "paddedCoatAndMailShirt", "Padded coat and mail shirt",
        new(Sex.Female, RaceGroups.Trades, vocations: [Vocation.Soldier, Vocation.Guard, Vocation.Bandit]),
        main: Color.Cream, accent: Color.Grey,
        description: "Thigh-length coat of quilted linen stitched in vertical rows, under a short-sleeved shirt of iron mail, a mail hood pushed back onto the shoulders and a leather sword belt.",
        lore: "A woman who takes pay to fight wears what the men wear, cut down to fit. The mail is the dear part: it is bought link by link out of wages, or taken from someone who no longer needs it. Guard captains say that they ask one thing of a recruit, and it is not her sex.");

    public static readonly Outfit BeggarsRags = new(
        "beggarsRags", "Beggar's rags",
        new(races: RaceGroups.Ragged, to: WealthLevel.Destitute, fromAge: 5),
        main: Color.Brown,
        description: "Hooded cloak of patched, faded brown wool frayed at the edges, the hood up, over a stained and torn linen shift, a cord for a belt and a wooden bowl. Below: bare or rag-wrapped feet.",
        lore: "What is left when everything else has been sold: a cloak that was somebody else's twice over. The bowl is the one thing a beggar owns outright, and in most towns it is the law that it may not be taken for a debt. Temple doors are where the cloaks gather.");

    public static readonly Outfit PlayersMotley = new(
        "playersMotley", "Player's motley",
        new(races: RaceGroups.Trades, vocations: [Vocation.Entertainer]),
        description: "Close-fitting bodice and tunic split down the middle into two bright colors, one half {main} and the other {accent}, the edges cut into points, small brass bells at the collar and sleeves, ribbons in the hair, and a small drum or pipe in hand.",
        lore: "The dress of those who are paid to be looked at: tumblers, minstrels, jugglers and fools. The two colors say that the wearer belongs to no lord and to no guild. A fool in motley may say to a king what would hang anyone else, and the bells give warning that it is coming.");

    // Men
    public static readonly Outfit FieldTunicAndHood = new(
        "fieldTunicAndHood", "Field tunic and hood",
        new(Sex.Male, RaceGroups.Midland, from: WealthLevel.Poor, to: WealthLevel.Common, fromAge: 5),
        main: Color.Brown, accent: Color.Cream,
        description: "Knee-length belted tunic of coarse undyed brown wool with long sleeves over a linen shirt, and a wool hood with a short shoulder cape, pushed back; a straw hat in summer. Below: loose linen drawers, wool hose and thick leather shoes, or bare feet.",
        lore: "The dress of the men who plough, herd and cart on the ploughed lands. A man has one tunic for work and, if the year was good, one for the temple. The hood is his pocket: bread, a whetstone and whatever he found on the road ride in its tail.");

    public static readonly Outfit SmithsLeatherApron = new(
        "smithsLeatherApron", "Smith's leather apron",
        new(races: [.. RaceGroups.Trades, Race.Dwarf], vocations: [Vocation.Smith, Vocation.Smelter]),
        main: Color.Brown, accent: Color.Cream,
        description: "Long apron of thick dark leather, scorched and scarred, hung from the neck and tied at the waist over a linen shirt with the sleeves rolled above sooty forearms, and a leather band around the brow.",
        lore: "A smith's apron is cut from the back of a whole ox hide and lasts a working life. The burns on it are read like a ledger of what its wearer has made. An apprentice is given his own on the day he is trusted with the fire, and Dwarves hang a dead master's in the forge.");

    public static readonly Outfit MinersHoodAndSeatLeather = new(
        "minersHoodAndSeatLeather", "Miner's hood and seat leather",
        new(races: [.. RaceGroups.Trades, Race.Dwarf], vocations: [Vocation.Miner, Vocation.Quarryman]),
        main: Color.Cream, accent: Color.Brown,
        description: "Close-fitting hood of undyed linen with a short cape over the shoulders, grey with rock dust, over a short belted tunic, a pick in hand. Below: a triangular leather apron worn at the back, hung from the belt to sit on.",
        lore: "The seat leather is the miner's mark: he slides down the shaft on it and sits on it at the face. Miners wear it to weddings and to the temple, and are carried to the grave on it. To have it cut from the belt before the whole shift is to be cast out of the mine.");

    public static readonly Outfit FurredGownAndWoundHood = new(
        "furredGownAndWoundHood", "Furred gown and wound hood",
        new(Sex.Male, RaceGroups.Midland, from: WealthLevel.Comfortable, fromAge: 18),
        description: "Long full gown of {main} wool with a high collar and wide sleeves, lined and edged with brown fur, belted at the waist with a purse, and on the head a {accent} hood wound into a padded roll with its tail draped over one shoulder.",
        lore: "The gown of a man who no longer needs to move quickly: a merchant, a guild master, a physician, a councillor. Its length is his standing, and the fur is his banker's reference. The hood is wound afresh each morning, and each town has its own way of doing it.");

    public static readonly Outfit DoubletAndHose = new(
        "doubletAndHose", "Doublet and hose",
        new(Sex.Male, RaceGroups.Midland, from: WealthLevel.Comfortable, fromAge: 5, toAge: 40),
        description: "Short close-fitting padded jacket of {main} wool laced down the front, with puffed upper sleeves, over a white linen shirt that shows at the neck. Below: tight hose tied to the jacket with laces, one leg {main} and the other {accent}.",
        lore: "The dress of the young men of a court or a great household: squires, pages and retainers, who wear the colors of the house on their legs. Old men call it indecent and remember wearing it. The laces are the first gift a girl gives.");

    public static readonly Outfit KingsMantleAndCrown = new(
        "kingsMantleAndCrown", "King's mantle and crown",
        new(Sex.Male, RaceGroups.Midland, from: WealthLevel.Rich, vocations: [Vocation.Noble]),
        description: "Long mantle of {main} cloth lined with white fur and fastened at the right shoulder with a large gold clasp, over a long tunic embroidered with {accent} thread, and a gold crown set with stones.",
        lore: "The mantle is laid on a king at his crowning and is worn when he judges. It is fastened at the right shoulder so that the sword arm is free, which every king hopes is only a custom. The same mantle has been on every king of the line, and it has been let out and taken in many times.");

    public static readonly Outfit MonksHabit = new(
        "monksHabit", "Monk's habit",
        new(Sex.Male, RaceGroups.Trades, vocations: [Vocation.Priest, Vocation.Scribe, Vocation.Scholar]),
        main: Color.Brown,
        description: "Ankle-length tunic of brown wool with a hooded panel over the shoulders, the hood lying back, tied at the waist with a knotted cord.",
        lore: "A man who enters a temple house is given one habit, and it is replaced when it can no longer be patched. He sleeps in it. The scribes and teachers of the temple wear the same as the brother who digs the garden, and that is the point of it.");

    public static readonly Outfit MailAndSurcoat = new(
        "mailAndSurcoat", "Mail and surcoat",
        new(Sex.Male, RaceGroups.Midland, from: WealthLevel.Comfortable, vocations: [Vocation.Noble, Vocation.Soldier]),
        description: "Knee-length shirt of iron mail with long sleeves and a mail hood framing the face, under a sleeveless {main} cloth surcoat with the wearer's device in {accent} on the chest, and a conical iron helmet with a nose bar. Below: the surcoat hangs to mid-calf, split front and back for riding.",
        lore: "A shirt of mail costs as much as a farm, so the man inside it is a lord or a lord's sworn man. The surcoat keeps the sun off the iron and tells friend from enemy when faces are hidden. A son wears his father's mail and has the device sewn anew.");

    public static readonly Outfit PaddedJackAndKettleHat = new(
        "paddedJackAndKettleHat", "Padded jack and kettle hat",
        new(Sex.Male, RaceGroups.Trades, vocations: [Vocation.Guard, Vocation.Soldier]),
        main: Color.Cream, accent: Color.Grey,
        description: "Thigh-length coat of many layers of quilted linen stitched in vertical rows, off-white and stained, a wide-brimmed iron helmet shaped like a hat, and a spear in hand.",
        lore: "What a town gives the men who stand on its wall. Twenty layers of linen will stop a blade, and they cost a tenth of what mail costs. The iron hat is hung over the hearth between musters and has boiled more than one supper.");

    public static readonly Outfit LamellarCoat = new(
        "lamellarCoat", "Lamellar coat",
        new(Sex.Male, [Race.GrassRiders, Race.CanalFolk], vocations: [Vocation.Soldier, Vocation.Guard]),
        description: "Sleeveless coat of small rectangular plates of iron or lacquered leather laced together with {accent} cord in overlapping horizontal rows, worn over a long wrapped {main} coat, with a pointed iron helmet.",
        lore: "The armour of the horse archers of the steppe and of the guards of the river-plain realms. It is laced at home through the winter, a row at a time, and a cut lace can be mended in the saddle. The color of the cord tells the company.");

    public static readonly Outfit ShoulderPinnedCloakAndTunic = new(
        "shoulderPinnedCloakAndTunic", "Shoulder-pinned cloak and tunic",
        new(Sex.Male, [Race.Northmen], from: WealthLevel.Poor, fromAge: 5),
        description: "Knee-length long-sleeved wool tunic in {main} with woven braid at the neck and cuffs, a heavy {accent} wool cloak edged with fur and pinned at the right shoulder with a round brooch so that the sword arm is free, and twisted silver arm rings. Below: trousers gathered under the knee, cloth strips wound around the shins, a belt with knife and purse.",
        lore: "The dress of a free Northman, at the plough or at the oar. The cloak is his blanket on a ship, and the arm rings are his purse: a piece is cut off when a payment falls due. A chieftain's has silk at the hems and a fur lining, and the brooch was a gift.");

    public static readonly Outfit CitizensToga = new(
        "citizensToga", "Citizen's toga",
        new(Sex.Male, [Race.Swiftborn], from: WealthLevel.Common, fromAge: 16),
        main: Color.White,
        description: "A great semicircular cloth of white wool draped over the left shoulder, around the back, under the right arm and back over the left shoulder, in deep curved folds across the chest, over a white tunic, with a border in {accent} along its edge.",
        lore: "The dress of a citizen on public business in the warm-coast towns. It cannot be put on without help or worked in at all, which is what it says about its wearer. The border is the office, and it is unpicked on the day the office ends.");

    public static readonly Outfit OneShoulderWorkTunic = new(
        "oneShoulderWorkTunic", "One-shoulder work tunic",
        new(Sex.Male, [Race.Swiftborn], to: WealthLevel.Common, fromAge: 5),
        main: Color.Cream,
        description: "Short tunic of coarse undyed linen belted at the waist with the cloth bloused over the belt, fastened on the left shoulder only, so that the right shoulder and half the chest are bare.",
        lore: "The tunic of a man who works with his arms in a hot town: a potter, a porter, a deckhand. One shoulder is left free for the work. It is washed in the harbour and dried on the wearer.");

    public static readonly Outfit LinenKiltAndBroadCollar = new(
        "linenKiltAndBroadCollar", "Linen kilt and broad collar",
        new(Sex.Male, [Race.SaltroadFolk], fromAge: 5),
        main: Color.White,
        description: "Bare chest, a broad collar of rows of {accent} beads over the shoulders, armlets, and black lines of kohl around the eyes. Below: a wrap-around kilt of pleated white linen held by a sash, to the knee, with a starched triangular front panel.",
        lore: "The dress of the men of the hot river towns, from the scribe to the governor. The pleats are pressed into the wet linen with a board and last one day. A labourer wears a plain short kilt and nothing else, and the kohl is worn by all, against the glare.");

    public static readonly Outfit VeilTurbanAndRobe = new(
        "veilTurbanAndRobe", "Veil-turban and robe",
        new(Sex.Male, [Race.SaltroadFolk], fromAge: 14),
        main: Color.Indigo, accent: Color.White,
        description: "A long cotton cloth dyed so deep with indigo that it shines blue-black, wound many times around the head as a turban and across the face so that only the eyes show, over a loose long-sleeved robe of white cotton; blue dye stains the skin of the cheeks and hands.",
        lore: "Among the desert clans of the Saltroad folk it is the men who veil, from the day they are counted as men. A man of standing is never seen without it, and he eats behind it. The deeper the dye, the richer the man, and the fold tells the clan.");

    public static readonly Outfit WaistClothAndShoulderCloth = new(
        "waistClothAndShoulderCloth", "Waist cloth and shoulder cloth",
        new(Sex.Male, [Race.Rainkeepers], fromAge: 5),
        description: "Bare chest with a loose {accent} cloth laid over one shoulder, a large wound turban and bracelets. Below: a long unsewn {main} cotton cloth wrapped around the waist, pleated at the front, passed between the legs and tucked at the back, falling to the ankle.",
        lore: "A Rainkeeper man wears unsewn cloth, as his gods are said to. The colors tell his community, and the turban is wound in its way. A farmer wears it short and plain, and it is yellow silk for a feast day.");

    public static readonly Outfit OfficialsBadgeRobe = new(
        "officialsBadgeRobe", "Official's badge robe",
        new(Sex.Male, [Race.CanalFolk], from: WealthLevel.Comfortable, vocations: [Vocation.Official, Vocation.Scribe]),
        description: "Full-cut round-collared robe of {main} silk with wide sleeves, a large embroidered square on the chest showing a bird for a civil official or a beast for a military one, a stiff hooped belt and a black gauze cap.",
        lore: "An official of the Canal folk wears silk in the color of his grade, and the creature on the badge gives the grade itself to anyone who can read it. The robe is handed in with the seal when the post ends. A clerk can recite all the grades of birds before he can shave.");

    public static readonly Outfit WideSleevedGrandRobe = new(
        "wideSleevedGrandRobe", "Wide-sleeved grand robe",
        new(races: [Race.SaltroadFolk, Race.Sunlanders], from: WealthLevel.Comfortable, fromAge: 13),
        description: "A very wide flowing robe of {main} cotton damask reaching the ankles, its huge open sleeves folded back onto the shoulders, dense {accent} embroidery around the neck opening and down the chest, over a long shirt and loose trousers, with a wrapped turban.",
        lore: "The robe of the merchants, scholars and caravan masters of the dry-grass trade towns, and of the women who trade beside them. Its width is its wearer's credit. The embroidery is done by men, who are paid by the month, and a great robe keeps one of them for a year.");

    public static readonly Outfit CrossedRobeAndSash = new(
        "crossedRobeAndSash", "Crossed robe and sash",
        new(races: [Race.CanalFolk], fromAge: 5),
        description: "Long wide-sleeved robe of plain {main} cloth, the left front crossed over the right to make a V at the neck, tied at the waist with a {accent} cloth sash. Below: the robe falls in folds to the feet.",
        lore: "The robe of the Canal folk, men and women, townsfolk and gentry: silk for the rich, hemp or cotton for the rest. It is always crossed left over right. Right over left is how the dead are dressed, and a child who gets it wrong is corrected at once.");

    public static readonly Outfit WizardsRobeAndPointedHat = new(
        "wizardsRobeAndPointedHat", "Wizard's robe and pointed hat",
        new(Sex.Male, RaceGroups.Trades, vocations: [Vocation.Mage, Vocation.Seer, Vocation.Alchemist]),
        main: Color.Grey,
        description: "Long loose robe of grey wool with very wide sleeves, a tall pointed hat with a wide brim in the same cloth, a rope belt hung with pouches and a gnarled wooden staff.",
        lore: "The grey robe and the tall hat are older than any school of the arcane, and no two wearers agree on what they mean. The sleeves hold a great deal. Innkeepers give the hat the seat by the fire and count the spoons afterwards.");

    // Written for single races
    public static readonly Outfit GuildCutTownDress = new(
        "guildCutTownDress", "Guild-cut town dress",
        new(races: RaceGroups.Midland, from: WealthLevel.Common, to: WealthLevel.Comfortable, fromAge: 14),
        description: "Hip-length coat of good wool dyed {main}, cut close and buttoned to the neck, a soft cap of the same cloth, and a small metal guild badge pinned at the breast. Below: a belt with a purse, {accent} hose and leather shoes.",
        lore: "Midlander townsfolk wear dyed cloth cut to the fashion of their guild, and a guild fines a member who is seen in another's cut. The badge is given with the freedom of the craft. Journeymen wear the coat a hand shorter than masters do.");

    public static readonly Outfit IndigoWrappedCotton = new(
        "indigoWrappedCotton", "Indigo wrapped cotton",
        new(races: [Race.Sunlanders], fromAge: 5),
        main: Color.Indigo,
        description: "A long cotton cloth dyed deep indigo, wrapped around the body and thrown over the left shoulder with the right shoulder bare, a band of {accent} along its edge. Below: the cloth falls to the calf.",
        lore: "Indigo is first among the Sunlander dyes. The dye pits belong to the women, are handed down from mother to daughter, and are never let dry. New cloth leaves blue on the skin, and that is worn as proof that the cloth is new.");

    public static readonly Outfit WoodlandGreysAndGreens = new(
        "woodlandGreysAndGreens", "Woodland greys and greens",
        new(races: [Race.Elf], fromAge: 5),
        main: Color.ForestGreen, accent: Color.Grey,
        description: "Long-sleeved tunic of soft wool in dull green under a hooded cloak mottled in grey and brown, closed at the throat with a plain leaf-shaped clasp, with no bright metal or color anywhere. Below: a narrow belt, close hose and soft boots in the same dull colors.",
        lore: "Elves dress to be hard to see between trees. The mottled cloaks are dyed with bark and lichen by a method they do not explain, and no two are alike. A human who is given one has been paid a great compliment, and is usually lost in it by evening.");

    public static readonly Outfit ThickWoolAndToolBelt = new(
        "thickWoolAndToolBelt", "Thick wool and tool belt",
        new(races: [Race.Dwarf], fromAge: 5),
        description: "Heavy tunic of thick {main} wool under a sleeveless jerkin of stiff brown leather, thick leather bracers, and a broad belt with a hammer or a pick hung from it. Below: wool trousers and heavy boots.",
        lore: "A Dwarf is rarely without a tool on the belt, and the tool tells the craft. Men and women dress alike. The jerkin is made to outlast its wearer, and a good one has been worn by three generations of the same clan.");

    public static readonly Outfit BrightWaistcoatAndWideHat = new(
        "brightWaistcoatAndWideHat", "Bright waistcoat and wide hat",
        new(races: [Race.Halfling], fromAge: 5),
        description: "Bright {main} waistcoat with brass buttons over a full-sleeved white linen shirt, and a wide-brimmed {accent} felt hat. Below: breeches and good polished leather boots.",
        lore: "Halflings wear their prosperity on their backs: the brighter the waistcoat and the more buttons, the better the year. A new waistcoat is shown off on market day. Boots are the one thing a Halfling will not buy cheap.");

    public static readonly Outfit ManyPocketedCoat = new(
        "manyPocketedCoat", "Many-pocketed coat",
        new(races: [Race.Gnome], fromAge: 13),
        description: "Knee-length coat of sturdy {main} cloth covered in pockets of every size, with flaps and loops and tools and rolled papers showing from them, and round spectacles of ground glass on the nose.",
        lore: "A Gnome's coat is a workshop that walks. Each pocket is sewn for one tool, and its owner can find any of them in the dark. An apprentice starts with six pockets and adds one for each thing learned, and a master's coat weighs as much as a child.");

    public static readonly Outfit HideAndWonArmour = new(
        "hideAndWonArmour", "Hide and won armour",
        new(races: [Race.Orc], fromAge: 13),
        main: Color.Brown, accent: Color.Grey,
        description: "Sleeveless jerkin of thick raw hide laced with thongs, one dented iron shoulder plate strapped on one side and a strip of mail hung at the throat, no two pieces matching, the arms bare and scarred. Below: hide breeches and a wide belt.",
        lore: "An Orc wears what was taken: every piece of iron has a story, and the story is told. Nothing is polished and nothing is matched. Armour that was bought is hidden under the hide.");

    public static readonly Outfit SingleSealskin = new(
        "singleSealskin", "Single sealskin",
        new(races: [Race.Hoarkin], fromAge: 5),
        main: Color.Grey,
        description: "One thin, close, hooded coat of sleek grey sealskin worn hair outward, with no fur ruff and nothing under it, the throat and hands bare. Below: sealskin trousers and boots.",
        lore: "A Hoarkin wears one layer, against wind and wet, and does not need it against the cold. The skins are sewn with a waterproof seam. Other peoples of the ice coasts find the bare throat harder to look at than the blue lips.");

    public static readonly Outfit KiltAndOpenVest = new(
        "kiltAndOpenVest", "Kilt and open vest",
        new(races: [Race.Hearthbloods]),
        description: "Open sleeveless leather vest over a bare chest, the shoulders and arms bare. Below: a knee-length kilt of heavy {main} wool held by a wide belt, and bare legs.",
        lore: "Hearthbloods dress for the heat they carry, in weather that kills others. A coat is for the sick. The kilt is woven in the hall through the winter, and a guest who is cold is lent the host's own.");

    public static readonly Outfit PlainLongCoatAndCutAwayHat = new(
        "plainLongCoatAndCutAwayHat", "Plain long coat and cut-away hat",
        new(races: [Race.Widegaze], fromAge: 5),
        main: Color.Grey,
        description: "Long plain coat of undyed grey wool buttoned to the neck, without trim, and a hat whose brim is cut away at both sides, so that it shades the brow and the nape and leaves the view to left and right clear. Below: the coat falls to mid-calf.",
        lore: "A Widegaze dresses so that nothing moves at the edge of sight: no trim, no fringe, no hanging sleeve. The hat is cut to the wearer's own eyes by a hatter who measures with a candle. They buy fine needlework and hang it on the wall.");

    public static readonly Outfit PaleWrappedLinen = new(
        "paleWrappedLinen", "Pale wrapped linen",
        new(races: [Race.Brinefolk], fromAge: 5),
        main: Color.Cream, accent: Color.Black,
        description: "Pale undyed linen wrapped around the body in several turns and over one shoulder, and a line of dark paint drawn around each eye. Below: the linen falls to the ankle.",
        lore: "The linen of the Brinefolk is pale because salt takes every dye within a season. Both sexes line the eyes with dark paint against the glare of the flats. A cloth stiff with salt is not a dirty one: it is how one tells who works the pans.");

    public static readonly Outfit QuiltedRobeAndClothMask = new(
        "quiltedRobeAndClothMask", "Quilted robe and cloth mask",
        new(races: [Race.Duskreaders], fromAge: 2),
        main: Color.Black,
        description: "Thick quilted robe of black cloth closed high at the throat, long sleeves ending in gloves, and a mask of stiffened cloth over the whole face. Below: the robe falls to the feet.",
        lore: "Among their own, Duskreaders cover the warmth of the body, since they read it as others read a face. The robe is a matter of manners, as a lowered voice is. To take off the mask before someone is trust, or a declaration.");

    public static readonly Outfit QuiltedRobeAndHornVisor = new(
        "quiltedRobeAndHornVisor", "Quilted robe and horn visor",
        new(races: [Race.Duskreaders], fromAge: 2),
        main: Color.Black,
        description: "Thick quilted robe of black cloth closed high at the throat, gloves, and across the eyes a visor of smoked horn with one narrow level slit. Below: the robe falls to the feet.",
        lore: "By day a Duskreader wears the visor, for daylight is a blow to those eyes. Each visor is cut from one horn and fitted to its wearer by a maker who works in the dark. Among other peoples it is also a courtesy: it hides the eyes that others cannot meet.");

    public static readonly Outfit HipWrapBareBack = new(
        "hipWrapBareBack", "Hip wrap, bare back",
        new(races: [Race.Noonfolk]),
        description: "Nothing worn above the waist: the chest, the shoulders and the whole back bare to the sun. Below: a plain {main} cloth wrapped at the hips to the knee.",
        lore: "Noonfolk wear nothing that shades the back, where the sun is taken in. To cover another's shoulders is to say that they are ill. The wrap is for the comfort of other peoples.");

    public static readonly Outfit ShortWrapsAndPouchBelts = new(
        "shortWrapsAndPouchBelts", "Short wraps and pouch belts",
        new(races: [Race.Boughwalkers], fromAge: 5),
        main: Color.Brown,
        description: "Bare shoulders and arms, a short wrap of plain brown cloth around the chest, and belts crossed over the torso hung with small pouches. Below: a second short wrap at the hips, bare legs and feet.",
        lore: "To everyone else the cloth of a Boughwalker looks plain brown or white. To their own eyes it blazes with pattern, and a weaver's name is known three valleys off. Everything worn is tied on twice, since whatever falls is gone.");

    public static readonly Outfit LoinclothAndDiveBelt = new(
        "loinclothAndDiveBelt", "Loincloth and dive belt",
        new(races: [Race.Shoalfolk], fromAge: 5),
        main: Color.Cream,
        description: "Bare chest and shoulders, a knife in a sheath on a cord at the hip. Below: a plain undyed loincloth and, for diving, a belt of lead weights.",
        lore: "A Shoalfolk owns a loincloth, a knife and a share in a reef, and counts that as wealth. The lead weights are handed down from a diver to the child who takes over the dive. Clothes are what the shore people need.");

    public static readonly Outfit HoodLongSleevesAndGloves = new(
        "hoodLongSleevesAndGloves", "Hood, long sleeves and gloves",
        new(races: [Race.Lanternkin], fromAge: 2),
        description: "Deep {main} hood that shades the whole face, a long-sleeved tunic of the same cloth closed at the throat, and thin gloves, so that no skin but the face shows. Below: a long skirt or hose to the ankle.",
        lore: "The sun burns a Lanternkin quickly, so out of doors nothing shows but the face in the shade of the hood. At home the hood comes off first, and the gloves last. A Lanternkin who meets you bare-handed is a friend.");

    public static readonly Outfit WrappedCottonSaffronSash = new(
        "wrappedCottonSaffronSash", "Wrapped cotton, saffron sash",
        new(races: [Race.Twofold], fromAge: 1, toAge: 29),
        main: Color.Cream, accent: Color.Saffron,
        description: "Plain undyed cotton cloth wrapped around the body and over one shoulder, cut the same for everyone, tied at the waist with a saffron-yellow sash.",
        lore: "Everyone among the Twofold dresses alike, and only the sash differs. Saffron is worn before the Turning, by all who have not yet lived their second life. It is tied on a child at the first birthday, by both parents.");

    public static readonly Outfit WrappedCottonIndigoSash = new(
        "wrappedCottonIndigoSash", "Wrapped cotton, indigo sash",
        new(races: [Race.Twofold], fromAge: 30),
        main: Color.Cream, accent: Color.Indigo,
        description: "Plain undyed cotton cloth wrapped around the body and over one shoulder, cut the same for everyone, tied at the waist with a deep indigo sash.",
        lore: "The indigo sash is tied on at the end of the year of the Turning, before the whole house, and the saffron one is burned. Its wearers have lived both lives and are the ones asked to judge a quarrel. It is worn until death.");

    public static readonly Outfit BareShoulderedHomeWrap = new(
        "bareShoulderedHomeWrap", "Bare-shouldered home wrap",
        new(races: [Race.Bitterbloods], fromAge: 5),
        description: "A {main} cloth wrapped under the arms and tied at the chest, leaving the throat, the shoulders and the arms bare, so that the patches of bright skin show.",
        lore: "At home a Bitterblood shows the patches with pride: the brighter they are, the stronger the blood. The wrap is cut low for that. A child's first bright patch is shown to the neighbours, and food is sent round.");

    public static readonly Outfit GlovesAndWaxedSkin = new(
        "glovesAndWaxedSkin", "Gloves and waxed skin",
        new(races: [Race.Bitterbloods], fromAge: 5),
        description: "Long-sleeved {main} robe closed at the throat, thin leather gloves, a dull waxy coating on the skin of the face and neck, and a small cup hung at the belt.",
        lore: "Among other peoples a Bitterblood covers up, so that a handshake harms nobody. The wax is put on fresh each morning, and the cup is their own, since no host should have to wash it. A traveller who does all this is thanked for it less often than is fair.");

    public static readonly Outfit LooseTailSlitClothes = new(
        "looseTailSlitClothes", "Loose tail-slit clothes",
        new(races: [Race.Catfolk], fromAge: 5),
        description: "A loose, light {main} tunic of thin cloth with short sleeves, and loose {accent} trousers cut with a slit at the back that the tail passes through. The head is bare.",
        lore: "Catfolk wear light, loose clothes cut to leave the tail free, and nothing that covers the ears, since both are half of what they say. A tailor who can hang a slit so that it neither gapes nor pinches is paid well and never lacks work.");

    public static readonly Outfit HoodAndBoundTail = new(
        "hoodAndBoundTail", "Hood and bound tail",
        new(races: [Race.Catfolk], vocations: [Vocation.Merchant, Vocation.Official]),
        description: "A long plain {main} coat tied at the waist with a broad {accent} cloth sash, the tail wound around the waist and hidden under the sash, and a deep hood drawn up over the head so that it covers the ears.",
        lore: "A Catfolk who deals with outsiders, in a court or a merchant house, binds the tail under a sash and wears a hood. This is called going wrapped. It hides what the ears and the tail would give away in a bargain, and the old say it hides the person as well.");

    // Of the young: what a person wears before the dress of the grown
    public static readonly Outfit SwaddlingBands = new(
        "swaddlingBands", "Swaddling bands",
        new(races: RaceGroups.Swaddling, toAge: 1),
        main: Color.Cream,
        description: "A baby wrapped from the shoulders to the feet in bands of soft undyed linen wound close around the body, the arms bound in, with a small linen cap tied under the chin.",
        lore: "Every people that wears cloth binds its babies in it, and each is sure that its own way of winding is the only one that grows straight legs. The bands are washed and handed on, and a set that has held many children is asked for by name.");

    public static readonly Outfit ChildsSmock = new(
        "childsSmock", "Child's smock",
        new(races: RaceGroups.Smocked, fromAge: 2, toAge: 4),
        description: "A loose knee-length smock of plain {main} cloth with short sleeves, pulled on over the head and tied at the neck with a string. Below: bare legs and bare feet.",
        lore: "Boys and girls wear the same smock until they are old enough to be dressed as their people dress. It is cut from the good parts of a worn-out garment and let down at the hem twice. The first day out of it is remembered by the mother and not by the child.");

    public static readonly Outfit HideWrapAndCord = new(
        "hideWrapAndCord", "Hide wrap and cord",
        new(races: [Race.Orc], fromAge: 5, toAge: 12),
        main: Color.Brown,
        description: "A sleeveless wrap of soft brown hide tied at one shoulder and belted with a plaited cord, the arms and legs bare, with no iron anywhere. Below: bare feet.",
        lore: "An Orc child wears no iron, since it has taken none. The first piece is given by nobody: it is brought back from a first raid, and the hide wrap is burned at the hearth that night.");

    public static readonly Outfit ShortCoatAndSlate = new(
        "shortCoatAndSlate", "Short coat and slate",
        new(races: [Race.Gnome], fromAge: 5, toAge: 12),
        description: "A hip-length coat of sturdy {main} cloth with two large pockets, buttoned to the neck, a writing slate hung from the belt on a cord. Below: breeches and buckled shoes.",
        lore: "A Gnome child has two pockets, one for what was found and one for what was made. The coat of many pockets is begun at the apprenticeship, with six. The slate is for questions, and a child who brings it home clean is asked what was wrong with the day.");

    public static readonly Outfit BoysBorderedTunic = new(
        "boysBorderedTunic", "Boy's bordered tunic",
        new(Sex.Male, [Race.Swiftborn], from: WealthLevel.Common, fromAge: 5, toAge: 15),
        main: Color.White,
        description: "A knee-length tunic of white wool with short sleeves, belted at the waist, with a narrow border in {accent} at the hem and the neck. Below: sandals.",
        lore: "The son of a citizen wears the white tunic until he is given the toga before the magistrates. The border is his father's color and carries no office. He is expected to keep it clean and never does.");

    /// <summary>What stands for the main color of the outfit of the person in a description.</summary>
    public const string MainColorMark = "{main}";

    /// <summary>What stands for the accent color of the outfit of the person in a description.</summary>
    public const string AccentColorMark = "{accent}";

    /// <summary>
    /// Who wears it: the sex, the races, the wealth, the vocations, the ages and whether married
    /// (society §9.3).
    /// </summary>
    public WornBy WornBy { get; }

    public string Description { get; }
    public string Lore { get; }

    /// <summary>
    /// The main color, where the outfit decides it: the black of a habit, the undyed grey of a
    /// peasant gown. Null when it is drawn for the person (society §9.4 and §9.7).
    /// </summary>
    public Color? MainColor { get; }

    /// <summary>
    /// The accent color, where the outfit decides it: the color of its trim, its sash or its
    /// lining. Null when it is drawn for the person (society §9.4 and §9.7).
    /// </summary>
    public Color? AccentColor { get; }

    /// <summary>
    /// The description with the names of the two colors of the outfit of a person in place of
    /// the marks. A color that is not given is written as "undyed".
    /// </summary>
    public string DescriptionIn(Color? main, Color? accent) => Description
        .Replace(MainColorMark, Word(main), StringComparison.Ordinal)
        .Replace(AccentColorMark, Word(accent), StringComparison.Ordinal);

    private static string Word(Color? color) => color is null ? "undyed" : color.Name.ToLowerInvariant();

    private Outfit(string id, string name, WornBy wornBy, string description, string lore, Color? main = null, Color? accent = null) : base(id, name) =>
        (WornBy, Description, Lore, MainColor, AccentColor) = (wornBy, description, lore, main, accent);
}
