# Statistics of 200 kingdoms across 4 seeds

Measured 2026-12-12 at generator version 1 with the default Parameter Set. What this note says about the generator was true on that date; a change of the rules changes the numbers.

**Measured again after the races were rebalanced**, on the same day: a kingdom holds 7 races with 3 minorities where it held 6 with 2, Canal folk, Midlanders, Saltroad folk and Orcs are less common, and Elves, Dwarves and Catfolk more (society-generation.md section 3 and Appendix A). Everything from "Races and population" on was measured again on the same 200 kingdoms, with a tool that gave the numbers of the first measurement on the generator as it was. Geography, biomes, resources and wonders do not depend on the races and stand as first measured; that every wonder's favoured race lives in its kingdom was checked again.

**Every world changed on 2026-12-17, after these statistics**: the Prosperity field became flat and came to move every resource and the food of the land (plans/prosperity-and-resources.md, which holds what was measured then). Nothing below was measured again for it, the vocations neither.

**The vocations were measured again on 2026-12-17**, twice: after the resources of a place came to lean the vocation of a person, and then after the shares of five vocations were changed (fewer priests, brewers and servants, more courtesans and innkeepers). The part "Vocations" and observation 8 hold the second measurement. Nothing else was measured again, so the households and their wealth are still those of before both changes.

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

Every kingdom holds exactly 7 races: 4 main races and 3 minorities. The average kingdom has 1,782 persons (median 1,691, p10 783, p90 3,025), from 32 to 4,523. The largest race holds 24 % of its kingdom on average (17 % to 32 %).

| Measure (mean per kingdom) | cellgen | atlas | ember | tidewater | All |
| --- | --- | --- | --- | --- | --- |
| Persons | 119,860 | 117,772 | 118,822 | 356,454 |
| Share of the largest race | 23 % | 24 % | 24 % | 24 % | 24 % |

The potential population of the Planned stage, the persons of the settlements and the persons generated at the Peopled stage are the same number in every one of the 200 kingdoms.

### Largest race of a kingdom

| Race | cellgen | atlas | ember | tidewater | All |
| --- | --- | --- | --- | --- | --- |
| Midlanders | 16 | 15 | 13 | 11 | 55 |
| Sunlanders | 9 | 8 | 14 | 10 | 41 |
| Saltroad folk | 5 | 7 | 10 | 11 | 33 |
| Canal folk | 7 | 8 | 4 | 7 | 26 |
| Northmen | 5 | 5 | 1 | 3 | 14 |
| Rainkeepers | 2 | 3 | 1 | 3 | 9 |
| Elves | 0 | 1 | 3 | 4 | 8 |
| Orcs | 3 | 0 | 3 | 0 | 6 |
| Grass riders | 2 | 0 | 0 | 1 | 3 |
| Catfolk | 0 | 2 | 1 | 0 | 3 |
| Dwarves | 0 | 1 | 0 | 0 | 1 |
| Halflings | 1 | 0 | 0 | 0 | 1 |

### The 28 races

Kingdoms = in how many of the 200 kingdoms the race lives; Main and Minority split that count by standing. Persons are all 356,454 persons of the sample.

| Race | Kingdoms | Main | Minority | Persons | Share of persons |
| --- | --- | --- | --- | --- | --- |
| Canal folk | 139 | 128 | 11 | 49,169 | 13.8 % |
| Midlanders | 127 | 119 | 8 | 48,221 | 13.5 % |
| Sunlanders | 126 | 116 | 10 | 44,831 | 12.6 % |
| Saltroad folk | 106 | 91 | 15 | 38,598 | 10.8 % |
| Rainkeepers | 106 | 97 | 9 | 32,088 | 9.0 % |
| Elves | 81 | 60 | 21 | 23,141 | 6.5 % |
| Catfolk | 69 | 46 | 23 | 19,455 | 5.5 % |
| Orcs | 55 | 29 | 26 | 16,402 | 4.6 % |
| Northmen | 62 | 40 | 22 | 15,142 | 4.2 % |
| Halflings | 47 | 17 | 30 | 12,532 | 3.5 % |
| Grass riders | 50 | 28 | 22 | 11,373 | 3.2 % |
| Dwarves | 52 | 29 | 23 | 10,784 | 3.0 % |
| Gnomes | 28 | 0 | 28 | 4,783 | 1.3 % |
| Stillfaces | 31 | 0 | 31 | 3,185 | 0.9 % |
| Noonfolk | 26 | 0 | 26 | 2,813 | 0.8 % |
| Swiftborn | 25 | 0 | 25 | 2,652 | 0.7 % |
| Duskreaders | 29 | 0 | 29 | 2,568 | 0.7 % |
| Widegaze | 23 | 0 | 23 | 2,391 | 0.7 % |
| Brinefolk | 22 | 0 | 22 | 2,236 | 0.6 % |
| Amberbloods | 25 | 0 | 25 | 2,095 | 0.6 % |
| Flinchless | 24 | 0 | 24 | 2,000 | 0.6 % |
| Twofold | 22 | 0 | 22 | 1,932 | 0.5 % |
| Lanternkin | 23 | 0 | 23 | 1,866 | 0.5 % |
| Bitterbloods | 20 | 0 | 20 | 1,413 | 0.4 % |
| Hearthbloods | 21 | 0 | 21 | 1,290 | 0.4 % |
| Boughwalkers | 22 | 0 | 22 | 1,274 | 0.4 % |
| Shoalfolk | 19 | 0 | 19 | 1,113 | 0.3 % |
| Hoarkin | 20 | 0 | 20 | 1,107 | 0.3 % |

