# Plan: the belief system

Status: implemented 2026-12-12, in its first three steps: the lists, the beliefs and who
holds one. The rules are [society-generation.md](../society-generation.md) section 11,
with what was measured. The map demo shows the beliefs (step 5). The readers of step 4 are
not built, and the start demo shows no belief. The
part "What the notes say" is the user's. From "The idea in short" on the plan is kept as it
was proposed, before the rulings: "Rulings" and "As built" say where the rules differ.

## Rulings

On 2026-12-12 the user ruled on the open items, by their numbers under "Open":

1. There is **one God**. The user changed the text of the conviction Faith to "God is real
   and is watching."
2. The concept is named **Belief**.
3. The aspects are **the 40 merged**, with room for other wordings of each.
4. The words of today in the texts and the word lists are **left for now**.
5. The place of origin: **the middle way**. The belief coins the name of its holy place,
   and an authored text can use the real names.
6. A square of **6 by 6** kingdoms is fine.
7. A person holds **one belief at most**.
8. and 9. The belief is kept **a bit personal for now**: no belief of a race, and no belief
   a ruler favours.
10. **Temples and shrines are placed in cities and towns.**

Items 11 (history) and 12 (a belief no one holds) were not ruled on and stay open.

## As built

Where the rules of section 11 differ from the proposal below:

- **40 aspects in eight groups.** The group Weather is part of Land. Courage is a wording
  of Honor, Animals of Wilderness, The Forests of Nature, The Mountains and The Caves of
  The Earth, The Volcanoes of The Elements. The pair The Ice and The Volcanoes is gone,
  and The Earth and The Winds are opposites.
- **The wordings** of an aspect are used in the names: "the Way of Forgiveness" is a
  belief of Mercy.
- **An aspect of a land begins only where its land is.** A draw that finds no fitting
  aspect makes no belief, so a square can hold fewer than it draws. As first built, a
  square with as many draws as aspects took them all whatever the land.
- **The aspects are dealt out to the squares of a block**, 4 or 5 to each, and not placed
  by two hashes each: a square always has aspects to draw from.
- **No founding race factor** on the belief of a household (ruling 8). The founding race
  gives the names only. The seat factor is kept.
- **A faction of another type holds no belief** (ruling 9).
- **Temples and shrines** are built as `Settlement.Temples`, from the households of the
  place (ruling 10). The holy place stands at the wonder of the kingdom of origin, or in
  one of its cities or towns.
- **The body words of a Mystery** are Mystery, Faith, Vigil, Presence, Revelation and
  Calling: Temple, Veil and Flame are a holy place and two symbols.
- **A founder is checked** against the barred words and drawn again: the name model gave a
  founder the name of a god of the real world in the first run.
- **The name of the holy place** is drawn with the site classes of the land, never Shrine,
  Fort or Farm: the place words of the class Shrine are the words ruling 4 leaves alone.
- **The adjective of a founder** keeps a name on -an or -en as it stands.
- **The color** is drawn evenly from the list. There are no title, byname and short name
  lists beyond what section 11.7 gives.
- **The conviction of an aspect** is in the list and is read by nothing.
- **A belief is `internal set`** on a faction, a household and a person: it is laid on by
  `BeliefRules` in the stage that makes the entity, after the rule that makes it.
- **A kingdom no belief reaches** takes the nearest of its square and the eight around it,
  at its strength · the far presence (0.1), not at the share the least jitter gives.
- **The founding race** has the weight (leaning, at least 0, + 0.25) · (frequency in the
  biome + 0.02), so every race can found one.
- **An opposition under a ruler of another type, and a lesser faction,** take a belief no
  faction of the kingdom holds yet, else any, by share.
- **A name** of more than 36 characters falls back to the first pattern and then to the
  symbol; it is not drawn again at 32.
- **The head** is the Voice, the Warden or the Chair by the bent, and **the byname** is
  that of the aspect, or the Godless for a Doctrine.
- **The coat of arms** (society-generation.md section 4.11, built later) reads the belief
  of a ruling faction of the type Belief: its symbol is a candidate figure. It is no
  step 4 reader.
- **The hash purposes** are 0x4f01 and 0x4f03 to 0x4f08. 0x4f02 is not used.
- **The glyphs** of the aspects are not drawn.

Not built: step 4 (the conviction of an aspect on a person, the ground Faith, the fit of
the type Belief, the names of kingdoms and settlements), and the start demo of step 5.

