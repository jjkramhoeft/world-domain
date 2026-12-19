# Plan: the first parts of play

Status: **built** on 2026-12-15, all eight steps, as a first cut: see "Where it stands" and
"As built". It turns the part "Game Play Planning" of [braindump.md](../../braindump.md) into
a plan for the first parts of the game. The user
ruled on its thirteen points that day: see "Decided". Three rulings differ from what the
plan recommended: everybody of a settlement is listed (point 7), a talk costs no time
(point 8), and the LLM runs through ComfyUI (point 10). The design below is written to the
rulings. The readme has what was built, in its parts "Playthrough" and "Build and run".

It is the first plan of phase 2 (project-goal.md, "Phases"), in the place of
[playthrough-and-travel.md](playthrough-and-travel.md), which was built and withdrawn. It
does not build from that plan. It keeps what that plan left in the project `Play`, and it
reads its measurements.

## Where it stands

Written on 2026-12-15, at the end of the day the plan was made and its eight steps were
built. Read this first when the work is taken up again.

**Built**: all eight steps. The loop of a place is played in `PlayDemo`: a save from the
start demo is loaded, the player looks at the place and its picture, meets the persons of a
settlement and asks them about four topics, hears the answer in the words of the person
where the text model is there, walks on by a step, and sees what it knows on the map. "As
built" holds each step with what differs from the design and what was measured.

**Committed**: steps 1 to 5, in the commit 3686af0 ("play 1"). **Not committed**: steps 6,
7 and 8, the persons, the pictures, the talk and the project `Voices`.

**Tests**: all 579 pass, 72 in `Play.Tests` and 507 in `WorldGenerator.Tests`.

```powershell
dotnet test world-domain.slnx -c Release
```

**To play**: create a player in the start demo and press Begin on its last page, then load
the save in the play demo. A save of the tests is there to load at once,
`playthroughs/jennah-math-bb9aac7d.json`: a potter in the town Torvtorg on day 20, who has
met three persons and asked each of them. Git ignores the folder.

```powershell
dotnet run --project StartDemo -c Release
```

```powershell
dotnet run --project PlayDemo -c Release
```

### What to do first

1. **Look at ComfyUI.** It stopped answering at 192.168.0.191:8188 on 2026-12-15 during the
   fourth measurement of step 8, after some 330 lines within the hour. The machine still
   answered a ping, and the port took a connection and said nothing. Why is not known. The
   game goes on without it: the answers are the plain facts, and a stored picture is shown.

   ```powershell
   dotnet run --project Voices -c Release -- check
   ```

2. **Try the talk with ComfyUI up.** The last change of step 8, a second try after a line
   that only recites its facts, was measured by the command and not seen in the browser.

   ```powershell
   dotnet run --project Voices -c Release -- measure 6
   ```

3. **Read "The words of a person are weak"** in "As built", step 8, and decide where the
   talk goes from here: another model, another text for the model, or the plain facts.

### For the user to look at

Built without a ruling, or measured with a result worth a look:

- **The pace** (step 2): one step takes 83 hours, and 12 % of all steps more than 16. The
  pace, the share of a road and the factors of the ground are first values in `Rules`.
- **A hamlet that is only heard of is washed out** on the map (step 5). Point 6 gives it the
  color of its biome, as a hamlet that was seen.
  Since 2026-12-19 docs/plans/map-veil.md replaces this: a hamlet heard of is grey, and one
  beside a hamlet the player has been to is in sight and in color.
- **What the player sees of a person** (step 6): everything that shows, and nothing of its
  abilities, its facets, its convictions and its skills.
- **The topic "Somebody" is left out**, and a person under 5 tells nothing (step 7).
- **The words of a person** (step 8): since 2026-12-19 a person chats ("A person chats" in
  "As built"): nine answers of ten come in words of the model, with small talk that is true
  of nothing in the world.
- **The host evicts** past 400 kingdoms, down to 250 (step 4): a guess.
- **The readme says the project is in phase 1.** "What changes in the readme" moves it to
  phase 2 when this is built. The line was left for the user.
- **The port 5290** is also that of the launch setting `map-demo-5290`.

**Not tried**: the copy of the portrait of the player at Begin, with a portrait of the same
looks in the store (step 6).

## What was asked

On 2026-12-15 the user asked for the braindump as a document for the implementation of the
initial parts of the game. The braindump says what the game is to feel like, what it needs
and what the player does minute to minute. The game is a single player game.

### The eight experiences

| Experience | What it is | What it gives the player | Where it starts | When |
|---|---|---|---|---|
| **Travel** | Moving between hamlets, counties and kingdoms. The world is shown on a map (the atlas) and by a view of the place the player is at, in text and pictures | Exploration: new places, persons and quests | Between neighbouring hamlets. Other travel modes and longer distances are unlocked later, by a skill of the player or by a ride that is bought | First |
| **Talk** | Talking to a person | Knowledge of the kingdom. A person with a fitting skill, vocation or knowledge tells of the kingdoms around it and can unlock a way of travel to them. The world feels alive | Anybody in the place | Second |
| **Gathering** | Taking food, herbs and other resources from the land. Hunting is gathering, not fighting | An early way to earn money, and what crafting and trade need | Mainly in the hamlets without a settlement | Later |
| **Trade** | Buying better gear, food and outfits, and selling what was gathered or crafted | Wealth, and a way to change the world without violence. Getting rich is progress | The shopkeepers and traders of the place. Later an estate and persons earn for the player | Later |
| **Crafting** | Making things | Progress, and goods to trade | In a settlement, with a household of a fitting vocation | Later |
| **Fight** | Against beasts or persons. The player can fight or flee | Fame, and the progress of some abilities and skills. It is not the main thing of the game | | Postponed |
| **Quests** | Long goals, given by persons from what they need and want | A reason to go on | | Postponed |
| **Building** | A house, a farm or a workshop of the player's own | A place in the world. It can help crafting and trade, earn money and fame, and house companions | | Postponed |

Two things the braindump says of how it is to be played:

- **Trade is quick.** Its view is simple and fast. No small talk and no haggling written by
  an LLM stands between the player and a sale.
- **Travel gets dangerous later.** Setbacks and meetings with beasts on the way come in a
  later phase.

### The needed components

| Component of the braindump | Where it is in this plan |
|---|---|
| A game map with a travel view | "Knowledge and the map", "Travel by steps" |
| A way to keep what and where the player has found | "The playthrough and its save", "Knowledge and the map" |
| A view of the place with text, pictures and a list of persons | "The place" |
| A view and a model of dialog, and an LLM that writes its text | "Talk" |
| A way to keep what has passed between the player and a person | "The memory of a person" |
| An inventory, as a model and a view | "Later": inventory |
| Gathering, as a view of its own or a part of the place | "Later": gathering |
| Crafting, as a view of its own or a part of the place | "Later": crafting |
| A quest system | Postponed |
| Building, estate and construction | Postponed |

### The loop

**The loop of a place**, a few minutes of play:

```text
arrive at a hamlet ─▸ look: the text and the pictures of the place, and who is there
        ▴                 │
        │                 ▾
     travel ◂─ choose ◂─ act: talk, trade, gather, craft, a step of a quest
```

## What exists

