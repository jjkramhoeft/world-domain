# Wonders adjusted to the world domain

*Written 2026-12-12. Status: implemented on 2026-12-12. The rules of the generator are
[map-generation.md](map-generation.md) section 20, and the readme has the concept under Wonder. The catalogue of
section 5 is the reference data: `WonderType` (`model/static/WonderType.cs`) holds every entry with its texts, its
site, its variants and its influence, in the order of the numbers. Change an entry here and there together. The
document is built from section 4 of
[research/natural-and-ancient-wonders.md](research/natural-and-ancient-wonders.md), a catalogue of 150 invented
wonders, fitted to the rulings of the user of 2026-12-12 (section 1): 140 wonders are kept (section 5) and 10 are
deleted (section 6). The texts are rewritten, not copied, and every entry names its number in the note. Sections 2,
3 and 4 are the proposals the implementation started from, kept as written: "As built" below says where the generator
differs, and section 8 lists the questions as they stood before it.*

## As built

What the generator does, where sections 2 to 4 and the questions of section 8 left a choice. The rules are in
map-generation.md section 20.

| Question | As built |
|---|---|
| The stage (question 1) | The first step of the Planned stage, on the final biomes and the height map. The Prospect score does not read the wonder, so the Prospects for cities and towns still read the estimated form only |
| How a resource is added (2) | The wonder carries it as its own (`Wonder.Resource`), at an amount of 0.5. The resources of the hamlet are not changed, and nothing that reads them reads the wonder |
| What a wonder is in the model (3, 4) | An entity `Wonder` on its kingdom (`Kingdom.Wonder`), with a type from the list `WonderType`. Its identity is its hamlet. The *Sight* and the *Lore* are the `Description` and the `Lore` of the type, and the variants are slots of the type. The types have no icons; the map has one glyph for a wonder |
| Wealth (5, 6) | The wealth weights of Comfortable and Rich times 1.5 for the households of no faction, in a settlement of the kingdom in the hamlet of the wonder or a neighbouring one. It stops at the kingdom border |
| The size of the effects (7) | One size for all types |
| Abilities (8) | The grown value moves, so the value at the age follows. It holds for every person of a settlement in the county, servants too. The two effects that take away are kept |
| A wonder with nobody in reach (9) | Accepted: the placing does not look for people |
| Resources without a fitting variant (10) | No new variants: Sky crater and Thaw pit name the resource alone, Bloodsap trees the nearest variant. Great crossing and Water tunnels, whose variant depends on the biome, name the resource alone too |
| Arcane materials (11) | As proposed: star metal and dragonbone only where the Supernatural power is above 0 |
| The race effect (11a, 11b) | Both parts, with a shift of 3: the weight on the hamlets of the county, and the last minority place of the kingdom. The race of a type is fixed |
| Ocean hamlets, Prospects in the hamlet (12, 13) | A wonder stands on a land hamlet. A hamlet can hold a wonder and a Prospect: the wonder keeps a quarter of a hamlet from the spot of the Prospect |
| Told, not shaped (15) | Accepted for every type |
| The volcanic wonders (14) | As the entries say: some take the Volcano biome only, some also the bedrock Volcanic arc |
| The Old Realm bridge (16) | No route uses it |
| The race in the lore (11c) | Not built: the lore names no race |
| The count and the spacing (17, 18) | One draw per kingdom with a chance of 0.51, which gives one wonder for every second kingdom with land (measured). The lattice of section 2 with n = 4 |
| The relief | Highest and steepest pick among the fitting hamlets by their mean height. Summit and pass are needs. A type with a relief keeps off the hamlets that touch another kingdom |
| The variants | A wonder draws one option per slot. The slots and their options are read off the *Variants* line of an entry: a sentence "Name: option, option or option." A count such as "three, a dozen or forty" is three options, and a range such as "five to twenty towers" is one |
| The form from the land, the lore by race, the name, the rewrite (section 3) | Not built: the texts of a wonder are those of its type |
| Quest hooks | Kept as a text on the type. Nothing reads it |

## Contents

1. The concept
2. Placement
3. Variation
4. Influence on game play
5. The catalogue
6. Deleted wonders
7. Index
8. Open questions for the user

---

## 1. The concept

A wonder is a place of the map that is worth a journey and is remembered: a stone forest, a great waterfall, a ring
of standing stones. The generator places the wonders, to make some locations memorable and to give the world more
variation. A wonder has a description, what one sees, and a lore, what people tell about it.

**Decided by the user, 2026-12-12**

1. **A concept of its own.** A wonder is not a Prospect: it is not a location for a settlement.
2. **Natural, ancient or magical.** Most wonders are natural or ancient. An ancient wonder is very old remains, made
   or left so long ago that nobody living remembers the making. A few are magical.
3. **One hamlet.** Every wonder fits in one hamlet (8 km by default).
4. **Few.** About one wonder for every second kingdom, and a kingdom holds at most one.
5. **After the biomes, before the Prospects.** The wonders are generated when the biomes of a kingdom are there and
   its Prospects are not.
6. **Varied.** The same wonder stands in many places of the world, far apart, so each wonder varies from place to
   place. Where nothing else varies, an LLM can later rewrite the description and the lore of one place.
7. **An influence on the game play.** Every wonder has some. It can do one or more of four things: raise the wealth
   of a settlement in the same or a neighbouring hamlet, add a resource to the hamlet, change abilities of the
   persons living in the same county, or tie in to a quest line (a later feature).
8. **Two rarities.** A wonder is uncommon or rare. No wonder is common, and there is no legendary step.
9. **A race.** Some wonders also shift the race probability: they favour one of the less well represented races and make it more common in the county of the wonder.

**What follows from the rest of the model**

- A kingdom only gains: no stage changes or removes what an earlier stage wrote. A wonder comes after the rivers, the
  lakes, the height map and the biomes, so it cannot reshape any of them. A wonder is laid onto land that already
  fits it, or it is a feature too small for the height map to show (its raster is 1,000 m). A fall, a pit or a rock
  tower is told in the description and not cut into the land.
- A lake always sits on a river, and there are none in mountains counties, in deserts or in river-poor flat counties.
  A wonder cannot add one. Where a wonder holds water of its own (a pool in a pit, a brine pan a hand deep), it is
  smaller than the smallest lake of the map (1.5 km) and is told only.
- The generation is a pure function of the foundation. The wonders of a kingdom may not depend on the order the
  kingdoms are generated in.

---

## 2. Placement

Everything in this section is a proposal.

**The stage.** The final biomes are made in the Elevated stage and the Prospects in the Planned stage. The wonders
sit between the two: as the last step of the Elevated stage or as the first step of the Planned stage. Both need the
kingdom Elevated and nothing more. The first step of the Planned stage is the smaller change, since the Planned stage
is the first that reads anything a wonder gives. Section 8 has the question of the estimated form.

**What a wonder type needs of a hamlet.** Each entry of the catalogue states its needs in these terms, all of which
exist when a kingdom is Elevated:

- the **biome** of the hamlet, in its final form. "A forest" stands for the six forest biomes: Boreal forest,
  Temperate mixed forest, Temperate broadleaf forest, Temperate rain forest, Tropical dry forest and Tropical rain
  forest;
- the **elevation** and the **bedrock** of its county;
- the **water site** of the resource rules (map-generation.md section 14.1): `river` (8 and up is navigable, 80 and
  up a large river), `mouth`, `lake`, `harbour` (the hamlet borders a bay), and whether the hamlet is coastal;
- the **height map**, read and never changed: the highest hamlet of the kingdom, a hamlet higher or lower than its
  neighbours, the stretch where a river bed drops most;
- the **Supernatural power** of the resource rules, for the magical wonders: zero on nine tenths of the map, a half
  at a Supernatural of 75 and 1 from 90;
- the **Prosperity** field, where a wonder wants land that people keep or land they have left alone.

A kingdom holds at most one wonder, as the user ruled. A wonder stands in a land hamlet. Seven wonders lie in the water off a shore (sea
stacks, a tide island, a drowned town): they belong to the coastal land hamlet they are seen and reached from.

**The count.** One draw per kingdom: `toUnit(hash(seed, purpose, kingdom)) < WonderChance`, with a default of 0.5,
says whether the kingdom holds a wonder. Then the type is drawn by weight among the types that are allowed in the
kingdom (see "Far apart") and have at least one fitting hamlet, and the hamlet among the fitting ones by a hash per
hamlet, as the ties among the Prospects are broken. A kingdom with no fitting hamlet for any allowed type gets no
wonder, so the average falls below the chance. That has to be measured, and the chance raised until the world holds
one wonder for every second kingdom. The draws need purpose numbers of their own (map-generation.md Appendix A).

**Rarity is a weight.** The research note gave each wonder a rarity in four steps, as a frequency per kingdom. The
user has ruled for two steps: uncommon and rare. With about 0.5 wonders per kingdom in all, no type can have a
frequency of its own, so the rarity is a relative weight between the types. The weights are a proposal:

| Step | Weight | Was, in the note |
|---|---|---|
| Uncommon | 3 | Common (4 types) or uncommon (54) |
| Rare | 1 | Rare (73) or legendary (8) |

The weight says how often a type is taken where it fits. How often it is seen in the world also depends on how much
land fits it: a type that needs a Volcano hamlet stays rarer than its weight says.

**Far apart.** Two wonders of the same type should stand far apart, and a kingdom may not look at the wonder of its
neighbour: that would make the result depend on the order the kingdoms are generated in. A rule that needs no
neighbour: every type gets an offset `(a, b)` from a hash of (seed, type), and the type is allowed only in the
kingdoms whose grid coordinates `(i, j)` have `(i + a) mod n = 0` and `(j + b) mod n = 0`. With `n = 4`, two wonders
of one type are at least three kingdoms apart, each kingdom has about nine of the 140 types to choose from, and any
kingdom can say which types it is allowed without generating another. Whether nine are enough for most kingdoms to
find a fitting hamlet has to be measured.

**The Prospects can read the wonders.** The wonders are there before the Prospects, so the Prospect score could read
them. The wealth effect does not need it: the user has ruled that it acts on the wealth of the households, in the
Housed stage (section 4). A resource a wonder adds could still count in the score of its hamlet. No rule does that
today, and the Prospects for cities and towns read only the estimated form (section 8).

---

## 3. Variation

One type stands in many places, so an instance is the type and a set of draws. The scheme, as a proposal:

1. **A form from the land.** The instance takes what the hamlet already has: its biome, the bedrock of its county,
   its water site and its height. The stone of a stone ring is the stone of the bedrock, an elder tree is of the kind
   its biome grows, and a fall in the Boreal forest is frozen for half the year. This costs no draw and already
   makes two instances differ.
2. **Variant slots.** Every type has a few slots, each with a short list to draw from: a material, a colour, a state
   (whole, fallen, half buried), a size or a count, what lives there, what people do there. The entry of each type
   lists its own under *Variants*. One hash per slot, over the hamlet and the slot.
3. **A lore from seeds.** The lore of a type is a few sentences that each stand alone: who made it or what it is,
   what people do there, what is feared or hoped. An instance draws some of them. The lore of the catalogue is
   written without races. The main race of the kingdom colours it when the instance is made: who tells the tale and
   in whose terms.
4. **An instance name.** The generator names the instance, as it names a settlement on a Prospect: from the type and
   the lexicon of the main race.
5. **A rewrite.** As the user said, an LLM can later rewrite the description and the lore of one instance from the
   type, the draws above and the land around it. That is authored data, and the generator does not need it.

The description of an instance is put together from the *Sight* of the type and the drawn variants.

---

## 4. Influence on game play

Every wonder has at least one effect. There are four kinds, and each entry of the catalogue names its own under
*Influence*, with the tag of the kind first. The effects are modest and of one size for all wonders. The sizes below
are a proposal.

**Wealth.** The user's words: the wonder raises the wealth of a settlement in the same or a neighbouring hamlet. The
model has no wealth of a settlement. It has three things near it: the wealth level of a household (Destitute, Poor,
Common, Comfortable or Rich), drawn in the Housed stage by the wealth weights of a city, a town or a village; the
class of a Prospect (Rich, Average or Poor), by its score; and the wealth summary of a hamlet, the trade value of its
resources (map-generation.md section 14.5), which the Prospect score reads. The user has ruled for the first
(2026-12-12): the wealth a wonder raises is the wealth of the households. How it is raised is still a proposal:
in a settlement that stands in the hamlet of the wonder or in a hamlet neighbouring it, the wealth weights of the
households of no faction are shifted up, the weights of Comfortable and Rich times 1.5. The settlement has more
well-off households, and nothing else about it changes. A wonder with no settlement in reach has no wealth effect.

**Resource.** The wonder adds a resource to its hamlet: one of the 27 raw resources, with one of its variants where
one fits. The hamlet holds the resource at an amount of at least 0.5, enough to be listed (a resource is listed from
0.25). The entry names the resource and the variant as `Resource.cs` has them. How the amount is added is open
(section 8).

**Ability.** The wonder changes one ability of the persons living in the same county, which is every person of a
settlement whose hamlet belongs to the county of the wonder. The change is 1 point up or down on the scale of 1 to
20, where the average grown person of a human race has 7. The entry names the ability and the direction.

**Quest.** The wonder ties in to a quest line. Quest lines are a later feature, and nothing about them is decided. A
quest hook is one sentence of what a quest could be about, and nothing more.

**Race.** Some wonders favour a race, as the user ruled (2026-12-12): one of the less well represented races becomes
more common in the county of the wonder. It is an extra effect, beside the others of the entry. The races are named
as in races-basis.md, and the race of an entry is one whose home biomes the wonder stands in. 39 entries have one,
and 20 races are favoured: the five classic races but the Orcs, and the sixteen new races. The humans and the Orcs
are well represented already (races-basis.md, Measured shares).

How it works is a proposal, in the terms of society-generation.md. The wonders are placed before the races of the
kingdom are worked out, both in the Planned stage, so the race rules can read the wonder of their kingdom.

- *The county shift.* On the land hamlets of the county of the wonder, the weight of the favoured race (section 3.2
  and 3.4: frequency times height factor times boost) is multiplied by a race shift, 3 as a first number. The
  capacity of the hamlets does not change, so the other races there give way. More persons of the race in the county
  give it more villages there, since the Prospects for villages stand where the persons live, and a better chance in
  the cities and towns of the county, which take the largest races around their Prospect (section 5.1). A race with
  the frequency 0 in a biome stays out of it.
- *A place in the kingdom.* Only the races of a kingdom share its land, so the shift does nothing where the favoured
  race is not one of them. Therefore the favoured race takes the last minority place of the kingdom (section 3.3),
  when it is not a race of the kingdom already and the land feeds at least half a person of it by the plain shares,
  with the shift. The other minority place keeps its turn. Where the race cannot take the place, the wonder has no
  race effect, and the place goes by the turn as today.

What this costs: section 3.3 promises that every 6 by 5 block of kingdoms holds a turn for every race in each of the
two minority places. With this rule the promise holds for the first place, and for the last place only in the
kingdoms where no wonder takes it. The measured shares of races-basis.md would have to be measured again.

An entry has one or two of the kinds Wealth, Resource and Ability, and most have a quest hook beside them. One entry
has a quest hook only, and says why. A race comes on top.

---

## 5. The catalogue

140 wonders in the ten groups of the research note, renumbered. The Fjord (140) was deleted at first and put back at the user's wish, so its number is out of order: it stands last in group 5.2.

**How to read an entry**

- The head line has the **name** of the type, its **kind** (natural, ancient or magical), its **weight** with the
  step it comes from (section 2), and its number in the research note. Eight names are new, because the wonder was cut
  down or because "lake" means the lakes of the map here: White head (was White cliffs), Vanishing stream (Vanishing
  river), Pink pans (Pink lake), Sea cave stream (Cave river to the sea), Fog shore (Fog desert), Glacier snout (Blue
  glacier), Fire crater (Fire lake) and Crystal field (Crystal waste).
- **Sight** is what one sees. **Lore** is what people tell. It names the ages of races-basis.md (the Dawn, the Old
  Realms, the Ashen Years) and no race.
- **Placement** is what the type needs of a hamlet, in the terms of section 2. Names of biomes, elevations and
  bedrocks are those of `model/static`.
- **Variants** are the slots an instance draws from (section 3).
- **Influence** is the effect on the game play (section 4). Where it ends in *Race*, the wonder favours that race in its county.

### 5.1 Mountain and rock

**1. Stone forest** · natural · weight 1 (rare) · note 1
- *Sight.* Grey blades of limestone stand as close as trees, many times the height of a person, with knife edges and deep clefts between them. A walker inside sees a strip of sky and nothing else. Nothing with hooves can cross it.
- *Lore.* A forest stood here and refused the axe, and was allowed to stay as stone. A goat that strays in comes out as a ghost or not at all. Builders call it rock that the rain is still eating and will not build near it.
- *Placement.* Bedrock Carbonate platform. Elevation Hills or Lowland. Biome Tropical rain forest, Tropical dry forest or Temperate broadleaf forest.
- *Variants.* The stone: pale grey, black with lichen, or streaked with rust. The height: a head-high maze or blades as high as towers. What lies between the blades: dry clefts, a stream, or pockets of forest with animals of their own. The tale: the forest that refused the axe, or a host turned to stone.
- *Influence.* Ability: Agility +1, since the young of the county grow up climbing it. Quest: something was carried into the middle, where no rider can follow, and is still there.

**2. Tower hills** · natural · weight 1 (rare) · note 2
- *Sight.* A dozen steep green towers of limestone rise from flat fields at a bend of a slow river, each alone, and one has a cave straight through it. In the morning mist only the tops show. A boat can pass between them all in an hour.
- *Lore.* The towers are the teeth of something that lies under the plain, and the river is its tongue. Boatmen name every tower and greet it. Painters come from three kingdoms away and say they never get it right.
- *Placement.* Bedrock Carbonate platform. Elevation Lowland or Flat land. Biome Tropical rain forest, Tropical dry forest or Temperate broadleaf forest. A `river`, better a navigable one.
- *Variants.* The count: five to twenty towers. The one that stands out: a tower with a cave through it, a tower with a shrine on top, or a leaning one. The season of the mist: every morning, or only in the rains. The tale: teeth, or the pieces of a board game of giants.
- *Influence.* Wealth: travellers and painters come for it and are rowed, fed and housed. Quest: the cave through the tallest tower can be entered by boat only at low water, and something is kept in it.

**3. Pillar forest** · natural · weight 1 (rare) · note 4
- *Sight.* Thousands of slender pillars of sandstone stand out of a wooded ravine, each with a tuft of trees on its top. Mist moves between them. Natural bridges of rock join a few.
- *Lore.* The pillars are an army that was on its way to a war and is still on its way. Each village below claims one pillar as its ancestor. Whoever sleeps on a top wakes knowing one true thing.
- *Placement.* Bedrock Clastic basin. Elevation Hills. Biome Temperate rain forest, Temperate broadleaf forest or Tropical rain forest.
- *Variants.* The stone: pale, red or grey. The tops: tufts of pine, bare rock, or the nests of large birds. Bridges of rock: none, one, or a chain of three. The tale: an army, or the ancestors of the villages.
- *Influence.* Ability: Insight +1, from the custom of sleeping a night on a top before a great decision. Quest: one pillar is said to give a true answer, and nobody agrees which.

**4. Great arch** · natural · weight 3 (uncommon) · note 5
- *Sight.* A span of rock stands free on a bare ridge, wide enough for a hall to fit under it. Smaller windows pierce the fins of rock around it. On some days of the year the sun rises through it.
- *Lore.* It is called a door without a house. Couples walk through it to be wed, and a traveller who walks through it the wrong way returns home a stranger. Surveyors of the Old Realms cut a mark on one foot of it, and no one can read the mark.
- *Placement.* Bedrock Clastic basin. Elevation Hills or Lowland. Biome Hot desert, Cold desert or Thorn scrub.
- *Variants.* The rock: red, buff or white. The form: one span, a double arch, or an arch with a fallen twin beside it. What rises through it: the sun on the longest day, the sun on the shortest, or the full moon. The custom: weddings, or the last walk of the dying.
- *Influence.* Wealth: wedding parties and pilgrims pass through the nearest settlement. Quest: the mark on its foot is one of a set, and the others stand elsewhere.