**The map demo** (step 5) has a layer Beliefs: the land of every kingdom in the color of
its largest belief, stronger with its share, or one belief alone, which shows its reach.
A belief is picked from those of the kingdom that was clicked last: the world has no list
of all beliefs. The text under the pointer lists the beliefs of the kingdom at every stage,
and the belief of a faction, a household and a person and the temples of a city or a town
once the kingdom has them. The layer is `MapLayers.Beliefs` and `MapLayers.Belief`, drawn
by `MapRenderer.Beliefs.cs`. Two beliefs can have the same color of the 24: the map does
not tell them apart, the names do.

## What was asked

On 2026-12-12 the user asked to write the section "Belief System" of
[braindump.md](../../braindump.md) into a document of this repo, with ideas for how it
fits and how it can be built, and with the naming scheme extended. The notes of the
braindump are not decided, and neither is this plan.

Three documents wait for it:

- [society-generation.md](../society-generation.md) section 4.1: a faction of the type
  Belief rests on "belief (not a concept of the readme yet)", and section 4.8 lists as
  open that such a faction has no faith to believe in.
- [kingdom-factions.md](kingdom-factions.md), open items 5 (Belief) and 6 (factions that
  cross kingdoms).
- [person-stats.md](person-stats.md), [player-start.md](player-start.md) and
  [bravais-lattice.md](bravais-lattice.md): a row "Faith" that waits for the belief system.

A section without a document is a section of society-generation.md.

## What the notes say

1. **Words.** Temple, shrine, altar, faith and belief are used. Church and religion are
   not, and neither is any name of a faith or a god of the real world, living or dead:
   no Islam, Hindu, Thor, Athena or Zeus.
2. **More an ideology than a religion.** A belief holds one aspect of the nature of God
   above all else and sees it as the only one that matters. The other aspects are lesser
   to it, or nothing.
3. **One God, many beliefs.** Every belief is about the same God, who has many aspects.
   Each belief alone has one God; the beliefs together look like many gods.
4. **Practice or nature.** Some beliefs are about how people are to live, others about
   what God is. At the far end a belief is ideology or politics only, and could be taken
   for having no god at all.
5. **Conflict.** Two beliefs do not exclude each other, but they are often in conflict.
6. **Focuses.** 72 examples, from Justice to The Ice (the list is under "The aspects").
7. **Names.** The name of a belief takes from its focus, from the name of its founder or
   from its place of origin: a city, a kingdom, a temple, a cave or a wonder near by.
8. **Reach.** A belief does not span the world. It is local to a region of kingdoms, and
   it need not be the largest belief anywhere.

## The idea in short

A **belief** is one **aspect** of God held above the others, with a **bent** that says
whether it is about God or about people. It has a **kingdom of origin**, a **founder**, a
**holy place** and a **reach** of a few kingdoms around its origin. Where it reaches, it
has a **share**: how much of the kingdom it could hold.

A belief is not a faction. A faction lives in one kingdom (the readme), and a belief
crosses the borders. A faction of the type Belief *holds* a belief, and so does a
household and a person. That answers item 6 of kingdom-factions.md for the faiths, and
only for them: the same belief can rule a temple state in one kingdom, be a sect in the
next and an order in a third, and the three are tied by nothing but the belief.

The hard part is the reach. No rule of the Planned stage reads another kingdom, and a
kingdom must come out the same whichever kingdom was generated first. So a belief is made
the way a Field and a Sited kingdom are: it is a pure function of the foundation that can
be worked out for any place at any time, and it has no stage.

## Words

| Use | Do not use |
|---|---|
| Belief, faith, temple, shrine, altar | Church, religion |
| Proposed: rite, vow, priest, high priest, seer, pilgrim, holy place, tithe, heresy, blessing, the faithful | Proposed: cathedral, abbey, monastery, parish, bishop, christen, and every word that belongs to one faith of the real world: mosque, synagogue, pope, saint, gospel |
| God, or a name a belief gives God under its aspect ("the Even Scale") | The name of any god, faith, order or holy book of the real world, living or dead |

The first row is the user's. The second is a proposal that follows from it.

**The concept is named Belief.** The other documents already call it that. Two names stay
apart from it:

- **Faith** is the conviction (section 10): how strongly a person holds that God is real.
  The belief says *which*, the conviction says *how much*.
- **Belief** is also a type of faction (`FactionType.Belief`). "A faction of the type
  Belief holds a belief" reads well enough. If it does not, Creed is the next best name
  for the concept.

**One God or many** is to be settled before any text is written. The notes say "God" and
"the Gods" both. This plan reads them as one God with many aspects, and writes God
without a name. The texts of today say otherwise: the conviction Faith is "The gods are
real and watching", and the lore of a few vocations speaks of "the gods".

**Words in the texts of today.** The reference data was written before the rule, and it
uses words of the second column. They are counted here and not changed:

| Where | Words |
|---|---|
| `model/static/Vocation.cs` | monastery 5, church 3, parish 3, bishop 2, christen, cathedral, abbey |
| `model/static/Tool.cs` and [tools-basis.md](../tools-basis.md) | cathedral, church, parish, bishop, abbey |
| `model/static/Resource.cs` | church, bishop, abbey |
| `SettlementNameLexicons` | The place words of the class Shrine: minster, kirk, Abbey, Priory, and words of real tongues (Sidi, Zawiyat, Debre, Khiid, Ovoo, koil, si, miao) |
| `KingdomNameGenerator` | Real peoples and realms among the middles, which section 4.10 already lists as open |

The first three are texts: no rule reads them, and changing them changes no world. The
last two are word lists: a changed word changes the names of every world.

## The belief

What a belief holds. All of it is derived data.

| Fact | Meaning |
|---|---|
| Identity | The square of kingdoms it is drawn in and a slot (see "The reach") |
| Aspect | The aspect of God it holds above the others: one value of the list of aspects |
| Bent | Mystery, Practice or Doctrine |
| Kingdom of origin | The coordinate of a kingdom. The belief began there |
| Reach | How far it is found, in kingdoms from its origin: 2 to 5 |
| Strength | 0.5 to 1: how firmly it holds the land it reaches |
| Founding race | The race of its founder. It gives the name style and the tongue of the names |
| Founder | A given name, from the name generator |
| Holy place | Its kind (temple, shrine, cave, grove, spring, peak) and its name |
| Names | Its name, its short name, the name of its faithful and the title of its head (see "Names") |
| Color | One color of the list of colors (section 9.1), for banners and robes |

### The bent

Point 4 of the notes as a list of three, `BeliefBent`:

| Bent | What the belief is about | How it shows |
|---|---|---|
| **Mystery** | What God is | Temples, rites, seers. Its quarrels are about the nature of God |
| **Practice** | How a person is to live | Rules, vows, fasts, teachers. God is honoured by what one does |
| **Doctrine** | How people are to be ordered | Halls and schools more than temples. God is a word for the idea, or is not spoken of. It could be taken for a party |

The bent is drawn by weight, and the group of the aspect gives the weights: an aspect of
the heavens is mostly a Mystery, an aspect of the bonds between people mostly a Practice
or a Doctrine.

### The aspects

The 72 focuses of the notes become the first cut of a list of the reference data,
`Aspect`. They are grouped here by what they are about. The group gives an aspect its
defaults: the conviction it stands for, the kind of its holy place and the land its
beliefs begin in.

| Group | Aspects | Conviction | Holy place | Begins more often where |
|---|---|---|---|---|
| Virtue | Justice, Honor, Courage, Wisdom, Love, Compassion, Mercy, Forgiveness, Patience, Humility, Selflessness, Sacrifice | Law for Justice, Power for Honor and Courage, Knowledge for Wisdom, else Family | temple | anywhere |
| Bond | Duty, Loyalty, Faithfulness, Obedience, Family, Community, Society, Civilization, Order | Law, Tradition for Duty and Loyalty, Family for Family | temple | high Prosperity |
| Devotion | Piety, Devotion, Worship, Prayer, Meditation, Contemplation, Asceticism, Mysticism | Faith | shrine, cave | low Prosperity |
| Worldly | Knowledge, Magic, Pleasure, Sensuality, Wealth, Fertility, Procreation | Knowledge, Wealth, Pleasures, Family, each by its name | temple | high Prosperity; Magic where the Supernatural field is high |
| Course | Time, Space, Life, Death, Transformation, Change, Creation | Tradition for Time and Death, Freedom for Change and Transformation | cave, temple | anywhere |
| Living world | Nature, Wilderness, Animals, Plants, Elements, Weather, Seasons | Nature | grove | few ocean seeds, low Prosperity |
| Heavens | The Sun, The Moon, The Stars, The Planets, The Universe, The Divine, The Sky | Faith | peak | dry land, high land |
| Land | The Ocean, The Earth, The Mountains, The Rivers, The Forests, The Deserts, The Plains, The Tundra, The Swamps, The Caves, The Volcanoes | Nature | by the aspect: spring, peak, cave, grove | the land of the aspect: see below |
| Weather | The Winds, The Rain, The Snow, The Ice | Nature, Freedom for The Winds | peak, spring | cold for The Snow and The Ice, wet for The Rain |

An aspect holds:

| Fact | Meaning |
|---|---|
| Group | One of the nine above |
| Description and lore | As every value of the reference data: what a picture or a text is made from |
| Conviction | The conviction a person of this belief holds more than others, as the type of a faction stands for one (section 10) |
| Opposite | The aspect it stands against, where it has one |
| Land | What the kingdom of origin must be like, as weights |
| Words | Its words for the names: see "Names" |