- **The types of play** (`Play`): the player as it was created (`Creation`, with `Player`,
  `Sheet` and `Story`), the `Position` at a hamlet, the `Clock` in whole hours, the `Draws`
  from the playthrough seed, `Knowledge` (kingdoms, settlements, routes, factions,
  households and persons, each heard of or seen, with its hour; no hamlets and no wonders),
  and the check of a skill (`Checks`) with its difficulties in `Rules`. No rule fills the
  knowledge, and nothing holds the parts together: there is no type for a playthrough.
- **The creation ends in memory.** `StartDemo` makes the `Creation` (`StartHost.CreationOf`)
  and shows where the player stands: the capital of the kingdom (0, 0). A restart of the app
  starts over.
- **The place is all in the model.** A `Hamlet` has its biome, its flora, its fauna and its
  resources (`Resources.Listed`), a `Settlement` its name, its kind and its temples, a
  `Household` its wealth and its persons, a `Person` its vocation, its grade, its skills,
  its stats and its looks. A kingdom holds at most one `Wonder`. Nothing is missing to
  describe a place. The most populated hamlet holds 724 persons.
- **The neighbours of a hamlet are not in the model, and the cell map has them.** A
  `Hamlet` does not list them. `CellMap.HamletShapeOf` gives the `HamletShape` of any
  hamlet, with its `Neighbours`: the hamlets around it, across the border of a kingdom too.
  They need no stage. (The plan first said no method gave them: see "As built".)
- **The cost of the land** (map-generation.md section 16.1): the county factor (1, 1.15,
  1.8 and 4, from flat land to mountains) times the biome factor (`BiomeFactors.RoadCost`:
  1 for grassland to 5 for ice and volcano). The cost grid itself is internal to the
  generator.
- **The map** is drawn by `MapRenderer.Render`, and its base map `Atlas` is made "for a map
  to be played on". `MapDemo` serves it as tiles.
- **The pictures** (`Portraits`): `ComfyClient` is a machine on the local network,
  `PictureStore` keeps what it made, and `PicturePrompt` writes the text of a picture from
  the data. A picture of a place does not exist.
- **What the withdrawn plan measured**: a check of the way failed for nearly every new
  player (an untrained ability of 7 makes Normal 3 % of the time), so no check can be asked
  before the difficulties are set again. A kingdom is about 128 km across and a hamlet 8 km.
  A save that was replayed from its log took 13.6 s after 100 legs. A peopled kingdom takes
  0.1 to 0.2 s to make again while its neighbours are held.

## Decided

The user ruled on these on 2026-12-15.

1. **The scope**: the loop of a place is planned in full, talk after it in full, and the
   inventory, gathering, trade and crafting as outlines. Quests, building and fight stay
   postponed.
2. **A new web project** beside `MapDemo` and `StartDemo` holds the game. The rules of play
   are in the library `Play`.
3. **The state is the truth of a save.** A save holds the state of the playthrough itself.
   It is not replayed from a log of actions, so it loads at once, and a change of a rule
   does not change an old save.
4. **The dialog is written by an LLM on a machine of the local network**, as the pictures
   are made by ComfyUI. Point 10 says which.

The user ruled on these the same day, on the nine points the plan had left to rule on.

5. **The names** are those of "Names": `PlayDemo` and `Voices` for the projects, and the
   words place, step, veil, topic, memory, item and inventory.
6. **The veil shows shapes only.** Of a hamlet the player knows nothing of, the map shows
   the sea, the coast and the land as shapes and nothing else.
7. **Everybody of a settlement is there, as a list.** *Against the recommendation*, which
   was a draw of up to 12 persons on every arrival. The place lists every person of the
   settlement, to search and to filter by household and by vocation. Nothing is drawn.
8. **A talk costs no time.** *Against the recommendation*, which was an hour for a talk.
   Only a step moves the clock for now, and the clock stays in whole hours.
9. **The player picks topics.** It types nothing in the first cut.
10. **The LLM runs through ComfyUI**, on the machine that makes the pictures, with
    workflows of its own. *Against the recommendation*, which was a chat server named by
    settings. The reason of the user: the Qwen model then stays in the memory of the
    graphics card at all times, and no time is lost to loading it. The user defines the
    details later (see "Open").
11. **The lines of a talk are kept in a file beside the save**, one per playthrough.
12. **A step asks no check in the first slice.** Later, once gathering has set the
    difficulties again, only hard ground asks one: mountains, ice and desert.
13. **Only the player spends time**, in the whole of this plan. Nobody ages, dies or moves,
    and a person is always in its settlement.

## Names

The user ruled for these names (point 5). They go into the readme when they are built. The
braindump says NPC: the readme's word is **person**. Its fog of war is the **knowledge** of
the readme: what is not known is under the veil.

| Word | What it is |
|---|---|
| `PlayDemo` | The new project: the game as a web app, on http://localhost:5290 |
| `Voices` | The new project that writes the lines of a person, on ComfyUI |
| **Place** | A hamlet as the player meets it: the land, the settlement and the wonder if it has them, and the persons of the settlement |
| **Step** | A move of the player from a hamlet to a neighbouring hamlet |
| **Veil** | What covers the map where the player knows nothing |
| **Topic** | What the player asks a person about |
| **Memory** | What a playthrough holds of a person the player has met |
| **Item**, **inventory** | A thing the player owns, and all of them |

## The first slice: the loop of a place

The player arrives, looks, and travels on. Nothing else can be done yet, and everything
later hangs on these five parts.

### The playthrough and its save

A `Playthrough` in `Play` holds what the readme says a playthrough is:

- the **foundation** it is played on: the seed text, the image style, the image background
  and the generator version;
- the **playthrough seed** and the **number of actions** so far, since a draw of play is a
  hash of the two (`Draws`);
- the **creation** (`Creation`);
- the **hour**, the **position** and the **knowledge**;
- later the memory of the persons and the inventory.

It is saved as one JSON file, after every action, in `playthroughs/` (or the folder
`PLAYTHROUGHS_FOLDER` names), which git is to ignore as it does `pictures/`. A value of a
list of `model/static` is written by its id and an entity by its identity. A save names a
version of its own format. It refuses to load into a world of another seed, and it loads
with a warning where the generator version differs.

An **action** is one thing the player does that changes the state: a step, and later a
topic, a sale, an hour of gathering. Each action is applied by one method of `Play` that
takes the playthrough and the world and leaves the playthrough changed, so the rules can be
tested without a page.

"Begin" on the last page of `StartDemo` writes the first save: the creation, hour 0, the
position of the start and what the `Story` knows. `PlayDemo` lists the saves and loads one.
It has no creation of its own.

### The place

What the player sees where it stands, made from the model alone:

- **The land**: the kingdom, the county with its elevation, and the hamlet with its biome,
  its flora, its fauna and its listed resources.
- **The settlement**, where one stands on the hamlet: its name, its kind, whether it is the
  capital, its races and its temples. And the **wonder**, where the hamlet holds it: what
  one sees and what people tell (`WonderType`).
- **Who is there**: every person of the households of the settlement (point 7). A hamlet
  without a settlement has nobody.

**Who is there** is a list of the whole settlement: up to 724 persons. It is searched by
name and filtered by household and by vocation, and it puts first the persons the player
has met and then those of the vocations that meet the public: Innkeeper, Shopkeeper,
Merchant, Carter, Sailor, Guard, Priest, Entertainer, Healer, Beggar. Nothing is drawn and
nothing of it is kept in the playthrough: the list is the derived data of the kingdom, and
the order is a matter of the view. As nobody moves (point 13), the same persons are there
on every visit.