The seven human races hold 67.2 % of the persons, the five classic races 19.0 % and the sixteen new races 13.9 %; before the rebalance it was 83.2 %, 10.5 % and 6.3 %. 157 of the 200 kingdoms have a main race that is not human, where 76 had one. Twelve races are a main race somewhere and hold 90 % of all persons. The other 16 live in 19 to 31 kingdoms each, always as a minority.

## Factions

A kingdom has 2.8 factions on average (1 to 6): the ruling faction, an opposition in 47.5 % of kingdoms and 1.3 lesser factions. The ruling faction holds a grip of 0.53 (p10 0.33, p90 0.75).

| Measure | cellgen | atlas | ember | tidewater | All |
| --- | --- | --- | --- | --- | --- |
| Factions per kingdom | 2.86 | 2.98 | 2.68 | 2.76 | 2.82 |
| Lesser factions per kingdom | 1.30 | 1.46 | 1.26 | 1.36 | 1.35 |
| Kingdoms with an opposition | 28 | 26 | 21 | 20 | 95 (47.5 %) |
| Grip of the ruling faction | 0.51 | 0.50 | 0.55 | 0.57 | 0.53 |
| Fit of a lesser faction | 0.86 | 0.86 | 0.88 | 0.87 | 0.87 |

Tidewater has the fewest oppositions (20 of 50) and the firmest grip (0.57): the two go together, since an opposition rises with the tension of a kingdom and the grip is 1 − the tension.

### Type of faction by role

| Type | Ruling | Opposition | Lesser |
| --- | --- | --- | --- |
| Family | 77 (38.5 %) | 20 (21.1 %) | 3 (1.1 %) |
| Race | 47 (23.5 %) | 21 (22.1 %) | 50 (18.6 %) |
| Place | 33 (16.5 %) | 29 (30.5 %) | 6 (2.2 %) |
| Belief | 29 (14.5 %) | 12 (12.6 %) | 26 (9.7 %) |
| Vocation | 9 (4.5 %) | 13 (13.7 %) | 172 (63.9 %) |
| Magic | 5 (2.5 %) | 0 | 12 (4.5 %) |
| **Total** | 200 | 95 | 269 |

Before the races were rebalanced, 24 ruling factions were of the type Race and 19 of the type Vocation: Elves, Dwarves and Orcs form a group of their race first, the Canal folk a group of a vocation.

### Forms

- **Ruling (200):** Crown 77, Temple state 29, Commune 21, Horde 18, Clan 17, Free city 12, Hold 12, Merchant republic 9, Magocracy 5.
- **Opposition (95):** House 20, Commune 18, Guild 13, Clan 11, Free city 11, Sect 9, Horde 6, Hold 4, Order 3.
- **Lesser (269):** Guild 172, Enclave 50, Order 26, Circle 12, Chartered town 6, House 3.
- **Kinds of lesser faction:** enclave 50, merchants 30, order 26, clothiers 26, mariners 18, free company 18, salters 17, victuallers 14, circle 12, smiths 10, apothecaries 7, thieves 7, foresters 7, chartered town 6, goldsmiths 6, miners 4, caravaneers 4, great house 3, builders 2, drovers 2.
- **What an opposition stands on (95):** Contest 67 (71 %), Rough land 14, Rival seat 9, Poor land 3, Precious finds 2.

### Lead race

The 564 factions are led by Midlanders 88 (15.6 %), Saltroad folk 62 (11.0 %), Sunlanders 57 (10.1 %), Canal folk 54 (9.6 %), Orcs 41, Rainkeepers 40, Elves 29, Dwarves 28, Grass riders 25, Catfolk 23, Northmen 20, Gnomes 16, Halflings 16, Lanternkin 11, Brinefolk 8, and 1 to 5 each for the 13 other races. Every race leads a faction in the sample. A human race leads 346 of them (61 %); before the rebalance it was 426 of 553 (77 %).

### Households of the factions

Only 1,128 of the 111,092 households (1.0 %) belong to a faction. They are Rich (46 %), Comfortable (39 %) or Common (15 %), never Poor or Destitute.

## Settlements and travel network

The average kingdom has 37 settlements: 3.0 cities, 9.3 towns and 24.7 villages. The persons split almost exactly in thirds: 33.3 % in cities, 33.0 % in towns and 33.6 % in villages. The capital holds 20 % of its kingdom (15 % to 34 %).

