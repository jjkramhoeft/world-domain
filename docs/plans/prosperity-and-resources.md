# Plan: the Prosperity field gives the land more

Status: implemented on 2026-12-17, as [map-generation.md](../map-generation.md) sections 9.1
and 14.1. The user ruled on its nine points and on the food strength that day: six as
recommended and three against (points 2, 5 and 9). The part "Ruled on" holds them. The other
numbers are first values and not ruled on. The part "As built", at the end, says what
differs, what the measurement changed and what it found. Where this plan and the rule
document differ, the rule document holds.

A section without a document is a section of [map-generation.md](../map-generation.md).

## What was asked

On 2026-12-17 the user asked for the Prosperity field to have a greater effect, and said
that it is fine that the world changes:

- with a higher Prosperity a hamlet has more resources, most of all those of a high trade
  value;
- the Prosperity moves how much food the land, the rivers and the lakes give.

## What is now

The Prosperity field is a noise with features of 200 km and no distribution, so half of the
map lies in the middle quarter of its range (section 9). A rule reads it at the site of a
hamlet, rescaled to 0 to 1. It is read in six places:

| Where | What it does |
|---|---|
| Resources, 14.1 | The boost `(2 · prosperity)²`, a quarter to 4, multiplies the chance of a deposit of silver & lead, gold, gems, furs and dyes, the county gate of the luxury crops (spices, stimulants, dyes) and the gates of the furs. Elderwood grows only below 0.4 |
| Potential population, society-generation.md 3.1 | The capacity of a hamlet is multiplied by 0.5 to 1.5 |
| Prospects, 15.3 | The field at the spot is 15 % of the score |
| Wonders, 20.2 | A type can need a Prosperity below 0.4 or above 0.6 |
| Kingdom, society-generation.md 4.3 | Half of the index wealth is the mean Prosperity of its Prospects |
| Households, society-generation.md 6 | The Prosperity of the Prospect leans the wealth weights by up to 0.5 |

Three facts decide what a plan can do:

- **It moves whether a valuable resource is there, never how much.** No amount reads the
  field: not a crop, a pasture, a fish, a forest or the richness of a deposit.
- **Which resources it moves is written into the rules**, in three places of
  `ResourceRules`, and is no value of `Resource`. The trade value of a resource (14.5) is a
  function of the same class, and no rule but the wealth summary reads it.
- **An amount ends at 1.** A rule that multiplies an amount does nothing on the best land:
  the amount of Grain was 0.6 or more around 83 % of the settlements
  ([wealth-and-vocation.md](wealth-and-vocation.md), "As built").

## The rule

Parts 1 to 4 are in section 14, for the estimated and the final form alike, and part 5 in
section 9. No hash changes: the same numbers are drawn, and the field moves what they are
held against.

```
p        = the Prosperity at the site of the hamlet, 0 to 1
value(r) = the trade value of resource r                    # 14.5, 0 to 1; data on Resource
```

**1. More of a resource is there.** The boost becomes one per resource:

```
boost(r) = (2 · p) ^ exponent(r)
exponent(r) = 2                                             for a resource that takes the boost today
              presence base + presence span · value(r)      for the others          # 0.5 and 1.5
```

The resources that take the boost today keep it as it is (point 2): Silver & lead, Gold,
Gems & pearls, Furs & ivory and Dyes for their deposits, Spices, Stimulants & sugar and Dyes
for the gate of their crops, and Furs & ivory for its gates. The boost of the others
multiplies the chance of each of their deposits (14.4):

| Resource | Trade value | Exponent | Boost at p = 0.25, 0.75, 1 |
|---|---|---|---|
| The seven of today | 0.3 to 1 | 2 | 0.25, 2.25, 4 |
| Tin | 0.9 | 1.85 | 0.28, 2.12, 3.6 |
| Salt | 0.7 | 1.55 | 0.34, 1.87, 2.9 |
| Copper ore | 0.6 | 1.4 | 0.38, 1.76, 2.6 |
| Iron ore, Reagents | 0.5 | 1.25 | 0.42, 1.66, 2.4 |
| Crystal | 0.4 | 1.1 | 0.47, 1.56, 2.1 |
| Stone, Clay, Fuel (the deposits of a common resource) | 0 | 0.5 | 0.71, 1.22, 1.4 |

