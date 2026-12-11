# Plan: the looks of a child

Status: implemented 2026-12-12. The user accepted the recommendations of the part
"To decide" on 2026-12-11 and the table the day after. The rule is in
[society-generation.md](../society-generation.md) section 9.3, "The young". This document
keeps what was asked, the count, the table with its reasons and, at the end, what was
built. Where the two differ, the rule document holds. The rules it
changed are in [society-generation.md](../society-generation.md) sections 9.3 to 9.7.

## What was asked

On 2026-12-11 the user saw that children are dressed like adults: the default lists have
almost no age limits, so a newborn can get a topknot and a thumb ring, and a Dwarf child the
beard braids. The user asked whether that is correct, and then for this plan.

## What exists

- **The draw** (section 9.7, `LooksRules`). A person gets one hairstyle, one outfit and
  none to three accessories, each drawn among the entries whose `WornBy` holds for the
  person. The age is one of six limits, `LowestAge` and `HighestAge`.
- **The lists** are written for adults. Section 9.6 says so under "Open: Children", and
  the note behind the lists says the same
  ([research/portrait-components.md](../research/portrait-components.md) section 14,
  point 2).
- **The age limits of the defaults**, all of them:

  | Entry | List | Limit |
  |---|---|---|
  | Ochre plaits | Hairstyle | from 13 |
  | Loose with circlet | Hairstyle | to 30 |
  | Twin long plaits | Hairstyle | to 35 |
  | Warrior braids | Hairstyle | to 35 |
  | Doublet and hose | Outfit | to 40 |
  | Wrapped cotton, saffron sash | Outfit | to 29 |
  | Wrapped cotton, indigo sash | Outfit | from 30 |
  | Grooved relay ring | Accessory | from 7 |

  Three entries of 169 have a lowest age, and one of them is for a single race from 30.
- **What keeps a child out by accident.** An entry for the married only (3 hairstyles, 7
  accessories), since a child has no husband or wife. An entry that is the dress or the
  mark of a vocation (20 outfits, 1 hairstyle, 3 accessories), since a person below the
  working age (14 by default) has no vocation.
- **What a child gets today.** Everything else. Three cases, each against the lore of its
  own entry:
  - A Canal folk boy of any age wears the topknot. Its lore: bound up "at the capping
    rite in his twentieth year".
  - A Grass rider or Canal folk child can wear the archer's thumb ring. Its lore: given
    "on the day they can draw a grown bow".
  - Every Dwarf of either sex and any age wears the ringed beard braids, the only Dwarf
    hairstyle. Its lore: the first ring is hammered on at the end of the apprenticeship.
- **Four hairstyles carry a beard**: Long and loose, Oiled ringlets, Combed long with
  braided beard and Ringed beard braids. A boy of the Northmen or the Swiftborn has no
  hairstyle without one.
- **The life stages** (section 10, `LifeStage`) already say what a picture shows of an
  age: Infant 0 to 1 ("a baby in arms"), Toddler 2 to 4, Child 5 to 12, Teenager 13 to 17,
  Young from 18. A portrait prompt would hold "a baby in arms" beside "a full beard
  plaited into three thick braids".

## Measurement

Counted on 2026-12-11 with a throwaway test, on the three Peopled kingdoms the tests use,
(0, 0), (1, 0) and (-2, 3) of the default seed, before any change.

**How many.** 5396 persons, 1515 of them under 20: more than one person in four.

| Age | Persons | Share |
|---|---|---|
| 0 to 1 | 245 | 4.5 % |
| 2 to 4 | 265 | 4.9 % |
| 5 to 12 | 523 | 9.7 % |
| 13 to 17 | 337 | 6.2 % |
| 18 to 19 | 145 | 2.7 % |
| 20 and over | 3881 | 71.9 % |

**Which races.** 13 of the 28 races live in the three kingdoms: Midlanders (1209), Canal
folk (1156), Saltroad folk (835), Sunlanders (720), Orcs (401), Elves (300), Northmen
(252), Stillfaces (174), Grass riders (156), Hoarkin (58), Hearthbloods (47), Dwarves (46)
and Noonfolk (42). The count says nothing of the other 15, the Swiftborn, the Halflings and
the Gnomes among them. The test of step 4 holds the lists for all 28.