**The text** of a place is built from the data, without an LLM: a sentence for the land,
one for the settlement, one for the wonder. A text written by the LLM is authored data and
comes with talk, when the machine is there.

**The picture** of a place is a new `PlacePrompt` in `Portraits`, beside `PicturePrompt`:
the biome, the elevation, the kind and the lead race of the settlement, or the sight of
the wonder, in the `ImageStyle` of the foundation. `PictureStore` keeps it by the world
seed and the hamlet, with a seed purpose of its own (0x7b05). As everywhere, a stored
picture is shown at once and a new one is made only when it is asked for, so that play asks
nothing of ComfyUI.

### Travel by steps

The player moves from the hamlet it is at to a **neighbouring** hamlet: one whose cells
touch its own. It asks one thing of the generator: the hamlets around a hamlet, also across
the border of a kingdom (a method of `World`, on top of `CellMap.Hamlets.Neighbours`).

- **Where a step can go**: to a land hamlet. An ocean hamlet takes a boat, which is a
  travel mode of later.
- **The hours of a step**:

  ```text
  hours = km between the two sites · county factor · biome factor of the hamlet entered ÷ pace
  on a road of the travel network between the two: half of it
  ```

  rounded up to whole hours. The two factors are those of map-generation.md section 16.1,
  and the pace is a first value in `Rules`: 4 km an hour. A step of 8 km over flat grassland
  is then 2 hours, and 1 on a road. The same step into mountains under ice is 40 hours.
- **No check and no harm** (point 12). The braindump leaves setbacks for a later phase, and
  the checks of the withdrawn plan failed nearly always. A step always arrives.
- **What a step does**: the clock moves by its hours, the position changes, and the player
  learns of the place (next part).
- **The kingdoms ahead.** The kingdom the player is in is Peopled, and the kingdoms around
  it are Settled, so that the settlements across a border have their names. A step into
  another kingdom peoples it. `World.EvictOldest` keeps the kingdoms near the player.

The page offers the steps as a list beside the map and on the map itself: the name of the
settlement or the biome of the hamlet, the direction and the hours.

### Knowledge and the map

`Knowledge` gains two kinds of identity: **hamlets** and **wonders**. What the player
learns, and when:

| When | What | How well |
|---|---|---|
| At the start | What the `Story` knows: the settlement it stands in, the kingdom, its ruling faction, the settlements one link of the travel network away | The place it stands at seen, the rest heard of |
| On arrival at a hamlet | The hamlet, its settlement, its wonder, the kingdom | Seen |
| On arrival at a hamlet | The neighbouring hamlets, with their settlements and wonders | Heard of |
| On opening a person of the list, or talking to it | The person and its household | Seen |
| From a topic of a talk | What the person tells | Heard of |

An arrival does not make the persons of the settlement known. With everybody on the list
(point 7), it would put 724 persons into the knowledge at the gate of a city. A person is
seen when the player opens it or talks to it: that is when the player has met it. This
follows from the ruling and was not ruled on itself.

**The map** of `PlayDemo` is the atlas of `MapRenderer` as tiles, with three states of a
hamlet (point 6):

- **Unknown**: under the veil. The veil is thin: the sea, the coast and the land show as
  shapes, and nothing else.
- **Heard of**: the biome in its color, the settlement or the wonder with its name, and the
  roads between hamlets that are known.
- **Seen**: as heard of, with the icons of its resources, and the place can be opened.

Since 2026-12-19 docs/plans/map-veil.md replaces these states on the map: a hamlet heard of
is grey, a hamlet beside one the player has been to is in sight and in color, and the
version of a tile is `PlayMap.VersionOf`. Later the same day docs/plans/map-explored.md
replaced those in turn: in sight is gone, the land beside a visited hamlet is heard of and
light grey, the sea is veiled and heard of too, and the resources show only on explored land.

The host of `PlayDemo` lays the veil on a tile itself: it knows the hamlet under a pixel
and what the player knows, so the generator's renderer needs no change. A tile is drawn
again when the knowledge has gained in it. Where the player stands, and the steps on offer,
are drawn by the page over the tiles.

### The page

One page with three parts, and no step of a wizard:

- **The place**: the picture, the text, the list of the persons of the settlement and what
  can be done here.
- **The map**: the atlas with the veil, the player, the steps on offer.
- **The player**: the name, the portrait, the day and the hour, and the sheet.

It shows the icons and the glyphs of `Icons` beside their words, as the other demos do.

## Second: talk

The talk was reworked on 2026-12-19: [talk-rework.md](talk-rework.md) has the topics, what a
person offers, the regard and the detail as they are now. What follows is the design of the
first cut.

Talk is planned in two halves, so that its rules do not wait for the machine.

### What a person tells is a rule

The player picks a **topic** (point 9), the game decides the facts, and the knowledge gains
them. The LLM only puts the facts into the words of the person. So what the player learns
is a function of the world and can be tested, and a talk works without the LLM. A talk
costs no time (point 8): a topic is an action, and it leaves the clock where it is.

| Topic | Who can tell | What the player learns (heard of) |
|---|---|---|
| This place | Anybody | The settlement, its temples, the households of standing |
| The kingdom | Anybody of 12 years or more | The name, the ruling faction and its form, the capital, the wonder |
| The roads from here | Anybody of 12 years or more | The settlements one link of the travel network away, and the routes to them |
| The kingdoms around | A Merchant, Carter, Sailor, Scholar, Official or Noble, or anybody who holds a rank in Geography, Navigation or Caravaneering | A neighbouring kingdom: its name, its capital, the route across the border |
| Somebody | Anybody of the same settlement | A person or a household by its name, and where it lives |

The ages are human ages (`Person.HumanAge`). What the last topic is for is the reason of
the player: its `Story` names persons and households it is after.

A topic a person can tell more than once tells something new each time, until it has no
more. No check is asked in the first cut. Later an interaction check (Persuasion against
the facets of the person, skills.md "What reads a skill") decides whether a person tells.

**Unlocking a way of travel** is the same rule: a route across a border that the player has
heard of is a route a ride can be bought on, once rides exist.

### The memory of a person

By `PersonId`, in the playthrough:

- the hour the player met it first and last, and where;
- the topics it has told, each with what it told;
- the lines that were said.

The lines are authored data: they are stored and never written again. They are kept in a
file of their own beside the save, one per playthrough (point 11), so that the save stays
small and fast to write after every action. The memory in the save points at them. The
quest system will later read and write the same memory.

### The LLM

The lines are written on ComfyUI, the machine that makes the pictures, by a workflow of its
own (point 10). The Qwen model stays loaded there, so a line does not wait for a model to
load. A small project `Voices` beside `Portraits` holds it, in the same pattern:

- **The machine** is `ComfyClient` of `Portraits`, at the same address (`COMFYUI_URL`).
  `Voices` adds no client and no server of its own.
- **The workflows of text** are a list as `ImageWorkflow` is for the pictures: an entry
  names a file that ComfyUI exported in its API format and the inputs a line sets in it.
  The user defines the workflows later.
- **`TalkPrompt`** writes the text for the model from a `Person` and the facts of the
  topic: the race, the age, the vocation and the grade, the facets and the convictions, the
  wealth of its household, its belief, the settlement and the kingdom, and what it has said
  to the player before. It knows no model and no workflow, as `PicturePrompt` does not.
