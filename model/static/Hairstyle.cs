namespace model;

/// <summary>
/// A hairstyle: how a person wears the hair, with the beard or the head covering where that is
/// the point of it (society-generation.md section 9.3). 52 hairstyles; every race has one for
/// each sex at every age. The description names no hair color: that is a component of its own. A picture of
/// the person is drawn from it, word for word every time.
/// </summary>
public sealed class Hairstyle : StaticType<Hairstyle>
{
    // Women
    public static readonly Hairstyle LooseWithCirclet = new(
        "looseWithCirclet", "Loose with circlet",
        new(Sex.Female, [Race.Midlanders, Race.Flinchless, Race.Elf], fromAge: 5, toAge: 30, married: false),
        description: "Waist-length hair worn loose and uncovered, parted in the centre and combed smooth, held off the face by a narrow metal circlet or a wreath of fresh flowers.",
        lore: "Loose hair says a girl is not yet married, and she wears it so for the last time on her wedding day. The circlet is whatever the house can afford: silver for a lord's daughter, a wreath of field flowers for a farmer's. Midlander wives say the wind in it is the thing they miss.");

    public static readonly Hairstyle SingleBackBraid = new(
        "singleBackBraid", "Single back braid",
        new(Sex.Female, [Race.Northmen, Race.Midlanders, Race.GrassRiders, Race.Rainkeepers, Race.Swiftborn, .. RaceGroups.PlainHair], fromAge: 5),
        description: "Long hair drawn straight back and plaited into one thick braid that hangs down the back to the waist, tied at the end with a plain cord.",
        lore: "The braid of every working day: it keeps the hair out of the fire, the dough and the loom. A mother braids her daughter's until the girl can do it behind her own back, and that morning is counted the end of childhood. Among the Swiftborn the braid is also a calendar, read ring by ring.");

    public static readonly Hairstyle TwinLongPlaits = new(
        "twinLongPlaits", "Twin long plaits",
        new(Sex.Female, [Race.Midlanders, Race.Flinchless], from: WealthLevel.Comfortable, fromAge: 5, toAge: 35),
        description: "Hair parted in the centre and worn in two very long plaits that hang in front of the shoulders to the hip, each bound in crossed ribbon.",
        lore: "The longer the plaits, the less their owner has ever had to carry, and a rich townsman's daughter is not above a little false hair to reach the hip. The ribbons are a suitor's gift. A girl who binds her plaits in a new color has given the town something to talk about.");

    public static readonly Hairstyle CrownBraid = new(
        "crownBraid", "Crown braid",
        new(Sex.Female, [Race.Northmen, Race.Midlanders, Race.Flinchless], to: WealthLevel.Comfortable, fromAge: 13),
        description: "Two braids wound around the head like a band and pinned flat above the forehead, leaving the neck and ears bare.",
        lore: "The farmers' crown: a wife pins her braids up when she has work to do, which is every day. It leaves the neck cool at the oven and gives the cattle nothing to chew. The Northmen say a woman with her braids up has no time for your story.");

    public static readonly Hairstyle KnottedTail = new(
        "knottedTail", "Knotted tail",
        new(Sex.Female, [Race.Northmen], fromAge: 13),
        description: "Long hair pulled back and tied in a single knot at the back of the head, the loose tail falling to the shoulder blades, with a strip of colored woven tape worked into the knot.",
        lore: "The knot of the women of the cold coasts, tied the same way since before the Great Winter. The tape in it is woven at home on a small loom, and its pattern tells the farm. A woman reties the knot before she speaks at the assembly.");

    public static readonly Hairstyle VeilAndWimple = new(
        "veilAndWimple", "Veil and wimple",
        new(Sex.Female, [Race.Midlanders, Race.Flinchless], from: WealthLevel.Common, married: true),
        description: "Hair fully hidden: a white linen cloth wrapped under the chin and around the throat, and a second white veil pinned over the top of the head and falling to the shoulders, so that only the face shows.",
        lore: "A Midlander wife covers her hair on the morning after the wedding and does not show it out of doors again. The linen is her pride: bleached, starched and pinned afresh each day. A widow keeps the veil, and a wife who walks bareheaded to market is making a point.");