**The three cases of the user**, as counted:

- **The topknot** is on all 172 Canal folk boys under 20, 33 of them babies of 0 or 1. It
  is the only hairstyle of a Canal folk man, and the commonest hairstyle of the young.
- **The archer's thumb ring** is the commonest accessory of the young: 96 children under
  13 wear one, 24 of them babies.
- **A beard** is on 113 persons under 18, 47 of them under 5. Six are Dwarf girls: all
  11 Dwarves under 18 wear the ringed beard braids.

**Hairstyles under 13**, the commonest: Topknot 123, Pinned high knot 102, Short crop 84,
Single back braid 65, Long and loose 60, Bare scalp 53, Shaved head 54, Loose with circlet
45, Crown braid 44, Long and swept back 44. The pinned high knot, which the note gives at
fifteen, is on 102 Canal folk girls under 13. Nobody under 20 is without a hairstyle or an
outfit.

**Accessories.** About half of every age wears one, a baby as often as an adult:

| Age | With an accessory |
|---|---|
| 0 to 1 | 102 of 245 |
| 2 to 4 | 130 of 265 |
| 5 to 12 | 269 of 523 |
| 13 to 17 | 192 of 337 |
| 20 and over | 2083 of 3881 |

Under 13, after the thumb ring: Plain hoop earrings 51, Tooth and bone string 40, Bronze
upper-arm band 39, Ring brooch 35, Plain brow circlet 33, Jade belt pendant 31, Bow fibula
28, Bronze seal ring 26, Carved hair comb 24. One Midlander boy of 2 to 4 wears a chain of
office.

**The two limits that keep a child out by accident hold, nearly.**

- **Vocation.** Nobody under 12 has one. Eight servants of 12 and 13 do: a servant is a
  Servant by its role, below the working age too. So no dress of a trade is on a child.
- **Married.** The youngest married person is 16, and all 55 married persons under 18 are
  wives of a head. So an entry for the married only never reaches a child, and a wife of
  16 can wear the veil.

**What the count says for the proposal.**

- The two entries for the baby and the smock would dress 510 persons, one in eleven.
- Three races of the count are left without a child hairstyle once the limits are in, as
  the proposal foresaw: Canal folk (both sexes), Northmen boys and Dwarves. The 15 races
  that are not in the count are checked against the lists in step 2.
- The ages from 13 need no care for the married: nobody is married before 16.

## The proposal

The fix is data: age limits on the entries that are there, and  new entries for the
ages that are then left without one. No rule of the draw changes, and the code still knows
no component by name.

**Four ages, on the bounds of the life stages.**

| Age | Hairstyle | Outfit | Accessories |
|---|---|---|---|
| 0 to 1 | One entry for every race: the bare or downy head of a baby | One entry for every race: swaddling | None |
| 2 to 4 | One entry for every race: the uncut hair of a small child | One entry for every race: a child's smock | The few pieces the lore gives a small child |
| 5 to 12 | The child styles of its people | The dress of its people cut small, without what marks rank or a rite | Amulets, bead strings, and the plain pieces a child of its people wears |
| 13 and up | As today, without what a rite gives later | As today | As today, without what a rite or an office gives later |

**The limits and the new entries** are in the part "The table" below: a lowest age for
each of the 169 entries, from its description and its lore, and eleven new entries for the
ages that are then left without one. A first draft of this plan sorted the entries into
classes before their lore was read. The table replaces it, and differs from it in four
ways: see "What the table changed".

**The rule the lists must keep.** Sections 9.3 and 9.4 say every default race has a
hairstyle and an outfit for each sex at each wealth, married or not. That becomes: at each
age from 0 on. A test holds it.

**What moves.** The looks of persons under 20, and nothing else:

- An adult fits the same entries in the same order as before, since every new limit is a
  lowest age of 20 or less and every new entry ends at 19 or before. So its hairstyle, its
  outfit and its accessories stay.
- The colors of skin, eyes and hair, the names, the ages and the vocations come from other
  numbers and stay.