| Measure (mean per kingdom) | cellgen | atlas | ember | tidewater | All | p10 – p90 | Min – max |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Prospects | 44.7 | 44.0 | 44.7 | 43.5 | 44.2 | 31 – 60 | 2 – 80 |
| Settlements | 4,935 | 1,853 | 601 | 7,389 |
| Cities | 3.00 | 2.92 | 3.12 | 2.98 | 3.01 | 2 – 4 | 1 – 5 |
| Towns | 9.58 | 9.08 | 9.14 | 9.26 | 9.27 | 4 – 14 | 0 – 17 |
| Villages | 24.8 | 24.3 | 25.3 | 24.3 | 24.7 | 11 – 40 | 1 – 60 |
| Persons of the capital | 328 | 320 | 326 | 314 | 322 | 161 – 495 | 11 – 724 |
| Routes | 25.9 | 24.9 | 25.3 | 25.7 | 25.5 | 11 – 40 | 1 – 53 |

### Size of a settlement

| Kind | Settlements | Mean persons | Median | p10 – p90 | Min – max | Races living in it (mean) |
| --- | --- | --- | --- | --- | --- | --- |
| City | 601 | 198 | 157 | 79 – 373 | 11 – 724 | 4.9 of 5 |
| Town | 1,853 | 64 | 56 | 30 – 108 | 13 – 245 | 4.0 of 4 |
| Village | 4,935 | 24 | 22 | 11 – 40 | 1 – 137 | 2.9 of 3 |

A Prospect for a city lists 5 races, one for a town 4 and one for a village 3, in every case, though a kingdom now holds 7. The 601 cities include the 200 capitals, which are cities whatever their Prospect was for: 556 Prospects for cities are on show, so 45 capitals stand on a Prospect for a town.

### Prospects

| Prospect for | On show | Not on show | Mean score on show |
| --- | --- | --- | --- |
| City | 556 | 122 | 72.0 |
| Town | 1,898 | 1,333 | 67.8 |
| Village | 4,935 | 0 | — |

Of the Prospects on show, 39 % of cities are Rich, 47 % Average and 13 % Poor; towns are 18 % Rich, 56 % Average and 26 % Poor; villages 12 % Rich, 37 % Average and 51 % Poor. The Prospects for cities and towns have the counts, the scores and the classes they had before the rebalance. There is one more village.

### Routes

| Link | Routes | Share | Mean cost | Median cost | p10 – p90 |
| --- | --- | --- | --- | --- | --- |
| Road | 3,293 | 64.6 % | 67.4 | 53.8 | 28 – 122 |
| River route | 1,052 | 20.7 % | 30.2 | 28.0 | 23 – 41 |
| Sea lane | 749 | 14.7 % | 41.7 | 40.9 | 29 – 55 |

24.3 % of the 5,094 routes a kingdom decides run to another kingdom. The dearest road costs 569, the dearest river route 67. The routes have the counts and the costs they had before the rebalance.

## Households and persons

The 200 kingdoms hold 111,092 households and 356,454 persons: 555 households of 3.2 persons each in the average kingdom. A household is a family of 3.05 and 0.15 servants; only Comfortable (0.47) and Rich (1.94) households keep servants.

| Measure | cellgen | atlas | ember | tidewater | All | p10 – p90 | Min – max |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Households per kingdom | 555 | 547 | 572 | 547 | 555 | 248 – 923 | 12 – 1,412 |
| Persons per household | 3.21 | 3.23 | 3.20 | 3.20 | 3.21 | 1 – 6 | 1 – 11 |
| Family per household | 3.05 | 3.07 | 3.05 | 3.05 | 3.05 | 1 – 5 | 1 – 8 |
| Age of the head | 42.5 | 42.7 | 42.5 | 42.6 | 42.6 | 24 – 61 | 20 – 65 |
| Age of a person | 33.3 | 33.4 | 33.2 | 33.3 | 33.3 | 5 – 60 | 0 – 90 |

- **Head of the household:** male in 74.2 %, female in 25.8 %.
- **Branches of a house:** 100 households (0.1 %).
- **Family size by wealth:** 3.0 to 3.2 at every level; wealth changes the servants, not the family.

### Wealth

| Wealth | All households | In a city | In a town | In a village | Servants (mean) |
| --- | --- | --- | --- | --- | --- |
| Rich | 3.8 % | 7.9 % | 3.2 % | 1.0 % | 1.94 |
| Comfortable | 17.2 % | 22.5 % | 19.8 % | 10.6 % | 0.47 |
| Common | 41.9 % | 30.9 % | 38.4 % | 53.8 % | 0 |
| Poor | 29.3 % | 25.8 % | 28.9 % | 32.4 % | 0 |
| Destitute | 7.9 % | 13.0 % | 9.7 % | 2.2 % | 0 |
| **Households** | 111,092 | 33,475 | 36,145 | 41,472 | |

Cities spread wealth widest: they hold 8 times the share of Rich households of a village and 6 times its share of Destitute ones.

### Persons

| Role | Persons | Share |
| --- | --- | --- |
| Child | 120,800 | 33.9 % |
| Head | 111,092 | 31.2 % |
| Spouse | 67,299 | 18.9 % |
| Sibling | 20,080 | 5.6 % |
| Parent | 20,012 | 5.6 % |
| Servant | 17,171 | 4.8 % |

- **Sex:** 52.0 % male, 48.0 % female.
- **Married:** 39.0 % have a spouse in the household.
- **Age by race:** the mean age lies between 32.7 (Boughwalkers) and 34.3 (Stillfaces) for every race; the oldest person is 90.

