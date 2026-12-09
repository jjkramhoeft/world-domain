# Plan: a model that only the generator writes, and eviction

Status: implemented 2026-12-09, with two changes to the plan: see "As built" at the end. No
reference hash changed.

## Problem

Three weaknesses of the code, found in a review on 2026-12-08.

1. **The model loses data.** A hamlet holds one form of its biome, resources, flora and fauna.
   The Elevated stage writes the final form over the estimated one, and later stages still read
   the estimated one. So the generator keeps its own copy in `DetailWork`, and the model alone
   cannot say what the estimated form was.
2. **Anybody can change the model.** Every entity has public setters and `List<>` properties,
   although derived data never changes. A caller that holds a `Kingdom` can change what the
   generator made.
3. **Nothing is ever evicted.** The readme says derived data is only a cache that can be
   evicted and recomputed. `World`, `CellMap` and `RiverBeds` only grow.

## Measured

Default seed, default Parameter Set, Release build, managed heap after a full collection.
"Stored" is the number of kingdoms `World` holds.

One kingdom, (0, 0), in a fresh world, stage by stage. The times of the first rows include the
start-up of the runtime.

| Taken to | Time | Heap | Stored | Of them Detailed or later |
|---|---|---|---|---|
| Outlined | 42 ms | 0.7 MB | 1 | 0 |
| Detailed | 180 ms | 1.7 MB | 9 | 1 |
| Elevated | 1,336 ms | 20.3 MB | 54 | 28 |
| Planned | 60 ms | 20.6 MB | 54 | 28 |
| Settled | 2,193 ms | 51.5 MB | 103 | 63 |
| Housed | 5 ms | 51.5 MB | 103 | 63 |
| Peopled | 29 ms | 51.9 MB | 103 | 63 |

The kingdom has 117 hamlets, 36 Prospects, 313 households and 1,015 persons. Its height map
is 270 by 231 cells: 0.24 MB.

A block of kingdoms in a fresh world:

| Block | Taken to | Time | Heap | Stored |
|---|---|---|---|---|
| 7 × 7 | Detailed | 0.9 s | 31 MB | 81 |
| 7 × 7 | Elevated | 6.0 s | 118 MB | 204 |
| 3 × 3 | Peopled | 4.3 s | 92 MB | 152 |
| 7 × 7 | Peopled | 11.5 s | 230 MB | 278 |

The 49 peopled kingdoms hold 90,566 persons. A peopled kingdom costs 4.7 MB and 234 ms in a
block, with everything around it. At that rate 1,000 peopled kingdoms are 4.7 GB. No single
layer explains it: the height map of a kingdom is a twentieth of its share.

Where the model is written after an entity is made, in the whole code:

| Written | By | When |
|---|---|---|
| The stage data of `Kingdom` | the four `ApplyTo` and `World.AdvanceOne` | each stage |
| `County.Hamlets` | `DetailWork.ApplyTo` | Detailed |
| The form of a `Hamlet`, `MeanHeightM`, `IsFinal` | `ElevationWork.ApplyTo` | Elevated: the overwrite |
| `Prospect.Name`, `Prospect.Races` | `PlanWork.ApplyTo` | Planned |
| `Faction.MainColor`, `Faction.SecondaryColor` | `FactionRules.GiveColors` | Planned, inside the builder |
| `Person.Looks` | `PersonRules` | Peopled, inside the builder |
| `Household.Persons` | `World.AdvanceOne` | Peopled |

No test and no other project makes a model entity or writes to one. `PersonRules` already
builds its persons from a private draft.

## Found on the way

**The Elevated stage reads further than the readme says.** The stage table of the readme
gives its need as "all bordering kingdoms Detailed": 9 kingdoms. Taking one kingdom to
Elevated leaves 28 kingdoms Detailed or later. As the code reads: `HeightMapBuilder` asks
`RiverBeds.Final` for a bordering kingdom whose rivers cross its neighbours, and
`RiverBeds.ComputeFinal` reads the Detailed data of the 3 × 3 kingdoms around that kingdom.
Nothing fails, because `World.DetailOf` takes a kingdom to Detailed when it is asked. The
result does not depend on the order either. But the readme and the code disagree, and an
eviction policy must know the real reach. Step 1 pins it down.