- The reference hash of the Peopled stage in `PeopleTests` changes. Those of the Housed
  stage and before do not.

## The table

Step 2, written 2026-12-11 with the description and the lore of all 169 entries read. It is
for the user to check: no list has changed. "From" is the new lowest age. An entry with
"-" keeps the limits it has. The other limits of an entry (sex, races, wealth, vocations,
married, highest age) stay as they are.

The ages are few on purpose: 5 for what a child wears, 13 for what a grown person wears,
and 14 to 20 where the lore names a rite, an office or a deed. No new limit is above 20, so
that nobody of 20 or over changes.

### Hairstyles

| Entry | From | Why |
|---|---|---|
| Loose with circlet | 5 | The hair of a girl not yet married. To 30, unmarried, as today |
| Single back braid | 5 | "A mother braids her daughter's" |
| Twin long plaits | 5 | A rich townsman's daughter. To 35 as today |
| Crown braid | 13 | "A wife pins her braids up when she has work to do" |
| Knotted tail | 13 | The women of the cold coasts, who speak at the assembly |
| Veil and wimple | - | Married only |
| Netted side coils | 16 | Court fashion, the nets are part of a marriage portion |
| Nape knot | 13 | A fishwife and a magistrate's wife |
| Tiered curls | 16 | Built with false hair by a hairdresser |
| Blunt braided wig | 13 | "Put on for company" |
| Beaded cornrows | 5 | Braided by a kinswoman, and children read them |
| Ochre plaits | 13 | As today: given when she comes of age |
| Shaved head | 5 | Plain good sense in the hot towns |
| Tall headwrap | - | Married only |
| Pinned high knot | 15 | "At the pinning rite in her fifteenth year" |
| Trailing court hair | 15 | Hair to the floor, of a lady of a great house |
| Flowered braid | 5 | A braid with fresh jasmine |
| Winged horns | - | Married only |
| Cropped short | 5 | Cut with a knife, means nothing among two races |
| Half-up side braids | 5 | "The daughters of great houses", and girls copy it |
| Short crop | 5 | A plain cut. Its "or with stubble" is not read as a beard |
| Bowl crop | 5 | "Every ploughboy has one" |
| Chin-length bob | 5 | A clerk, a page |
| Tonsure | - | The mark of a vocation |
| Long and loose | 18 | "Worn with a full beard" |
| Topknot | 20 | "At the capping rite in his twentieth year" |
| Shaved crown with side braids | 5 | First shaved "on the day he rides alone", and the children of the Grass riders ride before they walk well (races-basis.md) |
| Bare scalp | 5 | Labourers shave because the sun asks it |
| Warrior braids | 14 | Grown when he joins the warriors of his age set. To 35 as today |
| Oiled ringlets | 18 | "With a long squared beard" |
| Combed long with braided beard | 18 | A beard |
| Pattern-shaved scalp | 13 | Cut by the barber of the age set |
| Clay and bead crown | 20 | Of elders and title-holders. 20 is the highest this plan sets |
| Oiled long hair | 5 | "A child's is oiled by its grandmother" |
| Long and swept back | 5 | Cut once, at the end of childhood |
| Ringed beard braids | 18 | A beard, and the first ring at the end of the apprenticeship |
| Curly mop | 5 | Cut at the kitchen door |
| White tufts | 20 | "Whitens before thirty and thins on the crown soon after" |
| Pointed cap | 5 | Kept for the young Gnome for want of another: the lore is of the bench |
| Coarse crest | 14 | Shaved before a raid |
| Rough knot | 5 | "For all the days between" |
| Dense close crop | 5 | Cut twice a year |
| Hard tie-back | 1 | "Bound back before a child can walk" |
| Hairless | - | The Noonfolk grow no hair: every age |
| Flat skull braids | 5 | Sewn down for climbing |
| Oiled slick-back | 5 | Slicked each morning |

New hairstyles, last in the list:

| Name | Worn by | Description | Lore |
|---|---|---|---|
| Baby's down | Every race but the Noonfolk, 0 to 1 | The head of a baby: bare, or with a thin down of fine short hair that shows the scalp. | No people cuts or dresses the hair of a child that cannot yet walk. In most houses the first lock that is cut is kept, in a box, a seam or the roots of a tree, and nobody outside the family is told where. |
| Small child's hair | Every race but the Noonfolk and the Widegaze, 2 to 4 | Soft fine hair a few fingers long, uncut and untied, left as it grows. | A small child's hair is left alone, and the day it is first cut, braided or shaved to the custom of its people is the day it stops being a baby. Until then a stranger cannot tell a farmer's child from a lord's by the head. |
| Twin child knots | Canal folk, both sexes, 5 to 14 | Hair parted in the centre and tied into two small round knots high on the head, one on each side, each bound with a cord, the rest cut short across the brow. | Every Canal folk child wears the two knots, a girl until the pinning rite and a boy until he is too old to be called a child. The cords are red in the new year. A grown man who is called "two knots" has been told that he is behaving like a child. |
| Tied uncut hair | Canal folk boys, 15 to 19 | Long uncut hair drawn straight back and tied once at the nape with a plain cord, hanging down the back, the face smooth. | A Canal folk youth lets the hair down from the child's knots and ties it back until his capping. He may not yet bind it up or wear a cap, and a clerk of nineteen is still sent to fetch the tea. |
| Long and tied back | Northmen and Swiftborn boys, 5 to 17 | Hair grown to the shoulders and combed back, tied at the nape with a thong, the face smooth and beardless. | A boy's hair is left to grow as a man's is, and he is given a comb of his own before he is given a knife. The beard is waited for. A youth who rubs soot on his chin is laughed at once and then left alone. |
| Plain young plait | Dwarves, both sexes, 5 to 17 | The hair of the head drawn back into one short thick plait tied with a leather cord, with no ring in it, the face smooth and beardless. | A young Dwarf wears no ring, since there is nothing yet to record. The plait is tied with leather, and the first metal goes on with the first ring, at the end of the apprenticeship. Elders say a hold is as rich as its unringed heads are many. |

### Outfits

| Entry | From | Why |
|---|---|---|
| Kirtle and apron | 5 | "A girl sews her first one herself" |
| Strap dress and brooches | 5 | Kept for want of another: the lore is of the mistress of a farm |
| Sideless surcoat | 13 | Court dress, "never at work" |
| High-belted gown | 5 | The one gown of a rich Midland girl |
| Pinned tunic and wrap | 5 | The women of the warm-coast towns, of every rank |
| Jewelled court collar | 5 | "A lady of the court learns to stand in it as a child" |
| Linen sheath and broad collar | 5 | Women of rank in the river towns |
| Desert body wrap | 5 | One cloth is the whole wardrobe |
| Court kaftan | 18 | The gift of a ruler to a governor or an envoy |
| Wrapped riding coat | 5 | Both sexes wear the same coat, and sleep in it |
| Draped sari | 13 | The cloth of a woman. A girl wears the breast cloth and sarong |
| Jacket and high skirt | 5 | Gentry women, and ordinary women in plain cloth |
| Layered court robes | 13 | "Weighs as much as armour" |
| Field jacket and straw hat | 5 | Those who grow the rice, men and women alike |
| Breast cloth and sarong | 5 | From the dyers to the ladies of a court |
| Wrapper and blouse | 5 | Market women |
| Strip-woven royal cloth | 18 | Kings, queen mothers and title-holders |
| Red herder cloth | 5 | The herders of the open grass |
| Beggar's rags | 5 | What is left. A child under 5 of a destitute house wears the smock |
| Field tunic and hood | 5 | The men who plough, herd and cart |
| Furred gown and wound hood | 18 | "A man who no longer needs to move quickly" |
| Doublet and hose | 5 | "Squires, pages and retainers". To 40 as today |
| Shoulder-pinned cloak and tunic | 5 | Kept for want of another: a free Northman, with arm rings |
| Citizen's toga | 16 | "A citizen on public business" |
| One-shoulder work tunic | 5 | A man who works with his arms |
| Linen kilt and broad collar | 5 | From the scribe to the governor |
| Veil-turban and robe | 14 | Men veil "from the day they are counted as men" |
| Waist cloth and shoulder cloth | 5 | Unsewn cloth, short and plain for a farmer |
| Wide-sleeved grand robe | 13 | Merchants, scholars and caravan masters |
| Crossed robe and sash | 5 | "A child who gets it wrong is corrected at once" |
| Guild-cut town dress | 14 | The badge "is given with the freedom of the craft" |
| Indigo wrapped cotton | 5 | The first of the Sunlander dyes, for everybody |
| Woodland greys and greens | 5 | Elves dress to be hard to see |
| Thick wool and tool belt | 5 | "Rarely without a tool on the belt" |
| Bright waistcoat and wide hat | 5 | Prosperity on the back |
| Many-pocketed coat | 13 | "An apprentice starts with six pockets" |
| Hide and won armour | 13 | "An Orc wears what was taken" |
| Single sealskin | 5 | One layer against wind and wet |
| Kilt and open vest | 0 | Every age: "a coat is for the sick" |
| Plain long coat and cut-away hat | 5 | Nothing moves at the edge of sight |
| Pale wrapped linen | 5 | Salt takes every dye |
| Quilted robe and cloth mask | 2 | Manners among their own, from the age a child is among them |
| Quilted robe and horn visor | 2 | "Daylight is a blow to those eyes" |
| Hip wrap, bare back | 0 | Every age: "nothing that shades the back" |
| Short wraps and pouch belts | 5 | Everything is tied on twice |
| Loincloth and dive belt | 5 | "Children swim before they walk" (races-basis.md) |
| Hood, long sleeves and gloves | 2 | "The sun burns a Lanternkin quickly" |
| Wrapped cotton, saffron sash | 1 | "Tied on a child at the first birthday". To 29 as today |
| Wrapped cotton, indigo sash | 30 | As today |
| Bare-shouldered home wrap | 5 | Shows the bright patches, and a child gets its first one later |
| Gloves and waxed skin | 5 | Among other peoples |
| Loose tail-slit clothes | 5 | Cut to leave the tail free |