| Life stage | Ages | Persons | Share |
| --- | --- | --- | --- |
| Infant | 0 – 1 | 15,402 | 4.3 % |
| Toddler | 2 – 4 | 17,336 | 4.9 % |
| Child | 5 – 12 | 33,849 | 9.5 % |
| Teenager | 13 – 17 | 21,263 | 6.0 % |
| Young | 18 – 29 | 72,964 | 20.5 % |
| Adult | 30 – 44 | 85,326 | 23.9 % |
| Middle-aged | 45 – 59 | 71,425 | 20.0 % |
| Senior | 60 – 74 | 30,688 | 8.6 % |
| Very old | 75 + | 8,201 | 2.3 % |

### Vocations

Measured again on 2026-12-17 on the same 200 kingdoms, after the resources of a place came to lean the vocation of a person and the wealth of a household (society-generation.md sections 6 to 8) and after the shares of five vocations were changed on that day (section 8, "In the reference data"). The other parts of this note are as measured on 2026-12-12.

| Vocation | Share before | Share now | Persons before | Persons now | Now over before |
| --- | --- | --- | --- | --- | --- |
| Priest | 2.5 | 0.6 | 13,272 | 4,249 | 0.32 |
| Courtesan | 0.1 | 0.4 | 539 | 2,321 | 4.31 |
| Innkeeper | 0.8 | 1.6 | 1,945 | 4,067 | 2.09 |
| Brewer | 1.2 | 0.6 | 9,773 | 5,279 | 0.54 |
| Servant | 7.9 | 4 | 53,506 | 42,508 | 0.79 |

The persons before are those of the first measurement of the day. The priests are not a third by their share alone: some head a household of a faction, where the share weighs only against the other vocations the faction gathers, so the share went to a quarter. The servants fall by less than their share: the 23,644 who serve in a household hold the vocation by their role.

287,886 persons (80.8 %) have a vocation; the other 68,568 are all under 18 in human years. All 51 vocations appear. A city here includes the 200 capitals.

| | Villages | Towns | Cities | All |
| --- | --- | --- | --- | --- |
| Settlements | 4,935 | 1,853 | 601 | 7,389 |
| Persons | 119,860 | 117,772 | 118,822 | 356,454 |
| With a vocation | 97,500 | 94,785 | 95,601 | 287,886 |
| With a vocation, per settlement | 19.8 | 51.2 | 159.1 | 39.0 |

Every share below is of the persons with a vocation in settlements of that kind.

| Sector | Villages | Share | Towns | Share | Cities | Share | All | Share |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Land and water | 45,546 | 46.7 % | 12,430 | 13.1 % | 9,263 | 9.7 % | 67,239 | 23.4 % |
| Processing | 7,208 | 7.4 % | 13,585 | 14.3 % | 11,442 | 12.0 % | 32,235 | 11.2 % |
| Craft | 4,363 | 4.5 % | 8,566 | 9.0 % | 9,173 | 9.6 % | 22,102 | 7.7 % |
| Trade and transport | 1 | 0.0 % | 7,516 | 7.9 % | 8,010 | 8.4 % | 15,527 | 5.4 % |
| Service | 13,200 | 13.5 % | 17,863 | 18.8 % | 21,383 | 22.4 % | 52,446 | 18.2 % |
| Governance and war | 2,009 | 2.1 % | 6,311 | 6.7 % | 7,550 | 7.9 % | 15,870 | 5.5 % |
| Faith and learning | 1,197 | 1.2 % | 2,043 | 2.2 % | 3,221 | 3.4 % | 6,461 | 2.2 % |
| Supernatural | 828 | 0.8 % | 764 | 0.8 % | 778 | 0.8 % | 2,370 | 0.8 % |
| Margins | 23,148 | 23.7 % | 25,707 | 27.1 % | 24,781 | 25.9 % | 73,636 | 25.6 % |