- **A command**: `dotnet run --project Voices -c Release -- check` says whether ComfyUI is
  up and has what each workflow needs, and `-- talk` writes the lines of a person to a
  topic.

Without ComfyUI the page shows the facts of a topic as plain lines and says why it has no
others, as the map demo does for the pictures.

## Later

Outlines only. Each gets a plan of its own when its turn comes, in this order.

### Inventory

An item is a value of a list that exists, with an amount: a `Resource` (food, materials,
metals and the produced groups: tools, gear, weapons, clothing), a `Tool`, an `Outfit` with
its fabric and colors, or an `Accessory`. Coins are a number. The player starts with what
its creation says: the outfit and the accessories of its looks, the tools of its vocation
(society-generation.md section 8.1) and coins by its wealth. The view is a list on the
part "The player". Open: weight and how much can be carried, and what a coin is worth.

### Gathering

In a hamlet, mainly one without a settlement. What can be gathered is what the hamlet has:
its listed resources, its flora and its fauna. The player spends hours and makes a check
with the skill of the kind (Herbalism, Fishing, Trapping, Tracking, Bows, Survival), and
gets items. It is the first reader of a check, so the difficulties of `Rules` are set again
here. It is a part of the place, not a view of its own.

### Trade

With a person of the settlement who sells: a Shopkeeper, a Merchant, and a craftsman for
what it makes. A list to buy from and a list to sell from, a price on each line, one click a
sale. No LLM. Haggling and Appraisal move the price by a check that is made once a visit.
Open: where the prices come from (the resources of the hamlet, the prosperity of the land,
the wealth of the household) and what a seller has in stock.

### Crafting

In a settlement, with a person of a fitting vocation (a Smith, a Carpenter, a Tailor, a
Leatherworker and so on) and a grade that is high enough: the player brings materials and
coins, hours pass, and an item is made. A part of the place.

### Postponed

Quests, building and the estate, fight, companions, the other travel modes and bought
rides, setbacks and meetings on the way, and the needs (health, hunger, stress). The
braindump asks for none of them now. (Since then: the needs of a person at the start of play
are built, with a fifth topic of the talk, see [needs.md](needs.md). The needs of the player
are still later.)

## First values

Numbers and lists of this plan that no ruling holds. They are first values, to be set by
what is measured:

- **The pace** of 4 km an hour, and half the hours on a road.
- **The human age of 12** from which a person tells of the kingdom and of the roads.
- **The vocations and skills that tell of the kingdoms around**: Merchant, Carter, Sailor,
  Scholar, Official and Noble, and a rank in Geography, Navigation or Caravaneering.
- **The vocations that meet the public**, which the list of a settlement puts first.

## What changes in the readme

When it is built, not before:

- **Phases**: the project is in phase 2.
- **Status** and **Projects**: `PlayDemo` and `Voices`, and what is played.
- **Playthrough**: the place, the step, the action, the save with the state as its truth,
  and that the knowledge holds hamlets and wonders. Its last sentence names four things
  that are not decided: how the player travels, what makes it learn something, what moves
  the clock and how a playthrough is saved. This plan answers the four.
- **Derived, authored and played data**: the lines of a talk and the picture of a place as
  authored data, the memory of a person as played data.
- **Build and run**: the game and the command of `Voices`.

`CLAUDE.md` follows the readme.

## Steps

Each step ends with something to run.

1. **The playthrough and its save** (`Play`): `Playthrough`, the JSON, the store, and
   "Begin" in `StartDemo`. Tests in `Play.Tests`: a save comes back the same.
2. **The neighbours and the hours of a step**: the method of `World`, the rule and its
   numbers in `Rules`. Tests: the neighbours of a hamlet at a border, and that the method
   does not depend on which kingdom was made first.
3. **Knowledge**: hamlets and wonders, what an arrival teaches, what the start teaches.
4. **`PlayDemo`**: the host, the list of saves, the place in words, the steps as a list.
   The loop of a place can be played from here on.
5. **The map**: the atlas tiles, the veil, the player and the steps on it.
6. **Who is there, and the pictures**: the list of the persons of a settlement with its
   search and its filters, the portraits of the persons from `PictureStore`, `PlacePrompt`
   and the picture of a place.
7. **Topics and memory**: the rule of what a person tells, the memory, the talk as plain
   lines.
8. **The LLM**: `Voices`, the workflow of text once the user has defined it, the prompt and
   the lines in the words of the person.

## To measure

- **The hours across a kingdom** by steps, on a road and off it, and how many steps it is:
  about 16 hamlets lie across a kingdom.
- **The wait at a border**: the step that peoples a new kingdom.
- **The save**: its size and the time to write and to load it after 100 steps and after
  1,000.
- **The map**: how many hamlets are seen and heard of after 10, 100 and 1,000 steps.
- **Who is there**: how many persons of a settlement of each kind can tell of the kingdoms
  around, and whether the list of a city of 724 persons can be read and searched.
- **The LLM**: the seconds a line takes, how long a line waits behind a picture that
  ComfyUI is making, and how often a line says something the facts do not hold.

## Done when

- A player made in `StartDemo` is loaded in `PlayDemo`, and a restart of the app loses
  nothing.
- The player walks from the capital of its kingdom to a neighbouring kingdom by steps, and
  the map shows where it has been and what it has heard of.
- A place shows its text, its picture where one is stored, and the persons of its
  settlement.
- A talk about a topic gains knowledge with and without the LLM, and what was said is
  there on the next visit.
- The tests of `WorldGenerator.Tests` hold their reference hashes: no world has changed.

## As built

**Step 1, the playthrough and its save**, on 2026-12-15, in `Play`, `StartDemo` and
`Play.Tests`. What the design left open, and what differs from it:

- **`Playthrough`** holds the foundation as a `FoundationRef`: the seed text, the generator
  version, the image style and the image background. `FoundationRef.FitOf` says how it fits
  a world: the same, another generator version, or another world. Nothing loads a save into
  a world yet, so the refusal and the warning come with `PlayDemo` (step 4).
- **An identity is written as a text**: "i,j" for a kingdom and a hamlet, and the slots
  behind it for the others: "0,0/17" is a household and "0,0/17/2" a person. What follows
  from the rest is not written: the name and the life stage of the player.
- **The name of a playthrough**, and of its file, is the name the player goes by and the
  playthrough seed: `vinod-temanson-e2dcb56a.json`. It never changes, so every save of a
  playthrough is written over the last.
- **The format** of a save has the number 1. A save of another number is refused, and so is
  one that names a value this version does not have: a race that was taken out, say.
- **A save is written beside its file first** and moved in place, so a save is whole or the
  old one.
- **Begin, twice.** Begun again with the same creation on the same world, the start demo
  writes the same save again and makes no other playthrough. Another choice, another sheet
  or another world makes another.
- **What the start teaches** is in `Playthrough.KnownAtStart`, with what the knowledge can
  hold today. Seen: the kingdom and the settlement the player stands in. Heard of: the
  ruling faction, the routes from where it stands with the settlements at their other ends,
  and the settlements the story tells the place of. As step 1 built it, no kingdom was
  advanced for it, and a settlement across a border was learned only where the world held
  its kingdom that far: step 3 changed both. What the player knows of its home, beyond a
  place the story names, is not in the knowledge.
