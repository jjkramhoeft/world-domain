# World domain

[README.md](README.md) defines every concept of the domain model in a few lines and is the source of every name. Read it first. The detail of a concept is in one of the two generation docs: the map or the society.

## Docs

- [docs/map-generation.md](docs/map-generation.md): the generation rules of the map (geography, climate, biomes, flora and fauna, resources, Prospects for cities, towns and villages, travel network). Read the section for the layer at hand; each section states its kingdom generation stage. Sections 1 and 3-8 hold the structure. Appendices B-D are crop and resource data tables, F is the bedrock types and G the resource groups. Section 19 and Appendix E are only pointers: the races are in society-generation.md.
- [docs/society-generation.md](docs/society-generation.md): the generation rules of the society. Its head lists what the generator holds: the races (section 2), the races of a kingdom with their potential population (3), the factions (4), the name of a kingdom (4.10), the races (5.1) and the name (5.3) of a settlement on a Prospect, the settlements of a kingdom with their persons (5.2), the households (6), the persons (7), the tools of the vocations (8.1) and the looks (9). All of it is in the generator. Where it says "the reference data", it means the lists of `model/static`.
- [docs/NameGenerator-Reuse.md](docs/NameGenerator-Reuse.md) and [docs/RegionNameGenerator-Reuse.md](docs/RegionNameGenerator-Reuse.md): the person-name and the kingdom-name generator of an earlier project, brought over unchanged, with the names of that project. The code is `WorldGenerator/Names`. The nine name models are the files of `WorldGenerator/Names/Data/`, embedded in the assembly; never re-sort or regenerate them, the names of a seed depend on their exact content. Adding, removing or reordering a word of a word list or a lexicon in `WorldGenerator/Names` changes the names of every world.
- [docs/map-generation-research.md](docs/map-generation-research.md): why a rule is as it is, what was weighed against it and what is still open. Read it when a rule is questioned or changed.
- [docs/default-parameter-set.json](docs/default-parameter-set.json): the default Parameter Set, grouped by kingdom generation stage: the numbers of the rules, and no lists. map-generation.md quotes the same defaults in its text; change them together. Written from the code: `dotnet run --project MapDemo -c Release -- --export-parameters ../docs/default-parameter-set.json`.
- [docs/parameter-set.schema.json](docs/parameter-set.schema.json): generated, do not edit. The descriptions live in `[Description]` attributes in `model/parameters/ParameterSet.cs`; give every new parameter one, then write the file again with `dotnet run --project MapDemo -c Release -- --export-schema ../docs/parameter-set.schema.json`.

The algorithms and the documents were brought over from the gameworld repo on 2026-12-08. A kingdom was a region there, a county a zone and a hamlet a patch. The basis docs (races-basis.md, tools-basis.md), the plans and the research notes are still only in that repo.

When more is brought over, copy the code and rename it, and then check every string in it: a word list is data, and the rename must not touch it (the kingdom-name generator has the suffix "Region").

## Authority

The readme decides the domain model and the names. map-generation.md decides the generation rules of the map, and society-generation.md those of the society. When two of them disagree, or the code disagrees with one, report it to the user before changing any of them.

## Code

.NET 10, one solution: `world-domain.slnx`.

- `model` (`WorldDomain`, namespace `model`): the domain model of the readme. No generation logic. `Kingdom`, `County`, `Hamlet`, `Prospect`, `Faction`, `Settlement`, `TravelRoute`, `Household`, `Person` and `Looks` are the entities. A kingdom holds its households, and a household its persons. `TravelLink` is the kind of a route (road, river route, sea lane), a reference type: one link of the network is a `TravelRoute`. `model/static` holds the reference data: each list is a `StaticType<T>` with one `static readonly` value per entry, and the generation reads `Index` where a value is part of a hash or indexes a table, so a new value goes last. They are classes, not enums: compare with `==` or `In(...)`, never with `switch` or `is` patterns. `model/helpers` holds the small value types (identities, `WorldPoint`, `HeightMap`, `HamletResources`). `model/parameters` holds the Parameter Set: `ParameterSet.Default` must equal docs/default-parameter-set.json (a test checks it).
- `WorldGenerator`: the algorithms of map-generation.md and society-generation.md, one folder per layer. `World` is the entry point: it holds one foundation and computes and caches every layer on demand. The builders in `Stages` keep their own working data (`DetailWork`, `ElevationWork`, `PlanWork`, `SettlementWork`) and write the result onto the `Kingdom` with `ApplyTo`.
- `MapDemo`: the demo app (web map viewer). `dotnet run --project MapDemo -c Release`, then open http://localhost:5288. The server is `Program.cs`, the page is `wwwroot/index.html`.
- `WorldGenerator.Tests`: `dotnet test world-domain.slnx -c Release`. `ReferenceTests` holds hashes of what the gameworld generator made for the default seed, for the map and for the Planned stage, `SettleTests` those of the Settled stage and `PeopleTests` those of the Housed and the Peopled stage: a failure there means every world has changed. Settling a kingdom plans the nine kingdoms around it, so the tests of the Settled stage and later share one world (`SettledWorld`).

Generation code must stay a pure function of the foundation: every random choice goes through `Hashing` with the purpose number the doc gives, and no step may depend on the order kingdoms are generated in (a test checks that too).