**5. Spire field** · natural · weight 3 (uncommon) · note 6
- *Sight.* A bowl in the edge of a plateau is filled with thin spires of banded rock, each with a harder cap. Snow lies between them in winter. At dusk they look like a crowd.
- *Lore.* They were people: a wedding party, a market or a host of raiders, turned to stone for a broken oath. Parents count the spires with their children, and the count never comes out the same twice.
- *Placement.* Bedrock Clastic basin. Elevation Hills. Biome Cold desert, Cold steppe or Woodland & shrubland.
- *Variants.* The bands: orange, pink and white, or grey and yellow. The caps: flat stones, round boulders, or none left. Who they were: a wedding party, a market, raiders. The count the children are taught: a different number in every place.
- *Influence.* Ability: Wits +1, since every child of the county learns to count on the spires and to argue the count. Quest: one spire is new, and someone is missing.

**6. Lone rock** · natural · weight 1 (rare) · note 7
- *Sight.* One rounded rock, a hundred metres high and a mile around, stands on a plain that is flat to the horizon. It changes colour through the day, from grey to red to violet. Pools lie in hollows on its top, and there are paintings under its overhangs.
- *Lore.* Every people within sight of it holds it sacred and none claims to own it. It is the first thing that was made, set down to hold the plain in place. Climbing it is forbidden by everyone and done by the young of everyone.
- *Placement.* Bedrock Crystalline shield, Granite intrusion or Clastic basin. Elevation Flat land, in a county with no Hills or Mountains county beside it. Biome Hot desert, Thorn scrub or Savanna.
- *Variants.* The form: one dome, a dome with a split down the middle, or three domes close together. The water: pools on the top, or a spring at the foot that never dries. The paintings: hands, beasts, or a map of water holes. The rule: no climbing, or no speaking in its shadow.
- *Influence.* Ability: Attunement +1, from the rites that every household of the county keeps at it. Quest: the paintings under one overhang show a place that someone needs to find.

**7. Balanced stone** · natural · weight 3 (uncommon) · note 8
- *Sight.* A boulder the size of a house rests on a point no wider than a table. It looks as if a push would send it over. On some of them a child can make the stone rock.
- *Lore.* A giant set it there on a wager and never came back to collect. Oaths are sworn with a hand on the stone, and it will fall on the day a liar touches it. In cold lands they say the ice left it, and nobody knows what they mean.
- *Placement.* Bedrock Granite intrusion or Crystalline shield. Any elevation but Ocean. Any land biome.
- *Variants.* The setting: on a hilltop, on a bare slab, or the top stone of a stack of three. It rocks to the hand, or it has never moved. The custom: oaths, wagers, or a yearly push by the strongest of the district. The tale: a giant's wager, or a stone left by the ice.
- *Influence.* Wealth: bargains sworn on the stone are held to bind, and traders come to the nearest settlement to close them. Quest: someone has sworn falsely on it, and the stone has begun to lean.

**8. Painted hills** · natural · weight 3 (uncommon) · note 9
- *Sight.* Low bare hills are striped in bands of colour, one over the other, as if laid by a brush. After rain the colours deepen. Nothing grows on the bands.
- *Lore.* The hills are the cloth of a people who wove too well and were buried under their own work. Potters and dyers come to them for earth. The Ashen Years are read in one grey band by those who claim to know.
- *Placement.* Bedrock Clastic basin. Elevation Lowland or Hills. Biome Cold desert, Cold steppe, Hot desert or Thorn scrub.
- *Variants.* The colours: red, gold and black, or green, white and violet. The form: round hills, or sharp ridges like folded cloth. The band that is read: a grey one for the Ashen Years, or a black one for a fire of the Dawn. Who comes: potters, dyers, or painters of walls.
- *Influence.* Resource: Clay (kaolin), the white band, dug at the foot of the hills. Quest: one band holds something that was buried when it was laid down.

**9. Slot canyon** · natural · weight 3 (uncommon) · note 10
- *Sight.* A crack in the plateau, deep as a tower and so narrow that both walls can be touched at once. The walls are smooth and curved like poured cloth, and light comes down in single shafts. It floods in minutes when it rains far away.
- *Lore.* It is a road for those who know it and a grave for those who do not. Smugglers and fugitives of every age have left marks in it. The echo answers a question once.
- *Placement.* Bedrock Clastic basin or Carbonate platform. Elevation Hills. Biome Hot desert, Cold desert or Thorn scrub.
- *Variants.* The walls: red, honey-coloured or grey. The floor: dry sand, standing pools, or a stream after every rain. The marks: tallies of smugglers, names of fugitives, or the signs of a guild. The length: a hundred strides, or half a day.
- *Influence.* Wealth: goods that pay no toll come through it, and the nearest settlement lives well on them. Quest: a cache was left in a side cleft before the last flood.

**10. Giant's steps** · natural · weight 1 (rare) · note 12
- *Sight.* Thousands of six-sided columns of dark rock stand packed together and step down into the water like a stair. Their tops fit as neatly as tiles. Further up, the columns stand as a cliff like the pipes of an organ.
- *Lore.* Nobody believes that this is not built. A giant laid a road here to cross the water to an enemy or a bride. Miners say with some heat that rock does this by itself, and are not believed.
- *Placement.* Bedrock Flood basalt or Volcanic arc. A coastal hamlet or a `river`. Any land biome.
- *Variants.* The setting: a stair into the sea, a pavement in a river bed, or a cliff of pipes. The colour: black, rust, or grey-green with lichen. The columns: straight, or bent like a fan. Where the road was to lead: to an enemy, or to a bride.
- *Influence.* Resource: Stone (basalt), which breaks out here in ready blocks. Quest: the road is said to go on under the water to its other end.

**11. Stone wave** · natural · weight 3 (uncommon) · note 14
- *Sight.* The foot of a granite hill curls over like a breaking wave, three times the height of a rider and a bowshot long. Rain has streaked it in grey, rust and black.
- *Lore.* A flood came this far and was told to stop. Herders shelter their flocks under the curl. Whoever shouts at it hears the sea.
- *Placement.* Bedrock Granite intrusion or Crystalline shield. Elevation Flat land or Lowland. Biome Thorn scrub, Savanna, Temperate grassland or Woodland & shrubland.
- *Variants.* The streaks: grey and rust, or black and white. The length: a bowshot, or the whole side of the hill. What is under the curl: a fold for flocks, a row of old hearths, or paintings. What a shout brings back: the sea, or a second voice.
- *Influence.* Resource: Livestock (goats), which winter under the curl and drink from the rock pools that the hill feeds. Quest: the paintings under the curl are being added to, and nobody is seen doing it.

**12. Lone peak** · natural · weight 1 (rare) · note 15
- *Sight.* One mountain stands apart from its range and above it, with a summit that is seen from every part of the kingdom on a clear day. A cap of cloud often sits on it like a lid.
- *Lore.* Every kingdom in sight of it draws it on its maps before anything else. The peoples around it agree that something lives on top and disagree on what. A cloud cap means rain in two days, and that part is true.
- *Placement.* Elevation Mountains. The highest hamlet of the kingdom by the height map, where it does not lie on the ridge of the kingdom border. Any land biome.
- *Variants.* The summit: a sharp horn, a broad white dome, or twin heads. Its cover, by the biome: snow all year, or bare black rock. What lives on top: an eagle the size of a boat, a hermit, a sleeping king. The cloud cap: a sign of rain, or a sign of a death.
- *Influence.* Ability: Endurance +1, in a county where every errand is a climb. Quest: reach the top and say what is there.

**13. Stone eggs** · natural · weight 3 (uncommon) · note 16
- *Sight.* Round grey stones, some as large as a cart, lie along a shore or weather out of a clay bank. A few have split and show what is inside.
- *Lore.* They are the eggs of sea serpents, or of the first dragons, laid in the Dawn and never hatched. Fishers will not break one. A cracked egg is taken as proof that something got out.
- *Placement.* Bedrock Clastic basin. A coastal hamlet or a `river`. Elevation Flat land or Lowland. Any land biome.
- *Variants.* The size: from a head to a cart. The inside: a honeycomb of yellow crystal, a hollow lined with violet crystal, or a stone shell coiled like a horn. The setting: a row on a beach, or a bank they fall from one by one. Whose eggs: serpents, or dragons.
- *Influence.* Resource: Gems & pearls (amethyst and agate), cut from the split ones. Quest: one egg is cracked from the inside, and the crack is new.

**14. White head** · natural · weight 3 (uncommon) · note 17
- *Sight.* A headland of white chalk stands a hundred metres over the sea, with green turf on top and black flints in lines across its face. Ships steer by it.
- *Lore.* Sailors call it the first or the last sight of home. It is the bones of the sea's own dead. Each winter a piece falls, and the old tell which field went with it.
- *Placement.* Bedrock Carbonate platform. A coastal hamlet of a Hills or Lowland county. Biome Temperate grassland, Temperate broadleaf forest, Temperate mixed forest or Woodland & shrubland.
- *Variants.* The face: pure white, or white with one red band. At its foot: a beach of flint, a white stack, or an arch. What it is to sailors: the first sight of home, or the last. What fell last: a field, a chapel, or a lighthouse of the Old Realms.
- *Influence.* Wealth: every ship of the coast steers by it, and pilots and chandlers of the nearest settlement live on them. Resource: Stone (chalk).

**15. Giant's kettles** · natural · weight 3 (uncommon) · note 18
- *Sight.* Smooth round shafts, wide as a well or a house, are drilled straight down into bare rock beside a river. Round stones lie at the bottom of each. Some hold black water.
- *Lore.* Giants cooked in them. Offerings are still dropped in the deepest. The stones at the bottom turn when no one looks.
- *Placement.* Bedrock Crystalline shield or Granite intrusion. A `river`. Biome Boreal forest, Tundra or Temperate mixed forest.
- *Variants.* The count: three kettles, or thirty. The width: a well, or a house. The filling: dry with round stones, black water, or ice that never melts. The offerings: coins, knives, or the first fish of the year.
- *Influence.* Resource: Gold (placer gold), which the river has dropped in the kettles for as long as it has run. Quest: the deepest kettle has never been emptied, and something was dropped in it on purpose.

### 5.2 Water and coast

**16. Great falls** · natural · weight 1 (rare) · note 19
- *Sight.* A large river goes over a ledge and falls into a cleft, and the spray stands over it like smoke. The ground shakes at the edge. A wood of its own grows in the rain of the spray.
- *Lore.* The name is nearly always some form of "the smoke" or "the thunder". The peoples above and below it have been strangers for all of history, since no boat passes. A spirit of the pool is owed the first catch of the year.
- *Placement.* A large `river` (80 and up) in a Hills county, in the hamlet where the river bed drops most by the height map. The fall is told, not cut: the height map is not changed. Any land biome.
- *Variants.* The form: one curtain, a horseshoe, or a stair of three drops. Around it, by the biome: a spray wood, or bare wet rock. At the full moon: a white bow in the spray, or none. The name: the smoke, or the thunder.
- *Influence.* Wealth: no boat passes, so every load is carried around the falls by the people of the nearest settlement. Quest: there is a ledge behind the curtain, and something on it.

**17. Ribbon fall** · natural · weight 3 (uncommon) · note 20
- *Sight.* A stream drops off a cliff so high that the water turns to mist before it lands. In wind the fall bends and sways. In a dry season it is only a dark streak on the rock.
- *Lore.* It is the veil or the hair of a woman who waits at the top. A wish made under it in the mist is heard. Such a fall is a river that lost its courage.
- *Placement.* Elevation Mountains or Hills. A `river` of small flow (below 8), where the height map is steepest. Any land biome but Hot desert and Cold desert.
- *Variants.* The form: one thread, a pair side by side, or a fall that lands on a ledge and falls again. In the dry season: a streak, or nothing. A bow in the mist: by day, or at the full moon. Who waits at the top: a bride, a mother, a widow.
- *Influence.* Resource: Herbs (gentian), which grows thick in the meadow that the mist waters. Quest: someone made a wish here that has come true in the wrong way.

**18. Sea stacks** · natural · weight 3 (uncommon) · note 21
- *Sight.* A row of rock pillars stands in the surf off a cliffed shore, each the height of a tower, with seabirds on every ledge. One is joined to the land by an arch.
- *Lore.* They are sisters, or drowned sailors, or the legs of a bridge that the sea took. Each has a name and a temper. When one falls, the villages on the cliff keep a day of mourning.
- *Placement.* A coastal hamlet of a Hills or Mountains county. Bedrock Carbonate platform, Flood basalt, Clastic basin or Volcanic arc.
- *Variants.* The count: three to nine. The rock, by the bedrock: white, black or red. The odd one: a stack joined by an arch, a leaning one, or the stump of one that fell in living memory. What they are: sisters, sailors, or the legs of a bridge.
- *Influence.* Resource: Wild food & game (edible seaweed and kelp), cut from the reef between the stacks at low water. Quest: something stands on top of the one stack that nobody has climbed.

**19. Echo cave** · natural · weight 1 (rare) · note 22
- *Sight.* The sea runs into a cave whose walls and roof are straight dark columns, like a hall built for a king. Each wave sounds in it like a struck drum, and the sound carries over the water.
- *Lore.* It is the hall of a sea lord, entered only by boat and only in calm. Singers come to try their voices against it. A boat that hears the cave from far out knows that weather is coming.
- *Placement.* Bedrock Flood basalt or Volcanic arc. A coastal hamlet of a Hills county.
- *Variants.* The columns: straight, or curved like ribs. The voice: a drum, an organ note, or a groan. The way in: by boat in calm, or on foot at the lowest tide. The depth: a ship's length, or further than anyone has rowed.
- *Influence.* Ability: Presence +1, in a county where everyone is taught to sing against the cave. Quest: the back of the cave has not been reached.

**20. Spouting shore** · natural · weight 3 (uncommon) · note 23
- *Sight.* On a low shelf of rock the sea shoots up through holes in the ground, with a roar, as high as a mast. Between the spouts the rock is cut into squares like a paved court.
- *Lore.* Whales are held under the shore and breathe there. Children dare each other to stand over a hole between waves. The paved court is taken for the floor of a hall of the Dawn.
- *Placement.* A coastal hamlet. Bedrock Flood basalt, Clastic basin or Carbonate platform. Elevation Lowland or Hills.
- *Variants.* The spouts: one great one, or a dozen small. The sound: a roar, or a whistle. The shelf: squared like paving, or smooth. What breathes below: whales, or a dragon that took to the sea.
- *Influence.* Resource: Salt (solar sea salt), raked from the pans of the shelf where the spray dries. Quest: the paved court has a slab that is not rock.

**21. Tide island** · natural · weight 3 (uncommon) · note 24
- *Sight.* A steep rock stands a few hundred strides off a flat shore. Twice a day the sea draws back and a path of wet sand leads out to it, and twice a day the path is gone. Quicksand lies on both sides of the path.
- *Lore.* Such a rock always draws hermits, shrines and people in flight. The tide keeps an account and takes one careless walker in each generation. What stands on top is older than the oldest tale of it.
- *Placement.* A coastal hamlet of a Flat land or Lowland county, better at a `harbour`. Any land biome but Ice & snow.
- *Variants.* What stands on top: a hermit's cell, a shrine, a ruined keep, or a single cairn. The path: sand, cobbles, or a row of old posts. How long it is open: an hour, or half a day. Who is on it now: a hermit, or someone in flight.
- *Influence.* Wealth: pilgrims wait for the tide in the nearest settlement and pay for the waiting. Quest: someone has taken refuge on the rock, and the tide is the only gate.

**22. River wave** · natural · weight 1 (rare) · note 25
- *Sight.* At the highest tides a single wave runs up the river from the sea, against the current, with a sound like a wind. Boats ride it or are broken by it. Behind it the river flows backwards for an hour.
- *Lore.* The wave is the sea coming to collect a debt from the river. River towns ring a bell when it is due. To ride it from the mouth to the bell is a feat that young boatmen are remembered for.
- *Placement.* The `mouth` of a large river (80 and up) in a Flat land county, at a `harbour`.
- *Variants.* The height: to the knee, or over the head. The form: one wave, or a train of seven. The season: the spring tides, or the autumn ones. The warning: a bell, a horn, or a fire on the bank.
- *Influence.* Ability: Agility +1, from a county of boatmen who ride it. Quest: the wave brought something up the river and left it on the bank.

**23. Maelstrom** · natural · weight 1 (rare) · note 26
- *Sight.* In the mouth of a bay the sea turns in a ring a bowshot wide, with a hole at its middle and a sound that is heard on land. It runs with the tide and sleeps at slack water.
- *Lore.* It is the mouth of the sea, and what goes in comes out on a shore no one has seen. Pilots who know its hours are paid like captains. The bold swim it for a dare.
- *Placement.* A coastal hamlet at a `harbour`: the ring turns in the mouth of the bay. Any land biome.
- *Variants.* The form: one ring, or three small ones in a row. Its hours: with every tide, or only at the spring tides. The sound: a roar, or a low hum. What it has given back: wreckage, a boat with nobody in it, or nothing ever.
- *Influence.* Wealth: no ship enters the bay without a pilot of the nearest settlement. Quest: something that went in has come out, far away.

**24. Blue hole** · natural · weight 1 (rare) · note 27
- *Sight.* In pale shallow water off the shore lies a perfect round of dark blue, where the bottom drops away out of sight. From a hill on land it looks like an eye.
- *Lore.* It is an eye, and it is unlucky to sail over the pupil. Divers who went deep tell of stone icicles down there, as in a cave. Pearl divers leave the first shell of the season at its edge.
- *Placement.* A coastal hamlet. Bedrock Carbonate platform. Biome Mangrove, Tropical rain forest, Tropical dry forest or Savanna.
- *Variants.* The width: a ship's length, or a bowshot. The rim: white sand, or a ring of coral. What divers tell of: stone icicles, bones, or a current that pulls down. The offering: the first shell of the season, or a coin from every boat.
- *Influence.* Resource: Gems & pearls (pearl oyster), from the beds around its rim. Quest: a diver came up from it with something that is not from the sea. Race: Bitterbloods.

**25. Sinkhole wells** · natural · weight 3 (uncommon) · note 28
- *Sight.* The land is flat, dry on top and without a stream. Here and there the ground opens in a round pit with sheer walls and clear water at the bottom, hung with roots. The pits are joined by flooded caves.
- *Lore.* The wells are doors to the land under the land, and offerings of every age lie on their floors. Each village owns one well and guards it as it would a child.
- *Placement.* Bedrock Carbonate platform. Elevation Flat land or Lowland. A hamlet without a `river`. Biome Tropical dry forest, Tropical rain forest, Savanna or Woodland & shrubland. The pits are far smaller than a lake of the map and are told only.
- *Variants.* The count: three pits, or a dozen. The water: green, blue or black. What hangs in them: roots, vines, or the nests of swallows. What lies on the floors: pots, jade, or bones.
- *Influence.* Wealth: in a land without streams, the settlement that owns the wells sells water to everyone who passes. Quest: the flooded caves join the pits, and one diver knows the way through.

**26. Glowing bay** · natural · weight 1 (rare) · note 30
- *Sight.* On dark nights the water of a sheltered bay lights wherever it is touched. An oar leaves a trail of fire, and fish are seen as streaks. By day it is an ordinary lagoon.
- *Lore.* The lights are the lamps of the drowned, kindly meant. Children are bathed in it once, at the dark of the moon. Fishing there by night is easy and held to be theft.
- *Placement.* Biome Mangrove; or a coastal hamlet at a `harbour` with the biome Tropical rain forest, Tropical dry forest or Savanna.
- *Variants.* The light: blue-green, or white. Its season: every dark night, or only after the rains. The rule: no fishing by night, or fishing by licence. The custom: a bath for every child, or for every bride.
- *Influence.* Ability: Beauty +1, which the county puts down to the bath. Quest: the lights have gone out, and the bay is dark for the first time in memory. Race: Shoalfolk.

**27. Pink pans** · natural · weight 3 (uncommon) · note 32
- *Sight.* Shallow pans of brine the colour of roses lie between white banks of salt, a hand deep and a bowshot across. In the heat of the year the colour is strongest. Salt is raked from them in heaps.
- *Lore.* A queen wept here, or bled. The salt is sold dearer than white salt and keeps meat twice as long. Wading birds come in their thousands and take the colour with them.
- *Placement.* Biome Hot desert, Thorn scrub or Savanna. Elevation Flat land. The pans are no lake of the map: they are brine a hand deep and are told only.
- *Variants.* The colour: rose, orange or blood red. The banks: white salt, or grey towers of lime where springs come up. The water: plain brine, or so caustic that a bird that falls in is found later whole and hard as stone. The tale: a queen who wept, or one who bled.
- *Influence.* Resource: Salt (lake and playa salt). Wealth: the rose salt is sold dearer than any other.

