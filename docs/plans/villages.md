# Plan: villages, and the persons of a kingdom in thirds

Status: implemented 2026-12-06. The rules are in
[map-generation.md](../map-generation.md) section 15.7 (the Prospects for villages) and
[society-generation.md](../society-generation.md) sections 5.1, 5.2, 6 and 7, and the
readme has the concepts under "Prospect" and "Settlement: city, town and village".
Changed 2026-12-11: `VillageShare` and `Rural` are gone. The villages take every person the
cities and towns leave, and a kingdom without a village has its cities and towns take them
(decisions 5 and 8 below are as they were then). This
document keeps what was asked, the decisions, the measurement and what was weighed. Where
the two differ, the rule documents hold.

This is the record of a change that is done. The model and the generator were
restructured afterwards, so where the record lists what changed, it names the files, the
types, the readme sections and the tests as they were then. The per-rule tests and the
console map generation app it mentions no longer exist: the reference tests of
`WorldGenerator.Tests` hold the result instead.

## What was asked

On 2026-12-06 the user asked to continue with the land, with one major change first:

- The population is split between cities, towns and villages in thirds.
- Prospects are added to find all the villages that are needed, in all biomes that need or
  have a population.

## What existed

- **Prospects** (map-generation.md section 15): up to 20 per kingdom, up to 4 of them for
  cities, picked by score with a spacing of 20 km. The sum of the scores decides how many
  are on show. So Prospects stand on the best land only: a kingdom's desert, tundra or
  mountain forest has none.
- **Cities and towns** (society-generation.md section 5.2): a tenth of the persons of a
  kingdom in its cities and a tenth in its towns, each kind shared by rank. Four persons in
  five lived "on the land" as a count per race, with no place, no household and no name.
- **The potential population** (section 3.4): the persons of each race on each land hamlet.
  The society kept the sum per kingdom only.
- An open decision: section 8 said "a rural person belongs to a hamlet, there are no
  villages", and the user had named villages on 2026-11-21 as places of households to be
  added later.

## Decisions

1. **A village is a third kind of settlement.** `SettlementKind` is Village, Town or City.
   A village has an identity, a name, races, households and persons like a city or a
   town. There is no second concept for the countryside.
2. **A Prospect is for a city, a town or a village.** `Prospect.For` replaces the flag for
   a city. The Prospects for villages come last in the list of a kingdom, so the slots,
   the names and the factions of the Prospects for cities and towns did not move.
3. **The Prospects for villages are placed by the persons, not by the score.** A kingdom
   gets one for every 75 persons of its potential population. Its biomes share them by the
   persons that live in each (largest remainder), a biome with 20 persons or more gets at
   least one, and a biome takes the hamlets with the most persons on and around them.
   This is the user's "in all biomes that need or have a population".
4. **Every Prospect for a village is on show.** The score sum still decides how many
   Prospects for cities and towns are on show.
5. **The shares are three parameters, a third each.** `CityShare`, `TownShare` and
   `VillageShare`. Where they sum to 1 the villages take every person the cities and towns
   leave, so that rounding leaves nobody out.
6. **A village holds the persons that live around it.** The cities and towns still share
   their thirds by rank. The villages do not: every race gives the villages what the
   cities and towns left of it, and the villages that are open to the race share it by the
   weight of the race around each. Decision 6 is the one that was not in the request: see
   "What was weighed".
7. **A kind without a place leaves its share to the villages.** A poor kingdom with one
   Prospect on show has a capital with a third of its persons and villages with the rest.
8. **Nobody lives outside a settlement.** `Rural` stays in the model as what the shares
   leave out. With the defaults it is 0 in every kingdom.
9. **Households and persons by the rules that were there.** A village has wealth weights of
   its own (0.2, 3, 5, 1, 0.1). It is of the tier Countryside, and the land work factor
   does not apply in it: the farmers that the factor keeps out of the cities and towns
   live there.
10. **A village is named as a town is**, from the same word lists and site classes.
11. **A faction never sits on a Prospect for a village**, so the capital is never one.
12. **The travel network does not reach the villages.** Left as it was: see "Open".

## Measurement

196 kingdoms: the 7 × 7 kingdoms around (0, 0) of the seeds `cellgen`, `atlas`, `ember` and
`tide`, default Parameter Set. All of them have persons: 361,482 in all.

| Fact | Value |
|---|---|
| Persons in cities, towns, villages, outside a settlement | 33.3 %, 33.1 %, 33.5 %, none |
| Cities, towns, villages per kingdom | 3.0, 9.6, 25.5 on average |
| Villages per kingdom | 1 at the least, 9 to 47 for nine kingdoms in ten, 62 at the most |
| Kingdoms without a town, without a village | 5, none |
| Empty villages | none of 5,006 |
| Villages on a border hamlet, with a score of 0 | 5.2 %, 3.9 % |
| Distance from a village to the nearest other settlement | 5 km at the least, 10.5 km in the median, 18 km for one in twenty |
| Races in a village | 3 in the median, 1 to 6. One race only in 0.3 % |
| Village persons of a race the Prospect does not list | 0.12 % |
| A minority race lives in a village of its kingdom | 98 % of 392 cases |
| A biome with 20 persons or more in a kingdom has a village | 2,180 of 2,233 cases |
| Time for the 196 kingdoms to the Peopled stage | 74 s, where 9 kingdoms took 6.1 s before and 6.6 s after |

