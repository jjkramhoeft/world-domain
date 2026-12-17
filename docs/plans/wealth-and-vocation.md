# Plan: the wealth of a family from its land, its trade and its kingdom

Status: implemented on 2026-12-17, as society-generation.md sections 6, 7 and 8. The user
ruled on its ten points that day: nine as recommended, and point 6 against it (the whole
sector Trade and transport follows the Trade factor). The part "Ruled on" holds them. The
user then said to build it and measure after, and ruled on the result that the households
may stay richer on the whole. The other numbers are first values and not ruled on. Where this plan and the rule document differ, the rule document holds: the part "As
built" at the end says what differs, what the measurement changed and what it found.

## What was asked

On 2026-12-17 the user asked whether the wealth of a family could be adjusted by the local
resources that fit its vocation, had a table of vocation to resources made, and then asked
for this plan:

- adjust wealth and vocation as discussed, with the table of vocation to resources;
- let the wealth of a family also be shaped by the Prosperity factor of the Prospect it
  lives on;
- let it also be shaped a bit by the wealth of its kingdom.

## What is now

**Wealth** is drawn in the Housed stage (society-generation.md section 6). A household of
no faction draws one of the five levels by the weights of the kind of its place:

| Kind | Destitute | Poor | Common | Comfortable | Rich |
|---|---|---|---|---|---|
| Village | 0.2 | 3 | 5 | 1 | 0.1 |
| Town | 1 | 3 | 4 | 2 | 0.3 |
| City | 1.5 | 3 | 3.5 | 2.5 | 0.8 |

A household of a faction draws by 0, 0, 1, 3, 2, and the first household of the ruling
faction is Rich. A wonder that raises wealth multiplies the weights of Comfortable and Rich
by 1.5 for the households of no faction near it. Nothing else is read: section 6 lists
"what the wealth of a household reads" as open.

**The vocation** is drawn in the Peopled stage, from the wealth (section 7): a person draws
among the vocations whose standing fits the wealth of its household, by their shares in the
place. The head of a household of a faction takes a vocation of its faction.

Three facts of the code decide what a plan can do:

- The wealth is written in one stage and the vocation in the next, and a kingdom only
  gains: the Peopled stage cannot change a wealth.
- The standing of a vocation is narrow. 38 of the 51 vocations have one standing, and one
  standing is one level of wealth: every farmer, herder, miner and weaver is in a Common
  household, every smith and mason in a Comfortable one. A rule that only picks the wealth
  "among the levels the vocation fits" changes nothing for them.
- A vocation knows no resource. Section 8 says it "does not yet hold its inputs and
  outputs". The nearest is the seat resources of the guilds (section 4.7).

**What already reads the Prosperity field**: the resources (the boost of silver, gold, gems,
furs, dyes, spices and stimulants), the potential population of a hamlet, the score of a
Prospect, and the index `wealth` of a kingdom (half of it is the mean Prosperity factor of
its Prospects, half the number of its Rich Prospects). So the three things this plan adds
overlap: rich land has more of the costly resources, a higher factor and a richer kingdom.
That is why the kingdom is asked to count "a bit".

## The rule proposed

All of it is in the Housed stage, for a household of no faction. The order is: the weights
of the place, a first wealth, the vocation of the head, then the wealth.

```
P      = ramp(the Prosperity factor of the Prospect of the place, 0.25, 0.75)
K      = the index wealth of the kingdom                          # section 4.3, 0 to 1
lean   = prosperity lean · (2·P − 1) + kingdom lean · (2·K − 1)   # 0.5 and 0.2

weight(level) = the weight of the kind of place · 2^(lean · (v − 2))     # v: 0 Destitute to 4 Rich
                · the wealth factor of a wonder for Comfortable and Rich, as now

first wealth  = by weight(level)
head vocation = fitting(first wealth), with the weights of the vocations leaned by the land (below)
fit           = the fit of the land for the head vocation; none for a vocation without a resource

wealth = first wealth + 1    with the chance up · max(0, 2·fit − 1)        # 0.5
         first wealth − 1    with the chance down · max(0, 1 − 2·fit)      # 0.25
         first wealth        otherwise, and for a vocation without a resource
         never above Rich or below Destitute
```

The servants, the sex and the age of the head are drawn as now, the servants by the wealth
as it ends.

**What the lean does.** The weight of Common never moves; each level above it is multiplied
by 2^lean per step, each below divided. For a town, at the three ends:

| Town | Destitute | Poor | Common | Comfortable | Rich |
|---|---|---|---|---|---|
| lean −0.7: poor Prospect in a poor kingdom | 20.5 % | 37.9 % | 31.1 % | 9.6 % | 0.9 % |
| lean 0: as now | 9.7 % | 29.1 % | 38.8 % | 19.4 % | 2.9 % |
| lean 0.7: rich Prospect in a rich kingdom | 3.7 % | 18.0 % | 38.9 % | 31.6 % | 7.7 % |

The Prosperity of the Prospect alone moves the lean by up to 0.5, the kingdom by up to 0.2.

**The fit of the land** for a vocation in a place:

```
land(place) = the hamlet of the place and its neighbouring hamlets of land in the same kingdom
a(r)        = the highest amount of the resource r in land(place), in the final form
g(r)        = ramp(a(r), 0.25, 0.6)                        # 0.25 is the amount a resource is listed at
main(v)     = the highest g of its main resources
              ramp(the Trade factor of the Prospect, 0.5, 1)            for a vocation of Trade and transport
fit(v)      = main(v)                                                   where it has no other resource
              0.75 · main(v) + 0.25 · the highest g of its other resources     where it has both
              none                                                      for a vocation without a main
```

**The weights of the vocations** change for every person, in the Housed stage for the head
and in the Peopled stage for the others:

```
weight(v, place) = as now · (low + (high − low) · fit(v))      # for a vocation with a fit
                   low, high = 0.25, 3     for the sector Land and water
                               0.5, 2      for the others
```

A place without ore has a quarter of the miners, a place on rich iron twice the smiths.

**What it gives.** A farmer is drawn in a Common household. On rich grain land half of them
end Comfortable, on thin land a quarter end Poor. A smith is drawn Comfortable, and ends
Rich on iron and Common without. So the wealth of a family has a cause that the family
holds: its trade and its land. A servant, a labourer, a priest or a beggar is moved by the
Prospect and the kingdom only.

**Why a first wealth.** The other order (the vocation first, then the wealth) needs the
shares of the vocations to give the wealth of a place, and they do not: the shares are
those of the labour force of a kingdom, and section 7 measures that they miss it in a town.
With a first wealth, the weights of a place, the standing and `fitting` stay as they are,
and the land is one step on top. With every new parameter at its neutral value the rule is
the one of today.

## The table of vocation to resources

As made on 2026-12-17, from the descriptions of `Vocation` and `Resource` and in line with
the seat resources of the guilds, with the rulings of points 5 and 6. It has no source
behind it. "Trade" is the Trade factor of the Prospect, which is no resource.

| Sector | Vocation | Main | Other |
|---|---|---|---|
| Land and water | Farmer | Grain | Produce, Fibre |
| | Gardener | Produce, Orchard | Herbs, Spices, Stimulants & sugar |
| | Herder | Livestock | Horses & pack animals |
| | Fisher | Fish | Salt |
| | Hunter | Wild food & game, Furs & ivory | |
| | Forester | Timber | Fuel |
| | Miner | Iron ore, Copper ore, Tin, Silver & lead, Gold, Gems & pearls | |
| | Quarryman | Stone | Clay, Crystal |
| | Salter | Salt | Fuel |
| Processing | Miller | Grain | |
| | Baker | Grain | Fuel |
| | Brewer | Grain | Orchard, Herbs, Stimulants & sugar |
| | Butcher | Livestock | Wild food & game, Salt |
| | Charcoal burner | Timber, Fuel | |
| | Smelter | Iron ore, Copper ore, Tin, Silver & lead, Gold | Fuel |
| | Tanner | Livestock | Reagents |
| | Weaver | Fibre | Livestock, Dyes |
| Craft | Smith | Iron ore | Fuel, Copper ore, Tin |
| | Carpenter | Timber | |
| | Shipwright | Timber | Fibre |
| | Mason | Stone | Clay |
| | Potter | Clay | Fuel |
| | Glassmaker | Crystal | Fuel, Reagents |
| | Leatherworker | Livestock | Furs & ivory |
| | Tailor | Fibre | Dyes, Furs & ivory |
| | Jeweller | Gold, Silver & lead, Gems & pearls | |
| | Artist | | Stone, Dyes |
| | Artificer | Arcane materials | Iron ore, Copper ore, Crystal |
| Trade and transport | Merchant | Trade | |
| | Shopkeeper | Trade | |
| | Carter | Trade | Horses & pack animals |
| | Sailor | Trade | |
| | Innkeeper | Trade | |
| Service | Healer | Herbs | Reagents, Spices |
| Supernatural | Mage | Arcane materials | Crystal |
| | Alchemist | Reagents | Herbs, Arcane materials, Spices |
| | Seer | | Herbs, Arcane materials |