The 20 outfits that are the dress of a vocation keep their limits: Queen's mantle, Nun's
habit, Fur parka, Banded herder tunic, Priestess whites, Healer's gown and satchel,
Hunter's hood and jerkin, Sorceress robe, Padded coat and mail shirt, Player's motley,
Smith's leather apron, Miner's hood and seat leather, King's mantle and crown, Monk's
habit, Mail and surcoat, Padded jack and kettle hat, Lamellar coat, Official's badge robe,
Wizard's robe and pointed hat, Hood and bound tail.

New outfits, last in the list:

| Name | Worn by | Colors | Description | Lore |
|---|---|---|---|---|
| Swaddling bands | Every race but the Noonfolk and the Hearthbloods, 0 to 1 | Main: cream | A baby wrapped from the shoulders to the feet in bands of soft undyed linen wound close around the body, the arms bound in, with a small linen cap tied under the chin. | Every people that wears cloth binds its babies in it, and each is sure that its own way of winding is the only one that grows straight legs. The bands are washed and handed on, and a set that has held many children is asked for by name. |
| Child's smock | Every race but the Noonfolk, the Hearthbloods, the Twofold, the Lanternkin and the Duskreaders, 2 to 4 | Main: left to the person | A loose knee-length smock of plain {main} cloth with short sleeves, pulled on over the head and tied at the neck with a string. Below: bare legs and bare feet. | Boys and girls wear the same smock until they are old enough to be dressed as their people dress. It is cut from the good parts of a worn-out garment and let down at the hem twice. The first day out of it is remembered by the mother and not by the child. |
| Hide wrap and cord | Orcs, 5 to 12 | Main: brown | A sleeveless wrap of soft brown hide tied at one shoulder and belted with a plaited cord, the arms and legs bare, with no iron anywhere. Below: bare feet. | An Orc child wears no iron, since it has taken none. The first piece is given by nobody: it is brought back from a first raid, and the hide wrap is burned at the hearth that night. |
| Short coat and slate | Gnomes, 5 to 12 | Main: left to the person | A hip-length coat of sturdy {main} cloth with two large pockets, buttoned to the neck, a writing slate hung from the belt on a cord. Below: breeches and buckled shoes. | A Gnome child has two pockets, one for what was found and one for what was made. The coat of many pockets is begun at the apprenticeship, with six. The slate is for questions, and a child who brings it home clean is asked what was wrong with the day. |
| Boy's bordered tunic | Swiftborn boys of a Common house or richer, 5 to 15 | Main: white | A knee-length tunic of white wool with short sleeves, belted at the waist, with a narrow border in {accent} at the hem and the neck. Below: sandals. | The son of a citizen wears the white tunic until he is given the toga before the magistrates. The border is his father's color and carries no office. He is expected to keep it clean and never does. |

