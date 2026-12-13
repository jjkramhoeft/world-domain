# Plan: the fabric of an outfit

Status: implemented 2026-12-13. The user accepted the six recommendations of the part "To
decide" and then the table on the same day. The rule is in
[society-generation.md](../society-generation.md) section 9.4, "The fabric", and the draw
in section 9.7. This document keeps what was asked, the count, the table and, at the end,
what was built. Where the two differ, the rule document holds. The rules it changed are in
[society-generation.md](../society-generation.md) sections 9.1, 9.4, 9.6 and 9.7.

## What was asked

On 2026-12-13 the outfit list grew from 77 to 163 entries. The user then asked how many
outfits would benefit from a fabric class, a list of the reference data like `Color`, and
after the count asked for this plan.

## What exists

- **An outfit names its material in its text.** The description of an outfit is one fixed
  text (section 9.4). Only the two colors are left to the person, as the marks `{main}`
  and `{accent}`: "Long coat of wool or cotton in {main}".
- **The wealth of the house does not change the material.** Section 9.6 lists it as open,
  under "Material": rank shows in cloth and metal more than in cut, an outfit names one
  material, and the wealth of the household does not change it. A destitute and a rich
  Rainkeeper wear the same cotton waist cloth.
- **The lore already says otherwise.** Eleven outfits say in their lore that the cloth
  follows the rank, while the description holds one cloth. Crossed robe and sash: "silk
  for the rich, hemp or cotton for the rest". Slip dress: "silk for those who can pay and
  fine linen for the rest".
- **The colors show the way.** An outfit either decides a color or leaves it to the
  person, the person's color is a fact of its `Looks`, and `Outfit.DescriptionIn` writes
  the words into the text. `LooksRules` draws the colors from a stream of numbers of the
  person, in a fixed order (section 9.7).
- **Who reads the text.** `Looks.OutfitDescription`, and through it the pictures
  (`Sitter`, `PicturePrompt`) and the map demo. The start demo calls
  `Outfit.DescriptionIn` itself, with the colors the player chose.

## Measurement

Counted on 2026-12-13 over the 163 descriptions, by a search for the words of 17 woven
fabrics. The split of the second and the third row is a judgement.

| Group | Outfits | What a fabric of the person gives |
|---|---|---|
| The text says only "cloth" | 34 | A material for the picture, where the text is vague: "a long coat of fine {main} cloth" |
| The text names a fabric, and the outfit is worn from poor to rich | about 28 | The fabric follows the wealth: a waist cloth in cotton or in silk |
| The text names a fabric that belongs to the outfit, to one band of wealth or to a vocation | about 76 | Little: the fabric is right as it is, and would only become data |
| Not woven cloth: fur, hide, sealskin, leather, mail, or nearly bare | 25 | Nothing |

- 104 outfits name a woven fabric, and 28 of them more than one. The commonest are wool
  (38 outfits), linen (31), cotton (19) and silk (18). Then felt 6, velvet 4, gauze 4,
  lace 3, bark cloth 3, canvas 2, and one each for hemp, damask, corduroy, broadcloth,
  sacking, brocade and cloth of gold.
- 42 outfits name a fabric, are no dress of a vocation and are worn over four or five
  levels of wealth. About 14 of them carry the fabric in their name or their lore, and a
  fabric of the person would contradict them: Thick wool and tool belt, Indigo wrapped
  cotton, Pale wrapped linen, the two Wrapped cotton, Linen kilt and broad collar, the
  bark cloth of the Boughwalkers, the felt and the sheepskin of the Grass riders. That
  leaves about 28.
- The eleven outfits whose lore says the cloth follows the rank: Pinned tunic and wrap,
  Linen sheath and broad collar, Wrapped riding coat, Draped sari, Jacket and high skirt,
  Breast cloth and sarong, Sorceress robe, Waist cloth and shoulder cloth, Crossed robe
  and sash, Brigandine and sallet, Slip dress. Several of them are among the most worn: in
  a sample of 38,223 persons of 20 kingdoms of the default seed, Crossed robe and sash was
  the most worn outfit of all.

So about 60 outfits gain clearly, and they are worn by more than their share of the
persons, since the outfits of the large human races are among them.

## The proposal

