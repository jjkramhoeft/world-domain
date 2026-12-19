# Project goal

Contents: [The goal](#the-goal) · [The game it is for](#the-game-it-is-for) · [Five stated goals](#five-stated-goals) ·
[Principles](#principles) · [The parts](#the-parts) · [Phases](#phases) · [What is not a goal](#what-is-not-a-goal) ·
[Open questions that bear on the goal](#open-questions-that-bear-on-the-goal)

## The goal

To find out how a single-player game can be played in a generated fantasy world that is too large to explore to its
end and is full of individual people, and to build that world and the first of that game.

The project explores new gameplay and generation algorithms for map-based generated
worlds, using diffusion models and LLMs to populate huge worlds on demand, with a base map that is pleasing,
believable and able to carry the gameplay.

1. **A world from a seed.** An unbounded map and its society, generated on demand by rules, the same every time.
2. **A face and a voice for it.** Pictures from a diffusion model and words from an LLM, speech from text (TTS) and latent diffusion models for music, laid over what the rules made.
3. **A game in it.** A player who travels, meets persons, learns the world and makes progress in it.

## The game it is for

- **Single player**, one playthrough on one world.
- **The player is somebody of the world.** It is created as a person of a race with a reason to be adventuring, and
  the game finds a household of the world for it to come from.
- **The loop of a place**: arrive at a hamlet, look at the place and who is there, act, choose where to go, travel.
- **Eight experiences**, in this order of building:

  | Experience | What it gives the player | Details |
  | --- | --- | --- |
  | Travel | Exploration: new places, persons and quests |  |
  | Talk | Knowledge of the world, and a world that feels alive |  |
  | Gathering | An early income, and what crafting and trade need |  |
  | Trade | Wealth, and a way to change the world without violence |  |
  | Crafting | Progress, and goods to trade |  |
  | Fight | Fame and the progress of some skills. Not the main thing of the game |  |
  | Quests | Long goals, given by persons from what they need and want |  |
  | Building | A house, a farm or a workshop of the player's own |  |

- **Progress is knowledge, wealth and standing** more than strength: the map under its veil fills in, getting rich is
  progress, and earlier playthroughs unlock races, reasons, vocations and skills for the next (**inferred**).
- **The world is there before the player and without it.** A person has a household, a vocation, a belief, needs and
  troubles of its own, and tells of them.
- **The economy is static.** A player (even a rich one) cannot change the wealth of the game world.

## Five stated goals

| Goal | What it asks | Where it shows today |
| --- | --- | --- |
| A world larger than any player can reasonably explore, even with hours a day for half a year | A world with no edge and no upfront generation. Memory must not grow with the world | The world is unbounded. A kingdom is made when something asks for it, and `World` evicts and makes it again, identical |
| A very large number of people known to an active player | Every person an individual, cheap to make, with a stable identity. A record of who the player knows | About 1,700 persons in the median kingdom, each with a household, a vocation, looks, stats, skills and needs. `Knowledge` and `Memory` in `Play` |
| Geography, map, cities, factions, households and people are procedurally generated | Rules for every layer, and no hand-made content in a world: only lists to draw from | All eight kingdom generation stages are implemented. The hand-made part is the reference data |
| A fine balance between believability and wonder | Rules grounded in how the real world works, and a rationed amount of the strange | Research behind every layer of the map. 28 races, 140 wonder types at about one for every second kingdom, a Supernatural field, arcane flora and monsters only where it is high |
| Variation, exploration and progression that foster continued play and replayability | Kingdoms and places that differ. Something to find. A player that grows, and a reason to start again | Rich and poor land by the Prosperity field, local beliefs, rare skills, wonders with variants. The veil over the map. 16 reasons to be adventuring and the unlocks of earlier playthroughs |

Some minor inferred goals:

- **The same world on every machine, in any order of exploration.** It is what makes the rest possible: a save can
  point at a person by its identity, and a kingdom can be dropped and made again in the middle of play.
- **A world that hangs together.** A layer reads the layers under it, so a fact has a cause: the rivers give the
  height, the climate the biome, the biome the food, the food the persons, the land the wealth and the work of a
  household, and all of it the needs and the troubles a person tells of.
- **A world that can be shown and told from its data alone.** Every value of the reference data has the texts a
  picture and a line are made from, so a place, a person and a coat of arms can be pictured without anything written
  for that one place.
- **A game that runs on the user's own machines.** The pictures and the words come from ComfyUI on the local network,
  and the game goes on without it: a stored picture is shown, and an answer is its plain facts.
- **Play at a pace of minutes.** A place is a few minutes of play, a trade is one click, and no model stands between
  the player and what it wants to do.

## Principles

How the goals are pursued.

- **Derived, authored and played data**. What the generator makes is a pure function of the foundation and
  is only cached. What a model makes is stored and not made again. What play changes is laid over the derived
  data by identity. So the world costs nothing to keep, and nothing that has happened is lost.
- **No shared random stream**. Every draw is a hash of the seed, an identity and
  a purpose, from exactly specified arithmetic. No step depends on the order the kingdoms are made in.
- **The kingdom is the unit of work**, and every value reads a bounded neighbourhood.
  A kingdom moves through stages that only advance, and it only gains.
- **Rivers before height**. The land is fitted to the rivers, which is what
  gives the map its look and keeps each kingdom a closed drainage unit.
- **A rule decides, a model words it**. What a person tells is a rule and the knowledge has gained
  it before the LLM is asked. A line of the model is taken only where it keeps to its facts. A coat of arms is the
  truth, and its picture can be made again.
- **Scaled down, not thinned out**. A kingdom has the land of a real kingdom and one
  person for every 200, so that every person can be an individual.
- **Believability comes from sources.** The map rules, the vocations, the tools, the heraldry and the names are built
  on research. The invented part is marked as invented.
- **One name for one thing.** The readme is the source of every name, and a document that disagrees with it or with
  the code is reported before either is changed.
- **Only the generator writes the model.** Play, the pictures and the words are projects of their own and write no
  entity.
- **Demos before decisions.** Phase 2 is tried in prototypes (`StartDemo`, `PlayDemo`) and in `Play`, outside the
  domain model, so that a prototype does not decide the model. A cut that is not good enough is withdrawn
  (playthrough-and-travel.md).

## The parts

Seven parts.

### 1. The domain model

**Goal**: one small and exact vocabulary for the world, which the generator, the demos and play all share.

- **Holds**: the concepts of the readme. The foundation (seed, generator version, Parameter Set, image style and
  background), the entities (`Kingdom`, `County`, `Hamlet`, `Prospect`, `Wonder`, `Faction`, `Settlement`,
  `TravelRoute`, `Household`, `Person`, `Looks`, `Stats`, `Belief`), deterministic identities, the kingdom generation
  stages, and the Parameter Set with the numbers of every rule.
- **Where**: `model`, and the readme.

### 2. The map

**Goal**: an unbounded base map that is pleasing to look at, believable as land, and able to carry travel, trade and
settlement.

- **Holds**, in the order of its layers: three nested levels of cells (kingdom 128 km, county 32 km, hamlet 8 km),
  oceans and seas, mergers, elevation and bedrock, four fields (precipitation, temperature, prosperity, supernatural),
  rivers, lakes, the height map, 15 biomes and two overrides, 208 kinds of flora and 167 of fauna, 27 resources as
  potentials and deposits, the Prospects for cities, towns and villages, the travel network of roads, river routes and
  sea lanes, and the wonders.
- **Where**: [docs/map-generation.md](docs/map-generation.md), the reasons in
  [docs/map-generation-research.md](docs/map-generation-research.md), the code in `WorldGenerator` (one folder per
  layer), the view in `MapDemo`.

### 3. The society

**Goal**: who lives on the map, down to every single person, so that a place has people with a reason to be as they
are.

- **Holds**: 28 races sharing the potential population of a kingdom, seven to a kingdom. Factions: a ruling faction,
  an opposition where there is tension, and lesser factions. The name and the coat of arms of a kingdom. Beliefs, each
  one aspect of one God, local to a region of kingdoms. Cities, towns and villages with their names and races.
  Households with a wealth that follows the land. Persons with a name, a family, two ages, one of 51 vocations, looks,
  stats (abilities, facets, convictions), a grade and skills (92), and eleven needs with the stress that follows.
- **Where**: [docs/society-generation.md](docs/society-generation.md), the code in `WorldGenerator`, the plans under
  [docs/plans/](docs/plans/), a snapshot of 200 kingdoms in [docs/kingdom-statistics.md](docs/kingdom-statistics.md).

### 4. The reference data and the content

**Goal**: the hand-made material every world is drawn from, wide enough that worlds differ and written well enough
that a picture and a line can be made from it.

- **Holds**: the lists of `model/static`, each value with a description and a lore. Behind them the basis documents:
  the races ([docs/races-basis.md](docs/races-basis.md)), the 146 tools, the 140 wonders, the city and town names, the
  name models and lexicons of the three name generators, the looks (hairstyles, outfits, fabrics, accessories), the
  40 aspects of the beliefs, the figures of the coats of arms. The icon set: an icon for every race, biome, resource,
  ability and facet, and the glyphs of the views.
- **Where**: `model/static`, `WorldGenerator/Names`, `Icons`, and the basis documents under `docs`.

### 5. The pictures and the words

**Goal**: show and tell the generated world with a diffusion model and an LLM, without letting either decide anything.

- **Holds**: the portrait and the full-body picture of a person, with an expression from its facets. The picture of
  a place and of a coat of arms. The lines of a talk in the words of the person who speaks. For each, the text for
  the model is written from the data, the result is stored with what it was made from, and it is made again only
  when that has changed.
- **Where**: `Portraits` and `Voices`, both on a ComfyUI machine of the local network, with the workflows as exports
  under `docs`. Society-generation.md section 9 for the texts of the pictures.

### 6. Play

**Goal**: the game itself: travel, exploration and progression in the world, saved as a playthrough.

- **Holds**: the creation of the player (who it is, the find of its home, the sheet) and the start of play. The
  playthrough with its seed, clock, position, knowledge, memories and save. The step between neighbouring hamlets, the
  arrival, the place, meeting a person, the talk by five topics, and the check of a skill.
- **Where**: `Play` for the rules, `StartDemo` for the creation, `PlayDemo` for the game, the readme under
  "Playthrough", and the plans first-play.md and player-start.md.
- **Stands**: a first cut of the loop of a place can be played from creation to a walk across kingdoms. An earlier
  cut of free travel with checks was built and withdrawn.
- **Next, in the order the plan gives**: the inventory, gathering (which sets the difficulties of the checks),
  trade, crafting.

### 7. The workbench

**Goal**: keep the world trustworthy and the work resumable while the rules change every day.

- **Holds**: the map demo, where a rule is judged by eye. The tests, which hold every stage of the default seed as
  reference hashes and the invariants of the model (only the generator writes, a kingdom only gains, evicted data
  comes back identical, the order of generation does not matter). The measure commands that write the numbers behind
  a plan. One plan per change, with its status, the rulings of the user and a part "As built". The research notes
  with their sources, and the archive.
- **Where**: `MapDemo`, `WorldGenerator.Tests`, `Play.Tests`, `docs/plans`, `docs/research`, `docs/archive`.

## Phases

| Phase | Its goal | Stands |
| --- | --- | --- |
| 1. World generation development | Settle the algorithms and the parameters, judged by look and feel | Every stage is implemented. The parameters are not settled: they are still changed in code, and the world with them |
| 2. Gameplay development | The game client, and the mechanics of travel, exploration and progression, with what the player does persisted | Begun: first-play.md calls itself the first plan of phase 2, and its eight steps are built as a first cut |
| 3. Playable game, initial release | A game to release, with automated play and statistics of the world before launch | Not begun |

The two overlap today: play is built while the generator still changes, and what play needs sends work
back to the generator. The needs of a person, the skills and the wealth by the land were all made for play. The line
of the readme that says phase 1 was left for the user to move.

## What is not a goal

Decided against, or left out on purpose.

- **Multiplayer.** The game is modelled as single-player per foundation.
- **A real head count.** A city is the largest kind of place of its kingdom, not a place of thousands.
- **A simulation of history.** The derived data describes the start of play and never changes.
- **Terrain made for a wonder.** A wonder is told, not shaped: it stands on land that already fits it.
- **A model that decides.** No LLM chooses what a person knows or what the player learns, and no free typing to a
  person in the first cut.
- **A hosted model or a chat server of its own.** The words run through ComfyUI, beside the pictures.
- **Fight as the centre of the game.**
- **Uniform places.** A locked skill need not be found in most towns, and the poorest fifth of the land has next to
  no ore, salt or luxuries.
- **The real world by name.** No plain human race, and no church, religion or god of the real world in a text of a
  belief.