**Opposites.** Some aspects stand against each other, and a belief of one is opposed to a
belief of the other: Life and Death, Order and Change, Justice and Mercy, Asceticism and
Pleasure, Civilization and Wilderness, The Sun and The Moon, Knowledge and Mysticism,
Wealth and Humility, Duty and Love, The Ocean and The Deserts, The Ice and The Volcanoes.

**To weigh about the list:**

- **It is long, and some entries are one aspect twice.** Piety, Devotion, Worship and
  Prayer; Meditation and Contemplation; Fertility and Procreation; Pleasure and
  Sensuality; Transformation and Change; Community and Society; Compassion, Mercy and
  Forgiveness; Loyalty and Faithfulness; Weather beside The Winds, The Rain and The Snow.
  A list of about 40 would keep every idea, and every aspect needs a description, a lore
  and words of its own.
- **The group Devotion is a way to believe, not an aspect of God.** Prayer and Asceticism
  say what the faithful do. They could be read as the bent Practice of another aspect.
  They are kept as aspects here, because the notes list them: "God is the one who is
  prayed to" is a belief.
- **The Divine** is the belief that will not choose: it holds every aspect, and so it is a
  heresy to each of the others. One entry of the list, and a good one.
- **Names that are taken.** Compassion is a facet, Magic an ability, and Family, Wealth,
  Knowledge and Nature are convictions. An aspect of the same name is tied to them on
  purpose, but a text must say which is meant.

### The relation of two beliefs

Point 5 of the notes. The relation is a function of the two beliefs and is not stored:

| Relation | When | Meaning |
|---|---|---|
| **Opposed** | Their aspects are opposites | Each is what the other denies |
| **Rival** | Their aspects are of one group | They claim the same ground, and each calls the other a half truth |
| **Indifferent** | Otherwise | They share a town without much notice |

No relation excludes the other belief: a person can keep the rites of two, and a town can
hold a temple of each. A Doctrine is a rival to every Doctrine, whatever its aspect: two
ideas of how to order people cannot both order them.

## The reach

Stage: none. A belief needs the foundation only.

| Parameter | Default |
|---|---|
| Belief square | 6 kingdoms by 6 |
| Beliefs in a square | 2 to 4 |
| Reach | 2 to 5 kingdoms |
| Strength | 0.5 to 1 |
| Aspect spacing | 3 squares |
| Share jitter | 0.4 |
| Unbound weight | 0.5 |

**The squares.** The kingdoms are a grid, and the grid is cut into squares of 6 by 6
kingdoms. Each square draws its beliefs from a hash of the seed and the coordinate of the
square: how many, and for each its kingdom of origin (one of the 36), its reach, its
strength, its aspect and its bent. The identity of a belief is its square and its slot.
With 3 beliefs in a square, the world has one belief for every 12 kingdoms.

**The aspect** is drawn by weight from the aspects that are allowed in the square and fit
the land of the kingdom of origin. Both are read without a stage:

- **Allowed** is the rule that keeps two wonders of one type apart (map-generation.md
  section 20.3), one level up: an aspect is allowed in one square of every 3 by 3, by a
  hash of its index. The origins of two beliefs of one aspect are then 13 kingdoms apart
  or more, which is more than two reaches, so no belief meets its own aspect under
  another name. A square has 8 aspects to choose from in the mean.
- **The land** is what a Sited kingdom and the Fields say: the shares of the elevation
  types of its county cells, its ocean seeds, and the Initial Temperature, the
  Precipitation, the Prosperity and the Supernatural field at its site. The Mountains
  begin in a kingdom of mountain counties, The Ocean in one with ocean seeds, The Ice in
  the cold, The Deserts where it is hot and dry, Magic and Mysticism where the
  Supernatural field is high. An aspect of no land fits everywhere.

**The founding race** is drawn by weight from the races: the leaning of the race to the
type Belief (`FactionLeaning`, Appendix A) times its frequency in the biome that the two
climate fields give at the site of the kingdom of origin (section 3.2). So a faith of the
ice is founded by a people of the ice, and the Midlanders found more faiths than the Orcs.

**The share of a belief in a kingdom.** A kingdom finds its beliefs by walking the squares
within the largest reach of its own square: 9 squares at the defaults, about 27 beliefs,
with nothing to generate.