| Vocation | Villages | Share | Towns | Share | Cities | Share | All | Share |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Farmer | 29,105 | 29.9 % | 8,467 | 8.9 % | 6,292 | 6.6 % | 43,864 | 15.2 % |
| Gardener | 2,787 | 2.9 % | 785 | 0.8 % | 641 | 0.7 % | 4,213 | 1.5 % |
| Herder | 7,586 | 7.8 % | 1,736 | 1.8 % | 1,326 | 1.4 % | 10,648 | 3.7 % |
| Fisher | 1,603 | 1.6 % | 437 | 0.5 % | 292 | 0.3 % | 2,332 | 0.8 % |
| Hunter | 1,067 | 1.1 % | 301 | 0.3 % | 212 | 0.2 % | 1,580 | 0.5 % |
| Forester | 1,346 | 1.4 % | 361 | 0.4 % | 231 | 0.2 % | 1,938 | 0.7 % |
| Miner | 529 | 0.5 % | 147 | 0.2 % | 93 | 0.1 % | 769 | 0.3 % |
| Quarryman | 1,448 | 1.5 % | 149 | 0.2 % | 111 | 0.1 % | 1,708 | 0.6 % |
| Salter | 75 | 0.1 % | 47 | 0.0 % | 65 | 0.1 % | 187 | 0.1 % |
| Miller | 1,959 | 2.0 % | 1,443 | 1.5 % | 1,656 | 1.7 % | 5,058 | 1.8 % |
| Baker | 0 | 0.0 % | 897 | 0.9 % | 974 | 1.0 % | 1,871 | 0.6 % |
| Brewer | 1,636 | 1.7 % | 1,927 | 2.0 % | 1,716 | 1.8 % | 5,279 | 1.8 % |
| Butcher | 0 | 0.0 % | 703 | 0.7 % | 693 | 0.7 % | 1,396 | 0.5 % |
| Charcoal burner | 667 | 0.7 % | 635 | 0.7 % | 537 | 0.6 % | 1,839 | 0.6 % |
| Smelter | 478 | 0.5 % | 497 | 0.5 % | 496 | 0.5 % | 1,471 | 0.5 % |
| Tanner | 0 | 0.0 % | 640 | 0.7 % | 421 | 0.4 % | 1,061 | 0.4 % |
| Weaver | 2,468 | 2.5 % | 6,843 | 7.2 % | 4,949 | 5.2 % | 14,260 | 5.0 % |
| Smith | 1,425 | 1.5 % | 1,019 | 1.1 % | 983 | 1.0 % | 3,427 | 1.2 % |
| Carpenter | 2,938 | 3.0 % | 2,081 | 2.2 % | 2,060 | 2.2 % | 7,079 | 2.5 % |
| Shipwright | 0 | 0.0 % | 165 | 0.2 % | 315 | 0.3 % | 480 | 0.2 % |
| Mason | 0 | 0.0 % | 1,305 | 1.4 % | 1,136 | 1.2 % | 2,441 | 0.8 % |
| Potter | 0 | 0.0 % | 702 | 0.7 % | 512 | 0.5 % | 1,214 | 0.4 % |
| Glassmaker | 0 | 0.0 % | 0 | 0.0 % | 98 | 0.1 % | 98 | 0.0 % |
| Leatherworker | 0 | 0.0 % | 1,522 | 1.6 % | 1,739 | 1.8 % | 3,261 | 1.1 % |
| Tailor | 0 | 0.0 % | 1,747 | 1.8 % | 1,974 | 2.1 % | 3,721 | 1.3 % |
| Jeweller | 0 | 0.0 % | 25 | 0.0 % | 236 | 0.2 % | 261 | 0.1 % |
| Artist | 0 | 0.0 % | 0 | 0.0 % | 102 | 0.1 % | 102 | 0.0 % |
| Artificer | 0 | 0.0 % | 0 | 0.0 % | 18 | 0.0 % | 18 | 0.0 % |
| Merchant | 0 | 0.0 % | 0 | 0.0 % | 1,196 | 1.3 % | 1,196 | 0.4 % |
| Shopkeeper | 0 | 0.0 % | 2,335 | 2.5 % | 1,848 | 1.9 % | 4,183 | 1.5 % |
| Carter | 0 | 0.0 % | 1,932 | 2.0 % | 1,469 | 1.5 % | 3,401 | 1.2 % |
| Sailor | 1 | 0.0 % | 1,377 | 1.5 % | 1,302 | 1.4 % | 2,680 | 0.9 % |
| Innkeeper | 0 | 0.0 % | 1,872 | 2.0 % | 2,195 | 2.3 % | 4,067 | 1.4 % |
| Healer | 1,534 | 1.6 % | 2,090 | 2.2 % | 2,340 | 2.4 % | 5,964 | 2.1 % |
| Servant | 11,666 | 12.0 % | 13,750 | 14.5 % | 17,092 | 17.9 % | 42,508 | 14.8 % |
| Entertainer | 0 | 0.0 % | 924 | 1.0 % | 729 | 0.8 % | 1,653 | 0.6 % |
| Courtesan | 0 | 0.0 % | 1,099 | 1.2 % | 1,222 | 1.3 % | 2,321 | 0.8 % |
| Noble | 443 | 0.5 % | 1,190 | 1.3 % | 2,425 | 2.5 % | 4,058 | 1.4 % |
| Official | 1,566 | 1.6 % | 1,684 | 1.8 % | 2,485 | 2.6 % | 5,735 | 2.0 % |
| Soldier | 0 | 0.0 % | 2,578 | 2.7 % | 2,058 | 2.2 % | 4,636 | 1.6 % |
| Guard | 0 | 0.0 % | 859 | 0.9 % | 582 | 0.6 % | 1,441 | 0.5 % |
| Priest | 1,197 | 1.2 % | 1,238 | 1.3 % | 1,814 | 1.9 % | 4,249 | 1.5 % |
| Scribe | 0 | 0.0 % | 805 | 0.8 % | 1,114 | 1.2 % | 1,919 | 0.7 % |
| Scholar | 0 | 0.0 % | 0 | 0.0 % | 293 | 0.3 % | 293 | 0.1 % |
| Mage | 0 | 0.0 % | 1 | 0.0 % | 31 | 0.0 % | 32 | 0.0 % |
| Alchemist | 0 | 0.0 % | 4 | 0.0 % | 107 | 0.1 % | 111 | 0.0 % |
| Seer | 828 | 0.8 % | 759 | 0.8 % | 640 | 0.7 % | 2,227 | 0.8 % |
| Labourer | 20,852 | 21.4 % | 17,401 | 18.4 % | 14,462 | 15.1 % | 52,715 | 18.3 % |
| Beggar | 0 | 0.0 % | 6,152 | 6.5 % | 7,493 | 7.8 % | 13,645 | 4.7 % |
| Thief | 0 | 0.0 % | 1,200 | 1.3 % | 1,557 | 1.6 % | 2,757 | 1.0 % |
| Bandit | 2,296 | 2.4 % | 954 | 1.0 % | 1,269 | 1.3 % | 4,519 | 1.6 % |