**A list `Fabric`** in `model/static`, a `StaticType<Fabric>` like `Color`. A fabric is
woven or felted cloth: hide, fur and metal are not in it. An entry holds:

| Value | Meaning |
|---|---|
| `Id`, `Name` | As for every list |
| `Word` | What a description says in the place of the mark, in small letters: "fine linen" |
| `LowestWealth`, `HighestWealth` | The wealth of the households that wear it |
| `Description`, `Lore` | As for a color: what it is, and who makes and wears it |

A first list of twelve, which the table below is written with. Fine and coarse are fabrics
of their own (ruling 6):

| Fabric | Worn by |
|---|---|
| Hemp | Destitute to Common |
| Canvas | Destitute to Comfortable |
| Coarse wool | Destitute to Common |
| Linen | Poor to Comfortable |
| Cotton | Poor to Comfortable |
| Wool | Poor to Comfortable |
| Fine linen | Comfortable to Rich |
| Fine cotton | Comfortable to Rich |
| Fine wool | Comfortable to Rich |
| Silk | Comfortable to Rich |
| Velvet | Rich |
| Brocade | Rich |

**An outfit either decides its fabric or leaves it to the person**, as it does with a
color (section 9.4):

- **Decided.** The text names the fabric, and nothing changes: the thick wool of the
  Dwarves, the sealskin of the Hoarkin, the silk of a court robe. Every outfit is this
  today, and about 100 stay so.
- **Left to the person.** The outfit lists the fabrics it is made in, `Fabrics`, and its
  description holds a third mark, `{fabric}`, where the cloth stands: "Long wide-sleeved
  robe of plain {main} {fabric}". The list is the reading of the lore as data: hemp,
  cotton and silk for the crossed robe, cotton and silk for the waist cloth. No race needs
  a limit of its own, since an outfit is already written for its races.

A description holds the mark when, and only when, the outfit lists fabrics. A test holds
that, and that every outfit that lists fabrics has one for each level of wealth it is
worn at.

**The fabric of a person** is a fact of its looks, `Looks.OutfitFabric`: none when the
outfit decides its fabric, or when the person has no outfit.

**The draw** (section 9.7):

```
fabric = one of the fabrics of the outfit whose wealth holds for the household, each
         weighing the same
       = none                                     when the outfit lists no fabric
```

It takes one more number of the stream of the person, after the numbers of the
accessories. So no draw that exists moves: every person keeps its hairstyle, its outfit,
its colors and its accessories, and only gains a fabric.

**The text.** `Outfit.DescriptionIn` takes the fabric beside the two colors and writes
its `Word` in the place of the mark. Every fabric word is a mass noun, so "of {main}
{fabric}" reads right for each: "of sky blue silk", "of sky blue coarse wool".

**The first step is a table**, as in [children-looks.md](children-looks.md): every outfit
that leaves its fabric to the person, with the fabrics it lists, for the user to rule on
before a text changes. It is the part "The table" below.

## The table

Accepted by the user on 2026-12-13. 56 outfits leave their fabric to the person. Each lists a fabric for
every level of wealth it is worn at. Where an outfit has several pieces, the column "Why"
says which one the mark stands for.