    public static readonly Hairstyle NettedSideCoils = new(
        "nettedSideCoils", "Netted side coils",
        new(Sex.Female, [Race.Midlanders, Race.Flinchless], from: WealthLevel.Rich, fromAge: 16),
        description: "Hair plaited and coiled into a cylinder at each temple, each coil held in a net of gold wire set with small jewels, the two joined by a narrow band across the brow; a sheer veil hangs behind.",
        lore: "A fashion of the courts that takes a maid an hour each morning. The gold nets are listed in a lady's marriage portion, pearl by pearl. Preachers call the coils horns, and the ladies answer by building them wider.");

    public static readonly Hairstyle NapeKnot = new(
        "napeKnot", "Nape knot",
        new(Sex.Female, [Race.SaltroadFolk, .. RaceGroups.PlainHair], fromAge: 13),
        description: "Hair waved back from the forehead and gathered into a soft knot low at the nape, held by a cloth band wound twice around the head and by long pins of bone, ivory or gold.",
        lore: "The plain knot of the warm coasts, worn by a fishwife and a magistrate's wife alike. Only the pins differ: wood, bone, ivory or gold. In the port towns a woman lends her pins to nobody, since a pin is the first thing to hand in a quarrel.");

    public static readonly Hairstyle TieredCurls = new(
        "tieredCurls", "Tiered curls",
        new(Sex.Female, [Race.SaltroadFolk], from: WealthLevel.Rich, fromAge: 16),
        description: "A tall crest of tight curls built up in rows above the forehead with the help of false hair, the back hair plaited and coiled into a flat bun behind.",
        lore: "It cannot be dressed by its wearer, and that is its meaning: a house that shows these curls keeps a hairdresser. The crest rose higher with each generation of the old river cities until it needed a wire frame. Half of it is other women's hair, bought by weight.");

    public static readonly Hairstyle BluntBraidedWig = new(
        "bluntBraidedWig", "Blunt braided wig",
        new(races: [Race.SaltroadFolk], from: WealthLevel.Comfortable, fromAge: 13),
        description: "A shoulder-length black wig of many narrow braids and tight curls, cut straight at the ends and across the brow, worn over a shaved head, with a narrow band around the crown.",
        lore: "In the hot river lands the head is shaved against heat and lice, and the wig is put on for company. A good one is a year's work of a wigmaker and is left by will. To come to a feast without it is to say that the host is not worth dressing for.");

    public static readonly Hairstyle BeadedCornrows = new(
        "beadedCornrows", "Beaded cornrows",
        new(races: [Race.Sunlanders, Race.Shoalfolk], fromAge: 5),
        description: "Hair braided close to the scalp in narrow raised rows that run back from the forehead in straight or curved lines, the ends hanging to the collarbone and finished with beads or small shells.",
        lore: "The rows are braided by a kinswoman over a long afternoon, and the pattern is a message: it can say a village, an age set, a betrothal or a mourning. Sunlander children learn to read heads before they learn to count cattle. The Shoalfolk finish theirs with shell from the family's reef.");

    public static readonly Hairstyle OchrePlaits = new(
        "ochrePlaits", "Ochre plaits",
        new(Sex.Female, [Race.Sunlanders], fromAge: 13),
        description: "Long hair in thick plaits coated in a paste of red ochre and butterfat, matte brick-red from root to tip and lengthened with goat hair; the skin of the neck and shoulders carries the same red sheen.",
        lore: "A herder girl is given her first ochre when she comes of age, and renews it every morning with butterfat. The red is the color of earth and of cattle, and it keeps off sun and flies. A woman without it is in mourning or far from her own herds.");

    public static readonly Hairstyle ShavedHead = new(
        "shavedHead", "Shaved head",
        new(Sex.Female, [Race.SaltroadFolk, Race.Sunlanders], fromAge: 5),
        description: "Head shaved clean or to dark stubble, the shape of the skull plain to see, set off by large earrings or a narrow brow band.",
        lore: "A shaved head means different things in different country: a vow among the temple women, mourning among the herders, and plain good sense in the hot river towns, where a wig is kept for feast days. The razor is the same. Only the reason is asked about.");