The reach was measured for step 1, on 25 kingdoms of each of the seeds `cellgen` and `atlas`,
each in a world of its own. Kingdoms other than the one advanced, and how far out they lie:

| Taken to | Detailed or later | Planned or later |
|---|---|---|
| Detailed | none (the 8 bordering kingdoms are Outlined) | none |
| Elevated, Planned | 23 to 36, 3 rings out in 45 cases of 50, 2 in the other 5 | none |
| Settled, Housed, Peopled | 53 to 71, 4 rings out | the 8 bordering kingdoms |

So every stage reaches what its need says but Elevated. `StageReachTests` keeps it.

## Decisions

1. **A hamlet keeps both forms.** `Hamlet.Estimated` and `Hamlet.Final` are a `HamletForm`:
   the climate with its biome, the resources, the flora and the fauna. `Final` is null before
   the Elevated stage. An ocean hamlet has one form, `Estimated`. `Hamlet.Biome`, `Climate`,
   `Resources`, `Flora` and `Fauna` stay and read the final form where there is one, so no
   reader changes. `IsFinal` stays and is worked out: `Final` is there, or the hamlet is ocean.
2. **Only the generator writes the model.** A property an entity is born with is `init`. A
   property a later stage adds is `internal set`, and the model lets `WorldGenerator` see its
   internals. A list is an `IReadOnlyList<>`. No entity has a public setter.
3. **A kingdom only gains.** No stage changes or removes what an earlier stage wrote. With
   decision 1 the overwrite of the hamlet form was the only case.
4. **The work objects stay.** `DetailWork`, `ElevationWork`, `PlanWork` and `SettlementWork`
   hold what only the generator reads: the river nodes of a hamlet, the scores, the cost grid.
   The model is written from them, one way, and shares their lists instead of copying them.
5. **`World` keeps the stage of a kingdom apart from the data it holds.** The stage only
   advances, as the readme says. The data can be evicted, and it comes back identical when it
   is asked for. So "Settled needs every bordering kingdom Planned" stays true after a
   neighbour is evicted.
6. **Eviction is by whole kingdom.** `World.Evict(id)` drops everything `World` holds for
   one kingdom. Dropping single layers comes only if step 7 shows one layer worth it.
7. **The policy stays outside `World`**, as the readme says. The demo app gets a cap.
8. **No world changes.** Every reference hash stays what it is, and the generator version
   stays 1. A hash that changes is a fault of the change.
9. **The stage table of the readme gets the real need of Elevated**, as step 1 finds it. The
   code is not narrowed: that would change every height map.

## What changes in the readme

The readme decides the model, so these are its changes, to be made with the code:

- "Kingdom generation stage": the sentence on `Hamlet.IsFinal` becomes "`Hamlet.Estimated` and
  `Hamlet.Final` hold the two forms, and `Hamlet.Biome` and the others give the final one
  where there is one." The need of Elevated in the table is corrected (decision 9).
- "Derived, authored and played data": one sentence more. "Only the generator writes derived
  data: the model has no public setter."
- "Build and run", "The generator": `World.Evict`, and that the stage of a kingdom is kept
  when its data is evicted.

## The design

### The hamlet

```csharp
public sealed record HamletForm(
    BiomeRecord? Climate, HamletResources Resources, IReadOnlyList<Flora> Flora, IReadOnlyList<Fauna> Fauna)
{
    public Biome? Biome => Climate?.Biome;
}

public class Hamlet
{
    public HamletForm Estimated { get; init; }
    public HamletForm? Final { get; internal set; }          // from the Elevated stage on
    public double? MeanHeightM { get; internal set; }        // from the Elevated stage on

    public HamletForm Form => Final ?? Estimated;
    public Biome? Biome => Form.Biome;                        // and Climate, Resources, Flora, Fauna
    public bool IsFinal => Final != null || IsOcean;
}
```

`HamletDetail` and `HamletFinal` of the generator hold the same climate, resources and lists
today. The model takes them as they are, so a second form costs a small object per hamlet and
no copy.

### Who writes what

| Entity | `init` | `internal set` |
|---|---|---|
| `Kingdom` | `Id`, `Counties`, `HasSeaAccess` | `Stage` and everything a stage adds |
| `County` | all but | `Hamlets` (Detailed) |
| `Hamlet` | all but | `Final`, `MeanHeightM` (Elevated) |
| `Prospect`, `Faction`, `Settlement`, `TravelRoute`, `Person`, `Looks` | all | none |
| `Household` | all but | `Persons` (Peopled) |