| Outfit | Worn by | Fabrics | Why |
|---|---|---|---|
| Crossed robe and sash | Canal folk | Hemp, cotton, silk | Its lore: silk for the rich, hemp or cotton for the rest |
| Waist cloth and shoulder cloth | Rainkeepers | Hemp, cotton, fine cotton, silk | Its lore: short and plain for a farmer, yellow silk for a feast day |
| Draped sari | Rainkeepers | Hemp, cotton, fine cotton, silk | Its lore: cotton for most and silk for the rich |
| Breast cloth and sarong | Rainkeepers | Hemp, cotton, fine cotton, silk | Its lore: the ladies of a court wear it in finer cloth |
| Sarong and short jacket | Rainkeepers | Hemp, cotton, fine cotton, silk | The jacket. Worn at every wealth |
| Girl's blouse and long skirt | Rainkeepers | Hemp, cotton, fine cotton | Worn at every wealth. The silk of its lore is for one day of the year |
| Child's tunic and drawstring trousers | Rainkeepers | Hemp, cotton, fine cotton | Worn at every wealth |
| Cropped bodice and short skirt | Rainkeepers, Saltroad folk | Hemp, cotton, fine cotton, silk | The bodice. Worn at every wealth |
| Desert body wrap | Saltroad folk | Hemp, cotton, fine cotton | Worn at every wealth |
| Girl's embroidered smock and trousers | Saltroad folk | Hemp, cotton, fine cotton | Worn at every wealth |
| Boy's long shirt and skull cap | Saltroad folk | Hemp, cotton, fine cotton | Worn at every wealth |
| Striped child's robe | Saltroad folk | Hemp, cotton, fine cotton | Worn at every wealth |
| Halter top and short skirt | Saltroad folk, Sunlanders | Hemp, cotton, fine cotton, silk | Its lore: plain cotton for market girls, silk for the daughters of rich houses |
| Breast band and short skirt | Swiftborn, Sunlanders | Hemp, linen, cotton, fine linen, silk | The text says "cloth" |
| Pinned tunic and wrap | Swiftborn | Hemp, linen, fine linen | The tunic. Its lore: the finer the linen, the richer the house. The wrap stays wool |
| Wrapped riding coat | Grass riders | Coarse wool, wool, cotton, silk | Its text: wool or cotton. Its lore: silk for feasts |
| Wrestler's open jacket | Grass riders | Coarse wool, cotton, silk | The text says "cloth" |
| Felt vest and loose shirt | Grass riders | Hemp, cotton, silk | The shirt. The vest stays felt |
| Strap dress and brooches | Northmen | Wool, fine wool | Worn from Poor to Rich in coarse wool today |
| Shoulder-pinned cloak and tunic | Northmen | Wool, fine wool | The tunic. Its lore: a chieftain's has silk at the hems |
| Banded herder tunic | Northmen | Coarse wool, wool, fine wool | The text says "cloth". Its lore: hide is for work and cloth for feasts |
| Girl's pinafore and wool hood | Northmen | Coarse wool, wool, fine wool | The pinafore. Worn at every wealth |
| Boy's hooded tunic and leg wraps | Northmen | Coarse wool, wool, fine wool | Worn at every wealth |
| Sideless surcoat | Midlander dress | Fine wool, silk, velvet, brocade | The text says "cloth". Rich only |
| Queen's mantle | Midlander dress | Velvet, brocade | The text says "cloth". Rich only |
| King's mantle and crown | Midlander dress | Velvet, brocade | The text says "cloth". Rich only |
| Mail and surcoat | Midlander dress | Linen, silk | The surcoat. The text says "cloth" |
| Slip dress | Midlander dress, Swiftborn | Linen, fine linen, silk | Its lore: silk for those who can pay and fine linen for the rest |
| Sorceress robe | The trades | Wool, fine wool, velvet | Its lore: a hedge witch wears the same cut in undyed cloth |
| Brigandine and sallet | The trades | Canvas, velvet | Its lore: canvas for a sergeant, velvet for the captain |
| Courtesan's laced gown | The trades | Coarse wool, wool, fine wool, silk, velvet | The text says "cloth". The vocation runs from the back street to the court |
| Singer's trailing-sleeve gown | The trades | Coarse wool, wool, fine wool, silk, velvet | The text says "cloth" |
| Bright waistcoat and wide hat | Halflings | Coarse wool, wool, silk, velvet | The waistcoat. Its lore: Halflings wear their prosperity on their backs |
| Apron dress and straw bonnet | Halflings | Coarse wool, wool, fine wool, velvet | The bodice |
| Many-pocketed coat | Gnomes | Canvas, wool, fine wool | The text says "sturdy cloth" |
| Short coat and slate | Gnomes | Canvas, wool, fine wool | The text says "sturdy cloth" |
| Holiday jacket and striped stockings | Gnomes | Coarse wool, wool, fine wool, velvet | Its lore: the brightest cloth the house owns |
| Kilt and open vest | Hearthbloods | Coarse wool, wool, fine wool | The kilt. Worn at every wealth |
| Short kilt and shoulder strap | Hearthbloods | Coarse wool, wool, fine wool | The kilt. Worn at every wealth |
| Plain long coat and cut-away hat | Widegaze | Coarse wool, wool, fine wool | The lore of the race: the one vanity is the cloth itself |
| Close jacket and narrow trousers | Widegaze | Hemp, linen, wool, fine wool | The text says "smooth cloth" |
| Fitted plain gown and flat cap | Widegaze | Coarse wool, wool, fine wool | Its lore: the finest plain weave made anywhere |
| Quilted robe and cloth mask | Duskreaders | Coarse wool, wool, cotton, silk | The text says "cloth" |
| Quilted robe and horn visor | Duskreaders | Coarse wool, wool, cotton, silk | The text says "cloth" |
| Hip wrap, bare back | Noonfolk | Hemp, linen, cotton, fine linen, silk | The text says "plain cloth" |
| Neck-tied front cloth | Noonfolk | Hemp, linen, cotton, fine linen, silk | The text says "cloth" |
| Short kilt and tool sling | Noonfolk | Hemp, linen | The text says "rough cloth". Destitute to Common |
| Hood, long sleeves and gloves | Lanternkin | Hemp, linen, wool, fine wool, silk | The text says "cloth" |
| Bare-shouldered home wrap | Bitterbloods | Hemp, cotton, fine cotton, silk | The text says "cloth" |
| Loose tail-slit clothes | Catfolk | Hemp, linen, cotton, fine cotton, silk | The text says "thin cloth" |
| Hood and bound tail | Catfolk | Hemp, cotton, fine cotton, silk | The coat. The dress of merchants and officials |
| Tied top and tail-knot skirt | Catfolk | Hemp, cotton, fine cotton, silk | The text says "cloth" |
| Open vest and tail-slit breeches | Catfolk | Hemp, cotton, fine cotton, silk | The text says "cloth" |
| Long sleeveless tail-slit coat | Catfolk | Fine cotton, fine wool, silk, brocade | The text says "fine cloth". Comfortable and Rich |
| Short tail-slit smock | Catfolk | Hemp, cotton, fine cotton | The text says "thin cloth" |
| Shore wrap and pearl cord | Shoalfolk | Cotton, fine cotton, silk | The text says "light cloth". Comfortable and Rich |