    public static readonly Hairstyle TallHeadwrap = new(
        "tallHeadwrap", "Tall headwrap",
        new(Sex.Female, [Race.Sunlanders], married: true),
        description: "Hair hidden under a length of stiff patterned cloth wound and tied into a tall, wide, sculpted wrap that rises well above the head, the ears showing.",
        lore: "A Sunlander wife ties her first wrap on the day she moves to her husband's compound, and the market reads her standing from its height and its cloth. Each town has its own fold. A wrap tied carelessly tells the whole market that something is wrong at home.");

    public static readonly Hairstyle PinnedHighKnot = new(
        "pinnedHighKnot", "Pinned high knot",
        new(Sex.Female, [Race.CanalFolk], fromAge: 15),
        description: "Hair swept up into a tall knot high on the crown and fixed with long pins of gold, silver or jade, one pin hung with small pendants that sway.",
        lore: "A Canal folk girl puts her hair up at the pinning rite in her fifteenth year, and from then on she is addressed as a woman. The pins are given by her mother's family. The pin with the swaying pendants was once for noblewomen only, and the wives of officials still count each other's.");

    public static readonly Hairstyle TrailingCourtHair = new(
        "trailingCourtHair", "Trailing court hair",
        new(Sex.Female, [Race.CanalFolk], from: WealthLevel.Rich, fromAge: 15),
        description: "Straight black hair never cut, worn loose down the back to the floor, parted in the centre, with shorter locks cut at cheek level to frame the face, and tied once low behind the shoulders.",
        lore: "Hair that has never been cut and never been tied up for work: only a lady of a great house can keep it, and it takes two maids to wash. It is measured against her height each new year. The court poets of the Canal folk praise a woman's hair before they mention her face.");

    public static readonly Hairstyle FloweredBraid = new(
        "floweredBraid", "Flowered braid",
        new(Sex.Female, [Race.Rainkeepers], fromAge: 5),
        description: "Oiled black hair in one long braid down the back, with a string of small white jasmine flowers coiled along its length.",
        lore: "The jasmine is strung fresh each morning by the flower sellers who sit at every Rainkeeper temple gate. A husband who brings a string home has said all he needs to. By evening the flowers have browned, and the string is left at a shrine and not thrown away.");

    public static readonly Hairstyle WingedHorns = new(
        "wingedHorns", "Winged horns",
        new(Sex.Female, [Race.GrassRiders], from: WealthLevel.Comfortable, married: true),
        description: "Hair parted in the centre and pinned up in two broad flat arches, wider than the head, that reach out to the sides and down to the shoulders like horns, held by rows of silver clips, under a cap of silver filigree set with red coral; the ends hang in front in silver sleeves.",
        lore: "A wife of the Grass riders wears her dowry on her head: the silver clips and the coral cap were weighed out when the marriage was agreed. The wings are said to be those of the bird that mothered the first clan. A woman takes them down only in mourning.");

    public static readonly Hairstyle CroppedShort = new(
        "croppedShort", "Cropped short",
        new(Sex.Female, [Race.Hearthbloods, Race.Shoalfolk, Race.Flinchless, Race.Catfolk], fromAge: 5),
        description: "Hair cut short around the head at ear level with a straight fringe, uneven where it was cut with a knife.",
        lore: "Hair cut with a knife, by its owner. On the ploughed lands a woman crops her hair when she takes up a spear, goes to sea or means not to be known. Among the Hearthbloods and the Shoalfolk it means nothing at all: long hair is only a thing that stays wet.");

    public static readonly Hairstyle HalfUpSideBraids = new(
        "halfUpSideBraids", "Half-up side braids",
        new(Sex.Female, [Race.Elf, Race.Midlanders], from: WealthLevel.Comfortable, fromAge: 5),
        description: "Long hair loose down the back, with a thin braid from each temple drawn back and joined behind the head, the ears showing.",
        lore: "The two small braids keep the hair from the face and do nothing else, so the style belongs to those with no work that would dirty the rest: elven ladies and the daughters of great houses. Midlander girls copy it from tapestries and are told to put their hair up properly.");

