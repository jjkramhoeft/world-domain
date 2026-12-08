# World domain

[README.md](README.md) defines every concept of the domain model in a few lines and is the source of every name. Read it first. The detail of a concept of the map is in docs/map-generation.md.

## Docs

- [docs/map-generation.md](docs/map-generation.md): the generation rules of the map (geography, climate, biomes, flora and fauna, resources). Read the section for the layer at hand; each section states its kingdom generation stage. Sections 1 and 3-8 hold the structure. Appendices B-D are crop and resource data tables, F is the bedrock types and G the resource groups. Sections 15 and 16 (Prospects and the travel network), section 19 and Appendix E are placeholders: those layers are not in the generator yet.
- [docs/map-generation-research.md](docs/map-generation-research.md): why a rule is as it is, what was weighed against it and what is still open. Read it when a rule is questioned or changed.
- [docs/default-parameter-set.json](docs/default-parameter-set.json): the default Parameter Set, grouped by kingdom generation stage: the numbers of the rules, and no lists. map-generation.md quotes the same defaults in its text; change them together. Written from the code: `dotnet run --project MapDemo -c Release -- --export-parameters ../docs/default-parameter-set.json`.
- [docs/parameter-set.schema.json](docs/parameter-set.schema.json): generated, do not edit. The descriptions live in `[Description]` attributes in `model/parameters/ParameterSet.cs`; give every new parameter one, then write the file again with `dotnet run --project MapDemo -c Release -- --export-schema ../docs/parameter-set.schema.json`.

The algorithms and the two documents were brought over from the gameworld repo on 2026-12-08. A kingdom was a region there, a county a zone and a hamlet a patch. The society (society-generation.md), the basis docs and the research notes are still only in that repo.

## Authority

The readme decides the domain model and the names. map-generation.md decides the generation rules of the map. When the two disagree, or the code disagrees with either, report it to the user before changing any of them.

## Code

.NET 10, one solution: `world-domain.slnx`.

- `model` (`WorldDomain`, namespace `model`): the domain model of the readme. No generation logic. `Kingdom`, `County` and `Hamlet` are the entities. `model/static` holds the reference data: each list is a `StaticType<T>` with one `static readonly` value per entry, and the generation reads `Index` where a value is part of a hash or indexes a table, so a new value goes last. They are classes, not enums: compare with `==` or `In(...)`, never with `switch` or `is` patterns. `model/helpers` holds the small value types (identities, `WorldPoint`, `HeightMap`, `HamletResources`). `model/parameters` holds the Parameter Set: `ParameterSet.Default` must equal docs/default-parameter-set.json (a test checks it).
- `WorldGenerator`: the algorithms of map-generation.md, one folder per layer. `World` is the entry point: it holds one foundation and computes and caches every layer on demand. The builders in `Stages` keep their own working data (`DetailWork`, `ElevationWork`) and write the result onto the `Kingdom` with `ApplyTo`.
- `MapDemo`: the demo app (web map viewer). `dotnet run --project MapDemo -c Release`, then open http://localhost:5288. The server is `Program.cs`, the page is `wwwroot/index.html`.
- `WorldGenerator.Tests`: `dotnet test world-domain.slnx -c Release`. `ReferenceTests` holds hashes of what the gameworld generator made for the default seed: a failure there means the map of every world has changed.

Generation code must stay a pure function of the foundation: every random choice goes through `Hashing` with the purpose number the doc gives, and no step may depend on the order kingdoms are generated in (a test checks that too).