The other 107 outfits decide their fabric, and their texts stay as they are. The groups,
with the reason:

| Group | Outfits | Why they stay |
|---|---|---|
| Hide, fur, skin, mail, plate, or nearly bare | 25 | No woven cloth to choose |
| The fabric is in the name or is the mark of the race | 15 | Thick wool and tool belt, Quilted hall vest, Woodland greys and greens, Indigo wrapped cotton, Pale wrapped linen and the two other outfits of the Brinefolk, the two Wrapped cotton of the Twofold, Linen kilt and broad collar, Linen sheath and broad collar, the three outfits of the Boughwalkers in bark cloth, Belted wool coat and fur cap |
| The baby and the small child | 2 | Swaddling bands and Child's smock: a child under 5 wears the same in every house (section 9.3) |
| The rank is in something else | 3 | Veil-turban and robe (the depth of the dye), Strip-woven royal cloth (the weave), Red herder cloth (cloth or hide) |
| Written for one band of wealth, or the dress of a vocation with its own cloth | 62 | The fabric the text names is the right one: the silk of the Court kaftan, the undyed wool of the Kirtle and apron, the black wool of the Nun's habit |

Open in the table:

- **The destitute of the hot lands wear hemp.** Cotton starts at Poor in the list of
  fabrics, so that a fabric says something of the house. Most destitute of these races
  wear Beggar's rags anyway.
- **The second piece.** The mark stands for one piece of an outfit. The skirt under a
  cotton bodice, the cloak over a tunic and the sash of a robe keep the cloth of the text.
- **Sacking is left out** of the first list of fabrics: no outfit of the table would list
  it, and Beggar's rags decide their own cloth.

## What it changes

- **Every world.** The looks of a person gain a value, and `PeopleDigest` writes it, so
  the five reference hashes of the Peopled stage change. Nothing else of a person moves.
- **The pictures.** The text of a picture changes for every person in an outfit that
  leaves its fabric, so those pictures are made again the next time they are asked for
  (`PictureStore` compares the text).
- **The start demo.** The player chooses an outfit and its colors. It needs a fabric
  when the outfit leaves one: see "To decide".
- **The readme.** A new concept needs its lines there first, since the readme decides the
  names.
- **The docs.** society-generation.md 9.1 (the table of the lists and of `Looks`), 9.4
  (the value `Fabrics`, the mark, a part "The fabric"), 9.6 (the open point "Material"
  closes for the outfits) and 9.7 (the stream and the draw).

