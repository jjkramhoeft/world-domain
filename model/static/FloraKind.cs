namespace model;

/// <summary>
/// A kind of flora: a plant that can grow in the world (map-generation.md §13.4).
/// An arcane plant is rare beside the ordinary plants.
/// </summary>
public sealed class FloraKind : StaticType<FloraKind>
{
    public static readonly FloraKind Spruce = new(
        "spruce", "Spruce", FloraType.Tree, [Biome.BorealForest, Biome.TemperateMixedForest],
        description: "Fast evergreen conifer to about 30 m of northern and central Europe. Timber, paper pulp, pitch, turpentine, tannin and resin. The shoot tips make a tea, and the inner bark is food in need.",
        lore: "The Northmen roof-tree is a spruce felled at midwinter, and the house stands as long as its stump is left alone.");

    public static readonly FloraKind ScotsPine = new(
        "scotsPine", "Scots pine", FloraType.Tree, [Biome.BorealForest, Biome.WoodlandAndShrubland, Biome.TemperateMixedForest],
        description: "Evergreen conifer to about 25 m, from Europe into temperate Asia. Timber for building and furniture, resin, turpentine, pitch, fuel and rope fibre. The inner bark is famine food.",
        lore: "Tar is the Northmen's second export after ships, and every hull is a pine forest boiled down.");

    public static readonly FloraKind Larch = new(
        "larch", "Larch", FloraType.Tree, [Biome.BorealForest],
        description: "Deciduous conifer to about 30 m, of mountains and lowland taiga. The wood is strong, heavy and durable, for building, bridges and poles, and the bark is a commercial source of tannin.",
        lore: "The one conifer that goes bare in winter. Amberbloods say it is the tree that remembers being a person.");

    public static readonly FloraKind Birch = new(
        "birch", "Birch", FloraType.Tree, [Biome.Tundra, Biome.BorealForest, Biome.TemperateMixedForest, Biome.Volcano],
        description: "Fast deciduous tree to about 20 m of open woodland and heath. Sap and inner bark are eaten. It gives timber, firewood, charcoal, tar oil, bark for thatching, fibre and tannin.",
        lore: "The first tree back after fire and ice. A Northmen child's cradle is birch, and so is the bark its first letters are scratched on.");

    public static readonly FloraKind PoplarAndAspen = new(
        "poplarAndAspen", "Poplar and aspen", FloraType.Tree, [Biome.ColdSteppe, Biome.BorealForest, Biome.ColdDesert, Biome.TemperateGrassland, Biome.TemperateMixedForest, Biome.HotDesert],
        description: "Fast deciduous trees of 15 to 18 m. Aspen grows in open woodland on poor soils, and its soft wood makes paper and charcoal. The Euphrates poplar stands on ground flooded part of the year and gives building wood and a poor fuel.",
        lore: "In the deserts a line of poplars is a river seen from a day away, and the only roof beams for a week's ride.");

    public static readonly FloraKind Rowan = new(
        "rowan", "Rowan", FloraType.Tree, [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateRainForest],
        description: "Deciduous tree to about 15 m of woods, scrub and mountain rocks. The fruit is eaten cooked and is astringent. The wood is turned and makes hoops, and the tree gives a black dye and tannin.",
        lore: "A rowan growing on another tree guards against witchcraft. A sprig hangs over the door of every byre in the north.");

    public static readonly FloraKind Alder = new(
        "alder", "Alder", FloraType.Tree, [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest],
        description: "Short-lived deciduous tree to about 25 m of wet ground by streams and lakes. The wood lasts under water. It gives charcoal, dyes, ink and tannin.",
        lore: "Canal folk drive alder piles under their quays: a town on water stands on a drowned alder wood.");

    public static readonly FloraKind Juniper = new(
        "juniper", "Juniper", FloraType.Tree, [Biome.ColdSteppe, Biome.BorealForest, Biome.ColdDesert, Biome.TemperateGrassland, Biome.WoodlandAndShrubland, Biome.Volcano],
        description: "Evergreen shrub or small tree, from under 1 m to 9 m, of downs, heaths and moors across the northern temperate zone. The cones flavour food and spirits and are a kidney remedy. Fuel, incense and tinder.",
        lore: "The smoke cleans a tent after sickness. Grass riders carry a branch from the home camp and burn the last of it on arrival.");