35 vocations have a fit: 30 by a main resource and the five of Trade and transport by the
Trade factor. The Artist and the Seer have other resources only, and no fit. 14 have
nothing: Servant, Entertainer, Courtesan, Noble, Official, Soldier, Guard, Priest, Scribe,
Scholar, Labourer, Beggar, Thief and Bandit.

## Ruled on

The user ruled on 2026-12-17. Each point says what was ruled and what was turned down.

1. **A first wealth, then the vocation of the head, then the wealth**: as "The rule
   proposed" says. Turned down: the vocation first and the wealth from its standing, which
   takes the wealth weights of a place out of the rule.

2. **The shift is one level, up or down**: up with a chance of up to a half and down with a
   chance of up to a quarter. A head can then hold a vocation whose standing is one off the
   wealth of its household: a Comfortable farmer, a Common smith. The standing becomes
   where a vocation starts, not where it must be. Turned down: up only, and two levels.

3. **The households of a faction stay as they are.** Their wealth keeps its own weights, as
   it does beside a wonder: they are the leaders of the kingdom, 4.5 % of the households,
   and never below Common. The vocation of their head moves to the Housed stage with the
   others, unchanged. Turned down: to shift them by the land, or to treat them as the
   others.

4. **The land of a place is its hamlet and the hamlets beside it, in its kingdom**: the
   same reach as the wonder. A village works its land, and what a city draws from further
   off is trade. A place at a border reads fewer hamlets: the Housed stage reads its own
   kingdom only. Turned down: the hamlet alone, and the whole county.

5. **Spices and Stimulants & sugar are other resources of the Gardener**, and Dyes stays as
   it stands (the dyer is a variant of the Weaver). They count a quarter of a fit. Turned
   down: main resources of the Farmer, of the Merchant, and leaving them out.

6. **The whole sector Trade and transport follows the Trade factor of the Prospect**:
   Merchant, Shopkeeper, Carter, Sailor and Innkeeper, with ramp(Trade, 0.5, 1) as in the
   index `trade` in the place of a main resource. Recommended was the Merchant and the
   Innkeeper only. The plan's own reading, not ruled on: the Carter keeps Horses & pack
   animals as its other resource, a quarter of its fit.

7. **The servants and the labourers have no fit.** They are a third of the persons with a
   vocation. The lean of the Prospect and the kingdom reaches their households, and a
   servant has the wealth of the house it serves. Turned down: a labourer that follows the
   food of the land.

8. **Fuel counts as any other resource of the second column**: a quarter of the fit of the
   seven vocations that list it. Turned down: Fuel as a cap that never raises.

9. **The household keeps why.** The Stub of a household gains the vocation of its head and
   its `Fortune`: up, down or none, with the resource that gave it, or the trade. No rule
   reads the fortune; it is there for play, so that the topic "How you fare" and the text
   of a place can say "the iron has been good to us". Without it the reason cannot be found
   again but by drawing the household a second time.

10. **The player can always take the vocation of the head of its home**, whatever the
    wealth ended as. The start demo refuses a vocation by the standing alone today.

## To measure

Before the build, on the 196 kingdoms of section 6 (7 × 7 around (0, 0) of `cellgen`,
`atlas`, `ember` and `tide`), with the rule tried beside the one of today:

- The Prosperity factor of a Prospect that holds a city, a town and a village: the 10th,
  the 50th and the 90th percentile. The ramp of P should run between the outer two, and its
  middle should be the median, so that the lean adds nothing on average.
- The index wealth of the kingdoms: whether its median is near 0.5.
- For each of the 27 resources, the highest amount in the land of a place: how many places
  have it at 0.25 and at 0.6. The ramp of g is one for all resources, and may need to be
  one per resource, as the indices of section 4.3 have.
- For each vocation with a fit: how many heads hold it, the mean fit, and how many
  households go up and down. Grain and Livestock will move most households, ore and gems a
  few.
- The wealth of all households, by kind of place, against the shares of today (Destitute
  7.8 %, Poor 29.2 %, Common 41.9 %, Comfortable 17.1 %, Rich 3.9 %). Whether the shares
  are to stay or may move is the user's to say once they are seen.
