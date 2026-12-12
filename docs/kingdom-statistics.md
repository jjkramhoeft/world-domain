# Statistics of 200 kingdoms across 4 seeds

Measured 2026-12-12 at generator version 1 with the default Parameter Set. What this note says about the generator was true on that date; a change of the rules changes the numbers.

## Method

200 kingdoms were taken to the Peopled stage: 50 from each of the seeds `cellgen` (the default), `atlas`, `ember` and `tidewater`.

- **Sample:** the block of kingdoms from K(-5, -2) to K(4, 2) in each world, 10 columns by 5 rows. The block is the same in every seed, so the seeds differ only by the seed.
- **Generation:** `World.Advance(id, KingdomStage.Peopled)` for each kingdom, one world per seed, each in its own process. The world evicted the oldest kingdoms as it went; an evicted kingdom comes back identical, so this changes no number.
- **What was read:** the model as the generator wrote it, nothing recomputed: counties and hamlets (the final form of each land hamlet), the wonder, the potential population, the factions, the settlements and their routes, the households and every person with its looks and stats.
- **How to read the numbers:** a mean is over kingdoms unless the line says per hamlet, per settlement, per household or per person. p10 and p90 are the 10th and 90th percentiles. Abilities, heights and weights are of grown persons (18 and older), so children do not pull them down.
- **Tool:** a throwaway console program outside the repository; it is not kept.

## Geography

The average kingdom has 13 counties and 210 hamlets, of which 10 counties and 165 hamlets are land. Every kingdom of the sample holds land (the smallest has 19 land hamlets), 80 % hold both land and sea, and 97 % have sea access.

| Measure (mean per kingdom) | cellgen | atlas | ember | tidewater | All | p10 – p90 | Min – max |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Counties | 13.1 | 12.7 | 13.6 | 13.1 | 13.1 | 7 – 19 | 3 – 27 |
| Land counties | 10.6 | 10.0 | 10.8 | 10.1 | 10.4 | 5 – 17 | 1 – 27 |
| Ocean counties | 2.5 | 2.7 | 2.8 | 2.9 | 2.7 | 0 – 7 | 0 – 18 |
| Hamlets | 210 | 202 | 217 | 209 | 210 | 125 – 296 | 51 – 375 |
| Land hamlets | 168 | 161 | 171 | 161 | 165 | 78 – 262 | 19 – 375 |
| Land share of hamlets | 81 % | 78 % | 79 % | 76 % | 78 % | 48 – 100 % | 16 – 100 % |
| Coastal share of land hamlets | 13 % | 15 % | 15 % | 14 % | 14 % | 4 – 26 % | 0 – 51 % |
| Mean height of land (m) | 222 | 210 | 190 | 190 | 203 | 123 – 288 | 72 – 462 |
| Highest hamlet (m, mean height) | 1005 | 945 | 839 | 846 | 909 | 389 – 1537 | 170 – 2255 |
| Lakes | 5.2 | 4.9 | 5.4 | 5.0 | 5.1 | 1 – 11 | 0 – 17 |
| River systems (trees) | 5.1 | 5.1 | 5.2 | 5.1 | 5.1 | 2 – 8 | 1 – 16 |
| River nodes | 1307 | 1279 | 1318 | 1247 | 1288 | 582 – 2063 | 162 – 2917 |
| Largest river flow | 689 | 677 | 719 | 624 | 677 | 202 – 1298 | 6 – 3517 |

- **Kingdom shape:** 161 kingdoms (80.5 %) hold land and ocean, 39 (19.5 %) only land; 7 have no sea access (3 cellgen, 1 atlas, 3 tidewater).
- **Hamlets per county:** 15.9 on land and 16.1 at sea, median 14 for both; the largest land county holds 59 hamlets.
- **Lakes:** 1,027 lakes in all, 6.6 km² on average (median 4.7 km², largest 19.6 km²).
- **Hamlet heights:** the mean height of a land hamlet is 206 m, median 155 m, p90 415 m, highest 2,255 m.

### Counties by elevation

| Elevation | cellgen | atlas | ember | tidewater | All | Share |
| --- | --- | --- | --- | --- | --- | --- |
| Lowland | 247 | 224 | 241 | 237 | 949 | 36.2 % |
| Flat land | 192 | 182 | 219 | 199 | 792 | 30.2 % |
| Ocean | 126 | 133 | 142 | 147 | 548 | 20.9 % |
| Hills | 44 | 49 | 44 | 39 | 176 | 6.7 % |
| Mountains | 45 | 46 | 36 | 32 | 159 | 6.1 % |
| **Total** | 654 | 634 | 682 | 654 | 2,624 | |

### Bedrock of land counties

