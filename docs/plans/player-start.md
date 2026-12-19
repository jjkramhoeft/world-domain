# Plan: the player's character and the start of play

Status: the first cut is built 2026-12-11, as the project `StartDemo`, and changed on
2026-12-12 and 2026-12-13: see "As built" at the end for where it differs from the plan,
and "The changes of 2026-12-12" and "The changes of 2026-12-13" there for what the user
asked for those days. The user ruled that day on the order of the
creation, on how the home of the player is found and on how the player joins its family:
see "Decided". The rest is a reading of the character creation project against this
domain, and a proposal for a demo project to prototype the start of play in. What is
still to rule on is under "Open". Nothing of it is in the readme or the rule documents
yet: the demo is a prototype.

On 2026-12-19 the start demo changed again ([start-demo-changes.md](start-demo-changes.md)):
20 creation points in place of 10, two more reasons (`spoiledBrat` and `earlyInheritance`),
the start in the nearest village of the kingdom (0, 0) in place of its capital, and the
pictures of places made ahead of time. The parts below that say otherwise are marked.

## What was asked

On 2026-12-11 the user asked how the player character creation project could be used in
this domain, with a new demo project in mind to prototype the player's starting
experience.

The source is outside this repo, so the plan carries what it takes from it: "Character
Creation and Stats model for RPGs: Players, NPCs", the readme of the repository
`charactorcreation`, dated 2026-12-05. It is an early draft. It lists what a player
chooses at game creation, in the order the player chooses it, and gives the player 10
creation points (cp) to spend on the choices.

A section without a document is a section of
[society-generation.md](../society-generation.md).

[person-stats.md](person-stats.md) read the same document on 2026-12-10 for the stats of a
person. It took the abilities, the facets, the convictions, the height and the weight, and
it left three parts for phase 2: "Creation points, the reason to be adventuring, the pick
of a portrait". This plan is about those parts.

## Decided

The user decided these on 2026-12-11, after a first version of this plan that let the
player pick its hometown and its family on the map:

1. **The order of the source holds.** The player picks a race, then a sex, an age, a
   weight, a height, a reason to be adventuring, and then its looks.
2. **The player does not choose its hometown or its family.** The game finds them in the
   generated world, within the nearest 1 to 10 kingdoms. The first version of the demo
   takes the best one it finds.
3. **The hometown and the family are kept mostly secret from the player** until later in
   the game. For some reasons to be adventuring the player knows its surname, and perhaps
   the names of others of its family.
4. **Then the abilities**: the player picks them, or adjusts the generated ones. Then it
   adjusts or picks the rest.

The user decided these the same day, on the open questions of the second version:

5. **A rare race has its home further away.** The search goes on until it has kingdoms
   that hold the race, and the program takes longer to find a family.
6. **The player is added to the family as a new child of the head, or as a new sibling.**
   Where it is needed, other members of the family are added as well: a husband for the
   mother of the player where she has none, say.
7. **Where no household fits the reason**, the demo warns that the search will take
   longer and searches 10 kingdoms more. If none is found there either, it ends with an
   error message.
8. **What the player knows at the start** is guessed for each reason, and fixed later.
9. **A playthrough starts at the center**: the kingdom (0, 0).
10. **A child or a sibling only, for now.** Where that is not possible, the demo gives an
    error message. The player as a servant can be worked on later.
11. **The looks are the player's own.** It is a new child, so it picks new looks, and what
    comes after the looks does not limit them.

## The reading in short

The source builds a character from nothing, and has a step "Hometown" and a step "Family"
in the middle of it. Here both exist before the player arrives: a kingdom at the Peopled
stage holds every household and every person of it, each with a vocation, looks and stats.

So the creation has three parts:

1. **Who the player is**: race, sex, age, weight, height, reason and looks. The player
   chooses, and the world is not asked.
2. **Where it comes from**: the game looks through the households of the nearest kingdoms
   for the one that such a person would have come from. This is no step of the player:
   it sees nothing of it, or little.
3. **What it can do, how it acts and what it believes**: the game gives the player the
   stats a person of that household would have, and the player adjusts them.