## To decide

The user accepted all six recommendations on 2026-12-13. Point 6 had none: it is taken as
the list of twelve above, with fine and coarse as fabrics of their own.

1. **The name.** `Fabric`, and woven cloth only, or `Material`, with hide, fur and metal
   in it. Recommended: `Fabric`. The 25 outfits of hide and metal are what they are at
   every wealth, and the accessories have their own open point.
2. **What picks the fabric.** The wealth of the household alone, or also a free draw
   among several fabrics of the same wealth (linen or cotton). Recommended: the wealth
   picks the band and a draw picks within it, as proposed. It costs nothing and adds
   variety.
3. **The outfits that carry a fabric in the name.** Keep them decided, or rename them
   (Thick wool and tool belt, Indigo wrapped cotton). Recommended: keep them. An `Id` is
   part of stored pictures and of the reference data.
4. **How far to go.** Only the about 60 that gain clearly, or every outfit of woven
   cloth, so that the 76 others list the one fabric they name. Recommended: the about 60.
   The others gain nothing a reader or a picture would see.
5. **The player of the start demo.** The player chooses the fabric, or it follows the
   wealth the player chose. Recommended: it follows the wealth. A choice of fabric that
   contradicts the wealth is the contradiction this plan removes.
6. **The list of fabrics.** The twelve above are a first cut. Whether fine and coarse are
   fabrics of their own, or a grade beside the fabric, changes the list and not the plan.

## Out of scope

- **The metal of an accessory.** The same open point names the accessories. They would
  need a list of their own and are left for a plan of their own.
- **Where a fabric comes from.** A kingdom has resources (map-generation.md), and silk
  could be worn only where it is made or traded. No rule of the looks reads the map today.
- **The climate.** A fabric for the heat or the cold. The dress of a race already answers
  its climate.
- **The hairstyles.** They name no material.

## As built

Built as proposed, with these differences:

- **Five outfits of the table are worn under 5.** The Hip wrap of the Noonfolk and the
  Kilt and open vest of the Hearthbloods are worn from birth, and the hood of the
  Lanternkin and the two robes of the Duskreaders from 2. So a baby of those four races
  has a fabric by the wealth of its house, against the rule that a child under 5 wears
  the same in every house. The table was accepted with them, so they stay: the test holds
  only that the two outfits written for the child under 5 name their cloth. The user
  ruled on 2026-12-13 to keep it so: the rule stands as it now reads in section 9.3.
- **A text without a fabric says "cloth".** `Outfit.DescriptionIn` takes the fabric as a
  third, optional value. The start demo shows a text before the player has a wealth.
- **The player of the start demo** gets the dearest fabric the outfit is made in for its
  wealth, not the first: "it follows the wealth" did not say which of several.
- **Some words of the texts went with the cloth they described**: "sturdy" of the two
  Gnome coats, "thick" of the boy's tunic and "heavy" of the kilt of the Hearthbloods,
  "coarse" of the strap dress and "fine" of the pinned tunic and of the long Catfolk coat,
  since the fabric now says it.
- **`Outfit` refuses** an entry that lists fabrics without the mark, or holds the mark
  without fabrics, as `Race` refuses a human race that leans an ability.
- **The map demo** shows the fabric after the colors, on the line of a person and on its
  page. The start demo shows it under the colors, as a note and not as a choice.
- **The reference hashes** of the Peopled stage changed, all five. No hairstyle, outfit,
  color or accessory of a person moved.

## Steps

1. The table of the outfits, and the rulings of "To decide".
2. The readme: the fabric, and the fabric of the outfit of a person.
3. `Fabric` in `model/static`, `Outfit.Fabrics`, the mark and `DescriptionIn`,
   `Looks.OutfitFabric`.
4. The descriptions of the outfits that leave their fabric, each with its mark.
5. The draw in `LooksRules`, with one more number of the stream of a person.
6. `PeopleDigest` and the five reference hashes. `LooksTests`: the mark and the list go
   together, and a fabric for each wealth. `PortraitTests`: no text of a picture holds
   the mark.
7. The map demo and the start demo: show the fabric, and pass it to the text.
8. society-generation.md 9.1, 9.4, 9.6 and 9.7, and CLAUDE.md.