| Bedrock | cellgen | atlas | ember | tidewater | All | Share |
| --- | --- | --- | --- | --- | --- | --- |
| Unconsolidated cover | 161 | 138 | 161 | 129 | 589 | 28.4 % |
| Clastic basin | 123 | 125 | 130 | 128 | 506 | 24.4 % |
| Carbonate platform | 71 | 80 | 71 | 99 | 321 | 15.5 % |
| Crystalline shield | 63 | 58 | 68 | 66 | 255 | 12.3 % |
| Flood basalt | 39 | 24 | 38 | 29 | 130 | 6.3 % |
| Fold belt | 22 | 26 | 28 | 25 | 101 | 4.9 % |
| Volcanic arc | 18 | 18 | 20 | 10 | 66 | 3.2 % |
| Granite intrusion | 15 | 20 | 14 | 12 | 61 | 2.9 % |
| Ophiolite | 16 | 12 | 10 | 9 | 47 | 2.3 % |
| **Total** | 528 | 501 | 540 | 507 | 2,076 | |

## Biomes, resources, flora and fauna

A kingdom holds 13.7 of the 17 biomes and 22.8 of the 27 resources on average. Every land hamlet lists 8.4 resources, 4.4 kinds of flora and 4.5 kinds of fauna. The counts below are of the 33,083 land hamlets in their final form (Elevated stage).

| Measure | cellgen | atlas | ember | tidewater | All | p10 – p90 | Min – max |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Biomes per kingdom | 14.0 | 14.1 | 13.9 | 13.0 | 13.7 | 11 – 16 | 2 – 17 |
| Resources per kingdom | 22.7 | 22.9 | 23.2 | 22.3 | 22.8 | 20 – 26 | 5 – 27 |
| Listed resources per land hamlet | 8.33 | 8.53 | 8.29 | 8.45 | 8.40 | 2 – 13 | 0 – 18 |
| Food per land hamlet | 0.40 | 0.41 | 0.40 | 0.43 | 0.41 | 0.04 – 0.91 | 0 – 1.00 |
| Wealth per land hamlet | 0.30 | 0.30 | 0.29 | 0.29 | 0.29 | 0 – 0.68 | 0 – 2.44 |
| Flora per land hamlet | 4.40 | 4.40 | 4.41 | 4.40 | 4.41 | 3 – 6 | 3 – 6 |
| Fauna per land hamlet | 4.48 | 4.51 | 4.51 | 4.52 | 4.50 | 3 – 6 | 3 – 6 |

- **Estimate against final:** the final biome of a land hamlet equals its estimated biome in 87.7 % of hamlets; 12.3 % change when the height map is laid.
- **Resource origin:** 95.8 % of listed resources are Potential, 4.2 % Deposits.
- **Sea:** ocean hamlets list Fish (77 %), Wild food & game (12 %), Furs & ivory (9 %) and Gems & pearls (0.8 %).

### Biomes of land hamlets

No biome dominates: the largest, Hot desert, covers 10.5 % of land hamlets, and 15 of the 17 biomes each cover 3 % or more. Volcano is the rare one, 25 hamlets in 200 kingdoms.

| Biome | cellgen | atlas | ember | tidewater | All | Share |
| --- | --- | --- | --- | --- | --- | --- |
| Hot desert | 834 | 770 | 973 | 894 | 3,471 | 10.5 % |
| Boreal forest | 915 | 891 | 742 | 710 | 3,258 | 9.8 % |
| Cold desert | 709 | 599 | 814 | 780 | 2,902 | 8.8 % |
| Woodland & shrubland | 531 | 611 | 539 | 676 | 2,357 | 7.1 % |
| Temperate rain forest | 570 | 580 | 710 | 466 | 2,326 | 7.0 % |
| Tropical dry forest | 536 | 517 | 544 | 542 | 2,139 | 6.5 % |
| Ice & snow | 567 | 501 | 518 | 531 | 2,117 | 6.4 % |
| Temperate broadleaf forest | 536 | 478 | 585 | 443 | 2,042 | 6.2 % |
| Savanna | 503 | 475 | 566 | 492 | 2,036 | 6.2 % |
| Tundra | 533 | 577 | 459 | 396 | 1,965 | 5.9 % |
| Temperate mixed forest | 481 | 417 | 435 | 460 | 1,793 | 5.4 % |
| Thorn scrub | 408 | 414 | 404 | 436 | 1,662 | 5.0 % |
| Tropical rain forest | 449 | 379 | 333 | 412 | 1,573 | 4.8 % |
| Temperate grassland | 329 | 370 | 406 | 431 | 1,536 | 4.6 % |
| Cold steppe | 267 | 278 | 343 | 231 | 1,119 | 3.4 % |
| Mangrove | 220 | 199 | 181 | 162 | 762 | 2.3 % |
| Volcano | 7 | 5 | 5 | 8 | 25 | 0.1 % |
| **Total** | 8,395 | 8,061 | 8,557 | 8,070 | 33,083 | |

### Resources listed in land hamlets

A count is the number of land hamlets that list the resource.