What the player gets from this that the source cannot give: its family is a `Household`
with real persons. The rival that seized the estate, the lender and the missing parent of
its reason are persons and households of the world, and finding out who they are is play.

## Names

The names of person-stats.md hold. The parts that are new here:

| The source says | Here |
|---|---|
| Character (the player's) | The player, of a playthrough (readme, "Playthrough") |
| Gender | Sex |
| Hometown: region, city, town or village | Kingdom, settlement |
| Family | Household: the home household of the player |
| Profession | Vocation |
| Attribute, value | Ability, conviction |
| Guild | A faction of the type Vocation |
| Reason to be adventuring | Not in the readme yet. This plan calls it the reason |
| Creation points | Not in the readme yet |
| Estate | Not in the domain: a household has a wealth and no property |

The readme decides the names. The two that are missing go into it when the user has ruled
on them, before any of this moves out of a demo project.

## The steps of the creation

In the order of the source. "Prototype" marks what the demo project would hold itself,
because the domain has no place for it.

**Part one: the player chooses.**

| Step | Cost in the source | What it reads here | What is missing |
|---|---|---|---|
| Race | 1 cp human, 2 classic, 3 new | `Race`, the same 28 with the same ids. All are on offer | `Race` has `Human` and no mark for classic or new. Prototype: a table of the five classic races |
| Gender | 1 cp, 2 for the opposite of the player's own | `Sex` | "The player's own" needs something kept between playthroughs. Left out |
| Age | 1 cp teenager or young, 2 adult, 3 middle-aged | `LifeStage`: Teenager 13 to 17, Young 18 to 29, Adult 30 to 44, Middle-aged 45 to 59. The age in years is picked within the stage | The ages are those of the human races for every race. The Twofold, whose sex follows its age, is open in section 10 |
| Weight, height | None | `Race.HeightCm` and `Race.Build`, the factor of a woman, and the spreads of section 10 as the limits | The source lets them move the abilities. The rule here does not |
| Reason to be adventuring | None | Prototype: a list of 16. It says what the home household must be like: see "The reasons" | A list in the reference data, when it is settled |
| Looks | 1 cp for a color that is not of the race | `Looks`. `Race.SkinColors`, `EyeColors`, `HairColors` and `FavouriteColors` are the colors of the race, and the outfits, hairstyles and accessories say who wears them (`WornBy`) | The source has a favourite fabric. Here an outfit stands in its place. An outfit names a wealth and vocations that wear it: they are not read for the player (decision 11), its race, sex and age are |

**Part two: the game finds.** No step of the player.

| Step | What it reads here | What is missing |
|---|---|---|
| Hometown | `Kingdom` and `Settlement` of the household that is found | |
| Family | `Household`: surname, wealth, race, faction and persons. The main profession is the vocation of the head | A color and a coat of arms: the emblems are not generated. No by-work is drawn (section 8) |
| Faction | `Household.Faction` | |

**Part three: the game gives, the player adjusts.**

| Step | Cost in the source | What it reads here | What is missing |
|---|---|---|---|
| Attributes | 1 cp for each +1 | The ten abilities, as section 10 gives them to a person of that race, sex and life stage | |
| Wealth | 1 cp for one level up | `WealthLevel`, from that of the home household and the reason | What the player owns is played data |
| Professions | 1 cp each | `Vocation`. Those on offer fit the wealth of the household (`PersonRules.Fits`) and the tier of its settlement. A vocation trains two abilities, so it moves the sheet | A second vocation is the by-work, which is open |
| Skills | 1 cp each | `Skill` (society-generation.md section 12): those the vocations and the race give, at the grade of the age, and 1 cp a rank bought, up to 6, since 2026-12-14 ([skills.md](skills.md), "The player") | A rank that rises in play |
| Facets | None | The ten facets, as section 10 gives them | |
| Values | None | The ten convictions, as section 10 gives them: with the leanings of the race, the vocation and the faction, and with what the family holds | |
| Faith | None | Nothing: waits for the belief system | Left out |
| Portrait | Pick one of 5, or upload | Authored data. The prototype shows the text a portrait is drawn from: the descriptions of the race, the life stage, the outfit and the colors | No diffusion model is called from this repo |
| Needs, stress, mood, opinions, fame, health | | Played data, phase 2 | Left out |

Two costs of the source need a ruling here:

- A hair or eye color that is not of the race "raises presence by one". That is a +1 on the
  grown Presence, bought with the color.
- Facets and values cost nothing. With a start that the game gives, moving them far could
  cost.

## The player is a new child of a household

Decision 6: the player is added to the family that is found, as a new child of its head
or as a new sibling. How that sits in the model is a proposal:

**The player belongs to the playthrough, not to a kingdom.** It is no `Person` of the
derived data and has no slot in a household. It has what a person has: a given name, a
surname, a race, a sex, an age, a vocation, `Looks` and `Stats`. All of it is played data.

**The playthrough points at a home household by its identity**, and says what the player
is to the head: a child or a sibling. The household of the derived data is as the
generator made it and does not change: the addition is played data laid over it. This
fits what the model already says: the father of a person is null "when he does not live in
the household". The player is a child or a sibling who does not live there any more. That
is what adventuring means.

**The family members that are added are persons of the playthrough too.** A child of the
head needs a father and a mother. Where the household has a head and no husband or wife,
the other parent is added: with a given name, the surname of the household, the other sex
than the head and an age within the ages of section 7, from a stream of the playthrough.
It has no looks and no stats yet. Nobody is added for a sibling of the head: its parents
do not live in the household, as the model has it for any person. The played data says
where a person that is added is. In the demo it is dead, and missing for `missingKin`:
the one who is missing is the parent that is added.

So no derived data is touched, a kingdom can be evicted and made again under the player,
and the reference hashes hold. The household of the derived data and what the playthrough
adds to it are read together wherever the family of the player is shown.

**What the player knows is played data of its own.** The playthrough knows the home
household from the start. The player does not: the playthrough keeps what has been shown
to it, as a set of identities (a household, a person, a settlement, a faction) and of
facts about them (the surname, a given name). Play adds to the set. This is what decision 3
needs, and it is the same thing the rest of the game needs for every person the player
meets: the world is there before the player knows of it.

## The find

Stage: the kingdoms that are searched are taken to Peopled.

The find reads the choices of part one and gives one household and what the player is to
its head. It is a pure function of the foundation, the place the playthrough starts at and
the choices, so the same choices on the same seed find the same family.

The rule, with decisions 5, 7, 9 and 10. The score is a proposal:

```
start       = the kingdom (0, 0)
kingdoms    = the kingdoms that hold the race of the player, within 8 rings of kingdoms
              around the start, ring by ring and the nearest to the start first in a ring
candidates  = the households that are of the race of the player

a candidate fits when
    the player can be a child of its head: the head is at least 16 years older, and a
        head who would be the mother at most 45 years
    or a sibling of its head: at most 10 years older or younger
    and it is what the reason asks for (see "The reasons")

score of a candidate that fits, the highest wins:
    1000 · what the reason prefers, 0 to 1
    + 10 · (40 − the rank of the kingdom)        the nearest kingdom that is searched has rank 0
    + 5 where nobody has to be added to the family but the player
    + 1 for each of the skin, the eye and the hair color of the player that a parent has

first search    the first 10 kingdoms: the best candidate that fits is the home
second search   none fits: a warning that it will take longer, then the next 10 kingdoms,
                or as many as the 8 rings hold
no home         none fits there either: an error message, and the creation ends
```

A tie goes to the nearer kingdom, then to the lower slot of the household, then to a child
before a sibling. For a sibling the parent that is read for the colors is the head, who
has the same parents.

- **A rare race waits longer.** The races of a kingdom are known at the Planned stage, so
  a kingdom without the race is passed by before it is peopled. But it is planned first,
  and a race that few kingdoms hold has many kingdoms planned for each one that is
  searched: 12 kingdoms for the Midlanders on the default seed, 222 for the Shoalfolk. The
  wait is under "As built". The demo says that it is searching and how far out it is.
- **One error for every way to fail.** No kingdom holds the race within the 8 rings,
  no household fits the reason, or the player can be neither a child nor a sibling of any
  head: the message says which.
- The ages are those of section 7, so the player is a person the household rules could
  have drawn.
- The colors are a preference and the last one. A child of the head takes each of its
  colors from its father or its mother (section 9.7), so a family that looks like the
  player is the better find. Decision 11 lets the player look as it chose where no such
  family is found.
- The numbers of the score are first values, for the prototype to try. The demo shows the household
  that was found, its score and the next best, behind a switch: the player is not to see
  it, and whoever tunes the find is.

## The reasons

The source lists 16 reasons, each with a text, whether the family is defined, and what has
become of the estate. Here a reason does three things. It says what the home household
must be like, so it steers the find. It names the other part of its story among the
persons of the world. And it says how much of the home the player knows at the start.

The table is a first reading, to show that the derived data is enough. No row is a rule.
The last column is made up, as decision 8 asks: it is what the demo starts with, and it is
to be fixed later.

| Reason | The find asks for, or prefers | The other part, from the derived data | The player knows at the start |
|---|---|---|---|
| `famine` | Wealth Destitute or Poor. Prefers a hamlet low on food | | Its surname and its hometown |
| `tradition` | The player is the eldest child | | Its surname, and the name of a grandparent |
| `exile` | Any | The guards of the settlement: persons with the vocation Guard | Its surname and its hometown |
| `debt` | Wealth not Destitute: there was something to borrow against | The lender: a rich household of a city of the kingdom, a Merchant | Its surname, and the name of the lender |
| `landless` | The head has an elder child, or the player is a sibling of the head | The heir: that child, or the head | Its surname, and the name of the heir |
| `razed` | Prefers a household of a faction. Played data says the household is dead or scattered | Who gave the order: a faction of the kingdom, the opposition first | Its surname and its hometown |
| `usurped` | The household is of a faction, or Comfortable or Rich | The rival: a household of another faction of the type Family | Its surname, and the surname of the rival |
| `pilgrimage` | Prefers a family high in Faith | The holy places: the seats of the factions of the type Belief | Its surname |
| `journeyman` | The head has a vocation of the sector Craft | The guild: a faction of the type Vocation. The foreign masters: persons of the vocation in other settlements | Its surname, its vocation and its guild |
| `betrothal` | Any: the player is unmarried | The other family: a household of the same race with an unmarried person of the other sex | Its surname, and the surname of the other family |
| `missingKin` | The player is a child of a head without a husband or a wife: the parent that is added is the one who is missing | The name of a town: a settlement down the travel network | Its surname, the name of the one who is missing, and the name of the town |
| `curse` | Any | Whoever can lift it: a Healer, a Priest, a Mage or a Seer of another kingdom | Its surname |
| `amnesia` | Any | | Nothing. Its given name is a guess |
| `orphan` | Prefers a city or a town | | The settlement it grew up in. Not its surname |
| `stolen` | Prefers a kingdom that is not the nearest | Those who raised it: a household of another race, near the start | Nothing of its home. The household that raised it |
| `runaway` | Any | The owner: the head of a Rich household with servants, near the start | Nothing of its home. The name of its owner |
| `spoiledBrat` | Wealth Comfortable or Rich. Prefers Rich, servants, and a child before a sibling. The player is Common at no cost | A servant of the house: the one sent after it | Its surname and its hometown |
| `earlyInheritance` | A child of a head without a husband or a wife, where the parent that is added is the one who died, or a sibling of a head in a household with no parent. No drop of wealth | The scribe, or else the priest, of the hometown, who read the will | Its surname and its hometown |

The last two rows were added on 2026-12-19 ([start-demo-changes.md](start-demo-changes.md)).

What the table shows:

- **Every reason has a home household**, also the four whose family the source marks as
  undefined: amnesia, orphan, stolen and runaway. For them the family is wholly secret,
  and finding it is the side quest the source says some reasons unlock.
- **Some reasons change the world.** A razed household is a household of the derived data
  that played data says is gone. It is the first played data that is not about the player.
- **The estate has no counterpart.** A household has a wealth and a settlement and no
  house or land. The "estate" columns of the source (barred, mortgaged, seized, destroyed)
  are a state of the home household in the played data, until there is property.
- **Slaves are open** (sections 6 and 8). `runaway` and `stolen` read the servants until
  then.
- **The player of a character that knows its family.** An exile knows its mother's name,
  and decision 3 keeps it from the player. The last column is what the player is told, not
  what the character would know.

## The generated stats

Decision 4: the player picks its abilities, or adjusts the generated ones. The generated
ones are what section 10 gives a person: the rule has the adjustment of the source ("for
race, gender, age, weight and height") and the draw.

```
ability    = average + race(a) + sex(a) + vocation(a) + the draw, times the factor of the life stage
facet      = 50 + race(f) + the draw
conviction = race(c) + faction(c) + vocation(c) + the draw: half of it the household's, half the player's own
```

The proposal: once the home is found, the game draws the stats of the player as the rule
draws those of a child or a sibling of that household, from streams of the playthrough.
The player then moves them, with cp for the abilities.

- **The household part of the convictions is that of the home household**, so the player
  believes what its family believes, before it adjusts. It is drawn from a stream of the
  household and not kept on it. `StatsRules.StatsOfOneMore` gives the stats of one more
  person of a household, from the streams of a slot past its persons (section 10). It
  draws nothing new for any person of the world, so no hash moved.
- **The height and the weight are those the player chose**, not those of the draw.
- **Picking instead of adjusting** would be the same sheet without the draw: every ability
  at the start of the rule. The demo only adjusts.
- **The sheet says something about the secret.** The convictions lean as the family and
  its faction do, and the vocations on offer fit its wealth and the tier of its settlement. That is in the spirit of
  "mostly secret": the player can sense where it comes from.

**What 10 cp buys.** (Since 2026-12-19 the player has 20 cp, `Costs.Points`, and the other
costs are as they were: see [start-demo-changes.md](start-demo-changes.md). The reading
below is of the 10 cp of the first cut.) A grown human with a vocation has 7 in eight abilities before the
draw, 9 in the main one of the vocation and 8 in the secondary one, and a man has one more
in Might. A new race costs 3 cp and an adult 2, which leaves 5 for everything else. The
numbers of the source were set before the rule of section 10 existed, so the prototype is
where they are tried. An ability has a spread of 2 in the draw, so a +1 is half a standard
deviation among the persons the player meets.

## The start of play

What the prototype is for is the first minutes, not only the sheet.

- **Where the player stands.** At the center: a settlement of the kingdom (0, 0), its
  capital in the first cut. Since 2026-12-19 it is the village of that kingdom nearest to
  the capital, never the home settlement (`HomeFinder.StartOf`,
  [start-demo-changes.md](start-demo-changes.md)). The home is somewhere in the kingdoms around it, and the player is
  not told where, unless its reason says so.
- **What it knows.** The settlement it stands in, the name of the kingdom, the ruling
  faction and its form, the settlements one link away on the travel network, and what its
  reason gives it of its home.
- **Where it can go.** The roads, river routes and sea lanes from where it stands. A
  village no road passes has no way to the network yet (readme, "Status"): the prototype
  meets that gap at once, as a third of the persons live in villages.
- **What it is after.** The other part of its reason, from the table above: a person, a
  household, a faction or a settlement, each with an identity the played data can point at.
- **What it looks like.** The looks and the stats in words and icons, as the map demo
  shows a person.

A text of the start (the "you came home to smoke" of the source, with the names of this
world in it) is authored data. The prototype can fill the texts of the source with the
names the player is allowed to know, without an LLM.

## The demo project

A new project beside `MapDemo`, here called `StartDemo`: a small web app, as `MapDemo` is.

- **It references** `model`, `WorldGenerator` and `Icons`. It writes no entity of the
  model: the player and the played data are types of its own, since only the generator
  writes the model, and the played data of the domain is not decided. The one change it
  asks of the generator is the method of "The generated stats".
- **It holds one world and one player.** The player is kept in memory: the choices, the
  home household, what the player is to its head, and what the player knows. A restart
  starts over, and so does a new seed. A playthrough store is phase 2.
- **The map.** `MapRenderer` is in `WorldGenerator`, and the demo has it draw one picture
  of the start: the biomes, the borders and the rivers around the place the player stands
  at, its home and the places of its story. It has no tiles, and nothing of the host of
  the map demo.
- **The icons.** The page shows the icons and the glyphs of `Icons` beside the words they
  stand for, as the map demo does.
- **The find and the draws are pure.** They are functions of the foundation and the
  choices, so the same seed and the same choices give the same family and the same sheet.
  Every draw goes through `Hashing` with a purpose of its own.
- **It is not generation code.** Nothing of it is under the reference tests. A rule that
  proves itself moves to the generator or the model with a plan of its own.

A first cut, in the order it would be built:

1. **The choices.** One page in the order of the source: race, sex, age, weight, height,
   reason, looks. The cp counter, with the costs as numbers in one place so they can be
   tried.
2. **The find.** The kingdoms around (0, 0) are taken to Planned and those with the race
   to Peopled, and the best household is taken. The page says how far the search has
   come, warns before the second search and ends with the error message where there is no
   home. The switch shows the home on the map with its persons, those that were added, its
   score and the next best.
3. **The sheet.** The generated abilities, the wealth, the vocation, the facets and the
   convictions, each to adjust.
4. **The start.** One page: where the player stands, what it knows, where the roads go and
   what it is after.

Left for a second cut: the skills, the weights of the needs, a portrait from a diffusion
model, an authored text, and how the secret comes out in play.

## What was weighed

- **The player picks its hometown and its family on the map.** The first version of this
  plan: a kingdom holds six races, so the place and the race were chosen together, and the
  reason after the household. The user ruled against it on 2026-12-11: the order of the
  source holds, and the game finds the home.
- **The player takes over a generated person.** It needs no new concept: the player is a
  `PersonId`. But the sex, the age, the looks and the stats are then given, and the player
  chooses them here. Every choice would be played data laid over a fact of the Stub.
- **The player is a new person of a new household.** Nothing ties it to the world, and the
  family of the source has to be made up beside the households that exist.
- **Only the races of the nearest kingdoms on offer, or a player of a rare race without a
  home.** The user ruled on 2026-12-11: every race is on offer, and a rare one has its
  home further away.
- **A home that does not meet the reason**, with a note in the demo. The user ruled the
  same day: 10 kingdoms more, and then an error.
- **The player as a servant**, of a household of another race. Not now: a child or a
  sibling only.
- **The outfit picked after the vocation**, since an outfit fits a wealth and a vocation.
  The user ruled that the looks are the player's own.
- **The first household that fits, instead of the best.** Cheaper: the search stops at the
  first kingdom. The best of up to 10 kingdoms is what the user asked for, and the cost is
  paid once per playthrough.
- **Pages in `MapDemo` instead of a project.** Cheaper: the host and the tiles are there.
  But the map demo shows derived data and holds no state of a player, and the user asked
  for a project of its own.
- **A `Player` in `model` now.** The model has no played data and no entity the generator
  does not write. A type there would be a decision about phase 2 made by a prototype.

## Open

For the user to rule on:

- **Who can be added to a family.** The proposal adds the other parent of the player, and
  the parents of a sibling of the head. Whether more can be added (a brother, a
  grandparent a reason names), and whether a person that is added lives in the household
  or is dead or gone, is not said.
- **How far the search goes for a race** before it gives up. Decision 7 sets 20 kingdoms
  for the reason. The 8 rings of the demo are a number of the prototype: every race is
  within them on the default seed, and another seed can leave a race out.
- **The looks and the family.** The proposal reads decision 11 so that the colors of the
  player are a preference of the find and never a demand, and that the outfit is not held
  to the wealth of the family.
- **The names.** "Reason" or another word for the reason to be adventuring, and "creation
  points".
- **The costs.** What 20 cp is to buy (10 until 2026-12-19), and the two costs under "The steps of the
  creation".
- **How far a stat can be moved** from what the game gives.
- **The classic and the new races.** The cost by group needs the group on `Race`, or the
  cost goes.
- **Skills.** Built on 2026-12-14 ([skills.md](skills.md)). What unlocks a locked skill in a
  playthrough, and which reasons know one, are made up.
- **The estate.** Seven reasons are about a house and land that a household does not have.
- **Time.** The reasons speak of years, a final date and a wedding. The world has no
  calendar (readme, "Playthrough").
- **The crystal structures** of the source as a picture of a character type: not read here.
  [bravais-lattice.md](bravais-lattice.md) proposes them as a constraint on part three.

## As built

The first cut was built on 2026-12-11 as `StartDemo`. What differs from the plan above, and
what was measured:

- **The search is limited to 8 rings** of kingdoms around the center: 289 kingdoms. Every
  one of the 28 races has 10 kingdoms within them on the default seed, the Shoalfolk as
  the last, at 222 kingdoms. A second search that runs to the limit has 20 kingdoms or
  what the 8 rings hold.
- **The wait, measured on the default seed.** A common race (Midlanders, 12 kingdoms
  looked at): 7 s. The worst case, a second search that fails (Hoarkin, 261 kingdoms looked
  at, 20 searched): 30 s. A find over kingdoms that are held already takes under 2 s.
- **Nobody is added for a sibling.** The parents of a sibling of the head do not live in
  the household, as the model has it for any person. Only the other parent of a child of
  the head is added.
- **A parent that is added is dead**, and missing for `missingKin`. It has a name, a sex
  and an age, and no looks or stats.
- **`missingKin` asks for a head without a husband or a wife**, where the plan says it
  prefers one: the parent that is added is the one who is missing.
- **The score** is `1000 · what the reason prefers + 10 · (40 − the rank of the kingdom)
  + 5 where nobody is added + the colors a parent shares`, and since 2026-12-12
  `+ 50 · (4 − the levels the wealth is off)` (below). What each reason prefers is in
  `HomeFinder.Ask`.
- **The colors.** A hair or an eye color that is not of the race costs 1 cp each and adds
  1 to the grown Presence each. Of the outfit only the main color is held to the favourite
  colors of the race. There is no choice of fabric: since 2026-12-13 the outfit has the
  dearest fabric it is made in for the wealth of the player ([fabric.md](fabric.md)).
- **The age** is picked as a life stage and then in the years of the race
  ([person-ages.md](person-ages.md) part 6); the find, the looks and the stats read the
  human age.
- **A wonder** in the county of the home moves the abilities of the sheet as it does those
  of a person of the household (`PeopleBuilder.WonderAbilitiesAt`).
- **The wealth of the player** was that of its household less one or two levels by its
  reason. Since 2026-12-12 the player picks it before the find: see below.
- **A journeyman has the vocation of the head** of its household and pays nothing for it.
- **Facets and convictions move freely**, at no cost and without a limit.
- **The map of the start** is one picture of the biomes in the atlas colors (map-generation.md
  section 13.3) with the borders and the rivers,
  drawn by `MapRenderer`. The demo has no tiles and no host of the map demo.
- **The player is kept in memory.** No file is written but its portrait (2026-12-13).
- **A vocation is picked from cards**, each with its glyph and the icons of the two
  abilities it trains. The page shows the icons of the facets, the biomes and the races
  and the glyphs of the convictions, the looks, the household roles, the settlement kinds
  and the faction types beside their words.
- **The start page** shows the portrait, the name, the race, the sex, the age and its life
  stage, the height and the weight, the vocation and the second vocation, the wealth and
  the reason. It does not repeat the looks, the abilities, the facets or the convictions.
- **Not built**: picking the abilities without the draw, the skills, the weights of the needs, uploading a portrait, an authored text, the
  cost of the sex by the player's own, and how the secret comes out in play.

### The changes of 2026-12-13

The user asked that the player chooses the seed, the image style and the image background
on the first page. The screen before the creation now opens with the world: the seed, which
was a field of the header, and the style and the background of the pictures of the world
(`ImageStyle` and `ImageBackground`, which the `Foundation` holds). Each is another
foundation, so a change of any of the three starts the creation over, on that page; what is
unlocked is kept. The browser keeps the three, and the server holds them in memory. The
portrait of the player is in that style and against that background.

The user then asked for the portrait of the player. The looks of "Who you are" show it: the
stored one of the looks as they are chosen now, or none, with a button that makes it on
ComfyUI ("Make my portrait", then "Another portrait" for another picture of the same
looks). Other looks need a new portrait: it is not made on every choice, a picture takes
some seconds. The start shows the portrait beside the name. A button "Upload portrait" is
there and disabled: uploading is not built. The player is no `Person` of the model, so the
text of the picture is written from a `Sitter` of `Portraits`, which holds what a picture
reads of a person: a person of the world is one, and the demo makes one of the choices of
the player. The picture is `player-portrait.png` in the folder of the world seed, one per
world. The text under the portrait is now the one the picture is made from
(`PicturePrompt`), where it was a text of the demo's own.

### The changes of 2026-12-12

The user asked for seven changes to the creation. What each rule is and every number in it
is made up for the prototype, where the user did not say it.

- **A screen before the creation** sets what the player has unlocked in earlier
  playthroughs: races, reasons and vocations (`Unlocked`). How an entry is unlocked is not
  decided, so the tester sets it by hand, or takes one of two sets: a first playthrough (5
  races, 6 reasons and 20 vocations, with a vocation for every wealth) or everything. The
  browser keeps the set; the server holds it in memory and holds the choices to it. This
  is against "every race is on offer" of "What was weighed": every race can be on offer,
  and few are at first.
- **The creation offers only what is unlocked.** A race or a reason that is not unlocked
  is left out, with a line that says how many are.
- **The wealth is picked after the reason and before the looks.** A reason leaves the
  player with a level at no cost (`Reason.FreeWealth`): its fixed level, or that of a
  common household less its drop, so Poor for a drop of 1 and Destitute for a drop of 2. A
  level above it costs 1 cp, a level below it nothing. The sheet no longer moves the
  wealth.
- **The wealth limits the outfits**: an outfit is on offer when its `WornBy` holds the
  wealth of the player. This changes decision 11 for the wealth. The vocations an outfit
  names are still not read: the vocation comes after the looks.
- **The find reads the wealth.** A reason that does not fix the wealth looks for a
  household of the wealth of the player and its drop (`Reason.HomeWealth`). It is a
  preference: `50 · (4 − the levels it is off)` in the score, so more than a nearer
  kingdom and less than what the reason prefers.
- **The age decides how many vocations are on offer**: 3 for a teenager, 5 for a young
  person, 7 for an adult and 9 for a middle-aged one (`Costs.Ages`). The step of the age
  says so. On offer are the vocations that are unlocked and that somebody of the home
  household could hold (its wealth and the tier of its settlement, as before): the trade
  of the head first, the rest in an order drawn for the household (purpose 0x7a03), and of
  them as many as the age allows. So another home has other vocations.
- **An adult and a middle-aged player start with a vocation** at no cost: the first on
  offer, which is the trade of the head where that is on offer. The player can pick
  another, or none, also at no cost. A teenager and a young person pay 1 cp for one. A
  journeyman has the trade of the head as before, and cannot change it.
- **A second vocation** costs 1 cp at any age, among the others on offer. It adds 1 to
  its main ability, fully grown. It is the by-work the source calls a second profession;
  what it means in the world is still open (section 8).
- **A switch for the tester, "Show what is not available"**, shows what is left out
  greyed out: the races and the reasons that are not unlocked, the outfits of another
  wealth, and every vocation that is not on offer with the reason (not unlocked, not for
  the wealth of the family, needs a larger settlement, or past the number of the age).

**The skills (2026-12-14).** The sheet has a part "Skills" after the second vocation, a group
each: what the game gives from the vocations, the grade and the race, drawn by
`SkillRules.SkillsOfOneMore` from the slot past the household as the stats are, and the
ranks the player buys at 1 cp each, up to rank 6 (`Costs.SkillStep`, `Costs.MostBoughtRank`).
A second vocation unlocks its locked skills and gives half its boosts. A locked skill can be
bought where the vocations, the race, the reason (`Reason.Knows`) or an earlier playthrough
(`Unlocked.Skills`, a list on the first screen) unlocks it. The start screen names the
skills of the player. See [skills.md](skills.md), "As built".

What this leaves open, beside the list under "Open": what unlocks an entry, whether a
playthrough should offer only a part of what is unlocked, whether the trade of the family
should be on offer when it is not unlocked, and what a second vocation does.