The average number of persons of each vocation in one settlement, over all settlements of the kind, those without the vocation too:

| Vocation | A village | A town | A city |
| --- | --- | --- | --- |
| Farmer | 5.90 | 4.57 | 10.47 |
| Gardener | 0.56 | 0.42 | 1.07 |
| Herder | 1.54 | 0.94 | 2.21 |
| Fisher | 0.32 | 0.24 | 0.49 |
| Hunter | 0.22 | 0.16 | 0.35 |
| Forester | 0.27 | 0.19 | 0.38 |
| Miner | 0.11 | 0.08 | 0.15 |
| Quarryman | 0.29 | 0.08 | 0.18 |
| Salter | 0.02 | 0.03 | 0.11 |
| Miller | 0.40 | 0.78 | 2.76 |
| Baker | 0 | 0.48 | 1.62 |
| Brewer | 0.33 | 1.04 | 2.86 |
| Butcher | 0 | 0.38 | 1.15 |
| Charcoal burner | 0.14 | 0.34 | 0.89 |
| Smelter | 0.10 | 0.27 | 0.83 |
| Tanner | 0 | 0.35 | 0.70 |
| Weaver | 0.50 | 3.69 | 8.23 |
| Smith | 0.29 | 0.55 | 1.64 |
| Carpenter | 0.60 | 1.12 | 3.43 |
| Shipwright | 0 | 0.09 | 0.52 |
| Mason | 0 | 0.70 | 1.89 |
| Potter | 0 | 0.38 | 0.85 |
| Glassmaker | 0 | 0 | 0.16 |
| Leatherworker | 0 | 0.82 | 2.89 |
| Tailor | 0 | 0.94 | 3.28 |
| Jeweller | 0 | 0.01 | 0.39 |
| Artist | 0 | 0 | 0.17 |
| Artificer | 0 | 0 | 0.03 |
| Merchant | 0 | 0 | 1.99 |
| Shopkeeper | 0 | 1.26 | 3.07 |
| Carter | 0 | 1.04 | 2.44 |
| Sailor | < 0.01 | 0.74 | 2.17 |
| Innkeeper | 0 | 1.01 | 3.65 |
| Healer | 0.31 | 1.13 | 3.89 |
| Servant | 2.36 | 7.42 | 28.44 |
| Entertainer | 0 | 0.50 | 1.21 |
| Courtesan | 0 | 0.59 | 2.03 |
| Noble | 0.09 | 0.64 | 4.03 |
| Official | 0.32 | 0.91 | 4.13 |
| Soldier | 0 | 1.39 | 3.42 |
| Guard | 0 | 0.46 | 0.97 |
| Priest | 0.24 | 0.67 | 3.02 |
| Scribe | 0 | 0.43 | 1.85 |
| Scholar | 0 | 0 | 0.49 |
| Mage | 0 | < 0.01 | 0.05 |
| Alchemist | 0 | < 0.01 | 0.18 |
| Seer | 0.17 | 0.41 | 1.06 |
| Labourer | 4.23 | 9.39 | 24.06 |
| Beggar | 0 | 3.32 | 12.47 |
| Thief | 0 | 0.65 | 2.59 |
| Bandit | 0.47 | 0.51 | 2.11 |
| **All vocations** | **19.76** | **51.15** | **159.07** |

- **Most common:** Labourer 18.3 %, Farmer 15.2 %, Servant 14.8 %, Weaver 5.0 %, Beggar 4.7 %, Herder 3.7 %, Carpenter 2.5 %, Healer 2.1 %, Official 2.0 %, Brewer 1.8 %.
- **Rarest:** Artificer 18, Mage 32, Glassmaker 98, Artist 102, Alchemist 111, Salter 187, Jeweller 261 persons in all 200 kingdoms.
- **By kind of settlement:** farmers, labourers and servants are 63.2 % of a village. A vocation is not drawn below its lowest tier, which gives the zeros; the few persons below it head a household of a faction, whose vocation the tier does not bind.
- **Servant as a vocation:** 42,508 persons follow the vocation Servant, 1.8 times the 23,644 who hold the role of servant in a household. It was 53,506 and 2.3 times before the share of the servant was halved.
- **Where the others went:** the labourers took what the servants lost (14.8 % to 18.3 %), since a Poor household holds little else. What the priests lost went to the other vocations of a Comfortable or a Rich household: nobles, officials, healers, carpenters, millers and merchants are each a fifth to a third more.

### Looks