| Resource | Group | cellgen | atlas | ember | tidewater | All | Share of hamlets |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Clay | Materials | 6,917 | 6,654 | 7,295 | 6,880 | 27,746 | 83.9 % |
| Wild food & game | Food | 6,408 | 6,333 | 6,414 | 6,011 | 25,166 | 76.1 % |
| Livestock | Food | 5,890 | 5,966 | 6,255 | 5,787 | 23,898 | 72.2 % |
| Herbs | Materials | 6,029 | 5,910 | 5,972 | 5,656 | 23,567 | 71.2 % |
| Fuel | Fuel | 5,816 | 5,763 | 5,927 | 5,552 | 23,058 | 69.7 % |
| Timber | Materials | 5,672 | 5,551 | 5,660 | 5,429 | 22,312 | 67.4 % |
| Horses & pack animals | Animals | 5,312 | 5,247 | 5,775 | 5,571 | 21,905 | 66.2 % |
| Fibre | Materials | 4,039 | 4,047 | 4,237 | 4,273 | 16,596 | 50.2 % |
| Produce | Food | 4,067 | 3,960 | 4,133 | 4,196 | 16,356 | 49.4 % |
| Orchard | Food | 4,020 | 3,938 | 4,090 | 4,163 | 16,211 | 49.0 % |
| Fish | Food | 4,068 | 4,077 | 4,011 | 3,916 | 16,072 | 48.6 % |
| Grain | Food | 3,548 | 3,515 | 3,717 | 3,724 | 14,504 | 43.8 % |
| Stone | Materials | 1,957 | 1,905 | 1,550 | 1,692 | 7,104 | 21.5 % |
| Stimulants & sugar | Luxuries | 1,779 | 1,709 | 1,745 | 1,670 | 6,903 | 20.9 % |
| Furs & ivory | Luxuries | 1,642 | 1,505 | 1,474 | 1,282 | 5,903 | 17.8 % |
| Dyes | Luxuries | 907 | 946 | 907 | 925 | 3,685 | 11.1 % |
| Spices | Luxuries | 744 | 658 | 661 | 511 | 2,574 | 7.8 % |
| Iron ore | Metals | 378 | 309 | 367 | 331 | 1,385 | 4.2 % |
| Crystal | Materials | 144 | 141 | 133 | 129 | 547 | 1.7 % |
| Salt | Materials | 112 | 132 | 140 | 104 | 488 | 1.5 % |
| Arcane materials | Luxuries | 96 | 82 | 96 | 84 | 358 | 1.1 % |
| Copper ore | Metals | 90 | 88 | 70 | 65 | 313 | 0.9 % |
| Reagents | Materials | 114 | 81 | 64 | 50 | 309 | 0.9 % |
| Gems & pearls | Luxuries | 77 | 93 | 79 | 46 | 295 | 0.9 % |
| Gold | Metals | 63 | 62 | 76 | 67 | 268 | 0.8 % |
| Silver & lead | Metals | 51 | 45 | 40 | 52 | 188 | 0.6 % |
| Tin | Metals | 21 | 28 | 26 | 27 | 102 | 0.3 % |

By group, the 277,813 listings are 40.4 % Food, 35.5 % Materials, 8.3 % Fuel, 7.9 % Animals, 7.1 % Luxuries and 0.8 % Metals.

## Wonders

107 of the 200 kingdoms (53.5 %) hold a wonder, of 61 different types; no type was placed more than 5 times. Ember (30) and tidewater (31) hold more than cellgen (24) and atlas (22).

| Measure | cellgen | atlas | ember | tidewater | All | Share |
| --- | --- | --- | --- | --- | --- | --- |
| Kingdoms with a wonder | 24 | 22 | 30 | 31 | 107 | 53.5 % of kingdoms |
| Natural | 16 | 14 | 15 | 24 | 69 | 64.5 % of wonders |
| Ancient | 7 | 7 | 13 | 7 | 34 | 31.8 % |
| Magical | 1 | 1 | 2 | 0 | 4 | 3.7 % |
| Uncommon | 17 | 12 | 20 | 22 | 71 | 66.4 % |
| Rare | 7 | 10 | 10 | 9 | 36 | 33.6 % |
| Gives a resource | 11 | 10 | 13 | 15 | 49 | 45.8 % |
| Raises wealth | 5 | 5 | 8 | 6 | 24 | 22.4 % |
| Type favours a race | 5 | 5 | 10 | 5 | 25 | 23.4 % |

- **Favoured race:** every one of the 25 wonders whose type favours a race found that race in its kingdom. Stillfaces are favoured 5 times, Gnomes and Duskreaders 3 times each, and 9 other races once or twice.
- **Most placed types:** Bog road and Termite city 5 each; Tar pits, Round towers, Stone eggs and Crooked wood 4 each; Thaw pit, Walking stones, Elder tree, Maelstrom, Stone ring and Booming shore 3 each. 18 types were placed twice and 31 once.
- **Not drawn:** 79 of the 140 types never appear in these 200 kingdoms. The list holds 59 Uncommon and 81 Rare types; Uncommon types weigh 3 to the 1 of a Rare type, which would give 69 % to 31 %; the sample has 66 % to 34 %.

## Races and population

