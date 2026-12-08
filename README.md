# World domain

The domain model of a map-based fantasy world, a generator that builds the map of that world on demand, and a small web app that shows it. The world is unbounded: kingdoms with seas, rivers, heights, biomes, flora, fauna and resources come into existence as you look at them.

The generation algorithms were brought over from the gameworld repo on 2026-12-08, onto the domain model of this repo. This readme defines the concepts and is the source of every name. The rules of the generation are in [docs/map-generation.md](docs/map-generation.md).

Contents: [Status](#status) · [Projects](#projects) · [Concepts](#concepts) · [Documentation](#documentation) · [Build and run](#build-and-run)

## Status

The map is generated from the cells to the resources: the kingdoms, counties and hamlets, the oceans, the rivers and lakes, the height map, and the biome, flora, fauna and resources of every hamlet. The generator gives the same result as the generator of the gameworld repo for the same seed and parameters: the two were compared on six kingdoms of two seeds and on 32 rendered views, and every value and every pixel was the same.

Not in the generator yet:

* Prospects for cities, towns and villages
* The travel network
* Cities, towns and villages
* The names of the kingdoms
* The society: the potential population of the races, the factions, the households and the persons

The reference data of the society is here already (races, vocations, tools, looks, factions), in `model/static`. No rule reads it yet.

## Projects

| Project | Folder | What it is |
| --- | --- | --- |
| `WorldDomain` | `model` | The domain model: the entities (`Kingdom`, `County`, `Hamlet`), the reference data in `model/static`, the foundation and the Parameter Set. No generation logic |
| `WorldGenerator` | `WorldGenerator` | The algorithms of docs/map-generation.md, one folder per layer. `World` is the entry point |
| `MapDemo` | `MapDemo` | The demo app: a web map viewer on top of the generator |
| `WorldGenerator.Tests` | `WorldGenerator.Tests` | Tests of the generator |

## Concepts

Each concept below says what the thing is, what it is called and how it relates to the others.

```text
Foundation = seed + generator version + Parameter Set
└─ World, unbounded
   └─ Map                               docs/map-generation.md
      ├─ Kingdom ▸ County ▸ Hamlet      three nested levels, each built from Cells
      ├─ County                         elevation, bedrock; ocean counties form Seas
      ├─ Hamlet                         biome, flora and fauna, resources
      ├─ Kingdom                        rivers, lakes, height map
      └─ Fields                         precipitation, initial temperature, prosperity, supernatural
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

Everything the generator makes is derived data: a pure function of the foundation (seed + Parameter Set + generator version). Kingdoms, counties, hamlets, rivers, lakes, heights, biomes, flora and fauna and resources are derived. A store of it is only a cache: it can be evicted and recomputed with an identical result.

#### Randomness

There is no shared random stream. Every generation step seeds itself from a hash of (foundation seed, entity identity, purpose). A kingdom gets the same result whether it is generated first or thousandth, so generation is independent of the order the world is explored in.

Where a step needs a sequence of random numbers (pick 3 of the county cells of a kingdom, say), a small generator is seeded from the hash of that one cell and consumed in a fixed order.

#### Identity

All structural identities are deterministic. No database generated ids appear in the domain.

* Kingdom, county cell and hamlet cell = coordinate in the grid of its level
* County and hamlet = the identity of its root cell (see County)

#### Kingdom generation stage

A kingdom moves through the stages below, in the order of the table and one stage at a time. Stages only advance, a kingdom never moves backwards.

| Stage | Contains | Needs |
| --- | --- | --- |
| Sited | Kingdom, county and hamlet cell location, county cells' initial elevation and bedrock. Ocean seeds, the determined number of links, expansions and mergers | The foundation only |
| Outlined | Counties linked, expanded and merged. Sea access | All kingdoms within the link range + 5 rings Sited (7 rings at the defaults) |
| Detailed | Hamlet mergers, rivers, lakes. Estimated biomes and resources | All bordering kingdoms Outlined |
| Elevated | Height map. Final biomes and resources | All bordering kingdoms Detailed |

Sited is not a state a kingdom is in. It needs only the seed, so it is a pure function that can be calculated for any kingdom at any time. Stored kingdoms start at Outlined. The stages after Elevated (Planned, Settled, Housed and Peopled) are not in the generator yet.

Biomes and resources exist in two forms. The estimated form is calculated in the Detailed stage with a typical height per elevation, and the final form in the Elevated stage with the height from the height map. The flora and fauna of a hamlet follow its biome, so they exist in the same two forms. `Hamlet.IsFinal` says which form a hamlet holds.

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

## Documentation

| Document | What it holds |
| --- | --- |
| [docs/map-generation.md](docs/map-generation.md) | The generation rules of the map, layer by layer. Sections 15 and 16 (Prospects and the travel network) are placeholders |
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
Kingdom kingdom = world.Advance(new KingdomId(0, 0), KingdomStage.Elevated);

foreach (var county in kingdom.LandCounties)
    foreach (var hamlet in county.Hamlets)
        Console.WriteLine($"{county.Elevation} {hamlet.Biome} {hamlet.Resources.Food:0.00}");
```

### The demo app

```powershell
dotnet run --project MapDemo -c Release
```

Then open http://localhost:5288. The map pans by dragging and zooms with the wheel. The page has:

* **Seed**: the seed text of the foundation. A new seed discards the world and builds another.
* **Base map**: the elevation of the counties, the biomes of the hamlets, the height map, or a blank base.
* **Layers**: the borders, the rivers and lakes, a hillshade, the final biomes, and a tint for each of the four Fields.
* **Under the pointer**: click the map to see the kingdom, the county and the hamlet at that point.

The height map of a kingdom is only built when something asks for it: the Height base map, the hillshade, or the final biomes.