Three builders make an entity first and finish it later. They change so that the entity is
made once, complete:

- `PlanBuilder` makes the Prospects before the factions and the names exist, and the factions
  read them. It keeps working on its own Prospects and makes the ones of the kingdom at the
  end, with the name and the races. `FactionProspect` and `PlanWork.Places` must point at the
  final ones.
- `FactionRules.GiveColors` runs before the factions are made, or the factions are made after
  it from a draft.
- `PersonRules` gives `LooksRules` its drafts and makes each `Person` with its looks.

### World

```
World
  stage of each kingdom      only advances; a few bytes a kingdom
  slot of each held kingdom  the Kingdom, the four work objects, the cost grid, the river beds
```

- `StageOf(id)` gives the stage, held or not.
- `Advance(id, stage)` gives the kingdom with its data at `stage` or later. Where the data
  was evicted it is made again, and the stage does not move.
- `Find(id)` and `Kingdoms` give what is held.
- `Evict(id)` drops the slot. A caller that still holds the `Kingdom` keeps a complete
  kingdom that `World` no longer knows.
- `Trim()` clears the caches of `CellMap` when they hold more than a limit. It is called
  between two calls of `Advance`, never inside one: a builder reads those caches while it
  runs. The cells of a held kingdom are made again when a neighbour asks.

Evicting is safe without any bookkeeping between kingdoms. A neighbour that was made from
the data of kingdom K stays right when K is dropped, because K made again is the same K.

## Weighed and dropped

- **The work data on the model**, so that one representation is left. The river nodes, the
  scores and the cost grids are not concepts of the readme, and the model would hold the
  insides of the generator.
- **A model that never changes at all**: every stage makes a new `Kingdom`, and a held one
  is a snapshot. This is what the review first proposed. It gains over decision 2 only where
  one thread reads a kingdom while another advances it, or where single layers are evicted.
  `World` is not thread-safe, and decision 6 evicts whole kingdoms. It costs every `ApplyTo`,
  a copy of the counties and hamlets at two stages, and `Assert.Same(kingdom, world.Find(id))`
  no longer holds across stages. It can follow later: decisions 1 to 3 are the first half of it.
- **Lowering the stage of an evicted kingdom.** It is the least code: `StageOf` gives what is
  held. But the readme says a kingdom never moves backwards, and a Settled kingdom would stand
  beside a neighbour that is "not yet Planned".
- **A cap inside `World`** that evicts by itself. Which kingdom to keep depends on where the
  player is, and `World` does not know that.

## Steps

1. Measure the reach of every stage: a test that takes one kingdom to each stage in a fresh
   world and lists the kingdoms held and their stages, on the default seed and on `atlas`.
   Write the result into the stage table of the readme (decision 9) and keep the test.
2. `model/helpers/HamletForm.cs` and `model/Hamlet.cs`: the two forms (decision 1).
   `DetailWork.ApplyTo` sets `Estimated`, `ElevationWork.ApplyTo` sets `Final`.
   `KingdomDigest` reads both forms from one kingdom and no longer refuses a kingdom that is
   past Detailed. Its text stays the same byte for byte.
3. The three builders that finish an entity late (above).
4. The ten entities of `model`: `init`, `internal set` and `IReadOnlyList<>` by the table
   above. `InternalsVisibleTo("WorldGenerator")` in `model`. The `ApplyTo` methods share the
   lists of the work objects where they copy them today.
5. `World`: the slot of a kingdom and the stage table. The six dictionaries of a kingdom and
   the two of `RiverBeds` become one slot. `Evict`, `Trim`, and `Advance` that makes evicted
   data again.
6. Tests:
   - No entity of `model` has a public setter or a public `List<>`.
   - The estimated form read at Peopled is the estimated form read at Detailed.
   - Evict and advance again: the four digests of a kingdom are what they were.
   - Evict a neighbour of a Settled kingdom: `StageOf` of both is unchanged, and the kingdom
     is the same object with the same digest.
   - `Trim` between two calls changes no digest.
7. Measure the heap by layer: the block of 7 × 7 again, with each of the work objects, the
   cost grids, the river beds, the caches of `CellMap` and the persons counted apart. Decide
   from it whether a layer is worth evicting alone, and the limit of `Trim`.