| Persons | Lowest | 5 % | Median | 95 % | Highest |
|---|---|---|---|---|---|
| A kingdom | 91 | 637 | 1,723 | 3,516 | 4,639 |
| The capital | 30 | 152 | 314 | 563 | 742 |
| Another city | 41 | 62 | 125 | 249 | 371 |
| A town | 10 | 26 | 56 | 127 | 332 |
| A village | 1 | 10 | 22 | 45 | 119 |

The biomes hold the villages as they hold the persons: the share of the villages is within
0.6 points of the share of the persons for every biome (the table is in
map-generation.md section 15.7). The villages of the dry biomes are a little larger (27 to
29 persons in the hot desert, the thorn scrub and the savanna) and those of the rain
forests smaller (19 to 21), because a village's persons follow the races around it and not
its biome.

Households: 112,406, of which 41,883 in villages, 8 in the median village. A village
household is Common in 54 % of the cases and Poor in 32 %. Of the persons of a village
with a vocation 32 % are farmers, 17 % labourers, 15 % servants and 7 % herders.

## What was weighed

- **Villages on the next-best Prospects by score.** The simplest change: raise the
  Prospects per kingdom to 45. Rejected: the score asks for fresh water, a mild climate and
  trade, so the villages would stand on the same good land as the towns, and the persons
  of the dry and the cold biomes would have none. That is what the request rules out.
- **One village per peopled hamlet.** A kingdom has about a dozen persons per land hamlet,
  so the third of the villages is four persons a hamlet: one household. Rejected as
  villages; it is what a farmstead rule would give.
- **Sharing the villages by rank, as the cities and towns do.** Considered first and
  dropped before it was built. The villages come last and take every person that is left, so a rank rule
  must fill the last villages with whatever races remain, whatever lives around them: a
  village in dwarf hills full of the leftover elves. Sharing each race among the villages
  that are open to it places every person exactly and keeps 99.9 % of them inside the
  list of their Prospect.
- **Apportioning the Prospects by county instead of by biome.** A county is one piece of land
  and a biome is not, so a county rule would spread the villages more evenly on the map.
  The request names the biomes, and the local order (the hamlets with the most persons on
  and around them) spreads the villages inside a biome well enough: no two settlements
  are closer than 5 km.
- **The estimated form instead of the final one.** The Prospects for cities and towns read
  the estimated biomes and resources, so they never depend on the height map. The persons
  of a hamlet are calculated with the final form, and the request is about where the
  persons live, so the Prospects for villages read the final form. The stages are linear
  (Elevated before Planned), so nothing is calculated earlier for it.
- **No floor under the spacing.** The first version dropped the village spacing where a
  biome could not fit its villages, and villages stood 1 km apart. With half the spacing
  as the floor the kingdoms have 1 % fewer villages (measured on 50 kingdoms).
- **The village Prospects on the travel network.** Not done: it adds about 25 places to
  the 13 of a kingdom, and the network and its drawing were tuned for the cities and towns.
- **Dropping `Rural`.** With the default shares it is always 0. Kept, because the shares
  are parameters and phase 1 is about changing them.

## Open

- **Roads to the villages.** The travel network connects the cities and towns only. A
  village needs a way to the nearest town: a track of its own kind, not a full link.
  Since 2026-12-09 a road goes through a village it passes within 4 km (map-generation.md
  section 16.4), which is a third of the villages; the others still need the track.
- **The vocations of a village by its land.** A third of the persons of a village are
  farmers whatever its biome: the vocation of a person follows the wealth of its household
  (section 7). The farmers are 15 % of all persons with a vocation, where the list gives
  them 35 % of the labour force. The rule of section 8 that gives the vocations of a
  place from its resources is still to be written, and it needs to know which hamlets a
  village works.
- **Servants without a household to serve.** 15 % of the persons of a village with a
  vocation are servants, because Servant is one of the two vocations of the countryside
  that a Poor household can hold. The same holds in a town.
- **The 2.4 % of the peopled biomes of a kingdom without a village.** They are small, and a
  settlement of another kind or of another biome stands on them or beside them.
- **The numbers of sections 6 and 7 about the factions** (how many households a faction
  gets, where they are) were measured before the villages and not again.
- **The names.** 38 settlements per kingdom draw from the same word lists as 13 did. No two
  of a kingdom have the same name, but the lists were not sized for it.