    // Men
    public static readonly Hairstyle ShortCrop = new(
        "shortCrop", "Short crop",
        new(Sex.Male, [Race.Midlanders, Race.SaltroadFolk, Race.Hearthbloods, Race.Shoalfolk, .. RaceGroups.PlainHair], fromAge: 5),
        description: "Hair cut short all over and combed forward onto the brow, the ears and neck clear, the face clean-shaven or with stubble.",
        lore: "The soldier's cut of the warm coasts: nothing for an enemy to hold and nothing to keep clean. The soldiers of the Realm wore it, and the towns on the old roads still do. A man who lets it grow is in mourning, or wishes to be taken for a philosopher.");

    public static readonly Hairstyle BowlCrop = new(
        "bowlCrop", "Bowl crop",
        new(Sex.Male, [Race.Midlanders, Race.Flinchless], fromAge: 5),
        description: "A straight fringe across the forehead and the hair cut to one length all round at the top of the ears, as if around a bowl, with the hair below that line cut very short.",
        lore: "Cut at home, around a bowl, by whoever has the shears: no barber is paid for it. Every ploughboy has one. When the young men of a court took it up one year as a fashion, the peasants thought it the best joke of the reign.");

    public static readonly Hairstyle ChinLengthBob = new(
        "chinLengthBob", "Chin-length bob",
        new(Sex.Male, [Race.Midlanders, Race.Flinchless], from: WealthLevel.Common, fromAge: 5),
        description: "Hair cut level with the jaw, parted in the centre or with a short fringe, the ends curled under.",
        lore: "The cut of a man who sits to work: a clerk, a page, a townsman with a counting board. The ends are curled under with a hot iron by those who can afford a barber. Soldiers call it a wife's haircut and wear it themselves as soon as they are paid off.");

    public static readonly Hairstyle Tonsure = new(
        "tonsure", "Tonsure",
        new(Sex.Male, [Race.Midlanders, Race.Flinchless], vocations: [Vocation.Priest, Vocation.Scribe]),
        description: "The crown shaved bare, leaving a ring of short hair around the head.",
        lore: "The crown is shaved when a man enters the temple, by the hands of the one who receives him, and is kept shaved for life. It marks a man who is under the temple's law and not the lord's, which has saved more than one clerk from the gallows. A tonsure allowed to grow over is a vow given up.");

    public static readonly Hairstyle LongAndLoose = new(
        "longAndLoose", "Long and loose",
        new(Sex.Male, [Race.Northmen, Race.Midlanders, Race.Swiftborn, .. RaceGroups.PlainHair], fromAge: 18),
        description: "Hair grown past the shoulders and combed back, loose or tied at the nape with a thong, worn with a full beard.",
        lore: "The Northmen hold that a man's strength is in his hair, and comb it every day to show that they deserve it. A thrall's hair is cut. Farmers and hunters of the forest edge wear it long for a plainer reason: there is nobody for a week's walk who owns shears.");

    public static readonly Hairstyle Topknot = new(
        "topknot", "Topknot",
        new(Sex.Male, [Race.CanalFolk], fromAge: 20),
        description: "Long uncut hair drawn up and tied in a tight knot on the crown, fixed with a single pin, the face and neck clear.",
        lore: "A Canal folk man never cuts his hair, which is his parents' gift, and binds it up at the capping rite in his twentieth year. An official wears his cap of rank over it. To cut off a man's topknot is a punishment written in the law, one step below exile.");

    public static readonly Hairstyle ShavedCrownWithSideBraids = new(
        "shavedCrownWithSideBraids", "Shaved crown with side braids",
        new(Sex.Male, [Race.GrassRiders], fromAge: 5),
        description: "The crown shaved, a short tuft left on the forehead, and the remaining hair at the sides plaited into a braid behind each ear.",
        lore: "The cut of the Grass riders, made with the same knife that gelds the colts. Each clan leaves the forelock a little differently, and scouts read it at a distance. A boy's crown is first shaved on the day he rides alone.");

    public static readonly Hairstyle BareScalp = new(
        "bareScalp", "Bare scalp",
        new(Sex.Male, [Race.SaltroadFolk, Race.Sunlanders], fromAge: 5),
        description: "Head and face shaved clean, the scalp smooth.",
        lore: "The priests of the hot lands shave every third day, so that nothing unclean is carried before a god, and labourers shave because the sun asks it. A bare scalp oiled until it shines is a point of pride. A wig waits at home for the feast days.");