```
d            = the distance from the site of the kingdom to the site of the kingdom of origin, in kingdoms
presence(b)  = strength(b) · max(0, 1 − (d / reach(b))²) · (1 − jitter + 2 · jitter · u)
               u = toUnit(a hash of the seed, the belief and the kingdom)
share(b)     = presence(b) / (the sum of the presences of the kingdom + the unbound weight)
unbound      = the unbound weight / the same sum
```

- The sites are Sited, so the distance needs no stage. The jitter makes the edge of a
  reach ragged, so the land of a belief is not a circle.
- **Unbound** is the share that holds no belief. With several beliefs and the unbound in
  every kingdom, no belief need be the largest anywhere: point 8 of the notes.
- A reach of 2 to 5 kingdoms covers 12 to 78 kingdoms. At one belief for 12 kingdoms a
  kingdom would hold about 3 beliefs. This is to be measured.
- **A kingdom no belief reaches** takes the belief with the nearest origin, at the share
  the least jitter gives. So every faction of the type Belief has a belief to hold.

**What was weighed against it.**

- **A belief that spreads from kingdom to kingdom**, by the roads or by the borders. It
  would follow the land and the trade, and it reads the kingdoms around it, in a chain
  with no end. The travel network is Settled, which is too late for the factions.
- **A noise map for each aspect**, like a Field. It is as cheap and has no origin, so it
  has no founder, no holy place and nothing to make a pilgrimage to.
- **A belief for each kingdom.** It breaks point 8 of the notes.

## Where a belief shows

In the order of the stages. Each row only adds to a kingdom.

| Stage | What is added | Rule in short |
|---|---|---|
| none | The beliefs of the world and their shares in a kingdom | "The reach" |
| Planned | `Kingdom.Beliefs`: the beliefs that reach the kingdom, with their shares | The same, written onto the kingdom |
| Planned | The belief of a faction of the type Belief | Below |
| Planned | The holy place, in the kingdom of origin | Below |
| Housed | The belief of a household, or none | Below |
| Peopled | The belief of a person, or none | Below |

### The factions

- **A ruling faction of the type Belief** (a temple state) holds one belief of the
  kingdom, drawn by share squared: the largest most often.
- **An opposition of the type Belief** (a sect or an order) holds a belief that is not
  the ruler's where the ruler is of the type Belief too: one Opposed to it where the
  kingdom has one, else a Rival, else any. Under another kind of ruler it is drawn by
  share.
- **An order among the lesser factions** is drawn by share, and not the belief of the
  ruler or the opposition where the kingdom has another.
- A faction of another type holds no belief as a faction. Its households hold what they
  hold.
- **A new ground for an opposition** follows from it: Faith, beside the five of
  `OppositionGround`. Two beliefs that are Opposed, both with a large share in one
  kingdom, are a tension of their own (section 4.5). That changes which kingdoms have an
  opposition, so it is a later step.

### The holy place

The holy place of a belief is in its kingdom of origin. It is told, not shaped, as a
wonder is: it is laid onto what the Planned kingdom already has, and it renames nothing.

1. The wonder of the kingdom, where it holds one. A wonder has no name of its own yet
   (map-generation.md section 20.4): here it gets one.
2. Else the seat of a faction of the type Belief that holds this belief.
3. Else the Prospect on show with the highest Supernatural field at its site.

A holy place on a Prospect is a temple or a shrine *at* the settlement, and the
settlement keeps its name: "the Shrine of Senn Valor stands above Melrenne". The reason
`pilgrimage` of the start demo ([player-start.md](player-start.md)) then has somewhere to
go: today it sends the player to the seats of the factions of the type Belief.

A kingdom knows without a stage whether a belief begins in it, so finding the holy place
reads no other kingdom.

### Households and persons

| Parameter | Default |
|---|---|
| Founding race factor | 2 |
| Seat factor | 2 |
| Family keeps the belief | 0.85 |

```
weight(none) = unbound
weight(b)    = share(b) · (founding race factor, for a household of the founding race of b)
                        · (seat factor, in a settlement where a faction that holds b has its seat)
```

- A household of a faction of the type Belief holds the belief of its faction.
- The head of a household holds the belief of the household. Each other person of the
  family holds it in 85 cases of 100, and draws as a household does in the others. A
  servant draws its own.
- A child below the working age holds the belief of the household.
- **Which and how much are two facts.** The belief of a person says which, the
  conviction Faith how much. A person of low Faith in a household of a Mystery keeps the
  rites and no more. A Doctrine needs no Faith at all.
- **A Priest or a Seer** serves the belief of its household. A person of the vocation
  Priest with no belief is the one case the rule must not give: it draws again without
  "none".

**The convictions.** An aspect stands for a conviction. A person of the belief would hold
it more, by 10, as a household of a faction holds the conviction of its type by 15
(section 10). That changes the stats of every person of every world, so it is the last
step and not the first. Until then the belief of a person is read by nothing.