The counties of the salt and of its reagents (the gates of 8 % and 5 %) take no boost
(point 7), and the arcane materials none at all (point 6).

**2. More of what is there.** When the rules of a hamlet have run, every amount is bent by
the field:

```
yield(s)    = 2 ^ (s · (2 · p − 1))                  # 1 at p = 0.5
bend(a, y)  = a · y / (1 + (y − 1) · a)              # 0 stays 0 and 1 stays 1
amount(r)   = bend(amount(r), yield(strength(r)))

strength(r) = food strength                               for the six resources of the group Food     # 0.5
              0                                           for the arcane materials
              amount base + amount span · value(r)        for the others                              # 0.25 and 0.5
```

| An amount of | at the lowest Prosperity | in the middle | at the highest |
|---|---|---|---|
| 0.25, food | 0.19 | 0.25 | 0.32 |
| 0.5, food | 0.41 | 0.5 | 0.59 |
| 0.8, food | 0.74 | 0.8 | 0.85 |
| 0.5, Timber (value 0) | 0.46 | 0.5 | 0.54 |
| 0.5, Gold (value 1) | 0.37 | 0.5 | 0.63 |

- **The food** is Grain, Produce, Orchard, Livestock, Fish and Wild food & game. The fish of
  a land hamlet is that of its river, its lake and its coast, and all of it is bent
  (point 4).
- **An ocean hamlet is bent the same way** (point 5): its fish, and with it its seaweed,
  its furs and its pearls. The seaweed, the furs and the pearls are this plan's reading:
  the ruling names the fish, and one rule for every hamlet is the simplest.
- **The bend, and not a factor.** A factor stops at 1, where the best land already is. The
  bend moves the middle the most and keeps both ends, so no amount leaves 0 to 1 and none
  needs a clamp. It is made of + − × ÷ alone.
- **It runs last**, so no rule reads a bent amount: Fuel still reads the Timber and the
  Livestock of the tables. Every kind of one resource is bent alike, so the variant that
  won still wins.
- **Listed** is still an amount of 0.25 or more, so rich land lists more resources and poor
  land fewer.

**3. The summaries follow.** `food` and `wealth` of 14.5 are calculated from the bent
amounts, by the formulas of today. Everything downstream reads them as it does now.

**4. The trade value is data.** `Resource` gains `TradeValue`, with the table of 14.5 as its
defaults. It is the one measure of how far a resource follows the Prosperity (point 1).

**5. The field is flat** (point 9). It gets a distribution (9.1), with its points on the
bounds of the bands it is drawn in (17), so that a fifth of the map lies in each band:

| Prosperity | below 20 | below 40 | below 60 | below 80 |
|---|---|---|---|---|
| Share of the map | 20 % | 40 % | 60 % | 80 % |

The rank of a place stays: land that was richer than other land is still richer. What
changes is how much of the map is rich or poor. Today a tenth of the map or less lies below
a rescaled Prosperity of 0.25, and as little above 0.75; with the distribution a quarter
lies at each end. The features are 200 km wide, so the shares hold over many kingdoms and
not within one.

**What stays as it is.** The arcane materials follow the Supernatural field alone: no boost
and no bend. Elderwood keeps its condition of a Prosperity below 0.4, which is true of more
of the map now.

With a presence base and span of 0, the three strengths at 0 and no distribution, the rule
is the one of today.

## What follows

The world changes from the Detailed stage on.

**What the flat field does by itself**, before a new rule is counted. Every reader of the
field sees its ends far more often:

| Reader | What happens | To do |
|---|---|---|
| The boost of the seven of today | More land has a boost near a quarter and more near 4. The boost gains more at the top than it loses at the bottom, so there are more valuables in all | Measure the hamlets that list each. Lower the chances or the gates where a luxury stops being rare |
| Elderwood, and the wonder types that need a Prosperity below 0.4 or above 0.6 | 40 % of the map is on each side, where it was far less | Measure the elderwood and the types placed |
| Potential population (society 3.1) | The factor of 0.5 to 1.5 is spread evenly: more empty land and more crowded land | Measure the persons of a kingdom |
| Prospects (15.3) | The 15 % of the score that is the field spreads | With the resources below |
| The index wealth and the index uneven of a kingdom (society 4.3) | Their ranges (0.33 to 0.69, 0.1 to 0.5) were set on the bell | Measure and set again |
| The lean of the households (society 6) | Its range of 0.25 to 0.75 was the 10th to the 90th percentile of the Prospects. More settlements now stand at the full lean, up or down | Measure. Set the range again, to the 10th and the 90th percentile as before |
| The map demo | The five bands of the layer hold a fifth of the map each | Nothing |

**What the resources do**, to everything that reads them:

| Reader | What happens | To do |
|---|---|---|
| Potential population (society 3.1) | The food supply now rises with the Prosperity, and the capacity keeps its factor on top (point 3). Rich land holds more persons twice over | Measure the persons of a kingdom, then look at point 3 again |
| Prospects (15.3 to 15.6) | Food, materials, fish and goods of the score rise with the field. The scores spread | Set the Rich and Poor scores (75 and 62) and the score sums of the Prospects on show (700 and 1,500) again |
| Prospects for villages (15.7) | They follow the persons | Measure the villages of a kingdom |
| Indices of a kingdom (society 4.3) | The lows and highs are the 10th and the 90th percentile of generated kingdoms | Measure and set again: grain, herd, ore, precious, people, small |
| Factions (society 4.4 to 4.7) | They read the indices and the seat resources | Measure the types of the ruling faction and the kinds of lesser faction against section 4.8 |
| Households (society 6) | The fit of the land is read beside the settlements of the same kingdom, so its form does not change | Measure the wealth shares. The user ruled that the households may be richer: do not tune them back |
| Vocations (society 7) | A rare resource is more often in rich land, so the miners and the smiths gather there | Measure the rarest vocations |
| Needs (society 13) | Food reads the food supply of the hamlet | Measure Food against section 13.4 |
| Wonders (20), travel network (16), beliefs (society 11) | They read the Prospects, the hamlets and the kingdoms | The reference hashes |

**A kingdom is rich or poor as a whole.** The features of the field are wider than a
kingdom. With this rule a kingdom in rich land has more food, more persons and more of the
costly resources than its neighbour, and one in poor land lacks them. With the flat field
there are many more of both. That is the difference between kingdoms that the fit of the
land does not give, and what trade between kingdoms can later be built on.

## Ruled on

The user ruled on 2026-12-17. Each point says what was ruled and what was turned down.

1. **The trade value steers how far a resource follows the Prosperity.** As recommended.
   Turned down: a level of its own on `Resource` (strong, some, none).

2. **The resources that take the boost today keep it.** Against the recommendation, which
   was the exponent of the trade value for every resource: furs and dyes would have fallen
   from 2 to about 1. The ruling names the five of the deposits. The plan's own reading, not
   ruled on: the gates of the crops of Spices and Stimulants & sugar keep their exponent of
   2 as well, so that nothing the field gives today gets weaker.

3. **The capacity of a hamlet keeps its Prosperity factor**, and it is looked at again when
   the persons of a kingdom are measured. As recommended. Turned down for now: a Prosperity
   effect of 0, so that the persons follow the food alone.

4. **All fish of a land hamlet is bent**, the fish of its coast too. As recommended. Turned
   down: only the fish of a river and a lake.

5. **The fish of an ocean hamlet is bent too.** Against the recommendation, which left the
   sea as it is.

6. **The arcane materials stay with the Supernatural field.** As recommended. Turned down:
   both fields on one resource.

7. **The salt and reagent counties stay as they are**: only the chance of a deposit in a
   hamlet takes the boost. As recommended. Turned down: a boost on the gates of the
   counties.

8. **The poor land gets nothing in return.** As recommended. Turned down: Wild food & game,
   Herbs and Furs & ivory rising where the Prosperity falls.