Every kingdom holds exactly 6 races: 4 main races and 2 minorities. The average kingdom has 1,779 persons (median 1,678, p10 783, p90 2,970), from 31 to 4,639. The largest race holds 28 % of its kingdom on average (19 % to 36 %).

| Measure (mean per kingdom) | cellgen | atlas | ember | tidewater | All |
| --- | --- | --- | --- | --- | --- |
| Persons | 1,774 | 1,760 | 1,829 | 1,753 | 1,779 |
| Share of the largest race | 27 % | 27 % | 28 % | 29 % | 28 % |

The potential population of the Planned stage, the persons of the settlements and the persons generated at the Peopled stage are the same number in every one of the 200 kingdoms.

### Largest race of a kingdom

| Race | cellgen | atlas | ember | tidewater | All |
| --- | --- | --- | --- | --- | --- |
| Midlanders | 21 | 21 | 12 | 20 | 74 |
| Canal folk | 14 | 15 | 23 | 10 | 62 |
| Saltroad folk | 5 | 7 | 10 | 7 | 29 |
| Sunlanders | 6 | 5 | 5 | 10 | 26 |
| Northmen | 2 | 1 | 0 | 2 | 5 |
| Grass riders | 1 | 0 | 0 | 1 | 2 |
| Orcs | 1 | 0 | 0 | 0 | 1 |
| Rainkeepers | 0 | 1 | 0 | 0 | 1 |

### The 28 races

Kingdoms = in how many of the 200 kingdoms the race lives; Main and Minority split that count by standing. Persons are all 355,825 persons of the sample.

| Race | Kingdoms | Main | Minority | Persons | Share of persons |
| --- | --- | --- | --- | --- | --- |
| Canal folk | 183 | 182 | 1 | 81,189 | 22.8 % |
| Midlanders | 154 | 151 | 3 | 69,139 | 19.4 % |
| Saltroad folk | 125 | 118 | 7 | 51,849 | 14.6 % |
| Sunlanders | 127 | 120 | 7 | 46,273 | 13.0 % |
| Rainkeepers | 89 | 82 | 7 | 25,468 | 7.2 % |
| Orcs | 74 | 58 | 16 | 22,897 | 6.4 % |
| Northmen | 60 | 45 | 15 | 14,670 | 4.1 % |
| Halflings | 34 | 18 | 16 | 8,284 | 2.3 % |
| Grass riders | 41 | 22 | 19 | 7,463 | 2.1 % |
| Elves | 21 | 2 | 19 | 2,789 | 0.8 % |
| Catfolk | 17 | 0 | 17 | 2,611 | 0.7 % |
| Gnomes | 17 | 0 | 17 | 2,172 | 0.6 % |
| Noonfolk | 20 | 0 | 20 | 2,036 | 0.6 % |
| Stillfaces | 19 | 0 | 19 | 1,707 | 0.5 % |
| Duskreaders | 18 | 0 | 18 | 1,680 | 0.5 % |
| Lanternkin | 18 | 0 | 18 | 1,657 | 0.5 % |
| Brinefolk | 19 | 0 | 19 | 1,565 | 0.4 % |
| Amberbloods | 17 | 0 | 17 | 1,467 | 0.4 % |
| Widegaze | 16 | 0 | 16 | 1,388 | 0.4 % |
| Swiftborn | 15 | 0 | 15 | 1,346 | 0.4 % |
| Flinchless | 16 | 0 | 16 | 1,331 | 0.4 % |
| Dwarves | 15 | 0 | 15 | 1,169 | 0.3 % |
| Twofold | 15 | 2 | 13 | 1,150 | 0.3 % |
| Boughwalkers | 15 | 0 | 15 | 1,075 | 0.3 % |
| Hoarkin | 14 | 0 | 14 | 966 | 0.3 % |
| Bitterbloods | 15 | 0 | 15 | 880 | 0.2 % |
| Hearthbloods | 13 | 0 | 13 | 849 | 0.2 % |
| Shoalfolk | 13 | 0 | 13 | 755 | 0.2 % |

Nine races make 92 % of all persons. The other 19 live in 13 to 21 kingdoms each, nearly always as a minority; only Elves and Twofold are ever a main race (twice each).

## Factions

A kingdom has 2.8 factions on average (1 to 6): the ruling faction, an opposition in 44.5 % of kingdoms and 1.3 lesser factions. The ruling faction holds a grip of 0.55 (p10 0.34, p90 0.76).

| Measure | cellgen | atlas | ember | tidewater | All |
| --- | --- | --- | --- | --- | --- |
| Factions per kingdom | 2.92 | 2.84 | 2.70 | 2.60 | 2.77 |
| Lesser factions per kingdom | 1.32 | 1.40 | 1.26 | 1.30 | 1.32 |
| Kingdoms with an opposition | 30 | 22 | 22 | 15 | 89 (44.5 %) |
| Grip of the ruling faction | 0.52 | 0.52 | 0.54 | 0.60 | 0.55 |
| Fit of a lesser faction | 0.86 | 0.86 | 0.88 | 0.87 | 0.87 |

