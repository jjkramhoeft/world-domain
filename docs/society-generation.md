# How the society is generated

This document describes how the map is populated: the races, the potential population, the
factions, the cities, towns and villages, the households and the persons, with their vocations,
their looks, their stats and their skills. It is the specification of the society generation, as
[map-generation.md](map-generation.md) is of the map. The [readme](../README.md) defines
the concepts and holds the names, and the names in this document follow the readme.

These steps are specified and implemented: the
races (section 2), the races of a kingdom with their potential population (section 3), the
factions of a kingdom (section 4), its name (section 4.10) and its coat of arms (section
4.11), the races of a city, a town
or a village (section 5.1), the cities, towns and villages of a kingdom with their persons
(section 5.2) and their names (section 5.3), their households (section 6), the persons of
the households (section 7), the tools of the vocations (section 8.1) and the looks of the
persons (section 9): the portrait components, which are the lists of the reference data
that the looks are picked from, and the draw of the looks of every person (section 9.7),
and the stats of the persons (section 10): their abilities, facets, convictions, height
and weight, the beliefs (section 11): the beliefs of the world, and the belief of a
faction, a household and a person, with the temples and the shrines, and the skills
(section 12): the skills, the skill groups and the grades, what a vocation and a race unlock
and boost, and the grade and the skills of every person, and the needs (section 13): the
weight and the satisfaction of the eleven needs of every person, and its stress.
The rest of sections 8 and 9 holds what is decided and what is still open.

Where this document says "the reference data", it means the lists of `model/static`, each
a type with one value per entry (`Race.All`). The lists are fixed in code, and every value
has its texts. The tests hold the result of the generation as reference hashes; few rules
have a test of their own.

The plans under [plans/](plans/) and the notes under [research/](research/) are dated
records and are kept as they were written. They use the names of their time: the plans
have the names of this document, and in the notes a region is a kingdom, a zone a county
and a patch a hamlet.

Sections 2 and 3 and Appendix A were section 19 and Appendix E of map-generation.md until
2026-11-15. The research notes cite them under those numbers.

## Contents

1. [Overview](#1-overview)
2. [Races](#2-races)
3. [Potential population](#3-potential-population)
4. [Factions](#4-factions)
5. [Cities, towns and villages](#5-cities-towns-and-villages)
6. [Households](#6-households)
7. [Persons](#7-persons)
8. [Vocations](#8-vocations)
9. [Looks](#9-looks)
10. [Stats](#10-stats)
11. [Beliefs](#11-beliefs)
12. [Skills](#12-skills)
13. [Needs](#13-needs)

Appendices: [A. The default races](#appendix-a-the-default-races) ·
[B. Source material](#appendix-b-source-material)

---

## 1. Overview

The society is a layer on top of the map. It reads the map and never changes it: the
biome, the height and the resources of the hamlets, the Prosperity field, the Prospects
and the travel network are its inputs.

| Step | Kingdom generation stage | Status |
|---|---|---|
| Races | none: a list in the reference data | Specified and implemented (section 2) |
| The races of a kingdom and its potential population | Planned | Specified and implemented (section 3) |
| Factions | Planned | Specified and implemented (section 4): a ruling faction, an opposition and lesser factions per kingdom |
| The name of a kingdom | Planned | Specified and implemented (section 4.10): from the kingdom-name generator |
| The coat of arms of a kingdom | Planned | Specified and implemented (section 4.11): from the colors of the ruling faction, the kinds and the figures its lead race holds dear, the kinds of its land, its belief, its vocations, its form and the wonder; the water at its seat, the height of its land and the walls of its form lean the band |
| Cities, towns and villages | Settled; their races and their names Planned | Specified and implemented: the races of a city, a town or a village (section 5.1), which Prospects get one and how many persons live in each (section 5.2), and the name of each (section 5.3). A third of the persons live in the cities, a third in the towns and the rest in the villages |
| Households | Housed | Specified and implemented (section 6): the households of the factions, then the others of the cities, the towns and the villages. Every person of a kingdom lives in one. The wealth of a household of no faction follows the kind of its place, the Prosperity of its Prospect, the wealth of its kingdom and how the land around the place fits the vocation of its head |
| Persons | Peopled | Specified and implemented (section 7): the persons of every household, with name, sex, age, family relations, vocation, looks, stats, grade and skills |
| Vocations | Peopled | The list is in the reference data. Every person gets a vocation by the rule of section 7, in a village with the work of the land at its full share, and with the weight of a vocation leaned by how the land and the trade of the place fit it. A vocation names its resources (section 8). The other rules of a place are decided in part and not specified |
| Tools | none: a list in the reference data | Specified (section 8.1): the tools of each vocation and their emblem weights. The coat of arms of a kingdom draws a tool as its figure (section 4.11) |
| Looks | Peopled; the portrait components none: lists in the reference data | Specified and implemented (section 9): the seven lists of portrait components, and the looks of every person of a household (section 9.7). A child has the skin, eye and hair colors of its father or its mother |
| Stats | Peopled; the abilities, the facets, the convictions and the life stages none: lists in the reference data | Specified and implemented (section 10): the abilities, the facets, the convictions, the height and the weight of every person |
| Skills | Peopled; the skills, the skill groups and the grades none: lists in the reference data | Specified and implemented (section 12): the grade of every person with a vocation, and the skills its vocation and its race give it, each with a rank. No rule reads a skill |
| Needs | none: calculated from the Peopled stage when asked for, and stored by nothing | Specified and implemented (section 13): the weight and the satisfaction of the eleven needs of a person at the start of play, and its stress. No rule of the generation reads them |
| Beliefs | none for the beliefs; Planned, Housed and Peopled for who holds one | Specified and implemented (section 11): the beliefs of the world, the beliefs of a kingdom with their shares, the belief of a faction of the type Belief, of a household and of a person, the holy places and the temples and shrines of the cities and towns. The coat of arms reads the belief of a ruling faction of the type Belief (section 4.11), and no other rule reads a belief yet |

### 1.1 What holds for every step

These rules come from the readme and are decided.

- **Stubs are derived data.** Every gameplay-relevant fact of a city, a faction, a household
  or a person is a pure function of the foundation. The rules of the map hold here too:
  every random choice comes from a hash of (foundation seed, entity identity, purpose),
  and no result depends on the order the kingdoms are generated in.
- **Presentation is authored data.** Descriptions, histories and portraits come from an
  LLM or a diffusion model. They cost to produce, so they are stored as the source of
  truth and are never regenerated or evicted. Authored data must not contradict the Stub.
- **Identity is deterministic.** A settlement (a city or a town), a faction, a household
  or a person is its parent plus a slot index, and each of the four has an identity of its
  own kind (`SettlementId`, `FactionId`, `HouseholdId`, `PersonId`). So a Stub is
  addressable before it is Realised, and played data and authored data can point at it. A
  Stub points at another entity by its identity. An identity says where the entity was
  generated and never changes. The parent of a faction is its kingdom (section 4.2), and
  so is the parent of a city or a town (section 5.2) and of a household (section 6). The
  parent of a person is its household (section 7).
- **Only a small and relevant set is precalculated.** The game supports a very large
  number of persons, cities and towns. Only a small and relevant set of them is generated
  at game start, and more are generated as play progresses. A kingdom is the unit: the
  households and the persons of its cities, towns and villages are made when the kingdom is
  taken to the Housed and the Peopled stage, as Stubs. With the default density that is
  about 1,700 persons a kingdom: all of them, since every person lives in a settlement.

### 1.2 Entity generation states

Settlements, factions, households and persons each have their own generation state. It is
independent of the kingdom generation stage:

```
Stub → Pending → Realised
```

- A **Stub** holds every gameplay-relevant fact of the entity at the start of play, and
  is derived data. For a person: name,
  age, sex, vocation, role, family links, faction membership, home, looks, stats, grade and
  skills.
- **Pending** means the authoring by LLM or diffusion model is in flight. On failure the
  entity returns to Stub.
- **Realised** adds the authored presentation only. For a person: the textual
  description, the history and the portrait.

Text and portrait are tracked separately, so a person can be shown with a description and
a history before the picture arrives. A city can exist with a population count long before
any individual in it is authored.

---

## 2. Races

A race is a people that can live in the world: Northmen, Elves, Dwarves and so on. Races
are needed to generate factions, households and persons.

The races are a list in the reference data: `Race.All` in `model/static/Race.cs`. The
reference data is defined in code and no file loads it (readme, "Reference data"). The list is
expected to change as the game is built, and a race is added or changed by editing the list
(see [adding-a-race.md](adding-a-race.md)). Each race has:

- An **id** and a **name**. The race is a value of `Race`, and generated data
  points at it. A race is in the list once, and every race of the list lives in
  the world: a race is taken out of the game by taking it out of the list.
- Whether it is **human**: a human people or not. The name of a kingdom is drawn from other
  word lists when the lead race of its ruling faction is human (section 4.10). A race that
  does not say so is not human.
- A **name style**: which name model the names of the race are drawn from. There are
  three: Common (British given names and surnames), Exotic (elven) and Dark (dark elven).
  The surname of a house that rules a kingdom comes from the model of its lead race
  (section 4.10), and so do the surname of a household (section 6) and the names of the
  persons of the race (section 7). A
  race that does not say so has the style Common.
- A **frequency for each of the 17 biomes**: how frequent the race is in that biome,
  relative to the other races. 0 means the race does not live there, and so does a biome
  the race does not name.
- A **height modifier**: a factor on the frequencies of the race that depends on the
  height of the land. It can cut a race off at a height or fade it in and out. A race
  without a height modifier lives at every height.
- A **leaning to each of the six types of faction**, from 0 to 3: 3 for the kind of group
  the race forms first, 0 for a kind it never forms. It weighs the race in the draws for
  the type and the lead race of a faction (section 4.4). A race without a leaning leans to
  every type alike, with 1.
- A list of the **races it appreciates** and a list of the **races it hates**: other
  races. To appreciate is to trade with a people, live well beside it or look up to
  it. To hate is to fear it, fight it or hold a grudge against it. The lists run one way:
  the Midlanders appreciate the Halflings whether or not the Halflings appreciate them. A
  race does not list itself, and no race stands in both lists of one race. A race without the lists appreciates and hates no
  race in particular. No rule reads the lists yet: they are meant for the factions of a
  kingdom (section 4).
- A list of **favourite colors**, the dearest first: the ids of colors of the color
  list (section 9.1). They are the colors of its dress, its banners and its goods. The
  colors of a faction are drawn mostly from the favourite colors of its lead race
  (section 4.9). Every id is a color of the reference data. A race without the list has no favourite color.
- Two lists of the **kinds it holds dear**, the dearest first: its favoured fauna and its
  favoured flora, kinds of the lists of map-generation.md section 13.4. They are the
  animals and the plants of its tales, its signs and its coats of arms. A kind need not
  live where the race lives. A list can be empty, and every race names one or more kinds
  that have an emblem. The figure of a coat of arms is drawn mostly from them
  (section 4.11).
- A list of the **figures it holds dear**, the dearest first: things of its tales that
  are no kind of fauna or flora, such as the sun, a mountain or a ship. They are values of
  the list of figures (section 4.11), and they stand beside the favoured kinds in the
  draw of the figure of a coat of arms. The list can be empty.
- Three lists of the **colors of its persons**: the ids of the skin colors, the eye
  colors and the hair colors a person of the race can have, the commonest first
  (section 9.2). A race that lists none of a kind has persons without that component: the
  Noonfolk list no hair color, since they have no hair. The looks of a person are drawn
  from them (section 9.7).
- A **height** and a **build**: the height of a grown man of the race in cm, and the
  weight of a grown person in kg per square metre of its height. The height and the weight
  of a person are drawn around them (section 10). A race that names neither has 172 cm
  and 23.
- A **grown age** and a **lifespan**, in the years of the race: the age at which a person
  of the race is fully grown, which is what 18 is to a human, and the age it lives to,
  which is what 60 is to a human. The age of a person is made from them (section 7). A
  race that names neither has 18 and 60, and a human race cannot name another.
- Its **leanings in the stats** of its persons (section 10): −3 to 3 for the abilities it
  names, −20 to 20 for the facets it names and −20 to 20 for the convictions it names. A
  human race names no ability and no facet. A race that names none leans nothing.
- A **description** and a **lore**. The description says what a person of the race looks
  like: build, skin, hair, eyes, dress and the marks that tell the race apart. The lore
  says where the race comes from and what it tells about itself. No
  rule reads the two texts. Those of the default races are the parts "Appearance" and
  "History and lore" of [races-basis.md](races-basis.md)
  (`model/static/Race.cs`): change them together. The vocations, the tools, the flora, the fauna and the resources carry the
  same two texts (section 8, section 8.1 and
  [map-generation.md](map-generation.md) sections 13.4 and 14).
- Two **texts for its pictures**, `PortraitPrompt` and `FullBodyPrompt`, so that a race
  that exists nowhere else looks the same every time. They are written for the image model
  and not for a reader. The first says what a head-and-shoulders picture shows of every
  person of the race: the head, the face, the ears, the neck and the marks that tell the
  race apart. The second says what a full-body picture shows beyond that: the build, the
  proportions, the limbs and the marks of the body. Both hold only what can be seen, no
  clothes, and no color or hairstyle that differs from person to person: the looks of the
  person say those (section 9). A portrait is drawn from the first and a full-body picture
  from both. A race also says whether its face shows an expression (`ShowsExpression`): all
  do but the Hoarkin and the Stillfaces, whose text for the portrait says that the face is
  still, and a portrait of them says no expression (section 9, "The expression"). No rule reads them. They are in `model/static/Race.cs` only, written from the
  description.

| Parameter | Default |
|---|---|
| Races | 28 (Appendix A) |
| Human | The first seven races (Appendix A) |
| Name styles | Common for 14 races, Exotic for 8, Dark for 6 (Appendix A) |
| Height modifiers | Elves, Dwarves, Hearthbloods, Widegaze and Shoalfolk (Appendix A) |
| Grown ages and lifespans | 18 and 60 for the human races, the Widegaze and the Shoalfolk; one row for each of the other 19 races (Appendix A) |
| Leanings to the types of faction | One row per race (Appendix A) |
| Appreciated and hated races | Two lists per race (Appendix A) |
| Favourite colors | Three or four per race (Appendix A) |
| Heights, builds and leanings in the stats | One row per race (Appendix A) |

The default list was decided on 2026-11-15. It holds:

- 7 human races: Northmen, Midlanders, Saltroad folk, Sunlanders, Grass riders,
  Rainkeepers and Canal folk.
- 5 classic races: Elves, Dwarves, Halflings, Gnomes and Orcs.
- 16 new near-human races: Hoarkin, Hearthbloods, Widegaze, Amberbloods, Brinefolk,
  Duskreaders, Noonfolk, Boughwalkers, Shoalfolk, Swiftborn, Flinchless, Lanternkin,
  Stillfaces, Twofold, Bitterbloods and Catfolk.

All 28 are on. The height does not matter to the races without a height modifier.
[races-basis.md](races-basis.md) describes every race: its looks, its history, its way of
life, its vocations and its factions.

**Human peoples are separate races** (decided 2026-11-14). Race is the only term: there is
no people or culture level under one human race, and the default list has no plain human
race.

**A race has no sub-races** (decided 2026-11-15). A people that differs is a race of its
own in the list.

Open:

- Whether a family can be mixed. A family has one race today, and only its servants can
  be of another (section 6).
- What a race can ask for beyond the biome and the height: coast, river, elevation type,
  bedrock, the Supernatural and Prosperity fields, a town, another race to live among
  (collected in races-basis.md, "What the entries ask for that a race cannot say yet").
- A presence per race, so that a race clusters in some kingdoms. A kingdom holds seven races
  (section 3.3), but the turns spread a minority race evenly over the world.
- Fertility per race. A race has a height and a build since 2026-12-10 (section 10), and
  a grown age and a lifespan since 2026-12-13 (section 7): an Elf family is as large as a
  human one.
- The factors per vocation, the switch for the division of work by sex and whether the
  race keeps slaves. They are decided in section 8 and are not in the reference data yet.

---

## 3. Potential population

Stage: Planned.

The potential population is an estimate of how many persons the land of a kingdom can
feed, for each race of the kingdom. It is not a count of people that exist: cities and
towns come in the Settled stage, and their households and persons in the Housed and
Peopled stages.

A kingdom does not hold every race. It holds its **main races**, the largest by
the plain shares of section 3.2, and its **minority races**, which get their place by turn
(section 3.3). Only the races of the kingdom share its land (section 3.4).

| Parameter | Default |
|---|---|
| Persons per km² at a food supply of 1 and a middling Prosperity | 0.3 |
| Prosperity effect | 0.5 |
| Races per kingdom | 7 |
| Minority races per kingdom | 3 |
| Persons a race needs in a kingdom to take a minority place | 0.5 |
| Share of the kingdom a minority race is lifted towards | 0.05 |

Races per kingdom 28 with no minority races gives every race its plain share.

The inputs are the final form of the kingdom's land hamlets (the Elevated stage,
map-generation.md sections 12 to 14): the height of each hamlet and the biome and resources
calculated with it. The height of a hamlet is its mean height in the height map, not below
0, or the typical height of its elevation type (map-generation.md section 13.1) when no
raster cell centre lies in the hamlet. So the potential population depends on the height
map, unlike the Prospects (map-generation.md section 15). Sections 3.1, 3.2 and 3.4 hold no
random choice. The turns and the draws of section 3.3 use the hash purposes 0x4a01 and
0x4a02.

### 3.1 Capacity of a hamlet

Every land hamlet of the kingdom has a capacity in persons:

```
supply   = clamp(food + 0.2 · fish, 0, 1)        # food: the summary of map-generation.md 14.5; fish: the amount on the hamlet
factor   = 1 + effect · (2 · prosperity − 1)     # prosperity at the hamlet's site, rescaled to 0–1
capacity = area · personsPerKm2 · supply · factor
```

- `area` is the number of hamlet cells of the hamlet times the square of the hamlet grid
  size, in km² (64 km² per hamlet cell at the defaults). Lakes are not taken out.
- `effect` is the Prosperity effect, clamped to 0–1. With the default 0.5 the factor runs
  from 0.5 in the poorest land to 1.5 in the richest. 0 turns the effect off.
- Since 2026-12-17 the Prosperity also bends the food and the fish themselves
  (map-generation.md section 14.1), so rich land holds more persons twice over: by its
  supply and by the factor. The user ruled that the factor stays, to be looked at again.
  Measured on 196 kingdoms, the persons of a kingdom have their 10th, 50th and 90th
  percentile at 784, 1,677 and 3,288, where they had 836, 1,723 and 3,079 before the field
  became flat and bent the food.
- Ocean hamlets have no capacity.

### 3.2 Plain shares of the races

The plain shares say how well a hamlet suits each race. They decide the main races of a
kingdom (section 3.3), and their weights are what the races of a kingdom share a hamlet by
(section 3.4).

On one hamlet the races share the land by their frequency in its biome, each
multiplied by the height factor of the race at the height of the hamlet:

```
weight(r, hamlet) = frequency(r, biome of hamlet) · heightFactor(r, height of hamlet)
share(r, hamlet)  = weight(r, hamlet) / Σ weight(q, hamlet)   over the races q
```

- A negative frequency counts as 0.
- If the sum is 0, no race lives on the hamlet, by its biome or its height. The
  hamlet holds nobody, and its capacity is not handed to another hamlet.
- A race that is not in the list is not in the sum. Its share goes to the other races, so
  adding a race or taking one out changes how the land is shared, not how many persons it
  feeds.
- Only the proportions between the races on one hamlet matter. Doubling every frequency
  of one race doubles its weight against the others everywhere.

So the races compete for the same land.

**The race a wonder favours.** Where the wonder of the kingdom favours a race
([map-generation.md](map-generation.md) section 20.5), the weight of that race is multiplied
by the race shift (3) on the land hamlets of the county of the wonder, before the shares are
taken. This holds for the plain shares and for the shares of section 3.4. The capacity of
the hamlets is not changed, so the other races there give way. A race with the frequency 0
in a biome stays out of it.

**Height factor.** The height modifier of a race is a list of control points
`(height in m, factor)`. A race without one has the factor 1 at every height.

```
heightFactor(r, h):
    points = the control points of r, sorted by height; points at the same height keep the order of the list
    if there are no points:        return 1
    if h < height of the first:    return factor of the first
    a = the last point with height ≤ h
    if a is the last point:        return factor of a
    b = the point after a
    return factor(a) + (h − height(a)) / (height(b) − height(a)) · (factor(b) − factor(a))
```

- The factor runs in a straight line between two points and is constant below the first
  and above the last.
- Two points at the same height make a step: the first holds below that height, the
  second from that height and up. `(200, 0), (200, 1)` is a race that only lives from
  200 m and up. `(200, 1), (200, 0)` is a race that only lives below 200 m.
- `(100, 0), (300, 1)` fades a race in: none below 100 m, half weight at 200 m, full
  weight from 300 m.
- A negative factor counts as 0. A factor above 1 makes the race more frequent at that
  height.

### 3.3 The races of a kingdom

A kingdom holds up to 7 races: 4 main races and 3 minority races.

```
plain(r) = Σ capacity(hamlet) · share(r, hamlet)        # sections 3.1 and 3.2, over the kingdom's land hamlets in key order

M      = the number of races
b      = minority races per kingdom, not above races per kingdom
order  = the races, sorted by hash4(seed, 0x4a01, k, 0), then by k   # k: index of the race in the list
offset = hash4(seed, 0x4a01, −1, 0) mod M
W      = the stride of the turn pattern (below); 6 for 28 races

main races:
    the (races per kingdom − b) races with the largest plain(r) > 0; ties in the order of the reference data

minority place z = 0 … b−1 of kingdom (i, j):
    eligible = the races that are not yet a race of the kingdom and have plain(r) > 0 and plain(r) ≥ 0.5
    turn     = order[(i + W·j + offset + z·⌊M / b⌋) mod M]
    if z = b−1 and the race the wonder of the kingdom favours is eligible:   it takes the place
    else if turn is eligible: turn takes the place
    else if any is eligible: one is drawn, each with the weight plain(r)
    else:                    the place stays empty
```

- **The main races** follow the frequencies and the height modifiers alone: they are the
  races the land of the kingdom suits best.
- **The race a wonder favours** takes the last minority place before the turn does, where
  the kingdom holds a wonder that favours a race (map-generation.md section 20.5) and the
  land feeds half a person of it, with the shift of section 3.2. The other places keep
  their turn. The number of the draw is taken for the place all the same.
- **The turn** is how an under-represented race is boosted: it takes the place by its
  turn, not by its size. It only needs the land of the kingdom to feed half a person of it
  by the plain shares, so it takes no place where it has next to no land.
- **The turn pattern.** The kingdoms where one race has its turn form a lattice: the
  kingdoms with the same `(i + W·j) mod M`. `W` is the number in 1 … M−1 for which the
  shortest step between two such kingdoms is the longest, and the lowest such number. With
  28 races `W` is 6 and the steps are (−2, 5) and (4, 4) kingdoms, about 5.5 kingdoms or
  700 km. Every 6 × 5 block of kingdoms then holds a turn for every race, in each of the three
  minority places. A wonder that favours a race takes the last place from the turn in its
  kingdom: about one kingdom in seven holds such a wonder, so there the turn holds for the
  first two places only.
- **The draw** uses one sfc32 generator per kingdom, seeded with
  `hash4(seed, 0x4a02, i, j)`. It gives one number per minority place, in the order of the
  places, also for a place that is taken by turn. The eligible races are walked in the
  order of the reference data, and the first whose running sum of weights passes
  `u · the sum of the weights` is drawn.
- The order and the offset come from the seed, so two worlds do not share a pattern. They
  also depend on which races are in the list: adding a race or taking one out moves every turn.
- The kingdom is identified by its grid coordinate `(i, j)`. Nothing is read from another
  kingdom, so the result does not depend on the order the kingdoms are generated in.

### 3.4 Potential population of a kingdom

Only the races of the kingdom share its land. A minority race is lifted towards a share
of the kingdom, so that it is large enough to be met.

```
boost(r) = 1                                           for a main race
s(r)     = the share of r in the kingdom when every boost is 1
boost(r) = t · (1 − s) / (s · (1 − t))  if 0 < s < t   for a minority race, t = the minority share (0.05)
           1                            otherwise

weight(r, hamlet) = frequency(r, biome of hamlet) · heightFactor(r, height of hamlet) · boost(r)
share(r, hamlet)  = weight(r, hamlet) / Σ weight(q, hamlet)   over the races q of the kingdom
population(r)    = round(Σ capacity(hamlet) · share(r, hamlet))   over the kingdom's land hamlets, in key order
```

- The result has one entry for every race, in the order of the reference data,
  and says whether the race is a main race or a minority race of the kingdom or not a race
  of it. A race that is not a race of the kingdom has 0.
- If the sum is 0 on a hamlet, none of the races of the kingdom lives there. The hamlet holds
  nobody, and its capacity is not handed to another hamlet or another race.
- The lift is exact for a race that is spread evenly over the kingdom. A race that lives on
  a few hamlets takes those hamlets and stays below the share: the Shoalfolk hold the low
  coast of a kingdom, not a twentieth of all of it. A minority share of 0 turns the lift
  off, and it is clamped to 0–0.9.
- Each race is rounded on its own, half up, so the sum over the races can differ from the
  rounded sum of the capacities by a few persons.

The land hamlets of a kingdom are the hamlets of its counties (map-generation.md section
6.2), so every land hamlet counts in exactly one kingdom.

With the defaults the median kingdom has a potential population of 1,820 and the
range is 35 to 5,940 (measured on 1,079 kingdoms of four seeds on 2026-12-12). Every one of
them holds seven races. The largest race of a kingdom holds 24 % of it in the median kingdom
and 17 to 47 % over all kingdoms, so no race has a majority anywhere. A minority race holds
5.4 % of its kingdom in the median case, and about 110 persons. A race that just misses a
main place and takes a minority place holds more, up to 29 %, so the three minority races
hold 23.5 % of all persons between them. Before the rebalance below, 0.9 % of the capacity
lay on hamlets that hold nobody; this was not measured again.

The density was 0.06 persons per km² until 2026-11-21 and is five times that since. The
parameters that are counted in persons were raised five times with it: the persons a race
needs for a minority place, the persons an opposition needs and the persons per lesser
faction (section 4), the two ranges of the indices people and small (section 4.3) and the
two limits of the name of a kingdom (section 4.10). So the races, the factions and the
names of a kingdom are what they were, and every kingdom holds five times the persons.
Measured on 676 kingdoms, each against itself at the earlier density: the persons of every
race of every kingdom are five times what they were before they are rounded, so the
potential population of each of the 674 kingdoms with persons is exactly five times the
earlier one. In whole persons the kingdoms hold 1,264,947 for 252,980, and a kingdom
differs from five times its earlier whole persons by 10 at most, because the earlier
count rounded each race first. Every kingdom has the same races and the same factions, the
cities and towns the same names, and one kingdom another name: its rounded persons crossed
a limit.

Of all persons 67.6 % are of the seven human races, 18.6 % of the five classic races and
13.8 % of the sixteen new races. By the plain shares it would be 50.1 %, 25.8 % and 24.0 %:
most of the main races are human in most kingdoms, but 77 % of the kingdoms have a main race
that is not human. The largest races are the Sunlanders, the Canal folk and the Midlanders
with 13.5 %, 13.5 % and 13.3 %. The Canal folk are a race of 68 % of the kingdoms, the Elves
of 39 %, the Catfolk of 32 %, the Dwarves of 28 % and each other new race of 9 to 13 %.

**The rebalance of 2026-12-12.** Until then a kingdom held six races, two of them minority
races, and the human races held 83.5 % of all persons: the Canal folk 22 % and the Midlanders
19 %, as a main race of 89 % and 78 % of the kingdoms, while the Elves, the Dwarves and the
Catfolk were a race of one kingdom in ten and next to never a main race. The user asked for
fewer Canal folk, Midlanders and Saltroad folk, somewhat fewer Orcs, more Elves, Dwarves and
Catfolk, and more of the rare races. Two things were changed. `common` was changed for seven
races (Appendix A): a race is a main race where its plain share is among the four largest,
so only its frequency moves it there. And a kingdom got a third minority place: a rare race
gets in by its turn alone, so only more turns bring it to more kingdoms. The measurements of
the sections that follow (the factions of section 4.8, the settlements of sections 5.1 and
5.2, the households, the persons, the looks and the stats) were made before the rebalance,
with other races in the kingdoms, and were not made again;
[kingdom-statistics.md](kingdom-statistics.md) holds those of 200 kingdoms after it.

Before the rebalance, with two minority places, a cluster of 30 kingdoms held all 28 races in
96 % of the cases and 27 in nearly all the others (the 30 kingdoms nearest a kingdom, 432
clusters). With one minority race per kingdom it was about a quarter, whether the kingdom
held five or six races. This was not measured again with three places. The shares per race are in
[races-basis.md](races-basis.md), "Measured shares", and the test of the rule in
[plans/race-caps.md](plans/race-caps.md).

---

## 4. Factions

Stage: Planned. The factions need the kingdom itself only: its land in its final form, its
races (section 3) and its Prospects with their races (section 5.1). Nothing is read from
another kingdom.

A faction is a group of people in one kingdom: a political grouping. Every kingdom with
persons has one **ruling faction**. Some have an **opposition**, and some have **lesser
factions**: guilds mostly. The rule was adopted on 2026-11-19 as proposed in
[plans/kingdom-factions.md](plans/kingdom-factions.md), which holds the test behind it and
what was weighed. Its fits, weights and tables are starting values.

| Parameter | Default |
|---|---|
| Race power | 5 |
| Sharpness | 2 |
| Base fit: Family, Race, Vocation, Belief, Magic, Place | 0.35, 0.12, 0.05, 0.05, 0, 0.10 |
| Tension weights: contest, rough land, rival seat, precious finds, poor land | 0.25, 0.20, 0.20, 0.15, 0.20 |
| Tension an opposition needs | 0.50 |
| Tension jitter | 0.2 |
| Persons an opposition needs | 400 |
| Persons per lesser faction | 750 |
| Most lesser factions | 4 |
| Lowest fit of a lesser faction | 0.75 |
| Lesser jitter | 0.1 |
| Favourite color weight | 4 |
| Other color weight | 0.05 |
| Taken color factor | 0 |
| Color contrast | 0.25 |
| Cleavage and favour | the tables of section 4.6 |
| Index ranges | the table of section 4.3 |
| Leaning of each race to each type | Appendix A |
| Favourite colors of each race | Appendix A |
| Colors | the list of section 9.1 |

The parameters are `Planning.Factions` in the Parameter Set. The leaning is
`FactionLeaning` on each race, and its favourite colors are `FavouriteColors`. The
colors are `Color` of the reference data. The draws use the hash purposes
0x4b01 to 0x4b06.

### 4.1 The types

The type of a faction is what binds its members. Each type rests on a fact of a person.

| Type | Bound by | The fact of a person it rests on |
|---|---|---|
| **Family** | blood and marriage: a house and its household | family links |
| **Race** | a people: one race, its clans and its customs | race |
| **Vocation** | work: a trade, its masters and its monopoly | vocation |
| **Belief** | a faith: a temple, an order, a sect | belief (section 11) |
| **Magic** | the arcane: a college, a circle, a cabal | the supernatural vocations |
| **Place** | a home: a town or a valley that rules itself | home |

**The texts.** Four lists of the reference data hold an `Id`, a `Name`, a `Description`
and a `Lore` for each value of a fixed set: `FactionType` (the six types above),
`FactionForm` (the forms of section 4.2), `SettlementKind` (the city, the town and the
village, section 5.2) and `SettlementTier` (countryside, town, city and capital, section 8). The
lists hold texts only: no rule reads them, and the rules alone decide the type and the
form of a faction and what a place is. One fact of `FactionType` is read: the conviction
the type stands for (section 10). They are what a picture or a text of a faction or
a place is made from. The default description of a type is its line "Bound by" above, and
that of a form its one line in `model/static/FactionForm.cs` ("A ruling house" for
the crown). The descriptions of the kinds of settlement and of the tiers are written in
the defaults: what the place looks like and what life in the tier is like. The lore of
every value is written there too. The lists are in `model/static`.

Arms and crime are not types: a free company and a thieves' guild are bound by work. A
cause is not a type: it is a role, the opposition.

### 4.2 The roles, the forms and the Stub

| Role | Per kingdom | Meaning |
|---|---|---|
| **Ruling** | exactly 1; none in a kingdom without persons | It governs the kingdom |
| **Opposition** | 0 or 1 | It wants the rule, or wants out of it |
| **Lesser** | 0 to 4 | It lives under the ruler: a guild, an order, a circle, a great house, a chartered town, an enclave |

The **form** is the name of a type in a role. It is a label for the authoring and no rule
reads it. It is race-neutral: a crown of the Northmen is a jarldom.

| Type | Ruling | Opposition | Lesser |
|---|---|---|---|
| Family | Crown | House | House |
| Race | Horde, Clan or Hold | Horde, Clan or Hold | Enclave |
| Vocation | Merchant republic | Guild | Guild |
| Belief | Temple state | Sect or Order | Order |
| Magic | Magocracy | Cabal | Circle |
| Place | Free city or Commune | Free city or Commune | Chartered town |

- A Race ruler or opposition is a Horde when `herd · open ≥ max(0.6 · rough, 0.35)`, a
  Hold when `rough ≥ 0.5` and `ore ≥ 0.4`, else a Clan.
- A Place ruler or opposition is a Free city when `urban · trade ≥ 0.35`, else a Commune.
- A Belief opposition is a Sect when `poor > 0.4`, else an Order.

The Stub of a faction holds:

| Fact | Meaning |
|---|---|
| Slot | Its identity is the kingdom and the slot: 0 the ruling faction, 1 the opposition, 2 to 5 the lesser factions. Slot 1 is empty in a kingdom without an opposition |
| Role, type, form | As above |
| Lead race | The race of its leaders. A faction of the type Race holds that race only. Any other faction is open to the races of its seat |
| Seat | A Prospect on show of the kingdom. None in a kingdom without a Prospect on show |
| Kind | The kind of a lesser faction (section 4.7), and the trade of a guild in opposition |
| Vocations | The vocations a guild, an order and a circle gather |
| Ground | What an opposition stands on (section 4.6) |
| Grip | 0 to 1. The ruling faction: 1 − the tension. The opposition: the tension. A lesser faction: its fit |
| Main color | A color (section 4.9): the field of its banner and the cloth of its livery |
| Secondary color | Another color (section 4.9): the device on the banner and the trim of the livery |

The seat of the ruling faction is the capital of the kingdom. The capital is a city,
whatever its Prospect is for (section 5.2).

### 4.3 The indices of a kingdom

The rule reads the kingdom through indices from 0 to 1.

```
ramp(x, low, high) = clamp((x − low) / (high − low), 0, 1)
mean(k)   = the area-weighted mean amount of resource k over the land hamlets, in their final form
listed(k) = the share of the land area where the amount of resource k is 0.25 or more
persons   = the potential population of the kingdom, not rounded (section 3.4)
share(r)  = the persons of race r / persons
```

The area of a hamlet is that of section 3.1. The Prospects are all Prospects of the kingdom
where the row says so, else the ones on show. A harbour is a Prospect on show with a
harbour, or with a river mouth of 8 or more.

| Index | Value | Low | High |
|---|---|---|---|
| grain | ramp of mean(Grain) | 0.17 | 0.45 |
| herd | 0.5 · ramp of mean(Livestock) | 0.33 | 0.53 |
| | + 0.5 · ramp of mean(Horses & pack animals) | 0.22 | 0.40 |
| open | ramp of the share of the land in Cold steppe, Temperate grassland, Savanna, Cold desert, Hot desert, Thorn scrub and Tundra | 0.25 | 0.66 |
| forest | ramp of the share in Boreal forest, the three temperate forests, the two tropical forests, Mangrove and Woodland & shrubland | 0.29 | 0.69 |
| cold | ramp of the share in Ice & snow, Tundra and Boreal forest | 0.1 | 0.6 |
| dry | ramp of the share in Hot desert, Cold desert, Cold steppe and Thorn scrub | 0.1 | 0.6 |
| rough | ramp of the share in Hills counties + 1.5 · the share in Mountains counties | 0 | 0.45 |
| trade | 0.5 · ramp of the best Trade factor of a Prospect on show | 0.5 | 1 |
| | + 0.5 · ramp of the number of harbours | 0 | 4 |
| wealth | 0.5 · ramp of the mean Prosperity factor of all Prospects of the kingdom | 0.20 | 0.80 |
| | + 0.5 · ramp of the number of Rich Prospects on show | 0 | 9 |
| urban | ramp of the number of Prospects on show | 6 | 19 |
| ore | ramp of listed(Iron ore) + listed(Copper ore) + listed(Tin) + listed(Silver & lead) + listed(Gold) + listed(Gems & pearls) + listed(Salt) | 0.02 | 0.21 |
| precious | ramp of listed(Silver & lead) + listed(Gold) + listed(Gems & pearls) | 0 | 0.08 |
| arcane | ramp of the area-weighted mean of clamp((Supernatural − 60) / 40, 0, 1) over the land hamlets, with the Supernatural field at the site of each hamlet | 0.014 | 0.032 |
| people | ramp of persons | 800 | 3,300 |
| small | 1 − ramp of persons | 300 | 1,300 |
| mixed | 1 − ramp of the largest share(r) | 0.24 | 0.32 |
| poor | ramp of the Poor Prospects on show / the Prospects on show; 0 without one on show | 0 | 0.5 |
| uneven | ramp of the highest − the lowest Prosperity factor of the Prospects on show; 0 with fewer than two | 0.35 | 0.89 |

- The lows and highs are parameters. They are about the 10th and the 90th percentile of
  generated kingdoms, so a change to the map parameters can call for new ones. Five were
  set again on 2026-12-17, when the Prosperity field became flat and came to move every
  resource (map-generation.md sections 9.1 and 14.1): the Prosperity of `wealth` (it was
  0.33 to 0.69), `ore` (0.03 to 0.18), `precious` (0 to 0.06), `people` (800 to 3,000) and
  `uneven` (0.1 to 0.5). Measured on 196 kingdoms, the 10th and the 90th percentile are
  0.20 and 0.80 for the mean Prosperity of the Prospects, 0.016 and 0.21 for the ore, 0 and
  0.079 for the precious finds, 784 and 3,288 persons, and 0.35 and 0.89 for the highest
  less the lowest Prosperity. The means of grain (0.17 and 0.43), livestock (0.33 and 0.53)
  and horses (0.22 and 0.40) stayed within their ranges. The range of
  `arcane` is the 25th percentile and about the 95th: the Supernatural field is fine
  grained, so every kingdom has some, and only the upper half counts.
- `city` is 1 when a Prospect for a city is on show, else 0.4. The fits of section 4.7 use
  it.

### 4.4 The ruling faction

The fit of the land for each type as the ruler:

```
fit(t) = base(t) + (1 − base(t)) · land(t)

land(Family)   = 0.5·grain + 0.3·people + 0.2·(1 − rough)
land(Race)     = max(herd·open, 0.6·rough + 0.4·forest·(1 − grain), 0.8·small)
land(Vocation) = trade · (0.4 + 0.6·wealth) · (0.5 + 0.5·urban)
land(Belief)   = 0.5·arcane + 0.15·mixed + 0.3·poor·(1 − trade)
land(Magic)    = 0.8 · arcane³
land(Place)    = max(urban·trade, 0.8·small, 0.7·rough·(1 − people), 0.6·cold)
```

Grain land with many persons gets a house. Open herding land, rough land, forest without
grain and very small kingdoms get a people. Trading towns with wealth get the guilds.
Supernatural land, and poor land off the trade routes, get a faith. Only the most
supernatural land gets the mages. Land with many trading towns, very small kingdoms,
thinly peopled rough land and the cold north get self-rule.

The lead race and the type are drawn together:

```
lean(r, t)   = the leaning of race r to type t / 3                 # Appendix A; a negative leaning counts as 0
weight(r, t) = share(r)^race power · lean(r, t) · fit(t)^sharpness   over the races r of the kingdom and the six types t
(lead race, type) = one draw by weight, with u = toUnit(hash4(seed, 0x4b01, i, j))
```

- The weights are walked race by race in the order of the reference data, and for each race
  type by type in the order Family, Race, Vocation, Belief, Magic, Place. The first whose
  running sum passes `u · the sum of the weights` is drawn.
- The powers go through the deterministic exponential and logarithm. A power of 0 gives 1.
- If every weight is 0, the lead race is the largest race of the kingdom and the type the
  one with the best fit.
- The race power makes the largest race lead in most kingdoms without making it certain.
  The sharpness is how much the land decides: with 1 the leanings decide more, with a high
  number the best fit always wins.

The seat is the Prospect on show with the highest score among those that hold the lead
race (section 5.1). When none holds it, the Prospect on show with the highest score. Ties
go to the first in the order of the Prospects.

### 4.5 The tension

```
typeWeight(t) = Σ weight(r, t) over the races
contest   = ramp(1 − typeWeight(ruling type) / Σ typeWeight, 0.4, 0.9)
rivalSeat = the highest ramp(score(p) / score(best), 0.8, 1) · ramp(km from p to best, 40, 100)
            over the Prospects p on show other than best, the one with the highest score
poorLand  = 0.5·poor + 0.5·uneven

tension = w(contest)·contest + w(rough land)·rough + w(rival seat)·rivalSeat
        + w(precious finds)·precious + w(poor land)·poorLand

there is an opposition when persons ≥ the persons an opposition needs
    and tension + jitter · (u − 0.5) ≥ the tension an opposition needs,   u = toUnit(hash4(seed, 0x4b02, i, j))
```

| Term | What it says |
|---|---|
| contest | The land and the races would as well carry another kind of ruler. A merchant republic in grain land is contested, a crown there is not |
| rough land | Hills and mountains shelter those who do not obey |
| rival seat | A second Prospect nearly as good as the best, and far from it. The distance is between the two Spots |
| precious finds | Silver, gold and gems pay for a rising and are worth one |
| poor land | Poor Prospects, and rich and poor Prospects side by side |

How divided a kingdom is by race is not a term: every kingdom holds seven races, its four main races of about the
same size, so it is nearly the same everywhere. The races decide who opposes, not whether.

### 4.6 The opposition

```
ground(t)    = w(contest)·contest·fit(t)
             + (w(rough land)·rough·favour(rough land, t) + w(rival seat)·rivalSeat·favour(rival seat, t)
              + w(precious finds)·precious·favour(precious finds, t) + w(poor land)·poorLand·favour(poor land, t)) / 2
weight(r, t) = share(r) · lean(r, t) · cleavage(ruling type, t) · ground(t)
(lead race, type) = one draw by weight, with u = toUnit(hash4(seed, 0x4b03, i, j)), walked as in section 4.4
```

- A faction of the type Race is never of the lead race of the ruler: a people does not
  oppose its own ruler as a people. A Magic opposition needs `arcane ≥ 0.3`.
- If every weight is 0 the kingdom has no opposition.
- `cleavage` says which type opposes which ruler:

  | Ruler ↓, opposition → | Family | Race | Vocation | Belief | Magic | Place |
  |---|---|---|---|---|---|---|
  | Family | 3 | 2 | 2 | 2 | 1 | 2 |
  | Race | 2 | 3 | 1 | 1 | 1 | 1 |
  | Vocation | 2 | 1 | 3 | 1 | 1 | 2 |
  | Belief | 2 | 1 | 1 | 3 | 3 | 1 |
  | Magic | 2 | 1 | 1 | 3 | 2 | 2 |
  | Place | 3 | 2 | 2 | 1 | 1 | 1 |

  A crown is opposed by a rival house first, a people by another people, a guild by a
  rival guild, a faith by a sect or by the mages, and a free town by a lord who wants it.
- `favour` says which type each term feeds:

  | Term | Family | Race | Vocation | Belief | Magic | Place |
  |---|---|---|---|---|---|---|
  | rough land | 1 | 2 | 0 | 1 | 0 | 2 |
  | rival seat | 2 | 0 | 2 | 0 | 0 | 2 |
  | precious finds | 2 | 0 | 2 | 0 | 0 | 0 |
  | poor land | 0 | 1 | 0 | 2 | 0 | 2 |

- **The ground** of the opposition is the term with the largest weighted value in the
  tension: contest, rough land, rival seat, precious finds or poor land, the first of them
  in a tie. It is kept so that the authoring knows why the opposition is there.
- **A guild in opposition** has a trade: the kind of the type Vocation with the highest fit
  (section 4.7, without the random part). That kind is then not also a lesser faction.
- **The seat** is the Prospect on show, other than the seat of the ruler, with the highest
  `score · (0.5 + 0.5 · ramp(km from the seat of the ruler, 20, 80))` among those that hold
  the lead race of the opposition. When none holds it, among all the others. In a kingdom
  with one Prospect on show it shares the seat of the ruler.

### 4.7 The lesser factions

```
slots = min(the most lesser factions, ⌊persons / the persons per lesser faction⌋)
for every kind of the table, in its order: value = fit + lesser jitter · (u − 0.5)
the kinds are taken by value, highest first, while value ≥ the lowest fit and a slot is free
```

- `u` comes from one sfc32 generator per kingdom, seeded with `hash4(seed, 0x4b04, i, j)`. It
  gives one number per kind in the order of the table, also for a kind that is not taken.
- A kind is passed over, and the next is tried, when:
  - a lesser faction of its type is taken already, for every type but Vocation;
  - it is the chartered town under a Place ruler, or the circle under a Magic ruler: the
    ruler is that council or that circle already;
  - it is the trade of the guild in opposition;
  - none of the vocations it gathers is on;
  - it is the enclave and the kingdom has no other race than the lead race of the ruler.
- The kinds are a table in the code. The fits read the resources of the land. They should
  read the vocations of the cities and towns once those are drawn (section 8).

| Kind | Type | Vocations it gathers | Fit | Seat resources |
|---|---|---|---|---|
| Merchants' guild | Vocation | Merchant, Shopkeeper, Carter | (0.4 + 0.6·(0.65·trade + 0.35·wealth)) · city | |
| Miners' guild | Vocation | Miner, Quarryman, Smelter | 0.9 · ore | Iron ore, Copper ore, Tin, Silver & lead, Gold, Gems & pearls |
| Smiths' guild | Vocation | Smith, Artificer | ramp(listed(Iron ore), 0.02, 0.08) · (0.5 + 0.5·ramp(mean(Fuel), 0.33, 0.6)) · city | Iron ore |
| Mariners' guild | Vocation | Sailor, Fisher, Shipwright | ramp(harbours, 0, 3) · (0.5 + 0.5·ramp(mean(Fish), 0.28, 0.41)) | Fish; on water |
| Clothiers' guild | Vocation | Weaver, Tailor, Tanner, Leatherworker | (0.5·ramp(mean(Fibre), 0.2, 0.47) + 0.3·ramp(mean(Dyes), 0.03, 0.17) + 0.2·ramp(mean(Livestock), 0.33, 0.53)) · city | Fibre, Dyes |
| Builders' guild | Vocation | Mason, Carpenter | (0.6·ramp(mean(Stone), 0.04, 0.22) + 0.4·ramp(mean(Timber), 0.3, 0.65)) · city · (0.5 + 0.5·urban) | Stone, Timber |
| Salters' guild | Vocation | Salter | 0.9 · ramp(listed(Salt), 0, 0.04) | Salt |
| Caravan company | Vocation | Carter, Merchant, Innkeeper | dry · ramp(mean(Horses & pack animals), 0.22, 0.4) · (0.5 + 0.5·ramp(best Trade factor, 0.5, 1)) | Horses & pack animals |
| Foresters' guild | Vocation | Forester, Hunter, Charcoal burner | 0.9 · (0.5·ramp(mean(Timber), 0.3, 0.65) + 0.5·ramp(mean(Furs & ivory), 0.02, 0.21)) | Timber, Furs & ivory |
| Drovers' guild | Vocation | Herder, Butcher | 0.9 · herd · open | Livestock, Horses & pack animals |
| Apothecaries' guild | Vocation | Healer, Alchemist | 0.4·ramp(mean(Herbs), 0.3, 0.52) + 0.3·ramp(mean(Reagents), 0, 0.015) + 0.3·ramp(mean(Spices), 0, 0.12) | Herbs, Reagents, Spices |
| Victuallers' guild | Vocation | Miller, Baker, Brewer, Innkeeper | (0.5·grain + 0.5·ramp(mean(Orchard), 0.22, 0.56)) · urban · city | Grain, Orchard |
| Goldsmiths' guild | Vocation | Jeweller | precious · (0.5 + 0.5·wealth) · city | Gold, Silver & lead, Gems & pearls |
| Free company | Vocation | Soldier, Guard | 0.5·rough + 0.5·poor | |
| Thieves' guild | Vocation | Thief, Beggar | wealth · urban · (0.5 + 0.5·uneven) · city | |
| Order | Belief | Priest, Scribe, Healer | 0.35 + 0.65 · max(arcane, 0.6·poor) | |
| Circle | Magic | Mage, Alchemist, Seer | arcane | Arcane materials |
| Great house | Family | Noble | 0.8 · (0.6·grain + 0.4·people) | |
| Chartered town | Place | | urban · (0.4 + 0.6·trade) | |
| Enclave | Race | | 0.85 · the highest lean(r, Race) · (1 for a minority race, 0.6 for a main race) over the races of the kingdom other than the lead race of the ruler | |

The merchants have a floor in a kingdom with a city, and the four trades of primary
production (miners, salters, foresters, drovers) a factor of 0.9: merchant guilds came
first and primary production was rarely guilded
([research/faction-generation.md](research/faction-generation.md) section 5). A vocation
that is not in the list is left out of what a kind gathers.

**The lead race** of a lesser faction is drawn among the races of the kingdom, walked in the
order of the reference data, each with the weight

```
share(r) · lean(r, type) · (the minority boost of section 5.1 for a minority race, else 1)
```

- The draws use one sfc32 generator per kingdom, seeded with `hash4(seed, 0x4b05, i, j)`. It
  gives one number per lesser faction, in the order they are taken, and none for an
  enclave.
- If every weight is 0 the lead race is the largest race of the kingdom.
- An enclave is of the race that gave its fit, the first such race in the order of the
  list of races.
- The boost is where the rare races get their factions: a minority race leads nearly half
  of the lesser factions.

**The seat** of a lesser faction is the Prospect on show with the highest pull among those
that hold its lead race, and among all on show when none does:

```
local(p) = the highest amount of a seat resource of the kind on the hamlet of p and its neighbouring land hamlets of the kingdom; 0 for a kind without
pull(p)  = score(p) · (1 + local(p)) · (0.25 if the kind is on water and p has no harbour and no river of 8 or more, else 1)
```

An enclave sits on the Prospect on show, other than the seat of the ruler, where its race
has the most persons on the hamlet of the Prospect and its neighbouring land hamlets
(`local(r)` of section 5.1). It only takes the seat of the ruler when no other Prospect on
show holds its race.

### 4.8 Measured

The generator on 1,154 kingdoms with land (the 17 × 17 kingdoms around (0, 0) of the seeds
`cellgen`, `gameworld`, `atlas` and `ember`), with the default Parameter Set. Every one of
them has persons and a ruling faction.

| Ruling faction | Kingdoms |
|---|---|
| Family: Crown | 42.8 % |
| Race: Horde 8.1 %, Clan 6.3 %, Hold 4.1 % | 18.5 % |
| Place: Commune 10.5 %, Free city 6.1 % | 16.6 % |
| Vocation: Merchant republic | 10.6 % |
| Belief: Temple state | 10.0 % |
| Magic: Magocracy | 1.6 % |

- The type with the best fit rules 43 % of the kingdoms. In the others the leaning of the
  races or the draw decided.
- The lead race is the largest race of the kingdom in 54 % of the kingdoms and a minority
  race in 1 %. Midlanders lead 32 % of the ruling factions, Canal folk 25 %, Saltroad folk
  17 %, Sunlanders 14 %, Northmen 4 %, Rainkeepers 3 %, Orcs 3 % and Grass riders 1 %. All
  other races together lead 10 kingdoms.
- The seat holds the lead race in 99.6 % of the kingdoms. It is the best Prospect of the
  kingdom in 94 % and a Prospect for a city in 80 %.
- 41.7 % of the kingdoms have an opposition: 22 % of those under a Crown, 50 to 67 % of
  those under another ruler. It is a House in 35 % of the cases, a Guild in 19 %, a Sect in
  10 %, a Commune in 9 %, a Free city in 8 %, an Order in 5 %, a Clan in 5 %, a Hold in
  5 %, a Horde in 4 % and a Cabal in 1 %. Its ground is contest in 64 %, rough land in
  20 %, a rival seat in 7 %, poor land in 6 % and precious finds in 3 %. It sits 86 km from
  the seat of the ruler in the median case.
- Lesser factions: none in 24 % of the kingdoms, one in 34 %, two in 24 %, three in 13 % and
  four in 6 %. 60 % of the kingdoms have a guild. Kingdoms with each kind: merchants 21 %,
  enclave 18 %, clothiers 15 %, order 12 %, mariners 10 %, victuallers 10 %, salters 9 %,
  free company 7 %, smiths 6 %, chartered town 5 %, goldsmiths 5 %, thieves 5 %, foresters
  4 %, circle 4 %, miners 3 %, builders 2 %, apothecaries 2 %, great house 2 %, caravan
  company 2 %, drovers 1 %.
- A minority race leads 45 % of the lesser factions, and half of the kingdoms have a
  faction led by a minority race. All 28 races lead a lesser faction somewhere. The human
  races lead 64 % of them, the classic races 19 % and the new races 17 %.
- 53 % of the lesser factions sit on the seat of the ruler: three merchants' guilds in
  four, two mariners' guilds in five, one salters' guild in three and no enclave.
- A kingdom has 1 to 6 factions and 2.8 in the mean: one in 17 % of the kingdoms, two in
  26 %, three in 28 %, four in 18 %, five in 9 % and six in 2 %.

Open:

- Factions that cross kingdoms (a merchant league, a horde; a belief crosses them, section 11), and how factions
  stand to each other across kingdom borders. Both need the bordering kingdoms, so they
  belong to the Settled stage.
- Whether the rule should read the land around each Prospect instead of the whole kingdom,
  which is flat: a kingdom spans many biomes.
- Where the wealth lies: the sources tie the kind of opposition to precious finds near the
  seat or far from it. The rule reads how much a kingdom has, not where.
- Outlaws away from the Prospects: bandits, pirates and cults.
- The kinds of lesser faction as a list in the reference data, and their fits from the
  vocations of the cities and towns (section 8).
- A faction has the households of its leaders (section 6). Who else is a member of a
  faction is open.

Material: [research/factions.md](research/factions.md) holds 48 faction archetypes, the
axes that tell them apart and their relations.
[research/faction-generation.md](research/faction-generation.md) holds how generators and
games compute the kind of ruler of a land, and what decides a ruler, an opposition and
guilds in the scholarship. Every entry of [races-basis.md](races-basis.md) lists the kinds
of group the race forms.

### 4.9 The colors

Every faction has a **main color** and a **secondary color** from the color list
(section 9.1). The main color is the field of its banner and the cloth of its livery, and
the secondary color is the device on the banner and the trim. They are facts of the Stub
and material for the looks (section 9): no other rule reads them.

The colors come mostly from the favourite colors of the lead race, so the factions of
the Northmen run to red, blue and silver. The factions of a kingdom are told apart by their
main color, and the secondary color stands out against the main one. With the default
taken color factor of 0, no two factions of a kingdom share a main color while there are
colors left, so a ruler and its opposition never fly the same banner. Two factions of one
race can still fly each other's colors the other way round: red on gold and gold on red.

```
weight(c) = favourite color weight / k    when c is the k-th favourite color of the lead race, k from 1
          = other color weight            for every other color
lightness(c) = (0.299 · R + 0.587 · G + 0.114 · B) / 255

for the factions of the kingdom in the order of their slots:
    main      = one draw by weight over all colors, with
                weight(c) · taken color factor   when a faction in a lower slot has c as its main color
    secondary = one draw by weight(c) over the colors other than main
                with |lightness(c) − lightness(main)| ≥ color contrast
```

- When no color stands out that much against the main color, the secondary color is
  drawn from all colors other than the main one.
- When no color that is allowed has a weight above 0, the colors that are allowed weigh
  alike.
- The colors are walked in the order of the reference data, and a draw falls on the first
  color where the running sum of the weights passes `u` times the total.
- The draws use one sfc32 generator per kingdom, seeded with `hash4(seed, 0x4b06, i, j)`. It
  gives two numbers per faction in the order of the slots: one for the main color, then
  one for the secondary color.
- A lead race without favourite colors draws from every color alike.
- With no colors in the reference data a faction has no colors, and with one color it
  has a main color only.

The lightness rule is the old rule of the heralds in a plain form: a light device on a
dark field or a dark one on a light field, never red on blue. With the default list and a
lead race with three favourite colors, the main color of the first faction of that race
in a kingdom is a favourite color about seven times in eight: 4 + 2 + 1.33 against
21 · 0.05. A race that leads more factions in a kingdom than it has favourite colors gives
the later ones another color.

Open:

- A tint from the type of the faction: white and gold for a faith, purple for the mages.
- The coat of arms of a kingdom puts a figure on the banner of its ruling faction
  (section 4.11). The other factions have none yet.
- Whether the factions of neighbouring kingdoms should be told apart too. That would read
  another kingdom, which no rule of section 4 does.

### 4.10 The name of the kingdom

Every kingdom with a ruling faction has a **name**: "Western Watson Kingdom", "New Sumerian
State", "Icag". It is the name of the realm of the ruling faction. The name is not
authored. It comes from the kingdom-name generator, as the name of a person comes from the
name generator (section 7), so a kingdom has its name as soon as it is Planned. A kingdom
without persons has no ruling faction and no name.

The generator is a port of the kingdom-name generator of an earlier project, in its
corrected form. [RegionNameGenerator-Reuse.md](RegionNameGenerator-Reuse.md) describes the
original, its defects and the corrections. The code is `WorldGenerator/Names`:
`KingdomNameGenerator` holds the word lists and the rules, and `KingdomNameRules` what a
kingdom gives it.

| Parameter | Default |
|---|---|
| Small kingdom | Fewer than 1,250 persons |
| Large kingdom | More than 2,500 persons |
| Human | A flag on each race: the seven human races (Appendix A) |
| Name style | One per race (Appendix A) |

The two limits are `Planning.Names` in the Parameter Set. The flag is `Human` on each
race and the name style is `NameStyle`. The draws use the hash purposes 0x4b07 and 0x4b08.

**What the generator is given.** Four facts of the kingdom, and nothing from another kingdom:

| Input | Where it comes from |
|---|---|
| Human or not | The lead race of the ruling faction: whether it is human (section 2) |
| Size | The potential population of the kingdom (section 3.4): small below the small limit, large above the large limit, middling between |
| Ruler | A ruling faction of the type Family is a house. A ruling faction of any other type is not |
| Ruling house | The surname of the house, when a house rules |

**The ruling house.** The surname comes from the name generator (section 7): from the
surname model of the name style of the lead race (section 2). So a house of the Midlanders
has a common surname, a house of the Elves an exotic one and a house of the Orcs a dark
one. The draws use one sfc32 generator per kingdom, seeded with `hash4(seed, 0x4b08, i, j)`. A
surname of more than 12 characters is drawn again from the same generator, and the tenth
surname is kept whatever its length.

**The name.** A name is prefix + middle + suffix. The prefix and the suffix can be empty.
Every word has a weight, and a word is drawn by weight from the lists that hold for the
kingdom. The lists with their weights are in `KingdomNameGenerator`.

| Part | List | Words |
|---|---|---|
| Prefix | every kingdom | North, East, South, West, Northern, Eastern, Southern, Western |
| | human | none, New, Neo-, United, Free |
| | not human | none, Old |
| | not human, with a suffix | none, Second, Third, Fourth, Fifth, Sixth |
| | human and large, with a suffix | none, Gran, Grand, Great |
| Middle | every kingdom | none and 305 words: Abbasid, Khmer, Sokoto, Zimshath |
| | human | 53 words: Roman, British, Ottoman, Zulu |
| | not human | 29 words: Eternia, Florania, Ashanti, Xopfand |
| Suffix | every kingdom | Kingdom, Dynasty, Empire, Region, Nation |
| | human | none, Republic, Alliance, State, Union, Territory |
| | human and small | Duchy, Province, Len, County |
| | not human | none, Ground, Sect, Land, land, Khaganate, Sultanate |

The rules, in the order they are applied:

1. The lists of the kingdom are put together: the lists of every kingdom, the lists of the
   human races or of the others, and the small suffixes for a small human kingdom.
2. The suffix follows the ruler. Under a house there is no Republic, Alliance or Union.
   Without a house there is no Kingdom, Dynasty, Empire, Duchy, County, Len, Khaganate or
   Sultanate.
3. The suffix is drawn, then the middle.
4. A name with a suffix gets more prefixes to draw from: the ordinals for a kingdom that is
   not human, and Gran, Grand and Great for a large human kingdom. Then the prefix is drawn.
5. A prefix that starts with the same two letters as the suffix is dropped: no "United …
   Union" and no "Second … Sect".
6. In a name with a suffix, the surname of the ruling house takes the place of the middle
   in three cases of six.
7. The middle can be empty only between a prefix and a suffix: "North Kingdom". Otherwise
   it is drawn again without the empty entry.
8. The parts are joined, a double space becomes one and the ends are trimmed.

- The draws use one sfc32 generator per kingdom, seeded with `hash4(seed, 0x4b07, i, j)`.
  It gives its numbers in this order: the suffix, the middle, the prefix, the ruling house
  (only in a name with a suffix, where a house rules) and the second middle (only when the
  first one may not be empty).
- A draw takes `x = floor(u · total)`, the total being the sum of the weights. The lists
  are walked in the order of rule 1, and the draw falls on the first word where the
  running sum of the weights passes `x`.
- Under a house a human kingdom of middling size has a suffix in 21 cases of 36, so the
  surname of its house is in 29 % of the names.

**What differs from the original.**

- It is the Corrected mode of the reuse doc: the draws are independent, every word has
  exactly its weight, a large kingdom gets the large prefixes and the middle is seldom
  empty.
- The numbers come from sfc32 and the hash of the kingdom, not from the seeded random
  generator of .NET. So a kingdom does not get the name the earlier project gave a seed.
- Rule 2 is new. The original knows nothing about the ruler.
- The surname is used only where a house rules. In the original every kingdom has a ruling
  family.
- The limits are 1,250 and 2,500 persons for 10,000 and 100,000: a kingdom of this world holds
  far fewer persons.
- Ten misspelled words are corrected: Southen, Greath, Bazil, Brazillian, Ethioian, Italin,
  Portugese, Selecuid and Xiognu, and Gran, which had no space after it. Portuguese,
  Seleucid and Xiongnu now stand twice in the list, as Seljuk did, and are twice as likely.

The lists and the rules give the reference names of the reuse doc: the names
of the Corrected mode for the same seeds, apart from the corrected words.

**Measured.** The generator on 324 kingdoms (the 9 × 9 kingdoms around (0, 0) of the seeds
`cellgen`, `gameworld`, `atlas` and `north`), with the default Parameter Set. 323 of them
have a ruling faction, and so a name.

- The lead race of the ruling faction is human in 95 % of the kingdoms.
- 27 % of the kingdoms are small and 22 % are large.
- A house rules 42 % of the kingdoms, and its surname is in the name of 12 %. Two of the
  houses are of a race that is not human, both Orcish with a dark surname. Every other
  surname is a common one.
- 321 of the 323 names are different. The longest has 28 characters.

Open:

- The word lists are those of the earlier project. The middles hold real peoples, dynasties
  and countries (Roman, British, Brazil, Israel) beside invented words and words that are
  no name alone (Later, Central, Golden). Whether real names belong in this world is not
  decided.
- A race is human or not to the generator. Nothing in a name tells an Elven realm from an
  Orcish one, apart from the surname of its house.
- The suffix follows the house only. The other forms of a ruling faction (section 4.2) have
  no words of their own: a Temple state can be a Nation or a State, and a Merchant republic
  is not always a Republic.
- Two kingdoms can get the same name. Telling them apart would read another kingdom, which
  no rule of section 4 does.
- The surname of the ruling house is not a fact of the Stub of the faction. The households
  of the house carry it (section 6).
- The name styles of the default races are a first assignment (Appendix A), and there are
  only three models: the seven human races share one.
- The word lists as lists in the reference data.

### 4.11 The coat of arms

Stage: Planned, after the wonder, the factions and the beliefs.

Every kingdom with a ruling faction has a **coat of arms**: the arms of the realm of that
faction. It reads its own kingdom only. A kingdom without a ruling faction has none, and
neither has one whose ruling faction has no two colors.

A coat holds a field of one or two colors, on it a band or none, and one or three of one
figure or none. It says what is on it and where each part came from, not where a part is
drawn.

| Part | Holds |
|---|---|
| Division, field, second field | How the field is parted, and its one or two colors. The field is the main color of the ruling faction |
| Ordinary, line, its color, its source | The band and its edge; none in a coat without a band |
| Charge, count, its color, its source | The figure: exactly one of a kind of fauna, a kind of flora, a tool, the aspect of a belief, a figure or the type of a wonder. One or three of it, in the secondary color of the ruling faction |
| Blazon | The coat in plain words, computed |

Five lists of the reference data serve it. A new value goes last.

| List | Values |
|---|---|
| `ArmsSource` | Race, Land, Belief, Vocation, Wonder, Form, Water, Height: what gave a part |
| `FieldDivision` | Plain, halved down the middle, halved across, halved aslant, quartered, parted by a chevron |
| `Ordinary` | Bar, upright stripe, slanting stripe, chevron, cross, slanted cross, band at the top, band at the foot, border |
| `OrdinaryLine` | Straight, wavy, saw-toothed, battlemented |
| `Figure` | 42 figures that are no kind, no tool and no symbol. 20 name the forms of faction they fit, and every form has one or more: crown, tower, sword, horse-tail standard, horn, mountain, portcullis, scroll, ship, anchor, guild cup, temple, torch, staff, orb, eye, cauldron, key, bridge, clasped hands. 22 name no form and are there for the races to hold dear: sun, moon, star, river, flame, wave, raincloud, snowflake, salt crystal, signal mirror, lantern, mask, seed jar, gear wheel, horse bow, spear, round shield, legion standard, empty throne, beehive, amber drop, hourglass. A race can also hold a figure of a form dear. Every figure has a description, the text a picture of it is drawn from |

A kind of fauna or flora has an **emblem**: its word on a coat, "stag" for the red deer and
"boar" for "Wild boar and pig" (map-generation.md section 13.4). A kind without one is
never a figure. 146 kinds of fauna and 144 kinds of flora have one, and no two kinds share
a word.

```
1. charge pool   every candidate with a weight and a source
2. layout        one draw by weight
3. charge        one draw by weight from the pool, when the layout has a figure
4. ordinary      one draw by weight, then its line, when the layout has a band
5. colors        field = main color, figure = secondary color; a third color when needed
```

**1. The charge pool.**

```
share(k)  = the land hamlets that hold the kind k in their final form, over all land hamlets,
            a hamlet of the county of the seat counted seat county factor (2) times
favoured  = favoured weight (4) / place            for a kind of fauna at that place of the favoured fauna of the lead race, from 1
          = favoured weight · favoured flora factor (0.5) / place     for a kind of flora
            · home factor (2)                      when share(k) > 0
weight(k) = favoured + land weight (1.5) · share(k) · type weight

weight(f) = favoured weight · favoured figure factor (1) / place     for a figure f at that place of the favoured figures of the lead race
          + form weight (3) / the figures that name the form         when f names the form of the ruling faction
```

| Source | Candidates | Weight |
|---|---|---|
| Race | A kind with an emblem, or a figure, that the lead race of the ruling faction favours | `weight(k)` and `weight(f)` above. A figure has no home factor: the sun lives nowhere |
| Land | Any other kind with an emblem on a land hamlet of the kingdom | `weight(k)` above, without the favoured part |
| Vocation | The tools with an emblem weight above 0 of the vocations the ruling faction gathers | vocation weight (6), shared by their emblem weights |
| Belief | The symbol of the aspect of the belief the ruling faction holds, for a faction of the type Belief | belief weight (8) |
| Form | The figures that name the form of the ruling faction, and that the lead race does not favour | form weight (3), shared alike by all the figures of the form |
| Wonder | The type of the wonder of the kingdom | wonder weight (2) for an uncommon type, three times that for a rare one: the weight of the uncommon rarity over its own |

The type weights: critter 0.3, animal 1, beast 3, monster 6; tree 0.6, flower 0.8, arcane 3,
any other flora 0.25. A beast is on half as many hamlets as an animal and a monster on a
quarter, so their weights make up for it.

The candidates are walked in this order: the fauna, the flora, the tools, the symbol, the
figures, the wonder, each list in the order of the reference data.

**2. The layout.**

| Layout | Weight | Example |
|---|---|---|
| Plain field, one figure | 40 | Blue, a gold stag |
| Plain field, a band and one or three figures | 20 | Green, a white saw-toothed chevron between three yellow vultures |
| Plain field, three of one figure | 15 | Silver, three red moose |
| Parted field, one figure | 15 | Halved across Saffron and silver, a crimson war elephant |
| Plain field, a band alone | 7 | Red, a white saw-toothed bar |
| Parted field alone | 3 | Quartered Crimson and tan |

- With an empty pool the layout is drawn among the two without a figure.
- Where the list of colors holds no third color, it is drawn among the two that need none.
- Where neither is possible the coat is the plain field alone.
- A band has three figures beside it with a chance of 0.5, and one otherwise.

**4. The ordinary.** The land leans the kind and then the line.

```
water  = the seat of the ruling faction lies on a coast, a harbour, a river mouth,
         or a river of great river (30) hamlets drained or more
height = rough share (0.25) or more of the land hamlets lie in counties of hills or mountains
walls  = the form of the ruling faction is a hold, a merchant republic, a free city or a chartered town

weight(kind) = 1 · water lean (4)   for a bar, a slanting stripe and a band at the foot, with water
                 · height lean (4)  for a chevron, with height
weight(line) = straight line weight (4)                       straight
             = water lean with water, else plain line weight (0.3)     wavy
             = height lean with height, else plain line weight         saw-toothed
             = wall lean (3) with walls, else plain line weight        battlemented
```

The source of the band is the lean that took, the line before the kind: Water for a wavy
line with water, Height for a saw-toothed line with height, Form for a battlemented line
with walls; else Height for a chevron with height, Water for a bar, a slanting stripe or a
band at the foot with water. A band nothing leaned to has no source.

Nearly every seat lies on a navigable river, so a navigable river is not water here, and
few seats lie in hills, so the height is read from the whole kingdom.

A parted field has no band. Its division is one of the five that part a field, alike, by
the number the band would have taken.

**5. The colors.** No color of a faction changes. A third color is drawn by the weights of
section 4.9 over the favourite colors of the lead race, among the colors that are neither
the main nor the secondary color:

- the color of a band stands out against the main color by the color contrast of section
  4.9: the band lies on the field,
- the second color of a parted field under a figure stands out against the secondary
  color the same way, and is field color distance (0.3) or more from the main color, so
  that a field is not yellow beside saffron. The distance of two colors is that of their
  red, green and blue over the distance from black to white,
- the second color of a parted field without a figure is the secondary color,
- when no color stands out, or none is far enough, that demand is dropped.

So a light part lies on a dark one or a dark one on a light one by construction, and
nothing is drawn and thrown away.

**The draws.** One sfc32 generator per kingdom, seeded with `hash4(seed, 0x5001, i, j)`.
It gives six numbers whatever the coat, in this order: the layout, the charge, the count
beside a band, the ordinary (or the division), the line, the third color. A weighted draw
falls on the first candidate where the running sum of the weights passes `u` times the
total.

**The blazon** is plain language from the names of the reference data: the names of the
colors, the emblem of a kind, the name of a tool, a figure or a wonder, the symbol of an
aspect. The count is said and the place is not: "Blue, a white wavy bar between three gold
ships".

**The picture** of a coat is no fact of the model. `Portraits` makes it on ComfyUI from the
coat, as it makes a portrait (section 9): the image style of the world, a shield seen
straight on against the image background, the field, the band, the figure with its count
and its color, and the description of the figure, word for word, so that an invented kind
looks the same on every coat; the symbol of an aspect has no description and is said by
its word alone. Three of a figure without a band stand two above and one below; three of a
tall figure (a sword, a horse-tail standard, a legion standard, a torch, a staff, a key, a
spear, and every tool) stand upright side by side; three beside a band are set around it. The seed of the picture follows from the world seed and the
kingdom, with the purpose 0x7b04.

**Measured** on 2026-12-13 over 200 kingdoms, the 50 of
[kingdom-statistics.md](kingdom-statistics.md) from each of four seeds:

- Every kingdom has a coat. 182 have a figure: 117 from the race (64 %), 42 from the land
  (23 %), 9 from the form, 9 from the wonder and 5 from the belief. 90 are fauna, 38
  flora and 40 a figure of the list of figures, 31 of those from the race.
- 95 different figures. The commonest are the stag (12), the lion (11), the wolf and the
  gold-digging ant (7): no figure is on a tenth of the coats.
- Before the races had favoured figures the race gave 58 % and the land 25 %, and 19
  coats had a figure of the form.
- A kingdom holds 90 kinds of fauna and 103 kinds of flora with an emblem, and 505 of the
  564 favoured kinds of fauna of the lead races live in their kingdom.
- 49 coats have a band: water gave 12, height 8, the form 2, and 27 have no source. 64
  kingdoms count as water and 45 as high land.
- Two of the 200 coats have the same blazon, and no two neighbouring kingdoms do.
- Six coats of the default seed were made on ComfyUI, one of each layout. Each picture
  held the colors, the count, the band and the division of its blazon.
- Two coats with a favoured figure were made after them. "Red, a silver star" held.
  "Yellow, three red spears" first came out with four spear heads: three long things do
  not sit two above and one below. With the three side by side it held.

Open:

- Two kingdoms can bear the same coat. Telling them apart would read another kingdom.
- The other factions, the settlements, the ruling families and the player have no coat.
  A family would difference the coat of its kingdom, which is the first rule that reads
  another coat.
- A tradition per race: a shield shape, or a clan mark or colors alone in the place of
  full arms. Every race is treated alike.
- No helm, crest, supporters or motto, no canting on the name, no marshalling: they wait
  for a rank, a name with a meaning and links between families.
- The favoured kinds and figures of the races are a first reading of the lore (Appendix A).
- A long figure beside a band: three of them are still "set around the band".
- A favoured figure can look like the symbol of a belief: the sun of the Noonfolk and the
  sun disc of an aspect. The source of the figure says which it is.
- `Kingdom.Color` is still not generated. The main color of the ruling faction is the
  natural value.

Material: [research/heraldry-coat-of-arms-generation.md](research/heraldry-coat-of-arms-generation.md)
and [plans/coat-of-arms.md](plans/coat-of-arms.md).

---

## 5. Cities, towns and villages

Stage: Settled. The races of a settlement are worked out in the Planned stage
(section 5.1), and so is its name (section 5.3). Which Prospects get a settlement, and
how many persons live in each, is section 5.2.

A settlement is a city, a town or a village: an actual place of people on a Prospect. The
Prospects are the map's answer to where a settlement can lie (map-generation.md
section 15). A kingdom has 20 Prospects for cities and towns by default, of which up to 4
are for cities, and one Prospect for a village for every 75 persons: 25 in the mean
kingdom. A settlement stands on every Prospect on show, and on no other. A third of the
persons of a kingdom live in its cities and a third in its towns, and the villages take the
rest, so nobody lives outside a settlement.

The villages were added on 2026-12-06, with the thirds, as planned in
[plans/villages.md](plans/villages.md). Until then a tenth of the persons lived in the
cities, a tenth in the towns and the rest on the land as a count per race. The villages had
a share of their own until 2026-12-11, and the persons that the three shares left out lived
outside the settlements; since then the villages take the rest, and there is no village
share.

Open:

- What a settlement holds beside its name, its persons and their races. Its households
  are those of section 6. Its vocations as a place are open (section 8).
- Whether a Prospect for a city or a town that is not on show gets one later, as play
  progresses. Its slot is kept free for it (section 5.2), and it has its name already
  (section 5.3).
- Roads to the villages. The travel network connects the cities and towns only
  (map-generation.md section 16).

### 5.1 The races of a city, a town or a village

Stage: Planned. The races are worked out for every Prospect of the kingdom, on show or not,
so a settlement takes them from its Prospect. They need the kingdom itself only.

| Parameter | Default |
|---|---|
| Races per city | 5 |
| Races per town | 4 |
| Races per village | 3 |
| Minority boost | 5 |
| Hinterland share | 0.02 |

A settlement holds races of its kingdom only: the largest around its Prospect, and a
last one that is drawn with the minority races of the kingdom weighted up. For a city and
a town the list is the races of the place. For a village it is the races the village is
open to: a village then lists the races that live in it (section 5.2).

```
local(r)  = Σ capacity(hamlet) · share(r, hamlet)   # section 3.4, over the Prospect's hamlet and its neighbouring land hamlets of the kingdom
weight(r) = local(r) + hinterland share · population(r)        # population(r) of section 3.4, not rounded
n         = races per city, races per town or races per village, by what the Prospect is for

main races: the n − 1 races of the kingdom with the largest weight(r) > 0; ties in the order of the reference data
last race:  one is drawn among the other races of the kingdom with weight(r) > 0, each with
            weight(r) · (minority boost if r is a minority race of the kingdom, else 1)
```

- The draw uses `u = toUnit(hash4(seed, 0x4a03, I, J))`, with `(I, J)` the root cell of the
  Prospect's hamlet. The races are walked in the order of the reference data, as in section
  3.3.
- The result is the list of races, the largest first and the drawn one last.
- The hinterland share lets a race of the kingdom that does not live near the Prospect into
  the city or town. With 0 a city or a town only holds races of its own hamlets.
- A minority boost of 1 gives the minority races no advantage, and 0 keeps them out of the
  last place.
- With `n` 0 the city or town holds no race. It never holds more races than its kingdom.

With the defaults every city Prospect holds five races and every town Prospect four
(measured on the same 1,079 kingdoms: 3,652 Prospects for cities and 17,612 for towns). A
minority race is in a city or a town on show of its kingdom in 97 % of the cases, and in
half of them in the median case. A cluster of 30 kingdoms holds all 28 races in its cities
and towns on show in 90 % of the cases.

A Prospect for a village is open to three races with the defaults. A village holds
3 races in the median case and never fewer than 1; 0.3 % hold one race only (measured on
5,006 villages of 196 kingdoms).

How many persons a settlement holds, and how many of each race, follows in section
5.2.

### 5.2 The cities, towns and villages of a kingdom

Stage: Settled. The rule needs the kingdom itself only: its Prospects on show with their
races (section 5.1) and their names (section 5.3), its potential population (section 3.4)
and the seat of its ruling faction (section 4.4). Nothing is read from another kingdom, and the rule holds no random
choice. The rule of the cities and towns was adopted on 2026-11-20 as planned in
[plans/cities-and-towns.md](plans/cities-and-towns.md). The villages and the thirds were
added on 2026-12-06 as planned in [plans/villages.md](plans/villages.md). The two plans
hold what was measured and what was weighed.

| Parameter | Default |
|---|---|
| City share | ⅓ |
| Town share | ⅓ |
| Rank exponent | 1 |

The parameters are `Settlement` in the Parameter Set.

In the Settled stage the potential population of a kingdom becomes its persons. A third of
them lives in its cities, a third in its towns and the rest in its villages.

**Which Prospects get a settlement.**

```
capital = the Prospect on show that is the seat of the ruling faction (section 4.4)
city    = the capital, and every other Prospect on show that is for a city
town    = every other Prospect on show that is for a town
village = every Prospect for a village             # all of them are on show
```

- A Prospect that is not on show gets no settlement.
- The capital is a city whatever its Prospect is for. The best place of a kingdom is a
  Prospect for a town when it lies one hamlet from the border hamlets
  (map-generation.md section 15.5), and such a Prospect is the capital in about one kingdom
  in five. Its races are still those of its Prospect (section 5.1), so such a capital
  holds up to four races.
- A faction never sits on a Prospect for a village (section 4.4 reads the Prospects for
  cities and towns only), so the capital is never a village.
- A kingdom without persons has no ruling faction and so no capital.

**The rank of the cities and towns.** The cities and towns of a kingdom are ranked together:

```
order     = the capital, the other cities, then the towns
            # the other cities and the towns each in the order of the Prospects (map-generation.md section 15.5): the best score first
rank(s)   = 1, 2, 3 … in that order
weight(s) = rank(s)^(−rank exponent)
```

- With the default exponent of 1 the weight is exactly `1 / rank`: the rank-size rule. An
  exponent of 0 gives every weight 1, and a negative one counts as 0. Any other exponent
  goes through the deterministic exponential and logarithm: `exp(−exponent · ln(rank))`.
- The towns continue the ranks of the cities. In a kingdom with three cities the first town
  has rank 4, so the towns of a kingdom differ less in size than its cities do.
- The villages do not share by rank. Their ranks follow the towns, the village with the
  most persons first (see "The persons of the villages").

**The persons of the cities and of the towns.**

```
P = Σ population(r)                          # section 3.4, each race rounded

whole(share)   = ⌊share · P + ½⌋
pool(share, n) = 0                           if n = 0 or share = 0
                 max(whole(share), n)        otherwise

cityPersons = pool(city share, the number of cities)
townPersons = pool(town share, the number of towns)
if cityPersons + townPersons > P:   cityPersons = min(cityPersons, P),  townPersons = P − cityPersons
```

- Each share is clamped to 0–1. If the two sum to more than 1, both are divided by the sum.
- In a kingdom without a village the shares are first scaled to sum to 1 (see "The persons
  of the villages"), and the towns take `P − cityPersons`.
- The pool is never smaller than the number of places that share it, so that no city or
  town stands empty. This lifts a pool only in a kingdom with very few persons per place.
- A share of 0 leaves the cities, or the towns, standing with nobody in them.

The cities share `cityPersons` by their weights, and the towns `townPersons` by theirs:

```
quota(s)   = pool · weight(s) / Σ weight          over the cities, or over the towns
persons(s) = ⌊quota(s)⌋
the persons left in the pool go one each to the largest remainders quota(s) − ⌊quota(s)⌋; ties to the lower rank
then, by rank: a place with nobody takes one person from the place of its kind with the most persons
               (ties to the lower rank), as long as that place holds two or more
```

- A kingdom with fewer persons than places fills the lowest ranks first, one person each,
  and the last places stand empty.

**The races of a city or a town.** Its persons are shared between the races of its
Prospect by the weights of section 5.1. A race is never placed beyond the persons it has
in the kingdom.

```
left(r) = population(r)                           # section 3.4, rounded; before the first city

for each city and town s, by rank:
    list     = the races of its Prospect (section 5.1), in their order
    w(r)     = weight(r) of section 5.1           # local(r) + hinterland share · population(r)
    quota(r) = persons(s) · w(r) / Σ w            over the races of the list
    n(r)     = min(⌊quota(r)⌋, left(r))
    while persons(s) > Σ n:
        one more person to the race of the list with left(r) > n(r) and the largest quota(r) − n(r); ties to the first in the list
        if the list has no such race: the rest goes to the other races of the kingdom, the one with the
        largest left(r) first, ties in the order of the reference data. They join the list at its end
    left(r) = left(r) − n(r)
```

- Without a cap this is the largest remainder again. In a small place a race of the list
  can hold nobody: the list says which races the place is open to, the persons say who
  lives there now.
- A race from outside the list only enters when a city or a town asks for more of a race
  than the kingdom has.

**The persons of the villages.** The villages come last, and they take the persons the
cities and towns leave. They do not share a pool by rank: every race gives the villages
its part, and the villages that are open to the race share it by the weight of the race
around each. So a village holds the persons that live around it.

```
take(r) = left(r)                                  # after the last town: every person left

for each race r with take(r) > 0, in the order of the reference data:
    open     = the villages whose Prospect lists r (section 5.1)
    w(v)     = weight(r) of section 5.1 at the Prospect of v           for v in open
    if Σ w = 0: every village, with its w(v); if that is 0 too, every village with 1
    n(v, r)  = the largest remainder of take(r) over the villages, by w(v); ties to the first in the order of the Prospects
    left(r)  = left(r) − take(r)

persons(v) = Σ_r n(v, r)
then, in the order of the Prospects: a village with nobody takes one person from the village with the most
     persons, of the race that village holds the most of, as long as that village holds two or more

rank(v) = the ranks after the towns, the village with the most persons first; ties in the order of the Prospects
```

- The villages take every person the cities and towns leave, so nobody lives outside a
  settlement, whatever the shares.
- A kind that has no place in the kingdom leaves its share to the villages. A kingdom
  without a town has a third of its persons in its cities and two thirds in its villages.
- A kingdom without a village has its cities and towns take every person: the city share
  and the town share are scaled to sum to 1 (a kind without a place gets 0, and where both
  are 0 the kinds with a place share equally), the cities take theirs, at least one person
  each and never more than the kingdom holds, and the towns take the rest. The default
  density gives every kingdom with persons a village (map-generation.md section 15.7), so
  this holds only when the Prospects for villages find no hamlet.
- A race that no village is open to still lives in the villages: it joins the list of the
  villages it is placed in, at the end. This holds 0.1 % of the persons of the villages.
- A village lists the races that live in it: those of its Prospect in their order, then
  any other. A race of the Prospect that places nobody in the village is not in its list.
- Every person of the kingdom is counted once: for every race,
  `population(r) = the persons of r in the cities, the towns and the villages`.

**The Stub** of a settlement holds:

| Fact | Meaning |
|---|---|
| Slot | Its identity is the kingdom and the slot. The slot is the index of its Prospect among the Prospects of the kingdom (map-generation.md section 15), so the slot of a Prospect that is not on show stays free |
| Name | The name of its Prospect (section 5.3). No other settlement of the kingdom has it |
| Kind | City, town or village |
| Capital | Whether it is the capital of the kingdom |
| Hamlet | The hamlet of its Prospect |
| Rank | Its rank in the kingdom, from 1 |
| Persons | How many persons live in it |
| Races | The persons of each race. A city or a town: in the order of the races of its Prospect. A village: the races that live in it |

The result of a kingdom is its settlements by rank.

With the defaults 33.3 % of all persons live in cities, 33.1 % in towns and 33.5 % in
villages, and nobody outside a settlement (measured on 196 kingdoms: the 7 × 7 kingdoms
around (0, 0) of the seeds `cellgen`, `atlas`, `ember` and `tide`, with 361,482 persons).
A kingdom has 3.0 cities, 9.6 towns and 25.5 villages on average. Every kingdom with persons
has a capital and a village, and 5 of the 196 have no town. No city, town or village
stands empty.

| Persons | Lowest | 5 % | Median | 95 % | Highest |
|---|---|---|---|---|---|
| A kingdom | 91 | 637 | 1,723 | 3,516 | 4,639 |
| The capital | 30 | 152 | 314 | 563 | 742 |
| Another city | 41 | 62 | 125 | 249 | 371 |
| A town | 10 | 26 | 56 | 127 | 332 |
| A village | 1 | 10 | 22 | 45 | 119 |

The kinds overlap. In 65 % of the kingdoms the largest town is larger than the smallest
city, and in 74 % the largest village is larger than the smallest town: with equal shares
ten towns hold as many persons as three cities, and 25 villages as many as ten towns. A
minority race has a person in a village of its kingdom in 98 % of the cases. The villages
of a biome hold the share of the village persons that the biome holds of all persons, to
within a point or two (map-generation.md section 15.7).

### 5.3 The name of a city, a town or a village

Stage: Planned. The name is worked out for every Prospect of the kingdom, on show or not,
as the races of section 5.1 are. A village is named as a town is: where this section says
town, a village is meant too, and the Prospects for villages are named after those for
cities and towns, so adding the villages changed no name of a city or a town. So a city or a town takes its name from its Prospect, and
a Prospect that gets a city or a town later has its name already. The rule needs the kingdom
itself only: its Prospects, the estimated biome and resources of their hamlets, the races
of each Prospect and the factions of the kingdom. It was adopted on 2026-11-20.
[research/city-and-town-naming.md](research/city-and-town-naming.md) holds the sources and
the rule it proposed, and [city-and-town-names.md](city-and-town-names.md) what the words
of each race are built from.

Every Prospect has a **name**: "Jarlhavn", "Khar Nuur", "Qasr Mehret", "Temple Abbey". The
name is not authored. It comes from the city and town name generator, as the name of a
kingdom comes from the kingdom-name generator (section 4.10). The code is
`WorldGenerator/Names`: `SettlementNameGenerator` draws and joins a name,
`SettlementNameLexicons` holds the words of each race, and `SettlementNameRules` what a
Prospect gives the generator.

A name is a **first part** and a **place word**: Jarl + havn, Khar + Nuur, and Qasr +
Mehret with the place word in front. The place word says what kind of place it is, and the
first part tells it from the other places of its kind. Two things decide the name:

- The **race** that names the place gives the words: its first parts and its place words.
- The **site** of the Prospect gives the class of the place word: a harbour, a ford, a
  hill, a city or a town.

The rule has no parameters in the Parameter Set. Its numbers are constants of the code:

| Constant | Value |
|---|---|
| Navigable river | 8 hamlets drained and up (map-generation.md section 15) |
| River to ford | 2 hamlets drained and up, below navigable |
| Meeting of rivers | The smaller branch drains 4 hamlets or more |
| Market | A trade factor of 0.9 or more |
| Length of a name | 4 to 24 characters |
| Draws for one Prospect | 20 at most |
| Longest surname | 8 characters, in 10 draws at most |

**The race that names the place.**

```
capital:          the lead race of the ruling faction (section 4.4)
any other place:  one of the races of its Prospect (section 5.1), drawn with weight(r) of section 5.1
```

- The capital is the Prospect that is the seat of the ruling faction.
- The races are walked in the order of the list of the Prospect, and the draw falls on the
  first race where the running sum of the weights passes it. Where no race has a weight
  the first race of the list names the place.
- So the largest race around a Prospect names most of its places, and a small race names a
  few: the names of a kingdom come in layers, as the names of a land with several peoples
  do.
- A Prospect without a race is named from the lexicon of the Common name style (see "A
  Prospect without a race").

**The site classes.** A Prospect holds every class whose condition is true. Its kind adds
one more: Fort for a city, Farm for a town or a village. The classes read the facts of the Prospect, the
estimated biome and resources of its hamlet (as the Prospect itself does, map-generation.md
section 15), the elevation type of its county and the factions that sit on it.

| Class | Condition | Weight |
|---|---|---|
| Mouth | The largest river mouth on the hamlet is navigable | 6 |
| Haven | The hamlet has a harbour | 5 |
| Shore | The hamlet is on the coast and has no harbour | 3 |
| Landing | The hamlet holds the head of navigation | 4 |
| Meeting | A meeting of rivers | 4 |
| Ford | The largest river on the hamlet is one to ford | 3 |
| Bridge | The largest river on the hamlet is navigable | 3 |
| Mere | The hamlet has a lake | 4 |
| Hill | The county is Hills or Mountains | 3 |
| Wood | The biome is Boreal forest, Woodland & shrubland, one of the three temperate forests, one of the two tropical forests or Mangrove | 2 |
| Field | The biome is Cold steppe, Temperate grassland or Savanna | 2 |
| Waste | The biome is Ice & snow, Tundra, Cold desert, Hot desert or Thorn scrub | 2 |
| Salt | Salt is listed on the hamlet: an amount of 0.25 or more | 4 |
| Delve | The hamlet has a listed deposit of iron ore, copper ore, tin, silver and lead, gold, or gems and pearls | 4 |
| Shrine | A faction of the type Belief sits on the Prospect | 5 |
| Market | A faction of the type Vocation or Place sits on the Prospect, or its trade factor makes a market | 4 |
| Fort | The place is a city: the capital, or a Prospect for a city | 4 |
| Farm | The place is a town or a village | 4 |

- The rarer and the more telling a fact is, the more it weighs. A town with a harbour is
  named for the harbour in 5 cases of 9, where its race has words for both.
- Volcano gives none of Wood, Field and Waste.

**The lexicon of a race.** A lexicon is one or more **tongues**: the Dwarves have the
hold's own name and the gate name, the Orcs orcish, the names of the legion and plain
names. A tongue holds:

| Part | Meaning |
|---|---|
| Weight | How often the tongue is drawn among the tongues of its lexicon |
| Listed first parts | Words that are written as they stand: "Hrafn", "Temple", "Khar" |
| Syllables | How a first part is coined: one first syllable, some middle ones (a least and a most) and one last one where the tongue has last syllables. A mirrored tongue writes the syllables, a letter in the middle and the syllables backwards |
| Coined share | How often the first part is coined, where the tongue has both listed first parts and syllables |
| Bare share | How often a coined first part is the whole name, without a place word |
| Worn | Whether the tongue wears its seams down (see the join) |
| Place words | A list of words for each site class the tongue has words for |

A tongue need not have words for every class. A class it has no word for is never drawn
for its names, so a race names a place for what it cares about: the Shoalfolk have words
for the coast and none for a hill. Every tongue with place words has them for Fort and
Farm, so every site has one.

The form of a place word says where it stands:

| Form | Where | Example |
|---|---|---|
| It ends in a space or a hyphen | In front of the first part | "Bir " + Sallah = Bir Sallah, "Ile-" + Kingora = Ile-Kingora |
| It starts with a space or a hyphen | After the first part, as it stands | Khar + " Nuur" = Khar Nuur, Bobbin + "-under-Oak" |
| Any other | Joined to the first part | Jarl + "havn" = Jarlhavn |

The default races, with the first parts of their tongues and names the generator gives:

| Race | Its tongues | Names |
|---|---|---|
| Northmen | One, worn: 59 listed first parts (animals, founders, trades) and joined place words | Jarlhavn, Skjaldby, Stormaros |
| Midlanders | One: 99 listed first parts (the land, its powers and its founders), joined place words and a few of their own (Abbey, Cross, Pont, Castel, Chipping) | Priorshythe, Temple Abbey, Pont Aure |
| Saltroad folk | One, worn: the place word stands in front. Three first parts in four are coined, the others are among 33 listed. 35 % of the coined ones stand alone | Qasr Mehret, Bir Sallah, Ifazelt |
| Sunlanders | One, worn: every first part is coined, a first syllable and one or two more. 40 % stand alone | Mandasakro, Ile-Kingora, Kibidu |
| Grass riders | One: 56 listed first parts (colors, animals, numbers) and a place word as a word of its own | Khar Nuur, Doloon Khot |
| Rainkeepers | One, worn: 57 listed first parts and joined place words | Padmagarh, Shvetasangam |
| Canal folk | One: every first part is coined, of two syllables, and the kind of place is joined to it. 30 % stand alone | Jiangmingcheng, Mingkaoqiao, Tianhai |
| Elves | One, worn: every first part is coined, a root and a linking syllable | Melrenne, Valovel |
| Dwarves | The hold's own name, coined and worn (weight 5). The gate name in the trade tongue, 46 listed first parts (weight 4) | Tholargrund, Morr Dun, Pledgeplate |
| Halflings | One: 58 listed first parts | Hivesbrook, Pantry Hundred |
| Gnomes | One: 59 listed first parts | Fennickroot, Bezel Landing |
| Orcs | Orcish, coined and worn, half of the names bare (weight 5). The names the legion left, 31 listed first parts (weight 3). Plain names of a hard land, 34 listed (weight 3) | Krurnak Wall, Burlgal, Old Garrison, Marrowfort |
| Hoarkin | Their own tongue, coined, worn and always bare (weight 6). The trade names, 35 listed first parts (weight 4) | Kaalholeesk, Seal Moot |
| Twofold | Their own tongue, mirrored and always bare: every name reads the same both ways (weight 6). The trade names, 34 listed first parts (weight 4) | Atidita, Pavisivap, Yoke Door |
| The other fourteen new races | One each, in the trade tongue: 45 to 48 listed first parts, and place words for the 4 to 7 site classes the race cares about | Emberhall, Tall Barrow, Sprucestand, Dryshore, Duskwall, Sunfed, Motherhall, Reefhold, Torchcrown, Marshal's Well, Vialhall, Mint Lodge, Curebank, Roofway |

The words of each race are built from what [city-and-town-names.md](city-and-town-names.md)
says its names are made of, and the lists themselves are in `SettlementNameLexicons`. The
50 names of a race in that document are not a list the generator draws from.

**A Prospect without a race.** Every race has a lexicon: one belongs to each value of
`Race`. A Prospect that holds no race is named from the lexicon of
the Common name style instead: the first part is a surname from the surname model of the style, drawn
again while it is longer than 8 characters and the tenth kept whatever its length, and the
place words are those of the trade tongue (mouth, haven, ford, bridge, mere, don, ley,
field, wich, minster, bury, ton and the like). "Goodby", "Tyrport", "Fireton".

**One draw.** A name is drawn in this order:

1. The tongue, by weight among the tongues of the lexicon.
2. The site class, by weight among the classes of the Prospect that the tongue has words
   for, walked in the order of the table.
3. The place word, each word of the class as likely as the others.
4. Whether the first part is coined: always in a tongue without listed first parts,
   never in one that cannot coin, else in the coined share of the cases.
5. The first part: one of the listed ones, each as likely as the others, or a coined one.
   A coined one draws how many middle syllables it has, then its syllables in order.
6. Whether the name is bare: a coined first part is the whole name in the bare share of
   the cases, and so is any first part where the tongue has no place word for the site.

**The join.**

- A place word in front, or one that starts with a space or a hyphen, is written beside
  the first part as it stands.
- A first part that ends in an apostrophe, with or without an s, keeps a joined place word
  as a word of its own with a capital: Marshal's + field = Marshal's Field.
- Any other place word is joined. In a worn tongue a letter doubled across the seam is
  written once, and a vowel at the end of a first part of three letters or more falls
  before a vowel: Ulf + fell = Ulfell, Jala + uppalam = Jaluppalam. The syllables of a
  coined first part are joined the same way.
- A tongue that is not worn joins the two as they stand.

**A valid name.** A drawn name is valid when all of this holds:

- It has 4 to 24 characters, and only the letters A to Z, spaces, hyphens and apostrophes.
  A surname model can give other letters.
- The first part is not one syllable said twice: no "Yuyu".
- The first part does not end in the place word: no "Reefreef" and no "Hollow Hollow".
- In a tongue that is not worn, the first part and a joined place word do not meet in the
  same letter: no "Rafttown".

**The names of a kingdom.** The Prospects are taken in their order (map-generation.md
section 15.5), which is the order of the slots:

```
for each Prospect, in order:
    rng  = sfc32 seeded with hash4(seed, 0x4c01, I, J)        # (I, J) the root cell of the Prospect's hamlet
    race = the race that names the place, with u = rng.next()
    up to 20 times:
        name = one draw from rng, with the lexicon of the race and the site classes of the Prospect
        stop when the name is valid and no Prospect before this one in the order has it
    the last name drawn is the name of the Prospect
```

- No two Prospects of a kingdom have the same name. Names are compared without regard to
  capitals.
- A name that is drawn again comes from the same generator, so the race stays and the
  site class, the place word and the first part are all drawn anew.
- The twentieth name is kept whatever it is. The lexicons give thousands of names each, so
  this has not happened in any kingdom measured.
- The rule reads the kingdom only, so a name does not depend on the order the kingdoms are
  generated in. The purpose 0x4c01 is used by no other draw.

**What is stored.** `Prospect.Name` holds the name of every Prospect of the Planned
kingdom. The Stub of a city, a town or a village holds the name of its
Prospect (section 5.2). The race that named the place and the site class of its place word
are not stored: they can be worked out again from the Planned kingdom.

**What differs from the research note.** The note proposes a rule in its §6.3 and leaves
eight decisions open in its §7.

- The first part comes from word lists of each race, not from the surname model of its
  name style. The surname models are British, elven and dark elven, so the seven human
  races would have shared one sound. The surname model is kept for a race without a
  lexicon.
- The place words are those of each race, and a race has words only for the classes it
  cares about. The note has one list of English place words, and asks in D2 what the other
  styles should use.
- The race is drawn by weight among the races of the Prospect. The note recommends the
  largest race (D3). Measured with the largest race, the four largest human races named
  92 % of all places and the sixteen new races 0.3 %.
- The name is derived data (D1) and every Prospect is named (D4), as the note recommends.
  The stage is Planned, not Settled: the name reads Planned data only, and the Prospects
  layer of a map can show it.
- There is no step against the bordering kingdoms (D5, step 7 of the note): see Measured
  and Open.
- The surname of the ruling house is not used for the capital (D6): the house has a
  British, an elven or a dark elven surname, which does not fit the words of most races.
- There is no Market, Little, Upper, Nether or Great in front of a name. A market is a
  site class with place words of its own, and a name that is taken is drawn again.
- The Market class needs a trade factor of 0.9, not 0.7: 43 % of the Prospects on show
  have 0.7 or more, and 19 % have 0.9 or more.
- The lists are in the code and the numbers are constants (D8).

**Measured.** The generator on 324 kingdoms (the 9 × 9 kingdoms around (0, 0) of the seeds
`cellgen`, `gameworld`, `atlas` and `north`), with the default Parameter Set: 6,366
Prospects, of which 4,156 are on show and so have a city or a town.

- No two Prospects of a kingdom have the same name, in any kingdom.
- The 6,366 Prospects have 5,929 different names. The 4,156 cities and towns have 3,960:
  3,772 names stand once, 180 twice and 8 three times.
- Three pairs of cities or towns in bordering kingdoms have the same name. Six of the 324
  kingdoms hold one of them. Counted over all Prospects it is nine pairs.
- Every one of the 28 races names a place. A human race names 87 % of the cities and
  towns, and the four that name the most, the Canal folk, the Midlanders, the Saltroad
  folk and the Sunlanders, name 75 %. The sixteen new races name 4 %.
- A name has 9.7 characters on average. The shortest has 4 and the longest 23 ("Heather
  Below the Ridge"). 18 % have a space or a hyphen.
- What the place word of a city or a town says:

| Place word | Share | Place word | Share |
|---|---|---|---|
| Farm | 27.2 % | Meeting | 1.9 % |
| No place word | 17.3 % | Haven | 1.9 % |
| Bridge | 11.8 % | Mouth | 1.5 % |
| Wood | 9.9 % | Shore | 1.5 % |
| Fort | 6.7 % | Hill | 1.3 % |
| Ford | 4.5 % | Mere | 1.3 % |
| Market | 3.9 % | Waste | 1.2 % |
| Landing | 3.0 % | Shrine | 0.5 % |
| Delve | 2.4 % | Salt | 0.1 % |
| Field | 2.0 % | | |

Open:

- Two cities or towns in bordering kingdoms can have the same name, and two further apart
  more often. Telling them apart would read the Planned names of the bordering kingdoms in
  the Settled stage (step 7 of the research note), which no rule of this section does. A
  display can add the name of the kingdom.
- The lexicons as lists in the reference data, with the word lists of the kingdom names
  (section 4.10).
- A coined first part can be a word that means something, or something unfortunate: the
  lists are not filtered.
- Rivers, lakes, hills and forests have no names, so a town cannot take the name of its
  river.
- One name per place. A place that holds several races could have a name in the tongue of
  each.
- There is no New and no Old: the world has no history yet.
- The capital of a kingdom ruled by a house does not carry the surname of the house.
- The weights of the site classes and the shares of the tongues are first values. They are
  not measured against a target.

---

## 6. Households

Stage: Housed, the stage after Settled. The rule needs the kingdom itself only: its
factions (section 4), the surname of its ruling house (section 4.10), its cities,
towns and villages with their persons per race (section 5.2), the Prospect of each of them
with the land around it, and the index wealth of the kingdom (section 4.3). Nothing is read from another kingdom. It
was adopted on 2026-11-21 as planned in
[plans/households-and-persons.md](plans/households-and-persons.md), which holds what was
measured and what was weighed.

Since 2026-12-06 a village is a settlement like a city or a town, and its households are
made by the same rule. Where this section says "city or town", a village is meant too. A
village has wealth weights of its own, and its households are drawn after those of the
towns. Every person of a kingdom now lives in a household.

A household is a family and its servants, living together in one city, town or village. A
household shares its wealth and its faction. The family is the kin in the household. The
households of one faction of the type Family are a house: one family in several
households.

| Parameter | Default |
|---|---|
| Households per faction | 2 |
| Family size weights, for a family of 1 to 8 persons | 2, 3, 3, 3, 2, 1, 0.5, 0.25 |
| Wealth weights in a village: Destitute, Poor, Common, Comfortable, Rich | 0.2, 3, 5, 1, 0.1 |
| Wealth weights in a town | 1, 3, 4, 2, 0.3 |
| Wealth weights in a city | 1.5, 3, 3.5, 2.5, 0.8 |
| Wealth weights of a household of a faction | 0, 0, 1, 3, 2 |
| Prosperity lean | 0.5 |
| Prosperity lean range: the Prosperity factors of a Prospect between which the lean runs | 0.14 to 0.93 |
| Kingdom lean | 0.2 |
| Wealth up chance, wealth down chance | 0.5, 0.25 |
| Servants by wealth | 0, 0, 0, 0 to 1, 1 to 3 |
| Head age | 20 to 65 |
| Male head chance | 0.75 |
| Female share | 0.56 |

The parameters are `Housing` in the Parameter Set.

The draws use the hash purposes 0x4d01 (a household of a faction), 0x4d02 (the other
households of a city or a town) and 0x4d03 (the surname of a household). A thing inside a
kingdom has no grid coordinate of its own, so its draws are keyed in two steps:

```
key(purpose, a, b) = hash(hash(seed, purpose, kingdom i, kingdom j), purpose, a, b)
```

`hash` is the hash of map-generation.md section 2.2. A household of a faction takes its
numbers from the stream of `key(0x4d01, faction slot, round)`, and a surname from the
stream of `key(0x4d03, household slot, 0)`. The other households of a city or a town take
theirs from one stream, `hash(seed, 0x4d02, i, j)` of the root cell of the hamlet of its
Prospect, as its name does (section 5.3).

**The pool.** Every household takes its persons from the persons of its city or town:

```
left(s, r) = the persons of race r in the city or town s        # section 5.2
```

A household never takes more than is left, and the rule ends when nothing is left. So the
households of a city or a town hold exactly its persons, race by race.

**Step 1: the households of the factions.** First every household of a faction gets its
head, one person:

```
for pass in (seat, lead race), (other places, lead race), (seat, any race), (other places, any race):
    for round = 0 … households per faction − 1:
        for each faction, by slot, that has exactly `round` households:
            kept   = the race of its first household         if round > 0 and the faction is of the type Family
            wanted = kept, or else its lead race
            in a pass for any race: a faction of the type Race is skipped, and so is a faction with a kept race
            places = the city or town on its seat            in a seat pass
                     the other cities and towns, by rank     otherwise
            the first of the places with a fitting person left gives the head:
                race = wanted                                                    in a pass for the lead race
                       the race with the most persons left there, the first in the list of equals    in a pass for any race
                left(place, race) = left(place, race) − 1
```

- **The lead race comes before the seat.** The leaders of a faction are of its lead race
  (section 4.2) wherever a city or a town of the kingdom holds a person of it. Only then
  does the seat decide. So a household of a faction can sit in another place than the
  seat.
- **Every faction gets its first head before any gets a second** in the same pass. Three
  factions on one seat of four persons get two, one and one household.
- **A faction of the type Race holds its race only**, so it has no household where no city
  or town holds its race.
- **A house keeps its race.** A later household of a house is of the race of the first.
- **A faction can have fewer households.** It has one, or none, where no fitting person
  is left. A kingdom without a city or a town has no household at all.

Then the households of the factions are filled, by faction slot and round. Each takes
seven numbers from its stream: wealth, family, servants, sex, age, kin, kin age.

```
wealth = Rich                                    the first household of the ruling faction
         by the wealth weights of a faction      any other
family = 1 + min(size − 1, left(place, race))    # size by the family size weights; the head is taken already
servants, head sex, head age and surname: below
head vocation = a vocation of the faction         # section 7, "The vocation"
```

The vocation of the head of every household is drawn here, in the Housed stage, and is in
the Stub of the household: the wealth of a household of no faction reads it. It is drawn
with the first number of the stream of the persons of the household, `key(0x4e01,
household slot, 0)` (section 7), which drew it when the persons were made. Nothing moves
the wealth of a household of a faction: not the land, the Prospect or the kingdom.

**A house.** A household of a faction of the type Family after the first is a branch of
the house:

```
surname = the surname of the first household
kin     = Child      if the head age of the first household − 18 ≥ the lowest head age, and the kin number < 0.5
                     head age = even in [the lowest head age, the head age of the first household − 18]
          Sibling    otherwise
                     head age = the head age of the first household + even in [−10, 10], within the head age range
```

Every head age of this section is a human age: the head age range, and the head age of
the first household, which is its head human age.

- The first household of the house that rules the kingdom takes the surname of the ruling
  house (section 4.10): the one that can stand in the name of the kingdom. The first
  household of any other house draws a surname as below.
- The kin of a branch is between the two heads only: the head of the branch is a child or
  a sibling of the head of the first household.

**Steps 2 to 4: the other households.** City by city, then town by town, then village by village, by rank
(section 5.2). Each household takes seven numbers from the stream of its place: race,
wealth, family, servants, sex, age, shift.

```
P    = ramp(the Prosperity factor of the Prospect of s, 0.14, 0.93)     # the prosperity lean range
K    = the index wealth of the kingdom                                  # section 4.3, 0 to 1; a half without persons
lean = prosperity lean · (2·P − 1) + kingdom lean · (2·K − 1)

weight(level) = the wealth weight of a city, of a town or of a village · 2^(lean · (v − 2))
                # the capital is a city; v is the value of the level, 0 Destitute to 4 Rich

while a person is left in s:
    race   = by the weights left(s, r)
    family = min(size, left(s, race))            # size by the family size weights
    first  = by weight(level)                    # the first wealth
    head vocation = fitting(first)               # section 7, "The vocation", for the sex and the age of the head
    fit    = the fit of the land of s for the head vocation       # section 7; none for a vocation without a fit
    wealth = first + 1    if the shift number < wealth up chance · max(0, 2·fit − 1)
             first − 1    if the shift number ≥ 1 − wealth down chance · max(0, 1 − 2·fit)
             first        otherwise, without a fit, without a vocation, and where the level does not exist
```

- **The lean.** The weight of Common never moves. Each level above it is multiplied by
  2^lean for every level it is above, and each level below it divided the same way. The
  Prosperity of the Prospect moves the lean by up to 0.5 and the kingdom by up to 0.2. A
  town at a lean of −0.7 has Destitute 20.5 %, Poor 37.9 %, Common 31.1 %, Comfortable
  9.6 % and Rich 0.9 %; at 0 it has 9.7, 29.1, 38.8, 19.4 and 2.9 %; at 0.7 it has 3.7,
  18.0, 38.9, 31.6 and 7.7 %.
- **The first wealth and the vocation of the head.** The head draws its vocation from the
  first wealth, as every person does from the wealth of its household. The land around the
  place then moves the wealth one level: up where it fits the vocation of the head better
  than a half, down where it fits it worse. A fit of 1 raises with the wealth up chance, a
  fit of 0 lowers with the wealth down chance. So the standing of the vocation of a head is
  that of its first wealth, and can be one off the wealth of its household: a farmer in a
  Comfortable household, a smith in a Common one.
- **The fortune.** A household whose wealth was moved keeps why: up or down, and the main
  resource of the vocation of its head that the place is best off in, or the trade for a
  vocation that follows trade. No rule reads it.
- Where the wonder of the kingdom raises wealth (map-generation.md section 20.5) and the
  settlement stands in the hamlet of the wonder or in a neighbouring hamlet, the weights of
  Comfortable and Rich are multiplied by the wealth factor (1.5) as well.
- With a prosperity lean and a kingdom lean of 0 and both chances at 0, the wealth is drawn
  by the weights of the kind of place alone, as it was until 2026-12-17.

The rule was adopted on 2026-12-17, as planned in
[plans/wealth-and-vocation.md](plans/wealth-and-vocation.md), which holds the rulings and
what the measurement changed.

**What every household draws the same way.**

```
servants = even in the range of its wealth as it ends, and no more than the place has left
           each servant is of the race with the most persons left in the place, the first in the list of equals
           a household of a faction of the type Race takes servants of its own race only
head sex = a man with the male head chance        in a family of two or more
           a woman with the female share          a person who is alone in its family
head age = even in the head age range             # the range never starts below 16. A human age:
                                                  # the two ages of the head follow from it (section 7, "The two ages")
surname  = from the surname model of the name style of the race of the family (section 7)
           one of more than 12 characters, or one that an earlier household of the kingdom has, is drawn again
           from the same stream, 10 times at most: the last one is kept
```

- Only a man who heads a household has a wife in it (section 7), so a woman who heads a
  family of two or more is a widow or unwed. The female share is the chance of a woman
  wherever a sex is drawn, here and in section 7.
- The defaults were set on 2026-12-14 so that 56 % of the persons are women: a married
  couple is a man and a woman, so the sexes that are drawn alone cannot give the 56 %, and
  more women head a household. Before, the male head chance was 0.8 and a person alone was a
  man or a woman with even chance.

**The Stub** of a household holds:

| Fact | Meaning |
|---|---|
| Slot | Its identity is the kingdom and the slot. The households of the factions come first, by faction slot and round, then the others by the rank of their city or town, in the order they are drawn |
| Settlement | The identity of the city or town it lives in |
| Faction | The identity of its faction. None for a household of no faction |
| Race | The race of the family |
| Wealth | Destitute, Poor, Common, Comfortable or Rich |
| Head vocation | The vocation of the head. None where no vocation has a weight in the place |
| Fortune | For a household of no faction whose wealth the land moved: up or down, and the resource that did it, or the trade. None otherwise |
| Surname | The surname of the family. A house shares it |
| Head sex, head age, head human age | The sex and the two ages of the head (section 7, "The two ages"). They are in the Stub so that the kin of a house is consistent before the persons are made |
| Family | How many persons the family holds, the head included |
| Servants | How many servants it holds, per race |
| Kin | For a branch of a house: the identity of the first household, and Child or Sibling |

**The flat Prosperity field.** Later on 2026-12-17 the Prosperity field became flat and came
to move every resource and the food of the land (map-generation.md sections 9.1 and 14.1,
[plans/prosperity-and-resources.md](plans/prosperity-and-resources.md)). The Prosperity
factor of the Prospect of a settlement then has its 10th, 50th and 90th percentile at 0.14,
0.61 and 0.93, where it had 0.27, 0.53 and 0.77, and the prosperity lean range was set to
0.14 to 0.93, the 10th and the 90th percentile as before. Measured on the same 196 kingdoms,
the households of no faction are Destitute 7.6 %, Poor 28.8 %, Common 35.7 %, Comfortable
21.2 % and Rich 6.7 %, with 26,198 servants: a little richer again than the 8.0, 29.6,
35.5, 21.0 and 6.0 % of the table below, because the median settlement now stands on a
Prospect above the middle of the range. The tables below were measured before the field
became flat.

**Measured with the land** on 2026-12-17 on the 196 kingdoms of the next measurement:
361,134 persons in 110,252 households, 1,132 of them of a faction, in 7,466 settlements.
"Before" is the same kingdoms with the leans and the chances at 0.

| Fact | Value |
|---|---|
| The Prosperity factor of the Prospect of a settlement: 10th, 50th, 90th percentile | 0.27, 0.53, 0.77, the same for a city, a town and a village |
| The index wealth of a kingdom: 10th, 50th, 90th percentile | 0.01, 0.38, 0.80 |
| The lean of a settlement: 10th, 50th, 90th percentile | −0.55, 0.05, 0.55. Its mean is 0.03 |
| The heads of no faction whose vocation has a fit | 53.9 % of those with a vocation |
| Households of no faction moved up, moved down | 7.0 %, 1.7 % of those whose head has a vocation |
| What moved the most households, up and down | Grain 3,479 and 713, Fibre 1,082 and 133, the trade 966 and 220, Timber 508 and 93, Livestock 389 and 158, Iron ore 352 and 186, Stone 220 and 89 |
| Wealth in a village, before | Destitute 2.2 %, Poor 32.3 %, Common 53.7 %, Comfortable 10.8 %, Rich 1.0 % |
| Wealth in a village | Destitute 2.3 %, Poor 33.4 %, Common 46.4 %, Comfortable 15.8 %, Rich 2.1 % |
| Wealth in a town, before | Destitute 9.4 %, Poor 29.2 %, Common 38.8 %, Comfortable 19.7 %, Rich 3.0 % |
| Wealth in a town | Destitute 9.8 %, Poor 28.8 %, Common 32.8 %, Comfortable 23.2 %, Rich 5.5 % |
| Wealth in a city, before | Destitute 13.3 %, Poor 26.6 %, Common 31.1 %, Comfortable 21.9 %, Rich 7.2 % |
| Wealth in a city | Destitute 13.2 %, Poor 25.6 %, Common 24.5 %, Comfortable 25.2 %, Rich 11.5 % |
| Wealth of all households of no faction, before | Destitute 7.8 %, Poor 29.6 %, Common 42.1 %, Comfortable 17.0 %, Rich 3.5 % |
| Wealth of all households of no faction | Destitute 8.0 %, Poor 29.6 %, Common 35.5 %, Comfortable 21.0 %, Rich 6.0 % |
| On the poorest tenth of the settlements by Prosperity | Destitute 15.7 %, Poor 39.5 %, Common 30.6 %, Comfortable 12.3 %, Rich 2.1 % |
| On the richest tenth | Destitute 3.9 %, Poor 21.2 %, Common 35.8 %, Comfortable 28.5 %, Rich 10.6 % |
| Servants, before and now | 17,470 and 24,362 |

The rule makes the households richer on the whole: Common falls from 42 % to 36 %, and
Comfortable and Rich rise from 20.5 % to 27 %. Two things do it. A household is moved up
four times as often as down, since the chance up is twice the chance down and a head is
more often drawn into a vocation where the land fits it. And a lean multiplies a weight, so the
settlements with a high lean add more Rich households than those with a low lean take
away. The servants follow the wealth and are 39 % more. The user ruled on 2026-12-17 that
the shares stay there. The numbers of the tables below
were measured before the rule.

**Measured with the villages** on 196 kingdoms: the 7 × 7 kingdoms around (0, 0) of the
seeds `cellgen`, `atlas`, `ember` and `tide`, default Parameter Set, on 2026-12-06. Their
settlements hold 361,482 persons in 112,406 households: 33,727 in cities, 36,796 in towns
and 41,883 in villages.

| | Lowest | 5 % | Median | 95 % | Highest |
|---|---|---|---|---|---|
| Households of a kingdom | 28 | 204 | 534 | 1,079 | 1,442 |
| Households of a capital | 9 | 42 | 86 | 149 | 202 |
| Households of another city | 9 | 18 | 37 | 71 | 112 |
| Households of a town | 4 | 8 | 17 | 37 | 104 |
| Households of a village | 1 | 4 | 8 | 15 | 34 |

| Fact | Value |
|---|---|
| Wealth of a household in a village | Destitute 2 %, Poor 32 %, Common 54 %, Comfortable 11 %, Rich 1 % |
| Wealth of a household in a town | Destitute 10 %, Poor 29 %, Common 38 %, Comfortable 20 %, Rich 3 % |
| Wealth of a household in a city | Destitute 13 %, Poor 26 %, Common 31 %, Comfortable 22 %, Rich 8 % |
| Wealth of all households | Destitute 7.8 %, Poor 29.2 %, Common 41.9 %, Comfortable 17.1 %, Rich 3.9 % |
| Persons in a household | 3.22 on average, 3.06 in the family. 17.3 % of the households hold one person |

**Measured before the villages** on 676 kingdoms: the 13 × 13 kingdoms around (0, 0) of the
seeds `cellgen`, `atlas`, `ember` and `tide`, with a tenth of the persons in cities and a
tenth in towns. 674 of them have a city or a town. Their 8,674 cities and towns hold
252,203 persons in 85,775 households. The two tables that follow, and the two paragraphs
after them, are of that measurement: the places hold more than three times the persons
now, and the facts about the factions were not measured again.

| | Lowest | 5 % | 25 % | Median | 75 % | 95 % | Highest |
|---|---|---|---|---|---|---|---|
| Households of a kingdom | 0 | 37 | 87 | 124 | 166 | 227 | 356 |
| Households of a capital | 2 | 12 | 21 | 28 | 36 | 46 | 75 |
| Households of another city | 3 | 7 | 10 | 13 | 17 | 23 | 42 |
| Households of a town | 1 | 4 | 5 | 7 | 9 | 13 | 35 |

| Fact | Value |
|---|---|
| Factions with two households, with one, with none | 99.8 %, 0.1 %, 0.1 % of 1,934: two factions with one and two with none, all four of the type Race |
| The first household of a faction is at its seat | 99.1 % |
| The first household of a faction is of its lead race | 99.8 % |
| The second household is at the seat, is of the lead race | 95.5 %, 99.5 % |
| Households of a faction | 4.5 % of the households, with 6.1 % of the persons |
| Houses with two households | all 393. The head of the branch is a child in 125 and a sibling in 268 |
| Two households of no faction with the same surname in one kingdom | none |
| Wealth of a household of no faction | Destitute 11.3 %, Poor 28.0 %, Common 35.4 %, Comfortable 20.6 %, Rich 4.8 % |
| Wealth of a household of a faction | Common 14.5 %, Comfortable 40.5 %, Rich 45.0 % |
| Persons in a household | 2.94 on average. One person 22.2 %, two 24.6 %, three 20.2 %, four 15.8 %, five or more 17.2 % |
| Persons in a family | 2.72 on average, where the weights alone give 3.4 |

**A family is cut to what its race has left in the place.** A city or a town holds 29
persons on average, of 4.1 races. So the last family of a race in a place is often smaller
than drawn, and a race with one person in a place is a household of one person: 4.7 % of
all households. That is why the mean family is 2.7 persons and not 3.4.

**The density decides the size of the households.** Until 2026-11-21 the density was a
fifth of this (section 3.4). A city or a town then held 5.8 persons of 3.1 races, 58 % of
the households held one person and the mean household 1.7.

Open:

- What a village is beyond its households: its fields, its mill, its shrine, and which
  hamlets it works. The households of the land were open until 2026-12-06: they are the
  households of the villages now (section 5.2).
- The person who is alone of its race in a place: whether it joins another household.
- What more the wealth of a household reads. A resource is not shared out among the
  households that live off it: ten smiths on one seam are each as well off as one. The
  index wealth of a kingdom has a median of 0.38, so the kingdom leans down more often
  than up.
- Kin between the households of no faction, and marriages between houses.
- Slaves (section 8), lodgers and apprentices in a household.
- Who but its leaders belongs to a faction (section 4.8).
- The defaults are first values. Only the count of households per faction is measured
  against what was asked.

---

## 7. Persons

Stage: Peopled, the stage after Housed. The rule needs the kingdom itself only: its
households (section 6), its factions (section 4) and, of each city, town or village, what kind of
place it is and whether its Prospect is on water. Nothing is read from another kingdom. It
was adopted on 2026-11-21 with the households, as planned in
[plans/households-and-persons.md](plans/households-and-persons.md).

A person is an NPC in the game. Every person of a household is generated as a Stub, so
every person of a kingdom is an individual: about 1,700 persons in the median kingdom,
since every person lives in a city, a town or a village (section 5.2). The Stub of a person holds
name, sex, age, race, vocation, role, family links and its household. The household gives
the home, the wealth and the faction. The role is the position in the household for now.
The Stub also holds the looks of the person (section 9): they are drawn with the person,
by the rule of section 9.7. And it holds the stats of the person (section 10): its
abilities, facets and convictions, its height and its weight, drawn after the looks, and
its grade and its skills (section 12), drawn after the stats. The textual description, the history and the portrait are
authored (section 1.2).

| Parameter | Default |
|---|---|
| Spouse chance | 0.95 |
| Working age | 14 |
| Land work factor | 0.1 |
| Same vocation chance | 0.6 |
| Servant vocation | `Servant` |
| Resource fit range: the amount of a place over the mean of the settlements of its kingdom | 0 to 2 |
| Trade fit range: the Trade factors of a Prospect | 0.5 to 1 |
| Other resource share | 0.25 |
| The factor on a vocation of Land and water where the land fits it not at all, and fully | 0.25, 3 |
| The same for a vocation of another sector | 0.5, 2 |

The parameters are `People` in the Parameter Set, and the female share of `Housing`
(section 6) gives every sex that is drawn. The rule has fixed numbers too:

| Fixed number | Value |
|---|---|
| A parent is older than its child by at least | 16 years |
| A mother is older than her child by at most | 45 years |
| A father of the head is older than the eldest of the head and its siblings by at most | 35 years |
| The age of a husband minus that of his wife | −3 to 10 years |
| A husband or a wife is at least | 16 |
| A sibling of the head is older or younger than the head by at most | 10 years, and is at least 14 |
| Nobody is older than | 90 |
| A servant is | 12 to 50 |
| The weights of a child, a parent and a sibling of the head | 6, 1, 1 |

The draws use the hash purposes 0x4e01 (the persons of a household: who they are, their
ages and their vocations) and 0x4e02 (the name of a person), keyed as in section 6:
`key(0x4e01, household slot, 0)` gives the stream of a household and
`key(0x4e02, household slot, person slot)` the stream of the name of one person. So a
household is drawn from a stream of its own, and no household depends on another. The
looks of the persons take the purposes 0x4e03 and 0x4e04 (section 9.7), their stats
0x4e05 to 0x4e09 (section 10), and the age of a person in the years of its race 0x4e0a
("The two ages" below).

Every age of the table above and of the rules below is a human age: the generator draws
the ages of every race in human years. "The two ages" says what a person keeps of it.

**The head** has slot 0. Its sex and its two ages are those of the Stub of the household:
the family is drawn around its human age.

**The wife of the head.** Only a man who heads a household has a spouse in it: the
husband is the head.

```
if family ≥ 2, the head is a man and a number < spouse chance:
    gap    = even in [−3, 10]                     # the age of the husband minus that of the wife
    spouse = a woman, age = head age − gap, within 16 to 90
```

A woman who heads a household takes the number too, and has no husband in it. Until
2026-12-14 the head of either sex had a spouse by the spouse chance, then 0.75.

**The rest of the family**, until the family is as large as the Stub says. Each person
takes five numbers: role, sex, age, same vocation, vocation.

```
mother, father   = the woman and the man of the head and its spouse
eldest, youngest = the highest and the lowest age of the head and its siblings so far

Child    weight 6    if low ≤ high:   low  = max(0, age of the mother − 45), or 0 without a mother
                                      high = the lower age of the head and its spouse − 16
                     sex by the female share, age even in [low, high]. Its father and mother are the head and its spouse
Parent   weight 1    if the household is not a branch of a house, the head lacks a father or a mother in the
                     household, and eldest + 16 ≤ 90
                     sex = the one that is missing; by the female share where both are
                     a mother: age even in [eldest + 16, min(90, youngest + 45)]
                     a father: age even in [eldest + 16, min(90, eldest + 35)]
Sibling  weight 1    always
                     sex by the female share, age even in [low, high]:
                     low  = max(14, head age − 10, age of the mother of the head − 45)
                     high = min(head age + 10, age of each parent of the head − 16)
```

- The parents of the head are the parents of its siblings too, and husband and wife.
- A branch of a house has no parent of the head in it: that parent is the head of the
  first household of the house, or lives there.
- A person who is alone with a family of two or more has no spouse. A child of such a head
  has one parent in the household.
- The bounds hold in every household: a father and a mother are at least 16 years older
  than each of their children in the household, and a mother at most 45.

**The servants** follow the family, race by race as the Stub of the household lists them.
Each takes two numbers: sex by the female share, age even in 12 to 50.

```
sex by the female share = a woman if the number < female share (0.56), a man otherwise
```

**The vocation.**

```
tier(place)      = Capital for the capital, City for another city, Town for a town, Countryside for a village
land(place)      = the hamlet of the place and its neighbouring land hamlets of the kingdom
a(r, place)      = the mean amount of the resource r over land(place), in the final form
g(r, place)      = ramp(a(r, place) / the mean of a(r) over the settlements of the kingdom, 0, 2)
                   0 where the settlements of the kingdom have none of r
main(v, place)   = the highest g of the main resources of v
                   ramp(the Trade factor of the Prospect of the place, 0.5, 1)     for a vocation that follows trade
fit(v, place)    = main(v, place)                                   where v names no other resource
                   0.75 · main(v, place) + 0.25 · the highest g of its other resources     where it does
                   none                                             where v has no main resource and does not follow trade
lean(v, place)   = 0.25 + (3 − 0.25) · fit(v, place)                for a vocation of the sector Land and water
                   0.5 + (2 − 0.5) · fit(v, place)                  for a vocation of another sector
                   1                                                for a vocation without a fit

weight(v, place) = 0                                   if the lowest tier of v is above tier(place),
                                                       or v is on water and the place is not
                   share(v) · land work factor · lean(v, place)     if v is of the sector Land and water and the place is not a village
                   share(v) · lean(v, place)           otherwise
fits(v, wealth)  = the standing of v meets the standing of the wealth:
                   Destitute 1, Poor 2, Common 3, Comfortable 4, Rich 5 to 6
allows(v, person) = the sex of v is none or that of the person, and the human age of the
                    person is at least the lowest age of v      # only the courtesan has either: a woman, 18
held(v, person)  = the vocation held past the highest age of v  where v has one and the human age
                                                                of the person is above it
                   v                                            otherwise
                                                       # only the courtesan has one: past 59, a servant
fitting(wealth)  = held(by weight(v, place) among the vocations that fit the wealth and allow the person)
                   where none has a weight: the nearest lower wealth that has one, then the nearest higher
                   none when no vocation has a weight in the place

the head of a household of a faction:                # drawn in the Housed stage (section 6)
    held(one of the vocations the faction gathers (section 4.7) that allow the head, by share)
                                                                         the first of them where none has a share
    the vocation of those who lead a faction of its type, where it gathers none that allows the head:
        Family noble · Race noble · Vocation merchant · Belief priest · Magic mage · Place official
any other head:                  fitting(the first wealth of the household)       # drawn in the Housed stage (section 6)
another person of the family:    none below the working age
                                 held(the vocation of the head)     with the same vocation chance, if it allows the person
                                 fitting(wealth of the household)     otherwise
a servant:                       the servant vocation, if it is on
```

- **The land of a place.** A place is well or badly off in a resource beside the other
  settlements of its kingdom: with their mean it has a half, with twice their mean or more
  it has 1. The resources and the trade a vocation is fitted by are the table of section 8.
  A place whose land fits a vocation holds more of it: a village without ore has a quarter
  of the miners, and a town on the best iron of its kingdom has more than half again as many
  smiths as a town with the mean. Since 2026-12-17.
- **The head.** The vocation of the head of a household is drawn in the Housed stage and is
  in the Stub of the household (section 6). The number of the head in the stream of the
  persons is taken there, and taken again here unread, so that the numbers of the others
  stay where they were. The wealth of a household of no faction can be one level off the
  first wealth its head was drawn with, and the other persons of the family draw by the
  wealth as it ended.
- A place is on water when its Prospect has a harbour, a river mouth of 8 hamlets or more,
  or a river of 8 hamlets or more: the same test as for a seat on water (section 4.7).
- The tier and the water do not bind the head of a household of a faction: the mages of a
  town that is the seat of a circle are mages.
- A vocation is one of the list. No variant and no by-work is drawn (section 8).
- The courtesan is a woman of 18 or more, since 2026-12-14. The persons of the family
  take the same numbers whatever the vocation of the head, so the rule changes no other
  draw.
- A courtesan is 59 or younger, since 2026-12-19: she can be middle-aged, not older, and 59
  is the last age of the life stage Middle-aged (section 10). The
  highest age does not narrow the draw: a woman past 59 who is drawn the courtesan is a
  servant, whatever the standing of the servant and the wealth of the household, so no other
  vocation is drawn more often and no other draw changes. The same vocation chance passes
  on the vocation the head holds: where a head drawn the courtesan past 59 is a servant, the
  persons of her family who take her vocation are servants, men too; and a woman past 59
  who takes the vocation of a courtesan head is a servant. On the 50 kingdoms of the 5 × 5
  around (0, 0) of the seeds `cellgen` and `atlas`, 93,656 persons, 92 of 623 courtesans
  were past 59 (66 in their sixties, 26 older). With the highest age there are 517
  courtesans, none past 59, and 118 more servants (11,466): the 106 courtesans that are
  gone, the women past 59 and the daughters who took their vocation, and 12 persons, men
  among them, who take the vocation of such a head now that it is the servant. The share
  of the courtesan (section 8) was not raised to make up for them.
- The work of the land has a small weight inside a city or a town: the farmers, the herders
  and the fishers mostly live in the villages, where their share counts in full.
- A village is of the tier Countryside, so it holds the vocations of that tier only: no
  beggar, shopkeeper or soldier, whose lowest tier is the town.

**The two ages.** A person has an age in the years of its race, and a human age: how old
a human is who is as far into its life. A race has a grown age `g` and a lifespan `L`
(section 2, Appendix A). They make a line with one bend from a human age `h` to the age of
the race, which goes on past the lifespan:

```
a(h) = h · g / 18                        for h ≤ 18
       g + (h − 18) · (L − g) / 42       for h > 18

human age of an age = the whole number h with a(h) ≤ age < a(h + 1)
```

The age of a person is made from the age that was drawn for it, `d`, which is a human
age. This holds for the head of a household in its Stub too (section 6):

```
ages      = the whole numbers from ceil(a(d)) to ceil(a(d + 1)) − 1
age       = one of them, evenly, by u = toUnit(key(0x4e0a, household slot, person slot))
            floor(a(d))                  where there is none: the race has no age that is this human age
human age = the human age of the age
```

- A human race has 18 and 60, so the age, the human age and the drawn age of its persons
  are the same number.
- A race that ages slower than a human has several ages for one human age: an Elf of the
  human age 30 is 215 to 225. Its human age is the drawn age.
- Five races age faster than a human in some part of their life and have no age for some
  human ages: the Orcs, the Hearthbloods, the Flinchless, the Bitterbloods and the
  Swiftborn. The human age of such a person can be below the drawn age: by one or two
  years, and by up to three for a Swiftborn child, who has seven years for the eighteen of
  a human. The limits of this section hold on the drawn age, so such a person can hold a
  vocation at a human age of 12, and be a parent at a human age 13 above that of its child.
  The lowest and the highest age of a vocation hold on the human age: a courtesan is 18 to 59 in both.
- A parent is older than its child in both ages: the line only rises.
- The looks (section 9), the stats (section 10), the belief (section 11.6) and the
  pictures of a person read its human age. Its age is what a player is shown.

**The name.** The name of a person is not authored. It comes from the name generator, so a
person has a name already as a Stub. The generator is a character-level Markov chain with
nine pregenerated models: a male, a female and a surname model for each of the three name
styles. The code is `WorldGenerator/Names`, and
[NameGenerator-Reuse.md](NameGenerator-Reuse.md) describes it. A race has a name style
(section 2), and the names of a person come from the models of the style of its race.

```
given name = from the male or the female model, from the stream key(0x4e02, household slot, person slot)
             one that a person of the household has already is drawn again, 5 times at most
surname    = the surname of the household                      a person of the family
             from the surname model, from the same stream      a servant
```

**The Stub** of a person holds:

| Fact | Meaning |
|---|---|
| Household | The identity of its household. Its own identity is the household and the slot |
| Slot | The slot in the household: 0 the head, then the family in the order drawn, then the servants |
| Given name, surname | From the name generator |
| Race | The race of the family, or the race of the servant |
| Sex, age, human age | The age is the age at the start of play, in the years of the race. The human age follows from it ("The two ages") |
| Role | Head, Spouse, Child, Parent, Sibling or Servant: the position in the household |
| Vocation | Its vocation. None below the working age, and where no vocation has a weight |
| Spouse, father, mother | The identities of the husband or wife, the father and the mother, where they live in the household |
| Looks | The portrait components of the person (section 9), drawn after the name (section 9.7) |
| Stats | The abilities, the facets, the convictions, the height and the weight of the person (section 10), drawn after the looks |
| Grade | Apprentice, journeyman or master in its vocation, from the years since the working age (section 12). None without a vocation |
| Skills | The skills its vocation and its race list, each with a rank of 0 to 10 (section 12), drawn after the stats |

The home of a person is the city, town or village of its household, and its faction and its wealth
are those of its household.

**Measured with the female share** on 2026-12-14 on 100 kingdoms: the 5 × 5 kingdoms
around (0, 0) of the seeds `cellgen`, `atlas`, `ember` and `tide`, default Parameter Set,
182,557 persons. Women are 56.0 % of the persons with each pair of seeds. 71 % of the
heads of a family of two or more have a wife in the household (74.8 % before). Women are
31 % of the heads, 56 % of the children, the siblings and the servants and 54 % of the
parents of the head. Every courtesan, about 150, is a woman of 18 or more. The tables
below are older: their share of men is of the even draw.

**Measured after the shares were changed** on 2026-12-17, on the 200 kingdoms of
[kingdom-statistics.md](kingdom-statistics.md) (50 from each of four seeds), 356,454
persons, of whom 287,886 have a vocation. The user asked for a third of the priests, half
of the brewers, four times the courtesans, twice the innkeepers and fewer servants, and
the shares of section 8 were set to give that:

| Vocation | Share before, now | Persons before, now | Now over before |
|---|---|---|---|
| Priest | 2.5, 0.6 | 13,272, 4,249 | 0.32 |
| Brewer | 1.2, 0.6 | 9,773, 5,279 | 0.54 |
| Courtesan | 0.1, 0.4 | 539, 2,321 | 4.31 |
| Innkeeper | 0.8, 1.6 | 1,945, 4,067 | 2.09 |
| Servant | 7.9, 4 | 53,506, 42,508 | 0.79 |

| Where | The most held vocations |
|---|---|
| All | Labourer 18.3 %, Farmer 15.2 %, Servant 14.8 %, Weaver 5.0 %, Beggar 4.7 %, Herder 3.7 %, Carpenter 2.5 %, Healer 2.1 %, Official 2.0 %, Brewer 1.8 %, Miller 1.8 %, Soldier 1.6 % |
| In a village | Farmer 30 %, Labourer 21 %, Servant 12 %, Herder 8 %, Carpenter 3 %, Gardener 3 %, Weaver 3 %, Bandit 2 % |
| In a town | Labourer 18 %, Servant 15 %, Farmer 9 %, Weaver 7 %, Beggar 7 %, Soldier 3 %, Shopkeeper 2 %, Healer 2 % |
| In a city | Servant 18 %, Labourer 15 %, Beggar 8 %, Farmer 7 %, Weaver 5 %, Official 3 %, Noble 3 %, Healer 2 % |

- The share of the priest is a quarter of what it was, not a third: some priests head a
  household of a faction, where the share weighs only against the other vocations the
  faction gathers, and a third of the share left 0.42 of the priests.
- The share of the servant is half of what it was, and the servants are a fifth fewer:
  the 23,644 who serve in a household hold the vocation by their role, whatever its share.
  The user ruled on 2026-12-17 that a fifth fewer is enough.
- The labourers took what the servants lost (14.8 % to 18.3 %), since a Poor household
  holds little else. What the priests lost went to the other vocations of a Comfortable or
  a Rich household: nobles, officials, healers, carpenters, millers and merchants are each
  a fifth to a third more.
- Every default vocation is held by somebody. The tables below were measured before the
  change.

**Measured with the land** on 2026-12-17 on the 196 kingdoms of section 6, 361,134
persons: the most held vocations, of the persons with one.

| Where | The most held vocations |
|---|---|
| All | Servant 18.7 %, Farmer 15.1 %, Labourer 14.3 %, Weaver 4.8 %, Beggar 4.8 %, Priest 4.7 %, Herder 3.7 %, Brewer 3.5 %, Carpenter 2.1 %, Healer 1.7 %, Official 1.6 %, Bandit 1.6 % |
| In a village | Farmer 30 %, Labourer 17 %, Servant 17 %, Herder 8 %, Priest 4 %, Gardener 3 %, Brewer 3 %, Weaver 3 % |
| In a town | Servant 18 %, Labourer 14 %, Farmer 9 %, Weaver 7 %, Beggar 6 %, Priest 5 %, Brewer 4 %, Soldier 3 % |
| In a city | Servant 21 %, Labourer 12 %, Beggar 8 %, Farmer 7 %, Priest 6 %, Weaver 5 %, Brewer 4 %, Official 2 % |

Every default vocation is held by somebody. Among the heads of no faction, the vocations
that lost the most to the land are the Miner (375 to 320), the Salter (130 to 49), the
Tanner (558 to 389), the Shopkeeper (2,141 to 1,666), the Carter (1,760 to 1,337) and the
Sailor (1,316 to 1,083); those that gained the most are the Hunter (563 to 760), the
Tailor (1,071 to 1,379) and the Gardener (1,581 to 1,911). 16.0 % of the grown persons
read, against the 13.1 % of section 12.6, measured on 100 kingdoms before the rule: more
households are Comfortable or richer (section 12.4). The
tables below were measured before the rule.

**Measured with the villages** on 196 kingdoms (the same as in section 6), 361,482 persons:

| Fact | Value |
|---|---|
| Persons in households, per kingdom | median 1,723, 637 to 3,516 for nine kingdoms in ten, at most 4,639 |
| Head, spouse, child, parent, sibling, servant | 31.1 %, 18.8 %, 34.0 %, 5.6 %, 5.7 %, 4.8 % |
| Men | 51.9 % |
| Under 14 | 19.8 %. The mean age is 33 |
| Without a vocation | 19.5 %: the children under the working age |
| The most held vocations, of the persons with one | Servant 16.9 %, Labourer 15.2 %, Farmer 15.1 %, Weaver 5.5 %, Beggar 4.8 %, Priest 4.6 %, Herder 3.4 %, Brewer 3.3 %, Soldier 2.0 %, Shopkeeper 1.9 %, Carpenter 1.8 %, Healer 1.7 % |
| In a village | Farmer 32 %, Labourer 17 %, Servant 15 %, Herder 7 %, Priest 3 %, Weaver 3 %, Gardener 3 %, Brewer 3 % |
| In a town | Servant 17 %, Labourer 15 %, Weaver 8 %, Farmer 7 %, Beggar 6 %, Priest 4 %, Brewer 4 %, Soldier 3 % |
| In a city | Servant 19 %, Labourer 13 %, Beggar 8 %, Priest 6 %, Weaver 6 %, Farmer 6 %, Brewer 3 %, Soldier 3 % |

Every default vocation is held by somebody. The farmers are 15 % of the persons with a
vocation, where the list gives them 35 % of the labour force of a kingdom: the vocations
of a place still follow the wealth of the household and not the land (section 8), and a
Poor household holds a labourer or a servant, never a farmer.

**Measured before the villages** on the 676 kingdoms of section 6, 252,203 persons of
cities and towns:

| Fact | Value |
|---|---|
| Persons in households, per kingdom | median 356, 102 to 704 for nine kingdoms in ten, at most 1,188 |
| Head, spouse, child, parent, sibling, servant | 34.0 %, 18.9 %, 29.8 %, 4.9 %, 5.0 %, 7.4 % |
| Heads of a family of two or more with a husband or a wife | 74.8 % |
| Men | 51.9 % |
| Under 14 | 17.7 %. The mean age is 34 |
| Without a vocation | 17.3 %: the children under the working age |
| The most held vocations, of the persons with one | Servant 18.7 %, Labourer 13.6 %, Beggar 7.0 %, Weaver 6.4 %, Farmer 6.1 %, Priest 5.2 %, Brewer 3.6 %, Soldier 3.0 %, Shopkeeper 2.9 %, Carter 2.3 %, Noble 2.0 % |

Every default vocation is held by somebody.

Open:

- Which persons are important enough to be authored first.
- The vocations of a village by its land. The land leans the weights since 2026-12-17, by
  how a place stands beside the other settlements of its kingdom: a village in a desert
  kingdom holds as many farmers as one in a grain kingdom, and nothing is counted against
  what the land can feed (section 8).
- The role of a person in its vocation and in a faction, and the list of roles (section 8).
  The grade of section 12 (apprentice, journeyman, master by the years in the vocation) is
  a first cut of the role in the vocation.
- The variant of a vocation, the by-work, the share by sex, the factors of the races and
  the Supernatural Field (section 8). A woman holds a vocation like a man today, but for
  the courtesan, who is a woman of 18 to 59.
- The oldest of a race. A person is up to 90 in human years, which is an Elf of 886 to 896
  against a lifespan of 500 to 600: as a human of 90 against "about 60 years". The
  Amberbloods live "about 110 years walking, then centuries standing", and nobody stands.
- The grown ages of the races are judgement, but those of the Orcs and the Swiftborn,
  which [races-basis.md](races-basis.md) names.
- Family links between households. Only the heads of the households of a house are kin
  (section 6).
- More name models. The seven human races share the common one, which is British.
- The fixed numbers are first values.

---

## 8. Vocations

Stage: Peopled (section 7): every person of a city, a town or a village gets a vocation,
and the head of a household in the Housed stage (section 6). Not specified as a rule of a
place, but for the resources of a vocation, which lean its weight in a place.

A vocation is the work a person does: farmer, smith, priest, guard and so on.

The rules below were decided on 2026-11-15. The list of vocations is in the reference data
(see "In the reference data" below). Since 2026-11-21 a person of a city
or a town gets a vocation from the list, by the rule of section 7: the wealth of its
household and the standing of the vocation decide. Since 2026-12-17 a vocation names its
resources, and the land and the trade of a place lean its weight there ("The resources of
a vocation" below). No other rule below is specified in detail or implemented: no place
has a mix of vocations worked out as a whole, and no person has a variant or a by-work.

**Vocation and role are two facts.** The vocation is the work, one of the list, with a
variant (a herder who is a shepherd). The role is the position of the person: in the
household, in the vocation (apprentice, master) or in a faction. A slave who is a smith
has the vocation Smith and the role slave. The Stub of a person holds both. The role in
the vocation is not specified. Its first cut is the grade of section 12: apprentice,
journeyman or master by the years since the working age, which scales what the vocation
gives of its skills.

**A person has one vocation and can have a by-work.** The by-work is a second vocation
beside the main one: the farmer who brews, the smith with a field. Every vocation lists
the by-works that fit it, and a person can only get one of those. By-work is more frequent
in the countryside than in a town or a city.

**The vocations are a list in the reference data**, like the races. A vocation is a value of
`Vocation`: generated data points at a vocation by it, and so do the rules that name
one (the kinds of lesser faction, those who lead a faction and the servants). The list has
51 vocations in nine sectors:

| Sector | Vocations |
|---|---|
| Land and water | Farmer, Gardener, Herder, Fisher, Hunter, Forester, Miner, Quarryman, Salter |
| Processing | Miller, Baker, Brewer, Butcher, Charcoal burner, Smelter, Tanner, Weaver |
| Craft | Smith, Carpenter, Shipwright, Mason, Potter, Glassmaker, Leatherworker, Tailor, Jeweller, Artist, Artificer |
| Trade and transport | Merchant, Shopkeeper, Carter, Sailor, Innkeeper |
| Service | Healer, Servant, Entertainer, Courtesan |
| Governance and war | Noble, Official, Soldier, Guard |
| Faith and learning | Priest, Scribe, Scholar |
| Supernatural | Mage, Alchemist, Seer |
| Margins | Labourer, Beggar, Thief, Bandit |

**The resources of a vocation.** A vocation names its main resources, which the work
takes or is made of, and its other resources, which it needs beside them or works less
often. The five vocations of Trade and transport follow trade: the Trade factor of the
Prospect of a place stands where a main resource would. The fit of the land of a place for
a vocation (section 7) leans the weight of the vocation there and moves the wealth of a
household whose head holds it (section 6). The table was made on 2026-12-17 from the
descriptions of the vocations and the resources, in line with the seat resources of the
guilds (section 4.7), and has no source behind it. It is `MainResources`, `OtherResources`
and `ByTrade` of `Vocation`: change them together.

| Vocation | Main | Other |
|---|---|---|
| Farmer | Grain | Produce, Fibre |
| Gardener | Produce, Orchard | Herbs, Spices, Stimulants & sugar |
| Herder | Livestock | Horses & pack animals |
| Fisher | Fish | Salt |
| Hunter | Wild food & game, Furs & ivory | |
| Forester | Timber | Fuel |
| Miner | Iron ore, Copper ore, Tin, Silver & lead, Gold, Gems & pearls | |
| Quarryman | Stone | Clay, Crystal |
| Salter | Salt | Fuel |
| Miller | Grain | |
| Baker | Grain | Fuel |
| Brewer | Grain | Orchard, Herbs, Stimulants & sugar |
| Butcher | Livestock | Wild food & game, Salt |
| Charcoal burner | Timber, Fuel | |
| Smelter | Iron ore, Copper ore, Tin, Silver & lead, Gold | Fuel |
| Tanner | Livestock | Reagents |
| Weaver | Fibre | Livestock, Dyes |
| Smith | Iron ore | Fuel, Copper ore, Tin |
| Carpenter | Timber | |
| Shipwright | Timber | Fibre |
| Mason | Stone | Clay |
| Potter | Clay | Fuel |
| Glassmaker | Crystal | Fuel, Reagents |
| Leatherworker | Livestock | Furs & ivory |
| Tailor | Fibre | Dyes, Furs & ivory |
| Jeweller | Gold, Silver & lead, Gems & pearls | |
| Artist | | Stone, Dyes |
| Artificer | Arcane materials | Iron ore, Copper ore, Crystal |
| Merchant, Shopkeeper, Sailor, Innkeeper | the trade | |
| Carter | the trade | Horses & pack animals |
| Healer | Herbs | Reagents, Spices |
| Mage | Arcane materials | Crystal |
| Alchemist | Reagents | Herbs, Arcane materials, Spices |
| Seer | | Herbs, Arcane materials |

35 vocations have a fit: 30 by a main resource and five by the trade. The Artist and the
Seer name other resources only, and have none. The other 14 name nothing: Servant,
Entertainer, Courtesan, Noble, Official, Soldier, Guard, Priest, Scribe, Scholar, Labourer,
Beggar, Thief and Bandit. Dyes, Spices, Stimulants & sugar and Horses & pack animals are
no vocation's main resource.

A smaller trade is a variant of one of them: the monk of Priest, the armourer of Smith,
the guide of Hunter, the dyer of Weaver, the boatman of Sailor and the banker of Merchant.

**In the reference data.** The list is `Vocation.All`. A vocation holds:

| Value | Meaning |
|---|---|
| `Id` | What the vocation is known by in data that is written out |
| `Name` | The name shown |
| `Sector` | One of the nine sectors |
| `LowestTier` | Countryside, Town, City or Capital |
| `SharePercent` | The starting share of the labour force of a whole kingdom, in per cent |
| `Standing` | The social standing, as a range `Min` to `Max` on a scale of six: 1 outcast, 2 poor, 3 common, 4 middling, 5 wealthy, 6 ruling. The wealth of a household picks among the vocations whose standing fits it (section 7) |
| `OnWater` | The vocation is only found in a place on water: the shipwright and the sailor. By default no |
| `MainResources`, `OtherResources`, `ByTrade` | The resources of the vocation, and whether it follows trade ("The resources of a vocation" above). By default none and no |
| `ForSex`, `FromAge` | The only sex that holds the vocation, and the lowest human age at which a person holds it (section 7). By default none and 0: the courtesan is a woman, from 18 |
| `ToAge`, `PastAge` | The highest human age at which a person holds the vocation, and the vocation held by somebody who is drawn it past that age (section 7). By default none: the courtesan is 59 at most, the last age of Middle-aged, and a servant past it |
| `Variants` | The smaller trades the vocation covers. Each has a `Name`, a `Description` and a `Lore` |
| `MainAbility`, `SecondaryAbility` | The two abilities the work trains: those of the sector, unless the vocation names its own (section 10) |
| `ConvictionLeaning` | How the vocation leans the convictions of those who hold it, −15 to 15 for the convictions it names (section 10) |
| `Description` | What the vocation is: the work a person of it does |
| `Lore` | The standing, the customs and the quarrels of the vocation |

The default `Description` and `Lore` are the opening paragraph and the line "Lore" of the
entry of the vocation in [research/vocations.md](research/vocations.md) section 3, without
the citations (`model/static/Vocation.cs`). No rule reads them.
A variant has the same two texts, so that a shepherd is not drawn as any herder. No doc
describes a variant, so the two texts of the 476 default variants are written in
`model/static/Vocation.cs`, keyed by "vocation id/variant
name": the work of the variant and what a picture of the person shows. A name that two
vocations share has a text for each (the sawyer of the forester saws over a pit, that of
the miller runs a sawmill). The lore is the standing, the customs and the quarrels of
the variant, and names a race of [races-basis.md](races-basis.md) where one is known for
the work.
The defaults of `LowestTier`, `SharePercent`, `Standing`, `OnWater` and `Variants` are
those of [research/vocations.md](research/vocations.md) section 3: the index table and the
"Covers" line of each vocation, but for the five shares named below. The scale of the standing is that of its section 2.4, and
13 of the 51 vocations have a range: a healer stands from 3 to 5, a courtesan from 1 to 5.
The shares of five vocations were changed on 2026-12-17, by a ruling of the user on how
often they are met in the generated kingdoms: the Priest from 2.5 to 0.6, the Brewer from
1.2 to 0.6, the Servant from 7.9 to 4, the Courtesan from 0.1 to 0.4 and the Innkeeper
from 0.8 to 1.6 (section 7, "Measured after the shares were changed"). The shares summed
to 100 before that and sum to 94.7 now: a share is a weight beside the other vocations
that fit a wealth and a place, so the sum decides nothing. The other shares are starting
values and are not tuned against generated kingdoms. A vocation does not yet hold its outputs, its by-works or its share
by sex, and of its inputs only the resources of the map: only the courtesan names a sex, and holds no man.

**Products are names only.** A vocation lists what it consumes and what it produces by id.
The ids are the resources of the map and the products made from them: iron, cloth, flour,
and the by-products wool, hides, dairy, tallow, horn, tanbark, potash, resin and pitch. A
product has no amount on the map and does not flow between places. The lists say which
vocations a place can have (a smelter needs ore and fuel) and what a place must bring in
or can send out (smiths without a smelter in reach bring in iron).

**A rural person lives in a village.** Decided on 2026-12-06: a third of the persons of a
kingdom live in villages, which stand on Prospects of their own (section 5.2,
map-generation.md section 15.7). Until then the rule was that a rural person belongs to a
hamlet and that there are no villages. The vocations of a village are to be worked out
from the resources of the hamlets around it and its persons, and those of a city or a
town per city or town. Until that rule exists, a person draws its vocation by itself
(section 7), with the weight of a vocation leaned by the resources of the place since
2026-12-17.

**The tiers are relative.** A vocation has a lowest tier in which it is found:
countryside, town, city or capital. The tier of a place follows from what the place is,
not from its head count.

**A race shapes the vocations of its people.** A race can carry a factor per vocation:
above 1 for the work the race is known for, and 0 for work the race never does. The
factors live on the race, so adding a race touches one record.

**Work is divided by sex as in the medieval record.** Every vocation carries a share by
sex. A race can switch the division off for its people. The Twofold do.

**Slave is a role, and slavery is a fact of the race.** Whether a race keeps slaves is
said on the race.

**The supernatural vocations are rare and follow the Supernatural Field.** Mages,
alchemists and seers are few, and their share rises and falls with the field at the place.

**The map gets the resources the vocations lack.** Three new generated resources:
reagents (alum, sulphur, quicksilver, saltpetre), herbs, and arcane materials, which
follow the Supernatural Field. Two sets of new variants: gypsum and alabaster of Stone,
and elephants, reindeer and sled dogs of Horses & pack animals. Their rules are in
[map-generation.md](map-generation.md) section 14 and Appendices C, D and G, and they
are implemented.

Open:

- What more a vocation holds in the reference data: the inputs and outputs, the by-works,
  the shares by sex and the condition of each variant. Whether the starting shares and
  lowest tiers of the research note stand.
- The rule that gives the vocations of a place from its resources, its size, its races and
  the fields, and the purpose numbers of its draws.
- The list of roles, and which roles fit which vocations.
- What a child and an old person hold. A person holds a vocation from the working age
  (section 7), a child holds none and an old person keeps its vocation.
- Which hamlets a village works, and so which resources its vocations read. The village
  Prospects are placed by the persons of the hamlets (map-generation.md section 15.7), but
  no hamlet belongs to a village yet.
- The factors per race, which races keep slaves, and which races other than the Twofold
  switch the division by sex off.
- The capital of a kingdom is the seat of its ruling faction (section 4.4), and it is a
  city (section 5.2). What a vocation of the tier capital needs beyond that.

Material: [research/vocations.md](research/vocations.md) describes each of the 51
vocations (what it covers, its lore, its resources, where it is found, how frequent it is,
its races and factions), maps the resources and the biomes to the vocations, proposes the
new resources and holds a design note for the generator. Every entry of
[races-basis.md](races-basis.md) lists the work the race is known for.

### 8.1 Tools

Stage: none, a list in the reference data. The coat of arms of a kingdom draws a tool as
its figure (section 4.11); nothing else draws one.

A tool is a thing a vocation works with: the anvil of the smith, the sickle of the farmer,
the fleam of the healer. The tools are a list in the reference data, like the vocations, so
the code knows no tool by name. A tool of this list is not the produced resource group
Tools of [map-generation.md](map-generation.md) Appendix G.1: the group is the goods a
place makes and trades, a tool of the list is a kind of thing a person of a vocation holds.

What the tools are for:

- **Emblems.** The coats of arms of houses, guilds and some cities are to take their
  charges from the tools of a vocation, as the guilds of the record bear the tools of their
  trade: three hammers for the smiths, three fleams for the barbers
  ([research/heraldry-coat-of-arms-generation.md](research/heraldry-coat-of-arms-generation.md)
  sections 4.2 and 4.3). A family named for its work, a guild, and a city or a town known for
  one trade are the bearers in view. The coat of arms of a kingdom is specified in section
  4.11: the tools of the vocations its ruling faction gathers share one weight by their
  emblem weights. The coats of families, guilds and cities are not specified.
- **Portraits.** What a person of a vocation holds or wears at work (section 9).

**In the reference data.** The list is `Tool.All`. A tool holds:

| Value | Meaning |
|---|---|
| `Id` | What the generated data knows the tool by, in camelCase. Unique in the list |
| `Name` | The name shown |
| `Vocations` | The vocations that work with the tool, the vocation it belongs to most first. At least one |
| `EmblemWeight` | How well the tool serves as the emblem of its vocations: its weight when an emblem is drawn among the tools of the vocations of a bearer (section 4.11). 0 means never. By default 1 |
| `Description` | What it is and looks like: the text a picture of it is drawn from |
| `Lore` | What the peoples of the world make of it and tell about it |

The description and the lore of a default tool are those of its entry in
[tools-basis.md](tools-basis.md), the description without its source. They are in
`model/static/Tool.cs`. No rule reads them: they are what a picture
of the tool is drawn from.

The tools of a vocation are the tools that list it, in the order of the list.
Its emblems are those of its tools with an emblem
weight above 0. The relation is many to many: the longbow is a tool of the hunter, the
soldier and the bandit. It lives on the tool, so a new tool touches one record, and a new
vocation gets its tools by naming it in their `Vocations`.

A vocation is in its list once. A tool has an id of its own, lists at least one vocation
and has an emblem weight of 0 or more. Tests hold the lists to this; nothing checks it when
the world is created.

**The default list** holds 146 tools: those of [tools-basis.md](tools-basis.md), in
its order, with its names. The `Vocations` of a tool are its line "Fitting vocations",
the vocation it stands under first. Every one of the 51 default vocations has at least two
tools and at least one with an emblem weight above 0.

The emblem weights of the defaults run from 0 to 3. They are the judgement of this
section and starting values:

| Weight | Meaning | Count | Examples |
|---|---|---|---|
| 0 | Cannot be drawn as one plain figure: a building, a pit, a heap, a set of small parts | 19 | Charcoal clamp, tan pits, bloomery furnace, treadwheel crane, kneading trough |
| 1 | Can be drawn, but does not say its trade at a glance | 59 | Seine net, windlass, awl, tally stick, rune stick |
| 2 | A plain figure that says its trade | 51 | Heavy plough, cleaver, trowel, potter's wheel, quill pen and penknife |
| 3 | The sign of its trade, borne as one in the record or as a common charge | 17 | Sickle, bee skep, shepherd's crook, hunting horn, felling axe, miner's iron and hammer, pole axe, anvil, hammers and tongs, coin balance, fleam and bleeding bowl, mortar and pestle, harp, knightly sword, mace of office, chalice, armillary sphere |

Six vocations have no tool above 1: the salter, the charcoal burner, the tanner, the
jeweller, the artist and the artificer. For two of them the arms of the record show the
product rather than a tool: the covered salts of the salters, the covered cup of the
goldsmiths. Products are not a list yet.

Open:

- Whether a product of a vocation can be an emblem beside its tools, and the coats of the
  bearers other than a kingdom.
- Whether a tool belongs to some vocations more than to others, beyond the first
  vocation of its list.
- Whether a race has tools of its own, or a factor per tool as it is to have per vocation.

---

## 9. Looks

Stage: Peopled. The lists and what the looks of a person hold are specified and in the
reference data, and the looks of every person of a household are drawn
since 2026-11-22 (section 9.7).

The looks of a person are what a portrait must show beyond the race: the skin, the eyes,
the hair, the outfit and the accessories. The portrait itself is authored by a diffusion
model. The looks are not: they are derived data and part of the Stub of the person, drawn
by the person generator like the name and the vocation, so that a person has its looks
before any picture is made and every picture of the person repeats them.

**Portrait components.** The looks are built from portrait components. A component is one
fixed piece of the description of a person, picked from a list and then repeated word for
word in every picture of that person. That is what the makers of the image models ask for:
write the description of a character once, in concrete visual terms, and repeat it in full
in every prompt ([research/portrait-components.md](research/portrait-components.md)
section 10). There are seven lists of components, all in the reference data, so the code knows
no component by name:

| List | Entries | What an entry is | Section |
|---|---|---|---|
| `SkinColor` | 32 | A tone of skin, with the marking of the skin where that is the mark of a race | 9.2 |
| `EyeColor` | 27 | A color of the eyes, with the pupil where that is the mark of a race | 9.2 |
| `HairColor` | 23 | A color of the hair, and the color it turns into with age | 9.2 |
| `Hairstyle` | 52 | How the hair is worn, with the beard or the head covering where that is the point | 9.3 |
| `Outfit` | 163 | What is worn, from the head covering to the shoes | 9.4 |
| `Fabric` | 12 | A woven cloth an outfit is made of, with the wealth that wears it | 9.4 |
| `Accessory` | 51 | A piece of jewellery, of one of eight kinds | 9.5 |

The colors of an outfit are not a list of their own: they are two colors of the
`Color` list of section 9.1.

**The looks of a person.** `Looks` on the Stub of a person holds one entry of
each list, the hair color before it greyed, and the two colors and the fabric of the outfit:

| Value | Meaning |
|---|---|
| `SkinColor` | A skin color. None when the race of the person lists none |
| `EyeColor` | An eye color. None when the race lists none |
| `HairColor` | The hair color a picture shows: the natural color, or the color it has turned into at the age of the person (section 9.7). None when the race lists none: a race without hair |
| `NaturalHairColor` | The hair color before it greys: a color of the race, and the one a child shares with its father or its mother. None when the race lists none |
| `Hairstyle` | A hairstyle. None when no hairstyle fits the person |
| `Outfit` | An outfit. None when no outfit fits the person |
| `OutfitMainColor` | A color of the `Color` list: the body of the outfit. None without an outfit |
| `OutfitAccentColor` | A color of the `Color` list: the trim, the sash or the lining. None without an outfit |
| `OutfitFabric` | A fabric of the `Fabric` list: the cloth of the outfit, by the wealth of the household. None without an outfit, and for an outfit that names its material |
| `Accessories` | The accessories the person wears: none, one or several, at most one of a kind |

The looks are drawn with the person in the Peopled stage (section 9.7), so every generated
person has them.

**What a portrait is drawn from.** A race has two texts for its pictures (section 2). The
text for the portrait says what a head-and-shoulders picture shows of every person of the
race: the face and the marks that tell the race apart, such as the tusks of an Orc or the
ears of a Catfolk. The text for the full-body picture adds the build and the marks of the
body. The components say what differs from person to person. A portrait holds the human
age, the sex and the name of the race of the person, the description of its life stage
(section 10), the text of the race for the portrait, its skin, eye and hair colors and its
hairstyle, and then the expression of its face. It holds the outfit only up to "Below:", and of the accessories only those worn
at the neck, on the ears, on the dress, on the head or in the hair. A full-body picture is
made from the portrait. It holds the human age, the sex and the race again, with the height
and the weight of the person, both texts of the race, the whole outfit and every accessory,
and it closes with its frame once more. It does not repeat the life stage, the colors, the
hairstyle or the expression: the portrait shows them. The description of the race is
written for a reader and is in no prompt.

**The expression.** A portrait says the expression of the face from three facets of the
person (section 10). Each moves one part of the face, so the three never say two things of
the same part, and any mix of them is one sentence. This is no generation rule: it is in
`Portraits` (`Expression`), it draws nothing, and the table is also its list of phrases:
change them together.

| Facet | Part | 20 and lower | 21 to 35 | 65 to 79 | 80 and higher |
|---|---|---|---|---|---|
| Compassion | The mouth | a contemptuous sneer, the upper lip curled on one side | a hard, unsmiling mouth | a soft, gentle smile | a warm, kind smile that creases the cheeks |
| Honesty | The eyes | a sly sidelong look from narrowed eyes | a guarded look, the eyes a little narrowed | an open, frank look, the clear eyes meeting the viewer | wide, open eyes that look straight at the viewer |
| Greed | The brow | high, relaxed brows and an open, easy, good-humoured face | a smooth, untroubled brow | one eyebrow raised in an appraising look | low, drawn brows and a tight jaw, a hard, covetous face |

A facet from 36 to 64 says nothing. The sentence is "He has" or "She has" and the phrases
of the mouth, the eyes and the brow, in that order, such as "She has a soft, gentle smile
and a sly sidelong look from narrowed eyes." With no phrase it is "He has a calm, neutral
expression." It stands after the hairstyle.

- Nobody under 5 in human years has the sentence.
- From 5 to 17 a facet at 20 or lower or at 80 or higher has its mild phrase.
- A person of a race whose face shows no expression (section 2) has no sentence.
- The facet is read as it is, not beside the lean of its race: a candid people looks candid.
- A picture of somebody whose facets are not given, such as the player, has no sentence.

Measured on 2026-12-17 on the 25 kingdoms around (0, 0) of the default seed, 46,683
persons: 10.3 % have no sentence. Of the others 25.6 % are neutral, 44.2 % have one phrase,
25.3 % two and 4.8 % three. A mild phrase is held by 13 to 20 % and a strong one by 1.4 to
3.9 %. Among the human races the shares are even. A race that leans a facet shows it: 65 %
of the Widegaze, 53 % of the Brinefolk and 52 % of the Dwarves have the frank look or the
wide eyes, 53 % of the Hearthbloods smile, 41 % of the Dwarves have the raised eyebrow or
the covetous face, and 41 % of the Noonfolk and 39 % of the Orcs the smooth or the open brow.
The words were tried on 2026-12-17 on 43 portraits of five persons (a Northman, a Midlander
woman, an Orc, a Catfolk and a Dwarf), each person with one picture seed, and seven of the
twelve phrases were written again after the first pictures. The model draws the sentence
where it stands, on every one of the five. The mouth leads: beside a smile the eyes and the
brow are hardly seen, and the sneer, the sly look and the covetous face all come out as a
scowl, so a picture tells a kind person from a hard one well and a cruel one from a
grasping one poorly. The mild phrases of Honesty and of low Greed are close to the neutral
face.

**The style and the background.** How the pictures of a world are made is on its foundation:
one image style and one image background, each a value of a list of the reference data. No
generation rule reads them.

| `ImageStyle` | Its text |
| --- | --- |
| Realistic Photography | Realistic photograph, taken with a portrait lens in natural light, with sharp focus and lifelike detail. |
| Cartoon | Cartoon illustration with bold clean outlines, simplified shapes and flat bright colors. |
| Anime | Anime illustration with clean line art, cel shading and large expressive eyes. |
| Painted, the default | Oil painting in the manner of a realistic fantasy illustration, with visible brushwork. |

| `ImageBackground` | Its text |
| --- | --- |
| Green field | against a green field under a blue sky with some clouds |
| White | against a plain white background in soft even light |
| Black | against a plain black background in soft even light |
| Neutral, the default | against a plain neutral background in soft even light |

The text of the style is the first sentence of the prompt of a portrait, and the text of the
background closes the sentence that frames it. A full-body picture is made from the portrait,
and its prompt says both again: the sentence that frames the whole figure comes first and
closes with the text of the background, and the text of the style is the second sentence.

**Texts.** Every hairstyle, outfit and accessory has a `Description` and a `Lore`, like a
tool (section 8.1). A skin, eye or hair color has a `Description` and no lore: it is a
color. The description of a color is a part of a sentence, such as "golden-tan skin with
a warm yellow-gold undertone", so that the descriptions of a person can be set one after
the other. No rule reads the texts. The default texts are in
`model/static/Hairstyle.cs`, `Outfit.cs` and `Accessory.cs`, and those of the colors in
`SkinColor.cs`, `EyeColor.cs` and `HairColor.cs`.

A component has an id of its own in its list, and the lists keep the rules of sections 9.2
to 9.5. Tests hold the lists to this; nothing checks it when the world is created.

Material: [research/portrait-components.md](research/portrait-components.md) holds the
lists the defaults are built from, with the sources of each entry, the fit to races and
climates, and what the makers of the image models say about keeping a person the same
between pictures. Section 9.6 says what the defaults take from it and what they leave. The
Appearance part of every entry of [races-basis.md](races-basis.md) says what a portrait of
the race must show.

### 9.1 Colors

A color is a named color of cloth, paint and banners. The colors are a list in the
reference data, like the races, and a color is added or changed by editing the list. Each
color has:

- An **id** and a **name**. Generated data points at a color by its id. The ids must be
  given and unique.
- A **value** as `#RRGGBB`: what a picture shows. Its lightness decides which secondary
  color stands out against a main color (section 4.9).

A color has an id of its own and a value as `#RRGGBB`.

Four things point at the list: the favourite colors of a race (section 2), the main and
the secondary color of a faction (section 4.9), the colors an outfit decides and the two
colors of the outfit of a person (section 9.4). The list holds the colors of things that
are made: the colors of skin, eyes and hair are three lists of their own (section 9.2).

The default list holds 24 colors, from undyed cloth to the costly dyes. The values are
starting values.

| Id | Name | Value | Lightness | What it is |
|---|---|---|---|---|
| `white` | White | `#F2F0E6` | 0.94 | Bleached linen, chalk, lime wash |
| `cream` | Cream | `#E8DCC0` | 0.86 | Undyed wool and linen, ivory, pearl |
| `silver` | Silver | `#C0C4C8` | 0.77 | Silver, tin, polished steel |
| `grey` | Grey | `#8A8D8F` | 0.55 | Undyed grey wool, ash, stone |
| `black` | Black | `#1E1E22` | 0.12 | Oak gall and iron, soot |
| `tan` | Tan | `#C8A977` | 0.68 | Raw hide, sand, straw |
| `brown` | Brown | `#6B4423` | 0.30 | Walnut husk, bark, undyed dark wool |
| `russet` | Russet | `#8B3A1E` | 0.31 | Rust, tanned leather, red earth |
| `ochre` | Ochre | `#C98A2B` | 0.57 | Yellow earth, amber, honey |
| `gold` | Gold | `#D4A017` | 0.63 | Gold leaf, brass, gilt thread |
| `yellow` | Yellow | `#F2CB05` | 0.75 | Weld, sulphur |
| `saffron` | Saffron | `#F28C0F` | 0.61 | Saffron, turmeric |
| `orange` | Orange | `#E0651A` | 0.51 | Madder over weld, flame |
| `red` | Red | `#C1272D` | 0.34 | Madder |
| `crimson` | Crimson | `#8C1127` | 0.22 | Kermes and lac: a costly dye |
| `rose` | Rose | `#D9778B` | 0.59 | Weak madder, coral, pink salt |
| `purple` | Purple | `#6A2C8C` | 0.29 | Sea-snail purple, lichen, wine: the costliest dye |
| `indigo` | Indigo | `#2B2D6E` | 0.20 | Indigo dyed deep |
| `blue` | Blue | `#1F5FA8` | 0.33 | Woad |
| `skyBlue` | Sky blue | `#7FB6DE` | 0.67 | Weak woad, the clear sky |
| `teal` | Teal | `#1F7A7A` | 0.37 | Woad over weld, jade, the sea |
| `green` | Green | `#2E8B3D` | 0.40 | Weld over woad, new leaves |
| `forestGreen` | Forest green | `#1F4D2B` | 0.23 | Deep green of old forest |
| `olive` | Olive | `#6B7A2A` | 0.43 | Olive leaf, moss, bronze gone green |

Open:

- A cost per color, so that crimson and purple are the colors of the rich.

### 9.2 Skin, eye and hair colors

Stage: none, three lists in the reference data. The colors of a person are drawn in the
Peopled stage (section 9.7).

The color of the skin, the eyes and the hair of a person is one of the colors of its
race. The three lists are `SkinColor`, `EyeColor` and `HairColor`. A color holds:

| Value | Meaning |
|---|---|
| `Id` | What the generated data knows the color by, in camelCase. Unique in its list |
| `Name` | The name shown |
| `Description` | What a picture shows, as a part of a sentence: "pale grey eyes with a dark rim around the iris" |
| `Greying` | Hair colors only. The hair color this one turns into as the person greys. By default, the color does not change with age |

A color is more than a hue where the mark of a race lies in the skin, the eye or the hair
itself: the blue-grey lips of the Hoarkin are in their skin color, the bar pupil of the
Widegaze and the slit pupil of the Catfolk in their eye colors, and the rings of the hair
of the Swiftborn in their hair color. So a color has no value as `#RRGGBB`, and the
three lists are not the `Color` list of section 9.1.

**The colors of a race.** A race lists its colors in `SkinColors`,
`EyeColors` and `HairColors`, the commonest first (section 2). The lists live on the
race, because the colors of a people are a fact of the people, and a new race names its
colors in its own entry. A race that lists none of a kind has persons without that
component.

**Greying.** A race lists the colors of the hair before it greys. `Greying` chains them to
the colors of age: black turns to greying dark, greying dark to iron grey, iron grey to
white, and the fair and the red colors to greying fair and then to white. The colors
that are the mark of a race and not of an age, such as the silver-white of the Elves of
the cold woods, do not grey. Section 9.7 says at what age the hair of a person turns.

A race lists colors of its three lists, a hair color greys into a color of the list,
and a chain of greying ends. Tests hold the lists to this.

**The default lists** hold 32 skin colors, 27 eye colors and 23 hair colors. Twelve of
the skin colors, eight of the eye colors and ten of the hair colors are those of human
peoples, four hair colors are those of age, and the rest belong to one or two races each.
Every default race has at least one skin color and one eye color, and every race but the
Noonfolk a hair color:

| Race | Skin colors | Eye colors | Hair colors |
|---|---|---|---|
| Northmen | `fairNeutral`, `ruddyFair`, `veryFairCool` | `blue`, `grey`, `green` | `flaxen`, `goldenBlond`, `sandy`, `lightBrown`, `copperRed`, `auburn` |
| Midlanders | `fairNeutral`, `lightBeigeWarm`, `ruddyFair`, `olive`, `veryFairCool` | `earthBrown`, `clearBrown`, `blue`, `grey`, `hazelGreen`, `green`, `amber`, `jet` | `darkBrown`, `lightBrown`, `chestnut`, `sandy`, `black`, `goldenBlond`, `softBlack`, `auburn`, `copperRed`, `flaxen` |
| Saltroad folk | `redBrown`, `lightBrownGolden`, `deepRedBrown` | `earthBrown`, `green`, `amber` | `black`, `softBlack`, `darkBrown` |
| Sunlanders | `darkBrownWarm`, `deepBrownCool` | `earthBrown`, `jet` | `black` |
| Grass riders | `weatheredBronze`, `goldenTan` | `earthBrown`, `jet` | `black` |
| Rainkeepers | `mediumBrownNeutral`, `lightBrownGolden`, `darkBrownWarm` | `earthBrown`, `jet` | `black`, `softBlack` |
| Canal folk | `goldenTan`, `lightBeigeWarm` | `earthBrown`, `jet` | `black` |
| Elves | `fairNeutral`, `veryFairCool`, `mediumBrownNeutral`, `darkBrownWarm` | `green`, `gold`, `grey` | `darkBrown`, `chestnut`, `silverWhite`, `black` |
| Dwarves | `seamedRuddy`, `seamedBrown` | `earthBrown`, `clearBrown`, `grey` | `darkBrown`, `black`, `auburn`, `copperRed`, `chestnut` |
| Halflings | `fairNeutral`, `ruddyFair`, `lightBeigeWarm` | `clearBrown`, `hazelGreen`, `blue` | `darkBrown`, `lightBrown`, `sandy` |
| Gnomes | `fairNeutral`, `lightBeigeWarm` | `grey`, `clearBrown` | `snowWhite` |
| Orcs | `greyGreen`, `deepOlive`, `dunBrown` | `yellow`, `rustBrown` | `black` |
| Hoarkin | `frostPale` | `rimmedPaleGrey` | `snowWhite`, `ashGrey` |
| Hearthbloods | `flushedCopper` | `emberDark` | `black`, `darkRed` |
| Widegaze | `tawny` | `barPupilGold` | `sandy`, `lightBrown`, `darkBrown` |
| Amberbloods | `resinFreckledGold` | `beadAmber` | `chestnut`, `copperRed`, `barkBrown` |
| Brinefolk | `shellGreyWhite` | `veryLightGrey`, `veryLightGreen` | `saltPale` |
| Duskreaders | `deepBrownGrey` | `allBlack` | `black` |
| Noonfolk | `copperBrownGreenVeined`, `deepOliveGreenVeined` | `green`, `gold` | None |
| Boughwalkers | `darkBrownWarm`, `deepRedBrown` | `hazelGreen` | `black` |
| Shoalfolk | `greyCastBrown`, `greenCastBrown` | `earthBrown`, `jet` | `black` |
| Swiftborn | `olive`, `mediumBrownNeutral`, `deepOlive` | `earthBrown`, `clearBrown`, `hazelGreen` | `ringedDarkAndPale` |
| Flinchless | `fairNeutral`, `lightBeigeWarm`, `olive`, `lightBrownGolden`, `mediumBrownNeutral`, `veryFairCool`, `ruddyFair`, `goldenTan`, `weatheredBronze`, `redBrown`, `darkBrownWarm`, `deepBrownCool` | `silverGrey` | `darkBrown`, `black`, `lightBrown`, `chestnut`, `softBlack`, `sandy`, `goldenBlond`, `flaxen`, `copperRed`, `auburn` |
| Lanternkin | `clearPale` | `lightGreyBlue` | `ashGrey` |
| Stillfaces | `tawnyGrey` | `earthBrown`, `jet` | `brindledBrownGrey` |
| Twofold | `mediumBrownNeutral`, `darkBrownWarm` | `earthBrown`, `jet` | `black` |
| Bitterbloods | `oliveBrownBrightPatched` | `yellowRingedDark` | `black` |
| Catfolk | `lightBeigeWarm`, `tawny`, `fairNeutral`, `redBrown`, `lightBrownGolden`, `darkBrownWarm`, `smokeGrey`, `deepBrownCool` | `slitPupilAmber`, `slitPupilGold`, `slitPupilGreen`, `slitPupilCopper`, `slitPupilPaleBlue`, `oddSlitPupilEyes` | `black`, `darkBrown`, `sandy`, `copperRed`, `patchedTwoColor`, `ashGrey`, `snowWhite` |

The Appearance part of races-basis.md names no skin for the Halflings and the Gnomes, no
eyes for the Sunlanders, the Dwarves, the Halflings, the Swiftborn, the Twofold and the
Elves of the cold woods, and no hair color for the Dwarves and the Duskreaders. Their
colors in the table are a first assignment of this section.

### 9.3 Hairstyles, and who wears what

Stage: none, a list in the reference data. The hairstyle of a person is drawn in the Peopled
stage (section 9.7).

A hairstyle is how a person wears the hair. It carries the beard where the beard is the
point (the ringed beard braids of the Dwarves) and the head covering where the hair is
hidden under one (the veil and wimple of a Midlander wife). It names no hair color. The
list is `Hairstyle.All`. A hairstyle holds:

| Value | Meaning |
|---|---|
| `Id` | What the generated data knows the hairstyle by, in camelCase. Unique in the list |
| `Name` | The name shown |
| `WornBy` | Who wears it: see below. By default, everybody can |
| `Description` | What it looks like: the text a picture is drawn from |
| `Lore` | Who wears it, what it says of the wearer and what is told about it |

**Who wears what.** A hairstyle, an outfit and an accessory each say who wears them in
`WornBy`. It holds six limits, and a person can wear the thing only when every one of them
holds for the person. A limit that is not given limits nothing.

| Value | Limit | By default |
|---|---|---|
| `Sex` | The sex it is worn by | Both sexes |
| `Races` | The races that wear it | Every race |
| `LowestWealth`, `HighestWealth` | The wealth of the household (section 6), from the lowest level to the highest | Destitute to Rich |
| `Vocations` | The vocations it is the dress or the mark of. Only a person with one of them wears it | The vocation does not matter |
| `LowestAge`, `HighestAge` | The ages it is worn at, in years | Any age |
| `Married` | `true`: only the married. `false`: only the unmarried. Married is a person whose husband or wife lives in the household (section 7) | Both |

The limits read facts the Stub already holds: the race, the sex, the age, the vocation and
the husband or wife of the person, and the wealth of its household. They are the columns
"Worn by" of the note made into data: hair and dress mark age and marriage more often than
rank, and rank shows as wealth.

The relation to the races and the vocations lives on the thing that is worn, as the
vocations of a tool live on the tool (section 8.1). A new outfit touches one record, and a
new race gets its dress by being named in the `Races` of what it wears.

What a person can wear is every entry whose limits hold. Which of them the
person gets is the draw of section 9.7.

The lowest wealth of a `WornBy` is not above its highest, and its ages are 0 or more and do
not run backwards.

**The default list** holds 52 hairstyles: 18 worn by women only, 13 by men only
and 21 by both sexes. Every default race has a hairstyle for each sex, at each wealth and
every age, married or not. The limits of the defaults are the judgement of this
section and starting values.

**The young.** A child is not dressed as a grown person. Since 2026-12-12 the default
lists say so with the ages of `WornBy`, and the draw knows nothing of it: a child is drawn
like everybody else, among the entries whose ages let it in. The ages follow the life
stages of section 10:

| Age | Hairstyle | Outfit | Accessories |
|---|---|---|---|
| 0 to 1 | Baby's down | Swaddling bands | None |
| 2 to 4 | Small child's hair | Child's smock | Three pieces the lore gives a child that can walk: the blue glazed bead string, the belled anklets and the scented wrist cord |
| 5 to 12 | The styles of its people a child can wear | The dress of its people cut small, without what marks rank or a rite | What the lore gives a child: beads, hoops, a first ivory figure |
| 13 and over | As a grown person, without what a rite gives later | As a grown person | As a grown person, without what a rite, an office or a deed gives later |

- An entry starts at 5 where a child can wear it and at 13 where the lore gives it to a
  grown person. Where the lore names a rite, an office or a deed, it starts there: the
  pinned high knot at 15, the topknot at 20, the archer's thumb ring at 14, the toga at 16.
- The four hairstyles that carry a beard start at 18, for both sexes of the Dwarves too.
- A child under 5 wears the same in every house: none of its entries asks for a wealth.
  The two outfits written for it name their cloth. Five outfits that are the dress of a
  race from birth or from 2 leave their fabric to the wealth of the house (section 9.4):
  those of the Noonfolk, the Hearthbloods, the Lanternkin and the Duskreaders.
- Not every race covers a child. The Noonfolk wear nothing that shades the back, and the
  Hearthbloods hold that a coat is for the sick, so both wear the dress of their race from
  birth, and the Noonfolk are hairless at every age. The Twofold tie the first sash on at
  1, the Lanternkin and the Duskreaders wear their covering from 2, and the Widegaze bind
  the hair back from 1. `RaceGroups` holds these four groups of races, and a new race is in
  all of them.
- Twelve more outfits of the child from 5 to 12 were added on 2026-12-13 (section 9.4).
- Eleven entries of the first lists are written for the young and for nobody else: the four of the table
  above, and seven for the ages at which the one entry of a race belongs to a grown person
  (section 9.6).
- An entry for the married or for a vocation has no age of its own. Nobody is married
  before 16 (section 7), and only a servant has a vocation below the working age.
- No default limit of this kind is above 20, so the looks of a person of 20 or over are
  what they were before the young had their own.

Tests hold that every default race has a hairstyle and an outfit at every age, that nobody
under 18 can wear a beard and that a child under 2 wears no accessory.

### 9.4 Outfits

Stage: none, a list in the reference data. The outfit of a person and its two colors are
drawn in the Peopled stage (section 9.7).

An outfit is what a person wears, from the head covering to the shoes. The list is
`Outfit.All`. An outfit holds what a hairstyle holds, and its colors:

| Value | Meaning |
|---|---|
| `Id`, `Name`, `WornBy`, `Lore` | As for a hairstyle (section 9.3) |
| `MainColor` | The main color, where the outfit decides it. A color of the `Color` list. By default, the color is picked for the person |
| `AccentColor` | The accent color, where the outfit decides it. By default, the color is picked for the person |
| `Fabrics` | The fabrics it is made in, where it leaves its cloth to the person. By default, none: the text names the material |
| `Description` | What it looks like. What a head-and-shoulders picture shows comes first, and the rest after "Below:". The marks `{main}` and `{accent}` stand for the two colors |

**The two colors.** The outfit of a person has a main color and an accent color, both
colors of the `Color` list of section 9.1. The main color is that of the body of the
outfit: the gown, the coat, the wrap. The accent color is that of what is set against it:
the trim, the sash, the lining, the border or the second garment.

An outfit either decides a color or leaves it to the person:

- **Decided.** The habit of a nun is black and white, the gown of a peasant undyed grey,
  the robe of a desert clansman indigo. Such an outfit names the color in `MainColor` or
  `AccentColor`, and its description writes the color out.
- **Left to the person.** A dyed coat can be any color. Such an outfit leaves the value
  out, and its description holds the mark `{main}` or `{accent}` where the color stands:
  "Long coat of wool or cotton in {main}, ..., bound at the waist with a broad {accent}
  silk sash". The color is then a fact of the person, in `OutfitMainColor` and
  `OutfitAccentColor` of its looks.

A picture is drawn from the description with the names of the two colors in the place of
the marks, in small letters: "in sky blue". The color an outfit decides is used before
the color of the person, so `OutfitMainColor` of a person in a habit is black. An outfit
can decide one color and leave the other, and it can leave the accent color unused.

**The fabric.** Rank shows in cloth more than in cut, so an outfit either names its cloth
or leaves it to the person, as it does with a color. It was adopted on 2026-12-13
([plans/fabric.md](plans/fabric.md)).

- **Named.** The thick wool of the Dwarves, the sealskin of the Hoarkin, the silk of a
  court kaftan. The text holds the material, and the outfit lists no fabric. Hide, fur,
  mail and plate are always named: they are no fabrics.
- **Left to the person.** The outfit lists the fabrics it is made in, in `Fabrics`, from
  the cheapest to the dearest, and its description holds the mark `{fabric}` where the
  cloth stands: "Long wide-sleeved robe of plain {main} {fabric}". The fabric is then a
  fact of the person, in `OutfitFabric` of its looks, and it follows the wealth of its
  household (section 9.7). The mark stands for one piece of the outfit: a second piece
  keeps the cloth of the text.

A fabric is an entry of the list `Fabric.All`:

| Value | Meaning |
|---|---|
| `Id`, `Name` | As for every list |
| `Word` | What a description says in the place of the mark, in small letters |
| `LowestWealth`, `HighestWealth` | The wealth of the households that wear it |
| `Description`, `Lore` | What it is, and who makes and wears it |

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

56 of the default outfits leave their fabric and 107 name their material. The crossed
robe of the Canal folk is hemp, cotton or silk, the waist cloth of the Rainkeepers hemp,
cotton, fine cotton or silk, the strap dress of the Northmen wool or fine wool. An outfit
that lists fabrics has one for each level of wealth it is worn at, and holds the mark;
an outfit holds the mark only when it lists fabrics. `Outfit` refuses an entry that
breaks the second rule, and tests hold both. A description without a fabric says "cloth"
in the place of the mark. A new fabric goes last.

The colors that are left to the person come from both the favourite colors of its race
and the colors of the faction of its household (section 9.7).

A color an outfit names is a color of the `Color` list.

**The default list** holds 163 outfits: 48 worn by women only, 32 by men only and
83 by both sexes. 63 of them decide their main color and 100 leave it to the person. Every
default race has an outfit for each sex at each of the five levels of wealth and at every
age (section 9.3, "The young"). 34
outfits are the dress of a vocation, among them the apron of the smith, the habit of the
priest and the mail of the soldier.

86 of the outfits were added on 2026-12-13 and are the last of the list (section 9.6). The first 24:

| Group | Outfits | Worn by |
|---|---|---|
| Armour | Scale shirt and crested helm, Brigandine and sallet, Plate harness, Boiled leather cuirass, Ring hauberk and masked helm, Leaf-scale coat, Quilted cotton armour | Both sexes, of the vocations Soldier and Guard, the plate harness also of the Noble and the leather cuirass of the Bandit |
| Light dress of women | Slip dress, Breast band and short skirt, Cropped bodice and short skirt, Halter top and short skirt | Women from 18, to 35, 40 or 45. The breast band and short skirt is worn by the unmarried only |
| Sheer dress of women | Bead-net dress, Lace blouse and sarong, Gauze gown | Women from 18, of the races of the hot lands |
| Of the courtesan | Courtesan's laced gown, Courtesan's veil and coin belt, Courtesan's front-tied robes, Companion's open shirt | The vocation Courtesan, from 18: three for women and one for men. Since 2026-12-14 a courtesan is a woman (section 7), so nobody wears the one for men |
| Of the singers and dancers | Dancer's bells and flared skirt, Singer's trailing-sleeve gown, Sleeve dancer's robe | Women of the vocation Entertainer. The dancer's bells from 18 |
| Light dress of Catfolk women | Tail-slit slip dress, Tied top and tail-knot skirt, Sheer robe and tail ribbon | Catfolk women from 18, the first to 45 and the second to 40. Each is cut for the tail and leaves the ears bare |

The other 50 are everyday dress for the 13 races that had one outfit for everybody, and
for the men of the Catfolk and the Rainkeepers and the Northmen, who had one for nearly
everybody. A sample of 20 kingdoms showed it: in those races more than nine persons in
ten wore the same. The new outfits split a race by sex, by wealth and by age, as the
outfits of the Midlanders do: most races got one for work in a poor or common house, one
for a comfortable or rich house from 18, and one or two for every day. Each keeps what
the dress of its race is for: nothing of the Noonfolk shades the back, nothing of the
Widegaze moves at the edge of sight, the Hearthbloods wear no coat and the Elves no
bright color. None of them is worn under 5, and none is the dress of a vocation.

| Race | Outfits |
|---|---|
| Elves | Dusk-grey hall robe, Forager's short tunic, River-silk gown, Close jerkin and long hose |
| Dwarves | Feast coat and gold chain, Leather cap and work smock, Quilted hall vest |
| Halflings | Apron dress and straw bonnet, Shirt sleeves and braces, Brass-buttoned tail coat, Flowered shawl and full skirt |
| Orcs | Hide skirt and tooth strings, Bare chest and war harness, Fur mantle and bone clasp, Camp smock and soot apron |
| Gnomes | Workshop apron and sleeve guards, Long gown and skull cap, Holiday jacket and striped stockings |
| Grass riders | Felt vest and loose shirt, Feast coat and tall headdress, Wrestler's open jacket, Sheepskin greatcoat |
| Noonfolk | Neck-tied front cloth, Short kilt and tool sling, Split skirt and bead belt |
| Widegaze | Close jacket and narrow trousers, Fitted plain gown and flat cap, Smooth leather coat |
| Shoalfolk | Net skirt and shell bands, Sharkskin vest and loincloth, Shore wrap and pearl cord |
| Hoarkin | Gutskin smock, Short sealskin vest, Bird-skin feast shirt |
| Brinefolk | Pan worker's loin wrap, Bleached tunic and stiff apron, Pleated white robe and shell hem |
| Hearthbloods | Bare-armed shift and cord belt, Short kilt and shoulder strap, Feast kilt and bronze collar |
| Boughwalkers | Climbing harness and knee wraps, Bound leggings and chest band, Feast wraps and seed strings |
| Catfolk | Open vest and tail-slit breeches, Long sleeveless tail-slit coat |
| Rainkeepers | Sarong and short jacket, Long court coat and turban, Loincloth and headcloth |
| Northmen | Belted wool coat and fur cap, Hooded shawl and pleated shift |

The last twelve are the dress of the child from 5 to 12, for the five races whose
children nearly all wore one outfit in the same sample. The knotted shirt of the Catfolk
is worn to 17 and the long shirt of the Saltroad boy to 13, the year before the veil.

| Race | Outfits |
|---|---|
| Catfolk | Short tail-slit smock, Knotted shirt and tail-slit shorts |
| Northmen | Girl's pinafore and wool hood, Boy's hooded tunic and leg wraps, Sheepskin jerkin and mittens |
| Orcs | Cub's fur vest, Camp runner's breechcloth |
| Rainkeepers | Girl's blouse and long skirt, Child's tunic and drawstring trousers |
| Saltroad folk | Girl's embroidered smock and trousers, Boy's long shirt and skull cap, Striped child's robe |

Every outfit that bares the body or is the dress of the courtesan starts at 18, also
where it is the dress of a vocation: this is the one exception to the rule of section 9.3
that an entry for a vocation has no age of its own.

### 9.5 Accessories

Stage: none, a list in the reference data. The accessories of a person are drawn in the
Peopled stage (section 9.7).

An accessory is a piece of jewellery worn on the body or in the hair. It differs from the
other components in one way: a person can have none, one or several. The list is
`Accessory.All`. An accessory holds what a hairstyle holds, and a kind:

| Value | Meaning |
|---|---|
| `Id`, `Name`, `WornBy`, `Description`, `Lore` | As for a hairstyle (section 9.3) |
| `Kind` | Where the piece sits: one of the eight kinds below |

| Kind | What it is | Defaults |
|---|---|---|
| `Necklace` | Worn around the neck or at the throat: a string of beads, a pendant, a neck ring, a collar | 13 |
| `Earrings` | Worn in or on the ears | 4 |
| `Bracelet` | Worn on the wrist or the upper arm: bracelets, bangles and arm bands | 6 |
| `Ring` | Worn on a finger or a thumb | 7 |
| `Brooch` | Pinned to the dress: brooches, badges and plaques | 7 |
| `Crown` | Worn on the head: crowns, circlets, diadems and wreaths | 5 |
| `BodyJewellery` | Worn anywhere else: on the nose, the ankle, a tusk or the brow, or hung from the belt | 5 |
| `HairJewellery` | Worn in the hair | 4 |

A person wears at most one accessory of a kind, so that no two pieces sit in the same
place. How many a person wears follows the wealth of its household (section 9.7): none or
one for most persons and two or three for the rich, as the note suggests.

The description writes one material into each piece, so that the text stays fixed. Where
the same piece is made cheaper or dearer, the lore says so.

**The default list** holds 51 accessories: 44 drawn from history and 7 written for
single races. 41 of them have a lowest age, from 2 to 18 (section 9.3, "The young"), and
the other ten are for the married or for a vocation. Three races have none, since their dress leaves no place for one: the
Duskreaders, the Boughwalkers and the Twofold.

### 9.6 The defaults and the note

The default lists are built from
[research/portrait-components.md](research/portrait-components.md): its entries, in its
order, with its names in sentence case and its descriptions without the sources. No test
reads the note. What differs:

- **Entries that are left out.** The note was written for 32 races, and five of them are
  not in the default list (Tinefolk, Hushfolk, Longsleepers, Eyrie folk and Lineminds).
  The entries written for them alone are left out: three skin colors, two hair colors,
  four eye colors, one hairstyle, four outfits and two accessories. So are one outfit and
  one accessory of the high valleys, the pinned mountain dress and the gold ear spools,
  which no race of the list wears. The lore of one accessory lost a sentence about the
  Hushfolk.
- **The race markers are not a list.** The note has 26 race markers: antlers, tusks, a
  salt crust. A marker is fixed for the race and not picked for the person, so it stays in
  the description of the race and in its texts for the pictures (section 2).
- **One list for both sexes.** The note has a list for women, one for men and one for the
  races. Here each kind is one list, and the sex is a limit of `WornBy`.
- **The colors of the outfits.** The descriptions of the note name the colors of a dyed
  outfit. Here they hold the marks `{main}` and `{accent}`, or the one color the outfit
  decides (section 9.4).
- **Who wears what is data.** The columns "Worn by" and the tables by race of the note are
  free text and a suggestion. `WornBy` and the colors of each race are their reading as
  data. Where the note gives a people no race, the reading is of this section: the warm
  coast dress goes to the Swiftborn, the fur parka and the herder tunic to the Northmen,
  the breast cloth and sarong to the Rainkeepers. The Flinchless, the Stillfaces and the
  Amberbloods, whose entry in races-basis.md names no dress, dress as the Midlanders do.
- **The entries of the young.** Eleven entries are not in the note, which is written for
  adults: six hairstyles (Baby's down, Small child's hair, Twin child knots, Tied uncut
  hair, Long and tied back, Plain young plait) and five outfits (Swaddling bands, Child's
  smock, Hide wrap and cord, Short coat and slate, Boy's bordered tunic). The six are the
  last of the hairstyles, and the five come before the outfits that were added later. The ages of all entries are the reading of this section too: the note
  names an age for a few (its section 14, point 2).
- **The outfits added later.** 86 outfits are not in the note and are the last of their
  list (section 9.4): seven kinds of armour, seven light or sheer dresses of women, four
  outfits of the courtesan, three of the singers and dancers, three light dresses of
  Catfolk women 50 everyday outfits for the races that had one outfit for everybody and twelve outfits
  of the child from 5 to 12. Their descriptions, their
  lore and who wears them are written here, in the manner of the note: each is the dress
  of a people of history given to the race that stands nearest to it. No race whose dress
  is its mark got one of the light dresses of women. The Catfolk have three of their own, since a
  text that is shared with other races cannot name the tail.
- **The lore.** The note has lore for the accessories only. The lore of the hairstyles and
  the outfits is written in the default text files, from the columns "Worn by" of the note
  and from races-basis.md.

What each default race wears. The table leaves out the four entries of the child under 5,
which nearly every race wears (section 9.3, "The young"):

| Race | Hairstyles | Outfits | Accessories |
|---|---|---|---|
| Northmen | Single back braid, Crown braid, Knotted tail, Long and loose, Combed long with braided beard, Long and tied back | Strap dress and brooches, Nun's habit, Fur parka, Banded herder tunic, Healer's gown and satchel, Hunter's hood and jerkin, Sorceress robe, Padded coat and mail shirt, Beggar's rags, Player's motley, Smith's leather apron, Miner's hood and seat leather, Monk's habit, Padded jack and kettle hat, Shoulder-pinned cloak and tunic, Wizard's robe and pointed hat, Brigandine and sallet, Boiled leather cuirass, Courtesan's laced gown, Companion's open shirt, Singer's trailing-sleeve gown, Belted wool coat and fur cap, Hooded shawl and pleated shift, Girl's pinafore and wool hood, Boy's hooded tunic and leg wraps, Sheepskin jerkin and mittens | Amber and glass bead string, Hammer amulet, Twisted neck ring, Penannular cloak brooch |
| Midlanders | Loose with circlet, Single back braid, Twin long plaits, Crown braid, Veil and wimple, Netted side coils, Half-up side braids, Short crop, Bowl crop, Chin-length bob, Tonsure, Long and loose | Kirtle and apron, Sideless surcoat, High-belted gown, Queen's mantle, Nun's habit, Healer's gown and satchel, Hunter's hood and jerkin, Sorceress robe, Padded coat and mail shirt, Beggar's rags, Player's motley, Field tunic and hood, Smith's leather apron, Miner's hood and seat leather, Furred gown and wound hood, Doublet and hose, King's mantle and crown, Monk's habit, Mail and surcoat, Padded jack and kettle hat, Wizard's robe and pointed hat, Guild-cut town dress, Brigandine and sallet, Plate harness, Boiled leather cuirass, Slip dress, Courtesan's laced gown, Companion's open shirt, Singer's trailing-sleeve gown | Twisted neck ring, Chain of office, Gold signet ring, Bronze seal ring, Clasped-hands ring, Cabochon stone ring, Bow fibula, Ring brooch, Garnet disc brooch, Pilgrim badge, Plain brow circlet, Oak-leaf wreath, Temple rings |
| Saltroad folk | Nape knot, Tiered curls, Blunt braided wig, Shaved head, Short crop, Bare scalp, Oiled ringlets | Jewelled court collar, Linen sheath and broad collar, Desert body wrap, Court kaftan, Beggar's rags, Linen kilt and broad collar, Veil-turban and robe, Wide-sleeved grand robe, Scale shirt and crested helm, Boiled leather cuirass, Cropped bodice and short skirt, Halter top and short skirt, Bead-net dress, Courtesan's veil and coin belt, Companion's open shirt, Dancer's bells and flared skirt, Girl's embroidered smock and trousers, Boy's long shirt and skull cap, Striped child's robe | Blue glazed bead string, Silver amulet case, Plain hoop earrings, Pearl drop earrings, Single ear ring, Stacked glass bangles, Beast-head bangle, Serpent armlet, Gold signet ring, Scarab swivel ring, Chained triangle brooches, White cloth diadem, Gold nose ring, Belled anklets |
| Sunlanders | Beaded cornrows, Ochre plaits, Shaved head, Tall headwrap, Bare scalp, Warrior braids, Pattern-shaved scalp, Clay and bead crown | Wrapper and blouse, Strip-woven royal cloth, Red herder cloth, Beggar's rags, Wide-sleeved grand robe, Indigo wrapped cotton, Quilted cotton armour, Breast band and short skirt, Halter top and short skirt, Gauze gown, Courtesan's veil and coin belt, Dancer's bells and flared skirt | Tooth and bone string, Cowrie shell string, Red coral bead collar, Plain hoop earrings, Bronze upper-arm band, Open brass bangle, Beaded fringe crown |
| Grass riders | Single back braid, Winged horns, Shaved crown with side braids | Wrapped riding coat, Beggar's rags, Lamellar coat, Felt vest and loose shirt, Feast coat and tall headdress, Wrestler's open jacket, Sheepskin greatcoat | Twisted neck ring, Plain hoop earrings, Single ear ring, Archer's thumb ring, Gold stag plaque |
| Rainkeepers | Single back braid, Flowered braid, Oiled long hair | Draped sari, Breast cloth and sarong, Beggar's rags, Waist cloth and shoulder cloth, Quilted cotton armour, Cropped bodice and short skirt, Lace blouse and sarong, Courtesan's veil and coin belt, Dancer's bells and flared skirt, Sarong and short jacket, Long court coat and turban, Loincloth and headcloth, Girl's blouse and long skirt, Child's tunic and drawstring trousers | Marriage thread, Plain hoop earrings, Filigree flower earrings, Bronze upper-arm band, Stacked glass bangles, Gold signet ring, Gold nose ring, Belled anklets, Forehead pendant |
| Canal folk | Pinned high knot, Trailing court hair, Topknot, Twin child knots, Tied uncut hair | Jacket and high skirt, Layered court robes, Field jacket and straw hat, Beggar's rags, Lamellar coat, Official's badge robe, Crossed robe and sash, Courtesan's front-tied robes, Sleeve dancer's robe | Archer's thumb ring, Phoenix crown, Jade belt pendant, Carved hair comb |
| Elves | Loose with circlet, Half-up side braids, Long and swept back | Woodland greys and greens, Leaf-scale coat, Dusk-grey hall robe, Forager's short tunic, River-silk gown, Close jerkin and long hose | Plain brow circlet |
| Dwarves | Ringed beard braids, Plain young plait | Smith's leather apron, Miner's hood and seat leather, Thick wool and tool belt, Ring hauberk and masked helm, Feast coat and gold chain, Leather cap and work smock, Quilted hall vest | Bronze upper-arm band, Gold signet ring, Bronze seal ring, Cabochon stone ring |
| Halflings | Curly mop | Beggar's rags, Bright waistcoat and wide hat, Boiled leather cuirass, Apron dress and straw bonnet, Shirt sleeves and braces, Brass-buttoned tail coat, Flowered shawl and full skirt | Gold signet ring, Bronze seal ring, Clasped-hands ring, Cabochon stone ring, Ring brooch |
| Gnomes | White tufts, Pointed cap | Beggar's rags, Many-pocketed coat, Short coat and slate, Boiled leather cuirass, Workshop apron and sleeve guards, Long gown and skull cap, Holiday jacket and striped stockings | Gold signet ring, Bronze seal ring, Cabochon stone ring |
| Orcs | Coarse crest, Rough knot | Beggar's rags, Hide and won armour, Hide wrap and cord, Hide skirt and tooth strings, Bare chest and war harness, Fur mantle and bone clasp, Camp smock and soot apron, Cub's fur vest, Camp runner's breechcloth | Twisted neck ring, Tooth and bone string, Bronze upper-arm band, Banded tusks |
| Hoarkin | Dense close crop | Single sealskin, Gutskin smock, Short sealskin vest, Bird-skin feast shirt | Tooth and bone string, Ivory amulet string |
| Hearthbloods | Cropped short, Short crop | Kilt and open vest, Bare-armed shift and cord belt, Short kilt and shoulder strap, Feast kilt and bronze collar | Twisted neck ring, Bronze upper-arm band |
| Widegaze | Hard tie-back | Plain long coat and cut-away hat, Close jacket and narrow trousers, Fitted plain gown and flat cap, Smooth leather coat | Twisted neck ring, Penannular cloak brooch, Garnet disc brooch, Signal mirror disc |
| Amberbloods | Single back braid, Nape knot, Short crop, Long and loose | Kirtle and apron, Sideless surcoat, High-belted gown, Queen's mantle, Nun's habit, Healer's gown and satchel, Hunter's hood and jerkin, Sorceress robe, Padded coat and mail shirt, Beggar's rags, Player's motley, Field tunic and hood, Smith's leather apron, Miner's hood and seat leather, Furred gown and wound hood, Doublet and hose, King's mantle and crown, Monk's habit, Mail and surcoat, Padded jack and kettle hat, Wizard's robe and pointed hat, Guild-cut town dress, Brigandine and sallet, Plate harness, Boiled leather cuirass, Slip dress, Courtesan's laced gown, Companion's open shirt, Singer's trailing-sleeve gown | Tooth and bone string |
| Brinefolk | Single back braid, Nape knot, Short crop, Long and loose | Pale wrapped linen, Pan worker's loin wrap, Bleached tunic and stiff apron, Pleated white robe and shell hem | Plain hoop earrings, Beast-head bangle, Gold signet ring, Shaped salt crust |
| Duskreaders | Single back braid, Nape knot, Short crop, Long and loose | Quilted robe and cloth mask, Quilted robe and horn visor | None |
| Noonfolk | Hairless | Hip wrap, bare back, Neck-tied front cloth, Short kilt and tool sling, Split skirt and bead belt | Plain hoop earrings, Open brass bangle |
| Boughwalkers | Flat skull braids | Short wraps and pouch belts, Climbing harness and knee wraps, Bound leggings and chest band, Feast wraps and seed strings | None |
| Shoalfolk | Beaded cornrows, Cropped short, Short crop | Loincloth and dive belt, Net skirt and shell bands, Sharkskin vest and loincloth, Shore wrap and pearl cord | Cowrie shell string, Shell braid beads |
| Swiftborn | Single back braid, Long and loose, Long and tied back | Nun's habit, Pinned tunic and wrap, Priestess whites, Healer's gown and satchel, Hunter's hood and jerkin, Sorceress robe, Padded coat and mail shirt, Beggar's rags, Player's motley, Smith's leather apron, Miner's hood and seat leather, Monk's habit, Padded jack and kettle hat, Citizen's toga, One-shoulder work tunic, Wizard's robe and pointed hat, Boy's bordered tunic, Scale shirt and crested helm, Brigandine and sallet, Boiled leather cuirass, Slip dress, Breast band and short skirt, Gauze gown, Courtesan's laced gown, Companion's open shirt, Singer's trailing-sleeve gown | Plain hoop earrings, Grooved relay ring |
| Flinchless | Loose with circlet, Single back braid, Twin long plaits, Crown braid, Veil and wimple, Netted side coils, Nape knot, Cropped short, Short crop, Bowl crop, Chin-length bob, Tonsure, Long and loose | Kirtle and apron, Sideless surcoat, High-belted gown, Queen's mantle, Nun's habit, Healer's gown and satchel, Hunter's hood and jerkin, Sorceress robe, Padded coat and mail shirt, Beggar's rags, Player's motley, Field tunic and hood, Smith's leather apron, Miner's hood and seat leather, Furred gown and wound hood, Doublet and hose, King's mantle and crown, Monk's habit, Mail and surcoat, Padded jack and kettle hat, Wizard's robe and pointed hat, Guild-cut town dress, Brigandine and sallet, Plate harness, Boiled leather cuirass, Slip dress, Courtesan's laced gown, Companion's open shirt, Singer's trailing-sleeve gown | Chain of office, Gold signet ring, Bronze seal ring, Clasped-hands ring, Ring brooch |
| Lanternkin | Single back braid, Nape knot, Short crop, Long and loose | Hood, long sleeves and gloves | Cabochon stone ring, Blood-lamp vial |
| Stillfaces | Single back braid, Nape knot, Short crop, Long and loose | Kirtle and apron, Sideless surcoat, High-belted gown, Queen's mantle, Nun's habit, Healer's gown and satchel, Hunter's hood and jerkin, Sorceress robe, Padded coat and mail shirt, Beggar's rags, Player's motley, Field tunic and hood, Smith's leather apron, Miner's hood and seat leather, Furred gown and wound hood, Doublet and hose, King's mantle and crown, Monk's habit, Mail and surcoat, Padded jack and kettle hat, Wizard's robe and pointed hat, Guild-cut town dress, Brigandine and sallet, Plate harness, Boiled leather cuirass, Slip dress, Courtesan's laced gown, Companion's open shirt, Singer's trailing-sleeve gown | Scented wrist cord |
| Twofold | Oiled long hair | Wrapped cotton, saffron sash, Wrapped cotton, indigo sash | None |
| Bitterbloods | Oiled slick-back | Bare-shouldered home wrap, Gloves and waxed skin | Plain hoop earrings, Cabochon stone ring |
| Catfolk | Single back braid, Nape knot, Cropped short, Short crop, Long and loose | Beggar's rags, Loose tail-slit clothes, Hood and bound tail, Tail-slit slip dress, Tied top and tail-knot skirt, Sheer robe and tail ribbon, Open vest and tail-slit breeches, Long sleeveless tail-slit coat, Short tail-slit smock, Knotted shirt and tail-slit shorts | Tooth and bone string, Cowrie shell string, Bronze upper-arm band, Open brass bangle |

Open:

- **Children.** What a child wears is in section 9.3, "The young". Still open: the
  Pointed cap is worn from 5 for want of another, though its lore is of a grown person.
  Two outfits of the Northmen, Strap dress and brooches and Shoulder-pinned cloak and
  tunic, are worn from 5 beside the outfits of their children, though their lore is of a
  grown person. Three belong to
  older persons than 20 by their lore (White tufts, Clay and bead crown, Furred gown and
  wound hood). And whether the looks of a person change as it grows older is a question of
  play: the generator draws a person at one age.
- **Clashes.** Two components can repeat or contradict each other: a veil and a crown, a
  hat in the outfit and a hairstyle that is a head wrap, a necklace under a beard. The note
  lists them in its section 9.4. They are not data yet: only the kind of an accessory is.
- **States.** Some dress follows a state of the person that the Stub does not hold: at
  home or abroad (the Duskreaders, the Bitterbloods, the Catfolk), a feast day, a season.
  Each person gets one outfit.
- **Material.** Rank shows in cloth and metal more than in cut. Since 2026-12-13 the
  cloth of 56 outfits follows the wealth of the household (section 9.4). Still open: an
  accessory names one material, and the wealth of the household does not change it.
- **What else a portrait needs.** The shape of the face and the build are in the two
  texts of the race for the pictures (section 2), and in no list. A full-body picture
  takes the height and the weight from the stats of the person (section 10). Facial hair
  is part of four hairstyles and not a component of its own.
- Pictures are made on ComfyUI (`Portraits`). The full-body text says the text of the race
  for the portrait again, because without it the model drew a human face on a race far
  from human, such as the Catfolk. It closes with its frame once more, because otherwise
  the model repeated the portrait. No count was made of how often a person looks the same
  in its two pictures.

### 9.7 The draw

Stage: Peopled. The looks of a person are drawn with the person (section 7), after its
name. The draw reads the Stub of the person, the Stub of its household and the colors of
the faction of the household, and changes none of them. It was adopted on 2026-11-22.

The draws use the hash purposes 0x4e03 (the looks of a person) and 0x4e04 (the colors of a
father or a mother who does not live in the household), keyed as in section 6:
`key(0x4e03, household slot, person slot)` gives the stream of one person and
`key(0x4e04, household slot, couple)` the stream of a couple. The stream of a person gives
fourteen numbers, and every person takes all of them, in this order: skin, eyes, hair,
greying age, hairstyle, outfit, livery, main color, accent color, one more accessory,
three for the accessories, and the fabric. The fabric is the last, since it was added
last: no draw that was there before it moved. So the name, the age and the vocation of a person do not move
when a list of portrait components changes, and a change to one list moves only the
component that is drawn from it.

| Fixed number | Value |
|---|---|
| The weight of the k-th color of a list of a race | 1 / k |
| The hair starts to grey at an age of | 35 to 55 |
| The hair takes a further step of its greying every | 12 years |
| The weight of an entry that is the dress or the mark of the vocation of the person | 4. Any other entry weighs 1 |
| The weight of the k-th favourite color of the race, and of any other color | 4 / k and 0.2 |
| The lightness of the accent color differs from that of the main color by at least | 0.25 |
| The chance that a person of a household of a faction wears the colors of the faction | 0.5 |
| The accessories of a Destitute, Poor, Common, Comfortable and Rich person | 0, 0, 0, 1 and 2 |
| The chance of one more accessory, by the same wealth | 0.1, 0.3, 0.5, 0.5 and 0.5 |

**Skin, eyes and hair.** A child has the colors of its father and its mother.

```
of the race(race) = for each of the three lists of the race (section 9.2):
                    one color by weight, the k-th color of the list weighs 1 / k
                    none where the race lists none

the couples of a household:
    0   the father and the mother of the head: the parents of the head and of its siblings
    1   the head and its husband or wife: the parents of the children of the head

a father or a mother who does not live in the household:
    of the race(race of the family), from the stream key(0x4e04, household slot, couple):
    three numbers for the father, then three for the mother

the head, a sibling and a child:
    skin = that of its father if its number for the skin < 0.5, otherwise that of its mother
    eyes and hair alike, each on its own number
the husband or wife of the head, a parent of the head and a servant:
    of the race(its race), on its three numbers
```

- So every color of a person whose father and mother live in the household is the color
  of one of the two, with even chance. The three colors are picked apart, so a child can
  have the skin of its mother and the eyes of its father.
- A father or a mother who does not live in the household is one person all the same: the
  colors are drawn once for the couple. So brothers and sisters share them, and the
  children of a head who is alone take after the head and after one other parent.
- A head with no parent in the household is the child of two such parents. That gives it
  the colors of its race as a plain draw would, and gives its brothers and sisters the
  same two parents.
- The husband or the wife of the head marries in, the parents of the head have no parents
  in the household, and a servant is of no family here: they have the colors of their race.
- What is passed on is the color of the hair before it greys. The child of a white-haired
  father has the black his hair was.

**Greying.** The natural hair color is `NaturalHairColor`, and `HairColor` is what a
picture shows at the age of the person.

```
greying age = even in [35, 55]
steps       = 0                                        if age < greying age
              1 + floor((age − greying age) / 12)      otherwise
hair color = the natural hair color, taken that many steps along its greying (section 9.2),
              to the end of the chain
```

Black hair that starts to turn at 40 is greying dark from 40, iron grey from 52 and white
from 64. A color that does not grey stays.

**The hairstyle and the outfit.**

```
weight(entry) = 4    if WornBy of the entry names vocations: it is then the dress or the mark
                     of the vocation of the person
                1    otherwise
hairstyle = one of the hairstyles the person can wear (section 9.3), by weight. None when there is none
outfit    = one of the outfits the person can wear, by weight. None when there is none
```

The entries are walked in the order of the list, and a draw falls on the first entry where
the running sum of the weights passes `u` times the total. A person with a vocation does
not always take the dress of the vocation: a smith wears the apron four times as often as
each of the other outfits he can wear.

**The colors of the outfit.** They come from the favourite colors of the race (section 2)
and from the colors of the faction of the household (section 4.9).

```
weight(c) = 4 / k    when c is the k-th favourite color of the race of the person, k from 1
          = 0.2      for every other color
livery    = the household is of a faction with a main color, and the number for the livery < 0.5

main   = the color the outfit decides                        where it decides one (section 9.4)
         the main color of the faction                       in livery
         one draw by weight(c) over all colors               otherwise
accent = the color the outfit decides                        where it decides one
         the secondary color of the faction                  in livery, unless it is the main color of the person
         one draw by weight(c) over the colors other than main
         with |lightness(c) − lightness(main)| ≥ 0.25         otherwise
```

- When no color stands out that much against the main color, the accent color is drawn
  from all colors other than the main one. The lightness is that of section 4.9.
- The livery holds for the family and the servants alike, each on a number of its own.
- A person has an accent color also where the description of its outfit does not use it.
- A person without an outfit has no colors. With no colors in the reference data the
  outfit of a person has none, and with one color it has a main color only.

**The fabric of the outfit.**

```
fabric = one of the fabrics of the outfit that are worn at the wealth of the household,
         each weighing the same
       = none      when the outfit lists no fabric, or the person has no outfit
```

- The wealth is that of the household, for the family and the servants alike, as for the
  outfit itself.

**The accessories.**

```
count = 0, 0, 0, 1, 2    for a Destitute, Poor, Common, Comfortable or Rich household
        one more         with the chance 0.1, 0.3, 0.5, 0.5, 0.5 by the same wealth
that many times:
    one of the accessories the person can wear (section 9.5), of a kind the person does not
    wear yet, by weight(entry). The person wears fewer when none is left
```

The looks hold the accessories in the order they were drawn.

**Measured** on the same 676 kingdoms as section 7, 252,203 persons, before the young had
entries of their own (section 9.3). The rows on the accessories and on the most worn
hairstyles and outfits are of that time and were not measured again: the topknot and the
pinned high knot are no longer on a child. On the three kingdoms of the tests, 5396
persons, the persons under 13 with an accessory fell from 501 of 1033 to 198, and no
person of 20 or over changed:

| Fact | Value |
|---|---|
| Persons without a hairstyle or without an outfit | None |
| Persons whose hair has greyed, of those with hair | 31.2 % |
| Children with their father and their mother in the household | 48,755. Every color of each is one of the two |
| Of them, like neither the father nor the mother in all three colors | 27.5 % |
| Persons with one of the two in the household | 40,053. 44.9 % have all three colors of that one |
| Outfits that decide their main color | 46.9 % of the persons |
| A main color that is left to the person and is a favourite color of its race | 65.7 % |
| Persons of a household of a faction, where the main color is left to the person, in the main color of the faction | 59.4 % |
| Accessories of a Destitute, Poor, Common, Comfortable and Rich person, mean | 0.10, 0.29, 0.49, 1.47 and 2.34 |
| Persons with no, one, two and three accessories | 42.7 %, 36.0 %, 17.2 % and 4.1 % |
| The most worn hairstyles | Topknot 12.9 %, Pinned high knot 11.3 %, Short crop 6.7 %, Single back braid 6.7 % |
| The most worn outfits | Crossed robe and sash 13.5 %, Field jacket and straw hat 7.7 %, Hide and won armour 5.5 %, Indigo wrapped cotton 5.4 % |

Every default hairstyle, outfit and accessory of that time is worn by somebody. The eleven
entries of the young were not counted there: on the three kingdoms of the tests nine of
them are worn, and the two others are of races that do not live there, the Gnomes and the
Swiftborn.

Open:

- **Children.** A child is drawn like an adult, and the ages of the default lists keep it
  from what an adult wears (section 9.3, "The young").
- **The ages of the races.** The ages of this section are human ages: a person greys and
  is dressed by its human age (section 7, "The two ages"). So every race greys as the
  human races do at the same point of its life, and an Elf shows its age as a human does.
- **Kin in another household.** The head of a branch of a house is a child or a sibling of
  the head of the first household (section 6). It does not take its colors from there: a
  household is drawn on its own.
- **A person of two races.** A family has one race. A child of a father and a mother of two
  races has no rule.
- **A color that neither the father nor the mother has.** A child never has one. Real
  children do: two dark-haired parents can have a fair child.
- **The cost of a color** (section 9.1): a beggar can be drawn crimson.
- **One livery for a household.** Each person wears the colors of the faction on its own
  number. Whether a household dresses alike, and its servants more than its family, is open.
- The fixed numbers are first values.

---

## 10. Stats

Stage: Peopled. The stats of a person are drawn with the person (section 7), after its
looks. The draw reads the Stub of the person, the Stub of its household and the type of
the faction of the household, and changes none of them. It was adopted on 2026-12-10, as
planned in [plans/person-stats.md](plans/person-stats.md).

The stats of a person say what it can do, how it tends to act and what it believes, with
its height and its weight. They are derived data and part of the Stub of the person, like
its looks: the person as it is at the start of play. No rule of the generation reads them
yet.

**The lists.** Four lists of the reference data, so the code knows no stat by name except
where a rule names one (`Ability.Might`). A new entry goes last in its list.

| List | Entries | What an entry is |
|---|---|---|
| `Ability` | 10 | What a person can do. 1 to 20, and the average grown person of a human race has 7. An ability is of a group: the body, the mind or the bearing (`AbilityGroup`) |
| `Facet` | 10 | How a person tends to act. 0 to 100 between a low end and a high end, with 50 in the middle |
| `Conviction` | 10 | What a person believes. −50 rejects it, 50 holds it fully, 0 is the middle |
| `LifeStage` | 9 | A span of ages, with a factor for each group of abilities and a description for a portrait |

| Ability | Covers | Group |
|---|---|---|
| Might | Strength and force | Body |
| Agility | Speed and coordination of the whole body | Body |
| Dexterity | Precise, controlled work of the hands and the fingers | Body |
| Endurance | Stamina, health and toughness | Body |
| Magic | The power to work magic, and how fast it comes back | Mind |
| Wits | Reasoning, memory and learning | Mind |
| Attunement | The bond with beasts, and the feel for land, weather and living things | Mind |
| Insight | Perception, reading people and intuition | Mind |
| Presence | Charm, authority and force of personality | Bearing |
| Beauty | Looks, build and posture | Bearing |

The abilities stand group by group in the list: the body, the mind, then the bearing.

| Facet | At 0 | At 100 |
|---|---|---|
| Boldness | Timid | Reckless |
| Greed | Generous | Grasping |
| Honesty | Deceitful | Candid |
| Compassion | Cruel | Kind |
| Sociability | Reclusive | Gregarious |
| Temper | Calm | Volatile |
| Discipline | Lazy | Diligent |
| Curiosity | Incurious | Inquisitive |
| Decency | Promiscuous | Chaste |
| Seriousness | Prankster | Stiff |

| Conviction | At 50 |
|---|---|
| Law | Rules must be obeyed |
| Tradition | The old ways are right |
| Family | Kin come first |
| Wealth | Money is the measure of worth |
| Faith | God is real and is watching |
| Knowledge | Learning is sacred |
| Power | Strength earns the right to rule |
| Freedom | No one should be ruled |
| Pleasures | Life is for enjoying |
| Nature | The wild and its creatures come first |

The life stages cover every age, youngest first. Their ages are human ages: the life
stage of a person is that of its human age (section 7, "The two ages"), and so is every
age of this section. The factor of
a stage says how much a person of that stage has of a grown ability of the group:

| Life stage | Ages | Body | Mind | Bearing |
|---|---|---|---|---|
| Infant | 0 to 1 | 0.15 | 0.15 | 0.5 |
| Toddler | 2 to 4 | 0.3 | 0.3 | 0.6 |
| Child | 5 to 12 | 0.55 | 0.6 | 0.7 |
| Teenager | 13 to 17 | 0.85 | 0.85 | 0.9 |
| Young | 18 to 29 | 1 | 0.95 | 1 |
| Adult | 30 to 44 | 1 | 1 | 1 |
| Middle-aged | 45 to 59 | 0.9 | 1.05 | 1 |
| Senior | 60 to 74 | 0.75 | 1.05 | 0.95 |
| Very old | 75 and up | 0.6 | 1 | 0.9 |

A life stage has a `Description`: what a picture shows of a person of the stage, its
build, its face and its bearing. It is one of the texts a portrait is drawn from, with the
text of the race for the picture (section 2) and those of the looks (section 9): a portrait
holds the description of the life stage of the person beside its age, and a full-body
picture does not. No rule reads it. A
description names no hair, since the looks hold the hair color at the age of the person
(section 9.7). The defaults are written in `model/static/LifeStage.cs` and describe the
human races:

| Life stage | Description |
|---|---|
| Infant | A baby in arms: a large head, round cheeks, short limbs and a toothless mouth. |
| Toddler | A small child on unsteady legs: a round belly, a head large for the body, chubby hands and a soft face. |
| Child | A child: slight and smooth-faced, with thin limbs and a head still a little large for the body. |
| Teenager | A youth not yet fully grown: lanky and long in the limbs, with a smooth face that is losing its roundness. |
| Young | A young adult in full strength: smooth, firm skin, a straight back and clear eyes. |
| Adult | A grown adult in the prime of life: a settled face with the first fine lines at the eyes, and a full frame. |
| Middle-aged | Past the prime of life: lines across the brow and beside the mouth, a heavier middle and skin that has begun to slacken. |
| Senior | Old: deep wrinkles, loose skin at the neck, spotted hands and a slight stoop. |
| Very old | Very old and frail: a bent back, sunken cheeks, skin thin as paper over the bones, and knotted hands. |

**The stats of a person.** `Stats` on the Stub of a person holds:

| Value | Meaning |
|---|---|
| `Grown(ability)` | The ability as the person has it fully grown: what it has, had or will have as an adult |
| `Of(ability)` | The ability at the age of the person |
| `Of(facet)` | The facet |
| `Of(conviction)` | The conviction |
| `LifeStage` | The life stage of the person at the start of play |
| `GrownHeightCm`, `HeightCm` | The height fully grown and at the age of the person, in cm |
| `GrownWeightKg`, `WeightKg` | The weight fully grown and at the age of the person, in kg |

**The Stub keeps the grown value.** An ability, the height and the weight are drawn as
the person has them fully grown, and what the person has at its age is calculated from
that whole number. So played data can let a person age without a new draw, as the looks
keep the natural hair color beside the greyed one (section 9.7). Every person has stats,
a newborn too.

**What moves a stat is said on the lists.**

- A race (section 2) has a height and a build, and leans the abilities, the facets and
  the convictions it names (Appendix A).
- The human races differ in body and in convictions only (decided 2026-12-10).
  [races-basis.md](races-basis.md) says of them that they differ in homeland, way of
  life, build and coloring "and in nothing else". A human race has a height, a build and
  leanings in its convictions from its way of life. It leans no ability and no facet: the
  list refuses a human race that does.
- The sex moves the height, and Might by one (decided 2026-12-10). No ability of the
  mind, no facet and no conviction reads the sex.
- A vocation (section 8) trains two abilities, a main and a secondary one: those of its
  sector, unless it names its own. It can lean the convictions it names.
- A type of faction (section 4.1) stands for a conviction, which every person of a
  household of a faction of the type holds more: Family for Family, Tradition for Race,
  Wealth for Vocation, Faith for Belief, Knowledge for Magic and Law for Place.

The two abilities of a vocation are those of its sector:

| Sector | Main ability | Secondary ability |
|---|---|---|
| Land and water | Endurance | Attunement |
| Processing | Endurance | Dexterity |
| Craft | Dexterity | Wits |
| Trade and transport | Presence | Wits |
| Service | Insight | Presence |
| Governance and war | Presence | Might |
| Faith and learning | Wits | Insight |
| Supernatural | Magic | Wits |
| Margins | Endurance | Agility |

35 of the 51 default vocations name abilities of their own or lean a conviction. The
leanings are judgement, read from the entry of the vocation in
[research/vocations.md](research/vocations.md):

| Vocation | Main and secondary ability | Convictions |
|---|---|---|
| Farmer |  | Tradition +10 |
| Gardener |  | Nature +10 |
| Hunter | Attunement, Dexterity | Nature +10, Freedom +5 |
| Forester |  | Nature +15 |
| Miner | Might, Endurance |  |
| Quarryman | Might, Endurance |  |
| Brewer |  | Pleasures +10 |
| Weaver | Dexterity, Endurance |  |
| Smith | Might, Dexterity |  |
| Mason | Might, Dexterity |  |
| Jeweller |  | Wealth +10 |
| Artificer | Wits, Dexterity | Knowledge +10 |
| Merchant |  | Wealth +15 |
| Shopkeeper |  | Wealth +10 |
| Carter | Endurance, Attunement |  |
| Sailor | Agility, Endurance | Freedom +10 |
| Innkeeper |  | Pleasures +10 |
| Healer |  | Knowledge +10 |
| Servant | Endurance, Insight | Freedom −10 |
| Entertainer | Presence, Dexterity | Pleasures +15, Freedom +10 |
| Courtesan | Beauty, Presence | Pleasures +15 |
| Noble |  | Power +15, Family +10, Tradition +10 |
| Official | Wits, Presence | Law +15 |
| Soldier | Might, Endurance | Power +10, Law +5 |
| Guard | Might, Endurance | Law +10 |
| Priest | Presence, Insight | Faith +15, Tradition +10 |
| Scribe | Wits, Dexterity | Knowledge +10, Law +5 |
| Scholar |  | Knowledge +15 |
| Mage |  | Knowledge +10, Power +10 |
| Alchemist |  | Knowledge +15 |
| Seer | Magic, Insight | Faith +10 |
| Labourer | Might, Endurance |  |
| Beggar | Insight, Presence |  |
| Thief | Dexterity, Agility | Law −15, Wealth +10 |
| Bandit | Might, Agility | Law −15, Freedom +10, Power +5 |

| Parameter | Default |
|---|---|
| Ability average | 7 |
| Ability spread | 2 |
| Facet spread | 15 |
| Conviction spread | 20 |
| Household conviction share | 0.5 |
| Main ability bonus, secondary ability bonus | 2 and 1 |
| Faction conviction | 15 |
| Male Might | 1 |
| Female height | 0.93 |
| Height spread, build spread | 0.04 and 0.1 |

The parameters are in `People` in the Parameter Set. The rule has fixed numbers too:

| Fixed number | Value |
|---|---|
| The share of its grown height a person has at an age | A straight line through 0.29 at birth, 0.49 at 2, 0.78 at 10 and 1 at 18 |
| The share of its grown build a newborn has | 0.7, rising evenly to 1 at 18 |
| A race leans an ability, a facet and a conviction by at most | 3, 20 and 20 |
| A vocation leans a conviction by at most | 15 |

The draws use five hash purposes, keyed as in section 6. Each kind of stat has a stream
of its own, so a new entry in one list moves the stats of that list only, and no name,
age, vocation or look of a person moves with the stats:

| Stream | Gives |
|---|---|
| `key(0x4e05, household slot, person slot)` | The abilities of a person: one bell number each, in the order of the list |
| `key(0x4e06, household slot, person slot)` | The facets of a person |
| `key(0x4e07, household slot, person slot)` | The convictions of a person: its own part |
| `key(0x4e08, household slot, person slot)` | The height, then the build |
| `key(0x4e09, household slot, 0)` | The convictions of a household: the part its family has in common |

The same rule gives the stats one more person of a family would have: a person the household
does not hold, such as the player of a playthrough ([plans/player-start.md](plans/player-start.md)).
Its streams are those of a person slot past the persons of the household, and its
convictions have the part of that household. No person of the world draws from those
slots, so it changes nothing that is generated (`StatsRules.StatsOfOneMore`).

```
bell = u1 + u2 + u3 − 1.5        three numbers of a stream: −1.5 to 1.5, the middle most
                                 often, with a standard deviation of 0.5
round = the nearest whole number, a half goes up

grown(a)   = round(ability average + race(a) + sex(a) + vocation(a) + wonder(a) + ability spread · 2 · bell), within 1 to 20
             sex(Might)  = male Might for a man, 0 otherwise and for every other ability
             wonder(a)   = what the wonder of the kingdom adds to the ability (+1 or −1), for a person of a settlement
                           in the county of the wonder; 0 otherwise (map-generation.md section 20.5)
             vocation(a) = the main ability bonus for the main ability of the vocation of the person,
                           the secondary ability bonus for its secondary ability, 0 otherwise and without a vocation
ability    = round(grown(a) · factor(life stage of the person, group of a)), within 1 to 20

facet      = round(50 + race(f) + facet spread · 2 · bell), within 0 to 100

conviction = round(race(c) + vocation(c) + faction(c) + conviction spread · 2 · part), within −50 to 50
             part       = √share · bell of the household + √(1 − share) · bell of the person    a person of the family
                          bell of the person                                                     a servant
             faction(c) = the faction conviction, when c is the conviction of the type of the faction
                          of the household; 0 otherwise

grown height = round(height of the race · (female height for a woman) · (1 + height spread · 2 · bell))
grown weight = round(build of the race · (1 + build spread · 2 · bell) · (grown height in m)²)
height       = round(grown height · growth(age))
weight       = round(grown weight · (0.7 + 0.3 · min(1, age / 18)) · (height / grown height)²)
```

- With the defaults the draw moves a grown ability by 6 at the most. A grown person of a
  human race without a vocation has 1 to 13 and 7 most often, and a man 2 to 14 in Might.
  A race, a vocation and the sex add 6 at the most, so 20 is rare.
- Two persons of a family have half of the draw of a conviction in common. A servant has
  a draw of its own: it is of the household and not of the family.
- A child has no vocation, so nothing of a vocation is in its stats. A servant of a
  household of a faction has the conviction of the faction like the family.
- The height of the race is that of a grown man, and its build the weight in kg per
  square metre of the height.

**Measured** on the 196 kingdoms of section 7, 361,482 persons, of whom 272,250 are 18 or
older:

| Fact | Value |
|---|---|
| The grown abilities of the persons of a human race without a vocation | Mean 6.98 to 7.01 for every ability; Might 7.99 for a man. The standard deviation is 2.0 |
| The abilities of the persons of 18 and older, at their age | Might 7.5, Agility 6.6, Dexterity 6.8, Endurance 7.7, Magic 7.1, Wits 7.2, Attunement 7.3, Insight 7.5, Presence 7.2, Beauty 7.0 |
| Grown abilities that stand at 1 or at 20 | 0.05 % |
| Abilities of the persons of 18 and older at 1 or at 20 | 0.06 %, none at 20. The highest are a Might and an Insight of 18 |
| Abilities of all persons at 1, at their age | 3.6 %: the infants and the toddlers |
| The facets | Mean 49.3 to 51.1, standard deviation 15.0 to 15.6. At 0 or 100: under 0.05 % |
| The convictions | Mean −0.9 (Freedom) to 9.8 (Family), standard deviation 20.2 to 21.3. At −50 or 50: 1.3 to 3.2 % |
| How alike two persons of a family are in a conviction | A correlation of 0.51 to 0.57 |
| Two persons of one settlement and two households; a servant and the head | 0.00 to 0.01; −0.01 to 0.04 |
| The conviction of the type, in the households of a faction and in the others | Family 29 and 10, Tradition 26 and 9, Wealth 19 and 2, Faith 26 and 4, Knowledge 19 and 6, Law 25 and 3 |
| A farmer, a smith, a priest of 18 or older | Endurance 8.5 and Attunement 8.1; Might 9.0 and Dexterity 7.4; Presence 8.9 and Insight 8.1. Their other abilities: 6.9 |
| A grown Midlander, man and woman | 173 cm and 70 kg, 161 cm and 61 kg |
| A grown Orc, Dwarf, Halfling and Gnome, the men | 198 cm and 110 kg, 130 cm and 64 kg, 100 cm and 27 kg, 92 cm and 18 kg |
| The time of the stats | Under 1 % of the time the 196 kingdoms take to the Peopled stage: 0.4 to 0.5 s of 48 to 56 s in two runs |
| The size of the stats | 112 bytes a person: 0.19 MB for the median kingdom of 1,723 persons |

| Life stage | Share of the persons | Might, Wits and Presence, mean | Height and weight of the human races, mean |
|---|---|---|---|
| Infant | 4.3 % | 1.2, 1.1, 3.8 | 55 cm, 5 kg |
| Toddler | 4.9 % | 2.3, 2.1, 4.2 | 87 cm, 13 kg |
| Child | 9.5 % | 4.2, 4.2, 5.0 | 119 cm, 27 kg |
| Teenager | 5.9 % | 6.8, 6.1, 6.4 | 153 cm, 50 kg |
| Young | 20.5 % | 8.1, 7.1, 7.2 | 167 cm, 63 kg |
| Adult | 24.0 % | 8.0, 7.1, 7.2 | 167 cm, 63 kg |
| Middle-aged | 20.1 % | 7.2, 7.3, 7.3 | 167 cm, 63 kg |
| Senior | 8.5 % | 6.3, 7.3, 7.2 | 168 cm, 63 kg |
| Very old | 2.3 % | 4.8, 7.2, 6.5 | 166 cm, 62 kg |

Agility and Dexterity of the grown persons lie under 7 in the mean, because four in ten of
them are 45 or older. A race shows where it leans: the Orcs have a Might of 10.3 at 18
and older, the Widegaze an Insight of 10.5 and the Gnomes a Dexterity of 9.6.

Open:

- **The life stages of the races.** A person passes the life stages by its human age
  (section 7, "The two ages"), so an Orc is young at twelve. The stages themselves and
  their descriptions are those of the human races: a very old Elf is described as a very
  old human is, where its race shows no age after thirty.
- **The skills** are section 12. They are not production: how good a person is at its
  vocation is still open, and waits for the role of a person in its vocation (section 8).
- **Magic and the Supernatural field.** Magic is drawn like any ability. Section 8 has
  decided that the mages follow the field.
- **Kin alike in body.** A child takes its colors from its father and its mother
  (section 9.7), and not its abilities or its height.
- **The height, the weight and the wealth.** The height and the weight move no ability,
  and the wealth of a household moves neither.
- **A small child.** An infant has a Law conviction and a Decency facet. Nothing says from
  which age they count.
- **The role of the faction.** A household of an opposition holds the conviction of the
  type of its faction as one of a ruling faction does.
- **The Twofold** are male to about thirty and female after. Their Might and their height
  follow the sex of the Stub.
- **The first reader.** No rule reads a stat. The vocations of a place (section 8) are to
  be the first: the strong become smiths.
- The numbers are first values, and the leanings of the races and the vocations are
  judgement.

---

## 11. Beliefs

Stage: none for the beliefs themselves. Planned for the beliefs of a kingdom, the belief of
a faction and the holy places, Housed for the belief of a household and the temples and
shrines, Peopled for the belief of a person. It was adopted on 2026-12-12, as planned in
[plans/belief-system.md](plans/belief-system.md), which holds what was weighed.

There is one God, and God has many aspects. A **belief** holds one aspect above all the
others and sees it as the only one that matters. It is more an ideology than a religion.
A belief began in one kingdom and is found in the kingdoms around it, a few kingdoms out:
it does not span the world, and it need not be the largest belief anywhere. A belief is
not a faction: a faction lives in one kingdom, and a belief crosses the borders. A faction
of the type Belief holds a belief, and so can a household and a person. A person holds one
belief at most.

A belief is made as a Field is: it is a pure function of the foundation, it belongs to no
kingdom and it has no stage. So a kingdom finds the beliefs that reach it without any
other kingdom being generated, and no result depends on the order of the kingdoms.

**Words.** A text of a belief uses belief, faith, temple, shrine and altar. It does not
use church or religion, a word that belongs to one faith of the real world, or the name of
a real god or faith, living or dead (`BeliefNameGenerator.Barred`). God has no name: a
belief calls God by an epithet of its aspect.

| Parameter | Default |
|---|---|
| Belief square | 6 kingdoms a side |
| Beliefs a square draws | 2 to 4 |
| Reach | 2 to 5 kingdoms |
| Lowest strength | 0.5 |
| Aspect spacing | 3 squares |
| Share jitter | 0.4 |
| Unbound weight | 0.5 |
| Far presence | 0.1 |
| Seat factor | 2 |
| Family keeps the belief | 0.85 |
| Temple share | 0.25 |
| Households for a shrine | 3 |

The parameters are `Planning.Beliefs` in the Parameter Set. The code is
`WorldGenerator/Beliefs` (`BeliefRules`) and `BeliefNameGenerator` in
`WorldGenerator/Names`. The draws use the hash purposes 0x4f01 and 0x4f03 to 0x4f08.

### 11.1 The lists

Five lists of the reference data: `Aspect`, `AspectGroup`, `BeliefBent`, `BeliefRelation`
and `HolyPlaceKind`, with `TempleKind` for section 11.6.

**The aspects.** 40 aspects in eight groups. They are the 72 focuses of the user's notes,
merged: a focus that is no aspect of its own is another wording of one, and the name of a
belief can use it.

| Aspect | Other wordings | Opposite | Holy place | Begins more often where |
|---|---|---|---|---|
| **Virtue**: how a person is to be | | | | |
| Justice | Judgement, Fairness | Mercy | temple | |
| Honor | Courage, Valor, the Kept Word | | temple | |
| Wisdom | Patience, Prudence | | temple | |
| Love | the Heart, Affection | Duty | temple | |
| Mercy | Compassion, Forgiveness | Justice | shrine | poor |
| Humility | Selflessness, Modesty | Wealth | shrine | poor |
| Sacrifice | the Offering, the Gift | | temple | |
| **Bond**: what ties people to each other | | | | |
| Duty | Obedience, Service | Love | temple | rich |
| Loyalty | Faithfulness, the Oath | | temple | |
| Family | Kinship, the Hearth, the Forebears | | temple | |
| Community | Society, Fellowship, the Commons | | temple | poor |
| Civilization | the City, the Wall, Craft | Wilderness | temple | rich |
| Order | Rank, the Pattern | Change | temple | rich |
| **Devotion**: how God is to be met | | | | |
| Devotion | Piety, Worship, Prayer | | shrine | |
| Contemplation | Meditation, Stillness, Silence | | cave | rough |
| Asceticism | Fasting, the Empty Bowl, Want | Pleasure | cave | poor, dry |
| Mysticism | the Hidden, Vision, the Veil | Knowledge | cave | arcane |
| **Worldly**: the goods of this life | | | | |
| Knowledge | Learning, Truth | Mysticism | temple | rich |
| Magic | the Art, the Weave | | temple | arcane only |
| Pleasure | Sensuality, Joy, the Feast | Asceticism | temple | rich |
| Wealth | Plenty, Fortune, Trade | Humility | temple | rich |
| Fertility | Procreation, the Harvest, Birth | | temple | wet |
| **Course**: how all things begin, run and end | | | | |
| Time | the Seasons, the Hours, Memory | | temple | |
| Life | Breath, Growth, Health | Death | spring | wet |
| Death | the End, Rest, the Last Door | Life | cave | cold, rough |
| Change | Transformation, Chance, the Road | Order | shrine | |
| Creation | the Making, the Beginning | | temple | |
| **Living world**: what grows, hunts and burns | | | | |
| Nature | the Green, the Forests, the Grove, Plants | | grove | wet |
| Wilderness | the Wild, the Hunt, Animals, the Beasts | Civilization | grove | poor, rough |
| The Elements | Fire, the Volcanoes, the Four | | peak | rough, hot |
| **Heavens**: what stands over the world | | | | |
| The Sun | the Day, the Dawn, Light | The Moon | peak | dry, hot |
| The Moon | the Night, Dreams | The Sun | peak | sea |
| The Stars | the Planets, Space, the Far Fires | | peak | dry, rough |
| The Divine | the Whole, the Universe, the One | | temple | |
| **Land**: the land, the water and the weather | | | | |
| The Ocean | the Sea, the Tide, the Deep | The Wastes | shrine | sea only |
| The Earth | the Mountains, the Caves, the Stone | The Winds | cave | rough only |
| The Waters | the Rivers, the Rain, the Swamps, the Springs | | spring | wet only |
| The Wastes | the Deserts, the Plains, the Empty Land | The Ocean | shrine | dry only |
| The Winds | the Sky, the Storm, Weather | The Earth | peak | sea, dry |
| The Cold | the Ice, the Snow, the Tundra, Winter | | peak | cold only |

An aspect also holds three **epithets** (what a belief of it calls God: "Even
Scale"), a **symbol** that no other aspect has ("Scale"), a word for its **faithful**
("Weighers"), a **byname** its rivals use ("the Scale-counters"), a **conviction** where it has
one (Mercy, Humility and Life have none), a description and a lore. The conviction is the one a belief of the aspect stands for, and
no rule reads it yet. The Divine is the belief that will not choose an aspect. The
wordings and the epithets are drawn by their place in their list, so a new one goes last.

**The bent** says what a belief is about:

| Bent | What the belief is about |
|---|---|
| Mystery | What God is: temples, rites and seers |
| Practice | How a person is to live: rules, vows and teachers |
| Doctrine | How people are to be ordered: halls and schools. God is a word for the idea, or is not spoken of |

The group of the aspect gives the weights of the three, Mystery, Practice and Doctrine:
Virtue 1, 3, 2 · Bond 0.5, 2, 3.5 · Devotion 2, 4, 0 · Worldly 2, 2, 2 · Course 4, 1.5,
0.5 · Living world 3, 2.5, 0.5 · Heavens 5, 1, 0 · Land 4, 2, 0.

**The relation** of two beliefs is a function of the two and is not stored
(`Belief.RelationTo`). No relation excludes the other belief.

| Relation | When |
|---|---|
| Opposed | Their aspects are opposites |
| Rival | Their aspects are of one group, or both are a Doctrine |
| Indifferent | Otherwise |

### 11.2 The beliefs of a square

The kingdoms are cut into squares of `n` by `n` kingdoms (6): kingdom (i, j) lies in the
square (⌊i / n⌋, ⌊j / n⌋). The identity of a belief is its square and its slot in it
(`BeliefId`).

```
rng   = sfc32(hash4(seed, 0x4f01, I, J))                       # (I, J) the square
count = between(2, 4, rng())
for each of the count draws:
    origin   = the kingdom (I·n + ⌊rng()·n⌋, J·n + ⌊rng()·n⌋)
    reach    = 2 + rng() · 3
    strength = 0.5 + rng() · 0.5
    uAspect, uBent, uRace, uSex, uColor = rng(), five numbers, taken by every draw
    fitting  = the aspects that are allowed in the square, are not taken by an earlier draw
               and have a weight of 0.5 or more in the land of the origin
    none fits:  the draw makes no belief
    aspect   = one of the fitting by weight, with uAspect
    bent     = by the weights of the group of the aspect, with uBent
    race     = the founding race, by weight, with uRace
    sex      = male below 0.5 of uSex, the sex of the founder
    color    = the color ⌊uColor · the number of colors⌋ of the list of section 9.1
```

- The beliefs of a square take their slots in the order they are made, so the slots have
  no gaps.
- **Allowed.** The aspects are put in order by `hash4(seed, 0x4f08, aspect index, 0)`,
  then by index, and dealt out one by one to the `m²` squares of a block of `m` by `m`
  squares (the aspect spacing, 3): the aspect of rank `r` is allowed in the squares with
  `(I mod m) + m · (J mod m) = r mod m²`. So a square has 4 or 5 aspects to draw from, and
  the origins of two beliefs of one aspect are 13 kingdoms apart or more: their reaches
  never meet.
- **The land of the origin** is read from its Sited kingdom and the Fields at its site,
  each as an index from 0 to 1:

  | Index | Value |
  |---|---|
  | sea | the ocean seeds of the kingdom / 2, at most 1 |
  | rough | (the county cells with the land type Hills + 1.5 · those with Mountains) / its county cells / 0.45, at most 1 |
  | cold | (8 − t) / 12, clamped, with t the Initial Temperature |
  | hot | (t − 18) / 8, clamped |
  | dry | (700 − p) / 500, clamped, with p the Precipitation |
  | wet | (p − 1200) / 1800, clamped |
  | arcane | (the Supernatural field − 60) / 30, clamped |
  | rich | the Prosperity field, 0 to 1; poor is 1 − rich |

  The weight of an aspect is its base plus each of its factors times the index
  (`Aspect.Land`). An aspect of no land has a base of 1. An aspect marked "only" in the
  table has a base below 0.5, so it begins only where its land is: The Ocean in a kingdom
  with an ocean seed, The Cold below about 7 °C.
- **The founding race** has the weight (its leaning to the type Belief, at least 0, +
  0.25) · (its frequency in the biome of the origin + 0.02). The biome is the one the two
  climate fields give at the site of the origin, for lowland at its typical height.

### 11.3 The beliefs of a kingdom

A kingdom reads the beliefs of its own square and the eight around it: the largest reach
is not more than a square.

```
d            = the distance from the site of the kingdom to the site of the origin, in kingdoms
u            = toUnit(hash4(hash4(seed, 0x4f04, I, J) + slot, 0x4f04, i, j))
presence(b)  = strength(b) · (1 − (d / reach(b))²) · (1 − jitter + 2 · jitter · u),   for d < reach(b)
share(b)     = presence(b) / (the sum of the presences + the unbound weight)
unbound      = the unbound weight / the same sum
```

- **Unbound** is the share of the kingdom that holds no belief.
- A kingdom no belief reaches takes the belief whose origin is nearest among those of its
  square and the eight around it, at a presence of its strength · the far presence (0.1).
  So every kingdom holds a belief where those squares draw one.
- The beliefs of a kingdom are listed by share, the largest first, then by square and
  slot. `Kingdom.Beliefs` and `Kingdom.Unbound` hold them from the Planned stage on, and
  `World.BeliefsIn` gives them for any kingdom without a stage.

### 11.4 The holy place

The holy place of a belief stands in its kingdom of origin. It is told, not shaped: it is
laid onto what the Planned kingdom has, and it renames nothing.

1. At the wonder of the kingdom, where it holds one.
2. Else in the city or the town that is the seat of a faction that holds the belief.
3. Else in the city or the town on show with the highest Supernatural field at its spot.

A kingdom with none of these places none. `Kingdom.HolyPlaces` holds them. The kind of a
holy place is that of its aspect, and its name is coined with the belief (section 11.7),
so it is known before its kingdom is Planned: "the Cave of Morr Dun". An authored text
can add the real names of the Planned kingdom around it.

### 11.5 The factions

Every faction of the type Belief holds one of the beliefs of its kingdom (`Faction.Belief`).
A faction of another type holds none. The draws take one number each, in the order of the
slots, from `sfc32(hash4(seed, 0x4f05, i, j))`.

- **A ruling faction** is drawn by share squared.
- **An opposition** under a ruler of the type Belief is drawn by share from the beliefs
  Opposed to the ruler's, else from its Rivals, else from the others, and in a kingdom of
  one belief it holds the ruler's.
- **Any other** is drawn by share from the beliefs no faction of the kingdom holds yet,
  else from all.

### 11.6 Households, persons, temples and shrines

One draw of a belief, or of none:

```
weight(none) = unbound
weight(b)    = share(b) · (the seat factor, in a settlement where a faction that holds b has its seat)
```

**A household** (`Household.Belief`). A household of a faction that holds a belief holds
it. Any other draws, with `u = toUnit(key(0x4f06, household slot, 0))` and the key of
section 6.

**A person** (`Person.Belief`). Three numbers from `sfc32(key(0x4f07, household slot,
person slot))`: keeps, own and again.

- The head, and any other person of the family below the working age (in its human age),
  hold the belief of the household.
- Another person of the family holds it when keeps is below 0.85, and draws with own
  otherwise.
- A servant draws with own.
- A Priest or a Seer that would hold none draws with again, without "none". So the head
  of a household that holds none can hold a belief.

Which belief a person holds and how much it believes are two facts: the conviction Faith
(section 10) says how much, and nothing ties the two yet.

**Temples and shrines** (`Settlement.Temples`). They stand in the cities and the towns,
and a village has none. In a city or a town a belief has:

- a **temple** where its holy place stands in the city or the town (a holy place at the
  wonder gives none), where a faction that holds it has its seat,
  or where it holds 3 households or more and a quarter of the households of the place;
- a **shrine** where it holds 3 households or more;
- nothing otherwise.

A temple is named for the epithet of its belief, "the Temple of the Even Scale", and the
holy place has its own name. The list is in the order of the households, the most first.

### 11.7 Names

A belief is named once, in the tongue of its founding race, and has that name in every
kingdom it reaches. The names come from
`sfc32(hash4(hash4(seed, 0x4f03, I, J), 0x4f03, slot, 0))`, in this order:

1. **The founder**: a given name from the name generator (section 7), in the name style of
   the founding race and of the drawn sex. A name of more than 10 letters, or a barred
   one, is drawn again, 10 times at most.
2. **The holy place**: a name from the settlement-name generator (section 5.3) with the
   lexicon of the founding race, 20 draws at most. The site classes are those of the kind:
   Hill and Delve for a cave, Hill for a peak, Wood for a grove, Mere, Ford and Meeting
   for a spring, and Hill, Wood, Field, Mere, Ford and Waste for a temple or a shrine. So
   it is the name of a place of the land and never of a town. A name that is the word of
   a kind of holy place ("Cave") is drawn again too.
3. **The wording**, **the epithet**, **the body** and **the word for the faithful**, each
   as likely as the others in its list.
4. **The pattern**, by the weights of the bent.
5. A coined word, where the pattern asks for one.

The body says what kind of thing the belief is, and shows its bent:

| Bent | Body words |
|---|---|
| Mystery | Mystery, Faith, Vigil, Presence, Revelation, Calling |
| Practice | Way, Path, Rule, Rite, Vow, Observance, Discipline |
| Doctrine | Doctrine, Teaching, Measure, Reckoning, Accord, Cause, Charter |

The words for the faithful of any belief: Keepers, Children, Witnesses, Servants,
Watchers, Heirs.

| Pattern | Mystery | Practice | Doctrine | Example | Short name | The faithful |
|---|---|---|---|---|---|---|
| the *body* of *wording* | 4 | 3 | 3 | the Mystery of Death | the symbol | of the aspect |
| the *body* of the *epithet* | 4 | 2 | 1 | the Faith of the Knower | the symbol | of the aspect |
| the *symbol* | 2 | 1 | 1 | the Empty Bowl | the symbol | of the aspect |
| *founder*'s *body* | 0.5 | 4 | 3 | Sergiu's Reckoning | the founder's | the founder as an adjective |
| the *founder as an adjective* *body* | 0.5 | 2 | 3 | the Edwarine Rule | the founder's | the founder as an adjective |
| the *body* of *holy place* | 1.5 | 2 | 2 | the Rule of Ghatalt | the holy place | of the aspect |
| the *faithful word* of the *epithet* | 2 | 1 | 0.5 | the Watchers of the Deep | the symbol | the faithful word |
| a coined word | 1 | 1 | 0.5 | Torak | the word | of the aspect |

- **A coined word** is a first part from the syllables of the first tongue of the founding
  race that has syllables (section 5.3). A race without such a tongue never draws the
  pattern, and a word outside 4 to 24 letters falls back to the first pattern.
- **The founder as an adjective**: a name on -an or -en as it stands, on -a with -n, on
  -e, -i or -y with -ine in their place, on -o or -u with -an, on a hard consonant with
  -ite, else with -ine. "Noran", "Edwarine", "Alebite".
- A name of more than 36 characters falls back to the first pattern, and then to the
  symbol.
- **The head** of a belief is "the Voice of the *epithet*" for a Mystery, "the Warden of
  the *body*" for a Practice and "the Chair of the *body*" for a Doctrine.
- **The byname** is that of the aspect, and "the Godless" for a Doctrine.
- Two beliefs can have the same name, as two kingdoms can.
- The lists are data: adding, removing or reordering a word changes the names of the
  beliefs of every world.

### 11.8 Measured

The beliefs of the 30 × 30 kingdoms around (0, 0) and of 10 × 10 squares, for each of the
seeds `cellgen`, `gameworld`, `atlas` and `north`, with the default Parameter Set
(2026-12-12). The ranges are over the four seeds.

- A square makes 2.8 to 3.1 beliefs: one for every 12 kingdoms.
- A kingdom holds 3.0 to 3.5 beliefs in the mean, and 1 to 9. It holds one only in 9 to
  15 % of the kingdoms. No belief reaches 1 to 5 % of the kingdoms, which take the nearest.
- The largest share of a kingdom is 0.33 to 0.37 in the mean, and more than a half in 7 to
  11 % of the kingdoms. The unbound share is 0.33 to 0.37 in the mean.
- Two Opposed beliefs meet in 8 to 11 % of the kingdoms, and two Rivals in 31 to 46 %.
- Mystery 41 to 44 % of the beliefs, Practice 33 to 39 %, Doctrine 18 to 23 %.
- All 34 beliefs of The Ocean began in a kingdom with an ocean seed. Magic began 4 times
  among about 1,200 beliefs: it needs a high Supernatural field at one point.
- The Dwarves found the most beliefs (35 to 39 of about 300), then the Midlanders, the
  Rainkeepers and the Sunlanders. 25 to 27 of the 28 races found one.
- Of 282 to 313 names 272 to 299 are different. The longest has 36 characters and the
  mean is 21.

Five Peopled kingdoms of the default seed, (0, 0), (1, 0), (−2, 3), (−1, 0) and (0, 1):

- 49 to 81 % of the households hold a belief, and 51 to 81 % of the persons. 8 to 10 %
  of the persons hold another belief than their household, or none where it holds one.
- Their 66 cities and towns have 67 temples and 84 shrines. 4 have neither.
- None of the five is the origin of a belief, so none has a holy place.

Open:

- **The readers.** The coat of arms reads the belief of a ruling faction of the type
  Belief (section 4.11). Nothing else reads the belief of a faction, a household or a
  person. The
  conviction of the aspect on a person, a ground Faith for an opposition, the fit of the
  type Belief, a temple state in the name of a kingdom and a holy place in the name of a
  settlement each change every world, and are steps of their own
  ([plans/belief-system.md](plans/belief-system.md)).
- **The founders** come from the name models, of which there are three: most founders
  have a British given name.
- **The Dwarves found the most beliefs.** The weight reads the leaning of a race and its
  frequency in one biome, and not how many of the race there are.
- **The land of an origin** is read at one point. The Supernatural field is fine grained,
  so Magic and Mysticism follow it weakly.
- **A wonder that is a holy place** has no tie to the aspect: a great falls can be holy to
  The Wastes.
- **History.** A belief has a founder and no age. What it split from waits for a calendar.
- The numbers are first values.

---

## 12. Skills

Stage: Peopled, after the stats (section 10). The lists are in the reference data. Built on
2026-12-14 from [plans/skills.md](plans/skills.md), which keeps what was weighed and the
points that were built as it recommended without a ruling.

A **skill** is something a person has learned to do that play asks for: ride, climb, pick a
lock, haggle. It serves travel, interaction and the actions of a quest. It is not
production: the vocation is the craft, and no vocation of the economy depends on a skill.
It is not an ability either: Dexterity is the hand, and Pick locks and Forgery both use it,
but a person who has learned one has not learned the other. A skill names the ability a
check adds to its rank.

A **rank** runs from 0 to 10. An **open** skill can be tried by anybody at rank 0. A
**locked** skill cannot be tried at all until something **unlocks** it. A vocation and a
race each list skills with a **boost**, the ranks they give. Listing a locked skill
unlocks it, and a boost of 0 only unlocks. A vocation boosts 0 to 4, a race −2 to 3 and a
human race at most 2: its way of life teaches, its body does not. A negative boost never
unlocks, and no list puts one on a locked skill (`Vocation` and `Race` refuse both).

The **grade** of a person is how far it is in its vocation: apprentice, journeyman or
master by the years since the working age, and for a master by chance. It is the first cut of the role of a person in
its vocation (section 8), and scales the boosts of the vocation.

No rule of the generator reads a skill. The demos show them, and the start demo lets the
player buy ranks.

### 12.1 The lists

**Skill groups** (`SkillGroup`), the kind of play a skill serves:

| Group | Covers | What play reads it in |
|---|---|---|
| Travel | Moving across the map: mounts, carts, boats, ships, the land of each biome | A journey: speed, cost, the dangers of a route |
| Wilderness | Living off the land and dealing with beasts | A journey off the roads, a hunt |
| Body | What a trained body can do: lift, climb, swim, tumble | Quest actions, travel |
| Combat | Fighting, by kind of weapon | Combat, when it is designed |
| Stealth | Not being seen, and seeing those who try | Quest actions |
| Interaction | Dealing with people | Dialogue, trade, a faction |
| Knowledge | What a person knows and can read | Dialogue, quest clues |
| Care | Keeping bodies and gear going | Travel, after a fight |
| Supernatural | Magic and the holy | Quest actions, when magic is designed |

**Skills** (`Skill`), in the order of the list. Locked: the skill cannot be tried until unlocked. The ability is the one a check adds.

**Travel**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 1 | Riding | Agility | | Ride a horse, a mule, a camel or a reindeer: speed on the road, long days in the saddle, staying on in a fall or a fight |
| 2 | Driving | Attunement | | Drive a cart, a wagon, a sled or a team of oxen or dogs, and keep it out of the ditch |
| 3 | Caravaneering | Wits | | Run a train of pack animals or carts: water, fodder, loads, camps and the order of march |
| 4 | Boating | Agility | | Row, pole and paddle a small boat on rivers, lakes and the shore |
| 5 | Seamanship | Agility | yes | Work a sailing ship: rigging, sails, helm and knots, in calm and in storm |
| 6 | Navigation | Wits | yes | Find the way at sea or in trackless land by the stars, the sun, charts and instruments |
| 7 | Pathfinding | Attunement | | Find a way through open land without a road: the pass, the ford, the safe spring, and not getting lost |
| 8 | Mountaineering | Endurance | | Cross mountains and climb peaks: ropes, ice, crevasses, avalanche sense and thin air |
| 9 | Ice craft | Endurance | | Travel on snow, glaciers and sea ice: skis, snowshoes, thin ice and the cold |
| 10 | Desert craft | Endurance | | Travel desert and dry scrub: water, heat, dunes, salt flats and sandstorms |
| 11 | Forest craft | Attunement | | Move through deep forest and rain forest: trails, undergrowth, keeping a heading under the canopy |
| 12 | Marsh craft | Attunement | | Cross marsh, swamp and mangrove: firm ground, channels, leeches and fevers |
| 13 | Weather lore | Attunement | | Read the sky: the storm, the snow, the flood, and the right day to set out |
| 14 | Running | Endurance | | Run far and fast: carry a message, outrun a pursuer, keep a forced march with a load |

**Wilderness**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 15 | Survival | Endurance | | Live off the land: food, water, shelter and fire for days away from any settlement |
| 16 | Tracking | Insight | | Read tracks and signs, and follow a beast or a person for days |
| 17 | Trapping | Wits | | Set snares, pits and deadfalls for game, or for people |
| 18 | Fishing | Attunement | | Catch fish with line, net, trap or spear |
| 19 | Herbalism | Wits | | Find and know plants: food, remedies, poisons, dyes |
| 20 | Animal handling | Attunement | | Calm, lead and care for beasts: mounts, pack animals, dogs, herds |
| 21 | Animal training | Attunement | yes | Train a beast to a task: a hawk to hunt, a horse to war, a dog to guard |

**Body**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 22 | Athletics | Might | | Lift, push, carry, throw a heavy thing, break down a door, jump a gap |
| 23 | Climbing | Might | | Climb walls, cliffs, trees, ropes and rigging |
| 24 | Swimming | Endurance | | Swim, keep afloat in armour or a current, cross a river |
| 25 | Diving | Endurance | | Dive deep, hold the breath long, work and see under water |
| 26 | Acrobatics | Agility | | Tumble, balance on a ledge or a rope, fall without harm, squeeze through a gap |
| 27 | Escape artist | Agility | | Slip bonds and manacles, wriggle through bars and out of a grip |

**Combat**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 28 | Blades | Agility | | Swords, sabres, long knives and daggers |
| 29 | Axes and maces | Might | | Axes, maces, hammers, clubs and flails |
| 30 | Spears and polearms | Might | | Spears, pikes, halberds and staves |
| 31 | Bows | Dexterity | | Short bows, long bows, horse bows |
| 32 | Crossbows | Dexterity | | Crossbows of every size, and their loading |
| 33 | Throwing | Dexterity | | Knives, javelins, slings, bolas and stones |
| 34 | Brawling | Might | | Fists, wrestling and the dirty tricks of a tavern fight |
| 35 | Shields | Endurance | | Block, cover another, hold a shield wall |
| 36 | Evasion | Agility | | Dodge a blow, an arrow or a falling stone |
| 37 | Mounted fighting | Agility | yes | Fight from the saddle: the lance, the charge, the bow on horseback |
| 38 | Tactics | Wits | | Lead a small band in a fight: choose the ground, the moment and who goes where |

**Stealth**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 39 | Sneaking | Agility | | Move without being heard or seen |
| 40 | Hiding | Agility | | Stay unseen while still: in the shadows, behind cover, in a crowd |
| 41 | Shadowing | Insight | | Follow a person through a town without being noticed |
| 42 | Watchfulness | Insight | | Keep watch: notice the one who sneaks, the hand in a pocket, the ambush ahead |
| 43 | Searching | Insight | | Find what is hidden in a place: a door, a compartment, a trap, a clue |
| 44 | Sleight of hand | Dexterity | | Palm, swap and conjure small things, cheat at dice and cards |
| 45 | Pick pockets | Dexterity | yes | Take a purse or a key from a person who does not notice, or plant one |
| 46 | Pick locks | Dexterity | yes | Open a lock without its key |
| 47 | Disarm traps | Dexterity | yes | Make a found trap safe, or set it off from a distance |
| 48 | Disguise | Wits | | Look like somebody else: another rank, trade, people or sex |
| 49 | Forgery | Dexterity | yes | Copy a hand, a seal or a document so that it passes |
| 50 | Poisons | Wits | yes | Make, use, taste out and treat poisons |
| 51 | Smuggling | Wits | | Hide goods and carry them past a toll, a gate or a search |
| 52 | Streetwise | Insight | | Know the underside of a town: the fence, the black market, who to ask and who not to |
| 53 | Ambush | Wits | | Lay an ambush and strike first from hiding |
| 54 | Lip reading | Insight | yes | Read what is said from the lips, across a hall or a square |

**Interaction**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 55 | Persuasion | Presence | | Win somebody over with reasons and good will |
| 56 | Deception | Presence | | Lie, bluff and mislead, and keep a story straight |
| 57 | Intimidation | Presence | | Make somebody afraid enough to do what is asked |
| 58 | Reading people | Insight | | Tell a lie, a mood or an intent from a face, a voice or a smell |
| 59 | Haggling | Wits | | Bargain over a price, a wage or a ransom |
| 60 | Bribery | Insight | | Know whom to bribe, how much and how to offer it without offence |
| 61 | Etiquette | Presence | | Behave right at a court, a temple or a foreign hearth: titles, gifts, precedence |
| 62 | Leadership | Presence | | Lead, rally and hold a band together, in a fight and on a long road |
| 63 | Oratory | Presence | | Move a crowd or an assembly with a speech |
| 64 | Diplomacy | Wits | | Settle a quarrel, broker a deal between two sides, keep a truce |
| 65 | Seduction | Beauty | | Charm somebody who is drawn to the person |
| 66 | Carousing | Endurance | | Drink, sing and make friends in a tavern, and hear what is said there |
| 67 | Performance | Presence | | Music, song, story and dance before an audience |
| 68 | Gambling | Wits | | Know the odds of dice, cards and bets, and the players at a table |
| 69 | Interrogation | Insight | | Get the truth out of somebody who does not want to give it |
| 70 | Teaching | Presence | | Teach a skill to another: the way the player learns from a person of the world |

**Knowledge**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 71 | Reading and writing | Wits | yes | Read and write: letters, signs, contracts, books. Most persons cannot |
| 72 | Reckoning | Wits | | Count, weigh and keep accounts, and see where the numbers do not add up |
| 73 | Law | Wits | | The law of a kingdom: rights, courts, fines, contracts and who may judge whom |
| 74 | History | Wits | | The past: the Old Realms, the Ashen Years, the ruins and who built them |
| 75 | Heraldry | Wits | | Read a coat of arms, and know the houses and the factions behind it |
| 76 | Religion | Wits | | The beliefs and their aspects, rites, holy places and taboos |
| 77 | Arcane lore | Wits | | What is known of magic, its workings, its places and its dangers |
| 78 | Monster lore | Wits | | The beasts that hunt people: their signs, their lairs, their weak spots |
| 79 | Geography | Wits | | The lands, the routes, the peoples, and reading and drawing maps |
| 80 | Engineering | Wits | yes | How mines, bridges, canals, walls, siege engines and mechanisms are built, and how they fail |
| 81 | Appraisal | Insight | | Judge the worth of a thing: a gem, a horse, a blade, a fake |
| 82 | Ciphers | Wits | yes | Write and break codes and hidden writing |

**Care**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 83 | First aid | Dexterity | | Stop bleeding, bind a wound, set a bone, keep somebody alive until help comes |
| 84 | Medicine | Wits | yes | Treat illness and wounds properly: surgery, remedies, fevers |
| 85 | Mending | Dexterity | | Repair gear in the field: a strap, a wheel, a sail, a link of mail |

**Supernatural**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 86 | Sense magic | Magic | | Feel a working, a ward or a cursed thing near by |
| 87 | Spellcraft | Magic | yes | Cast spells |
| 88 | Ritual | Magic | yes | The long workings: wards, circles, summonings, done with others |
| 89 | Enchanting | Magic | yes | Bind magic into a thing |
| 90 | Divination | Magic | yes | Read what is hidden or to come: by cards, bones, stars or trance |
| 91 | Alchemy | Wits | yes | Make potions, reagents and transmutations |
| 92 | Rites | Presence | yes | Bless, bury, consecrate and exorcise in the name of a belief |

92 skills, 20 of them locked. The abilities they use: Wits 25, Agility 10, Insight 10,
Dexterity 10, Endurance 9, Presence 9, Attunement 8, Might 5, Magic 5, Beauty 1.

**Grades** (`Grade`), with the first year in the vocation and the factor on the boosts of
the vocation:

| Grade | First year in the vocation | Human age | Factor |
|---|---|---|---|
| Apprentice | 0 | 14 | 0.5 |
| Journeyman | 7 | 21 | 1 |
| Master | 16, by a chance that rises with the years (12.4) | 30 | 1.5 |

An apprentice serves 7 years, as a medieval apprentice did. A journeyman can be a master
from 16 years in the vocation, and most never are: a master is somebody, not a number of
years.

### 12.2 What a vocation unlocks and boosts

The table is `Vocation.SkillBoosts`: change them together. A boost is the ranks of a
journeyman. 4 is the heart of the work, 3 much of it, 2 some, 1 a little, 0 unlocks only.
Locked skills are in *italics*.

| Vocation | Skills |
|---|---|
| Farmer | Weather lore 3, Animal handling 2, Driving 2, Athletics 1, Haggling 1 |
| Gardener | Herbalism 3, Weather lore 2, Appraisal 1, Haggling 1 |
| Herder | Animal handling 4, Riding 2, Weather lore 2, Pathfinding 2, Mountaineering 1, *Animal training 1*, Throwing 1 |
| Fisher | Fishing 4, Boating 3, Swimming 2, Weather lore 2, Diving 1, Marsh craft 1 |
| Hunter | Tracking 4, Bows 3, Sneaking 3, Survival 2, Trapping 2, Pathfinding 2, Hiding 1, Monster lore 1, *Animal training 1* |
| Forester | Forest craft 4, Axes and maces 2, Climbing 2, Survival 1, Pathfinding 1 |
| Miner | Athletics 3, Climbing 2, Searching 1, Appraisal 1, *Engineering 0* |
| Quarryman | Athletics 4, Climbing 2, Appraisal 1 |
| Salter | Desert craft 2, Haggling 2, Reckoning 1 |
| Miller | Reckoning 2, Haggling 2, Mending 2, Athletics 1 |
| Baker | Haggling 2, Reckoning 2, Athletics 1 |
| Brewer | Carousing 3, Haggling 2, Herbalism 1, Reckoning 1 |
| Butcher | Blades 2, Athletics 2, Animal handling 1, Intimidation 1, Haggling 1 |
| Charcoal burner | Forest craft 3, Survival 2, Weather lore 1 |
| Smelter | Athletics 2, Appraisal 2, Mending 1 |
| Tanner | Mending 2, Appraisal 1, Haggling 1, Athletics 1 |
| Weaver | Mending 3, Appraisal 2, Haggling 1 |
| Smith | Mending 4, Appraisal 3, Athletics 2, Axes and maces 1 |
| Carpenter | Mending 3, Climbing 2, Axes and maces 1, *Engineering 1* |
| Shipwright | Mending 3, Boating 2, *Engineering 2*, *Seamanship 1* |
| Mason | Climbing 2, Athletics 2, Appraisal 1, *Engineering 2* |
| Potter | Mending 2, Appraisal 2, Haggling 1 |
| Glassmaker | Appraisal 2, Mending 2, Haggling 1 |
| Leatherworker | Mending 3, Appraisal 2, Haggling 1 |
| Tailor | Mending 3, Disguise 2, Etiquette 1, Haggling 1, Appraisal 1 |
| Jeweller | Appraisal 4, Haggling 2, *Pick locks 1*, *Forgery 1* |
| Artist | Appraisal 2, Disguise 1, History 1, Etiquette 1, *Forgery 2* |
| Artificer | Mending 3, Reckoning 2, *Engineering 4*, *Pick locks 2*, *Disarm traps 2* |
| Merchant | Haggling 4, Appraisal 3, Reckoning 3, Persuasion 2, Caravaneering 2, Geography 1, Bribery 1, Reading people 1, *Reading and writing 2* |
| Shopkeeper | Haggling 3, Reckoning 2, Appraisal 2, Reading people 2, Watchfulness 1 |
| Carter | Driving 4, Animal handling 3, Caravaneering 2, Geography 2, Mending 1, Weather lore 1 |
| Sailor | Boating 3, Swimming 3, Climbing 2, Weather lore 2, Carousing 1, Brawling 1, *Seamanship 4*, *Navigation 1* |
| Innkeeper | Reading people 3, Carousing 3, Haggling 2, Streetwise 2, Reckoning 2, Watchfulness 1, Brawling 1, Gambling 1 |
| Healer | First aid 4, Herbalism 3, Reading people 1, *Medicine 3*, *Poisons 0* |
| Servant | Etiquette 2, Watchfulness 2, Reading people 2, Mending 1, Sneaking 1 |
| Entertainer | Performance 4, Acrobatics 3, Sleight of hand 3, Carousing 2, Disguise 2, Persuasion 1, Throwing 1 |
| Courtesan | Seduction 4, Reading people 3, Etiquette 2, Performance 2, Deception 2, Carousing 1, *Lip reading 1* |
| Noble | Etiquette 4, Leadership 3, Heraldry 3, Riding 3, Blades 2, Law 2, Diplomacy 2, Tactics 1, *Reading and writing 2*, *Mounted fighting 1* |
| Official | Law 4, Reckoning 3, Etiquette 2, Bribery 2, Reading people 1, Heraldry 1, *Reading and writing 3* |
| Soldier | Spears and polearms 3, Shields 3, Blades 2, Running 2, Crossbows 1, Tactics 1, Survival 1, First aid 1, Brawling 1 |
| Guard | Watchfulness 4, Spears and polearms 2, Blades 2, Shields 2, Intimidation 2, Searching 2, Interrogation 1, Brawling 1, Streetwise 1 |
| Priest | Religion 4, Oratory 3, Reading people 2, History 1, First aid 1, *Rites 4*, *Reading and writing 2* |
| Scribe | Reckoning 2, Law 2, Heraldry 1, *Reading and writing 4*, *Ciphers 2*, *Forgery 1* |
| Scholar | History 4, Geography 2, Arcane lore 2, Religion 2, Teaching 2, Monster lore 1, *Reading and writing 4*, *Ciphers 2*, *Navigation 1* |
| Mage | Arcane lore 4, Sense magic 3, *Spellcraft 4*, *Ritual 2*, *Reading and writing 2*, *Enchanting 1* |
| Alchemist | Herbalism 3, Arcane lore 2, Appraisal 1, *Alchemy 4*, *Poisons 2*, *Reading and writing 2*, *Medicine 1* |
| Seer | Sense magic 3, Reading people 3, Deception 1, *Divination 4*, *Ritual 1*, *Lip reading 1* |
| Labourer | Athletics 3, Running 1, Climbing 1, Mending 1, Brawling 1 |
| Beggar | Streetwise 4, Watchfulness 2, Persuasion 2, Deception 2, Hiding 2, Disguise 1, *Pick pockets 1* |
| Thief | Sneaking 3, Hiding 3, Streetwise 3, Climbing 2, Sleight of hand 2, Escape artist 2, Shadowing 2, Deception 1, Blades 1, Smuggling 1, *Pick pockets 4*, *Pick locks 4*, *Disarm traps 2* |
| Bandit | Ambush 4, Intimidation 3, Survival 2, Pathfinding 2, Hiding 2, Sneaking 2, Bows 2, Blades 2, Riding 1, Evasion 1 |

Every locked skill is unlocked by at least one vocation. Every open skill is boosted by
one too, but Ice craft, which only the Hoarkin and the Hearthbloods have. The boosts of a
vocation sum to 5 to 30 (Thief): a vocation of the margins or of service is what play
needs most.

### 12.3 What a race unlocks and boosts

The table is `Race.SkillBoosts`: change them together. From the hidden trait, the way of
life and the vocations of the entry in [races-basis.md](races-basis.md).

| Race | Skills | From |
|---|---|---|
| Northmen | *Seamanship 1*, Boating 1, Axes and maces 1, Law 1 | The sea-road, the Thing and its law-speaker |
| Midlanders | Heraldry 1, Etiquette 1 | Knights and courts of the Old Realm |
| Saltroad folk | Desert craft 2, Caravaneering 2, Reckoning 1, *Reading and writing 0* | Caravans, and the books they kept |
| Sunlanders | Animal handling 1, Spears and polearms 1, History 1, Performance 1 | Cattle, and remembered words |
| Grass riders | Riding 2, Bows 1, Animal handling 1, *Mounted fighting 1* | Life in the saddle, the mounted archer |
| Rainkeepers | Weather lore 2, Boating 1, *Engineering 0* | The monsoon and the reservoirs |
| Canal folk | Boating 2, Etiquette 1, *Reading and writing 0*, *Engineering 0* | The canal, the examination, the dike |
| Elf | Forest craft 2, Bows 2, Sneaking 1, History 1, Herbalism 1 | The old forest, the long memory |
| Dwarf | Appraisal 2, Law 1, Swimming −2, Riding −1, *Engineering 1*, *Reading and writing 0* | Contracts in writing, short legs and heavy bones |
| Halfling | Hiding 2, Sneaking 1, Boating 1, Carousing 1, Throwing 1 | Small, river barges, full cellars |
| Gnome | Appraisal 1, *Engineering 1*, *Pick locks 1*, *Reading and writing 0* | Small exact things, the locksmith |
| Orc | Survival 2, Intimidation 2, Axes and maces 1 | The poor land, soldiers of the Realms |
| Hoarkin | Ice craft 3, Swimming 1, Fishing 1, Desert craft −2 | A cold body on the sea ice |
| Hearthbloods | Mountaineering 3, Ice craft 2, Desert craft −1 | Fever-hot blood in the high cold |
| Widegaze | Watchfulness 3, Searching −1, *Lip reading 1* | Sight all round and far, poor depth close up |
| Amberbloods | Forest craft 3, Herbalism 1 | Forest wardens |
| Brinefolk | Desert craft 2, Appraisal 1, Haggling 1 | The salt flats, the weigh-master |
| Duskreaders | Tracking 2, Desert craft 2, Watchfulness 1, Sneaking 1 | They see heat: night guides and trackers |
| Noonfolk | Athletics 1, Weather lore 1 | Field hands of the sun |
| Boughwalkers | Climbing 3, Acrobatics 2, Forest craft 1, *Ciphers 0* | The canopy, writing in an unseen color |
| Shoalfolk | Diving 3, Swimming 3, Boating 1, Fishing 1 | A quarter of an hour under water |
| Swiftborn | Running 3, Acrobatics 1 | A heart at twice the pace, the runners |
| Flinchless | First aid 2, Shields 1, Intimidation 1, *Medicine 0* | The legion, the world's surgeons |
| Lanternkin | Reckoning 2, Diplomacy 1, Law 1, *Reading and writing 0* | Notaries, bankers, envoys |
| Stillfaces | Tracking 3, Reading people 2, Herbalism 1, Gambling 1 | A hound's nose, scent speech, a face that never moves |
| Twofold | Reading people 1, Haggling 1 | Pedlars and caravan traders of the Going |
| Bitterbloods | Marsh craft 2, Herbalism 2, *Poisons 3* | The swamp, the poison and its cure |
| Catfolk | Sneaking 2, Hiding 1, Climbing 1, Acrobatics 1 | A hunter's body, awake at dusk |

A boost of 0 on Reading and writing makes literacy a fact of a people, where it can pay for
the schooling: a race unlocks Reading and writing only for the persons of a household of
Comfortable wealth or richer (12.4). A Lanternkin shopkeeper can read and has no rank to
speak of, and a Lanternkin labourer cannot read. A rank comes from a vocation that writes,
and a vocation unlocks it at any wealth. The other unlocks of a race hold at any wealth:
they are the craft of a people, not schooling.

### 12.4 The rule

The rule reads the race, the vocation and the human age of a person and the wealth of its
household, and changes none of them (`SkillRules`, hash purposes 0x4e0b and 0x4e0c).

| Parameter | Default |
|---|---|
| Skill spread | 0.5 |
| Race skill child age: a race boosts a child from | 5 |
| Race skill child share | 0.5 |
| Master chance: the highest chance that a journeyman is a master | 0.5 |
| Master chance years: the years over which the chance rises to its height | 20 |
| Race reading wealth: the least wealth at which a race unlocks Reading and writing | 3 (Comfortable) |

```
stream    = key(0x4e0b, household slot, person slot): one bell for every skill of the list, in its order
bell      = u1 + u2 + u3 − 1.5                     as in section 10

years     = human age − working age, at least 0    a person with a vocation
u         = toUnit(key(0x4e0c, household slot, person slot))
chance    = 0 below 16 years · master chance · min(1, (years − 15) / master chance years) from 16
grade     = apprentice below 7 years · master where u < chance · journeyman otherwise
            none without a vocation
child(h)  = 0 for h < 5 · 0.5 for 5 ≤ h < working age · 1 from it

race(s)   = the boost the race lists for s, none where it lists none, and none for Reading and
            writing in a household below the race reading wealth
listed(s) = the vocation of the person lists s, or child(h) > 0 and race(s) is 0 or more
rank(s)   = vocation(s) · factor(grade) + race(s) · child(human age) + skill spread · 2 · bell(s)
            rounded (a half up), within 0 to 10
            vocation(s), race(s) = 0 where they give none

the Stub keeps (s, rank(s)) for every listed s, in the order of the list
```

- Every skill draws its bell, held or not, so a change of what a vocation lists moves no
  other rank, and a new skill moves nothing. The skills have a stream of their own, so
  they move no stat, no look and no other draw of a person.
- The master is drawn from a stream of its own, 0x4e0c, so the grade moves no bell. The
  chance rises from 2.5 % at 16 years (a human age of 30) to a half at 35 years (49) and
  stays there. Since u stays and the chance only rises, a master stays a master as it
  grows older, and nobody under 30 is one.
- An open skill that is not listed is rank 0 and takes no draw: a person is not a little
  good at everything. A locked skill that is not listed is not held: the person cannot
  try it.
- A race that lists a skill below 0 (a Dwarf swims at −2) and a vocation that does not
  list it give no line: the person holds it as an open skill at rank 0, and a check can
  read the boost of the race. Where the vocation lists it too, the race lowers the rank.
- A child under 5 holds nothing. A child of 5 to 13 holds what its race gives, at half.
- The sex moves no skill, and the skills do not age: an old master climbs worse because
  its Might and its Agility fall (section 10).
- `Person.Rank(skill)` is the rank, 0 where the person holds none. `Person.Holds(skill)`
  says whether the person can try it: every open skill, and a locked one it holds. The
  Stub keeps a skill in two bytes.

**The player** (the start demo, [plans/player-start.md](plans/player-start.md)) has the
skills a person of its home household would have, from the stream of a slot past its
persons (`SkillRules.SkillsOfOneMore`, as `StatsRules.StatsOfOneMore` draws its stats). A
second vocation unlocks its locked skills and gives half its boosts. The player buys ranks
at 1 creation point each, up to rank 6, in an open skill or one it holds. A locked skill
is unlocked by the vocations, the race, the reason to be adventuring or an earlier
playthrough.

### 12.5 What reads a skill

Nothing in the generator. The first readers are the demos, then the game. A proposal for
the check of play, so that a rank means something before the game exists:

```
score      = the ability of the skill, at the age of the person, + 2 · rank
roll       = two dice of six − 7                     −5 to 5, 0 most often
a check    succeeds when score + roll ≥ difficulty
difficulty = Easy 8 · Normal 12 · Hard 16 · Very hard 20 · Legendary 26
opposed    = both roll: Sneaking against Watchfulness, Deception against Reading people,
             Pick pockets against Watchfulness. The higher wins, the defender on a tie
a locked skill that is not held: no check
```

Travel reads a skill by what a route crosses: Riding, Driving, Running or Caravaneering
on a road, Boating on a river route, Seamanship and Navigation on a sea lane, Pathfinding
and Survival off the routes, and the craft of the biome (Ice craft, Desert craft, Forest
craft, Marsh craft, Mountaineering). Weather lore picks the day to set out.

### 12.6 Measured

On 2026-12-14 on 100 kingdoms: the 5 × 5 kingdoms around (0, 0) of the seeds `cellgen`,
`atlas`, `ember` and `tide`, default Parameter Set, 182,557 persons. Measured again on
that day with the grade and the reading of [plans/skill-grades.md](plans/skill-grades.md).

| Fact | Value |
|---|---|
| Skills held | 1,328,549, 7.3 a person. A person with a vocation holds 4 to 17, median 8 |
| Grade, of the 147,083 persons with a vocation | Apprentice 12.1 %, journeyman 63.8 %, master 24.1 % |
| Masters by human age | None under 30. Of the persons with a vocation: 13.1 % at 30 to 39, 39.1 % at 40 to 49, 49.9 % at 50 to 59, 50.0 % from 60 |
| Ranks | 0: 13.2 %, 1: 38.5 %, 2: 28.0 %, 3: 12.5 %, 4: 5.0 %, 5: 1.8 %, 6: 0.8 %, 7: 0.2 %, 8: 77, 9: 9 |
| Grown persons (18 and older) who can read | 13.1 %, 7.9 % by a vocation that writes. Destitute and Poor 0 %, Common 0.2 %, Comfortable 45.5 %, Rich 66.4 % |
| The most held | Mending 37.6 %, Etiquette 34.7 %, Boating 30.5 %, Athletics 29.6 %, Sneaking 29.4 %, Animal handling 27.8 %, Haggling 27.0 %, Weather lore 26.4 %, Engineering 25.9 %, Reading people 23.8 % |
| The least held | Spellcraft and Enchanting 14 persons each, Alchemy 66, Teaching 95, Arcane lore 175, Seduction 303 |
| The time | The rule takes 0.5 s of the 34 s that the 100 kingdoms take to the Peopled stage |
| The size | 13,285 skills a kingdom, 27 KB at two bytes each |

Every skill is held by somebody, no rank is above 10, and none stands at 10: the highest
is 9, held 9 times. Before the grade was changed, 6.3 % of the ranks were 5 or more and
two stood at 10; with fewer masters it is 2.8 %.

The share of the cities, the towns and the villages where somebody can try each locked
skill (300 cities, 960 towns, 2,517 villages). A locked skill is meant to be rare: the
user ruled on 2026-12-14 that a locked skill need not be found in most towns, since that
would make the towns too uniform. A town where nobody can pick a lock is a town of its
own. On that day the tables held 33 more unlocks of a boost of 0 or 1 for a while, which
brought every locked skill into most towns (Spellcraft into 60 %), and they were taken out
again for the ruling.

| Locked skill | Cities | Towns | Villages |
|---|---|---|---|
| Reading and writing | 100 % | 89 % | 48 % |
| Engineering | 97 % | 91 % | 71 % |
| Rites | 97 % | 68 % | 32 % |
| Pick pockets | 98 % | 79 % | 0 % |
| Medicine | 81 % | 47 % | 16 % |
| Poisons | 79 % | 47 % | 15 % |
| Pick locks | 78 % | 37 % | 4 % |
| Seamanship | 75 % | 48 % | 12 % |
| Disarm traps | 74 % | 34 % | 0 % |
| Animal training | 71 % | 45 % | 62 % |
| Mounted fighting | 70 % | 22 % | 9 % |
| Lip reading | 69 % | 36 % | 13 % |
| Navigation | 68 % | 34 % | 0 % |
| Forgery | 67 % | 18 % | 0 % |
| Ciphers | 67 % | 19 % | 2 % |
| Ritual, Divination | 55 % | 26 % | 10 % |
| Alchemy | 12 % | 0 % | 0 % |
| Spellcraft, Enchanting | 2 % | 0 % | 0 % |

The first measurement missed what [plans/skills.md](plans/skills.md) expected twice:
seven in ten persons with a vocation were masters, from a human age of 29, and a third of
the grown persons could read, as many in a destitute household as in a common one. The
user asked on 2026-12-14 for fewer masters, and that young people are not masters, and
the grade and the reading of a race were changed as
[plans/skill-grades.md](plans/skill-grades.md) proposed. The vocations with the most
masters are still Labourer, Farmer and Servant, the most common vocations: a master
labourer is one who has done the work long, and the list of roles of section 8 is where a
master who owns the workshop belongs.

### 12.7 Open

- **The grade**, and the list of roles of section 8 that is to replace it: who owns the
  workshop, and whether a poor household has masters.
- **Variants.** The guide of Hunter is a Pathfinding master, the falconer an Animal
  trainer, the locksmith of Jeweller a Pick locks master. A variant can list skills of its
  own when variants are drawn.
- **By-work.** When it is drawn, it gives half its boosts, as the second vocation of the
  player does.
- **Factions, wonders and tools.** A faction could unlock a skill for its households (a
  guild of thieves Pick locks), a wonder give one in its county, and a tool aid a check.
- **Facets.** A candid person could be a worse liar. The check can read the facet, so the
  rank need not.
- **Languages.** A list of tongues, and a rank per tongue.
- **The magic system.** The seven skills of the group Supernatural are placeholders.
- **The race of a servant.** A servant holds the skills of its own race.
- **A rank that rises in play**, and a teacher: played data.
- The numbers, the boosts and the list are first values.

## 13. Needs

What a person needs, how well each need is met at the start of play, and the stress that
follows. The design and what was weighed are in [plans/needs.md](plans/needs.md).

The needs have no stage. They are a pure function of a person, its household, its
settlement and its kingdom at the Peopled stage, calculated when something asks for them
(`World.NeedRules`), and **no entity holds them**. There is **no random draw** in them: two
persons differ in their needs by what else they are, so every need has a reason. What play
changes of a need is played data, and not built yet.

### 13.1 The list

`Need`, 11 values. The rule names each of them, and a new one goes last.

| Need | What it is | From human age |
|---|---|---|
| Food | Enough to eat, every day | 0 |
| Drink | Clean water | 0 |
| Rest | Sleep and time away from work | 0 |
| Safety | No harm from others | 0 |
| Income | To earn what the household lives by | the working age, 14 |
| Belonging | Family, friends and company | 0 |
| Purpose | Work, learning or worship that means something | the working age, 14 |
| Love | A partner | 18 |
| Shelter | A sound, warm roof | 0 |
| Health | A body that is well | 0 |
| Status | The regard of others | 18 |

Love is for the grown: a person under 18 in human years never has it, whatever its race, its
stats or the Parameter Set say. Play keeps to it too: no person tells of it, and where play
later holds courtship, everybody in it is 18 or older in human years, the player too. A child
has the standing of its household, so Status is from 18 as well.

Nobody is ill at the start of play: the needs hold no draw, so Health is the age, the body,
the work and the household of a person and the healers of its place. An illness or a wound is
played data.

### 13.2 The rule

```
F(x) = facet x − 50        V(x) = conviction x        E = Endurance at its age − 7
v    = the value of the wealth level, 0 Destitute to 4 Rich
```

**The weight**, rounded and kept to 0 to 100. A need the person is too young for has the
weight 0.

```
Food       at least 30: 70 + 2·E
Drink      at least 30: 60 − 2·E + 20·ramp(temperature of the hamlet, 20, 30)
Rest       50 − 2·E − 0.2·F(Discipline)
Safety     50 − 0.5·F(Boldness)
Income     40 + 0.5·F(Greed) + 0.5·V(Wealth)
Belonging  50 + 0.5·F(Sociability) + 0.5·V(Family)
Purpose    40 + 0.25·F(Discipline) + 0.25·F(Curiosity) + 0.5·max(0, V(Faith), V(Knowledge))
Love       L(age) + 0.25·F(Sociability) − 0.25·F(Decency) + 0.25·max(0, V(Family))
Shelter    45 + 30·cold,   cold = ramp(10 − temperature of the hamlet, 0, 15)
Health     35 + 30·ramp(age, 40, 70)
Status     35 + 0.5·V(Power) + 0.25·F(Boldness)
```

`L(age)` is the weight of Love by the human age: 30 at 18, rising straight to 45 at 25, 45 to
the age of 35, then falling straight to 20 at 60, and 20 from there. It has no step.

The cold is 0 from 10 °C and full at −5 °C. The temperature of a hamlet is one number for
the year.

**The satisfaction at the start of play**, rounded and kept to 0 to 100:

| Need | Base | Then |
|---|---|---|
| Food | 25, 45, 70, 85, 95 by wealth | + 40 · (food supply of the hamlet − 0.5), the supply of section 3.1 |
| Drink | 55 | + 45 · water, 0 to 1: the most of the river flow of the Prospect ÷ 2, 1 with a lake, and ramp(aridity index, 0.5, 1.5) |
| Rest | 25, 50, 70, 85, 90 by wealth | − 10 for a servant |
| Safety | 62, 66, 70 in a village, a town, a city | + 4 per guard or soldier in a hundred persons, at most 20; − 5 per thief or bandit in a hundred, at most 30, and nothing for a thief or a bandit; where the kingdom holds an opposition − 10 for a household of the ruling faction or of the opposition and − 4 for every other; + 5 · (v − 2) |
| Income | 10, 35, 60, 80, 90 by wealth | − 15 for a person of 18 or older without a vocation |
| Belonging | 40, and 45 for a servant | for a person of the family: + 20 with a husband or a wife in the household; under 18 + 20 with a father or a mother in the household; from 18 without a husband or a wife, a father or a mother in the household still gives 20 at 18, falling straight to 10 at 25, and 10 from there; + 8 for each other person of the family, at most four. For everybody + 5 in a household of a faction, and + 10 · community |
| Purpose | 35, 50, 65 for an apprentice, a journeyman, a master; without a vocation 35 under 18 and 20 from 18 | + 10 for a person that holds a belief; + 10 for the head of a household with a family of two or more; under 18 + 8 for a father and + 8 for a mother in the household with a vocation |
| Love | 25 | 80 with a husband or a wife |
| Shelter | 20, 45, 70, 85, 95 by wealth | − 10 for a servant |
| Health | 60 | + 3 · (Endurance fully grown − 7), at least −15 and at most 15; − 30 · ramp(age, 45, 75); + 4 · (v − 2); + 8 per healer in a hundred persons, at most 10; − 8 for a Miner, a Quarryman, a Smelter, a Tanner, a Charcoal burner or a Soldier |
| Status | 20 | + 10 · v; + 10 for the head of a household; − 10 for a servant; + 5 for a journeyman and + 10 for a master; + 5 in a household of a faction, and 10 more in one of the ruling faction; + 15 for a Noble, + 8 for an Official, a Priest, a Mage or a Scholar, − 15 for a Beggar, a Thief or a Bandit |

The husband, the wife or the parent is also one of the four others of the family.

**A hundred persons.** The guards, the outlaws and the healers of a settlement are counted
in a hundred of its persons. A settlement of fewer than 50 persons counts as one of 50, so
one bandit among 20 persons is 2 in a hundred and not 5.

**The community** of a settlement, 0 to 1, is how far its size is the best to belong to:
large enough for company and small enough to be known in. It is 1 from 25 to 50 persons and
falls straight on the logarithm of the persons to 0 at half of 25 and at twice 50:

```
community = 1 − max(0, log2(25 / persons), log2(persons / 50)), kept to 0 to 1
```

Health reads the Endurance of the person fully grown and not at its age: the age has a term
of its own.

**What follows**, over the needs the person has:

```
urgency(n)          = weight(n) · (100 − satisfaction(n)) / 100
most pressing need  = the need of the highest urgency above 0; the first in the list where
                      two are equal; none for a person with every need met
a need is pressing  when its urgency is 40 or more
stress              = 100 · Σ urgency / Σ weight
```

The stress of a household or a settlement is the mean of its persons of 18 and older.

**The reason.** A satisfaction is a sum of terms, each with a cause (`NeedCause`) and the
most it could give (`NeedRules.TermsOf`). The term that falls the shortest of its most is the
reason a need is not met. The cold is no term: it raises the weight of Shelter, and a person
names it beside a reason where the cold of its place is half or more (`Rules.ColdToldFrom`).

The numbers above are parameters (`NeedParameters`) with the same defaults. Fixed in code are
the age of 18, the middle of the food supply (0.5), the points of the water (the river flow
÷ 2, and the aridity index from 0.5 to 1.5) and the three lists of vocations: those that wear
a person down, those others look up to and those others look down on (`NeedRules.WearsDown`,
`IsLearned`, `IsOutcast`).

### 13.3 What reads a need

No rule of the generation. The map demo shows the needs and the stress on the page of a
person, and the stress and the most pressing needs of a settlement. In play, a person asked
how it fares tells its pressing needs with their reasons (readme, "Topic"): never Love, and a
child below the working age only Food, Rest, Belonging and Shelter, without a reason.

### 13.4 Measured

On 2026-12-17, after the revision of [plans/needs-revision.md](plans/needs-revision.md), on
the 5 × 5 kingdoms around (0, 0) of the default seed: 46,523 persons, 35,127 of them 18 or
older. The table is of the grown persons.

| Need | Weight, mean (10 % to 90 %) | Satisfaction, mean (10 % to 90 %) | Most pressing for | Pressing for |
|---|---|---|---|---|
| Food | 72 (66 to 78) | 75 (45 to 100) | 16.6 % | 9.2 % |
| Drink | 61 (54 to 70) | 98 (100 to 100) | 0.3 % | 0 % |
| Rest | 48 (41 to 55) | 65 (50 to 85) | 1.8 % | 2.2 % |
| Safety | 50 (40 to 61) | 63 (46 to 81) | 10.5 % | 1.1 % |
| Income | 40 (23 to 58) | 55 (35 to 80) | 10.0 % | 4.4 % |
| Belonging | 54 (37 to 72) | 75 (49 to 93) | 5.8 % | 1.2 % |
| Purpose | 50 (38 to 62) | 62 (50 to 75) | 10.4 % | 0.2 % |
| Love | 38 (23 to 52) | 51 (25 to 80) | 23.8 % | 4.3 % |
| Shelter | 48 (45 to 58) | 63 (45 to 85) | 1.1 % | 1.7 % |
| Health | 42 (35 to 57) | 63 (47 to 78) | 12.3 % | 2.5 % |
| Status | 36 (21 to 51) | 48 (35 to 65) | 7.3 % | 1.4 % |

| Wealth | Stress, mean | Most pressing, the first three | With a pressing need other than Love |
|---|---|---|---|
| Destitute | 51 | Food 40 %, Income 26 %, Rest 15 % | 90 % |
| Poor | 41 | Food 36 %, Income 20 %, Love 13 % | 27 % |
| Common | 30 | Love 26 %, Safety 16 %, Health 15 % | 4 % |
| Comfortable | 23 | Love 35 %, Purpose 21 %, Health 15 % | 3 % |
| Rich | 21 | Love 47 %, Purpose 19 %, Belonging 16 % | 5 % |

The stress of the grown persons has a mean of 33, 21 at the tenth and 46 at the ninetieth
percentile: 35 in a village, 32 in a town and 31 in a city. Nobody is above 70, so a world
starts calm. The mean stress of the 558 settlements with 20 or more grown persons runs from
24 to 49. One grown person in six (16.9 %) has a pressing need other than Love: in half of
the villages 3 or fewer, of the towns 7 and of the cities 20, and in 39 of the 558 nobody.
The rule takes less than 0.1 s for all of them.

| Human age | Weight of Love, mean | Without a husband or a wife | Love pressing | Health, mean | Health pressing |
|---|---|---|---|---|---|
| 18 to 24 | 40 | 64 % | 2.8 % | 68 | 0 % |
| 25 to 35 | 48 | 55 % | 11.7 % | 68 | 0 % |
| 36 to 59 | 36 | 45 % | 1.7 % | 64 | 0 % |
| 60 and older | 23 | 56 % | 0 % | 46 | 17.6 % |

What the numbers show:

- **Drink is met everywhere**, since a Prospect stands where there is water (map-generation.md
  section 15): it is a need of the road.
- **Rest and Shelter seldom lead** (1.8 % and 1.1 %). Both follow the wealth of the household,
  as Food does, and Food weighs more: where the house is poor, the hunger is told first.
  Shelter leads where the land is cold, and 7 % of the persons live where the cold is half or
  more. They are pressing for as many as Safety and Belonging are.
- **Health is a need of the old**: it presses for nobody under 60.
- **Everybody has a most pressing need.** None of the 46,523 persons has every need met, so
  the case of no most pressing need does not occur at the start of play.
- **A person of 14 to 17 always has a vocation** in these kingdoms (2,367 of 2,367), so the
  Purpose of one who is learning is never read. A third of them (789) have no father or
  mother at work in the household, 679 have one and 899 both.
- **The settlements are small**: half of the villages hold 22 persons or fewer, of the towns
  55 and of the cities 155. The community is 0.76 in the mean for a person of a village, 0.50
  for one of a town and 0.03 for one of a city, and the fewest persons a place is counted as
  is 50 for that reason.
- **Who tells of what.** Of the 42,248 persons from 5 years, 15.9 % have something to tell, in
  37 different lines. Food 3,649, Income 1,634, Rest 1,114, Health 872, Shelter 712, Status
  481, Belonging 432, Safety 393 and Purpose 125.

### 13.5 Open

- **The races.** A Hoarkin needs a third of the food of a human, an Amberblood feels thirst
  more sharply than hunger, and a Catfolk cannot live on bread. No race moves a need yet.
- **A vocation that meets its own need**: a farmer, a baker, a fisher and a hunter eat first.
- **Safety in the land**: the monsters, a border and the tension of the kingdom.
- **The economy of a settlement**, which would give Food and Income their real cause.
- **What play changes** of a need, the needs of the player, and what stress does. Illness and
  wounds are part of it.
- **Rest and Shelter beside Food**: three needs that follow the wealth of the household.
- **Crowding and the season**: a large family in a poor house, and a winter.
- The numbers are first values.

---

## Appendix A. The default races

The list of races of the reference data (section 2): 28 races. The first
seven are the human races, the next five the classic races and the last sixteen the new
races. The seven human races carry the flag `Human`, and no other race does.
[races-basis.md](races-basis.md) describes each of them.

The frequency of a race in a biome is its habitat weight in that biome times how common
the race is:

```
frequency(race, biome) = habitat(race, biome) · common(race)
```

The habitat weights are 0 avoided, 1 tolerated, 2 good and 3 native. A race
only holds the frequencies: the Midlander frequency in Temperate grassland is 3 · 3.5 = 10.5.

Columns: Ice & snow, Tundra, Cold steppe, Boreal forest, Cold desert, Temperate grassland,
Woodland & shrubland, Temperate mixed forest, Temperate broadleaf forest, Temperate rain
forest, Hot desert, Thorn scrub, Savanna, Tropical dry forest, Tropical rain forest,
Mangrove. The seventeenth biome, Volcano, has no column: the Dwarves are native there,
with the weight 3 and so the frequency 21, and every other race has the weight 0. A
Volcano hamlet holds Dwarves where they are a race of the kingdom, and nobody elsewhere.

| Id | Name | Common | Ice | Tun | CSt | Bor | CDs | TGr | WSh | TMx | TBl | TRn | HDs | Thn | Sav | TDf | TRf | Mgv |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `Northmen` | Northmen | 3 | 1 | 2 | 1 | 3 | 0 | 1 | 0 | 3 | 1 | 2 | 0 | 0 | 0 | 0 | 0 | 0 |
| `Midlanders` | Midlanders | 3.5 | 0 | 0 | 1 | 1 | 0 | 3 | 2 | 2 | 3 | 2 | 0 | 0 | 0 | 0 | 0 | 0 |
| `SaltroadFolk` | Saltroad folk | 2.5 | 0 | 0 | 0 | 0 | 2 | 1 | 2 | 0 | 0 | 0 | 3 | 3 | 2 | 1 | 0 | 0 |
| `Sunlanders` | Sunlanders | 4 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | 2 | 3 | 3 | 2 | 1 |
| `GrassRiders` | Grass riders | 3 | 0 | 1 | 3 | 1 | 2 | 3 | 1 | 0 | 0 | 0 | 1 | 0 | 0 | 0 | 0 | 0 |
| `Rainkeepers` | Rainkeepers | 4 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | 0 | 0 | 1 | 2 | 3 | 2 | 2 |
| `CanalFolk` | Canal folk | 3.25 | 0 | 0 | 1 | 0 | 0 | 2 | 1 | 2 | 3 | 3 | 0 | 0 | 0 | 2 | 1 | 1 |
| `Elf` | Elves | 4 | 0 | 0 | 0 | 2 | 0 | 1 | 1 | 3 | 3 | 3 | 0 | 0 | 0 | 1 | 2 | 0 |
| `Dwarf` | Dwarves | 7 | 1 | 2 | 1 | 2 | 1 | 1 | 1 | 2 | 1 | 1 | 0 | 0 | 0 | 0 | 0 | 0 |
| `Halfling` | Halflings | 2 | 0 | 0 | 1 | 1 | 0 | 3 | 3 | 2 | 2 | 1 | 0 | 0 | 1 | 1 | 1 | 0 |
| `Gnome` | Gnomes | 1 | 0 | 1 | 1 | 2 | 1 | 1 | 2 | 2 | 3 | 1 | 0 | 1 | 1 | 1 | 0 | 0 |
| `Orc` | Orcs | 1.75 | 0 | 1 | 3 | 1 | 2 | 2 | 2 | 1 | 1 | 1 | 2 | 2 | 2 | 1 | 0 | 0 |
| `Hoarkin` | Hoarkin | 1 | 3 | 2 | 0 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |
| `Hearthbloods` | Hearthbloods | 0.5 | 2 | 3 | 1 | 2 | 0 | 0 | 0 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |
| `Widegaze` | Widegaze | 1 | 0 | 0 | 3 | 0 | 1 | 3 | 0 | 0 | 0 | 0 | 0 | 1 | 2 | 0 | 0 | 0 |
| `Amberbloods` | Amberbloods | 1 | 0 | 0 | 0 | 3 | 0 | 0 | 0 | 3 | 2 | 2 | 0 | 0 | 0 | 0 | 0 | 0 |
| `Brinefolk` | Brinefolk | 1 | 0 | 0 | 1 | 0 | 3 | 0 | 0 | 0 | 0 | 0 | 2 | 1 | 0 | 0 | 0 | 1 |
| `Duskreaders` | Duskreaders | 1 | 0 | 0 | 0 | 0 | 2 | 0 | 0 | 0 | 0 | 0 | 3 | 2 | 1 | 0 | 0 | 0 |
| `Noonfolk` | Noonfolk | 1 | 0 | 0 | 0 | 0 | 0 | 1 | 1 | 0 | 0 | 0 | 2 | 3 | 3 | 1 | 0 | 0 |
| `Boughwalkers` | Boughwalkers | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | 0 | 0 | 0 | 2 | 3 | 1 |
| `Shoalfolk` | Shoalfolk | 1 | 0 | 0 | 0 | 1 | 0 | 0 | 1 | 0 | 0 | 2 | 0 | 0 | 0 | 1 | 1 | 3 |
| `Swiftborn` | Swiftborn | 1 | 0 | 0 | 0 | 0 | 0 | 2 | 3 | 1 | 2 | 0 | 0 | 1 | 1 | 0 | 0 | 0 |
| `Flinchless` | Flinchless | 0.5 | 0 | 0 | 1 | 0 | 0 | 2 | 2 | 1 | 2 | 0 | 0 | 0 | 1 | 0 | 0 | 0 |
| `Lanternkin` | Lanternkin | 0.5 | 0 | 0 | 0 | 0 | 0 | 1 | 1 | 1 | 1 | 2 | 0 | 0 | 1 | 2 | 2 | 1 |
| `Stillfaces` | Stillfaces | 1 | 0 | 0 | 0 | 2 | 0 | 0 | 1 | 3 | 2 | 1 | 0 | 0 | 0 | 0 | 0 | 0 |
| `Twofold` | Twofold | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | 2 | 3 | 2 | 1 |
| `Bitterbloods` | Bitterbloods | 0.5 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | 0 | 0 | 0 | 1 | 3 | 3 |
| `Catfolk` | Catfolk | 1.8 | 0 | 0 | 1 | 0 | 1 | 2 | 1 | 1 | 1 | 1 | 2 | 2 | 3 | 2 | 2 | 1 |

**Height modifiers.** Control points `(height in m, factor)` (section 3.2).

| Race | Points | Meaning |
|---|---|---|
| Elves | `(200, 1), (200, 0)` | Only below 200 m |
| Dwarves | `(200, 0), (200, 1)` | Only from 200 m and up |
| Hearthbloods | `(100, 0.5), (400, 1)` | Half weight below 100 m, full weight from 400 m |
| Widegaze | `(300, 1), (500, 0)` | Full weight below 300 m, none from 500 m |
| Shoalfolk | `(20, 1), (80, 0)` | Full weight below 20 m, none from 80 m |

The other 23 races have none.

**Leanings to the types of faction.** 0 never, 1 seldom, 2 fits, 3 the kind of group the
race forms first (section 4.4). They are read from the "Factions" line of each entry of
races-basis.md, and they are starting values.

| Race | Family | Race | Vocation | Belief | Magic | Place | Read from |
|---|---|---|---|---|---|---|---|
| Northmen | 2 | 1 | 2 | 1 | 1 | 3 | A Thing district of free farmers, a jarldom, a ship fellowship |
| Midlanders | 3 | 1 | 2 | 2 | 1 | 2 | A kingdom, a barony, a free town, a craft guild, a monastery |
| Saltroad folk | 2 | 2 | 3 | 2 | 1 | 1 | A caravan company, a merchant house, an emirate, a confederation of clans |
| Sunlanders | 3 | 2 | 2 | 2 | 1 | 2 | A grassland empire, a cattle clan, a walled city-state, a caste of smiths |
| Grass riders | 2 | 3 | 1 | 1 | 1 | 0 | A clan and its herds, a horde under a khan |
| Rainkeepers | 2 | 1 | 2 | 3 | 1 | 2 | A temple town and its lands, a king's court, a merchant guild |
| Canal folk | 2 | 1 | 3 | 1 | 1 | 1 | A governor's court, an academy, a merchant house, a state monopoly |
| Elves | 2 | 3 | 1 | 1 | 2 | 1 | A forest realm, a house, an Open house that teaches |
| Dwarves | 1 | 3 | 3 | 1 | 1 | 1 | A hold under its king, a clan, a craft guild inside a hold |
| Halflings | 2 | 1 | 1 | 1 | 0 | 3 | A Hundred under its elected reeve, a moot, a great family |
| Gnomes | 1 | 1 | 3 | 1 | 2 | 2 | A warren under its masters, a family workshop, a college of makers' marks |
| Orcs | 1 | 3 | 2 | 1 | 1 | 0 | A warband under a chief, a horde, a company for hire |
| Hoarkin | 1 | 2 | 2 | 1 | 1 | 3 | A winter lodge, the summer moot, a hunting company |
| Hearthbloods | 2 | 2 | 1 | 1 | 1 | 2 | A hall under its larder-lord, a league of halls |
| Widegaze | 1 | 2 | 2 | 1 | 2 | 2 | A mound village, the Watch, a herding kindred, a circle of star watchers |
| Amberbloods | 1 | 2 | 2 | 2 | 1 | 2 | A grove village, a wardenship, a timber court |
| Brinefolk | 1 | 1 | 3 | 2 | 1 | 2 | A pan town under its pan masters, a salt league, the Keepers of the Bed |
| Duskreaders | 2 | 1 | 2 | 1 | 2 | 2 | A canyon town under the elders of its houses, a night caravan company |
| Noonfolk | 0 | 1 | 2 | 2 | 1 | 3 | A free commune under a noon council, a grain cooperative, the Vigil |
| Boughwalkers | 2 | 2 | 2 | 1 | 1 | 2 | A canopy village, a tree lineage, a dye house |
| Shoalfolk | 1 | 1 | 2 | 1 | 1 | 3 | A stilt village under a tide council, a pilots' guild |
| Swiftborn | 0 | 1 | 2 | 1 | 1 | 3 | A town and its Long Work, a harvest gang, a year-class |
| Flinchless | 1 | 1 | 3 | 1 | 1 | 1 | A legion village under a captain, a free company, a surgeons' hall |
| Lanternkin | 1 | 1 | 3 | 1 | 2 | 1 | A guild of notaries, a ring of insurers, a lamp court |
| Stillfaces | 1 | 2 | 2 | 1 | 2 | 1 | A village kindred, a lodge of trackers, a circle of diagnosticians |
| Twofold | 3 | 1 | 1 | 2 | 1 | 1 | A house and its chain, a temple of the Pair |
| Bitterbloods | 1 | 2 | 3 | 1 | 2 | 2 | A swamp village, an apothecaries' house, a school of poisoners |
| Catfolk | 1 | 2 | 2 | 2 | 1 | 1 | A granary ward, a hunting band, a temple of the Small Huntress |

**The races a race appreciates and hates.** Two lists of other races per race (section 2).
They are read from the "Relations" part of each entry of races-basis.md, and they are a
first assignment: starting values, like the leanings. "Hates" gathers fear, rivalry and an
old grudge. Where the lore is silent or only hints, the reading is marked as judgement.
The lists run one way. Orcs are hated by the most races (8), then Canal folk (6). Catfolk are
appreciated by the most (8).

| Race | Appreciates | Hates | Read from |
|---|---|---|---|
| Northmen | Dwarves, Hoarkin, Widegaze | Elves, Hearthbloods | Honours Dwarves as smiths, buys ivory from the Hoarkin, hires Widegaze lookouts. Elves make them uneasy, and hungry Hearthblood halls raid them |
| Midlanders | Halflings, Dwarves, Gnomes, Flinchless, Catfolk | Northmen, Grass riders, Elves | Fed by the Halflings in the ash, dwarven iron, Gnomes and Flinchless in their towns, a Catfolk ward by the granary. Fears Northmen and Grass riders, and the Elves stand between the plough and the forest |
| Saltroad folk | Sunlanders, Duskreaders, Lanternkin, Noonfolk, Catfolk | Grass riders, Orcs | The oldest partnership with the Sunlanders, Duskreader night guides, Lanternkin letters, Noonfolk grain, Catfolk scouts. Grass riders are rivals for the trade. Orcs raid the dry edge (judgement) |
| Sunlanders | Saltroad folk, Noonfolk, Boughwalkers, Twofold, Catfolk | Orcs, Brinefolk | Partners in the gold trade, neighbours and trading partners of forest and grassland. Orcs raid the dry edge. The Brinefolk set the price of salt (judgement) |
| Grass riders | Widegaze, Brinefolk | Orcs, Canal folk, Saltroad folk | The Widegaze are allies and lookouts, the Brinefolk sell salt for the herds. Orcs are rivals for the grass, the Canal folk build walls, the Saltroad folk are rivals for the trade |
| Rainkeepers | Boughwalkers, Saltroad folk, Shoalfolk, Catfolk | Canal folk, Twofold | Boughwalker dyes, Saltroad carriers, Shoalfolk pearls, a Catfolk ward. Canal folk are rivals in trade, and the Twofold fit no rank of birth |
| Canal folk | Lanternkin, Gnomes, Dwarves, Catfolk | Grass riders, Elves, Shoalfolk | Lanternkin notaries, Gnomes in their towns, dwarven iron, a Catfolk ward. The Grass riders are the danger the walls face, the Elves guard the forest, and the Shoalfolk pay no land tax and smuggle (judgement) |
| Elves | Halflings, Swiftborn, Amberbloods | Midlanders, Canal folk, Dwarves | Fond of Halflings, drawn to the Swiftborn, kin of a prickly kind with the Amberbloods. The slow war with those who clear the forest, and the quarrel with the Dwarves over charcoal |
| Dwarves | Gnomes, Hearthbloods, Northmen, Midlanders | Orcs, Elves, Amberbloods | Gnomes are cousins, Hearthbloods work the forges, Northmen and Midlanders buy the iron and grow the grain. Orcs fight them for the passes, and charcoal is a dispute with Elves and Amberbloods |
| Halflings | Midlanders, Elves, Gnomes, Swiftborn, Catfolk | Orcs, Grass riders | Gets on with nearly everyone. Fears Orcs and Grass riders above all |
| Gnomes | Dwarves, Halflings, Lanternkin, Swiftborn | Orcs | Dwarves are cousins, Halflings share the markets, Lanternkin are partners in banking, a Gnome holds a Swiftborn trust. The lore names no enemy: Orcs as raiders of a people that never fights (judgement) |
| Orcs | Widegaze, Sunlanders, Flinchless | Dwarves, Catfolk, Grass riders | Keeps its treaties with the Widegaze, serves in the Sunlander empires, respects the other legion of the Old Realms (judgement). Fights Dwarves for the passes, competes with Catfolk for game and guard contracts and with Grass riders for the grass |
| Hoarkin | Northmen | Hearthbloods | Trades with the Northmen. The Hearthbloods are their opposite, and a handshake hurts both |
| Hearthbloods | Dwarves, Northmen, Midlanders | Hoarkin | Dwarves hire them and sell them grain, Northmen and Midlanders pay them as pass wardens. The Hoarkin are their opposite |
| Widegaze | Grass riders, Orcs, Northmen | Catfolk | Allies of the Grass riders, treaties with the Orcs, hired by the Northmen. Their mothers were hunted by great cats (judgement) |
| Amberbloods | Elves, Stillfaces | Dwarves, Midlanders, Hearthbloods | Shares the forest with the Elves, Stillfaces are quiet neighbours. Dwarven charcoal, the loggers and tappers of the old provinces, and a people of fire: resin burns (judgement) |
| Brinefolk | Saltroad folk, Grass riders, Shoalfolk | Canal folk | The Saltroad folk carry the salt, the Grass riders buy it, the Shoalfolk share the salt-pan coasts. The Canal folk run a state monopoly of salt (judgement) |
| Duskreaders | Noonfolk, Saltroad folk | Midlanders, Catfolk | The Day-and-Night Pact with the Noonfolk, hired by the Saltroad folk. The mobs of the fallen Realms, and the Catfolk as rivals for the night watch (judgement) |
| Noonfolk | Duskreaders, Sunlanders, Catfolk, Swiftborn, Flinchless | Midlanders, Northmen | Those who guard their nights, and the other made races. The heirs of the Realm that claim them as property, and a people that keeps thralls (judgement) |
| Boughwalkers | Rainkeepers, Sunlanders, Shoalfolk | Bitterbloods | Sells dyes to the Rainkeepers, trades at the root markets of the Sunlanders, rigs for the Shoalfolk. The Bitterbloods hold the floor beneath them |
| Shoalfolk | Boughwalkers, Brinefolk, Northmen | Canal folk, Bitterbloods | Boughwalkers work their rigging, Brinefolk share the coasts, the cold-water branch deals with the Northmen. No ground, no lord: the officials of the Realm (judgement). Keeps out of the creeks of the Bitterbloods |
| Swiftborn | Elves, Gnomes, Halflings, Noonfolk, Flinchless, Bitterbloods | Midlanders | An Elf or a Gnome as trustee, Halflings hire the harvest gangs, the other made races are kin. Human lords treat them as children and outwait them |
| Flinchless | Midlanders, Noonfolk, Swiftborn, Bitterbloods | Orcs | Lives among the Midlanders, a fellowship of the made races. Orcs are the rival companies for hire (judgement) |
| Lanternkin | Gnomes, Canal folk, Saltroad folk | Midlanders | Gnomes build the vaults, the Canal folk employ them, Saltroad merchants honour their letters. Lords who owe them money, hunt them or keep one as a living lamp |
| Stillfaces | Amberbloods, Catfolk | Bitterbloods | Likes the resin smell of the Amberbloods and finds the Catfolk restful. Bitterbloods smell of every warning there is |
| Twofold | Sunlanders, Rainkeepers | Canal folk | Trades with the Sunlanders and lives beside the Rainkeepers. The lore names no enemy: a people that registers every race in a named category (judgement) |
| Bitterbloods | Noonfolk, Swiftborn, Flinchless | Stillfaces | The other made races are kin. Stillfaces shun them and are the poison finders of the courts (judgement) |
| Catfolk | Halflings, Noonfolk, Sunlanders, Stillfaces, Midlanders | Orcs, Duskreaders | Wards and night watch of those who grow grain and herd. Orcs compete for game and contracts, and a people behind masks to one that has no use for a straight face (judgement) |

**Favourite colors.** The favourite colors of each race, the dearest first (section 2).
They are read from the "Appearance" and "Way of life" parts of each entry of
races-basis.md, and they are a first assignment. Where the lore names no color, the
reading is marked as judgement.

| Race | Favourite colors | Read from |
|---|---|---|
| Northmen | Red, Blue, Silver | Madder and woad on wool, and wealth worn as silver arm-rings |
| Midlanders | Blue, Red, Gold, Green | Dyed cloth cut to the fashion of a guild, and coats of arms (judgement) |
| Saltroad folk | Indigo, White, Ochre | The wound cloth and veil of the desert clans, loose pale robes, sand and mud brick (judgement) |
| Sunlanders | Indigo, Gold, Red, Orange | Wrapped cotton in strong dyes, indigo first among them, and gold |
| Grass riders | Sky blue, Red, Gold | They worship the Sky. Red and gold are judgement |
| Rainkeepers | Saffron, Crimson, Green, Rose | Cotton in colors that tell the community, and a mark of colored paste on the brow (judgement) |
| Canal folk | Red, Yellow, Teal | Silk in the color of a grade, lacquer, jade (judgement) |
| Elves | Forest green, Grey, Brown, Silver | They dress in greens, greys and browns that are hard to see between trees. Silver for the silver-haired of the cold woods |
| Dwarves | Gold, Russet, Black | Gold and gems, leather, the forge (judgement) |
| Halflings | Yellow, Green, Red | Bright waistcoats, garden and orchard (judgement) |
| Gnomes | Purple, Gold, Teal | The lore names no color: fine work for those who pay for the costly dyes (judgement) |
| Orcs | Black, Crimson, Tan | Scars rubbed with ash, hide and leather, the standard of a legion (judgement) |
| Hoarkin | White, Sky blue, Grey | Skin as pale as skimmed milk shading to blue-grey, snow and sea ice |
| Hearthbloods | Orange, Red, Black | The fire inside them, flushed copper skin, the last coals |
| Widegaze | Gold, Tan, Black | Pale gold eyes with a dark bar, tawny skin, bold striped weaving |
| Amberbloods | Ochre, Forest green, Brown | Amber eyes and resin, the old forest, bark-brown hair |
| Brinefolk | White, Rose, Russet | Pale wrapped linen, and pans in squares of white, pink and rust |
| Duskreaders | Black, Grey, Indigo | Color means little to them: eyes black from lid to lid, dark gauze, the night |
| Noonfolk | Yellow, Olive, Cream | The sun, the green-bronze veining, a plain wrap at the hips |
| Boughwalkers | Brown, White, Purple | Cloth that looks plain brown or white to everyone else. Purple stands for the high color beyond violet |
| Shoalfolk | Teal, Cream, Rose | The shallows, pearl and shell, coral |
| Swiftborn | Purple, Olive, Orange | The vineyards and the olive harvest of the province they were made to fill, and a festival every month (judgement) |
| Flinchless | Silver, White, Crimson | Pale silver eyes, a lattice of white scars, the legion (judgement) |
| Lanternkin | Teal, Silver, Black | The blue-green light in the veins, ash-colored hair, the shadow it shows in |
| Stillfaces | Grey, Brown, Olive | Tawny-grey skin, hair brindled in brown and grey, the mixed forest |
| Twofold | Saffron, Indigo, Gold | The sash: saffron before the Turning, indigo after it. The hamlet at the throat is pale gold, then indigo |
| Bitterbloods | Sky blue, Yellow, Orange | The mottling worn with pride: sky blue, sulphur yellow, sometimes orange |
| Catfolk | Tan, Russet, Cream, Gold | The colors of a cat's coat: sand, russet, cream, tawny gold |

**Favoured fauna, flora and figures.** The kinds and the figures each race holds dear, the
dearest first (section 2). The fauna and the flora are a first reading of the lore of the
kinds themselves, counted on 2026-12-13: the lore of 235 kinds names a race, and a row
holds those of them that the race is fond of and that can be the figure of a coat of arms
(section 4.11). So a row is thin where the lore is: four races have no fauna, and the
Midlanders have neither an oak nor a lion. A kind that is added to a row should get a line
in its lore that says why. The figures are a first reading of the lore of the races, and
judgement where the lore names no thing: the ship and the rivets of the sky of the
Northmen, the Hungry Gate of the Dwarves, the seed vaults of the Gnomes, the throne the
Canal folk hold in trust, the standard the Orc chiefs keep, the mirror flash of the
Widegaze, the lamp of the Lanternkin, the Sun that feeds the Noonfolk. The Boughwalkers
have none.

| Race | Favoured fauna | Favoured flora | Favoured figures |
|---|---|---|---|
| Northmen | Whale, Moose, Walrus, Capercaillie | Spruce, Birch, Scots pine | Ship, Star |
| Midlanders | Red deer, Grey wolf, Aurochs | Flax, Lavender | Crown, Tower |
| Saltroad folk | Gold-digging ant | none | River, Salt crystal |
| Sunlanders | Lion, African elephant, Cattle, Leopard | Baobab, Acacia, Sorghum | Sun, Spear |
| Grass riders | Horse, Golden eagle, Grey wolf, Griffin | Feather grass, Tulip | Horse bow, Horse-tail standard |
| Rainkeepers | Tiger, Asian elephant, Peafowl, Cobra | Lotus, Banyan and sacred fig, Mango | Raincloud, River |
| Canal folk | Otter, Silkworm | Peony, Bamboo, Mulberry | Empty throne, Bridge |
| Elves | Hercynian stag, Red squirrel | Yew, Giant conifers, Elven sapflower | Moon, Star |
| Dwarves | Wild sheep and ibex, Snow leopard, Hill drake, Griffin | Gentian and arnica, Glowcap | Mountain, Portcullis |
| Halflings | Honeybee, Red fox, Tortoise, Waterfowl | Apple, Hawthorn, Clover and lucerne | Beehive |
| Gnomes | none | Beech, Cep | Seed jar, Gear wheel |
| Orcs | Wild boar and pig, Onager | Cedar, Wormwood | Legion standard, Round shield |
| Hoarkin | Polar bear, Walrus, Woolly mammoth, Ringed seal | Arctic poppy | Snowflake |
| Hearthbloods | Musk ox, Snowy owl, Yak, Rime drake | Frost-lotus, Dwarf willow | Flame |
| Widegaze | Giraffe, Sheep, Storm crane | Tallgrass | Signal mirror, Eye |
| Amberbloods | Brown bear | Larch, Elderwood | Amber drop |
| Brinefolk | Bactrian camel | Saxaul, Myrrh tree | Salt crystal, Wave |
| Duskreaders | Horned viper, Gazelle and oryx, Basilisk | Mirage lily, Mesquite | Moon, Flame |
| Noonfolk | Hyena, Quelea (weaver bird) | Sunflower, Sisal and agave | Sun |
| Boughwalkers | Jaguar, Parrot and macaw, Canopy spinner | Kapok, Cacao | none |
| Shoalfolk | Bull shark, Dugong, Roc, Fiddler crab | Mangrove, Coconut | Wave |
| Swiftborn | Sloth | Olive, Grape vine, Saffron crocus | Hourglass |
| Flinchless | none | Coneflower, Yarrow | Round shield |
| Lanternkin | Firefly | Foxfire | Lantern |
| Stillfaces | none | Lime, Truffle | Mask |
| Twofold | none | Flame of the forest | Moon |
| Bitterbloods | Python, Monitor lizard, Poison frog | Rafflesia, Fever-bark tree | Guild cup |
| Catfolk | Lion, Cougar | Valerian | Moon, Eye |

**Name styles.** The name style of each race (section 2). They are a first assignment, by
judgement from the entries of races-basis.md: Common for the human races and the races
that are their kin or live among them, Exotic for the Elves and the races of the forest,
the water and the gods, Dark for the Orcs and the races of harsh land, night and poison.
The earlier project gave the Elves the exotic names, the Orcs the dark ones and the
Dwarves and Halflings the common ones, and that is kept.

| Name style | Races | Read from |
|---|---|---|
| Common | Northmen, Midlanders, Saltroad folk, Sunlanders, Grass riders, Rainkeepers, Canal folk | The human races. The common model is the only human one |
| | Dwarves, Halflings, Gnomes | As in the earlier project. Halflings are small cousins of the humans, and Gnomes are kin of the Dwarves |
| | Hoarkin | Cousins of the humans who live beside the Northmen |
| | Swiftborn, Flinchless, Lanternkin | Made or shaped in the realms of humans, and living in their provinces, legions and towns |
| Exotic | Elves | As in the earlier project |
| | Amberbloods, Boughwalkers, Stillfaces | Peoples of the forest: a compact with the old forest, the canopy of the rain forest, a speech of scent |
| | Shoalfolk | A people of the shallows |
| | Noonfolk, Twofold, Catfolk | Peoples of the sun and of the gods |
| Dark | Orcs | As in the earlier project |
| | Hearthbloods, Widegaze, Brinefolk | Peoples of harsh land: the tundra, the cold steppe, the cold desert |
| | Duskreaders | A people of the night |
| | Bitterbloods | A people of poison |

**Grown ages and lifespans.** The age at which a person of the race is fully grown and
the age it lives to, in the years of the race (section 7, "The two ages"). The seven human
races, the Widegaze and the Shoalfolk have 18 and 60. The lifespans are those of
[races-basis.md](races-basis.md), and so are the grown ages of the Orcs and the Swiftborn.
The other grown ages are judgement. The last two columns are the age of the race at a
human age of 30 and of 70, rounded.

| Race | Grown age | Lifespan | A human of 30 | A human of 70 |
|---|---|---|---|---|
| Elves | 80 | 550 | 214 | 662 |
| Dwarves | 40 | 250 | 100 | 300 |
| Halflings | 22 | 90 | 41 | 106 |
| Gnomes | 35 | 200 | 82 | 239 |
| Orcs | 12 | 45 | 21 | 53 |
| Hoarkin | 20 | 100 | 43 | 119 |
| Hearthbloods | 15 | 45 | 24 | 52 |
| Amberbloods | 20 | 110 | 46 | 131 |
| Brinefolk | 18 | 70 | 33 | 82 |
| Duskreaders | 18 | 65 | 31 | 76 |
| Noonfolk | 18 | 70 | 33 | 82 |
| Boughwalkers | 18 | 65 | 31 | 76 |
| Swiftborn | 7 | 30 | 14 | 35 |
| Flinchless | 16 | 50 | 26 | 58 |
| Lanternkin | 18 | 70 | 33 | 82 |
| Stillfaces | 18 | 75 | 34 | 89 |
| Twofold | 18 | 65 | 31 | 76 |
| Bitterbloods | 18 | 55 | 29 | 64 |
| Catfolk | 18 | 65 | 31 | 76 |

**Heights, builds and leanings.** The height of a grown man in cm, the build in kg per
square metre of the height, and how the race leans the abilities, the facets and the
convictions of its persons (section 10). An ability, a facet or a conviction that is not
named is not moved. A race that names no height has 172 cm, and one that names no build
23. The numbers are judgement. The height and the build are read from the line "Looks"
and the part "Appearance" of the entry of the race in [races-basis.md](races-basis.md),
the abilities and the facets from its hidden trait and how that shapes its way of life,
and the convictions from the parts "Way of life" and "Factions".

| Race | Height | Build | Abilities | Facets | Convictions |
|---|---|---|---|---|---|
| Northmen | 180 | 25 |  |  | Freedom +15, Law +10 |
| Midlanders | 173 | 23.5 |  |  | Faith +10, Family +10, Tradition +5 |
| Saltroad folk | 175 | 21.5 |  |  | Wealth +15, Family +10, Knowledge +10, Faith +5 |
| Sunlanders | 176 | 22.5 |  |  | Family +15, Tradition +15 |
| Grass riders | 167 | 25 |  |  | Power +15, Law +10, Freedom +10 |
| Rainkeepers | 167 | 21.5 |  |  | Tradition +20, Faith +15, Freedom −15, Nature +10 |
| Canal folk | 169 | 22 |  |  | Knowledge +20, Family +15, Law +10, Tradition +10 |
| Elves | 195 | 20.5 | Attunement +2, Dexterity +1, Wits +1, Beauty +1, Might −1 | Temper −15, Seriousness +10, Honesty +10, Boldness −10 | Nature +20, Tradition +20, Law +10, Wealth −10 |
| Dwarves | 130 | 38 | Endurance +2, Might +1, Dexterity +1, Agility −2 | Discipline +15, Honesty +15, Greed +10, Seriousness +10 | Law +20, Wealth +15, Family +15, Tradition +15 |
| Halflings | 100 | 27 | Might −3, Dexterity +2, Agility +1 | Sociability +15, Boldness −10, Discipline +5 | Pleasures +20, Power −15, Freedom +10, Family +10 |
| Gnomes | 92 | 21 | Might −3, Dexterity +3, Wits +2, Magic −1 | Curiosity +20, Seriousness −15, Discipline +10 | Knowledge +20, Faith −15 |
| Orcs | 198 | 28 | Might +3, Endurance +1, Dexterity −1 | Boldness +15, Temper +10, Honesty +10, Greed −10 | Power +20, Wealth −15, Family +10, Tradition +10 |
| Hoarkin | 162 | 27 | Endurance +2, Agility −1 | Temper −15, Discipline +10 | Family +10, Law +10, Tradition +10 |
| Hearthbloods | 172 | 28 | Might +2, Endurance +1 | Sociability +15, Compassion +15 | Pleasures +20, Family +10 |
| Widegaze | 183 | 21 | Insight +3, Dexterity −2 | Honesty +20, Boldness −10 | Law +15, Freedom +10 |
| Amberbloods | 172 | 25.5 | Endurance +2, Attunement +2 | Temper −10, Compassion +10, Seriousness +5 | Nature +20, Tradition +15, Family +10 |
| Brinefolk | 170 | 21 | Endurance +1 | Honesty +15, Discipline +10 | Wealth +15, Law +15 |
| Duskreaders | 164 | 20.5 | Insight +2, Might −1 | Sociability −15, Seriousness +10 | Faith +15, Knowledge +15, Tradition +10 |
| Noonfolk | 185 | 21.5 | Endurance +2, Might +1 | Discipline +10, Temper −10, Greed −10 | Law +15, Wealth +10, Pleasures −15 |
| Boughwalkers | 165 | 19.5 | Agility +3, Insight +1, Attunement +1, Might −1 | Boldness +10, Curiosity +10 | Nature +20, Family +10 |
| Shoalfolk | 170 | 23 | Endurance +2, Agility +1 | Boldness +15, Sociability +5 | Freedom +15, Family +10, Nature +10 |
| Swiftborn | 155 | 21 | Agility +3, Wits +1, Might −1 | Sociability +15, Seriousness −15, Boldness +10, Curiosity +10 | Pleasures +20, Freedom +10, Tradition −10 |
| Flinchless | 182 | 25 | Endurance +3, Might +1, Dexterity −1 | Discipline +20, Boldness +15, Seriousness +10 | Law +15, Knowledge +15 |
| Lanternkin | 163 | 20 | Magic +2, Might −1, Endurance −1 | Honesty +15, Discipline +10 | Law +15, Wealth +15, Family +10 |
| Stillfaces | 170 | 25 | Insight +3, Attunement +1, Presence −1 | Honesty +20, Temper −10 | Pleasures +10, Tradition +10, Knowledge −10 |
| Twofold | 170 | 22 | Beauty +1, Insight +1 | Compassion +10, Sociability +10 | Family +20, Tradition +15, Faith +10 |
| Bitterbloods | 170 | 21.5 | Endurance +2, Wits +1 | Sociability −15, Discipline +10, Curiosity +10 | Knowledge +15, Law +10 |
| Catfolk | 172 | 22 | Agility +2, Insight +2 | Curiosity +10, Honesty +10, Sociability −10 | Faith +15, Law +10, Freedom +10 |

**How common.** `common` is 2.5 to 4 for the human races, 4 for Elves, 7 for Dwarves,
2 for Halflings, 1.75 for Orcs, 1 for Gnomes, 1.8 for Catfolk, and 1 or 0.5 for the other
races: 1 when it has a homeland of its own,
0.5 when it lives scattered among others or is rare by its nature.

Between them, the seven human races live in every biome but the Volcano and at every height between
them, and the Dwarves live on the Volcano from 200 m and up, so only a Volcano hamlet below
200 m is without a race by the plain shares. A hamlet can still hold nobody, when none of the seven
races of its kingdom lives on it (section 3.4). In Ice & snow there are Northmen, Hoarkin and Hearthbloods, and
dwarves from 200 m and up.

---

## Appendix B. Source material

What exists on the society outside this document. None of it is binding: a rule is decided
when it stands in sections 1 to 9.

| Document | What it holds | Used by |
|---|---|---|
| [adding-a-race.md](adding-a-race.md) | The steps to add a race to the reference data | Section 2 |
| [races-basis.md](races-basis.md) | The 28 races of the default list. Each entry has a description, a history, the biomes, the vocations and the factions of the race. Also the measured shares per race | Sections 2, 3.3, 4, 8, 9, Appendix A |
| [races-and-worldbuilding.md](races-and-worldbuilding.md) | The framework the new races of the proposal were built with | Section 2 |
| [map-generation-research.md](map-generation-research.md) §10.7 | Why the race and potential population rules are as they are, and what was weighed against them | Sections 2, 3 |
| [research/races.md](research/races.md) | 41 race archetypes from RPGs, fantasy settings and strategy games, and the habitat weights of the first default list of 23 races. The classic races and the Catfolk keep their weights from it. The races that were left out are still described there | Section 2, Appendix A |
| [archive/human-races.md](archive/human-races.md) | An earlier candidate list in which every race looks like a regular human or nearly so. Not adopted | Section 2 |
| [research/factions.md](research/factions.md) | Faction archetypes, their axes and relations, and a design note | Section 4 |
| [research/faction-generation.md](research/faction-generation.md) | How generators and games compute the kind of ruler of a land, and the scholarship on what decides a ruler, an opposition and guilds | Section 4 |
| [plans/kingdom-factions.md](plans/kingdom-factions.md) | The plan behind the factions of a kingdom: the proposal, its test on 1,154 kingdoms, what was weighed and what changed when it was implemented | Section 4 |
| [plans/cities-and-towns.md](plans/cities-and-towns.md) | The plan behind the cities and towns of a kingdom: what a kingdom knows when they are made, the rule, its measurement on 676 kingdoms and what was weighed | Section 5.2 |
| [research/settlement-siting.md](research/settlement-siting.md) §2.6, §2.7 and §6.7 | The rank-size rule and the urban shares of medieval Europe. A map note: it uses the names of an earlier prototype | Section 5.2 |
| [research/vocations.md](research/vocations.md) | 51 vocations with their lore, resources, biomes, races and factions, the proposals for new resources, and a design note | Section 8 |
| [research/heraldry-coat-of-arms-generation.md](research/heraldry-coat-of-arms-generation.md) | How coats of arms could be generated for factions, cities, towns and families: the parts of a coat, its rules, where the charges come from, and a proposal | Sections 4.11, 8.1 |
| [tools-basis.md](tools-basis.md) | 146 real tools for the 51 vocations, each with a sourced description, lore and the fitting vocations. The default tool list is built from it: its names, its order and its fitting vocations | Sections 8.1, 9 |
| [research/portrait-components.md](research/portrait-components.md) | Lists of hairstyles, outfits, colors, race markers and accessories for portraits, each with its sources. The six default lists of the portrait components are built from it (section 9.6). Written for the 32 races of the first version of races-basis.md and extended for the Catfolk: it still covers the five that were left out | Section 9 |
| [NameGenerator-Reuse.md](NameGenerator-Reuse.md) | The person-name generator, ported from an earlier project | Section 7 |
| [city-and-town-names.md](city-and-town-names.md) | 50 invented city and town names for each of the 28 default races, with what the names of each race are built from. Material: no rule reads it, and the word lists of section 5.3 are built from its notes | Section 5.3 |
| [research/city-and-town-naming.md](research/city-and-town-naming.md) | How settlement names are built in real place-names, in fantasy literature and in generators and games, and the rule it proposed for this generator | Section 5.3 |
| [RegionNameGenerator-Reuse.md](RegionNameGenerator-Reuse.md) | The kingdom-name generator of the same project: the original, its defects and the corrected form that was ported | Section 4.10 |
