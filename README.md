# World domain

The domain model of a map-based fantasy world, a generator that builds that world on demand, and a small web app that
shows it.
The world is unbounded: kingdoms with seas, rivers, heights, biomes, flora, fauna and resources are generated, each
with its races, its factions, its name, its cities, towns and villages, the roads between them, and the households and
persons that live there.

This readme defines the concepts and is the source of every name. The rules of the generation are in two documents:
[docs/map-generation.md](docs/map-generation.md) for the map and
[docs/society-generation.md](docs/society-generation.md) for the society.

Contents: [Overview](#overview) · [Status](#status) · [Projects](#projects) · [Concepts](#concepts) ·
[Documentation](#documentation) · [Build and run](#build-and-run)

## Overview

### Goal

A single-player game in a generated fantasy world that is too large to explore to its end and full of individual
people: an unbounded world from a seed, pictured and voiced by generative models, with a game of travel, talk and
trade in it. The goals and the principles are in [project-goal.md](project-goal.md).

The project is in active development: it is OK to change the game world and the rules, and to break a
playthrough.

## Status

Every [kingdom generation stage](#kingdom-generation-stage) is implemented: the map from the cells to the resources,
the wonders, the Prospects and the travel network, and the society from the races of a kingdom to the looks, the stats
and the skills of every person.

The tests hold the result of the generator as reference hashes for the default seed: the map, every later stage and
rendered views. A reference test that fails means every world has changed.

Not generated yet: the names of the factions, the counties and the hamlets, the color of a kingdom, a coat of arms for
anything but a kingdom, a way to the travel network for the villages no road passes, the tools and the emblems of a
person, and a name of its own for a [wonder](#wonder).

Nothing of play is in the domain model. The start demo is a first prototype of it: the creation of the player and
the start of play (see [The start demo](#the-start-demo)). The first types of play are in the project `Play`: the
player, the check of a skill, what the player knows, and the seed and the clock of a playthrough (see
[Playthrough](#playthrough)). A playthrough is made and saved: "Begin" in the start demo writes its first save. The
play demo loads it and plays the loop of a place: the player arrives, looks, and walks on by a step to a neighbouring
hamlet (see [The play demo](#the-play-demo)). A first cut of travel and of saving was built and withdrawn, and
[docs/plans/first-play.md](docs/plans/first-play.md) plans the first parts of play: its eight steps are built, as a
first cut. The player can ask a person about a topic, and what the person tells is a rule, in plain lines. A text
model on ComfyUI puts those lines into the words of the person. Its words are weak yet: the plan says how.
[docs/plans/talk-rework.md](docs/plans/talk-rework.md) reworked the talk on 2026-12-19: eight topics that a person
offers by its age and its vocation and opens by what it thinks of the player, and answers whose detail follows the
person.

## Projects

| Project | Folder | What it is |
| --- | --- | --- |
| `WorldDomain` | `model` | The domain model: the entities (`Kingdom`, `County`, `Hamlet`, `Prospect`, `Wonder`, `Faction`, `Settlement`, `TravelRoute`, `Household`, `Person`, `Looks`, `Stats`), the reference data in `model/static`, the foundation and the Parameter Set. No generation logic |
| `WorldGenerator` | `WorldGenerator` | The algorithms of docs/map-generation.md and docs/society-generation.md, one folder per layer. `World` is the entry point |
| `Icons` | `Icons` | An SVG icon for every race, biome, resource, ability and facet, one file per value, and the glyphs the demos show beside their words: `IconSet` gives the icon of a value and a glyph of a group |
| `MapDemo` | `MapDemo` | The map demo: a web map viewer on top of the generator, and a page that shows the icons |
| `StartDemo` | `StartDemo` | A prototype of the creation of the player and of the start of play, on top of the generator. See [docs/plans/player-start.md](docs/plans/player-start.md) |
| `PlayDemo` | `PlayDemo` | The game as a web app: it loads a playthrough the start demo began, shows the place the player is at and takes its steps. See [docs/plans/first-play.md](docs/plans/first-play.md) |
| `Play` | `Play` | The types of a playthrough, apart from the domain model: the player as it was created, the check of a skill, what the player knows, the clock and the draws, the playthrough itself with the store of its saves, the step between hamlets, the place, and the talk with a person by topics. It reads the generator and writes nothing of the model |
| `Voices` | `Voices` | The lines of a talk in the words of a person, written by a text model on the ComfyUI machine: the text for the model from the person and the facts, the list of text workflows, the reading of a line against its facts, and a command |
| `Portraits` | `Portraits` | The pictures of a person, made on a ComfyUI machine: the text of a picture from the looks of the person, the list of workflows, and a command that makes the portrait and a full-body picture. Also the picture of the coat of arms of a kingdom |
| `WorldGenerator.Tests` | `WorldGenerator.Tests` | Tests of the generator and of the icon set |
| `Play.Tests` | `Play.Tests` | Tests of the check, the knowledge, the clock, the playthrough with its save, the step, the arrival, the place and the talk |

## Concepts

```text
Foundation = seed + generator version + Parameter Set + image style + image background
├─ Playthrough                      the player and the played data: what has changed since the start of play
└─ World, unbounded
   ├─ Map                           docs/map-generation.md
   │  ├─ Kingdom ▸ County ▸ Hamlet  three nested levels, each built from Cells
   │  ├─ County                     elevation, bedrock; ocean counties form Seas
   │  ├─ Hamlet                     biome, flora and fauna, resources
   │  ├─ Kingdom                    rivers, lakes, height map, Prospects for cities, towns and villages, travel network
   │  ├─ Wonder                     a natural, ancient or magical place worth the journey: at most one in a kingdom
   │  └─ Fields                     precipitation, initial temperature, prosperity, supernatural
   └─ Society                       docs/society-generation.md
      ├─ Race                       seven of them share the potential population of a kingdom
      ├─ Faction                    a ruling faction per kingdom, an opposition, lesser factions
      ├─ Kingdom name               the realm of the ruling faction
      ├─ Settlement                 a city, a town or a village: one on every Prospect on show, with a name and races
      ├─ Household, Person          a family and its servants; a person with a vocation, looks, stats and skills
      ├─ Vocation, Tool             the work of a person, and the tools of the work
      ├─ Looks                      skin, eyes, hair, outfit and accessories of a person
      ├─ Stats                      abilities, facets, convictions, height and weight of a person
      ├─ Need and stress            what a person needs, how well it is met, and how it bears on the person
      └─ Skills                     what a person has learned to do that play asks for, and its grade in its vocation
```

### The world

#### Foundation

The root of a game world. It holds the seed for all the generation algorithms, the generator version and exactly one
Parameter Set. The generator version versions the generation algorithms only, not the parameters.

It also holds how the pictures of the world are made: one image style and one image background, each a value of a list
of the reference data (`ImageStyle`, `ImageBackground`). The styles are Realistic Photography, Cartoon, Anime and
Painted, and a foundation that names none is Painted. The backgrounds are Green field (a green field under a blue sky
with some clouds), White, Black and Neutral, and a foundation that names none is Neutral. Every picture of a world is
in its style and against its background. No generation rule reads the two: another style makes the same world, with
other pictures.

A foundation never changes: another Parameter Set makes another foundation, with derived data of its own. While the
project is in active development the parameters are changed in the code, and the world is then generated anew. After
that they are settled: there can be different sets for different game modes or difficulty levels, but they do not
change during gameplay.

The game is modelled as single-player per foundation. The world of a foundation is unbounded: kingdoms are not fixed
up front, they come into existence lazily as play moves outward.

#### Parameter Set

The set of all map and world parameters: the numbers the generation rules work with. It is defined in code,
`ParameterSet` in `model/parameters`, where every parameter has its default, its description and, where it has one, its
range: no file holds a Parameter Set. It holds no lists: the bedrocks, the biomes, the flora and the other lists the
rules work with are the reference data.

#### Reference data

The lists of what the world is made of: the elevations, the bedrocks, the biomes, the flora, the fauna,
the resources and the crops, and for the society the races, the vocations, the tools, the colors, the looks, the
abilities, the facets, the convictions, the needs, the life stages, the skills, the skill groups, the grades and the
aspects of the beliefs, and for the pictures the image styles and the image backgrounds.
Each list is a type in `model/static` with one value per entry, written out in code: `Biome.Tundra`, `Resource.Grain`.
Every type has `All`, the values in the order they are written, and `FromId`. A value has an `Id`, a `Name` and an
`Index`, its place in `All`.

The generation reads the index where a value is part of a hash or indexes a table, so a new value goes last in its
list.
Most values have a description and a lore: the texts a picture is to be drawn from. No generation rule reads them.

The reference data belongs to the generator like the algorithms do: derived data depends on it,
so once the project is out of active development a change to a list that changes derived data is a new generator
version.

Every race, biome, resource, ability and facet has an icon: an SVG file in the project `Icons`, in the folder of its list and named by
the id of the value, such as `Icons/Biomes/tundra.svg`. An icon is 32 by 32, is shown at 20 pixels or more, and has no color of its own: it is drawn in
`currentColor`, so it takes the text color of the place it is shown in. `IconSet.Svg(Biome.Tundra)` gives the SVG
document. No generation rule reads an icon. [Icons/index.html](Icons/index.html) shows them all: open it in a browser,
it needs no server.

#### Derived, authored and played data

All data of a world belongs to one of three classes, each named by where it comes from:

* **Derived data** is a pure function of the foundation (seed + Parameter Set + generator version): the map, the
  potential population, the travel network and every Stub, which is the factions, the settlements, the households and
  the persons as the generator makes them. A store of it is only a cache: it can be evicted and recomputed with an
  identical result. Only the generator writes it: no entity of the model has a public setter. A kingdom only gains as
  it advances: no stage changes or removes what an earlier stage wrote.
* **Authored data** comes from an LLM or a diffusion model. It costs to produce, so it is stored as the source of
  truth and is never regenerated or evicted.
* **Played data** comes from play: what the player does, and what changes in the world as time passes. Where the
  player is, what it owns, a death, a move, a price, the progress of a quest. It belongs to a playthrough, it is
  stored as the source of truth, and it cannot be recomputed. The first of it is the playthrough as it stands at the
  start of play, with its save (see [Playthrough](#playthrough)). The rest comes as play is built.

Derived data describes the world at the start of play, and it never changes.
Played data is laid over it: it points at derived data by identity and says what is different now.
A person who has died is still in the derived data of its kingdom, and the played data says that it is dead.
So a kingdom can be evicted and recomputed at any time during play, and nothing that has happened is lost.

Authored data describes an entity as its Stub does: as it is at the start of play.
How a text or a portrait follows a change in the played data is not decided.

Everything the generator of this repo makes is derived data.

#### Playthrough

One game played on a foundation: the player, and everything that has changed since the start of play.
A playthrough references exactly one foundation and owns its played data. It has a seed of its own, the playthrough
seed, drawn once when it is made: every random draw of play is a hash of it, of the number of the action of the player
and of the number of the draw within the action, so two playthroughs of one world differ.

The start of play is the moment the derived data describes: the age of a person is its age at the start of play.

* **Clock**: the time of the playthrough, a whole number of hours since the start of play. Day 1 begins at hour 0,
  and a day is 24 hours. There are no months or seasons yet.
* **Position**: where the player is: at a hamlet. Where a settlement stands on the hamlet, the player is at that
  settlement.
* **Check**: an attempt at something with a [skill](#skill-and-skill-group), by the player or by a person: the ability of the skill
  plus twice the rank, plus two dice of six less 7, against a **difficulty**. A locked skill that is not held fails.
* **Knowledge**: what the player knows of the world: a set of identities of kingdoms, hamlets, settlements, wonders,
  routes, factions, households and persons, each **heard of** or **seen**, and a hamlet also **explored**: the
  player has surveyed its land or been told of it by somebody who knows its county, and knows what it holds. Each
  comes with the hour it was learned. It only gains. A wonder has no identity of its own and is known by its kingdom, which holds at most one.
* **Arrival**: what the player learns on arriving at a hamlet. It sees the hamlet, its kingdom, and its settlement and
  its wonder where it has them. It hears of every neighbouring hamlet of land, with its kingdom, its settlement and
  its wonder, and of every neighbouring hamlet of the sea. The persons of a settlement are not learned on arrival.
* **Meeting**: the player opens a person of the settlement it is at. The person and its household are seen from then
  on. The first meeting of a person is an action, and it costs no time. The player sees of a person what shows: its
  name, its race, its sex, its age, its build, its vocation with its grade, its looks and its household. Its
  abilities, its facets, its convictions and its skills do not show.
* **Save**: the playthrough as one JSON file in the folder `playthroughs/`, named by the name the player goes by and
  the playthrough seed. The state is the truth of a save: the file holds the playthrough as it is, and a load reads it
  back. A value of the reference data is written by its id, and an entity by its identity. A save names its foundation
  by the seed text, the generator version, the image style and the image background, and a playthrough is not played
  on a world of another seed. The lines of the talks are kept beside the save, in a file of the same name, one answer
  a line: they are stored and never written again.
* **Topic**: what the player asks a person of the settlement it is at about. There are eight: the introduction, this
  place, the kingdom, the roads from here, the kingdoms around, the vocation, business and the needs. A person tells
  one thing of a topic at a time, in a fixed order, until it has no more. What it tells is a rule, and the facts are
  plain lines. The player hears of what is told: a household of standing and its head, the ruling faction, the
  capital, the wonder, a route with the settlement at its other end, a kingdom across the border with its capital.
  Of the kingdoms around tells only who deals with far places: a merchant, a carter, a sailor, a scholar, an official
  or a noble, or anybody with a rank in Geography, Navigation or Caravaneering; the others are asked and say that
  they know nothing. Of its vocation a person tells what it is, its tools, and what the land around gives its work.
  Asked of its needs, a person tells its pressing needs, the most urgent first, each with the reason for it, and a
  child only that it is hungry, tired, alone or cold at home. Love is never told. Asking is an action where the
  playthrough changes, and it costs no time.
* **Offer**: a topic a person offers the player, open or closed. A person under 5 offers none, and one under 12
  nothing of the kingdom, the roads or the kingdoms around. Only who has a vocation offers it, and only who makes or
  sells something does business: the vocations of processing and of craft, the merchant, the shopkeeper and the
  innkeeper, past the apprentice. Nothing is bought yet. Only the introduction is open until the person has
  introduced itself, and a topic is closed to a player the person does not think well enough of: its needs it tells
  only to somebody it is friendly to, and a child to anybody it is not wary of. A topic that is not open is refused.
* **Regard**: what a person thinks of the player, a number from −100 to 100 that is read as one of five levels:
  hostile, wary, neutral, friendly, trusting. It is the first view, a rule of the person and the player with no draw
  (the same race, the same household or settlement where the story of the player lets that be known, the Sociability
  and the Compassion of the person, the Presence of the player, its wealth against that of the household, a shared
  vocation, a child), and what play has gained: the introduction, asking of its work, and every later day the player
  comes back, up to a limit. A playthrough stores nothing of it: it follows from the memory. The player sees the
  level as a word, never the number.
* **Detail**: how much a person tells in one answer: brief, plain or full. It follows the person and the topic, never
  the regard or play: dull Wits take a level and sharp Wits give one, a topic of the field of its vocation gives one,
  of its work a master tells more and an apprentice less, a child under 13 is always brief and nobody under 18 tells
  in full. It cuts the lines of an answer and how many things a topic has, and only what is told is learned.
* **Memory**: what a playthrough holds of a person the player has met: the hour they met first and last, where, on
  how many days, the hour the person introduced itself, and how far the person has told of each topic.
* **Action**: one thing the player does that changes the playthrough. The playthrough counts its actions.
* **Step**: the move of the player from the hamlet it is at to a neighbouring hamlet of land, and the first action.
  It costs whole hours: the km between the sites of the two hamlets, times the factor of the ground (1, 1.15, 1.8 and
  4, from flat land to mountains) and the road cost of the biome of the hamlet entered, over a pace of 4 km an hour,
  and half of it where a road of the travel network runs between the two. A step asks no check and always arrives.
  An ocean hamlet is no step. A step into another kingdom peoples that kingdom.
* **Place**: a hamlet as the player meets it: the land (its kingdom, its county and the hamlet), the settlement that
  stands on it, the wonder where the hamlet holds it, and the persons of the settlement. It is derived data read for
  a position, and a playthrough holds nothing of it. Its text is built from the data: a sentence for the land, one
  for the settlement or for its absence, and one for the wonder.

A playthrough begins at hour 0 with the player at a settlement, and the start is an arrival there. Beside what an
arrival teaches, the player has heard of the ruling faction, of the routes of the travel network from where it stands
with the settlements at their other ends, and of the settlements its story tells it the place of. A route between
two kingdoms is decided by one of them, so the routes from a settlement are those of its kingdom and of the kingdoms
that border it. A settlement is always heard of with the hamlet it stands on.

The code is the project `Play`, and the play demo plays it and draws the map of what the player knows. Only a step
moves the clock, and a step ends in an arrival.

The facts of an answer can be put into the words of the person by a text model (the project `Voices`). The model
decides nothing: the rule has told the facts and the knowledge has gained them before the model is asked. A line of
the model is authored data: it is kept beside the save with the facts it came from, and never written again. It is
taken only where it holds every name, number and naming word of its facts and none of its own, and otherwise the
answer is the facts as they are.

#### Randomness

There is no shared random stream. Every generation step seeds itself from a hash of (foundation seed, entity identity,
purpose).
A kingdom gets the same result whether it is generated first or thousandth, so generation is independent of the order
the player explores in.

Where a step needs a sequence of random numbers (pick 3 of the county cells of a kingdom, say), a small generator is
seeded from that hash and consumed in a fixed order.

#### Identity

All structural identities are deterministic. No database generated ids appear in the domain.

* Kingdom, county cell and hamlet cell = coordinate in the grid of its level
* County and hamlet = the identity of its root cell (see County)
* Faction = its kingdom + a slot index: 0 the ruling faction, 1 the opposition, 2 and up the lesser factions
* Belief = the square of kingdoms it is drawn in + a slot index. A belief belongs to no kingdom
* Settlement = its kingdom + a slot index: the index of its Prospect among the Prospects of the kingdom
* Household = its kingdom + a slot index: the index among the households of the kingdom
* Person = its household + a slot index: 0 the head, then the family, then the servants

An identity says where an entity was generated, not where it is now. It never changes: a person who moves to another
household keeps its identity, and the move is played data. A person points at its husband or wife, its father and its
mother by their identity.

This lets played data and authored data point at derived data that may be evicted and recomputed, and it makes a Stub
addressable before it is Realised.

A Prospect is a thing of the map and is pointed at by its hamlet: the seat of a faction is a hamlet, and so is the
place of a settlement.

#### Kingdom generation stage

A kingdom moves through the stages below, in the order of the table and one stage at a time. Stages only advance, a
kingdom never moves backwards. Evicting derived data from storage and recomputing it is not a stage change.

| Stage | Contains | Needs |
| --- | --- | --- |
| Sited | Kingdom, county and hamlet cell location, county cells' initial elevation and bedrock. Ocean seeds, the determined number of links, expansions and mergers | The foundation only |
| Outlined | Counties linked, expanded and merged. Sea access | All kingdoms within the link range + 5 rings Sited (7 rings at the defaults) |
| Detailed | Hamlet mergers, rivers, lakes. Estimated biomes and resources | All bordering kingdoms Outlined |
| Elevated | Height map. Final biomes and resources | All bordering kingdoms Detailed, and the kingdoms the height map asks for: up to 3 rings out |
| Planned | The wonder of the kingdom, where it holds one. Factions and Prospects for cities, towns and villages. The races of the kingdom, their potential population, and the races and the name of a settlement on each Prospect. The name and the coat of arms of the kingdom. The beliefs that reach the kingdom, the belief of each faction of the type Belief and the holy places | The kingdom Elevated |
| Settled | Travel network. Actual cities, towns and villages | The kingdom and all bordering kingdoms Planned |
| Housed | The households of the settlements: those of the factions, then the others of the cities, of the towns and of the villages. The belief of each household, and the temples and shrines of the cities and towns | The kingdom Settled |
| Peopled | The persons of every household: name, sex, age, vocation, family relations, looks, stats, grade, skills and belief | The kingdom Housed |

Sited is not a state a kingdom is in. It needs only the foundation, so it is a pure function that can be calculated for
any kingdom at any time. Stored kingdoms start at Outlined.

The height map reads more than the bordering kingdoms. It reads the rivers of every kingdom with land on it, and the
beds of those rivers read the kingdoms around them. Which kingdoms that is shows only while the height map is built,
so the generator takes them to Detailed then. Taking one kingdom to Elevated leaves 23 to 36 kingdoms Detailed, 3 rings
out in nine cases of ten and 2 in the tenth (measured on 50 kingdoms of two seeds). Every other stage takes along the
kingdoms the table names and no more.

Biomes and resources exist in two forms. The estimated form is calculated in the Detailed stage with a typical height
per elevation, and the final form in the Elevated stage with the height from the height map. The flora and fauna of a
hamlet follow its biome, so they exist in the same two forms. A hamlet keeps both, `Hamlet.Estimated` and
`Hamlet.Final`, and `Hamlet.Biome` and the others give the final form where there is one. Lakes,
the Prospects for cities and towns and the travel network only read the estimated form, so they never depend on the
height map. The potential population reads the final form, and so do the Prospects for villages, which stand where the
persons live.

The policy for when a kingdom advances (Detailed within some distance of the player, say) is not part of the domain
model. The model only knows the stage and its preconditions.

#### Entity generation state

Settlements, factions, households and persons each have their own generation state, independent of the kingdom
generation stage: Stub → Pending → Realised.

A Stub holds every gameplay-relevant fact of the entity at the start of play and is derived data. Pending means the
authoring by LLM or diffusion model is in flight, and on failure the entity returns to Stub. Realised adds the authored
presentation only, which must not contradict the Stub. Text and portrait are tracked separately. See
[docs/society-generation.md](docs/society-generation.md) section 1.2.

Every `Settlement`, `Faction`, `Household` and `Person` of the model is a Stub: nothing is authored yet, and the model
has no field for the state.

### The map

The geography, the climate and what the land holds. The rules are in [docs/map-generation.md](docs/map-generation.md),
and the reasons behind them in [docs/map-generation-research.md](docs/map-generation-research.md).

#### Kingdom

The top level of the map, the size of a Middle Ages European kingdom (approximately 100-200 km by 100-200 km, 128 km by
default). A kingdom is divided into counties. That is the size of its land: its persons are scaled down, see
[Population scale](#population-scale).

The kingdom is the generation unit: rivers, lakes and the height map are calculated one kingdom at a time, and the
kingdom is what moves through the stages. It is not fully self contained: ocean links and ocean expansion convert
county cells in any kingdom, and a county cell can merge into a county of a neighbouring kingdom and then moves to that
kingdom. So the counties of a kingdom are the counties whose root cell the kingdom owns, and kingdom borders follow the
merged counties.

#### County

The middle level of the map (32 km by default): one or more county cells that have merged. A county is the unit of land
and ocean. It has an elevation and a bedrock, and it is divided into hamlets.

A county has the identity of its root cell, the cell the others have merged into, and it takes everything from that
cell: ocean or land, the kingdom, the elevation and the bedrock. The merging is there to give greater variation in size
and form.

#### Hamlet

The bottom level of the map (8 km by default): one or more hamlet cells of the same county that have merged. A hamlet
has the identity of its root cell and belongs to the county of that cell. A land hamlet has one biome, a few kinds of
flora and fauna that fit the biome, and an amount of each resource. An ocean hamlet has no biome: it carries sea
resources, and flora and fauna of the sea.

The three levels are nested through the hamlet: a point belongs to a hamlet, the hamlet to a county and the county to a
kingdom. The borders of the hamlet cells are warped to give the map a more natural look, so the coastlines and the
county and kingdom borders run along hamlet borders and get the same warped shape.

#### Cell

Each of the three levels has its own grid, and every grid square holds exactly one Voronoi site. A cell is that site: a
kingdom, a county cell or a hamlet cell. It is a pure function of the foundation and its coordinate never changes. The
sites come from seed-hashed jittered grids, so any cell and its neighbours can be computed locally, without generating
the rest of the world.

The parent of a cell is not part of its identity, it is derived: a county cell is owned by the kingdom that contains
its site, and a hamlet cell by the county cell that contains its site. With the default sizes a kingdom owns about 16
county cells and a county cell about 16 hamlet cells. After the mergers the number of counties and hamlets is lower.

#### Elevation

The authoritative elevation class of a county: Ocean, Flat land, Lowland, Hills or Mountains. It is drawn by configured
weights per county cell when the kingdom is Sited, and apart from the conversion to ocean and the mergers it is final.
The documentation calls it the elevation type.

The elevation is an input to river generation, and it does not give a height band. It gives how steeply the land rises
from rivers and coast, the gradient of the rivers and the roughness of the surface.

#### Bedrock

The rock under a county. It drives the mined resources of the hamlets of the county. The bedrock is drawn per county
cell when the kingdom is Sited, by weights that depend on the elevation. There are nine (docs/map-generation.md
Appendix F).

#### Ocean seed, link and merger

How the county cells and hamlet cells of the Sited stage become the counties and hamlets of the map. There are four
steps:

1. **Ocean linking.** Some of the county cells of a kingdom are ocean from the start: the ocean seeds. An ocean seed
   links to its nearest other ocean seeds within the link range, and every county cell under the straight line between
   them becomes ocean, whichever kingdom owns it.
2. **Ocean expansion.** The county cells on a link convert some of their nearest land neighbours to ocean. The
   neighbours can be in another kingdom.
3. **County mergers.** A number of the county cells of each kingdom merge into their nearest neighbour on the same side
   of the coast.
4. **Hamlet mergers.** A number of the hamlet cells of each county cell merge into their nearest neighbour hamlet in
   the same county. Ocean counties have hamlet mergers like land counties.

The first three steps make the kingdom Outlined. The hamlet mergers are the first step of the Detailed stage, when the
counties are final.

#### Sea

A connected set of ocean counties. A sea can span several kingdoms. A kingdom has sea access if an ocean county touches
its land when it is Outlined. A kingdom without sea access is landlocked.

#### Field

A noise map that drives climate, biomes and resources: a stateless function of foundation and coordinate that can be
sampled anywhere at any time. There are four Fields: Precipitation, Initial Temperature, Prosperity and Supernatural.

#### River

Rivers are calculated per kingdom, growing from the sea into the land. It is the rivers that drive the height of the
landscape, not the other way round. A river never runs on the land of another kingdom, so kingdom borders are
watersheds. The exception is a landlocked kingdom: its rivers cross the land of a neighbouring kingdom to reach an
ocean.

#### Lake

Lakes are placed per kingdom after the rivers. A lake always sits on a river. There are no lakes in mountain counties,
in deserts or in river-poor flat counties (dry flat counties that get few rivers). Lakes do not change the height map.

#### Height map

The actual height of the land of a kingdom. It is calculated in the Elevated stage from the rivers, so that the rivers
run downhill, and from the elevation of the counties. It puts a ridge on the kingdom borders.

#### Biome

The kind of nature of a land hamlet. It comes from the temperature of the hamlet (the Initial Temperature field cooled
by the height) and its aridity (the precipitation relative to what the temperature demands). There are 15 land biomes
and two overrides: Mangrove on warm, wet and low coasts, and Volcano on rare hamlets of the mountains.

#### Flora and fauna

The plants and the creatures of a hamlet. A hamlet gets a few kinds of each (3 to 6 by default), drawn by frequency
from the kinds that fit its biome, or the sea. The lists hold 208 kinds of flora and 167 kinds of fauna. Only the
arcane plants and the monsters need the Supernatural Field, so they are found where it is high. A kind that can be the
figure of a [coat of arms](#coat-of-arms) has an emblem: its word on a coat, "stag" for the red deer.

#### Resource

What a hamlet holds for people to use. The generation gives every hamlet an amount for each of 27 raw resources, and a
variant of each: rye is a variant of grain. A potential is what the land can yield. A deposit is a rare find that often
needs to be mined.

#### Prospect

A potential location for a settlement, with information about its resources, its water and its position in the kingdom.
A Prospect is for a city, a town or a village, and a hamlet holds at most one.

Every land hamlet of a kingdom gets a score, and the best hamlets become the Prospects for cities and towns of the
kingdom (20 by default, of which up to 4 are for cities), with a minimum spacing between them. Such a Prospect never
touches the land of another kingdom. A Prospect is Rich, Average or Poor by its score. The sum of the scores of a
kingdom decides how many of its Prospects for cities and towns are on show: all of them in the best kingdoms, a single
one in the poorest.

The Prospects for villages are found another way: they stand where the persons live. A kingdom gets one for every 75
persons of its potential population by default. Its biomes share them by the persons that live in each, and a biome
takes the hamlets with the most persons on and around them. Every Prospect for a village is on show.

Only the Prospects on show are drawn on a map, and only they get a settlement. A Prospect already has the name and the
races of the settlement that stands on it.

#### Travel network

Roads, river routes and sea lanes that connect the Prospects for cities and towns on show. The villages are not on the
network yet: a road goes through a village it passes within 4 km, and no route starts or ends at one. The network of a kingdom is calculated from the Prospects of the kingdom and its bordering kingdoms. A
route between Prospects in two kingdoms is decided by exactly one kingdom, so the network does not depend on the order
the kingdoms are generated in. A `TravelRoute` is one such link, and its kind is a `TravelLink`: road, river route or
sea lane.

#### Wonder

A place of the map that is worth a journey and is remembered: a stone forest, a great waterfall, a ring of standing
stones. The generator places the wonders, to make some locations memorable and to give the world more variation. A
wonder is natural, ancient or magical. Most are natural or ancient: an ancient wonder is very old remains, made or left
so long ago that nobody living remembers the making. A few are magical. A wonder has a type, one of 140, and the type
has a description, what one sees, and a lore, what people tell about it.

A wonder is a concept of its own and not a Prospect: it is not a location for a settlement. It fits in one hamlet, a
land hamlet of its kingdom. Wonders are few: about one for every second kingdom, and a kingdom holds at most one. A
type is uncommon or rare. A wonder is placed when its kingdom is Planned, after the biomes and before the Prospects.
It is told, not shaped: it stands on land that already fits its type, and it changes neither the height map, the
rivers, the lakes nor the biome and the resources of its hamlet.

The same type stands in many places of the world, far apart, so it varies from place to place: a wonder draws a
variant for each of a few things that can differ, the stone, the count or the tale. Every wonder has some influence
on the game play: it can raise the wealth of the households of a settlement in its hamlet or a neighbouring one, give
its hamlet a resource of its own, change an ability of the persons living in its county, or tie in to a quest line, a
later feature. Some wonders also favour one of the less well represented races, and make it more common in the county
of the wonder.

The rules are in [docs/map-generation.md](docs/map-generation.md) section 20, and the types one by one in
[docs/wonders-adjusted-to-world-domain.md](docs/wonders-adjusted-to-world-domain.md). Not generated yet: a name of
its own for a wonder, and the quest lines.

### The society

Who lives on the map. The Stub of every entity in this group is derived data, and its presentation is authored. The
rules are in [docs/society-generation.md](docs/society-generation.md).

#### Race

A people that can live in the world: the 28 values of `Race`. Seven are human peoples; there is no plain human race. A
race has a frequency in each biome, sometimes a height it lives above or below, a leaning to each type of faction, the
races it appreciates and hates, a name style, its colors, and the kinds of fauna and flora and the figures it holds dear. It has a height and a build, a grown age and a lifespan, and it leans some of the
abilities, the facets and the convictions of its persons. The human races differ in body and in convictions only: a
human race leans no ability and no facet. A race also unlocks and boosts [skills](#skill-and-skill-group): its way of
life teaches them, so a human race does too, by at most 2.

#### Main race and minority race

A kingdom holds a few races only, seven by default: its main races, the largest by what the land would feed of each, and
its minority races, which hold the last places by turn or by a draw. Only they share the potential population of the
kingdom.

#### Potential population

How many persons the land of a kingdom can feed, by its food resources and the Prosperity field, shared between the
races of the kingdom by their frequency in the biome of each hamlet and their height modifier at its height. It is an
estimate of what the land can carry, not a count of people that exist.

#### Population scale

The persons of the world are scaled down: a kingdom has the land of a real kingdom, and not its population. The
default density is 0.3 persons per km² on land with a full food supply. A density of 60 gives the median kingdom about
350,000 persons, which is what a temperate kingdom of that size is expected to hold
([docs/map-generation-research.md](docs/map-generation-research.md), "The density"). So the world holds one person
for every 200, and the median kingdom about 1,700.

A city, a town and a village keep their rank and not their size. In the median kingdom the capital holds about 310
persons, another city 125, a town 56 and a village 22 ([docs/plans/villages.md](docs/plans/villages.md)). A city is
the largest kind of place of its kingdom, not a place of thousands.

At this scale every person of a kingdom is generated as an individual, with a household, a vocation, looks and stats.

The scale is one parameter, `PersonsPerKm2` in the Parameter Set. The parameters that are counted in persons are set
for this density: the persons an opposition needs, the persons per lesser faction, the persons per Prospect for a
village and the others. Change them with it.

#### Faction

An organized group of people of one kingdom with a common purpose. A faction has a type, which says what binds its
members: Family, Race, Vocation, Belief, Magic or Place. A faction of the type Belief holds a [belief](#belief-and-aspect). It has a role: Ruling, Opposition or Lesser. The form is the
name of a type in a role: a crown, a horde, a guild, a sect. A faction has a lead race, a seat on a Prospect on show
for a city or a town, a grip from 0 to 1, and a main and a secondary color. A type stands for a conviction, which the
persons of the households of the faction hold more than others do.

#### Ruling faction, opposition and lesser faction

A kingdom with persons has exactly one ruling faction. Its lead race and its type are drawn together, from the size and
the leanings of the races and from what the land says for each type. A kingdom has an opposition where its tension is
high: rough land, a rival seat, precious finds, poor land, or a land that would as well carry another kind of ruler.
The lesser factions live under the ruler: guilds of one trade, an order, a circle, a great house, a chartered town, an
enclave.

#### Belief and aspect

There is one God, and God has many aspects: Justice, Mercy, Order, Death, the Sun, the Ocean. A belief holds one aspect
above all the others and sees it as the only one that matters. It is more an ideology than a religion. A belief has a
bent: it is a Mystery, about what God is, a Practice, about how a person is to live, or a Doctrine, about how people
are to be ordered, which could be taken for a party. The aspects are a list of the reference data, 40 of them, each with
other wordings, epithets for God, a symbol and, for some, an opposite.

A belief is local to a region of kingdoms: it began in one kingdom, with a founder and a holy place, and reaches a few
kingdoms out. It has a share in every kingdom it reaches, and it need not be the largest anywhere. A share of every
kingdom holds no belief. A belief is not a faction and belongs to no kingdom: it is a pure function of the foundation
with no stage, like a field, so a kingdom knows its beliefs without any other kingdom being generated.

A faction of the type Belief holds a belief of its kingdom. A household holds one or none, and so does a person: mostly
that of its household, and never more than one. A belief has a temple or a shrine in the cities and the towns where
enough households hold it. Two beliefs are opposed, rivals or indifferent, and none excludes the other.

A text of a belief uses belief, faith, temple, shrine and altar. It does not use church or religion, or any name of a
god or a faith of the real world. The rules are in [docs/society-generation.md](docs/society-generation.md) section
11. The coat of arms reads the belief of a ruling faction of the type Belief. No other rule reads the belief of a
faction, a household or a person yet.

#### Kingdom name

The name of the realm of the ruling faction, from the kingdom-name generator: the lead race of the ruling faction picks
the word lists, the persons of the kingdom its size, and a ruling house brings its surname.

#### Coat of arms

The arms of a kingdom: those of the realm of its ruling faction. A coat has a field of one or two colors, a band on it
or none, and one or three of one figure or none. The field is the main color of the ruling faction and the figure its
secondary color. The figure is mostly a kind of fauna or flora that the lead race holds dear or that lives in the
kingdom, or a figure the lead race holds dear, such as the sun or a ship; it can also be the symbol of the belief of the faction, a tool of its vocations, the wonder of the kingdom or
a figure for what the faction is, such as a crown. Water at the seat, high land and a ruling faction with walls lean the
band and its edge. Every
part says where it came from. The blazon is the coat in plain words: "Blue, a gold stag". A coat says what is on it and
not where it is drawn: its picture is made from the coat and can be made again.

#### Settlement: city, town and village

A place where the persons of a kingdom live. A settlement stands on every Prospect on show: a city on a Prospect for a
city, a town on a Prospect for a town and a village on a Prospect for a village. The capital of a kingdom is the
settlement on the seat of its ruling faction, and it is a city whatever its Prospect is for.

A third of the persons of a kingdom live in its cities and a third in its towns, by default, and the villages hold the
rest: every person of a kingdom lives in a settlement.
The cities share their persons by rank, the capital first, and so do the towns. A village holds the persons that live
on and around its hamlet. A settlement has the name and the races of its Prospect, and a number of persons of each of
those races.

#### Household

A family and its servants, living in one settlement. A household has a race, a wealth level (Destitute, Poor, Common,
Comfortable or Rich), a surname, and sometimes a faction. The households of a settlement hold exactly its persons, race
by race. The households of the factions come first: a faction gets two by default, at its seat where it can, and the
first household of the ruling faction is Rich.

The wealth of a household of no faction is drawn by the kind of its settlement, leaned by the Prosperity factor of its
Prospect and a little by the wealth of its kingdom. The vocation of its head is drawn with it, and the land around the
settlement then moves the wealth one level up or down by how it fits that vocation: a farmer on the best grain land of
its kingdom, a smith without iron. A household that was moved keeps why, as its fortune.

The households of a faction of the type Family are one house: they share a surname, and the head of a later one is a
child or a sibling of the head of the first. `Household.Persons` holds the persons of the household from the Peopled
stage on.

#### Person

A person of a household: its head, a husband or a wife, children, parents and siblings of the head, and the servants. A
person has a given name and a surname, a race, a sex, an Age and a Human Age at the start of play, a position in the household, and
often a vocation: a child below the working age (14 by default) has none, and neither has a person no vocation fits.
The Age is in the years of its race. The Human Age is how old a human is who is as far into its life: it is calculated
from the race and the Age, and is the Age itself for a person of a human race. The looks, the stats and the pictures of
a person follow its Human Age.
The family is of the race of the household; a servant can be of another race and has a surname of its own. A person
has looks, stats and skills, and a person with a vocation has a [grade](#grade) in it.

#### Vocation and tool

The work a person does: the 51 values of `Vocation`, in nine sectors. A vocation has a lowest settlement tier it is
found in, a share, and a standing that says which wealth it fits. The head of a household of a faction holds a vocation
of its faction. A vocation names the resources it works, or follows trade: a settlement holds more of a vocation its
land fits, beside the other settlements of its kingdom. A vocation trains two abilities, a main and a secondary one, can lean a conviction, and unlocks and
boosts [skills](#skill-and-skill-group). A tool lists the vocations that work with it; no person is given tools yet.

#### Looks

What a portrait of a person is to show: its skin, eye and hair color, its hairstyle, its outfit with a main and an
accent color and a fabric, and up to three accessories. A fabric is a woven cloth that the households of some levels
of wealth wear; an outfit either names its cloth or lists the fabrics it is made in, and the fabric of a person
then follows the wealth of its household. The head, its siblings and its children take each color from their father
or their mother; everybody else has the colors of the race. The hair greys with age. A hairstyle, an outfit and an
accessory say who wears them: the sex, the races, the wealth, the vocations, the ages and whether married.
The ages keep a child from the dress of a grown person: a baby is swaddled, a small child wears a smock, and what a
rite gives, such as a topknot or a beard, comes at its age.

#### Stats

What a person can do, how it acts and what it believes, with its height and its weight: ten abilities, ten facets and
ten convictions, each a whole number. The stats describe the person at the start of play. An ability, the height and
the weight are kept twice: as the person has them fully grown, and as it has them at its age. Every person has stats, a
newborn too. No rule of the generation reads them yet.

#### Ability

What a person can do: Might, Agility, Dexterity, Endurance, Magic, Wits, Attunement, Insight, Presence and Beauty. An
ability runs from 1 to 20, and the average grown person of a human race has 7. The race, the sex and the vocation of a
person move its abilities: only Might follows the sex. An ability is of the body, of the mind or of the bearing, and
the life stage of a person says how much of each it has.

#### Facet

How a person tends to act: Boldness, Greed, Honesty, Compassion, Sociability, Temper, Discipline, Curiosity, Decency and
Seriousness. A facet runs from 0 to 100 between two ends, timid and reckless for Boldness, with 50 in the middle.

#### Conviction

What a person believes: Law, Tradition, Family, Wealth, Faith, Knowledge, Power, Freedom, Pleasures and Nature. A
conviction runs from −50, where the person rejects it, to 50, where it holds it fully. The race, the vocation and the
faction of the household move it, and a family is alike in its convictions: half of what the draw gives is the
household's.

#### Need and stress

What a person cannot well do without: Food, Drink, Rest, Safety, Income, Belonging, Purpose, Love, Shelter, Health and
Status. Each need has two numbers from 0 to 100: its **weight**, how much it matters to the person, and its
**satisfaction**, how well it is met. The weight follows from the stats and the age of the person and from its land,
and the satisfaction at the start of play from its household, its family, its work, its settlement and its land. A
person has the needs of its age: Income and Purpose from the age it works at, and Love and Status only from 18, in
human years. Nobody is ill at the start of play: Health is the age, the body and the work of a person.

The **urgency** of a need is its weight times what is missing of it. The need of the highest urgency is the **most
pressing need** of the person, and a person with every need met has none. Its **stress**, 0 to 100, is how much of all
its needs is not met. The stress of a
household or a settlement is the mean of its grown persons. Nothing of it is stored and no draw is in it: it is
calculated from the rest when it is asked for. What play changes of a need is played data, and not built yet.

#### Skill and skill group

Something a person has learned to do that play asks for: ride, climb, pick a lock, haggle. The 92 values of `Skill`,
in nine skill groups (`SkillGroup`), each the kind of play it serves: travel, wilderness, body, combat, stealth,
interaction, knowledge, care and supernatural. A skill is not production, which is the vocation, and not an ability,
which is what a person can do by nature: a skill names the ability a check adds to it. Its **rank** runs from 0 to 10.

An **open** skill can be tried by anybody, at rank 0 without training. A **locked** skill, such as Pick locks or
Reading and writing, cannot be tried at all until something **unlocks** it: the vocation or the race of the person,
and for the player also its reason to be adventuring and earlier playthroughs. A vocation and a race each list
skills with a **boost**, the ranks they give: listing a locked skill unlocks it, a boost of 0 only unlocks, and a
negative boost of a race (a Dwarf swims worse) never unlocks. A person holds the skills its vocation and its race
list, each with its rank. No rule of the generation reads a skill.

#### Grade

How far a person is in its vocation: apprentice, journeyman or master, the three values of `Grade`, by the years
since the working age and, for a master, by chance. The grade scales what the vocation gives of its skills. It is the first cut of the role of a
person in its vocation.

#### Life stage

A span of the ages of a person: infant, toddler, child, teenager, young, adult, middle-aged, senior and very old. Its
ages are human ages: a person of any race is in the stage of its human age. A life stage has a
description of what a picture shows of a person of that stage, for the portrait.

## Documentation

| Document | What it holds |
| --- | --- |
| [docs/map-generation.md](docs/map-generation.md) | The generation rules of the map, layer by layer |
| [docs/society-generation.md](docs/society-generation.md) | The generation rules of the society, stage by stage |
| [docs/map-generation-research.md](docs/map-generation-research.md) | Why a rule of the map is as it is, what was weighed against it and what is still open |
| [docs/NameGenerator-Reuse.md](docs/NameGenerator-Reuse.md) | The person-name generator: the names of the persons, the surnames of the houses and some place names come from it. It describes the generator of an earlier project, which the code here is a port of |
| [docs/RegionNameGenerator-Reuse.md](docs/RegionNameGenerator-Reuse.md) | The kingdom-name generator of the same earlier project: the original, its defects and its corrected mode |
| [docs/races-basis.md](docs/races-basis.md) | The 28 races: the looks, the history, the way of life, the vocations and the factions of each, and the measured shares. The descriptions and the lore of `Race` come from it |
| [docs/tools-basis.md](docs/tools-basis.md) | The 146 tools of the 51 vocations, each with a sourced description, a lore and the vocations it fits. The list `Tool` is built from it |
| [docs/city-and-town-names.md](docs/city-and-town-names.md) | 50 invented city and town names for each race, with a note on what the names of the race are built from. Material: no rule reads it |
| [docs/adding-a-race.md](docs/adding-a-race.md) | The steps to add a race, and every place that changes with the list |
| [docs/races-and-worldbuilding.md](docs/races-and-worldbuilding.md) | The framework the near-human races were built with |
| [docs/plans/](docs/plans/) | One plan per change, with its status at the top. The implemented ones keep the measurements behind their rules |
| [docs/wonders-adjusted-to-world-domain.md](docs/wonders-adjusted-to-world-domain.md) | The wonders one by one: the concept as it was decided, and the catalogue of the 140 types, each with a description, a lore, a placement, variants and an influence on the game play. `WonderType` holds them; the rules are map-generation.md section 20 |
| [docs/research/](docs/research/) | 13 dated research notes with their sources: five on the map and eight on the society |
| [docs/archive/](docs/archive/) | Notes taken out of use, kept as written: five early map notes, four on comics craft (one with its pictures), a candidate list of human races that was not adopted, a note on quest systems, the catalogue of invented wonders the wonder list is built from, and an early stub of principles for society and character generation |
| [project-goal.md](project-goal.md) | The goal of the project: the game, the goals, the principles and what is not a goal. The only document that states them |
| [braindump.md](braindump.md) | Notes in progress. Nothing in it is decided |
| [model/parameters/ParameterSet.cs](model/parameters/ParameterSet.cs) | The Parameter Set, grouped by kingdom generation stage: the default, the description and the range of every parameter |

## Build and run

The solution is `world-domain.slnx`. It needs the .NET 10 SDK.

```powershell
dotnet build world-domain.slnx
```

```powershell
dotnet test world-domain.slnx -c Release
```

### The generator

`World` in `WorldGenerator` is the entry point. It holds one foundation, and computes and caches every layer on demand:

```csharp
var world = World.Create("cellgen");
Kingdom kingdom = world.Advance(new KingdomId(0, 0), KingdomStage.Peopled);

Console.WriteLine($"{kingdom.Name}: {kingdom.Population!.Total} persons, ruled by a {kingdom.Ruling?.Form.Name}");
foreach (var county in kingdom.LandCounties)
    foreach (var hamlet in county.Hamlets)
        Console.WriteLine($"{county.Elevation} {hamlet.Biome} {hamlet.Resources.Food:0.00}");
foreach (var settlement in kingdom.Settlements)
    Console.WriteLine($"{settlement.Kind.Name} {settlement.Name}: {settlement.Persons} persons");
foreach (var person in kingdom.Persons.Take(10))
    Console.WriteLine($"{person.Name}, {person.Age}, {person.Vocation?.Name}: {person.Looks?.OutfitDescription}");
```

The world is unbounded and the memory is not, so `World` can drop what it holds. It keeps two things of a kingdom
apart: its stage, which only advances and is kept for good, and its data, which is held until it is evicted.

```csharp
world.Evict(new KingdomId(0, 0));       // drops the data of one kingdom
world.EvictOldest(300);                 // keeps the 300 kingdoms that were asked for last
world.Trim();                           // clears the caches of the cells when they have grown large

world.StageOf(new KingdomId(0, 0));     // still Peopled
world.Advance(new KingdomId(0, 0), KingdomStage.Peopled);   // the same kingdom, made again
```

What is evicted comes back identical when it is asked for, and no other kingdom needs to know. When to evict is the
caller's choice: `World` never does it by itself, and never while a kingdom is advancing. A peopled kingdom
is about 2 MB, and about 4.7 MB with its share of the kingdoms it takes along. It takes 0.1 to 0.2 s to make again
while its neighbours are held.

### The map demo

```powershell
dotnet run --project MapDemo -c Release
```

Then open http://localhost:5288. The map pans by dragging and zooms with the wheel. The page has:

* **Seed**: the seed text of the foundation. A new seed discards the world and builds another.
* **Base map**: the elevation of the counties, the biomes of the hamlets, the biomes in the muted colors of an atlas,
  the height map, or a blank base. In the atlas the names are set in ink, in the Fell types (`wwwroot/fonts`, under the
  SIL Open Font License).
* **Layers**: the borders, the rivers and lakes, the Prospects on show with the wonders, the travel network, the names
  of the kingdoms and of their settlements, and of the type of each wonder, the households, an icon for the biome and for the resources of each hamlet, a hillshade,
  the final biomes, a tint for each of the four Fields, and the population: a dot for every ten persons of a race in a
  hamlet, in the color of the race, for all races or for one. The persons of a hamlet are those of its city, town or
  village, and the most populated hamlet, a capital of 724 persons, is nearly filled with dots. The beliefs tint the
  land of every kingdom in the color of its largest belief, stronger with its share, or show one belief: how far it
  reaches and how much of each kingdom it holds. The beliefs of the kingdom that was clicked last can be picked.
* **Under the pointer**: click the map to see the kingdom, the county and the hamlet at that point, and the beliefs
  that reach the kingdom with their shares: the aspect, the bent, the faithful, the founder and the holy place of
  each. With the Prospects,
  the names or the population on, it also shows the races and the factions of the kingdom, the Prospect of the hamlet and the wonder
  of the kingdom: where it stands, what one sees, what people tell, what this one has drawn and what it does. With the
  travel network or the population on, it shows the settlement of the hamlet with its persons. With Households on, it lists the
  households of that settlement and every person of them, with age, sex, vocation, looks, stats, grade and skills, and counts the
  persons of the settlement by vocation. A faction of the type
  Belief then stands with its belief, a city or a town with its temples and shrines, a household with its belief, and a
  person with its own where it is not that of its household.

The link under the title opens http://localhost:5288/icons.html: the icon of every race, biome, resource, ability and facet, at
a size from 20 to 96. With the tint on, a race stands on its first favourite color and a biome on its map color.

A kingdom is only taken as far as something asks for. The height map is built for the Height base map, the hillshade
and the final biomes. The Prospects and the names plan the kingdom, which builds its height map too. The travel network and the population
settle the kingdoms in view and the kingdoms around them, which plans one ring more: it is the slowest layer.
The beliefs need no stage, so their layer takes no kingdom further.
Households peoples only the kingdom that is clicked. The app holds 1,000 kingdoms at the most: past that it evicts
the kingdoms that were looked at longest ago, and they are made again when the map comes back to them.

### The start demo

```powershell
dotnet run --project StartDemo -c Release
```

Then open http://localhost:5289. It is a prototype of the creation of the player and of the start of play, as
[docs/plans/player-start.md](docs/plans/player-start.md) has it, in five steps:

0. **Before you start**: the seed, the image style and the image background of the world, and what earlier
   playthroughs have unlocked: races, reasons, vocations and locked skills.
1. **Who you are**: the player picks a race, a sex, an age, a weight, a height, a reason to be adventuring, its wealth,
   its looks and a given name, and pays for some of it with its 20 creation points. The portrait of the looks can be
   made on ComfyUI.
2. **The find**: the game looks through the kingdoms around the kingdom (0, 0) for the household the player comes
   from. The player is told only what its reason lets it know.
3. **The sheet**: the abilities, the facets and the convictions a child of that household would have, a vocation and
   a second vocation, the skills they and the race give, each to adjust, and the wealth.
4. **The start**: where the player stands, what it knows, what it is after and where it can go, with a map. A switch
   shows the secret: the home that was found, its score and the next best. **Begin** makes the playthrough of the
   player and writes its first save, to `playthroughs/` or the folder `PLAYTHROUGHS_FOLDER` names. Git ignores the
   folder. Begin with the same player a second time writes the same save again.

The page shows the icons of the set beside the words they stand for: the races, the abilities, the facets, the biomes,
and the glyphs of the vocations, the convictions, the looks, the household roles, the settlement kinds and the faction
types.

The player and what the playthrough adds to the world are types of `Play`. Until Begin is pressed the player is kept
in memory only: a restart of the app starts over. The play demo loads the save. The browser keeps the world and what
is unlocked, and the portrait of the player is stored with the pictures.

### The play demo

```powershell
dotnet run --project PlayDemo -c Release
```

Then open http://localhost:5290. It is the game of [docs/plans/first-play.md](docs/plans/first-play.md) as far as it
is built: the loop of a place.

* **The playthroughs**: the saves of the folder `playthroughs/`, the one written last first. A save is begun in the
  start demo. Loading one makes its world, which takes some seconds the first time.
* **The place**: where the player is, in words, with the settlement (its kind, its persons and households, its races
  and its temples), the wonder (what one sees and what people tell) and the land (the ground, the biome, the flora,
  the fauna and the resources). Its picture is wide and shows the land with the settlement or the wonder in it. A
  stored picture is shown at once, and a new one is made only when its button is pressed, as for every picture here.
* **Who is here**: every person of the settlement, those the player has met first, then those whose work is to meet
  people. The list is searched by name and filtered by household and by vocation. A click on a person meets it: the
  page shows what the player sees of it, its portrait, and its household, whose members can be met from there.
  Under it the player asks the person about a topic, by the questions of the topics the person offers, and the
  page shows what was said, on this visit and before. A closed topic is a button that waits, with the reason under
  the buttons, beside what the person thinks of the player as a word. What a person tells of the land is on the map at once. Where ComfyUI is up, an answer is
  in the words of the person, with the facts folded under it: a switch asks for the plain facts instead.
* **The map of what you know**: the land in the colors of the atlas, under a veil. A hamlet the player has seen or
  explored is in the color of its biome, land it has only heard of is a light grey and sea it has heard of a light
  blue, and land and sea it knows nothing of are under a dark-grey veil with no coast. On known land the map has the
  rivers, the lakes, the roads, the border of a kingdom and the names of the settlements and the wonders, italic and
  grey where only heard of, and from close by the three resources a hamlet the player has explored holds most of. The player is a red dot, and every step on offer stands at its hamlet as its
  hours: a click walks there. The map moves by dragging and has five zoom levels, from 640 to 40 m a pixel. A click
  on a hamlet says what the player knows of it: the place where it has been there, what it heard where it has not.
* **Where you can go**: a step to every neighbouring hamlet of land, clockwise from the north, with what the player
  has heard of it (its settlement or its biome, its ground, a wonder, another kingdom), whether a road leads there,
  the km and the hours. A click takes the step: the clock moves, the player arrives, and the save is written.
  Under the place, "Survey the land" explores the hamlet the player stands on, for some hours, and its resources are
  listed from then on.
* **The player**: its portrait, who it is, the day and the hour, how much it knows, its reason and what it is after,
  its abilities and its skills. Begin in the start demo carries the portrait of the player over, where one was made
  of the same looks.

The rules are those of `Play`: the demo holds one world and one playthrough and shows them. A restart loses nothing.
Past 400 kingdoms it evicts down to the 250 that were read last. Looking at the map makes no kingdom: land the player
knows nothing of is drawn from the cells alone.

### The voices

The lines of a talk are put into the words of a person on the ComfyUI machine that makes the pictures, by a workflow
of text. The address is the same: `http://192.168.0.191:8188`, or the one `COMFYUI_URL` or `--host` names.

```powershell
dotnet run --project Voices -c Release -- check
```

`check` says whether ComfyUI is up and has what each workflow of text needs. The other words of the command take a
person by its kingdom, its household and its slot, as the portraits do:

```powershell
dotnet run --project Voices -c Release -- prompt 0 0 17
```

```powershell
dotnet run --project Voices -c Release -- talk 0 0 17 0 theKingdom --tellings 3
```

```powershell
dotnet run --project Voices -c Release -- measure 6
```

`prompt` prints the text a line of the person is written from, and needs no ComfyUI. `talk` asks the person about a
topic (`introduction`, `thisPlace`, `theKingdom`, `theRoads`, `theKingdomsAround`, `vocation`, `business` or `howYouFare`, the
needs) and prints the facts and the line. The person has introduced itself by then and knows the stranger well. `measure`
asks every topic of some persons of the capital of the kingdom (0, 0) and prints every line with its facts, and how
many lines were taken at the first try, at the second, or not at all.

The workflow is `docs/llm_qwen3vl_text_gen.json`, an export of ComfyUI in its API format: a new model is a new export
and a new entry of `TextWorkflow`. The text for the model says who speaks (its name, age, race, vocation, household,
settlement, up to three traits from its facets and its strongest conviction), how it is to answer, and the question
with the facts. A line is read against its facts before it is taken, and asked for once more where it only recites
them or does not keep to them. The model is small and its lines are weak:
[docs/plans/first-play.md](docs/plans/first-play.md) holds what was measured.

### The portraits

The pictures of a person are made on a machine of the local network that runs ComfyUI. Its address is
`http://192.168.0.191:8188`, written in `Portraits/ComfyClient.cs`; the environment variable `COMFYUI_URL` or `--host`
names another.

```powershell
dotnet run --project Portraits -c Release -- check
```

says whether ComfyUI is up and whether it has the node types and the model files each workflow needs. A person is
named by its kingdom, its household and its slot in the household, 0 the head:

```powershell
dotnet run --project Portraits -c Release -- portrait 0 0 17
```

```powershell
dotnet run --project Portraits -c Release -- fullbody 0 0 17
```

`portrait` gives the portrait, and `fullbody` a full-body picture made from the portrait; it makes the portrait first
when there is none. `prompt` prints the two texts and needs no ComfyUI.

```powershell
dotnet run --project Portraits -c Release -- coat 0 -1
```

`coat` gives the picture of the coat of arms of a kingdom, and `prompt` with a kingdom alone prints its blazon and the
text of its picture.

The picture of a place is made by the play demo and has no command. Its text is that of `PlacePrompt`: the image
style, a wide view of the land, the biome and the elevation of the hamlet with what grows there, the sea where it is
near, and then the settlement (its kind, about how many houses and the race most of its persons are of), or that
nobody lives there, and the wonder by what one sees of it. The name of a place is in no picture. It is a picture of
1360 by 768 pixels, kept by the world seed and the hamlet (`H5_5-place.png`), so every playthrough of a world shares
it.

A picture is stored and made once. It is a file of 1024 by 1024 pixels in `pictures/<world seed>/`, named by the
person (`K0_0-H17-P0-portrait.png`), with a text file beside it that says what it was made from: the text, the
workflow and the seed of the picture, and for a full-body picture a fingerprint of the portrait it was made from. A picture that is stored is given back without ComfyUI. It is made again only
when what it would be made from has changed, when its portrait is new, or when `--again` asks for it. Git ignores
the folder. The seed of a picture follows from the world seed and the identity of the person, so a picture that is
lost comes back the same. `--seed` names another world, `--picture-seed` another picture of the same person,
`--workflow` another entry of the list and `--out` another folder than `pictures`. The environment variable
`PICTURES_FOLDER` also names another folder, for the command and both demos. Without it the folder is `pictures`
beside the solution, so all three share one store. `--style` and `--background` name
the image style and the image background of the foundation by their ids (`--style anime --background greenField`):
the pictures of a world are stored by its seed alone, so a picture in another style takes the place of the stored one.

The map demo shows the same pictures. With the layer Households on, every person of a household has a link
"page" that opens the page of the person in a new tab: who it is, its household, its looks, its stats, its grade and skills and its two
pictures. A stored picture is shown at once, and one that is not stored is made when the page asks for it, which
takes about ten seconds; "Make again" makes a new one. Without ComfyUI the page shows the stored
pictures only.

The text of a picture is written from the person and the foundation of its world, as
[docs/society-generation.md](docs/society-generation.md) section 9 has it: the image style and the image background
of the foundation, in both pictures. The portrait then holds the age, the sex and the race of the person, the
description of its life stage, the text its race has for the portrait, its colors and its hairstyle, the part of its
outfit above "Below:" and the accessories of the head and the neck. The full-body picture is made from the portrait:
it holds the age, the sex and the race again, with the height and the weight, both texts of the race, the whole
outfit and every accessory. The list of workflows is
`Portraits/ImageWorkflow.cs`: an entry names a workflow that ComfyUI exported in its API format and the inputs a
picture sets in it. Nothing is stored in the model: a person is still a Stub, and no generation state is kept.