9. **The field is flattened now.** Against the recommendation, which was to keep the bell
   and measure first. The points of the distribution are this plan's: a fifth of the map in
   each band.

**The food strength is 0.5**, to be measured first. As recommended. Turned down for now: a
strength of 1.

## To measure

On the 196 kingdoms of society-generation.md section 6 (7 × 7 around (0, 0) of `cellgen`,
`atlas`, `ember` and `tide`), three times: the world of today, the flat field alone, and
the flat field with the rule. Before the reference hashes are set:

- The Prosperity at the site of a land hamlet: the share of the hamlets in each band.
- For each of the 27 resources: the share of the hamlets that list it, and its mean amount,
  on the poorest fifth, the middle fifth and the richest fifth of the hamlets.
- The resources a hamlet lists, and its `food` and `wealth`, on the same three fifths.
- The persons of a kingdom, and how many kingdoms hold fewer than 300 and more than 3,000.
- The Prospects on show and their classes, and the settlements of a kingdom by kind.
- The indices of the kingdoms: the 10th and the 90th percentile of each.
- The Prosperity of the Prospect of a settlement: the 10th, the 50th and the 90th
  percentile, for the range of the lean.
- The wealth of the households, the rarest vocations, and the need Food.
- The kingdoms with a wonder, and the hamlets with elderwood.
- How often an amount of a food resource is above 0.9, before and after: whether the best
  land still differs.
- Whether a food strength of 0.5 is enough. It moves an amount of a half to 0.41 and 0.59
  at the two ends of the field. A strength of 1 gives 0.33 and 0.67.

## What changes

New parameters, each with a `[Description]` and a `[Range]`, in a new group `Resources` of
the Parameter Set, under the Detailed stage:

| Parameter | Default | Neutral |
|---|---|---|
| Presence base, presence span | 0.5, 1.5 | 0, 0 |
| Food strength | 0.5 | 0 |
| Amount base, amount span | 0.25, 0.5 | 0, 0 |

The Prosperity field of `Fields` gains its distribution: four points.

1. `Resource` (`model/static`): `TradeValue`. `ResourceRules.TradeValue` goes.
2. `ResourceRules`: the boost per resource in `ResourceLedger.Deposit`; the bend in
   `ResourceLedger.Build`, before the summaries, for a land and an ocean hamlet.
   `IsBoosted` stays as the list of the resources that keep an exponent of 2.
3. `Foundation`: the generator version goes up by one, so that a save of the world of
   before is told apart (`FoundationRef`).
4. map-generation.md: sections 9 and 9.1 (the uses and the distribution), 14.1 (the boost
   and the bend), 14.4, 14.5, Appendix D.2 and D.3, and what a `Resource` holds.
   map-generation-research.md: the row on Prosperity. Where a number is set again:
   sections 15.5 and 15.6, and society-generation.md 3.1, 4.3 and 6. The readme where it
   says what the field does.
5. Tests: every reference hash is set again (`ReferenceTests`, `SettleTests`, `PeopleTests`,
   `ArmsTests`, `BeliefTests`). New: the bend keeps 0 and 1 and never lowers an amount at a
   Prosperity above a half; the boost of a resource against its trade value, and an
   exponent of 2 for the seven; the neutral parameters without the distribution give the
   resources of today.
6. docs/kingdom-statistics.md is a snapshot and grows older, as do the measurements of the
   implemented plans.

## Steps

1. `TradeValue` on `Resource`, with no change to a world: the reference hashes hold.
2. The parameters, the boost and the bend in `ResourceRules`, with their tests. With the
   neutral values the reference hashes hold.
3. A measure beside `WealthMeasures` that writes "To measure": the world of today, the
   flat field alone, and the flat field with the rule.
4. The distribution of the field and the defaults of the parameters. From here every world
   has changed.
5. With the user, by what was measured: the first values, point 3, and the chances of the
   luxuries where the flat field made them common.
6. The scores of the Prospects, the ranges of the indices and the range of the lean, set
   again.
7. The generator version, the reference hashes and the documents.

## Done when