### What reads the belief later

Each of these changes derived data that exists today, so each is a step of its own, with
its measurements:

- **The fit of the type Belief** (section 4.4) reads the Supernatural field, the mix of
  the races and the poor land. It could read the beliefs: a kingdom near the origin of a
  strong belief is a temple state more often.
- **The name of a kingdom** (section 4.10): a temple state has no words of its own, which
  that section lists as open.
- **The name of a settlement** (section 5.3): the class Shrine reads the seat of a faction
  of the type Belief. It could read the holy place.
- **The wonders**: a wonder inside the reach of a belief whose aspect fits it is holy to
  that belief (a great falls to The Rivers, a ring of stones to The Stars). It needs an
  aspect on some of the 140 types.
- **The looks**: the color of a belief on a priest, an emblem among the accessories.
- **War and strife**, which the braindump holds as its next heading: the relation of two
  beliefs across a border is the first thing in the world that two kingdoms can disagree
  about.

## Names

The notes give three sources for a name: the focus, the founder and the place of origin.
This part builds them out to a scheme. A belief has more than one name, and all of them
come from the same few parts, so they fit together.

### The parts

| Part | From | Examples |
|---|---|---|
| **Aspect** | The name of the aspect | Mercy, the Moon, the Rivers |
| **Epithet** | What the belief calls God under its aspect. 2 to 4 for each aspect, written by hand | the Merciful, the Even Scale, the Last Door, the Unsleeping |
| **Symbol** | The thing the belief is drawn with. One for each aspect, and no two aspects share one | the Open Hand, the Scale, the Lamp, the Tide |
| **Body** | What kind of thing the belief is. A list for each bent | see below |
| **Founder** | A given name from the name generator (section 7), in the name style of the founding race. The sex is drawn | Edrith, Maelis, Vorzak |
| **Place** | The name of the holy place, from the tongue of the founding race (section 5.3) | Bir Sallah, Senn Valor, Khar Nuur |
| **Faithful** | A word for those who hold it. A list, and one or two for each aspect | Keepers, Children, Witnesses, the Sworn |

**The body words** say at a glance what bent a belief has:

| Bent | Body words |
|---|---|
| Mystery | Mystery, Faith, Temple, Vigil, Veil, Witness, Flame |
| Practice | Way, Path, Rule, Rite, Vow, Observance, Discipline |
| Doctrine | Doctrine, Teaching, Measure, Reckoning, Accord, Cause, Charter |

Order and Sect are left out: they are forms of a faction (section 4.2), and Order is an
aspect too. Church, Religion and Cult are left out by the rule of words.

**The symbol is also the emblem.** The icons of the project keep to one object for one
thing in the whole set. If an aspect gets an icon, its symbol is the object, and the list
of symbols must be checked against `Icons/index.html` before it is written.

### The name of a belief

One pattern is drawn by weight. The bent moves the weights: a Mystery is mostly named
for its aspect, a Practice for its founder, a Doctrine for its founder or its place.

| Pattern | Source | Examples |
|---|---|---|
| the *body* of *aspect* | Focus | the Way of Mercy, the Vigil of the Moon, the Doctrine of Order |
| the *body* of *epithet* | Focus | the Faith of the Even Scale, the Mystery of the Last Door |
| the *symbol* | Focus | the Open Hand, the Lamp |
| *founder*'s *body* | Founder | Edrith's Rule, Maelis's Teaching |
| the *founder*-ine *body* | Founder | the Edrithine Rule, the Maelisine Accord |
| the *body* of *place* | Place | the Rite of Bir Sallah, the Reckoning of Khar Nuur |
| the *faithful* of *epithet* or *symbol* | Focus | the Keepers of the Tide, the Children of the Unsleeping |
| a coined word of the founding race | Tongue | Sennavel, Tholgrund |

- The genitive of a founder is the one the name generator already has
  (`NameGenerator.Genitive`).
- The adjective of a founder is its name with -ine, -ite or -an by its last letter:
  Edrithine, Vorzakite, Maelisan. A name the ending does not fit takes the genitive
  pattern.
- A coined word is a bare first part of a tongue that coins (section 5.3): the Elves, the
  Dwarves, the Orcs, the Hoarkin, the Twofold and some of the human races have one. A
  founding race whose tongue does not coin never draws the pattern.
- A name of more than 32 characters is drawn again, as a long surname is.

### The other names of a belief