**28. Mirror flat** · natural · weight 1 (rare) · note 33
- *Sight.* A pan of white salt, flat as a table, fills the hamlet from edge to edge, cracked into six-sided plates. After rain a finger of water covers it and the sky is doubled: a rider seems to cross the clouds.
- *Lore.* A sea stood here and was drunk dry in the Old Realms, or it is the floor of the sky fallen down. Caravans cross it by the stars only.
- *Placement.* Biome Hot desert or Cold desert. Elevation Flat land. Bedrock Clastic basin.
- *Variants.* The crust: six-sided plates, or low ridges like a ploughed field. The mirror: after every rain, or once in some years. On hot still days: towers, walls and ships stand in the air over it, or nothing does. The tale: a sea drunk dry, or the fallen floor of the sky.
- *Influence.* Resource: Reagents (borax), scraped from the crust at its edge. Quest: the city that stands in the air over the flat is the picture of a real one. Race: Brinefolk.

**29. Floating meadows** · natural · weight 3 (uncommon) · note 35
- *Sight.* On a shallow lake lie islands of matted reed and peat that drift with the wind. Some carry huts, gardens and small deer. The ground gives underfoot like a bed.
- *Lore.* The islands are land that would not take a master. Families that live on them pay no rent and belong to no village. When two islands meet, there is a wedding or a feud.
- *Placement.* A `lake`, in a Flat land or Lowland county. Biome Temperate broadleaf forest, Temperate mixed forest, Temperate rain forest, Tropical rain forest, Tropical dry forest or Savanna.
- *Variants.* The islands: three, or thirty. What they are made of: reed, peat, or the roots of floating trees. What they carry: huts, gardens, small deer, or only birds. When two meet: a wedding, or a feud.
- *Influence.* Resource: Fish (lake fish), which shelter under the islands and are speared through holes in them. Quest: someone who is wanted lives on an island that is never in the same place.

**30. Boiling river** · natural · weight 1 (rare) · note 36
- *Sight.* For a stretch in deep forest a river runs hot enough to cook what falls in. Steam hangs over it at dawn. The stones of its bank burn the foot, and the trees lean away.
- *Lore.* The river is the breath of a serpent mother who heats the water she gives birth to. Healers draw from it and name the price in silence.
- *Placement.* Biome Tropical rain forest or Tropical dry forest. A `river`. Bedrock not Volcanic arc: the heat comes from below and not from a fire mountain.
- *Variants.* The hot stretch: a hundred strides, or an hour's walk. The stones: white with crust, or rust red. The steam: at dawn only, or all day. Who keeps it: a line of healers, or nobody dares.
- *Influence.* Resource: Herbs (fever bark), from the trees of its hot bank, which the healers strip. Quest: the river has gone cold. Race: Twofold.

**31. White terraces** · natural · weight 1 (rare) · note 37
- *Sight.* A hillside is covered in white stone basins, step under step, each full of warm blue water that spills into the next. From far off it looks like snow that does not melt.
- *Lore.* The water cures the skin, the joints and regret. Bath houses of the Old Realms stand ruined at the top. The white grows a finger in a lifetime and has buried a road.
- *Placement.* Bedrock Carbonate platform, in a county that borders a county on Volcanic arc. Elevation Hills. Any land biome but Ice & snow.
- *Variants.* The stone: white, cream, or stained with rust. The water: blue, milky or green. At the top: ruined bath houses, a spring house still in use, or nothing built. What the white has buried: a road, a wall, or a row of statues to the neck.
- *Influence.* Ability: Endurance +1, in a county that bathes its sick and its old here. Wealth: bathers come from far away and stay for weeks.

**32. Vanishing stream** · natural · weight 3 (uncommon) · note 38
- *Sight.* A stream runs into the mouth of a cave at the foot of a cliff and is gone. Lower down it comes out of the rock again, colder and clear, and joins the river. Things thrown in at one end come out at the other after some days.
- *Lore.* The stream goes to pay its respects below and comes back clean. A duck that went through is the hero of a local tale. Nobody has made the journey alive, and two have tried.
- *Placement.* Bedrock Carbonate platform. Elevation Hills or Lowland. A hamlet with a `river`: the stream is a side stream too small for the rivers of the map, so no river is broken.
- *Variants.* The way below: a bowshot, or a mile. The time a thing takes: one day, three or seven. How the water comes out: colder, or stained red after rain. The hero of the tale: a duck, a dog, or a hat.
- *Influence.* Ability: Attunement +1, in a county that reads rain in the far hills from what the stream brings out. Quest: something went in that has not come out.

**33. Bird cliffs** · natural · weight 3 (uncommon) · note 39
- *Sight.* A sea cliff is white with birds on every ledge, in the hundred thousands, and the air over it is a storm of wings. The noise and the smell reach a mile inland. Men go down it on ropes for eggs.
- *Lore.* The birds are the souls of sailors, and still they are eaten. Rights to a ledge pass from father to son and are fought over. The year the birds do not come is the year of a great change.
- *Placement.* A coastal hamlet of a Hills or Mountains county. Biome Tundra, Boreal forest, Temperate rain forest or Cold steppe.
- *Variants.* The birds: white with black wing tips, black with white bellies, or grey. Their season: spring to autumn, or all year. The rights: by family, by village, or by lot each year. The omen: a year they do not come, or a white one among the black.
- *Influence.* Resource: Wild food & game (waterfowl), the eggs and the young birds taken on ropes. Quest: the birds did not come this year.

**34. Drowned forest** · natural · weight 3 (uncommon) · note 40
- *Sight.* At the lowest tides, black stumps and fallen trunks stand out of the sand of a beach, a whole wood with its roots in place. The wood is soft as cheese and older than any town.
- *Lore.* A land lay here that the sea took in one night for the pride of its king. On still evenings bells are heard from further out. Those who know trees name the kind of each stump and say nothing more.
- *Placement.* A coastal hamlet of a Flat land or Lowland county. Bedrock Unconsolidated cover or Clastic basin. Biome Temperate mixed forest, Temperate broadleaf forest, Temperate grassland or Boreal forest.
- *Variants.* The trees: oak, pine or yew. When it shows: at every spring tide, or once in some years after a storm. What lies among the stumps: a track of planks, footprints in the peat, or a hearth. What is heard: bells, or a horn.
- *Influence.* Resource: Gems & pearls (amber), washed out of the old wood and gathered after storms. Quest: the land that the sea took had a name, and someone claims to be its heir. Race: Amberbloods.

**140. Fjord** · natural · weight 3 (uncommon) · note 29
- *Sight.* Where a river comes out of the mountains, the sea stands in the last of its valley: a narrow arm of dark, still water between walls many hundreds of metres high. Falls come down the sides, and the river enters at the head over a bar of gravel. A ship in it looks like a toy.
- *Lore.* The ice cut it, and the sea came in when the ice left. Others say a sea giant dragged his keel here and the river has followed the furrow since. The farm at its head can only be reached by water, and its people count as a folk of their own.
- *Placement.* A coastal hamlet of a Mountains county with a `mouth`, of a navigable river or larger. Any land biome. Told only: the map shows the river mouth, and the height map already gives the walls.
- *Variants.* The cold: snow on the tops and ice on the water in winter (Tundra, Boreal forest, Ice & snow), or green walls to the waterline. The water: black and clear, or milky green from the river. What stands at the head: a single farm, a boat shed of a people long gone, or nothing. The tale: the ice, or the keel of the giant.
- *Influence.* Wealth: ships shelter and take on water in it in any weather, and a settlement near it lives well off them. Quest: something was sunk in the deepest part on purpose, and the water is too deep and too cold for a diver.

### 5.3 Cave and underground

**35. Great cavern** · natural · weight 1 (rare) · note 41
- *Sight.* A cave mouth as high as a cliff opens into a hall where a town would fit, with stone columns as thick as towers. Further in, the roof has fallen and a wood grows in the light.
- *Lore.* It is the hall of the mountain's own king, and guests are warned to take nothing. Miners measure it and grow quiet. Every people of the kingdom has hidden in it at some time.
- *Placement.* Bedrock Carbonate platform. Elevation Hills or Mountains. Biome a forest.
- *Variants.* The hall: one, or three in a row. Deeper in: a fallen roof with a wood in the light, or a black pool with no far shore. Its dwellers: bats in a cloud at dusk, or swifts. Who hid there last: a village in a war, a court in a plague, or a band of outlaws.
- *Influence.* Resource: Reagents (cave saltpetre), dug from the floor under the roosts. Quest: every people that hid here left something behind, and one of them wants it back. Race: Dwarves.

**36. Crystal cave** · natural · weight 1 (rare) · note 42
- *Sight.* A chamber deep in the rock is crossed by clear crystals as long as tree trunks, leaning in every direction. The air is hot and wet enough to kill in an hour. Lamp light goes through the beams like water.
- *Lore.* Miners who broke into one sealed it again and told no one for a generation. The crystals are the bones of light. A splinter is paid for with its weight in gold, and the buyer is often cheated.
- *Placement.* Bedrock Granite intrusion, Volcanic arc or Carbonate platform. Elevation Hills or Mountains. Any land biome.
- *Variants.* The crystals: clear, milky or violet. Their size: the length of an arm, or of a tree trunk. The air: hot and wet, or cold and dry. The way in: an old mine gallery, or a crack that a child fits through.
- *Influence.* Resource: Crystal (rock crystal). Wealth: one splinter pays a household for a year, and the nearest settlement guards the way in. Race: Dwarves.

**37. Starlit cave** · natural · weight 1 (rare) · note 43
- *Sight.* A stream runs through a cave whose roof is covered in thousands of small lights, like a night sky seen from a boat. Threads of silk hang under each light. A sound puts them out for a moment.
- *Lore.* It is the sky of the people who live below. Visitors go in by boat and in silence. A light that falls on a traveller's sleeve is a blessing for one year.
- *Placement.* Bedrock Carbonate platform. Biome Temperate rain forest, Temperate broadleaf forest or Tropical rain forest. Better with a `river`.
- *Variants.* The lights: blue-green, white or gold. The way in: by boat, or on foot along a ledge. What a sound does: the lights go out for a moment, or they pulse. The belief: a fallen light is a blessing, or a soul that chose the visitor.
- *Influence.* Wealth: the boatmen of the nearest settlement take visitors in, a few at a time and for a good price. Quest: the lights are going out, from the back of the cave forward. Race: Lanternkin.

**38. Ice cave** · natural · weight 3 (uncommon) · note 44
- *Sight.* A cave in a warm-summer hillside holds ice all year: a frozen fall, columns of blue ice and a floor like glass. A cold wind blows out of its mouth in summer.
- *Lore.* Winter sleeps here from spring to autumn. Villages cut ice in it for their lords and their sick. Something is said to lie in the floor, too deep to make out.
- *Placement.* Bedrock Carbonate platform, Flood basalt or Volcanic arc. Elevation Hills or Mountains. Biome Temperate mixed forest, Temperate broadleaf forest, Temperate grassland, Woodland & shrubland or Boreal forest.
- *Variants.* The ice: a frozen fall, a forest of columns, or one clear floor. The wind from the mouth: steady, or in gusts like breath. Who has the ice: the lord, the sick, or whoever pays. In the floor: a shape like a person, a beast, or a boat.
- *Influence.* Wealth: ice is cut here all summer and sold as far as a cart can carry it. Quest: the shape in the floor is nearer the surface every year.

**39. Sea cave stream** · natural · weight 1 (rare) · note 45
- *Sight.* A stream comes out of a cave straight onto the beach, and a boat can be rowed in from the sea under a roof hung with stone. The tide is felt far inside. Bats leave at dusk in a stream that takes an hour to pass.
- *Lore.* It is the road that the dead of the coast take inland, against the stream. The nests of the swifts on its roof are sold for soup at a high price. Somewhere inside is a hall that no lamp has lit to the end.
- *Placement.* Bedrock Carbonate platform. A coastal hamlet. Biome Tropical rain forest, Tropical dry forest or Mangrove. The stream is too small for the rivers of the map.
- *Variants.* How far a boat goes: an hour, or half a day. What lives on the roof: bats, swifts, or both in shifts. The stone: white icicles, or curtains stained red. The hall inside: unlit, or lit once by someone who did not come out.
- *Influence.* Wealth: the nests are gathered on bamboo poles and sold dear. Quest: the hall at the end has not been seen to its far wall. Race: Bitterbloods.

**40. Lava tunnel** · natural · weight 3 (uncommon) · note 46
- *Sight.* A round tunnel as wide as a street runs under a field of black rock, with a floor like frozen rope. Here and there the roof has fallen and ferns grow in the hole.
- *Lore.* A fire worm made it on its way to the sea. Outlaws and whole villages have lived in such tunnels in bad years. Miners think little of a tunnel that nobody dug.
- *Placement.* Bedrock Flood basalt or Volcanic arc, or a hamlet of the biome Volcano. Any elevation but Ocean. Any land biome.
- *Variants.* The floor: ropes of rock, or smooth as a road. The skylights: none, or a row with ferns in each. The far end: blocked by a fall, open to the sea, or closed by ice that never melts. Who lived in it: outlaws, or a village in a bad year.
- *Influence.* Resource: Stone (pumice and pozzolana), from the light rock of its roof. Quest: the last people who lived in it walled up a side passage.

**41. Sky pit** · natural · weight 1 (rare) · note 47
- *Sight.* The forest floor ends at a round hole half a mile across, with walls that drop sheer for hundreds of metres. At the bottom grows another wood, with its own mist and its own birds. A stream is heard down there and not seen.
- *Lore.* The pit is where a star went in, or where a mountain was pulled out by the root. Hunters lower themselves for game that has never seen a person. Clouds form in it and rise out as a sign of rain.
- *Placement.* Bedrock Carbonate platform. Elevation Hills. Biome Tropical rain forest, Tropical dry forest or Temperate rain forest. The pit is told, not cut: the height map is not changed.
- *Variants.* The bottom: a wood, a round pool, or bare scree. The way down: by rope only, or through a cave from the side. What rises from it: clouds before rain, or birds in thousands at dawn. The tale: a star went in, or a mountain came out.
- *Influence.* Resource: Wild food & game (deer), tame to the hunter because it has never seen one. Quest: someone went down and did not come up, and the rope was cut from below. Race: Boughwalkers.

**42. Breathing cave** · natural · weight 3 (uncommon) · note 48
- *Sight.* A small cave mouth blows a strong wind out for hours and then draws it in, with a low note like a horn. Grass at the mouth lies flat one way in the morning and the other at night.
- *Lore.* Something very large is asleep. Shepherds read the weather from the breath, and they are right. An offering of cloth is tied where the wind can take it.
- *Placement.* Bedrock Carbonate platform. Elevation Hills or Mountains. Any land biome.
- *Variants.* The note: a low horn, a whistle, or a sigh. The breath: out by day and in by night, or turning before every storm. Its feel: cold, or warm and damp. The offering: cloth, hair, or a written wish.
- *Influence.* Ability: Attunement +1, in a county where every shepherd reads the weather from the breath. Quest: the cave has stopped breathing.

**43. Salt halls** · natural · weight 1 (rare) · note 49
- *Sight.* Under a low hill lie chambers of clear and banded salt, with walls that glitter in lamp light. A still pool of brine lies on the floor, so heavy that a person cannot sink.
- *Lore.* Salt is the one treasure a mountain gives without a fight. Carvers have cut shrines and figures in the walls for a thousand years. A promise made over salt in the halls binds two houses.
- *Placement.* Bedrock Clastic basin. Elevation Lowland or Hills. Any land biome.
- *Variants.* The salt: clear, rose or banded grey. The floor: a pool of brine, or dry and swept. The carving: shrines, a row of figures, or a whole chapel with its lamps. The custom: promises between houses, or the naming of children.
- *Influence.* Resource: Salt (rock salt). Quest: one carved figure in the halls is of nobody the carvers can name, and it is newer than the rest.

### 5.4 Forest and living

**44. Giant grove** · natural · weight 1 (rare) · note 50
- *Sight.* A stand of trees so large that twenty people cannot ring one trunk. The crowns close a hundred metres up, and the floor below is dim, soft and silent. Some trunks are black from old fires and alive all the same.
- *Lore.* The grove was old when the Old Realms were young, and their loggers turned back at its edge. A count of its trees is kept, and each has a name. The largest are held to be the oldest dead of the land, standing.
- *Placement.* Biome Temperate rain forest or Temperate mixed forest. Elevation Hills or Lowland. Low Prosperity: land that people have left alone.
- *Variants.* The trees: red-barked conifers, grey cedars, or pale broadleaf giants. The marks of fire: black hollows one can stand in, or none. The fallen one: a trunk that serves as a road, or as a hall. Who keeps the count: a family, a temple, or nobody now.
- *Influence.* Ability: Attunement +1, in a county that grows up under it and will not cut it. Quest: one tree of the count is gone, and there is no stump. Race: Elves.

**45. Elder tree** · natural · weight 3 (uncommon) · note 51
- *Sight.* One tree stands apart, of vast girth and hollow at the foot, with limbs propped on their own elbows. A dozen people can stand inside it. Strips of cloth and small gifts hang from it.
- *Lore.* It is the oldest living thing in the kingdom, and councils have met under it since before there was a kingdom. Judgements given under it may not be appealed. To cut a twig brings seven bad years.
- *Placement.* Biome a forest, or Savanna or Temperate grassland, where it stands alone. Any elevation but Ocean.
- *Variants.* The kind, by the biome: an oak, a yew, a fig, a cedar, a baobab. The hollow: a room for a dozen, or a door one must stoop through. What hangs on it: strips of cloth, nails, or coins pressed into the bark. What is held under it: councils, courts, or weddings.
- *Influence.* Ability: Presence +1, in a county that settles its affairs by speaking under the tree. Quest: a judgement given under it long ago is being called in.

**46. One-tree wood** · natural · weight 1 (rare) · note 52
- *Sight.* A wood of pale-barked trees turns gold on the same day in autumn and drops its leaves on the same night. Every trunk rises from one root: the whole wood is a single tree.
- *Lore.* A grief that strikes one trunk is felt by all, so no one cuts here. It is older than the ice. Lovers who quarrel in it are reconciled by morning.
- *Placement.* Biome Boreal forest, Temperate mixed forest or Cold steppe. Elevation Hills or Mountains.
- *Variants.* The bark: white, silver or pale green. What it does as one: turns gold in a day, leafs in a day, or shivers with no wind. Its size: a hundred trunks, or ten thousand. What it mends: quarrels of lovers, or feuds of houses.
- *Influence.* Ability: Insight +1, which the county holds it learned from a wood that feels as one. Quest: one trunk is dying, and the rest are following. Race: Amberbloods.

**47. Crooked wood** · natural · weight 3 (uncommon) · note 53
- *Sight.* Several hundred trees grow in rows, and every one bends sharply at the foot before it rises straight. The wood around them is ordinary.
- *Lore.* Nobody knows who bent them or what for. The tales say shipwrights of a lost fleet, or a wind that blew for one year only. Children are told the trees bowed to someone who passed.
- *Placement.* Biome Temperate mixed forest, Boreal forest or Temperate broadleaf forest. Elevation Flat land or Lowland.
- *Variants.* The trees, by the biome: pines, or oaks. The bend: all to the north, or all towards one spot in the middle. The count: a hundred, or four hundred. Who bent them: shipwrights, a wind, or a guest they bowed to.
- *Influence.* Resource: Timber (Scots pine), grown ready bent for the ribs of ships and the runners of sledges. Quest: the trees all bend towards one spot, and nobody has dug there. Race: Stillfaces.