8. `MapDemo`: a cap on the held kingdoms. Over the cap it evicts the ones farthest from the
   last view, then calls `Trim`.
9. `README.md` (above) and `CLAUDE.md`: the paragraph on `model` and the one on
   `WorldGenerator` say who writes the model and that `World` evicts.

Steps 2 to 4 are one change and steps 5 to 8 another. Each can be merged alone.

## Done when

- `dotnet test world-domain.slnx -c Release` passes with the new tests, and no reference hash
  was touched.
- A consumer project cannot compile `kingdom.Name = "x"` or `kingdom.Settlements.Add(...)`.
- The 7 × 7 block to Peopled, evicted down to its middle 3 × 3 and trimmed, holds no more heap
  than a fresh 3 × 3 block plus a tenth.
- The demo app, panned across 200 kingdoms with the travel network on, stays under its cap.

## As built

Implemented on 2026-12-09. Two things differ from the plan above.

- **The demo app evicts by last use, not by distance.** The plan had it evict the kingdoms
  farthest from the last view. The host does not know the view: it sees tiles, one at a time.
  `World` knows when a kingdom was last asked for, so it got `EvictOldest(keep)`, and the host
  calls it past its cap. When to call it and how many to keep is still the host's choice
  (decision 7).
- **`Trim` takes its limit as an argument**, with a default, so that a test can clear the
  caches whatever they hold.

Measured after the change, as above: default seed, Release build, heap after a full
compacting collection. Each step ran in a method of its own, so no temporary kept a kingdom
alive: the first numbers were up to 100 MB too high for that reason.

The block of 7 × 7 by stage. "Kingdoms" is what `EvictOldest(0)` frees and "cell caches" what
`Trim(0)` frees after it. Nothing is left after the two: 0.04 MB at the most.

| Taken to | Heap | Held | Kingdoms | Cell caches |
|---|---|---|---|---|
| Outlined | 1.9 MB | 49 | 0.1 MB | 1.8 MB |
| Detailed | 29.6 MB | 81 | 19.3 MB | 10.2 MB |
| Elevated | 113.5 MB | 204 | 83.5 MB | 30.0 MB |
| Planned | 117.2 MB | 204 | 87.2 MB | 30.0 MB |
| Settled | 185.9 MB | 278 | 148.7 MB | 37.2 MB |
| Peopled | 223.0 MB | 278 | 185.8 MB | 37.2 MB |

- **No layer is worth evicting alone** (step 7). Of the 186 MB of the kingdoms, 19 are there
  at Detailed, the Elevated stage adds 64, Planned 4, Settled 62 and the persons 37. The
  steps of Elevated and Settled include the kingdoms they take along. No layer is half of
  it, so eviction stays by whole kingdom (decision 6).
- **The cell caches are a sixth of the heap**: 481,000 entries, 77 bytes each. More than half
  of that is the storage of the dictionaries, which a cleared dictionary keeps: `Trim` gives
  it back too. The default limit of `Trim` is 1,000,000 entries, about 77 MB.

Eviction:

| | Heap | Held |
|---|---|---|
| A fresh block of 3 × 3 to Peopled | 88.3 MB | 152 |
| The block of 7 × 7 to Peopled | 223.0 MB | 278 |
| Evicted down to its middle 3 × 3 | 55.9 MB | 9 |
| And trimmed | 19.0 MB | 9 |

A peopled kingdom alone is 2.1 MB. The middle kingdom evicted and taken to Peopled again
takes 199 ms with the cell caches empty and only its 8 neighbours held, and 102 ms once more.
Making it again holds 17 kingdoms more: the ones its height map reads.

A walk east over 150 kingdoms, each taken to Peopled:

| | Time | Heap at the end | Held | Cell entries |
|---|---|---|---|---|
| No eviction | 66.5 s | 1,246 MB | 1,710 | 2,798,000 |
| Past 300 held: `EvictOldest(225)`, then `Trim` | 63.8 s | 191 MB, 245 MB at the most | 225 | 868,000 |

The cap costs no time on a walk: what is evicted lies behind.

Left open:

- A list of the model is read-only by its type, but some are an ordinary list underneath, so
  a cast could still change them.
- `World` is still not thread-safe, and the demo app still draws one tile at a time.
