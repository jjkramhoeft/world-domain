# Plan: the playthrough, the clock and travel

Status: **withdrawn** by the user on 2026-12-15, as not good enough. It was implemented on
2026-12-14 (commit bebb9be, where the code still is) and taken out again. Do not build from
it: what follows is kept as it was written, for its rulings and its measurements.

**Kept**, in the project `Play` and the readme ("Playthrough"): the player as it is created
(`Creation`, `Player`, `Sheet`, `Story`, `Reason`), the check of skills.md for the player or
a person (`Checks`), the type `Knowledge` with heard of and seen, the playthrough seed with
its draws, the clock in hours and the position at a hamlet.

**Taken out**: the log of actions with its replay and the saves, the ways and their barriers,
the leg and the pace, what the player learns on the way, the advance of the kingdoms ahead,
`TravelRaster` with what it added to `CostGrid` and `World`, and the step "On the road" of
`StartDemo`.

**What it showed**: a check of the way over the land failed for nearly every new player, so
the difficulties are to be set again before a check is asked; a barrier hardly mattered, as
the way around it cost about 4 % more; and a save of 100 legs took 13.6 s to replay. How a
playthrough is saved is open again (points 2 and 14).

The status as it stood: implemented 2026-12-14 in its eight steps, in the project `Play`, the step "On the
road" of `StartDemo` and `Play.Tests`; see "As built". Two measurements are open for the user:
the checks of a way over the land fail for nearly every player fresh from the creation (the
aim of "To measure" cannot be met on the scale of skills.md), and a save of 100 legs replays in
13.6 s, past the 10 s of point 14, so its snapshot is the next thing to build. The paces, the
off-road factor and the difficulties are still the first values of the plan.

The user ruled on its eleven points on 2026-12-14, and on four more that a review of the plan raised: see "Decided".
Three rulings differ from what the plan recommended: the log of actions is the truth of a
save (point 2), the player travels freely over the land, not only along the routes of the
network (point 5), and the position stays a hamlet, not a cell of 2 km (point 12). The design below is written to
the rulings. It is the first plan of phase 2 (project-goal.md, "Phases"): the first played data, and
the first thing the player does after the creation.

## What was asked

On 2026-12-14 the user asked what the first steps into gameplay development would be. The
answer put these first, in this order: what the player does minute to minute, a playthrough
that holds the played data and is saved, travel as the first mechanic, what the player
knows, a check resolved by the skills, and then one reason to be adventuring played to its
end. The user asked for this plan of the first part, and then ruled on its points.

## What is now

- **The readme defines played data** ("Derived, authored and played data") and the
  playthrough, and says nothing of it exists: played data points at derived data by
  identity and says what is different now. The world has no calendar, and how time is
  counted from the start of play is not decided.
- **`StartDemo` ends where play starts.** Its last page says where the player stands (the
  capital of the kingdom (0, 0)), what it knows, what it is after and the routes from where
  it stands. The player is kept in memory: a restart of the app starts over. Its `Player`,
  `Story` and `Part` are types of the demo.
- **The travel network** links the Prospects for cities and towns (map-generation.md
  section 16). A `TravelRoute` has a kind (road, river route, sea lane), its two ends by
  kingdom and hamlet, a cost and its stretches. A route has no identity of its own.
- **The cost grid** of section 16.1 gives every 2 km cell of a kingdom a cost of travel per
  km: on land the county factor (1 to 4, flat to mountains) times the biome factor (1 for
  grassland to 5 for ice and volcano), times 8 in a lake; at sea 0.3. It holds the
  estimated height of a cell and the links along the navigable rivers. It reads the
  Detailed stage only. It is `internal` to `WorldGenerator` (`Travel/CostGrid`): `World`
  builds it on demand (`World.CostGridOf`), holds it with the data of its kingdom and drops
  it with them (`Evict`, `EvictOldest`). Each grid is the kingdom's own cells with a margin,
  and `TravelBuilder` lays the grids of nine kingdoms on one raster for its search.
- **Two thirds of the villages are on no road**: 171 of 251 in the 3 × 3 kingdoms around
  (0, 0) of the default seed (map-generation.md section 16.4). A third of the persons live
  in villages. Free travel (point 5) reaches them all.