    public static readonly Hairstyle WarriorBraids = new(
        "warriorBraids", "Warrior braids",
        new(Sex.Male, [Race.Sunlanders], fromAge: 14, toAge: 35),
        description: "Shoulder-length hair woven into many thin braids, colored red with ochre and drawn back from the face.",
        lore: "A young Sunlander herder grows his hair when he joins the warriors of his age set, and reddens it with ochre. His mother shaves it off on the day the set become elders, and he is expected to weep. Until then no blade but hers may touch it.");

    public static readonly Hairstyle OiledRinglets = new(
        "oiledRinglets", "Oiled ringlets",
        new(Sex.Male, [Race.SaltroadFolk], from: WealthLevel.Comfortable, fromAge: 18),
        description: "Shoulder-length black hair, oiled and set in rows of tight ringlets held by a band around the brow, with a long squared beard curled the same way.",
        lore: "The old river cities set their beards in rows of curls before the Ashen Years, and their statues show it. It takes a barber, hot irons and scented oil, and a man of standing has it done every week. An untended beard there means a man is ruined or grieving.");

    // Written for single races
    public static readonly Hairstyle CombedLongWithBraidedBeard = new(
        "combedLongWithBraidedBeard", "Combed long with braided beard",
        new(Sex.Male, [Race.Northmen], fromAge: 18),
        description: "Hair grown past the shoulders and combed smooth straight back from the brow, with a full beard plaited into two braids.",
        lore: "A Northman combs his hair every morning and braids his beard before he goes among other men. The comb hangs at his belt beside the knife and is buried with him. To pull a man's beard is an insult the law prices above a broken arm.");

    public static readonly Hairstyle PatternShavedScalp = new(
        "patternShavedScalp", "Pattern-shaved scalp",
        new(races: [Race.Sunlanders], fromAge: 13),
        description: "Tightly coiled black hair cropped close to the scalp, with lines and curved bands shaved into it down to the skin.",
        lore: "The lines are cut with a razor by the barber of the age set, and each set has its own. A stranger's head tells a Sunlander his people, his village and how long ago he was a boy. The pattern is renewed at every new moon and changed only when the wearer's standing changes.");

    public static readonly Hairstyle ClayAndBeadCrown = new(
        "clayAndBeadCrown", "Clay and bead crown",
        new(races: [Race.Sunlanders], from: WealthLevel.Comfortable, fromAge: 20),
        description: "Tightly coiled hair worked with clay into a smooth, matte, raised mass on the crown of the head, set with rows of colored beads.",
        lore: "The clay is worked in over many days and worn for a season. It belongs to elders and title-holders, who sleep on a wooden neck rest to keep it whole. The beads are added one at a time, each for a thing done, and the oldest heads are heavy with them.");

    public static readonly Hairstyle OiledLongHair = new(
        "oiledLongHair", "Oiled long hair",
        new(races: [Race.Rainkeepers, Race.Twofold], fromAge: 5),
        description: "Long black hair, straight or wavy, glossy with oil, combed back from the brow and falling loose past the shoulders.",
        lore: "Rainkeepers oil the hair every morning, and a child's is oiled by its grandmother with a blessing. Hair is cut only as an offering: a pilgrim leaves it at the temple. The Twofold wear the same long hair before and after the Turning, which gives an outsider one clue fewer.");

    public static readonly Hairstyle LongAndSweptBack = new(
        "longAndSweptBack", "Long and swept back",
        new(races: [Race.Elf], fromAge: 5),
        description: "Long straight hair to the middle of the back, combed back from a smooth brow and tucked behind the ears so that the whole ear shows, the face beardless.",
        lore: "Elves wear the hair so that the ear shows: to cover it is to hide what one is. The hair is cut once, at the end of childhood, and the lock is buried under a sapling. Nothing is worn in it that would catch the light.");

    public static readonly Hairstyle RingedBeardBraids = new(
        "ringedBeardBraids", "Ringed beard braids",
        new(races: [Race.Dwarf], fromAge: 18),
        description: "A full beard plaited into three thick braids, each bound with metal rings, and the hair of the head drawn back into one heavy plait.",
        lore: "A Dwarf's beard is a record that any other Dwarf can read: the rings give clan, craft and standing. The first ring is hammered on at the end of the apprenticeship, by the master. A beard shorn by judgement of the hold grows back, and the shame does not.");