Every person has a hairstyle and an outfit. A person wears 0.59 accessories on average (0 to 3). The commonest hair colours a picture shows are Black (37 %), Greying dark (13 %), Dark brown (10 %), Iron grey (8 %), White (5 %) and Soft black (5 %). Black was 42 % before the rebalance.

## Person stats

The grown persons (268,604 of 18 and older) average 7.2 over the ten abilities, against the 7 the rules aim at for a grown person of a human race. Endurance (7.8) and Insight (7.6) run highest, Agility (6.7) lowest. A person's vocation shows: its main ability stands 1.5 above the person's own mean of the ten.

### Abilities of grown persons

| Ability | All | Human races | Other races | p10 – p90 | Max |
| --- | --- | --- | --- | --- | --- |
| Endurance | 7.79 | 7.62 | 8.14 | 5 – 11 | 17 |
| Insight | 7.58 | 7.40 | 7.94 | 5 – 11 | 17 |
| Attunement | 7.45 | 7.29 | 7.80 | 5 – 10 | 17 |
| Might | 7.41 | 7.45 | 7.34 | 5 – 11 | 18 |
| Wits | 7.26 | 7.15 | 7.46 | 5 – 10 | 17 |
| Presence | 7.22 | 7.24 | 7.17 | 5 – 10 | 15 |
| Magic | 7.06 | 7.06 | 7.05 | 4 – 10 | 15 |
| Beauty | 7.06 | 6.99 | 7.19 | 4 – 10 | 15 |
| Dexterity | 6.95 | 6.83 | 7.19 | 4 – 10 | 17 |
| Agility | 6.68 | 6.57 | 6.88 | 4 – 9 | 17 |

Human races: 180,102 grown persons, other races 88,502, where it was 222,702 and 45,516 before the rebalance. The human column is what it was. The other races are another mix: Orcs were the largest of them (17,210 of the 45,516) and are now third after Elves and Catfolk, so their Might fell from 7.99 to 7.34 and their Dexterity rose from 6.79 to 7.19. The four seeds agree to within 0.13 on every ability. The lowest value is 1 for every ability; no grown person reaches 19 or 20.

### Facets and convictions

Of the grown persons. The ten facets centre on 50 (49.2 Temper to 52.6 Honesty) with p10 – p90 of about 30 – 70. The convictions lean, on the scale of −50 to 50:

| Conviction | Mean | p10 – p90 | Spread between seeds |
| --- | --- | --- | --- |
| Tradition | 10.1 | −18 – 39 | 9.8 – 10.5 |
| Family | 8.0 | −19 – 35 | 7.9 – 8.3 |
| Faith | 4.7 | −23 – 32 | 4.4 – 4.8 |
| Law | 4.5 | −23 – 32 | 4.2 – 4.7 |
| Knowledge | 4.5 | −23 – 32 | 4.2 – 4.8 |
| Nature | 2.6 | −24 – 30 | 2.4 – 2.7 |
| Pleasures | 1.5 | −25 – 28 | 1.3 – 1.9 |
| Wealth | 1.3 | −26 – 29 | 0.9 – 1.7 |
| Power | 1.3 | −26 – 28 | 1.0 – 1.5 |
| Freedom | −0.6 | −28 – 27 | −0.8 – −0.4 |

With the other mix of races, Family fell from 10.0, Knowledge from 6.4, and Nature rose from 1.2.

### Height and weight of grown persons

Grown men stand 170.0 cm on average and grown women 158.1 cm, over all races; it was 171.8 and 159.8 before the rebalance: there are more Dwarves, Halflings and Gnomes now.

| Race | Grown persons | Height (cm) | p10 – p90 | Weight (kg) | p10 – p90 |
| --- | --- | --- | --- | --- | --- |
| Orcs | 12,337 | 191.5 | 178 – 205 | 103.1 | 84 – 123 |
| Elves | 17,508 | 188.6 | 175 – 202 | 73.1 | 60 – 87 |
| Noonfolk | 2,118 | 178.7 | 166 – 192 | 68.7 | 56 – 82 |
| Widegaze | 1,840 | 177.0 | 165 – 189 | 65.8 | 54 – 78 |
| Flinchless | 1,552 | 175.8 | 163 – 188 | 77.5 | 63 – 93 |
| Northmen | 11,289 | 174.1 | 162 – 186 | 76.0 | 62 – 91 |
| Sunlanders | 33,790 | 170.3 | 158 – 182 | 65.4 | 53 – 78 |
| Saltroad folk | 28,828 | 169.3 | 157 – 181 | 61.8 | 50 – 74 |
| Midlanders | 36,387 | 167.4 | 156 – 180 | 66.0 | 54 – 79 |
| Catfolk | 14,642 | 166.4 | 155 – 178 | 61.2 | 50 – 73 |
| Amberbloods | 1,596 | 166.4 | 154 – 178 | 70.9 | 58 – 85 |
| Hearthbloods | 974 | 165.8 | 154 – 178 | 77.7 | 63 – 92 |
| Twofold | 1,457 | 164.7 | 153 – 176 | 59.8 | 49 – 71 |
| Bitterbloods | 1,074 | 164.7 | 153 – 176 | 58.4 | 48 – 70 |
| Brinefolk | 1,705 | 164.5 | 152 – 176 | 57.1 | 46 – 69 |
| Stillfaces | 2,444 | 164.4 | 153 – 176 | 67.5 | 55 – 81 |
| Shoalfolk | 854 | 164.3 | 153 – 176 | 62.3 | 51 – 76 |
| Canal folk | 37,082 | 163.4 | 152 – 175 | 59.0 | 48 – 71 |
| Rainkeepers | 24,238 | 161.6 | 150 – 173 | 56.3 | 46 – 67 |
| Grass riders | 8,488 | 161.5 | 150 – 173 | 65.6 | 53 – 78 |
| Boughwalkers | 949 | 159.7 | 148 – 171 | 50.1 | 41 – 60 |
| Duskreaders | 1,968 | 158.6 | 147 – 170 | 51.9 | 42 – 62 |
| Lanternkin | 1,415 | 157.9 | 147 – 169 | 50.1 | 41 – 60 |
| Hoarkin | 848 | 156.6 | 145 – 168 | 66.4 | 54 – 80 |
| Swiftborn | 1,991 | 150.0 | 140 – 161 | 47.3 | 39 – 57 |
| Dwarves | 8,186 | 125.7 | 117 – 135 | 60.1 | 49 – 72 |
| Halflings | 9,470 | 96.8 | 90 – 104 | 25.3 | 21 – 30 |
| Gnomes | 3,574 | 88.9 | 83 – 95 | 16.6 | 14 – 20 |