- A fifth of the land hamlets lies in each band of the Prosperity.
- A hamlet of the richest fifth lists more resources than one of the poorest fifth, and the
  difference is largest for the resources of the highest trade value.
- Its food supply is higher, on land of the same biome and elevation.
- The neutral parameters without the distribution give the world of today.
- All tests pass, and the rule documents say what the code does.

## What it does not do

- No economy: nothing is made, carried, priced or used up. The plan gives the land the
  differences an economy can read.
- Nothing in play reads the Prosperity.
- The Prosperity is still a noise. It is not calculated from the land.

## As built

Built on 2026-12-17. The rule is map-generation.md sections 9.1 (the flat field) and 14.1
(the boost and the bend). The generator version is 2.

**What differs from the plan:**

- **The neutral values give the world of before**, and a test holds them to its reference
  hashes (`ProsperityTests`, with `ProsperityMeasures.Neutral`). Since the seven resources
  of point 2 keep an exponent of 2 whatever the parameters say, a presence base and span of
  0 leave every other resource without a boost.
- **The parameters are `Detail.Resources`** in the Parameter Set.
- **The scores of the Prospects stay** (75 and 62, 700 and 1,500): measured, they had not
  moved. Of the ranges of the indices, five were set again and those of grain, livestock
  and horses stay.
- **The range of the lean of the households is 0.14 to 0.93**, where it was 0.25 to 0.75:
  the 10th and the 90th percentile of the Prosperity of the Prospect of a settlement, as
  before.
- **No chance of a luxury was lowered.** The flat field made none of them common: over all
  hamlets each is listed about as often as before.
- **The beliefs read the field too** (the land of an aspect is rich or poor by it), which
  "What is now" did not list. Their reference hashes changed with the others.
- **A fault the change brought to light, and its fix.** A list of the reference data
  (`StaticType<T>.All`) could be read by a second thread while the first was still making
  its values, and then held only a part of them. The play tests began to fail on it. `All`
  now waits until the list is whole. It is no part of the rule.

**Measured** on the 196 kingdoms (7 × 7 around (0, 0) of `cellgen`, `atlas`, `ember` and
`tide`): 33,848 land hamlets. "Before" is the bell, the boost of the seven and no bend;
"flat" the flat field alone; "now" the defaults. `ProsperityMeasures` writes it, with
`PROSPERITY_MEASURE` set to `today`, `flat`, `rule` or `default`.

| Fact | Before | Flat | Now |
|---|---|---|---|
| Land hamlets below a rescaled Prosperity of 0.25, above 0.75 | 10.9 %, 9.5 % | 28.0 %, 25.4 % | the same |
| Land hamlets by band | 5.8, 25.2, 37.8, 25.3, 6.0 % | 22.5, 19.2, 18.3, 19.4, 20.5 % | the same |
| Resources listed in a hamlet: poorest, middle, richest fifth | 7.8, 8.3, 8.6 | 7.7, 8.3, 8.8 | 6.6, 8.1, 9.2 |
| `food`: poorest, middle, richest fifth | 0.387, 0.402, 0.403 | the same | 0.355, 0.401, 0.433 |
| `wealth`: poorest, middle, richest fifth | 0.20, 0.30, 0.39 | 0.17, 0.30, 0.44 | 0.12, 0.29, 0.52 |
| Persons of a kingdom: 10th, 50th, 90th percentile | 836, 1,723, 3,079 | 806, 1,662, 3,149 | 784, 1,677, 3,288 |
| Kingdoms of fewer than 300 persons, of more than 3,000 | 2, 25 | 2, 26 | 2, 30 |
| Prospects for cities and towns on show in a kingdom, mean | 12.58 | 12.55 | 12.52 |
| Settlements of a kingdom: cities, towns, villages, mean | 3.0, 9.5, 25.5 | 3.1, 9.5, 25.4 | 3.1, 9.5, 25.7 |
| Hamlets with elderwood | 39 | 52 | 52 |
| Kingdoms with a wonder | 106 | 106 | 106 |
| Wealth of the households of no faction: Common, Comfortable, Rich | 35.6, 20.7, 6.2 % | 35.5, 21.6, 7.0 % | 35.7, 21.2, 6.7 % |
| Servants | 24,580 | 26,651 | 26,198 |
| Miners, smelters, smiths | 808, 1,406, 3,567 | 788, 1,629, 3,918 | 833, 1,573, 4,113 |
| The need Food of the grown: mean satisfaction, pressing | 76.1, 8.9 % | 76.7, 8.5 % | 76.4, 8.7 % |