### Accessories

| Entry | From | Why |
|---|---|---|
| Amber and glass bead string | 5 | "A girl gets her first beads from her mother's kin" |
| Hammer amulet | 13 | "Given before a first voyage" |
| Twisted neck ring | 16 | Given by a lord or taken from a beaten enemy |
| Tooth and bone string | 13 | "Every tooth is from an animal the wearer killed" |
| Blue glazed bead string | 2 | Sold by the handful in every river town |
| Cowrie shell string | 5 | A purse worn in the open |
| Red coral bead collar | 18 | Lent to a title-holder for life |
| Marriage thread | - | Married only |
| Silver amulet case | 5 | Copied by a scholar for the wearer by name |
| Chain of office | 18 | A lord hangs it on a follower |
| Ivory amulet string | 5 | "A child is given the first figure by the lodge" |
| Plain hoop earrings | 5 | "Pierced in childhood by a grandmother" |
| Pearl drop earrings | 18 | A matron's |
| Filigree flower earrings | 13 | Part of a daughter's portion |
| Single ear ring | 14 | Grave money of riders and sailors |
| Bronze upper-arm band | 14 | Given to one who stood by a leader, or after a first full winter of work |
| Stacked glass bangles | - | Married only |
| Beast-head bangle | 18 | A court's gift of honour to an envoy |
| Serpent armlet | 16 | Given after the safe birth of a first child |
| Open brass bangle | 5 | Small money that is worn |
| Gold signet ring | 16 | Goes to the heir |
| Bronze seal ring | 18 | Given to a journeyman "on the day he is made free of his craft" |
| Clasped-hands ring | - | Married only |
| Cabochon stone ring | 16 | Left by will, by name |
| Scarab swivel ring | 16 | A seal, and an official's carries his office |
| Archer's thumb ring | 14 | "On the day they can draw a grown bow" |
| Bow fibula | 5 | Sold by the dozen, fastens the cloak |
| Ring brooch | 14 | "The usual gift between lovers" |
| Penannular cloak brooch | 16 | Its width is the rank of the wearer |
| Garnet disc brooch | 16 | An heirloom of a lord's wife |
| Pilgrim badge | 13 | Buried with the pilgrim who earned it |
| Chained triangle brooches | - | Married only |
| Gold stag plaque | 16 | Cut for sworn brothers |
| Plain brow circlet | 5 | "Of a ruling house and does not rule yet" |
| White cloth diadem | - | The mark of a vocation |
| Oak-leaf wreath | - | The mark of a vocation |
| Beaded fringe crown | - | The mark of a vocation |
| Phoenix crown | 15 | Rank, from the age a girl is a woman |
| Gold nose ring | - | Married only |
| Belled anklets | 2 | "A daughter gets her first pair when she can walk" |
| Jade belt pendant | 15 | The conduct of a person of standing |
| Forehead pendant | - | Married only |
| Carved hair comb | 15 | "A mother gives a comb at the hair-pinning" |
| Temple rings | 13 | The description shows three rings a side, which the lore gives a wife. A girl wears one |
| Blood-lamp vial | - | Married only |
| Signal mirror disc | 10 | Given "on the day they can send and read the whole code" |
| Scented wrist cord | 2 | Holds the scent of the house |
| Grooved relay ring | 7 | As today |
| Shaped salt crust | 13 | A fashion of the brow |
| Banded tusks | 16 | A ring "for each raid a warrior has come back from" |
| Shell braid beads | 13 | One "for each season of deep diving" |