Tidewater has the fewest oppositions (15 of 50) and the firmest grip (0.60): the two go together, since an opposition rises with the tension of a kingdom and the grip is 1 − the tension.

### Type of faction by role

| Type | Ruling | Opposition | Lesser |
| --- | --- | --- | --- |
| Family | 88 (44.0 %) | 33 (37.1 %) | 3 (1.1 %) |
| Place | 35 (17.5 %) | 16 (18.0 %) | 9 (3.4 %) |
| Belief | 30 (15.0 %) | 12 (13.5 %) | 26 (9.8 %) |
| Race | 24 (12.0 %) | 12 (13.5 %) | 38 (14.4 %) |
| Vocation | 19 (9.5 %) | 15 (16.9 %) | 177 (67.0 %) |
| Magic | 4 (2.0 %) | 1 (1.1 %) | 11 (4.2 %) |
| **Total** | 200 | 89 | 264 |

### Forms

- **Ruling (200):** Crown 88, Temple state 30, Commune 21, Merchant republic 19, Free city 14, Horde 13, Clan 7, Hold 4, Magocracy 4.
- **Opposition (89):** House 33, Guild 15, Free city 9, Order 7, Commune 7, Horde 6, Sect 5, Clan 4, Hold 2, Cabal 1.
- **Lesser (264):** Guild 177, Enclave 38, Order 26, Circle 11, Chartered town 9, House 3.
- **Kinds of lesser faction:** enclave 38, merchants 31, order 26, clothiers 26, salters 20, mariners 19, free company 16, victuallers 14, smiths 11, circle 11, chartered town 9, apothecaries 8, thieves 8, foresters 7, miners 5, goldsmiths 5, caravaneers 4, great house 3, builders 2, drovers 1.
- **What an opposition stands on (89):** Contest 58 (65 %), Rough land 17, Rival seat 7, Poor land 5, Precious finds 2.

### Lead race

The 553 factions are led by Midlanders 121 (21.9 %), Canal folk 108 (19.5 %), Saltroad folk 77 (13.9 %), Sunlanders 57 (10.3 %), Orcs 35, Rainkeepers 28, Elves 18, Northmen 18, Grass riders 17, Halflings 11, Dwarves 8, and 1 to 7 each for 16 other races. One race, Swiftborn, leads no faction in the sample.

### Households of the factions

Only 1,106 of the 111,027 households (1.0 %) belong to a faction. They are Rich (46 %), Comfortable (38 %) or Common (15 %), never Poor or Destitute.

## Settlements and travel network

The average kingdom has 37 settlements: 3.0 cities, 9.3 towns and 24.7 villages. The persons split almost exactly in thirds: 33.3 % in cities, 33.0 % in towns and 33.6 % in villages. The capital holds 20 % of its kingdom (15 % to 34 %).

| Measure (mean per kingdom) | cellgen | atlas | ember | tidewater | All | p10 – p90 | Min – max |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Prospects | 44.6 | 44.1 | 44.7 | 43.5 | 44.2 | 31 – 60 | 2 – 82 |
| Settlements | 37.3 | 36.4 | 37.5 | 36.6 | 36.9 | 18 – 58 | 2 – 82 |
| Cities | 3.00 | 2.88 | 3.14 | 2.92 | 2.98 | 2 – 4 | 1 – 5 |
| Towns | 9.58 | 9.12 | 9.12 | 9.32 | 9.29 | 4 – 14 | 0 – 17 |
| Villages | 24.7 | 24.4 | 25.2 | 24.3 | 24.7 | 11 – 40 | 1 – 62 |
| Persons of the capital | 327 | 321 | 325 | 318 | 323 | 161 – 489 | 10 – 742 |
| Routes | 25.9 | 24.9 | 25.3 | 25.7 | 25.5 | 11 – 40 | 1 – 53 |

### Size of a settlement

| Kind | Settlements | Mean persons | Median | p10 – p90 | Min – max | Races living in it (mean) |
| --- | --- | --- | --- | --- | --- | --- |
| City | 597 | 199 | 160 | 80 – 377 | 10 – 742 | 4.9 of 5 |
| Town | 1,857 | 63 | 56 | 31 – 107 | 13 – 245 | 4.0 of 4 |
| Village | 4,934 | 24 | 22 | 12 – 39 | 1 – 133 | 3.0 of 3 |

A Prospect for a city lists 5 races, one for a town 4 and one for a village 3, in every case. The 597 cities include the 200 capitals, which are cities whatever their Prospect was for: 556 Prospects for cities are on show, so 41 capitals stand on a Prospect for a town.

### Prospects

| Prospect for | On show | Not on show | Mean score on show |
| --- | --- | --- | --- |
| City | 556 | 122 | 72.0 |
| Town | 1,898 | 1,333 | 67.8 |
| Village | 4,934 | 0 | — |

Of the Prospects on show, 39 % of cities are Rich, 47 % Average and 13 % Poor; towns are 18 % Rich, 56 % Average and 26 % Poor; villages 12 % Rich, 37 % Average and 51 % Poor.

