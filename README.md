# World domain

The domain model of a map-based fantasy world, a generator that builds that world on demand, and a small web app that shows it. The world is unbounded: kingdoms with seas, rivers, heights, biomes, flora, fauna and resources come into existence as you look at them, each with its races, its factions, its name, its cities, towns and villages, the roads between them, and the households and persons that live there.

The generation algorithms were brought over from the gameworld repo on 2026-12-08, onto the domain model of this repo. This readme defines the concepts and is the source of every name. The rules of the generation are in two documents:

| Subject | Document | Covers |
| --- | --- | --- |
| The map | [docs/map-generation.md](docs/map-generation.md) | Geography, climate, biomes, resources, Prospects and the travel network |
| The society | [docs/society-generation.md](docs/society-generation.md) | Races, the potential population, factions, cities, towns and villages, households, persons, vocations and looks |

Contents: [Status](#status) · [Projects](#projects) · [Concepts](#concepts) · [Documentation](#documentation) · [Build and run](#build-and-run)

## Status

The map is generated from the cells to the resources: the kingdoms, counties and hamlets, the oceans, the rivers and lakes, the height map, and the biome, flora, fauna and resources of every hamlet. So are the Prospects for cities, towns and villages of each kingdom and the travel network between them. The society is generated through all its stages: the races of each kingdom and their potential population, its factions, its name, and its cities, towns and villages with their names, their persons and their races. A third of the persons of a kingdom live in its cities, a third in its towns and a third in its villages, so every person lives in a settlement. The households of every settlement are generated, those of the factions first, and so are the persons of every household: name, sex, age, family links, vocation and looks.

The generator gives the same result as the generator of the gameworld repo for the same seed and parameters. The two were compared on the map of six kingdoms of two seeds, on every later stage of eighteen kingdoms of three seeds (31,000 persons) and on 44 rendered views, and every value and every pixel was the same.

Everything the generator of the gameworld repo made is here. What neither has yet: the names of the factions, the counties and the hamlets, the colour of a kingdom, the villages on the travel network, and the tools and the emblems of a person.

## Projects

| Project | Folder | What it is |
| --- | --- | --- |
| `WorldDomain` | `model` | The domain model: the entities (`Kingdom`, `County`, `Hamlet`, `Prospect`, `Faction`, `Settlement`, `TravelRoute`, `Household`, `Person`, `Looks`), the reference data in `model/static`, the foundation and the Parameter Set. No generation logic |
| `WorldGenerator` | `WorldGenerator` | The algorithms of docs/map-generation.md and docs/society-generation.md, one folder per layer. `World` is the entry point |
| `MapDemo` | `MapDemo` | The demo app: a web map viewer on top of the generator |
| `WorldGenerator.Tests` | `WorldGenerator.Tests` | Tests of the generator |

## Concepts

Each concept below says what the thing is, what it is called and how it relates to the others.

```text
Foundation = seed + generator version + Parameter Set
└─ World, unbounded
   ├─ Map                               docs/map-generation.md
   │  ├─ Kingdom ▸ County ▸ Hamlet      three nested levels, each built from Cells
   │  ├─ County                         elevation, bedrock; ocean counties form Seas
   │  ├─ Hamlet                         biome, flora and fauna, resources
   │  ├─ Kingdom                        rivers, lakes, height map, Prospects for cities, towns and villages, travel network
   │  └─ Fields                         precipitation, initial temperature, prosperity, supernatural
   └─ Society                           docs/society-generation.md
      ├─ Race                           six of them share the potential population of a kingdom
      ├─ Faction                        a ruling faction per kingdom, an opposition, lesser factions
      ├─ Kingdom name                   the realm of the ruling faction
      ├─ Settlement                     a city, a town or a village: one on every Prospect on show, with a name and races
      ├─ Household, Person              a family and its servants; a person with a vocation and looks
      ├─ Vocation, Tool                 the work of a person, and the tools of the work
      └─ Looks                          skin, eyes, hair, outfit and accessories of a person
```

A kingdom, a county and a hamlet were a region, a zone and a patch in the gameworld repo.

### The world

#### Foundation

The root of a game world. It holds the seed for all the generation algorithms, the generator version and exactly one Parameter Set. The generator version versions the generation algorithms only, not the parameters. A foundation can load and save its parameters from and to a json file. The world of a foundation is unbounded: kingdoms are not fixed up front, they come into existence lazily.

#### Parameter Set

The set of all map and world parameters: the numbers the generation rules work with. It is a json file, or is exported to and loaded from one. It holds no lists: the bedrocks, the biomes, the flora and the other lists the rules work with are the reference data.

#### Reference data

The lists of what the world is made of: the elevations, the bedrocks, the biomes, the flora, the fauna, the resources and the crops, and for the society the races, the vocations, the tools, the colours and the looks. Each list is a type in `model/static` with one value per entry, written out in code: `Biome.Tundra`, `Resource.Grain`. Every type has `All`, the values in the order they are written, and `FromId`. A value has an `Id`, a `Name` and an `Index`, its place in `All`.

The generation reads the index where a value is part of a hash or indexes a table, so a new value goes last in its list. Most values have a description and a lore: the texts a picture is to be drawn from. No generation rule reads them.

#### Derived data

Everything the generator makes is derived data: a pure function of the foundation (seed + Parameter Set + generator version). Kingdoms, counties, hamlets, rivers, lakes, heights, biomes, flora and fauna, resources, Prospects, the potential population, the factions, the settlements, the travel network, the households and the persons are derived. A store of it is only a cache: it can be evicted and recomputed with an identical result.

#### Randomness

There is no shared random stream. Every generation step seeds itself from a hash of (foundation seed, entity identity, purpose). A kingdom gets the same result whether it is generated first or thousandth, so generation is independent of the order the world is explored in.

Where a step needs a sequence of random numbers (pick 3 of the county cells of a kingdom, say), a small generator is seeded from the hash of that one cell and consumed in a fixed order.

#### Identity

All structural identities are deterministic. No database generated ids appear in the domain.

* Kingdom, county cell and hamlet cell = coordinate in the grid of its level
* County and hamlet = the identity of its root cell (see County)
* Faction = its kingdom + a slot index: 0 the ruling faction, 1 the opposition, 2 and up the lesser factions
* Settlement = its kingdom + a slot index: the index of its Prospect among the Prospects of the kingdom
* Household = its kingdom + a slot index: the index among the households of the kingdom
* Person = its household + a slot index: 0 the head, then the family, then the servants

An identity says where an entity was generated, not where it is now. A person points at its husband or wife, its father and its mother by their identity.

A Prospect is a thing of the map and is pointed at by its hamlet: the seat of a faction is a hamlet, and so is the place of a settlement.

#### Kingdom generation stage

A kingdom moves through the stages below, in the order of the table and one stage at a time. Stages only advance, a kingdom never moves backwards.

| Stage | Contains | Needs |
| --- | --- | --- |
| Sited | Kingdom, county and hamlet cell location, county cells' initial elevation and bedrock. Ocean seeds, the determined number of links, expansions and mergers | The foundation only |
| Outlined | Counties linked, expanded and merged. Sea access | All kingdoms within the link range + 5 rings Sited (7 rings at the defaults) |
| Detailed | Hamlet mergers, rivers, lakes. Estimated biomes and resources | All bordering kingdoms Outlined |
| Elevated | Height map. Final biomes and resources | All bordering kingdoms Detailed |
| Planned | Factions and Prospects for cities, towns and villages. The races of the kingdom, their potential population, and the races and the name of a settlement on each Prospect. The name of the kingdom | The kingdom Elevated |
| Settled | Travel network. Actual cities, towns and villages | The kingdom and all bordering kingdoms Planned |
| Housed | The households of the settlements: those of the factions, then the others of the cities, of the towns and of the villages | The kingdom Settled |
| Peopled | The persons of every household: name, sex, age, vocation, family relations and looks | The kingdom Housed |

Sited is not a state a kingdom is in. It needs only the seed, so it is a pure function that can be calculated for any kingdom at any time. Stored kingdoms start at Outlined.

Biomes and resources exist in two forms. The estimated form is calculated in the Detailed stage with a typical height per elevation, and the final form in the Elevated stage with the height from the height map. The flora and fauna of a hamlet follow its biome, so they exist in the same two forms. `Hamlet.IsFinal` says which form a hamlet holds. Lakes, the Prospects for cities and towns and the travel network only read the estimated form, so they never depend on the height map. The potential population reads the final form, and so do the Prospects for villages, which stand where the persons live.

### The map

The geography, the climate and what the land holds. The rules are in [docs/map-generation.md](docs/map-generation.md), and the reasons behind them in [docs/map-generation-research.md](docs/map-generation-research.md).

#### Kingdom

The top level of the map, the size of a Middle Ages European kingdom (approximately 100-200 km by 100-200 km, 128 km by default). A kingdom is divided into counties.

The kingdom is the generation unit: rivers, lakes and the height map are calculated one kingdom at a time, and the kingdom is what moves through the stages. It is not fully self contained: ocean links and ocean expansion convert county cells in any kingdom, and a county cell can merge into a county of a neighbouring kingdom and then moves to that kingdom. So the counties of a kingdom are the counties whose root cell the kingdom owns, and kingdom borders follow the merged counties.

#### County

The middle level of the map (32 km by default): one or more county cells that have merged. A county is the unit of land and ocean. It has an elevation and a bedrock, and it is divided into hamlets.

A county has the identity of its root cell, the cell the others have merged into, and it takes everything from that cell: ocean or land, the kingdom, the elevation and the bedrock. The merging is there to give greater variation in size and form.

#### Hamlet

The bottom level of the map (8 km by default): one or more hamlet cells of the same county that have merged. A hamlet has the identity of its root cell and belongs to the county of that cell. A land hamlet has one biome, a few kinds of flora and fauna that fit the biome, and an amount of each resource. An ocean hamlet has no biome: it carries sea resources, and flora and fauna of the sea.

The three levels are nested through the hamlet: a point belongs to a hamlet, the hamlet to a county and the county to a kingdom. The borders of the hamlet cells are warped to give the map a more natural look, so the coastlines and the county and kingdom borders run along hamlet borders and get the same warped shape.

#### Cell

Each of the three levels has its own grid, and every grid square holds exactly one Voronoi site. A cell is that site: a kingdom, a county cell or a hamlet cell. It is a pure function of the foundation and its coordinate never changes. The sites come from seed-hashed jittered grids, so any cell and its neighbours can be computed locally, without generating the rest of the world.

The parent of a cell is not part of its identity, it is derived: a county cell is owned by the kingdom that contains its site, and a hamlet cell by the county cell that contains its site. With the default sizes a kingdom owns about 16 county cells and a county cell about 16 hamlet cells. After the mergers the number of counties and hamlets is lower.

#### Elevation

The authoritative elevation class of a county: Ocean, Flat Land, Lowland, Hills or Mountains. It is drawn by configured weights per county cell when the kingdom is Sited, and apart from the conversion to ocean and the mergers it is final. The documentation calls it the elevation type.

The elevation is an input to river generation, and it does not give a height band. It gives how steeply the land rises from rivers and coast, the gradient of the rivers and the roughness of the surface.

#### Bedrock

The rock under a county. It drives the mined resources of the hamlets of the county. The bedrock is drawn per county cell when the kingdom is Sited, by weights that depend on the elevation. There are nine (docs/map-generation.md Appendix F).

#### Ocean seed, link and merger

How the county cells and hamlet cells of the Sited stage become the counties and hamlets of the map. There are four steps:

1. **Ocean linking.** Some of the county cells of a kingdom are ocean from the start: the ocean seeds. An ocean seed links to its nearest other ocean seeds within the link range, and every county cell under the straight line between them becomes ocean, whichever kingdom owns it.
2. **Ocean expansion.** The county cells on a link convert some of their nearest land neighbours to ocean. The neighbours can be in another kingdom.
3. **County mergers.** A number of the county cells of each kingdom merge into their nearest neighbour on the same side of the coast.
4. **Hamlet mergers.** A number of the hamlet cells of each county cell merge into their nearest neighbour hamlet in the same county. Ocean counties have hamlet mergers like land counties.

The first three steps make the kingdom Outlined. The hamlet mergers are the first step of the Detailed stage, when the counties are final.

#### Sea

A connected set of ocean counties. A sea can span several kingdoms. A kingdom has sea access if an ocean county touches its land when it is Outlined. A kingdom without sea access is landlocked.

#### Field

A noise map that drives climate, biomes and resources: a stateless function of foundation and coordinate that can be sampled anywhere at any time. There are four Fields: Precipitation, Initial Temperature, Prosperity and Supernatural.

#### River

Rivers are calculated per kingdom, growing from the sea into the land. It is the rivers that drive the height of the landscape, not the other way round. A river never runs on the land of another kingdom, so kingdom borders are watersheds. The exception is a landlocked kingdom: its rivers cross the land of a neighbouring kingdom to reach an ocean.

#### Lake

Lakes are placed per kingdom after the rivers. A lake always sits on a river. There are no lakes in mountain counties, in deserts or in river-poor flat counties (dry flat counties that get few rivers). Lakes do not change the height map.

#### Height map

The actual height of the land of a kingdom. It is calculated in the Elevated stage from the rivers, so that the rivers run downhill, and from the elevation of the counties. It puts a ridge on the kingdom borders.

#### Biome

The kind of nature of a land hamlet. It comes from the temperature of the hamlet (the Initial Temperature field cooled by the height) and its aridity (the precipitation relative to what the temperature demands). There are 15 land biomes and two overrides: Mangrove on warm, wet and low coasts, and Volcano on rare hamlets of the mountains.

#### Flora and fauna

The plants and the creatures of a hamlet. A hamlet gets a few kinds of each (3 to 6 by default), drawn by frequency from the kinds that fit its biome, or the sea. The lists hold 208 kinds of flora and 167 kinds of fauna. Only the arcane plants and the monsters need the Supernatural Field, so they are found where it is high.

#### Resource

What a hamlet holds for people to use. The generation gives every hamlet an amount for each of 27 raw resources, and a variant of each: rye is a variant of grain. A potential is what the land can yield. A deposit is a rare find that often needs to be mined.

#### Prospect

A potential location for a settlement, with information about its resources, its water and its position in the kingdom. A Prospect is for a city, a town or a village, and a hamlet holds at most one.

Every land hamlet of a kingdom gets a score, and the best hamlets become the Prospects for cities and towns of the kingdom (20 by default, of which up to 4 are for cities), with a minimum spacing between them. Such a Prospect never touches the land of another kingdom. A Prospect is Rich, Average or Poor by its score. The sum of the scores of a kingdom decides how many of its Prospects for cities and towns are on show: all of them in the best kingdoms, a single one in the poorest.

The Prospects for villages are found another way: they stand where the persons live. A kingdom gets one for every 75 persons of its potential population by default. Its biomes share them by the persons that live in each, and a biome takes the hamlets with the most persons on and around them. Every Prospect for a village is on show.

Only the Prospects on show are drawn on a map, and only they get a settlement. A Prospect already has the name and the races of the settlement that stands on it. The travel network connects the Prospects for cities and towns on show.

#### Travel network

Roads, river routes and sea lanes that connect the Prospects for cities and towns on show. The villages are not on the network yet. The network of a kingdom is calculated from the Prospects of the kingdom and its bordering kingdoms. A route between Prospects in two kingdoms is decided by exactly one kingdom, so the network does not depend on the order the kingdoms are generated in. A `TravelRoute` is one such link, and its kind is a `TravelLink`: road, river route or sea lane.

### The society

Who lives on the map. The rules are in [docs/society-generation.md](docs/society-generation.md).

#### Race

A people that can live in the world: the 28 values of `Race`. Seven are human peoples; there is no plain human race. A race has a frequency in each biome, sometimes a height it lives above or below, a leaning to each type of faction, the races it appreciates and hates, a name style and its colours.

#### Main race and minority race

A kingdom holds a few races only, six by default: its main races, the largest by what the land would feed of each, and its minority races, which hold the last places by turn or by a draw. Only they share the potential population of the kingdom.

#### Potential population

How many persons the land of a kingdom can feed, by its food resources and the Prosperity field, shared between the races of the kingdom by their frequency in the biome of each hamlet and their height modifier at its height. It is an estimate of what the land can carry, not a count of people that exist.

#### Faction

An organized group of people of one kingdom with a common purpose. A faction has a type, which says what binds its members: Family, Race, Vocation, Belief, Magic or Place. It has a role: Ruling, Opposition or Lesser. The form is the name of a type in a role: a crown, a horde, a guild, a sect. A faction has a lead race, a seat on a Prospect on show for a city or a town, a grip from 0 to 1, and a main and a secondary colour.

#### Ruling faction, opposition and lesser faction

A kingdom with persons has exactly one ruling faction. Its lead race and its type are drawn together, from the size and the leanings of the races and from what the land says for each type. A kingdom has an opposition where its tension is high: rough land, a rival seat, precious finds, poor land, or a land that would as well carry another kind of ruler. The lesser factions live under the ruler: guilds of one trade, an order, a circle, a great house, a chartered town, an enclave.

#### Kingdom name

The name of the realm of the ruling faction, from the kingdom-name generator: the lead race of the ruling faction picks the word lists, the persons of the kingdom its size, and a ruling house brings its surname.

#### Settlement: city, town and village

A place where the persons of a kingdom live. A settlement stands on every Prospect on show: a city on a Prospect for a city, a town on a Prospect for a town and a village on a Prospect for a village. The capital of a kingdom is the settlement on the seat of its ruling faction, and it is a city whatever its Prospect is for.

A third of the persons of a kingdom live in its cities, a third in its towns and a third in its villages, by default. The cities share their persons by rank, the capital first, and so do the towns. A village holds the persons that live on and around its hamlet. A settlement has the name and the races of its Prospect, and a number of persons of each of those races.

#### Household

A family and its servants, living in one settlement. A household has a race, a wealth level (Destitute, Poor, Common, Comfortable or Rich), a surname, and sometimes a faction. The households of a settlement hold exactly its persons, race by race. The households of the factions come first: a faction gets two by default, at its seat where it can, and the first household of the ruling faction is Rich.

The households of a faction of the type Family are one house: they share a surname, and the head of a later one is a child or a sibling of the head of the first. `Household.Persons` holds the persons of the household from the Peopled stage on.

#### Person

A person of a household: its head, a husband or a wife, children, parents and siblings of the head, and the servants. A person has a given name and a surname, a race, a sex, an age at the start of play, a position in the household, and often a vocation. A child below the working age has none. The family is of the race of the household; a servant can be of another race and has a surname of its own.

#### Vocation and tool

The work a person does: the 51 values of `Vocation`, in nine sectors. A vocation has a lowest settlement tier it is found in, a share, and a standing that says which wealth it fits. The head of a household of a faction holds a vocation of its faction. A tool lists the vocations that work with it; no person is given tools yet.

#### Looks

What a portrait of a person is to show: its skin, eye and hair colour, its hairstyle, its outfit with a main and an accent colour, and up to three accessories. The head, its siblings and its children take each colour from their father or their mother; everybody else has the colours of the race. The hair greys with age. A hairstyle, an outfit and an accessory say who wears them: the sex, the races, the wealth, the vocations, the ages and whether married.

## Documentation

| Document | What it holds |
| --- | --- |
| [docs/map-generation.md](docs/map-generation.md) | The generation rules of the map, layer by layer |
| [docs/society-generation.md](docs/society-generation.md) | The generation rules of the society, stage by stage |
| [docs/NameGenerator-Reuse.md](docs/NameGenerator-Reuse.md) | The person-name generator: the names of the persons, the surnames of the houses and some place names come from it. Brought over unchanged |
| [docs/RegionNameGenerator-Reuse.md](docs/RegionNameGenerator-Reuse.md) | The kingdom-name generator: the original, its defects and its corrected mode. Brought over unchanged |
| [docs/map-generation-research.md](docs/map-generation-research.md) | Why a rule is as it is, what was weighed against it and what is still open |
| [docs/default-parameter-set.json](docs/default-parameter-set.json) | The default Parameter Set. Written from the code, see below |
| [docs/parameter-set.schema.json](docs/parameter-set.schema.json) | The JSON Schema of a Parameter Set file: the description, default and range of every parameter. Written from the code, do not edit |

The two json files are written from the code. Run these after a parameter changes (the paths are relative to the `MapDemo` folder):

```powershell
dotnet run --project MapDemo -c Release -- --export-parameters ../docs/default-parameter-set.json
```

```powershell
dotnet run --project MapDemo -c Release -- --export-schema ../docs/parameter-set.schema.json
```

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

### The demo app

```powershell
dotnet run --project MapDemo -c Release
```

Then open http://localhost:5288. The map pans by dragging and zooms with the wheel. The page has:

* **Seed**: the seed text of the foundation. A new seed discards the world and builds another.
* **Base map**: the elevation of the counties, the biomes of the hamlets, the height map, or a blank base.
* **Layers**: the borders, the rivers and lakes, the Prospects on show, the travel network, the names of the kingdoms and of their settlements, a hillshade, the final biomes, and a tint for each of the four Fields.
* **Under the pointer**: click the map to see the kingdom, the county and the hamlet at that point. With the Prospects or the names on, it also shows the races and the factions of the kingdom and the Prospect of the hamlet. With the travel network on, it shows the settlement of the hamlet with its persons. With Households on, it lists the households of that settlement and every person of them, with age, vocation and looks.

A kingdom is only taken as far as something asks for. The height map is built for the Height base map, the hillshade and the final biomes. The Prospects and the names plan the kingdom, which builds its height map too. The travel network settles the kingdoms in view and the kingdoms around them, which plans one ring more: it is the slowest layer. Households peoples only the kingdom that is clicked.