- **Nothing changes a playthrough yet.** Its hour, its position and its number of actions
  have setters only `Play` can reach. The first action is the step (step 2).

**Measured**: the first save of a player on the default seed is 4.5 KB, with 8 things
known. Begin takes no time that can be seen once the find has run.

**Step 2, the neighbours and the hours of a step**, on 2026-12-15, in `Play` (`Steps`,
`Rules`) and `Play.Tests`. What differs from the design:

- **The generator did not change.** The design asked a method of `World` for the hamlets
  around a hamlet. The cell map had them already (`HamletShape.Neighbours`), and `World`
  shows its cell map, so `Steps.From` reads them there.
- **The hours read the final biome** of the hamlet entered, the one the place shows, and
  the elevation of its county. So the kingdom of every hamlet on offer is taken to Settled:
  for the final biomes and for its roads. That happens only where the player stands at a
  border. The kingdoms around the player are not settled ahead of it.
- **A road** runs between two hamlets where two points of a road stretch that follow each
  other lie in the one and in the other. The roads are read from the routes of the kingdoms
  of the two hamlets: a road of a third kingdom that only passes between them is not read.
- **The cost is that of the hamlet entered**, so a step into the mountains costs more than
  the step back out of them. The km and the road are the same both ways.
- **`Steps.Take`** is the action: the clock, the position and the number of actions change,
  and a step into another kingdom peoples it. It teaches nothing yet (step 3), and nothing
  evicts a kingdom: that is for the host (step 4).
- **The pace, the share of a road and the factors of the ground** are in `Rules`. The
  factors of the ground are the county factors of map-generation.md section 16.1, written
  a second time: the cost grid holds them in its own code.

**Measured** (`StepMeasures`, run with `PLAY_MEASURE=1`), on the default seed, in the
kingdom (0, 0), from its capital, with the first values:

- **The kingdom** has 117 land hamlets, and steps reach them all. A hamlet offers 2 to 9
  steps, 5 in the middle. A step is 2.5 to 20.5 km, 9.5 in the middle: a hamlet of merged
  cells is larger than 8 km.
- **Fewer steps than expected.** The plan counted about 16 hamlets across a kingdom. The
  farthest hamlet from the capital is 8 steps away by the quickest way, and the middle
  hamlet 6.
- **The hours of a step** off a road: 2 to 83, 7 in the middle. On a road: 1 to 5, 2 in the
  middle. Of all steps 11 % take 1 or 2 hours, 24 % 3 or 4, 31 % 5 to 8, 22 % 9 to 16 and
  12 % more than 16. One step of 83 hours is ten days of 8 hours in one click: it is the
  ground and the biome multiplied, as the plan set them, and for the user to look at.
- **Only 8 % of the steps are on a road** (45 of 546).
- **The hours across**: the farthest hamlet is 98 hours from the capital, and the middle
  hamlet 25. The four nearest towns are 4 hours away, the farthest town 19, and the
  villages 1 to 85.
- **The wait**: the steps at a border, which settle the kingdom across, take 0.3 s, and the
  step across, which peoples it, under 0.05 s, in a world that holds the kingdom of the
  player Peopled. The steps of a hamlet take under a millisecond after that. The steps of
  all 117 hamlets, with every kingdom around settled on the way, take 1.5 s.

**Step 3, the knowledge**, on 2026-12-15, in `Play` (`Knowledge`, `Arrival`,
`Playthrough.KnownAtStart`, `Steps.Take`) and `Play.Tests`. What the design left open, and
what differs from it:

- **A wonder is known by its kingdom** (`WonderKey`). A wonder has no identity of its own,
  and a kingdom holds at most one.
- **`Arrival.Teach`** is the rule of the table. The hamlets around are those of land: an
  ocean hamlet is not learned. The kingdom of a hamlet across a border is heard of with it.
- **The start is an arrival** at hour 0, and what the story knows comes on top. So the
  hamlets around the start are heard of from the first save on.
- **What the player learns never depends on what the world held.** An arrival takes the
  kingdom of the hamlet and of every hamlet of land around it to Settled, and the start
  takes the kingdom at the other end of a route there too. That replaces what step 1 did.
- **A step ends in an arrival**: `Steps.Take` teaches at the hour the step ends.
- **The format of a save is still 1.** The two lists are new in it, and a list a save does
  not hold is read as empty, so a save of step 1 loads. Its player knows no hamlet until it
  takes a step.
- **Nobody is learned by walking**, as the consequence of point 7 has it: no person and no
  household is in the knowledge yet. That comes with the place and the talk.

**Measured** (`StepMeasures`, run with `PLAY_MEASURE=1`): a walk of 1,000 steps on the
default seed from the capital of the kingdom (0, 0), by an explorer that goes to a hamlet
it has not seen where one is on offer:

| After | Day | Hamlets seen, heard of | Settlements seen, heard of | Kingdoms seen, heard of | Wonders seen, heard of | The save | Written | Read |
|---|---|---|---|---|---|---|---|---|
| 10 steps | 2 | 11, 14 | 5, 6 | 1, 2 | 0, 0 | 7.2 KB | 62 ms | 32 ms |
| 100 steps | 26 | 100, 74 | 22, 19 | 5, 1 | 1, 0 | 22.9 KB | 8 ms | 16 ms |
| 1,000 steps | 268 | 917, 503 | 218, 120 | 20, 2 | 2, 1 | 159.2 KB | 4 ms | 18 ms |

- **The save stays small and fast**: 159 KB after 1,000 steps, written in 4 ms and read in
  18. The first write and the first read of a run pay for the start of the JSON code.
- **The walk** of 1,000 steps took 6.2 s in all, and the slowest step 0.65 s: a step into
  a kingdom that was new.
- **The clock runs fast**: 1,000 steps are 268 days, 6.4 hours a step in the middle.
- **Nothing was evicted**, and the world held 208 kingdoms at the end. The host has to
  evict (step 4).
- **The map fills** at about one hamlet seen a step for an explorer, with half as many
  heard of beside them, and a settlement on every fourth hamlet.

**Step 4, `PlayDemo`**, on 2026-12-15: the project `PlayDemo` (`Program.cs`, `PlayHost.cs`,
`wwwroot/index.html`), and `Place` in `Play` with `PlaceTests`. What the design left open,
and what differs from it:

- **`Place`** is a type of `Play`: the kingdom, the county, the hamlet, the settlement and
  the wonder at a position, and the persons of the settlement. `Place.Of` takes the kingdom
  to Peopled. Its `Text` is the sentences of the design: one for the land, one for the
  settlement or "Nobody lives here.", and one for the wonder. The flora, the fauna and the
  resources are not in a sentence: the page lists them, with their icons.
- **The persons are counted, not listed.** The place says how many persons and households
  a settlement has. The list of them with its search is step 6, with the pictures.
- **A step shows what the player has heard of** the hamlet it leads to, and no more: its
  biome, its ground, its settlement, its wonder, and the name of the kingdom where it is
  another. It also says whether a road leads there, the direction as one of eight, the km
  and the hours, and the day the player saw the hamlet where it has. The steps are listed
  clockwise from the north.
- **The page has two parts so far**: the place with the steps, and the player. The map is
  step 5. The portrait of the player is not shown: it comes with the pictures (step 6).
- **The host evicts** past 400 kingdoms, down to the 250 read last. The numbers are a
  guess: the walk of step 3 held 208 kingdoms after 1,000 steps.