### Routes

| Link | Routes | Share | Mean cost | Median cost | p10 – p90 |
| --- | --- | --- | --- | --- | --- |
| Road | 3,293 | 64.6 % | 67.4 | 53.8 | 28 – 122 |
| River route | 1,052 | 20.7 % | 30.2 | 28.0 | 23 – 41 |
| Sea lane | 749 | 14.7 % | 41.7 | 40.9 | 29 – 55 |

24.3 % of the 5,094 routes a kingdom decides run to another kingdom. The dearest road costs 569, the dearest river route 67.

## Households and persons

The 200 kingdoms hold 111,027 households and 355,825 persons: 555 households of 3.2 persons each in the average kingdom. A household is a family of 3.05 and 0.15 servants; only Comfortable (0.47) and Rich (1.93) households keep servants.

| Measure | cellgen | atlas | ember | tidewater | All | p10 – p90 | Min – max |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Households per kingdom | 556 | 546 | 571 | 548 | 555 | 249 – 923 | 12 – 1,443 |
| Persons per household | 3.19 | 3.23 | 3.20 | 3.20 | 3.20 | 1 – 6 | 1 – 11 |
| Family per household | 3.04 | 3.07 | 3.05 | 3.04 | 3.05 | 1 – 5 | 1 – 8 |
| Age of the head | 42.5 | 42.7 | 42.5 | 42.5 | 42.5 | 24 – 61 | 20 – 65 |
| Age of a person | 33.2 | 33.4 | 33.3 | 33.3 | 33.3 | 5 – 60 | 0 – 90 |

- **Head of the household:** male in 74.3 %, female in 25.7 %.
- **Branches of a house:** 124 households (0.1 %).
- **Family size by wealth:** 3.0 to 3.2 at every level; wealth changes the servants, not the family.

### Wealth

| Wealth | All households | In a city | In a town | In a village | Servants (mean) |
| --- | --- | --- | --- | --- | --- |
| Rich | 3.8 % | 8.0 % | 3.2 % | 1.0 % | 1.93 |
| Comfortable | 17.2 % | 22.5 % | 19.8 % | 10.6 % | 0.47 |
| Common | 41.9 % | 30.8 % | 38.3 % | 53.8 % | 0 |
| Poor | 29.3 % | 25.7 % | 29.0 % | 32.4 % | 0 |
| Destitute | 7.9 % | 13.0 % | 9.7 % | 2.2 % | 0 |
| **Households** | 111,027 | 33,415 | 36,121 | 41,491 | |

Cities spread wealth widest: they hold 8 times the share of Rich households of a village and 6 times its share of Destitute ones.

### Persons

| Role | Persons | Share |
| --- | --- | --- |
| Child | 120,487 | 33.9 % |
| Head | 111,027 | 31.2 % |
| Spouse | 67,352 | 18.9 % |
| Sibling | 20,015 | 5.6 % |
| Parent | 19,834 | 5.6 % |
| Servant | 17,110 | 4.8 % |

- **Sex:** 52.0 % male, 48.0 % female.
- **Married:** 39.1 % have a spouse in the household.
- **Age by race:** the mean age lies between 32.6 (Catfolk) and 35.5 (Flinchless) for every race; the oldest person is 90.

| Life stage | Ages | Persons | Share |
| --- | --- | --- | --- |
| Infant | 0 – 1 | 15,488 | 4.4 % |
| Toddler | 2 – 4 | 17,343 | 4.9 % |
| Child | 5 – 12 | 33,762 | 9.5 % |
| Teenager | 13 – 17 | 21,014 | 5.9 % |
| Young | 18 – 29 | 72,949 | 20.5 % |
| Adult | 30 – 44 | 85,335 | 24.0 % |
| Middle-aged | 45 – 59 | 71,176 | 20.0 % |
| Senior | 60 – 74 | 30,467 | 8.6 % |
| Very old | 75 + | 8,291 | 2.3 % |

### Vocations

286,465 persons (80.5 %) have a vocation; the other 69,360 are all children. All 51 vocations appear.

| Sector | Persons | Share of vocations |
| --- | --- | --- |
| Land and water | 65,002 | 22.7 % |
| Margins | 64,602 | 22.6 % |
| Service | 56,821 | 19.8 % |
| Processing | 34,753 | 12.1 % |
| Craft | 18,394 | 6.4 % |
| Trade and transport | 15,278 | 5.3 % |
| Faith and learning | 14,591 | 5.1 % |
| Governance and war | 14,497 | 5.1 % |
| Supernatural | 2,527 | 0.9 % |

- **Most common:** Servant 16.9 %, Labourer 15.3 %, Farmer 15.1 %, Weaver 5.4 %, Beggar 4.9 %, Priest 4.5 %, Herder 3.5 %, Brewer 3.2 %, Soldier 2.1 %, Shopkeeper 1.9 %.
- **Rarest:** Artificer 16, Mage 34, Glassmaker 93, Artist 100, Alchemist 122, Scholar 168, Jeweller 186 persons in all 200 kingdoms.
- **Servant as a vocation:** 48,386 persons follow the vocation Servant, almost 3 times the 17,110 who hold the role of servant in a household.