    public static readonly Hairstyle CurlyMop = new(
        "curlyMop", "Curly mop",
        new(races: [Race.Halfling], fromAge: 5),
        description: "Thick, springy curls cut short enough to clear the collar, falling over the brow and around the ears.",
        lore: "Halfling hair does as it likes, and Halflings let it. It is cut at the kitchen door a few times a year, and the cuttings go on the garden. A Halfling with tidy hair is suspected of ambition.");

    public static readonly Hairstyle WhiteTufts = new(
        "whiteTufts", "White tufts",
        new(races: [Race.Gnome], fromAge: 20),
        description: "Fine hair standing out in tufts above the ears and at the back of the head, thin on the crown.",
        lore: "Gnome hair whitens before thirty and thins on the crown soon after, and the tufts that are left stand out whatever is done with them. Gnomes take the white as the mark of a finished apprenticeship. They say the thinking wears the hair away from the inside.");

    public static readonly Hairstyle PointedCap = new(
        "pointedCap", "Pointed cap",
        new(races: [Race.Gnome], fromAge: 5),
        description: "Hair hidden under a soft pointed cap of felt pulled down to the tops of the ears, a few tufts showing at the temples.",
        lore: "The cap keeps the hair out of the lens and the lamp flame, and a Gnome at the bench is never without it. Its color is the workshop's. A master gives a new cap with the first paid commission, and the old one is kept in a drawer for life.");

    public static readonly Hairstyle CoarseCrest = new(
        "coarseCrest", "Coarse crest",
        new(races: [Race.Orc], fromAge: 14),
        description: "The sides of the head shaved bare and a strip of coarse hair, a hand wide, standing up stiffly from the brow to the nape.",
        lore: "An Orc shaves the sides before a raid, so that a blow to the head shows and can be boasted of. The crest is stiffened with fat and ash. A chief's stands highest, and a warrior who has been beaten cuts his own down before anyone can say it.");

    public static readonly Hairstyle RoughKnot = new(
        "roughKnot", "Rough knot",
        new(races: [Race.Orc], fromAge: 5),
        description: "Coarse hair dragged back and tied in a rough knot at the back of the crown with a strip of hide, loose strands escaping.",
        lore: "The knot of an Orc with work to do: hair dragged back and tied with whatever strip of hide is to hand. It is worn in the camp, on the herd trail and at the forge. The crest is for war, and the knot is for all the days between.");

    public static readonly Hairstyle DenseCloseCrop = new(
        "denseCloseCrop", "Dense close crop",
        new(races: [Race.Hoarkin], fromAge: 5),
        description: "Fine, very dense hair cut to a finger's length all over the head, lying as close and even as a pelt.",
        lore: "Hoarkin hair grows as thick as a pelt and is cut twice a year, at the turn of the light. The cuttings are saved and felted into the lining of a child's first boots. They never let it grow long: wet hair freezes, and a Hoarkin does not notice until it breaks.");

    public static readonly Hairstyle HardTieBack = new(
        "hardTieBack", "Hard tie-back",
        new(races: [Race.Widegaze], fromAge: 1),
        description: "Hair scraped straight back from the brow and temples and bound tight at the nape, with no fringe and no loose strand anywhere near the eyes.",
        lore: "Nothing may cross a Widegaze's eyes, so the hair is bound back before a child can walk and kept so for life. A loose strand is seen to as others would see to grit in the eye. To cut the tie of a sentry is counted the same as blinding him for the hour.");

    public static readonly Hairstyle Hairless = new(
        "hairless", "Hairless",
        new(races: [Race.Noonfolk]),
        description: "No hair at all: a smooth bare scalp without stubble, and no eyebrows.",
        lore: "Noonfolk grow no hair anywhere, and find the hair of other peoples a little animal. The bare scalp is oiled against cracking and takes the sun like the back and the shoulders. A hat is for the sick.");

    public static readonly Hairstyle FlatSkullBraids = new(
        "flatSkullBraids", "Flat skull braids",
        new(races: [Race.Boughwalkers], fromAge: 5),
        description: "Black hair braided in tight narrow rows flat against the skull, the ends tucked under and sewn down, with nothing hanging and no ornament.",
        lore: "The braids are sewn down so that no twig can take hold: a Boughwalker caught by the hair forty feet up does not get a second lesson. Kin rebraid each other every nine days. Ornament in the hair is for the dead, who no longer climb.");