| Name | Built from | Examples |
|---|---|---|
| **Short name** | The word people say: the symbol, the founder or the place | the Scale, Edrith's, the Rite |
| **The faithful**, one and many | The faithful word, or the adjective of the founder | a Keeper, the Keepers; an Edrithine, the Edrithines |
| **Its head** | A title by the bent, with the epithet or the symbol | the First Keeper, the Voice of the Even Scale, the Warden of the Rule, the Chair of the Accord |
| **Its holy place** | The kind and the place | the Shrine of Senn Valor, the Cave at Bir Sallah |
| **A temple or a shrine in a settlement** | The kind and the epithet, with the settlement | the Temple of the Even Scale at Jarlhavn |
| **What the others call it** | A byname from the symbol or the bent, for a belief that is Opposed or Rival | the Scale-counters, the Tide-fools, the Godless (of a Doctrine) |

A belief is named once, in the tongue of its founding race, and has that name in every
kingdom it reaches. The byname is the one that changes with who speaks.

### The place of origin

The notes name a city, a kingdom, a temple, a cave and a wonder as places a belief can be
named for. Each of them belongs to the kingdom of origin, and its real name exists only
when that kingdom is Planned. Two ways:

- **A. The belief coins the name of its holy place** (proposed). The name is drawn from
  the settlement-name generator with the lexicon of the founding race and one site class:
  Shrine, or the class of the aspect (Haven for The Ocean, Hill for The Mountains, Wood
  for The Forests, Ford for The Rivers). It needs no stage. When the kingdom of origin is
  Planned, the name is laid onto a place of it ("The holy place"). The belief is then
  never named for a city or a kingdom, only for its own holy place.
- **B. The belief reads its Planned kingdom of origin** and takes the name of the capital,
  the kingdom or the wonder. It gives the names the notes ask for. The cost: a kingdom
  can only be Planned with the kingdoms of origin of its beliefs Planned, about 3 of them,
  and each of those is Elevated first, which leaves 23 to 36 kingdoms Detailed (the
  readme, "Kingdom generation stage").

A middle way: A for the Stub, and the real names of B for the authored texts only, which
are written when the player is near and the kingdoms are there anyway.

### Rules for the lists

- **No real name.** No epithet, symbol, body word or byname is the name of a god, a
  faith, an order, a holy book or a holy place of the real world, living or dead, and
  none is a word that only one real faith uses. The lists are written by hand, so the
  rule is kept when they are written, and a test can hold the lists against a list of
  words that are not allowed.
- **A founder is not checked.** It comes from a name model, as the name of a person does.
  A coined place can be a word that means something, as section 5.3 says of its own.
- **Two beliefs can have the same name**, as two kingdoms can. The aspect spacing keeps
  the names of the focus apart, and a founder or a place seldom comes twice.
- **The lists are data.** Once a belief is named, adding, removing or reordering a word
  of a list changes the names of the beliefs of every world, as it does for the kingdoms.
- **No Old, no New and no Reformed.** The world has no history yet (section 5.3). A belief
  that split from another is a later idea.

### Twelve beliefs by hand

Made up to show the scheme. No generator gave them.

| Aspect | Bent | Founding race | Name | The faithful | Its head | Holy place |
|---|---|---|---|---|---|---|
| Justice | Doctrine | Midlanders | the Reckoning of the Even Scale | the Weighers | the Chair of the Reckoning | the Temple of Pont Aure |
| Mercy | Practice | Saltroad folk | the Way of the Open Hand | the Open-handed | the First Giver | the Shrine of Bir Sallah |
| The Moon | Mystery | Elves | the Vigil of the Moon | the Wakeful | the Voice of the Vigil | the Peak of Senn Valor |
| Death | Mystery | Northmen | the Mystery of the Last Door | the Doorkeepers | the First Doorkeeper | the Cave of Hrafnve |
| Duty | Practice | Canal folk | Mingkao's Rule | the Mingkaoan | the Warden of the Rule | the Temple of Tianhai |
| Knowledge | Doctrine | Gnomes | the Fennick Accord | the Accorded | the Chair of the Accord | the Hall at Bezel Landing |
| The Ocean | Mystery | Shoalfolk | the Keepers of the Tide | the Tidekeepers | the First Keeper | the Shrine of Reefhold |
| The Mountains | Practice | Dwarves | Tholgrund | the Tholgrunders | the Warden of the Vow | the Peak of Morr Dun |
| Asceticism | Practice | Grass riders | the Discipline of the Empty Bowl | the Bowl-bearers | the Eldest Bearer | the Cave of Khar Ovoo |
| Order | Doctrine | Orcs | Vorzak's Measure | the Vorzakites | the Hand of the Measure | the Hall of Old Garrison |
| Fertility | Mystery | Rainkeepers | the Faith of the Full Granary | the Sowers | the Mother of the Granary | the Temple of Padmagarh |
| The Divine | Mystery | Sunlanders | the Witness of the Whole | the Witnesses | the Voice of the Whole | the Shrine of Kibidu |