No accessory is new. A child under 2 has none, and one of 2 to 4 can have three: the blue
glazed bead string, the belled anklets and the scented wrist cord.

### Every race at every age

Checked by hand against the limits above, for both sexes and the five levels of wealth.
The test of step 4 checks it again.

- **0 to 1.** Baby's down and Swaddling bands. The Noonfolk keep Hairless and their hip
  wrap, the Hearthbloods their kilt and open vest. The Hard tie-back and the saffron sash
  start at 1.
- **2 to 4.** Small child's hair and Child's smock. The Noonfolk, the Hearthbloods, the
  Twofold, the Lanternkin and the Duskreaders wear the dress of their race, and the
  Widegaze the Hard tie-back.
- **5 to 12.** Every race has a hairstyle and an outfit of its own for each sex at each
  wealth. These get one from a new entry: Canal folk (hair), Northmen and Swiftborn boys
  (hair), Dwarves (hair), Orcs and Gnomes (outfit), Swiftborn boys of a Common house or
  richer (outfit).
- **13 to 19.** As today, with the new entries filling the years before a rite: a Canal
  folk boy to 19, a Northman, a Swiftborn boy and a Dwarf to 17, a Swiftborn boy to 15.

### What the table changed

Against the proposal the user accepted:

1. **Eleven new entries, not six.** Four of the five more are for races whose only entry
   the lore gives to a grown person: the youth of the Canal folk, the Orc child, the Gnome
   child and the Swiftborn boy. The fifth is the hair of the small child.
2. **The small child of 2 to 4 has one hairstyle for every race**, as it has one outfit.
   The proposal gave it "the child styles of its people". A braid to the waist does not
   fit a head of that age, and one entry is simpler than a lowest age of 2 on thirty.
3. **Amulets are not for a child by default** (decision 5). The lore gives the hammer
   amulet at a first voyage and the tooth string for a kill. What a child wears is what
   the lore gives a child: beads, hoops, anklets, a first ivory figure.
4. **Decision 6 is answered by the lore of the outfits**, with no need of races-basis.md.
   The Noonfolk and the Hearthbloods are never covered. The Lanternkin and the Duskreaders
   are covered from 2, when a child is out of doors. The Bitterbloods wear the smock: a
   child has no bright patch yet.

Still for the user to rule on:

- **Kept for want of another.** Three entries are worn from 5 though their lore is of a
  grown person: Strap dress and brooches, Shoulder-pinned cloak and tunic, Pointed cap.
  Each could get a child entry as the Orcs and the Gnomes do.
- **The Swiftborn.** Their entry in races-basis.md has "a magistrate of ten". The ages of
  the races are out of scope, so a Swiftborn is dressed by the same ages as everybody.
  Their toga at 16 and their boy's hair to 17 are then late.
- **Limits above 20.** White tufts, Clay and bead crown and Furred gown belong to older
  persons than 20 by their lore. A higher limit would change the looks of adults, which
  this plan does not do.

## To decide

The user accepted the six recommendations on 2026-12-11. The table then went past points 5
and 6: see "What the table changed". The points are kept as they were put.