- **The check is on paper** (skills.md, "What reads a skill"): the ability plus twice the
  rank, plus two dice of six less 7, against a difficulty of 8, 12, 16, 20 or 26. Its table
  says which skill a route and a biome ask for. No code reads a skill yet. Mountaineering,
  Swimming, Pathfinding and the four crafts of the land are open skills: anybody can try
  them at rank 0.
- **The advance of a kingdom is not policy of the model** (readme, "Kingdom generation
  stage"). `World` advances a kingdom when it is asked to and evicts only when it is told.
  In `StartDemo` the find takes 7 s for a common race over kingdoms that are new, and under
  2 s over kingdoms it holds.
- **The braindump** lists what a game state holds: the changes to the world, the player
  and where it is (coordinates, kingdom, county, hamlet), the image style and background,
  and the ComfyUI workflow and model.

## Scope

In it: a playthrough that is saved and loaded, a clock, where the player is, travel over
the land and along the routes, the checks on the way, the advance of the kingdoms ahead of
the player, and what the player knows of the places and the routes.

Not in it: meeting persons and talking to them, the quest of the reason, the needs
(hunger, stress, health), money and prices, combat, anything that moves in the world while
the player travels, and a game client other than the demo page. Each is a plan of its own,
and the next one is the first interaction with a person of the world (see "Next").

## Decided

The user ruled on these on 2026-12-14.

1. **The played data lives in a new library project `Play`**, beside `Portraits`. It
   references `model` and `WorldGenerator` and is not generation code. `StartDemo`
   references it. `model` stays the derived data alone.
2. **The log of actions is the truth of a save.** A save holds the foundation, the
   playthrough seed and the actions, and a load replays them to the state: the clock, the
   position, the knowledge. *Against the recommendation*, which was to save the state and
   keep the log beside it: see "What was weighed" for the cost, and "Replay" for how the
   design meets it.
3. **Time is a whole number of hours since the start of play.** Day 1 begins at hour 0, a
   day is 24 hours, and there are no months or seasons yet. Only the player spends time:
   nothing in the world ages or moves with it in this plan, and the age of a person stays
   its age at the start of play.
4. **The hours of a way are its cost over a pace**, in cost a day, with 8 hours of travel
   in a day (24 on a sea lane: point 15). The costs of the generator already make a km of water about a third of a km
   of road, so one pace gives a boat its lead over a walker. The paces are to be measured
   (see "To measure").
5. **The player travels freely.** *Against the recommendation*, which kept the player to
   the routes and the villages on them. The player can go to any hamlet of land. The biome
   and the ground set the cost of the way, and some ground needs a skill: mountains need
   Mountaineering, and a river without a bridge needs Swimming. The user ruled that such
   ground asks a **check, and the player turns back on a failure**: anybody can try, and a
   trained player usually gets through.
6. **One check a leg** for the way, with the skill of what the leg mostly crosses. A
   failure makes the leg take half as long again. No harm yet. The checks of the ground
   that needs a skill (5) come on top.
7. **The randomness of play** goes through `Hashing` with a playthrough seed, drawn once
   when the playthrough is made, a purpose of its own (from 0x7c01) and the number of the
   action in the log, with the number of the draw within the action beside it, since one
   leg can make several checks. The same save and the same action give the same result, and two
   playthroughs of one world differ.
8. **What the player knows** is a set of identities, each **heard of** or **seen**, with
   the hour it was learned. It holds kingdoms, settlements, routes, factions, households
   and persons. What the player knows at the start comes from its `Story`.
9. **The play advances the kingdoms.** The kingdom the player stands in is Peopled and its
   bordering kingdoms are Settled. When the player sets out towards another kingdom, the
   advance of that kingdom starts at once, so the journey hides the wait.
   `World.EvictOldest` keeps the data of the kingdoms near the player.
10. **A save is a JSON file** in `playthroughs/` (or the folder `PLAYTHROUGHS_FOLDER` names),
    which git ignores, as `pictures/` is. A value of a list of `model/static` is written by
    its id, an entity by its identity. The save refuses to load into a world of another
    seed, and a save of another generator version loads with a warning.
11. **The words**: **clock**, **position**, **leg**, **pace**, **knowledge** with **heard
    of** and **seen**, and **action**, in a readme section under "Playthrough".

The user ruled on these the same day, on a review of the plan:

12. **The position is a hamlet**, not a cell of the cost grid. A hamlet is about 8 km across
    (some 16 cells of 2 km), so where a river or a ridge splits a hamlet, a way from it
    starts at its spot whichever side the player came from. That is accepted for the first
    cut.
13. **Mountaineering is checked on entering the mountains**: a step from a cell of a lower
    elevation into one of the elevation Mountains, or from another biome into a Volcano.
    Moving within them is slow (the county factor 4 and the slope) and asks no new check.
14. **The replay is measured, and a snapshot follows if it is slow.** A replay asks only
    the stages each action reads. If a save of 100 legs takes more than about 10 s to load,
    a snapshot of the state is kept beside the log as a cache, never as the truth.
15. **A ship sails day and night**: a sea lane counts 24 hours of travel a day, land and
    rivers 8.

## The design

### The playthrough

```
Playthrough (the save)
  Id                  a short name of the save, chosen by the player or made from its name
  Foundation          seed, generator version, image style, image background
  PlayVersion         the version of the rules of play the log was played with
  PlaySeed            drawn when the playthrough is made
  Log                 the actions, in order, each with its number and what it produced

State (replayed from the save, never written)
  Clock               hours since the start of play
  Player              the creation: the choices, the home and the sheet
  Position            at a hamlet, or on a leg
  Knowledge           identity → heard of | seen, with the hour it was learned
```

**The creation is the first action.** It holds the choices of the creation and the sheet
as the player left them (the abilities as moved, the facets, the convictions, the vocations,
the skills bought), and what the find produced: the home household by its `HouseholdId` and
the relation of the player to its head.

**A position** is one of two things:

- **At a hamlet**: its `KingdomId` and `HamletId`. Where a settlement stands on the hamlet,
  the player is at that settlement.
- **On a leg**: the way (see below), the hour it set out and the hour it arrives.

### Replay

Since the log is the truth, a load runs every action again. Two things make that safe:

- **An action keeps what it produced**: the hours a leg took, the roll and the result of
  each check, where the player ended. A replay compares what it gets with what is kept.
  The first action that differs is reported, and the load goes on with what the replay
  gets. So a change of a rule of play shows in a save as a warning at the action it first
  changed, and the save still loads.
- **The find is not run again.** It takes up to 30 s, and it is a pure function of the
  foundation and the choices. The replay takes the home from the creation, and checks only
  that the household still exists and is of the race of the player.

`PlayVersion` is raised by hand when a rule of play changes. A save of an older version
replays with the warning above.

**The cost of a replay** is the advance of the kingdoms: every action asks the stages it
reads (a leg the nine kingdoms around the player Settled), and each kingdom taken to Settled
takes the kingdoms around it to Planned. A replay asks only those stages: it does not take
the kingdoms the player stood in to Peopled, as play does (point 9). If a save of 100 legs
still takes more than about 10 s (point 14), the save gets a **snapshot**: the state after
its last action, kept beside the log as a cache. A load takes the snapshot where its
`PlayVersion` and its generator version are those of the app, and replays the log
otherwise. The log stays the truth: a snapshot is dropped whenever a replay is made.

### The way

A leg goes from where the player stands to a hamlet of land it chooses, by the cheapest way
over two kinds of steps:

- **Over the land**: the steps of the cost grid of section 16.1, between 2 km cells, the 8
  neighbours. A step costs its km times the cost of the cells times an **off-road factor**
  (first value 2, to be measured), raised by the slope as a road is. A step into the sea is
  not allowed: the sea is crossed by sea lanes only.
- **Along the network**: a route of the network from one of its ends to the other, at its
  own cost, and a road from or to a village it passes, at the share of its cost the
  stretch to the village is of its length. A route is a step only where the player stands
  at one of its ends or a village on it, so a way can leave the land for a road and the
  road for the land.

The cheapest way is found with Dijkstra over the cells of the kingdom the player stands in
and of the kingdoms that border it, laid on one raster as `TravelBuilder` lays them. A leg
ends within these nine kingdoms, and can pass through more than one border on the way.

**Ground that needs a skill**: a step into the mountains needs Mountaineering: from a cell
of a lower elevation into a cell of a county of the elevation Mountains, or from a cell of
another biome into one of the biome Volcano (point 13). A step across a navigable river (a link of
the rivers of the cost grid) or into a lake needs Swimming, unless the step is on a road,
which has its bridge or its ferry. Each such step is one **barrier**, and a river crossed
in a run of cells that are all river or lake is one barrier, not one a cell.

A way starts at the cell of the spot of the hamlet the player stands at: the spot of its
settlement where it has one, else the site of the hamlet (point 12).

The page offers two ways where they differ: the cheapest, and the cheapest without a
barrier, with the hours of each and the barriers of the first.

`CostGrid` is internal to `WorldGenerator`. `Play` needs it read: the plan makes a public,
read-only view of it (the kind, the cost per km, the estimated height and the river links of
a cell, and the raster of nine kingdoms `TravelBuilder` makes) over the grid `World` already
holds. It is no new cache, and a pure function of the Detailed stage, so no reference hash
moves.

### The checks

**The check of the way**, one a leg, when the player sets out:

| What the leg mostly crosses, by hours | Skill | Difficulty |
|---|---|---|
| A road, on foot | Running | 8 |
| A road, on a mount | Riding | 8 |
| A road, with a cart | Driving | 8 |
| A river route | Boating | 12 |
| A sea lane | None: the player is a passenger. Seamanship is locked, and a ship of its own waits for possessions | |
| Land off the routes, forest | Forest craft | 12 |
| Land off the routes, desert or thorn scrub | Desert craft | 12 |
| Land off the routes, ice or tundra | Ice craft | 12 |
| Land off the routes, marsh or mangrove | Marsh craft | 12 |
| Land off the routes, anything else | Pathfinding | 12 |

The biomes are those of the skills table of skills.md, in their final form (`Hamlet.Biome`). A leg over mountains is one step
harder (16). A failure makes the leg take half as long again, and the player is told why in
words (a wrong turn, a lost day to the weather).

**The check of a barrier**, one for each barrier of the way, when the player reaches it:
Mountaineering at 16 for mountains and a volcano, Swimming at 12 for a river and 16 for a
lake. On a success the leg goes on. On a failure the player **turns back**: the leg ends at
hamlet of the last cell before the barrier, with the hours spent to there, and the player
chooses again: try again, take the way without the barrier, or go elsewhere. A
second try is a new leg and a new check.

The check is the one of skills.md: the ability of the skill at the human age of the player,
plus twice its rank, plus two dice of six less 7, against the difficulty. It is a function
of `Play` that reads a person of the world as well as the player, for the plans after this.

### The pace

The way the player travels follows from the step and what it has: on a road and over the
land on foot unless it has a mount, on water by boat. First paces in cost a day: on foot 30,
on a mount 45, with a cart 25, by boat 30. A day is 8 hours of travel, and 24 on a sea lane,
where the ship sails on through the night: a sea stretch of a way takes its cost over 30
in days of 24 hours. Over the land the off-road factor makes a day on
foot about 15 km of flat grassland and 4 km of mountains.

### Actions

The first cut has three actions, each a record in the log:

- **Create**: the creation of the player and its home (above). The player stands at the
  start: the capital of the kingdom (0, 0).
- **Set out** to a hamlet, by one of the ways the page offers. The checks are made, and the
  position becomes the leg, to the destination or to the hamlet before the first barrier
  that was failed.
- **Arrive**: the clock moves to the hour of the arrival, the position becomes the hamlet,
  and the knowledge grows.

### What the player learns

| When | The player has seen | The player has heard of |
|---|---|---|
| The start | The settlement it stands in, its kingdom | The ruling faction of the kingdom, the routes from where it stands and the settlements at their other ends, and what its `Story` says it knows |
| It travels a leg | The routes it travels, the settlements of the hamlets the way passes through | The kingdom of a new border it crosses |
| It arrives at a settlement | The settlement, and the kingdom if it is new | The ruling faction of a new kingdom, the routes from the settlement and the settlements at their other ends, the villages on those routes |

The persons and the households of a settlement are not learned here: meeting them is the
next plan. Knowledge only gains in this plan.

### The page

`StartDemo` gets a fifth step after "The start": **On the road**.

- The clock, as day and hour.
- The map around the player, with the places it has seen and those it has heard of, drawn
  apart, the routes it knows and the way it has come. The secret places of its story stay
  hidden as they are on the page of the start.
- A click on the map picks a destination. The page shows the ways to it: the hours at the
  pace of the player, the skill of the check of the way, and each barrier with its skill.
- The places it has heard of, as a list to pick a destination from.
- The last few actions with their checks in words: the skill, the score, the roll, the
  difficulty, and what it cost.
- Save, and a list of the saves to load. A load skips the creation, and shows the warning of
  a replay that differs.

## What changes in the readme

The readme decides the names, so it changes first:

- "Playthrough": the clock, the position, the leg, the pace, the knowledge with heard of and
  seen, and the action.
- "Derived, authored and played data": the played data of a playthrough is its log of
  actions, and the state of the playthrough is replayed from it and the foundation. The
  readme says played data is stored as the truth and cannot be recomputed: the log is what
  is stored, and the state is what is recomputed from it.
- "Travel network": the network is what play reads for roads, river routes and sea lanes,
  and play also crosses the land off it.
- "Status": what of phase 2 is built.

## Steps

1. **The readme**, as above.
2. **The view of the cost grid** in `WorldGenerator`, public and read-only, over the grid
   `World` holds. The reference tests hold that no hash moved.
3. **`Play`**: the playthrough, the log, the replay, the save and the load, the check of
   skills.md, and the draws of play.
4. **Travel**: the ways to a hamlet, the barriers, the checks, the hours, the arrival, and
   the advance of the kingdoms ahead.
5. **Knowledge**, as the table above.
6. **The page** of `StartDemo`, and the move of `Player`, `Story` and the rest of what the
   creation holds from `StartDemo` to `Play`.
7. **`Play.Tests`**: a save replays to the same state, the same save and the same action
   give the same result, two playthrough seeds give different checks, a replay with a
   changed rule warns at the first action it changes, knowledge only gains, the way never
   steps into the sea, and a road is cheaper than the land beside it.
8. **Measure**, as below, and set the paces, the off-road factor and the difficulties.

## To measure

- **The hours of the ways** in the 5 × 5 kingdoms around (0, 0) of the default seed: from
  every settlement to the settlements of the kingdoms around it, by road and over the land,
  in days at each pace. How many days it takes to cross a kingdom. A leg of more than 10
  days, or a way over the land that beats a road between the same two places, says the
  paces or the off-road factor are wrong.
- **How often a way has a barrier**, and how much longer the way without one is.
- **How often a check fails** for a player fresh from the creation, at each difficulty and
  by the skills a vocation gives: a failure on one leg in four or five is the aim, and a
  failed barrier in one of three or four for an untrained player.
- **The time of a way**: Dijkstra over the 2 km cells of 3 × 3 kingdoms. It should take
  well under a second, or the page needs a coarser grid.
- **The wait at a border**: the time to take a kingdom to Peopled and its neighbours to
  Settled, from a world that holds the kingdoms around the start. It should hide behind a
  leg of a day or more.
- **The time of a replay** of a save of 100 legs, without the find, from a fresh world: the
  advance of the kingdoms is most of it. Over about 10 s, the snapshot is built (point 14).
- **How many settlements the player has heard of** after 10 legs: whether the map fills too
  fast or too slow to be worth looking at.

## Done when

A player made in `StartDemo` is saved, the app is restarted, and the save is loaded by
replay. The player travels 10 legs across at least two borders of kingdoms: among them a
leg on a road, one on a water route, one over the land to a village on no road, and one
with a barrier, each with its hours and its checks in words. Its knowledge grows as the
table says. The same save with the same actions gives the same clock, the same checks and
the same knowledge. `Play.Tests` passes, and no reference hash of the generator has changed.

## As built

What was built, where it differs from the design above or settles what it left open, and
the measurements.

**Where it is.** `Play` holds the creation (`Creation`, `Player`, `Sheet`, `Story`, `Part`,
`AddedPerson`, `Relation`, `Reason`, moved from `StartDemo`), the save (`Playthrough`, the
actions `CreateAction`, `SetOutAction` and `ArriveAction`, `LegResult`, `PlayJson`,
`SaveStore`), the session that plays and replays them (`Session`, `PlayState`, `Position`,
`Leg`), the check (`Checks`, `ICheckTaker`, `PersonTaker`, `CheckResult`), the ways
(`Network`, `WayFinder`, `Way`, `WayStep`, `Barrier`, `Clock`), the knowledge (`Knowledge`,
`Learning`) and the numbers (`Rules`, `Pace`, `Draws`). The view of the cost grid is
`TravelRaster` in `WorldGenerator/Travel`, made by `World.TravelRasterAround`: the nine
kingdoms laid out as `TravelBuilder` lays them, with the kind, the cost per km, the height,
the kingdom, the hamlet, the elevation, the lakes and the river links of each cell, and the
step of the land as a road pays it without its half bridge. `CostGrid` keeps three arrays
more (the hamlet, the elevation and the lake of a cell), filled where it already reads them;
`TravelBuilder` was left on its own raster, not moved onto the view. No reference hash moved:
the 504 tests of `WorldGenerator.Tests` pass.

**The draws** are `Hashing.Hash4(play seed, purpose, number of the action, number of the
draw)`: 0x7c01 the dice of a check, 0x7c02 the words of a failed check of the way. The play
seed is drawn with `RandomNumberGenerator` when the playthrough is made.

**The hours.** A step takes its cost over the pace in days of 8 hours of travel, on every
kind of step. On land and on the rivers every 8 hours of travel are followed by 16 of rest;
on a sea lane the hours of travel run on, as the ship sails through the night (point 15). So a
stretch of sea takes a third of the hours on the clock that the same cost takes on land. The
sentence of "The pace" ("its cost over 30 in days of 24 hours") also reads as the same time on
the clock as on land, with only more hours of travel: the first reading was built, since the
second would make point 15 change nothing a player sees. A leg takes at least an hour.

**The barriers.** A step from a dry cell into a cell of a river link or a lake is one barrier,
so a run of wet cells is one, as the design says; a step into the cell of the destination is
none, so a settlement on a river bank is reached without swimming. A way is "a leg over
mountains" (one step harder) when a quarter of its hours of travel or more are in the
mountains: the design named no share. A failed barrier ends the leg at the end of the step
before it.

**The check of the way** goes by the most hours of road, river, sea and the grounds of the
land (forest, desert, ice, marsh, other land), a tie to the first in that order. On a failure
the hours are half as long again, with one of six reasons in words.

**The cell of a spot** is the nearest land cell within two cells of it: a spot on a coast or a
river can fall in a wet cell. A road is split at the villages it passes by the share of its
length, and a village is on a road where its spot is a point of the road.

**The story** knows its places by identity: a `Part` has the `SettlementId` of its place, so
the start can tell the player of them without a position.

**The sheet** the creation holds is what the page shows, every value resolved: the
abilities fully grown with what was bought, the facets, the convictions, the grade, and every
skill with a rank, and the locked skills the player can try at 0. `StartHost` makes it with
the sums of the sheet.

**The kingdoms ahead** (point 9) are advanced on a task of their own as the player sets out
and arrives: the kingdom of the end of the leg Peopled, its eight neighbours Settled, and
`EvictOldest(300)`. Every use of the world, the demo's and the session's, locks one gate. A
replay starts none.

**The page.** The step "On the road" draws the land only (`MapRenderer` without travel and
Prospects), centred on the player, 1.6 kingdoms across (0.23 km a pixel), and draws over it
what the player knows: the places, seen filled and heard of hollow, the routes, seen solid
and heard of dashed, the legs it came by, and the ways it is weighing. A click on land, or on
a place of the list, gives the ways there with their hours and the player's chance at each
check. Begin is a button of "The start"; the saves are listed on the first step and on this
one. A save of another world loads that world first. The secret places of the story are not
drawn on the road at all.

### Measured

On the default seed, the player made from the head of a household of the kingdom (0, 0), on
foot, from the capital of (0, 0):

- **The ways to every settlement of the nine kingdoms** (`WayTests`): 365 of 366 are reached. A search takes about 7 ms, so the two ways of a
  destination take well under the second of "To measure". On foot the median is 9.6 days
  and the longest 65.5. A road costs about half of the land beside it (29.4 against 60.9 on
  the road the test measures).
- **Barriers**: 44 of the cheapest ways have one; 36 of them have a way without, at about
  1.04 times the cost.
- **A tour of 100 legs** (`PlayMeasureTests`, run with `PLAY_MEASURE=1`; the tour goes in turn
  to a road, a village on no road, another kingdom and a water route): played in 13 s. The
  median leg is 3.3 days and 33 of 100 legs are longer than 10 days: the tour picks the
  farthest place of another kingdom on one leg in four, and a failed check makes a leg half
  as long again. A kingdom is about 128 km across, and a day on foot over flat land about
  15 km, so crossing one over the land takes some 9 days: that is the pace and the off-road
  factor as the plan set them, not a fault.
- **The checks of that tour**: Running at 8 failed 5 times of 41; Boating at 12, 2 of 6;
  Desert craft at 12, 2 of 3; Forest craft at 12, 22 of 22; Pathfinding at 12, 18 of 18; and
  at 16 all 10. Of the barriers, Mountaineering at 16 failed 7 of 7 and Swimming at 12, 6 of
  12; 13 legs of 100 turned back. The aim of "To measure" (a failure on one leg in four or
  five, and a failed barrier in one of three or four for an untrained player) cannot be met
  on the scale of skills.md: an untrained ability of 7 makes Easy (8) only 42 % of the time,
  and the table of skills.md gives it 3 % at Normal (12). Lowering the difficulties, giving
  the check of the way to the best of the skills of travel, or a lower step than Easy, is
  for the user to rule on. The difficulties are left as planned.
- **The replay** of that save (201 actions, 83 KB) in a fresh world: 13.6 s, with 313
  kingdoms held. That is past the 10 s of point 14, so the snapshot follows.
- **Knowledge**: 50 settlements known after 10 legs, 198 in 29 kingdoms after 100. The map
  fills at a pace worth looking at.
- **In the page**: Begin takes about 0.3 s once the find has run.

## What was weighed

- **Played data in `model`.** The model is the derived data, and "only the generator writes
  the model" is held by `ModelTests`. A playthrough is written by play, so it is the one
  thing that cannot be in it without breaking that rule.
- **The state as the truth, with the log beside it** (recommended, ruled against). A save
  would load the same after any change of a rule. With the log as the truth a change of a
  rule of play changes the state of every save that is replayed. The design meets it with
  the results kept in the log and the warning at the first that differs. In return the log
  is small, exact, and is already the automated play of phase 3.
- **Travel along the routes only** (recommended, ruled against). Cheaper: no way over the
  land, no barriers, no view of the cost grid. But two thirds of the villages could not be
  reached, and the land between the roads would be a picture only.
- **Travel by the km of the stretches.** Simpler to explain, but it throws away what the
  cost knows of the slope, the biome and the landings.
- **A minimum rank for ground that needs a skill**, or a rank and a check. The user ruled
  for a check alone: anybody can try.
- **A check for every day of a leg.** More true to a long journey, and more rolls than a
  player wants to read before anything else is at stake.
- **Advance on arrival, with a wait on the page.** Simpler, and the wait is shown every
  time a border is crossed.
- **The save in the browser**, as the world and the unlocks are kept today. A save is worth
  more than a setting, and a file can be read, copied and kept.
- **A game engine now.** The open questions are about the mechanics, not the drawing. The
  web page of `StartDemo` shows the map, the icons and the pictures already.

## Next

The plan after this one: arriving in a settlement, the player sees some of its households
and can meet a person, with an interaction check against the skills and the facets of that
person (skills.md, "What reads a skill"). Then one reason to be adventuring played to its
end, with the knowledge of this plan as what the player has found out.

## Open

- **A position finer than a hamlet** (point 12): a cell of the cost grid, if a hamlet split
  by a river or a ridge proves a nuisance in play.
- **The sea off the lanes**: a boat of the player's own, and Seamanship and Navigation,
  wait for money and possessions.
- **Time in the world**: whether persons age, die or move as the clock runs, and how the log
  says so.
- **The cost of travel** in money, food and rest, and harm from a failed barrier, which wait
  for the needs.
- **A mount and a cart**: the paces name them, and nothing gives the player one yet. Until
  something does, the player walks, and a player of a Comfortable or Rich household could
  start with a mount.
- **The pictures of a save**: the braindump puts the ComfyUI workflow and model in the game
  state. The pictures are kept by world seed now, not by playthrough.