- The most held vocations by kind of place, against those of section 7.
- How far the three causes overlap: the wealth of the households on the richest and the
  poorest tenth of the Prospects.
- What follows from wealth: the servants (they are taken from the persons of the place),
  the readers (section 12.4), the needs that read the wealth (Food, Rest, Income, Shelter)
  and the stress.

## What changes

New parameters, each with a `[Description]` and a `[Range]`:

| Parameter | Default | Neutral |
|---|---|---|
| Prosperity lean | 0.5 | 0 |
| Prosperity lean range | 0.25 to 0.75 | |
| Kingdom lean | 0.2 | 0 |
| Resource range: the amounts between which the fit of a resource rises | 0.25 to 0.6 | |
| Other resource share | 0.25 | |
| Wealth up chance, wealth down chance | 0.5, 0.25 | 0, 0 |
| Vocation weight on the land, low and high: Land and water | 0.25, 3 | 1, 1 |
| Vocation weight on the land, low and high: the other sectors | 0.5, 2 | 1, 1 |

1. `Vocation` (`model/static`): `MainResources` and `OtherResources`, the table above, and
   the same table in society-generation.md section 8: change them together.
2. `Household` (`model`): `HeadVocation` and, by point 9, `Fortune`. Both are `init`.
3. `HouseholdRules`: the lean of the weights, the first wealth, the vocation of the head,
   the shift. A household of no faction takes two more numbers from the stream of its place
   (0x4d02), after the six it takes now: the vocation and the shift. A household of a
   faction takes one more from its stream (0x4d01) for the vocation. No new purpose.
4. `HouseholdBuilder`: the fits of every place (`HouseholdPlace` gains them) from the final
   form of the hamlets, which the Elevated stage wrote, the Prosperity factor of the
   Prospect and the index wealth of the kingdom, made again from its Prospects as
   `FactionRules` makes it.
5. `PersonRules`: the head has the vocation of its household. `FittingVocation` and
   `WeightIn` move to where both stages reach them and read the fit. The number the head
   took for its vocation stays in the stream, unread, so that no other draw of a person
   moves.
6. society-generation.md: section 1.1 (the table of what is specified), 6 (the rule, the
   Stub, the parameters, the open point on what wealth reads), 7 (the vocation), 8 (the
   table, and "inputs and outputs" in part). The readme: "Household" and "Vocation and
   tool". map-generation.md section 20.5 where it repeats the rule of the wonder.
7. The start demo, by point 10. The map demo: the vocation of the head and the fortune in
   the info of a household.
8. Tests: the reference hashes of the Housed and the Peopled stage are set again, since
   every world changes. New: the table against its rules without a world (a resource is
   not named twice for a vocation), the wealth of every household of three kingdoms
   against the rule, a head whose vocation is at most one standing off its wealth, and the
   neutral parameters giving the wealth weights of the place alone.
9. docs/kingdom-statistics.md is a snapshot and grows older: its households, persons and
   stats were measured with the wealth of today.

## What it does not do

- No economy: nothing is made, carried, sold or used up, and a resource is not shared out
  among the households that live off it. Ten smiths on one seam are each as well off as
  one.
- Nothing changes in play: the wealth of a household is the one of the start of play.
- The by-work, the variants and the inputs and outputs of a vocation (section 8) stay
  open. The table is a first step to the inputs.

## As built

Built on 2026-12-17. The rule is society-generation.md section 6 (the wealth), section 7
(the fit of the land and the weights of the vocations) and section 8 (the table).

**What the measurement changed: the fit of a resource.** The plan read the highest amount
of a resource around a place through one ramp, 0.25 to 0.6. Measured on the 196 kingdoms,
that amount is at the top for nearly every place: a settlement stands where the land is
good, so Grain was at 0.6 or more around 83 % of the places, and Livestock, Timber, Fibre
and nine more the same. The mean fit of a farmer was 0.95, 47 % of the farmers went up a
level and 0.7 % down, 22 % of all heads with a vocation went up, Common fell from 42 % to
25 % of the households and Rich rose from 3.5 % to 9.3 %, and the servants doubled.