1. **Data, or a rule.** The proposal is limits and entries only. The other way is a rule in
   the draw: below an age a person gets no hairstyle and no accessory, and a child's outfit
   from a list of its own. Recommended: data. It keeps section 9.3 as it is ("the limits
   read facts the Stub already holds") and a people can dress its children its own way.
2. **The ages.** 0 to 1, 2 to 4, 5 to 12 and from 13, on the bounds of the life stages.
   Recommended as proposed. The limits stay numbers on the entries, not a reference to a
   life stage, so one entry can still say 15 or 20.
3. **The baby.** One hairstyle and one outfit for every race, or none at all (`Hairstyle`
   and `Outfit` can be none). Recommended: the two entries, so that a prompt says what the
   baby wears and does not leave it to the image model.
4. **The beard.** From 18 on the four hairstyles that carry one. This leaves facial hair
   where section 9.6 has it, part of a hairstyle and open as a component of its own.
5. **Accessories of a child.** Amulets and beads from 2, or none below 13. Recommended:
   amulets and beads. A child still gets one only in a household whose wealth gives one.
6. **The races whose dress is need.** The masks of the Duskreaders, the covering of the
   Lanternkin, the gloves of the Bitterbloods. Their entries in
   [races-basis.md](../races-basis.md) decide whether a child of 2 to 4 can wear the
   common smock or needs the dress of its race from birth. Open until read.

## Out of scope

- **A hairstyle that changes as a person grows older.** The generator draws a person at
  one age. What happens to the looks when time passes is a question of play, and section
  9.6 keeps it open.
- **Facial hair as a component of its own**, and the clashes between components (section
  9.6).
- **Ages of the races.** Every race ages as the human races do (section 7, "Open"), so an
  Elf of 13 is dressed as a Midlander of 13.

## As built

Built 2026-12-12 as the table says, with nothing left out.

- **The lists.** 129 entries got a lowest age, and eleven entries were added last:
  `Hairstyle` has 52, `Outfit` 77 and `Accessory` 51. `RaceGroups` got four groups for the
  entries of the child under 5 (`Haired`, `LooseHaired`, `Swaddling`, `Smocked`), each
  written as every race but a few, so a new race is in all of them.
- **No rule of the draw changed**, and `LooksRules` was not touched.
- **Persons of 20 and over are unchanged**: the looks of the 3881 of the three kingdoms
  were written out before and after and are the same, line for line.
- **The young changed**: 1037 of the 1515 persons under 20 wear something else.

  | | Before | After |
  |---|---|---|
  | Topknot under 20 | 172 | 0. Twin child knots 135, Tied uncut hair 35 |
  | Ringed beard braids under 18 | 11 | 0. Plain young plait 7 |
  | Archer's thumb ring under 13 | 96 | 0 |
  | With an accessory, 0 to 1 | 102 of 245 | 0 |
  | With an accessory, 2 to 4 | 130 of 265 | 25 |
  | With an accessory, 5 to 12 | 269 of 523 | 173 |
  | With an accessory, 13 to 17 | 192 of 337 | 187 |

  Under 5, 243 wear the baby's down and the swaddling bands, 261 the small child's hair
  and 256 the smock. The others are Noonfolk and Hearthbloods. The short coat of the
  Gnomes and the bordered tunic of the Swiftborn are worn by nobody there: neither race
  lives in the three kingdoms.
- **The tests.** `LooksTests` is new and needs no world: every race has a hairstyle and an
  outfit for each sex, wealth and age from 0 to 100, nobody under 18 can wear a beard, a
  child under 2 wears no accessory, and a child under 5 wears the same in every house.
  The three reference hashes of the Peopled stage in `PeopleTests` are new.
- **The demo.** `StartHost.Wears` already reads the two ages as `LooksRules.Fits` does. It
  was not changed.
- **Not done.** The measurement of section 9.7 on 676 kingdoms was not run again: its rows
  on the accessories and the most worn entries are marked as of before.

## Steps

1. **Count what is there.** Done 2026-12-11: see "Measurement". The throwaway test over
   the shared Peopled world was not kept.
2. **The table.** Done 2026-12-11: see "The table". The user checks it before step 3.
3. to 6. Done 2026-12-12: see "As built".
3. **The lists.** `model/static/Hairstyle.cs`, `Outfit.cs` and `Accessory.cs`: the limits,
   and the new entries last.
4. **The tests.** Every default race has a hairstyle and an outfit for each sex, at each
   wealth, married or not, at every age from 0 to 100. No entry with a beard fits a person
   under 18. A digest of the looks of the persons of 20 and over is the same before and
   after. Then the new reference hash of the Peopled stage.
5. **The docs.** society-generation.md: the counts of the default lists in 9.3 (46 to 52
   hairstyles) and 9.4 (72 to 77 outfits), the table "What each default race wears" and the point "Children" in 9.6.
   [adding-a-race.md](../adding-a-race.md): a new race needs a child style and is covered
   by the two entries for every race. The note in `docs/research` stays as written.
6. **The demos.** `StartDemo/StartHost.cs` filters the three lists with a check of its
   own (`Wears`). See that it reads the age as `LooksRules.Fits` does, since the player
   can be a child of the household.