"Flat" and the resources of "now" were measured with the ranges of before; the households,
the servants and the vocations of "now" with the ranges as they were set again.

A resource by fifth of the hamlets, listed, now and (before):

| Resource | Poorest fifth | Middle fifth | Richest fifth | All |
|---|---|---|---|---|
| Grain | 37.5 % (40.6) | 43.7 % (43.8) | 45.4 % (42.6) | 42.8 % (43.0) |
| Livestock | 56.9 % (71.4) | 63.9 % (71.4) | 76.5 % (71.8) | 65.9 % (71.8) |
| Fish | 35.2 % (47.9) | 47.6 % (47.6) | 46.9 % (46.9) | 45.2 % (47.7) |
| Stone | 9.1 % (21.8) | 20.8 % (21.0) | 25.3 % (20.2) | 19.3 % (21.3) |
| Iron ore | 0.5 % (4.0) | 4.1 % (4.1) | 8.1 % (3.8) | 4.2 % (4.1) |
| Salt | 0.1 % (0.8) | 1.5 % (1.7) | 2.8 % (1.3) | 1.3 % (1.3) |
| Copper ore | 0.0 % (0.7) | 0.9 % (0.9) | 1.7 % (0.9) | 0.9 % (0.9) |
| Gold | 0.0 % (0.2) | 0.8 % (0.8) | 2.6 % (1.9) | 1.1 % (0.9) |
| Spices | 0.4 % (2.0) | 9.2 % (9.3) | 16.8 % (13.0) | 8.9 % (8.6) |
| Furs & ivory | 0.6 % (4.5) | 16.5 % (17.6) | 41.0 % (35.1) | 19.5 % (18.9) |
| Horses & pack animals | 50.5 % (64.8) | 60.9 % (67.7) | 65.8 % (64.6) | 59.6 % (66.0) |

**What it found, and what is open:**

- **The resources follow the field as asked.** The richest fifth of the land lists 9.2
  resources and the poorest 6.6, where they listed 8.6 and 7.8. The difference is largest
  for the costly ones: iron ore is in 8.1 % of the richest fifth and 0.5 % of the poorest.
- **The poorest fifth of the land has next to no ore, salt, stone or luxuries.** A boost
  falls to 0 at the lowest Prosperity, and a fifth of the map now lies below a rescaled
  0.2. Point 8 said the poor land gets nothing in return; this is how little it has.
- **The food moves little.** `food` is 0.355 on the poorest fifth and 0.433 on the richest:
  a tenth down and a tenth up. A food strength of 0.5 was ruled, to be measured first, and
  this is the measurement: a strength of 1 would about double the difference. The user ruled on it the same day: the strength stays 0.5.
- **Livestock, fish and horses are listed less often over all** (66, 45 and 60 % of the
  hamlets, where they were 72, 48 and 66 %). Many of their amounts lie just above 0.25, so
  the bend takes more of them below it in poor land than it lifts above it in rich land.
- **The persons of a kingdom spread a little more**, and no kingdom is emptied: point 3 can
  stay as it is.
- **The flat field alone changed little** but the ends of the field: the valuables are a
  little more common, the households a little richer, and nothing else moved.
- **The index uneven was off before the plan**: its range of 0.1 to 0.5 had 22 % of the
  kingdoms at 1, and 58 % with the flat field. It is set to the 10th and the 90th
  percentile now. The index of the Rich Prospects (0 to 9) is off in the same way, since the
  Prospects for villages are on show: its 90th percentile is 25. It was left: it is no part
  of this plan.
- **Not measured**: the kinds of lesser faction and the vocations by kind of place against
  the rule documents. docs/kingdom-statistics.md was not measured again.