As built, a place is read beside the other settlements of its kingdom: the mean amount of
the resource over the hamlet of the place and its neighbours, over the mean of that amount
over the settlements of the kingdom, through a ramp from 0 to 2. A place with the mean of
its kingdom has a half, which moves nobody; one with twice the mean has 1; and a kingdom
whose settlements have none of a resource gives 0 everywhere. The median place has 0.47
to 0.53 in every common resource. A rare resource (the ores, Salt, Crystal, Reagents,
Arcane materials) is a quarter or less for 75 to 98 % of the places and three quarters or
more for nearly all the rest. What the rule
loses: a farmer of a kingdom of thin grain is as well off beside its neighbours as one of
a grain kingdom. The Prosperity of the Prospect and the wealth of the kingdom carry the
difference between kingdoms.

**What else differs from the plan:**

- The vocation of the head takes no new number. It is drawn in the Housed stage with the
  first number of the stream of the persons of the household (0x4e01), which drew it
  before. So the head of a household of a faction has the vocation it had. A household of
  no faction takes one more number from the stream of its place, for the shift, not two.
- `VocationRules` (`WorldGenerator/People`) holds the vocation of a person by its place
  and the fit of the land. `HouseholdRules` and `PersonRules` both use it, and
  `HouseholdPlace` holds the land of a place (`PlaceLand`).
- The Carter keeps Horses & pack animals as its other resource, which point 6 left to the
  plan. Horses & pack animals is then no vocation's main resource, with Dyes, Spices and
  Stimulants & sugar.
- A fortune is named by the main resource the place is best off in, the first of equals,
  for a move down too. `Household.Fortune` is a `HouseholdFortune` (`model/helpers`): up or
  down, and the resource, or none for the trade.
- The fit ranges and the four factors on the weights are in `People` of the Parameter
  Set, the leans and the two chances in `Housing`.
- The map demo shows the fortune in the info of a household and on the page of a person.
  It does not show the vocation of the head apart from the head.
- Nothing in `Play` reads the fortune yet: the topic "How you fare" has no words for it.

**Measured** on the 196 kingdoms (7 × 7 around (0, 0) of `cellgen`, `atlas`, `ember` and
`tide`): 361,134 persons in 110,252 households, 1,132 of a faction, in 7,466 settlements.
"Before" is the same kingdoms with the leans and the chances at 0 and the factors at 1.
`WealthMeasures` in `WorldGenerator.Tests` writes it, with `WEALTH_MEASURE=1`.

| Fact | Value |
|---|---|
| The Prosperity factor of the Prospect of a settlement: 10th, 50th, 90th percentile | 0.27, 0.53, 0.77, the same for the three kinds. The ramp of 0.25 to 0.75 stands |
| The index wealth of a kingdom: 10th, 50th, 90th percentile | 0.01, 0.38, 0.80. The median is not a half: the kingdom leans down more often than up |
| The lean of a settlement: 10th, 50th, 90th percentile, and mean | −0.55, 0.05, 0.55, and 0.03 |
| Heads of no faction whose vocation has a fit | 53.9 % of those with a vocation |
| Moved up, moved down | 7.0 %, 1.7 % of the heads of no faction with a vocation |
| Wealth of the households of no faction, before | Destitute 7.8 %, Poor 29.6 %, Common 42.1 %, Comfortable 17.0 %, Rich 3.5 % |
| Wealth of the households of no faction | Destitute 8.0 %, Poor 29.6 %, Common 35.5 %, Comfortable 21.0 %, Rich 6.0 % |
| On the poorest tenth of the settlements by Prosperity | Destitute 15.7 %, Poor 39.5 %, Common 30.6 %, Comfortable 12.3 %, Rich 2.1 % |
| On the richest tenth | Destitute 3.9 %, Poor 21.2 %, Common 35.8 %, Comfortable 28.5 %, Rich 10.6 % |
| Servants, before and now | 17,470 and 24,362 |
| Grown readers | 16.0 %, against the 13.1 % of section 12.6 |

The heads of no faction by vocation, before and now, with the mean fit and how many were
moved up and down:

| Vocation | Before | Now | Mean fit | Up | Down |
|---|---|---|---|---|---|
| Farmer | 18,609 | 19,255 | 0.56 | 13.1 % | 3.0 % |
| Weaver | 6,537 | 5,898 | 0.60 | 14.5 % | 2.1 % |
| Herder | 4,198 | 4,636 | 0.51 | 5.7 % | 2.3 % |
| Brewer | 3,791 | 4,087 | 0.61 | 15.2 % | 2.1 % |
| Carpenter | 2,141 | 2,366 | 0.56 | 12.4 % | 2.6 % |
| Healer | 1,995 | 1,957 | 0.49 | 4.1 % | 3.3 % |
| Gardener | 1,581 | 1,911 | 0.61 | 13.1 % | 2.2 % |
| Shopkeeper | 2,141 | 1,666 | 0.60 | 20.1 % | 5.1 % |
| Miller | 1,418 | 1,649 | 0.61 | 15.0 % | 2.5 % |
| Tailor | 1,071 | 1,379 | 0.64 | 16.2 % | 0.9 % |
| Carter | 1,760 | 1,337 | 0.52 | 13.2 % | 4.3 % |
| Smith | 1,371 | 1,193 | 0.46 | 15.8 % | 10.3 % |
| Leatherworker | 1,079 | 1,189 | 0.52 | 6.9 % | 2.0 % |
| Sailor | 1,316 | 1,083 | 0.65 | 25.0 % | 3.5 % |
| Fisher | 1,062 | 951 | 0.44 | 4.2 % | 5.2 % |
| Mason | 889 | 908 | 0.47 | 11.2 % | 6.8 % |
| Forester | 801 | 869 | 0.58 | 13.9 % | 2.3 % |
| Innkeeper | 754 | 790 | 0.64 | 23.2 % | 3.9 % |
| Hunter | 563 | 760 | 0.72 | 25.4 % | 1.7 % |
| Charcoal burner | 514 | 656 | 0.58 | 12.7 % | 2.3 % |
| Baker | 548 | 645 | 0.61 | 14.9 % | 0.9 % |
| Quarryman | 522 | 619 | 0.59 | 19.1 % | 4.4 % |
| Smelter | 653 | 598 | 0.55 | 21.6 % | 8.2 % |
| Butcher | 455 | 524 | 0.56 | 7.8 % | 0.8 % |
| Potter | 585 | 506 | 0.54 | 5.3 % | 1.2 % |
| Tanner | 558 | 389 | 0.42 | 1.0 % | 5.9 % |
| Miner | 375 | 320 | 0.83 | 38.4 % | 4.4 % |
| Merchant | 223 | 290 | 0.69 | 0 % | 2.8 % |
| Shipwright | 161 | 172 | 0.58 | 9.3 % | 2.9 % |
| Salter | 130 | 49 | 0.29 | 14.3 % | 20.4 % |
| Jeweller | 70 | 45 | 0.37 | 0 % | 22.2 % |
| Glassmaker | 33 | 40 | 0.29 | 2.5 % | 12.5 % |
| Alchemist | 35 | 33 | 0.20 | 0 % | 15.2 % |
| Artificer | 2 | 3 | 0.42 | 0 % | 33.3 % |
| Mage | 4 | 2 | 0.00 | 0 % | 0 % |

What moved a wealth, up and down: Grain 3,479 and 713, Fibre 1,082 and 133, the trade 966
and 220, Timber 508 and 93, Livestock 389 and 158, Iron ore 352 and 186, Stone 220 and 89,
Furs & ivory 170 and 0, Orchard 152 and 13, Herbs 80 and 65, Produce 98 and 29, Fish 40
and 49, Gold 32 and 10; every other resource fewer than 40 households.

**What it found, and what is open:**

- **The households are richer on the whole.** Common falls from 42 % to 36 %, Comfortable
  and Rich rise from 20.5 % to 27 %, and the servants are 39 % more. A household is moved
  up four times as often as down: the chance up is twice the chance down (point 2), and a
  head is more often drawn into a vocation where the land fits it. A lean also adds more
  to a weight where it is high than it takes where it is low. The user ruled on
  2026-12-17 that the shares stay there: do not set the chances or the leans to bring them
  back.
- **A Rich head is never moved up**, so the Merchant, the Jeweller, the Artificer, the
  Mage and the Alchemist can only fall. The Jeweller falls in 22 % of its households.
- **Grain moves the most households**, as expected: 4,192 of the 9,495 that were moved.
  Iron ore moves 538, and the other ores, the gems and the salt together 116.
- **The Salter is rare now**: 49 heads against 130. Salt is in 3.7 % of the places, and a
  salter elsewhere has a quarter of its weight.
- **The Mage has a fit of 0** in both of its households: no place of theirs is near Arcane
  materials. The heads of a circle are not counted here, and are not moved.
- **Not measured**: the needs and the stress against before. The mean stress of 42,994
  persons is 29.7 now; section 13 measured its own on another sample.
- docs/kingdom-statistics.md was not measured again.