    public static readonly Hairstyle OiledSlickBack = new(
        "oiledSlickBack", "Oiled slick-back",
        new(races: [Race.Bitterbloods], fromAge: 5),
        description: "Black hair combed straight back from the brow and held flat to the skull with oil, ending at the nape.",
        lore: "The oil is pressed from a bitter seed that only the Bitterbloods handle with bare hands, and it keeps lice, flies and strangers away. The hair is slicked each morning with two fingers. They say a loose lock is the first sign of a careless brewer.");

    // Of the young: what a person wears before the styles of the grown
    public static readonly Hairstyle BabysDown = new(
        "babysDown", "Baby's down",
        new(races: RaceGroups.Haired, toAge: 1),
        description: "The head of a baby: bare, or with a thin down of fine short hair that shows the scalp.",
        lore: "No people cuts or dresses the hair of a child that cannot yet walk. In most houses the first lock that is cut is kept, in a box, a seam or the roots of a tree, and nobody outside the family is told where.");

    public static readonly Hairstyle SmallChildsHair = new(
        "smallChildsHair", "Small child's hair",
        new(races: RaceGroups.LooseHaired, fromAge: 2, toAge: 4),
        description: "Soft fine hair a few fingers long, uncut and untied, left as it grows.",
        lore: "A small child's hair is left alone, and the day it is first cut, braided or shaved to the custom of its people is the day it stops being a baby. Until then a stranger cannot tell a farmer's child from a lord's by the head.");

    public static readonly Hairstyle TwinChildKnots = new(
        "twinChildKnots", "Twin child knots",
        new(races: [Race.CanalFolk], fromAge: 5, toAge: 14),
        description: "Hair parted in the centre and tied into two small round knots high on the head, one on each side, each bound with a cord, the rest cut short across the brow.",
        lore: "Every Canal folk child wears the two knots, a girl until the pinning rite and a boy until he is too old to be called a child. The cords are red in the new year. A grown man who is called \"two knots\" has been told that he is behaving like a child.");

    public static readonly Hairstyle TiedUncutHair = new(
        "tiedUncutHair", "Tied uncut hair",
        new(Sex.Male, [Race.CanalFolk], fromAge: 15, toAge: 19),
        description: "Long uncut hair drawn straight back and tied once at the nape with a plain cord, hanging down the back, the face smooth.",
        lore: "A Canal folk youth lets the hair down from the child's knots and ties it back until his capping. He may not yet bind it up or wear a cap, and a clerk of nineteen is still sent to fetch the tea.");

    public static readonly Hairstyle LongAndTiedBack = new(
        "longAndTiedBack", "Long and tied back",
        new(Sex.Male, [Race.Northmen, Race.Swiftborn], fromAge: 5, toAge: 17),
        description: "Hair grown to the shoulders and combed back, tied at the nape with a thong, the face smooth and beardless.",
        lore: "A boy's hair is left to grow as a man's is, and he is given a comb of his own before he is given a knife. The beard is waited for. A youth who rubs soot on his chin is laughed at once and then left alone.");

    public static readonly Hairstyle PlainYoungPlait = new(
        "plainYoungPlait", "Plain young plait",
        new(races: [Race.Dwarf], fromAge: 5, toAge: 17),
        description: "The hair of the head drawn back into one short thick plait tied with a leather cord, with no ring in it, the face smooth and beardless.",
        lore: "A young Dwarf wears no ring, since there is nothing yet to record. The plait is tied with leather, and the first metal goes on with the first ring, at the end of the apprenticeship. Elders say a hold is as rich as its unringed heads are many.");

    /// <summary>
    /// Who wears it: the sex, the races, the wealth, the vocations, the ages and whether married
    /// (society §9.3).
    /// </summary>
    public WornBy WornBy { get; }

    public string Description { get; }
    public string Lore { get; }

    private Hairstyle(string id, string name, WornBy wornBy, string description, string lore) : base(id, name) =>
        (WornBy, Description, Lore) = (wornBy, description, lore);
}