**48. Bloodsap trees** · natural · weight 1 (rare) · note 54
- *Sight.* On a stony height in mist stand trees like opened umbrellas, with crowns as dense as a roof. A cut in the bark bleeds a dark red resin that dries hard.
- *Lore.* Two beasts fought to the death here in the Dawn, and the trees grew where the blood fell. The resin is sold as a dye, a varnish and a cure. Each tree is tapped once in a year.
- *Placement.* Biome Woodland & shrubland or Thorn scrub. Bedrock Carbonate platform. Elevation Hills.
- *Variants.* The resin: dark red, black or amber. The crowns: umbrellas, or mushrooms on a thick stem. Whose they are: one tree to one family, or common to the village. The beasts of the tale: a dragon and an elephant, or two brothers in beast shape.
- *Influence.* Resource: Dyes (red dyewoods), the nearest variant to the red resin. Wealth: the resin is carried far and paid for in silver. Race: Swiftborn.

**49. Butterfly grove** · natural · weight 1 (rare) · note 55
- *Sight.* For one season the trees of a mountain wood are hung so thick with butterflies that the boughs bend. When the sun reaches them they rise together with a sound like rain.
- *Lore.* They are the dead of the year come back for a visit, and they arrive on the right day. Nobody speaks loudly in the grove. The year they came late is still dated from.
- *Placement.* A tropical highland, as the resource rules know it: warm at sea level and temperate after the cooling by height. Elevation Mountains or Hills. Biome a forest.
- *Variants.* The butterflies: orange, blue or white. The trees: firs, or oaks. Their day: the same day every year, or the first frost. What they are: the dead of the year, or letters from them.
- *Influence.* Wealth: the feast of their arrival fills the nearest settlement for a week. Quest: this year they came to the wrong grove.

**50. Firefly wood** · natural · weight 3 (uncommon) · note 56
- *Sight.* For two weeks in early summer the fireflies of one river wood flash all together and go dark all together. The light runs through the trees in waves, and the river shows it twice.
- *Lore.* The wood is breathing. Villages near it hold their betrothals in those two weeks. Whoever counts the beats between the flashes is told his remaining years, so few count.
- *Placement.* Biome Temperate broadleaf forest, Temperate mixed forest or Tropical rain forest. A `river`. Elevation Lowland or Hills.
- *Variants.* The light: green, yellow or blue. The beat: slow as breathing, or quick as a pulse. The weeks: early summer, or the end of the rains. The custom: betrothals, or the naming of the year's children.
- *Influence.* Wealth: the betrothals of half the county are held in the nearest settlement in those two weeks. Quest: someone counted the beats and was told a number. Race: Lanternkin.

**51. Great crossing** · natural · weight 1 (rare) · note 57
- *Sight.* Once a year a herd beyond counting comes down to one ford and crosses, a week long from first to last. Dust stands over it, and the river is brown with beasts. Hunters of every kind keep the account.
- *Lore.* The herd is older than the kingdoms and has right of way over all of them. Herders move their cattle aside and call the week a feast. A white beast in the herd is seen once in a reign.
- *Placement.* Biome Savanna or Temperate grassland. A `river`. Elevation Flat land or Lowland. The wonder is the ford, not the road of the herd.
- *Variants.* The beasts, by the biome: antelope in Savanna, wild cattle in Temperate grassland. The ford: wide and shallow, or a steep bank where many fall. What waits there: great cats, river beasts, or only people. The omen: a white beast, or a year the herd turns back.
- *Influence.* Resource: Wild food & game (antelope and gazelle in Savanna, bison and wild cattle in Temperate grassland). Quest: the white beast has been seen, and several people want it for different reasons. Race: Catfolk.

**52. Flowering desert** · natural · weight 1 (rare) · note 58
- *Sight.* Most years this basin is bare gravel. After the right rain it is covered for three weeks in flowers from edge to edge, and the air smells of honey. Then it is gravel again.
- *Lore.* The desert remembers that it was a garden before the sorcerer-kings were displeased with it. News of a bloom travels faster than news of a war. Beekeepers cross two kingdoms to be there.
- *Placement.* Biome Hot desert or Cold desert. Elevation Flat land or Lowland. One basin: it does not pass the hamlet.
- *Variants.* The colours: purple, yellow and white, or one colour only. How often: every third year, or once in a reign. The smell: honey, or bitter almond. Who comes: beekeepers, perfumers, or painters.
- *Influence.* Resource: Stimulants & sugar (honey and beeswax), from the hives that are carried in for the bloom. Quest: the basin has bloomed out of season, in one colour it never had.