### Looks

Every person has a hairstyle and an outfit. A person wears 0.61 accessories on average (0 to 3). The commonest hair colours a picture shows are Black (42 %), Greying dark (14 %), Iron grey (9 %), Dark brown (8 %), White (6 %) and Soft black (5 %).

## Person stats

The grown persons (268,218 of 18 and older) average 7.2 over the ten abilities, against the 7 the rules aim at for a grown person of a human race. Endurance (7.7) and Might (7.5) run highest, Agility (6.6) lowest. A person's vocation shows: its main ability stands 1.5 above the person's own mean of the ten.

### Abilities of grown persons

| Ability | All | Human races | Other races | p10 – p90 | Max |
| --- | --- | --- | --- | --- | --- |
| Endurance | 7.74 | 7.62 | 8.32 | 5 – 11 | 17 |
| Might | 7.54 | 7.45 | 7.99 | 5 – 11 | 18 |
| Insight | 7.45 | 7.40 | 7.72 | 5 – 10 | 18 |
| Attunement | 7.33 | 7.28 | 7.54 | 5 – 10 | 16 |
| Presence | 7.23 | 7.23 | 7.18 | 5 – 10 | 15 |
| Wits | 7.18 | 7.15 | 7.30 | 4 – 10 | 16 |
| Magic | 7.06 | 7.06 | 7.07 | 4 – 10 | 15 |
| Beauty | 6.99 | 6.98 | 7.05 | 4 – 10 | 15 |
| Dexterity | 6.82 | 6.83 | 6.79 | 4 – 10 | 17 |
| Agility | 6.62 | 6.58 | 6.82 | 4 – 9 | 16 |

Human races: 222,702 grown persons, other races 45,516. The four seeds agree to within 0.04 on every ability. The lowest value is 1 for every ability; no grown person reaches 19 or 20.

### Facets and convictions

The ten facets centre on 50 (49.3 Greed to 51.2 Honesty) with p10 – p90 of 30 – 70. The convictions lean, on the scale of −50 to 50:

| Conviction | Mean | p10 – p90 | Spread between seeds |
| --- | --- | --- | --- |
| Family | 9.9 | −17 – 37 | 9.8 – 10.1 |
| Tradition | 9.2 | −18 – 37 | 8.8 – 9.8 |
| Knowledge | 6.3 | −22 – 35 | 6.1 – 6.8 |
| Faith | 4.4 | −22 – 32 | 4.2 – 4.6 |
| Law | 3.5 | −23 – 31 | 3.2 – 3.6 |
| Wealth | 1.7 | −26 – 29 | 1.1 – 2.1 |
| Power | 1.6 | −25 – 29 | 1.5 – 1.7 |
| Nature | 1.1 | −25 – 28 | 1.0 – 1.4 |
| Pleasures | 1.1 | −25 – 28 | 1.1 – 1.2 |
| Freedom | −0.9 | −28 – 26 | −1.3 – −0.6 |

### Height and weight of grown persons

Grown men stand 171.8 cm on average and grown women 159.8 cm, over all races.

| Race | Grown persons | Height (cm) | p10 – p90 | Weight (kg) | p10 – p90 |
| --- | --- | --- | --- | --- | --- |
| Orcs | 17,210 | 191.5 | 178 – 205 | 103.0 | 84 – 123 |
| Elves | 2,122 | 188.8 | 175 – 202 | 73.2 | 60 – 87 |
| Noonfolk | 1,610 | 178.7 | 166 – 191 | 69.0 | 57 – 82 |
| Widegaze | 1,068 | 176.8 | 165 – 189 | 65.9 | 54 – 78 |
| Flinchless | 1,045 | 175.8 | 163 – 188 | 78.0 | 63 – 94 |
| Northmen | 11,037 | 174.1 | 162 – 187 | 76.0 | 62 – 91 |
| Sunlanders | 34,801 | 170.3 | 158 – 182 | 65.4 | 53 – 78 |
| Saltroad folk | 38,892 | 169.2 | 157 – 181 | 61.8 | 50 – 74 |
| Midlanders | 52,121 | 167.3 | 155 – 179 | 66.0 | 54 – 79 |
| Catfolk | 1,944 | 166.5 | 155 – 178 | 61.3 | 50 – 73 |
| Hearthbloods | 657 | 166.3 | 154 – 179 | 77.5 | 64 – 93 |
| Amberbloods | 1,125 | 166.2 | 155 – 178 | 71.1 | 58 – 85 |
| Bitterbloods | 704 | 164.8 | 153 – 176 | 58.3 | 48 – 70 |
| Shoalfolk | 582 | 164.7 | 154 – 176 | 63.1 | 52 – 75 |
| Stillfaces | 1,319 | 164.5 | 153 – 177 | 67.7 | 55 – 82 |
| Twofold | 883 | 164.4 | 153 – 176 | 59.8 | 49 – 71 |
| Brinefolk | 1,208 | 164.3 | 153 – 176 | 57.0 | 46 – 69 |
| Canal folk | 61,016 | 163.5 | 152 – 175 | 59.0 | 48 – 70 |
| Grass riders | 5,655 | 161.5 | 150 – 173 | 65.4 | 53 – 78 |
| Rainkeepers | 19,180 | 161.4 | 150 – 173 | 56.2 | 46 – 67 |
| Boughwalkers | 849 | 159.2 | 148 – 170 | 49.2 | 40 – 59 |
| Duskreaders | 1,274 | 158.9 | 148 – 170 | 51.9 | 42 – 63 |
| Lanternkin | 1,266 | 157.9 | 146 – 170 | 50.0 | 41 – 60 |
| Hoarkin | 729 | 156.6 | 146 – 168 | 66.3 | 54 – 79 |
| Swiftborn | 1,044 | 150.0 | 139 – 161 | 47.3 | 38 – 56 |
| Dwarves | 899 | 125.3 | 116 – 135 | 59.9 | 49 – 71 |
| Halflings | 6,274 | 96.7 | 90 – 104 | 25.3 | 21 – 30 |
| Gnomes | 1,704 | 88.9 | 82 – 95 | 16.7 | 14 – 20 |