    public static readonly FloraKind Willow = new(
        "willow", "Willow", FloraType.Tree, [Biome.ColdSteppe, Biome.TemperateGrassland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Fast deciduous tree to about 25 m of streams, marshes and wet fens. The rods make baskets. The bark is taken for pain and fever. Charcoal, poles and turnery.",
        lore: "The osier beds of a river town are rented by the row, and the rent is paid in eel traps.");

    public static readonly FloraKind Oak = new(
        "oak", "Oak", FloraType.Tree, [Biome.WoodlandAndShrubland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Slow deciduous tree to about 30 m, dominant on clay soils. Durable timber, fuel and charcoal. The bark tans. The galls make ink and dye. Acorns are eaten leached.",
        lore: "The Old Realms planted oaks in rows for ships they never built. The rows still stand, and courts are held under them.");

    public static readonly FloraKind Beech = new(
        "beech", "Beech", FloraType.Tree, [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Deciduous tree to about 30 m, dominant on chalk and limestone. Durable wood, good fuel and charcoal. The nuts give an oil, and the dry leaves stuff mattresses.",
        lore: "Gnomes dug their warrens under the beech roots and still pay the tree a yearly rent in mast.");

    public static readonly FloraKind Ash = new(
        "ash", "Ash", FloraType.Tree, [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Fast deciduous tree to about 30 m of woods and hedges on limy soils. The wood makes tool handles and furniture and is a good fuel. The bark tans and the leaves give a green dye.",
        lore: "Every spear shaft and plough handle in the Midlands is ash. A lord's levy is counted in ash trees as well as men.");

    public static readonly FloraKind Elm = new(
        "elm", "Elm", FloraType.Tree, [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Fast deciduous tree to about 30 m of woods, hedges and streamsides. The wood lasts in water and makes pipes, wheels and keels. The inner bark gives fibre for mats and rope.",
        lore: "A town's water runs through bored elm trunks, and the plumber is a kind of carpenter.");

    public static readonly FloraKind Lime = new(
        "lime", "Lime", FloraType.Tree, [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Deciduous tree to about 30 m of woods on fertile, limy soils. The bast gives fibre for mats, rope and cloth. The soft wood is carved and makes drawing charcoal. The flowers make a calming tea.",
        lore: "Stillfaces carve their masks of lime wood, one for each feeling they wish to be seen having.");

    public static readonly FloraKind Fir = new(
        "fir", "Fir", FloraType.Tree, [Biome.TemperateMixedForest],
        description: "Fast evergreen conifer to about 45 m of mountain forests. Light soft timber and pulp. The resin goes to perfumery and to caulking ships.",
        lore: "The tallest masts come down the mountain rivers one at a time, each with a rider.");

    public static readonly FloraKind SugarMaple = new(
        "sugarMaple", "Sugar maple", FloraType.Tree, [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Large tree to about 40 m with a dense crown. Syrup and sugar are boiled from its sap, and its hard wood makes furniture and floors.",
        lore: "The sap run is the first harvest of the year and the only one the frost helps.");

    public static readonly FloraKind Yew = new(
        "yew", "Yew", FloraType.Tree, [Biome.WoodlandAndShrubland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest],
        description: "Slow, long-lived evergreen to 25 m. The hard fine-grained wood makes bows, cabinet work and carvings. Leaves and seeds are poisonous and sometimes kill livestock.",
        lore: "Planted where the dead lie, and cut for the weapon that sends them there. Elves fell no healthy tree, so their bows are of windfall yew.");

    public static readonly FloraKind Mulberry = new(
        "mulberry", "Mulberry", FloraType.Tree, [Biome.WoodlandAndShrubland, Biome.TemperateBroadleafForest, Biome.TropicalDryForest],
        description: "Tree with sweet white to dull red fruit, widely grown. Its leaves feed silkworms.",
        lore: "Canal folk plant it on the dikes between the paddies, and a daughter's dowry is counted in trees.");

    public static readonly FloraKind Cedar = new(
        "cedar", "Cedar", FloraType.Tree, [Biome.WoodlandAndShrubland, Biome.TemperateBroadleafForest],
        description: "Long-lived evergreen conifer with a massive spreading crown, of mountains. Aromatic wood that resists decay, used for building and for ships.",
        lore: "The sorcerer-kings roofed their halls with it. A cedar beam from an Old Realms ruin is sold by weight and never burnt.");

    public static readonly FloraKind GiantConifers = new(
        "giantConifers", "Giant conifers", FloraType.Tree, [Biome.TemperateRainForest],
        description: "The redwood is the tallest living tree, often over 90 m, of a coastal fog belt. Its timber goes to building, shingles and posts. The red cedar reaches about 60 m with a buttressed base, and its wood resists damp and decay: shingles, pilings and boats.",
        lore: "One trunk is a ship's keel, a hall's ridge and a winter's work for a village. Elves count the felling of one as a killing.");

    public static readonly FloraKind HemlockTree = new(
        "hemlockTree", "Hemlock tree", FloraType.Tree, [Biome.TemperateMixedForest, Biome.TemperateRainForest],
        description: "Evergreen conifer of about 60 m with a trunk 2 to 3 m across. A valuable timber.",
        lore: "Its bark fills the tanners' pits of the wet coast, and the stripped trunks are left to the mushrooms.");

    public static readonly FloraKind LacquerTree = new(
        "lacquerTree", "Lacquer tree", FloraType.Tree, [Biome.TemperateBroadleafForest],
        description: "The tree whose sap is true lacquer. Purified and brushed on wood or metal, it cures to a firm shining finish. Raw, it blisters the skin.",
        lore: "Canal folk lacquer takes thirty coats and a tapper with scarred hands.");

    public static readonly FloraKind CorkOak = new(
        "corkOak", "Cork oak", FloraType.Tree, [Biome.WoodlandAndShrubland],
        description: "Evergreen oak of about 18 m. The bark is stripped every eight to ten years without harm to the tree, for stoppers, floats and fishing gear.",
        lore: "The year of the last stripping is painted on the trunk, and a grove is sold with its dates.");

    public static readonly FloraKind KermesOak = new(
        "kermesOak", "Kermes oak", FloraType.Tree, [Biome.WoodlandAndShrubland],
        description: "Dwarf evergreen oak with tannin-rich bark, on which the red dye insect lives.",
        lore: "Goats may browse any scrub but this. The fine for a goat in the kermes oaks is the goat.");

    public static readonly FloraKind Cypress = new(
        "cypress", "Cypress", FloraType.Tree, [Biome.WoodlandAndShrubland],
        description: "Narrow evergreen conifer of about 24 m with aromatic foliage. Grown for its form. The timber is often knotty.",
        lore: "Planted in pairs at a gate: one for welcome, one for the day the guest is carried out.");

    public static readonly FloraKind StonePine = new(
        "stonePine", "Stone pine", FloraType.Tree, [Biome.WoodlandAndShrubland],
        description: "Pine with a wide flat crown on a tall bare trunk. Its nuts have been valued since ancient times.",
        lore: "Swiftborn pickers strip a grove in a morning and are paid by the sack.");

    public static readonly FloraKind Saxaul = new(
        "saxaul", "Saxaul", FloraType.Tree, [Biome.ColdSteppe, Biome.ColdDesert],
        description: "Branched shrub or tree of 1 to 5 m with deep roots, of foothill deserts, dry riverbeds and salt flats. It bears drought and salt. Desert people burn it, it holds sand, and sheep and camels browse it.",
        lore: "Brinefolk pan towns boil their brine over saxaul and plant two for each they burn.");

    public static readonly FloraKind Acacia = new(
        "acacia", "Acacia", FloraType.Tree, [Biome.HotDesert, Biome.ThornScrub, Biome.Savanna],
        description: "Thorny trees of 6 to 15 m of dry scrub and wooded grassland, the umbrella thorn with a flat crown. The gum goes into food, medicine, textiles and ink. Posts, poles, fuel and charcoal. The bark tans, and the pods and seeds are eaten.",
        lore: "A Sunlander cattle fold is fenced with cut thorn. The gum tappers work the same trees their grandmothers scarred.");

    public static readonly FloraKind FrankincenseTree = new(
        "frankincenseTree", "Frankincense tree", FloraType.Tree, [Biome.HotDesert, Biome.ThornScrub],
        description: "Evergreen tree to 8 m of dry mountains and desert woodland. The resin is burnt as incense and used in perfume and medicine. Pliny has it cut in summer and again in spring, the gatherers kept from women and funerals, and the gum taxed before it may leave.",
        lore: "Saltroad incense gatherers inherit their trees by name and may not sell them outside the clan.");

    public static readonly FloraKind MyrrhTree = new(
        "myrrhTree", "Myrrh tree", FloraType.Tree, [Biome.HotDesert, Biome.ThornScrub],
        description: "Spiny deciduous shrub or small tree of about 5 m, of desert scrub on shallow limestone soil. The resin that weeps from cuts in the bark is used in medicine, perfume, incense and embalming. Pliny has the trees cut twice a year.",
        lore: "The Brinefolk embalmers are its best customers.");

    public static readonly FloraKind DragonsBloodTree = new(
        "dragonsBloodTree", "Dragon's blood tree", FloraType.Tree, [Biome.HotDesert, Biome.ThornScrub],
        description: "Evergreen tree of about 9 m with a dense umbrella crown, on rock and limestone. Its red resin is used in medicine, varnish, pottery colour and cosmetics.",
        lore: "Pliny's tale that the red is the blood of a dragon crushed by an elephant is told of this resin too. Apothecaries sell it by the tear.");

    public static readonly FloraKind Baobab = new(
        "baobab", "Baobab", FloraType.Tree, [Biome.ThornScrub, Biome.Savanna],
        description: "Deciduous tree to about 20 m with a swollen trunk up to 10 m across, of the thorn woodlands of the savanna. The fruit pulp, leaves and seeds are eaten. The bark gives cordage and cloth.",
        lore: "A village meets under its baobab. The Sunlander council that can depose a king sits in the shade of the oldest.");

    public static readonly FloraKind Mesquite = new(
        "mesquite", "Mesquite", FloraType.Tree, [Biome.HotDesert, Biome.ThornScrub],
        description: "Thorny flat-topped tree of 5 to 10 m on light sandy soils of arid land. The pods make flour and drink. Posts, firewood and charcoal, and a tannin.",
        lore: "The pod flour keeps a year. Duskreader night markets price everything else against it.");

    public static readonly FloraKind Teak = new(
        "teak", "Teak", FloraType.Tree, [Biome.TropicalDryForest],
        description: "Large, mostly deciduous tree over 30 m of the tropical deciduous forests. A first-rate timber. Bark and leaves give a dye.",
        lore: "Rainkeeper kings own every teak in the realm, standing or fallen, and mark each with a seal.");

    public static readonly FloraKind Sal = new(
        "sal", "Sal", FloraType.Tree, [Biome.TropicalDryForest],
        description: "Tree of 20 to 25 m, the main forest tree of its range. Timber. The resin is burnt as incense and caulks boats. The seed gives a butter and a lamp oil, and the leaves serve as plates.",
        lore: "A Rainkeeper feast is eaten off sal leaves, and the count of leaves swept up is the count of guests.");

    public static readonly FloraKind Sandalwood = new(
        "sandalwood", "Sandalwood", FloraType.Tree, [Biome.TropicalDryForest],
        description: "Small slow evergreen tree of 4 to 20 m of dry deciduous and scrub forest. The scented heartwood is carved, burnt as incense and pressed for a perfume oil.",
        lore: "The tree is weighed, not measured, and the roots are dug: nothing of it is left in the ground.");

    public static readonly FloraKind BanyanAndSacredFig = new(
        "banyanAndSacredFig", "Banyan and sacred fig", FloraType.Tree, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Wide-crowned evergreen figs of 15 to 30 m that often start as a seedling on another tree. The banyan drops roots from its branches. Fruit, medicine, a bark fibre, and a latex used as varnish and sealing wax. Pliny wonders at the tree whose branches root and make arbours for shepherds.",
        lore: "A Rainkeeper village council of five sits under one, and nothing said outside its shade is binding.");

    public static readonly FloraKind Neem = new(
        "neem", "Neem", FloraType.Tree, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Fast, long-lived evergreen of about 15 m with a dense crown. Bark, leaves and seed are a mainstay of medicine. Timber, firewood, and a resin used in soap.",
        lore: "Twigs for the teeth, leaves in the grain bin, a branch at the door in fever time.");

    public static readonly FloraKind Kapok = new(
        "kapok", "Kapok", FloraType.Tree, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Deciduous tree of 10 to 30 m, at times 70 m, often spiny and buttressed. The floss around the seeds is a fibre for stuffing. The soft wood is of low grade.",
        lore: "The tallest tree of the forest and the ladder of the dead. Boughwalkers build no platform in one.");

    public static readonly FloraKind Mahogany = new(
        "mahogany", "Mahogany", FloraType.Tree, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Slow evergreen of 30 to 40 m of mixed forest and riverbanks. A high-class furniture timber. The bark gives a dye and a tannin.",
        lore: "One log floated to the coast buys a village's salt for a year.");

    public static readonly FloraKind EbonyAndRosewood = new(
        "ebonyAndRosewood", "Ebony and rosewood", FloraType.Tree, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Ebony is a slow evergreen to 20 m with a black heartwood for furniture, instruments and carving. Rosewood is a tree of 30 to 40 m of monsoon forest with a high-value timber. Pliny notes ebony carried in a triumph.",
        lore: "The black keys of every court harp were once one tree, and its stump is still shown.");

    public static readonly FloraKind RubberTree = new(
        "rubberTree", "Rubber tree", FloraType.Tree, [Biome.TropicalRainForest],
        description: "Fast deciduous tree, over 40 m in the wild, of riverbanks and flooded rain forest. Its latex is the main source of natural rubber.",
        lore: "Boughwalkers seal their rope bridges with it. Lowlanders buy it for balls and for the soles of thieves.");

    public static readonly FloraKind Cinnamon = new(
        "cinnamon", "Cinnamon", FloraType.Tree, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Slow evergreen of 7 to 18 m of moist forest, kept as a bush when cultivated. Bark and leaves flavour food, and the oils go to incense and medicine.",
        lore: "See the cinnamon bird. Rainkeeper spice growers peel it by the quill.");

    public static readonly FloraKind CloveAndNutmeg = new(
        "cloveAndNutmeg", "Clove and nutmeg", FloraType.Tree, [Biome.TropicalRainForest],
        description: "Evergreen trees of maritime forest and humid volcanic lowlands. The clove is a dried flower bud, taken as a spice and for toothache. The nutmeg seed and its mace are spices, and about 8 g of ground nutmeg can kill.",
        lore: "Each grows on a handful of coasts. Wars of the Scattered Age have been fought over a single grove.");

    public static readonly FloraKind Agarwood = new(
        "agarwood", "Agarwood", FloraType.Tree, [Biome.TropicalRainForest],
        description: "Evergreen tree of about 20 m of primary and secondary forest. A dark resin forms in the wood and is burnt as incense, used in perfume and medicine. The inner bark gives a fibre for cloth and rope.",
        lore: "Only a wounded tree makes the resin, and one in many. The gatherers say the tree must first be given a grief.");

    public static readonly FloraKind FeverBarkTree = new(
        "feverBarkTree", "Fever-bark tree", FloraType.Tree, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Evergreen shrub or small tree of 6 to 20 m of cool humid mountains between 1,200 and 3,000 m. The bark is the remedy for fevers and malaria. Too much brings headache, deafness and blindness. In the generator it stands where the rain forest climbs.",
        lore: "Bitterblood apothecaries sell it and are the only ones trusted to dose it.");

    public static readonly FloraKind Logwood = new(
        "logwood", "Logwood", FloraType.Tree, [Biome.TropicalDryForest, Biome.TropicalRainForest, Biome.Mangrove],
        description: "Thorny, gnarled tree to about 15 m of flat marshy lowland that rivers flood. The heartwood gives red and darker dyes, which is its main use. The flowers give honey.",
        lore: "Cut by gangs who live half the year in the swamp and are paid in the other half, if they come out.");

    public static readonly FloraKind FlameOfTheForest = new(
        "flameOfTheForest", "Flame of the forest", FloraType.Tree, [Biome.Savanna, Biome.TropicalDryForest],
        description: "Slow, crooked deciduous tree of 5 to 15 m of drier plains and grassland. The flowers give a yellow to orange dye. A red gum, a bark fibre, and a soft wood that lasts under water.",
        lore: "It flowers leafless at the end of the dry season. Twofold set the Going out by its bloom.");

    public static readonly FloraKind Quebracho = new(
        "quebracho", "Quebracho", FloraType.Tree, [Biome.ThornScrub, Biome.TropicalDryForest],
        description: "Tree of 20 to 25 m of dry plains. The wood is very durable, for posts, and a good fuel. Tannin is extracted from bark and heartwood on a commercial scale.",
        lore: "An axe that fells one is retired and hung up.");

    public static readonly FloraKind Mangrove = new(
        "mangrove", "Mangrove", FloraType.Tree, [Biome.Mangrove],
        description: "Trees and shrubs of muddy, salt or brackish shores. The red mangrove stands 5 to 20 m on arching stilt roots. Timber for posts and marine piling, firewood and charcoal, and a bark that tans. The grey mangrove gives boat timber and red and brown dyes.",
        lore: "Shoalfolk do not cut the seaward row. The one town that did is a sandbar now.");

    public static readonly FloraKind NipaPalm = new(
        "nipaPalm", "Nipa palm", FloraType.Tree, [Biome.Mangrove],
        description: "Clumping palm with leaves to 6 m from a stem that lies in the mud of tidal flats. The sap gives syrup, sugar, vinegar and drink. The leaves thatch and are woven into baskets and mats.",
        lore: "Every roof in a Shoalfolk town is nipa, renewed after the storm season by the whole street.");

    public static readonly FloraKind DwarfWillow = new(
        "dwarfWillow", "Dwarf willow", FloraType.Shrub, [Biome.Tundra],
        description: "The \"low willows\" that Britannica lists with the sedges, cotton grass and rushes of the tundra, where plants keep close to the ground against the wind. No species page was opened.",
        lore: "The Hearthbloods' only firewood above the tree line, cut with a knife and carried in a hat.");

    public static readonly FloraKind LabradorTea = new(
        "labradorTea", "Labrador tea", FloraType.Shrub, [Biome.Tundra, Biome.BorealForest],
        description: "Evergreen shrub of about 1 m of acid bogs. The aromatic leaves make a tea for coughs and colds and stood in for hops in beer. They repel insects. Brewed long in a closed pot, they are narcotic.",
        lore: "A Northmen ale brewed with it is called \"the quarrel\": it goes to the head and then to the fists.");

    public static readonly FloraKind BogMyrtle = new(
        "bogMyrtle", "Bog myrtle", FloraType.Shrub, [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateRainForest],
        description: "Deciduous shrub of about 2 m of bogs, fens and wet heath. Leaves and fruit flavour ale. A wax for candles, a yellow dye, and a repellent of insects and moths. Not for the pregnant.",
        lore: "The ale herb of every people north of the hop line.");

    public static readonly FloraKind Hawthorn = new(
        "hawthorn", "Hawthorn", FloraType.Shrub, [Biome.TemperateGrassland, Biome.WoodlandAndShrubland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Thorny deciduous shrub to 6 m of woods, hedges and thickets. The fruit is eaten. A remedy for the heart. It is planted as a hedge and a windbreak and gives tool handles and fuel.",
        lore: "Halfling fields are hawthorn-hedged, and a gap in the hedge is a gap in the law.");

    public static readonly FloraKind Elder = new(
        "elder", "Elder", FloraType.Shrub, [Biome.TemperateGrassland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Fast deciduous shrub of about 6 m of hedgerows and rich disturbed ground. Flowers and cooked fruit go into wine and preserves. Dyes from bark and fruit. The leaves keep insects off and are poisonous.",
        lore: "Nobody burns elder or cuts it without asking. What is asked is not agreed between any two villages.");

    public static readonly FloraKind Heather = new(
        "heather", "Heather", FloraType.Shrub, [Biome.Tundra, Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateRainForest, Biome.Volcano],
        description: "Evergreen shrub of about 0.6 m of acid moors and heaths. It flavours beer, gives a yellow dye and a tannin, and serves as fuel, thatch, brooms, bedding and rope.",
        lore: "A moorland house is heather from the roof to the bed to the fire.");

    public static readonly FloraKind Sagebrush = new(
        "sagebrush", "Sagebrush", FloraType.Shrub, [Biome.ColdSteppe, Biome.ColdDesert],
        description: "Evergreen shrub of about 2.5 m of dry plains and hills. A bitter leaf tea for colds and aches. Fuel, tinder, a bark fibre and a yellow dye. The seeds are ground for meal.",
        lore: "The smell of the cold desert after rain. Brinefolk say they can smell it through a wall of salt.");

    public static readonly FloraKind Ephedra = new(
        "ephedra", "Ephedra", FloraType.Shrub, [Biome.ColdSteppe, Biome.ColdDesert],
        description: "Evergreen shrub of about 0.4 m of desert, sandy ground and mountain slopes. An old remedy for asthma and hay fever. Dangerous to a weak heart.",
        lore: "Grass rider post riders chew it to stay in the saddle for two days. The third day is paid for.");

    public static readonly FloraKind Saltbush = new(
        "saltbush", "Saltbush", FloraType.Shrub, [Biome.ColdDesert, Biome.HotDesert],
        description: "Evergreen shrub of about 1.8 m of sandy and gravelly desert. Leaves are eaten cooked and the seed ground. Fodder, a windbreak, and a lather for washing.",
        lore: "Where it grows the well is brackish and the mutton needs no salt.");

    public static readonly FloraKind CamelThorn = new(
        "camelThorn", "Camel thorn", FloraType.Shrub, [Biome.ColdSteppe, Biome.ColdDesert, Biome.HotDesert],
        description: "Deciduous spiny shrub to 2 m of saline, dry and barren ground. A sweet \"manna\" forms on the twigs and pods. The root is a famine food.",
        lore: "The manna is shaken onto a cloth at dawn. Caravan law gives it to whoever spread the cloth, on anyone's land.");

    public static readonly FloraKind CreosoteBush = new(
        "creosoteBush", "Creosote bush", FloraType.Shrub, [Biome.HotDesert],
        description: "Slow evergreen shrub of about 4 m of hot desert. A leaf tea for wounds and chests that harms the liver if taken long. Its resin keeps fat from going rancid.",
        lore: "A ring of bushes is one plant older than any kingdom, the Duskreaders say, and they hold their markets inside the rings.");

    public static readonly FloraKind Saguaro = new(
        "saguaro", "Saguaro", FloraType.Shrub, [Biome.HotDesert],
        description: "Columnar ribbed cactus that branches at about 5 m and reaches 15 m. It first flowers at 50 to 75 years and lives 150 to 200. The fruit is eaten, and the woody skeleton is used.",
        lore: "A giant with its arms raised marks a grave or a well. The traveller is expected to know which.");

    public static readonly FloraKind SisalAndAgave = new(
        "sisalAndAgave", "Sisal and agave", FloraType.Shrub, [Biome.HotDesert, Biome.ThornScrub],
        description: "Evergreen succulent rosette of 1.5 to 2 m of the drier tropics that sends up one flower stem of 5 to 6 m and dies. Leaf fibre for rope, nets and paper. A fermented drink from the heart. Living fences.",
        lore: "Noonfolk estates are fenced with it, and the fence is the rope walk's raw stock.");

    public static readonly FloraKind Mastic = new(
        "mastic", "Mastic", FloraType.Shrub, [Biome.WoodlandAndShrubland],
        description: "Slow evergreen shrub of about 5 m of dry hillsides near the sea. The resin is chewed and flavours food. Varnish, a fixative for perfume, and a tannin.",
        lore: "Chewed by sailors to sweeten the breath before they lie to the harbour master.");

    public static readonly FloraKind Oleander = new(
        "oleander", "Oleander", FloraType.Shrub, [Biome.WoodlandAndShrubland, Biome.HotDesert],
        description: "Fast evergreen shrub of about 4 m of river banks and gravels. The whole plant is very poisonous: one leaf has killed a child. A hedge and an insecticide.",
        lore: "An army once roasted its meat on oleander spits, the story goes. The other army won without a fight.");

    public static readonly FloraKind Henna = new(
        "henna", "Henna", FloraType.Shrub, [Biome.HotDesert, Biome.ThornScrub, Biome.TropicalDryForest],
        description: "Evergreen shrub or small tree to 7 m of dry scrub and riverbeds. The leaves dye hair, skin and nails. The flowers give a perfume oil.",
        lore: "A Saltroad bride's hands are painted with the route of her family's caravan.");

    public static readonly FloraKind Tea = new(
        "tea", "Tea", FloraType.Shrub, [Biome.TemperateBroadleafForest, Biome.TemperateRainForest],
        description: "Slow evergreen shrub of about 4 m of shaded mountain forest. The leaf is drunk as a stimulant and an astringent. The seed gives an oil.",
        lore: "Canal folk grow it on the hills above the paddies. An official's rank shows in the leaf he is served.");

    public static readonly FloraKind Coffee = new(
        "coffee", "Coffee", FloraType.Shrub, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Evergreen shrub of 1.5 to 3 m of the understorey of humid highland forest. The roasted seed is a stimulant drink. In the generator it stands on tropical highlands.",
        lore: "Saltroad coffee growers sell the bean and keep the husk for themselves.");

    public static readonly FloraKind Indigo = new(
        "indigo", "Indigo", FloraType.Shrub, [Biome.ThornScrub, Biome.Savanna, Biome.TropicalDryForest],
        description: "Erect shrub of 1 to 2 m of the tropics. The leaves give a deep blue dye.",
        lore: "The dyers' quarter is downstream and downwind, and its people are known by their forearms.");

    public static readonly FloraKind Cotton = new(
        "cotton", "Cotton", FloraType.Shrub, [Biome.HotDesert, Biome.ThornScrub, Biome.Savanna, Biome.TropicalDryForest],
        description: "Plant of about 1.5 m known only from cultivation. The seed floss is spun for cloth and used as stuffing. Twine, rope and paper. The seed gives an oil. Pliny knew of trees that bear wool.",
        lore: "Rainkeeper cotton weavers clothe three peoples and pay the temple a tenth of every bolt.");

    public static readonly FloraKind Mistletoe = new(
        "mistletoe", "Mistletoe", FloraType.Shrub, [Biome.WoodlandAndShrubland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Evergreen shrub about 1 m across that grows on the branches of poplar, apple and other trees. It slows the heart and calms. All parts are slightly poisonous.",
        lore: "Pliny's druids cut it from an oak on the fifth day of the moon, a priest in white with a golden sickle, and catch it in a white cloak. Taken in drink it makes barren beasts fertile and is an antidote to all poisons. Frazer takes it for the golden bough.");

    public static readonly FloraKind ArcticPoppy = new(
        "arcticPoppy", "Arctic poppy", FloraType.Flower, [Biome.IceAndSnow, Biome.Tundra],
        description: "Short-lived perennial of about 0.3 m on stony slopes and river gravels of the far north. Flowers and capsules ease pain and scurvy. The flowers give red and beige dyes. Mildly toxic.",
        lore: "It turns its face with the sun through the nightless summer. Hoarkin children are told it is counting the days for them.");

    public static readonly FloraKind Fireweed = new(
        "fireweed", "Fireweed", FloraType.Flower, [Biome.Tundra, Biome.BorealForest, Biome.TemperateMixedForest, Biome.Volcano],
        description: "Fast perennial of about 1.7 m on rocky and waste ground and woodland edges. Shoots, leaves and pith are eaten. The stems give cordage and the seed hairs tinder. An astringent for the gut and for burns.",
        lore: "The first colour on burnt ground. Charcoal burners' camps are found by it the year after.");

    public static readonly FloraKind Tulip = new(
        "tulip", "Tulip", FloraType.Flower, [Biome.ColdSteppe, Biome.ColdDesert, Biome.TemperateGrassland],
        description: "Bulb with a few blue-green leaves and one bell-shaped flower, native to the inner steppe lands. Grown in gardens for a thousand years, and once the object of a trade mania.",
        lore: "Grass riders pick the wild ones for a girl's hair. In Canal folk cities a striped bulb has been sold for a house.");

    public static readonly FloraKind Sunflower = new(
        "sunflower", "Sunflower", FloraType.Flower, [Biome.TemperateGrassland],
        description: "Fast annual of 0.5 to 3 m of open dry plains. Seeds and their oil are eaten. A yellow dye from the flowers, a purple-black one from the seeds, and fibre from the stem.",
        lore: "Noonfolk, who live by the sun, plant it at the field corners and take its turning as a salute.");

    public static readonly FloraKind Coneflower = new(
        "coneflower", "Coneflower", FloraType.Flower, [Biome.TemperateGrassland],
        description: "Perennial of about 1.2 m of dry limestone prairie. The root is a remedy for sores, wounds and burns and against infection.",
        lore: "The Flinchless, who do not feel their wounds, are taught to chew it whenever they see their own blood.");

    public static readonly FloraKind Peony = new(
        "peony", "Peony", FloraType.Flower, [Biome.WoodlandAndShrubland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Perennial of about 0.6 m of rocky woods and meadows on limestone. The root calms spasms and was given for the falling sickness. The whole plant is poisonous in quantity.",
        lore: "Canal folk courts grow a hundred kinds, and an official is judged by his peony bed.");

    public static readonly FloraKind Asphodel = new(
        "asphodel", "Asphodel", FloraType.Flower, [Biome.WoodlandAndShrubland],
        description: "Perennial of about 1 m of dry hills, rough ground and mountain meadows. The tubers are a cough remedy, were once eaten, and are fermented for spirit. The root is poisonous raw.",
        lore: "It covers the fields no one ploughs any more. The dead are said to walk in a meadow of it.");

    public static readonly FloraKind SaffronCrocus = new(
        "saffronCrocus", "Saffron crocus", FloraType.Flower, [Biome.ColdSteppe, Biome.WoodlandAndShrubland],
        description: "Small corm about 0.1 m high, not known wild. The dried styles flavour and colour food and give a yellow dye. A sedative. Five to ten grams can kill.",
        lore: "Picked before sunrise by the Swiftborn. A pound is a hundred thousand flowers and a month of fingers.");

    public static readonly FloraKind DogRose = new(
        "dogRose", "Dog rose", FloraType.Flower, [Biome.TemperateGrassland, Biome.WoodlandAndShrubland, Biome.TemperateBroadleafForest],
        description: "Fast deciduous shrub of about 3 m of hedges, scrub and roadsides. The hips are taken against colds and scurvy and made into syrup, jam and tea. The petals are eaten.",
        lore: "A rose over a door means the house keeps a secret. Over an inn, that it keeps everyone's.");

    public static readonly FloraKind Lavender = new(
        "lavender", "Lavender", FloraType.Flower, [Biome.WoodlandAndShrubland],
        description: "Slow evergreen shrub of about 1.2 m of dry, grassy, rocky slopes, often on chalk. The oil scents soap and perfume, calms and cleans wounds, and the flowers keep insects away.",
        lore: "Midlander washerwomen take their trade name from it, and their guild is older than the weavers'.");

    public static readonly FloraKind RoseOfJericho = new(
        "roseOfJericho", "Rose of Jericho", FloraType.Flower, [Biome.HotDesert],
        description: "Small grey desert plant that curls its branches into a ball when dry and opens to 30 cm across when wetted.",
        lore: "Saltroad midwives set a dry one in water when labour begins. The child is due when it has opened.");

    public static readonly FloraKind Rafflesia = new(
        "rafflesia", "Rafflesia", FloraType.Flower, [Biome.TropicalRainForest],
        description: "A parasite with no leaves, roots or stem, living as threads inside a forest vine. Only the flower shows: about 1 m across, up to 11 kg, smelling of carrion.",
        lore: "Bitterbloods call it the honest flower: it smells like what it is.");

    public static readonly FloraKind Roseroot = new(
        "roseroot", "Roseroot", FloraType.Herb, [Biome.Tundra, Biome.BorealForest, Biome.Volcano],
        description: "Evergreen clumping perennial of about 0.3 m in the crevices of mountain rocks and sea cliffs of the cold north. A tonic against fatigue. Leaves, shoots and roots are eaten.",
        lore: "Northmen crews chew it on the oar bench. A bride is given a root so that the house will have strong sons.");

    public static readonly FloraKind Yarrow = new(
        "yarrow", "Yarrow", FloraType.Herb, [Biome.BorealForest, Biome.TemperateGrassland, Biome.TemperateMixedForest],
        description: "Upright perennial of about 0.6 m of meadows and pastures. Used for wounds and bleeding, colds and fevers. A hop substitute in beer, and a yellow and green dye.",
        lore: "Soldier's woundwort. A Flinchless drill master will not march without a sack of it.");

    public static readonly FloraKind Wormwood = new(
        "wormwood", "Wormwood", FloraType.Herb, [Biome.ColdSteppe, Biome.TemperateGrassland],
        description: "Perennial of about 1 m of waste land, rocks and screes. A bitter tonic for the liver and digestion and a worm remedy. It drives off insects and mice. Poisonous in quantity.",
        lore: "Strewn in a granary against mice, and steeped in the spirit that Orc hearths drink before a raid.");

    public static readonly FloraKind Liquorice = new(
        "liquorice", "Liquorice", FloraType.Herb, [Biome.ColdSteppe, Biome.WoodlandAndShrubland],
        description: "Perennial to about 1.2 m of dry open places, spreading by rhizomes. The root sweetens and flavours and soothes coughs. Too much raises the blood pressure.",
        lore: "Caravan children are paid in liquorice root, and so are informers.");

    public static readonly FloraKind Chamomile = new(
        "chamomile", "Chamomile", FloraType.Herb, [Biome.ColdSteppe, Biome.TemperateGrassland, Biome.TemperateBroadleafForest],
        description: "Annual to 0.5 m of sandy arable land and saline steppe. The flower tea calms the stomach and the nerves. A yellow dye and a hair rinse.",
        lore: "The Halfling answer to every illness, and to most bad news.");

    public static readonly FloraKind Sage = new(
        "sage", "Sage", FloraType.Herb, [Biome.WoodlandAndShrubland],
        description: "Upright evergreen shrub of about 0.6 m of dry banks and stony ground. Antiseptic and astringent, a gargle. It flavours food. Toxic in excess.",
        lore: "\"Why should he die who has sage in his garden\" is a Midlander proverb and a Saltroad joke.");

    public static readonly FloraKind ThymeAndRosemary = new(
        "thymeAndRosemary", "Thyme and rosemary", FloraType.Herb, [Biome.WoodlandAndShrubland],
        description: "Evergreen shrubs of dry slopes, rocks and scrub near the sea, thyme a mat of 0.2 m and rosemary a bush of 1.5 m. They flavour food. Thyme is a remedy for coughs, rosemary a tonic for low spirits. Their oils go into soap and perfume.",
        lore: "Rosemary is carried at weddings and funerals. The same sprig will do for both, say the Swiftborn, who have little time between.");

    public static readonly FloraKind OpiumPoppy = new(
        "opiumPoppy", "Opium poppy", FloraType.Herb, [Biome.TemperateGrassland, Biome.WoodlandAndShrubland],
        description: "Annual of about 0.6 m, not known wild. The dried latex kills pain and brings sleep and is highly addictive. The seeds and their oil are eaten, and the oil serves for lamps and paint.",
        lore: "The surgeon's friend and the debtor's ruin. In many towns only the temple may sell it.");

    public static readonly FloraKind Valerian = new(
        "valerian", "Valerian", FloraType.Herb, [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest],
        description: "Perennial of about 1.5 m of grassland, scrub and woods. The root is a tranquilliser, for sleep and cramps. Long use becomes a habit.",
        lore: "Cats will follow whoever carries it. Catfolk consider the joke old.");

    public static readonly FloraKind StJohnsWort = new(
        "stJohnsWort", "St John's wort", FloraType.Herb, [Biome.TemperateGrassland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Perennial of about 0.9 m of open woods, hedge banks and dry grassland. Taken against low spirits. Flowers and leaves give yellow, gold, brown and red dyes. It makes the skin burn in sunlight.",
        lore: "Gathered at midsummer and hung in the byre against fire and worse.");

    public static readonly FloraKind Foxglove = new(
        "foxglove", "Foxglove", FloraType.Herb, [Biome.TemperateBroadleafForest, Biome.TemperateRainForest],
        description: "Biennial of about 1.2 m of acid soils in woods and on heaths. The leaves act on the heart. The dose that heals is close to the dose that kills.",
        lore: "A physician is someone who knows how much. A poisoner is someone who knows a little more.");

    public static readonly FloraKind Comfrey = new(
        "comfrey", "Comfrey", FloraType.Herb, [Biome.TemperateBroadleafForest],
        description: "Fast upright perennial of about 1.2 m of damp meadows, woods and streamsides. Laid on cuts, bruises, sprains and broken bones. Taken inwardly, it harms the liver.",
        lore: "\"Knitbone\" in every language of the Midlands.");

    public static readonly FloraKind Angelica = new(
        "angelica", "Angelica", FloraType.Herb, [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateRainForest],
        description: "Biennial of about 1.5 m of moist shady places. Stalks, leaves and roots are eaten and the seed flavours drink. A remedy for the digestion and the circulation.",
        lore: "Northmen candy the stalks for the winter feast. It is the only sweet thing in the house until the bees wake.");

    public static readonly FloraKind GentianAndArnica = new(
        "gentianAndArnica", "Gentian and arnica", FloraType.Herb, [Biome.BorealForest, Biome.TemperateGrassland, Biome.TemperateMixedForest],
        description: "Perennials of high mountain pastures. The gentian root is a bitter tonic for the digestion and once flavoured beer. Arnica is laid on bruises and sprains, on unbroken skin only: swallowed, it can kill.",
        lore: "Dwarf brewers bitter their ale with gentian. Avalanche rescuers carry arnica.");

    public static readonly FloraKind Nettle = new(
        "nettle", "Nettle", FloraType.Herb, [Biome.TemperateGrassland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Fast perennial of about 1.2 m of hedgerows, woods and rich waste ground. Young leaves are eaten as greens. The stem fibre makes string and cloth. Green and yellow dyes. The sting goes with cooking.",
        lore: "Shirts of nettle cloth were what the poor wore through the Ashen Years, when the flax failed.");

    public static readonly FloraKind Woad = new(
        "woad", "Woad", FloraType.Herb, [Biome.TemperateGrassland, Biome.TemperateBroadleafForest],
        description: "Biennial of about 1 m of cliffs and cornfields, often on chalk. The leaves give a blue dye and preserve wood.",
        lore: "The blue of the north. Northmen sworn guards are painted with it before a fight they do not expect to leave.");

    public static readonly FloraKind Madder = new(
        "madder", "Madder", FloraType.Herb, [Biome.TemperateGrassland, Biome.WoodlandAndShrubland],
        description: "Evergreen perennial of about 1 m of hedgerows and neglected ground. The roots give a red dye. The prickly leaves polish metal.",
        lore: "Soldiers' red. A realm's madder fields are counted with its armouries.");

    public static readonly FloraKind Flax = new(
        "flax", "Flax", FloraType.Herb, [Biome.TemperateGrassland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Annual of about 0.7 m, not known wild. The stem fibre makes cloth, sails, nets and paper. The seed is eaten, and its oil goes into paint and varnish.",
        lore: "A Midlander girl spins her own shroud first, so that everything she spins afterwards is profit.");

    public static readonly FloraKind Hemp = new(
        "hemp", "Hemp", FloraType.Herb, [Biome.ColdSteppe, Biome.TemperateGrassland, Biome.TemperateBroadleafForest],
        description: "Annual of about 2.5 m of rich soils near houses. Fibre for cloth and rope. Seed and oil are eaten. It eases pain and sickness and can intoxicate.",
        lore: "Every hull that carries Northmen carries a field of hemp in its rigging.");

    public static readonly FloraKind Ginseng = new(
        "ginseng", "Ginseng", FloraType.Herb, [Biome.TemperateMixedForest],
        description: "Perennial of about 0.8 m of mountain forests. The root is a tonic against weakness, sleeplessness and strain.",
        lore: "A root shaped like a man is worth his weight in silver. Canal folk physicians pay Amberblood diggers and ask no questions.");

    public static readonly FloraKind Monkshood = new(
        "monkshood", "Monkshood", FloraType.Herb, [Biome.BorealForest, Biome.TemperateMixedForest],
        description: "Perennial of about 1.5 m of damp shady places and moist meadows. Highly toxic to the nerves: even touching it numbs the skin. The root was used outwardly against pain.",
        lore: "Wolfsbane: herders of the north tip their wolf arrows with it and bury the wolf where it falls.");

    public static readonly FloraKind DeadlyNightshade = new(
        "deadlyNightshade", "Deadly nightshade", FloraType.Herb, [Biome.WoodlandAndShrubland, Biome.TemperateBroadleafForest],
        description: "Perennial of about 0.9 m of woods, thickets and hedges on limy ground. The whole plant is very poisonous, most of all the root and the ripe berries. It widens the pupils.",
        lore: "Courtesans drop it in the eyes to look wide awake, and in the cup to make sure the other does not.");

    public static readonly FloraKind Hemlock = new(
        "hemlock", "Hemlock", FloraType.Herb, [Biome.TemperateGrassland, Biome.WoodlandAndShrubland, Biome.TemperateBroadleafForest],
        description: "Biennial of about 2 m of waste ground and damp places. Very poisonous, the seeds most: death comes by suffocation. Once given as a sedative and against pain.",
        lore: "The cup that the old city courts offered a condemned citizen, as a courtesy.");

    public static readonly FloraKind Rhubarb = new(
        "rhubarb", "Rhubarb", FloraType.Herb, [Biome.ColdSteppe, Biome.ColdDesert],
        description: "Clumping perennial of up to 3 m of scrub, rocky ground and streamsides at high elevation. The root is a laxative and a tonic for the digestion. The leaves are poisonous.",
        lore: "It crosses half the world by caravan, and each hand that carries it doubles the price.");

    public static readonly FloraKind Glasswort = new(
        "glasswort", "Glasswort", FloraType.Herb, [Biome.ColdDesert, Biome.Mangrove],
        sea: true,
        description: "Annual of about 0.3 m of coastal sands, mudflats and salt marsh. The young stems are a pot herb. The ash is rich in soda, for soap and glass.",
        lore: "Brinefolk soda burners and glassmakers cut it by the cartload at the autumn low tides.");

    public static readonly FloraKind CloverAndLucerne = new(
        "cloverAndLucerne", "Clover and lucerne", FloraType.Herb, [Biome.TemperateGrassland, Biome.TemperateBroadleafForest],
        description: "Perennials of meadows and pastures, lucerne with a deep taproot. They feed the soil and are dug in as green manure. Leaves and sprouts are eaten. A yellow dye.",
        lore: "\"Clover in, wheat out\" is the whole of Halfling farming as they explain it to others.");

    public static readonly FloraKind Silphium = new(
        "silphium", "Silphium", FloraType.Herb, [Biome.WoodlandAndShrubland, Biome.HotDesert],
        description: "A herb of one dry coast whose juice was prized as medicine and perfume and sold for its weight in silver. It vanished when the land was let for sheep, and the last stalk found was sent to the emperor as a curiosity. Extinct in our world. Its relative the giant fennel is a perennial of 2.5 m of dry hills whose gum is burnt as incense and whose pith is a slow tinder.",
        lore: "Here it survives in a few zones. The Saltroad clans that hold them do not say which.");

    public static readonly FloraKind Dittany = new(
        "dittany", "Dittany", FloraType.Herb, [Biome.WoodlandAndShrubland],
        description: "Perennial of about 0.2 m of shady rocks in dry high mountains, native to one island. Once a wound herb. The leaves flavour drink and make a tea.",
        lore: "Wounded goats are said to seek it out, and goatherds to follow the goats.");

    public static readonly FloraKind Aloe = new(
        "aloe", "Aloe", FloraType.Herb, [Biome.HotDesert, Biome.ThornScrub],
        description: "Evergreen succulent of 0.6 to 1 m of maritime sands and rocks. The leaf gel is laid on wounds and burns. The sap is a laxative.",
        lore: "Every caravan cook grows one in a pot on the lead camel.");

    public static readonly FloraKind Senna = new(
        "senna", "Senna", FloraType.Herb, [Biome.HotDesert, Biome.ThornScrub, Biome.Savanna],
        description: "Deciduous shrub to 3 m of semi-desert scrub, grassland and riverbanks. Leaves and pods are an old purge.",
        lore: "Sold in the night markets of the Duskreaders next to the dates, as its remedy.");

    public static readonly FloraKind DevilsClaw = new(
        "devilsClaw", "Devil's claw", FloraType.Herb, [Biome.ThornScrub, Biome.Savanna],
        description: "Sprawling perennial with fleshy tubers, of veld and waste ground on clay or sand. The bitter root eases pain and swelling. The spiny fruits lame the feet.",
        lore: "Sunlander herders dig the root for their own joints and curse the fruit for their cattle's hooves.");

    public static readonly FloraKind HolyBasil = new(
        "holyBasil", "Holy basil", FloraType.Herb, [Biome.TropicalDryForest],
        description: "Aromatic perennial of 0.3 to 1 m with a woody base. A remedy for fevers, colds and the digestion. The stems are cut into prayer beads, and the oil repels insects.",
        lore: "A pot of it stands in every Rainkeeper courtyard. The house is not a house until it is planted.");

    public static readonly FloraKind Ipecac = new(
        "ipecac", "Ipecac", FloraType.Herb, [Biome.TropicalRainForest],
        description: "Shrub of about 0.5 m of the rain forest understorey. The root brings up vomit and phlegm and is given for coughs and dysentery. An overdose is dangerous.",
        lore: "What a Bitterblood antidote maker reaches for first: most poisons are best met coming back up.");

    public static readonly FloraKind GingerAndTurmeric = new(
        "gingerAndTurmeric", "Ginger and turmeric", FloraType.Herb, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Perennial herbs of about 1 m with spreading rhizomes, known only from cultivation. Ginger flavours food and settles the stomach. Turmeric is a spice and a yellow to orange dye for silk and wool.",
        lore: "Rainkeeper brides are rubbed yellow with turmeric.");

    public static readonly FloraKind ThornApple = new(
        "thornApple", "Thorn apple", FloraType.Herb, [Biome.HotDesert, Biome.ThornScrub, Biome.TropicalDryForest],
        description: "Erect annual to 2 m of waste places and sandy riverbanks. All parts are poisonous and narcotic. Given for asthma and pain and before surgery. The gap between dose and death is small.",
        lore: "A Sunlander diviner takes it once, at initiation, and speaks of what he saw for the rest of his life.");

    public static readonly FloraKind CloudberryAndCrowberry = new(
        "cloudberryAndCrowberry", "Cloudberry and crowberry", FloraType.Fruit, [Biome.Tundra, Biome.BorealForest],
        description: "Low plants of about 0.3 m of cool bogs, moors and mountain tops. Both fruits are eaten raw or cooked and give a purple dye.",
        lore: "Cloudberry bogs are owned by families in Northmen law, and trespass in berry time is paid for in silver.");

    public static readonly FloraKind Bilberry = new(
        "bilberry", "Bilberry", FloraType.Fruit, [Biome.Tundra, Biome.BorealForest, Biome.TemperateMixedForest],
        description: "Suckering shrub of about 0.2 m of heaths, moors and woods on acid soil. Sweet fruit for eating and preserves. A blue or black dye and an ink from the fruit.",
        lore: "Children come home blue to the elbows, and the scribe buys what they did not eat.");

    public static readonly FloraKind RaspberryAndBramble = new(
        "raspberryAndBramble", "Raspberry and bramble", FloraType.Fruit, [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest],
        description: "Suckering shrub of about 2 m of hedgerows, woodland edges and neglected land. Fruit, shoots and a leaf tea that is given in childbirth. A purple-blue dye.",
        lore: "The hedge that feeds the poor. No lord has managed to tax it.");

    public static readonly FloraKind Salmonberry = new(
        "salmonberry", "Salmonberry", FloraType.Fruit, [Biome.TemperateRainForest],
        description: "Deciduous shrub of about 1.8 m of moist places in and around woods on the wet coast. Fruit and peeled shoots are eaten. The leaves and root are astringent.",
        lore: "It ripens when the first salmon run, and is eaten with them.");

    public static readonly FloraKind SeaBuckthorn = new(
        "seaBuckthorn", "Sea buckthorn", FloraType.Fruit, [Biome.ColdSteppe, Biome.ColdDesert],
        sea: true,
        description: "Deciduous thorny shrub of about 6 m of coasts, dunes and sea cliffs, and inland across Asia. The sour fruit and its oil are a tonic and are laid on burns. Yellow and brown dyes, fuel and charcoal. It holds loose soil.",
        lore: "Grass riders feed it to tired horses, and their word for it means \"shining horse\".");

    public static readonly FloraKind Hazel = new(
        "hazel", "Hazel", FloraType.Fruit, [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Deciduous shrub or tree of about 6 m of woods and hedgerows. Nuts and their oil. The rods make baskets. Charcoal.",
        lore: "A forked hazel rod finds water and ore in the right hands. Every well-finder owns one, and no two agree on how it is held.");

    public static readonly FloraKind Apple = new(
        "apple", "Apple", FloraType.Fruit, [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Deciduous tree of about 9 m, not known truly wild. The fruit is eaten raw, cooked and dried. The wood is turned and burnt. The seeds are poisonous in quantity.",
        lore: "Halflings keep an orchard behind every burrow and sell cider to people who have never seen a Halfling sober or drunk.");

    public static readonly FloraKind SweetChestnut = new(
        "sweetChestnut", "Sweet chestnut", FloraType.Fruit, [Biome.WoodlandAndShrubland, Biome.TemperateBroadleafForest],
        description: "Deciduous tree to about 30 m of mountain woods. The nuts are eaten roasted or ground to flour. Good fuel, fence posts and carpentry. The bark tans.",
        lore: "The bread tree of hill villages that have no ploughland.");

    public static readonly FloraKind Walnut = new(
        "walnut", "Walnut", FloraType.Fruit, [Biome.ColdSteppe, Biome.WoodlandAndShrubland, Biome.TemperateBroadleafForest],
        description: "Rounded deciduous tree of about 20 m. Nuts and oil. Dyes and a tannin. A fine timber and a drying oil for paint.",
        lore: "Planted at a son's birth for the furniture of his wedding. Nothing grows under it, and nobody sleeps there twice.");

    public static readonly FloraKind Olive = new(
        "olive", "Olive", FloraType.Fruit, [Biome.WoodlandAndShrubland],
        description: "Slow evergreen tree of about 10 m of woods and scrub in dry rocky places. The cured fruit is eaten. The oil is food, medicine, soap, lamp fuel and lubricant. A hard wood for turning.",
        lore: "A grove outlives the realm that planted it. Swiftborn pickers were made for the harvest and are still paid by it.");

    public static readonly FloraKind Fig = new(
        "fig", "Fig", FloraType.Fruit, [Biome.WoodlandAndShrubland, Biome.HotDesert],
        description: "Deciduous tree of about 6 m among rocks and scrub on hot dry soils. The fruit is eaten fresh and dried and loosens the bowels. The latex curdles milk and burns the eyes.",
        lore: "The traveller's tree: it fruits twice and asks for nothing. To cut one down by a road is a curse.");

    public static readonly FloraKind Pomegranate = new(
        "pomegranate", "Pomegranate", FloraType.Fruit, [Biome.WoodlandAndShrubland, Biome.HotDesert, Biome.ThornScrub],
        description: "Deciduous shrub or small tree of 4 to 10 m on dry limestone soils. The fruit and juice are eaten. Rind and flowers give a red dye, an ink and a tannin. The bark kills tapeworm and can kill the patient.",
        lore: "Whoever eats in the house of the dead stays there, the old stories say. Saltroad hosts offer one to seal a debt.");

    public static readonly FloraKind Almond = new(
        "almond", "Almond", FloraType.Fruit, [Biome.ColdSteppe, Biome.WoodlandAndShrubland],
        description: "Deciduous tree of about 6 m of thickets and rocky places. The seeds are eaten raw, roasted and ground, and give an oil for soap and the skin. The bitter kind is poisonous.",
        lore: "The first blossom of the year. Poisoners prize the bitter tree that looks the same.");

    public static readonly FloraKind Carob = new(
        "carob", "Carob", FloraType.Fruit, [Biome.WoodlandAndShrubland],
        description: "Evergreen tree of about 15 m of rocky places near the sea. The sweet pods are eaten or ground and feed stock. The seed gives a flour and a gum.",
        lore: "Jewellers weigh gems against its seeds, which are all of one weight, or so the jewellers say.");

    public static readonly FloraKind Citron = new(
        "citron", "Citron", FloraType.Fruit, [Biome.WoodlandAndShrubland, Biome.TemperateBroadleafForest, Biome.TropicalDryForest],
        description: "Evergreen shrub or small tree to 4 m, known only in cultivation. The fruit and its candied peel are eaten. A perfume, and a repellent of moths.",
        lore: "A ship that carries them loses no teeth, and Canal folk captains guard the knowledge like a chart.");

    public static readonly FloraKind DatePalm = new(
        "datePalm", "Date palm", FloraType.Fruit, [Biome.HotDesert],
        description: "Evergreen palm of 25 to 30 m, not known truly wild. The fruit is a staple and a sweetener. Sap, thatch, fibre for rope, baskets and mats, wood and fuel.",
        lore: "The Saltroad date gardener counts his palms as a herder counts cattle, and knows each by the taste.");

    public static readonly FloraKind PricklyPear = new(
        "pricklyPear", "Prickly pear", FloraType.Fruit, [Biome.WoodlandAndShrubland, Biome.HotDesert, Biome.ThornScrub],
        description: "Evergreen cactus to about 5 m of dry, rocky places. The sweet fruit and the cooked pads are eaten. The pads feed stock, and the plant makes a fence. The fine barbed spines stay in the skin. It is the host of the cochineal insect.",
        lore: "A hedge that feeds the goats, the children and the dyer.");

    public static readonly FloraKind Jujube = new(
        "jujube", "Jujube", FloraType.Fruit, [Biome.ColdSteppe, Biome.HotDesert, Biome.ThornScrub],
        description: "Fast, often thorny deciduous tree of about 10 m on dry stony slopes. The fruit is eaten fresh and dried and is a tonic for sleep. Fuel, charcoal and hedging.",
        lore: "Travellers who eat it in a strange land are said to forget the way home. The innkeepers who serve it do not deny this.");

    public static readonly FloraKind Watermelon = new(
        "watermelon", "Watermelon", FloraType.Fruit, [Biome.HotDesert, Biome.ThornScrub, Biome.Savanna],
        description: "Trailing annual with stems to 4 m of open ground in desert country. The fruit is water and food. The seeds are roasted and pressed for oil.",
        lore: "The wild kind is the hunter's well. Duskreaders find the cool fruit in the dark as others find a lamp.");

    public static readonly FloraKind Shea = new(
        "shea", "Shea", FloraType.Fruit, [Biome.Savanna],
        description: "Deciduous tree of 7 to 15 m with a dense spreading crown, of open parkland savanna. The seed fat is shea butter. Timber and charcoal.",
        lore: "The women's tree: the nuts and the butter money are theirs by Sunlander custom.");

    public static readonly FloraKind Tamarind = new(
        "tamarind", "Tamarind", FloraType.Fruit, [Biome.Savanna, Biome.TropicalDryForest],
        description: "Slow tree of 20 to 30 m of low woodland, savanna and riverbanks, often by termite mounds. Pods, leaves and seeds are eaten. Timber, charcoal, a tannin and a leaf dye.",
        lore: "The sour pulp polishes brass, and temple lamps are cleaned with nothing else.");

    public static readonly FloraKind Mango = new(
        "mango", "Mango", FloraType.Fruit, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Large evergreen of 10 to 45 m with an umbrella crown. Fruit. Timber for building and boats. Bark and leaves dye silk. The sap can raise a rash.",
        lore: "A Rainkeeper king is remembered by the mango groves he planted along the roads.");

    public static readonly FloraKind BananaAndPlantain = new(
        "bananaAndPlantain", "Banana and plantain", FloraType.Fruit, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Evergreen giant herb of about 3 m of moist ravines and slopes. Fruit, flower and stem core are eaten. Fibre for cloth, rugs and paper. The leaves wrap food.",
        lore: "The plate, the roof in a shower and the meal are the same plant.");

    public static readonly FloraKind Coconut = new(
        "coconut", "Coconut", FloraType.Fruit, [Biome.TropicalDryForest, Biome.TropicalRainForest, Biome.Mangrove],
        description: "Single-stemmed palm to 30 m of tropical seashores. The seed gives food, milk and oil. The husk fibre makes mats and rope. Timber, and charcoal from the shell.",
        lore: "It floats to a new shore by itself. Shoalfolk claim a beach by planting three.");

    public static readonly FloraKind Cacao = new(
        "cacao", "Cacao", FloraType.Fruit, [Biome.TropicalRainForest],
        description: "Small evergreen tree of about 8 m of the understorey of wet lowland rain forest. The seeds give cocoa and a fat.",
        lore: "Boughwalkers drink it bitter and sell it to people who add honey and call it a luxury.");

    public static readonly FloraKind KolaNut = new(
        "kolaNut", "Kola nut", FloraType.Fruit, [Biome.TropicalRainForest],
        description: "Evergreen understorey tree of 9 to 12 m of lowland forest. The seeds are a stimulant, chewed or made into drink. Timber for furniture and boats.",
        lore: "Split and shared before any Sunlander bargain. To refuse the half is to refuse the deal.");

    public static readonly FloraKind OilPalm = new(
        "oilPalm", "Oil palm", FloraType.Fruit, [Biome.TropicalRainForest],
        description: "Single-stemmed palm of 20 to 30 m of open forest on wet sandy soils by rivers. Palm oil and palm wine. The leaflets give rope fibre and the shells fuel a furnace.",
        lore: "Sunlander smelters fire their furnaces with the shells and oil their iron with the fruit.");

    public static readonly FloraKind BrazilNut = new(
        "brazilNut", "Brazil nut", FloraType.Fruit, [Biome.TropicalRainForest],
        description: "Very large evergreen of 25 to 56 m on deep alluvial soil that rarely floods. The seeds are eaten. Durable timber.",
        lore: "The fruit falls like a thrown stone. Gatherers work in wide hats and short visits.");

    public static readonly FloraKind ArecaPalm = new(
        "arecaPalm", "Areca palm", FloraType.Fruit, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Single-stemmed palm of 15 to 30 m of the understorey of wet forest. The seed is chewed as a stimulant. A tannin for dyeing. Too much brings vomiting and stupor.",
        lore: "Offered to every guest in Rainkeeper country. The red spit on a road tells how far the next town is.");

    public static readonly FloraKind SagoPalm = new(
        "sagoPalm", "Sago palm", FloraType.Fruit, [Biome.TropicalRainForest, Biome.Mangrove],
        description: "Clumping palm of 6 to 25 m of lowland freshwater swamp. The pith of the stem is washed for starch, and a stem dies after it flowers. The leaves thatch.",
        lore: "One trunk feeds a family for a month, and Bitterbloods farm nothing else.");

    public static readonly FloraKind PalmyraPalm = new(
        "palmyraPalm", "Palmyra palm", FloraType.Fruit, [Biome.Savanna, Biome.TropicalDryForest],
        description: "Very tall single-stemmed palm of 20 to 30 m of hot dry monsoon country on sandy and alluvial soil. Sap, fruit and young seeds are food. Timber, fibre and thatch.",
        lore: "The leaf is the Rainkeeper scribe's page, scratched with a stylus and rubbed with soot.");

    public static readonly FloraKind Cottongrass = new(
        "cottongrass", "Cottongrass", FloraType.Grass, [Biome.Tundra, Biome.BorealForest],
        description: "Sedge of about 0.6 m of peat bogs, acid meadows and marshes. The white seed hairs make candle wicks, tinder and pillow stuffing. The leaves are woven into mats.",
        lore: "When the bog turns white, the reindeer calves have been born and the herders may move.");

    public static readonly FloraKind FeatherGrass = new(
        "featherGrass", "Feather grass", FloraType.Grass, [Biome.ColdSteppe, Biome.TemperateGrassland],
        description: "The plumed bunch grass that gives the steppe its silver sheen in the wind. General knowledge no page on it could be opened.",
        lore: "Grass riders say the steppe has a pelt, and that it should be stroked the right way: they ride with the wind when they can.");

    public static readonly FloraKind Tallgrass = new(
        "tallgrass", "Tallgrass", FloraType.Grass, [Biome.TemperateGrassland],
        description: "Clump-forming perennial grass about 2 m tall of prairies, open ground and open woods. Forage and hay for horses and cattle.",
        lore: "A rider can be lost in it standing. Widegaze build their mounds to see over it.");

    public static readonly FloraKind WildBarley = new(
        "wildBarley", "Wild barley", FloraType.Grass, [Biome.ColdSteppe, Biome.TemperateGrassland, Biome.WoodlandAndShrubland],
        description: "The wild grass from which barley was bred about ten thousand years ago. Barley resists dry heat, grows from the subarctic to the desert edge, and is fodder, malt for beer, and bread and porridge.",
        lore: "Gnome seedsmen keep the wild grass in sealed jars beside the tame, in case the tame is lost again.");

    public static readonly FloraKind Esparto = new(
        "esparto", "Esparto", FloraType.Grass, [Biome.WoodlandAndShrubland, Biome.HotDesert],
        description: "Grass of 1 to 1.2 m with clustered wiry stems, of dry sandy soil near southern coasts. Fibre for ropes, sandals, baskets and mats. The leaves make paper. Young plants are forage.",
        lore: "The sandals of every Saltroad porter, and the rope of every well.");

    public static readonly FloraKind ReedAndCattail = new(
        "reedAndCattail", "Reed and cattail", FloraType.Grass, [Biome.BorealForest, Biome.TemperateGrassland, Biome.WoodlandAndShrubland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest, Biome.Mangrove],
        description: "Tall perennials of 1.5 to 3.6 m of shallow water and wet ground, found almost worldwide. Reed thatches and makes baskets, paper and string. Cattail gives starchy roots, mats, tinder, rush lights and stuffing.",
        lore: "A marsh village owes its lord reeds, not grain, and thatches his hall every seventh year.");

    public static readonly FloraKind Papyrus = new(
        "papyrus", "Papyrus", FloraType.Grass, [Biome.HotDesert, Biome.Savanna, Biome.TropicalRainForest],
        description: "Clump-forming sedge to 5 m in great stands in swamps, shallow lakes and along streams. Paper, boats, cordage, sandals, mats and huts. Rhizomes and stems are eaten. Herodotus has the marsh people eat the lower stalk baked.",
        lore: "The archives of the Old Realms were written on it, and what survives of them survives where it is dry.");

    public static readonly FloraKind Bamboo = new(
        "bamboo", "Bamboo", FloraType.Grass, [Biome.TemperateBroadleafForest, Biome.TemperateRainForest, Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Fast evergreen giant grass of about 8 m, of woodland and mountain slopes. The young shoots are eaten. Timber, water pipes, weaving and paper.",
        lore: "Canal folk scaffolding, water pipes and brush handles. It flowers once in a lifetime, and a famine follows the rats that follow the seed.");

    public static readonly FloraKind ElephantGrass = new(
        "elephantGrass", "Elephant grass", FloraType.Grass, [Biome.Savanna, Biome.TropicalRainForest],
        description: "Clumping grass with cane-like stems of 3 to 7 m, of damp grassland and forest edges. Forage. Fences, huts and thatch.",
        lore: "The grass that hides the elephant and the lion. Sunlander herders burn it at the end of the dry season and walk behind the fire.");

    public static readonly FloraKind Sorghum = new(
        "sorghum", "Sorghum", FloraType.Grass, [Biome.ThornScrub, Biome.Savanna],
        description: "Vigorous annual grass up to 5 m of the semi-arid tropics. Grain and flour, and a syrup from the sweet stems. Brooms, fencing, mats and roofing. The young or wilted plant is poisonous to stock.",
        lore: "Millet and sorghum are the Sunlander grains, and the beer of every funeral.");

    public static readonly FloraKind SugarCane = new(
        "sugarCane", "Sugar cane", FloraType.Grass, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Large perennial grass with canes of 2 to 3 m and more, known only from cultivation. Sugar, syrup and molasses. The stem is chewed.",
        lore: "White sugar is a Rainkeeper secret and a physician's drug everywhere else.");

    public static readonly FloraKind WildRice = new(
        "wildRice", "Wild rice", FloraType.Grass, [Biome.TropicalDryForest, Biome.TropicalRainForest, Biome.Mangrove],
        description: "Perennial grass to 2 m of swamps, pond and stream edges and ditches, in water to 30 cm. The seed is cooked like rice and is a famine food. It crosses with the crop and is a weed of the paddy.",
        lore: "Rainkeeper reservoir keepers weed it out of the paddies and eat it in bad years.");

    public static readonly FloraKind Hops = new(
        "hops", "Hops", FloraType.Vine, [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Fast perennial climber of about 7 m of riverbanks and moist thickets. The cones flavour beer and bring sleep. Young shoots are eaten. Stem fibre for cloth and paper. The page read describes the plant from another continent's range.",
        lore: "The line between ale lands and beer lands is the hop line, and brewers have fought over it.");

    public static readonly FloraKind GrapeVine = new(
        "grapeVine", "Grape vine", FloraType.Vine, [Biome.WoodlandAndShrubland, Biome.TemperateBroadleafForest],
        description: "Fast deciduous climber of about 15 m of riversides and damp woods. The fruit is eaten fresh and dried and made into wine. The leaves are eaten. Seed oil and cream of tartar.",
        lore: "The vineyards of the Old Realms went wild in the Ashen Years. The Swiftborn were made to dress them.");

    public static readonly FloraKind BlackPepper = new(
        "blackPepper", "Black pepper", FloraType.Vine, [Biome.TropicalRainForest],
        description: "Woody climber to 10 m with clinging roots. The dried fruit is black and white pepper. A remedy for the digestion and for fever. Pliny knew the long, the white and the black kind and their prices.",
        lore: "Counted out by the corn in northern markets, and taken as rent.");

    public static readonly FloraKind Vanilla = new(
        "vanilla", "Vanilla", FloraType.Vine, [Biome.TropicalRainForest],
        description: "Climbing orchid with a succulent stem of 5 to 15 m and aerial roots, of warm wet lowland forest. The cured seed pods flavour sweet food and scent perfume.",
        lore: "Each flower opens for one morning and is fertilised by hand. Boughwalker fingers are the right length.");

    public static readonly FloraKind Rattan = new(
        "rattan", "Rattan", FloraType.Vine, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Spiny climbing palm with stems as thick as a finger that pass 30 m. The stems make baskets, furniture, rope and hanging bridges. The shoots are eaten.",
        lore: "The Boughwalker high roads are rattan, renewed strand by strand so that no bridge is ever old or new.");

    public static readonly FloraKind CurareVine = new(
        "curareVine", "Curare vine", FloraType.Vine, [Biome.TropicalRainForest],
        description: "Woody climber with stems to 30 m into the canopy. The source of an arrow poison that kills by stopping the breath, and only if it enters the blood: swallowed, it does no harm.",
        lore: "A hunter tests the brew on a frog and counts its jumps. Three is good poison.");

    public static readonly FloraKind Yam = new(
        "yam", "Yam", FloraType.Vine, [Biome.Savanna, Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Perennial climber with yearly stems to 15 m and a large tuber, not known wild. The tuber is boiled or baked. Raw, it is toxic.",
        lore: "The yam barn shows a Sunlander farmer's standing, and the first tuber of the year is the king's.");

    public static readonly FloraKind BottleGourd = new(
        "bottleGourd", "Bottle gourd", FloraType.Vine, [Biome.ThornScrub, Biome.Savanna, Biome.TropicalDryForest],
        description: "Fast annual climber with stems of about 9 m, not known wild. The young fruit is eaten. The hard dry shell makes bottles, bowls, ladles and instruments.",
        lore: "The first pot and the first drum. A hunter calls the jaguar with one.");

    public static readonly FloraKind Colocynth = new(
        "colocynth", "Colocynth", FloraType.Vine, [Biome.HotDesert, Biome.ThornScrub],
        description: "Trailing perennial of sand dunes with a woody root. The dried pulp of the unripe fruit is a violent purge and a poison in excess. The seeds are roasted and give a lamp oil.",
        lore: "The bitter apple: it looks like water in the sand and has killed more lost men than thirst.");

    public static readonly FloraKind FlyAgaric = new(
        "flyAgaric", "Fly agaric", FloraType.Fungus, [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest],
        description: "Mushroom with a red to orange cap set with white warts, of forests and pastures of the temperate and boreal north. Poisonous and hallucinogenic: sickness and confusion, rarely death. Once used to kill flies.",
        lore: "Northmen seers eat it dried before they speak for the dead. The reindeer find it first.");

    public static readonly FloraKind Cep = new(
        "cep", "Cep", FloraType.Fungus, [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest],
        description: "Mushroom with pores in place of gills that lives with the roots of spruce, pine, oak and beech. Valued for its nutty taste and meaty flesh.",
        lore: "Dwarves and Gnomes grow mushrooms in the dark. This one they have to walk out and find, like everyone else.");

    public static readonly FloraKind Truffle = new(
        "truffle", "Truffle", FloraType.Fungus, [Biome.WoodlandAndShrubland, Biome.TemperateBroadleafForest],
        description: "Round fruiting body that grows underground on tree roots in open woodland on chalky soil. A prized food. Pliny describes it as a growth without root in dry sandy ground and rates the southern kind highest.",
        lore: "Found with a pig or a dog. Stillfaces, whose nose is as keen as a hound's, need neither.");

    public static readonly FloraKind DeathCap = new(
        "deathCap", "Death cap", FloraType.Fungus, [Biome.WoodlandAndShrubland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        description: "Mushroom with a greenish yellow to tan cap of 4 to 16 cm, white gills, a ring and a bulb at the base, near oaks, birches and elms. It causes most deaths by mushroom, and cooking does not make it safe.",
        lore: "Bitterbloods eat toadstools at table. A guest who is served the same dish should think about why.");

    public static readonly FloraKind FairyRing = new(
        "fairyRing", "Fairy ring", FloraType.Fungus, [Biome.TemperateGrassland, Biome.TemperateBroadleafForest],
        description: "A fungus that grows outward underground in a circle and puts up its mushrooms as a ring that widens each year. Old rings can be hundreds of metres across.",
        lore: "Nobody ploughs through one. The Elves say the ring is a door, and do not say to where.");

    public static readonly FloraKind Ergot = new(
        "ergot", "Ergot", FloraType.Fungus, [Biome.BorealForest, Biome.TemperateGrassland, Biome.TemperateMixedForest, Biome.Savanna],
        description: "A fungus of rye, and of sorghum and pearl millet, that replaces the grain with purple-black horns. Bread from such rye brings convulsions, visions, gangrene and death. In small doses it stops bleeding after childbirth.",
        lore: "A village that dances and burns in a wet year has eaten the rye wolf's bread.");

    public static readonly FloraKind Foxfire = new(
        "foxfire", "Foxfire", FloraType.Fungus, [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest, Biome.TropicalRainForest],
        description: "The glow of rotting wood, made by luminous fungi on dead wood in moist forest, most often in the tropics.",
        lore: "Lanternkin mark their night paths with foxfire logs.");

    public static readonly FloraKind SnowAlgae = new(
        "snowAlgae", "Snow algae", FloraType.Moss, [Biome.IceAndSnow, Biome.Tundra],
        description: "Algae that live on the surface of snow and ice and stain it red.",
        lore: "Red snow is the blood of the amarok's last kill. Hoarkin step around it.");

    public static readonly FloraKind IceEdgeLichensAndMosses = new(
        "iceEdgeLichensAndMosses", "Ice-edge lichens and mosses", FloraType.Moss, [Biome.IceAndSnow, Biome.Tundra],
        description: "Lichens and mosses are almost the whole plant cover of the icy barrens, with a very few flowering plants in the most sheltered places.",
        lore: "The ring of grey on a rock tells a Hoarkin guide how long the ice has been gone from it.");

    public static readonly FloraKind ReindeerLichen = new(
        "reindeerLichen", "Reindeer lichen", FloraType.Moss, [Biome.Tundra, Biome.BorealForest],
        description: "Bushy, branched lichen about 8 cm high that covers great areas of tundra and taiga and grows a few millimetres a year. The winter grazing of reindeer, moose and musk ox. A spirit is distilled from it.",
        lore: "Grazed ground takes a generation to grow back, so a herding family's round is as long as a life.");

    public static readonly FloraKind IcelandMoss = new(
        "icelandMoss", "Iceland moss", FloraType.Moss, [Biome.Tundra, Biome.BorealForest],
        description: "Branched bushy lichen about 7 cm high, brown to grey-white, of alpine and northern ground. Soaked, dried and ground, it goes into bread, soups and jellies. Reindeer and stock eat it.",
        lore: "The bread of the Ashen Years in the north, and still the bread of the last weeks of winter.");

    public static readonly FloraKind BeardLichen = new(
        "beardLichen", "Beard lichen", FloraType.Moss, [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateRainForest, Biome.TropicalRainForest],
        description: "Yellow or greenish hanging lichen of tree branches, in humid mountains up to 1.5 m long. An old remedy for coughs. Some kinds give an orange dye. It burns readily when dry.",
        lore: "Old forest wears a beard. Elves judge a wood's age and health by it and settle only under bearded trees.");

    public static readonly FloraKind DyeLichen = new(
        "dyeLichen", "Dye lichen", FloraType.Moss, [Biome.Tundra, Biome.WoodlandAndShrubland, Biome.TemperateRainForest, Biome.Volcano],
        description: "Lichens of sea rocks that give a purple dye, orchil, when fermented. It dyed silk, wool and parchment and was the cheap everyday purple.",
        lore: "The poor man's purple. Sumptuary law forbids it as strictly as the real one, and is obeyed less.");

    public static readonly FloraKind PeatMoss = new(
        "peatMoss", "Peat moss", FloraType.Moss, [Biome.Tundra, Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateRainForest],
        description: "Mosses in dense cushions up to 30 cm tall of bogs, swamps and lake shores. The dead cells hold twenty times their weight in water. Dried peat is fuel. The moss dresses wounds and serves as bedding and lamp wick.",
        lore: "What sinks in a bog does not rot. The Northmen have found Old Realms soldiers in the peat with their faces on.");

    public static readonly FloraKind Bracken = new(
        "bracken", "Bracken", FloraType.Moss, [Biome.TemperateGrassland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest, Biome.Volcano],
        description: "Fern with creeping black rhizomes and fronds that can reach 5 m, one of the most widespread plants and a weed of pasture. The fronds thatch and are fed to animals, though the plant is toxic.",
        lore: "See fern seed.");

    public static readonly FloraKind Kelp = new(
        "kelp", "Kelp", FloraType.Aquatic, [],
        sea: true,
        description: "Large brown seaweeds of cold coasts, with blades of 1 to 3 m and giant kinds of 60 m. A forest for fish. The ash gave potash and iodine.",
        lore: "Shoalfolk of the cold branch dive the kelp coasts, greased with seal fat.");

    public static readonly FloraKind Eelgrass = new(
        "eelgrass", "Eelgrass", FloraType.Aquatic, [Biome.Mangrove],
        sea: true,
        description: "Flowering plants with long leaves that grow from rhizomes in shallow, muddy or sandy coastal water. Food and shelter for sea life. The dried leaves packed glass and stuffed cushions. Dugongs graze such beds.",
        lore: "Shoalfolk fence the meadows where their dugongs graze and count them as pasture.");

    public static readonly FloraKind Lotus = new(
        "lotus", "Lotus", FloraType.Aquatic, [Biome.TemperateBroadleafForest, Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Water plant about 1 m tall with a tuberous rootstock in the mud of large lakes. Roots, young leaves, stems and seeds are eaten. The leaves serve as plates and wrappers. Herodotus has the marsh people bake bread from a lotus.",
        lore: "It rises clean out of mud. Every Rainkeeper temple pond grows it.");

    public static readonly FloraKind WaterChestnut = new(
        "waterChestnut", "Water chestnut", FloraType.Aquatic, [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TropicalDryForest],
        description: "Floating annual of slow rivers, lakes and ponds. The seed is eaten cooked or ground: raw, it is toxic. An important crop in the east. The seeds are strung as beads.",
        lore: "Canal folk grow it in the same water as the fish and the ducks and tax all three.");

    public static readonly FloraKind WaterHyssop = new(
        "waterHyssop", "Water hyssop", FloraType.Aquatic, [Biome.TropicalDryForest, Biome.Mangrove],
        description: "Creeping perennial herb of estuary mud flats, channel banks and wet fields. A chief remedy for complaints of the nerves. The leaves are eaten.",
        lore: "Rainkeeper pupils are dosed with it before the examination of the scribes.");

    public static readonly FloraKind Taro = new(
        "taro", "Taro", FloraType.Aquatic, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        description: "Evergreen perennial of 0.4 to 2 m with a large tuber, of low stream and river banks. Corm, leaves and stems are eaten cooked. Raw, they burn the mouth.",
        lore: "The first crop planted on new-cleared wet ground, before anyone trusts it with rice.");

    public static readonly FloraKind FrostLotus = new(
        "frostLotus", "Frost-lotus", FloraType.Arcane, [Biome.Tundra],
        minSupernatural: 60,
        description: "A pale water flower that opens on tundra lakes and rivers for the few days between the thaw and the midges, and whose petals stay frozen in the hand.",
        lore: "Hearthbloods, whose blood is at fever heat, pay anything for it: it is the one thing that cools them.");

    public static readonly FloraKind Glowcap = new(
        "glowcap", "Glowcap", FloraType.Arcane, [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest, Biome.TropicalDryForest, Biome.TropicalRainForest],
        minSupernatural: 60,
        description: "A mushroom that glows steadily, bright enough to read by, in limestone country: cave mouths, sinkholes and the roots above them. Foxfire is its faint natural cousin.",
        lore: "Gnome and Dwarf halls are lit with it. It dims when someone in the hall lies, the Gnomes claim.");

    public static readonly FloraKind Elderwood = new(
        "elderwood", "Elderwood", FloraType.Arcane, [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest, Biome.TropicalRainForest],
        minSupernatural: 60,
        description: "A tree of any forest kind that has stood since the Dawn and woken a little. The wood does not rot and remembers the shape it is given.",
        lore: "Some elderwoods are Amberbloods who took root. To fell one unasked is murder in their law and a fortune in everyone else's.");

    public static readonly FloraKind ElvenSapflower = new(
        "elvenSapflower", "Elven sapflower", FloraType.Arcane, [Biome.WoodlandAndShrubland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest],
        minSupernatural: 60,
        description: "A small golden flower of low woodland whose sap keeps what is steeped in it from spoiling.",
        lore: "Elves plant it where one of their own lies. A meadow of it is a graveyard, and its keepers do not sell.");

    public static readonly FloraKind Dreamleaf = new(
        "dreamleaf", "Dreamleaf", FloraType.Arcane, [Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest],
        minSupernatural: 60,
        description: "A broad-leaved shrub of wet tropical highlands, which carry temperate biomes in the generator. The chewed leaf gives true dreams: of what is, not of what will be.",
        lore: "A Rainkeeper astrologer who is caught using it is dismissed for cheating.");

    public static readonly FloraKind Mandrake = new(
        "mandrake", "Mandrake", FloraType.Arcane, [Biome.WoodlandAndShrubland, Biome.TemperateBroadleafForest],
        minSupernatural: 60,
        description: "The real plant is a perennial rosette of open woodland, deserted fields and stony places. All parts are poisonous. It was a narcotic and a purge, and it holds hyoscine. Pliny's diggers take care that the wind does not blow in their faces, draw three circles round it with a sword and face west as they pull. The juice was given before cutting to dull the pain.",
        lore: "The scream is why a dog is tied to the root, in the tale every digger tells and none has tested.");

    public static readonly FloraKind Moly = new(
        "moly", "Moly", FloraType.Arcane, [Biome.WoodlandAndShrubland],
        minSupernatural: 90,
        description: "A herb with a black root and a white flower. Men cannot dig it, only gods. It guards the one who carries it against drugs and spells.",
        lore: "Sold in every market by people who could not have dug it.");

    public static readonly FloraKind FernSeed = new(
        "fernSeed", "Fern seed", FloraType.Arcane, [Biome.BorealForest, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest],
        minSupernatural: 75,
        description: "The seed of the fern, which has none. It is said to bloom like gold or fire on Midsummer Eve. Whoever catches it finds buried treasure, and kept among coins it stops them from growing fewer. The fern itself is bracken.",
        lore: "Thieves wait in the bracken at midsummer with a white cloth. Guards wait for the thieves.");

    public static readonly FloraKind PerindensTree = new(
        "perindensTree", "Perindens tree", FloraType.Arcane, [Biome.Savanna, Biome.TropicalDryForest, Biome.TropicalRainForest],
        minSupernatural: 75,
        description: "A tree of the hot east with sweet fruit. Doves live in its branches and its shade, and the dragon, their enemy, fears both the tree and its shadow and keeps to the far side.",
        lore: "A village under one sleeps without a watch. It pays for that in doves.");

    public static readonly FloraKind VegetableLamb = new(
        "vegetableLamb", "Vegetable lamb", FloraType.Arcane, [Biome.ColdSteppe, Biome.ColdDesert, Biome.TemperateGrassland],
        minSupernatural: 75,
        description: "A plant of the steppe whose gourd-like fruit opens on a small living lamb, as the old travellers' tale has it.",
        lore: "Grass riders say it is cotton, described by someone who had seen neither cotton nor a lamb. They are not always right.");

    public static readonly FloraKind SingingMoss = new(
        "singingMoss", "Singing moss", FloraType.Arcane, [Biome.IceAndSnow, Biome.Tundra],
        minSupernatural: 60,
        description: "A grey moss on wind-scoured rock that hums when the wind crosses the crystal under it.",
        lore: "Miners follow the note to the vein, and stop their ears on the way down.");

    public static readonly FloraKind MirageLily = new(
        "mirageLily", "Mirage lily", FloraType.Arcane, [Biome.ColdDesert, Biome.HotDesert],
        minSupernatural: 60,
        description: "A white flower that opens for one night after rain where star metal has fallen. Its scent shows the walker water that is not there.",
        lore: "Duskreaders, who see heat and not pictures, gather it safely and sell it to people who should not buy it.");

    public static readonly FloraKind Stormthorn = new(
        "stormthorn", "Stormthorn", FloraType.Arcane, [Biome.ColdSteppe, Biome.TemperateGrassland, Biome.ThornScrub, Biome.Savanna],
        minSupernatural: 60,
        description: "A thorn tree that lightning seeks. Each strike leaves a bead of glass at its foot, and the tree lives.",
        lore: "Herders camp well away from it, and glassmakers camp under it between storms.");

    public static readonly FloraKind LanternMangrove = new(
        "lanternMangrove", "Lantern mangrove", FloraType.Arcane, [Biome.Mangrove],
        minSupernatural: 60,
        description: "A mangrove whose breathing roots glow blue-green at the ebb.",
        lore: "The Shoalfolk harbour lights. A pilot steers by which trees are lit.");

    public static readonly FloraKind SnareVine = new(
        "snareVine", "Snare vine", FloraType.Arcane, [Biome.TropicalDryForest, Biome.TropicalRainForest],
        minSupernatural: 60,
        description: "A liana that tightens on what struggles in it and slackens on what holds still.",
        lore: "Boughwalkers train it across the paths they do not want used. Children learn to hold still before they learn to climb.");

    // Not an entry of the note: a forest of mushrooms of tree height, in the place of the trees.
    public static readonly FloraKind GiantMushrooms = new(
        "giantMushrooms", "Giant mushrooms", FloraType.Arcane, [Biome.BorealForest, Biome.WoodlandAndShrubland, Biome.TemperateMixedForest, Biome.TemperateBroadleafForest, Biome.TemperateRainForest, Biome.TropicalDryForest, Biome.TropicalRainForest],
        minSupernatural: 60, standsInFor: FloraType.Tree,
        description: "Mushrooms of tree height that stand where the trees should: pale stalks as thick as an oak, caps as wide as a barn roof, brown, red or violet above and gilled beneath. Under them it is dim, damp and still, the ground is soft with spores, and the gills glow faintly at night. The flesh cuts like cork and dries as hard as wood.",
        lore: "A wood of them springs up in one season where the trees fell sick, and no one sees it grow. Gnomes and Dwarves cut the caps for food and the stalks for beams, and count their rings as they would a tree's. Elves will not walk under them: they say the forest is being remembered wrongly.");

    public FloraType Type { get; }

    /// <summary>The biomes the kind is found in. A land patch can only get a kind that lists its biome (§13.4).</summary>
    public IReadOnlyList<Biome> Biomes { get; }

    /// <summary>Whether the kind is of the sea: an ocean patch can only get a kind that is of the sea (§13.4).</summary>
    public bool Sea { get; }

    /// <summary>How frequent the kind is, relative to the other kinds that fit a patch. 0 or below means never (§13.4).</summary>
    public double Frequency { get; }

    /// <summary>The Supernatural (0 to 100) a patch needs for the kind. 0 means anywhere (§13.4).</summary>
    public double MinSupernatural { get; }

    /// <summary>The type of flora the kind stands in for: a patch that gets the kind gets no kind of that type (§13.4).</summary>
    public FloraType? StandsInFor { get; }

    public string Description { get; }
    public string Lore { get; }

    private FloraKind(string id, string name, FloraType type, Biome[] biomes, string description, string lore,
        double minSupernatural = 0, FloraType? standsInFor = null, bool sea = false) : base(id, name)
    {
        Type = type;
        Biomes = Array.AsReadOnly(biomes);
        Sea = sea;
        Frequency = type == FloraType.Arcane ? 0.25 : 1;
        MinSupernatural = minSupernatural;
        StandsInFor = standsInFor;
        Description = description;
        Lore = lore;
    }
}