The others call the first the Scale-counters and the tenth the Godless.

## How it could be built

In steps. The first three add data and change nothing that exists, so the reference
hashes of today hold through them.

1. **The lists.** `Aspect`, `AspectGroup`, `BeliefBent` and `BeliefRelation` in
   `model/static`, with the texts and the words of every aspect. A test like `LooksTests`
   holds the list to its rules without a world: every aspect has a group, a symbol of its
   own and epithets, an opposite names its aspect back, and no word is on the list of
   words that are not allowed.
2. **The beliefs.** `Belief` and `BeliefId` in `model`, `WorldGenerator/Beliefs` for the
   squares, the origins and the shares, and `BeliefNameGenerator` in
   `WorldGenerator/Names`. `World` gives a belief by its identity and the beliefs of a
   kingdom, and caches the squares: the cache is dropped by `Trim`. The tests: a belief
   is the same whichever kingdom asks for it, the shares of a kingdom do not depend on
   the order, reference hashes of the beliefs of the default seed, and what is measured
   below.
3. **The holders.** `Kingdom.Beliefs`, `Faction.Belief`, the holy place, `Household.Belief`
   and `Person.Belief`, each written by the stage that makes its entity.
4. **The readers.** The conviction of an aspect on a person, the ground Faith, the fit of
   the type Belief, and the names of kingdoms and settlements. Each changes every world
   and gets its own measurements.
5. **The demos.** A layer of the map demo that colors the kingdoms by the share of one
   belief, as the layer of the races does, and the belief of a household and a person in
   the info text. In the start demo: the home of the player has a belief, and
   `pilgrimage` goes to its holy place.

**The parameters** are a new group of the Parameter Set, `Beliefs`, with a `[Description]`
and a `[Range]` each. **The hash purposes** 0x4f01 to 0x4f08 are free and follow the
numbers of the society: the beliefs of a square, the aspect, the names, the share jitter,
the belief of a faction, of a household and of a person, and the offset of an aspect. They
go into the list of map-generation.md Appendix A.

**The documents**, when it is adopted: the concepts Belief and Aspect in the readme, with
the list of aspects among the reference data; a section of society-generation.md for the
rules, and its sections 4.1, 4.8 and 10 no longer waiting; the rows "Faith" of
person-stats.md, player-start.md and bravais-lattice.md.

**The icons.** `IconTests` holds five lists and the aspects are not one of them. A glyph
group `Aspects` can hold the symbols as they are drawn, and need not hold them all.

**To measure**, on the kingdoms the other rules are measured on:

- How many beliefs reach a kingdom, and how many kingdoms are reached by none.
- The largest share of a kingdom: how often one belief holds more than half.
- How many kingdoms a belief reaches, and how many of them hold a faction of the type
  Belief that holds it.
- How often two Opposed beliefs meet in one kingdom.
- The shares of the aspects and the bents, and whether the land of a belief shows: The
  Ocean on the coasts, The Ice in the cold.
- The names: how many are different, the longest, and the share of each pattern.

## Open

1. **One God or many**, and the text of the conviction Faith.
2. **The name of the concept**: Belief, or Creed.
3. **The list of aspects**: all 72, or about 40 with the doubles merged. Whether the group
   Devotion is aspects or a bent.
4. **The words of today** in the texts of the vocations, the tools and the resources, and
   in the place words of the class Shrine: to be changed or left.
5. **The place of origin**: A, B or the middle way.
6. **The size of a region**: 6 by 6 kingdoms and a reach of 2 to 5 are guesses. A kingdom
   is 128 km, so a belief reaches 250 to 650 km from its origin.
7. **A person of two beliefs.** The notes say two beliefs do not exclude each other. The
   plan gives a person one, or none. A second belief on a person, as the start demo has a
   second vocation, would follow the notes more closely.
8. **A belief of a race.** The founding race gives a belief its names and a factor of 2.
   Whether a people has a belief of its own that goes where the people goes, inside or
   outside the reach, is not weighed.
9. **A ruler and its belief.** Whether a crown, a guild or a horde favours a belief, and
   what it does to the others.
10. **Temples and shrines as places.** A holy place is a name on a hamlet here. A temple
    of a settlement is a text. Neither is an entity.
11. **History.** A belief has a founder and no age. When it began, what it split from and
    what it replaced wait for a calendar.
12. **A belief no one holds.** A dead faith with ruins and no faithful fits the ancient
    wonders. Nothing here gives one.