- **The port 5290** is also the port of a second launch setting of the map demo in
  `.claude/launch.json`: the two cannot run at once there.
- **A save of another generator version** loads with a warning on the page. No such save
  exists to try it with.

**Measured** in the browser, on the default seed: loading a save into an app that was just
started takes 4.3 s, which is the making of the kingdom of the player. A walk of 60 steps
through three kingdoms took 1.4 s in all, the save written after each, and the slowest step
0.7 s. The save came back the same after a restart of the app: day 12, 105 things known.

**Step 5, the map**, on 2026-12-15, in `PlayDemo` (`PlayMap.cs`, `PlayHost.cs`,
`wwwroot/index.html`). What the design left open, and what differs from it:

- **The host draws the tiles itself**, and does not use `MapRenderer`. The design had the
  renderer draw the atlas and the host lay the veil on it. The renderer takes every kingdom
  in view to Detailed for its biomes, and to Settled for its roads. Land the player knows
  nothing of needs none of that: its tile is drawn from the cell map alone, the sea, the
  coast and the veil. So looking at the map makes no kingdom: the host held 120 kingdoms
  before and after the map was moved 400 km over unknown land and zoomed all the way out.
- **A known hamlet has the color of its final biome** in the atlas (`BiomeRules.AtlasColor`),
  the biome the place names. The atlas of the map demo shows the estimated one.
- **A hamlet that is only heard of is washed out** half way to the veil, so the player can
  tell where it has been from far away, where no icon is drawn. This was not ruled on:
  point 6 gives both the biome in its color.
  Replaced on 2026-12-19 by the grey and the in sight of docs/plans/map-veil.md.
- **The rivers and the lakes are on known land too**, beside the roads the design names:
  a map without them is hard to read. They are those of the kingdoms the knowledge names,
  drawn whole and taken off again wherever the land is not known. The same limit as for a
  step holds: a road of a kingdom the player knows nothing of is not drawn where it passes.
- **The border of a kingdom** is dashed where known land lies on both sides, and the edge
  of a hamlet is faint from the middle zoom on.
- **What the page writes on the tiles** (`/api/known`): the names of the settlements and the
  wonders the player knows of, the capital and the cities from far away, the towns from the
  second zoom level and the villages from the third, a name left out where it would stand
  on one before it, and a name that is only heard of in italics. The three resources a seen
  hamlet holds most of, at the two closest levels. The player, and every step on offer as
  its hours: a click on the hours walks there.
- **The place can be opened**: a click on a hamlet (`/api/look`) says what the player knows
  of it. Of a hamlet it has seen, the place as it is, since nothing in the world moves
  (point 13). Of one it has heard of, its biome, its ground, its settlement and its wonder.
  Of the rest, that it knows nothing of this land. Where the hamlet is a step away, the
  card offers the step.
- **Five zoom levels**, 640 to 40 m a pixel, by buttons and by a double click. The wheel
  scrolls the page, as the map is a part of it. The map starts at 80 m a pixel, where the
  steps around the player stand apart.
- **Everything stands at the site of its hamlet**: the player, a settlement, a wonder. A
  settlement has a spot of its own on its Prospect, which the map does not use yet.
- **A tile is kept** with a number for what was known within three hamlets of it, and drawn
  again only when the number has grown. Near the player that is every tile at every step
  that teaches something. The count of the knowledge is in the address of a tile, so the
  browser asks again when the player has learned something and not before.

**Measured** in the browser, on the save of step 4:

- **Unknown land**: 12 tiles in 0.11 s.
- **The first 9 tiles** around the player after a load: 1.0 s, with the reading of the
  rivers and the roads of the kingdoms the player knows of.
- **A step that teaches something**: 0.13 s in the middle and 0.18 s at the most from the
  click to the last tile, with 18 tiles drawn again.
- **The page** shows no seam between tiles at a pixel ratio of 1.25, and fits a screen of
  375 pixels.

**Step 6, who is there and the pictures**, on 2026-12-15, in `Play` (`Meetings`, `Rules`),
`Portraits` (`PlacePrompt`, `PictureStore.PlaceAsync`, `ImageWorkflow`), `PlayDemo` and
`StartDemo`, with tests in `Play.Tests` and `WorldGenerator.Tests`. What the design left
open, and what differs from it:

- **Meeting is an action** (`Meetings.Meet`): the player opens a person of the settlement it
  is at, and the person and its household are seen from then on. The first meeting counts
  as an action and is saved. It costs no time (point 8). A person met again is no action.
  Nobody is met who does not live where the player is.
- **What the player sees of a person** was not ruled on. It sees what shows: the name, the
  race, the sex, the age, the height and the weight, the vocation with its grade, the looks
  and the household with its wealth and its members. The abilities, the facets, the
  convictions and the skills do not show: they are what a check and a talk read later.
- **The list** is every person of the settlement, ordered by the host: those met, then those
  of the ten vocations that meet the public (`Rules.MeetsThePublic`), then the rest by
  household. The page searches by name and filters by household and by vocation, and shows
  the first 30 with a button for all. A person that is met keeps its place in the list
  until the player comes back.
- **The picture of a place** (`PlacePrompt`) is in the image style of the foundation and has
  no image background. Its text: a wide view of a landscape, the biome and the elevation by
  their descriptions, what grows there, the sea where it is near, then the settlement (its
  kind, about how many houses, the race most of its persons are of, and the description of
  its kind) or that nobody lives there, and the wonder by what one sees of it. The name of
  a place is not in the text: the image model would write it into the picture.
- **A place picture is wide**: 1360 by 768 pixels. The workflow of the portrait makes it,
  with its resolution node set to 16:9. `ImageWorkflow` gained the input that names the
  shape of a picture, and a picture that names none is made as before, so no stored
  portrait is made again.
- **The portrait of the player** is kept under the name of its playthrough. Begin in the
  start demo copies the stored portrait there, where it was made of the same looks. The
  play demo makes one on a button, and another roll gives another picture.
- **Every picture waits for its button.** A stored picture is shown at once. Nothing is
  asked of ComfyUI by arriving, by opening a person or by looking at the map.
- **The Portraits command has no word for a place.** The play demo makes the picture.
- **A fault of step 4 was found and mended here.** The host gave its answers as lists that
  were only read while the answer was written, after the host had let go of the world. With
  the persons and the pictures asked for beside a step, two requests then read and advanced
  the world at once, and a step failed with "The world cannot evict while a kingdom is
  advancing". Every view of the host is now written out before it lets go (`Frozen`).

**Measured** in the browser, with ComfyUI on the local network:

- **The picture of a place**: 6.8 s, of the town Torvtorg with its 11 houses in boreal
  forest on flat land.
- **Two portraits**, of a person and of the player, asked for together: 12 s for both. The
  store makes one picture at a time.
- **The list** of a town of 46 persons in 11 households draws at once. The capital of the
  default seed has 338 persons.
- **Not tried**: the copy of the portrait at Begin with a portrait of the same looks in the
  store. No such portrait was there.

**Step 7, topics and memory**, on 2026-12-15, in `Play` (`Talk.cs`, `Memory.cs`,
`Network.cs`, `Arrival`, `Meetings`, `Rules`, the save and the store), `PlayDemo` and
`Play.Tests`. What the design left open, and what differs from it:

- **Four topics, not five.** "Somebody" is left out. It was to tell of a person or a
  household by its name and where it lives, for the persons the story of the player is
  after. Two things stand against it now. The list of a settlement shows everybody with its
  name, its vocation and its household (point 7), so there is nobody left to tell of in the
  settlement the player is at. And the story names what the player is after in words: a
  part of it holds a settlement at the most, and no person or household by its identity,
  so there is nothing to ask after elsewhere. Finding what the story is after is the work
  of a quest, which is postponed.
- **What a person tells, in its order.** Of this place: the settlement with its temples,
  then up to five households of standing, the richest first, each with its head. A
  household of standing is one of a faction or a rich one. Of the kingdom: who rules it,
  its capital, its wonder. Of the roads: every route of the travel network from the
  settlement, with the settlement at its other end, or that none starts here. Of the
  kingdoms around: each of the eight bordering kingdoms that has a capital, those a route
  leads into first, with its capital and the route across the border.
- **A person under 5 tells nothing.** The design let anybody tell of the place. The human
  ages are in `Rules`: 5 to tell anything, 12 for the kingdom, the roads and the kingdoms
  around.
- **The facts are plain statements**, not the words of the person: "Its capital is
  Haverminster, to the east." They say a direction where a place lies elsewhere. They are
  what the LLM of step 8 is given, and they alone decide what the player learns.
- **Asking is meeting.** A person that is asked is met by it. An asking is an action where
  the playthrough changed: something was told, or the memory learned that the person knows
  nothing of the topic or has no more. Asked again after that, nothing changes and it is no
  action. A talk costs no time (point 8) and asks no check.
- **The memory** holds the hour of the first and the last meeting, the hamlet, and how far
  the person has told of each topic. That number is all "what it told" needs: the order is
  fixed, so a person goes on where it stopped, also after a load. A person met before the
  memories were kept gets its memory at the next meeting, with its first hour from the
  knowledge. The save has the memories as one more list, and its format is still 1.
- **The lines** are kept in `<name>.talks` beside the save (point 11), one answer a line,
  with who said them, the hour, the topic and "facts" for who worded them. An answer is
  kept where the asking was an action. The page shows them on every later visit.
- **A settlement is always heard of with its hamlet** (`Arrival.HearOf`), so the map has
  land under a name. That holds for a talk and now for the start too: step 3 learned the
  settlement at the end of a route without its hamlet.
- **The routes at a settlement include those a bordering kingdom decided**
  (`Network.RoutesAt`). A route between two kingdoms is in the list of one of them only,
  and the first try in the browser showed a town whose person told of two routes while
  five end there. The topic of the roads and the start read the routes of the kingdom and
  of its eight neighbours, which are taken to Settled for it.
- **A person the player has only heard of is not met.** The list of a settlement marks it
  "heard of", and it has no portrait and no card until the player opens it.

**Measured** in the browser, in the town Torvtorg, asking an official everything:

- **19 askings**, of which 15 told something and 4 ended a topic: 3 things of the place, 2
  of the kingdom, 2 of the roads (5 after the routes of the neighbours were read) and 8 of
  the kingdoms around.
- **The knowledge** went from 143 things to 177: six kingdoms heard of with their capitals,
  and the routes into four of them. The map showed the new names at once.
- **An asking** takes 0.06 s once the kingdoms around are held. The first asking that
  reads a kingdom across the border settles it, as a step at the border does.
- **After a restart** the 15 answers were there, and the person went on with its third
  road.

**Step 8, the LLM**, on 2026-12-15: the new project `Voices` (`TextWorkflow`, `TalkPrompt`,
`Voice` and a command), `ComfyClient` in `Portraits`, `PlayHost.AskAsync` and the page, with
`VoiceTests` in `Play.Tests`. What the design left open, and what differs from it:

- **The workflow** is the export of the user, `docs/llm_qwen3vl_text_gen.json`, as the one
  entry of `TextWorkflow`. A line sets its system text, its prompt, its seed and its
  temperature (0.8), and reads the text of its node "7". `ComfyClient` got `TextAsync`
  beside `MakeAsync`, and reads what a workflow lacks from any export.
- **The rule comes first, and the words after it.** `PlayHost.AskAsync` asks the rule,
  writes the save, and lets go of the world. Then the facts are worded, and what was said
  is kept: the words with the facts they came from and the id of the workflow, or the
  facts alone. So the game never waits on the model for what the player learns.
- **Only an answer with facts goes to the model.** That a person knows nothing, or has no
  more, is said by the rule. The trial of the workflow showed the model inventing roads
  when it was told to say it had no more.
- **Who speaks** (`Speaker`): the name, the human age, the sex, the race, the vocation and
  the grade, the role in the household and its wealth, the settlement and the kingdom, up
  to three traits and one conviction. A trait is the end of a facet the person is at least
  20 from the middle on, the furthest first, and never Decency. The conviction is the
  strongest one of 20 or more. No number of the stats is in the text.
- **Not in the text**: what the person has said to the player before, and its belief. The
  design named both. Earlier lines would be facts the model might tell again as new.
- **A line is read against its facts** (`Voice.Keeps`) before it is taken. Every name and
  every number of the facts is in the line, and the line has none of its own beside the
  names of the speaker. The same holds for the words that say what a thing is: the eight
  directions, the kinds of a route and of a settlement, the levels of wealth and the
  vocations. The line does not say that there is no more to tell, has no stage directions
  and is not longer than 420 characters. What a line adds in other common words is not
  read.
- **Two tries.** A line that is the facts word for word is no line of the person, and a
  line that does not keep to its facts is not taken. Either way the model is asked once
  more, with another seed and the words "say it in your own words this time". After that
  the answer is the plain facts.
- **The seed of a line** follows from the playthrough seed, the number of the action and
  the try (`Draws.SeedOf`, purpose 0x7c03), so the same asking gives the same words.
- **Without ComfyUI** an answer is the facts, and the page says why. A ComfyUI that is up
  but does not answer is asked first, for five seconds at the most, and then left alone for
  a minute.
- **The page** shows the words of the person with the facts folded under them, and has a
  switch for plain lines, which asks the model nothing.
- **The command** of `Voices`: `check`, `prompt` (the text of a person, without ComfyUI),
  `talk` (a person and a topic) and `measure` (every topic asked of some persons of the
  capital of the kingdom (0, 0), with every line and its facts).
- **One fact was worded anew** for the model: "One of the leading households here is the
  household Lamble". As "The household Lamble is rich" it was told as an answer to "What
  is this place?", and as "A household of standing here" it came back as "the household
  standing here".

**The words of a person are weak.** Measured with `measure`, on persons of the capital of
the default seed, every topic asked to its end:

| The text for the model | Answers | Word for word | What the lines did |
|---|---|---|---|
| The manner alone | 115 | 49 % | "Its head" became "rules this place", and a household was told as "this place is" |
| With "where a fact is about you, say I" | 98 | 63 % | False claims: "I serve the household Mathert", "I am not Wildroun" |
| With two examples, and no "say I" | 98 | 59 % | Nothing false. Some lines closed with "that's all there is to it" |
| The same, and a second try after a line that recites | 97 | not taken | 61 lines in words of the model, 36 answers left as the facts |

- **The model recites.** It is a model of 4 billion parameters. Told to keep every name
  and number, it gives the facts back as they are in half of its lines or more. Given room,
  it changes what they say.