## Differences between seeds and observations

The four seeds give the same world in aggregate: kingdom size, settlements, households and stats differ by less than 5 % between them. They differ in the counts that hang on a few draws per kingdom: wonders, oppositions, the height of the land and the mix of races.

### Where the seeds differ most

| Measure | cellgen | atlas | ember | tidewater | Spread |
| --- | --- | --- | --- | --- | --- |
| Kingdoms with a wonder (of 50) | 24 | 22 | 30 | 31 | 22 – 31 |
| Kingdoms with an opposition (of 50) | 28 | 26 | 21 | 20 | 20 – 28 |
| Mean height of land (m) | 222 | 210 | 190 | 190 | +17 % |
| Highest hamlet (m, mean per kingdom) | 1005 | 945 | 839 | 846 | +20 % |
| Saltroad folk (persons) | 7,988 | 10,383 | 8,272 | 11,955 | +50 % |
| Rainkeepers (persons) | 9,003 | 7,526 | 7,692 | 7,867 | +20 % |
| Kingdoms whose largest race is Canal folk | 7 | 8 | 4 | 7 | 4 – 8 |
| Hamlets of Boreal forest | 915 | 891 | 742 | 710 | +29 % |
| Hamlets of Hot desert | 834 | 770 | 973 | 894 | +26 % |

### Smallest and largest kingdoms

| Seed | Kingdom | Name | Land hamlets | Settlements | Capital (persons) | Persons | Wonder |
| --- | --- | --- | --- | --- | --- | --- | --- |
| tidewater | K(3, 0) | Neo-Kachari | 20 | 2 | Zanlene (11) | 32 | — |
| atlas | K(-4, -1) | British Kingdom | 19 | 5 | Kumudaghat (52) | 155 | — |
| cellgen | K(-5, 2) | North Siam | 65 | 6 | Tsast Ordu (68) | 203 | Stone eggs |
| cellgen | K(-2, 1) | Lodrya | 375 | 76 | Jalaghat (667) | 4,169 | Wind gate |
| tidewater | K(2, 1) | North Babylonia | 252 | 78 | Tamour (687) | 4,294 | Stone roses |
| ember | K(3, -1) | Turkic Kingdom | 369 | 80 | Emericburg (724) | 4,523 | Booming shore |

### Observations

1. **Fixed counts.** Every kingdom has exactly 4 main races and 3 minorities, and every Prospect lists 5 races for a city, 4 for a town and 3 for a village. No kingdom varies from this.
2. **Persons in thirds.** Cities, towns and villages each hold one third of the persons (33.3 %, 33.0 %, 33.6 %) in every seed, though villages are 67 % of the settlements.
3. **Factions are thin.** A faction holds 1 % of the households of its kingdom; 99 % of households belong to none.
4. **Women head a quarter of households** (25.8 %), while the sexes are near even among persons (48 % women).
5. **Wonder races always land.** All 25 wonders that favour a race found that race in their kingdom, though the 16 rarer races live in only 10 % to 16 % of kingdoms each. That is by the rule: the favoured race takes the last minority place of its kingdom (`PopulationRules`, map-generation.md section 20.5), so a wonder brings its race with it.
6. **Kingdom names from the real world.** The kingdom-name generator gives names such as British Kingdom, Turkic Kingdom, North Babylonia, North Siam and Neo-Avar Nation, built on real peoples and states.
7. **Very small kingdoms exist.** Tidewater K(3, 0) has 32 persons in 2 settlements, with a capital of 11; atlas K(-4, -1) has 155. Both have about 20 land hamlets.
8. **Two kinds of servant.** 42,508 persons follow the vocation Servant, but only 23,644 hold the household role of servant (measured again on 2026-12-17, after the share of the servant was halved).