## Differences between seeds and observations

The four seeds give the same world in aggregate: kingdom size, settlements, households and stats differ by less than 5 % between them. They differ in the counts that hang on a few draws per kingdom: wonders, oppositions, the height of the land and the mix of races.

### Where the seeds differ most

| Measure | cellgen | atlas | ember | tidewater | Spread |
| --- | --- | --- | --- | --- | --- |
| Kingdoms with a wonder (of 50) | 24 | 22 | 30 | 31 | 22 – 31 |
| Kingdoms with an opposition (of 50) | 30 | 22 | 22 | 15 | 15 – 30 |
| Mean height of land (m) | 222 | 210 | 190 | 190 | +17 % |
| Highest hamlet (m, mean per kingdom) | 1005 | 945 | 839 | 846 | +20 % |
| Saltroad folk (persons) | 10,477 | 14,601 | 12,673 | 14,098 | +39 % |
| Rainkeepers (persons) | 8,080 | 4,493 | 6,705 | 6,190 | +80 % |
| Kingdoms whose largest race is Canal folk | 14 | 15 | 23 | 10 | 10 – 23 |
| Hamlets of Boreal forest | 915 | 891 | 742 | 710 | +29 % |
| Hamlets of Hot desert | 834 | 770 | 973 | 894 | +26 % |

### Smallest and largest kingdoms

| Seed | Kingdom | Name | Land hamlets | Settlements | Capital (persons) | Persons | Wonder |
| --- | --- | --- | --- | --- | --- | --- | --- |
| tidewater | K(3, 0) | Neo-Kachari | 20 | 2 | Zanlene (10) | 31 | — |
| atlas | K(-4, -1) | British Kingdom | 19 | 5 | Kumudaghat (52) | 155 | — |
| cellgen | K(-5, 2) | North Siam | 65 | 6 | Tsast Ordu (68) | 203 | Stone eggs |
| cellgen | K(-2, 1) | Lodrya | 375 | 74 | Alderbrigg (641) | 4,005 | Wind gate |
| tidewater | K(2, 1) | North Babylonia | 252 | 78 | Tamour (687) | 4,293 | Stone roses |
| ember | K(3, -1) | Turkic Nation | 369 | 82 | Emericburg (742) | 4,639 | Booming shore |

### Observations

1. **Fixed counts.** Every kingdom has exactly 4 main races and 2 minorities, and every Prospect lists 5 races for a city, 4 for a town and 3 for a village. No kingdom varies from this.
2. **Persons in thirds.** Cities, towns and villages each hold one third of the persons (33.3 %, 33.0 %, 33.6 %) in every seed, though villages are 67 % of the settlements.
3. **Factions are thin.** A faction holds 1 % of the households of its kingdom; 99 % of households belong to none.
4. **Women head a quarter of households** (25.7 %), while the sexes are near even among persons (48 % women).
5. **Wonder races always land.** All 25 wonders that favour a race found that race in their kingdom, though the 19 rarer races live in only 6 % to 11 % of kingdoms each. That is by the rule: the favoured race takes the last minority place of its kingdom (`PopulationRules`, map-generation.md section 20.5), so a wonder brings its race with it.
6. **Kingdom names from the real world.** The kingdom-name generator gives names such as British Kingdom, Turkic Nation, North Babylonia, North Siam and Neo-Avar Nation, built on real peoples and states.
7. **Very small kingdoms exist.** Tidewater K(3, 0) has 31 persons in 2 settlements, with a capital of 10; atlas K(-4, -1) has 155. Both have about 20 land hamlets.
8. **Two kinds of servant.** 48,386 persons follow the vocation Servant, but only 17,110 hold the household role of servant.
