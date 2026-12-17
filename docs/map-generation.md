# How the map is generated

This document describes every step that turns a foundation seed into the map: the cell
hierarchy, oceans, elevation types, fields, rivers, lakes, the height map, biomes, flora
and fauna, resources, Prospects for cities, towns and villages, the travel network and the
wonders. It is
the specification of the map generation algorithms. The [readme](../README.md) defines the
concepts around them (foundation, Parameter Set, identity, kingdom generation stages), and
the names in this document follow the readme. Default parameter values are given in
parentheses or in tables. The parameters and their defaults are defined in
[ParameterSet.cs](../model/parameters/ParameterSet.cs), grouped by kingdom generation stage.

The society that lives on the map (races, the potential population, factions, cities and
towns, families and persons) is specified in [society-generation.md](society-generation.md).
The races and the potential population were section 19 and Appendix E of this document
until 2026-11-15.

Each section states the kingdom generation stage that its result belongs to. The reasons
behind the algorithms are in [map-generation-research.md](map-generation-research.md).
The algorithms were first worked out in an earlier prototype called Sandbox 4.


## Contents

1. [Overview](#1-overview)
2. [Basics: units, hashing, random numbers, noise](#2-basics)
3. [One level of cells: a jittered-grid Voronoi diagram](#3-one-level-of-cells)
4. [The three-level hierarchy](#4-the-three-level-hierarchy)
5. [Oceans](#5-oceans)
6. [County and hamlet mergers](#6-county-and-hamlet-mergers)
7. [Classifying a point](#7-classifying-a-point)
8. [Elevation types](#8-elevation-types)
9. [Fields](#9-fields)
10. [Rivers](#10-rivers)
11. [Lakes](#11-lakes)
12. [Height map](#12-height-map)
13. [Biomes](#13-biomes)
14. [Resources](#14-resources)
15. [Prospects for cities, towns and villages](#15-prospects-for-cities-towns-and-villages)
16. [Travel network](#16-travel-network)
17. [Drawing the map](#17-drawing-the-map)
18. [Order of work and pitfalls](#18-order-of-work-and-pitfalls)
19. [Races and potential population](#19-races-and-potential-population) (moved to society-generation.md)
20. [Wonders](#20-wonders)

Appendices: [A. Exact generators](#appendix-a-exact-generators) ·
[B. Crop tables](#appendix-b-crop-tables) ·
[C. Factors by biome](#appendix-c-factors-by-biome) ·
[D. Resource rules in full](#appendix-d-resource-rules-in-full) ·
[E. The default races](#appendix-e-the-default-races) (moved to society-generation.md) ·
[F. Bedrock types](#appendix-f-bedrock-types) ·
[G. Resource groups and catalogue](#appendix-g-resource-groups-and-catalogue)

---

## 1. Overview

The map is an unbounded plane measured in metres. Nothing is generated up front. Every
layer is a pure function of `(foundation seed, Parameter Set, position)` and is computed on
demand, then cached. Two rules make that possible:

- **Per-cell randomness comes from a hash**, never from a shared random stream:
  `hash(seed, purpose, i, j)` gives the random numbers of grid square `(i, j)` for one
  purpose. The result does not depend on the order in which cells are visited.
- **Every value depends on a bounded neighbourhood.** A cell can be evaluated by looking
  at a fixed number of cells around it, so the map is the same whether you approach a
  place from the east or the west.

The layers, in dependency order:

```
seed ──► cell hierarchy (kingdoms 128 km ▸ counties 32 km ▸ hamlets 8 km)
          │
          ├─► oceans (ocean seeds → links → expansion, on county cells)
          ├─► mergers (county cells merge into a neighbour, hamlet cells into a neighbour in the same county)
          ├─► elevation type (Flat Land / Lowland / Hills / Mountains)
          │
seed ──► fields (initial temperature, precipitation, prosperity, supernatural)
          │
          ├─► rivers      per kingdom: space colonization from the sea into the land
          ├─► lakes       per kingdom: on rivers
          ├─► height map  per kingdom (raster): fitted to the rivers and the coast
          ├─► biomes      per hamlet: fields + height
          ├─► flora, fauna per hamlet: biome + supernatural
          ├─► resources   per hamlet: biome, water, elevation type, bedrock, prosperity
          ├─► Prospects   per kingdom: scored hamlets → Prospects for cities and towns; peopled hamlets → Prospects for villages
          └─► travel      roads, river routes, sea lanes between the Prospects for cities and towns
```

The first block (hierarchy, oceans, mergers) is "the map" in the narrow sense: it decides
where land and sea are and how the land is divided. Everything after it is a layer on top
that reads the map but never changes it. In particular the **height map is derived from
the rivers**, not the other way round: rivers are drawn first as branching trees, and the
height map is then built so that those rivers run downhill.

The society is one more layer on top: the potential population of a kingdom is what its
land can feed, shared between the races of the kingdom by biome and height. It reads the height map and
the final biomes and resources, and it is specified in
[society-generation.md](society-generation.md).

A **kingdom** is the unit of work for most layers: rivers, lakes, Prospects and the height
map are computed one kingdom at a time, and rivers never cross from one kingdom's land into
another's. Kingdom borders therefore become watersheds, and the height map puts a ridge on
them.

If you only need a finite map, you can drop the laziness: generate every cell inside your
rectangle plus a margin, in the order above. To match the unbounded version right up to
the edge, the ocean seeds and links need a margin of link range + 5 = 7 kingdoms
(section 5.2). The height map needs three kingdoms: it reads the rivers of every kingdom with
land on its raster, and the beds of those rivers read the kingdoms around them
(section 12.2). The other layers need one or two.

Throughout this document `seed` in a formula such as `hash4(seed, purpose, i, j)` is the
**foundation seed** (the number made from the seed text). The only exceptions are the three
Voronoi levels and the fields, which use the derived seeds given in their tables
(sections 4 and 9).

---

## 2. Basics

### 2.1 Units and coordinates

- World coordinates are metres, `x` to the east and `y` to the south (screen order). The
  world is unbounded in both directions, including negative coordinates.
- Grid squares are addressed by integer indices `(i, j)`; cell `(i, j)` of a grid with
  spacing `size` covers `[i·size, (i+1)·size) × [j·size, (j+1)·size)`.
- A cell key packs `(i, j)` into one number: `key = (i + 2²¹)·2²² + (j + 2²¹)`. Keys order
  cells by `i` first, then `j`; several steps break ties "by key".

### 2.2 Hashing and random numbers

All arithmetic is 32-bit integer arithmetic with wrap-around.

```
pcg3(a, b, c):                       # pcg3d (Jarzynski & Olano 2020), first lane
    x = a·1664525 + 1013904223
    y = b·1664525 + 1013904223
    z = c·1664525 + 1013904223
    x += y·z;  y += z·x;  z += x·y
    x ^= x >>> 16;  y ^= y >>> 16;  z ^= z >>> 16
    x += y·z;  y += z·x;  z += x·y
    return x as uint32

fmix32(h):                           # MurmurHash3 finalizer
    h ^= h >>> 16;  h *= 0x85ebca6b
    h ^= h >>> 13;  h *= 0xc2b2ae35
    h ^= h >>> 16
    return h as uint32

hash4(seed, purpose, x, y) = fmix32(pcg3(x, y, seed XOR (purpose·0x9e3779b9)))
toUnit(h) = h / 2³²                  # uniform in [0, 1)
```

- **Seed text → number**: a string of 1–9 digits is used as a number, anything else is
  hashed to a uint32 (xmur3). The default seed text is `cellgen`.
- **Per-cell values** use `toUnit(hash4(seed, purpose, i, j))`. No purpose number is used by
  two rules: Appendix A lists them all. Each purpose has its own
  constant so the streams are independent.
- **Sequences** (for example "pick 3 of this kingdom's county cells", or the river growth of one
  kingdom) use a small sequential generator, sfc32, seeded with `hash4(seed, purpose, i, j)`
  of the cell: the state `a, b, c, d` is filled from SplitMix32 and 12 outputs are
  discarded (exact code in Appendix A). Any good 32-bit PRNG seeded per cell will do.

Two helpers are used throughout:

```
between(lo, hi, u):                  # uniform integer in [lo, hi], u in [0, 1)
    a = min(lo, hi);  b = max(lo, hi)
    return a + min(b − a, floor(u·(b − a + 1)))

pick(items, k, rng):                 # k distinct items: partial Fisher–Yates on a copy
    a = copy(items);  n = min(k, len(a))
    for t in 0 .. n−1:
        r = t + floor(rng()·(len(a) − t))
        swap(a[t], a[r])
    return a[0 .. n−1]
```

You do not need the same hash to get the same *kind* of map, only a hash of comparable
quality. You do need it to reproduce a given seed bit for bit.

### 2.3 Noise

- **Simplex noise** `simplex2(seed, x, y)` in about [−1, 1]: standard 2D simplex noise
  whose gradient at grid point `(i, j)` is one of 12 unit vectors at 30° steps, chosen
  by `pcg3(i, j, seed) mod 12` (no permutation table, so it never repeats).
- **Perlin noise** `perlin2(seed, x, y)` in [−1, 1]: classic gradient noise on the integer
  grid with the same 12 gradients and hash, Perlin's quintic fade
  `t³(t(6t − 15) + 10)`, and the result multiplied by √2.
- **fBm** (fractal sum) over either basis, with `octaves`, `lacunarity` and `gain`:

  ```
  sum = 0; norm = 0; amp = 1; (px, py) = (x, y)
  for o in 0 .. octaves−1:
      sum  += amp · basis(seed + o·0x3c6ef372, px, py)
      norm += amp
      amp  *= gain
      (px, py) = ((0.8·px − 0.6·py)·lacunarity + 17.3,
                  (0.6·px + 0.8·py)·lacunarity − 9.1)      # rotate, scale, offset
  return sum / norm
  ```

  `fbm` uses simplex noise, `perlinFbm` uses Perlin noise. The rotation between octaves
  hides the grid.
- **Ridged noise** `ridged(seed, x, y)` in [−1, 1] (Musgrave's ridged multifractal over
  simplex noise): per octave `r = (1 − |noise|)²·weight`, `weight = min(1, 2r)` for the
  next octave, same octave stepping as fBm, result `2·sum/norm − 1`.

### 2.4 Monotone spline

Several curves (floodplain width over height, cooling over height) are monotone cubic
splines through a few control points (Fritsch & Carlson 1980): sort the points by x, take
the secant slopes `d[i]`, set the tangent at an inner point to the mean of its two secants
(0 where they change sign), end tangents to the end secants, and wherever
`(m[i]/d[i])² + (m[i+1]/d[i])² > 9` scale both tangents by `3/√(that sum)`. On a flat
segment (`d[i] = 0`) both of its tangents are 0. Points with an x already used are
dropped. Evaluate with cubic Hermite interpolation; the curve is constant beyond its end
points.

### 2.5 Priority queue

Dijkstra searches and the pit fill use a binary min-heap of `(key, cell index)` pairs. Ties
on the key are broken by the smaller cell index, so results do not depend on insertion
order.

---

## 3. One level of cells

Stage: Sited.

Each of the three levels of the hierarchy is an infinite Voronoi diagram defined without a
mesh. A level has five parameters: `seed`, `size` (grid spacing in metres), `jitter`
(0–1), `warp` (border warp amplitude in cell sizes) and `warpFreq` (warp noise cycles per
cell).

### 3.1 Sites

Every grid square `(i, j)` holds exactly one site:

```
siteX(i, j) = (i + 0.5 + (toUnit(hash4(seed, 0x3a01, i, j)) − 0.5)·jitter)·size
siteY(i, j) = (j + 0.5 + (toUnit(hash4(seed, 0x3a02, i, j)) − 0.5)·jitter)·size
```

With `jitter = 0` the sites form a square grid; with `jitter = 1` (the default on all
levels) a site may be anywhere inside its grid square. The cell of the diagram is named
after the grid square of its site.

### 3.2 Which cell contains a point

```
query(wx, wy):
    (x, y) = (wx, wy)
    if warp > 0:
        f = warpFreq / size;  a = warp·size
        x += a·fbm(seed XOR 0x2f6b1e3d, wx·f,        wy·f;        2 octaves, lacunarity 2, gain 0.5)
        y += a·fbm(seed XOR 0x5bd1e995, wx·f + 31.7, wy·f − 47.3; same)
    return the grid square whose site is nearest to (x, y)
```

The warp moves the **query point**, not the sites, so cell borders become wavy while the
sites stay put. (A site can therefore lie just outside its own warped cell. Everything
that asks "which parent does this cell belong to" uses the site position.)

The nearest site is found by searching the grid squares around the cell containing
`(x, y)` in square rings of radius 0, 1, 2, 3. A site in ring `r` is at least
`r − 1 + (1 − jitter)/2` grid units away, so the search stops as soon as that bound
exceeds the best distance found. Equal distances are resolved in favour of the smaller
`j`, then the smaller `i`.

### 3.3 Neighbours

Two cells are neighbours when their sites are **Gabriel neighbours**: no third site lies
strictly inside the circle whose diameter is the segment between the two sites. Candidates
are the 24 grid squares within ±2 of the cell; for each candidate, test the sites of all
grid squares overlapping the circle's bounding box.

The neighbour list of a cell is **sorted by site distance, nearest first** (ties by key).
The Gabriel graph is a subgraph of the Delaunay triangulation, it is symmetric, and it
always contains a cell's nearest neighbour. Many later steps say "the nearest neighbour
that …": they walk this sorted list and take the first cell that qualifies. Neighbours
are computed on the unwarped sites.

---

## 4. The three-level hierarchy

Stage: Sited.

| Level | Default size | Jitter | Warp | Warp freq. | Level seed | Role |
|---|---|---|---|---|---|---|
| Kingdoms | 128 km | 1 | 0 (never warped) | – | `seed XOR 0x1b873593` | unit of work; rivers stay inside; decides ocean seeds and county mergers |
| Counties | 32 km | 1 | 0 | 0.6 | `seed XOR 0x7f4a7c15` | the land/ocean unit; carries the elevation type and the bedrock |
| Hamlets | 8 km | 1 | 0.26 | 0.33 | `seed XOR 0x6c8e9cf5` | detail: coastline shape, biomes, resources, Prospects |

The sizes are kept nested: the county size is clamped to `[kingdomSize/16, kingdomSize/1.5]`
and the hamlet size to `[countySize/16, countySize/1.5]`.

Every Voronoi cell of the county level is a **county cell** and every cell of the hamlet level
is a **hamlet cell**. Counties and hamlets are built from them by the mergers of section 6.

**Ownership goes by site.**

- A county cell is owned by the kingdom that contains its site
  (`kingdomLevel.query(county cell site)`).
- A hamlet cell is owned by the county cell that contains its site
  (`countyLevel.query(hamlet cell site)`, including the county level's warp if it has one).

To list the county cells a kingdom `(i, j)` owns, scan the county grid squares that cover the
kingdom's grid square plus one kingdom grid square on every side, and keep those whose
owning kingdom is this one, **in grid order** (row by row: `j` outer, `i` inner). With
kingdom size `R` and county size `B` the scanned county grid coordinates are, inclusive on both
ends,

```
zi from floor((i − 1)·R / B) to floor((i + 2)·R / B)        # same for zj with j
```

The hamlet cells of a county cell `(zi, zj)` are listed the same way, with hamlet size `S` and
a margin of `m = ⌈warp of the county level⌉ + 1` county grid squares (1 at the defaults):

```
pi from floor((zi − m)·B / S) to floor((zi + 1 + m)·B / S)  # same for pj with zj
```

The grid order and the exact window matter because random picks are made from these
lists.

**Nesting.** With "nest levels" on (the default) a point is classified through its hamlet
only: point → hamlet → the county of that hamlet → the kingdom of that county. County borders,
kingdom borders and coastlines therefore all run along hamlet borders, and the 8 km warped
hamlet cells give the coast its shape. (With nesting off, each level is looked up at the
point itself and borders of different levels cross each other; the rest of this document
assumes nesting.)

---

## 5. Oceans

Stage: ocean seeds are Sited; linking and expansion make the kingdom Outlined.

Oceans are decided on **county cells** (before the mergers), in three steps.

### 5.1 Ocean seeds

Each kingdom `(i, j)` chooses some of the county cells it owns as ocean seeds:

```
rng    = sfc32(hash4(seed, 0x5e01, i, j))
nSeeds = between(oceanSeedsMin, oceanSeedsMax, rng())   # defaults 0 and 2
seeds  = pick(ownedCountyCells, nSeeds, rng)
```

### 5.2 Links

Each ocean seed `s` (grid coordinate `(si, sj)`) decides how many links it makes:

```
if   toUnit(hash4(seed, 0x5e05, si, sj)) < doubleLinkChance:  n = 2     # default 5 %
elif toUnit(hash4(seed, 0x5e03, si, sj)) < linkChance:        n = 1     # default 40 %
else:                                                          n = 0
```

It links to its `n` nearest **other ocean seeds**, searching the seeds of all kingdoms
within the link range (2 grid squares) of its own kingdom (a 5 × 5 block), ordered by
squared site distance, ties by key.

A link turns every county cell on the straight segment between the two seed sites into
ocean: divide the segment into `n = max(1, ⌈length / (0.12 × county size)⌉)` equal parts and
query the county level at the interior points `t = k/n`, `k = 1 … n − 1`. Each county cell hit,
and the two end seeds themselves, are flagged **LINKED**. The county cells in between are
called *chain* cells. Because chains from several seeds can overlap, several seeds can end
up in one sea.

Each county cell thus carries two flags, `SEED` and `LINKED`, OR-ed together from every
kingdom that touches it. A lone seed that links to nothing and is not on anyone's chain
stays a sea of a single county cell.

A county cell can be flagged by links that start several kingdoms away. When evaluating
lazily, process the seeds and links of every kingdom within link range + 5 grid squares of
a county cell's kingdom before reading its flags.

### 5.3 Expansion

Expansion runs for a number of expansion passes (1). In each pass some ocean county cells
convert a few of their land neighbours.

- **Pass 1** expands from every county cell flagged LINKED (with the option "expand from
  all": from every county cell with any flag, lone seeds too).
- **Pass p > 1** expands from the county cells that became ocean in pass p − 1.

Each expanding cell `g` at grid coordinate `(gi, gj)` draws how many neighbours it
converts:

```
u = toUnit(hash4(seed, 0x5e10 + p, gi, gj))
n = 0, 1, 2 or 3 with relative weights expansionWeights[0..3]   # defaults 23, 33, 33, 10
    # normalise the weights (negative → 0), cdf[k] = w[0] + … + w[k];
    # n = the first k with u < cdf[k], at most 3
```

and converts its `n` **nearest neighbours that were still land after pass p − 1**. All
expanding cells of a pass act on the state after the previous pass, so the order does not
matter; a county cell is ocean after pass `p` if it was ocean before or any neighbouring
expanding cell picked it.

With the defaults about 18 % of the map ends up as sea (measured over three seeds):
scattered seas of a single county cell, and larger seas where chains and their expansion run
together. More ocean seeds, a higher link chance and more passes give more water.

---

## 6. County and hamlet mergers

Stage: county mergers make the kingdom Outlined; hamlet mergers are the first step of Detailed.

The mergers make cell sizes irregular: some county cells and hamlet cells merge into a
neighbour and form a double (or larger) county or hamlet.

### 6.1 County mergers

Each kingdom `(i, j)` chooses county cells to merge away:

```
rng      = sfc32(hash4(seed, 0x5e02, i, j))
nMergers = between(mergersMin, mergersMax, rng())        # defaults 2 and 4
chosen   = pick(ownedCountyCells, nMergers, rng)
```

A chosen county cell merges into its **nearest neighbour on the same side of the coast**
(ocean with ocean, land with land; with the option "merge across coast", simply its
nearest neighbour). The neighbour may be owned by another kingdom. If none qualifies, the
county cell does not merge.

### 6.2 Root cells

A county cell that merges points at its target, which may itself have merged into a third
county cell. Follow the targets until a county cell that has not merged: that is the **root
cell**, and all county cells with the same root cell form one **county**. If the chain loops
(A → B → A), the root cell is the one with the smallest key in the loop. (Give up after
64 steps.)

A county takes everything from its root cell: ocean or land, its kingdom (the kingdom that
owns the root cell), its elevation type and its bedrock. So a county cell that merges into a
county of the neighbouring kingdom moves to that kingdom: kingdom borders follow the counties.

From here on a **county** is such a set of county cells, addressed by the grid coordinate of
its root cell, and a **county cell** is one Voronoi cell. A county cell that has not merged is
a county of one cell. **Hamlet** and **hamlet cell** are used the same way.

### 6.3 Hamlet mergers

Each county cell `(i, j)` chooses hamlet cells to merge away:

```
rng      = sfc32(hash4(seed, 0x5e04, i, j))
nMergers = between(hamletMergersMin, hamletMergersMax, rng())   # defaults 2 and 4
chosen   = pick(ownedHamletCells, nMergers, rng)
```

A chosen hamlet cell merges into its **nearest neighbour hamlet cell in the same county** (the
root cell of the neighbour's owning county cell equals the root cell of its own). Root cells
are resolved as for counties.

---

## 7. Classifying a point

With the pieces above, any world point is classified like this:

```
cellAt(x, y):
    p    = hamletLevel.query(x, y)             # hamlet cell (warped borders)
    pr   = root(p)                            # hamlet
    z    = county cell owning pr (by pr's site)
    zr   = root(z)                            # county
    return {
        hamletCell: p,  hamlet: pr,
        countyCell: z,  county: zr,
        kingdom: kingdom owning zr (by zr's site),
        ocean:  zr is ocean after the last expansion pass
    }
```

Memoise the result per hamlet cell: every point of a hamlet cell gives the same answer. This
function is the whole "map" as far as the later layers are concerned.

Two derived notions are used later:

- **The county cells drawn in kingdom R**: the county cells whose root cell belongs to R. They
  are found among the county cells owned by R and by its 8 grid neighbours, and sorted by
  key. This differs from "the county cells R owns" because of mergers across kingdom borders.
- **Coastal hamlet cell** (as the rivers use it): a hamlet cell with at least one neighbour
  hamlet cell (Gabriel neighbours) on the other side of the coast. The biomes and resources
  use the same idea on hamlets: a land hamlet is coastal when any of its member hamlet cells
  has an ocean hamlet cell as neighbour.

---

## 8. Elevation types

Stage: Sited for the type of each county cell; a county has the type of its root cell.

Every land county is one of four types, chosen by weight from a hash of the grid coordinate
`(i, j)` of its root cell:

```
h = hash4(seed, 0x0c01, i, j) mod 13
```

| Type | Weight | Share of land | Map color (RGB) |
|---|---|---|---|
| Ocean | – | – | 38, 84, 132 |
| Flat Land | 5 | 38 % | 143, 174, 93 |
| Lowland | 6 | 46 % | 92, 134, 74 |
| Hills | 1 | 8 % | 154, 138, 98 |
| Mountains | 1 | 8 % | 124, 116, 112 |

Walk the table from the top, subtracting each weight from `h`, and take the first type
where `h` goes negative. The hash includes the foundation seed, like every other step, so
every world has its own pattern of elevation types.

The text below writes "flat county" for a county of the type Flat Land.

The type is a label at this point. It becomes height in section 12, where each type has
its own hillslope steepness, river gradient and surface roughness, and it feeds the
biomes, resources and travel costs.

---

## 9. Fields

Stage: none, the fields can be sampled at any time.

Four scalar fields are defined over the plane. Each is an
independent Perlin fBm stretched to a `[min, max]` range. They do not depend on the map.
The two climate fields are warped: the fBm is read at a position that a second noise has
moved, which draws its round features out into winding belts. They also have a
distribution (9.1), which says what share of the map lies below a value. The supernatural
field has a distribution too.

| Field | Seed | Feature size | Octaves | Lacunarity | Gain | Min | Max | Scale | Warp | Warp feature size |
|---|---|---|---|---|---|---|---|---|---|---|
| Initial Temperature (°C, at sea level) | `seed XOR 0x7e3a11c5` | 110 km | 2 | 2 | 0.5 | −16 | 30 | linear | 300 km | 800 km |
| Precipitation (mm/yr) | `seed XOR 0x2b9d40f3` | 80 km | 2 | 2.2 | 0.55 | 100 | 12000 | logarithmic | 200 km | 500 km |
| Prosperity (index) | `seed XOR 0x5c1f86a9` | 200 km | 3 | 2 | 0.5 | 1 | 100 | linear | 0 | – |
| Supernatural (index) | `seed XOR 0x3ad5e217` | 10 km | 3 | 2 | 0.5 | 0 | 100 | linear | 0 | – |

```
fieldValue(x, y):
    if warp > 0 and warpFeatureSize > 0:
        u = x / warpFeatureSize;  v = y / warpFeatureSize        # both from the unmoved position
        x = x + warp · perlinFbm(fieldSeed XOR 0x2f6b1e3d, u, v, 2, 2, 0.5)
        y = y + warp · perlinFbm(fieldSeed XOR 0x5bd1e995, u + 31.7, v − 47.3, 2, 2, 0.5)
    n = perlinFbm(fieldSeed, x / featureSize, y / featureSize)
    n = n · (Σ aₒ / √(Σ aₒ²))        # aₒ = 1, gain, gain², … : spread independent of the octave count
    if the field has a distribution:
        return distributed(n)        # section 9.1
    n = clamp(n / 0.8, −1, 1)        # 0.8 ≈ the 99.7th percentile of |n|
    t = (n + 1) / 2
    linear:       return min + t·(max − min)
    logarithmic:  return exp(ln(min) + t·(ln(max) − ln(min)))   # min and max at least 1; result clamped to [min, max]
```

The warp is domain warping, the same idea as the border warp of the cell levels (3.2).
`warp` is about the furthest a position is moved; a typical move is a third of it. The
belts appear when the warp is a few feature sizes of the field, and they get longer and
straighter as the warp feature size grows. Where the warp squeezes the plane the field
changes faster than its feature size says, so belts can be narrower than a county. The two
climate fields have their own warp noises, so their belts do not line up. A warp of 0
gives the plain fBm.

Uses: initial temperature and precipitation feed the biomes; precipitation also thins the rivers
of dry flat counties (next section); prosperity feeds the resources (whether a resource is
there and how much of it, 14.1), the Prospect scores, the sites of some wonders (20.2), the
potential population, the beliefs and the wealth of the households
([society-generation.md](society-generation.md) sections 3, 11 and 6); the supernatural
field feeds the arcane materials of the resources (14.1).

### 9.1 Distribution

Without a distribution the values of a field follow the bell shape of the noise: half
the map lies in the middle quarter of the range, and only the strongest highs and lows
reach `min` and `max`. Prosperity was like that until 2026-12-17.

A **distribution** is a list of points `(share, value)`. Each point says what share of the
map lies below a value. `min` is the point at share 0 and `max` the point at share 1.

```
distributed(n):
    u = normalShare(n / 0.305)       # the share of the map with a lower noise value
    d = spline(u)                    # monotone spline (2.4) through (0, min), the points, (1, max)
    return clamp(d, min, max)        # logarithmic: the spline runs through ln(value); return exp(d), clamped

normalShare(z):                      # the normal distribution below z (Abramowitz & Stegun 7.1.26)
    x = |z| / √2;  k = 1 / (1 + 0.3275911·x)
    poly = ((((1.061405429·k − 1.453152027)·k + 1.421413741)·k − 0.284496736)·k + 0.254829592)·k
    tail = 0.5 · poly · exp(−x²)     # the deterministic exp of Appendix A
    return z < 0 ? tail : 1 − tail
```

The noise after the spread is close to a normal distribution with standard deviation
0.305, so `u` is the rank of the place among all places. The distribution only changes
the value given to a rank: a place that is warmer than another stays warmer, so the belts
keep their shape. A point whose share is not between 0 and 1 is ignored, and the values
must rise with the shares.

The two climate fields have a distribution because the bell shape starves the biomes at
the ends of the classification (13.2): with it the tropical belt held a ninth of the land
and the polar belt a hundredth. The points lie on the bounds of the classification, so a
share can be read as the share of a class.

| Initial Temperature | below −10 °C | below −3 °C | below 3 °C | below 18 °C |
|---|---|---|---|---|
| Share of the map | 5.5 % | 9 % | 21 % | 59 % |

| Precipitation | below 150 mm | below 350 mm | below 700 mm | below 1400 mm | below 2800 mm |
|---|---|---|---|---|---|
| Share of the map | 5 % | 12 % | 43 % | 66 % | 88 % |

The temperature points are the bounds of the thermal belts, so the shares are the belts
at sea level: 5.5 % polar, 3.5 % subpolar, 12 % boreal, 38 % temperate and 41 % tropical.
Height cooling (13.1) then moves land to the colder belts. The precipitation points are
close to the bounds of the moisture classes in the temperate and tropical belts.

The shares hold over a large area, some thousand kilometres across. One view of a few
kingdoms can differ by several points, because a climate belt is as large as a kingdom.

The supernatural field has a distribution to keep the supernatural rare. The bell shape
put 6 % of the map above 80 and gave a mean of 50. The points lie on the bounds of the
bands the field is drawn in (17), so the shares are the shares of the bands: 40 %, 30 %,
20 %, 9 % and 1 % from the lowest band to the highest, with a mean of 30. Measured, the
highest band holds 0.75 %: the tail of the noise is a little thinner than a normal one.

| Supernatural | below 20 | below 40 | below 60 | below 80 |
|---|---|---|---|---|
| Share of the map | 40 % | 70 % | 90 % | 99 % |

Its features are 10 km across, so the shares hold within a single kingdom.

The prosperity field has a flat distribution since 2026-12-17, so that rich and poor land
are as common as middling land: with the bell shape a tenth of the land hamlets lay below a
rescaled prosperity of 0.25 and a tenth above 0.75, and now 28 % and 25 % do. The points lie
on the bounds of the bands the field is drawn in (17), a fifth of the map in each. Measured
on the land hamlets of 196 kingdoms the bands hold 22.5 %, 19.2 %, 18.3 %, 19.4 % and
20.5 %.

| Prosperity | below 20 | below 40 | below 60 | below 80 |
|---|---|---|---|---|
| Share of the map | 20 % | 40 % | 60 % | 80 % |

Its features are 200 km across, wider than a kingdom, so the shares hold over many kingdoms
and not within one: a kingdom is rich or poor land as a whole.

---

## 10. Rivers

Stage: Detailed.

Rivers are grown per kingdom with the **space colonization
algorithm** (Runions et al. 2005, the open venation variant): attraction points are
scattered over the land, tree nodes start at the sea, and the trees grow step by step
towards the attraction points until all are reached. The result is a set of trees rooted
in the sea whose branches are the rivers. Flow direction is from the leaves to the root.

| Parameter | Default | Meaning |
|---|---|---|
| Attractors per hamlet | 10 | attraction points in every eligible hamlet |
| Step `D` | 1 km | length of one growth step (one river segment) |
| Influence `dᵢ` | 47.8 km | an attractor pulls its nearest node only within this radius |
| Kill `dₖ` | 5 km | an attractor is reached once a node is this close |
| Random motion | 0.4 | weight of a random unit vector added to each step |
| Wander | 0.23 | how much of a step's random vector is inherited from the parent |
| Perception cone | 120° | a node is only pulled by attractors within ±60° of its heading |
| Main-stem dominance | 0.24 | weak side branches are suppressed |
| Pull power | normal | every pull has equal weight |
| Inertia | 0 | weight of the current heading |
| Skip coast hamlets | on | no attractors in coastal hamlets |
| Flat sparse cutoff | 1470 mm/yr | dry flat counties get few attractors |

`dₖ` is raised to at least `1.05·D` and `dᵢ` to at least `1.5·D`.

### 10.1 Attractors

For kingdom `(ri, rj)`, with `rng = sfc32(hash4(seed, 0x7e01, ri, rj))`:

```
for each county cell drawn in the kingdom (sorted by key), if it is land:
    sparse = its county is a river-poor flat county (see below)
    for each hamlet cell the county cell owns (grid order):
        skip if the hamlet cell is ocean or not in this kingdom
        skip if it is a coastal hamlet cell                # "skip coast hamlets"
        count = sparse ? (hash4(seed, 0x7e04, hamlet cell i, hamlet cell j) AND 1) : attractorsPerHamlet
        repeat count times:
            try up to 24 times:
                q = hamlet cell site + (rng() − 0.5, rng() − 0.5) · 1.6 · hamletSize
                accept q if hamletLevel.query(q) is this hamlet cell
            if none accepted: use the hamlet cell site itself, provided the site is land of
                              this kingdom; otherwise drop this attractor
```

**River-poor flat counties.** A flat county whose site (the site of its root cell) gets less
precipitation than the cutoff (1470 mm/yr; about two thirds of the flat counties with the
default fields) is river-poor: each of its hamlet cells gets 0 or 1 attractor (a coin flip
from the hamlet cell's hash) instead of 10. These become the dry plains with few rivers;
the same flag later makes them drier for the biomes and bars lakes.

Leaving the coastal hamlet cells empty keeps river mouths apart and gives the rivers a
clear run from the coast into the interior.

### 10.2 River roots

A river root is the node a river tree starts from. It has nothing to do with the root
cell of a merger. Every ocean **county cell** that touches the kingdom's land gets one river
root (a sea of several county cells gets one per county cell that qualifies):

- every ocean county cell that is a neighbour of a land county cell drawn in the kingdom, and
- every ocean county cell drawn in the kingdom that has a land neighbour.

The root sits at the ocean county cell's **site**, out in the water, so each river first
grows across the sea to the coast (that stretch is hidden when drawing). If the site
happens to fall on land (coasts follow hamlet cells), use the site of the nearest hamlet
cell of the county cell whose site is ocean; if there is none, the county cell gets no root.
Roots are created in order of ocean county cell key. A kingdom without attractors gets no
roots and no rivers.

A **landlocked** kingdom (no ocean county cell touches its land) searches outwards
breadth-first over county cell neighbours, up to 4 steps, and takes the first ocean county
cells it finds. Such a kingdom is exempt from the border rule below, since its rivers must
cross a neighbour.

### 10.3 Growth

State per node: position, parent, unit heading (parent → node; none for roots), the wander
vector of the step that created it, its first child, a count of children, a "dead" flag,
and the number of attractors it reached. State per attractor: alive or reached, and its
current nearest node with the squared distance.

**Adding a node** updates the attractors near it (use a grid with cell size `dᵢ` and scan
the 3 × 3 cells around the node): an attractor within `dₖ` is **reached** (removed, and
counted for this node); otherwise, if the new node is nearer than the attractor's current
nearest node **and the node can see it**, it becomes the attractor's nearest node. "Can
see" is the perception cone: the attractor must lie within ±cone/2 of the node's heading
(roots see all round).

Each iteration, with `rng = sfc32(hash4(seed, 0x7e02, ri, rj))` for the whole kingdom:

1. **Pulls.** Every alive attractor whose nearest node is within `dᵢ` adds its unit vector
   (node → attractor) to that node's pull, and the node counts it. (Pull power: the
   vector's weight is 1, `(d/dᵢ)²` or `√(d/dᵢ)`.) Each pulled node also remembers its
   closest pulling attractor.
2. **No pulls at all → bridge.** See 10.4.
3. **Each pulled node, in index order**, grows one child:
   1. *Main-stem dominance* (if on and the node has already grown a child in a normal
      growth step; children made by a bridge do not count here or in step 8): see 10.5. A
      suppressed node does not grow.
   2. Direction `v` = the summed pull, normalised. (If the pulls cancel out, aim at the
      closest pulling attractor.)
   3. *Inertia*: `v = normalise(v + inertia · heading)`.
   4. *Random motion*: draw a random unit vector `r` (uniform direction). With wander,
      `r = normalise(wander · parentWander + (1 − wander) · r)` where `parentWander` is the
      random vector stored on this node. Then `v = normalise(v + jitter · r)`. The child
      stores `r` as its own wander vector, so bends persist over several steps instead of
      wiggling.
   5. Target = node + `D · v`.
   6. *Stall guard*: if the target is within `0.05·D` of the node's previous child, step
      straight towards the closest pulling attractor instead.
   7. *Border rule* (10.6). The step may be redirected or the node stopped.
   8. A node that has grown 8 children and wants another is stopped ("dead").
   9. Add the child node (which reaches attractors and updates nearest nodes as above).

Repeat until no attractor is alive, or 6000 iterations, or 120 000 nodes.

### 10.4 Bridges

When no attractor is within `dᵢ` of any node, growth would stop with attractors left over.
Instead: for every alive attractor find its closest live node (any node that is not
stopped and not banned for that attractor; the perception cone is ignored; ties go to the
lower index), sort these pairs by distance (ties by attractor index), and take the first
pair whose straight connection stays inside the kingdom. Connect it with a straight run of
nodes one step apart, `max(1, ⌈(d − dᵢ/2)/D⌉)` steps long, stopping early if the attractor
is reached. Bridge nodes carry no wander vector. Normal growth then resumes. Pairs whose
straight line leaves the kingdom are banned (10.6); an attractor with 12 banned nodes is
given up. A bridge attempt that finds no usable pair is retried only if it produced new
bans, and growth ends at the sixth such failed attempt.

### 10.5 Main-stem dominance

Without it, every node near a cluster of attractors sprouts short side twigs. With it, a
node that already has a child may only sprout a side branch if it is pulled strongly
enough compared with the stem it sits on:

- For each node, let `subtreePulls` be the number of attractors pulling this iteration on
  the node itself or on any of its descendants (towards the leaves, away from the root)
  up to 47 generations away. Compute it by walking from every pulled node through itself
  and its next 47 ancestors, adding the node's pull count to each.
- A pulled node `k` with a first child `c` grows only if
  `pulls(k) ≥ apical · subtreePulls(c)`.
- Otherwise `k` does not grow, and those of its pulling attractors that lie within
  `dₖ + 2D` of it are reached on the spot (they count as flow into `k` without a visible
  channel). The farther ones stay and turn to other nodes later.

### 10.6 Staying inside the kingdom

A river node may lie over any ocean or on land of its own kingdom, never on another
kingdom's land (landlocked kingdoms are exempt).

- A step is allowed if its end point and its midpoint are inside.
- If a step is not allowed: every alive attractor whose nearest node is this node and
  that the node cannot reach in a straight line inside the kingdom (sampled every `D/2`)
  is **banned** from that node and re-assigned (below). If any attractor was banned the
  node simply tries again next iteration with the remaining pulls. If none was, step
  straight towards the closest pulling attractor; if even that leaves the kingdom, the node
  is stopped and its attractors are re-assigned.
- **Re-assigning an attractor**: among the nodes in the 3 × 3 grid cells around it that
  are not stopped, not banned for it and can see it (cone), take them nearest first (ties
  by index). The first one within `dᵢ` with a clear straight line becomes its nearest
  node; each one within `dᵢ` that fails the straight-line test is banned on the way. If
  none is left the attractor has no nearest node until a new node comes close.

Attractors in pockets of land that other kingdoms wall off from the sea stay unreached.

### 10.7 Flow

When growth has finished:

- `flow(node)` = the attractors reached at the node plus the flow of all its children
  (sum from the last node to the first; children always have larger indices than their
  parents). The flow at a river mouth is the number of attractors its whole tree reached.
  Flow stands in for drainage area and discharge everywhere below.
- `wet(node)` = the node lies over ocean (the hidden stretch between root and coast).
- `tree(node)` = the root of the node's tree; one tree is one river system.

At the defaults a kingdom has around 1 100–1 400 attractors (a few hundred in a mostly dry
or mostly sea kingdom, up to about 3 000) and about as many river nodes. Every attractor
was reached in the 75 kingdoms measured.

---

## 11. Lakes

Stage: Detailed.

Lakes are placed per kingdom after the rivers and always sit on
a river, so every lake has a river running in and out.

| Parameter | Default |
|---|---|
| Frequency | 0.06 |
| Minimum size (diameter of a circle of equal area) | 1.5 km |
| Maximum size | 5 km |

**Where a lake may be.** A hamlet may not hold a lake if it is ocean, lies in a *mountains*
county, is a desert at sea level (its biome computed without height cooling is hot or cold
desert, section 13), or lies in a river-poor flat county. A point is *lake-eligible* for
kingdom R when it is land of R in a hamlet that may hold a lake.

**Candidates.** Collect the river nodes of the kingdom that are on land, are not roots,
carry a flow of at least 4, and lie at a lake-eligible point; group them by hamlet cell, in
node index order.

**Placement.** With `rng = sfc32(hash4(seed, 0x1a01, ri, rj))`, visit the kingdom's land
hamlet cells county cell by county cell (county cells drawn in the kingdom by key, skipping ocean
and mountains counties; the hamlet cells each owns in grid order, skipping ocean hamlet cells
and hamlet cells of another kingdom) and draw three numbers for *every* such hamlet cell,
coastal and river-poor ones included, so the stream does not depend on which hamlet cells
have rivers:

```
roll = rng();  u = rng();  pickU = rng()
if the hamlet cell has no candidate nodes: continue
if roll ≥ frequency: continue
centre  = the candidate node at index floor(pickU · count)
nominal = minSize + (maxSize − minSize)·u²          # skewed towards small lakes
R       = nominal / 2
drop if the centre is closer than 1.15·(R + R') to the centre of an earlier lake (nominal radius R')
shape the lake (below); drop it if the shaping fails
```

**Shape.** The outline is a star-shaped polygon of 64 rays from the centre, at equal
angles (ray `k` points at angle `2πk/64`). It uses a second generator
`srng = sfc32(s)` with `s = hash4(seed, 0x1a02, pi·4099 + id, pj)`, where `(pi, pj)` is the
grid coordinate of the hamlet and `id` is the number of lakes already accepted in
the kingdom. The draws are, in order: the axis (rejection sampling, Appendix A), `u₁`, `u₂`,
`nx`, `ny`, and the ring `u`. The noise seed is `s XOR 0x5bd1e995`.

1. Pick a random axis direction and an elongation `e = 1 + 1.2·u₁·u₂` (1 to 2.2, usually
   mild). The ellipse has semi-axes `√e` (along the axis) and `1/√e` (area unchanged).
2. Pick a random noise offset `nx = 1000·srng()`, `ny = 1000·srng()` and a ring radius
   `0.75·(0.6 + 0.8·u)`.
3. For each ray with unit direction `d`:
   `wanted = R · max(0.25, ellipse radius along d · (1 + 0.3 · fbm(nx + d.x·ring, ny + d.y·ring)))`
   with a 2-octave simplex fBm (lacunarity 2, gain 0.35). Reading the noise on a small
   circle gives one to three broad lobes and a closed outline.
4. **Clip.** Walk each ray outwards in steps of `max(60 m, R/12)` and stop one step before
   the first point that is not lake-eligible.
5. **Edges.** For each pair of neighbouring rays (`k` and `k + 1`, for `k = 0 … 63` with
   wrap-around), walk the edge between their end points at the same step length (interior
   points only); while it crosses ineligible ground, multiply both rays by 0.85 (up to 12
   times, then set both to 0).
6. **Taper.** Twice: a forward pass `r[k] = min(r[k], r[k−1] + 0.09R)` and a backward
   pass `r[k] = min(r[k], r[k+1] + 0.09R)`, updating in place, so that neighbouring rays
   differ by at most `0.09·R`.
7. **Round.** Three passes of `r[k] = min(r[k], (r[k−1] + 2r[k] + r[k+1])/4)`, each pass
   computed from the previous pass's values. Steps 5–7 only ever shorten rays, so the lake
   stays on eligible ground.
8. Area = `½·sin(2π/64)·Σ r[k]·r[k+1]`; size = `2√(area/π)`. Drop the lake if size <
   minimum or its shortest ray is under `0.2·R`. If size > maximum, scale all rays by
   `max/size`.

Lakes do not change the height map; they are drawn over it and they count as fresh water
for the later layers.

---

## 12. Height map

Stage: Elevated.

The height map is **fitted to the map and its rivers**. It is
built so that every river runs downhill to the sea, land rises away from rivers and
coasts, and kingdom borders and the boundaries between river systems become ridges. It is
a raster (1 km cells by default) computed per kingdom.

| Parameter | Default | Meaning |
|---|---|---|
| Resolution | 1000 m | raster cell size |
| Channel slope `S₀` | 0.01 | river gradient at a flow of 1 |
| Concavity `θ` | 7⁄16 | rivers flatten downstream as `flow^−θ` |
| Hillslope multiplier | 1 | scales every type's hillslope |
| Level flat counties | 1 | how strongly low-gradient counties are levelled |
| Mountain belts | 0.5 | strength of the kingdom-scale relief field |
| Kingdom ridge | 80 m | ridge height along kingdom borders |
| Basin divides | 30 m | ridge height between two river systems |
| Detail noise | 1 | multiplier on the surface noise |
| Channel depth | 3 m | how deep rivers are cut below their bed profile |
| Sea depth | 300 m | depth 40 km or more from the coast |

Per elevation type:

| Type | Hillslope (m/m) | River gradient factor | Noise amplitude (m) | Ridged share |
|---|---|---|---|---|
| Flat Land | 0.006 | 0.7 | 8 | 0 |
| Lowland | 0.06 | 1 | 25 | 0.15 |
| Hills | 0.15 | 1.8 | 80 | 1 |
| Mountains | 0.277 | 3 | 180 | 1 |

Floodplain half-width as a function of the river bed height (a monotone spline through
four points): 400 m at 0 m, 200 m at 100 m, 90 m at 400 m, 30 m at 1000 m. With "scale
with river size" on (the default) this is the half-width at a flow of 100, and other flows
get `× √(flow/100)`. The half-width is never less than `0.75 ×` the raster cell size.

### 12.1 The raster

The raster of a kingdom is aligned to the world: cell `(i, j)` has its centre at
`((i + 0.5)·res, (j + 0.5)·res)`. It covers the bounding box of the sites of all county cells
drawn in or owned by the kingdom, plus `1.6 × county size × (1 + county warp)` and a **halo of
24 km**. The halo
exists because neighbouring kingdoms' rivers and coasts shape the land near the border;
with it, the rasters of two neighbouring kingdoms agree where they overlap.

Classify every cell with `cellAt` at its centre: ocean or land, kingdom, county and
its type, hamlet.

(One raster can be computed for a *tile* of 2 × 2 kingdoms with a shared halo; that is
an optimisation and gives identical heights.)

**Per-type parameters are blended across county borders** so there are no cliffs between a
flat county and a mountain county: box-blur the hillslope, the noise amplitude and the ridged
share over land cells only, with a radius of 4 km. Then multiply the blurred hillslope by
the hillslope multiplier and the relief field, and the noise amplitude by the noise
multiplier and the relief field.

**Relief field** ("mountain belts"): a slow noise that makes groups of neighbouring counties
rugged or gentle together:

```
relief(x, y) = max(0.25, 1 + reliefStrength · 1.6 · fbm(seedR, x / 220 km, y / 220 km;
                                                     3 octaves, lacunarity 2, gain 0.5))
seedR = hash4(seed, 0x7e11, 0, 0)
```

### 12.2 Step 0: river bed profiles

Each river node gets a bed height. Roots and nodes over the sea are at 0. Going upstream,
each node rises above its parent by

```
rise(k) = Δx · min(channelSlope, hillslope)
channelSlope = S₀ · gradientFactor(elevation type at k) · relief(k) · flow(k)^−θ
hillslope    = the blended hillslope at k, read from the coarse grid described below
Δx           = distance from k to its parent
```

This is the steady-state stream-power profile: small headwater streams are steep, large
rivers are nearly flat, so profiles are concave. The `min` keeps a river from climbing
faster than its valley sides. Processing nodes in index order works because a parent
always has a smaller index than its children:

```
z(k) = max(z(parent), min(z(parent) + rise(k), cap(k)))        # cap(k) = ∞ at first
```

Two corrections add caps and are iterated until nothing changes.

**Levelling of low-gradient counties.** A county whose gradient factor `c` is below 1 (flat
counties: 0.7) should read as a plain at roughly one level, but rivers enter it at several
points, each at whatever height it reached outside. An *entry* is a node whose county
differs from its parent's county. For each county find the lowest `z(parent)` over its
entries. Every entry of a county with `c < 1` is then capped at

```
keep = 1 − level · (1 − clamp(c, 0, 1))
cap(k) = lowest + keep · (z(parent) − lowest) + rise(k)     # only if this lowers cap(k) by more than 1 m
```

A river cannot run uphill, so a cap also limits everything downstream of it. Push caps
down the tree (from the last node to the first):

```
cap(parent) = min(cap(parent), max(0, cap(k) − min(rise(k), 0.0005 · Δx)))
```

Below a cap the river only has to keep descending at its natural rise or at a gorge slope
of 0.0005, whichever is gentler. The effect is that a river leaving a high plain cuts a
gorge through the steeper land downstream. Recompute `z` and repeat (lowering one entry
can change another county's lowest entry): at most 32 times, stopping when no cap was
lowered or the largest change of `z` is under 10⁻⁶ m.

**No river above its land.** Step 1 below builds the land surface as the lowest surface
that rises from every river and from the coast at the hillslope. A river bed that stands
higher than that surface (a headwater that wandered close to a much lower river or to the
coast) would be perched above its surroundings. To prevent it, build the same surface on
a coarse 2 km grid around the kingdom's rivers:

- **grid**: world-aligned 2 km cells covering the bounding box of the kingdom's river nodes
  plus 4 cells on every side, each classified at its centre (sea or land). The slope of a
  land cell is the type hillslope averaged over the land cells within ±2 cells (±4 km),
  × the hillslope multiplier × the relief at the cell centre. A node's slope is the slope
  of its cell; this is also the `hillslope` in `rise(k)` above;
- **seeds**: sea cells next to land at height 0, and every river segment: for the 3 × 3
  cells around the segment's node, `bed at the projection of the cell centre +
  max(node slope, cell slope) · max(0, distance − floodplain half-width)`. The segments are
  the kingdom's own at their current beds, and those of neighbouring kingdoms that have
  nodes within 10 km of the kingdom's river bounding box. The neighbours' beds are computed
  with rise and levelling only (no caps of this kind), using the unblurred type hillslope
  × multiplier × relief at the node, so the calculation does not chain from kingdom to
  kingdom;
- **spread** with Dijkstra over land, 8 neighbours, step cost
  `2 km · mean slope of the two cells · (1 or √2)`.

Then cap every node at `min over its 3 × 3 cells of (surface + max(node slope, cell
slope) · distance to the cell centre) + 5 m`, if the node stands above that and the cap
drops by more than 1 m. Push the caps downstream, recompute `z`, redo the levelling and
repeat (at most 6 rounds, until no cap changes).

### 12.3 Step 1: the envelope

The envelope is the land surface before ridges and noise: the cheapest "climb" from any
river bed or the coast, where climbing costs the local hillslope.

1. **River segments.** Every segment parent → node with the node on land becomes a
   source with bed heights at both ends, a floodplain half-width `w` (from the mean bed
   height, see above) and a label for its river system (kingdom + tree). A river only
   shapes land of its own kingdom (unless the kingdom is landlocked).
2. **Nearest river.** For every cell, the distance to the nearest segment (within
   `w + max(2 cells, w)` of it). For a land cell only segments that may shape it count
   (rivers of its own kingdom, or of a landlocked kingdom); a neighbouring kingdom's river
   just across the border is ignored. A cell is shaped by a segment only if that segment
   is its nearest one (within 1 m) or the cell is within 0.75 cell of the segment. This stops a
   big river's wide floodplain from flattening a smaller, higher tributary beside it.
3. **Stamp the floodplains.** Every land cell within `w` of a segment gets
   `E = bed height at the cell's projection onto the segment` (the lowest if several
   apply), remembers that height as its source height `src`, and takes the segment's label.
4. **Coast.** Every ocean cell with a land neighbour (8 neighbours) is a source with
   `E = 0`, `src = 0`, no label.
5. **Spread.** Dijkstra over land cells, 8 neighbours:
   `E(next) = E(cell) + res · ½(slope(cell) + slope(next)) · (1 or √2)`
   (from an ocean cell, use the slope of the land cell). `src` and the label travel with
   the path.

After this every land cell has a height `E`, the height `src` of the river or coast it
drains to, and the river system it belongs to. Land rises gently in flat counties and
steeply in mountains because the hillslope is the cost.

### 12.4 Step 2: ridges

Compute three distance fields (8-neighbour chamfer distances, starting at half a cell):

- `dBorder`: distance to the nearest land cell that touches (4 neighbours) land of another
  kingdom; cut off at 10 km.
- `dDivide`: distance to the nearest land cell with a river-system label that touches
  (4 neighbours) a land cell with a *different river-system label*; cut off at 6 km.
  Cells that drain straight to the coast have no label and never form a divide, on either
  side.
- `dCoast`: for ocean cells, distance to the coast; cut off at 40 km.

### 12.5 Step 3: assemble and add detail

```
smooth(t) = t²(3 − 2t) clamped to [0, 1]

ocean cell:  h = −(2 + seaDepth · smooth(dCoast / 40 km))

land cell:
    m = smooth((E − src) / 40 m)          # 0 on the valley floor, 1 from 40 m above it
    h = E
    h += ridge  · (1 − dBorder/10 km)² · m      where dBorder < 10 km
    h += divide · (1 − dDivide/6 km)²  · m      where dDivide < 6 km
    n  = (1 − r) · fbm(seedN, x/6 km, y/6 km) + r · ridged(seedN, x/6 km, y/6 km)
                                          # r = blended ridged share; 4 octaves, lacunarity 2.1, gain 0.5
    h += amplitude · m · (0.5·n + 0.5)
seedN = hash4(seed, 0x7e12, 0, 0)
```

The mask `m` keeps valley floors smooth: ridges and noise fade in with height above the
river. The noise term lies in [0, amplitude], so it only ever adds height. A land cell the
envelope never reached uses the largest `E` on the raster. From here on heights are
stored as 32-bit floats, and the fill in step 5 compares and raises in that
precision (this matters only for bit-exact output).

### 12.6 Step 4: burn the rivers in

For every segment and every land cell within `w + buffer` of it (`buffer = max(2 cells, w)`),
under the same nearest-river and own-kingdom rules as step 1:

```
if distance ≤ w:      target = bed − channelDepth
else if h > bed:      target = bed + (h − bed) · (distance − w) / buffer
h = min(h, target)
```

This cuts a trench along the channel and a linear ramp from the floodplain edge up to the
surrounding surface, so the river is always the lowest line of its valley.

### 12.7 Step 5: fill pits

Noise and rasterisation leave small pits. Fill them per kingdom with ε-Priority-Flood
(Barnes et al. 2014), ε = 0.01 m:

- seeds: the ocean cells next to the kingdom's land, and the kingdom's land cells on the
  raster edge or touching another kingdom's land (these keep their heights);
- repeatedly take the lowest cell from the heap; each unvisited land neighbour (8
  neighbours) of the same kingdom is raised to at least `that height + ε` and pushed.

Afterwards every land cell has a strictly descending path to the sea or to the kingdom
border. On the tile measured at the defaults (2 × 2 kingdoms, about 140 000 cells) the
fill raised about 1 500 cells, by 9 m at most.

### 12.8 Results

Heights are stored per raster cell and read with bilinear interpolation. Also store the
**mean height of every hamlet** (over its land cells): the biomes use it. A hamlet
with no land cell centre in it has no mean height; the biomes then use the typical height
of its elevation type (section 13.1).

Measured at the defaults on one tile: median hamlet height about 85 m in flat counties, 160 m
in lowland, 260 m in hills and 410 m in mountains; the highest hamlets are near 1 000 m
and single peaks reach above 3 000 m.

---

## 13. Biomes

Stage: Detailed (estimated biome) and Elevated (final biome).

Every land hamlet gets one biome, from the fields at
the hamlet's site and the hamlet's height. The estimated biome uses the typical height of
the elevation type, and the final biome uses the height from the height map (13.1).
With its biome a hamlet gets a few kinds of flora and fauna (13.4).

**The texts.** Every biome is a value of `Biome` (`model/static/Biome.cs`) with a `Name`,
a `Description` and a `Lore`, beside its factors (Appendix C). No rule reads the texts,
and which biome a hamlet gets is decided by the rules below alone. The description is what
a picture of the land is drawn from. It is the real land the biome stands for: the taiga
of Siberia, Scandinavia and Canada for the Boreal forest. It names places and does not yet
say what the land looks like. The description of the Volcano says what the mountain looks
like. The lore of a biome is what the peoples of the world make of the land.

### 13.1 Inputs

```
T₀ = Initial Temperature field at the site (°C, sea level)
P₀ = precipitation field at the site (mm/yr)
h  = mean height of the hamlet's land (section 12.8), at least 0
T  = T₀ − cooling(h)
P  = P₀ · 0.2   if the hamlet lies in a river-poor flat county (section 10.1), else P₀
```

`cooling(h)` is a monotone spline through five points, default
`(0 m, 0°), (200, 1°), (400, 5°), (900, 11°), (1250, 20°)`. Below the first point it is
constant; above the last it continues along the last segment's slope. The defaults are
much steeper than the real atmosphere (6.5 °C per km): with them the generated land,
which is mostly below 1 000 m, still gets cold highlands.

Layers that must not depend on the height map (lakes, resources as used by the
Prospects, Prospects, travel) use a **typical height per elevation type** instead of `h`:
70 m flat, 140 m lowland, 270 m hills, 470 m mountains. The biome with the typical height
is the **estimated biome**, and the biome with `h` is the **final biome**.

### 13.2 Classification

Aridity is precipitation relative to Köppen's dryness threshold, which grows with
temperature (warm air needs more rain):

```
P_th = max(40, 20·T + 140)        # mm/yr
m    = P / P_th                   # < 0.5 desert, 0.5–1 steppe, > 1 humid
```

| Thermal belt | T (°C) | m < 0.5 | 0.5 – 1 | 1 – 2 | 2 – wet bound | ≥ wet bound |
|---|---|---|---|---|---|---|
| Polar | below −10 | Ice & snow | Ice & snow | Ice & snow | Ice & snow | Ice & snow |
| Subpolar | −10 to −3 | Tundra | Tundra | Tundra | Tundra | Tundra |
| Boreal | −3 to 3 | Cold desert | Cold steppe | Cold steppe | Boreal forest | Boreal forest |
| Temperate | 3 to 18 | Cold desert | Grassland | Shrubland | Mixed forest (T < 10) or broadleaf forest (T ≥ 10) | Temperate rain forest |
| Tropical | 18 and up | Hot desert | Thorn scrub | Savanna | Tropical dry forest | Tropical rain forest |

The wet bound is `m = 6` in the temperate belt and `m = 4` in the tropical belt.

In the boreal belt the steppe runs up to `m = 2`. The dryness threshold is low in the
cold (140 mm/yr at 0 °C), so `m` between 1 and 2 is 140 to 280 mm/yr there: the rainfall
of a cold steppe, too little for a closed forest.

**Mangrove** overrides the table: a hamlet becomes mangrove when it is coastal (one of its
hamlet cells has an ocean hamlet as neighbour), lies in a flat or lowland county, has
`T ≥ 20 °C` and `m ≥ 0.5`.

**Volcano** overrides the table too: a hamlet of a mountains county becomes a volcano when

```
toUnit(hash4(seed, 0xb101, i, j)) < VolcanoChance        # default 0.0067
```

with `(i, j)` the root cell of the hamlet. The draw reads neither the climate nor the
height, so the estimated and the final biome agree on it, and a volcano can stand in any
climate. The biome record keeps the temperature and the aridity of the hamlet. Mangrove
needs a flat or lowland county, so the two overrides never meet.

A kingdom has 14.6 hamlets in mountains counties on average, so the default chance gives one
volcano in nine kingdoms: 181 volcanoes in 1 600 kingdoms, one in 8.8 (16 seeds of 10 × 10
kingdoms). A chance of 0 gives a world without volcanoes. A volcano is one hamlet, and it
differs from the mountains around it in four ways: its rock is volcanic (14.1), it has
its own few kinds of flora and fauna (13.4), it is hard to build on and to cross (15.3,
Appendix C), and of the default races only the Dwarves live on it
([society-generation.md](society-generation.md) Appendix A), so it holds Dwarves where they
are a race of the kingdom and nobody elsewhere.

The same classification with `T₀` in place of `T` gives the hamlet's **sea-level biome**,
which the lakes use to rule out deserts without needing the height map.

**Shares.** Measured at the defaults on the final biomes of 16 seeds of 5 × 5 kingdoms, as
shares of the land: hot desert 11 %, boreal forest 9.5 %, cold desert 8 %, woodland &
shrubland 8 %, temperate rain forest 7 %, ice & snow 7 %, savanna 6.5 %, tropical dry
forest 6 %, temperate broadleaf forest 6 %, tundra 5.5 %, temperate mixed forest 5.5 %,
thorn scrub 5 %, tropical rain forest 4.5 %, temperate grassland 4.5 %, cold steppe 3 %
and mangrove 2 %. The shares follow from the distributions of the two climate fields
(9.1), the cooling curve and the river-poor factor. Mangrove is the smallest because it
is bound to warm low coasts. Volcano is not in the list: it is 0.07 % of the land.

### 13.3 Colors

| Biome | RGB | Biome | RGB |
|---|---|---|---|
| Ocean | 38, 84, 132 | Temperate broadleaf forest | 96, 190, 56 |
| Ice & snow | 242, 246, 250 | Temperate rain forest | 0, 176, 170 |
| Tundra | 168, 160, 208 | Hot desert | 255, 234, 150 |
| Cold steppe | 176, 170, 130 | Thorn scrub | 214, 112, 48 |
| Boreal forest | 20, 88, 80 | Savanna | 240, 176, 40 |
| Cold desert | 216, 184, 184 | Tropical dry forest | 136, 136, 24 |
| Temperate grassland | 184, 222, 84 | Tropical rain forest | 0, 92, 36 |
| Woodland & shrubland | 150, 104, 70 | Mangrove | 168, 70, 150 |
| Temperate mixed forest | 76, 148, 84 | Volcano | 196, 30, 30 |

These colors are made to tell the biomes apart, for counting them and matching a hamlet
against the legend. A map to be played on takes the **atlas colors** instead: muted and
earthy, as the land would be painted. The forests are dark greens, blue-green in the cold
and yellow-green in the warm; open land is straw and olive; dry land sand and ochre.

| Biome | RGB | Biome | RGB |
|---|---|---|---|
| Ocean | 132, 162, 172 | Temperate broadleaf forest | 118, 142, 82 |
| Ice & snow | 238, 239, 234 | Temperate rain forest | 76, 110, 90 |
| Tundra | 184, 182, 160 | Hot desert | 228, 208, 162 |
| Cold steppe | 194, 186, 146 | Thorn scrub | 196, 172, 118 |
| Boreal forest | 80, 102, 84 | Savanna | 204, 186, 114 |
| Cold desert | 202, 190, 164 | Tropical dry forest | 140, 144, 86 |
| Temperate grassland | 178, 182, 118 | Tropical rain forest | 66, 104, 66 |
| Woodland & shrubland | 150, 152, 102 | Mangrove | 100, 118, 98 |
| Temperate mixed forest | 104, 126, 84 | Volcano | 96, 80, 74 |

### 13.4 Flora and fauna

Stage: Detailed (of the estimated biome) and Elevated (of the final biome).

Every hamlet gets a few kinds of flora and a few kinds of fauna that fit it. They are drawn
when the biome of the hamlet is chosen, so they exist in the same two forms as the biome.
An ocean hamlet has no biome and gets kinds of the sea.

**The lists.** The flora and the fauna are two lists of reference values, `Flora.All` and
`Fauna.All` (`model/static/Flora.cs` and `model/static/Fauna.cs`). The rules know no kind
by name.
A kind holds:

| Value | Meaning |
|---|---|
| `Id` | What the generated data knows the kind by. Unique in its list |
| `Name` | The name shown |
| `Type` | Flora: Tree, Shrub, Flower, Herb, Fruit, Grass, Vine, Fungus, Moss, Aquatic or Arcane. Fauna: Critter, Animal, Beast or Monster |
| `Biomes` | The biomes the kind lives in |
| `Sea` | Whether the kind lives in the sea. Left out means no |
| `Frequency` | How frequent the kind is relative to the others (1). 0 or below means never |
| `MinSupernatural` | The Supernatural (0 to 100) a hamlet needs for the kind. Left out means 0 |
| `StandsInFor` | Flora only: the type of flora the kind stands in for (see Stand-in below). Left out means none |
| `Emblem` | The word of the kind on a coat of arms: "stag" for the red deer. Left out means the kind is never the figure of a coat (society 4.11) |
| `Description` | What it is and looks like: the text a picture of it is drawn from |
| `Lore` | What the peoples of the world make of it and tell about it |

The default lists hold 208 kinds of flora and 167 kinds of fauna: the entries of
[research/flora-and-fauna.md](research/flora-and-fauna.md) sections 4 and 5, with the
biomes the note gives each entry, and one kind of flora the note does not hold, the giant
mushrooms at the end of the list. The frequency is 1, except 0.5 for a beast and 0.25 for
a monster and for an arcane plant. A monster and an arcane plant need a Supernatural of
60, 75 or 90, by the tiers S1, S2 and S3 of the note. No other kind needs the field. The
description and the lore of a kind are those of its entry in the note, without the
citations: they are written with each kind in the two files, and so are the texts of
the giant mushrooms. No rule
reads the two
texts: they are what a picture of the kind is drawn from, so that an invented kind looks
the same every time. So
a monster is found on about a tenth of the map at the most (9, 14.1).

The note knows no Volcano. Seventeen of its kinds live there too in the default lists:
birch, juniper, heather, fireweed, roseroot, dye lichen and bracken of the flora, and
pika, wild sheep and ibex, goat, golden eagle, raven and vulture of the fauna, with four
monsters where the Supernatural is high: salamander, phoenix, hill drake and dragon.

**Fit.** A kind fits a hamlet when all of these hold:

- its frequency is above 0,
- a land hamlet: the kind lists the biome of the hamlet. An ocean hamlet: the kind is of the sea,
- the Supernatural field at the site of the hamlet is at least `MinSupernatural`.

**Draw.** With `(i, j)` the root cell of the hamlet and `k` the index of the kind in its
list (kinds with the frequency 0 count too, so the frequency 0 takes a kind out without
moving the draws of the others):

```
n      = between(FloraPerHamlet.Min, FloraPerHamlet.Max, toUnit(hash4(seed, 0xf10a, i, j)))
key(k) = −ln(1 − toUnit(hash4(seed, 0xf10000 + k, i, j))) / Frequency(k)
```

The flora of the hamlet are the `n` kinds that fit with the smallest keys, listed in the
order of the list. Two equal keys go to the lower `k`. A hamlet with fewer than
`n` kinds that fit gets them all. The fauna use `FaunaPerHamlet` and the purposes `0xfa0a`
and `0xfa0000 + k`. Both counts are 3 to 6 by default, and `ln` is the exact one of
Appendix A.

**Stand-in.** A kind of flora with `StandsInFor` takes the place of the kinds of that
type in the hamlets that get it. The kinds that fit are taken in the order of their keys
until `n` are taken:

- a kind whose type a taken kind stands in for is passed over,
- when a kind that stands in for a type is taken, the kinds of that type taken before it
  are left out again, and the taking goes on until `n` are taken,
- a kind that itself stands in for a type is never passed over and never left out, and a
  kind that names its own type stands in for nothing.

So such a hamlet still has `n` kinds when enough fit, and without a stand-in among them the
rule changes nothing. The default list has one stand-in, the giant mushrooms: an arcane
plant of the seven biomes with forest or woodland (boreal forest, woodland & shrubland,
the three temperate forests and the two tropical forests) that needs a Supernatural of 60,
has the frequency 0.25 and stands in for Tree. A hamlet that gets it has mushrooms of tree
height and no trees. It is rare twice: the Supernatural reaches 60 on a tenth of the map,
and there the giant mushrooms are drawn for 2 to 5 % of the hamlets of these biomes
(measured at a Supernatural of 75: 2.4 % in temperate broadleaf and mixed forest, 5.3 % in
temperate rain forest, 3.3 % over the seven).

The key makes a kind twice as likely to be drawn when its frequency is twice as high. The
key of a kind depends on the hamlet and the kind only, not on the biome and not on the
other kinds. Two things follow:

- A hamlet whose estimated and final biome are the same has the same flora and fauna in
  both forms.
- Switching a kind off, or adding one at the end of its list, leaves the keys of the
  other kinds as they were. The flora of a hamlet only change where the new kind is taken.
- The stand-in rule reads the keys and the types only, so both points hold with it.

**Not used yet.** The note gives some entries a condition beyond the biome: a lake or a
river, mountains, a coast, a tropical highland. It also names the resource variant an
entry stands behind and the vocations it matters to. The draw reads none of these. So a
kind that the note places on a tropical highland, such as the llama, is drawn in its
temperate biomes anywhere. The flora and fauna of a hamlet change no resource, no score
and no population.

---

## 14. Resources

Stage: Detailed (estimated) and Elevated (final).

Every hamlet gets an amount in [0, 1] for each of 27 raw
resources, plus a named variant ("grain: rye", "timber: teak"). A resource is listed for
a hamlet when its amount is at least 0.25. The layer is a pure function of the hamlet.

| Parameter | Default |
|---|---|
| Presence base, presence span | 0.5, 1.5 |
| Food strength | 0.5 |
| Amount base, amount span | 0.25, 0.5 |

The parameters are `Detail.Resources` in the Parameter Set. They say how far the Prosperity
field moves the resources (14.1). The other numbers of this section are in the rules.

The 27 resources: grain, produce, orchard, livestock, fish, wild food & game (food);
timber, stone, clay, crystal, fibre, reagents, herbs (materials); fuel; salt; iron ore,
copper ore, tin, silver & lead, gold (metals); gems & pearls, spices, stimulants & sugar,
furs & ivory, dyes, arcane materials (luxuries); horses & pack animals. Each has a
three-letter abbreviation (Appendix G.3).

**The texts.** Every resource is a value of `Resource` (`model/static/Resource.cs`) with a
`Name`, a `Description`, a `Lore`, its `Variants` and its `TradeValue` (14.5). A variant has a `Name`, a
`Description` and a `Lore`, and its name is the one the rules below give it. No rule reads
the texts, and which resource and which variant a hamlet gets is decided by the rules
alone. The texts are what a picture of a resource is drawn from, so that an invented one
such as star metal looks the same every time. The list holds every variant the rules can
give (a test checks it): the crops of Appendix B in table order (each is a value of
`Crop`, in `model/static/Crop.cs`), then the variants of Appendix D in the order of the
rules. Every resource and every variant has a description: what it is and looks like where
it is won. Each has a lore too: what the peoples of the world make of it. Five variants
are a kind of flora and take both texts of that kind: frost-lotus, glowcap fungi,
elderwood, sap of Elanor and dreamleaf. A new variant in the rules needs an entry in
`model/static/Resource.cs`.

Reagents, herbs and arcane materials were added on 2026-11-15, for the vocations of
[society-generation.md](society-generation.md) section 8. They are last in the resource
index (Appendix D), so the rules of the first 24 keep their hashes.

### 14.1 Inputs per hamlet

- The hamlet's **biome record** (section 13), estimated or final: `T`, `T₀`,
  `P`, aridity, thermal belt, moisture class, biome, elevation type, coastal flag, sparse flag.
- **Bedrock** of the county (Sited per county cell; a county has the bedrock of its root cell),
  hashed by weight from the elevation type: take
  `h = hash4(seed, 0x0c02, county i, county j) mod (sum of the type's column)` and walk the
  table from the top, subtracting each weight, to the first row where `h` goes negative:

  | Bedrock | Flat Land | Lowland | Hills | Mountains |
  |---|---|---|---|---|
  | Crystalline shield | 20 | 20 | 20 | 10 |
  | Fold belt | 0 | 5 | 30 | 40 |
  | Granite intrusion | 0 | 3 | 15 | 20 |
  | Volcanic arc | 0 | 2 | 10 | 30 |
  | Flood basalt | 10 | 10 | 15 | 5 |
  | Ophiolite | 0 | 2 | 10 | 15 |
  | Carbonate platform | 15 | 30 | 30 | 15 |
  | Clastic basin | 40 | 40 | 20 | 5 |
  | Unconsolidated cover | 60 | 40 | 0 | 0 |

  A **Volcano** hamlet (13.2) is the exception: its rock is volcanic, so the rules read
  Volcanic arc as its bedrock, whatever the bedrock of its county. The loads below still
  read the bedrock of the county.

- **Water site**, from the kingdom's rivers and lakes. Only river nodes that are not roots,
  not over the sea, and on land of this kingdom count, here and for the loads:
  - `river` = the largest flow of a river node in the hamlet ÷ attractors per hamlet (so it
    reads as "hamlets drained upstream"); 8 and up is *navigable*, 80 and up a *large river*;
  - `mouth` = the same for nodes whose parent is a root or lies over the sea;
  - `lake` = area of the largest lake placed in the hamlet;
  - `harbour` = the hamlet borders a *bay*: an ocean hamlet with at least 3 land neighbours
    and more land than ocean neighbours;
  - `goldLoad`, `tinLoad` = of all land river nodes at and upstream of the hamlet's largest
    river node, the share lying in hills or mountains counties on gold-bearing bedrock (fold
    belt, volcanic arc, shield) and on granite respectively. This is what the river
    carries down as placer deposits. (On equal flows the first node, by index, is used.)
- **Prosperity** at the site, rescaled to 0–1 between the field's min and max. It moves
  whether a resource is there (the boost) and how much of it (the bend), both below.
- **Supernatural** at the site, 0–100 (section 9), and its power
  `power = clamp((supernatural − 60) / 30, 0, 1)`. The power is 0 on the nine tenths of
  the map below 60, a half at 75 and 1 from 90. It multiplies the chances of the arcane
  materials only. A Parameter Set whose Supernatural field never passes 60 has no arcane
  materials.

Whenever a rule sets an amount, the amount is first clamped to [0, 1] and replaces the
resource's current amount (and variant) only if it is strictly larger, so on a tie the
earlier rule wins.

**The boost.** Every resource has a prosperity boost, by its trade value (14.5):

```
boost(r) = (2 · prosperity) ^ exponent(r)        # 1 in the middle of the field, 0 at its lowest
exponent(r) = 2                                             for the seven that keep the full boost
              presence base + presence span · tradeValue(r) for the others
              0, so no boost                                for the arcane materials
```

The seven that keep the full boost are silver & lead, gold, gems & pearls, furs & ivory,
dyes, spices and stimulants & sugar: they had it before every resource had one, and the user
ruled on 2026-12-17 that they keep it. Their boost is ¼ at a prosperity of a quarter and 4
at the top. With the defaults the exponent of tin is 1.85, of salt 1.55, of copper ore 1.4,
of iron ore and reagents 1.25, of crystal 1.1 and of a resource without a trade value
(stone, clay, fuel) 0.5: a boost of 0.28 to 3.6 for tin and of 0.71 to 1.4 for stone,
between a prosperity of a quarter and the top. The boost multiplies the chance of every
deposit of the resource (14.4), the county gate of the luxury crops (14.2) and the gates of
the furs (14.3). It does not widen the county gates of the salt and of its reagents.

**The bend.** When the rules of a hamlet have run, every amount is bent by the prosperity:

```
yield(s)    = 2 ^ (s · (2 · prosperity − 1))     # 1 in the middle of the field
bend(a, y)  = a · y / (1 + (y − 1) · a)          # 0 stays 0 and 1 stays 1
amount(r)   = bend(amount(r), yield(strength(r)))

strength(r) = food strength                              for the six resources of the group Food
              0                                          for the arcane materials
              amount base + amount span · tradeValue(r)  for the others
```

With the defaults a food amount of a half is 0.41 at the lowest prosperity and 0.59 at the
highest, timber at a half 0.46 and 0.54, and gold at a half 0.37 and 0.63. The bend runs
last, so no rule reads a bent amount: fuel reads the timber and the livestock of the tables.
Every kind of one resource is bent alike, so the variant that won still wins. An ocean
hamlet is bent the same way. The exponents use the deterministic exp and ln of Appendix A.

The arcane materials follow the supernatural field alone: no boost and no bend.

Measured on 2026-12-17 on the 33,848 land hamlets of 196 kingdoms (7 × 7 around (0, 0) of
`cellgen`, `atlas`, `ember` and `tide`), by fifths of the hamlets from the poorest to the
richest, with the world of before in brackets (the bell shape, the boost of the seven, no
bend):

| | Poorest fifth | Middle fifth | Richest fifth |
|---|---|---|---|
| Resources listed in a hamlet | 6.6 (7.8) | 8.1 (8.3) | 9.2 (8.6) |
| `food` | 0.36 (0.39) | 0.40 (0.40) | 0.43 (0.40) |
| `wealth` | 0.12 (0.20) | 0.29 (0.30) | 0.52 (0.39) |
| Stone listed | 9 % (22 %) | 21 % (21 %) | 25 % (20 %) |
| Iron ore listed | 0.5 % (4.0 %) | 4.1 % (4.1 %) | 8.1 % (3.8 %) |
| Salt listed | 0.1 % (0.8 %) | 1.5 % (1.7 %) | 2.8 % (1.3 %) |
| Gold listed | 0.0 % (0.2 %) | 0.8 % (0.8 %) | 2.6 % (1.9 %) |
| Furs & ivory listed | 0.6 % (4.5 %) | 17 % (18 %) | 41 % (35 %) |
| Grain, mean amount | 0.26 (0.29) | 0.31 (0.31) | 0.33 (0.31) |
| Livestock, mean amount | 0.39 (0.44) | 0.43 (0.43) | 0.48 (0.43) |

Over all hamlets a resource is listed about as often as before: gold in 1.1 % (0.9 %), iron
ore in 4.2 % (4.1 %), furs in 19.5 % (18.9 %), grain in 42.8 % (43.0 %). Livestock and
horses are listed less often (66 % against 72 %, 60 % against 66 %): many of their amounts
lie just above 0.25, and the bend takes more of them below it in poor land than it lifts
above it in rich land. The poorest fifth of the land has next to no ore, salt or luxuries.
`ProsperityMeasures` in `WorldGenerator.Tests` writes the measurement, with
`PROSPERITY_MEASURE` set to `today`, `flat`, `rule` or `default`.

Derived values:

```
growing-season temperature  tg = T + clamp(0.5 · (24 − T₀), 0, 12)
season length               season = clamp((T + 4) / 10, 0, 1)
irrigation (mm)             irr = (river > 1 ? 100 · (min(river, 13) − 1) · irrCounty : 0) + (lake ? 200 : 0)
                            irrCounty = 1 flat, 1 lowland, 0.5 hills, 0.25 mountains
tropical highland           T₀ ≥ 18 and the belt after cooling is temperate
floodplain                  river ≥ 1 and the county is flat or lowland
```

### 14.2 Crops

Seven resources are crops: grain, produce, orchard, fibre, spices, stimulants, dyes. Each
has a table of crops (108 in all, listed in full in Appendix B). A crop has a temperature trapezoid
and a water trapezoid from the FAO ECOCROP database: `[absolute min, optimum min, optimum
max, absolute max]`. For example bread wheat: 5 / 15 / 23 / 27 °C and 300 / 750 / 900 /
1600 mm; paddy rice: 10 / 20 / 30 / 36 °C and 1000 / 1500 / 2000 / 4000 mm.

```
trap(v, a, b, c, d) = 0 outside (a, d), 1 on [b, c], linear in between

score(crop):
    s = trap(tg, crop.t)
    water = P;  if water < crop.p.optMin: water = min(crop.p.optMin, water + irr)   # rivers irrigate
    s *= trap(water, crop.p)
    s *= farmland(crop, elevation type)                 # default 1 / 1 / 0.6 / 0.3 for flat … mountains
    s *= limits on the yearly mean T, where the crop has them:
         0 at minT − 2 rising to 1 at minT;  1 at maxT falling to 0 at maxT + 2
    s *= tree crop ? treeGround(biome) : season · soil(biome)
    needs river and has neither river nor lake:   s *= 0.25
    needs coast and is not coastal:               s = 0
    needs highland and is not a tropical highland: s = 0
    s *= crop.k                                    # yield factor, default 1
    gated crop: s = 0 unless hash(seed, crop, county) < gate · boost      # regional speciality
```

The resource's amount is the best score of its table and the variant is that crop's name.
Luxury crops (all spices, stimulants and dyes, and silk) are *gated*: each grows only in a
hashed 5–30 % of the counties, more where prosperity is high (`boost` is the boost of the
resource of the crop, 14.1), which makes them regional specialities worth trading.

### 14.3 Other potentials

These come from small tables over biome and elevation type plus the water site. The table
below is an overview; where its wording is looser than Appendix D, the appendix is exact:

| Resource | Rule |
|---|---|
| Livestock | `pasture(biome) · county factor (1, 1, 0.9, 0.7)`, + 0.1 beside a river outside the polar belts |
| Fish | coast: 0.8 (1 in a harbour, 0.6 polar, 0.9 mangrove, 0.85–1 at a cold river mouth); river: 0.15 / 0.3 / 0.6 / 0.7 by size; lake: 0.45–0.75 by area. The best applies |
| Wild food | `game(biome)`, + 0.15 at a lake or on a floodplain |
| Timber | `wood(biome)`; gallery woods add 0.2 along rivers in grassland; deserts 0.3 only along a river; × 0.8 in mountains when above 0.6 |
| Clay | county factor (0.7, 0.6, 0.25, 0.1), + 0.3 beside a lowland river, + 0.1 on unconsolidated cover |
| Fuel | 0.9 × timber; peat 0.6 on cool wet low ground; dung 0.35 × livestock; plus coal deposits |
| Furs & ivory | `fur(biome)`, only in a hashed share of counties (half of the cold ones, three tenths of the hot ones, × boost) |
| Honey (stimulants) | `honey(biome)`, 0–0.3 |
| Horses | `mounts(biome) · county factor (1, 1, 0.7, 0.4)`; camels in deserts, mules in hills, reindeer and sled dogs in the cold, elephants in the tropical forests |
| Herbs | `herb(biome)`, + 0.15 in hills and mountains |

This table is a summary. The exact rules, including the variant names, are in Appendix D.1
and the biome factors (pasture, game, wood, fur, mounts, honey, herb, soil, tree ground) in
Appendix C.

### 14.4 Deposits

Deposits are rare point resources. Each kind has a fixed purpose number; for a hamlet:

```
present  = toUnit(hash4(seed, 0x5e400 + kind, hamlet i, hamlet j)) < chance · boost(resource) (× power for arcane materials)
richness = rich · (0.35 + 0.65 · toUnit(hash4(seed, 0x5e800 + kind, hamlet i, hamlet j)))
```

A resource keeps the largest amount any of its kinds gives. The chances depend on bedrock,
elevation type, climate and water. In summary (all 73 kinds with their exact conditions,
chances and kind numbers are in Appendix D.2):

| Resource | Where (chance per hamlet) |
|---|---|
| Stone | by elevation type: 0.04 flat, 0.12 lowland, 0.75 hills, 0.95 mountains; × 2.5 on carbonate, × 2 on basalt, × 1.6 on clastic, × 0.5 on cover; gypsum and alabaster in clastic basins 0.04 |
| Crystal | hills and mountains 0.03–0.05 (× 2 granite or fold belt, × 3 volcanic); glass sand on coasts and navigable rivers |
| Coal, lignite, oil seeps | clastic basins: 0.04, 0.04, 0.01 |
| Salt | solar salt on dry warm low coasts 0.25; playa salt in 8 % of arid river-poor flat counties 0.3; rock salt and brine in 5 % of clastic basins 0.12 / 0.08 |
| Iron | bog iron in wet forest lowlands 0.05–0.1; laterite in tropical lowlands 0.1; banded iron on shields 0.08; skarn on granite or carbonate highlands 0.06 |
| Copper | volcanic highlands 0.05–0.1; ophiolite highlands 0.08; basalt 0.02–0.06; clastic red beds 0.03 |
| Tin | granite highlands 0.06; stream tin below them: `0.35 · tinLoad` on rivers outside copper bedrock |
| Silver & lead | fold-belt highlands 0.05; carbonate lowland and hills 0.025–0.06; volcanic mountains 0.03 |
| Gold | lodes in fold-belt highlands, shield hills, volcanic mountains 0.03; placer gold `0.2 · goldLoad` on rivers below; beach gold at river mouths |
| Gems | by bedrock in highlands (0.004 for diamond and emerald up to 0.04 for jade, agate, topaz); amber on cool clastic coasts; pearls on warm coasts 0.04 |
| Reagents | alum 0.06, sulphur 0.05 and quicksilver 0.015 in volcanic highlands; alum shale and vitriol in clastic lowland and hills 0.03; saltpetre 0.1 and borax 0.05 in the counties of the playa salt; cave saltpetre in carbonate hills 0.03 |
| Arcane materials | 14 kinds, each with a chance of 0.3–0.6 × power where its bedrock or biome fits: star metal in deserts and on ice, truesilver in granite and fold-belt mountains, mana crystal in wet volcanic highlands, elderwood in forest of low prosperity, and so on |

Copper and tin come from different bedrock typees, so no county has both: bronze needs
trade.

The reagents make the volcanic highlands the land of the dyer, the glassmaker and the
alchemist: one hamlet in seven there has one. The arcane materials lie only where the
supernatural field is high, which at the defaults is a tenth of the map.

Measured over the 81 kingdoms around the origin of the seed "cellgen", on the estimated
resources of the Detailed stage: reagents are listed in 1.1 % of the land hamlets and in
49 of the 81 kingdoms. Arcane materials are listed in 1.0 % of the land hamlets: 1.8
hamlets per kingdom on average, with a median of 1, a maximum of 6 and none in 14 of the
kingdoms. Herbs are listed in 70 % of the land hamlets. Horses & pack animals are listed
in 64 % of them, up from 44 % before the reindeer, the sled dogs and the elephants.

**Ocean hamlets** have fish (0.9 next to land, 0.5 in open water) and, next to land,
seaweed in cool water, seals in cold water, pearls or coral in warm water (Appendix D.3).
They have no reagents, herbs or arcane materials.

### 14.5 Summaries

Two summary numbers per hamlet feed the Prospect scores:

```
food   = clamp(0.75 · max(grain, 0.8 · produce) + 0.2 · livestock + 0.1 · orchard + 0.05 · wildFood, 0, 1)
wealth = Σ tradeValue(r) · amount(r)   over resources with amount ≥ 0.25
tradeValue: gold 1, tin 0.9, silver 0.9, arcane materials 0.9, gems 0.8, salt 0.7, spices 0.7,
            copper 0.6, iron 0.5, reagents 0.5, crystal 0.4, stimulants 0.4, furs 0.35, dyes 0.3,
            horses 0.2, orchard 0.1, fibre 0.1, others 0
```

Both are calculated from the amounts as the bend of 14.1 left them. The trade value is
`TradeValue` of `Resource`: it also says how far a resource follows the prosperity (14.1).

---

## 15. Prospects for cities, towns and villages

Stage: Planned.

Per kingdom, every land hamlet is scored as a place
to settle, and the best hamlets become the kingdom's Prospects for cities and towns
(15.1 to 15.6). The Prospects for villages are found another way: they stand where the
persons of the kingdom live, biome by biome (15.7).

| Parameter | Default |
|---|---|
| Prospects for cities and towns per kingdom | 20 |
| Of these, Prospects for cities | 4 |
| Spacing | 20 km |
| Weights: resources / geography / trade / climate / prosperity | 0.3 / 0.15 / 0.25 / 0.15 / 0.15 |
| Score sum of a kingdom at which 1 Prospect is on show / all are | 700 / 1,500 |
| Score from which a Prospect is Rich / below which it is Poor | 75 / 62 |
| Persons per Prospect for a village | 75 |
| Persons of a biome from which it gets a Prospect for a village | 20 |
| Village spacing | 10 km |

The scores and the score sums were measured again on 2026-12-17, when the Prosperity field
became flat and came to move every resource (9.1, 14.1), and stay as they are. On 196
kingdoms the score of a Prospect for a city or a town on show has its 25th and 75th
percentile at 62.3 and 75.5 (62.6 and 74.7 before), the sum of the scores of a kingdom its
10th, 50th and 90th at 893, 1,202 and 1,476 (937, 1,195 and 1,440), and the median kingdom
still shows 13 of its 20. Of the Prospects on show for a city 15 % are Poor and 40 % Rich,
for a town 26 % and 23 %, for a village 47 % and 17 %.

The Prospects for cities and towns use the estimated biomes and resources for all their
inputs, so they never depend on the height map. The Prospects for villages read the
potential population (society-generation.md section 3), which is calculated with the final
biomes and resources, so they do.

A Prospect is **for** a city, a town or a village. In the list of the Prospects of a
kingdom the ones for cities come first, then the ones for towns, then the ones for
villages, each in the order taken. "Prospects per kingdom" and the score sum below count
the Prospects for cities and towns only.

### 15.1 Facts per hamlet

- **Neighbours** (via the member hamlet cells' Gabriel neighbours): own-kingdom land
  hamlets, ocean hamlets, other kingdoms' land hamlets. From these: `coast` (any ocean
  neighbour), `oceanFrac` (share of ocean neighbours), `harbour` (borders a bay, section
  14.1), `border` (touches another kingdom's land).
- **Depth**: hamlet steps to the nearest border hamlet (breadth-first over own land; 99 for
  hamlets with no land connection to a border hamlet, such as a kingdom without a land
  border).
- **Lake**: area of the largest lake in the hamlet.
- **River** facts from the kingdom's river nodes on the hamlet: `river` and `mouth` as in
  14.1; `confluence` = the second-largest child flow at any node in the hamlet (the smaller
  branch of its biggest junction), in hamlets drained; `head` = the hamlet holds the
  upstream end of navigation (a navigable node none of whose children is navigable). Only
  children on the kingdom's own land count for both.
- **Spot**: where the Prospect is placed. Choose one river node of the hamlet among those
  not inside a lake: a mouth node beats any other node; within the same kind the larger
  flow wins, then the lower index. If that node carries a flow of at least 3 (attractors,
  not hamlets drained), the spot is on it. Otherwise the spot is the hamlet's site.
  If the site lies outside its own hamlet (warp) or in a lake, try instead the sites of the
  hamlet's member hamlet cells, then, ring by ring (`ring = 1 … 4`), points around each member site
  at `ring · hamletSize / 4` in the 8 directions E, S, W, N, SE, SW, NW, NE (diagonals as
  `(±0.7, ±0.7)`); the first point inside the hamlet and outside any lake wins.

### 15.2 Central places

How much of the kingdom's food lies within reach of each hamlet. Build a graph over the
kingdom's land hamlets:

- land edge between neighbouring hamlets: `km · ½(rough_i + rough_j) · ½(veg_i + veg_j)`
  with `rough` = 1, 1, 1.3, 2 for flat … mountains and `veg` = 1 for open land, 1.3 for
  forest, 2 for rain forest and mangrove (and similar);
- river edge between consecutive hamlets along a navigable river: `km · 0.4`.

`km` is the straight distance between the two hamlets' sites. All edges work in
both directions; river edges are added on top of the land edges. Neighbouring hamlets
here are land hamlets of this kingdom only.

For each hamlet `s`, run Dijkstra over this graph and sum

```
acc(s) = Σ_u  food(u) · area(u) / (1 + d(s, u) / 35 km)²
centrality(s) = clamp(acc(s) / (0.55 · ideal), 0, 1)
```

where `area(u)` is the number of hamlet cells in the hamlet × the hamlet size squared
(km²), and `ideal` is the same sum for the centre of a disc of full farmland with the area of
one kingdom: with `R = kingdomSize / √π / 35 km`,
`ideal = 2π · 35² · (ln(1 + R) + 1/(1 + R) − 1)` km².

### 15.3 The five factors

```
resources = 0.45·food + 0.2·water + 0.15·materials + 0.1·fish + 0.1·goods
    food      = (2·food(here) + Σ food(land neighbours)) / (2 + land neighbours + ocean neighbours)
    water     = max(clamp(river/2), ramp(aridity, 0.5, 1.5), coast ? 0.5 : 0, lake ? 1 : 0)
    materials = ½·max(timber, stone, clay here; 0.7 × best neighbour's timber or stone)
              + ½·max(fuel here, 0.7 × best neighbour's fuel, 1 − fuelNeed(belt))
                fuelNeed = 1, 1, 0.8, 0.5, 0.1 for polar … tropical
    goods     = clamp((wealth(here) + 0.5 · best neighbour's wealth) / 1.2)

geography = buildable · (0.5 + 0.3·waterside + 0.2·defence) · (0.75 + 0.25·clamp(depth/3))
    buildable = 1, 0.9, 0.55, 0.25 for flat … mountains; × 0.5 in mangrove, × 0.2 on a volcano
    waterside = max(river: 1 navigable, 0.7 from 2, 0.4 any; harbour 1, coast 0.7; lake 0.8)
    defence   = max(0, 0.1, 0.6, 0.7 by elevation type; 0.5 if oceanFrac ≥ 0.5; 0.4 if confluence ≥ 4)

trade = clamp(max(gateway, centrality) + 0.25·min(gateway, centrality))
    items   = [ clamp(mouth/80), harbour ? 0.6 : coast ? 0.24 : 0, 0.5·ramp(river, 8, 80),
                head ? 0.6 : 0, 0.4·clamp(confluence/8), lake ? 0.15 : 0 ]
    gateway = clamp((largest item + 0.25 · sum of the others) / 1.5)

climate = comfort · (0.4 + 0.6·ramp(aridity, 0.2, 1)) · (aridity > 6 ? 0.85 : 1)
    comfort = trap(T, −8, 4, 24, 34)

prosperity = the prosperity field at the spot, rescaled to 0–1
```

In these formulas "land neighbours" are neighbouring land hamlets of the same kingdom
(land of other kingdoms is counted nowhere), "ocean neighbours" are neighbouring
ocean hamlets, `fish` is the hamlet's own fish amount (section 14), and `river`, `mouth`
and `confluence` are in hamlets drained.

### 15.4 Score

```
need  = clamp(2 · min(water, comfort))          # no fresh water or unlivable cold/heat → 0
score = 100 · need · weighted mean of the five factors
        # negative weights count as 0; if all weights are 0 the plain mean is used
```

### 15.5 Selection of the Prospects for cities and towns

Eligible candidates have `score > 0` and `depth ≥ 1` (they do not touch another kingdom's
land, which keeps Prospects apart across borders without looking at the neighbour). Sort
by score, best first; ties by `hash4(seed, 0x10c1, hamlet i, hamlet j)`, then by hamlet key.
Distances are measured between spots.

1. **Prospects for cities**: walk the list and take up to 4 candidates (never more than
   the Prospects per kingdom) with `depth ≥ 2` that are at least `2.5 × spacing` from every
   city Prospect already taken. They are chosen once and kept.
2. **Prospects for towns**: walk the list again and take candidates at least `spacing`
   from every Prospect taken so far, until the kingdom has 20.
3. If the kingdom ends up with fewer than 20, multiply the spacing by 0.85 (not below one
   hamlet size), discard the town Prospects and redo step 2. Repeat until there are 20 or the
   spacing has reached one hamlet size.

Kingdoms with little habitable land end up with fewer Prospects.

### 15.6 On show and class

Not every Prospect for a city or a town is shown. The sum of the scores of a kingdom's
Prospects for cities and towns decides how many of them are **on show**: a map draws only
these, and the travel network (section 16) connects only these. Every Prospect for a
village is on show (15.7): a map draws it, and the travel network does not link it: a road
only goes through it where it passes close by (16.4).

```
sum    = Σ score   over the kingdom's Prospects for cities and towns
t      = clamp((sum − 700) / (1500 − 700), 0, 1)
onShow = min(number of Prospects, floor(1 + (20 − 1) · t + ½))
```

A kingdom with a sum of 700 or less has 1 Prospect on show, a kingdom with 1,500 or more has
all 20 (the Prospects per kingdom), and the number grows evenly between. If the two sums
are set equal, the number steps from 1 to all at that sum. A kingdom without Prospects
shows none. The Prospects on show are the best by score, in the order of 15.5 (ties
included), whether they are for a city or a town.

In the Settled stage a settlement is made on every Prospect on show, and on no other: a
city, a town or a village (society-generation.md section 5.2).

With the defaults about 1 kingdom in 20 has a single Prospect on show, about 1 in 10 has
all 20, and the median is 13 (measured on 600 kingdoms of six seeds).

Every Prospect has a **class** by its score: **Rich** from 75, **Poor** below 62 and
**Average** between. About a quarter of the Prospects for cities and towns on show are
Rich and a fifth are Poor.

### 15.7 Prospects for villages

A village stands where persons live, whatever the score of the place. So the Prospects for
villages are not the next-best hamlets by score: a kingdom gets as many as its persons
need, and its biomes share them by the persons that live in each. A desert, a tundra or a
mountain forest with persons gets its villages, and the grain land gets many.

The inputs are the potential population of the kingdom per land hamlet
(society-generation.md section 3.4, all races together and not rounded), the final biome
of each land hamlet, and the Prospects for cities and towns of 15.5.

```
persons(u) = Σ_r persons of race r on land hamlet u
P          = Σ_u persons(u)
local(u)   = persons(u) + Σ persons of the neighbouring land hamlets of the kingdom

count      = max(1, ⌊P / persons per Prospect for a village + ½⌋)        # none when P = 0

persons(b) = Σ persons(u) over the land hamlets of final biome b
quota(b)   = count · persons(b) / P
want(b)    = ⌊quota(b)⌋, and one more to the largest remainders quota(b) − ⌊quota(b)⌋ until
             the sum is count; ties in the order of the biomes
then: a biome with want(b) = 0 and persons(b) ≥ the persons of a biome for a village
      (and persons(b) > 0) gets want(b) = 1
```

- With the defaults a kingdom gets one Prospect for a village for every 75 persons. A third
  of the persons live in villages (society-generation.md section 5.2), so a village holds
  25 persons on average.
- The last line is why no peopled biome is without a village. It can lift the number of
  Prospects above `count`, by one for each such biome.

The biomes then take their hamlets, the biome with the most persons first (ties in the
order of the biomes):

```
candidates(b) = the land hamlets of final biome b with persons(u) > 0 that hold no Prospect yet,
                sorted by local(u), largest first; ties by hash4(seed, 0x10c2, hamlet i, hamlet j), then by hamlet key

pass 1: walk the list and take a candidate with depth ≥ 1 whose spot is at least the village spacing
        from the spot of every Prospect taken so far, until the biome has want(b)
pass 2: the same with half the village spacing
pass 3: the same with half the village spacing, and the border hamlets (depth 0) too
```

- "Every Prospect taken so far" is the Prospects for cities and towns and the Prospects for
  villages of the biomes before this one. A hamlet holds at most one Prospect.
- A biome that cannot fit its Prospects after the three passes has fewer. Its persons then
  live in the other villages that are open to them (society-generation.md section 5.2).
- A Prospect for a village can touch the land of another kingdom. Only pass 3 allows it,
  and it does not matter to the travel network, which does not link villages.
- The spot, the score, the class, the factors and the facts of a Prospect for a village are
  those of its hamlet (15.1 to 15.4 and 15.6). Its score can be 0: persons live in places
  without fresh water of their own.
- Every Prospect for a village is on show.

With the defaults a kingdom has 25.5 Prospects for villages on average: 9 to 47 for nine
kingdoms in ten, and at most 62 (measured on 196 kingdoms: the 7 × 7 kingdoms around (0, 0)
of the seeds `cellgen`, `atlas`, `ember` and `tide`, with 5,006 Prospects for villages).
5.2 % of them stand on a border hamlet and 3.9 % have a score of 0. A village stands
10.5 km from the nearest other settlement in the median case, and never closer than 5 km.
Half the spacing as the floor costs about 1 % of the Prospects (measured on 50 kingdoms).
The biomes hold the villages as they hold the persons:

| Biome | Share of the persons | Share of the Prospects for villages |
|---|---|---|
| Ice & snow | 0.2 % | 0.2 % |
| Tundra | 1.5 % | 2.0 % |
| Cold steppe | 2.1 % | 2.4 % |
| Boreal forest | 5.7 % | 5.9 % |
| Cold desert | 3.6 % | 3.9 % |
| Temperate grassland | 5.0 % | 5.3 % |
| Woodland & shrubland | 13.1 % | 12.5 % |
| Temperate mixed forest | 9.5 % | 9.0 % |
| Temperate broadleaf forest | 12.3 % | 11.9 % |
| Temperate rain forest | 5.2 % | 5.5 % |
| Hot desert | 7.5 % | 7.5 % |
| Thorn scrub | 7.8 % | 7.8 % |
| Savanna | 10.5 % | 10.2 % |
| Tropical dry forest | 10.6 % | 10.2 % |
| Tropical rain forest | 3.4 % | 3.6 % |
| Mangrove | 2.0 % | 2.3 % |

A biome of a kingdom with 20 persons or more has a Prospect for a village in 2,180 of
2,233 cases. In the other 53 (2.4 %) no hamlet of the biome is free and far enough from
the Prospects around it: such a biome is small, and a city, a town or a village of another
biome stands on it or beside it. Nobody lives on a volcano in the sample, so the
Volcano has no row.

---

## 16. Travel network

Stage: Settled.

Roads, river routes and sea lanes connect the Prospects for cities and towns on
show (15.6). The network of a kingdom is computed from those Prospects and the cost grids of
the 3 × 3 kingdoms around it. A Prospect for a village is not on the network: wherever this
section says Prospect, it is one for a city or a town. No link starts or ends at a village,
and no cost counts it; a road that passes close to a village goes through it (16.4).

### 16.1 Cost grid (per kingdom, 2 km cells)

For every cell of the kingdom (classified at its centre):

- **Sea cells**: cost 0.3 per km (0.6 right at the shore, so lanes keep off capes).
- **Land cells**: road cost per km relative to open flat land =
  county factor (1, 1.15, 1.8, 4 for flat … mountains) × biome factor (1 for grassland; 1.3
  forests; 2–2.2 rain forests; 3 mangrove; 3.5–4 deserts; 5 ice and volcano) × 8 if the cell centre is
  in a lake.
- **Estimated height** (no height raster needed). The hillslope here is the **unblurred**
  one: the elevation type's hillslope × the hillslope multiplier × the relief at the point.
  River beds get the simple rise of 12.2 with that hillslope (no levelling, no caps) and
  seed the cells containing river nodes (the lowest bed per cell); land cells with an
  ocean cell among their 8 neighbours are seeded with `hillslope · 1 km`; then spread with
  Dijkstra over the kingdom's own land cells, 8 neighbours, step cost
  `length · mean hillslope of the two cells`. Land that nothing reaches gets 150 m.
- **Navigable river links**: for every river node with flow ≥ 8 × attractors per hamlet,
  walk its segment to the parent in quarter-cell steps and record a link between each cell
  and the next cell the segment enters, remembering the river node. Links are used in
  both directions. A link between two sea cells is dropped (boats need no river there).

### 16.2 Shortest-path forests

Put the nine kingdoms' cells on one raster. Land cost is multiplied by
`1 + height / 1500 m`.

**Seeds.** Searches are square windows of cells around the Prospect's own cell, and the
nearest matching cell centre wins.

- Road forest: the nearest land cell within ±2 cells that is not already another
  Prospect's seed, at cost 0. A Prospect with no such cell has no roads.
- Water forest, river landing: the nearest cell holding a river link within ±2 cells, at
  cost `6 + distance to the cell centre in km`.
- Water forest, port (coastal Prospects only): the nearest sea cell within
  `±⌈1.5 · hamlet size / 2 km⌉` cells (6 at the defaults), at cost `12 + distance in km`.
- A water seed is set only where it is cheaper than a seed already on that cell.

**Road forest.** Multi-source Dijkstra over land cells with 16 moves (the 8 neighbours and
the 8 knight moves, which need the two cells they pass between to be land):

```
step cost = length (km) · c · (1 + min(12, (slope / 0.05)²))
          + 1.5 if exactly one of the two cells holds a navigable river   # half a bridge or ferry
slope = climb / length

neighbour move:  c = mean cost of the two cells;  climb = |h(to) − h(from)|
knight move:     c = mean cost of four cells (both ends and the two passed between)
                 climb = |hm − h(from)| + |h(to) − hm|,  hm = mean height of the two passed cells
```

**Water forest.** Multi-source Dijkstra with 8 moves: along a river link (either
direction) `length · 0.4`; between two sea cells `length · mean sea cost`. A diagonal sea
move is not allowed when both cells it squeezes between are not sea.

Each cell ends up with its cheapest Prospect and the path to it: a Voronoi diagram of the
Prospects under travel cost, one for roads and one for water.

### 16.3 Links

- **Candidates.** Wherever two cells of different Prospects are one move apart (for
  roads any of the 16 moves, for water the 8 neighbours), the two Prospects can be linked
  through that crossing at cost `dist(cell a) + step + dist(cell b)`. Keep the cheapest
  crossing per pair of Prospects, separately for road and water.
- **Pruning.** Drop a link if the same two places are connected by a path of *cheaper*
  links costing at most 1.6 × the link. For a road, count other roads only at 1.6 ×; a
  route that uses water replaces a road only if it costs at most 0.35 × the road.
  "Cheaper" is a strict order: lower cost, then road before water, then the lower Prospect
  indices. The test is made once per link against **all candidate links**, not against
  the links that survive, so it is a single pass with no iteration. Because only cheaper
  links can replace a link, the dearest link of a cycle goes and the network stays
  connected.
- **Ownership.** A link between Prospects of two kingdoms `(ia, ja)` and `(ib, jb)` is
  decided by one kingdom: that kingdom itself if they are the same; the smaller key if they
  are neighbours (8 neighbours); the kingdom `(⌊(ia + ib)/2⌋, ⌊(ja + jb)/2⌋)` if they are
  two apart; no link if they are further apart. This keeps the result independent of the
  order kingdoms are computed in.

### 16.4 Routes

- **Road**: the cells along the path from one Prospect through the crossing to the other,
  with the end points moved to the Prospect spots, bent through the villages it passes and
  then smoothed with two passes of a ¼ ½ ¼ filter, which leaves the end points and the
  points on a village where they are. Links out of one place share their first stretch,
  like real roads.
  - **Villages**: the villages are the Prospects for villages of the nine kingdoms, by
    kingdom key and then in each kingdom's own order. For each village, take the cell of the
    path whose centre is nearest its spot, the two end cells apart (ties to the lower cell
    of the raster, so the way the path runs does not matter). The village is on the road if
    that centre is less than 4 km from the spot and the straight line between the two,
    sampled every 500 m, never is in the sea. A cell that two villages take goes to the
    nearer one, then to the first. The point of the cell moves onto the spot, and the three
    points before and after it move the same way by 0.85, 0.5 and 0.15 of that distance, so
    the road bends towards the village instead of kinking. The cost of the link is not
    changed.

    With the defaults a third of the villages stand on a road: 80 of 251 in the 3 × 3
    kingdoms around (0, 0) of the seed `cellgen`. Without the rule 15 of them were within
    250 m of a road, 38 within 1 km and 83 within 4 km. The other villages are further
    from every road and have no way to the network yet.
- **Water**: one water link can mix river and sea stretches. Split its cell path wherever
  the steps change between sea-to-sea and anything else.
  - **River stretch**: the river's own nodes along the stretch. A river tree belongs to one
    kingdom, and a step of the path can be a link of the rivers of several kingdoms: the
    river of a landlocked kingdom runs through the land of another, and a route can change
    from one river to the other. So the stretch is cut into runs. From its first step, take
    the river tree that the most steps in a row are a link of (ties to the kingdom with the
    smaller key); the next run starts at the step after it. A run gives the nodes of its tree
    from the node of its first step to the node of its last step: down to where the two
    branches meet, then up. A step that is no link of a river gives its two cell centres.
  - **Sea stretch**: the cell path, pulled straight wherever the line of sight is open
    water (sampled every 1 km).

  The route runs from one Prospect spot to the other: the spot of the first Prospect is put
  before its first stretch and that of the second after its last.

  - **A sea stretch is a curve**: every corner of it is rounded, the spots included in the
    stretch. A corner becomes a quadratic Bézier curve with the corner as its control point,
    from halfway down the leg before it to halfway up the leg after it, with
    `clamp(⌈length of the two half legs / 1 km⌉, 4, 48)` steps. Where a point of the curve is
    not over the ocean, the curve starts a quarter of the legs from the corner instead, then
    an eighth; where that fails too, the corner stays. The corner next to a Prospect spot is
    rounded from halfway without the test: the leg to the spot runs over land anyway. With
    every corner rounded from halfway a sea stretch has no straight part but the first and
    last half leg.

  The link is called a river route or a sea lane after its longer part.

---

## 17. Drawing the map

The map is drawn per pixel: classify
the pixel's world position with `cellAt` and color it.

- **Base color** ("Map" mode): the elevation type color (section 8), with the lightness
  varied by ±8 % per hamlet from a hash so the hamlets read. Ocean: its color varied ±7 %
  per county and ±3 % per hamlet. "Biomes" mode: the exact biome color (13.3), not
  varied, so a hamlet can be matched against a legend. "Atlas" mode: the atlas color of
  the biome (13.3) and the sea in the atlas ocean color, all of them flat, not varied; the
  coast is drawn in (72, 64, 54), the kingdom borders in sepia (122, 70, 42) and the lakes
  and rivers in (96, 134, 154), to go with it. "None" mode: white (255, 255, 255),
  land and sea alike, for looking at the layers alone.
- **Fields** (optional on any mode, one layer per field of section 9): on land pixels the
  field is sampled at the pixel itself, not at the site of its hamlet, and the color of
  the band the value falls in is multiplied onto the base color, channel by channel
  (`base · band / 255`). On the None mode the result is exactly the band color; several
  field layers at once mix like inks. The sea is not tinted. A band holds the values from
  its lower bound up to, not including, its upper bound; the bounds are fixed values, so
  a band means the same under every Parameter Set.

  | Field | Bounds | Band colors, lowest band first |
  |---|---|---|
  | Initial Temperature (°C) | −5, 0, 5, 10, 15, 20, 25 | (69, 117, 180), (116, 173, 209), (171, 217, 233), (224, 243, 248), (254, 224, 144), (253, 174, 97), (244, 109, 67), (215, 48, 39) |
  | Precipitation (mm/yr) | 250, 500, 1000, 2000, 4000, 8000 | (140, 81, 10), (191, 129, 45), (223, 194, 125), (199, 220, 120), (127, 198, 78), (49, 163, 60), (0, 109, 44) |
  | Prosperity (index) | 20, 40, 60, 80 | (255, 255, 212), (254, 217, 142), (254, 153, 41), (217, 95, 14), (153, 52, 4) |
  | Supernatural (index) | 20, 40, 60, 80 | (254, 235, 226), (251, 180, 185), (247, 104, 161), (197, 27, 138), (122, 1, 119) |
- **Borders**, found by comparing each pixel with its left and upper neighbour: coastline
  in near-black (14, 20, 30); kingdom borders as a dotted red line (235, 28, 36): a 3 px dot on every point of a 6 px
  lattice, anchored to world pixels, that the border passes within 3 px of;
  county borders darken the pixel to 50 %, hamlet borders to 80 %. County and hamlet borders
  are dropped when their cells get small on screen. The borders are two layers: the main
  borders (the coastline and the kingdom borders) and the other borders (the county and hamlet
  borders).
- **Height mode**: a hypsometric tint, linear between stops at 0 m (72, 128, 76), 60 m
  (104, 152, 84), 180 m (150, 176, 98), 400 m (206, 194, 122), 700 m (182, 142, 94),
  1100 m (150, 120, 98), 1600 m (168, 160, 156), 2400 m (246, 246, 246); the sea from
  (84, 150, 200) at the shore to (22, 46, 100) at 1200 m depth.
- **Hillshade** (optional on any mode): from the height differences to the left and upper
  pixel, exaggerated 4 ×, lit from the north-west at 45°; the pixel is scaled by
  `1 + 1.25 · (shade − √½)`, clamped to [0.35, 1.45].
- **Rivers**: one line per segment (node to parent), skipping the stretch over the sea.
  Width in pixels `= scale · zoom · (0.45 + 3 · (flow / 100)^b)` with `b = 0.4`,
  `scale = 0.8`, and `zoom` = (2 km on screen in px) / 7 clamped to [0.45, 2.2]. Real
  rivers widen with about the square root of discharge (`b = 0.5`).
- **Lakes**: their polygons, filled, drawn together with the rivers.
- **Population** (optional on any mode): a dot for every 10 persons of a race in a hamlet,
  in the color of the race, for all races or for one. The persons of a hamlet are those of
  the city, town or village on it (society-generation.md section 5.2), so the layer takes
  the kingdoms in view to the Settled stage and a hamlet without a settlement has no dot.
  The dots of a settlement are spread over its whole hamlet. The places for a dot are a
  lattice over the world with a spacing of a ninth of the hamlet grid size (889 m), so a
  hamlet cell has 81 places, each moved up to 0.12 of the spacing off its point; a dot has a
  radius of 0.36 of the spacing. Ten persons per dot was chosen on 2026-12-12 so that the
  most populated hamlet is nearly full: of 12,264 settlements of 324 kingdoms (the 9 × 9
  around (0, 0) of four seeds) the largest is a capital of 724 persons on one hamlet cell,
  72 dots on 81 places; the median settlement holds 29 persons and 99 % less than 362. A
  hamlet of 810 persons per hamlet cell and more is full. A place `(i, j)` in a hamlet has
  the threshold `frac(0.7548776662 · i + 0.5698402910 · j)` (the R2 sequence, so the
  thresholds are spread evenly), and holds a dot of the first race of the settlement whose
  running sum of `persons / 10 / places of the hamlet` is above it, with the places of a
  hamlet its number of hamlet cells × 81. A tile so needs nothing of a hamlet beyond the
  place itself, a hamlet gets the dots of its persons to within one or two, and a race with
  fewer than 10 persons in a hamlet has a dot in some of its hamlets. A race is drawn in its
  first favourite color that no race before it in the list has taken; the five races that
  find none take crimson and four colors of the renderer. A dot of 3 px radius and more has
  a dark edge, and one below 0.7 px tints its pixel by its area.
- **Prospects**: only the ones on show (15.6). A diamond for a city Prospect, a dot for
  a town Prospect and a smaller dot for a village Prospect, with a dark edge, colored by class: Rich in gold (244, 196, 48),
  Average in silver (228, 231, 236), Poor in bronze (170, 104, 50). The capital of a
  kingdom, the seat of its ruling faction, is a larger diamond with a light ring
  (250, 247, 238) inside its dark edge, whatever its Prospect is for: the capital is a
  city (society-generation.md section 5.2).
- **Travel**: roads and river routes as lines; stretches shared by several links are drawn
  once. A sea stretch is a dotted line: a dot of `1.9 · zoom` px every `5.5 · zoom` px
  along it, with `zoom` = (2 km on screen in px) / 7 clamped to [0.6, 2.2]. The dots are
  counted from the start of the stretch on its first half and from its end on the second,
  so two lanes out of one port put their dots on the same points while they run together.

---

## 18. Order of work and pitfalls

### 18.1 Order of work

1. Hash, PRNG, simplex and Perlin noise, fBm (section 2). Test: the same inputs give the
   same outputs on every run.
2. One level: sites, `query`, Gabriel neighbours (section 3). Draw it; try jitter 0
   (squares) and warp on and off.
3. Three levels with ownership and nesting (section 4). Draw hamlet cells colored by their
   county and check that county borders follow hamlet borders.
4. Oceans (section 5). Draw ocean seeds, links and expansion separately; expect roughly a fifth of
   the map as sea at the defaults.
5. Mergers (section 6) and `cellAt` (section 7). Everything later only needs `cellAt`, the
   neighbour lists and the per-kingdom lists of county cells and hamlet cells.
6. Elevation types and the fields (sections 8, 9).
7. Rivers (section 10). Start with plain space colonization (pulls, step, kill, flow);
   add bridges and the kingdom border rule next, then cone, wander and main-stem dominance.
8. Height map (section 12). Start with the simple bed rise and steps 1, 3, 4, 5. Add the
   ridges, then levelling and the bed caps.
9. Biomes (section 13), lakes (section 11).
10. Resources, Prospects, travel (sections 14–16), in that order.
11. Wonders (section 20). The placing only needs the final biomes and the height map. What a
    wonder does to the households and the persons comes with those layers.
12. Potential population ([society-generation.md](society-generation.md) section 3). It
    needs the height map, the final biomes and resources, and the wonder, whose race it
    reads.

### 18.2 What gives the map its look

- **Jittered-grid Voronoi on three scales**, with the coast following the smallest,
  warped cells. This gives angular but irregular coastlines without any noise threshold.
- **Oceans from linked ocean seeds**: straight chains of county cells make elongated seas and straits
  rather than round blobs.
- **Rivers before height.** Space colonization gives evenly spread, tree-like drainage
  that fills every kingdom. A large influence radius (48 km by default) gives fewer,
  straighter rivers and a small one many independent branches; the cone stops branches
  hooking back and main-stem dominance removes short stubs.
- **The height map as an envelope over the rivers.** Valleys are exactly where the rivers are,
  and the per-type hillslope decides whether the land between them is a plain or a range.
- **Kingdoms as watersheds.** Rivers never cross kingdom land borders, and the border gets
  a ridge.

### 18.3 Pitfalls

- **Order independence.** Never draw per-cell random numbers from a shared stream. Where
  a sequence is needed, seed it from the cell and consume it in a fixed order (grid
  order for cells, key order for county cells, index order for nodes). Draw the random numbers
  even for items you then skip (see the lakes), or the stream shifts.
- **Lists must have a defined order.** "Pick 3 of the kingdom's county cells" depends on the order
  of the list. Sort or enumerate in grid order.
- **Ties.** Nearest-site ties, heap ties and equal scores need a fixed rule (smaller index
  or key, or a hash).
- **Ownership by site, classification by point.** A warped cell does not contain exactly
  the points nearest its site. Use the site for "which parent owns this cell" and
  `query` for "which cell is this point in". With nesting on, never ask for the county or
  kingdom of a point directly; go through the hamlet.
- **Mergers cross borders.** A county cell that merges into a neighbouring kingdom's county
  belongs to that kingdom. Always work with "county cells drawn in the kingdom", not "county
  cells owned by it".
- **Rivers over the sea.** River roots sit in the water; treat nodes over ocean as height 0,
  leave them out of the height map and hide them when drawing.
- **Halo.** Anything rasterised per kingdom (height map, travel costs) needs sources from
  beyond the kingdom or the seams show. 24 km is enough for the height map at the defaults.
- **Bit-exact reproduction** across machines additionally needs deterministic `exp`,
  `log`, `sin` and `cos` (given in Appendix A) and no
  `pow` in generation code. If you only need maps of the same kind, ignore this.

---

## 19. Races and potential population

Moved to [society-generation.md](society-generation.md): the races are its section 2 and
the potential population its section 3. The numbers 19.1 and 19.2 are 3.1 and 3.2 there,
and 19.3 is 3.4.

---

## 20. Wonders

Stage: Planned, as its first step. A wonder is a place that is worth a journey and is
remembered: a stone forest, a great falls, a ring of standing stones. A kingdom holds at
most one, and about every second kingdom holds one. The types, with their texts, are the
140 values of `WonderType` in the reference data; they are described one by one in
[wonders-adjusted-to-world-domain.md](wonders-adjusted-to-world-domain.md).

| Parameter | Default |
|---|---|
| Chance that a kingdom draws a wonder | 0.51 |
| Type spacing, in kingdoms | 4 |
| Race shift | 3 |
| Wealth factor | 1.5 |
| Resource amount | 0.5 |

### 20.1 What holds for a wonder

- **It fits in one hamlet**, a land hamlet of its kingdom. The hamlet is its identity.
- **It is told, not shaped.** The wonder is laid onto land that already fits it. It changes
  neither the height map, the rivers, the lakes, the biome nor the resources of its hamlet:
  a kingdom only gains. A fall, a pit or a tower of rock is in the description of the
  wonder and not in the height map, and water of its own (a pool, a brine pan) is not a
  lake of the map.
- **It is not a Prospect.** A hamlet can hold a wonder and a Prospect. The Prospect score
  does not read the wonder.
- **It reads its own kingdom only**, and of the land around it only what is Sited: the
  elevation and the bedrock of the neighbouring counties. So it does not depend on the
  order the kingdoms are generated in.
- **It reads the final form**: the final biome of each hamlet and its mean height. The
  wonder is placed before the races, the Prospects and the factions of the kingdom, so
  they can read it. Of these only the races do (20.5).

### 20.2 What a type needs of a hamlet

Every type has a site: a list of needs. A hamlet fits when it meets every need of the
site, or every need of the other site of the type where it has one ("a coastal hamlet or a
`river`"). The needs, with the values they are read from:

| Need | Read from |
|---|---|
| Bedrock is one of a list, or none of a list | the bedrock of the county (14.1) |
| Elevation is one of a list | the elevation type of the county |
| Biome is one of a list, or none of a list | the final biome of the hamlet (13) |
| Coastal, or not coastal | one of the cells of the hamlet has a neighbour across the coast |
| `harbour`, `lake` | the water site of the hamlet (14.1) |
| `river` at least a number, or below a number, or none | `river` of the water site, in hamlets drained: any river is above 0, 8 is navigable, 80 a large river |
| `mouth` at least a number | `mouth` of the water site |
| Supernatural power above 0, above a half, or 1 | `power` of 14.1: 0 up to a Supernatural of 60, 1 from 90 |
| Prosperity below 0.4, or above 0.6 | the Prosperity field at the site of the hamlet, 0 to 1 |
| The county borders a land county with one of a list of elevations, or with none of them, or on a bedrock | the counties of the cells around the county cells of the county |
| A tropical highland | at least 18 °C at sea level and the temperate belt at its height, as in 14.2 |
| Relief: highest, steepest, summit or pass | the mean heights of the hamlet and of its neighbouring land hamlets |

The relief:

- **Summit**: the hamlet is higher than every neighbouring land hamlet of the kingdom, and
  it has one.
- **Pass**: two neighbouring land hamlets of the kingdom are higher than the hamlet and lie
  on opposite sides of it: the directions from the site of the hamlet to their sites differ
  by more than 120°.
- **Highest** and **steepest** are no needs. They say which of the fitting hamlets is taken
  (20.3): the highest, or the one that stands highest over its lowest neighbour, where a
  neighbouring ocean hamlet lies at 0.
- A type with a relief only takes hamlets that touch no land of another kingdom: the
  heights across the border are not known when the kingdom is planned, and the border
  carries a ridge.

A magical type needs the Supernatural power, and no other type does. The six forests of
"a forest" are the Boreal forest, the three temperate forests and the two tropical ones.

### 20.3 Whether, which type and where

```
rng = sfc32(hash4(seed, 0x10d1, kingdom i, kingdom j));  uChance = rng();  uType = rng()
if uChance ≥ chance:  the kingdom holds no wonder

allowed(type) = (i + a) mod n = 0 and (j + b) mod n = 0        # n = the type spacing
                a = hash4(seed, 0x10d2, type index, 0) mod n
                b = hash4(seed, 0x10d2, type index, 1) mod n

candidates = the types that are allowed in the kingdom and fit at least one of its land hamlets,
             in the order of the reference data
if there is none:  the kingdom holds no wonder
type   = the candidate whose running sum of weights passes uType · the sum of the weights
hamlet = of the hamlets that fit the type: the highest or the steepest where the type says so,
         then the lowest hash4(seed, 0x10d3, hamlet i, hamlet j), then the lowest hamlet key
```

- **The weight** of a type is that of its rarity: 3 for an uncommon type, 1 for a rare one.
  With one wonder for every second kingdom no type has a frequency of its own, so the
  rarity only says how often a type is taken where it fits beside others. No type is common.
- **The type spacing** keeps two wonders of one type apart without a kingdom reading
  another: a type is allowed in one kingdom of every square of `n` by `n` kingdoms, so two
  of one type lie `n` kingdoms apart or more in i or in j, with `n` − 1 kingdoms or more
  between them. With the default of 4 a
  kingdom has 8.75 types to choose from in the mean, and a spacing of 1 allows every type
  everywhere.
- **Measured** (2026-12-12, 511 kingdoms with land: 16 × 16 kingdoms around (0, 0) of the
  seeds `cellgen` and `atlas`, with a chance of 1): 98.6 % of the kingdoms find a type that
  fits. So a chance of 0.51 gives one wonder for every second kingdom with land. Of the 504
  wonders 246 were natural and uncommon, 101 natural and rare, 98 ancient and uncommon, 34
  ancient and rare, 11 magical and uncommon and 14 magical and rare: one wonder in twenty
  is magical.

### 20.4 The wonder

- **The spot** is the site of the hamlet. Where that lies outside the hamlet (warp), in a
  lake or within a quarter of a hamlet of the spot a Prospect of the hamlet would have
  (15.1), it is the first of these that does not: the sites of the member cells in key
  order, then the points a quarter, a half and three quarters of a hamlet from each of
  them in the directions E, S, W, N, SE, SW, NW, NE. If none fits, the site.
- **The variants.** A type has a few variant slots, each with a list of options: the
  stone, the count, the tale. A wonder draws one option for each slot from
  `sfc32(hash4(seed, 0x10d4, hamlet i, hamlet j))`, one number per slot in the order of the
  slots: option `floor(u · the number of options)`. So two wonders of one type differ.
- **The texts** of a wonder are those of its type: what one sees and what people tell.
  The lore names no race. A name of its own for a wonder is not generated yet.

### 20.5 What a wonder does

A type does one or more of these. The numbers are parameters.

- **A resource.** The wonder gives its hamlet a resource, with a variant where the list of
  resources has a fitting one, at the resource amount (0.5). It is the wonder's own: the
  resources of the hamlet, estimated and final, are not changed, and nothing that reads
  them reads the wonder. Where the Supernatural power of the hamlet is above 0, two types
  give an arcane material: the Sky crater star metal in place of its iron ore, and the
  Great bones dragonbone. Elsewhere the Great bones gives no resource.
- **Wealth.** More households are well off in a settlement of the kingdom that stands in
  the hamlet of the wonder or in a neighbouring hamlet: the wealth weights of Comfortable
  and Rich are multiplied by the wealth factor (1.5) for its households of no faction
  ([society-generation.md](society-generation.md) section 6). It does not cross a kingdom
  border.
- **An ability.** The persons of the settlements in the county of the wonder have an
  ability one higher, or one lower, fully grown; one type, the Sorcerer's waste, moves two
  (society-generation.md section 10).
- **A race.** 39 types favour one of the less well represented races. Its weight is
  multiplied by the race shift (3) on the land hamlets of the county of the wonder, and it
  takes the last minority place of the kingdom where it can (society-generation.md
  sections 3.2 and 3.3). Measured on the kingdoms of 20.3: the favoured race became a race
  of its kingdom for 134 of 137 such wonders.
- **A quest.** A sentence of what a quest could be about. Quest lines are a later feature,
  and nothing reads it.

Two rules of the society also read the wonder, whatever its type: a belief that began in
the kingdom has its holy place at the wonder (society-generation.md section 11.4), and the
type of the wonder can be the figure of the coat of arms of the kingdom
(society-generation.md section 4.11).

A wonder with no settlement in reach raises no wealth, and one with no person in its
county moves no ability.

---

## Appendix A. Exact generators

Sections 2.2 and 2.3 are enough for maps of the same kind. To reproduce a given seed
exactly you also need the following, bit for bit. All integer arithmetic is 32-bit with
wrap-around; `>>>` is an unsigned shift; `imul` is 32-bit multiplication.

```
hashString(str):                        # seed text → uint32 (xmur3)
    h = 1779033703 XOR len(str)
    for each UTF-16 code unit c of str:
        h = imul(h XOR c, 3432918353)
        h = (h << 13) | (h >>> 19)
    h = imul(h XOR (h >>> 16), 2246822507)
    h = imul(h XOR (h >>> 13), 3266489909)
    return (h XOR (h >>> 16)) as uint32

splitmix32(seed):                       # returns a generator of uint32
    s = seed
    next():
        s = s + 0x9e3779b9
        z = s
        z = imul(z XOR (z >>> 16), 0x85ebca6b)
        z = imul(z XOR (z >>> 13), 0xc2b2ae35)
        return (z XOR (z >>> 16)) as uint32

sfc32(seed):                            # returns a generator of floats in [0, 1)
    sm = splitmix32(seed);  a = sm(); b = sm(); c = sm(); d = sm()
    next():
        t = a + b + d
        d = d + 1
        a = b XOR (b >>> 9)
        b = c + (c << 3)
        c = (c << 21) | (c >>> 11)
        c = c + t
        return (t as uint32) / 2³²
    call next() 12 times and discard the results
    return next
```

Simplex noise, with `F = (√3 − 1)/2`, `G = (3 − √3)/6` and the 12 gradients
`gradient[n] = (cos(n·30°), sin(n·30°))`, n = 0 … 11:

```
simplex2(seed, x, y):
    s = (x + y)·F;  i = floor(x + s);  j = floor(y + s)
    t = (i + j)·G;  x0 = x − (i − t);  y0 = y − (j − t)
    (i1, j1) = x0 > y0 ? (1, 0) : (0, 1)
    x1 = x0 − i1 + G;      y1 = y0 − j1 + G
    x2 = x0 − 1 + 2G;      y2 = y0 − 1 + 2G
    n = 0
    for (cx, cy, dx, dy) in [(i, j, x0, y0), (i + i1, j + j1, x1, y1), (i + 1, j + 1, x2, y2)]:
        w = 0.5 − dx² − dy²
        if w > 0:
            g = gradient[pcg3(cx, cy, seed) mod 12]
            n += w⁴ · (g.x·dx + g.y·dy)
    return 99.204 · n

perlin2(seed, x, y):
    i = floor(x);  j = floor(y);  fx = x − i;  fy = y − j
    u = fade(fx);  v = fade(fy)                  # fade(t) = t³(t(6t − 15) + 10)
    n00 = g(i, j)·(fx, fy);          n10 = g(i+1, j)·(fx − 1, fy)
    n01 = g(i, j+1)·(fx, fy − 1);    n11 = g(i+1, j+1)·(fx − 1, fy − 1)
                                     # g(a, b) = gradient[pcg3(a, b, seed) mod 12]
    a = n00 + u·(n10 − n00);  b = n01 + u·(n11 − n01)
    return √2 · (a + v·(b − a))
```

`pcg3(a, b, c) mod 12` uses the unsigned 32-bit result. Further details that matter only
for bit-exact output:

- The 12 gradients are literal constants built from `0`, `±0.5`, `±0.8660254037844387`
  and `±1`, not computed with `cos` and `sin` at run time.
- `w⁴` is computed as `(w·w)·(w·w)`.
- Divisions by a size are done as multiplication by a stored reciprocal: `inv = 1/size`,
  then `x·inv` and `warpFreq·inv` in the level query; `f = 1/featureSize`, then `x·f` in
  the fields.
- The octave count of fBm and ridged noise is `max(1, floor(octaves))`. A level clamps
  jitter to [0, 1] and warp to at least 0.
- The seed text is trimmed of surrounding white space before it is parsed or hashed.
- Random unit vectors (rivers, lake axis) come from rejection sampling: draw
  `x = 2·rng() − 1`, `y = 2·rng() − 1` until `d = x² + y²` satisfies `d ≤ 1` and
  `d > 10⁻¹²` (rivers) or `d > 10⁻⁶` (lake axis), then divide by `√d`.

**Deterministic `exp`, `ln`, `sin`, `cos`.** Platform maths functions may differ in the
last bit between machines, so the generation uses its own, built
from `+ − × ÷`, rounding and the float's bit pattern only. Everything else in generation
uses `+ − × ÷ √` and comparisons. They are used in five places: `exp` and `ln` for the
log-scaled precipitation field, `exp` for the distribution of a field (9.1), `ln` for the
`ideal` term of the central places (15.2),
`cos` and `sin` for the 64 lake ray directions, and `sin(2π/64)` for the lake area.

```
exp(x):   k = round(x / ln2);  r = x − k·0.6931471803691238 − k·1.9082149292705877e−10
          s = 1;  for n = 16 down to 1:  s = 1 + r·s / n
          return s · 2^k                               # 2^k built from the exponent bits

ln(x):    split x = m · 2^e with m in [1, 2);  if m > √2:  m = m/2, e = e + 1
          s = (m − 1)/(m + 1);  t = 0
          for n = 25, 23, …, 1:  t = 1/n + s²·t
          return 2·s·t + e · 0.6931471805599453

sin(x), cos(x):
          x = x − 2π·round(x / 2π);  q = round(x / (π/2));  r = x − q·(π/2)
          sinP(r) = r·t  with t = 1;  for n = 17, 15, …, 3:  t = 1 − r²/(n(n − 1)) · t
          cosP(r) = t    with t = 1;  for n = 18, 16, …, 2:  t = 1 − r²/(n(n − 1)) · t
          q mod 4 = 0, 1, 2, 3 →  sin = sinP, cosP, −sinP, −cosP;  cos = cosP, −sinP, −cosP, sinP
```

### Purpose numbers

Every purpose number of the generation. Each belongs to one rule only, also where two rules
hash cells of different levels. A new rule takes a number that is not in this list and is
added to it. "sfc32" marks a number whose hash seeds a sequence; the others give one value
per cell. The last six rows are the numbers of society-generation.md.

| Purpose | Rule | Hashed over | Section |
|---|---|---|---|
| 0x3a01, 0x3a02 | The x and the y of the site of a cell, with the seed of its level | a cell of the level | 3 |
| 0x0c01 | The elevation type of a county cell | county cell | 8 |
| 0x0c02 | The bedrock of a county cell | county cell | 14.1 |
| 0x5e01 | The ocean seeds of a kingdom (sfc32) | kingdom | 5.1 |
| 0x5e03 | One link of an ocean seed | county cell | 5.2 |
| 0x5e05 | Two links of an ocean seed | county cell | 5.2 |
| 0x5e10 + p | The neighbours an ocean county cell converts in pass p | county cell | 5.3 |
| 0x5e02 | The county mergers of a kingdom (sfc32) | kingdom | 6.1 |
| 0x5e04 | The hamlet mergers of a county cell (sfc32) | county cell | 6.3 |
| 0x7e01 | The attractors of a kingdom (sfc32) | kingdom | 10.1 |
| 0x7e04 | The attractors of a hamlet cell in a river-poor flat county | hamlet cell | 10.1 |
| 0x7e02 | The growth of the rivers of a kingdom (sfc32) | kingdom | 10.3 |
| 0x1a01 | The placement of the lakes of a kingdom (sfc32) | kingdom | 11 |
| 0x1a02 | The shape of a lake (sfc32) | hamlet and lake number | 11 |
| 0x7e11 | The relief seed | (0, 0) | 12.1 |
| 0x7e12 | The noise seed of the detail | (0, 0) | 12.5 |
| 0xb101 | A volcano | hamlet | 13.2 |
| 0xf10a, 0xfa0a | How many kinds of flora, of fauna | hamlet | 13.4 |
| 0xf10000 + k, 0xfa0000 + k | The key of kind k of the flora, of the fauna | hamlet | 13.4 |
| 0x5e100 + n | The gate of crop n | county | 14.2, Appendix B |
| 0x5e200 + resource index | The pick of a variant name | hamlet | Appendix D |
| 0x5e301, 0x5e302 | The county gate of the playa salt, of the rock salt | county | Appendix D.2 |
| 0x5e303, 0x5e304 | The fur gate of a county in the tropical belt, elsewhere | county | Appendix D.1 |
| 0x5e305 | The fur gate of an ocean hamlet | hamlet | Appendix D.3 |
| 0x5e400 + kind, 0x5e800 + kind | A deposit kind is present, its richness | hamlet | 14.4 |
| 0x10c1 | Ties among the Prospects for cities and towns | hamlet | 15.5 |
| 0x10c2 | Ties among the Prospects for villages | hamlet | 15.7 |
| 0x10d1 | Whether a kingdom holds a wonder, and its type (sfc32) | kingdom | 20.3 |
| 0x10d2 | The offset of a type of wonder: the kingdoms it is allowed in | (type index, 0) and (type index, 1) | 20.3 |
| 0x10d3 | Ties among the hamlets that fit a type of wonder | hamlet | 20.3 |
| 0x10d4 | The variants of a wonder (sfc32) | hamlet | 20.4 |
| 0x4a01 to 0x4a03 | The races of a kingdom and of a settlement | | society 3.3, 5.1 |
| 0x4b01 to 0x4b08 | The factions, their colors and the name of a kingdom | | society 4 |
| 0x4c01 | The name of a settlement | | society 5.3 |
| 0x5001 | The coat of arms of a kingdom (sfc32) | kingdom | society 4.11 |
| 0x4d01 to 0x4d03 | The households | | society 6 |
| 0x4e01 to 0x4e09 | The persons, their looks and their stats | | society 7, 9.7, 10 |
| 0x4f01, 0x4f03 to 0x4f08 | The beliefs: the beliefs of a square, their names, their shares, the belief of a faction, a household and a person, and the order of the aspects (which squares each is allowed in) | | society 11 |

Until 2026-12-08 the bedrock, the two salt gates, the two fur gates, the fur gate of an ocean
hamlet and the pick of a variant name used the numbers of the ocean and merger steps (0x5e01
to 0x5e05 and 0x5e10 + resource index). They have numbers of their own since, so the land of
a seed is what it was and its bedrock and resources are not.

---

## Appendix B. Crop tables

Columns: the temperature trapezoid over the growing-season temperature and the water
trapezoid over the yearly water (absolute min / optimum min / optimum max / absolute max);
the farmland factor by elevation type (flat / lowland / hills / mountains); limits on the yearly
mean temperature; whether it is a tree crop; a requirement (river, coast or tropical
highland); the gate (share of counties where the crop grows at all); and the yield factor `k`
(1 when blank). Section 14.2 gives the scoring.

Crops are numbered 0 … 107 in the order listed here (grain first, dyes last). A gated
crop number `n` grows in county `(i, j)` when
`toUnit(hash4(seed, 0x5e100 + n, i, j)) < gate · boost` (`boost` = 1 for silk, which is
a fibre; the prosperity boost for spices, stimulants and dyes).

**Grain**

| Crop | Temperature °C | Water mm | Farmland F/L/H/M | min T | max T | Tree | Needs | Gate | k |
|---|---|---|---|---|---|---|---|---|---|
| bread wheat | 5 / 15 / 23 / 27 | 300 / 750 / 900 / 1600 | 1 / 1 / 0.6 / 0.3 |  |  |  |  |  |  |
| durum wheat | 6 / 17 / 25 / 30 | 400 / 500 / 700 / 800 | 1 / 1 / 0.6 / 0.3 | 9 |  |  |  |  |  |
| barley | 2 / 15 / 20 / 40 | 200 / 500 / 1000 / 2000 | 1 / 1 / 0.6 / 0.3 |  |  |  |  |  | 0.85 |
| rye | 3 / 15 / 20 / 31 | 400 / 600 / 1000 / 2000 | 1 / 1 / 0.6 / 0.3 |  | 12 |  |  |  | 0.8 |
| oats | 5 / 16 / 20 / 30 | 250 / 600 / 1000 / 1500 | 1 / 1 / 0.6 / 0.3 |  | 13 |  |  |  | 0.8 |
| paddy rice | 10 / 20 / 30 / 36 | 1000 / 1500 / 2000 / 4000 | 1 / 1 / 0.35 / 0 | 12 |  |  |  |  |  |
| maize | 10 / 18 / 33 / 47 | 400 / 600 / 1200 / 1800 | 1 / 1 / 0.6 / 0.3 | 9 |  |  |  |  |  |
| sorghum | 8 / 22 / 35 / 40 | 300 / 400 / 600 / 700 | 1 / 1 / 0.6 / 0.3 | 16 |  |  |  |  | 0.6 |
| pearl millet | 12 / 25 / 35 / 40 | 200 / 400 / 900 / 1700 | 1 / 1 / 0.6 / 0.3 | 18 |  |  |  |  | 0.5 |
| finger millet | 8 / 18 / 30 / 35 | 300 / 500 / 1100 / 4300 | 0.4 / 0.6 / 1 / 0.9 | 14 |  |  |  |  | 0.6 |
| proso millet | 15 / 20 / 32 / 45 | 200 / 500 / 750 / 1000 | 1 / 1 / 0.6 / 0.3 |  | 16 |  |  |  | 0.6 |
| buckwheat | 7 / 17 / 27 / 40 | 400 / 700 / 1000 / 1300 | 0.6 / 0.85 / 1 / 0.6 |  | 12 |  |  |  | 0.6 |
| fonio | 18 / 22 / 27 / 31 | 400 / 900 / 1600 / 2800 | 1 / 1 / 0.6 / 0.3 | 20 |  |  |  |  | 0.4 |
| teff | 2 / 22 / 28 / 30 | 300 / 600 / 1200 / 2500 | 0.4 / 0.6 / 1 / 0.9 |  |  |  | highland |  | 0.6 |
| quinoa | 2 / 14 / 18 / 35 | 250 / 500 / 1000 / 2600 | 0.4 / 0.6 / 1 / 0.9 |  |  |  | highland |  | 0.6 |

**Produce**

| Crop | Temperature °C | Water mm | Farmland F/L/H/M | min T | max T | Tree | Needs | Gate | k |
|---|---|---|---|---|---|---|---|---|---|
| potato | 7 / 15 / 25 / 30 | 250 / 500 / 800 / 2000 | 0.8 / 1 / 1 / 0.7 |  | 17 |  |  |  |  |
| cassava | 10 / 20 / 29 / 35 | 500 / 1000 / 1500 / 5000 | 1 / 1 / 0.6 / 0.3 | 18 |  |  |  |  |  |
| sweet potato | 10 / 18 / 28 / 38 | 350 / 750 / 2000 / 5000 | 1 / 1 / 0.6 / 0.3 | 15 |  |  |  |  |  |
| greater yam | 14 / 20 / 32 / 40 | 700 / 1200 / 4000 / 8000 | 1 / 1 / 0.6 / 0.3 | 20 |  |  |  |  |  |
| taro | 10 / 21 / 28 / 35 | 1000 / 1800 / 2700 / 4100 | 1 / 1 / 0.35 / 0 | 19 |  |  |  |  |  |
| banana and plantain | 12 / 23 / 33 / 42 | 650 / 1200 / 3600 / 5000 | 1 / 1 / 0.6 / 0.3 | 20 |  | yes |  |  | 0.6 |
| sago palm | 18 / 25 / 36 / 40 | 2100 / 3000 / 4500 / 5800 | 1 / 1 / 0 / 0 | 23 |  | yes |  |  | 0.6 |
| faba bean | 5 / 18 / 28 / 32 | 250 / 650 / 1000 / 2600 | 1 / 1 / 0.6 / 0.3 |  | 16 |  |  |  |  |
| pea | 4 / 10 / 24 / 30 | 350 / 800 / 1200 / 2500 | 1 / 1 / 0.6 / 0.3 |  | 14 |  |  |  |  |
| lentil | 5 / 15 / 29 / 32 | 250 / 600 / 1000 / 2500 | 1 / 1 / 0.6 / 0.3 | 8 | 19 |  |  |  |  |
| chickpea | 7 / 15 / 29 / 35 | 300 / 600 / 1000 / 1800 | 1 / 1 / 0.6 / 0.3 | 10 |  |  |  |  |  |
| common bean | 7 / 16 / 25 / 32 | 300 / 500 / 2000 / 4300 | 1 / 1 / 0.6 / 0.3 | 10 |  |  |  |  |  |
| cowpea | 15 / 25 / 35 / 40 | 300 / 500 / 1500 / 4100 | 1 / 1 / 0.6 / 0.3 | 19 |  |  |  |  |  |
| cabbage and kale | 5 / 10 / 25 / 30 | 450 / 600 / 1100 / 1900 | 1 / 1 / 0.6 / 0.3 |  | 15 |  |  |  |  |
| onion and alliums | 4 / 12 / 25 / 30 | 300 / 350 / 600 / 2800 | 1 / 1 / 0.6 / 0.3 |  |  |  |  |  | 0.8 |
| carrot and root vegetables | 3 / 15 / 24 / 30 | 400 / 600 / 1200 / 4000 | 1 / 1 / 0.6 / 0.3 |  | 16 |  |  |  |  |
| melons | 15 / 20 / 35 / 40 | 400 / 500 / 700 / 1800 | 1 / 1 / 0.6 / 0.3 | 14 |  |  |  |  | 0.8 |
| enset | 8 / 16 / 24 / 30 | 900 / 1100 / 1500 / 1700 | 0.4 / 0.6 / 1 / 0.9 |  |  | yes | highland |  |  |

**Orchard**

| Crop | Temperature °C | Water mm | Farmland F/L/H/M | min T | max T | Tree | Needs | Gate | k |
|---|---|---|---|---|---|---|---|---|---|
| olive | 5 / 20 / 34 / 40 | 200 / 400 / 700 / 1200 | 0.6 / 0.85 / 1 / 0.6 | 12 | 21 | yes |  |  |  |
| grape | 10 / 18 / 30 / 38 | 400 / 700 / 850 / 1200 | 0.6 / 0.85 / 1 / 0.6 | 9 | 20 | yes |  |  |  |
| date palm | 10 / 26 / 45 / 52 | 100 / 200 / 300 / 400 | 1 / 1 / 0.35 / 0 | 19 |  | yes | river |  |  |
| fig | 4 / 16 / 26 / 38 | 300 / 700 / 1500 / 2700 | 1 / 1 / 0.6 / 0.3 | 11 |  | yes |  |  | 0.8 |
| pomegranate | 8 / 23 / 32 / 40 | 400 / 900 / 1200 / 4200 | 1 / 1 / 0.6 / 0.3 | 13 |  | yes |  |  | 0.8 |
| almond | 10 / 12 / 35 / 40 | 250 / 600 / 900 / 1500 | 0.6 / 0.85 / 1 / 0.6 | 11 | 21 | yes |  |  | 0.8 |
| pistachio | 12 / 25 / 35 / 40 | 250 / 400 / 700 / 1100 | 0.6 / 0.85 / 1 / 0.6 | 13 | 22 | yes |  |  | 0.7 |
| apple | 8 / 14 / 27 / 33 | 500 / 700 / 2500 / 3200 | 0.6 / 0.85 / 1 / 0.6 | 5 | 15 | yes |  |  |  |
| pear | 10 / 20 / 35 / 37 | 400 / 600 / 900 / 2100 | 0.6 / 0.85 / 1 / 0.6 | 6 | 16 | yes |  |  | 0.8 |
| peach and stone fruit | 7 / 20 / 33 / 35 | 750 / 900 / 1100 / 1600 | 1 / 1 / 0.6 / 0.3 | 10 | 19 | yes |  |  | 0.9 |
| citrus | 13 / 20 / 30 / 38 | 450 / 1200 / 2000 / 2700 | 1 / 1 / 0.6 / 0.3 | 16 |  | yes |  |  |  |
| walnut | 7 / 15 / 30 / 40 | 400 / 800 / 1700 / 2200 | 0.6 / 0.85 / 1 / 0.6 | 7 | 17 | yes |  |  | 0.8 |
| sweet chestnut | 7 / 15 / 25 / 30 | 500 / 900 / 1300 / 1600 | 0.6 / 0.85 / 1 / 0.6 | 8 | 16 | yes |  |  | 0.8 |
| hazel | 5 / 10 / 24 / 35 | 600 / 900 / 1100 / 1400 | 1 / 1 / 0.6 / 0.3 | 4 | 14 | yes |  |  | 0.6 |
| coconut | 14 / 22 / 34 / 38 | 650 / 1200 / 2400 / 4000 | 1 / 1 / 0.6 / 0.3 | 22 |  | yes | coast |  |  |
| oil palm | 12 / 20 / 35 / 38 | 1000 / 1500 / 3000 / 8000 | 1 / 1 / 0.35 / 0 | 23 |  | yes |  |  |  |
| mango | 8 / 24 / 30 / 48 | 300 / 600 / 1500 / 2600 | 1 / 1 / 0.6 / 0.3 | 20 |  | yes |  |  | 0.8 |
| cashew | 5 / 15 / 35 / 46 | 400 / 750 / 1600 / 4000 | 1 / 1 / 0.6 / 0.3 | 21 |  | yes |  |  | 0.7 |
| shea | 18 / 24 / 38 / 43 | 300 / 500 / 1000 / 1800 | 1 / 1 / 0.6 / 0.3 | 23 |  | yes |  |  | 0.7 |
| baobab | 14 / 26 / 36 / 42 | 250 / 600 / 1500 / 4200 | 1 / 1 / 0.6 / 0.3 | 23 |  | yes |  |  | 0.5 |
| tamarind | 12 / 20 / 35 / 45 | 300 / 800 / 3000 / 4500 | 1 / 1 / 0.6 / 0.3 | 21 |  | yes |  |  | 0.6 |
| breadfruit | 16 / 21 / 33 / 40 | 1000 / 1500 / 3000 / 3500 | 1 / 1 / 0.6 / 0.3 | 23 |  | yes |  |  | 0.8 |
| Brazil nut | 12 / 20 / 36 / 40 | 1400 / 2400 / 2800 / 3500 | 1 / 1 / 0.35 / 0 | 23 |  | yes |  |  | 0.7 |
| avocado | 10 / 14 / 40 / 45 | 300 / 500 / 2000 / 2500 | 0.4 / 0.6 / 1 / 0.9 |  |  | yes | highland |  | 0.8 |
| sunflower | 5 / 17 / 34 / 45 | 300 / 600 / 1000 / 1600 | 1 / 1 / 0.6 / 0.3 | 6 | 17 |  |  |  | 0.6 |
| rapeseed | 5 / 15 / 25 / 41 | 400 / 500 / 1000 / 2800 | 1 / 1 / 0.6 / 0.3 |  | 13 |  |  |  | 0.6 |
| sesame | 10 / 20 / 30 / 40 | 300 / 500 / 1000 / 1500 | 1 / 1 / 0.6 / 0.3 | 17 |  |  |  |  | 0.6 |
| groundnut | 10 / 22 / 32 / 45 | 400 / 600 / 1500 / 4000 | 1 / 1 / 0.6 / 0.3 | 18 |  |  |  |  | 0.6 |
| soybean | 10 / 20 / 33 / 38 | 450 / 600 / 1500 / 1800 | 1 / 1 / 0.6 / 0.3 | 10 | 19 |  |  |  | 0.6 |

**Fibre**

| Crop | Temperature °C | Water mm | Farmland F/L/H/M | min T | max T | Tree | Needs | Gate | k |
|---|---|---|---|---|---|---|---|---|---|
| flax | 5 / 16 / 24 / 30 | 250 / 500 / 800 / 1300 | 1 / 1 / 0.6 / 0.3 |  | 13 |  |  |  |  |
| hemp | 6 / 15 / 28 / 32 | 350 / 600 / 1200 / 4000 | 1 / 1 / 0.6 / 0.3 | 5 | 17 |  |  |  |  |
| cotton | 15 / 22 / 36 / 42 | 450 / 750 / 1200 / 1500 | 1 / 1 / 0.6 / 0.3 | 17 |  |  |  |  |  |
| jute | 13 / 20 / 37 / 45 | 900 / 1500 / 3000 / 3600 | 1 / 1 / 0.35 / 0 | 21 |  |  | river |  |  |
| ramie | 10 / 17 / 27 / 34 | 1000 / 1500 / 2500 / 4000 | 1 / 1 / 0.6 / 0.3 | 14 |  |  |  |  | 0.8 |
| kenaf | 10 / 15 / 28 / 35 | 450 / 600 / 2000 / 3000 | 1 / 1 / 0.6 / 0.3 | 21 |  |  |  |  | 0.7 |
| sisal and agave | 10 / 15 / 27 / 45 | 500 / 900 / 1250 / 1800 | 0.6 / 0.85 / 1 / 0.6 | 18 |  | yes |  |  | 0.7 |
| abaca | 16 / 20 / 29 / 33 | 700 / 1800 / 3000 / 4400 | 1 / 1 / 0.6 / 0.3 | 23 |  | yes |  |  | 0.7 |
| esparto grass | 3 / 15 / 25 / 35 | 100 / 200 / 500 / 600 | 0.6 / 0.85 / 1 / 0.6 | 10 |  | yes |  |  | 0.5 |
| silk | 13 / 20 / 28 / 45 | 300 / 700 / 2500 / 5100 | 0.6 / 0.85 / 1 / 0.6 | 12 | 20 | yes |  | 0.2 |  |
| kapok | 12 / 17 / 38 / 40 | 750 / 1500 / 2500 / 3000 | 1 / 1 / 0.6 / 0.3 | 22 |  | yes |  |  | 0.5 |
| New Zealand flax | 9 / 13 / 25 / 30 | 1300 / 2000 / 3000 / 3800 | 1 / 1 / 0.6 / 0.3 | 8 | 15 | yes |  |  | 0.6 |
| nettle and lime-bast | 5 / 12 / 22 / 28 | 400 / 500 / 700 / 800 | 1 / 1 / 0.6 / 0.3 |  | 12 | yes |  |  | 0.35 |

**Spices & incense**

| Crop | Temperature °C | Water mm | Farmland F/L/H/M | min T | max T | Tree | Needs | Gate | k |
|---|---|---|---|---|---|---|---|---|---|
| black pepper | 10 / 22 / 35 / 40 | 2000 / 2500 / 4000 / 5500 | 1 / 1 / 0.6 / 0.3 | 22 |  | yes |  | 0.08 |  |
| clove | 20 / 24 / 34 / 38 | 1200 / 1500 / 3600 / 4000 | 1 / 1 / 0.35 / 0 | 24 |  | yes | coast | 0.06 |  |
| nutmeg and mace | 12 / 22 / 34 / 38 | 1200 / 1500 / 3500 / 4000 | 1 / 1 / 0.35 / 0 | 24 |  | yes | coast | 0.06 |  |
| cinnamon | 18 / 24 / 30 / 36 | 1200 / 2000 / 2600 / 3000 | 1 / 1 / 0.6 / 0.3 | 22 |  | yes |  | 0.08 |  |
| cardamom | 10 / 22 / 30 / 35 | 1500 / 3000 / 6000 / 7000 | 0.4 / 0.6 / 1 / 0.9 | 20 |  | yes |  | 0.1 |  |
| ginger | 13 / 19 / 29 / 35 | 700 / 1400 / 3000 / 4000 | 1 / 1 / 0.6 / 0.3 | 20 |  |  |  | 0.1 | 0.8 |
| turmeric | 18 / 20 / 28 / 32 | 800 / 1000 / 2000 / 3000 | 1 / 1 / 0.6 / 0.3 | 20 |  |  |  | 0.1 | 0.8 |
| vanilla | 10 / 21 / 30 / 33 | 1500 / 2000 / 2500 / 3000 | 1 / 1 / 0.35 / 0 | 22 |  | yes |  | 0.05 |  |
| chili pepper | 8 / 17 / 30 / 35 | 500 / 600 / 1250 / 1700 | 1 / 1 / 0.6 / 0.3 | 20 |  |  |  | 0.1 | 0.7 |
| myrrh | 18 / 23 / 33 / 40 | 250 / 400 / 800 / 1000 | 0.6 / 0.85 / 1 / 0.6 | 22 |  | yes |  | 0.1 |  |
| frankincense | 18 / 26 / 40 / 47 | 100 / 150 / 400 / 600 | 0 / 0.5 / 1 / 1 | 22 |  | yes |  | 0.1 |  |
| gum arabic | 14 / 24 / 32 / 48 | 200 / 300 / 800 / 2300 | 1 / 1 / 0.6 / 0.3 | 21 |  | yes |  | 0.12 | 0.7 |
| sandalwood | 10 / 22 / 30 / 38 | 450 / 800 / 1400 / 3000 | 0.6 / 0.85 / 1 / 0.6 | 21 |  | yes |  | 0.07 |  |
| rubber latex | 10 / 24 / 33 / 45 | 1200 / 2000 / 4000 / 6000 | 1 / 1 / 0.35 / 0 | 23 |  | yes |  | 0.07 | 0.7 |

**Stimulants & sugar**

| Crop | Temperature °C | Water mm | Farmland F/L/H/M | min T | max T | Tree | Needs | Gate | k |
|---|---|---|---|---|---|---|---|---|---|
| sugar cane | 15 / 24 / 37 / 41 | 1000 / 1500 / 2000 / 5000 | 1 / 1 / 0.35 / 0 | 20 |  |  |  | 0.2 |  |
| palm sugar and toddy | 16 / 24 / 32 / 36 | 700 / 1000 / 1500 / 4200 | 1 / 1 / 0.6 / 0.3 | 22 |  | yes |  | 0.12 | 0.5 |
| tea | 8 / 20 / 30 / 35 | 1000 / 1400 / 2000 / 5000 | 0 / 0.4 / 1 / 1 | 12 |  | yes |  | 0.15 |  |
| coffee | 10 / 14 / 28 / 34 | 750 / 1400 / 2300 / 4200 | 0 / 0.4 / 1 / 1 |  |  | yes | highland | 0.3 |  |
| cacao | 10 / 21 / 32 / 38 | 900 / 1200 / 3000 / 7600 | 1 / 1 / 0.35 / 0 | 22 |  | yes |  | 0.12 |  |
| kola nut | 10 / 21 / 30 / 35 | 1200 / 1400 / 2500 / 3500 | 1 / 1 / 0.35 / 0 | 23 |  | yes |  | 0.08 | 0.7 |
| betel nut | 7 / 16 / 33 / 39 | 750 / 1500 / 3000 / 5000 | 1 / 1 / 0.6 / 0.3 | 21 |  | yes |  | 0.1 | 0.7 |
| coca | 14 / 17 / 23 / 27 | 700 / 1000 / 2100 / 4000 | 0 / 0 / 0.8 / 1 |  |  | yes | highland | 0.15 | 0.8 |
| tobacco | 7 / 15 / 30 / 35 | 350 / 500 / 750 / 3000 | 1 / 1 / 0.6 / 0.3 | 11 |  |  |  | 0.12 | 0.8 |

**Dyes**

| Crop | Temperature °C | Water mm | Farmland F/L/H/M | min T | max T | Tree | Needs | Gate | k |
|---|---|---|---|---|---|---|---|---|---|
| woad | 5 / 14 / 22 / 28 | 450 / 600 / 1000 / 1500 | 1 / 1 / 0.6 / 0.3 |  | 14 |  |  | 0.12 | 0.7 |
| madder | 8 / 16 / 26 / 32 | 350 / 500 / 900 / 1300 | 1 / 1 / 0.6 / 0.3 | 9 | 19 |  |  | 0.12 | 0.7 |
| weld | 6 / 14 / 24 / 30 | 400 / 500 / 900 / 1200 | 1 / 1 / 0.6 / 0.3 | 7 | 17 |  |  | 0.1 | 0.5 |
| indigo | 7 / 22 / 28 / 32 | 640 / 1300 / 1700 / 3000 | 1 / 1 / 0.6 / 0.3 | 19 |  |  |  | 0.15 |  |
| safflower | 5 / 20 / 32 / 45 | 300 / 600 / 1000 / 1400 | 1 / 1 / 0.6 / 0.3 | 13 |  |  |  | 0.12 | 0.6 |
| henna | 13 / 19 / 27 / 33 | 250 / 500 / 1500 / 4200 | 1 / 1 / 0.6 / 0.3 | 20 |  | yes |  | 0.12 | 0.6 |
| annatto | 15 / 20 / 28 / 36 | 1250 / 1500 / 2000 / 2500 | 1 / 1 / 0.6 / 0.3 | 22 |  | yes |  | 0.1 | 0.6 |
| red dyewoods | 7 / 26 / 32 / 46 | 875 / 1000 / 1900 / 2800 | 1 / 1 / 0.6 / 0.3 | 22 |  | yes |  | 0.07 |  |
| lac | 12 / 22 / 32 / 40 | 700 / 1000 / 1800 / 2600 | 1 / 1 / 0.6 / 0.3 | 21 |  | yes |  | 0.1 | 0.7 |
| cochineal | 10 / 18 / 26 / 30 | 300 / 700 / 1300 / 1700 | 0.6 / 0.85 / 1 / 0.6 | 14 |  | yes |  | 0.06 |  |

---

## Appendix C. Factors by biome

Soil and tree ground are used by the crops (14.2); pasture, game, wood, fur, mounts, honey
and herb by the other potentials (Appendix D); "veg" is the travel slowdown of the
central-place graph (15.2); "road cost" is the biome factor of the travel grid (16.1).

| Biome | Soil | Tree ground | Pasture | Game | Wood | Fur | Mounts | Honey | Herb | Veg | Road cost |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Ocean | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | 1 |
| Ice & snow | 0 | 0 | 0 | 0.05 | 0 | 0.05 | 0.25 | 0 | 0 | 1.5 | 5 |
| Tundra | 0.3 | 0.2 | 0.25 | 0.3 | 0 | 0.5 | 0.3 | 0 | 0.15 | 1.1 | 1.6 |
| Cold steppe | 1 | 1 | 0.7 | 0.3 | 0.08 | 0.15 | 0.9 | 0.1 | 0.3 | 1 | 1.1 |
| Boreal forest | 0.55 | 1 | 0.25 | 0.7 | 1 | 0.85 | 0.25 | 0.2 | 0.4 | 1.3 | 1.4 |
| Cold desert | 1 | 1 | 0.2 | 0.1 | 0 | 0 | 0.5 | 0 | 0.1 | 1 | 3.5 |
| Temperate grassland | 1 | 1 | 1 | 0.4 | 0.1 | 0 | 0.9 | 0.2 | 0.4 | 1 | 1 |
| Woodland & shrubland | 1 | 1 | 0.7 | 0.45 | 0.4 | 0 | 0.3 | 0.3 | 0.8 | 1.1 | 1.1 |
| Temperate mixed forest | 1 | 1 | 0.6 | 0.8 | 1 | 0.3 | 0.15 | 0.2 | 0.6 | 1.3 | 1.3 |
| Temperate broadleaf forest | 1 | 1 | 0.6 | 0.8 | 1 | 0.1 | 0.15 | 0.3 | 0.6 | 1.3 | 1.3 |
| Temperate rain forest | 0.55 | 1 | 0.5 | 0.8 | 1 | 0.2 | 0 | 0.15 | 0.6 | 2 | 2 |
| Hot desert | 1 | 1 | 0.15 | 0.05 | 0 | 0 | 0.5 | 0 | 0.1 | 1.1 | 4 |
| Thorn scrub | 0.7 | 1 | 0.5 | 0.3 | 0.25 | 0.25 | 0.4 | 0.15 | 0.35 | 1.1 | 1.5 |
| Savanna | 0.6 | 1 | 0.8 | 0.6 | 0.35 | 0.4 | 0.3 | 0.2 | 0.4 | 1 | 1.05 |
| Tropical dry forest | 0.7 | 1 | 0.45 | 0.6 | 0.8 | 0.35 | 0.3 | 0.2 | 0.6 | 1.3 | 1.3 |
| Tropical rain forest | 0.4 | 1 | 0.15 | 0.6 | 1 | 0.35 | 0.25 | 0.15 | 0.8 | 2 | 2.2 |
| Mangrove | 0.3 | 0.4 | 0.1 | 0.4 | 0.5 | 0 | 0 | 0.1 | 0.3 | 2 | 3 |
| Volcano | 0.2 | 0.2 | 0 | 0.1 | 0 | 0 | 0 | 0 | 0.1 | 1.5 | 5 |

---

## Appendix D. Resource rules in full

Notation: `zt` = elevation type; *low* = flat or lowland, *high* = hills or mountains;
`river`, `mouth`, `lake`, `harbour`, `goldLoad`, `tinLoad` as in 14.1; `T` = temperature
after cooling, `T₀` = at sea level; `m` = aridity; *humid* = `m ≥ 2`; belts in the order
polar, subpolar, boreal, temperate, tropical. `put(resource, amount, variant)` keeps the
larger amount. `pick[a, b, …]` chooses one name by
`hash4(seed, 0x5e200 + resource index, hamlet i, hamlet j) mod count`, where the resource
index is its position in this list (from 0): grain, produce, orchard, livestock, fish, wild
food, timber, stone, clay, crystal, fibre, fuel, salt, iron ore, copper ore, tin,
silver & lead, gold, gems, spices, stimulants, furs, dyes, horses, reagents, herbs, arcane
materials.

The rules run in this order, because fuel reads the timber and livestock amounts: grain,
produce, orchard (crops) → livestock → fish → wild food → timber → stone → clay → crystal →
fibre (crops) → fuel → salt → metals → gems → spices, stimulants (crops) → honey → furs →
dyes → horses → reagents → herbs → arcane materials.

### D.1 Potentials

**Livestock.** Amount = `pasture · (1, 1, 0.9, 0.7 by elevation type)`, + 0.1 if `river ≥ 1`
and the belt is boreal or warmer. Variant, first match: mountains with `T < 5` and not
tundra → yak; mountains → goats (shrubland, thorn scrub) or alpine summer pasture; tundra
or boreal forest → herded reindeer; cold steppe or cold desert → sheep; grassland → pick[cattle,
sheep]; shrubland → goats in hills, else sheep; broadleaf → pick[pigs, cattle]; mixed
forest or temperate rain forest → pick[cattle, sheep]; hot desert or thorn scrub → goats;
dry forest → water buffalo on a floodplain, else cattle; rain forest or mangrove →
pick[pigs, poultry]; otherwise cattle.

**Fish.** All that apply are `put`:

- Coastal hamlet: mangrove → 0.9 "crabs, lobsters and shrimp"; else `mouth ≥ 2` and
  `T₀ < 10` → 1 in a harbour, else 0.85, "salmon runs"; else amount 0.6 in the polar belt,
  1 in a harbour, otherwise 0.8, with the variant by `T₀`: below 4 cod banks, below 11
  herring, below 18 pick[sardine and anchovy, oysters and mussels], else pick[reef fish
  and shellfish, tuna and large pelagics].
- `river > 0` outside the polar belt: 0.7 from 80, 0.6 from 8, 0.3 from 2, else 0.15.
  Variant: sturgeon (`river ≥ 80`, temperate or colder), pick[river fish, eels]
  (`river ≥ 8`, temperate), else river fish.
- Lake: `0.45 + 0.3 · clamp(lake area / 20 km²)`, "lake fish".

**Wild food.** Amount = `game`, + 0.15 with a lake or on a floodplain outside the polar
belt; on ice it is 0 unless coastal. Variant by biome: ice seals; tundra pick[caribou,
cloudberry and crowberry]; boreal forest pick[deer and elk, bilberry and blueberry, forest
mushrooms]; mixed forest pick[deer, wild boar, forest mushrooms]; broadleaf pick[deer,
wild boar, acorns]; temperate rain forest pick[deer, raspberry and bramble]; grassland
pick[bison and wild cattle, hares and rabbits]; cold steppe pick[antelope and gazelle,
upland game birds]; shrubland pick[upland game birds, wild herbs, hares and rabbits];
mangrove waterfowl; cold desert pick[hares and rabbits, upland game birds]; rain forest
and dry forest pick[wild boar, deer, wild herbs]; others antelope and gazelle. Overrides:
in mountains (not ice or tundra) wild sheep and ibex; otherwise with a lake in the
temperate belt waterfowl, in the tropical belt lotus.

**Timber.** Amount = `wood`. Grassland and cold steppe: + 0.2 if `river ≥ 1`, else + 0.07
in hills and mountains. Hot and cold desert: 0.3 if `river ≥ 2`, else 0. Tundra: 0.1 if
coastal, else 0. In mountains an amount above 0.6 is multiplied by 0.8. Listed only when
above 0. Variant:

- boreal forest: high → pick[larch, spruce]; else pick[Scots pine, spruce]
- mixed forest: mountains fir; hills pick[beech, spruce]; else pick[oak, Scots pine, lime]
- broadleaf: mountains cedar (`T ≥ 12`) or beech; hills pick[beech, oak]; else on a
  floodplain pick[oak, ash, elm], otherwise oak
- temperate rain forest: giant conifers
- shrubland: `T < 10` → juniper (high) or pick[oak, Scots pine, juniper]; else
  pick[cypress, Mediterranean pines] (high) or pick[cork oak, Mediterranean pines]
- dry forest: `P ≥ 1500` → pick[teak, sal]; else pick[teak, Spanish cedar, rosewood]
- rain forest: pick[mahogany, iroko, rosewood, ebony, mahogany, iroko]
- savanna: African mahogany if `river ≥ 1`, else thorn-scrub wood; thorn scrub:
  thorn-scrub wood; mangrove: mangrove timber; deserts: poplar; tundra and ice: driftwood
- grassland and cold steppe: willow and poplar if `river ≥ 1`, else juniper

**Clay** (not on ice). Amount = `(0.7, 0.6, 0.25, 0.1 by elevation type)`, + 0.3 if
`river ≥ 1` on low ground, + 0.1 on unconsolidated cover, × 0.3 on tundra. Variant, first
match: `m < 1` in the temperate or tropical belt → adobe and mud-brick earth; `river ≥ 1`
→ brick and pottery clay; mixed or broadleaf forest → wattle and daub; `m < 1` or
shrubland → rammed earth and cob; else brick and pottery clay.

**Fuel.** All that apply are `put`: `0.9 · timber` when timber > 0 (charcoal in mangrove;
pick[firewood, charcoal] when timber ≥ 0.7; else firewood); peat 0.6 on low ground that is
humid, `T < 10`, boreal or warmer; turf and sod on tundra, 0.35 on low ground, else 0.2;
dung fuel `0.35 · livestock` when livestock ≥ 0.15.

**Honey.** `put(stimulants, honey, "honey and beeswax")`.

**Furs & ivory.** Amount = `fur`. It counts only where the county passes its gate: in the
tropical belt `toUnit(hash4(seed, 0x5e303, county i, county j)) < 0.3 · boost`, elsewhere
`toUnit(hash4(seed, 0x5e304, county i, county j)) < 0.5 · boost`. Variant by biome: boreal forest →
pick[beaver, sable and marten] if `river ≥ 1`, else pick[sable and marten, squirrel,
ermine]; tundra → fox and Arctic fox, or on the coast pick[walrus, seals, fox and Arctic
fox] with + 0.15; ice → pick[walrus, seals, narwhal tusk] with amount 0.5 on the coast and
0 inland; mixed forest and temperate rain forest → bear (high), beaver (`river ≥ 1`), else
pick[squirrel, sable and marten]; broadleaf and cold steppe → fox and Arctic fox; savanna →
pick[elephant ivory, ostrich, big cats]; thorn scrub → ostrich; dry forest →
pick[elephant ivory, big cats]; rain forest → pick[exotic feathers, big cats, elephant
ivory]. A biome with none of these on a coast with `T₀ < 3` gives seals at 0.3.

**Dyes.** The dye crops, plus lichen dyes at 0.15 on tundra and in temperate rain forest,
plus the deposits murex and kermes below.

**Horses & pack animals.** Amount = `mounts · (1, 1, 0.7, 0.4 by elevation type)`; on ice
it is 0 unless coastal. Variant, first match: ice → sled dogs; tundra → pick[reindeer, sled
dogs]; boreal forest → reindeer; hot desert or thorn scrub → donkeys and mules (high) or
dromedary camel; cold desert → Bactrian camel; tropical highland in mountains → llama and
alpaca-like camelids, amount at least `0.5 · pasture`; high → donkeys and mules, amount at
least `0.3 · pasture`; tropical dry forest or tropical rain forest → elephants; else
horses.

**Herbs.** Amount = `herb`, + 0.15 in hills and mountains outside ice. Variant by biome: tundra pick[roseroot, Iceland moss]; boreal forest pick[bog myrtle,
Labrador tea, yarrow]; cold steppe pick[wormwood, liquorice, ephedra]; cold desert
ephedra; grassland pick[yarrow, chamomile, wormwood]; shrubland pick[sage, thyme and
rosemary, poppy]; mixed forest pick[hops, valerian, St John's wort]; broadleaf pick[hops,
foxglove, comfrey]; temperate rain forest pick[valerian, angelica]; hot desert and thorn
scrub pick[aloe, senna]; savanna pick[senna, devil's claw]; dry forest pick[neem, holy
basil]; rain forest pick[fever bark, ipecac, arrow-poison vine]; mangrove water hyssop.
Override: in mountains (not ice, tundra or a desert) pick[gentian, arnica]. The wild herbs of wild
food stay as they are: they are the herbs of the kitchen, and these are the herbs of the
healer, the brewer and the alchemist.

### D.2 Deposits

`#` is the kind number of the hash purpose (14.4). The chance is multiplied by the
prosperity boost of the resource (14.1): the full boost for silver & lead, gold, gems, furs
and dyes, a boost by the trade value for the others, and none for the arcane materials,
whose chance is multiplied by the supernatural power. "Rich" is the richness factor (1 when
blank). The amount a deposit gives is bent by the prosperity like every amount (14.1).

| # | Resource | Variant | Condition | Chance | Rich |
|---|---|---|---|---|---|
| 1 | Stone | by bedrock, see below | any land hamlet | elevation type 0.04 / 0.12 / 0.75 / 0.95 × bedrock factor | elevation type 0.35 / 0.5 / 0.85 / 1 |
| 2 | Clay | kaolin | granite or shield, `T ≥ 10`, humid, not mountains | 0.05 | 1.2 |
| 3 | Crystal | rock crystal | high | 0.05 mountains, 0.03 hills; × 3 volcanic, × 2 granite or fold belt | |
| 4 | Crystal | glass sand | low | 0.03 if coastal + 0.015 if `river ≥ 8` | 0.8 |
| 5 | Fuel | coal | clastic; hills or lowland | 0.04 | |
| 6 | Fuel | lignite | clastic; low | 0.04 | 0.7 |
| 7 | Fuel | oil and naphtha seeps | clastic; low | 0.01 | 0.8 |
| 8 | Salt | solar sea salt | coastal, low, `m < 1`, `T ≥ 12` | 0.25 | |
| 9 | Salt | lake and playa salt | river-poor flat county, `m < 0.5`, county gate 8 % (purpose 0x5e301) | 0.3 | |
| 10 | Salt | natron and soda | as 9 | 0.05 | 0.8 |
| 11 | Salt | rock salt | clastic, not mountains, county gate 5 % (purpose 0x5e302) | 0.12 | |
| 12 | Salt | brine springs | as 11 | 0.08 | 0.8 |
| 13 | Iron | bog iron | low, humid, boreal forest / mixed / broadleaf / temperate rain forest | 0.1 with a river (`≥ 1`) or lake, else 0.05 | 0.7 |
| 14 | Iron | lateritic iron and ironstone | not mountains; rain forest, dry forest or savanna | 0.1 | 0.8 |
| 15 | Iron | banded iron formation | shield; hills or lowland | 0.08 | |
| 16 | Iron | magnetite skarn iron | granite or carbonate; high | 0.06 | |
| 17 | Iron | black sands | coastal; basalt | 0.05 | 0.6 |
| 18 | Copper | pick[porphyry copper, malachite and azurite, porphyry copper] | volcanic; high | 0.1 mountains, 0.05 hills | |
| 19 | Copper | red-bed copper | clastic; lowland or hills | 0.03 | 0.8 |
| 20 | Copper | massive-sulfide copper | ophiolite; high | 0.08 | |
| 21 | Copper | native copper | basalt; not flat | 0.02 lowland, 0.06 high | 0.8 |
| 22 | Tin | tin lode | granite; high | 0.06 | |
| 23 | Tin | stream tin | bedrock not volcanic, basalt, ophiolite or clastic; not mountains; `river ≥ 1` | `0.35 · tinLoad` | `0.4 + 0.6 · tinLoad` |
| 24 | Silver & lead | silver | fold belt; high | 0.05 | |
| 25 | Silver & lead | pick[lead-zinc in carbonates, calamine, lead-zinc in carbonates] | carbonate; hills or lowland | 0.06 hills, 0.025 lowland | 0.8 |
| 26 | Silver & lead | lead-zinc skarns and veins | volcanic; mountains | 0.03 | |
| 27 | Gold | lode gold | fold belt; high | 0.03 | |
| 28 | Gold | lode gold | shield; hills | 0.03 | |
| 29 | Gold | epithermal and hot-spring gold-silver | volcanic; mountains | 0.03 | |
| 30 | Gold | placer gold | not mountains; `river ≥ 1` | `0.2 · goldLoad` | `0.4 + 0.6 · goldLoad` |
| 31 | Gold | beach gold | coastal; `mouth ≥ 2` | `0.1 · goldLoad` | 0.6 |
| 32 | Gems | diamond | shield; not mountains | 0.004 | |
| 33 | Gems | topaz, beryl and tourmaline | granite; high | 0.04 | |
| 34 | Gems | garnet | fold belt; high | 0.03 | 0.7 |
| 35 | Gems | emerald | fold belt; high | 0.004 | |
| 36 | Gems | amethyst and agate | volcanic or basalt; high | 0.04 | 0.7 |
| 37 | Gems | ruby and sapphire | basalt or carbonate; mountains | 0.008 | |
| 38 | Gems | jade | ophiolite; high | 0.04 | |
| 39 | Gems | lapis lazuli | carbonate; mountains | 0.012 | |
| 40 | Gems | turquoise | hot desert, cold desert or thorn scrub; high; volcanic or clastic | 0.04 | |
| 41 | Gems | opal | hot desert, cold desert or thorn scrub; lowland or hills; clastic or basalt | 0.012 | |
| 42 | Gems | amber | coastal; `T < 12`; boreal or warmer; clastic or cover | 0.03 | |
| 43 | Gems | jet | coastal; clastic; hills | 0.02 | 0.6 |
| 44 | Gems | pearl oyster | coastal; `T₀ ≥ 20` | 0.04 | |
| 45 | Gems | freshwater pearl mussel | `river ≥ 2`; `T < 9`; boreal or warmer | 0.006 | 0.7 |
| 46 | Gems | precious red coral | coastal; `11 ≤ T₀ < 20`; high | 0.03 | |
| 47 | Dyes | murex | coastal; high; `12 ≤ T₀ < 21` | 0.06 | |
| 48 | Dyes | kermes | shrubland; hills; `T ≥ 12` | 0.06 | |
| 49 | Furs | musk deer | mountains; boreal belt | 0.03 | |
| 50 | Gems | pearl oyster (ocean hamlet) | next to land; `T₀ ≥ 20` | 0.05 | |
| 51 | Gems | precious red coral (ocean hamlet) | next to land; `11 ≤ T₀ < 20` | 0.03 | |
| 52 | Stone | gypsum and alabaster | clastic; not mountains | 0.04 | 0.8 |
| 53 | Reagents | alum | volcanic; high | 0.06 | |
| 54 | Reagents | alum shale and vitriol | clastic; hills or lowland | 0.03 | 0.7 |
| 55 | Reagents | sulphur | volcanic; high | 0.05 | |
| 56 | Reagents | quicksilver | volcanic; high | 0.015 | |
| 57 | Reagents | saltpetre | as 9 | 0.1 | 0.8 |
| 58 | Reagents | cave saltpetre | carbonate; hills | 0.03 | 0.6 |
| 59 | Reagents | borax | as 9 | 0.05 | 0.8 |
| 60 | Arcane materials | star metal | hot desert, cold desert or ice | 0.4 | |
| 61 | Arcane materials | truesilver | granite or fold belt; mountains | 0.5 | |
| 62 | Arcane materials | mana crystal | volcanic; high; humid | 0.6 | |
| 63 | Arcane materials | dragonbone | clastic; hills; `m < 1` | 0.5 | |
| 64 | Arcane materials | glowcap fungi | carbonate; not flat; humid | 0.5 | 0.7 |
| 65 | Arcane materials | moonpearls | coastal; `T₀ ≥ 24` | 0.3 | |
| 66 | Arcane materials | frost-lotus | tundra; a lake or `river ≥ 1` | 0.6 | |
| 67 | Arcane materials | windcrystal | mountains; polar or subpolar belt | 0.6 | |
| 68 | Arcane materials | sunstone | hot desert; `T ≥ 26` | 0.4 | |
| 69 | Arcane materials | elderwood | boreal forest, mixed forest, broadleaf, temperate rain forest or tropical rain forest; prosperity below 0.4 | 0.4 | |
| 70 | Arcane materials | sap of Elanor | shrubland, mixed forest or broadleaf; low | 0.4 | |
| 71 | Arcane materials | dreamleaf | tropical highland; humid | 0.6 | |
| 72 | Arcane materials | ghostlight peat | low; humid; `T < 10`; boreal or warmer | 0.4 | 0.7 |
| 73 | Arcane materials | stormglass | cold steppe, grassland, thorn scrub or savanna; low | 0.3 | |

**Stone by bedrock** (bedrock factor on the chance, then the variant): shield and granite
× 1, granite; fold belt × 1, pick[slate, slate, marble] in mountains, else pick[slate,
whetstone, slate]; volcanic × 1, pick[basalt, pumice and pozzolana, obsidian, basalt];
basalt × 2, pick[basalt, basalt, millstone and quern stone]; ophiolite × 1, soapstone;
carbonate × 2.5, pick[chalk, limestone, flint and chert] on low ground, else
pick[limestone, limestone, marble]; clastic × 1.6, pick[sandstone, sandstone, millstone
and quern stone]; unconsolidated cover × 0.5, field stone and boulders.

**Gypsum and alabaster** (kind 52) is a kind of its own and not a name in the pick of the
clastic basins, so the stone of kind 1 keeps its variants. Where both are present the
larger amount wins, as for every resource.

**Arcane materials** (kinds 60 to 73). The chance in the table is the chance at full
power: `present = hash < chance · power` (14.1). Prosperity in the condition of elderwood
is the rescaled prosperity of 14.1: elderwood stands in forest that people have left
alone. Neither the prosperity boost nor the bend applies to arcane materials.

### D.3 Ocean hamlets

An ocean hamlet is *on the shelf* when any of its hamlet cells has a land hamlet as
neighbour. With `T₀` at its site:

- Shelf: fish 0.9 (cod banks below 4 °C, herring below 11, sardine and anchovy below 18,
  else reef fish and shellfish); wild food 0.3 "edible seaweed and kelp" if `T₀ < 12`;
  furs 0.4 "seals" if `T₀ < 3` and the hamlet passes the fur gate; pearl oyster (kind 50)
  if `T₀ ≥ 20`, else precious red coral (kind 51) if `T₀ ≥ 11`.
- Open water: fish 0.5 (cod banks below 8 °C, herring below 16, else tuna and large
  pelagics); furs 0.3 "whales" if `T₀ < 6` and the hamlet passes the fur gate.

The fur gate of an ocean hamlet is `toUnit(hash4(seed, 0x5e305, hamlet i, hamlet j)) < 0.5 · boost`.
Kinds 50 and 51 use `chance · boost` and richness `0.35 + 0.65 · hash` as in 14.4. The
amounts of an ocean hamlet are bent by the prosperity at its site as those of a land hamlet
are (14.1): its fish, its seaweed, its furs and its pearls.

---

## Appendix E. The default races

Moved to [society-generation.md](society-generation.md) Appendix A.

---

## Appendix F. Bedrock types

Bedrock will eventually be a fixed set of predetermined bedrock types (approximately 10).
The generation currently uses the nine below. The weights per elevation type are in
section 14.1, and the rules that turn a bedrock into stone, metals and gems are in
Appendix D.

The table is an example and not binding yet.

The nine bedrocks are a fixed set, the values of `Bedrock` (`model/static/Bedrock.cs`):
each has its name, its weights, a `Description` and a `Lore`. No rule reads the two texts:
they are what a picture of the land is drawn from. The description is the two last columns
of the table below as a sentence ("Mostly under hills and mountains. Gives slate, marble,
..."), which says what the bedrock yields and not yet what it looks like. The lore is what
the peoples of the world, the Dwarves first, tell about the rock.

The elevation types have texts too: `Elevation` (`model/static/Elevation.cs`) holds a
`Name`, a `Description` and a `Lore` for Ocean, Flat Land, Lowland, Hills and Mountains: a
description of what the land looks like, and a lore.

| Id          | Name                 | Mostly under            | Gives                                                         |
| ----------- | -------------------- | ----------------------- | ------------------------------------------------------------- |
| `shield`    | Crystalline shield   | flat, lowland, hills    | Granite, banded iron, lode gold (hills), diamonds, kaolin     |
| `foldBelt`  | Fold belt            | hills, mountains        | Slate, marble, silver, lode gold, garnet, emerald             |
| `granite`   | Granite intrusion    | hills, mountains        | Granite, tin lodes, skarn iron, topaz and beryl, kaolin       |
| `volcanic`  | Volcanic arc         | mountains               | Basalt, obsidian, pumice, porphyry copper, gold, rock crystal, alum, sulphur, quicksilver |
| `basalt`    | Flood basalt         | flat, lowland, hills    | Basalt, native copper, agate, black sands                     |
| `ophiolite` | Ophiolite            | hills, mountains        | Soapstone, massive-sulfide copper, jade                       |
| `carbonate` | Carbonate platform   | lowland, hills          | Limestone, chalk, flint, lead and zinc, skarn iron, cave saltpetre |
| `clastic`   | Clastic basin        | flat, lowland           | Sandstone, coal, lignite, red-bed copper, rock salt, amber, gypsum, alum shale |
| `alluvium`  | Unconsolidated cover | flat, lowland           | Field stone only; clay                                        |

---

## Appendix G. Resource groups and catalogue

This appendix is about the resources found in hamlets, which are generated together with
the map. Resources that are produced, during gameplay for one, are only covered lightly.

### G.1 Groups

Resources are split in groups to make trade and the calculation of needs more manageable.

| Group | Found in hamlets |
|---|---|
| Food | yes |
| Materials | yes |
| Fuel | yes |
| Luxuries | yes |
| Metals | yes |
| Animals | yes |
| Building | no, only produced |
| Tools | no, only produced |
| Gear | no, only produced |
| Weapons | no, only produced |
| Clothing | no, only produced |

### G.2 Terms

- **Potential**: what the land can yield (sections 14.2 and 14.3).
- **Deposit**: a rare find that often needs to be mined (section 14.4).
- **Variant**: one of several kinds of the same resource, as rye is a variant of grain.
- **Product**: something produced from resources. Products are not generated with the map.

### G.3 The catalogue and the 27 generated resources

The generation gives every hamlet an amount for each of 27 raw resources, and a variant
(section 14). The catalogue below is finer than these 27 in some rows:

- Wild food and game are one generated resource. The same goes for solid and liquid fuel,
  silver ore and lead ore, gems and pearls, spices and incense, furs and ivory, and mounts
  and pack animals.
- Salt is a generated resource of its own. In the catalogue it is a variant of Preserver.
- Reagents and herbs are generated resources of the group Materials. Arcane materials are
  one generated resource of the group Luxuries, whatever the material is: star metal is a
  metal and the sap of Elanor a preserver, and both are variants of it.

Every generated resource has an abbreviation of three letters, for places where the name
is too long, as a label on a map or a column of a table. The first letter is a capital,
and a further capital starts the next word of the name: Grn is grain, IrO iron ore and WFG
wild food & game. No two resources share one, even when case is ignored, and none is the
id of a default race: orchard is Och and not Orc. The number is the resource index of
Appendix D.

| # | Resource | Abbreviation | Group |
|---|---|---|---|
| 0 | Grain | Grn | Food |
| 1 | Produce | Prd | Food |
| 2 | Orchard | Och | Food |
| 3 | Livestock | LvS | Food |
| 4 | Fish | Fsh | Food |
| 5 | Wild food & game | WFG | Food |
| 6 | Timber | Tmb | Materials |
| 7 | Stone | Stn | Materials |
| 8 | Clay | Cly | Materials |
| 9 | Crystal | Crl | Materials |
| 10 | Fibre | Fbr | Materials |
| 11 | Fuel | Ful | Fuel |
| 12 | Salt | Sal | Materials |
| 13 | Iron ore | IrO | Metals |
| 14 | Copper ore | CpO | Metals |
| 15 | Tin | Tin | Metals |
| 16 | Silver & lead | SiL | Metals |
| 17 | Gold | Gld | Metals |
| 18 | Gems & pearls | GmP | Luxuries |
| 19 | Spices | Spc | Luxuries |
| 20 | Stimulants & sugar | StS | Luxuries |
| 21 | Furs & ivory | FrI | Luxuries |
| 22 | Dyes | Dye | Luxuries |
| 23 | Horses & pack animals | HrP | Animals |
| 24 | Reagents | Rgt | Materials |
| 25 | Herbs | Hrb | Materials |
| 26 | Arcane materials | ArM | Luxuries |

The catalogue is an example and not sufficient yet. The variants the generation can
actually pick are those of Appendices B and D.

| Group | Resources | Variant |
| --- | --- | --- |
| Food | Grain | wheat, durum, spelt, barley, rye, oats, maize, sorghum, pearl millet, teff, buckwheat, quinoa, fonio, wild rice |
| Food | Produce | Potato, cassava, yam, taro, banana, sago palm, breadfruit, faba bean, pea, lentil, chickpea, common bean, cowpea, pigeon pea, onion and alliums, cabbage and kale, carrot, beet, melons, tiger nut, bottle gourd |
| Food | Orchard | Olive, grape, date palm, fig, pomegranate, almond, pistachio, carob, apple, pear, peach and stone fruit, citrus, walnut, sweet chestnut, hazel, stone pine nuts, cedar-pine nuts, coconut, oil palm, mango, avocado, tamarind, baobab, shea, Brazil nut, cashew, palmyra palm, prickly pear, jujube, mesquite pods, pineapple, soybean, groundnut, sesame, rapeseed, sunflower |
| Food | livestock | Cattle, sheep, goats, pigs, yak, herded reindeer, water buffalo, poultry, alfalfa, dairy products |
| Food | fish | River fish, salmon runs, sturgeon, eels, lake fish, cod banks, herring/sardine/anchovy, tuna and large pelagics, oysters and mussels, clams, crabs, lobsters, shrimp, octopus |
| Food | wild food | Bilberry, blueberry, cloudberry and crowberry, raspberry and bramble, sea buckthorn, elderberry, forest mushrooms, acorns, wild grass seed, lotus, water chestnut, cattail, arrowhead, maple sap, edible seaweed, kelp, wild herbs |
| Food | game | deer, wild boar, caribou, bison and wild cattle, antelope and gazelle, wild sheep and ibex, waterfowl, upland game birds, hares and rabbits |
| Materials | Timber | Oak, beech, ash, elm, linden, willow and osier, poplar, Scots pine, spruce, fir, larch, giant conifers, cedar, yew, cypress, Mediterranean pines, cork oak, teak, sal, mahogany, Spanish cedar, rosewood, ebony, African mahogany, iroko, balsa, eucalypt-type hardwood, thorn-scrub wood, juniper, mangrove timber, driftwood, bog oak |
| Materials | Stone | granite, basalt, limestone, chalk, marble, sandstone, slate, flint and chert, obsidian, pumice and pozzolana, soapstone, millstone and quern stone, whetstone, gypsum and alabaster |
| Materials | Clay | Clay, kaolin |
| Materials | Crystal | quartz, Rock crystal |
| Materials | Fibre | Flax, hemp, cotton, wool, silk, wild silk, jute, ramie, kenaf, sisal and agave, abaca, New Zealand flax, esparto grass, kapok, nettle, lime-bast |
| Materials | Preserver | Salt |
| Materials | Reagents | Alum, alum shale and vitriol, sulphur, quicksilver, saltpetre, cave saltpetre, borax |
| Materials | Herbs | Roseroot, Iceland moss, bog myrtle, Labrador tea, yarrow, wormwood, liquorice, ephedra, chamomile, sage, thyme and rosemary, poppy, hops, valerian, St John's wort, foxglove, comfrey, angelica, aloe, senna, devil's claw, neem, holy basil, fever bark, ipecac, arrow-poison vine, water hyssop, gentian, arnica |
| Fuel | Solid | Firewood, charcoal, peat, dung fuel, coal, lignite, turf and sod |
| Fuel | Liquid | oil, naphtha seeps |
| Metals | Iron ore | Bog iron, lateritic iron and ironstone, banded iron formation, magnetite skarn iron, black sands |
| Metals | copper ore | Porphyry copper, red-bed copper, massive-sulfide copper, native copper, malachite, azurite |
| Metals | tin ore | Tin lode, stream tin |
| Metals | silver ore | Silver (argentiferous galena) |
| Metals | lead ore | lead-zinc in carbonates, lead-zinc skarns and veins, calamine |
| Metals | gold ore | gold ore |
| Luxuries | Gems | Diamond, Ruby, Sapphire, Emerald, Aquamarine, Amethyst, Garnet, Topaz, Tourmaline, Opal, Jade, Lapis, Turquoise, Spinel, Zircon |
| Luxuries | Pearls | Pearls |
| Luxuries | spices | Black pepper, clove, nutmeg and mace, cinnamon, cardamom, ginger, turmeric, vanilla, allspice, chili pepper, saffron, cumin, coriander, caraway, mustard |
| Luxuries | incense | frankincense, myrrh, gum arabic, sandalwood, agarwood, pine resin/tar/pitch, copal and dammar, camphor, lavender and rose oil, cinchona bark, mastic and balsams, rubber latex |
| Luxuries | stimulants & sugar | Honey, sugar cane, palm sugar, tea, coffee, cacao, kola nut, betel nut, coca, tobacco |
| Luxuries | furs | Sable and marten, beaver, fox and Arctic fox, ermine, squirrel, bear, big cats, seals, ostrich, exotic feathers, ambergris, eider down, musk deer |
| Luxuries | ivory | walrus, narwhal tusk, elephant ivory, hippopotamus ivory |
| Luxuries | dyes | Cochineal, kermes, lac, murex, woad, indigo, madder, weld, safflower, henna, annatto, red sanders and brazilwood, logwood, lichen dyes |
| Luxuries | Arcane materials | Star metal, truesilver, mana crystal, dragonbone, glowcap fungi, moonpearls, frost-lotus, windcrystal, sunstone, elderwood, sap of the Elven flower Elanor, dreamleaf, ghostlight peat, stormglass |
| Animals | Mounts | Horse |
| Animals | Pack Animals | Horses, donkeys, mules, dromedary camel, Bactrian camel, llama, alpaca-like camelids, reindeer, sled dogs, elephants |