- **With the second try, two answers of three are in other words**: 17 at the first try
  and 44 at the second, of 97. The other 36 failed the reading both times, most often for
  leaving out "rich" (13) or for closing with "that's all" (8).
- **About one worded line in ten says something the facts do not hold**, of the 48 that
  were read: "That's who owns it", "No other place holds that title here", and once a route
  told wrong: "you go past Songxicun, then Lianglongqiao, and on to Lanley". The reading
  does not catch these. The knowledge of the player is not touched by them: it follows the
  facts, which the page shows under the line.
- **The character shows little.** A line reads much the same from a timid carter and from a
  stiff noble.
- **It is fast**: 0.3 to 1.3 s a line, 0.4 in the middle. A line asked while a picture was
  being made waited 5.5 s.
- **Not measured**: the last text with ComfyUI up in the browser, since ComfyUI stopped
  answering during the fourth run ("Where it stands"). What was seen in the browser after
  that is the other case: five seconds, then the plain facts and the reason.

**A person chats**, on 2026-12-19. The user found the words stiff, like a list of facts, and
ruled on two points: a person may add colour and no new names (small talk about itself, its
day, its work and what it thinks of what it tells, and no proper name, number, direction or
kind of route of its own), and its last lines are fed back to the model, so that it stays with
what it made up. What changed:

- **The text for the model** (`TalkPrompt`): a chat and no report, two or three sentences (one
  or two from somebody brief), a remark of its own beside the facts, and two examples that
  each close with one. The prompt opens with the last three answers the person gave the
  player in words of the model (`Speaker.Before`, from `<name>.talks`; nothing new is stored).
- **The reading of a line** (`Voice.Keeps`): every name, number and naming word of the facts
  is still in the line, and the line still has no name and no number of its own. Of its own
  it may not add a direction, a kind of route or "capital" (`Voice.Barred`); a vocation, a
  wealth, the kind of a settlement and "wonder" it may ("the baker", "in town", "I wonder").
  The names of its earlier lines are names it may say. A line may be 500 characters long.
- **A line that says again what the person said before** is not taken (`Voice.Repeats`: more
  than five words in a row of an earlier line, the words of its facts not counted).
- **Three tries**, at the temperature of the export (0.9). A later try is told what was wrong
  with the line before, and after a line that repeated it is asked without the earlier lines.

Measured with `measure 8`, every topic asked to its end of 8 persons of the capital, each
line with the lines before it as in the game (133 answers):

| The text for the model | In words of the model | What the lines did |
|---|---|---|
| The chat, earlier lines fed back, two tries, lines to 700 characters | 111 | Long (to 600 characters), and whole sentences of the lines before came back |
| With the reading for repeats, two tries | 82 | 42 answers failed for a repeat |
| Three tries, a repeat asked again without the earlier lines | 125 | 304 characters in the middle; 77 open with a fact as it is written |
| The same, a line that holds a fact as written asked again | 110 | 34 still held one, and the tries after it ran long |
| The same, with "in your own words" and "no poetry" in the manner | 110 | More repeats |

- **The third row is what is built**: 74 lines at the first try, 51 at a later one, 8 answers
  left as the facts (6 for a repeat). A line takes 0.5 to 3.6 s, 1.2 in the middle.
- **The model says again what it is shown.** Shown its own lines and told not to say them
  again, it copies them. The reading catches a copy, and the try without them gets a line.
- **It still opens with the fact as written** in six lines of ten, and then chats. Asking
  again for other words (`Voice.Recites`) lost more lines than it won: it is only counted.
- **What it makes up** is small and loose: a ledger, a cart, cold tea, the mud of a road, and
  now and then something that fits the person badly (a merchant on the way to its forge) or
  that it cannot know (how a neighbour works). It is in the saved line and in the lines
  fed back, and in nothing else: the knowledge follows the facts.
- **In the browser**, on a copy of a save: two persons of a town asked five topics each,
  eight answers of nine in words of the model, the facts folded under each, and the same
  lines after a reload.

## What was weighed

- **Every component in full in one plan.** The inventory, trade, gathering and crafting
  hang on what the first slice shows of the pace and of the place, and a plan of them now
  would be written before anything is played.
- **A roadmap only.** It would leave the first slice without a design to build from.
- **Play in `StartDemo`.** Its page is the creation, and its host already holds the find
  and the sheet. The withdrawn travel was a step of that page.
- **A log of actions as the truth of a save.** Small and exact, and it took 13.6 s to load
  after 100 legs. The state loads at once. What is lost is the automated play that a log
  gives for free.
- **An LLM behind an interface, to be chosen later**, or a hosted model. The user ruled for
  a machine of the local network. The interface is there all the same: a talk works
  without it.
- **A chat server of its own**, named by settings and spoken to in the format of OpenAI
  (recommended, ruled against). Any local server would do, and the choice could change
  without a change of code. But a second server loads a second model on the same machine.
  Through ComfyUI the Qwen model stays loaded, and the pictures and the lines share one
  machine, one address and one pattern of workflows.
- **A draw of up to 12 persons on every arrival** (recommended, ruled against), or a draw
  that grows with the kind of the settlement. A short list is quick to read, and it hides
  most of a town behind chance. The whole list hides nobody, needs no state and no draw,
  and asks more of the view: a search, filters and an order.
- **An hour for a talk** (recommended, ruled against), or a clock in minutes. Nothing reads
  the hour yet but the steps, so a cost of talking would only be a number to wait for.
- **A check on hard ground from the first slice**, or never. The difficulties are not set,
  so a check now would delay the slice by its tuning. Never would leave the skills of
  travel without a reader.
- **Biomes everywhere under the veil**, or nothing at all. The first leaves less to find,
  and the second leaves the map without a coast to steer by.
- **Free travel to any hamlet**, with a way that is searched over the cost grid, as the
  withdrawn plan had it. A step to a neighbour needs no search and no cost grid, shows the
  land one place at a time, and is what the braindump asks travel to start with.
- **The LLM decides what a person tells.** Then the knowledge of the player would follow
  from a text that cannot be tested, and the same question could be answered twice in two
  ways.

## Open

- **A village on no road.** Two thirds of the villages are on no road of the travel
  network. Steps reach them all the same, but nobody can tell of a road to them.
- **A position finer than a hamlet.** A river or a ridge can split a hamlet, and a step
  does not see it.
- **The travel modes**: a mount, a cart, a boat, and a ride on a route of the network, with
  what unlocks each and what it costs.
- **The words of a person.** The model of `docs/llm_qwen3vl_text_gen.json` recites its
  facts or bends them ("As built", step 8). A larger model is another export and another
  entry of `TextWorkflow`. Open with it: what keeps a text model loaded beside the models
  of the pictures, whether the facts stay folded under a line or stand beside it, and
  whether a line that the reading cannot vouch for is shown at all.
- **Asking after somebody.** The topic that was left out, and with it how the player finds
  what its story is after: a part of the story needs the identity of its person or its
  household before anybody can be asked about it.
- **Time in the world**: whether persons age, die or move, and how the played data says so
  (point 13 leaves it for a plan of its own). Day and night are part of it.
- **What a talk costs**, once something makes time matter (point 8).
- **The pictures of a playthrough.** They are kept by the world seed, so two playthroughs
  of one world share them. That fits the picture of a place. It does not fit a person who
  has changed in one of them.
- **How a text or a picture follows a change** in the played data (readme, "Derived,
  authored and played data"): not decided there, and not here.
