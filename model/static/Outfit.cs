namespace model;

/// <summary>
/// An outfit: what a person wears, from the head covering to the shoes (society-generation.md
/// section 9.4). 163 outfits; every race has one for each sex at each wealth and every age. The outfit of a
/// person has a main and an accent color: an outfit either fixes them or leaves them to the
/// person. In the description the marks {main} and {accent} stand for those two colors.
/// An outfit also either names its cloth in its text or leaves it to the person: then it
/// lists the fabrics it is made in, and the mark {fabric} stands for the fabric.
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
        fabrics: [Fabric.Wool, Fabric.FineWool],
        description: "Tube dress of {main} {fabric} hung from a strap over each shoulder, each strap fastened at the front with a domed oval bronze brooch, a string of glass and amber beads slung between the two brooches, over a long-sleeved linen shift; a {accent} wool cloak pinned at the chest. Below: a belt with a small leather purse.",
        lore: "The dress of the mistress of a farm on the cold coasts, who carries its keys at her belt. The brooches are the first thing a bride is given and the last thing a widow sells, and a woman is buried in hers. Blue is the dear dye, so a blue dress says that the last voyage went well.");

    public static readonly Outfit SidelessSurcoat = new(
        "sidelessSurcoat", "Sideless surcoat",
        new(Sex.Female, RaceGroups.Midland, from: WealthLevel.Rich, fromAge: 13),
        fabrics: [Fabric.FineWool, Fabric.Silk, Fabric.Velvet, Fabric.Brocade],
        description: "Floor-length sleeveless overgown of {main} {fabric} with armholes cut open from shoulder to hip and a narrow front panel edged in white fur, showing a tight-sleeved {accent} gown and a jewelled hip belt beneath.",
        lore: "Court dress of the kingdoms that claim the Realm. Priests preach against the open sides, which they call the windows of hell, and every noblewoman owns one all the same. It is worn at court and at ceremony, and never at work.");

    public static readonly Outfit HighBeltedGown = new(
        "highBeltedGown", "High-belted gown",
        new(Sex.Female, RaceGroups.Midland, from: WealthLevel.Comfortable, fromAge: 5),
        description: "Voluminous gown of heavy {main} wool with a high standing collar and wide funnel sleeves lined with fur, belted just under the bust, the sleeve edges cut into scallops and lined in {accent}. Below: the skirt falls in deep folds to the floor.",
        lore: "The winter and feast-day gown of a merchant's wife or a lady of the gentry. The cloth in the sleeves alone would dress a peasant family, which is the point of them. Town councils pass laws on how much fur a guild wife may wear, and fine her husband when she wears more.");

    public static readonly Outfit QueensMantle = new(
        "queensMantle", "Queen's mantle",
        new(Sex.Female, RaceGroups.Midland, from: WealthLevel.Rich, vocations: [Vocation.Noble]),
        fabrics: [Fabric.Velvet, Fabric.Brocade],
        description: "Semicircular mantle of {main} {fabric} lined with white fur and fastened across the chest with a jewelled clasp, over a gown embroidered with {accent} thread, and a gold crown set with stones. Below: the mantle trails behind as a train.",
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
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.FineWool],
        description: "High-collared pullover tunic of {main} {fabric} with bands of {accent} at the collar, shoulders and cuffs, the collar embroidered in pewter thread, a fringed scarf at the neck and silver jewellery. Below: a belt set with silver buttons, a flared hem to the knee, hide leggings and boots.",
        lore: "The tunic of those who follow the herds across the tundra and the northern forest. The bands tell the valley a herder comes from, and the buttons of the belt tell whether to ask after a wife or a husband: square for the married, round for the unmarried. Hide is for work and cloth for feasts.");

    public static readonly Outfit PinnedTunicAndWrap = new(
        "pinnedTunicAndWrap", "Pinned tunic and wrap",
        new(Sex.Female, [Race.Swiftborn], fromAge: 5),
        fabrics: [Fabric.Hemp, Fabric.Linen, Fabric.FineLinen],
        description: "Ankle-length tunic of pleated white {fabric} pinned along the shoulders and upper arms with small brooches to make elbow sleeves, belted and bloused at the waist, with a large rectangular {main} wool wrap draped over the left shoulder and around the body; a key-pattern border in {accent} at the hems.",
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
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton],
        description: "One long cloth of {fabric}, about four metres, dyed {main}, wrapped around the whole body over a shirt and drawn up over the head as a hood, the face left open.",
        lore: "One cloth is a woman's whole wardrobe in the dry country: dress, hood, blanket and shade for a child. It is plain for every day and bright for a feast. A woman can tell a friend at half a mile by the way she has thrown hers.");

    public static readonly Outfit CourtKaftan = new(
        "courtKaftan", "Court kaftan",
        new(races: [Race.SaltroadFolk], from: WealthLevel.Rich, fromAge: 18),
        description: "Front-opening robe of patterned {main} silk velvet woven with gold thread, closed down the chest by a row of small buttons, over a fine shirt, with a wide {accent} sash at the waist.",
        lore: "A kaftan is the gift of a ruler: a governor, an envoy or a merchant who has pleased the court is sent one as a robe of honour, and wears it at every audience after. To be seen in a better one than one's patron is unwise. They are stored flat, wrapped in cloth, and left by will.");

    public static readonly Outfit WrappedRidingCoat = new(
        "wrappedRidingCoat", "Wrapped riding coat",
        new(races: [Race.GrassRiders], fromAge: 5),
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.Cotton, Fabric.Silk],
        description: "Long coat of {fabric} in {main}, the left flap wrapped over the right and fastened with clasps at the right shoulder and under the arm, bound at the waist with a broad {accent} silk sash, and a fur-trimmed hat. Below: the coat flares to below the knee over felt boots.",
        lore: "Both sexes of the Grass riders wear the same coat, and sleep in it. The fold over the chest is a pocket that holds a bowl, a flint and sometimes a lamb. Silk is for feasts and plain wool for every day, and the sash is taken off only among kin.");

    public static readonly Outfit DrapedSari = new(
        "drapedSari", "Draped sari",
        new(Sex.Female, [Race.Rainkeepers], fromAge: 13),
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton, Fabric.Silk],
        description: "One unsewn cloth of {main} {fabric}, wrapped and pleated at the waist, its decorated end carried across the chest and over the left shoulder, with a border in {accent}, over a short fitted bodice. Below: the pleats fall to the feet.",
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
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton, Fabric.Silk],
        description: "A long patterned cloth of {fabric} in {main} wound tightly around the torso from the armpits to the waist, the shoulders bare, held by a {accent} sash at the midriff. Below: a second patterned cloth wrapped as an ankle-length skirt.",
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
        fabrics: [Fabric.Wool, Fabric.FineWool, Fabric.Velvet],
        description: "Floor-length robe of {main} {fabric} with wide sleeves and a deep hood, clasped at the throat with a silver brooch, the hems embroidered with small symbols in {accent}, an amulet on a long chain and a girdle hung with pouches.",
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
        fabrics: [Fabric.Velvet, Fabric.Brocade],
        description: "Long mantle of {main} {fabric} lined with white fur and fastened at the right shoulder with a large gold clasp, over a long tunic embroidered with {accent} thread, and a gold crown set with stones.",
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
        fabrics: [Fabric.Linen, Fabric.Silk],
        description: "Knee-length shirt of iron mail with long sleeves and a mail hood framing the face, under a sleeveless {main} {fabric} surcoat with the wearer's device in {accent} on the chest, and a conical iron helmet with a nose bar. Below: the surcoat hangs to mid-calf, split front and back for riding.",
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
        fabrics: [Fabric.Wool, Fabric.FineWool],
        description: "Knee-length long-sleeved tunic of {fabric} in {main} with woven braid at the neck and cuffs, a heavy {accent} wool cloak edged with fur and pinned at the right shoulder with a round brooch so that the sword arm is free, and twisted silver arm rings. Below: trousers gathered under the knee, cloth strips wound around the shins, a belt with knife and purse.",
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
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton, Fabric.Silk],
        description: "Bare chest with a loose {accent} cloth laid over one shoulder, a large wound turban and bracelets. Below: a long unsewn cloth of {main} {fabric} wrapped around the waist, pleated at the front, passed between the legs and tucked at the back, falling to the ankle.",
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
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.Silk],
        description: "Long wide-sleeved robe of plain {main} {fabric}, the left front crossed over the right to make a V at the neck, tied at the waist with a {accent} cloth sash. Below: the robe falls in folds to the feet.",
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
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.Silk, Fabric.Velvet],
        description: "Bright waistcoat of {main} {fabric} with brass buttons over a full-sleeved white linen shirt, and a wide-brimmed {accent} felt hat. Below: breeches and good polished leather boots.",
        lore: "Halflings wear their prosperity on their backs: the brighter the waistcoat and the more buttons, the better the year. A new waistcoat is shown off on market day. Boots are the one thing a Halfling will not buy cheap.");

    public static readonly Outfit ManyPocketedCoat = new(
        "manyPocketedCoat", "Many-pocketed coat",
        new(races: [Race.Gnome], fromAge: 13),
        fabrics: [Fabric.Canvas, Fabric.Wool, Fabric.FineWool],
        description: "Knee-length coat of {main} {fabric} covered in pockets of every size, with flaps and loops and tools and rolled papers showing from them, and round spectacles of ground glass on the nose.",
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
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.FineWool],
        description: "Open sleeveless leather vest over a bare chest, the shoulders and arms bare. Below: a knee-length kilt of {main} {fabric} held by a wide belt, and bare legs.",
        lore: "Hearthbloods dress for the heat they carry, in weather that kills others. A coat is for the sick. The kilt is woven in the hall through the winter, and a guest who is cold is lent the host's own.");

    public static readonly Outfit PlainLongCoatAndCutAwayHat = new(
        "plainLongCoatAndCutAwayHat", "Plain long coat and cut-away hat",
        new(races: [Race.Widegaze], fromAge: 5),
        main: Color.Grey,
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.FineWool],
        description: "Long plain coat of undyed grey {fabric} buttoned to the neck, without trim, and a hat whose brim is cut away at both sides, so that it shades the brow and the nape and leaves the view to left and right clear. Below: the coat falls to mid-calf.",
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
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.Cotton, Fabric.Silk],
        description: "Thick quilted robe of black {fabric} closed high at the throat, long sleeves ending in gloves, and a mask of stiffened cloth over the whole face. Below: the robe falls to the feet.",
        lore: "Among their own, Duskreaders cover the warmth of the body, since they read it as others read a face. The robe is a matter of manners, as a lowered voice is. To take off the mask before someone is trust, or a declaration.");

    public static readonly Outfit QuiltedRobeAndHornVisor = new(
        "quiltedRobeAndHornVisor", "Quilted robe and horn visor",
        new(races: [Race.Duskreaders], fromAge: 2),
        main: Color.Black,
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.Cotton, Fabric.Silk],
        description: "Thick quilted robe of black {fabric} closed high at the throat, gloves, and across the eyes a visor of smoked horn with one narrow level slit. Below: the robe falls to the feet.",
        lore: "By day a Duskreader wears the visor, for daylight is a blow to those eyes. Each visor is cut from one horn and fitted to its wearer by a maker who works in the dark. Among other peoples it is also a courtesy: it hides the eyes that others cannot meet.");

    public static readonly Outfit HipWrapBareBack = new(
        "hipWrapBareBack", "Hip wrap, bare back",
        new(races: [Race.Noonfolk]),
        fabrics: [Fabric.Hemp, Fabric.Linen, Fabric.Cotton, Fabric.FineLinen, Fabric.Silk],
        description: "Nothing worn above the waist: the chest, the shoulders and the whole back bare to the sun. Below: a plain cloth of {main} {fabric} wrapped at the hips to the knee.",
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
        fabrics: [Fabric.Hemp, Fabric.Linen, Fabric.Wool, Fabric.FineWool, Fabric.Silk],
        description: "Deep hood of {main} {fabric} that shades the whole face, a long-sleeved tunic of the same cloth closed at the throat, and thin gloves, so that no skin but the face shows. Below: a long skirt or hose to the ankle.",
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
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton, Fabric.Silk],
        description: "A cloth of {main} {fabric} wrapped under the arms and tied at the chest, leaving the throat, the shoulders and the arms bare, so that the patches of bright skin show.",
        lore: "At home a Bitterblood shows the patches with pride: the brighter they are, the stronger the blood. The wrap is cut low for that. A child's first bright patch is shown to the neighbours, and food is sent round.");

    public static readonly Outfit GlovesAndWaxedSkin = new(
        "glovesAndWaxedSkin", "Gloves and waxed skin",
        new(races: [Race.Bitterbloods], fromAge: 5),
        description: "Long-sleeved {main} robe closed at the throat, thin leather gloves, a dull waxy coating on the skin of the face and neck, and a small cup hung at the belt.",
        lore: "Among other peoples a Bitterblood covers up, so that a handshake harms nobody. The wax is put on fresh each morning, and the cup is their own, since no host should have to wash it. A traveller who does all this is thanked for it less often than is fair.");

    public static readonly Outfit LooseTailSlitClothes = new(
        "looseTailSlitClothes", "Loose tail-slit clothes",
        new(races: [Race.Catfolk], fromAge: 5),
        fabrics: [Fabric.Hemp, Fabric.Linen, Fabric.Cotton, Fabric.FineCotton, Fabric.Silk],
        description: "A loose, light {main} tunic of thin {fabric} with short sleeves, and loose {accent} trousers cut with a slit at the back that the tail passes through. The head is bare.",
        lore: "Catfolk wear light, loose clothes cut to leave the tail free, and nothing that covers the ears, since both are half of what they say. A tailor who can hang a slit so that it neither gapes nor pinches is paid well and never lacks work.");

    public static readonly Outfit HoodAndBoundTail = new(
        "hoodAndBoundTail", "Hood and bound tail",
        new(races: [Race.Catfolk], vocations: [Vocation.Merchant, Vocation.Official]),
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton, Fabric.Silk],
        description: "A long plain coat of {main} {fabric} tied at the waist with a broad {accent} cloth sash, the tail wound around the waist and hidden under the sash, and a deep hood drawn up over the head so that it covers the ears.",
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
        fabrics: [Fabric.Canvas, Fabric.Wool, Fabric.FineWool],
        description: "A hip-length coat of {main} {fabric} with two large pockets, buttoned to the neck, a writing slate hung from the belt on a cord. Below: breeches and buckled shoes.",
        lore: "A Gnome child has two pockets, one for what was found and one for what was made. The coat of many pockets is begun at the apprenticeship, with six. The slate is for questions, and a child who brings it home clean is asked what was wrong with the day.");

    public static readonly Outfit BoysBorderedTunic = new(
        "boysBorderedTunic", "Boy's bordered tunic",
        new(Sex.Male, [Race.Swiftborn], from: WealthLevel.Common, fromAge: 5, toAge: 15),
        main: Color.White,
        description: "A knee-length tunic of white wool with short sleeves, belted at the waist, with a narrow border in {accent} at the hem and the neck. Below: sandals.",
        lore: "The son of a citizen wears the white tunic until he is given the toga before the magistrates. The border is his father's color and carries no office. He is expected to keep it clean and never does.");

    // Armour: more kinds than mail, the padded coat and the lamellar coat
    public static readonly Outfit ScaleShirtAndCrestedHelm = new(
        "scaleShirtAndCrestedHelm", "Scale shirt and crested helm",
        new(races: [Race.Swiftborn, Race.SaltroadFolk], vocations: [Vocation.Soldier, Vocation.Guard]),
        description: "Sleeveless shirt of small overlapping bronze scales sewn to a linen backing, with broad shoulder flaps tied down at the chest, over a short-sleeved {main} tunic, and a bronze helmet with cheek plates and a stiff {accent} horsehair crest. Below: a skirt of hanging leather strips to mid-thigh, bare knees and bronze shin guards.",
        lore: "The armour of the citizen levies of the warm coasts and of the gate guards of the salt-road cities. The scales are polished with sand and oil before every muster, since a dull shirt is fined. The crest is dyed in the color of the company, and it is the first thing an enemy aims at.");

    public static readonly Outfit BrigandineAndSallet = new(
        "brigandineAndSallet", "Brigandine and sallet",
        new(races: RaceGroups.Trades, from: WealthLevel.Common, vocations: [Vocation.Soldier, Vocation.Guard]),
        fabrics: [Fabric.Canvas, Fabric.Velvet],
        description: "Close-fitting sleeveless jacket of {main} {fabric} studded all over with rows of small brass rivet heads, which hold iron plates on the inside, buckled down the front over padded sleeves, with a mail collar at the throat and a rounded iron helmet with a long tail at the nape. Below: a short skirt of the same riveted cloth and {accent} hose.",
        lore: "The armour of a paid company and of the better guard of a town. The plates are hidden under the cloth, so the wearer looks dressed and not armed, and councils like that at their gates. An armourer sells the same coat in canvas to a sergeant and in velvet to the captain.");

    public static readonly Outfit PlateHarness = new(
        "plateHarness", "Plate harness",
        new(races: RaceGroups.Midland, from: WealthLevel.Rich, vocations: [Vocation.Noble, Vocation.Soldier]),
        description: "Full armour of polished steel plate: a rounded breastplate, a plate collar at the throat, layered shoulder plates and jointed arm pieces, a {main} silk sash tied across the chest, and a visored helmet open at the face with a {accent} plume on its crown. Below: a skirt of steel hoops, plate legs and pointed steel shoes.",
        lore: "A harness is made for one body by a master who measures every limb, and it costs more than the village that pays for it. Its owner grows fat at his peril. It takes a squire to put it on, and the same squire to get it out of a ditch.");

    public static readonly Outfit BoiledLeatherCuirass = new(
        "boiledLeatherCuirass", "Boiled leather cuirass",
        new(races: [.. RaceGroups.Trades, Race.SaltroadFolk, Race.Halfling, Race.Gnome], to: WealthLevel.Common, vocations: [Vocation.Bandit, Vocation.Guard, Vocation.Soldier]),
        main: Color.Brown,
        description: "Stiff breastplate of dark brown leather hardened in hot wax, moulded to the chest and buckled at the sides, with layered leather shoulder caps, over a rough shirt with a {accent} scarf at the neck, and a leather cap sewn with iron strips. Below: a wide belt, patched breeches and worn boots.",
        lore: "The armour of those who cannot pay for iron: caravan guards, village watchmen and those they are hired against. Leather boiled in wax turns a knife and a spent arrow, and it does not rust in the rain. It can also be eaten in a siege, and has been.");

    public static readonly Outfit RingHauberkAndMaskedHelm = new(
        "ringHauberkAndMaskedHelm", "Ring hauberk and masked helm",
        new(races: [Race.Dwarf], vocations: [Vocation.Soldier, Vocation.Guard]),
        main: Color.Grey,
        description: "Heavy shirt of riveted iron rings under a broad collar of overlapping steel plates that covers both shoulders, and a round steel helm with a face mask of worked steel, the braids of the beard or the hair drawn out below it. Below: the shirt reaches the knee, with a broad belt, an axe hung from it, and iron-shod boots.",
        lore: "A Dwarf hold arms its guard from its own forges, and no ring of the shirt is bought. Each ring is closed with a rivet, and an apprentice closes ten thousand of them before touching anything else. The mask is the face of the founder of the clan, so an enemy meets the same Dwarf at every gate.");

    public static readonly Outfit LeafScaleCoat = new(
        "leafScaleCoat", "Leaf-scale coat",
        new(races: [Race.Elf], vocations: [Vocation.Soldier, Vocation.Guard]),
        main: Color.ForestGreen, accent: Color.Grey,
        description: "Hip-length coat of small leaf-shaped scales of hardened leather, each stained a dull green or brown and laced so that they overlap like the leaves of a branch, under a hooded cloak mottled in grey, with a tall narrow helm of dark bronze without crest or shine. Below: a bow case at the hip, close hose and soft boots.",
        lore: "Elves who keep a border wear armour that makes no sound and throws no light. The scales are cut and stained one by one, and a coat is a winter's work for two. Those who have fought Elves say they never saw the armour, and those who traded with them were not shown it.");

    public static readonly Outfit QuiltedCottonArmour = new(
        "quiltedCottonArmour", "Quilted cotton armour",
        new(races: [Race.Sunlanders, Race.Rainkeepers], vocations: [Vocation.Soldier, Vocation.Guard]),
        description: "Thick sleeveless coat of {main} cotton quilted in a diamond pattern and stuffed with kapok, with a high padded collar, bare arms with broad leather bands at the wrists, and a quilted cap wound round with a {accent} cloth. Below: the coat hangs to the knee over a short waist cloth, the legs and feet bare.",
        lore: "In the hot lands iron cooks its wearer before the enemy arrives, so the soldiers of the Sunlander kings and of the Rainkeeper courts wear quilted cotton. A good coat stops an arrow and can be swum in. The horsemen quilt their horses in the same cloth, and a charge of them looks like bedding gone to war.");

    // Light dress of grown women: all of it from 18
    public static readonly Outfit SlipDress = new(
        "slipDress", "Slip dress",
        new(Sex.Female, [.. RaceGroups.Midland, Race.Swiftborn], from: WealthLevel.Common, fromAge: 18, toAge: 45),
        fabrics: [Fabric.Linen, Fabric.FineLinen, Fabric.Silk],
        description: "Thin dress of {main} {fabric} cut on the slant so that it clings and falls straight, hung from two narrow ribbon straps, the neckline low and edged with a finger's width of {accent} lace, the shoulders, the arms and the upper back bare. Below: the dress skims the hips and ends at mid-calf, over thin slippers.",
        lore: "It began as the shift worn under a court gown. One hot summer the young women of a city left the gown at home, and the preachers have not recovered. It is silk for those who can pay and fine linen for the rest, and the mother who forbids it wore one.");

    public static readonly Outfit BreastBandAndShortSkirt = new(
        "breastBandAndShortSkirt", "Breast band and short skirt",
        new(Sex.Female, [Race.Swiftborn, Race.Sunlanders], fromAge: 18, toAge: 35, married: false),
        fabrics: [Fabric.Hemp, Fabric.Linen, Fabric.Cotton, Fabric.FineLinen, Fabric.Silk],
        description: "A soft band of {main} {fabric} bound close around the breasts and tied between them, with thin cords over the shoulders, the shoulders, the arms and the whole midriff bare. Below: a very short {accent} wrap skirt slung low on the hips and ending high on the thigh, bare legs and sandals.",
        lore: "The dress of young unmarried women in the hot towns, for the ball court, the bath and the evening walk along the harbour. It was the dress of gymnasts first, and still says that its wearer can run. It is put away at the wedding, and the old say that it has grown shorter every year since their own.");

    public static readonly Outfit CroppedBodiceAndShortSkirt = new(
        "croppedBodiceAndShortSkirt", "Cropped bodice and short skirt",
        new(Sex.Female, [Race.Rainkeepers, Race.SaltroadFolk], fromAge: 18, toAge: 40),
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton, Fabric.Silk],
        description: "Short tight bodice of {main} {fabric} with cap sleeves and a deep round neck, ending just under the bust, so that the midriff is bare to the hips. Below: a short pleated {accent} skirt tied at the hip and ending above the knee, with bare legs.",
        lore: "The bodice is the one worn under a draped cloth, and in the wet heat the young leave the cloth off. Dancers wore it so first, and then the girls who watched them. A grandmother calls it half a dress, and sews it for her granddaughter all the same.");

    public static readonly Outfit HalterTopAndShortSkirt = new(
        "halterTopAndShortSkirt", "Halter top and short skirt",
        new(Sex.Female, [Race.SaltroadFolk, Race.Sunlanders], fromAge: 18, toAge: 40),
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton, Fabric.Silk],
        description: "A triangle of {main} {fabric} tied behind the neck and again across the bare back, covering the chest and leaving the shoulders, the arms, the back and the sides open, with a {accent} beaded cord at the throat. Below: a short wrap skirt of the same cloth knotted at one hip, bare legs and sandals.",
        lore: "One square of cloth and two knots: it is the coolest dress there is, and the cheapest. Market girls and water carriers wear it in plain cotton, and the daughters of rich houses in silk. It is tied by a sister or a friend, since nobody can reach the second knot alone.");

    public static readonly Outfit BeadNetDress = new(
        "beadNetDress", "Bead-net dress",
        new(Sex.Female, [Race.SaltroadFolk], from: WealthLevel.Comfortable, fromAge: 18, toAge: 45),
        description: "An open net of {main} glazed beads strung in a diamond mesh, hung from a beaded collar and two shoulder straps, over a sheath of white linen so sheer that the skin shows through it. Below: the net follows the body to the calf, with a fringe of {accent} shell beads along its hem.",
        lore: "The feast dress of the hot river towns. A beadmaker strings the net over a month, and it is worn perhaps ten times in a life. The linen under it is the kind called woven air, and a jealous husband is told that his wife is, after all, wearing two dresses.");

    public static readonly Outfit LaceBlouseAndSarong = new(
        "laceBlouseAndSarong", "Lace blouse and sarong",
        new(Sex.Female, [Race.Rainkeepers], from: WealthLevel.Common, fromAge: 18),
        description: "Long-sleeved open-fronted blouse of sheer {main} lace, embroidered with flowers along its edges and closed at the chest with three small linked brooches, over a wound breast cloth that shows through it. Below: a patterned {accent} cloth wrapped as an ankle-length skirt.",
        lore: "The blouse of the women of the wet coasts when they dress up: thin enough for the heat and covered enough for a temple. The lace is worked by hand, and its flowers are chosen by the wearer. The three brooches are a wedding gift, and are pawned and redeemed many times in a marriage.");

    public static readonly Outfit GauzeGown = new(
        "gauzeGown", "Gauze gown",
        new(Sex.Female, [Race.Swiftborn, Race.Sunlanders], from: WealthLevel.Comfortable, fromAge: 18),
        description: "A loose gown of {main} silk gauze so fine that the lines of the body show through it, gathered on each shoulder with a small gold pin and falling open down the arms, over a narrow band of cloth at the breast, with a {accent} ribbon tied under the bust. Below: the gauze floats to the ankle over a short underskirt.",
        lore: "The gauze comes up the trade roads from one island, where it is woven so thin that a whole gown can be drawn through a ring. Moralists write that a woman in it is dressed in mist. Their wives order it by the bolt, since nothing else is bearable at midsummer.");

    // Of the courtesan: all of it from 18
    public static readonly Outfit CourtesansLacedGown = new(
        "courtesansLacedGown", "Courtesan's laced gown",
        new(Sex.Female, RaceGroups.Trades, vocations: [Vocation.Courtesan], fromAge: 18),
        accent: Color.Yellow,
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.FineWool, Fabric.Silk, Fabric.Velvet],
        description: "Gown of {main} {fabric} with a low square neckline and a bodice laced tight down the front over a thin shift that is left open at the throat, the sleeves slipped off the shoulders, and a yellow ribbon tied in a bow around the upper arm. Below: a full skirt slit on one side to the thigh.",
        lore: "A town makes the trade wear a mark, and here it is the yellow ribbon. The women have made a fashion of it: it is tied in a bow, and merchants' daughters have to be forbidden it. The gown is bought on credit from the keeper of the house, and that debt is the lock on the door.");

    public static readonly Outfit CourtesansVeilAndCoinBelt = new(
        "courtesansVeilAndCoinBelt", "Courtesan's veil and coin belt",
        new(Sex.Female, [Race.SaltroadFolk, Race.Sunlanders, Race.Rainkeepers], vocations: [Vocation.Courtesan], fromAge: 18),
        description: "A short fitted {main} silk bodice that leaves the shoulders and the midriff bare, a sheer {accent} veil pinned in the hair and drawn across the lower face, kohl around the eyes, and gold rings above the elbows. Below: a belt of small gold coins low on the hips, over a long skirt of thin silk panels that part at each step.",
        lore: "The coins of the belt are her own savings, worn where everyone can count them, since a companion who looks poor is paid as one. The veil hides nothing and is not meant to. In the salt-road cities the best of them are poets, and are invited for the verses.");

    public static readonly Outfit CourtesansFrontTiedRobes = new(
        "courtesansFrontTiedRobes", "Courtesan's front-tied robes",
        new(Sex.Female, [Race.CanalFolk], vocations: [Vocation.Courtesan], fromAge: 18),
        description: "Layered robes of patterned {main} silk worn slipped back from the neck, so that the nape and the tops of the shoulders are bare, the face painted white with red at the lips, and a dozen long pins in the hair. Below: a wide {accent} sash tied in a great knot at the front, a trailing padded hem and high wooden clogs.",
        lore: "A wife ties her sash at the back. A woman of the pleasure quarter ties hers at the front, and that knot is all the mark the law asks for. The highest of them choose their guests, and a minister may be refused three times before he is poured a cup.");

    public static readonly Outfit CompanionsOpenShirt = new(
        "companionsOpenShirt", "Companion's open shirt",
        new(Sex.Male, [.. RaceGroups.Trades, Race.SaltroadFolk], vocations: [Vocation.Courtesan], fromAge: 18),
        description: "Loose shirt of fine {main} silk left unlaced to the breastbone, the sleeves full and the cuffs turned back, a single gold earring and scented oil in the hair. Below: a {accent} sash wound twice around the waist, close-cut breeches and soft low boots.",
        lore: "A man who is paid for his company dresses as if he had just risen from a rich table and expects to be asked back. The open shirt is the mark of the trade in towns that lay down no mark. He is expected to dance, to carry a tune and to have forgotten every name by morning.");

    // Of the singers and the dancers
    public static readonly Outfit DancersBellsAndFlaredSkirt = new(
        "dancersBellsAndFlaredSkirt", "Dancer's bells and flared skirt",
        new(Sex.Female, [Race.Rainkeepers, Race.SaltroadFolk, Race.Sunlanders], vocations: [Vocation.Entertainer], fromAge: 18),
        description: "A short close bodice of {main} silk with a bare midriff, a long {accent} scarf looped over both arms, flowers pinned in the hair and rows of thin bangles to the elbow. Below: a full skirt of many panels that stands out in a circle when she turns, and bands of small brass bells tied around each ankle.",
        lore: "A dancer's skirt is cut from a full circle of cloth, and the turn is what it is for. The bells are tied on by her teacher before the first dance in public, and she touches them to her brow before each one after. Among the Rainkeepers a temple dancer is wed to the god, and dances at no wedding but her own.");

    public static readonly Outfit SingersTrailingSleeveGown = new(
        "singersTrailingSleeveGown", "Singer's trailing-sleeve gown",
        new(Sex.Female, RaceGroups.Trades, vocations: [Vocation.Entertainer]),
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.FineWool, Fabric.Silk, Fabric.Velvet],
        description: "Close-fitting gown of {main} {fabric} with a wide neckline that shows the collarbones, long sleeves that are tight to the elbow and then fall open in trailing points lined with {accent}, and a narrow ribbon around the throat. Below: a long skirt with a short train, gathered in one hand.",
        lore: "A singer hired for a hall dresses to be seen from the far end of it by candlelight. The gown is the gift of a patron, cut down from a lady's, and the sleeves are let fall at the high note. She owns one, and it has sung at more weddings than the priest.");

    public static readonly Outfit SleeveDancersRobe = new(
        "sleeveDancersRobe", "Sleeve dancer's robe",
        new(Sex.Female, [Race.CanalFolk], vocations: [Vocation.Entertainer]),
        description: "A light cross-collared robe of {main} silk with sleeves three times the length of the arm, of thin white silk that hangs to the floor when she stands and is thrown in arcs when she dances, the hair pinned high with flowers. Below: a high-tied {accent} skirt that pools at the feet, and a long sash.",
        lore: "The dance of the Canal folk is done with the sleeves, which are thrown, caught and let fall like water, while the feet hardly move. A girl trains with weighted sleeves for five years before she is given silk. At a great feast forty of them dance at once, and no sleeve touches another.");

    // Light dress of grown Catfolk women, cut for the tail: all of it from 18
    public static readonly Outfit TailSlitSlipDress = new(
        "tailSlitSlipDress", "Tail-slit slip dress",
        new(Sex.Female, [Race.Catfolk], from: WealthLevel.Common, fromAge: 18, toAge: 45),
        description: "Thin dress of {main} silk hung from two narrow straps that cross over the bare back, the neckline low, the shoulders and the arms bare, and the head and the ears uncovered. Below: the dress falls close to mid-calf, with a slit at the back edged in {accent} ribbon that the tail passes through.",
        lore: "Catfolk women took the slip dress from the warm-coast towns and had it cut again, since a dress that traps the tail silences half of what its wearer says. The slit is hung so that it neither gapes nor pinches, and that is most of the price. The ribbon at its edge is tied by the wearer and by nobody else.");

    public static readonly Outfit TiedTopAndTailKnotSkirt = new(
        "tiedTopAndTailKnotSkirt", "Tied top and tail-knot skirt",
        new(Sex.Female, [Race.Catfolk], fromAge: 18, toAge: 40),
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton, Fabric.Silk],
        description: "A short top of {main} {fabric} tied behind the neck and across the back, leaving the shoulders, the arms and the midriff bare, the head and the ears uncovered. Below: a short {accent} wrap skirt slung low on the hips and knotted at the back above the tail, with bare legs.",
        lore: "The dress of young Catfolk in the heat, made for climbing and for running on roofs. The skirt is knotted above the tail and not slit, so that one pull frees it when it catches. Rope dancers wear it on the rope, and half the street wears it the week after a troupe has passed.");

    public static readonly Outfit SheerRobeAndTailRibbon = new(
        "sheerRobeAndTailRibbon", "Sheer robe and tail ribbon",
        new(Sex.Female, [Race.Catfolk], from: WealthLevel.Comfortable, fromAge: 18),
        description: "A loose open robe of sheer {main} gauze with wide short sleeves, over a narrow band of cloth at the breast, tied under the bust with a {accent} cord, the head and the ears uncovered. Below: the gauze falls to the ankle over a short underskirt and is slit at the back for the tail, which wears a {accent} ribbon near its tip.",
        lore: "The feast dress of a Catfolk house that has done well. The gauze is thin enough that the set of the shoulders can still be read through it, and a dress that hid them would be taken for a lie. The ribbon is worn at feasts only, and a tail that wears one is not to be touched.");

    // More everyday dress for the races that had one outfit: by sex, by wealth and by age
    public static readonly Outfit DuskGreyHallRobe = new(
        "duskGreyHallRobe", "Dusk-grey hall robe",
        new(races: [Race.Elf], from: WealthLevel.Comfortable, fromAge: 18),
        main: Color.Grey, accent: Color.Silver,
        description: "Floor-length robe of fine dusk-grey wool with long narrow sleeves and a high plain neck, closed down the front with small silver clasps shaped like buds, and a thin silver cord around the brow. Below: a narrow girdle of plaited grey cord, the robe falling straight to the feet.",
        lore: "What an Elf wears under a roof, where there is nothing to be hidden from. The clasps are the only metal, and they are dulled on purpose so that they take the light of a hall and not of the sun. A guest who asks who wove the robe is told a name three hundred years old.");

    public static readonly Outfit ForagersShortTunic = new(
        "foragersShortTunic", "Forager's short tunic",
        new(races: [Race.Elf], to: WealthLevel.Common, fromAge: 5),
        main: Color.Brown, accent: Color.Olive,
        description: "Sleeveless tunic of bark-brown linen, laced at each shoulder and open at the sides for reach, the arms bare with a soft leather guard on one wrist, and a net bag slung across the chest. Below: an olive sash, the tunic ending at mid-thigh over short hose, and bare feet.",
        lore: "The dress of the Elves who gather, snare and tend the trees, which is most of them. It is dyed with walnut husk, the one dye that every household makes. They go barefoot by choice, and say that a boot is a way of not listening.");

    public static readonly Outfit RiverSilkGown = new(
        "riverSilkGown", "River-silk gown",
        new(Sex.Female, [Race.Elf], from: WealthLevel.Common, fromAge: 13),
        description: "Sleeveless gown of soft silk in a smoky, dulled {main}, gathered at each shoulder with a knot and cut straight across the collarbones, a long scarf of grey gauze around the neck and trailing down the back. Below: a low girdle of {accent} cord knotted at the hip, the gown falling in close folds to the ankle.",
        lore: "The silk is spun from the cocoons of a river moth and is never boiled, so it keeps the color of dusk whatever dye is laid on it. An Elf woman wears it from the year she is counted grown. It is washed in running water only, and humans who buy one find out why.");

    public static readonly Outfit CloseJerkinAndLongHose = new(
        "closeJerkinAndLongHose", "Close jerkin and long hose",
        new(Sex.Male, [Race.Elf], fromAge: 13),
        description: "Close-fitting jerkin of soft suede in a dulled {main}, fastened on the left side with horn toggles, over a grey shirt with narrow sleeves and a standing collar. Below: a narrow belt with a long knife, close {accent} hose and soft boots laced to the knee.",
        lore: "The everyday dress of Elf men who are not in the woods that day. It is cut close so that nothing catches on a branch, out of a habit older than the houses it is worn in. The toggles are carved by the wearer, and a man with plain ones is still young.");

    public static readonly Outfit FeastCoatAndGoldChain = new(
        "feastCoatAndGoldChain", "Feast coat and gold chain",
        new(races: [Race.Dwarf], from: WealthLevel.Comfortable, fromAge: 18),
        description: "Long open coat of heavy {main} velvet with square gold buttons and a deep collar of {accent} fur, over a shirt of fine linen, with a thick gold chain laid across the chest from shoulder to shoulder. Below: a broad belt with a worked gold buckle, the coat to the knee, and polished boots.",
        lore: "A Dwarf who has done well wears the proof at the feast table, and nowhere else. The chain gains a link for every contract kept, and it is weighed at the funeral. Men and women wear the same coat and the same number of buttons, which the hold lays down.");

    public static readonly Outfit LeatherCapAndWorkSmock = new(
        "leatherCapAndWorkSmock", "Leather cap and work smock",
        new(races: [Race.Dwarf], to: WealthLevel.Common, fromAge: 5),
        main: Color.Cream, accent: Color.Brown,
        description: "Round cap of brown leather with the ear flaps tied up, and a loose smock of thick undyed wool with the sleeves rolled above the elbow, a rag around the neck against the dust. Below: a rope belt with a water flask, patched trousers and clogs with iron rims.",
        lore: "The dress of the Dwarves who haul, sweep and stoke: every hold has more of them than it has smiths. The cap is boiled leather and has turned many a falling stone. A hauler who is given a tool belt burns the rope one that same night.");

    public static readonly Outfit QuiltedHallVest = new(
        "quiltedHallVest", "Quilted hall vest",
        new(races: [Race.Dwarf], fromAge: 13),
        description: "Sleeveless quilted vest of {main} wool stitched in a lattice pattern and buttoned to the neck with horn buttons, over a full-sleeved {accent} shirt gathered at the wrists. Below: a plain belt, and thick trousers tucked into felt house boots.",
        lore: "What a Dwarf wears at home in the hall, with the tool belt on its peg by the door. The lattice is the pattern of the clan, and children learn to read a stranger's vest before they learn letters. Felt boots are for stone floors, and are never worn past the gate.");

    public static readonly Outfit ApronDressAndStrawBonnet = new(
        "apronDressAndStrawBonnet", "Apron dress and straw bonnet",
        new(Sex.Female, [Race.Halfling], fromAge: 5),
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.FineWool, Fabric.Velvet],
        description: "Full-sleeved blouse of white linen under a laced bodice of {main} {fabric}, and a straw bonnet with a {accent} ribbon tied under the chin, curls escaping at the sides. Below: a wide skirt to the calf under a flowered apron with two deep pockets, and striped stockings.",
        lore: "The everyday dress of Halfling women and girls. The apron pockets hold a day: seed, string, a heel of bread and the shoe of somebody else's child. A new ribbon on the bonnet is noticed by the whole lane before noon.");

    public static readonly Outfit ShirtSleevesAndBraces = new(
        "shirtSleevesAndBraces", "Shirt sleeves and braces",
        new(Sex.Male, [Race.Halfling], to: WealthLevel.Common, fromAge: 5),
        description: "Collarless shirt of checked {main} cotton with the sleeves rolled, a spotted {accent} kerchief knotted at the neck, and a soft cloth cap pushed back. Below: broad braces holding up corduroy breeches buckled at the knee, and thick wool stockings.",
        lore: "The dress of a Halfling at work in the garden or the mill, with the waistcoat hung on a fence post until supper. The kerchief wipes the brow, wraps the lunch and waves down the carter. A Halfling who goes to market without the waistcoat is assumed to have pawned it.");

    public static readonly Outfit BrassButtonedTailCoat = new(
        "brassButtonedTailCoat", "Brass-buttoned tail coat",
        new(Sex.Male, [Race.Halfling], from: WealthLevel.Comfortable, fromAge: 18),
        description: "Cut-away coat of fine {main} broadcloth with two rows of brass buttons and a velvet collar, over a {accent} waistcoat and a white neckcloth tied in a soft bow. Below: pale breeches, white stockings and buckled shoes polished to a shine.",
        lore: "The coat of a Halfling of substance: a miller, a brewer, a mayor. It is worn to weddings, to the assizes and to any dinner of more than three courses. Its tails are cut short, so that the wearer can sit down at once.");

    public static readonly Outfit FloweredShawlAndFullSkirt = new(
        "floweredShawlAndFullSkirt", "Flowered shawl and full skirt",
        new(Sex.Female, [Race.Halfling], from: WealthLevel.Common, fromAge: 18),
        description: "A large fringed shawl of {main} wool printed with flowers, crossed over the chest and pinned with a round brooch, over a high-necked blouse with a lace collar, the hair pinned up under a small lace cap. Below: a full {accent} skirt over several petticoats, and buttoned boots.",
        lore: "A Halfling woman is given her shawl when she sets up house, and its flowers are those of the garden she left. It goes to market, to the temple and to every sickbed in the lane. The number of petticoats is nobody's business and everybody's guess.");

    public static readonly Outfit HideSkirtAndToothStrings = new(
        "hideSkirtAndToothStrings", "Hide skirt and tooth strings",
        new(Sex.Female, [Race.Orc], fromAge: 13),
        main: Color.Brown,
        description: "A band of raw hide laced tight across the chest, the shoulders, the arms and the belly bare and marked with scars, and strings of teeth and claws around the neck. Below: a hide skirt cut into strips for running, a knife belt, and bare legs wrapped at the shin.",
        lore: "Orc women fight, and dress for it as the men do, but the teeth they wear are counted differently: one for each child raised to its first raid. A woman with a long string is given the first cut of the meat. Nobody jokes about the string.");

    public static readonly Outfit BareChestAndWarHarness = new(
        "bareChestAndWarHarness", "Bare chest and war harness",
        new(Sex.Male, [Race.Orc], fromAge: 13),
        main: Color.Brown, accent: Color.Grey,
        description: "Bare scarred chest crossed by two wide straps of thick hide joined at the breastbone with an iron ring, a fur thrown over one shoulder, and bands of hide around the upper arms. Below: a wide belt hung with trophies, a hide kilt and heavy sandals.",
        lore: "The harness carries what the hands will need and leaves the scars in view, since an Orc is read by them. The iron ring is the first iron that was taken. In camp the harness is all that is worn above the belt, in any weather.");

    public static readonly Outfit FurMantleAndBoneClasp = new(
        "furMantleAndBoneClasp", "Fur mantle and bone clasp",
        new(races: [Race.Orc], from: WealthLevel.Comfortable, fromAge: 18),
        main: Color.Brown, accent: Color.Grey,
        description: "A heavy mantle of dark brown fur from a single great beast, the paws crossed on the chest and held by a clasp of carved bone, over a jerkin of stitched hide, with a collar of iron rings at the throat. Below: a belt of linked plates taken from many armours, hide breeches and boots.",
        lore: "The mantle is the skin of something the wearer killed alone, and no other may be worn. A chief who grows too old to hunt wears the same mantle until it is bald. The belt is added to after every fight, and an old one drags on the ground.");

    public static readonly Outfit CampSmockAndSootApron = new(
        "campSmockAndSootApron", "Camp smock and soot apron",
        new(races: [Race.Orc], to: WealthLevel.Common, fromAge: 13),
        main: Color.Grey, accent: Color.Brown,
        description: "A rough sleeveless smock of sacking, grey with ash, the arms bare and marked with small burns, and a rag bound around the brow. Below: an apron of scorched brown hide, a cord belt and bare feet.",
        lore: "Somebody keeps the fires, guts the kill and mends the hide while the others raid, and this is what they wear. They have taken no iron, or have lost the right to show it. A camp that treats them badly eats badly, and the old chiefs know it.");

    public static readonly Outfit WorkshopApronAndSleeveGuards = new(
        "workshopApronAndSleeveGuards", "Workshop apron and sleeve guards",
        new(races: [Race.Gnome], fromAge: 13),
        description: "A bib apron of stiff {main} canvas with a row of narrow tool pockets across the chest, over a shirt with black sleeve guards from wrist to elbow, a pencil behind one ear and a lens on a brass arm strapped to the brow. Below: {accent} breeches and soft indoor shoes.",
        lore: "The coat of many pockets is for the street. At the bench a Gnome wears the apron, since a coat sleeve has ruined more fine work than any error has. The sleeve guards are black so that ink and oil do not show.");

    public static readonly Outfit LongGownAndSkullCap = new(
        "longGownAndSkullCap", "Long gown and skull cap",
        new(races: [Race.Gnome], from: WealthLevel.Comfortable, fromAge: 30),
        description: "A long loose gown of {main} wool with wide ink-stained cuffs and a fur collar, a close round cap of {accent} velvet on the crown of the head, and spectacles pushed up onto the brow. Below: the gown falls to the slippers, with one large pocket sagging under the weight of a book.",
        lore: "A Gnome who has stopped making things and started explaining them changes the coat for the gown. One pocket is enough for someone who sends others to fetch. The young say that the gown is where good hands go to die, and wear it gladly when their time comes.");

    public static readonly Outfit HolidayJacketAndStripedStockings = new(
        "holidayJacketAndStripedStockings", "Holiday jacket and striped stockings",
        new(races: [Race.Gnome], fromAge: 5),
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.FineWool, Fabric.Velvet],
        description: "A short tight jacket of bright {main} {fabric} with a double row of tin buttons, over a white shirt with a wide collar, and a tall pointed felt hat. Below: knee breeches, stockings striped in {accent} and white, and buckled shoes.",
        lore: "On a holiday a Gnome leaves the tools at home, which takes some effort, and dresses in the brightest cloth the house owns. The tin buttons are cast by the children. The stripes run the same way on every leg of a family, and feuds have started over less.");

    public static readonly Outfit FeltVestAndLooseShirt = new(
        "feltVestAndLooseShirt", "Felt vest and loose shirt",
        new(races: [Race.GrassRiders], fromAge: 5),
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.Silk],
        description: "A sleeveless vest of thick white felt edged with {accent} braid, open at the front over a loose collarless shirt of {main} {fabric} with wide sleeves, and a small round cap. Below: wide trousers tucked into soft boots with upturned toes.",
        lore: "The summer dress of the steppe, when the long coat is rolled behind the saddle. The felt is beaten by the whole camp in one day, from the spring shearing. Children wear the vest from the day they can sit a horse, which is before they can walk far.");

    public static readonly Outfit FeastCoatAndTallHeaddress = new(
        "feastCoatAndTallHeaddress", "Feast coat and tall headdress",
        new(Sex.Female, [Race.GrassRiders], from: WealthLevel.Comfortable, fromAge: 18),
        description: "A tall headdress of {accent} cloth over a frame, hung with strings of coral and silver that fall past the shoulders, and a long coat of {main} silk brocade with high padded shoulders and deep cuffs that cover the hands. Below: a silver belt hung with a needle case and a fire steel, the coat sweeping the ground.",
        lore: "A woman of a rich camp wears her family's herds on her head: the silver was sheep once. The headdress is so tall that the door of a tent is cut for it. It is put on for feasts and for guests, and a guest who comes unannounced waits outside until it is.");

    public static readonly Outfit WrestlersOpenJacket = new(
        "wrestlersOpenJacket", "Wrestler's open jacket",
        new(Sex.Male, [Race.GrassRiders], fromAge: 16, toAge: 45),
        fabrics: [Fabric.CoarseWool, Fabric.Cotton, Fabric.Silk],
        description: "A short tight jacket of {main} {fabric} that covers only the shoulders and the arms and leaves the whole chest bare, tied across the belly with a cord, and a pointed cap with a knot on top. Below: tight short breeches of {accent} cloth and heavy boots with upturned toes.",
        lore: "Wrestling is one of the three skills of a man on the grass, and the young wear its jacket on any day they hope to be challenged. The chest is open, the story goes, since the year a woman won the great contest in disguise. The loser holds the winner's cap.");

    public static readonly Outfit SheepskinGreatcoat = new(
        "sheepskinGreatcoat", "Sheepskin greatcoat",
        new(races: [Race.GrassRiders], fromAge: 13),
        main: Color.Cream, accent: Color.Brown,
        description: "A huge coat of sheepskin worn wool inward, its pale hide stitched in brown along the seams, with a collar that stands above the ears and sleeves long enough to cover the hands, and a fur hat with ear flaps. Below: the coat hangs to the ankle and is slit behind for the saddle, over felt boots.",
        lore: "The winter coat of the herders who stay out with the animals. A rider can sleep in it in the snow, and at dawn the horse is found by its steam. It takes eight sheepskins, and smells of all of them.");

    public static readonly Outfit NeckTiedFrontCloth = new(
        "neckTiedFrontCloth", "Neck-tied front cloth",
        new(Sex.Female, [Race.Noonfolk], fromAge: 13),
        fabrics: [Fabric.Hemp, Fabric.Linen, Fabric.Cotton, Fabric.FineLinen, Fabric.Silk],
        description: "A long panel of {main} {fabric} hung from a thin cord around the neck and covering the front of the body, held at the waist by a second cord, so that the shoulders and the whole back are bare to the sun. Below: the panel joins a wrap at the hips that falls to the calf, with a {accent} hem.",
        lore: "Noonfolk women who live among other peoples cover the front and nothing else. The cords are thin on purpose, since a strap casts a shadow. It is a dress made of one courtesy and one refusal.");

    public static readonly Outfit ShortKiltAndToolSling = new(
        "shortKiltAndToolSling", "Short kilt and tool sling",
        new(races: [Race.Noonfolk], to: WealthLevel.Common, fromAge: 5),
        fabrics: [Fabric.Hemp, Fabric.Linen],
        description: "Nothing worn above the waist: the chest, the shoulders and the back bare, with a cord at the neck holding a small pouch against the breastbone. Below: a short kilt of rough {main} {fabric} above the knee, and a sling for tools hung at the hip, never across the back.",
        lore: "The dress of the Noonfolk who work the fields at midday, when everyone else has gone in. Nothing is ever carried on the back: a load goes on the head or the hip. A porter of another people who offers a back basket has made an indecent suggestion.");

    public static readonly Outfit SplitSkirtAndBeadBelt = new(
        "splitSkirtAndBeadBelt", "Split skirt and bead belt",
        new(races: [Race.Noonfolk], from: WealthLevel.Comfortable, fromAge: 18),
        description: "Nothing above the waist but a wide flat collar of {accent} beads that lies on the chest and leaves the shoulders and the back bare, the skin oiled to a shine. Below: a broad belt of many strands of beads low on the hips, over a long {main} skirt split at both sides to the thigh.",
        lore: "A Noonfolk of a rich house shows it below the waist and on the chest, where the sun is not needed. The oil is pressed from a seed they grow for nothing else, and it is said to let more light in. The skirt is split so that the legs take the sun when the wearer sits.");

    public static readonly Outfit CloseJacketAndNarrowTrousers = new(
        "closeJacketAndNarrowTrousers", "Close jacket and narrow trousers",
        new(races: [Race.Widegaze], fromAge: 5),
        fabrics: [Fabric.Hemp, Fabric.Linen, Fabric.Wool, Fabric.FineWool],
        description: "A short jacket of smooth {main} {fabric} buttoned close to the neck with flat covered buttons, the sleeves narrow and the collar low, without trim, and a close skull cap. Below: narrow trousers of the same cloth strapped under the foot, and plain shoes.",
        lore: "The working dress of the Widegaze, cut so that nothing flaps where they would see it. The buttons are covered in the same cloth so that they do not glint. To other peoples they look like a people in mourning, and they say that the others look like a washing line in the wind.");

    public static readonly Outfit FittedPlainGownAndFlatCap = new(
        "fittedPlainGownAndFlatCap", "Fitted plain gown and flat cap",
        new(Sex.Female, [Race.Widegaze], fromAge: 13),
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.FineWool],
        description: "A gown of plain {main} {fabric} fitted close from the neck to the hips, with tight sleeves to the wrist and a narrow standing collar, and a flat round cap pinned on the crown, well clear of the eyes. Below: the skirt falls straight and narrow to the ankle, without gathers.",
        lore: "The gown of a Widegaze woman has no fold that the wind can lift. It is cut by a tailor who stands behind the wearer and asks what she can see. The one vanity is the cloth itself, which is the finest plain weave made anywhere.");

    public static readonly Outfit SmoothLeatherCoat = new(
        "smoothLeatherCoat", "Smooth leather coat",
        new(races: [Race.Widegaze], from: WealthLevel.Comfortable, fromAge: 18),
        main: Color.Brown,
        description: "A long coat of smooth dark brown leather, waxed and without a seam across the shoulders, closed down the front with hidden hooks, with a low collar and no hat. Below: the coat falls straight to the calf over narrow trousers and high boots.",
        lore: "The coat of the Widegaze who keep watch for pay: lookouts, pilots and caravan scouts earn well. Leather does not stir in the wind, and a scout's coat is cut from one hide. The price of the hide is mentioned to guests in passing.");

    public static readonly Outfit NetSkirtAndShellBands = new(
        "netSkirtAndShellBands", "Net skirt and shell bands",
        new(Sex.Female, [Race.Shoalfolk], fromAge: 13),
        main: Color.Cream,
        description: "A band of soft pale fish skin tied across the breasts, a cord with a single shell at the throat, the shoulders and the arms bare and the hair slicked back wet. Below: a short skirt of knotted net hung with small shells over a loincloth, and a knife at the hip.",
        lore: "A Shoalfolk woman knots her own net skirt, and the knots are those of her mother's reef. It is worn ashore and taken off to dive. The shells on it are the first she brought up from each depth she has reached.");

    public static readonly Outfit SharkskinVestAndLoincloth = new(
        "sharkskinVestAndLoincloth", "Sharkskin vest and loincloth",
        new(races: [Race.Shoalfolk], fromAge: 13),
        main: Color.Grey,
        description: "An open sleeveless vest of rough grey sharkskin, the chest and the arms bare, with a cord at the neck holding a bone hook. Below: a plain loincloth and a belt of plaited kelp cord with a knife.",
        lore: "The vest is cut from a shark the wearer helped to land, and it is the only armour the reef asks for: coral cuts worse than teeth. Nobody wears one who has not been bitten or scraped. The young borrow one and are found out by their skin.");

    public static readonly Outfit ShoreWrapAndPearlCord = new(
        "shoreWrapAndPearlCord", "Shore wrap and pearl cord",
        new(races: [Race.Shoalfolk], from: WealthLevel.Comfortable, fromAge: 18),
        fabrics: [Fabric.Cotton, Fabric.FineCotton, Fabric.Silk],
        description: "A length of light {main} {fabric} bought from the shore people, wrapped once around the chest and tied on one shoulder, with a cord of small pearls wound twice around the neck. Below: the cloth hangs to the knee over a loincloth, with a {accent} sash, the feet bare.",
        lore: "A Shoalfolk who trades with the shore puts on a cloth for it, as one learns a few words of a customer's language. It is taken off at the waterline. The pearls are worn to remind the shore people who has what they want.");

    public static readonly Outfit GutskinSmock = new(
        "gutskinSmock", "Gutskin smock",
        new(races: [Race.Hoarkin], fromAge: 13),
        main: Color.Cream,
        description: "A hooded smock of pale seal gut sewn in horizontal bands, thin and half clear so that the skin shows through it, the hood drawn close around the face with a cord. Below: the smock hangs to the thigh over sealskin trousers and boots.",
        lore: "Gut weighs nothing and no water passes it, so a Hoarkin in a boat wears this and nothing under it. Grass is sewn into the seams and swells when it is wet. The other peoples of the coast wear it over fur, and stare.");

    public static readonly Outfit ShortSealskinVest = new(
        "shortSealskinVest", "Short sealskin vest",
        new(races: [Race.Hoarkin], fromAge: 5),
        main: Color.Grey,
        description: "A short sleeveless vest of grey sealskin, hair outward, open down the chest, the arms, the throat and the head bare in any weather. Below: sealskin trousers to the knee and bare feet, or boots on the ice.",
        lore: "In what a Hoarkin calls summer, and anyone else calls a mild winter, the coat is left at home. Children wear the vest all year. A visitor who offers a Hoarkin child a blanket is thanked politely and watched carefully.");

    public static readonly Outfit BirdSkinFeastShirt = new(
        "birdSkinFeastShirt", "Bird-skin feast shirt",
        new(races: [Race.Hoarkin], from: WealthLevel.Comfortable, fromAge: 18),
        main: Color.Black, accent: Color.White,
        description: "A shirt made of the skins of many sea birds sewn feather side out, glossy black across the shoulders and white down the chest, with a standing collar of white down, the hands and the head bare. Below: trousers of pale sealskin with dark bands, and boots.",
        lore: "A feast shirt takes sixty birds and one winter of sewing, and it is the only thing a Hoarkin wears for show. It is far too warm for them, so it is worn for the length of the feast and then hung up. A house is judged by how many hang on its wall.");

    public static readonly Outfit PanWorkersLoinWrap = new(
        "panWorkersLoinWrap", "Pan worker's loin wrap",
        new(races: [Race.Brinefolk], to: WealthLevel.Common, fromAge: 13),
        main: Color.Cream, accent: Color.Black,
        description: "Bare chest and shoulders crusted pale with salt, strips of linen bound around the forearms and the hands, a cloth tied over the hair, and a line of dark paint around each eye. Below: a short wrap of stiff undyed linen at the hips, and the shins bound in linen against the brine.",
        lore: "The dress of those who rake the pans. Brine cracks any skin in time, even theirs, so the hands and the shins are bound and the rest is left bare to dry. The bindings are boiled each night and are white by morning.");

    public static readonly Outfit BleachedTunicAndStiffApron = new(
        "bleachedTunicAndStiffApron", "Bleached tunic and stiff apron",
        new(races: [Race.Brinefolk], fromAge: 5),
        main: Color.White, accent: Color.Black,
        description: "A straight sleeveless tunic of linen bleached white, with a square neck, a folded cloth on the head, and a line of dark paint around each eye. Below: a stiff apron of doubled linen tied at the waist, the tunic to the knee, and sandals of plaited reed.",
        lore: "The everyday dress of the Brinefolk away from the pans, in the storehouses and the streets. Since no dye lasts, they compete in whiteness, and the bleaching grounds are guarded. A grey tunic is an insult to the house that sent its wearer out.");

    public static readonly Outfit PleatedWhiteRobeAndShellHem = new(
        "pleatedWhiteRobeAndShellHem", "Pleated white robe and shell hem",
        new(races: [Race.Brinefolk], from: WealthLevel.Comfortable, fromAge: 18),
        main: Color.White, accent: Color.Black,
        description: "A long robe of the finest white linen pressed into narrow pleats from the shoulders down, open-armed, with a collar of pale shell discs, and dark paint drawn long at the corner of each eye. Below: the robe falls to the feet, its hem sewn with a row of small shells that rattle.",
        lore: "The robe of a salt master, who owns pans and no longer rakes them. The pleats are set with brine and a hot stone, and hold until the next rain. The shells on the hem announce the wearer, and the rakers have time to look busy.");

    public static readonly Outfit BareArmedShiftAndCordBelt = new(
        "bareArmedShiftAndCordBelt", "Bare-armed shift and cord belt",
        new(Sex.Female, [Race.Hearthbloods], fromAge: 5),
        description: "A sleeveless shift of thin {main} linen with a deep neck and wide armholes, the shoulders and the arms bare and flushed, the hair tied up off the neck. Below: a {accent} cord belt and a hem at the knee, with bare legs and sandals.",
        lore: "Hearthblood women wear the thinnest cloth that can be woven, in snow as in summer. The armholes are cut wide to let the heat out. A weaver who makes linen fine enough is courted by every hall, and names her price.");

    public static readonly Outfit ShortKiltAndShoulderStrap = new(
        "shortKiltAndShoulderStrap", "Short kilt and shoulder strap",
        new(Sex.Male, [Race.Hearthbloods], fromAge: 5),
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.FineWool],
        description: "Bare chest and arms, one broad leather strap over the left shoulder holding a pouch at the hip, and a thong around the brow. Below: a short kilt of {main} {fabric} above the knee, with a {accent} border, and bare feet.",
        lore: "The working dress of Hearthblood men, who leave even the vest at home when there is wood to cut. Snow melts on their shoulders. The neighbours tell the season by whether steam rises from them.");

    public static readonly Outfit FeastKiltAndBronzeCollar = new(
        "feastKiltAndBronzeCollar", "Feast kilt and bronze collar",
        new(races: [Race.Hearthbloods], from: WealthLevel.Comfortable, fromAge: 18),
        description: "A broad flat collar of bronze plates lying on the bare chest and shoulders, bronze bands on both upper arms, and nothing else above the waist. Below: a long kilt of fine pleated {main} wool to the calf, held by a belt with a bronze disc, with a {accent} fringe at its hem.",
        lore: "Metal draws heat, so a rich Hearthblood wears as much of it as the house can afford, straight on the skin. The collar is as warm as a kettle by the end of a feast. Guests of other peoples are seated beside the best dressed for that reason.");

    public static readonly Outfit ClimbingHarnessAndKneeWraps = new(
        "climbingHarnessAndKneeWraps", "Climbing harness and knee wraps",
        new(races: [Race.Boughwalkers], fromAge: 13),
        main: Color.Brown,
        description: "A harness of plaited brown cord crossed over a short chest wrap, with a wooden hook at the breastbone and a coil of line at one shoulder, the arms bare. Below: a short hip wrap, bands of bark cloth bound around the knees and the palms, and bare feet.",
        lore: "Those who gather in the high branches wear the harness from dawn to dusk and hang in it to rest. The hook is carved by a parent and tested with the parent's own weight. A child is counted grown on the day the hook is handed over.");

    public static readonly Outfit BoundLeggingsAndChestBand = new(
        "boundLeggingsAndChestBand", "Bound leggings and chest band",
        new(races: [Race.Boughwalkers], fromAge: 5),
        main: Color.White, accent: Color.Brown,
        description: "A broad band of white bark cloth wound twice around the chest and tied at the back and again at the side, the shoulders bare, and a cord around the head holding the braids flat. Below: close leggings of the same cloth bound at the knee and the ankle with brown cord, and bare feet.",
        lore: "The dress for the cold months in the canopy, when the wind comes through the leaves. Every edge is bound, since a loose end is a thing to be caught by. To others it is plain white, and to those who wove it it is the brightest thing they own.");

    public static readonly Outfit FeastWrapsAndSeedStrings = new(
        "feastWrapsAndSeedStrings", "Feast wraps and seed strings",
        new(races: [Race.Boughwalkers], from: WealthLevel.Comfortable, fromAge: 18),
        main: Color.White,
        description: "A long wrap of fine white bark cloth wound around the chest and over one shoulder and knotted twice, with many strings of polished seeds tied close around the neck and the upper arms so that none can swing. Below: a wrap to the knee, tied at both hips, and bare feet.",
        lore: "For a feast a Boughwalker wears more cloth than is safe, which is how the others know that it is a feast. The seeds come from the trees the family tends, one string for each tree. They are tied close, because a necklace that swings is how the careless are remembered.");

    public static readonly Outfit OpenVestAndTailSlitBreeches = new(
        "openVestAndTailSlitBreeches", "Open vest and tail-slit breeches",
        new(Sex.Male, [Race.Catfolk], fromAge: 13),
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton, Fabric.Silk],
        description: "A short open vest of {main} {fabric} over a bare chest, the arms bare, with a cord at the neck and the head and the ears uncovered. Below: a broad {accent} sash and loose knee breeches cut with a slit at the back that the tail passes through, and bare feet.",
        lore: "The dress of Catfolk men in the heat and at work on roofs, masts and ropes. The sash is wound wide to guard the belly in a fall. A man who wears the vest closed is assumed to be hiding a scar or a purse.");

    public static readonly Outfit LongSleevelessTailSlitCoat = new(
        "longSleevelessTailSlitCoat", "Long sleeveless tail-slit coat",
        new(Sex.Male, [Race.Catfolk], from: WealthLevel.Comfortable, fromAge: 18),
        fabrics: [Fabric.FineCotton, Fabric.FineWool, Fabric.Silk, Fabric.Brocade],
        description: "A long sleeveless coat of {main} {fabric} with a standing collar, open down the front over a thin white shirt, the head and the ears uncovered and a ring in one ear. Below: the coat falls to the calf and is split at the back from the waist for the tail, over loose {accent} trousers.",
        lore: "A Catfolk who has money and will not go wrapped wears the long coat, with the tail free and the ears up. It tells a trading partner that nothing will be hidden, and it costs a little on every bargain. The old approve of it loudly.");

    public static readonly Outfit SarongAndShortJacket = new(
        "sarongAndShortJacket", "Sarong and short jacket",
        new(Sex.Male, [Race.Rainkeepers], fromAge: 13),
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton, Fabric.Silk],
        description: "A short close jacket of {main} {fabric} with a standing collar and long sleeves, buttoned at the throat only and open below, and a folded headcloth tied with a point at the front. Below: a patterned {accent} cloth wrapped as a tube skirt to the ankle and folded over at the waist, with a short knife tucked in the fold.",
        lore: "The dress of the men of the wet coasts and the islands, as the waist cloth is of the river plains. The fold of the headcloth tells the island. The knife is worn in front among friends and at the back in a strange house.");

    public static readonly Outfit LongCourtCoatAndTurban = new(
        "longCourtCoatAndTurban", "Long court coat and turban",
        new(Sex.Male, [Race.Rainkeepers], from: WealthLevel.Comfortable, fromAge: 18),
        description: "A long coat of {main} silk fitted to the chest and tied at the side with cords, a string of pearls at the neck, and a wound {accent} turban with a jewelled pin. Below: the coat flares in a full skirt to the calf over tight trousers gathered at the ankle, and slippers with curled toes.",
        lore: "The coat of a Rainkeeper court, where sewn cloth is worn to show that the wearer does not work in the heat. A courtier keeps one for each season of rain. The turban pin is the gift of the ruler, and it is asked back without a word when favour ends.");

    public static readonly Outfit LoinclothAndHeadcloth = new(
        "loinclothAndHeadcloth", "Loincloth and headcloth",
        new(Sex.Male, [Race.Rainkeepers], to: WealthLevel.Common, fromAge: 5),
        main: Color.Cream,
        description: "Bare chest and shoulders, a cotton cloth wound loosely around the head against the sun, and a cord at the neck. Below: a short undyed loincloth drawn up between the legs and tucked at the waist, leaving the legs bare for the mud.",
        lore: "The dress of the men who stand in the paddies and pull the boats. More would only be wet. The headcloth is the one piece with a use beyond covering: it carries the midday rice and wipes the ox.");

    public static readonly Outfit BeltedWoolCoatAndFurCap = new(
        "beltedWoolCoatAndFurCap", "Belted wool coat and fur cap",
        new(Sex.Male, [Race.Northmen], fromAge: 13),
        description: "A hip-length coat of thick {main} wool wrapped across the chest and held with a belt, its edges trimmed with {accent} braid, and a round cap edged with fur. Below: wide baggy trousers gathered at the knee, and low boots.",
        lore: "The coat of the Northmen who went east along the rivers to trade, and brought the cut home with the silver. The baggy trousers take three times the cloth of plain ones, and that is their purpose. Old men at home call it foreign and ask what it cost.");

    public static readonly Outfit HoodedShawlAndPleatedShift = new(
        "hoodedShawlAndPleatedShift", "Hooded shawl and pleated shift",
        new(Sex.Female, [Race.Northmen], fromAge: 13),
        description: "A triangular shawl of {main} wool drawn over the head as a hood and pinned under the chin with a small trefoil brooch, over a long-sleeved shift of finely pleated linen. Below: a woven {accent} belt with a knife and a needle case, the shift falling to the ankle.",
        lore: "What a Northwoman wears when the strap dress is put away: at the loom, at the shore and in old age. The pleats are set wet around a stick and take a day. The shawl is her own weaving, and its border is how her kin know her at a distance.");

    // More dress of the child from 5 to 12, for the races whose children had one outfit
    public static readonly Outfit ShortTailSlitSmock = new(
        "shortTailSlitSmock", "Short tail-slit smock",
        new(races: [Race.Catfolk], fromAge: 5, toAge: 12),
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton],
        description: "A loose sleeveless smock of thin {main} {fabric} pulled on over the head, with a wide neck, the head and the ears uncovered. Below: a {accent} cord at the waist, the smock ending at the knee and slit at the back for the tail, with bare legs and bare feet.",
        lore: "Catfolk children are dressed in whatever lets them climb, and are found on the roof all the same. The smock is cut from a parent's worn tunic, and the slit is hemmed three times, since it is the first thing to tear. The tail of a child tells every lie it tries, and the smock is cut to keep it in view.");

    public static readonly Outfit KnottedShirtAndTailSlitShorts = new(
        "knottedShirtAndTailSlitShorts", "Knotted shirt and tail-slit shorts",
        new(races: [Race.Catfolk], fromAge: 5, toAge: 17),
        description: "A light {main} shirt with short sleeves, its tails knotted at the waist, and a {accent} kerchief tied loosely at the neck, the head and the ears uncovered. Below: short loose trousers to the knee, cut with a slit at the back for the tail, and bare feet.",
        lore: "The dress of the Catfolk boys and girls who run errands along the roofs and the rigging. The kerchief is the color of the street or the ship they run for. It is worn until the loose clothes of the grown are earned, and some keep the kerchief for life.");

    public static readonly Outfit GirlsPinaforeAndWoolHood = new(
        "girlsPinaforeAndWoolHood", "Girl's pinafore and wool hood",
        new(Sex.Female, [Race.Northmen], fromAge: 5, toAge: 12),
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.FineWool],
        description: "A close hood of {main} wool tied under the chin, with two plaits hanging out of it, and a long-sleeved shift of undyed linen under a sleeveless pinafore of {accent} {fabric} that hangs from the shoulders. Below: the pinafore falls to the shin, with wool stockings and turned leather shoes.",
        lore: "A girl of the Northmen wears the pinafore until she is given her brooches, and the strap dress with them. It has no fastening that can be lost. The hood is made by a grandmother, and is too big for three winters and too small for the fourth.");

    public static readonly Outfit BoysHoodedTunicAndLegWraps = new(
        "boysHoodedTunicAndLegWraps", "Boy's hooded tunic and leg wraps",
        new(Sex.Male, [Race.Northmen], fromAge: 5, toAge: 12),
        fabrics: [Fabric.CoarseWool, Fabric.Wool, Fabric.FineWool],
        description: "A short tunic of {main} {fabric} with a hood sewn on, the sleeves turned back twice at the wrist, and a leather thong at the neck with a small wooden charm. Below: a rope belt with a small knife, {accent} cloth strips wound around the shins, and shoes stuffed with hay.",
        lore: "A boy of the Northmen has his first knife at five and his first cloak when he can row a full watch. Until then he wears a tunic cut with room to grow, handed down a line of brothers. The charm is carved by his father, and he is not told what it is against.");

    public static readonly Outfit SheepskinJerkinAndMittens = new(
        "sheepskinJerkinAndMittens", "Sheepskin jerkin and mittens",
        new(races: [Race.Northmen], fromAge: 5, toAge: 12),
        main: Color.Cream, accent: Color.Grey,
        description: "A sleeveless jerkin of pale sheepskin worn wool inward over a thick grey shirt, a pointed cap pulled down over the ears, and mittens on a cord around the neck. Below: baggy wool trousers bound at the ankle, and fur-lined boots.",
        lore: "The winter dress of the children of the cold coasts, boys and girls alike, when they are sent out to the sheep and the woodpile. The mittens hang on a cord, since a lost mitten is a lost finger. A child bundled like this can be rolled home down a hill, and is.");

    public static readonly Outfit CubsFurVest = new(
        "cubsFurVest", "Cub's fur vest",
        new(races: [Race.Orc], fromAge: 5, toAge: 12),
        main: Color.Brown,
        description: "A short vest of rough brown fur, hair outward, tied across the chest with a thong, the arms bare and scratched, and a single tooth on a cord at the neck. Below: a strip of hide wrapped at the hips, and bare feet.",
        lore: "The fur is from the first animal the child helped to bring down, usually a small one. The tooth is its own milk tooth, kept until a better one is won. Orc children are not kept warm, they are kept moving.");

    public static readonly Outfit CampRunnersBreechcloth = new(
        "campRunnersBreechcloth", "Camp runner's breechcloth",
        new(races: [Race.Orc], fromAge: 5, toAge: 12),
        main: Color.Brown,
        description: "Bare chest and arms smeared with ash against the flies, a sling and a bag of stones hung across the body on a cord, and the hair tied up with a strip of hide. Below: a breechcloth of soft brown hide on a plaited belt, and bare feet.",
        lore: "Orc children run the messages of a camp and keep the birds off the meat, and they dress for running. The sling is the first weapon, and it is never taken away as a punishment. A runner who brings a warning in time is fed with the raiders that night.");

    public static readonly Outfit GirlsBlouseAndLongSkirt = new(
        "girlsBlouseAndLongSkirt", "Girl's blouse and long skirt",
        new(Sex.Female, [Race.Rainkeepers], fromAge: 5, toAge: 12),
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton],
        description: "A short-sleeved blouse of {main} {fabric} closed at the back with ties, with a round neck and a narrow {accent} border, flowers tucked into the plait, and glass bangles on both wrists. Below: a full gathered {main} skirt to the ankle, with a broad {accent} band at the hem.",
        lore: "A Rainkeeper girl wears the skirt and blouse until she is given her first draped cloth, and that day is a feast. The band at the hem is let down as she grows, and the old fold lines are counted like the rings of a tree. It is silk once a year, at the festival of the rains.");

    public static readonly Outfit ChildsTunicAndDrawstringTrousers = new(
        "childsTunicAndDrawstringTrousers", "Child's tunic and drawstring trousers",
        new(races: [Race.Rainkeepers], fromAge: 5, toAge: 12),
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton],
        description: "A loose collarless tunic of thin {main} {fabric}, slit at both sides, with a {accent} thread tied around one wrist. Below: the tunic falls to the knee over light trousers of the same cloth gathered at the waist with a drawstring, and bare feet.",
        lore: "What Rainkeeper children wear to the temple school and in the cool of the hills, where a waist cloth is not enough. The thread at the wrist is tied by a sister or a brother each year, and is left on until it falls off. The tunic is passed down until it is a rag for the lamps.");

    public static readonly Outfit GirlsEmbroideredSmockAndTrousers = new(
        "girlsEmbroideredSmockAndTrousers", "Girl's embroidered smock and trousers",
        new(Sex.Female, [Race.SaltroadFolk], fromAge: 5, toAge: 12),
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton],
        description: "A smock of {main} {fabric} with a square of dense {accent} embroidery on the chest and long loose sleeves, and a small cap sewn with a few coins over hair in many thin plaits. Below: the smock falls to the knee over narrow trousers gathered at the ankle, and leather slippers.",
        lore: "The embroidery on the chest is begun by the mother before the girl is born and finished by the girl herself, badly, at about seven. Both hands are kept, and the join is shown to guests. The coins on the cap are the start of her dowry.");

    public static readonly Outfit BoysLongShirtAndSkullCap = new(
        "boysLongShirtAndSkullCap", "Boy's long shirt and skull cap",
        new(Sex.Male, [Race.SaltroadFolk], fromAge: 5, toAge: 13),
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton],
        description: "A plain long shirt of {main} {fabric} with a slit neck and loose sleeves, and a close round cap embroidered in {accent} on a cropped head. Below: the shirt falls to the shin over bare legs and sandals.",
        lore: "A boy of the Saltroad folk wears the long shirt at school, at the well and behind the goats, until he is given the veil or the kilt of a man. The cap is his mother's work and is the one thing on him that is clean. He has two shirts, and is wearing the better one.");

    public static readonly Outfit StripedChildsRobe = new(
        "stripedChildsRobe", "Striped child's robe",
        new(races: [Race.SaltroadFolk], fromAge: 5, toAge: 12),
        fabrics: [Fabric.Hemp, Fabric.Cotton, Fabric.FineCotton],
        description: "A loose robe of {fabric} woven in broad stripes of {main} and {accent}, open at the neck and tied with a cord, with a blue glazed bead on a thread at the throat. Below: the robe falls to the ankle, hitched up into the cord for running, over bare feet.",
        lore: "The children of the caravan towns are dressed in stripes so that they can be picked out of a crowded market from a rooftop. The blue bead is against the envious eye, and no child goes without one. Each town has its own stripes, and a lost child is walked home by strangers who can read them.");

    /// <summary>What stands for the main color of the outfit of the person in a description.</summary>
    public const string MainColorMark = "{main}";

    /// <summary>What stands for the accent color of the outfit of the person in a description.</summary>
    public const string AccentColorMark = "{accent}";

    /// <summary>What stands for the fabric of the outfit of the person in a description.</summary>
    public const string FabricMark = "{fabric}";

    /// <summary>What a description says in the place of the mark of the fabric when no fabric is given.</summary>
    public const string NoFabricWord = "cloth";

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
    /// The fabrics the outfit is made in, from the cheapest to the dearest, where it leaves its
    /// cloth to the person: the description then holds the mark of the fabric. Empty when the
    /// text names the material (society §9.4).
    /// </summary>
    public IReadOnlyList<Fabric> Fabrics { get; }

    /// <summary>
    /// The fabrics the outfit is made in for a household of a wealth, in the order of
    /// <see cref="Fabrics"/>. Empty for an outfit that names its material.
    /// </summary>
    public IReadOnlyList<Fabric> FabricsAt(WealthLevel wealth) => [.. Fabrics.Where(f => f.WornAt(wealth))];

    /// <summary>
    /// The description with the names of the two colors and of the fabric of the outfit of a
    /// person in place of the marks. A color that is not given is written as "undyed", and a
    /// fabric that is not given as "cloth".
    /// </summary>
    public string DescriptionIn(Color? main, Color? accent, Fabric? fabric = null) => Description
        .Replace(MainColorMark, Word(main), StringComparison.Ordinal)
        .Replace(AccentColorMark, Word(accent), StringComparison.Ordinal)
        .Replace(FabricMark, fabric?.Word ?? NoFabricWord, StringComparison.Ordinal);

    private static string Word(Color? color) => color is null ? "undyed" : color.Name.ToLowerInvariant();

    private Outfit(string id, string name, WornBy wornBy, string description, string lore, Color? main = null, Color? accent = null,
        IEnumerable<Fabric>? fabrics = null) : base(id, name)
    {
        (WornBy, Description, Lore, MainColor, AccentColor) = (wornBy, description, lore, main, accent);
        Fabrics = Array.AsReadOnly((fabrics ?? []).ToArray());
        if (Fabrics.Count > 0 != description.Contains(FabricMark, StringComparison.Ordinal))
            throw new ArgumentException($"The outfit {id} lists fabrics without the mark {FabricMark} in its description, or holds the mark without fabrics.", nameof(fabrics));
    }
}