**53. Grass rings** · natural · weight 3 (uncommon) · note 59
- *Sight.* The dry grassland is dotted to the horizon with bare round patches, each a few strides wide and ringed by taller grass. They are evenly spaced, like a pattern on cloth.
- *Lore.* They are the footprints of spirits who dance at night, or the breath holes of a dragon under the plain. Herders will not sleep inside one. The learned argue about termites.
- *Placement.* Biome Thorn scrub, Savanna or Temperate grassland. Elevation Flat land.
- *Variants.* The patches: red earth, white sand, or grey crust. Their width: three strides, or thirty. The spacing: even as a weave, or in lines. The tale: dancers, a dragon's breath, or the hoof prints of a sky herd.
- *Influence.* Resource: Herbs (devil's claw), which grows in the tall ring and nowhere else on the plain. Quest: a new ring has opened in the middle of a village. Race: Noonfolk.

**54. Mangrove tunnels** · natural · weight 3 (uncommon) · note 60
- *Sight.* Channels of still water wind under an arched roof of roots and branches, wide enough for one boat. Crabs climb the roots, and the tide turns the current twice a day. It is easy to be lost in an hour.
- *Lore.* Those who live there know every turn and move the markers. Each channel ends at a place that is on no map. The tunnels were grown and not found.
- *Placement.* Biome Mangrove.
- *Variants.* The water: brown, black or clear. The markers: rags, carved posts, or none that a stranger can read. Where a channel ends: a pool, a shrine on stilts, or a wreck. What lives in the roof: crabs, monkeys, or fireflies.
- *Influence.* Resource: Fish (crabs, lobsters and shrimp), trapped among the roots. Quest: one channel leads to a place that is on no map, and the markers to it have been moved. Race: Shoalfolk.

**55. Bottle-tree stand** · natural · weight 3 (uncommon) · note 61
- *Sight.* A dozen trees with trunks like great jars stand along a track on open land, bare of leaves for most of the year, with branches like roots in the air. Each holds water in its trunk.
- *Lore.* The trees were planted upside down by a god in a temper. They were left standing when the land around them was cleared, since no axe is paid for wood like sponge. Travellers tap them in the dry season and leave a coin in the bark.
- *Placement.* Biome Savanna, Tropical dry forest or Thorn scrub. Elevation Flat land or Lowland.
- *Variants.* The count: five, or twenty. The trunks: grey, or red. The hollow one: a cistern, a lock-up, a shrine, or a grave. The custom: a coin in the bark, or a knot in a strip of bast.
- *Influence.* Resource: Orchard (baobab), for the fruit, the leaves and the water. Quest: the hollow tree holds something that was locked in and forgotten. Race: Catfolk.

**56. Termite city** · natural · weight 3 (uncommon) · note 62
- *Sight.* Thousands of earth towers taller than a rider stand over the plain, like the stones of a graveyard. All are turned edge-on to the noon sun.
- *Lore.* It is a city, with a queen, and travellers ask leave to camp. The earth of a tower makes the best floors and ovens. The builders are held to have the right idea about the sun.
- *Placement.* Biome Savanna, Thorn scrub or Tropical dry forest. Elevation Flat land.
- *Variants.* The towers: red, grey or white. Their form: thin blades edge-on to the noon sun, or domes with chimneys. Their height: to the chest, or over a rider. The custom: asking leave to camp, or a yearly gift of grain.
- *Influence.* Resource: Clay (rammed earth and cob), the earth of old towers, which sets like stone. Quest: the towers of one quarter are empty, and something else has moved in.

### 5.5 Desert and steppe

**57. Singing dunes** · natural · weight 1 (rare) · note 63
- *Sight.* A field of high dunes hums when the wind is right, and booms like a drum when sand slides down a face. The note is felt in the chest. It can last a quarter of an hour.
- *Lore.* An army is buried under the dunes and still beats its drums. The hour of a coming storm is told from the pitch. To make the dune sing by sliding down it is a rite for the young.
- *Placement.* Biome Hot desert or Cold desert. Elevation Flat land or Lowland. Bedrock Clastic basin or Unconsolidated cover.
- *Variants.* The voice: a hum, a boom, or a note like a horn. The form: a row of ridges, or one dune with three sharp arms that never moves and that caravans steer by. At its foot: a spring pool with reeds, or nothing. Who is buried: an army, or a city with its bells.
- *Influence.* Ability: Attunement +1, in a county that tells the weather from the pitch of the sand. Quest: the dunes have begun to sing at night, with no wind. Race: Duskreaders.

**58. White dunes** · natural · weight 1 (rare) · note 65
- *Sight.* Dunes as white as snow and cool to the hand roll across a basin between dark hills. Under the moon they glow. Animals that live there have turned white too.
- *Lore.* It is snow that fell once in the Ashen Years and stayed out of spite. A pale lizard from the dunes is kept as a charm against fever. Plasterers send carts for the sand.
- *Placement.* Bedrock Clastic basin. Biome Hot desert, Cold desert or Thorn scrub. Elevation Flat land or Lowland.
- *Variants.* The sand: snow white, or faintly rose. The white animals: a lizard, a mouse, or a moth. Between the dunes: hard flats, or pools after rain. The tale: snow of the Ashen Years, or the ground bones of a giant.
- *Influence.* Resource: Stone (gypsum and alabaster), carted away for plaster. Quest: a buyer wants the white lizard alive, and pays too much for a charm.

**59. Stone roses** · natural · weight 3 (uncommon) · note 66
- *Sight.* On the floor of a dry basin lie clusters of sand-coloured crystal in the shape of roses. The smallest is the size of a coin and the largest the size of a wheel.
- *Lore.* They grow where a traveller died of thirst, one rose for each. They are carried as tokens between lovers who will be long apart. A rose that is watered crumbles in a week.
- *Placement.* Biome Hot desert or Cold desert. Bedrock Clastic basin. Elevation Flat land or Lowland.
- *Variants.* The colour: sand, rust red or white. The size: a coin, or a wheel. Where they lie: on the surface, or a spade deep. What they mark: the dead of thirst, or the tears of a bride who waited.
- *Influence.* Wealth: the roses are gathered and sold along every road as tokens. Quest: a rose the size of a wheel was carried off, and the one who has it wants to be rid of it.

**60. Walking stones** · natural · weight 1 (rare) · note 67
- *Sight.* On a dry bed of cracked clay lie heavy stones, each at the end of a long straight furrow that it has ploughed. Some tracks turn a corner. Nobody has seen a stone move.
- *Lore.* The stones walk at night to a meeting. Pilgrims set a stone of their own and come back after a year to see how far it has gone. To carry one away is to be followed.
- *Placement.* Biome Cold desert or Hot desert. Elevation Flat land.
- *Variants.* The stones: the size of a loaf, or of a sheep. The tracks: straight, with one corner, or in pairs side by side. Where they head: all one way, or towards one spot. The custom: a pilgrim's stone, or a wager on the fastest.
- *Influence.* Wealth: pilgrims come to set a stone and come back a year later, and both times they lodge in the nearest settlement. Quest: someone carried a stone away and is being followed.

**61. Tar pits** · natural · weight 3 (uncommon) · note 68
- *Sight.* Black pools lie in the grass with a skin of dust and leaves, and bubbles rise through them slowly. Bones stand out of the tar: horns, tusks and the skulls of great cats.
- *Lore.* The pit is patient and takes one beast, then the beast that comes to eat it. Shipwrights and roofers dig the tar. The largest bones are held to be dragons, and some are sold as such.
- *Placement.* Bedrock Clastic basin. Elevation Flat land or Lowland. Any land biome but Ice & snow.
- *Variants.* The pools: one large, or a dozen small. The bones: horns, tusks, the skulls of great cats, or a bird with a wing longer than a boat. The skin: dust and leaves, or water that looks fit to drink. Who digs: shipwrights, roofers, or torch makers.
- *Influence.* Resource: Fuel (oil and naphtha seeps). Quest: a skull from the pit was sold as a dragon's, and the buyer wants the rest of the beast.

**62. Wind ships** · natural · weight 3 (uncommon) · note 69
- *Sight.* Long ridges of pale rock, all pointing the same way, stand on the desert floor like the hulls of a fleet turned keel up. The wind has cut them and still blows down the lanes between.
- *Lore.* A fleet sailed here when this was sea and was caught by the drying. At night the wind in the lanes sounds like speech. Guides will not camp between two hulls.
- *Placement.* Biome Hot desert or Cold desert. Elevation Flat land. Bedrock Clastic basin or Unconsolidated cover.
- *Variants.* The hulls: a dozen, or a hundred. The rock: pale, yellow or red. What the wind says: speech, singing, or orders called from ship to ship. The fleet: of traders, or of a king who sailed against the sun.
- *Influence.* Resource: Salt (lake and playa salt), from the old sea bed that lies bare in the lanes. Quest: one hull is not rock.

**63. Sky crater** · natural · weight 1 (rare) · note 70
- *Sight.* A round bowl half a mile wide and deep as a tower lies in flat ground, with a raised rim of broken rock. Its floor is level. Lumps of heavy iron lie in the land around it.
- *Lore.* A star fell here, and smiths have worked its iron ever since. Blades of it never rust. The star was sent and not dropped.
- *Placement.* Biome Hot desert, Cold desert, Thorn scrub, Cold steppe or Tundra: dry or cold land keeps the shape. Elevation Flat land or Lowland. The bowl is told, not cut: the height map is not changed.
- *Variants.* The floor: dry and level, a round pool, or a grove where nothing else grows for miles. The rim: sharp, or worn to a low ring. The iron: lumps in the fields, or one mass that no team can move. The tale: a star that fell, or a star that was sent.
- *Influence.* Resource: Iron ore, as sky iron that needs no smelting; where the Supernatural power is above zero, Arcane materials (star metal). Quest: the largest piece of the star was never found.

**64. Glass field** · natural · weight 1 (rare) · note 71
- *Sight.* The gravel of a plain is mixed with drops, rods and buttons of glass, smooth as if poured. They ring when struck together.
- *Lore.* They are the tears of the sky from the night the star fell. Jewellers of the Old Realms set them in gold. A drop worn at the throat turns a lie back on the liar.
- *Placement.* Biome Hot desert, Cold desert, Thorn scrub, Cold steppe, Savanna or Temperate grassland. Elevation Flat land or Lowland.
- *Variants.* The glass: black, bottle green or yellow. The shapes: drops, rods, or buttons with a rim. How it lies: thin over the whole plain, or thick in one streak. What it does when worn: turns a lie back, or keeps off lightning.
- *Influence.* Wealth: the pieces are gathered after every rain and sold to jewellers. Quest: a drop with something inside it has turned up.

**65. Salt glacier** · natural · weight 1 (rare) · note 72
- *Sight.* A tongue of grey and white salt comes out of a mountain side and runs down the valley like ice, banded and cracked. It moves a hand's breadth after each rain.
- *Lore.* The mountain is being emptied by something that pushes from below. Salt cutters work the foot and leave the head alone. It speeds up before an earthquake.
- *Placement.* Bedrock Clastic basin, in a county that borders a county on Fold belt. Elevation Hills or Mountains. Biome Hot desert or Cold desert.
- *Variants.* The bands: grey and white, or rose and rust. Its length: a bowshot, or a mile. When it moves: after rain, or before the ground shakes. Why the head is left alone: a rule of the cutters, or a thing seen there.
- *Influence.* Resource: Salt (rock salt), cut at the foot. Quest: the glacier has pushed something out at its head. Race: Brinefolk.

**66. Fog shore** · natural · weight 1 (rare) · note 73
- *Sight.* High dunes run straight into a cold sea. Every morning fog rolls in over them and is gone by noon, and beetles stand on the crests to drink from it. Wrecks lie half buried on the beach.
- *Lore.* It never rains, and yet things live. Sailors call the shore the gate of bones. A desert that touches the sea is a desert that has been insulted.
- *Placement.* A coastal hamlet. Biome Hot desert or Cold desert. Elevation Flat land or Lowland.
- *Variants.* The dunes: red, or yellow. The wrecks: ribs of ships, or the bones of whales. What drinks the fog: beetles, or grey plants that are older than the kingdom. The fog: every morning, or in one season.
- *Influence.* Resource: Fish (sardine and anchovy), which the cold sea off this shore holds in shoals. Quest: one wreck on the beach was not there last year, and it is very old.

### 5.6 Ice and cold

**67. Glacier snout** · natural · weight 3 (uncommon) · note 74
- *Sight.* A river of ice comes down between mountains and ends here in a wall, split by blue cracks, from which towers of ice fall with a sound like thunder. It groans at night.
- *Lore.* It is a slow beast, and it is counted as alive. Its cracks are read as others read tracks. What it took a hundred years ago it gives back at its foot, and people come to look for their dead.
- *Placement.* Elevation Mountains. Biome Ice & snow or Tundra. The wonder is the end of the ice in one valley, not the ice above it.
- *Variants.* Where it ends: on a plain of grey gravel, or in the sea, in a coastal hamlet. The ice: clean blue, or striped with dirt. Its voice: groans at night, or cracks like a whip. What it gives back: the dead, their goods, or trees from a wood nobody knew.
- *Influence.* Resource: Crystal (rock crystal), from the clefts that the ice lays bare as it draws back. Quest: the ice has given back someone who should not have been in it.

**68. Iceberg bay** · natural · weight 3 (uncommon) · note 75
- *Sight.* A bay is packed with icebergs, white, blue and striped with dirt, that have grounded and cannot leave. They roll over without warning. Seals lie on the low ones.
- *Lore.* It is a graveyard of ice, and each berg has come to die where its kin did. Hunters call from berg to berg and never raise their voice. A black berg is a bad year.
- *Placement.* A coastal hamlet at a `harbour`. Biome Ice & snow or Tundra.
- *Variants.* The bergs: white, blue, or striped with dirt. What lies on them: seals, walrus, or white bears. The omen: a black berg, or a berg with something frozen in it. The rule of the hunters: no raised voice, or no iron on the ice.
- *Influence.* Resource: Furs & ivory (seals), hunted from berg to berg. Quest: a berg has grounded with a ship frozen in it. Race: Hoarkin.

**69. Ice hills** · natural · weight 3 (uncommon) · note 76
- *Sight.* Round hills stand alone on a flat frozen plain, some as high as a tower, each with a cracked top. One has fallen in and holds a round pool.
- *Lore.* Each hill is a sleeper who turned over. Herders bury their dead in the lee of one. A hill that cracks open lets its sleeper out.
- *Placement.* Biome Tundra. Elevation Flat land or Lowland.
- *Variants.* The count: three, or twenty. The height: a house, or a tower. The one that fell in: a round pool, or a pit of clear ice. What is in the lee: graves, a hunters' camp, or a ring of antlers.
- *Influence.* Resource: Wild food & game (caribou), since the hills are the only heights from which the herds are seen in time. Quest: a hill has cracked open, and what was under it is gone. Race: Hearthbloods.

**70. Ringed ground** · natural · weight 3 (uncommon) · note 77
- *Sight.* The ground is laid out in rings and many-sided cells of stones, each a few strides wide, with fine earth in the middle. The pattern runs as far as one can see.
- *Lore.* It is the plan of a city that the first people marked out and did not build. Herders step from ring to ring and not on the lines. The ground sorts itself, as a careful person does.
- *Placement.* Biome Tundra or Ice & snow. Elevation Flat land or Lowland.
- *Variants.* The pattern: rings, many-sided cells, or stripes down a slope. The width: a stride, or ten. The stones: fist-sized, or boulders. The tale: the plan of a city, or a net that was cast over the land.
- *Influence.* Resource: Stone (field stone and boulders), sorted by the frost and ready to be carried off. Quest: in one place the rings are laid by hands, and they spell something.

**71. Thaw pit** · natural · weight 1 (rare) · note 78
- *Sight.* A raw gash has opened in the forest, with walls of frozen mud and ice that fall in each summer. Tusks, horns and whole trunks of trees stick out of the wall. It booms when a piece goes.
- *Lore.* It is a mouth, and it is growing. Ivory diggers work the bottom between falls. The ground is giving back what the Dawn lent it.
- *Placement.* Biome Boreal forest or Tundra. Elevation Lowland or Hills.
- *Variants.* The length: a bowshot, or a mile. What sticks out: tusks, horns, or the trunks of a wood that does not grow here. Its voice: a boom, or a long hiss. How fast it grows: a stride a year, or a house a year.
- *Influence.* Resource: Furs & ivory, as old tusks dug from the wall; no variant of the list is old ivory. Quest: the wall has shown something that is not a beast.

**72. Frozen falls** · natural · weight 3 (uncommon) · note 79
- *Sight.* A waterfall stands still for most of the year, as a wall of blue-white pillars, and one can walk behind it. In the thaw it breaks in a day with a noise heard down the valley.
- *Lore.* The fall is a hall with doors that open once a year. Something left behind it in autumn is safe till spring. Bets are laid on the day it breaks.
- *Placement.* A `river` in a Hills or Mountains county. Biome Boreal forest, Tundra or Ice & snow.
- *Variants.* How long it stands: five months, or eight. The ice: blue-white, or green. Behind it: a dry hall, or a cave that goes on. The custom: bets on the day it breaks, or a fair on the ice below.
- *Influence.* Wealth: the nearest settlement stores its goods behind the ice all winter, safe from thieves and from rot, and holds the fair of the breaking. Quest: something was left behind the fall in autumn, and the fall has not broken this year.

**73. Blue ice field** · natural · weight 1 (rare) · note 80
- *Sight.* A plain of bare ice, swept clean of snow by the wind, is as blue and clear as glass and rippled like water. Dark stones lie on it that fell from the sky and were carried here.
- *Lore.* One can look down into it and see things. Sky stones are gathered on it as nowhere else. It is crossed only in pairs.
- *Placement.* Biome Ice & snow. Elevation Flat land or Lowland, in a county that borders a Mountains county.
- *Variants.* The surface: rippled, or smooth as a floor. What lies on it: dark sky stones, or nothing at all. What is seen below: fish, a boat, or a figure. The rule: cross in pairs, or never look down.
- *Influence.* Ability: Insight +1, in a county that crosses it and has learned to look hard at what it sees. Quest: a figure in the ice is in a different place each winter. Race: Hoarkin.

**74. Warm valley** · natural · weight 1 (rare) · note 81
- *Sight.* In the middle of ice and bare rock lies a valley that is green: hot springs keep the ground open, moss and small trees grow, and steam stands over it in the cold. Birds winter there.
- *Lore.* It is a piece of summer that was left behind for safe keeping. Feuds are set aside inside it. Exiles of the Old Realms lived out their lives there.
- *Placement.* Biome Ice & snow or Tundra. Elevation Mountains or Hills. Bedrock Volcanic arc.
- *Variants.* The green: moss and birch, or grass and willow. The water: pools one can bathe in, or a warm stream. Who winters there: birds, deer, or people who should not be found. What the exiles left: walls, graves, or a garden gone wild.
- *Influence.* Ability: Endurance +1, in a county that winters its weak in the warm. Resource: Herbs (angelica), which grows here far north of its land. Race: Hearthbloods.

### 5.7 Sky and weather

A wonder of this group is a place where a thing of the sky is seen reliably. The place is what is put on the map.

**75. Storm lake** · natural · weight 1 (rare) · note 82
- *Sight.* Over a lake at the foot of the hills, lightning plays on most nights of the year for hours on end, without rain and almost without sound. Travellers steer by it from a day away.
- *Lore.* It is a lighthouse that nobody built. Two sky spirits hold a quarrel there that neither can win. The fishers of the lake are not afraid of it and are thought odd for that.
- *Placement.* A `lake`, in a Lowland or Flat land county that borders a Hills or Mountains county. Biome Tropical rain forest, Tropical dry forest or Savanna.
- *Variants.* The lightning: white, violet or orange. Its sound: none, or a far mutter. Its nights: most of the year, or one season. The quarrel: two spirits, or a spirit and its own reflection.
- *Influence.* Wealth: the boats of the nearest settlement fish and carry all night by its light. Quest: the lightning stopped for one night, and something happened in the dark.

**76. Lights ridge** · natural · weight 3 (uncommon) · note 83
- *Sight.* From a bare ridge in the far cold the winter sky is seen from rim to rim. On most clear nights curtains of light move across it, and the snow takes their colour.
- *Lore.* The lights are the dead at play, or the shields of a host. People whistle to bring them closer and tell their children not to. Some sleep through them and dream them.
- *Placement.* Biome Tundra, Ice & snow or Boreal forest. Elevation Hills or Mountains.
- *Variants.* The lights: green, red or violet. Their sound: none, or a faint hiss. The custom: whistling them closer, or covering the head. What they are: the dead at play, or the shields of a host.
- *Influence.* Ability: Attunement +1, in a county that reads the coming cold from the colour of the lights. Quest: the lights came down to the ridge once, and left a mark.

**77. Roll-cloud coast** · natural · weight 1 (rare) · note 84
- *Sight.* In one season, at dawn, a single tube of cloud that reaches from horizon to horizon rolls in from the sea, low over the plain. A gust and a chill come with it. Then a second follows, and a third.
- *Lore.* It is the bow wave of the day. Birds ride it, and so do the bold, in tales. A morning without it in its season is a morning to stay home.
- *Placement.* A coastal hamlet of a Flat land county. Biome Savanna or Thorn scrub.
- *Variants.* The season: the end of the dry months, or the start. The count: one tube, or a train of seven. What comes with it: a gust and a chill, or a heavy dew. Who rides it: birds, or a hero of the district.
- *Influence.* Resource: Grain (sorghum), grown on the dew that the cloud leaves on a dry coast. Quest: the cloud brought something in from the sea and set it down on the plain. Race: Noonfolk.

**78. Spectre ridge** · natural · weight 3 (uncommon) · note 85
- *Sight.* On a ridge above a valley that fills with mist, a walker with the sun at his back sees a giant figure on the cloud below, with a ring of colours around its head. It moves when he moves.
- *Lore.* It is the mountain's watchman, or the walker's own soul shown to him. To see it three times is to die on the mountain. Hermits build near such ridges.
- *Placement.* Elevation Mountains or Hills. Biome a forest. A hamlet higher than its neighbours by the height map.
- *Variants.* The figure: one, or a pair. The ring: of all colours, or white. Its season: autumn mornings, or after every rain. What it is: a watchman, or the walker's own soul.
- *Influence.* Ability: Insight +1, in a county whose people have each seen themselves from outside. Quest: someone has seen the figure three times and is still alive.

**79. Booming shore** · natural · weight 3 (uncommon) · note 88
- *Sight.* On calm days a boom like a distant drum rolls in over the water, with nothing to be seen. It comes in twos and threes. The shutters of the shore villages rattle.
- *Lore.* It is a war that goes on beyond the horizon. Fishers count the booms and stay in after three. Nobody has found the place they come from.
- *Placement.* A coastal hamlet, or a hamlet with a `lake`. Any land biome.
- *Variants.* The booms: in twos, in threes, or one alone. Their days: calm ones, or the day before a storm. What they are: a war beyond the horizon, or a giant's door. The rule: stay in after three, or put out at once.
- *Influence.* Ability: Attunement +1, in a county that has learned which booms mean weather. Quest: find the place the booms come from.

**80. Wind gate** · natural · weight 3 (uncommon) · note 89
- *Sight.* In a gap between two mountains the wind never stops. Trees grow flat along the ground, stones are polished on one side, and the gap howls on one note that is heard in the valley.
- *Lore.* Two lands breathe through it. Travellers tie themselves to their mules. Mills of the Old Realms stood here, and their stones still lie in the grass.
- *Placement.* Elevation Mountains. A hamlet lower than its neighbours on two opposite sides by the height map. Any land biome.
- *Variants.* The note: a howl, a hum, or a chord of two. What the wind has done: trees flat on the ground, stones polished on one side, or a hollow worn like a bowl. The mills: ruins, or one that still turns. The custom: travellers tied to their mules, or a toll paid to the wind.
- *Influence.* Wealth: the mills of the gap turn every day of the year, and the whole county brings its grain to the nearest settlement. Quest: the wind has stopped.

### 5.8 Volcanic and thermal

**81. Geyser basin** · natural · weight 1 (rare) · note 90
- *Sight.* A valley of white crust smokes from a hundred holes. Every hour or so one of them throws a column of boiling water as high as a tower and holds it there, and then it sinks back. Pools between them are too hot to touch.
- *Lore.* The ground here has a pulse, and the hours of the great spout are kept like the hours of a temple. A giant sleeps on his back under it and snores. Bathers use the cooler pools and lose one of their number now and then.
- *Placement.* Bedrock Volcanic arc. Elevation Hills or Mountains. Not a coastal hamlet. Any land biome.
- *Variants.* The great spout: every hour, twice a day, or when it likes. The crust: white, or rust and yellow. The spouts: one, or a dozen that answer each other. Who keeps the hours: a temple, or a family with a bell.
- *Influence.* Wealth: bathers and the curious come all year and lodge in the nearest settlement. Quest: the great spout has missed its hour for the first time.

**82. Painted springs** · natural · weight 1 (rare) · note 91
- *Sight.* A hot pool as wide as a field is deep blue in the middle and ringed in green, yellow and orange, with a rust-red rim. Steam drifts over it and takes the colours.
- *Lore.* It is an eye that looks up, and people cover their heads to pass. Dyers have tried for ages to take the colours home. A coin thrown in is seen for a long time on the way down.
- *Placement.* Bedrock Volcanic arc. Elevation Hills or Mountains. Not a coastal hamlet. Any land biome.
- *Variants.* The rings: blue to orange, or green to black. The width: a room, or a field. The steam: thin, or a wall that hides the far side. The custom: a covered head, or a coin for a question.
- *Influence.* Resource: Gold (epithermal and hot-spring gold-silver), in the crust that the hot water lays down. Quest: something at the bottom of the pool looks back.

**83. Mud cauldrons** · natural · weight 3 (uncommon) · note 92
- *Sight.* Mud boils in pits and builds small cones that spit. The air smells of rotten eggs, and the ground is warm and sounds hollow.
- *Lore.* Something below is cooking, and nobody is invited. The mud is carried away for the skin and for pots. Cattle that stray in are not fetched out.
- *Placement.* Bedrock Volcanic arc or Clastic basin. Any elevation but Ocean. Any land biome.
- *Variants.* The mud: grey, red or black. The pits: one great cauldron, or a field of small cones. The sound: a slow plop, or a rattle like a kettle. What the mud is for: the skin, pots, or the walls of ovens.
- *Influence.* Ability: Beauty +1, in a county that has always put the mud on its skin. Quest: a cone has spat out something made of metal.

**84. Smoking ground** · natural · weight 3 (uncommon) · note 93
- *Sight.* A slope of yellow and white crust hisses with jets of steam, and crystals of sulphur grow around each vent. Nothing lives on it. By night some vents burn with a blue flame.
- *Lore.* The mountain is breathing out. Sulphur cutters work it with wet cloths over their faces and do not grow old. The blue fire is the only fire that is cold.
- *Placement.* The biome Volcano; or bedrock Volcanic arc in a Mountains county.
- *Variants.* The crust: yellow, white or orange. The vents: hissing, or whistling on one note. By night: blue flames, or a red glow in the cracks. The cutters: a guild, or convicts.
- *Influence.* Resource: Reagents (sulphur). Ability: Endurance −1, in a county that breathes what the mountain breathes out.

**85. Fire crater** · natural · weight 1 (rare) · note 94
- *Sight.* In the crater of a volcano lies a pit of molten rock, black-skinned and cracked with orange, that heaves and throws up fountains. At night its glow on the cloud is seen across the kingdom.
- *Lore.* It is the open forge of the smith who lives below. Smiths go to look at it once in a life and do not speak of it. What is thrown in is forged again somewhere else.
- *Placement.* The biome Volcano.
- *Variants.* The surface: a black skin with orange cracks, or open fire. Its level: steady, or rising and sinking like a tide. The glow: every night, or only before bad years. What is thrown in: broken blades, or the oath rings of the dead.
- *Influence.* Ability: Dexterity +1, in a county whose smiths have each stood at the forge below and try to work as it does. Quest: a thing that was thrown in has turned up, forged anew, in a far place.

**86. Volcano's throat** · natural · weight 1 (rare) · note 96
- *Sight.* A tower of dark fluted rock stands straight up out of open country, hundreds of metres high, with sides like a bundle of pillars. Low walls of the same rock run out from it across the plain like spokes.
- *Lore.* A great bear clawed its sides to reach those who sheltered on top. Others say it is the stump of a tree that held up the sky. Every people around it claims it, and so nobody builds there.
- *Placement.* Bedrock Volcanic arc or Flood basalt. Elevation Flat land, Lowland or Hills. Biome Temperate grassland, Cold steppe, Hot desert, Cold desert, Thorn scrub or Savanna. The tower is told, not cut: the height map is not changed.
- *Variants.* The rock: black, grey or rust. The top: flat with grass, or a point nobody has stood on. The spokes: three, or a dozen. The tale: the claws of a bear, or the stump of the sky tree.
- *Influence.* Resource: Stone (millstone and quern stone), split from the spokes, which grind without grit. Quest: there is something on the flat top, and no way up.

**87. Glass flow** · natural · weight 1 (rare) · note 97
- *Sight.* A tongue of black glass lies on a mountain side, broken into blocks with edges that cut a boot. It shines in the sun like water.
- *Lore.* The first knives were made here, and peoples who agree on nothing have a truce at the quarry. A mirror of this glass shows the one who looks as he will be. Surgeons of the Old Realms would use no other blade.
- *Placement.* The biome Volcano; or bedrock Volcanic arc in a Mountains or Hills county.
- *Variants.* The glass: pure black, streaked with red, or with a sheen of many colours. The blocks: the size of a fist, or of a house. The truce: kept by all, or broken once and remembered. What a mirror of it shows: the looker as he will be, or as others see him.
- *Influence.* Resource: Stone (obsidian). Quest: a mirror cut from the flow showed someone a thing he now needs to prevent.

**88. Everburning vents** · natural · weight 1 (rare) · note 98
- *Sight.* Flames stand out of cracks in a bare hillside, a dozen of them, knee high, by day and night and in the rain. They have burned for longer than anyone knows.
- *Lore.* A beast was killed here and still breathes fire under the rock. A fire is carried from the vents to light every new hearth of the land around. Sailors once steered by them.
- *Placement.* Bedrock Clastic basin, Ophiolite or Fold belt. Elevation Hills. Any land biome.
- *Variants.* The flames: three, or a dozen. Their colour: yellow, or blue. Their keepers: a shrine, a family, or nobody. The custom: fire for every new hearth, or for every funeral.
- *Influence.* Wealth: nobody of the land around lights a new hearth without fire from the vents, and the keepers in the nearest settlement are paid for it. Quest: one flame has gone out, and the hearths lit from it are failing.

**89. Smouldering hill** · natural · weight 3 (uncommon) · note 99
- *Sight.* A hill smokes from cracks, the ground is hot, and the trees on it are dead and white. The fire below moves a stride or two in a year, and a trail of baked red earth marks where it has been.
- *Lore.* A miner's lamp lit it in the time of the Old Realms, or lightning in the Dawn. It is used to date things: before or after the fire passed the ford. Miners count the lost coal and grieve.
- *Placement.* Bedrock Clastic basin. Elevation Lowland or Hills. Any land biome.
- *Variants.* The smoke: thin and grey, or yellow and choking. The trail: baked red earth, or a line of dead white trees. What lit it: a lamp, or lightning. Where it is heading: towards a village, a wood, or the river.
- *Influence.* Resource: Fuel (coal), from the seam ahead of the fire, which is dug in a race with it. Quest: the fire is a few years from something that must not burn.

### 5.9 Ancient remains

Each entry names the age its makers are placed in by those who tell of it: the Dawn, the Old Realms or the Ashen Years. The age is lore, not a rule. Where the stone of a work is named, it follows the bedrock of the county.

**90. Stone ring** · ancient · weight 3 (uncommon) · note 100
- *Sight.* A ring of rough standing stones, each taller than a person, stands on open ground inside a low bank and ditch. Two stones frame the sunrise on one day of the year. Some have fallen.
- *Lore.* The first peoples raised it in the Dawn to keep the year. Later peoples have each claimed it: as a court, a dancing floor, a place of oaths. It is unlucky to count the stones, and nobody gets the same number twice.
- *Placement.* Biome Temperate grassland, Cold steppe, Tundra, Woodland & shrubland or Savanna. Elevation Flat land, Lowland or Hills. Bedrock not Unconsolidated cover: the land must give stone.
- *Variants.* The stones: nine to thirty, of the stone of the bedrock. Their state: all standing, some fallen, or one missing. The day they frame: the longest, the shortest, or a moonrise that comes every nineteenth year. What it is used as now: a court, a dancing floor, a place of oaths.
- *Influence.* Ability: Attunement +1, in a county that still keeps its year by the ring. Quest: one stone is missing from the ring, and it stands somewhere else.

**91. Stone rows** · ancient · weight 1 (rare) · note 101
- *Sight.* Hundreds of upright stones stand in straight rows that run over the heath for a mile. The largest stand at one end and the smallest at the other.
- *Lore.* It is an army halted in mid-march, or a count of the dead of a plague of the Dawn, one stone for each. The rows point at nothing anyone can find. Farmers plough around them and never between.
- *Placement.* Biome Temperate grassland, Woodland & shrubland or Cold steppe. Bedrock Granite intrusion or Crystalline shield. Elevation Flat land or Lowland.
- *Variants.* The rows: three, or twelve. Their end: a ring of stones, a single giant, or nothing. What they are: an army, or a count of the dead. What they point at: a notch in the hills, a star, or open sea.
- *Influence.* Resource: Stone (granite), from the quarry of the row builders, which lies beside the rows and is still worked. Quest: the rows point at a place, and someone has worked out where.

**92. Table stone** · ancient · weight 3 (uncommon) · note 102
- *Sight.* Three or four upright slabs carry a flat capstone as large as a cart, with room to crouch beneath. The mound that covered it is gone.
- *Lore.* Giants ate here. A sick child is passed under the stone at sunrise to be made well. The bones that lay beneath were taken long ago, and nobody admits to having them.
- *Placement.* Any land biome but Ice & snow and Hot desert. Any elevation but Ocean. Bedrock not Unconsolidated cover.
- *Variants.* The uprights: three, or four. The capstone: flat, or tilted like a lid half off. The mound: gone, or a low ring left. The custom: a sick child passed under, or a bride who must walk around it.
- *Influence.* Ability: Endurance +1, in a county whose children were all passed under the stone. Quest: the bones that lay beneath it have turned up, and their keeper wants them put back.

**93. Passage mound** · ancient · weight 1 (rare) · note 103
- *Sight.* A round green mound faced with pale stones stands above a bend of a river. A low passage of carved slabs runs to a chamber at its heart, and at dawn on one day of the year a beam of sun reaches the back wall for a few minutes.
- *Lore.* It is a house built for the sun to be born in. Kings of every later age have wished to be buried in it, and none has been allowed. The spirals on the stones are a map, and nobody agrees of what.
- *Placement.* A `river`, in a Lowland or Hills county. Biome Temperate grassland, Temperate broadleaf forest or Temperate mixed forest.
- *Variants.* The facing: white stones, or grey. The day of the beam: the shortest, the longest, or the day when night and day are equal. The carvings: spirals, lozenges, or rows of cups. What the carvings are: a map, a count, or a song.
- *Influence.* Wealth: on the day of the beam the nearest settlement is full, and a place in the chamber is paid for. Quest: the spirals are a map, and one reading of it leads somewhere.

**94. Barrow field** · ancient · weight 3 (uncommon) · note 104
- *Sight.* Dozens of grass mounds stand on the plain, the only heights in sight, the largest ringed by a ditch. Some have a dent at the top where they were opened. Horses graze between them.
- *Lore.* They are the forgotten kings of the grassland, each with his horses and his cup. Riders pass a barrow sunwise and never camp on one. A robbed barrow robs in return.
- *Placement.* Biome Temperate grassland, Cold steppe or Savanna. Elevation Flat land or Lowland.
- *Variants.* The count: a dozen, or a hundred. Their state: whole, dented, or one cut clean in half. What a king lies with: horses, a cup, or a boat. The rule: ride sunwise, or dismount in sight of them.
- *Influence.* Resource: Horses & pack animals (horses), a breed that has grazed the barrows since they were raised and is held to descend from the kings' own. Quest: a barrow was robbed, and the robber's house is being emptied in turn. Race: Widegaze.

**95. Great mound** · ancient · weight 1 (rare) · note 105
- *Sight.* A flat-topped grass hill as high as a tower and round as a bowl stands in a valley floor. It is plainly made by hands. No door has ever been found.
- *Lore.* Nobody knows what it is for, and that is its fame. Each age has dug a shaft into it and found only earth and turf. A golden rider sits inside, and each failed digger moves him further in.
- *Placement.* Bedrock Carbonate platform or Unconsolidated cover. Elevation Flat land or Lowland. A `river`. Biome Temperate grassland, Temperate broadleaf forest or Temperate mixed forest.
- *Variants.* The top: bare, or with one old tree. The shafts of the diggers: one, or one for every age. Who sits inside: a golden rider, a sleeping queen, or a silver boat. What is held on top: a fair, a court, or bonfires.
- *Influence.* Wealth: the yearly fair on its top is the largest of the county, and the nearest settlement holds it. Quest: a new shaft has been dug at night, and this time something was found. Race: Flinchless.

**96. Chalk figure** · ancient · weight 1 (rare) · note 106
- *Sight.* On a steep green hillside a figure a hundred strides long is cut through the turf to the white rock. It is seen whole only from the far side of the valley.
- *Lore.* Every seven years the villages below scour it white again and hold a fair, as they have since before their own records. It is the sign of a people of the Dawn whose name is lost. If it is let to grow over, the valley's luck goes with it.
- *Placement.* Bedrock Carbonate platform. Elevation Hills. Biome Temperate grassland, Woodland & shrubland or Temperate broadleaf forest. High Prosperity: land that people have kept.
- *Variants.* The figure: a running horse, a giant with a club, a long-necked bird, or a stag. The scouring: every seven years, or every year. Its state: fresh white, or half grown over. What goes with it: the luck of the valley, or its rain.
- *Influence.* Wealth: the fair of the scouring is held in the nearest settlement. Quest: the figure has been changed in one night, by one line. Race: Halflings.

**97. Desert lines** · ancient · weight 1 (rare) · note 107
- *Sight.* On a stony plain the dark gravel has been swept aside to show pale ground, in lines that run dead straight to the edge of sight and in figures as large as fields. From the ground they are only paths.
- *Lore.* They were made to be read from above, and so not by people or not for people. A figure is walked from end to end to ask for rain. The sorcerer-kings found them already old.
- *Placement.* Biome Hot desert or Cold desert. Elevation Flat land. One plain of figures: it does not pass the hamlet.
- *Variants.* The figures: a spider, a hand, a bird, or a spiral. The lines: a few, or a fan of dozens from one point. What they are walked for: rain, a safe birth, or the return of someone lost. Who made them: people for the sky, or the sky for people.
- *Influence.* Ability: Endurance +1, in a county where everyone walks a figure from end to end once a year, in the sun. Quest: the straight lines meet at a point outside the plain.

**98. Carved rocks** · ancient · weight 3 (uncommon) · note 108
- *Sight.* Boulders and rock faces along an old trail are covered with pecked pictures: herds, hunters, boats, suns, hands, and beasts that no longer live. Newer pictures are cut over older ones.
- *Lore.* It is the oldest book there is, and everybody reads it differently. Hunters add a mark before a long journey. A beast pictured here and nowhere alive is sought by the bold.
- *Placement.* Biome Hot desert, Cold desert, Thorn scrub, Cold steppe, Savanna or Tundra. Elevation Hills, Lowland or Mountains. Bedrock Clastic basin, Flood basalt, Granite intrusion or Crystalline shield: rock that holds a mark.
- *Variants.* The pictures: herds and hunters, boats where there is no water, or suns and hands. The odd one: a beast that no longer lives, or a thing nobody can name. The layers: one, or pictures cut over pictures. The custom: a mark before a journey, or a mark for each child.
- *Influence.* Ability: Insight +1, in a county that is taught to read the rocks, each household in its own way. Quest: a beast is pictured here that is found nowhere alive, and someone says he has seen one.

**99. Painted cave** · ancient · weight 1 (rare) · note 109
- *Sight.* Deep inside a cave, far from daylight, the walls are covered with painted animals, with the swell of the rock used for their bodies. Outlines of hands are sprayed among them.
- *Lore.* The painters lived in the Dawn and left nothing else. The animals move in torchlight, and they do seem to. Those who are shown it stay a long time and will not say what they saw.
- *Placement.* Bedrock Carbonate platform. Elevation Hills. A `river`. Biome Temperate grassland, Temperate broadleaf forest, Temperate mixed forest or Woodland & shrubland.
- *Variants.* The animals: bulls, horses, deer, great cats, or tusked beasts with long hair. The colours: red, black and ochre, or white on black. The hands: of grown people, or of children. The way in: a walk, or a crawl of an hour.
- *Influence.* Ability: Dexterity +1, in a county whose painters and carvers all learn from the cave. Quest: one painting shows a thing that happened last year.

**100. Gorge tombs** · ancient · weight 1 (rare) · note 110
- *Sight.* The walls of a narrow cleft are cut into the fronts of palaces: columns, doors and urns, all carved from the living rock, with plain dark rooms behind. Channels and cisterns are cut for the rare rain.
- *Lore.* A trading people of the Old Realms grew rich here on the caravans and buried its dead in finer houses than it lived in. Then the roads moved. The way in is known to few, and the knowledge is sold by the day.
- *Placement.* Bedrock Clastic basin. Elevation Hills. Biome Hot desert, Cold desert or Thorn scrub.
- *Variants.* The rock: red, rose or buff. The fronts: five, or fifty. The cisterns: dry, or still full. The way in: a cleft a rider fits through, or a stair cut down from above.
- *Influence.* Wealth: guides of the nearest settlement sell the way in, and what is found inside. Quest: one front has a door that was never opened.

**101. Cliff houses** · ancient · weight 1 (rare) · note 111
- *Sight.* Under the overhang of a cliff, halfway up, stands a village of stone rooms and round towers, reached by hand-holds cut in the rock. Pots still stand on its floors.
- *Lore.* Its people left in one season, in the Ashen Years, and took almost nothing. Why they built where every jar of water had to be carried up is told in a dozen ways. Nobody has lived there since, though it would keep out an army.
- *Placement.* Bedrock Clastic basin. Elevation Hills. Biome Woodland & shrubland, Cold desert, Thorn scrub or Cold steppe.
- *Variants.* The rooms: twenty, or two hundred. The towers: round, or square. What was left: pots, sealed jars of seed, or sandals in a row. Why they left: drought, a fear, or a call.
- *Influence.* Resource: Grain (maize), an old hardy strain grown from the seed that was found in the sealed jars. Quest: someone is living in the houses again and does not want to be seen. Race: Swiftborn.

**102. Watcher statues** · ancient · weight 1 (rare) · note 112
- *Sight.* A row of great stone figures, all alike, with long faces and no legs, stands on a platform near the shore. More lie unfinished in a quarry, and some lie fallen along the road between.
- *Lore.* They watch the land and not the sea, and so what they guard against is inland. The people who carved them cut their last tree to move the last one. Fish are still left at their feet.
- *Placement.* A coastal hamlet. Bedrock Volcanic arc or Flood basalt. Any land biome.
- *Variants.* The count: five, or fifteen. The heads: bare, or with hats of red stone. Which way they look: inland, or out to sea. The unfinished ones: in the quarry, or fallen on the road.
- *Influence.* Ability: Might +1, in a county that moves one fallen figure a year back towards its platform, by rope and muscle. Quest: one figure has been turned to face the other way.

**103. Seated colossi** · ancient · weight 1 (rare) · note 113
- *Sight.* Two seated figures of stone, each as high as six houses, sit side by side on the plain, with worn faces and their hands on their knees. The temple they sat before is gone. At dawn one of them gives a low note as the sun warms it.
- *Lore.* They are a sorcerer-king and the same sorcerer-king, since he trusted no other at his side. The singing one is asked questions at sunrise. Travellers have cut their names in the feet for a thousand years.
- *Placement.* Elevation Flat land. A navigable `river` (8 and up). Biome Hot desert, Thorn scrub, Savanna or Temperate grassland.
- *Variants.* The pair: two whole, or one and a stump. The note at dawn: still heard, or silent since someone mended the crack. The faces: worn smooth, or one of them freshly cut. The names in the feet: of travellers, or of every ruler since.
- *Influence.* Wealth: travellers have come to ask the singing one for a thousand years, and the nearest settlement houses them. Quest: the singing one has given an answer that is being acted on.

**104. Great heads** · ancient · weight 1 (rare) · note 114
- *Sight.* Heads of dark stone taller than a person lie half sunk in the forest floor, with broad faces and close helmets. No bodies were ever carved. The stone is not of this country.
- *Lore.* They are portraits, and each is of a different man. They fell from the canopy of an older forest. Whoever moved the stone here had no beasts to pull it.
- *Placement.* Biome Tropical rain forest, Tropical dry forest or Mangrove. Elevation Flat land or Lowland. Bedrock not Flood basalt and not Volcanic arc: the stone is foreign to the place.
- *Variants.* The count: three, or nine. The headgear: helmets, or bands with a sign. How they lie: half sunk, or upright on a platform. The faces: each a different man, or one man at different ages.
- *Influence.* Ability: Presence +1, in a county that grows up under the stare of rulers and carries itself to match. Quest: a tenth head is said to lie deeper in, with a face someone knows. Race: Twofold.

**105. Giant-built wall** · ancient · weight 3 (uncommon) · note 115
- *Sight.* A wall of boulders, each the size of an ox, fitted without mortar, runs around a hilltop and encloses nothing but grass. A gate of three stones still stands.
- *Lore.* People could not have lifted these, so giants did. Others say the legions of a sorcerer-king did it in a summer and were not paid. Shepherds fold their flocks in it.
- *Placement.* Elevation Hills. Any land biome. Bedrock Carbonate platform, Granite intrusion, Fold belt or Crystalline shield: rock that gives large blocks.
- *Variants.* The blocks: rough, or many-sided and fitted to a hair. What it encloses: grass, a spring, or a single tree. The gate: standing, or fallen. Who built it: giants, or legions that were not paid.
- *Influence.* Resource: Livestock (sheep), folded in the wall, safe from wolves and from weather. Quest: the unpaid builders are owed, and someone has come to collect.

**106. Round towers** · ancient · weight 3 (uncommon) · note 116
- *Sight.* Five stout round towers of dry stone, with double walls and a stair between them, stand on the knolls around one valley, each in sight of the next. Most are stumps. One still rises to its full height.
- *Lore.* Each was the strength of one family when there were no kings. Signals passed from tower to tower in an hour. The builders are called the tower people, and nothing more is known.
- *Placement.* Elevation Hills or Lowland. Biome Temperate grassland, Woodland & shrubland, Cold steppe or Tundra. Bedrock not Unconsolidated cover.
- *Variants.* The count: three to seven. Their state: all stumps, or one at full height. The walls: double with a stair between, or solid with one room. What passed between them: fire signals, or horn calls.
- *Influence.* Ability: Insight +1, in a county that still keeps a watch from the whole tower, by turns. Quest: a signal fire has been lit on a tower nobody climbed.

**107. Stepped mound** · ancient · weight 1 (rare) · note 117
- *Sight.* A hill of weathered brick rises in broad steps from a river plain, with a ramp up one side and a flat top. Rain has cut gullies in it. Baked tablets wash out of its sides.
- *Lore.* An Old Realm kept its god, its grain and its accounts on top. The tablets are lists of debts, and some families of the plain say they are still owed. Its bricks are in every wall for a day around.
- *Placement.* Elevation Flat land. A navigable `river` (8 and up). Bedrock Unconsolidated cover or Clastic basin. Biome Hot desert, Thorn scrub, Savanna, Temperate grassland or Tropical dry forest.
- *Variants.* The steps: three, or seven. The way up: a ramp, or a stair on each side. The tablets: lists of debts, of stars, or of kings. The brick: red, or grey.
- *Influence.* Ability: Wits +1, in a county that learned its letters and its sums from the tablets and still teaches them so. Quest: a tablet names a debt that a living house would have to pay.

**108. Serpent mound** · ancient · weight 1 (rare) · note 118
- *Sight.* A low bank of earth winds along a ridge for a quarter of a mile in the shape of a beast, with a coiled tail and an open mouth that holds an oval. It is seen whole only from a height.
- *Lore.* The serpent is swallowing the sun, or an egg, or the moon. It was built in the Dawn over a place where the ground is wrong. Nothing has ever been found inside it.
- *Placement.* Elevation Hills or Lowland. A `river`. Biome Temperate broadleaf forest, Temperate mixed forest or Temperate grassland.
- *Variants.* The shape: a serpent, a bird with spread wings, or a bear. What the mouth holds: the sun, an egg, or the moon. The coil of the tail: sunwise, or against. How the ground is wrong: no bird lands, needles turn, or sleep brings one dream.
- *Influence.* Ability: Magic +1, in a county that lives over ground that is wrong. Quest: the oval in the mouth is hollow. Race: Gnomes.

**109. Stag stones** · ancient · weight 3 (uncommon) · note 119
- *Sight.* Tall thin slabs stand in the grass beside low cairns. Each is carved with rows of leaping stags with antlers that sweep back, and with a belt, a knife and a ring.
- *Lore.* Each is a warrior of the first riders, and the stags carry him up. Riders pour milk at the foot when they pass. One stone stands apart with its carving unfinished.
- *Placement.* Biome Cold steppe or Temperate grassland. Elevation Flat land, Lowland or Hills.
- *Variants.* The count: three, or forty. The carving: stags, horses, or birds. What is poured: milk, or the first drink of a feast. The odd one: unfinished, or carved on both sides.
- *Influence.* Ability: Attunement +1, in a county of riders who hold that the stones gave them their way with horses. Quest: the unfinished stone is being finished, a line at a time. Race: Widegaze.

**110. Stone ship** · ancient · weight 3 (uncommon) · note 120
- *Sight.* Tall stones stand on a headland in the outline of a long ship, the highest at stem and stern. Inside lies a low grave mound.
- *Lore.* A sea king had it built so that he could sail on a tide that never comes this high. No boat is launched without a word to it. On one night of the year it is gone.
- *Placement.* A coastal hamlet. Biome Boreal forest, Temperate mixed forest, Temperate grassland or Tundra. Elevation Lowland or Hills.
- *Variants.* The length: a boat, or a longship of thirty oars. Where it points: out to sea, or inland. Inside: a grave mound, a hearth, or bare turf. The night it is gone: midwinter, or the night a ship of the coast is lost.
- *Influence.* Wealth: every crew of the coast puts in at the nearest settlement to say its word and leave its gift. Quest: on the night the ship is gone, it has been seen under sail.

**111. Fallen needle** · ancient · weight 1 (rare) · note 121
- *Sight.* A four-sided shaft of stone, longer than a ship, lies in the quarry where it was cut, cracked across the middle. Three sides are finished and smooth. The marks of the tools are fresh.
- *Lore.* It was meant for the gate of an Old Realm capital, and the crack ended a reign. The quarry was left on that day, with the wedges still in the rock. Masons come to learn how it was done.
- *Placement.* Bedrock Granite intrusion or Crystalline shield. Elevation Hills or Lowland. A navigable `river` (8 and up): the stone was to go by water. Biome Hot desert, Thorn scrub, Savanna or Tropical dry forest.
- *Variants.* The stone: red, black or grey. Its state: cracked across, or whole and never raised. What was left: wedges in the rock, sledges, or the huts of the gang. The writing on it: none, or a name begun and not ended.
- *Influence.* Ability: Dexterity +1, in a county whose masons all learn their trade on the needle. Quest: someone means to finish and raise it.

**112. Underground town** · ancient · weight 1 (rare) · note 122
- *Sight.* Under a plain of soft pale rock lie rooms on many levels: stables, presses, wells and a hall, joined by sloping passages, with round stone doors that roll shut from the inside. Air comes down narrow shafts.
- *Lore.* A whole people sat out the Ashen Years down here, and some did not come up. Farmers find a new room when a cellar floor gives way. A tunnel is said to run to the next town.
- *Placement.* Bedrock Volcanic arc, Flood basalt or Carbonate platform. Elevation Flat land, Lowland or Hills. Biome Cold steppe, Cold desert or Woodland & shrubland.
- *Variants.* The levels: three, or eight. What the rooms were: stables, presses, a chapel, or a school. The doors: rolled shut, or all open. The lowest level: flooded, walled up, or never found.
- *Influence.* Wealth: the upper rooms are the cool cellars of the nearest settlement, and its wine, cheese and grain keep through any summer. Quest: one stone door was rolled shut from the inside and has never been opened.

**113. Drowned town** · ancient · weight 1 (rare) · note 123
- *Sight.* In clear shallow water off the shore lie streets, the stumps of columns and a harbour wall, grown with weed. At a very low tide the tops of walls stand dry.
- *Lore.* It was a port of the Old Realms, and the sea took it in a day. Divers bring up jars and, now and then, gold. Its bell is heard before a storm.
- *Placement.* A coastal hamlet, better at a `harbour`. Any land biome but Ice & snow and Tundra.
- *Variants.* How it shows: wall tops at low tide, or only to divers. What comes up: jars, gold, or statues without heads. What is heard: a bell, or a market. Why the sea took it: a quake, or the pride of its council.
- *Influence.* Wealth: the divers of the nearest settlement sell what they bring up. Quest: a diver found a room down there that still holds air.

**114. Glassed fort** · ancient · weight 1 (rare) · note 124
- *Sight.* The stone rampart of a hill fort has melted and run together into a dark, bubbled glass. No ordinary fire does this.
- *Lore.* A dragon did it, or a sorcerer-king made an example. Smiths say it would take a month of the hottest fire they can make. Nothing grows on the wall.
- *Placement.* Elevation Hills. Biome Temperate grassland, Temperate mixed forest, Temperate broadleaf forest, Woodland & shrubland, Boreal forest, Cold steppe or Tundra. Bedrock not Unconsolidated cover.
- *Variants.* The glass: black, or bottle green. How much of the ring: all of it, or one stretch by the gate. Who did it: a dragon, or a sorcerer-king. What is inside the ring: nothing, or the stumps of burnt posts turned to stone.
- *Influence.* Quest: what fire did this, and whether it can be made again. The glassed fort has a quest hook only: it is a riddle and nothing more, since nobody lives by it, digs in it or visits it for gain.

**115. Bog road** · ancient · weight 3 (uncommon) · note 125
- *Sight.* A walk of split planks, black with age, runs straight across a bog, a hand below the moss. Beside it the peat cutters find things laid down with care: an axe of green stone, a wheel, a braided rope, and sometimes a body.
- *Lore.* The dead of the bog are whole, with their hair and their last meal, and each was killed three ways. The road was built in one year of the Dawn and used for ten. A bog keeps what it is given and should be given little.
- *Placement.* Elevation Flat land or Lowland. Biome Boreal forest, Temperate mixed forest, Temperate rain forest or Tundra.
- *Variants.* The planks: oak, alder or pine. What lies beside it: an axe of green stone, a wheel, a rope, or a cauldron. The dead: none found yet, one, or a row. Where the road leads: to an island in the bog, or to nothing.
- *Influence.* Resource: Fuel (peat), cut along the road, which is the one firm way in. Quest: a body from the bog has the face of someone living.

**116. Flint pits** · ancient · weight 3 (uncommon) · note 126
- *Sight.* A heath is dimpled with hundreds of round hollows, each the mouth of a filled shaft. Below, low galleries follow a seam of black flint, and picks of antler lie where they were dropped.
- *Lore.* The first miners worked here in the Dawn, before metal. Miners visit as others visit a grandmother's house. The hollows are named after a god nobody worships.
- *Placement.* Bedrock Carbonate platform. Elevation Lowland or Hills. Biome Temperate grassland, Temperate broadleaf forest or Temperate mixed forest.
- *Variants.* The hollows: fifty, or five hundred. Below: galleries filled in, or one still open. What was left: picks of antler, lamps of chalk, or an offering on a ledge. The name: of a forgotten god, or of the devil.
- *Influence.* Resource: Stone (flint and chert). Quest: one gallery was sealed by the first miners on purpose. Race: Gnomes.

**117. Old Realm bridge** · ancient · weight 3 (uncommon) · note 127
- *Sight.* A bridge of fitted stone crosses a river on a road that no longer leads anywhere. Grass grows on its deck. Its paving shows ruts cut by wheels.
- *Lore.* The sorcerer-kings built it, and it has needed no mason since. A toll was last taken on it in the Ashen Years. To take a stone from it is still a crime in most kingdoms, by a law nobody remembers passing.
- *Placement.* A `river`, in a Flat land, Lowland or Hills county. Any land biome. Whether a road of the travel network may use it is open (section 8).
- *Variants.* The form: one high arch, a dozen low ones, or a broken span mended with timber. On it: a toll house in ruins, a statue at the middle, or nothing. The ruts: of carts, or of wheels wider than any cart. The law: a stone taken is a crime, or a toll is still owed to nobody.
- *Influence.* Wealth: it is the one dry crossing for a day up and down the river, and what crosses stops at the nearest settlement. Quest: the road it was built for led somewhere, and the far end can still be found.

**118. Water tunnels** · ancient · weight 3 (uncommon) · note 128
- *Sight.* A line of low rings of earth, like the molehills of a giant, runs across the desert from the foot of the hills. Each is the mouth of a shaft. Far below, cold water runs in a tunnel to a walled garden.
- *Lore.* The tunnel is older than the village it feeds, and the right to clean it passes from father to son. Its diggers were blind, by choice. A dry tunnel means a village that will be gone in a year.
- *Placement.* Biome Hot desert or Cold desert. Elevation Flat land or Lowland, in a county that borders a Hills or Mountains county. A hamlet without a `river`.
- *Variants.* The shafts: twenty, or two hundred. The water: full, or failing. What it feeds: a walled garden, a pool under palms, or a bath house. The right to clean it: of one family, or of a guild of the blind.
- *Influence.* Resource: Orchard (date palm in Hot desert, pistachio in Cold desert), watered by the tunnel. Quest: the water is failing, and the fault is far up the tunnel, where nobody has been. Race: Duskreaders.

**119. Stone labyrinth** · ancient · weight 1 (rare) · note 129
- *Sight.* On a bare headland, rows of stones are laid in a spiral path that winds in to a small cairn and out again. Moss has grown over the stones. There are several such spirals close together.
- *Lore.* It is a trap for the souls of the drowned, to keep them from walking home. Fishers walk one before the season. To step across the rows is to carry something out with you.
- *Placement.* A coastal hamlet. Biome Tundra, Boreal forest or Temperate mixed forest.
- *Variants.* The spirals: one, or a dozen. The stones: the size of a fist, or of a head. At the middle: a cairn, an upright stone, or a hollow. Who walks it: fishers before the season, or widows after it.
- *Influence.* Ability: Attunement +1, in a county of fishers who walk the spiral before the season and say it teaches them the moods of the sea. Quest: someone stepped across the rows and carried something out. Race: Stillfaces.

**120. Great bones** · ancient · weight 1 (rare) · note 130
- *Sight.* The ribs of a beast stand out of a hillside like the frame of a hall, each longer than a mast, and a skull with teeth like swords lies lower down. They are stone now.
- *Lore.* It is a dragon of the Dawn, and the hill is what it was guarding. Feasts have been held between the ribs. Miners admit that the stone was bone once, and that is all they will admit.
- *Placement.* Bedrock Clastic basin. Elevation Lowland or Hills. Biome Cold desert, Hot desert, Cold steppe or Thorn scrub.
- *Variants.* The beast: winged, long-necked, or a fish with a beak. How it lies: ribs in a hillside, or a row of arches on the plain with a hut built in the skull. The stone: grey, black or rust. What it guarded: the hill, or what lies under it.
- *Influence.* Wealth: teeth and small bones are dug and sold as a dragon's. Resource: where the Supernatural power is above zero, Arcane materials (dragonbone).

**121. Stone trees** · ancient · weight 1 (rare) · note 131
- *Sight.* Logs of stone lie on a bare plain, whole trunks with bark and rings, broken into drums as if sawn. Inside they are crystal of many colours.
- *Lore.* A forest stood here that was cursed, or blessed, to last. Those who love trees grieve over it and those who love stone admire it, and the two have nearly come to blows. Its stone is cut for table tops for the rich.
- *Placement.* Bedrock Clastic basin. Biome Hot desert, Cold desert, Cold steppe or Thorn scrub. Elevation Flat land, Lowland or Hills.
- *Variants.* The inside: red and yellow, violet, or milk white with fire in it. The trunks: whole, or in drums. Standing stumps: none, or a grove of them. The tale: a curse, or a blessing.
- *Influence.* Resource: Gems & pearls (opal), from the heart of the logs. Quest: one stone stump has put out a green shoot.

**122. Giant tracks** · ancient · weight 3 (uncommon) · note 132
- *Sight.* A slab of rock, tilted or flat, carries a line of footprints, each as long as a person's arm, that run across it and under the hill. A second, smaller line runs beside the first.
- *Lore.* A dragon walked here when the stone was mud, with its young. Hunters set their own foot in a print for luck. Where the trail goes under the hill, people have dug, and stopped.
- *Placement.* Bedrock Clastic basin or Carbonate platform. A `river` or a coastal hamlet, where rock is laid bare. Any land biome.
- *Variants.* The prints: three-toed, five-toed, or round like a dish. The trails: one, one with its young, or a chase of two kinds. The slab: flat, or tilted up like a wall. Where the trail ends: under the hill, or at a place where the prints just stop.
- *Influence.* Ability: Insight +1, in a county whose hunters all learn tracking on the slab. Quest: the trail goes under the hill, and the diggers stopped for a reason.

**123. Frozen herd** · ancient · weight 1 (rare) · note 133
- *Sight.* In a river bank of frozen earth stand great hairy beasts with curved tusks, whole, with their hide on, as if they had lain down yesterday. Each thaw shows a little more.
- *Lore.* They are the herds of the Dawn, kept in the ground for a day of need. Their meat is known and is not eaten. Tusk hunters come from the south and pay the river people to forget where.
- *Placement.* Biome Tundra or Boreal forest. A `river`. Elevation Flat land or Lowland.
- *Variants.* The beasts: tusked and hairy, horned and woolly, or a great cat among them. The count: one, or a herd. Their state: whole with the hide on, or bones and hair. The rule: the meat is not eaten, or it is eaten once in a life.
- *Influence.* Wealth: the tusk hunters pay the nearest settlement well, for guides and for silence. Quest: the herds are kept for a day of need, and someone says the day has come.

**124. Root bridges** · ancient · weight 1 (rare) · note 134
- *Sight.* Across a gorge in wet forest hang bridges that were grown, not built. They are the living roots of fig trees, trained across on a frame generations ago and now as thick as a thigh, with a floor of flat stones.
- *Lore.* A bridge is begun by a grandmother for her grandchildren's use. The oldest are older than any tale of the villages they join. This is held to be the only honest way to build.
- *Placement.* Biome Tropical rain forest. Elevation Hills or Mountains. A `river`.
- *Variants.* The form: one bridge, two on top of each other, or a chain of three. The floor: flat stones, or bamboo. The age: the oldest tale, or older. Who tends it: one family, or every child of two villages.
- *Influence.* Ability: Dexterity +1, in a county where every child spends years training roots by hand. Quest: a bridge is being grown towards a place where nobody lives. Race: Boughwalkers.

**125. Sand-buried city** · ancient · weight 1 (rare) · note 135
- *Sight.* After a storm the tops of walls, a row of dead trees and the frames of doors stand out of the dunes. Paper, cloth and wood lie as they were left, dry and whole. The next storm covers it again.
- *Lore.* It was a city of the Old Realms on a river that changed its bed. The sand keeps what it takes better than any vault. Caravans tell of it, and few can find it twice.
- *Placement.* Biome Cold desert or Hot desert. Elevation Flat land or Lowland. A hamlet without a `river`.
- *Variants.* What shows: wall tops, dead trees in a row, door frames, or one tower. What is found: paper, cloth, painted boards, or dried fruit in a bowl. How often it shows: after every storm, or once in a life. Why it died: the river moved, or the wells were stopped.
- *Influence.* Wealth: what the storms uncover is sold in the nearest settlement, to buyers who ask no questions. Quest: a paper from the city names a place and a thing that was hidden there.

### 5.10 Magical wonders

A minority, as the user ruled. Each needs a Supernatural power above zero, which leaves nine tenths of the map without them, and most ask for more. They are written to seem natural: a thing of the land that is as it is, with no one working it.

**126. Floating rocks** · magical · weight 1 (rare) · note 136
- *Sight.* Above a highland valley hang islands of rock, from the size of a hut to the size of a field, still in the air, with grass and small trees on top and bare stone tapering below. Water runs off some of them and turns to mist before it lands.
- *Lore.* The sorcerer-kings are blamed, as for most things. Birds nest there that nest nowhere else, and their eggs are worth a year's wage. The rocks drift a little in a century, and maps mark where they stood.
- *Placement.* Supernatural power 1. Elevation Mountains or Hills. Any land biome.
- *Variants.* The count: three, or twenty. What is on top: grass and small trees, a ruin, or a spring that falls as mist. What holds them: nothing, or old chains that hang slack. The birds: white, or of a colour not seen below.
- *Influence.* Resource: Arcane materials (windcrystal), which forms on the underside of the rocks and falls after storms. Quest: one rock has a ruin on top, and nobody has found a way up.

**127. Great tree** · magical · weight 1 (rare) · note 137
- *Sight.* A single tree stands over the forest as a tower stands over huts. Its crown is in the cloud, its lowest boughs carry woods of their own, and its roots fill the hamlet. It is seen from the border of the kingdom.
- *Lore.* It was the first tree, and all others are its seedlings. The oldest councils are held at its foot, and no stranger is let past the roots. A leaf of it does not wither, and one is carried by every ruler who can get it.
- *Placement.* Supernatural power 1. Biome Temperate broadleaf forest, Temperate rain forest or Tropical rain forest. Elevation Lowland or Hills.
- *Variants.* The kind, by the biome: a broadleaf with grey bark, a conifer, or a fig that stands on a hundred pillars. The leaves: green all year, gold or silver. What the boughs carry: woods, a village of ropes, or the nests of great birds. Who keeps the roots: a council, an order, or the tree itself.
- *Influence.* Resource: Arcane materials (elderwood), taken only as fallen boughs. Ability: Attunement +1, in a county that lives in its shade.

**128. Glowcap deep** · magical · weight 1 (rare) · note 138
- *Sight.* A great hall under the hills is lit from end to end by mushrooms as tall as trees, with caps that glow. A stream runs through it, and pale fish follow the light.
- *Lore.* A people found such a place in a famine of the Dawn and came out changed. It is always evening there. What grows in it does not grow in the sun.
- *Placement.* Supernatural power above a half. Bedrock Carbonate platform. Elevation Hills or Mountains. Any land biome.
- *Variants.* The caps: blue, green or violet. The water: a stream with pale fish, or still pools that shine back. The size: a hall, or three halls joined by low doors. What changed in those who came out: their eyes, their sleep, or their voices.
- *Influence.* Resource: Arcane materials (glowcap fungi). Quest: the people who came out changed left something of themselves inside.

**129. Sorcerer's waste** · magical · weight 1 (rare) · note 139
- *Sight.* The ground of the hamlet is fused to a glass, cracked into plates, with the stumps of towers standing out of it. Nothing grows. On hot days the air above it shows things that are not there.
- *Lore.* An Old Realm ended here in an afternoon, by its own king's hand or by his rival's. People who cross it dream the same dream. Those who made the instruments of the sorcerer-kings do not discuss it.
- *Placement.* Supernatural power above a half. Biome Hot desert, Cold desert or Thorn scrub. Elevation Flat land or Lowland.
- *Variants.* The glass: grey-green, black or violet. The stumps of towers: one, three or seven. The dream: a door, a fall, or a voice that counts. What the air shows: the towers whole, or the afternoon it ended.
- *Influence.* Ability: Magic +1 and Endurance −1, in a county that lives beside it and dreams its dream. Quest: one tower stump has a stair that goes down.

**130. Standing storm** · magical · weight 1 (rare) · note 140
- *Sight.* One cloud stands over a height and does not move, black at the base and lit from inside. It has thundered there for as long as there are records, while the land around lies in sun.
- *Lore.* Something on the height is guarded, or is being punished. Those who went up tell of stone pillars and a ring of statues. Farmers downwind have never known a drought and pay for it in lightning.
- *Placement.* Supernatural power above a half. Elevation Hills or Mountains. A hamlet higher than its neighbours by the height map. Any land biome.
- *Variants.* What falls: rain without end, dry lightning, or snow in summer. What stands under it: pillars, a ring of statues, or a door in the rock. The lightning: white, or green. The farmers downwind: grateful, or leaving.
- *Influence.* Resource: Arcane materials (stormglass), found where the lightning strikes the same rock again and again. Quest: what is guarded on the height, or who is punished there.

**131. Stone army** · magical · weight 1 (rare) · note 141
- *Sight.* A field is full of soldiers of stone, life-size, each different, caught in the middle of a step, with their banners and their horses. Weather has worn the faces of those at the edge.
- *Lore.* They marched for a sorcerer-king against another and were stopped between one breath and the next. Old soldiers know the regiment by its shields and salute it. The tale that they will finish their march is told to children.
- *Placement.* Supernatural power above zero. Biome Temperate grassland, Cold steppe, Savanna or Thorn scrub. Elevation Flat land or Lowland.
- *Variants.* The host: a hundred, or thousands. With them: horses, banners, or war beasts. The sign on the shields: a sun, a hand, or a tower. The gap: none, or one place in the front rank where nobody stands.
- *Influence.* Ability: Might +1, in a county whose young drill among the ranks and measure themselves against them. Quest: there is a gap in the front rank, and its soldier is somewhere. Race: Flinchless.

**132. Humming stone** · magical · weight 3 (uncommon) · note 142
- *Sight.* A single smooth pillar of dark stone, taller than a house and of no rock of the country, stands in a clearing. A hand laid on it feels a hum, and at certain hours the hum can be heard.
- *Lore.* It was set here to hold something down or to call something in. Animals will not graze near it. Whoever sleeps against it wakes with a skill he did not have and a debt he does not know.
- *Placement.* Supernatural power above zero. Any land biome. Any elevation but Ocean.
- *Variants.* The stone: black, green, or veined with metal. The hour of the hum: dawn, noon, or the full moon. The animals: none come near, or they gather and lie down. The marks on it: none, or a line of signs at the height of a hand.
- *Influence.* Ability: Magic +1, in a county where most have at some time laid a hand on the stone. Quest: someone slept against the stone, and the debt has come due.

**133. Rising falls** · magical · weight 1 (rare) · note 143
- *Sight.* At the foot of a cliff a stream leaves its bed and climbs the rock face in a white sheet, to run on from the top. Spray falls upward around it. Fish go up with it.
- *Lore.* The stream was once ordered to turn back and obeyed as far as it could. A boat has ridden it, once. The water from the top lightens what it wets.
- *Placement.* Supernatural power 1. Elevation Mountains or Hills. A `river` of small flow (below 8), where the height map is steepest. The rivers of the map are not changed: the climb is told.
- *Variants.* The height: a tower, or a cliff lost in cloud. What goes up with it: fish, leaves, or a boat once. The sound: a fall played backwards, or none. What the water does: lightens what it wets, or floats in the cup.
- *Influence.* Ability: Agility +1, in a county that drinks the water from the top and is light on its feet. Quest: the one boat that rode the fall never came down, and its owner is expected.

**134. Moon pool** · magical · weight 1 (rare) · note 144
- *Sight.* A still round pool in a hollow shows the night sky by day, with stars that are not the stars above it. At the full moon it is as bright as a lamp.
- *Lore.* It is a window that was left open. Seers read from it and age quickly. Pearls taken from its mussels shine in the dark.
- *Placement.* Supernatural power above a half. Biome a forest, or Tundra. Any elevation but Ocean. A hamlet without a `river`. The pool is far smaller than a lake of the map and is told only.
- *Variants.* The sky it shows: other stars, tomorrow's sky, or the sky of one night long ago. When it is bright: at the full moon, or at the new. Its mussels: with pearls, or empty since a theft. The seers: a line of them, or one who will not leave.
- *Influence.* Resource: Arcane materials (moonpearls). Ability: Insight +1, in a county that has all looked into it once.

**135. Crystal field** · magical · weight 1 (rare) · note 145
- *Sight.* In the cold barrens the ground of one hamlet bristles with crystal: spikes the height of a person, plates like standing glass and a hill that rings in the wind. The sun on it blinds. A pale flower grows in the lee of the largest.
- *Lore.* It is a winter that set hard and never thawed. It sings the sleepers of the cold to sleep in autumn. Crystal cut from it stays cold in the hand for a year.
- *Placement.* Supernatural power above a half. Biome Tundra or Ice & snow. Any elevation but Ocean.
- *Variants.* The crystal: clear, pale blue or rose. Its forms: spikes, standing plates, or one ringing hill. Its song: in wind only, or at every dusk. The flower: one each year, or a bed of them.
- *Influence.* Resource: Arcane materials (frost-lotus), the pale flower that grows in the lee of the crystal. Quest: the crystal is spreading, a stride a year, towards a village.

**136. Sleeping giant** · magical · weight 1 (rare) · note 146
- *Sight.* A long hill has the plain shape of a person lying down: a shoulder, a hip, a bent knee, and a rock face with a brow and a closed eye. Trees grow on it as on any hill. In a hard frost, mist leaves the rock at the mouth in slow puffs.
- *Lore.* It lay down to rest in the Dawn. Nobody quarries there, and the villages around keep their feasts quiet. It has turned over once, and the river still runs in the bed it made.
- *Placement.* Supernatural power above zero. Elevation Hills. Any land biome. The shape is told, not cut: the height map is not changed.
- *Variants.* How it lies: on its side, on its back, or face down with only a shoulder to see. Its hair, by the biome: pines, birches, or thorn. Its breath: in frost only, or every dawn. The rule: quiet feasts, or no iron driven into the hill.
- *Influence.* Ability: Endurance +1, in a county that takes after its hill: slow, strong and long-lived. Quest: the breath is coming faster.

**137. Ever-autumn wood** · magical · weight 1 (rare) · note 147
- *Sight.* The leaves of one wood are red and gold in every month of the year. They fall and are replaced, and the floor is deep in them. The woods around it keep the seasons.
- *Lore.* A year stopped here to wait for someone. The old come to it near their end. Nothing born in the wood grows old inside it, and nothing can stay.
- *Placement.* Supernatural power above a half. Biome Temperate broadleaf forest or Temperate mixed forest.
- *Variants.* The leaves: red and gold, copper, or white. How they fall: down, or slowly, as if through water. Who comes: the old, or lovers who want one day to last. What the year waits for: a person, or a word.
- *Influence.* Ability: Beauty +1, in a county whose people walk in the wood and keep their looks longer than their neighbours. Quest: the one the year waits for has come, and the first green leaf has shown. Race: Elves.

**138. Silent vale** · magical · weight 1 (rare) · note 148
- *Sight.* In one valley there is no sound. A stream runs without a noise, a shout does not leave the mouth, and birds fly over it and not into it. A step past its edge the world is loud again.
- *Lore.* Something was said here that must not be repeated, and the valley sees to it. Monks of several beliefs have houses at its edge. Deals made inside it are made by hand and are held to be the most binding.
- *Placement.* Supernatural power above a half. Elevation Hills or Mountains. Any land biome.
- *Variants.* The edge: sharp as a wall, or fading over a hundred strides. The one sound that is heard inside: none, a bell, or one's own name. Who lives at the edge: monks, or the deaf of three kingdoms. What was said: a name, a curse, or a promise.
- *Influence.* Wealth: the great bargains of the kingdom are closed inside it, by hand, and the nearest settlement hosts the parties. Quest: what was said here, and who is trying to learn it.

**139. Ship on the mountain** · magical · weight 1 (rare) · note 149
- *Sight.* The hull of a great ship lies on a mountain shoulder, far above any water, with its keel in the heather and its ribs open to the sky. The timber is of no tree that grows within a month's journey.
- *Lore.* There was a flood, or the ship sailed on something that was not water. Shipwrights climb to it to take its lines. Every people of the sea has a tale of the crew, and no two agree.
- *Placement.* Supernatural power above a half. Elevation Mountains. Any land biome. Better in a landlocked kingdom.
- *Variants.* The timber: black, white or red. What is left: bare ribs, a deck, or one mast still standing. The figurehead: a woman, a beast, or cut away. The tale: a flood, or a sea that was not water.
- *Influence.* Ability: Dexterity +1, in a county whose carpenters copy its joints, which no other yard knows. Quest: the log of the ship exists, and it names a harbour.

---

## 6. Deleted wonders

Ten wonders of the research note are not in the catalogue. The number and the name are those of the note.

| Note | Wonder | Why it is deleted |
|---|---|---|
| 3 | Table mountain | Too large for a hamlet, and it needs the land reshaped: a flat-topped block a thousand metres over the forest would have to be stamped onto the height map |
| 11 | Great gorge | Too large for a hamlet: a river a mile below its rim, for days. It also needs the river bed of the height map cut deeper |
| 13 | Cone hills | A duplicate after shrinking: a thousand hills are the wonder, and the few dozen that fit in a hamlet are the tower hills in another shape, on the same rock and in the same biomes |
| 31 | Ring reef | It needs land where the map has ocean: islands in an ocean hamlet with no land beside it. No settlement and no person is in reach of any effect |
| 34 | Soda lake | It needs a lake where the lake rule places none, in a desert. Cut down to pans of brine it is the pink pans, which took its caustic water and its towers of lime as variants |
| 64 | Star dunes | A duplicate after shrinking: one hamlet of dunes is the singing dunes, which took the dune that never moves and the pool at its foot as variants. The lakes between the dunes are lakes in a desert |
| 86 | Mirage flat | A duplicate after shrinking: it lies on the same salt as the mirror flat, which took the towers in the air as a variant |
| 87 | Moonbow falls | A duplicate: it stands where the great falls or the ribbon fall stands, and the white bow at the full moon became a variant of both. Its one rule of its own, far from any city or town, cannot be read before the Prospects |
| 95 | Crater lake | It needs a lake where the lake rule places none, in a mountains county, and a caldera on the height map. A pool small enough to be told only is not this wonder |
| 150 | Titan's ribs | A duplicate after shrinking: miles of arches are the wonder, and one rib cage in a hamlet is the great bones, which took the row of arches and the hut in the skull as a variant |

Of the 17 wonders of the scale "several hamlets", 5 are deleted (3, 11, 13, 64, 150) and 12 are cut down to one hamlet: Fjord (to the mouth of one mountain river), Tower hills, White head, Mirror flat, Great crossing, Flowering desert, Fog shore, Glacier snout, Desert lines, Great tree, Sorcerer's waste and Crystal field. Six more are cut down within their hamlet: Lone rock, Tide island, Sky crater, Storm lake, Round towers and Glowcap deep.

Other changes to fit the map:

- **Water.** Pink pans, Sinkhole wells and Moon pool hold water that is smaller than a lake of the map and is told only. Vanishing stream and Sea cave stream are side streams too small for the rivers of the map, so no river is broken or moved. Storm lake and Floating meadows need a `lake` and stand only where the lake rule has placed one. Glacier snout no longer ends in a lake.
- **Height.** Great falls, Ribbon fall, Rising falls, Lone peak, Spectre ridge, Wind gate and Standing storm read the height map and change nothing. Sky pit, Sky crater, Volcano's throat and Sleeping giant are told and not cut.
- **The shore.** Maelstrom, Blue hole, Iceberg bay and Drowned town stood in an ocean hamlet in the note. Here they belong to the coastal land hamlet they are seen from, as Sea stacks, Tide island and Drowned forest do. The strait of the Maelstrom and the two seas of the Roll-cloud coast are gone: both needed a new test of the coast.
- **Neighbours and later stages.** A rule that read another wonder (Glass field near a sky crater), a settlement (Chalk figure within sight of one) or a far county (Great heads, with basalt some way off) is gone or reads a Field instead. A rule that reads the elevation or the bedrock of a neighbouring county stays: both are known, for the bordering kingdoms too, when a kingdom is Elevated.
- **Resources.** No placement asks for a resource in the hamlet any more. The wonder brings the resource (section 4).
- **Races.** The lore names no race.

---

## 7. Index

The numbers are the entries of section 5. The counts are read off the entries and have not been run against a generated world.

**By kind and weight**

| | Uncommon (3) | Rare (1) | Total |
|---|---|---|---|
| Natural | 45 | 45 | 90 |
| Ancient | 13 | 23 | 36 |
| Magical | 1 | 13 | 14 |
| Total | 59 | 81 | 140 |

The weights sum to 258. Where every type fits, an uncommon type is taken once in 86 wonders and a rare one once in 258.

**By group**

| Group | Entries | Count |
|---|---|---|
| 5.1 Mountain and rock | 1 to 15 | 15 |
| 5.2 Water and coast | 16 to 34, and 140 | 20 |
| 5.3 Cave and underground | 35 to 43 | 9 |
| 5.4 Forest and living | 44 to 56 | 13 |
| 5.5 Desert and steppe | 57 to 66 | 10 |
| 5.6 Ice and cold | 67 to 74 | 8 |
| 5.7 Sky and weather | 75 to 80 | 6 |
| 5.8 Volcanic and thermal | 81 to 89 | 9 |
| 5.9 Ancient remains | 90 to 125 | 36 |
| 5.10 Magical wonders | 126 to 139 | 14 |

**By kind of effect**

| Effect | Count | Entries |
|---|---|---|
| Wealth | 40 | 2, 4, 7, 9, 14, 16, 21, 23, 25, 27, 31, 36, 37, 38, 39, 48, 49, 50, 59, 60, 64, 72, 75, 80, 81, 88, 93, 95, 96, 100, 103, 110, 112, 113, 117, 120, 123, 125, 138, 140 |
| Resource | 62 | 8, 10, 11, 13, 14, 15, 17, 18, 20, 24, 27, 28, 29, 30, 33, 34, 35, 36, 40, 41, 43, 47, 48, 51, 52, 53, 54, 55, 56, 58, 61, 62, 63, 65, 66, 67, 68, 69, 70, 71, 74, 77, 82, 84, 86, 87, 89, 91, 94, 101, 105, 115, 116, 118, 120, 121, 126, 127, 128, 130, 134, 135 |
| Ability | 47 | 1, 3, 5, 6, 12, 19, 22, 26, 31, 32, 42, 44, 45, 46, 57, 73, 74, 76, 78, 79, 83, 84, 85, 90, 92, 97, 98, 99, 102, 104, 106, 107, 108, 109, 111, 119, 122, 124, 127, 129, 131, 132, 133, 134, 136, 137, 139 |
| Quest | 130 | All but 14, 27, 31, 36, 48, 74, 84, 120, 127 and 134, which have two other effects each |
| Race | 39 | 24, 26, 28, 30, 34, 35, 36, 37, 39, 41, 44, 46, 47, 48, 50, 51, 53, 54, 55, 57, 65, 68, 69, 73, 74, 77, 94, 95, 96, 101, 104, 108, 109, 116, 118, 119, 124, 131, 137 (see "By favoured race") |

129 entries have one effect beside the quest hook, 10 have two (14, 27, 31, 36, 48, 74, 84, 120, 127, 134), and one has a quest hook only (114, Glassed fort).

The abilities: Attunement +1 in 11 entries, Insight +1 in 8, Endurance +1 in 6, Dexterity +1 in 5, Agility +1, Presence +1, Beauty +1 and Magic +1 in 3 each, Wits +1 and Might +1 in 2 each, and Endurance −1 in 2 (84 Smoking ground, 129 Sorcerer's waste). All ten abilities are used.

The resources: Stone in 9 entries, Arcane materials in 8, Salt and Wild food & game in 5 each, Gems & pearls and Herbs in 4 each, Fish, Fuel and Reagents in 3 each, Clay, Crystal, Furs & ivory, Gold, Grain, Livestock and Orchard in 2 each, and Dyes, Horses & pack animals, Iron ore, Stimulants & sugar and Timber in 1 each. 21 of the 27 raw resources are used. Not used: Produce, Fibre, Copper ore, Tin, Silver & lead and Spices.

**By favoured race**

The race effect is counted apart from the others: 39 entries have it, beside their other effects.

| Race | Entries |
|---|---|
| Elves | 44 Giant grove, 137 Ever-autumn wood |
| Dwarves | 35 Great cavern, 36 Crystal cave |
| Halflings | 96 Chalk figure |
| Gnomes | 108 Serpent mound, 116 Flint pits |
| Hoarkin | 68 Iceberg bay, 73 Blue ice field |
| Hearthbloods | 69 Ice hills, 74 Warm valley |
| Widegaze | 94 Barrow field, 109 Stag stones |
| Amberbloods | 34 Drowned forest, 46 One-tree wood |
| Brinefolk | 28 Mirror flat, 65 Salt glacier |
| Duskreaders | 57 Singing dunes, 118 Water tunnels |
| Noonfolk | 53 Grass rings, 77 Roll-cloud coast |
| Boughwalkers | 41 Sky pit, 124 Root bridges |
| Shoalfolk | 26 Glowing bay, 54 Mangrove tunnels |
| Swiftborn | 48 Bloodsap trees, 101 Cliff houses |
| Flinchless | 95 Great mound, 131 Stone army |
| Lanternkin | 37 Starlit cave, 50 Firefly wood |
| Stillfaces | 47 Crooked wood, 119 Stone labyrinth |
| Twofold | 30 Boiling river, 104 Great heads |
| Bitterbloods | 24 Blue hole, 39 Sea cave stream |
| Catfolk | 51 Great crossing, 55 Bottle-tree stand |

**By biome**

An entry stands under every biome its placement names. An entry that takes any land biome, with or without a few exceptions, stands in the last row only.

| Biome | Count | Entries |
|---|---|---|
| Ice & snow | 8 | 67, 68, 70, 72, 73, 74, 76, 135 |
| Tundra | 21 | 15, 33, 63, 67, 68, 69, 70, 71, 72, 74, 76, 90, 98, 106, 110, 114, 115, 119, 123, 134, 135 |
| Cold steppe | 19 | 5, 8, 33, 46, 63, 64, 86, 90, 91, 94, 98, 101, 106, 109, 112, 114, 120, 121, 131 |
| Boreal forest | 14 | 15, 33, 34, 38, 46, 47, 71, 72, 76, 110, 114, 115, 119, 123 |
| Cold desert | 26 | 4, 5, 8, 9, 28, 52, 57, 58, 59, 60, 62, 63, 64, 65, 66, 86, 97, 98, 100, 101, 112, 118, 120, 121, 125, 129 |
| Temperate grassland | 25 | 11, 14, 34, 38, 45, 51, 53, 64, 86, 90, 91, 93, 94, 95, 96, 99, 103, 106, 107, 108, 109, 110, 114, 116, 131 |
| Woodland & shrubland | 14 | 5, 11, 14, 25, 38, 48, 90, 91, 96, 99, 101, 106, 112, 114 |
| Temperate mixed forest | 19 | 14, 15, 29, 34, 38, 44, 46, 47, 50, 93, 95, 99, 108, 110, 114, 115, 116, 119, 137 |
| Temperate broadleaf forest | 19 | 1, 2, 3, 14, 29, 34, 37, 38, 47, 50, 93, 95, 96, 99, 108, 114, 116, 127, 137 |
| Temperate rain forest | 8 | 3, 29, 33, 37, 41, 44, 115, 127 |
| Hot desert | 28 | 4, 6, 8, 9, 27, 28, 52, 57, 58, 59, 60, 62, 63, 64, 65, 66, 86, 97, 98, 100, 103, 107, 111, 118, 120, 121, 125, 129 |
| Thorn scrub | 25 | 4, 6, 8, 9, 11, 27, 48, 53, 55, 56, 58, 63, 64, 77, 86, 98, 100, 101, 103, 107, 111, 120, 121, 129, 131 |
| Savanna | 23 | 6, 11, 24, 25, 26, 27, 29, 45, 51, 53, 55, 56, 64, 75, 77, 86, 90, 94, 98, 103, 107, 111, 131 |
| Tropical dry forest | 15 | 1, 2, 24, 25, 26, 29, 30, 39, 41, 55, 56, 75, 104, 107, 111 |
| Tropical rain forest | 16 | 1, 2, 3, 24, 25, 26, 29, 30, 37, 39, 41, 50, 75, 104, 124, 127 |
| Mangrove | 5 | 24, 26, 39, 54, 104 |
| Volcano | 4 | 40, 84, 85, 87 |
| A forest: any of the six | 5 | 35, 45, 49, 78, 134 |
| Any land biome: placed by rock, water, height or a Field | 40 | 7, 10, 12, 13, 16, 17, 18, 19, 20, 21, 22, 23, 31, 32, 36, 42, 43, 61, 79, 80, 81, 82, 83, 88, 89, 92, 102, 105, 113, 117, 122, 126, 128, 130, 132, 133, 136, 138, 139, 140 |

The deserts and the open dry land have the most, and the Mangrove, the Ice & snow and the Temperate rain forest the fewest, as in the research note. The 40 entries of the last row stand in any of them.

---

## 8. Open questions for the user

Decided and not open: the seven rulings of section 1. Everything in sections 2, 3 and 4 is a proposal. The questions below are the ones this document raises or leaves.

**The stage and the model**

1. **Which form of the biomes?** "After the biomes" can mean the estimated biomes of the Detailed stage or the final biomes of the Elevated stage. This document uses the final form and the height map: seven wonders read the height, and a wonder should not stand in a biome its hamlet does not have in the end. The readme says that the Prospects for cities and towns read only the estimated form, so they never depend on the height map. If their score reads the wonders, that sentence no longer holds as it stands. The stage order is not touched: a kingdom is Elevated before it is Planned either way.
2. **How is a resource added?** A hamlet keeps its resources in two forms, `Estimated` and `Final`, both written before the wonder is placed, and a kingdom only gains. Three ways: the wonder carries its resource as its own data, and whoever reads the resources of a hamlet adds it; the hamlet gets a third thing beside its two forms; or the resource rules themselves read the wonder, which would put the wonders before the resources and not after the biomes. Not decided here. The same question holds for what is derived from the resources: the wealth summary of the hamlet, the Prospect score and the potential population.
3. **What is a wonder in the model?** An entity `Wonder` with a type from a list of `model/static`, as a hamlet has a `Biome`, with its drawn variants and its name? Its identity: the hamlet it stands in? Does every type need an icon?
4. **The texts.** Are the *Sight* and the *Lore* of an entry to become the `Description` and the `Lore` of the type, with the variants as data of the type? How does the main race of the kingdom colour the lore: by a sentence per race, or only through the later rewrite by an LLM?

**The effects**

5. **Decided by the user, 2026-12-12: the wealth effect acts on the wealth of the households** of a settlement in the hamlet of the wonder or a neighbouring one, not on the class of the Prospect and not on the Prospect score. Still open: whether it reaches the households of a faction too, and the size (question 7).
6. **A settlement in a neighbouring hamlet of another kingdom.** The neighbouring hamlet of a wonder can lie across a kingdom border. In the Housed stage the bordering kingdoms are Planned, so their wonders are known and the effect can cross the border. A Prospect score cannot read them: the Planned stage needs only the kingdom itself Elevated, and the score counts the land of other kingdoms nowhere. Does the wealth effect stop at the border?
7. **The size of the effects.** The proposal is one size for all: the weights of Comfortable and Rich times 1.5, a resource at an amount of at least 0.5, an ability by 1 point. Are they right, and should a rare wonder give more than an uncommon one?
8. **Abilities: which value, and whose?** An ability is kept twice, fully grown and at the age of the person. Does the effect move the grown value, so that the value at the age follows, or only the value at the age? Does it hold for every person who lives in the county at the start of play, servants and newcomers too? Two entries lower an ability (Endurance −1 at the Smoking ground and the Sorcerer's waste): are effects that take away wanted?
9. **A wonder with nobody in reach.** A wealth effect needs a settlement in the hamlet or beside it, and an ability effect needs persons in the county. Many wonders stand in empty land. Is an effect that reaches nobody acceptable, or should the placement prefer hamlets where it reaches someone? That cannot be known before the Prospects, only guessed from the Prosperity field and the land.
10. **Resources without a fitting variant.** Three entries name a resource that has no variant for the thing: the sky iron of the Sky crater (Iron ore), the old tusks of the Thaw pit (Furs & ivory) and the red resin of the Bloodsap trees (Dyes, written as red dyewoods, the nearest). New variants in `Resource.cs`, or the nearest existing one?
11. **Arcane materials from a wonder.** Six magical wonders give an arcane material, and they stand only where the Supernatural power is above zero, as the resource rules ask. Two natural or ancient wonders (Sky crater, Great bones) give star metal and dragonbone only where the power is above zero, and something plain elsewhere. Is that the wanted rule?
11a. **The race effect: the two parts.** Decided by the user, 2026-12-12: some wonders shift the race probability in their county. Section 4 proposes a county shift of 3 and the last minority place of the kingdom for the favoured race. Is the place in the kingdom wanted, at the cost of the promise of section 3.3 of society-generation.md, and is 3 the right size?
11b. **The race of a wonder: fixed or drawn?** The catalogue names one race per entry, chosen by me from the home biomes of races-basis.md and from nothing in its lore. The other way is a draw per place among the less well represented races that can live in the county, which adds variation and loses the tie between a wonder and a people. Which 39 entries and which races is open either way.
11c. **Does the race show in the lore?** The lore of the catalogue names no race. A wonder that favours a race could say why that people is at home there, by a sentence per entry or through the later rewrite.

**The land**

12. **May an ocean hamlet hold a wonder?** No entry needs one now. Seven wonders lie in the water off a shore (Sea stacks, Tide island, Maelstrom, Blue hole, Drowned forest, Iceberg bay, Drowned town) and are given to the coastal land hamlet. The coast runs along hamlet borders, so on the map they lie in the ocean hamlet beside it.
13. **May a hamlet with a wonder also hold a Prospect?** A hamlet holds at most one Prospect. Some wonders want people on the spot (the Chalk figure, the Tide island, the Wind gate with its mills) and some want none (the Giant grove, the Sorcerer's waste, the Fire crater). Does a wonder bar a Prospect from its hamlet, raise or lower the score of the hamlet and its neighbours, or do neither?
14. **Do the volcanic wonders need the Volcano biome?** A Volcano is one hamlet in about nine kingdoms. Here only the Fire crater needs it. The Smoking ground, the Glass flow and the Lava tunnel take a Volcano hamlet or the bedrock Volcanic arc, and the Geyser basin, the Painted springs, the Mud cauldrons, the Warm valley and the White terraces are placed by the bedrock alone. Is the bedrock enough, or should hot ground be bound to a Volcano hamlet or to its neighbours?
15. **Water and height that are told only.** Three wonders hold water smaller than a lake of the map, two have a side stream that is no river of the map, and the falls, the pits and the towers are told and not cut into the height map. Is "told only" acceptable, or must what a description says always be on the map? If it must, the Great falls, the Rising falls, the Sky pit, the Sky crater, the Sinkhole wells and the Pink pans go to the deleted list.
16. **The Old Realm bridge and the travel network.** The travel network is made in the Settled stage, after the wonders. May a road use the bridge, or is it a ruin beside the roads?

**The count and the list**

17. **The count rule.** Decided by the user, 2026-12-12: a kingdom holds at most one wonder. So the count is one draw per kingdom with a chance (section 2), tuned until the world holds one wonder for every second kingdom. Still open: the chance itself, which has to be measured.
18. **How far apart?** The proposal keeps two wonders of one type at least three kingdoms apart. Is that far enough, and should two wonders of any type also keep a distance?
19. **Is 140 the right size of the list?** With one wonder for every second kingdom, a player who crosses twenty kingdoms sees about ten. A shorter list makes a type recur sooner. A longer one means most types are never seen.
20. **A fair share per biome.** The index shows that the dry open biomes have three times the types of the Mangrove, the Ice & snow and the Temperate rain forest. Does that matter when the count is per kingdom and not per biome?
21. **The deleted list.** Six of the eleven are deleted for their size or for the shape of the land they need, and five as duplicates after shrinking. Should any come back in another form?
22. **The magical share.** 14 of 140 types are magical, with 16 of the 258 points of weight, and all need the Supernatural power, which is zero on nine tenths of the map. Magical wonders will be about one in twenty or fewer. Is that the wanted "few"?
