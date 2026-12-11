# Natural and Ancient Wonders: Examples from Games and the Real World, and a Catalogue for the Generator

*Research date: 2026-12-12. Scope: a long list of **wonders** that the generator could place in the world to make some locations memorable and to give the game more variation. Mostly natural or ancient (very old remains: megaliths, ruins of forgotten peoples, giant bones, petrified things), with a minority of magical ones. §1 gives the question, the two rulings of the user and the findings. §2 reads how other games place wonders and landmarks and what they give the player, and ends in the patterns worth taking. §3 holds the survey tables of the collected examples: strategy games, role-playing games, the real world and tabletop tables. §4 is the catalogue: 150 original wonders in ten groups, each with a description, a lore and a placement in the terms of this repo. §5 is the index by biome and by kind. §6 lists the open questions for the user. §7 lists what could not be verified or reached. §8 lists the sources. This note is material only: the readme decides the domain model, and nothing here is a rule.*

**How to read the citations**

- Each claim cites the source that owns it, by key in square brackets. The keys and the address patterns are in §8.
- `W:X` stands for the Wikipedia article X, `U:N` for the UNESCO World Heritage page of the property with the number N, `UESP X`, `ZW X` and `F:wiki X` for the page X of a wiki named in §8. Wikipedia is used as a pointer to its sources, not as the owner of a claim.
- **[partially verified]** means the source exists and was opened, but the claim was confirmed only from the lead of an article, a search-index excerpt or a secondary account.
- **[unverified]** means general knowledge that was not checked against any source in this pass. It is always marked in the place it is used.
- Prose is paraphrased, not quoted. Names of places, wonders and characters of other games are cited as examples only.
- The web pages were read by four parallel research passes, each told to report only what a page it opened says and to mark the rest as unverified. The passes read through a fetch tool that returns a model's extraction of a page and not the page itself, and through a browser where a site refused the fetch tool. Numbers are as the tools returned them. I did not open the pages again myself.
- All of §4 (names, descriptions, lore, placement, rarity, scale), the syntheses in §2.5 and all of §5 and §6 are my own work and not sourced claims. The **lore** is written for this world and is invented, except where a key follows a sentence. No wonder of the catalogue takes a named place from a game, a novel or a setting: each is a generic type, and the line "After" names the examples of §3 it was built from.

**Fetch notes.** `civilization.fandom.com` answered 402 to the fetch tool, so the Civilization tables of §3.1 rest on other sources: Unciv, an open-source reimplementation of Civilization V, for the placement rules of that game; a modder's reading of the game XML on the CivFanatics forum for Civilization VI; patch notes of the publisher and guides for Civilization VII. One page of that wiki, the list for Civilization VI, was read through the browser. The Firaxis files themselves (`CIV5Features.xml`, `Features.xml`, `NaturalWonderGenerator.lua`) exist only in a game install and were not read. `wiki.hoodedhorse.com` (Old World, Against the Storm, Endless Legend 2) sits behind a bot check that was not worked around. `humankind.wiki.gg`, `valheim.wiki.gg`, `pillarsofeternity.wiki.gg` and `kenshi.wiki.gg` answered 401, and the Fandom wikis were used instead. `www.zeldadungeon.net`, `www.basicfantasy.org`, `game8.co` and `campaignwiki.org` refused. The 2014 Dungeon Master's Guide is not free: its two tables are known here only by their page numbers. §7 has the full list.

**Two rulings of the user, 2026-12-12**

1. **Some magical wonders are wanted.** The catalogue keeps a group of them, a minority beside the natural and the ancient ones, and every wonder is marked natural, ancient or magical.
2. **A wonder is a new concept of the domain model, not a Prospect.** A wonder is its own thing, placed in a hamlet or over several hamlets. How it relates to Prospects, settlements and travel routes (whether it keeps clear of them or draws them) is open, see §6.

**Hooks in this repo** (the code and the docs as they were on the research date, commit `b56906f`)

| Hook | Where | What it gives a wonder |
|---|---|---|
| Hamlet | `README.md`, "Hamlet" | 8 km by default. One biome, flora, fauna, resources. Land or ocean. The natural unit to place a wonder in |
| County | `README.md`, "County"; `map-generation.md` §8 | 32 km. Elevation (Ocean, Flat land, Lowland, Hills, Mountains) and bedrock. The elevation is a class, not a height band |
| Bedrock | `map-generation.md` §14.1, Appendix F | Nine: crystalline shield, fold belt, granite intrusion, volcanic arc, flood basalt, ophiolite, carbonate platform, clastic basin, unconsolidated cover. Drawn per county by elevation. Real landforms follow rock type closely, so this is the strongest hook |
| Biome | `README.md`, "Biome"; `map-generation.md` §13; `model/static/Biome.cs` | 15 land biomes and the overrides Mangrove and Volcano. A Volcano is one hamlet of a mountains county, about one in nine kingdoms, and reads volcanic arc as its rock |
| Water site | `map-generation.md` §14.1 | `river` (8 and up navigable, 80 and up a large river), `mouth`, `lake`, `harbour`, and the coastal flag |
| Lakes | `README.md`, "Lake"; `map-generation.md` §11 | A lake sits on a river. None in mountain counties, in deserts or in river-poor flat counties |
| Height map | `README.md`, "Height map"; `map-generation.md` §12 | The real height, from the Elevated stage on. Falls, gorges and cliffs can only be read off it |
| Fields | `README.md`, "Field"; `map-generation.md` §9, §14.1 | Supernatural with `power = clamp((supernatural − 60) / 30, 0, 1)`: zero on nine tenths of the map. Prosperity. Precipitation and Initial Temperature |
| Arcane materials | `map-generation.md` Appendix D.2 | Among them star metal, dragonbone, glowcap fungi, frost-lotus, elderwood, moonpearls. Several wonders below are the natural home of one |
| Hashing | `README.md`, "Randomness"; `map-generation.md` §2.2, Appendix A | Every draw is a hash of (seed, identity, purpose). A wonder would need purpose numbers of its own |
| The four ages | `races-basis.md`, "The four ages" | The Dawn, the Old Realms of the sorcerer-kings, the Ashen Years, the Scattered Age. The lore of the ancient wonders hangs on them |
| Lore of the biomes | `model/static/Biome.cs` | Already tells of barrows on the temperate grassland, buried cities in the cold desert, the frozen dead of the Dawn in the tundra and the grave groves of the Amberbloods |
| Notes of the user | `braindump.md`, "Biomes" | Not decided: "Geysers, Tarpits, Craters, Canyons, Cliffs, Waterfalls, Glaciers, Icebergs, Rock Formations" as landmarks, and Crystal, Flatland caves and Geysers as possible new biomes. All nine and all three have an entry in §4 |

---

## 1. The question and the findings

**The question.** Which wonders could the generator place to make locations memorable, where would each stand in terms the generator already has, and how have other games solved the placing?

**Counts.** 35 games and one tabletop setting read: 13 strategy, simulation and sandbox games in §2.1 to §2.3, and 22 role-playing games and the Forgotten Realms setting in §2.4. 444 rows of examples collected in §3: 69 natural wonders of the three Civilization games, 79 wonders, landmarks and structures of the ten other strategy and sandbox games, 111 landmarks of role-playing games, 168 real-world types (113 natural, 55 ancient) and 17 tabletop tables. The catalogue of §4 has 150 wonders: 99 natural, 36 ancient and 15 magical.

**Ten findings.**

1. **Every strategy game read ties a wonder to terrain by a small set of predicates.** The tile's own terrain, required and forbidden neighbours with minimum and maximum counts, distance to coast or land, and sometimes latitude or the rank of the landmass [U-JSON] [X6]. Uluru in Civilization VI must have desert on every side; Everest must be a mountain beside lower land and away from the coast [X6]. This repo has richer terrain than those games (bedrock, a real height map, rivers with a flow), so the same kind of rule can be much closer to the real geology.
2. **The count is a small fixed budget, and the pool is larger than the budget.** Civilization V and VII place 2 or 3 to 7 wonders by map size out of a pool of 17 and of more than 18 [CF-469115] [CF-698397]. A map therefore never shows them all, and two maps differ. Master of Magic places exactly 93 sites [MOM-EZ]; Valheim and Terraria give each type a maximum [VH-POI] [TR-PYR].
3. **Spacing is either a hard radius or a soft score.** Civilization V blocks other wonders within a radius of a fifth of the map height [CF-508236]. Civilization VI scores a site by its distance to the nearest wonder, up to 10 hexes, plus a random part, and takes the best [CF-682501]. Minecraft uses a grid: one attempt per grid region, with a spacing and a minimum separation, a salt per structure set and a biome filter [MC-SET]. The Minecraft scheme is a pure function of seed and position, which is what this generator needs.
4. **Rules that are too narrow make wonders that never appear, and nobody notices at first.** Three coastal wonders of Civilization VI are reported never to spawn on huge maps because of an ice check [CF-627781]; three wonders of Civilization VII almost never spawned at launch because they needed a waterfall tile or one narrow biome, and a patch had to raise their rate [CF-696291] [P111]. The remedies in the sources: place the wonder with the fewest valid sites first and keep substitutes [U-KT], and measure.
5. **Being first to see a wonder is rewarded everywhere.** Permanent happiness per wonder found in Civilization V [WOS5], era score 3 for the first and 1 for the others in Civilization VI [GR6], 50 fame for the first in Humankind [HK-NW]. For a single-player game of exploration the lesson is that the finding itself is the reward, before any effect.
6. **Role-playing games repeat a small number of landmark types with a fixed deal each.** Thirteen standing stones that each give one lasting gift in Skyrim [UESP Skyrim:Standing_Stone], places of power that give a skill point in The Witcher 3 [FX-W3 Places+of+Power], lesser great trees that each hold the same kind of prize in Elden Ring [ER Minor_Erdtree]. The player learns the type once and then seeks its instances.
7. **The unique landmark is seen from far away and orders the land around it.** One volcano in the middle of an island that drives the weather of every region around it [UESP Lore:Red_Mountain], one tree over a whole map [ER Erdtree], one mountain in the middle of each region where no quest markers exist [F:outward Conflux_Mountain]. A storm, a glow or a patch of darkness seen from a distance pulls the player [ZW Thundra_Plateau] [ZW Thyphlo_Ruins].
8. **Ancient remains carry the history, and the history can be made after the fact.** Caves of Qud ties every historic site to one of five generated rulers, puts the oldest in the most dangerous land, and renames places from generated events [QUD-HS] [GB17]. Dwarf Fortress lets ruins and lairs come out of a simulated history [DF-SITE]. This repo has no simulated history, but it has four shared ages, and a wonder can be tied to one of them at no cost.
9. **The real world supplies far more types than the games use.** The games read here draw on perhaps forty real types. The base stock of §3.5 and §3.6 has 168, and nearly all of the natural ones name the rock, the climate and the water they need, which is exactly a placement rule.
10. **Tabletop tables sort discoveries the same way everywhere:** natural feature, unnatural feature, structure or ruin, evidence [PW] [WP2] [PF2-HEX]. Several give a landmark by combining columns (subject, material, condition, special) [INK]. That is a cheap way to make two instances of one type differ.

---

## 2. How other games do it

### 2.1 Civilization V, VI and VII

**What.** Named natural wonders of the real world, with a few mythical ones (a fountain of youth, a golden city). 17 in Civilization V with all expansions [WOS5], 34 in standard play in Civilization VI plus 3 in scenarios [GR6] [X6], 12 in Civilization VII at launch and at least 18 by March 2025 [GX7] [P110] [P111]; the publisher's guide to the Earth map speaks of more than 20 [CIV7-EARTH].

**How many.** Civilization V: 2, 3, 4, 5, 6, 7 by map size from duel to huge, hard-coded, and fewer when fewer wonders find a valid site [CF-469115] [CF-476856]. Civilization VII: 3 to 7 from tiny to huge [CF-698397]. Civilization VI: 7 on a huge map by its `Maps.xml` [CF-682501]. Two sources say "continents plus one" for Civilization VI [GR6] [FW-CIV6]; the forum reading of the map file does not support it. The conflict is not resolved here.

**How placed.** In Civilization V each wonder has a rule over the tile and its six neighbours, read here from Unciv, whose code comments restate the original rule [U-JSON] [U-KT]. Some examples: the geyser stands on grassland, plains, tundra or mountain with 3 to 6 hills or mountains around it and no coast; the meteor crater on desert or tundra with no grassland beside it; the island volcano on ocean beside shallow water and away from ice, and its neighbours are turned into coast; two mountains must not stand on the largest landmass. The placed tile is then converted, mostly to mountain. A weight per wonder makes three of them rare: 1, 2 and 5 against 10 for the others [CF-476856]. The order of work is the starts of the players, then the wonders, then the city-states, and a start blocks wonders within 4 tiles [CF-476856] [CF-508236]. Candidates are ordered, the first N are placed and the rest stand in when one fails [CF-469115]; Unciv sorts the chosen wonders by their number of valid sites, fewest first [U-KT].

In Civilization VI the rule vocabulary is in the XML: the terrains allowed for the tile, terrains or features required beside it, terrains forbidden beside it, "not near" a feature such as ice, a minimum and a maximum distance to land for water wonders, and the name of a script routine for wonders of several tiles with a shape [X6]. No wonder may sit on a river [X6]. A wonder covers 1 to 4 tiles. The site is chosen by a score: the distance to the nearest other wonder times 100 up to 10 hexes, nearly flat beyond that, plus a random 0 to 99 [CF-682501]. The wiki states a minimum of 8 hexes instead [FW-CIV6] **[partially verified]**.

In Civilization VII a wonder is tied to a biome (grassland, plains, desert, tropical, tundra), and some need a feature tile such as a waterfall or a volcano [CF-696291] [P110]. A table gives each wonder a placement percentage, and 0 keeps it off the map [CF-695705]. The map of the real Earth always places seven, drawn from the pool, each at its real spot [CIV7-EARTH]. The site-scoring code was not found.

**What they give.** Yields on the tile or on the tiles beside it, and sometimes an effect on units: full healing beside a salt lake, hills ignored by religious units beside the highest mountain, a promotion for ships that pass a fjord [BBG] [CP6]. Passable wonders carry yields on their own tiles and impassable ones improve their neighbours [FW-CIV6]. In Civilization VI a wonder adds appeal to the tiles around it [GR6]. Two wonders erupt [BBG]. Finding one gives happiness (V), era score (VI) or gold for one leader (VII) [WOS5] [GR6] [P110].

**What makes them memorable.** The real name, a footprint that breaks the regular terrain, a short text, and the scarcity: five on a standard map.

### 2.2 Other strategy games

**Humankind.** 30 natural wonders of 2 to 8 tiles, some impassable, some with a list of biomes they are found on [HK-NW]. The first empire to find one gets 50 fame, every finder gets science, and the owner of the territory gets stability and the wonder's own effect; before one update every wonder had the same effect [HK-NW] [HK-BOL]. Beside them stand **landmarks**: named lakes, mountains, rivers, forests and deserts without any effect, named from fixed lists of real places, 21 to 26 names per type; the empire that reveals one fully is its discoverer [HK-LM]. The count per map and the spacing are not documented on the pages read.

**Age of Wonders 4.** Ancient wonders in three tiers (bronze, silver, gold): on first sight the player learns the name, the type, the tier and a text that hints at what is inside, and each instance gets a name from a list. A wonder is entered by a hero and his army, opens with an event, is fought on a map of its own, and can then be annexed as a province improvement with a large yield, a lasting effect and units of its theme [AOW-MAP]. Each type holds one of several adventures, so a second visit differs [AOW-DD9]. Landmarks, from an expansion, cannot be owned: they give an effect to every province beside them, about two on the surface and one underground on a medium map [AOW-MAP]. Magic materials are resource nodes in families of three, each family bound to a kind of terrain, with a bonus for owning a whole family [AOW-MAP].

**Endless Legend.** 39 anomalies: single tiles with extra yields in three tiers, the top tier one anomaly alone. Many are bound to kinds of region and tile; the page advises founding cities on them [EL-ANOM]. Ruins are searched once: a quest in one case of five, loot in three, nothing in one [EL-RUINS].

**Old World.** No natural wonders. A volcano is only a height value. What it has is names: long rivers and ridgelines carry the same name several times along their length, and islands, deserts, forests and lakes are named, all without effect [OW-TERR] [OW-UPD1].

**Master of Magic.** Exactly 93 encounter zones: 32 weak lairs, 25 lairs, 30 magic nodes and 6 towers that link two planes. Each has a guard budget that also sets its treasure. A lair vanishes when cleared, a node and a tower stay [MOM-EZ].

### 2.3 Simulation, roguelike and sandbox games

**Dwarf Fortress.** Geography comes from fields (elevation, rainfall, temperature, drainage, volcanism, savagery); volcanoes stand on hot spots of the volcanism field; regions of one biome are detected afterwards and named [DF-WG]. The counts are parameters with rejection: a minimum of high peaks, of volcanoes, of river heads, separate counts of caves in and outside mountains, caps for the great beasts; a world that misses them is thrown away and made again [DF-AWG]. A region is good, neutral or evil, and with its savagery that gives nine surroundings, each with flora and fauna of its own [DF-REG] [DF-SUR]. The sites of beasts are types: a lair, a pillared shrine of a titan, a labyrinth with one minotaur, a vault [DF-LAIR] [DF-SHRINE] [DF-LAB] [DF-VAULT]. Ruins are not placed: they are what the simulated history leaves [DF-RUINS]. Names are compounds from a shared vocabulary of 2,196 roots in six languages [DF-LANG].

**Caves of Qud.** The map and the story sites are fixed; villages, ruins, historic sites and lairs are made anew [QUD-WM]. At least 8 historic sites per world, each tied to one of five generated rulers. The age of the ruler sets the danger of the land the site stands in, and the first two sites are within set distances of the start. They are found by reading statues or trading secrets, and the bottom floor holds a relic, often the thing the ruler lost there [QUD-HS]. The history is made by picking events at random and writing a cause afterwards; an event renames places and items, and every place a ruler visited becomes a site [GB17]. Villages have quotas per biome [QUD-VIL].

**Minecraft.** A structure set has a spacing (the mean distance between attempts, in chunks), a separation (the minimum), a salt and sometimes a frequency, and an attempt succeeds only in an allowed biome. A desert pyramid is 32 and 8 in deserts, a woodland mansion 80 and 20 in one forest, an ancient city 24 and 8 in one underground biome. One structure is kept 10 chunks from villages. One uses concentric rings instead of a grid [MC-SET] [MC-STRUCT].

**Valheim.** Points of interest are placed type by type in a fixed order, the important ones first. For each type random zones are tried, up to 100,000 times, until its maximum is placed. A position must fit the biome, the distance from the centre, the altitude, the forest factor and the flatness, and no like point may be nearer than a minimum distance. Stone circles: 25 in the meadows, 200 m apart. Boss altars: 3 to 5 per type, 3,000 m apart [VH-POI].

**Terraria.** Generation runs as named passes. A pyramid is attempted with 80 % in each small desert, must be far from the edges and from one other structure and 220 tiles from the next, and a failure is not tried again, so a world has 0 to 4. Floating islands have a maximum and a minimum of one. A sword shrine is attempted once to four times at 50 % each, and one in thirty holds a rarer sword [TR-PYR] [TR-FI] [TR-ESS].

### 2.4 Role-playing games

Here a landmark is authored, not generated, so there are no placement rules to read. What can be read is what kinds exist and what they do. Every source in this section is a community wiki; none is a publisher's site (§8).

- **Navigation.** The highest mountain, the central volcano or the great tree is seen from most of the map and tells the player where it is [UESP Skyrim:Throat_of_the_World] [UESP Lore:Red_Mountain] [ER Erdtree]. Outward and Gothic give no markers at all, so landmarks are the navigation: a mountain in the middle of each region and a tall pylon [F:outward Conflux_Mountain] [F:outward Vigil_Pylon].
- **A repeated type with a fixed deal.** Standing stones with one lasting gift [UESP Skyrim:Standing_Stone], inscribed walls that each teach a word [UESP Skyrim:Word_Wall], places of power [FX-W3 Places+of+Power], stone prison rings that each hold one foe and one prize [ER Evergaol], springs where a token is traded for health [ZW Spring_of_Power], a source of power in a mountain where health is traded for magic for good [F:outward Ley_Line].
- **A collection.** Dragon Age: Inquisition counts 118 landmarks in 10 collections and rewards each completed set [F:dragonage Landmarks]. Xenoblade makes every found landmark a point of fast travel and hides scenic secret areas [F:xenoblade Secret_Area].
- **A hidden world.** One vast lit cavern under three ruins [UESP Skyrim:Blackreach], underground rivers reached by a lift in a well [ER Siofra_River], a lightless underworld under the whole map entered through pits [ZW Chasm].
- **A zone as the landmark.** Kenshi gives each zone one hazard or relic: a valley burned by beams from the sky by day, acid rain, perpetual fog, a plain of bones [F:kenshi Venge] [F:kenshi Deadlands] [F:kenshi Fog_Islands] [F:kenshi Bonefields]. There are no gifts: the reward is loot and the story pieced together.
- **Remains of a lost people.** Nearly every game has one vanished people whose ruins are a repeated site type with its own guardians and material [UESP Skyrim:Dwarven_Ruins] [F:witcher Elven_Ruins] [F:pillarsofeternity Engwithan] [F:kenshi Lost_Library].
- **Giant remains.** Skeletons too large for any living beast, with a shrine under the skull or a fountain between the ribs [ZW Gerudo_Great_Skeleton], a manor district inside one shell [UESP Morrowind:Ald'ruhn], a valley where the great beasts go to die [F:monsterhunter Rotten_Vale].
- **A place whose story explains it.** A tree hung with the dead of a war, a swamp ruled by three witches, a moor left by a war of magic, a desert made by magic [F:witcher Hanged_Man's_Tree] [F:witcher Crookback_Bog] [F:forgottenrealms High_Moor] [F:forgottenrealms Anauroch].

### 2.5 Patterns worth taking

This section is my own synthesis.

1. **A wonder is a type plus a placement rule, and the rule speaks the terrain's own words.** For this repo: biome, elevation, bedrock, water site, height, climate fields, Supernatural power. The catalogue of §4 is written in this form.
2. **A budget per kingdom smaller than the pool.** With 150 types and, say, one to three wonders in a kingdom, a player who crosses twenty kingdoms has still not seen half. The world is unbounded, so unlike a Civilization map there is no "per map" count: the budget must be per kingdom or per area, and it must be a pure function of the foundation.
3. **The Minecraft grid is the placement scheme that fits an unbounded world.** One attempt per grid square of some size, a salt per wonder type or group, a filter on the terrain, and a separation. It needs no knowledge of other kingdoms beyond the terrain under the attempt. The alternative, the scored choice of the best hamlet in a kingdom (as the Prospects for cities and towns are found), gives better sites and a guaranteed count, and needs a rule for wonders at borders.
4. **Rarity in two steps.** A weight per type (the Civilization V weights 1, 2, 5 and 10), and for some types the narrowness of the terrain rule. The second must be measured: a wonder that needs carbonate hills in a wet tropical hamlet with a large river may exist once in a thousand kingdoms or never.
5. **Fewest sites first, with substitutes.** When a kingdom is to get N wonders, place the type with the fewest valid hamlets first and fall back to the next candidate when a type finds no site.
6. **Scale as a property of the type.** One tile to four in Civilization VI, two to eight in Humankind. Here: a point in a hamlet, a hamlet, several hamlets. A wonder of several hamlets needs a shape rule (a row along a coast, a patch, a ring).
7. **Three kinds of presence.** Unique and seen from afar (the lone peak, the great tree); a repeated type of the same deal (stone rings, barrows); a zone (a singing dune sea, a blighted waste). The catalogue has all three, and they probably need different counts.
8. **A name for the instance and a text for the type.** Age of Wonders 4 and Humankind show the pair: the type has a description and a lore, the instance has a name. This repo already holds a description and a lore for every biome, bedrock and race, and name generators per race. What names a wonder is open (§6).
9. **Tie the ancient to the ages.** An ancient wonder gets one of the four ages and, through the races of its kingdom, a people that tells its story. No simulation is needed: Caves of Qud writes the cause after the event.
10. **Variation inside a type from a few columns.** Material from the bedrock, condition (whole, fallen, half buried, overgrown) from a draw, the people who tell of it from the races of the kingdom.

---

## 3. Survey tables

The catalogue of §4 points into these tables by section and name.

### 3.1 The natural wonders of Civilization V, VI and VII

**Civilization V** (17). Placement from [U-JSON] and [U-KT], yields from [WOS5]. All are one tile and impassable except the reef (two tiles). The last three were read from a code comment only.

| Name | What it is | Placement rule | Effect |
|---|---|---|---|
| Old Faithful | geyser | Grassland, plains, tundra or mountain; no coast beside it; 3 to 6 hills or mountains around, at most 4 mountains; little desert or tundra around | Science, happiness |
| Great Barrier Reef | reef | Ocean, all six neighbours water, 1 to 6 of them coast; a band of latitude; two tiles | Food, production, gold, science |
| Mount Fuji | volcano | Grassland or plains; no coast, tundra, desert, mountain or marsh beside it; at most 2 hills; not on the largest landmass | Gold, culture, faith |
| Barringer Crater | meteor crater | Desert or tundra; no coast or grassland beside it; few mountains around | Gold, science |
| Grand Mesa | mesa | Plains, desert or tundra; no coast or grassland beside it; 2 to 6 hills around | Production, gold |
| Rock of Gibraltar | coastal rock | Grassland; 1 to 5 coast tiles and exactly one mountain beside it; the other neighbours become coast | Food, gold |
| Krakatoa | island volcano | Ocean beside shallow water; no ice beside it; neighbours become coast | Science |
| Cerro de Potosi | silver mountain | Plains or mountain; no coast; a hill beside it; half weight | Gold |
| El Dorado | mythical city | Plains beside jungle; no coast; weight 2 of 10 | Culture; gold to the first finder |
| Fountain of Youth | mythical spring | Plains; no coast; weight 1 of 10 | Happiness; units beside it heal twice as fast for good |
| Mount Sinai | mountain | Desert or plains; 3 to 6 desert tiles around; no coast, grassland, tundra or marsh | Faith |
| Sri Pada | mountain | Plains or grassland; no tundra, desert or marsh; not on the largest landmass | Food, faith, happiness |
| Mount Kailash | mountain | Plains or grassland; 4 to 6 hills or mountains around; no coast or marsh | Faith, happiness |
| Uluru | rock monolith | Plains or desert; 3 to 6 plains around; no coast, grassland, tundra or marsh | Food, faith |
| King Solomon's Mines | mythical mine | At most 2 mountains around; away from oceans | Production |
| Lake Victoria | lake | Away from oceans; gives fresh water [CF-508236] | Food |
| Mount Kilimanjaro | volcano | Plains or grassland; at least 2 hills around; away from oceans | Food, culture; units beside it cross hills faster for good |

**Civilization VI** (34 in standard play). Placement from [X6] with shape notes from [WB6]; tiles and effects from [GR6], [BBG], [CP6]. No wonder may sit on a river tile.

| Name | What it is | Tiles | Placement rule | Effect in a few words |
|---|---|---|---|---|
| Great Barrier Reef | reef | 2 | Coast; not near ice; exactly 1 from land | Food, science |
| Cliffs of Dover | sea cliffs | 2 | Grass hills or plains hills, coastal | Culture, gold, food |
| Crater Lake | caldera lake | 1 | Flat plains or tundra | Faith, science, fresh water |
| Dead Sea | salt lake | 2 | Flat grass or desert; no mountain or coast beside it | Faith, culture; full healing beside it |
| Mount Everest | mountain massif | 3 | Mountain beside flat or hill land; no coast; three in a triangle | Faith; religious units ignore hills |
| Galapagos Islands | islands | 2 | Coast; not near ice; 2 to 3 from land | Science beside it |
| Mount Kilimanjaro | volcano | 1 | Mountain; no other mountain or coast beside it | Food beside it; erupts |
| Pantanal | wetland | 4 | Flat plains or grass; no snow or coast beside it | Food, culture |
| Piopiotahi | fjord | 3 | Grass or plains at the coast; routine of its own | Culture, gold beside it |
| Torres del Paine | mountain group | 2 | Grass, plains or tundra; no mountain, desert, snow or coast beside it | Doubles the terrain yields beside it |
| Tsingy de Bemaraha | stone forest | 1 | Grass, plains or tundra; no coast beside it | Culture, science beside it |
| Yosemite | valley | 2 | Plains or tundra beside forest; no coast; two tiles side by side | Gold, science beside it |
| Eyjafjallajökull | ice-cap volcano | 2 | Snow or tundra beside the same; no coast | Culture, food beside it; erupts |
| Lysefjord | fjord | 3 | Tundra or plains; two tiles on the coast | Production; a promotion to ships that pass |
| Giant's Causeway | basalt columns | 2 | Flat grass or plains, and coast | Culture; strength to land units that pass |
| Uluru | rock monolith | 1 | Desert; every neighbour desert | Faith, culture; high appeal |
| Ha Long Bay | karst bay | 2 | Coast; not near ice; exactly 1 from land | Food, production, culture; defence |
| Delicate Arch | rock arch | 1 | Desert or desert hills; no coast | Faith, gold beside it |
| Eye of the Sahara | eroded dome | 3 | Desert or desert hills; no coast | Production, science |
| Lake Retba | pink lake | 2 | Grass or plains; no coast | Culture, gold; no fresh water |
| Matterhorn | mountain peak | 1 | Mountain beside flat or hill land; no coast | Culture; land units ignore hills |
| Mount Roraima | tabletop mountain | 4 | Grass mountain, hills or flat; no coast | Faith, science beside it |
| Ubsunur Hollow | steppe basin | 4 | Tundra or tundra hills; no coast | Faith, food, production |
| Zhangye Danxia | coloured ridges | 3 | Mountain beside flat or hill land; no coast | Points for great persons |
| Chocolate Hills | cone hills | 4 | Grass or plains; no coast | Food, production, science |
| Gobustan | rock-art site | 3 | Plains; no coast | Culture, production |
| Ik-Kil | sinkhole | 1 | Grass or plains beside jungle; no coast | Faster building beside it; fresh water |
| Mato Tipila | rock tower | 1 | Grass, plains, tundra or desert; no coast | Faith, production beside it |
| Pamukkale | travertine terraces | 2 | Grass, plains or desert; no coast | Amenity; fresh water |
| Sahara el Beyda | white desert | 4 | Desert; no coast | Science, culture, gold |
| Mount Vesuvius | volcano | 1 | Mountain beside flat or hill land; coast allowed | Production beside it; violent eruptions |
| Bermuda Triangle | ocean zone | 3 | Ocean [GR6]; no rule from the XML found | Science; moves a ship elsewhere |
| Païtiti | lost city | 3 | Plains, grassland, desert [GR6] | Gold, culture |
| Fountain of Youth | mythical spring | 1 | Grassland, plains, desert [GR6] | Science, faith; healing |

**Civilization VII** (18 found). Effects from [GX7]; tile counts from [TS7], a weak source; biomes from [P110], [P111], [CF-696291], [M7]. No XML rule was found.

| Name | What it is | Placement, as far as stated |
|---|---|---|
| Grand Canyon | canyon | Not stated |
| Great Barrier Reef | reef | Marine; four tiles in a row |
| Gullfoss | waterfall | Needs a waterfall tile, hence very rare |
| Hoerikwaggo | table mountain | Not stated |
| Iguazu Falls | waterfall | Needs a waterfall tile, hence very rare |
| Mount Kilimanjaro | volcano | Volcano tiles |
| Redwood Forest | forest | Vegetated tiles |
| Thera | island volcano | Volcanic, ringed by ocean |
| Torres del Paine | mountain group | Not stated |
| Uluru | rock monolith | Desert |
| Valley of Flowers | alpine valley | Plains biome only at launch; rate raised in a patch |
| Zhangjiajie | sandstone pillars | Rough terrain |
| Bermuda Triangle | ocean zone | Not stated |
| Mount Everest | mountain | Not stated; reveals all mountains of its continent when found |
| Machapuchare | mountain | Tropical biome |
| Mount Fuji | volcano | Grassland biome |
| Vinicunca | coloured mountain | Desert biome |
| Vihren | mountain | Plains biome |

### 3.2 Other strategy games

| Game | Name | Type | One line | Source |
|---|---|---|---|---|
| Humankind | Mount Everest | mountain, 4 tiles, impassable | Arctic, taiga or tundra; industry, influence, faith | [HK-NW] |
| Humankind | Mount Vesuvius | volcano, 2 tiles | Mediterranean, grassland or temperate; faith | [HK-NW] |
| Humankind | Great Barrier Reef | reef, 8 tiles, sea | Money, influence, food on a harbour | [HK-NW] |
| Humankind | Lake Baikal | lake, 4 tiles | Arctic, tundra or taiga; faith | [HK-NW] |
| Humankind | Yellowstone | thermal field, 5 tiles | Money, science per researcher | [HK-NW] |
| Humankind | Danakil Desert | salt and sulphur desert, 2 tiles | Badlands or desert; more money per salt | [HK-NW] |
| Humankind | Perito Moreno Glacier | glacier, 4 tiles | Influence, money, science | [HK-NW] |
| Humankind | Kawah Ijen | acid crater, 2 tiles | Tropical to temperate; industry and money per worker | [HK-NW] |
| Humankind | Hạ Long Bay | karst bay, 4 tiles | Naval strength, vision | [HK-NW] |
| Humankind | Vinicunca | coloured mountain, 4 tiles | Yields on hamlets | [HK-NW] |
| Humankind | Victoria Falls | waterfall, 2 tiles | Tropical to savanna; food, money, lower upkeep | [HK-NW] |
| Humankind | Uluṟu | monolith, 5 tiles | Savanna to desert; faith | [HK-NW] |
| Humankind | The other 18 | by name only | Aitutaki Lagoon, Atacama Desert, Bungle Bungle Range, Chocolate Hills, Eldgjá, Great Blue Hole, Gunung Mulu, Lake Hillier, Lake Natron, Lençois Maranhenses, Monument Valley, Mount Kilimanjaro, Mount Roraima, Pamukkale, Salar de Uyuni, Salto Ángel, Whakaari Volcano, Zuma Rock | [HK-NW] |
| Humankind | Landmarks | named lake, mountain, river, forest, desert | No effect; a little fame to the empire that reveals one fully | [HK-LM] |
| Age of Wonders 4 | Ancient Cave | bronze wonder | Production; mana per quarry; serpents to rally | [AOW-MAP] |
| Age of Wonders 4 | Castle Ruins | bronze wonder | Draft; a place to deploy units | [AOW-MAP] |
| Age of Wonders 4 | Crystal Forest | bronze wonder | Mana | [AOW-MAP] |
| Age of Wonders 4 | Hidden Wellspring | bronze wonder | Food; heals units in the domain | [AOW-MAP] |
| Age of Wonders 4 | Lost Tomb | silver wonder | Knowledge | [AOW-MAP] |
| Age of Wonders 4 | Magma Forge | silver wonder | Cheaper units; a fire giant to rally | [AOW-MAP] |
| Age of Wonders 4 | Secret Temple | silver wonder | Mana | [AOW-MAP] |
| Age of Wonders 4 | Golden Ziggurat | gold wonder | Gold; a phoenix to rally | [AOW-MAP] |
| Age of Wonders 4 | Lost Wizard Tower | gold wonder | Blocks spells; a bone dragon to rally | [AOW-MAP] |
| Age of Wonders 4 | World Tree | gold wonder | Food and production | [AOW-MAP] |
| Age of Wonders 4 | Giant's Throne | gold wonder | More imperium from the provinces beside it | [AOW-MAP] |
| Age of Wonders 4 | Infernal Volcano | landmark | Mana and an eruption effect on the provinces beside it | [AOW-MAP] |
| Age of Wonders 4 | Cascade Falls | landmark | Stability; units regenerate | [AOW-MAP] |
| Age of Wonders 4 | Ancient Dragon Hoard | landmark | Gold; dragons to recruit | [AOW-MAP] |
| Age of Wonders 4 | Icebound Behemoth | landmark | Knowledge; vision | [AOW-MAP] |
| Endless Legend | Golden Tree | anomaly, top tier | The only one of its tier: the highest yields and approval | [EL-ANOM] |
| Endless Legend | Dragon Tree, Life Tree | anomaly, middle tier | Trees with yields and approval | [EL-ANOM] |
| Endless Legend | Earthspine | anomaly, middle tier | Dust, science, approval | [EL-ANOM] |
| Endless Legend | Oasis | anomaly, middle tier | Food, approval | [EL-ANOM] |
| Endless Legend | Stasis Pillar, Wizard Stone | anomaly, middle tier | Science, approval | [EL-ANOM] |
| Endless Legend | Caldera Lake, Fumarole, Geysers | anomaly, low tier | Industry and dust or science | [EL-ANOM] |
| Endless Legend | Ice Sculptures | anomaly, low tier | Science | [EL-ANOM] |
| Endless Legend | Salt Desert | anomaly, low tier | Food, dust | [EL-ANOM] |
| Endless Legend | Temple, unspoiled and sunken ruins | searchable site | A quest, loot or nothing | [EL-RUINS] |
| Old World | Volcano | a height value | Impassable; longer range and sight | [OW-TERR] |
| Old World | Name tags | names without effect | One name repeated along a long river or ridge; names for islands, deserts, forests, lakes | [OW-UPD1] |
| Master of Magic | Lair | guarded site | 57 per game; vanishes when cleared | [MOM-EZ] |
| Master of Magic | Node | magic source | 30 per game, with an aura of 5 to 20 tiles; stays | [MOM-EZ] |
| Master of Magic | Tower of Wizardry | gate between planes | 6 per game; stays | [MOM-EZ] |

### 3.3 Simulation, roguelike and sandbox games

| Game | Name | Type | One line | Source |
|---|---|---|---|---|
| Dwarf Fortress | Volcano | terrain feature | A magma pipe of one tile; a few per world, on hot spots of a volcanism field | [DF-VOLC] [DF-WG] |
| Dwarf Fortress | Cave | natural site | A rock mound with a way to the caverns; beasts move in with hoards | [DF-CAVE] |
| Dwarf Fortress | Lair | beast site | Home of a great beast or of a named predator that killed someone of the history | [DF-LAIR] |
| Dwarf Fortress | Shrine | beast site | A pillared open space, home of a titan or a colossus | [DF-SHRINE] |
| Dwarf Fortress | Labyrinth | beast site | Tunnels and a treasure room; one minotaur each | [DF-LAB] |
| Dwarf Fortress | Vault | mythic site | A cylinder built by a demon and guarded, with a slab that holds a true name | [DF-VAULT] |
| Dwarf Fortress | Tomb | site of a people | A pyramid or tower for rulers, trapped, with a mummy | [DF-TOMB] |
| Dwarf Fortress | Ruins | emergent site | Any site abandoned or destroyed in the history | [DF-RUINS] |
| Dwarf Fortress | Surroundings | region quality | Nine, from serene to terrifying, by good or evil and savagery | [DF-SUR] |
| Caves of Qud | Historic site | generated ruin | Tied to one of five rulers; the older the ruler, the more dangerous the land; a relic at the bottom | [QUD-HS] |
| Caves of Qud | Renamed places | generated names | A battlefield renamed for the ruler's domain, a city for the ruler who sacked it | [GB17] |
| Caves of Qud | Ruler's statue or shrine | lore marker | Shows one event and reveals a site | [QUD-HS] [GB17] |
| Caves of Qud | Lair | generated dungeon | Looks like a well-kept ruin; a legendary creature at the bottom | [QUD-LAIR] |
| Caves of Qud | Village | generated settlement | 23 to 35, with a quota per biome, two history events and a quest | [QUD-VIL] |
| Minecraft | Desert pyramid | structure | Desert; spacing 32, separation 8 chunks | [MC-SET] [MC-STRUCT] |
| Minecraft | Jungle pyramid | structure | Jungle; 32 and 8 | [MC-SET] [MC-STRUCT] |
| Minecraft | Igloo | structure | Snowy biomes; 32 and 8 | [MC-SET] [MC-STRUCT] |
| Minecraft | Swamp hut | structure | Swamp; 32 and 8 | [MC-SET] [MC-STRUCT] |
| Minecraft | Woodland mansion | structure | One forest biome; 80 and 20, the rarest on the surface | [MC-SET] [MC-STRUCT] |
| Minecraft | Ocean monument | structure | Deep ocean; 32 and 5 | [MC-SET] [MC-STRUCT] |
| Minecraft | Ancient city | structure | One underground biome; 24 and 8 | [MC-SET] [MC-STRUCT] |
| Minecraft | Trail ruins | structure | Some forests; buried with only the tip showing | [MC-SET] [MC-STRUCT] |
| Minecraft | Ruined portal | structure | Almost anywhere; 40 and 15 | [MC-SET] [MC-STRUCT] |
| Minecraft | Shipwreck | structure | Oceans and beaches; 24 and 4 | [MC-SET] [MC-STRUCT] |
| Minecraft | Buried treasure | structure | Beaches; 1 % per chunk | [MC-SET] [MC-STRUCT] |
| Minecraft | Stronghold | structure | 128 in concentric rings | [MC-SET] |
| Minecraft | Pillager outpost | structure | A fifth of the attempts; never within 10 chunks of a village | [MC-SET] |
| Valheim | Stone circle | point of interest | Meadows; at most 25; 200 m apart | [VH-POI] |
| Valheim | Runestone | point of interest | 25 to 50 per biome; 128 m apart | [VH-POI] |
| Valheim | Burial chambers | point of interest | One forest biome; at most 200; 128 m apart; the inside is random | [VH-POI] |
| Valheim | Sunken crypt | point of interest | Swamp; at most 400; 64 m apart | [VH-POI] |
| Valheim | Boss altars | point of interest | 3 to 5 per boss; 3,000 m apart; bound to a biome, an altitude and a distance from the centre | [VH-POI] |
| Terraria | Pyramid | structure | 0 to 4; attempted in small deserts; fixed distances from other things; no second try | [TR-PYR] |
| Terraria | Floating island | structure | 1 to 6 by world size; in the upper sixth of the map | [TR-FI] |
| Terraria | Enchanted sword shrine | structure | 1 to 4 attempts of 50 %; a third show a tell-tale shaft | [TR-ESS] |
| Terraria | Dungeon | structure | One per world, at one edge, on the side of the snow | [TR-DUN] |

### 3.4 Role-playing games

The rows from UESP, the Fandom wikis and Zelda Wiki rest on the lead of the article, not on the whole article **[partially verified]**. "Gives" is what the player gets there.

| Game | Name | Type | What it is | Gives | Source |
|---|---|---|---|---|---|
| Skyrim | Throat of the World | highest mountain with a pilgrim stair | The tallest peak, a monastery on its slope | Stages of the main quest | UESP Skyrim:Throat_of_the_World |
| Skyrim | Standing Stones | lone magic stones, one ring of three | 13 stones in the wilderness, one per constellation | One lasting gift at a time | UESP Skyrim:Standing_Stone |
| Skyrim | Blackreach | vast lit cavern with a ruined city | Under three ruins, entered with a key | A unique plant, ore, a quest | UESP Skyrim:Blackreach |
| Skyrim | Eldergleam Sanctuary | giant sacred tree in a lit cave | An ancient tree among hot springs | A quest for sap or a sapling | UESP Skyrim:Eldergleam_Sanctuary |
| Skyrim | Dragon mounds | ancient burial mounds | 24 flat round mounds without a map marker | Fights as the story goes on | UESP Skyrim:Dragon_Mounds |
| Skyrim | Word walls | inscribed ancient walls | Curved walls in an old tongue at lairs and ruins | One word of power each | UESP Skyrim:Word_Wall |
| Skyrim | Eastmarch sulphur pools | hot-spring plain | Steaming pools in a snowy land | Plants found only there | UESP Skyrim:Eastmarch |
| Skyrim | Bonestrewn Crest | bone-strewn hilltop | A crest littered with mammoth bones in mist | A word wall | UESP Skyrim:Bonestrewn_Crest |
| Skyrim | Dwarven ruins | ruins of a vanished people | Halls of metal and stone, still guarded by machines | Loot | UESP Skyrim:Dwarven_Ruins |
| Morrowind | Red Mountain | central volcano | Dominates the island; drives ash storms | The end of the game | UESP Lore:Red_Mountain |
| Morrowind | Ghostfence | barrier ring around a crater | A wall of pillars held up by the spirits of ancestors | Gates a region | UESP Lore:Ghostfence |
| Morrowind | Skar | colossal shell as a building | A district inside the shell of a giant crab | Halls and shops | UESP Morrowind:Ald'ruhn |
| Morrowind | Ashlands | ash waste | Stone spires, ash mires and lava channels | A hazard region | UESP Morrowind:Ashlands |
| Morrowind | Silt strider husks | giant remains | Dried husks of very large arthropods | Scenery | UESP Morrowind:Silt_Strider |
| Morrowind | Daedric shrines | alien ruined shrines | Great strange buildings, many in ruins | Loot at a risk | UESP Morrowind:Daedric_Shrines |
| Morrowind | Giant mushrooms | fungus trees | Mushrooms the size of trees | Nothing | **[unverified]** |
| The Witcher 3 | Places of Power | magic stones | 23 across the regions | A skill point each | FX-W3 Places+of+Power |
| The Witcher 3 | Hanged Man's Tree | gallows tree | A tree hung with the dead of a war | A quest | F:witcher Hanged_Man's_Tree |
| The Witcher 3 | Ancient Oak | haunted old tree over caves | A spirit beats like a heart under it | A hard choice | F:witcher Ancient_Oak |
| The Witcher 3 | Crookback Bog | witch-ruled swamp | A great swamp ruled by three crones | Main quest | F:witcher Crookback_Bog |
| The Witcher 3 | Bald Mountain | sabbath mountain | A yearly gathering on a bare mountain | Main quest | FX-W3 Bald+Mountain |
| The Witcher 3 | Gedyneith | sacred tree of druids | A great tree with grottoes dug into its hill | A guarded treasure nearby | F:witcher Gedyneith |
| The Witcher 3 | Elven ruins | ruins of an elder people | Human cities stand on them | Dungeons | F:witcher Elven_Ruins |
| The Witcher 3 | Whale graveyard | beach of giant bones | A shore with whale skeletons | Not known | **[unverified]** |
| Elden Ring | Erdtree | glowing tree over the whole land | Seen from everywhere | The final goal | ER Erdtree |
| Elden Ring | Minor Erdtrees | regional giant trees | 11, most with a guardian | The same kind of prize each | ER Minor_Erdtree |
| Elden Ring | Siofra River | underground river with ruins | Reached by a lift in a well. Its false night sky is **[unverified]** | Bosses, materials | ER Siofra_River |
| Elden Ring | Nokron | buried city opened by a falling star | A crater opens the way after an event | A key item | ER Nokron,_Eternal_City |
| Elden Ring | Lake of Rot | underground rot lake | A putrid lake with ruins below | A way to a hidden plateau | ER Ainsel_River |
| Elden Ring | Divine Towers | colossal towers | Six, most behind a boss | Wakes a great rune | FX-ER Divine+Towers |
| Elden Ring | Walking Mausoleums | walking buildings | Seven stone buildings on four legs, some with bells | Copies a prize | FX-ER Wandering+Mausoleum |
| Elden Ring | Evergaols | stone prison rings | Rings of grey brick in the ground | One foe and one prize each | ER Evergaol |
| Elden Ring | Swamp of Aeonia | blighted land | A red land left by a duel of demigods | Bosses | ER Swamp_of_Aeonia |
| Elden Ring | Dragonbarrow | roost under endless rain | An old dragon and her brood under a storm that never stops | Not stated | ER Caelid |
| Elden Ring | Forge of the Giants | ever-burning cauldron | A forge the size of a crater on a mountain | A point of no return | FX-ER Forge+of+the+Giants |
| Zelda | Great skeletons | colossal skeletons | Three: in a desert, in an ice cave, on a mountain; a shrine under one skull | A fountain, a shrine | ZW Gerudo_Great_Skeleton, ZW Hebra_Great_Skeleton |
| Zelda | Satori Mountain | glowing mountain | A blossom tree by a pond; the top glows at times | Ore, a shrine | ZW Satori_Mountain |
| Zelda | Lost Woods | maze forest with a hidden grove | Follow the wind or be lost; a giant tree inside | A sword | ZW Korok_Forest |
| Zelda | Geoglyphs | giant ground pictures | Ancient pictures seen whole only from above | Each hides a memory | ZW Geoglyph |
| Zelda | Thundra Plateau | storm-bound plateau | Pillars and statues under a storm seen from afar | A quest ends the storm | ZW Thundra_Plateau |
| Zelda | Thyphlo Ruins | ruins in total darkness | Nothing is seen without a light | A quest | ZW Thyphlo_Ruins |
| Zelda | Forgotten Temple | forgotten temple in a canyon | Its purpose is forgotten | A shrine | ZW Tanagar_Canyon_Temple |
| Zelda | Lomei Labyrinth | giant stone labyrinth on an island | A maze with guards | A shrine | ZW Lomei_Labyrinth_Island |
| Zelda | Spring of Power | sacred spring | A ruin with a ring of falls, reached by a tunnel | Tokens for health | ZW Spring_of_Power |
| Zelda | Seven Heroines | colossal statues | Seven huge statues in desert ruins | Not stated | ZW Seven_Heroines |
| Zelda | Sky Islands | floating islands | Islands that taper to stone below | Not stated | ZW Sky_Island |
| Zelda | Chasms and the Depths | pits to a lightless underworld | 39 holes into caverns under the whole map | The way down | ZW Chasm |
| Zelda | Lightroots | glowing giant roots | Roots of great trees in the dark | Light and a map | ZW Lightroot |
| Dragon Age | Emerald Graves | forest of memorial trees | Each giant tree marks a life lost in an old war | A region | F:dragonage Emerald_Graves |
| Dragon Age | Tomb of Fairel | desert with tombs of a deep people | Five tombs each hold part of a key | Puzzles, loot | F:dragonage Tomb_of_Fairel |
| Dragon Age | Storm Coast | rainy coast with ruins | Ruins of an old port in the cliffs | A region | F:dragonage Storm_Coast |
| Dragon Age | Eluvians | ancient portal mirrors | Mirrors once used instead of roads | Travel in the story | F:dragonage Eluvian |
| Dragon Age | Astrariums | star-viewing relics | Relics of an old cult | A puzzle | F:dragonage Astrarium |
| Dragon Age | Oculara | skull viewers on overlooks | A skull with a crystal eye on a post | Shows hidden shards | F:dragonage Ocularum |
| Dragon Age | Deep Roads | underground highways and lost cities | Tunnels across a continent | Dungeons | F:dragonage Deep_Roads |
| Dragon Age | Titans | living colossus under the earth | Stone beings older than memory | A story | F:dragonage Titan |
| Dragon Age | Western Approach | blighted desert | Fertile once; a waste since one battle | A region | F:dragonage Western_Approach |
| Forgotten Realms | Underdark | cave world under a continent | Caves and tunnels under the whole surface | Setting | F:forgottenrealms Underdark |
| Forgotten Realms | Araumycos | one giant fungus | A single organism under a whole forest | Lore | F:forgottenrealms Araumycos |
| Forgotten Realms | Faerzress | glowing magic in the rock | Left by old magic; blocks some spells | A hazard | F:forgottenrealms Faerzress |
| Forgotten Realms | Spine of the World | wall of mountains | Snow peaks that merge with the winter sky | A barrier | F:forgottenrealms Spine_of_the_World |
| Forgotten Realms | High Moor | moor made by a war of magic | A kingdom destroyed long ago | Ruins | F:forgottenrealms High_Moor |
| Forgotten Realms | Standing Stone | treaty obelisk | Marks a compact of two peoples and the start of a calendar | Lore | F:forgottenrealms Standing_Stone |
| Forgotten Realms | Anauroch | desert made by magic | Where an empire stood | Lore | F:forgottenrealms Anauroch |
| Forgotten Realms | Grandfather Tree | colossal sacred oak | Rings of earth with the bones of ancestors around it | A sacred site | F:forgottenrealms Grandfather_Tree |
| Forgotten Realms | Moonwells | sacred pools | Clear warm pools that tie a goddess to the land | Power for druids | F:forgottenrealms Moonwell |
| Forgotten Realms | Mere of Dead Men | battlefield salt marsh | Named for the thousands slain there | A hazard | F:forgottenrealms Mere_of_Dead_Men |
| Forgotten Realms | Star Mounts | unreachable peaks | A hidden valley behind winds no one can fly | A mystery | F:forgottenrealms Star_Mounts |
| Baldur's Gate 3 | Underdark | mushroom cavern with a glowing tree | Giant mushrooms and abandoned places | Rare goods, a forge | BG3 Underdark |
| Pillars of Eternity | Adra pillars | giant crystal pillars | Crystal that grows from the ground, believed to be one net | The core of the lore | F:pillarsofeternity Adra |
| Pillars of Eternity | Engwithan ruins | ruins of a lost empire | Stone held up by living crystal | Dungeons | F:pillarsofeternity Engwithan |
| Pillars of Eternity | Endless Paths | dungeon around a buried colossus | 15 levels around a crystal statue of a tyrant's son | A dungeon of choice | F:pillarsofeternity Endless_Paths_of_Od_Nua |
| Pillars of Eternity | Burial Isle | burial island over an old court | An old place of judgement used for graves | The way to the end | F:pillarsofeternity Burial_Isle |
| Pillars of Eternity | Sun in Shadow | dead buried capital | Its people died where they stood | The last area | F:pillarsofeternity Sun_in_Shadow |
| Pillars of Eternity | Teir Evron | ancient tower twined by two elms | The oldest whole tower of the builders | Speech with gods | F:pillarsofeternity Teir_Evron |
| Pillars of Eternity 2 | Ukaizo | lost island city | Hidden behind storms | The last area | F:pillarsofeternity Ukaizo |
| Pillars of Eternity 2 | Ashen Maw | volcanic island | A glowing fissure, lava into the sea | Main quest | F:pillarsofeternity Ashen_Maw |
| Kenshi | Venge | valley scorched from the sky | Beams burn whoever walks there by day | A hazard | F:kenshi Venge |
| Kenshi | The Eye | fallen ring in a dust storm | The wreck of a ring-shaped thing from the sky | Lore | F:kenshi The_Eye |
| Kenshi | Obedience | quarry with giant torsos | Huge heads and bodies around a pale lake | Ancient sites | F:kenshi Obedience |
| Kenshi | Fog Islands | valleys of perpetual fog | Fog, scrap metal and cannibals | A hazard | F:kenshi Fog_Islands |
| Kenshi | Deadlands | acid-rain zone | Constant acid rain | A hazard | F:kenshi Deadlands |
| Kenshi | Bonefields | plain of bones | A dry plain marked by many bones | A hazard | F:kenshi Bonefields |
| Kenshi | Leviathan Coast | coast of living giants | Huge slow beasts among old ruins | Pearls | F:kenshi Leviathan_Coast |
| Kenshi | Floodlands | drowned ruin | Endless rain over old works | Ancient sites | F:kenshi Floodlands |
| Kenshi | Lost Library | ruin of the earlier age | Sought by hunters of old knowledge | Maps to further sites | F:kenshi Lost_Library |
| Gothic | The Barrier | magic dome over a valley | A prison that trapped its makers | The premise | W:Gothic_(video_game) |
| Gothic | Sleeper temple | buried temple | Deep under a city of another people | The last dungeon | W:Gothic_(video_game) |
| Gothic | Stone circles | standing stone rings | Rings that hold stones of focus | Quest items | **[unverified]** |
| Outward | Conflux Mountain | central corkscrew mountain | One winding path to the top, in the middle of the region | The way to magic | F:outward Conflux_Mountain |
| Outward | Ley line | source of magic in a mountain | In chambers in the mountain's heart | Health for magic, for good | F:outward Ley_Line |
| Outward | Vigil Pylons | towering pylons | One tall tower in each of four regions | Navigation | F:outward Vigil_Pylon |
| Dragon's Dogma | Bluemoon Tower | remote ruined tower | Seen from most of a coast | A dungeon | F:dragonsdogma Bluemoon_Tower |
| Dragon's Dogma | Witchwood | fog forest | Mist hides a house on a giant old tree | Quests | F:dragonsdogma Witchwood |
| Dragon's Dogma | The Everfall | bottomless pit | A round pit with a spiral path | A late dungeon | F:dragonsdogma The_Everfall |
| Dragon's Dogma | Healing Springs | glowing pools | Bright water from an upright stone, with a hum | Healing | F:dragonsdogma Healing_Spring |
| Dragon's Dogma | Hillfigure Knoll | hill figure | A large figure cut into a hillside; hermits live there | Persons to meet | F:dragonsdogma Hillfigure_Knoll |
| Divinity: Original Sin 2 | Nameless Isle | island of seven ruined temples | A school of an elder race, gone wild | An act | F:divinity Nameless_Isle |
| Divinity: Original Sin 2 | Bloodmoon Island | cut-off island with a spirit tree | A broken bridge and a deadly fog on the sea | Vaults | FX-DOS2 Bloodmoon+Island |
| Dark Souls | Ash Lake | lake among colossal trees | Reached by climbing down inside a hollow tree | A covenant | F:darksouls Ash_Lake |
| World of Warcraft | Un'Goro Crater | jungle crater | A lush crater between three deserts | A zone | F:wowpedia Un'Goro_Crater |
| World of Warcraft | World Trees | colossal trees | Old and vast, home to a people | Cities | F:wowpedia World_Tree |
| World of Warcraft | Uldaman | buried vault of world-shapers | Half dug out in the mountains | A dungeon | F:wowpedia Uldaman |
| World of Warcraft | The Maelstrom | permanent ocean vortex | Left where a well of magic collapsed | Lore | F:wowpedia Maelstrom |
| Xenoblade | Bionis | a titan's body as the land | The world is the body of a giant | Setting | F:xenoblade Bionis |
| Monster Hunter World | Rotten Vale | graveyard of great beasts | A valley of bones under a highland of coral | A hunting ground | F:monsterhunter Rotten_Vale |
| Subnautica | Lost River | deep cave of fossils | A cold cave with great fossil remains | Resources | F:subnautica Lost_River |
| Subnautica | Ancient Skeleton | colossal skeleton | A million years old, ringed by devices of those who studied it | Lore | F:subnautica Ancient_Skeleton |
| Subnautica | Giant Cove Tree | giant glowing tree | A twined trunk with glowing branches | Scenery | F:subnautica Giant_Cove_Tree |
| Shadow of the Colossus | Shrine and bridge | central temple with an immense bridge | The bridge spans half the land | The hub | W:Shadow_of_the_Colossus |
| Horizon Zero Dawn | Ruins of the Old Ones | ruins of a lost high people | Underground | New abilities | W:Horizon_Zero_Dawn |

### 3.5 The real world: natural types

What the type needs is the part a placement rule can use. "(mem)" marks an example added from memory in a row whose type was read **[unverified for that example]**. `GL` is W:Glossary_of_landforms, `YELL` the page of the US National Park Service on the hydrothermal features of Yellowstone.

**Rock and mountain**

| Type | What it is and what it needs | Examples | Source |
|---|---|---|---|
| Tower karst | Steep lone limestone towers on a plain; carbonate rock dissolved over a long time in a wet, warm climate | Guilin, Libo | U:1248, GL |
| Stone forest | Fields of sharp limestone blades up to 100 m; a cut-up limestone massif, often with a river gorge | Shilin, Tsingy de Bemaraha | U:1248, U:494 |
| Cone karst | Hundreds of even limestone cones; raised sea limestone dissolved by rain; the grass browns in the dry season | Chocolate Hills (1,260 and more) | W:Chocolate_Hills |
| Collapse pit (tiankeng) | A huge pit in thick limestone over a cave river | Wulong | U:1248 |
| Table mountain (tepui) | A flat top with sheer cliffs; carries the highest waterfalls; tropical highland | Canaima | U:701 |
| Mesa and butte | Flat-topped remnants of layered rock in dry land | Monument Valley (mem) | GL |
| Basalt columns | Cooling lava cracks into mostly six-sided columns up to 30 m; any thick basalt flow | Giant's Causeway, Devils Postpile | U:369, W:Columnar_jointing |
| Natural arch | Sandstone fins over a rising salt bed; rain and frost open them; dry plateau | Arches (2,000 and more) | [NPS-ARCH] |
| Natural bridge | A span left by a river or a cave collapse | Wulong, Wulingyuan | U:1248, U:640 |
| Hoodoos | Spires in soft layered rock; frost wedging on many nights of the year | Bryce Canyon | [NPS-BRCA] |
| Fairy chimneys | Cones of soft volcanic tuff, easily cut into dwellings | Cappadocia | U:357 |
| Painted hills | Banded hills of clay from ash: red from warm wet times, yellow from cool dry ones | Painted Hills | W:Painted_Hills |
| Rainbow mountains | Tilted beds of many-coloured sandstone | Zhangye Danxia | W:Zhangye_National_Geopark |
| Red cliffs (danxia) | Red land sediment raised and cut into cliffs and pillars; warm, wet | China Danxia | U:1335 |
| Slot canyon | A channel far deeper than wide in sandstone or limestone; dry land with flash floods | Southern Utah | W:Slot_canyon |
| Inselberg | A lone steep rock on a plain: hard rock left as the plain wore down | Uluru, Kata Tjuta | U:447, GL |
| Sandstone pillar forest | Thousands of slender quartz sandstone pillars over 200 m; wet climate | Wulingyuan (3,000 and more) | U:640 |
| Granite dome and tor | A bald rounded hill of granite; a tor is a free outcrop on a top | Dartmoor (mem) | GL |
| Flared slope | A concave overhanging face at the foot of a granite hill, weathered under the ground and then laid bare | Wave Rock (15 m high) | W:Wave_Rock |
| Balancing rock | An ice-carried block, a perched block or an undercut pedestal | Karlu Karlu, Logan Rock | W:Balancing_rock |
| Yardang | A ridge streamlined by wind in a desert with steady wind | Lut (mem) | GL |
| Concretions | Mineral cement grown round a core in shale or sandstone into balls up to 3 m; taken for eggs | Moeraki Boulders | W:Concretion |
| Limestone pavement | A bare flat limestone surface cut by fissures; karst that ice has scraped | The Burren (mem) | GL |
| Giant's kettles | Round holes drilled into bedrock by meltwater and stones, up to 20 m wide; named for giants and trolls | Helvete | W:Giant's_kettle |
| Gravity hill | A blocked horizon makes a slope down look like a slope up | Magnetic Hill | W:Gravity_hill |

**Water and coast**

| Type | What it is and what it needs | Examples | Source |
|---|---|---|---|
| Sea stacks | Waves open joints of a headland into caves, then arches; the roof falls and a pillar stays | Twelve Apostles, Ball's Pyramid | W:Stack_(geology) |
| Sea cave | Cut by waves; in columnar basalt a pillared hall with echoes | Fingal's Cave | W:Fingal's_Cave |
| Blowhole | A hole in the roof of a sea cave that waves force spray through | Kiama (mem) | GL |
| Tidal island | An island reached on foot at low tide | Mont-Saint-Michel (mem) | GL |
| Tessellated pavement | Flat shore rock cut by joints into tiles | Eaglehawk Neck | W:Tessellated_pavement |
| Tidal bore | The tide runs up a river as a wave; needs a large tidal range and a funnel bay into a shallow river | Qiantang, Severn | W:Tidal_bore |
| Whirlpool | Tidal currents in a narrow strait over an uneven bed | Saltstraumen, Corryvreckan | W:Whirlpool |
| Blue hole | A sea sinkhole in limestone or reef, cut when the sea stood lower | Great Blue Hole, Dean's | W:Blue_hole |
| Cenote | A collapsed limestone roof over groundwater; a source of water and a place of offerings | Yucatán (about 10,000) | W:Cenote |
| Fjord | A valley cut by ice and drowned by the sea, with walls of over 1,000 m and many falls | Geirangerfjord | U:1195 |
| Giant waterfall | A river over the edge of a plateau | Angel Falls | U:701 |
| Moonbow | A rainbow by a low full moon in the spray of a fall under a dark sky | Cumberland Falls | W:Moonbow |
| Underground river | A cave river that runs into the sea, tidal in its lower half | Puerto Princesa (8.2 km) | U:652 |
| Boiling river | A river heated nearly to boiling by water from a fault, far from any volcano | Shanay-Timpishka | W:Shanay-Timpishka |
| Coral atoll | A reef grows up as its volcanic island sinks: a ring and a lagoon | Maldives (mem) | [NOAA-ATOLL] |
| Milky sea | Glowing bacteria light the sea steadily over a wide area | Banda Sea | W:Milky_seas_effect |
| Glowing bay | Glowing plankton gathered in a warm shallow lagoon with a narrow mouth among mangroves | Mosquito Bay | **[unverified]** |
| Red tide | A bloom of algae that poisons fish and fouls the air | Gulf of Mexico (mem) | [NOAA-RED] |
| Floating islands | Mats of reed, peat and mud held up by roots and gas; huts and deer on them | Titicaca, Loktak | W:Floating_island, W:Phumdi |
| Bird cliffs | Sea cliffs and stacks with nearly a million seabirds | St Kilda | U:387 |

**Salt, lakes and springs**

| Type | What it is and what it needs | Examples | Source |
|---|---|---|---|
| Salt flat | A dried lake in a closed basin: a salt crust over brine; a film of rain makes it a mirror | Salar de Uyuni | W:Salar_de_Uyuni |
| Salt dome | Buried salt that rises through the rock above; sulphur springs mark it | Gulf Coast | W:Salt_dome |
| Salt glacier | Salt that breaks the surface and flows downhill like ice; lasts only in dry land | Zagros | W:Salt_glacier |
| Soda lake | A closed lake where evaporation gathers soda; caustic, hot, red with microbes; it turns carcasses to stone; flamingos breed on it | Lake Natron | W:Lake_Natron |
| Pink lake | A salt-loving alga colours it; needs much salt, heat and light | Lake Hillier, Lake Retba | W:Pink_lake |
| Tufa towers | Columns that grow where lime-rich springs enter a soda lake | Mono Lake | W:Tufa |
| Travertine terraces | Hot springs that rose through limestone lay the lime down again as white steps and pools | Pamukkale, Huanglong | U:485, U:638, YELL |
| Geyser field | A hot spring with a narrow throat that traps pressure; needs heat, water and tight pipes | Yellowstone (300 and more) | U:28, YELL |
| Coloured hot spring | Microbes that each live at one heat band the pool in colours | Grand Prismatic (mem) | YELL |
| Mud pots | Acid hot springs with little water turn the rock to bubbling clay | Yellowstone | YELL |
| Mud volcano | Mud, water and gas under pressure rise along faults, from 1 m to 700 m high | Azerbaijan (about 400) | W:Mud_volcano |
| Fumarole field | Steam vents where the water boils off before it reaches the surface | Yellowstone | YELL |

**Fire and volcano**

| Type | What it is and what it needs | Examples | Source |
|---|---|---|---|
| Lava lake | Molten lava held in a crater | Erta Ale, Nyiragongo | W:Lava_lake |
| Lava tube | A flow crusts over and the channel drains to a cave up to 15 m wide with skylights | Kazumura | W:Lava_tube |
| Caldera | A basin fallen in over an emptied chamber | Yellowstone | U:28, GL |
| Crater lake | A lake in a caldera fed only by rain and snow; a legend of a battle of gods | Crater Lake | W:Crater_Lake |
| Volcanic plug | The hard throat of a volcano left standing, often with walls of rock that run out from it | Shiprock, Devils Tower | W:Shiprock, [NPS-DETO] |
| Maar and tuya | A low explosion crater; a flat-topped volcano that erupted under ice | Eifel (mem) | GL |
| Obsidian flow | Lava rich in silica chilled to glass; prized for blades | Big Obsidian Flow | W:Obsidian |
| Eternal flame | Gas that seeps from the rock burns for thousands of years; often holy | Yanartaş | W:Yanartaş, W:Eternal_flame |
| Burning seam | A seam of coal or a bog that smoulders under the ground for centuries | Burning Mountain (mem) | W:Eternal_flame |
| Tar pit | Oil reaches the surface and leaves sticky asphalt that traps beasts and then those that hunt them | La Brea | W:La_Brea_Tar_Pits |

**Desert and dry land**

| Type | What it is and what it needs | Examples | Source |
|---|---|---|---|
| Singing dunes | Round grains of one size at the right dryness; a sliding face booms | Kelso Dunes, Mingsha Shan | W:Singing_sand |
| Star dunes | Pyramid dunes with three or more arms, up to 500 m; winds from several sides | Badain Jaran | W:Dune |
| Fog desert | A dune sea at a coast, fed by fog and not by rain | Namib Sand Sea | U:1430 |
| White dunes | Gypsum washed into a closed basin, grown as crystals at a dry lake and broken to sand by wind | White Sands | W:White_Sands_National_Park |
| Desert roses | Rosettes of gypsum with sand in them, from drying salt basins | Chott el Djerid | W:Desert_rose_(crystal) |
| Sailing stones | Stones leave long tracks on a dry lake bed: thin winter ice pushed by wind moves them over wet clay | Racetrack Playa | W:Sailing_stones |
| Fairy circles | Bare rounds of 2 to 12 m ringed by grass in dry grassland | Namib, Pilbara | W:Fairy_circle_(arid_grass_formation) |
| Superbloom | Sleeping desert seeds flower together after the right rain, about once in ten years | Atacama, Namaqualand | W:Superbloom |
| Meteorite crater | A bowl from an impact; lasts where young and dry | Meteor Crater (1.2 km wide) | W:Meteor_Crater |
| Tektite field | Melt thrown out by an impact and cooled to glass beads and drops | Australasian field | W:Tektite |

**Caves**

| Type | What it is and what it needs | Examples | Source |
|---|---|---|---|
| Giant crystal cave | Groundwater heated from below grew gypsum crystals of 11 m in a hot wet chamber | Naica | W:Cave_of_the_Crystals |
| Glow-worm cave | Larvae of a gnat glow blue-green in wet still air | Waitomo | W:Waitomo_Glowworm_Caves |
| Ice cave | A rock cave that traps cold winter air and holds ice all year | Eisriesenwelt | W:Ice_cave |
| Giant cave passage | Old karst with the largest known passage | Son Doong | U:951 |
| Cave with weather | A cave large enough for cloud inside; fog that leaves a sinkhole is read as a sign of rain | Er Wang Dong | W:Er_Wang_Dong |

**Living things**

| Type | What it is and what it needs | Examples | Source |
|---|---|---|---|
| Giant trees | The largest trees, up to 3,400 years old; a wet west slope at middle heights; need fire now and then | General Sherman | [NPS-SEKI] |
| Ancient trees | Gnarled pines high up on poor soil where little else grows; nearly 5,000 years | Methuselah | W:Pinus_longaeva |
| Lone giants | Great trees left standing when the forest around them was cleared | Avenue of the Baobabs | W:Avenue_of_the_Baobabs |
| Clonal forest | One tree with tens of thousands of stems, many thousands of years old | Pando | W:Pando_(tree) |
| Crooked forest | Some 400 pines bent at the foot, probably by people | Krzywy Las | W:Crooked_Forest |
| Dragon's blood trees | Umbrella crowns on misty limestone plateaus; red resin for dye, medicine and rite | Socotra | W:Dracaena_cinnabari, U:1263 |
| Mangrove forest | Stilt-rooted trees between the tides in warm seas | Sundarbans (mem) | W:Mangrove |
| Butterfly groves | Hundreds of millions of butterflies winter in one mountain fir forest | Monarch reserve | U:1290 |
| Firefly synchrony | The males flash together and go dark together, two or three weeks a year | Elkmont | [NPS-GRSM] |
| Great migration | Some two million grazers on a yearly round of 1,000 km over short-grass plains | Serengeti | U:156 |
| Petrified forest | Logs buried fast in river mud; silica from ash turns wood to stone | Petrified Forest | [NPS-PEFO] |
| Trackways | Footprints in shore mud that dried and was covered | Paluxy River, Lark Quarry | W:Fossil_track |
| Amber coast | Fossil resin washed ashore or dug from a blue earth, with insects in it | Baltic coast | W:Amber |

**Ice and cold**

| Type | What it is and what it needs | Examples | Source |
|---|---|---|---|
| Calving glacier | An ice stream fills a fjord with icebergs | Ilulissat | U:1149 |
| Blue ice | Dense old glacier ice, bare where it wears away faster than snow falls | Antarctic blue-ice areas | W:Blue_ice_(glacial) |
| Pingo | A hill with a core of ice, 3 to 70 m high, on frozen ground; it falls in to a round lake | Tuktoyaktuk | W:Pingo |
| Patterned ground | Rings, polygons and stripes of stones sorted by frost in wet fine soil | Arctic, alpine | W:Patterned_ground |
| Thaw pit | A slump 1 km long and up to 100 m deep in thawing frozen ground | Batagaika | W:Batagaika_crater |
| Frost flowers | Ribbons of ice pushed out of plant stems on the first frosts | Autumn woods | W:Frost_flower |
| Brinicle | A tube of ice that grows down from new sea ice to the bed | Antarctic shelf | W:Brinicle |

**Sky, light and sound**

| Type | What it is and what it needs | Examples | Source |
|---|---|---|---|
| Aurora | Light in a ring around the pole on dark nights | Northern lights | [NOAA-AUR] |
| Midnight sun | The sun does not set in summer near the pole | Arctic | W:Midnight_sun |
| Everlasting lightning | Storms on 140 to 160 nights a year where lake winds meet mountains on three sides | Catatumbo | W:Catatumbo_lightning |
| Lenticular cloud | A lens of cloud that stands downwind of a lone peak | Any lone peak | W:Lenticular_cloud |
| Roll cloud | One long tube of cloud where two sea breezes meet, in one season | Morning Glory | W:Morning_Glory_cloud |
| Brocken spectre | The watcher's own giant shadow on mist below a ridge, ringed by light | The Brocken | W:Brocken_spectre |
| Fata Morgana | A stacked mirage above the horizon; the source of phantom islands | Polar seas, deserts | W:Fata_Morgana_(mirage) |
| St Elmo's fire | A blue glow on masts and spires in a storm; an omen of sailors | Ships | W:St._Elmo's_fire |
| Ball lightning, earthquake lights | Reported glowing spheres and glows; not explained | None | W:Ball_lightning, W:Earthquake_light |
| Skyquakes | Booms without a cause near coasts and lakes | Barisal guns | W:Skyquake |
| The hum | A low drone that a few people hear | Taos | W:The_Hum |

### 3.6 The real world: ancient types

| Type | What it is, where it stands | Examples | Source |
|---|---|---|---|
| Stone circle and henge | A ring of standing stones, often in a bank and ditch, with avenues and barrows around; set to the solstice | Stonehenge, Avebury | U:373 |
| Trilithon | Two uprights with a lintel | Stonehenge | W:Megalith |
| Menhir | One upright stone | Brittany | W:Megalith |
| Stone rows | Stones in rows by the thousand | Carnac, Callanish | W:Megalith |
| Dolmen | A capstone on uprights, once under a mound | All over Europe | W:Megalith |
| Passage tomb | A chamber at the end of a long passage under a mound, on a ridge in a river bend; carved stones | Newgrange | U:659 |
| Gallery grave | Chambers in a line under a long mound | West Kennet | W:Megalith |
| Barrow, tumulus, kurgan | A mound of earth and stone over graves; steppe kurgans hold weapons and horses | Maeshowe, Thracian tombs | W:Tumulus |
| Giant mound | A mound of nearly 40 m whose purpose is not known | Silbury Hill | U:373 |
| Cairn | A pile of stones as a grave, a waymark or a summit mark; passers-by add a stone | Hill cairns | W:Cairn |
| Hill figure | Turf cut to white chalk on a steep slope, to be seen from afar; it must be scoured or it is lost | Uffington White Horse | W:Hill_figure |
| Geoglyphs | Surface gravel cleared to show pale ground on a dry plain: animals and lines of kilometres | Nazca | U:700 |
| Petroglyphs | Pictures pecked into rock, some very old | Murujuga | W:Petroglyph |
| Painted cave | Paintings of animals deep in limestone caves of a valley | Lascaux | U:85 |
| Rock-cut tombs in a gorge | Fronts cut into red sandstone, with dams and cisterns for the rare rain | Petra | U:326 |
| Rock-cut temples in a cliff | 34 halls along 2 km of basalt cliff, one a whole temple cut from one rock | Ellora | U:243 |
| Rock-hewn cells | Cut into cones of tuff | Göreme | U:357 |
| Cliff-face tombs | Tombs like house fronts in cliffs above towns | Lycia | **[unverified]** |
| Cliff dwellings | Villages of stone and mud in alcoves under the rim of a mesa | Mesa Verde (about 600) | U:27 |
| Statue rows | Some 900 statues of tuff, 2 to 20 m, on platforms, and the quarry still full of them | Rapa Nui | U:715 |
| Colossi | A pair of seated statues of 18 m; one "sang" at dawn after an earthquake cracked it | Colossi of Memnon | W:Colossi_of_Memnon |
| Colossal heads | Heads of basalt up to 3.4 m, the stone moved 150 km | Olmec heads | W:Olmec_colossal_heads |
| Megalithic temples | Lobed temples with curved fronts | Ġgantija | U:132 |
| Oldest sanctuary | Rings of T-shaped pillars carved with wild beasts on a hilltop, raised by hunters | Göbekli Tepe | U:1572 |
| Cyclopean walls | Huge unworked boulders fitted without mortar; later people named giants as the builders | Mycenae, Tiryns | W:Cyclopean_masonry |
| Broch | A double-walled dry-stone tower with a stair in the wall | Mousa | W:Broch |
| Nuraghe | A cone tower of stone; some 7,000 on one island | Su Nuraxi | U:833 |
| Ziggurat | A stepped platform of mud brick with a shrine on top, in a floodplain | Ur, Chogha Zanbil | W:Ziggurat |
| Platform mounds | About 120 earth mounds, the largest 30 m high | Cahokia | U:198 |
| Geometric earthworks | Exact squares, circles and octagons set to the sun and the moon, on river terraces | Hopewell | U:1689 |
| Effigy mound | A serpent of 411 m on a plateau | Serpent Mound | W:Serpent_Mound |
| Deer stones | Slabs up to 4 m with stags, among grave mounds and horse burials | Mongolia | U:1621 |
| Stone ship | Stones set in the outline of a boat round a grave | Ale's Stones | W:Stone_ship |
| Ship burial | A whole ship under a mound with grave goods | Sutton Hoo, Oseberg | W:Ship_burial |
| Rune stones | Memorial stones at roads, bridges, fords and meeting places | Sweden (about 3,000) | W:Runestone |
| Obelisk | One tapered shaft; one lies unfinished in its quarry | Aswan | W:Obelisk |
| Stelae field | Carved shafts up to 23 m, one of 33 m fallen, over royal tombs | Aksum | U:15 |
| Hypogeum | Three levels of chambers cut in soft limestone, with the remains of thousands | Ħal Saflieni | U:130 |
| Underground city | Five or more levels in tuff, with rolling stone doors, air shafts and a tunnel to the next city | Derinkuyu | W:Derinkuyu_underground_city |
| Sunken ruins | Settlements drowned by a rising sea or an earthquake | Atlit Yam | W:Underwater_archaeology |
| Crannog | A made island of piles, brush and stone in a lake | Scotland, Ireland | W:Crannog |
| Vitrified fort | Stone ramparts fused by fire | Scotland (70 and more) | W:Vitrified_fort |
| Bog bodies | The dead kept whole by acid, cold, airless peat; read as offerings or executions | Tollund Man | W:Bog_body |
| Bog trackway | A plank walk of 1.8 km across a marsh, with an axe of jade left beside it | Sweet Track | W:Sweet_Track |
| Ancient mines | Hundreds of flint shafts that left a field of craters; later named after a god | Grime's Graves | W:Grime's_Graves |
| Fossil bones as monsters | Old finds of great bones fed the tales of giants and griffins | Protoceratops as griffin | W:Adrienne_Mayor |
| Field of urns | Urns with burnt remains of infants and lambs under carved stones | Carthage | W:Tophet |
| Ancient roads | Layered, straight paved roads with milestones, whose lines last thousands of years | Roman roads | W:Roman_roads |
| Living root bridges | Roots of fig trees trained across rivers over some 15 years; they last centuries | Meghalaya | W:Living_root_bridge |
| Qanat | A nearly level tunnel from the head of a valley, with a line of shafts, that brings water for kilometres to an oasis | Persia | U:1506 |
| Sacred grove | Trees that no one may cut, the home of a spirit | Dodona, Osun-Osogbo | W:Sacred_grove |
| Holy well | A healing spring with a keeper spirit; strips of cloth tied to trees beside it | Cornwall | W:Holy_well |
| Stone labyrinths | Spirals of boulders of 10 to 25 m on a small island; perhaps a door to the land of the dead | Bolshoy Zayatsky | W:Bolshoy_Zayatsky_Island |
| Turf maze | A labyrinth path cut in short turf | Julian's Bower | W:Turf_maze |
| Effigy tree, petrified tree as a shrine | No source was found | None | **[unverified]** |

Four corrections the pages made to common belief: the Cerne Abbas giant is of the 10th century and not prehistoric [W:Hill_figure]; the crooked forest was planted about 1930 [W:Crooked_Forest]; the burning gas crater of Darvaza is man-made and dates from 1971 [W:Darvaza_gas_crater]; and the tale that the griffin comes from dinosaur bones is one author's thesis [W:Adrienne_Mayor].

### 3.7 Tabletop tables

| Table | Who and how free | Structure | Examples, paraphrased | Source |
|---|---|---|---|---|
| Dungeon Master's Guide (2014), "Monuments" and "Weird Locales" | Wizards of the Coast; paid, not in the SRD | Confirmed only that the two tables stand on pages 108 and 109. Their entries were not read | From memory **[unverified]**: a sealed or a looted burial mound, faces cut in a mountainside, a ring of standing stones; a field of petrified soldiers, a ship wrecked far from water, a graveyard of dragons | [SLY] |
| The Perilous Wilds | Jason Lutes; paid; read from a code port by a third party | A d12 picks unnatural feature (1), natural feature (2 to 4), evidence (5 to 6), creature (7 to 8) or structure (9 to 12), each with a table of its own | Arcane residue or blight, a hallowed or cursed place, a hot spring, a landmark of water, plant or earth, a megalith, an idol, a barrow, a ruin that hides more | [PW] |
| Ironsworn, location oracle | Shawn Tomkin; digital edition free; read from a fan transcription | A d100 of 51 entries: common terrain in wide ranges, special sites on single numbers; a second table gives an adjective | Ruin, mystical site, battlefield, cairn or grave, spring, waterfall, anomaly | [IRON] |
| Starforged, location themes | Shawn Tomkin | Eight themes (among them haunted, ruined, sacred), each with tables of features, perils and chances | Voices with no speaker, air that poisons | [SF] |
| Pathfinder 2, hexploration | Paizo; free on Archives of Nethys | A d20 per hex: landmark (1 to 3), secret (4 to 6), resource (7 to 9), nothing special (10 to 20). An obvious feature is found on entering, a hidden one by search | A rock formation among hills, a hidden henge, a lost people under dunes | [PF2-HEX] |
| Hex-based campaign design, part 2 | Welsh Piper (Erin D. Smale); free to read | Per hex of 25 miles a chance of one major feature by terrain (plains 60 %, water 10 %) and several minor rolls. Major: settlement, fortress, order, ruin, monster, natural phenomenon | A ruin by the cause of its end (disease, attack, migration); odd weather, heat from the ground, strange growth, a grove; a battlefield, sacred ground | [WP2] |
| d100 wilderness landmarks, d100 overland discoveries | d4 Caltrops; free blog | Two tables of 100; a landmark is a fixed feature of a hex used to find one's way. The entries were not read | Not read | [D4C] |
| Fifty landmarks | Kobold Press; free to read | A d50, one landmark per hex | A ruined shrine, a statue of a local monster, a burning tomb, a giant metal gauntlet | [KP50] |
| Environmental encounters | Kobold Press; free to read | A d100 of oddities without a fight | A tree shaped like a dragon's skull, a dry fountain with every face scraped off, a pit full of left boots | [KPENV] |
| Fantasy landmark generator | Inkwell Ideas; free to read | Four columns of 12: subject, material, condition, special | A crumbling granite king whose seat opens on a rare day; a gilded figure that blesses harvests | [INK] |
| Populate your hexes | Zarban; free blog | Eleven terrains, each a d20 that points to shared tables (sanctuaries, monuments, markers, ruins, waters, secret places, caves) | A monument in a marsh from a drier age; a turquoise crater lake that is acid; a poisoned water hole with bones | [ZARBAN] |
| Hex-crawl generator | Back to the Dungeon; free blog | Seven steps, one a d100 of ruins and ancient landmarks | A humming monolith, a half-sunk bell tower, a road that loops back, a silence | [BTD] |
| 100 overland descriptors | Gnome Stew; free | A d100 of pairs; roll five, two for the region and three for parts of it | Winds that whistle without end | [GS100] |
| Cairn 2, forest seeds | Yochai Gal; free, CC BY-SA 4.0 | Dropped dice place points of interest: monster, ruins, shelter, hazard | A broken sundial, a sleeping giant guarded by scarecrows, a trail marked by bent trees | [CAIRN] |
| Worlds Without Number, free edition | Sine Nomine; free PDF, read second-hand | Tags for ruins, courts, communities and points of interest in the wilderness | A cave complex, a commanding height, a remnant of a vast structure | [WWN] **[partially verified]** |
| Pointcrawl | Hill Cantons; free blog | Not a table: a map of points (towns, minor landmarks, adventure sites) and typed paths | None | [HC] |
| Ironsworn: Delve; Wilderness Hexplore; Wilderlands | Paid or not readable | Known from search excerpts only | Not read | **[unverified]** |

---

## 4. The catalogue

150 wonders in ten groups: 99 natural, 36 ancient and 15 magical. Everything in this section is my own work.

**How to read an entry**

- The **name** is the name of the type. The generator would name the instance, as it names a settlement.
- The **kind** is natural, ancient or magical. Natural: the real world has it. Ancient: made or left long ago, by people or by beasts, and nobody now living remembers the making. Magical: the real world does not have it.
- The **rarity** is a suggestion in four steps. *Common*: a kingdom may hold several. *Uncommon*: about one kingdom in two or three. *Rare*: about one kingdom in ten. *Legendary*: one in a hundred kingdoms or fewer. A type whose terrain is itself rare is rarer than its step says, and that has to be measured.
- The **scale** is *a point* (a spot inside a hamlet), *a hamlet* (it fills or marks a whole hamlet, about 8 km) or *several hamlets*.
- **Sight** is what one sees. **Lore** is what people tell: invented, and mostly without a race, with a variant for a kind of people where one fits. The variants are my reading of `races-basis.md` and `Biome.cs`.
- **Placement** uses the terms of the hooks table at the head: the bedrock and the elevation of the county; the biome of the hamlet; the water site (`river`, `mouth`, `lake`, `harbour`, coast); the height map where the wonder needs a real drop; the Supernatural power for the magical ones. "Warm", "cold", "wet" and "dry" stand for the temperature and the aridity that the biome rule already computes. Where a rule would be new to the generator, the entry says so.
- **After** names the examples the entry was built from, with their table in §3.

### 4.1 Mountain and rock

**1. Stone forest** · natural · rare · a hamlet
- *Sight.* Grey blades of limestone stand as close as trees, many times the height of a person, with knife edges and deep clefts between them. A river has cut a gorge through the middle. Nothing with hooves can cross it.
- *Lore.* It is told that a forest stood here and refused the axe, and was allowed to stay as stone. Herders say a goat that strays in comes out as a ghost or not at all. Dwarves call it rock that the rain is still eating and will not build near it.
- *Placement.* Bedrock carbonate platform. Elevation hills or lowland. Biome wet and warm to temperate: the rain forests, tropical dry forest, temperate broadleaf forest. Better with a `river`.
- *After.* Stone forest (§3.5); Tsingy de Bemaraha (§3.1).

**2. Tower hills** · natural · rare · several hamlets
- *Sight.* Hundreds of steep green towers of limestone rise from flat fields and a slow river, each alone, some with a cave straight through. In the morning mist only the tops show.
- *Lore.* The towers are said to be the teeth of something that lies under the plain, and the river its tongue. Boatmen name every tower and greet it. Painters come from three kingdoms away and say they never get it right.
- *Placement.* Bedrock carbonate platform. Elevation lowland or flat land. Biome tropical rain forest, tropical dry forest or the warm end of temperate broadleaf forest. Needs a `river`, better a navigable one.
- *After.* Tower karst (§3.5); Ha Long Bay (§3.1).

**3. Table mountain** · natural · rare · several hamlets
- *Sight.* A flat-topped block of rock stands a thousand metres over the forest with sheer walls on every side. Cloud sits on the top most days, and water falls off the rim in long threads. Plants grow up there that grow nowhere else.
- *Lore.* People below say the top is a piece of an older world that was not worn down with the rest. Those who climbed it tell of black frogs that cannot jump and flowers that eat flies. The Boughwalkers hold that the dead climb it, which is why it is always in cloud.
- *Placement.* Bedrock clastic basin or crystalline shield. Elevation hills or mountains. Biome tropical rain forest, tropical dry forest or savanna. New: the height map would need a plateau stamped onto it, or the wonder is only told and not shaped.
- *After.* Tepui (§3.5); Mount Roraima (§3.1); Hoerikwaggo (§3.1).

**4. Pillar forest** · natural · rare · a hamlet
- *Sight.* Thousands of slender pillars of pale sandstone stand out of a wooded ravine, each with a tuft of pines on its top. Mist moves between them. Natural bridges of rock join a few.
- *Lore.* The pillars are counted as an army that was on its way to a war and is still on its way. Each village below claims one pillar as its ancestor. Whoever sleeps on a top is said to wake knowing one true thing.
- *Placement.* Bedrock clastic basin. Elevation hills. Biome wet: temperate rain forest, temperate broadleaf forest, tropical rain forest.
- *After.* Sandstone pillar forest (§3.5); Zhangjiajie (§3.1).

**5. Great arch** · natural · uncommon · a point
- *Sight.* A span of red rock stands free on a bare ridge, wide enough for a hall to fit under it. The sun rises through it on some days of the year. Smaller windows pierce the fins of rock around it.
- *Lore.* It is called a door without a house. Couples walk through it to be wed, and a traveller who walks through it the wrong way is said to return home a stranger. Old Realm surveyors cut a mark on one foot of it, and no one can read the mark.
- *Placement.* Bedrock clastic basin. Elevation hills or lowland. Biome hot desert, cold desert or thorn scrub.
- *After.* Natural arch (§3.5); Delicate Arch (§3.1).

**6. Spire field** · natural · uncommon · a hamlet
- *Sight.* A bowl in the edge of a plateau is filled with thin spires of banded rock, orange, pink and white, each with a harder cap. Snow lies between them in winter. At dusk they look like a crowd.
- *Lore.* The story is always that they were people: a wedding party, a market, a host of raiders, turned to stone for a broken oath. Parents count the spires with their children, and the count never comes out the same twice.
- *Placement.* Bedrock clastic basin. Elevation hills. Biome cold desert, cold steppe or woodland and shrubland: frost on many nights and little rain.
- *After.* Hoodoos (§3.5); fairy chimneys (§3.5).

**7. Lone rock** · natural · rare · a hamlet
- *Sight.* One vast rounded rock stands on a plain that is flat to the horizon. It changes colour through the day, from grey to red to violet. Pools lie in hollows on its top, and there are paintings under its overhangs.
- *Lore.* Every people within sight of it holds it sacred and none claims to own it. It is said to be the first thing that was made, set down to hold the plain in place. Climbing it is forbidden by everyone and done by the young of everyone.
- *Placement.* Bedrock crystalline shield, granite intrusion or clastic basin. Elevation flat land, and every neighbouring hamlet flat too. Biome hot desert, thorn scrub or savanna.
- *After.* Inselberg (§3.5); Uluru (§3.1): every neighbour desert.

**8. Balanced stone** · natural · common · a point
- *Sight.* A boulder the size of a house rests on a point no wider than a table. It looks as if a push would send it over. On some of them a child can make the stone rock.
- *Lore.* A giant set it there on a wager and never came back to collect. Oaths are sworn with a hand on the stone, and it is said to fall on the day a liar touches it. In the north they say the ice left it, and nobody knows what they mean.
- *Placement.* Bedrock granite intrusion or crystalline shield. Any elevation but ocean. Any biome, better where few trees hide it.
- *After.* Balancing rock (§3.5); tor (§3.5).

**9. Painted hills** · natural · uncommon · a hamlet
- *Sight.* Low bare hills are striped in red, gold, black and green, band over band, as if laid by a brush. After rain the colours deepen. Nothing grows on the bands.
- *Lore.* The hills are said to be the cloth of a people who wove too well and were buried under their own work. Dyers come to them for earth colours. The Ashen Years are read in one grey band by those who claim to know.
- *Placement.* Bedrock clastic basin. Elevation lowland or hills. Biome cold desert, cold steppe, hot desert or thorn scrub.
- *After.* Painted hills, rainbow mountains (§3.5); Zhangye Danxia, Vinicunca (§3.1).

**10. Slot canyon** · natural · uncommon · a point
- *Sight.* A crack in the plateau, deep as a tower and so narrow that both walls can be touched at once. The walls are smooth and curved like poured cloth, and light comes down in single shafts. It floods in minutes when it rains far away.
- *Lore.* It is a road for those who know it and a grave for those who do not. Smugglers and fugitives of every age have left marks in it. The echo is said to answer a question once.
- *Placement.* Bedrock clastic basin or carbonate platform. Elevation hills. Biome hot desert, cold desert or thorn scrub.
- *After.* Slot canyon (§3.5).

**11. Great gorge** · natural · rare · several hamlets
- *Sight.* A large river runs a mile below the rim between stepped walls of red, buff and grey rock. From the edge the river is a thread and its sound does not reach the top. Side canyons branch away for days.
- *Lore.* The river is said to have been set a task as a punishment and to be still at it. Each layer of the wall is given to an age, with the Dawn at the bottom. Nobody has walked its whole length and come back to say so.
- *Placement.* Elevation hills or mountains. A large `river` (80 and up) or a navigable one. Bedrock clastic basin or carbonate platform is best. New: the river beds of the height map are cut to a profile already, and this would deepen one stretch.
- *After.* Grand Canyon (§3.1); the user's note names canyons.

**12. Giant's steps** · natural · rare · a point
- *Sight.* Thousands of six-sided columns of black rock stand packed together and step down into the water like a stair. Their tops fit as neatly as tiles. Further up, the columns stand as a cliff like the pipes of an organ.
- *Lore.* Nobody believes that this is not built. The common tale is of a giant who laid a road to cross the water to an enemy or a bride. Dwarves say with some heat that rock does this by itself, and are not believed.
- *Placement.* Bedrock flood basalt or volcanic arc. At the coast or at a `river`. Any biome.
- *After.* Basalt columns (§3.5); Giant's Causeway (§3.1): the only land wonder that may touch the coast.

**13. Cone hills** · natural · rare · several hamlets
- *Sight.* A thousand hills of the same shape and nearly the same height cover the land like upturned bowls. They are green in the rains and brown in the dry season. Fields run in the flat ground between them.
- *Lore.* Two giants are said to have thrown earth at each other here for a week and then made peace. Another tale makes each hill the grave of one soldier of a host. Children are told not to count them.
- *Placement.* Bedrock carbonate platform. Elevation lowland. Biome tropical dry forest, savanna or tropical rain forest.
- *After.* Cone karst (§3.5); Chocolate Hills (§3.1).

**14. Stone wave** · natural · uncommon · a point
- *Sight.* The foot of a granite hill curls over like a breaking wave, three times the height of a rider and a bowshot long. Rain has streaked it in grey, rust and black.
- *Lore.* A flood is said to have come this far and been told to stop. Herders shelter flocks under the curl. Whoever shouts at it hears the sea.
- *Placement.* Bedrock granite intrusion or crystalline shield. Elevation flat land or lowland. Biome thorn scrub, savanna, temperate grassland or woodland and shrubland.
- *After.* Flared slope (§3.5).

**15. Lone peak** · natural · rare · a hamlet
- *Sight.* One mountain stands apart from its range and far above it, with a sharp horn of a summit that holds snow all year. It is seen from every part of the kingdom on a clear day. A cap of cloud often sits on it like a lid.
- *Lore.* Every kingdom in sight of it draws it on its maps before anything else. The peoples around it agree that something lives on top and disagree on what. A cloud cap means rain in two days, and that part is true.
- *Placement.* Elevation mountains. The highest hamlet of the kingdom by the height map, where it stands clear of the border ridge. Any biome. Best one per kingdom at most.
- *After.* Matterhorn, Mount Everest (§3.1); Throat of the World, Conflux Mountain (§3.4); lenticular cloud (§3.5).

**16. Stone eggs** · natural · uncommon · a point
- *Sight.* Round grey stones, some as large as a cart, lie along a shore or weather out of a clay bank. A few have split and show a honeycomb of yellow crystal inside.
- *Lore.* They are held to be the eggs of sea serpents, or of the first dragons, laid in the Dawn and never hatched. Fishers will not break one. A cracked egg is taken as proof that something got out.
- *Placement.* Bedrock clastic basin. At the coast or at a `river`. Elevation flat land or lowland. Any biome.
- *After.* Concretions (§3.5).

**17. White cliffs** · natural · uncommon · several hamlets
- *Sight.* A wall of white chalk stands a hundred metres over the sea for a day's walk, with green turf on top and black flints in lines across its face. Ships steer by it.
- *Lore.* Sailors of every people call it the first or the last sight of home. It is said to be the bones of the sea's own dead. Each winter a piece falls, and the old tell which field went with it.
- *Placement.* Bedrock carbonate platform. Coastal hamlets of a hills or lowland county. Biome temperate. New: a row of coastal hamlets as a shape.
- *After.* Cliffs of Dover (§3.1); the user's note names cliffs.

**18. Giant's kettles** · natural · uncommon · a point
- *Sight.* Smooth round shafts, wide as a well or a house, are drilled straight down into bare rock beside a river. Round stones lie at the bottom of each. Some hold black water.
- *Lore.* Giants cooked in them, as the name says. Offerings are still dropped in the deepest. The stones at the bottom are said to turn when no one looks.
- *Placement.* Bedrock crystalline shield or granite intrusion. A `river`. Biome boreal forest, tundra or temperate mixed forest.
- *After.* Giant's kettles (§3.5).

### 4.2 Water and coast

**19. Great falls** · natural · rare · a point
- *Sight.* A large river goes over a ledge a mile wide and falls into a cleft, and the spray stands over it like smoke that is seen a day away. The ground shakes at the edge. A forest of its own grows in the rain of the spray.
- *Lore.* The name is nearly always some form of "the smoke" or "the thunder". The peoples above and below it have been strangers for all of history, since no boat passes. A spirit of the pool is owed the first catch of the year.
- *Placement.* A large `river` (80 and up), at a stretch where the height map drops sharply or where the river leaves a hills county for a lowland one. New: the river profile would need a step.
- *After.* Victoria Falls (§3.2); Iguazu Falls (§3.1), which almost never spawned because it needed a waterfall tile; the user's note names waterfalls.

**20. Ribbon fall** · natural · uncommon · a point
- *Sight.* A stream drops off a cliff so high that the water turns to mist before it lands. In wind the fall bends and sways. In a dry season it is only a dark streak on the rock.
- *Lore.* It is called the veil or the hair of a woman who waits at the top. A wish made under it in the mist is said to be heard. The Hoarkin count such falls as rivers that lost their courage.
- *Placement.* Elevation mountains or hills, at a `river` of small flow, where the height map is steep. Any biome with rain.
- *After.* Giant waterfall (§3.5); Gullfoss (§3.1); Salto Ángel (§3.2).

**21. Sea stacks** · natural · uncommon · a point
- *Sight.* A row of rock pillars stands in the surf off a cliffed shore, each the height of a tower, with seabirds on every ledge. One is joined to the land by an arch.
- *Lore.* They are sisters, or drowned sailors, or the legs of a bridge that the sea took. Each has a name and a temper. When one falls, the villages on the cliff keep a day of mourning.
- *Placement.* Coastal hamlet of a hills or mountains county. Bedrock carbonate platform, flood basalt, clastic basin or volcanic arc.
- *After.* Sea stacks (§3.5).

**22. Echo cave** · natural · rare · a point
- *Sight.* The sea runs into a cave whose walls and roof are straight black columns, like a hall built for a king. Each wave sounds in it like a struck drum, and the sound carries over the water.
- *Lore.* It is held to be the hall of a sea lord, entered only by boat and only in calm. Singers come to try their voices against it. A boat that hears the cave from far out knows that weather is coming.
- *Placement.* Bedrock flood basalt or volcanic arc. Coastal hamlet of a hills county.
- *After.* Sea cave (§3.5).

**23. Spouting shore** · natural · uncommon · a point
- *Sight.* On a low shelf of rock the sea shoots up through holes in the ground, with a roar, as high as a mast. Between the spouts the rock is cut into squares like a paved court.
- *Lore.* Whales are said to be held under the shore and to breathe there. Children dare each other to stand over a hole between waves. The paved court is taken for the floor of a hall of the Dawn.
- *Placement.* Coastal hamlet. Bedrock flood basalt, clastic basin or carbonate platform. Elevation lowland or hills.
- *After.* Blowhole, tessellated pavement (§3.5).

**24. Tide island** · natural · uncommon · a point
- *Sight.* A steep rock stands a mile off a flat shore. Twice a day the sea draws back and a path of wet sand leads out to it, and twice a day the path is gone. Quicksand lies on both sides of the path.
- *Lore.* Such a rock always draws hermits, shrines and people in flight. The tide is said to keep an account and to take one careless walker in each generation. What stands on top is older than the oldest tale of it.
- *Placement.* Coastal hamlet of a flat land or lowland county, better at a `harbour`. Any biome but ice.
- *After.* Tidal island (§3.5); Burial Isle (§3.4).

**25. River wave** · natural · rare · a point
- *Sight.* At the spring tides a single wave as high as a person runs up the river from the sea, against the current, with a sound like a wind. Boats ride it or are broken by it. Behind it the river flows backwards for an hour.
- *Lore.* The wave is the sea coming to collect a debt from the river. River towns ring a bell when it is due. To ride it from the mouth to the first bridge is a feat that young boatmen are remembered for.
- *Placement.* A `mouth` of a large river in a flat land county, at a `harbour` (a bay narrows the tide).
- *After.* Tidal bore (§3.5).

**26. Maelstrom** · natural · rare · a point
- *Sight.* In a strait between two shores the sea turns in a ring a bowshot wide, with a hole at its middle and a sound that is heard on land. It runs with the tide and sleeps at slack water.
- *Lore.* It is the mouth of the sea, and what goes in comes out on a shore no one has seen. Pilots who know its hours are paid like captains. The Brinefolk are said to swim it for a dare.
- *Placement.* An ocean hamlet with land hamlets on two opposite sides, or between an island and the shore. New: the test of a strait.
- *After.* Whirlpool (§3.5); The Maelstrom (§3.4).

**27. Blue hole** · natural · rare · a point
- *Sight.* In pale shallow water over a reef lies a perfect round of dark blue, where the bottom drops away out of sight. From a hill on shore it looks like an eye.
- *Lore.* It is an eye, and it is unlucky to sail over the pupil. Divers who went deep tell of stone icicles down there, as in a cave. Pearl divers leave the first shell of the season at its edge.
- *Placement.* An ocean hamlet beside the coast of a county on carbonate platform. Warm: the land beside it is tropical or mangrove.
- *After.* Blue hole (§3.5); Great Blue Hole (§3.2).

**28. Sinkhole wells** · natural · uncommon · a hamlet
- *Sight.* The land is flat, dry on top and without a stream. Here and there the ground opens in a round pit with sheer walls and clear green water at the bottom, hung with roots. The pits are joined by flooded caves.
- *Lore.* The wells are doors to the land under the land, and offerings of every age lie on their floors. Each village owns one well and guards it as it would a child. This is the flat land with caves and without rivers.
- *Placement.* Bedrock carbonate platform. Elevation flat land or lowland, in a river-poor county, where the lake rule places no lakes. Biome tropical dry forest, tropical rain forest, savanna or woodland and shrubland.
- *After.* Cenote (§3.5); Ik-Kil (§3.1); the user's note names flatland caves.

**29. Fjord** · natural · uncommon · several hamlets
- *Sight.* An arm of the sea runs far inland between mountain walls a thousand metres high. The water is dark and still, snow lies on the tops, and a dozen falls come down the sides. A ship in it looks like a toy.
- *Lore.* The ice cut it, say the Hoarkin, who claim to remember. The Northmen say a sea giant dragged his keel here. Each has a farm at its head that can only be reached by water.
- *Placement.* Mountains county at the coast, cold: boreal forest, tundra or temperate rain forest. Better at a `mouth`. New: an inlet as a shape of hamlets, or the wonder is laid on a `harbour` hamlet.
- *After.* Fjord (§3.5); Piopiotahi, Lysefjord (§3.1).

**30. Glowing bay** · natural · rare · a point
- *Sight.* On dark nights the water of a sheltered bay lights blue-green wherever it is touched. An oar leaves a trail of fire, and fish are seen as streaks. By day it is an ordinary lagoon among mangroves.
- *Lore.* The lights are the lamps of the drowned, kindly meant. Shoalfolk children are bathed in it once, at the dark of the moon. Fishing there by night is easy and held to be theft.
- *Placement.* Biome mangrove, or a tropical coastal hamlet at a `harbour`.
- *After.* Glowing bay, milky sea (§3.5).

**31. Ring reef** · natural · rare · a hamlet
- *Sight.* A ring of low white islands with palms lies far out, around a lagoon of light green water. The sea breaks on the outside and the inside is as still as a pond. There is one pass that a boat can take.
- *Lore.* A mountain stood here and sank, and its crown stayed afloat. Ships that find the pass find water, coconuts and rest. Charts of the ring are sold and are mostly wrong.
- *Placement.* An ocean hamlet off a tropical coast, with no land hamlet beside it. A wonder in an ocean hamlet.
- *After.* Coral atoll (§3.5); Great Barrier Reef (§3.1): coast tile at a set distance from land, not near ice.

**32. Pink lake** · natural · uncommon · a point
- *Sight.* A shallow lake the colour of roses lies between white banks of salt. In the heat of the year the colour is strongest. Salt is raked from it in heaps.
- *Lore.* A queen wept here, or bled. The salt is sold dearer than white salt and is said to keep meat twice as long. Flamingos come in their thousands and take the colour with them.
- *Placement.* Warm and dry: hot desert, thorn scrub, savanna, or a dry coast. Elevation flat land. A salt amount in the hamlet helps. The lake rule places no lakes in deserts, so this is a water body of its own.
- *After.* Pink lake (§3.5); Lake Retba (§3.1).

**33. Mirror flat** · natural · rare · several hamlets
- *Sight.* A plain of white salt, flat as a table, runs past the horizon, cracked into six-sided plates. After rain a finger of water covers it and the sky is doubled: a rider seems to cross the clouds.
- *Lore.* A sea stood here and was drunk dry in the Old Realms, or it is the floor of the sky fallen down. Caravans cross it by the stars only. The Saltroad folk cut their best salt here and say the flat owes them nothing more.
- *Placement.* Biome hot desert or cold desert. Elevation flat land. Bedrock clastic basin. Hamlets with a high salt amount.
- *After.* Salt flat (§3.5); Salar de Uyuni (§3.2); Salt Desert (§3.2).

**34. Soda lake** · natural · rare · a hamlet
- *Sight.* A lake of red and caustic water lies in a hot basin with a white crust at its edge. Birds that fall in are found later whole and hard as stone. Grey towers of lime stand along the shore where springs come up.
- *Lore.* The lake makes statues of what it kills, and it is said to keep them. Flamingos nest on it because nothing can follow them there. The towers are the chimneys of a town below.
- *Placement.* Warm and dry: hot desert, thorn scrub, savanna. Elevation flat land or lowland. Bedrock volcanic arc or flood basalt nearby is best. A water body of its own, as for the pink lake.
- *After.* Soda lake, tufa towers (§3.5); Lake Natron (§3.2).

**35. Floating meadows** · natural · uncommon · a hamlet
- *Sight.* On a wide shallow lake lie islands of matted reed and peat that drift with the wind. Some carry huts, gardens and small deer. The ground gives underfoot like a bed.
- *Lore.* The islands are land that would not take a master. Families that live on them pay no rent and belong to no village. When two islands meet, there is a wedding or a feud.
- *Placement.* A `lake` of large area in a flat land or lowland county. Biome warm or temperate and wet.
- *After.* Floating islands (§3.5).

**36. Boiling river** · natural · legendary · a point
- *Sight.* A river in deep forest runs hot enough to cook what falls in. Steam hangs over it at dawn. The stones of its bank burn the foot, and the trees lean away.
- *Lore.* The river is the breath of a serpent mother who heats the water she gives birth to. Healers draw from it and name the price in silence. The Rainkeepers say such water is owed to no reservoir.
- *Placement.* Biome tropical rain forest or tropical dry forest. A `river`. Not on volcanic rock: the heat comes from a fault.
- *After.* Boiling river (§3.5).

**37. White terraces** · natural · rare · a point
- *Sight.* A hillside is covered in white stone basins, step under step, each full of warm blue water that spills into the next. From far off it looks like snow that does not melt.
- *Lore.* The water is held to cure the skin, the joints and regret. Old Realm bath houses stand ruined at the top. The white grows a finger in a lifetime and has buried a road.
- *Placement.* Bedrock carbonate platform, in a county that borders one on volcanic arc or holds a Volcano hamlet. Elevation hills. Any biome but ice.
- *After.* Travertine terraces (§3.5); Pamukkale (§3.1).

**38. Vanishing river** · natural · uncommon · a point
- *Sight.* A full river runs into the mouth of a cave at the foot of a cliff and is gone. Miles away it comes out of the rock again, colder and clear. Things thrown in at one end come out at the other after three days.
- *Lore.* The river goes to pay its respects below and comes back clean. A duck that went through is the hero of a local tale. Nobody has made the journey alive, and two are said to have tried.
- *Placement.* Bedrock carbonate platform. Elevation hills or lowland. A `river`. New: the river is drawn as broken for a stretch, or the wonder is a point on an unbroken river.
- *After.* Underground river (§3.5).

**39. Bird cliffs** · natural · uncommon · a point
- *Sight.* A sea cliff is white with birds on every ledge, in the hundred thousands, and the air over it is a storm of wings. The noise and the smell reach a mile inland. Men go down it on ropes for eggs.
- *Lore.* The birds are the souls of sailors, and still they are eaten. Rights to a ledge pass from father to son and are fought over. The year the birds do not come is the year of a great change.
- *Placement.* Coastal hamlet of a hills or mountains county. Biome tundra, boreal forest, temperate rain forest or cold steppe.
- *After.* Bird cliffs (§3.5).

**40. Drowned forest** · natural · uncommon · a point
- *Sight.* At the lowest tides, black stumps and fallen trunks stand out of the sand of a beach, a whole wood with its roots in place. The wood is soft as cheese and older than any town.
- *Lore.* A land lay here that the sea took in one night for the pride of its king. On still evenings bells are heard from further out. The Elves name the kind of each stump and say nothing more.
- *Placement.* Coastal hamlet of a flat land or lowland county. Biome temperate or boreal. Bedrock unconsolidated cover or clastic basin.
- *After.* Sunken ruins (§3.6); petrified forest (§3.5).

### 4.3 Cave and underground

**41. Great cavern** · natural · rare · a point
- *Sight.* A cave mouth as high as a cliff opens into a hall where a town would fit, with stone columns as thick as towers. Further in, the roof has fallen and a forest grows in the light.
- *Lore.* It is the hall of the mountain's own king, and guests are warned to take nothing. Dwarves measure it and grow quiet. Every people of the kingdom has hidden in it at some time.
- *Placement.* Bedrock carbonate platform. Elevation hills or mountains. Biome wet: any forest.
- *After.* Giant cave passage (§3.5); Ancient Cave (§3.2); cave (§3.3).

**42. Crystal cave** · natural · legendary · a point
- *Sight.* A chamber deep in a mine is crossed by clear crystals as long as tree trunks, leaning in every direction. The air is hot and wet enough to kill in an hour. Lamp light goes through the beams like water.
- *Lore.* Miners who broke into one sealed it again and told no one for a generation. The crystals are said to be the bones of light. Gnomes pay for a splinter with its weight in gold and are cheated often.
- *Placement.* Bedrock granite intrusion, volcanic arc or carbonate platform, in a hills or mountains county. A hamlet with a high amount of crystal or of silver and lead.
- *After.* Giant crystal cave (§3.5); Crystal Forest (§3.2).

**43. Starlit cave** · natural · rare · a point
- *Sight.* A stream runs through a cave whose roof is covered in thousands of small blue-green lights, like a night sky seen from a boat. Threads of silk hang under each light. A sound puts them out for a moment.
- *Lore.* It is the sky of the people who live below. Visitors go in by boat and in silence. A light that falls on a traveller's sleeve is a blessing for one year.
- *Placement.* Bedrock carbonate platform. Biome temperate rain forest, temperate broadleaf forest or tropical rain forest. Better with a `river`.
- *After.* Glow-worm cave (§3.5); Siofra River, Blackreach (§3.4).

**44. Ice cave** · natural · uncommon · a point
- *Sight.* A cave in a warm-summer hillside holds ice all year: a frozen fall, columns of blue ice and a floor like glass. A cold wind blows out of its mouth in summer.
- *Lore.* Winter sleeps here from spring to autumn. Villages cut ice in it for their lords and their sick. The Hoarkin count it as a letter left for them.
- *Placement.* Bedrock carbonate platform, flood basalt or volcanic arc. Elevation hills or mountains. Biome temperate or boreal.
- *After.* Ice cave (§3.5).

**45. Cave river to the sea** · natural · rare · a point
- *Sight.* A river comes out of a cave straight into the sea, and a boat can be rowed in from the beach for hours under a roof hung with stone. The tide is felt far inside. Bats leave at dusk in a stream that takes an hour to pass.
- *Lore.* It is the road that the dead of the coast take inland, against the stream. Swift nests from its roof are sold for soup at a high price. Somewhere inside is a hall that no lamp has lit to the end.
- *Placement.* Bedrock carbonate platform. Coastal hamlet with a `mouth` or a `river`. Biome warm and wet.
- *After.* Underground river (§3.5).

**46. Lava tunnel** · natural · uncommon · a point
- *Sight.* A round tunnel as wide as a street runs for miles under a field of black rock, with a floor like frozen rope. Here and there the roof has fallen and ferns grow in the hole.
- *Lore.* A fire worm made it on its way to the sea. Outlaws and whole villages have lived in such tunnels in bad years. Dwarves think little of a tunnel that nobody dug.
- *Placement.* Bedrock flood basalt or volcanic arc, or beside a Volcano hamlet. Any elevation but ocean.
- *After.* Lava tube (§3.5).

**47. Sky pit** · natural · rare · a point
- *Sight.* The forest floor ends at a round hole half a mile across with walls that drop sheer for hundreds of metres. At the bottom grows another forest, with its own mist and its own birds. A river is heard down there and not seen.
- *Lore.* The pit is where a star went in, or where a mountain was pulled out by the root. Hunters lower themselves for game that has never seen a person. Clouds form in it and rise out as a sign of rain.
- *Placement.* Bedrock carbonate platform. Elevation hills. Biome tropical rain forest, tropical dry forest or temperate rain forest.
- *After.* Collapse pit, cave with weather (§3.5); The Everfall (§3.4).

**48. Breathing cave** · natural · uncommon · a point
- *Sight.* A small cave mouth blows a strong wind out for hours and then draws it in, with a low note like a horn. Grass at the mouth lies flat one way in the morning and the other at night.
- *Lore.* Something very large is asleep. Shepherds read the weather from the breath, and they are right. An offering of cloth is tied where the wind can take it.
- *Placement.* Bedrock carbonate platform. Elevation hills or mountains. Any biome.
- *After.* Cave with weather (§3.5); voices with no speaker (§3.7).

**49. Salt halls** · natural · rare · a point
- *Sight.* Under a low hill lie chambers of clear and banded salt, white, grey and rose, with walls that glitter in lamp light. A still pool of brine lies on the floor, so heavy that a person cannot sink.
- *Lore.* Salt is the one treasure a mountain gives without a fight, say the Dwarves. Carvers have cut shrines and figures in the walls for a thousand years. A promise made over salt in the halls binds two houses.
- *Placement.* Bedrock clastic basin. A hamlet with a high salt amount. Any land biome.
- *After.* Salt dome (§3.5).

### 4.4 Forest and living

**50. Giant grove** · natural · rare · a hamlet
- *Sight.* A stand of trees so large that twenty people cannot ring one trunk. The crowns close a hundred metres up, and the floor below is dim, soft and silent. Some trunks are black from old fires and alive all the same.
- *Lore.* The grove was old when the Old Realms were young, and their loggers are said to have turned back at its edge. Elves keep a count of its trees and have a name for each. The Amberbloods hold that the largest are their oldest dead.
- *Placement.* Biome temperate rain forest, or temperate mixed forest that is wet. Elevation hills or lowland. Low Prosperity fits: land that people have left alone.
- *After.* Giant trees (§3.5); Redwood Forest (§3.1); Emerald Graves (§3.4).

**51. Elder tree** · natural · uncommon · a point
- *Sight.* One tree stands apart, of vast girth and hollow at the foot, with limbs propped on their own elbows. A dozen people can stand inside it. Strips of cloth and small gifts hang from it.
- *Lore.* It is the oldest living thing in the kingdom, and councils have met under it since before there was a kingdom. Judgements given under it may not be appealed. To cut a twig brings seven bad years.
- *Placement.* Any forest biome, or savanna and temperate grassland where it stands alone. Its kind follows the biome: an oak, a yew, a fig, a cedar.
- *After.* Ancient trees, sacred grove (§3.5, §3.6); Ancient Oak, Grandfather Tree (§3.4); Dragon Tree (§3.2).

**52. One-tree wood** · natural · rare · a hamlet
- *Sight.* A wood of pale-barked trees turns gold on the same day in autumn and drops its leaves on the same night. Every trunk rises from one root: the whole wood is a single tree.
- *Lore.* A grief that strikes one trunk is felt by all, so no one cuts here. It is said to be older than the ice. Lovers who quarrel in it are reconciled by morning.
- *Placement.* Biome boreal forest, temperate mixed forest or cold steppe at the wood's edge. Elevation hills or mountains.
- *After.* Clonal forest (§3.5).

**53. Crooked wood** · natural · uncommon · a point
- *Sight.* Several hundred pines grow in rows, and every one bends sharply north at the foot before it rises straight. The wood around them is ordinary.
- *Lore.* Nobody knows who bent them or what for. The tales say shipwrights of a lost fleet, or a wind that blew for one year only. Children are told the trees bowed to someone who passed.
- *Placement.* Biome temperate mixed forest, boreal forest or temperate broadleaf forest. Elevation flat land or lowland.
- *After.* Crooked forest (§3.5); a trail marked by bent trees (§3.7).

**54. Bloodsap trees** · natural · rare · a hamlet
- *Sight.* On a stony plateau in mist stand trees like opened umbrellas, with crowns as dense as a roof. A cut in the bark bleeds a dark red resin that dries hard.
- *Lore.* Two beasts fought to the death here in the Dawn, and the trees grew where the blood fell. The resin is sold as a dye, a varnish and a cure. Each tree belongs to a family and is tapped once in a year.
- *Placement.* Biome woodland and shrubland or thorn scrub. Bedrock carbonate platform. Elevation hills, better near the coast. A hamlet with dyes.
- *After.* Dragon's blood trees (§3.5).

**55. Butterfly grove** · natural · rare · a point
- *Sight.* For one season the trees of a mountain wood are hung so thick with orange butterflies that the boughs bend. When the sun reaches them they rise together with a sound like rain.
- *Lore.* They are the dead of the year come back for a visit, and they arrive on the right day. Nobody speaks loudly in the grove. The year they came late is still dated from.
- *Placement.* A tropical highland (the rule already knows it: warm at sea level, temperate after cooling by height). Elevation mountains or hills. Biome a forest.
- *After.* Butterfly groves (§3.5).

**56. Firefly wood** · natural · uncommon · a point
- *Sight.* For two weeks in early summer the fireflies of one river wood flash all together and go dark all together, in waves that run through the trees.
- *Lore.* The wood is breathing. Villages near it hold their betrothals in those two weeks. Whoever counts the beats between the flashes is told his remaining years, so few count.
- *Placement.* Biome temperate broadleaf forest, temperate mixed forest or tropical rain forest. A `river`. Elevation lowland or hills.
- *After.* Firefly synchrony (§3.5).

**57. Great crossing** · natural · rare · several hamlets
- *Sight.* Once a year a herd beyond counting crosses the plain and the river, a week long from first to last. Dust stands over it, and the river is brown with beasts. Lions, crocodiles and vultures keep the account.
- *Lore.* The herd is older than the kingdoms and has right of way over all of them. The Sunlanders move their cattle aside and call the week a feast. A white beast in the herd is seen once in a reign.
- *Placement.* Biome savanna or temperate grassland. A `river` to cross. Elevation flat land or lowland. Hamlets with a high amount of wild food and game.
- *After.* Great migration (§3.5).

**58. Flowering desert** · natural · rare · several hamlets
- *Sight.* Most years this is bare gravel. After the right rain it is covered for three weeks in flowers from edge to edge, purple, yellow and white, and the air smells of honey. Then it is gravel again.
- *Lore.* The desert remembers that it was a garden before the sorcerer-kings were displeased with it. News of a bloom travels faster than news of a war. Beekeepers cross two kingdoms to be there.
- *Placement.* Biome hot desert or cold desert, at the edge towards a wetter biome. Elevation flat land or lowland.
- *After.* Superbloom (§3.5); Valley of Flowers (§3.1).

**59. Grass rings** · natural · uncommon · a hamlet
- *Sight.* The dry grassland is dotted to the horizon with bare round patches, each a few strides wide and ringed by taller grass, evenly spaced like a pattern on cloth.
- *Lore.* They are the footprints of spirits who dance at night, or the breath holes of a dragon under the plain. Herders will not sleep inside one. The learned argue about termites.
- *Placement.* Biome thorn scrub, savanna or the dry edge of temperate grassland. Elevation flat land.
- *After.* Fairy circles (§3.5).

**60. Mangrove tunnels** · natural · uncommon · a hamlet
- *Sight.* Channels of still brown water wind under an arched roof of roots and branches, wide enough for one boat. Crabs climb the roots, and the tide turns the current twice a day. It is easy to be lost in an hour.
- *Lore.* The Bitterbloods are said to know every turn and to move the markers. Each channel ends at a place that is on no map. The Shoalfolk hold that the tunnels were grown and not found.
- *Placement.* Biome mangrove.
- *After.* Mangrove forest (§3.5).

**61. Bottle-tree stand** · natural · uncommon · a point
- *Sight.* A dozen trees with trunks like great jars stand along a track on open land, bare of leaves for most of the year, with branches like roots in the air. Each holds water in its trunk.
- *Lore.* The trees were planted upside down by a god in a temper. They were left standing when the forest around them was cleared, since no axe is paid for wood like sponge. Travellers tap them in the dry season and leave a coin in the bark.
- *Placement.* Biome savanna, tropical dry forest or thorn scrub. Elevation flat land or lowland.
- *After.* Lone giants (§3.5).

**62. Termite city** · natural · uncommon · a hamlet
- *Sight.* Thousands of earth towers taller than a rider stand over the plain, all turned edge-on to the noon sun, like the stones of a graveyard.
- *Lore.* It is a city, with a queen, and travellers ask leave to camp. The earth of a tower makes the best floors and ovens. The Noonfolk say the builders have the right idea about the sun.
- *Placement.* Biome savanna, thorn scrub or tropical dry forest. Elevation flat land.
- *After.* My addition: no row of §3 covers it **[unverified]**.

### 4.5 Desert and steppe

**63. Singing dunes** · natural · rare · a hamlet
- *Sight.* A range of high dunes hums when the wind is right, and booms like a drum when sand slides down a face. The note is felt in the chest. It can last a quarter of an hour.
- *Lore.* An army is buried under the dunes and still beats its drums. The Saltroad folk tell the hour of a coming storm from the pitch. To make the dune sing by sliding down it is a rite for the young.
- *Placement.* Biome hot desert or cold desert. Elevation flat land or lowland. Bedrock clastic basin or unconsolidated cover.
- *After.* Singing dunes (§3.5).

**64. Star dunes** · natural · rare · several hamlets
- *Sight.* Dunes as high as hills stand apart, each with three or four sharp arms that meet in a peak. Between them lie small blue lakes with reeds.
- *Lore.* The dunes do not move, and caravans steer by them as by mountains. Each lake is said to be the eye of the dune beside it. The Duskreaders cross at night and name the dunes by their warmth.
- *Placement.* Biome hot desert or cold desert. Elevation flat land. A county whose neighbours are desert too.
- *After.* Star dunes (§3.5).

**65. White dunes** · natural · rare · a hamlet
- *Sight.* Dunes as white as snow and cool to the hand roll across a basin between dark hills. Under the moon they glow. Animals that live there have turned white too.
- *Lore.* It is snow that fell once in the Ashen Years and stayed out of spite. A pale lizard from the dunes is kept as a charm against fever. Plasterers send carts for the sand.
- *Placement.* Bedrock clastic basin (it gives gypsum). Biome hot desert, cold desert or thorn scrub. Elevation flat land or lowland.
- *After.* White dunes (§3.5); Sahara el Beyda (§3.1).

**66. Stone roses** · natural · uncommon · a point
- *Sight.* On the floor of a dry salt basin lie clusters of sand-coloured crystal in the shape of roses, from the size of a coin to the size of a wheel.
- *Lore.* They grow where a traveller died of thirst, one rose for each. They are carried as tokens between lovers who will be long apart. A rose that is watered crumbles in a week.
- *Placement.* Biome hot desert or cold desert. Bedrock clastic basin. A hamlet with salt.
- *After.* Desert roses (§3.5).

**67. Walking stones** · natural · rare · a point
- *Sight.* On a dry lake bed of cracked clay lie heavy stones, each at the end of a long straight furrow that it has ploughed. Some tracks turn a corner. Nobody has seen a stone move.
- *Lore.* The stones walk at night to a meeting. Pilgrims set a stone of their own and come back after a year to see how far it has gone. To carry one away is to be followed.
- *Placement.* Biome cold desert, or hot desert high up. Elevation flat land. Frost in winter.
- *After.* Sailing stones (§3.5).

**68. Tar pits** · natural · uncommon · a point
- *Sight.* Black pools lie in the grass with a skin of dust and leaves, and bubbles rise through them slowly. Bones stand out of the tar: horns, tusks and the skulls of great cats.
- *Lore.* The pit is patient and takes one beast, then the beast that comes to eat it. Shipwrights and roofers dig the tar. The largest bones are held to be dragons, and some are sold as such.
- *Placement.* Bedrock clastic basin. Elevation flat land or lowland. Any biome but ice. A hamlet with fuel (liquid fuel is one resource with solid).
- *After.* Tar pit (§3.5); the user's note names tarpits.

**69. Wind ships** · natural · uncommon · a hamlet
- *Sight.* Long ridges of pale rock, all pointing the same way, stand on the desert floor like the hulls of a fleet turned keel up. The wind has cut them and still blows down the lanes between.
- *Lore.* A fleet sailed here when this was sea and was caught by the drying. At night the wind in the lanes sounds like speech. Guides will not camp between two hulls.
- *Placement.* Biome hot desert or cold desert. Elevation flat land. Bedrock clastic basin or unconsolidated cover.
- *After.* Yardang (§3.5).

**70. Sky crater** · natural · rare · a point
- *Sight.* A round bowl a mile wide and deep as a tower lies in flat ground, with a raised rim of broken rock. Its floor is level and dry. Lumps of heavy iron lie in the land around it.
- *Lore.* A star fell here, and smiths have worked its iron ever since. Blades of it are said never to rust. The Sunlander smiths hold that the star was sent and not dropped.
- *Placement.* Biome hot desert, cold desert, thorn scrub, tundra or cold steppe: dry or cold land keeps the shape. Elevation flat land or lowland. A natural home of the arcane material star metal where the Supernatural power is above zero.
- *After.* Meteorite crater (§3.5); Barringer Crater (§3.1); Nokron (§3.4); the user's note names craters.

**71. Glass field** · natural · rare · a hamlet
- *Sight.* The gravel of a plain is mixed with drops, rods and buttons of black and green glass, smooth as if poured. They ring when struck together.
- *Lore.* They are the tears of the sky from the night the star fell. Old Realm jewellers set them in gold. A drop worn at the throat is thought to turn a lie back on the liar.
- *Placement.* Any dry or open biome. Better in a kingdom that also holds a sky crater, or in a neighbour of one.
- *After.* Tektite field (§3.5).

**72. Salt glacier** · natural · rare · a point
- *Sight.* A tongue of grey and white salt comes out of a mountain side and runs down the valley like ice, banded and cracked. It moves a hand's breadth after each rain.
- *Lore.* The mountain is being emptied by something that pushes from below. Salt cutters work the foot and leave the head alone. It is said to speed up before an earthquake.
- *Placement.* Bedrock clastic basin beside a fold belt county. Biome hot desert or cold desert. Elevation hills or mountains.
- *After.* Salt glacier (§3.5).

**73. Fog desert** · natural · rare · several hamlets
- *Sight.* High red dunes run straight into a cold sea. Every morning fog rolls in over them and is gone by noon, and beetles stand on the crests to drink from it. Wrecks lie half buried on the beach.
- *Lore.* It never rains, and yet things live. Sailors call the shore the gate of bones. The Saltroad folk hold that a desert that touches the sea is a desert that has been insulted.
- *Placement.* Biome hot desert or cold desert in coastal hamlets. Elevation flat land or lowland.
- *After.* Fog desert (§3.5).

### 4.6 Ice and cold

**74. Blue glacier** · natural · uncommon · several hamlets
- *Sight.* A river of ice comes down between mountains, split by blue cracks, and ends in a wall from which towers of ice fall with a sound like thunder. It groans at night.
- *Lore.* It is a slow beast, and it is counted as alive. The Hoarkin read its cracks as others read tracks. What it took a hundred years ago it gives back at its foot, and people come to look for their dead.
- *Placement.* Elevation mountains. Biome ice and snow, tundra, or a high hamlet by the height map in a cold county. Better where it ends at a `lake` or the coast.
- *After.* Calving glacier (§3.5); Perito Moreno Glacier (§3.2); the user's note names glaciers.

**75. Iceberg bay** · natural · uncommon · a hamlet
- *Sight.* A bay is packed with icebergs, white, blue and striped with dirt, that have grounded and cannot leave. They roll over without warning. Seals lie on the low ones.
- *Lore.* It is a graveyard of ice, and each berg is held to have come to die where its kin did. Hunters call from berg to berg and never raise their voice. A black berg is a bad year.
- *Placement.* An ocean hamlet that is a bay (the `harbour` test) on a coast of ice and snow or tundra.
- *After.* Calving glacier (§3.5); the user's note names icebergs.

**76. Ice hills** · natural · uncommon · a hamlet
- *Sight.* Round hills stand alone on a flat frozen plain, some as high as a tower, each with a cracked top. One has fallen in and holds a round lake.
- *Lore.* Each hill is a sleeper who turned over. Herders bury their dead in the lee of one. A hill that cracks open is said to let its sleeper out.
- *Placement.* Biome tundra. Elevation flat land or lowland.
- *After.* Pingo (§3.5).

**77. Ringed ground** · natural · common · a hamlet
- *Sight.* The ground is laid out in rings and many-sided cells of stones, each a few strides wide, with fine earth in the middle, as far as one can see.
- *Lore.* It is the plan of a city that the first people marked out and did not build. Herders step from ring to ring and not on the lines. The Hoarkin say the ground sorts itself, as a careful person does.
- *Placement.* Biome tundra or ice and snow. Elevation flat land or lowland.
- *After.* Patterned ground (§3.5).

**78. Thaw pit** · natural · rare · a point
- *Sight.* A raw gash a mile long has opened in the forest, with walls of frozen mud and ice that fall in each summer. Tusks, horns and whole trunks of trees stick out of the wall. It booms when a piece goes.
- *Lore.* It is a mouth, and it is growing. Ivory diggers work the bottom between falls. The Northmen say the ground is giving back what the Dawn lent it.
- *Placement.* Biome boreal forest or tundra. Elevation lowland or hills. A hamlet with furs and ivory.
- *After.* Thaw pit (§3.5).

**79. Frozen falls** · natural · uncommon · a point
- *Sight.* A waterfall stands still for eight months of the year, as a wall of blue-white pillars, and one can walk behind it. In the thaw it breaks in a day with a noise heard down the valley.
- *Lore.* The fall is a hall with doors that open once a year. Something left behind it in autumn is safe till spring. Bets are laid on the day it breaks.
- *Placement.* A `river` in a hills or mountains county. Biome boreal forest, tundra or ice and snow.
- *After.* Ice cave, giant waterfall (§3.5); Ice Sculptures (§3.2).

**80. Blue ice field** · natural · rare · a hamlet
- *Sight.* A plain of bare ice, swept clean of snow by the wind, is as blue and clear as glass and rippled like water. Dark stones lie on it that fell from the sky and were carried here.
- *Lore.* One can look down into it and see things. Sky stones are gathered on it as nowhere else. The Hoarkin cross it only in pairs.
- *Placement.* Biome ice and snow. Elevation flat land or lowland beside mountains.
- *After.* Blue ice (§3.5).

**81. Warm valley** · natural · rare · a hamlet
- *Sight.* In the middle of ice and bare rock lies a valley that is green: hot springs keep the ground open, moss and birch grow, and steam stands over it in the cold. Birds winter there.
- *Lore.* It is a piece of summer that was left behind for safe keeping. Feuds are set aside inside it. Old Realm exiles are said to have lived out their lives there.
- *Placement.* Biome ice and snow or tundra. Elevation mountains or hills. Bedrock volcanic arc, or beside a Volcano hamlet.
- *After.* Eastmarch sulphur pools (§3.4); Eyjafjallajökull (§3.1); geyser field (§3.5).

### 4.7 Sky and weather

A wonder of this group is a place where a thing of the sky is seen reliably. The place is what is put on the map.

**82. Storm lake** · natural · legendary · a hamlet
- *Sight.* Over the mouth of a river in a great lake, lightning plays on most nights of the year for hours on end, without rain and almost without sound. Ships a hundred miles off steer by it.
- *Lore.* It is a lighthouse that nobody built. Two sky spirits hold a quarrel there that neither can win. The fishers of the lake are not afraid of it and are thought odd for that.
- *Placement.* A `lake` of large area with mountains or hills counties on several sides. Warm: tropical biomes.
- *After.* Everlasting lightning (§3.5); Dragonbarrow, Thundra Plateau (§3.4).

**83. Lights ridge** · natural · uncommon · a point
- *Sight.* From a bare ridge in the far north the winter sky is seen from rim to rim, and on most clear nights curtains of green and red light move across it.
- *Lore.* The lights are the dead at play, or the shields of a host. The Northmen whistle to bring them closer and tell their children not to. The Hoarkin sleep through them and are said to dream them.
- *Placement.* Cold: biome tundra, ice and snow or boreal forest. Elevation hills or mountains. The coldest end of the Initial Temperature field.
- *After.* Aurora (§3.5).

**84. Roll-cloud coast** · natural · rare · a hamlet
- *Sight.* In one season, at dawn, a single tube of cloud that reaches from horizon to horizon rolls in from the sea, low over the plain. A gust and a chill come with it. Then a second follows, and a third.
- *Lore.* It is the bow wave of the day. Birds ride it, and so do the bold, in tales. A morning without it in its season is a morning to stay home.
- *Placement.* A coastal hamlet of a flat land county on a narrow land between two seas. Biome savanna or thorn scrub. New: the test of two seas.
- *After.* Roll cloud (§3.5).

**85. Spectre ridge** · natural · uncommon · a point
- *Sight.* On a ridge above a valley that fills with mist, a walker with the sun at his back sees a giant figure on the cloud below, with a ring of colours around its head. It moves when he moves.
- *Lore.* It is the mountain's watchman, or the walker's own soul shown to him. To see it three times is to die on the mountain. Hermits build near such ridges.
- *Placement.* Elevation mountains or hills. Biome wet. A hamlet higher than its neighbours by the height map.
- *After.* Brocken spectre (§3.5).

**86. Mirage flat** · natural · uncommon · a hamlet
- *Sight.* Over a flat of salt or ice, towers, walls and ships stand in the air above the horizon, stretched and doubled, and change as one watches. On most days there is nothing there at all.
- *Lore.* It is a city that can be seen and never reached, and many have named it. Some have walked out towards it. The Saltroad folk teach their children to look away.
- *Placement.* Biome hot desert, cold desert or ice and snow. Elevation flat land. Goes well with a mirror flat.
- *After.* Fata Morgana (§3.5).

**87. Moonbow falls** · natural · rare · a point
- *Sight.* At the full moon a white arch stands in the spray of a waterfall, faintly coloured at its edges. It lasts as long as the moon is low and the sky clear.
- *Lore.* It is a bridge for those who cannot cross by day. Vows made under it hold in the next life too. Its nights are known and kept as a feast.
- *Placement.* The same as the great falls or the ribbon fall, in a hamlet far from any city or town.
- *After.* Moonbow (§3.5).

**88. Booming shore** · natural · uncommon · a point
- *Sight.* On calm days a boom like a distant gun rolls in over the water, with nothing to be seen. It comes in twos and threes. The windows of the shore villages rattle.
- *Lore.* It is a war that goes on beyond the horizon. Fishers count the booms and stay in after three. Nobody has found the place they come from.
- *Placement.* A coastal hamlet or a hamlet at a large `lake`. Any biome.
- *After.* Skyquakes (§3.5).

**89. Wind gate** · natural · uncommon · a point
- *Sight.* In a gap between two mountains the wind never stops. Trees grow flat along the ground, stones are polished on one side, and the gap howls on one note that is heard in the valley.
- *Lore.* Two lands breathe through it. Travellers tie themselves to their mules. Mills of the Old Realms stood here, and their stones still lie in the grass.
- *Placement.* Elevation mountains. A low hamlet between higher ones by the height map, on a kingdom border or inside. Any biome.
- *After.* Winds that whistle without end (§3.7); Star Mounts (§3.4).

### 4.8 Volcanic and thermal

**90. Geyser basin** · natural · rare · a hamlet
- *Sight.* A valley of white crust smokes from a hundred holes. Every hour or so one of them throws a column of boiling water as high as a tower and holds it there, and then it sinks back. Pools between them are too hot to touch.
- *Lore.* The ground here has a pulse, and the hours of the great spout are kept like the hours of a temple. A giant sleeps on his back under it and snores. Bathers use the cooler pools and lose one of their number now and then.
- *Placement.* Bedrock volcanic arc, or beside a Volcano hamlet. Elevation hills or mountains. Any biome. Not at the coast.
- *After.* Geyser field (§3.5); Old Faithful (§3.1): hills or mountains around it and no coast; Yellowstone (§3.2); the user's note names geysers.

**91. Painted springs** · natural · rare · a point
- *Sight.* A hot pool as wide as a field is deep blue in the middle and ringed in green, yellow and orange, with a rust-red rim. Steam drifts over it and takes the colours.
- *Lore.* It is an eye that looks up, and people cover their heads to pass. Dyers have tried for ages to take the colours home. A coin thrown in is seen for a long time on the way down.
- *Placement.* The same as the geyser basin.
- *After.* Coloured hot spring (§3.5).

**92. Mud cauldrons** · natural · uncommon · a point
- *Sight.* Grey mud boils in pits and builds small cones that spit. The air smells of rotten eggs, and the ground is warm and sounds hollow.
- *Lore.* Something below is cooking, and nobody is invited. The mud is carried away for the skin and for pots. Cattle that stray in are not fetched out.
- *Placement.* Bedrock volcanic arc, or bedrock clastic basin in a hamlet with fuel (mud volcanoes rise over oil and gas). Any elevation but ocean.
- *After.* Mud pots, mud volcano (§3.5).

**93. Smoking ground** · natural · uncommon · a hamlet
- *Sight.* A slope of yellow and white crust hisses with jets of steam, and crystals of sulphur grow around each vent. Nothing lives on it. By night some vents burn with a blue flame.
- *Lore.* The mountain is breathing out. Sulphur cutters work it with wet cloths over their faces and do not grow old. The blue fire is said to be the only fire that is cold.
- *Placement.* Biome volcano, or bedrock volcanic arc in a mountains county. A hamlet with reagents (sulphur is one).
- *After.* Fumarole field (§3.5); Kawah Ijen, Fumarole (§3.2).

**94. Fire lake** · natural · legendary · a point
- *Sight.* In the crater of a volcano lies a lake of molten rock, black-skinned and cracked with orange, that heaves and throws up fountains. At night its glow on the cloud is seen across the kingdom.
- *Lore.* It is the open forge of the smith who lives below. Dwarves go to look at it once in a life and do not speak of it. What is thrown in is said to be forged again somewhere else.
- *Placement.* Biome volcano. One in a few volcanoes.
- *After.* Lava lake (§3.5); Magma Forge (§3.2); Forge of the Giants (§3.4).

**95. Crater lake** · natural · rare · a hamlet
- *Sight.* A round lake of very deep blue lies inside a ring of cliffs, the top of a mountain that fell in. No stream runs in or out. A small island cone stands in it.
- *Lore.* Two powers fought, and the one from below lost and was shut in under the water. Fish were not put there by any hand. To swim to the island is to be owed one answer.
- *Placement.* Bedrock volcanic arc. Elevation mountains. Any biome with rain or snow. The lake rule places no lakes in mountain counties, so this is a water body of its own.
- *After.* Crater lake (§3.5); Crater Lake (§3.1); Caldera Lake (§3.2).

**96. Volcano's throat** · natural · rare · a point
- *Sight.* A tower of dark fluted rock stands straight up out of open country, hundreds of metres high, with sides like a bundle of pillars. Low walls of the same rock run out from it across the plain like spokes.
- *Lore.* A great bear clawed its sides to reach those who sheltered on top. Others say it is the stump of a tree that held up the sky. Every people around it claims it, and so nobody builds there.
- *Placement.* Bedrock volcanic arc or flood basalt. Elevation flat land, lowland or hills, with flat country around. Biome open: grassland, steppe, desert, thorn scrub.
- *After.* Volcanic plug (§3.5); Mato Tipila (§3.1).

**97. Glass flow** · natural · rare · a point
- *Sight.* A tongue of black glass a mile long lies on a mountain side, broken into blocks with edges that cut a boot. It shines in the sun like water.
- *Lore.* The first knives were made here, and peoples who agree on nothing have a truce at the quarry. A mirror of this glass shows the one who looks as he will be. Old Realm surgeons would use no other blade.
- *Placement.* Biome volcano or bedrock volcanic arc, in a mountains or hills county. A hamlet with stone whose variant is obsidian.
- *After.* Obsidian flow (§3.5).

**98. Everburning vents** · natural · rare · a point
- *Sight.* Flames stand out of cracks in a bare hillside, a dozen of them, knee high, by day and night and in the rain. They have burned for longer than anyone knows.
- *Lore.* A beast was killed here and still breathes fire under the rock. A fire is carried from the vents to light every new hearth of the land around. Sailors once steered by them.
- *Placement.* Bedrock clastic basin, ophiolite or fold belt. Elevation hills, better at the coast. A hamlet with fuel.
- *After.* Eternal flame (§3.5).

**99. Smouldering hill** · natural · uncommon · a point
- *Sight.* A hill smokes from cracks, the ground is hot, and the trees on it are dead and white. The fire below moves a stride or two in a year, and a trail of baked red earth marks where it has been.
- *Lore.* A miner's lamp lit it in the time of the Old Realms, or lightning in the Dawn. It is used to date things: before or after the fire passed the ford. Dwarves count the lost coal and grieve.
- *Placement.* Bedrock clastic basin. A hamlet with fuel whose variant is coal, lignite or peat. Elevation lowland or hills.
- *After.* Burning seam (§3.5).

### 4.9 Ancient remains

Each entry names the age its makers are placed in by those who tell of it: the Dawn, the Old Realms or the Ashen Years (`races-basis.md`, "The four ages"). The age is lore, not a rule. Where the stone of a work is named, it would follow the bedrock of the county.

**100. Stone ring** · ancient · common · a point
- *Sight.* A ring of rough standing stones, each taller than a person, stands on open ground inside a low bank and ditch. Two stones frame the sunrise on the longest day. Some have fallen.
- *Lore.* The first peoples raised it in the Dawn to keep the year. Later peoples have each claimed it: as a court, a dancing floor, a place of oaths. It is counted unlucky to count the stones, and nobody gets the same number twice.
- *Placement.* Biome open or lightly wooded: temperate grassland, cold steppe, tundra, woodland and shrubland, savanna. Elevation flat land, lowland or hills. Any bedrock that gives stone, so not unconsolidated cover.
- *After.* Stone circle and henge (§3.6); Standing Stones (§3.4); stone circle (§3.3): 25 at most, 200 m apart.

**101. Stone rows** · ancient · rare · a hamlet
- *Sight.* Thousands of upright stones stand in a dozen straight rows that run over the heath for a mile and more, the largest at one end and the smallest at the other.
- *Lore.* It is an army halted in mid-march, or a count of the dead of a plague of the Dawn, one stone for each. The rows point at nothing anyone can find. Midlanders plough around them and never between.
- *Placement.* Biome temperate grassland, woodland and shrubland or cold steppe. Bedrock granite intrusion or crystalline shield. Elevation flat land or lowland, better near the coast.
- *After.* Stone rows (§3.6).

**102. Table stone** · ancient · common · a point
- *Sight.* Three or four upright slabs carry a flat capstone as large as a cart, with room to crouch beneath. The mound that covered it is gone.
- *Lore.* Giants ate here. A sick child is passed under the stone at sunrise to be made well. The bones that lay beneath were taken long ago, and nobody admits to having them.
- *Placement.* Any land biome but ice and deep desert. Not on unconsolidated cover.
- *After.* Dolmen (§3.6).

**103. Passage mound** · ancient · rare · a point
- *Sight.* A round green mound faced with white stones stands above a bend of a river. A low passage of carved slabs runs to a chamber at its heart, and at dawn on the shortest day a beam of sun reaches the back wall for a few minutes.
- *Lore.* It is a house built for the sun to be born in. Kings of every later age have wished to be buried in it, and none has been allowed. The spirals on the stones are a map, say the Gnomes, and they cannot agree of what.
- *Placement.* A `river` in a lowland or hills county, on ground above the river. Biome temperate grassland or a temperate forest. An age of the Dawn.
- *After.* Passage tomb (§3.6).

**104. Barrow field** · ancient · uncommon · a hamlet
- *Sight.* Dozens of grass mounds stand on the plain, the only heights in sight, the largest ringed by a ditch. Some have a dent at the top where they were opened. Horses graze between them.
- *Lore.* They are the forgotten kings of the grassland, each with his horses and his cup. The Grass riders ride around a barrow sunwise and never camp on one. A robbed barrow is said to rob in return.
- *Placement.* Biome temperate grassland, cold steppe or savanna. Elevation flat land or lowland. The lore of the biome already names them.
- *After.* Barrow, tumulus, kurgan (§3.6); dragon mounds (§3.4); burial chambers (§3.3).

**105. Great mound** · ancient · rare · a point
- *Sight.* A flat-topped grass hill as high as a tower and round as a bowl stands in a valley floor. It is plainly made by hands. No door has ever been found.
- *Lore.* Nobody knows what it is for, and that is its fame. Each age has dug a shaft into it and found only earth and turf. A golden rider is said to sit inside, and each failed digger moves him further in.
- *Placement.* Bedrock carbonate platform or unconsolidated cover. Elevation flat land or lowland, near a `river`. Biome temperate.
- *After.* Giant mound (§3.6).

**106. Chalk figure** · ancient · rare · a point
- *Sight.* On a steep green hillside a figure a hundred strides long is cut through the turf to the white rock: a running horse, a giant with a club, a long-necked bird. It is seen whole only from the far side of the valley.
- *Lore.* Every seven years the villages below scour it white again and hold a fair, as they have since before their own records. It is the sign of a people of the Dawn whose name is lost. If it is let to grow over, the valley's luck goes with it.
- *Placement.* Bedrock carbonate platform. Elevation hills. Biome temperate grassland, woodland and shrubland or cleared temperate forest. Better within sight of a settlement, which keeps it.
- *After.* Hill figure (§3.6); Hillfigure Knoll (§3.4).

**107. Desert lines** · ancient · rare · several hamlets
- *Sight.* On a stony plain the dark gravel has been swept aside to show pale ground, in lines that run dead straight for miles and in figures as large as fields: a spider, a hand, a bird. From the ground they are only paths.
- *Lore.* They were made to be read from above, and so not by people or not for people. The Saltroad folk walk a figure from end to end to ask for rain. The sorcerer-kings are said to have found them already old.
- *Placement.* Biome hot desert or cold desert. Elevation flat land. Low precipitation, so that nothing washes them away.
- *After.* Geoglyphs (§3.6); geoglyphs of Zelda (§3.4).

**108. Carved rocks** · ancient · uncommon · a point
- *Sight.* Boulders and rock faces along an old trail are covered with pecked pictures: herds, hunters, boats, suns, hands, and beasts that no longer live. Newer pictures are cut over older ones.
- *Lore.* It is the oldest book there is, and everybody reads it differently. Hunters add a mark before a long journey. A beast pictured here and nowhere alive is sought by the bold.
- *Placement.* Any dry or open biome. Elevation hills, lowland or mountains. Bedrock that holds a mark: clastic basin, flood basalt, granite intrusion, crystalline shield.
- *After.* Petroglyphs (§3.6); Gobustan (§3.1).

**109. Painted cave** · ancient · rare · a point
- *Sight.* Deep inside a cave, far from daylight, the walls are covered with animals painted in red, black and ochre: bulls, horses, deer, and great cats, with the swell of the rock used for their bodies. Outlines of hands are sprayed among them.
- *Lore.* The painters lived in the Dawn and left nothing else. The animals are said to move in torchlight, and they do seem to. Elves who are shown it stay a long time and will not say whether they knew the painters.
- *Placement.* Bedrock carbonate platform. Elevation hills, in a valley with a `river`. Biome temperate.
- *After.* Painted cave (§3.6).

**110. Gorge tombs** · ancient · rare · a hamlet
- *Sight.* The red walls of a narrow gorge are cut into the fronts of palaces: columns, doors and urns, all carved from the living rock, with plain dark rooms behind. Channels and cisterns are cut for the rare rain. The way in is a cleft a mile long.
- *Lore.* A trading people of the Old Realms grew rich here on the caravans and buried its dead in finer houses than it lived in. Then the roads moved. The Saltroad folk know the way in and sell the knowledge by the day.
- *Placement.* Bedrock clastic basin. Elevation hills. Biome hot desert, cold desert or thorn scrub. Goes well with a slot canyon.
- *After.* Rock-cut tombs in a gorge (§3.6); Tomb of Fairel (§3.4).

**111. Cliff houses** · ancient · rare · a point
- *Sight.* Under the overhang of a cliff, halfway up, stands a village of stone rooms and round towers, reached by hand-holds cut in the rock. Pots still stand on its floors.
- *Lore.* Its people left in one season, in the Ashen Years, and took almost nothing. Why they built where every jar of water had to be carried up is told in a dozen ways. Nobody has lived there since, though it would keep out an army.
- *Placement.* Bedrock clastic basin. Elevation hills. Biome woodland and shrubland, cold desert, thorn scrub or cold steppe.
- *After.* Cliff dwellings (§3.6).

**112. Watcher statues** · ancient · rare · a hamlet
- *Sight.* A row of great stone figures, all alike, with long faces and no legs, stands on a platform with their backs to the sea. More lie unfinished in a quarry, and some lie fallen along the road between.
- *Lore.* They watch the land and not the sea, and so what they guard against is inland. The people who carved them cut their last tree to move the last one. Brinefolk leave fish at their feet.
- *Placement.* A coastal hamlet. Bedrock volcanic arc or flood basalt (a soft volcanic stone). Any biome, better a treeless one.
- *After.* Statue rows (§3.6); Seven Heroines (§3.4).

**113. Seated colossi** · ancient · rare · a point
- *Sight.* Two seated figures of stone, each as high as six houses, sit side by side on the plain, with worn faces and their hands on their knees. The temple they sat before is gone. At dawn one of them gives a low note as the sun warms it.
- *Lore.* They are a sorcerer-king and the same sorcerer-king, since he trusted no other at his side. The singing one is asked questions at sunrise. Travellers have cut their names in the feet for a thousand years.
- *Placement.* Elevation flat land, at a navigable `river`. Biome hot desert, thorn scrub, savanna or temperate grassland. An age of the Old Realms.
- *After.* Colossi (§3.6); a crumbling granite king (§3.7).

**114. Great heads** · ancient · rare · a point
- *Sight.* Heads of dark stone taller than a person lie half sunk in the forest floor, with broad faces, flat noses and close helmets. No bodies were ever carved. The stone is not of this country.
- *Lore.* They are portraits, and each is of a different man. The Boughwalkers say they fell from the canopy of an older forest. Whoever moved the stone here had no beasts to pull it.
- *Placement.* Biome tropical rain forest, tropical dry forest or mangrove. Elevation flat land or lowland. On bedrock that is not basalt, with a basalt county within some distance.
- *After.* Colossal heads (§3.6); Obedience (§3.4).

**115. Giant-built wall** · ancient · uncommon · a point
- *Sight.* A wall of boulders, each the size of an ox, fitted without mortar, runs along a hilltop and encloses nothing but grass. A gate of three stones still stands.
- *Lore.* People could not have lifted these, so giants did. The Orcs say their legions did it in a summer, for a sorcerer-king, and were not paid. Shepherds fold their flocks in it.
- *Placement.* Elevation hills. Any land biome. Bedrock that gives large blocks: carbonate platform, granite intrusion, fold belt, crystalline shield.
- *After.* Cyclopean walls (§3.6); a great wall (§3.7).

**116. Round towers** · ancient · uncommon · a hamlet
- *Sight.* Stout round towers of dry stone, with double walls and a stair between them, stand on every other knoll of a district. Most are stumps. One still rises to its full height.
- *Lore.* Each was the strength of one family when there were no kings. Signals are said to have passed from tower to tower across the land in an hour. The builders are called the tower people and nothing more is known.
- *Placement.* Elevation hills or lowland, better near the coast. Biome temperate grassland, woodland and shrubland, cold steppe or tundra edge. Not on unconsolidated cover.
- *After.* Broch, nuraghe (§3.6); Vigil Pylons (§3.4).

**117. Stepped mound** · ancient · rare · a point
- *Sight.* A hill of weathered brick rises in broad steps from a river plain, with a ramp up one side and a flat top. Rain has cut gullies in it. Baked tablets wash out of its sides.
- *Lore.* An Old Realm kept its god, its grain and its accounts on top. The tablets are lists of debts, and some families of the plain say they are still owed. Its bricks are in every wall for a day around.
- *Placement.* Elevation flat land. A navigable `river`. Bedrock unconsolidated cover or clastic basin (brick country). Biome hot desert, thorn scrub, savanna, temperate grassland or tropical dry forest.
- *After.* Ziggurat, platform mounds (§3.6); Golden Ziggurat (§3.2); pyramids (§3.3).

**118. Serpent mound** · ancient · rare · a point
- *Sight.* A low bank of earth winds along a ridge for a quarter of a mile in the shape of a snake, with a coiled tail and an open mouth that holds an oval. It is seen whole only from a height.
- *Lore.* The serpent is swallowing the sun, or an egg, or the moon. It was built in the Dawn over a place where the ground is said to be wrong. Nothing has ever been found inside it.
- *Placement.* Elevation hills or lowland, above a `river`. Biome temperate broadleaf forest, temperate mixed forest or temperate grassland.
- *After.* Effigy mound, geometric earthworks (§3.6).

**119. Stag stones** · ancient · uncommon · a point
- *Sight.* Tall thin slabs stand in the grass beside low cairns, each carved with rows of leaping stags with beaked faces and antlers that sweep back, and with a belt, a knife and a ring.
- *Lore.* Each is a warrior of the first riders, and the stags carry him up. The Grass riders pour milk at the foot when they pass. One stone stands apart with its carving unfinished.
- *Placement.* Biome cold steppe or temperate grassland. Elevation flat land, lowland or hills. Goes well with a barrow field.
- *After.* Deer stones (§3.6).

**120. Stone ship** · ancient · uncommon · a point
- *Sight.* Tall stones stand on a headland in the outline of a long ship, the highest at stem and stern. Inside lies a low grave mound.
- *Lore.* A sea king had it built so that he could sail on a tide that never comes this high. The Northmen launch no boat without a word to it. On one night of the year it is said to be gone.
- *Placement.* A coastal hamlet. Biome boreal forest, temperate mixed forest, temperate grassland or tundra. Elevation lowland or hills.
- *After.* Stone ship, ship burial (§3.6).

**121. Fallen needle** · ancient · rare · a point
- *Sight.* A four-sided shaft of red stone, longer than a ship, lies in the quarry where it was cut, cracked across the middle. Three sides are finished and smooth. The marks of the tools are fresh.
- *Lore.* It was meant for the gate of an Old Realm capital, and the crack ended a reign. The quarry was left on that day, with the wedges still in the rock. Masons come to learn how it was done.
- *Placement.* Bedrock granite intrusion or crystalline shield. Elevation hills or lowland, near a navigable `river` (the stone was to go by water). Any warm biome.
- *After.* Obelisk, stelae field (§3.6); Standing Stone (§3.4).

**122. Underground town** · ancient · rare · a point
- *Sight.* Under a plain of soft pale rock lie rooms on five levels and more: stables, presses, wells and a hall, joined by sloping passages, with round stone doors that roll shut from the inside. Air comes down narrow shafts.
- *Lore.* A whole people sat out the Ashen Years down here, and some are said not to have come up. Farmers find a new room when a cellar floor gives way. A tunnel is said to run to the next town, a day away.
- *Placement.* Bedrock volcanic arc or flood basalt (soft tuff), or carbonate platform. Elevation flat land, lowland or hills. Biome dry: cold steppe, cold desert, woodland and shrubland.
- *After.* Underground city, hypogeum (§3.6); Deep Roads (§3.4).

**123. Drowned town** · ancient · rare · a point
- *Sight.* In clear shallow water off the shore lie streets, the stumps of columns and a harbour wall, grown with weed. At a very low tide the tops of walls stand dry.
- *Lore.* It was a port of the Old Realms, and the sea took it in a day. Divers bring up jars and, now and then, gold. Its bell is heard before a storm.
- *Placement.* An ocean hamlet beside a coastal land hamlet, better at a `harbour`. Any biome without ice.
- *After.* Sunken ruins (§3.6); sunken ruins of Endless Legend (§3.2); ocean monument (§3.3).

**124. Glassed fort** · ancient · rare · a point
- *Sight.* The stone rampart of a hill fort has melted and run together into a black, bubbled glass. No ordinary fire does this.
- *Lore.* A dragon did it, or a sorcerer-king made an example. The Dwarves say it would take a month of the hottest fire they can make. Nothing grows on the wall.
- *Placement.* Elevation hills. Any temperate or cold biome. Bedrock not unconsolidated cover.
- *After.* Vitrified fort (§3.6).

**125. Bog road** · ancient · uncommon · a hamlet
- *Sight.* A walk of split oak planks, black with age, runs straight across a bog for a mile, a hand below the moss. Beside it the peat cutters find things laid down with care: an axe of green stone, a wheel, a braided rope, and sometimes a body.
- *Lore.* The dead of the bog are whole, with their hair and their last meal, and each was killed three ways. The road was built in one year of the Dawn and used for ten. The Bitterbloods say a bog keeps what it is given and should be given little.
- *Placement.* Elevation flat land or lowland, wet. Biome boreal forest, temperate mixed forest, temperate rain forest or tundra. A hamlet with fuel whose variant is peat.
- *After.* Bog trackway, bog bodies (§3.6); Mere of Dead Men (§3.4).

**126. Flint pits** · ancient · uncommon · a hamlet
- *Sight.* A heath is dimpled with hundreds of round hollows, each the mouth of a filled shaft. Below, low galleries follow a seam of black flint, and picks of antler lie where they were dropped.
- *Lore.* The first miners worked here in the Dawn, before metal. Dwarves visit as others visit a grandmother's house. The hollows are named after a god nobody worships.
- *Placement.* Bedrock carbonate platform (it gives chalk and flint). Elevation lowland or hills. Biome temperate grassland or temperate forest.
- *After.* Ancient mines (§3.6).

**127. Old Realm bridge** · ancient · uncommon · a point
- *Sight.* A bridge of fitted stone crosses a river in one high arch, or in a dozen low ones, on a road that no longer leads anywhere. Grass grows on its deck. Its paving shows ruts cut by wheels.
- *Lore.* The sorcerer-kings built it, and it has needed no mason since. A toll was last taken on it in the Ashen Years. To take a stone from it is still a crime in most kingdoms, by a law nobody remembers passing.
- *Placement.* A `river` hamlet in a flat land, lowland or hills county. Any biome. Open: whether it lies on the travel network, and whether a road should use it (§6).
- *After.* Ancient roads (§3.6); Shrine and bridge (§3.4).

**128. Water tunnels** · ancient · uncommon · a hamlet
- *Sight.* A line of low rings of earth, like molehills of a giant, runs for miles across the desert from the foot of the hills. Each is the mouth of a shaft. Far below, cold water runs in a tunnel to a walled garden.
- *Lore.* The tunnel is older than the village it feeds, and the right to clean it passes from father to son. Its diggers are said to have been blind, by choice. A dry tunnel means a village that will be gone in a year.
- *Placement.* Biome hot desert or cold desert, in a flat land or lowland county that borders a hills or mountains county. No `river`.
- *After.* Qanat (§3.6); Oasis (§3.2).

**129. Stone labyrinth** · ancient · rare · a point
- *Sight.* On a bare islet or a headland, rows of fist-sized stones are laid in a spiral path that winds in to a small cairn and out again. Moss has grown over the stones. There are a dozen such spirals close together.
- *Lore.* It is a trap for the souls of the drowned, to keep them from walking home. Fishers walk one before the season. To step across the rows is to carry something out with you.
- *Placement.* A coastal hamlet. Biome tundra, boreal forest or temperate mixed forest.
- *After.* Stone labyrinths, turf maze (§3.6); Lomei Labyrinth, labyrinth of Dwarf Fortress (§3.4, §3.3).

**130. Great bones** · ancient · rare · a point
- *Sight.* The ribs of a beast stand out of a hillside like the frame of a hall, each longer than a mast, and a skull with teeth like swords lies lower down. They are stone now.
- *Lore.* It is a dragon of the Dawn, and the hill is what it was guarding. Halflings are said to have dined between the ribs. The Dwarves admit that the stone was bone once, and that is all they will admit.
- *Placement.* Bedrock clastic basin. Elevation lowland or hills. Biome dry or open, where rock is bare: cold desert, hot desert, cold steppe, thorn scrub. A natural home of the arcane material dragonbone where the Supernatural power is above zero.
- *After.* Fossil bones as monsters (§3.6); great skeletons, Ancient Skeleton, Bonestrewn Crest (§3.4); a graveyard of dragons (§3.7).

**131. Stone trees** · ancient · rare · a hamlet
- *Sight.* Logs of stone lie on a bare painted plain, whole trunks with bark and rings, broken into drums as if sawn. Inside they are red, yellow and violet crystal.
- *Lore.* A forest stood here that was cursed, or blessed, to last. The Elves grieve over it and the Dwarves admire it, and the two have nearly come to blows. Its stone is cut for table tops for the rich.
- *Placement.* Bedrock clastic basin, better beside a county on volcanic arc (the ash gave the silica). Biome hot desert, cold desert, cold steppe or thorn scrub.
- *After.* Petrified forest (§3.5).

**132. Giant tracks** · ancient · uncommon · a point
- *Sight.* A slab of rock, tilted or flat, carries a line of three-toed footprints, each as long as a person's arm, that run across it and under the hill. A second, smaller line runs beside the first.
- *Lore.* A dragon walked here when the stone was mud, with its young. Hunters set their own foot in a print for luck. Where the trail goes under the hill, people have dug, and stopped.
- *Placement.* Bedrock clastic basin or carbonate platform. At a `river` or the coast, where rock is laid bare. Any biome.
- *After.* Trackways (§3.5).

**133. Frozen herd** · ancient · rare · a point
- *Sight.* In a river bank of frozen earth stand great hairy beasts with curved tusks, whole, with their hide on, as if they had lain down yesterday. Each thaw shows a little more.
- *Lore.* They are the herds of the Dawn, kept in the ground for a day of need. The Hoarkin know their meat and will not eat it. Tusk hunters come from the south and pay the river people to forget where.
- *Placement.* Biome tundra, or boreal forest at its cold end. A `river`. Elevation flat land or lowland. A hamlet with furs and ivory. The lore of the tundra already names the frozen dead of the Dawn.
- *After.* Thaw pit (§3.5); Icebound Behemoth (§3.2).

**134. Root bridges** · ancient · rare · a point
- *Sight.* Across a gorge in wet forest hang bridges that were grown: the living roots of fig trees, trained across on a frame generations ago and now as thick as a thigh, with a floor of flat stones. One is two bridges, one above the other.
- *Lore.* A bridge is begun by a grandmother for her grandchildren's use. The oldest are older than any tale of the villages they join. The Boughwalkers say that this is the only honest way to build.
- *Placement.* Biome tropical rain forest. Elevation hills or mountains. A `river`.
- *After.* Living root bridges (§3.6).

**135. Sand-buried city** · ancient · rare · a hamlet
- *Sight.* After a storm the tops of walls, a row of dead poplars and the frames of doors stand out of the dunes. Paper, cloth and wood lie as they were left, dry and whole. The next storm covers it again.
- *Lore.* It was a city of the Old Realms on a river that changed its bed. The sand keeps what it takes better than any vault. Caravans tell of it, and few can find it twice.
- *Placement.* Biome cold desert or hot desert. Elevation flat land or lowland. Better where a river of a neighbouring hamlet ends. The lore of the cold desert already names it.
- *After.* Buried under dunes (§3.7); Anauroch (§3.4); trail ruins, desert pyramid (§3.3).

### 4.10 Magical wonders

A minority, as the user ruled. Each needs a Supernatural power above zero, which leaves nine tenths of the map without them, and most ask for more. They are written to seem natural: a thing of the land that is as it is, with no one working it.

**136. Floating rocks** · magical · legendary · a hamlet
- *Sight.* Above a highland valley hang islands of rock, from the size of a hut to the size of a field, still in the air, with grass and small trees on top and bare stone tapering below. Water runs off some of them and turns to mist before it lands.
- *Lore.* The sorcerer-kings are blamed, as for most things. Birds nest there that nest nowhere else, and their eggs are worth a year's wage. The rocks drift a little in a century, and maps mark where they stood.
- *Placement.* Supernatural power 1 (the field at 90 and up). Elevation mountains or hills. Any biome.
- *After.* Sky Islands (§3.4); floating islands of Terraria (§3.3); a floating palace (§3.7).

**137. Great tree** · magical · legendary · several hamlets
- *Sight.* A single tree stands over the forest as a mountain stands over hills. Its crown is in the cloud, and its lowest boughs carry woods of their own. It is seen from the next kingdom.
- *Lore.* It was the first tree, and all others are its seedlings. The Elves hold their oldest councils at its foot and admit no stranger past the roots. A leaf of it does not wither, and one is carried by every ruler who can get it.
- *Placement.* Supernatural power 1. Biome temperate broadleaf forest, temperate rain forest or tropical rain forest. Elevation lowland or hills. A natural home of the arcane material elderwood.
- *After.* Erdtree, World Trees, Ash Lake (§3.4); World Tree, Golden Tree (§3.2).

**138. Glowcap deep** · magical · rare · a point
- *Sight.* A cavern the size of a valley is lit from end to end by mushrooms as tall as trees, with caps that glow blue and green. A river runs through it, and pale fish follow the light.
- *Lore.* The Lanternkin say their ancestors found such a place in a famine of the Dawn and came out changed. It is always evening there. What grows in it does not grow in the sun.
- *Placement.* Supernatural power above a half. Bedrock carbonate platform. Elevation hills or mountains. A natural home of the arcane material glowcap fungi.
- *After.* Blackreach, Underdark, Araumycos (§3.4); ancient city (§3.3).

**139. Sorcerer's waste** · magical · rare · several hamlets
- *Sight.* The ground for miles is fused to a grey-green glass, cracked into plates, with the stumps of towers standing out of it. Nothing grows. On hot days the air above it shows things that are not there.
- *Lore.* An Old Realm ended here in an afternoon, by its own king's hand or by his rival's. People who cross it dream the same dream. The Gnomes who made the instruments of the sorcerer-kings do not discuss it.
- *Placement.* Supernatural power above a half. Biome hot desert, cold desert or thorn scrub. Elevation flat land or lowland.
- *After.* High Moor, Anauroch, Swamp of Aeonia, Western Approach, Venge (§3.4); arcane blight (§3.7).

**140. Standing storm** · magical · rare · a hamlet
- *Sight.* One cloud stands over a plateau and does not move, black at the base and lit from inside. It has rained and thundered there for as long as there are records, while the land around lies in sun.
- *Lore.* Something on the plateau is guarded, or is being punished. Those who went up tell of stone pillars and a ring of statues. Farmers downwind have never known a drought and pay for it in lightning.
- *Placement.* Supernatural power above a half. Elevation hills or mountains. A hamlet higher than its neighbours by the height map.
- *After.* Thundra Plateau, Dragonbarrow, Ukaizo (§3.4); odd weather (§3.7).

**141. Stone army** · magical · rare · a hamlet
- *Sight.* A field is full of soldiers of stone, life-size, each different, caught in the middle of a step, with their banners and their horses. Weather has worn the faces of those at the edge.
- *Lore.* They marched for a sorcerer-king against another and were stopped between one breath and the next. Orcs of the old legions know the regiment by its shields and salute it. The tale that they will finish their march is told to children.
- *Placement.* Supernatural power above zero. Biome temperate grassland, cold steppe, savanna or thorn scrub. Elevation flat land or lowland.
- *After.* A field of petrified soldiers (§3.7); spire field (entry 6) tells the same tale of plain rock.

**142. Humming stone** · magical · uncommon · a point
- *Sight.* A single smooth pillar of dark stone, taller than a house and of no rock of the country, stands in a clearing. A hand laid on it feels a hum, and at certain hours the hum can be heard.
- *Lore.* It was set here to hold something down or to call something in. Animals will not graze near it. Whoever sleeps against it wakes with a skill he did not have and a debt he does not know.
- *Placement.* Supernatural power above zero. Any land biome and elevation. The repeated type among the magical wonders: a kingdom may hold several.
- *After.* Standing Stones, Places of Power, Healing Springs, Ley line (§3.4); Stasis Pillar, Wizard Stone, node (§3.2); a humming monolith (§3.7).

**143. Rising falls** · magical · legendary · a point
- *Sight.* At the foot of a cliff a river leaves its bed and climbs the rock face in a white sheet, to run on from the top. Spray falls upward around it. Fish go up with it.
- *Lore.* The river was once ordered to turn back and obeyed as far as it could. A boat has ridden it, once. The water from the top is said to lighten what it wets.
- *Placement.* Supernatural power 1. The same as the great falls or the ribbon fall.
- *After.* Cascade Falls (§3.2); Spring of Power (§3.4).

**144. Moon pool** · magical · rare · a point
- *Sight.* A still round pool in a hollow shows the night sky by day, with stars that are not the stars above it. At the full moon it is as bright as a lamp.
- *Lore.* It is a window that was left open. Seers read from it and age quickly. Pearls taken from its mussels shine in the dark.
- *Placement.* Supernatural power above a half. A forest biome or tundra. Any elevation but ocean. Not on a river. A natural home of the arcane material moonpearls.
- *After.* Moonwells, Siofra River, Satori Mountain (§3.4); Hidden Wellspring (§3.2).

**145. Crystal waste** · magical · rare · several hamlets
- *Sight.* In the cold barrens the ground bristles with clear and pale-blue crystal: spikes the height of a person, plates like standing glass and whole hills that ring in the wind. The sun on it blinds. A pale flower grows in the lee of the largest.
- *Lore.* It is a winter that set hard and never thawed. The Hoarkin say it sings them to sleep in autumn. Crystal cut from it stays cold in the hand for a year.
- *Placement.* Supernatural power above a half. Biome tundra or ice and snow. Any elevation. A hamlet with crystal. A natural home of the arcane material frost-lotus. This is the user's Crystal biome as a wonder.
- *After.* Adra pillars, Faerzress (§3.4); Crystal Forest, Earthspine (§3.2); the user's note names Crystal.

**146. Sleeping giant** · magical · rare · a hamlet
- *Sight.* A long hill has the plain shape of a person lying on one side: a shoulder, a hip, a bent knee, and a rock face with a brow and a closed eye. Trees grow on it as on any hill. In a hard frost, mist leaves the rock at the mouth in slow puffs.
- *Lore.* It lay down to rest in the Dawn. Nobody quarries there, and the villages around keep their feasts quiet. It has turned over once, and the river still runs in the bed it made.
- *Placement.* Supernatural power above zero. Elevation hills. Any biome.
- *After.* Titans, Bionis (§3.4); Giant's Throne (§3.2); a sleeping giant (§3.7).

**147. Ever-autumn wood** · magical · rare · a hamlet
- *Sight.* The leaves of one wood are red and gold in every month of the year. They fall and are replaced, and the floor is deep in them. The woods around it keep the seasons.
- *Lore.* A year stopped here to wait for someone. The Amberbloods come to it near their end. Nothing born in the wood grows old inside it, and nothing can stay.
- *Placement.* Supernatural power above a half. Biome temperate broadleaf forest or temperate mixed forest.
- *After.* Sky Islands with their yellow-leaved trees, Lost Woods (§3.4).

**148. Silent vale** · magical · rare · a hamlet
- *Sight.* In one valley there is no sound. A stream runs without a noise, a shout does not leave the mouth, and birds fly over it and not into it. A step past its edge the world is loud again.
- *Lore.* Something was said here that must not be repeated, and the valley sees to it. Monks of several beliefs have houses at its edge. Deals made inside it are made by hand and are held to be the most binding.
- *Placement.* Supernatural power above a half. Elevation hills or mountains. Any biome.
- *After.* A silence, voices with no speaker (§3.7); Thyphlo Ruins, Fog Islands (§3.4).

**149. Ship on the mountain** · magical · legendary · a point
- *Sight.* The hull of a great ship lies on a mountain shoulder, far above any water, with its keel in the heather and its ribs open to the sky. The timber is of no tree that grows within a month's journey.
- *Lore.* There was a flood, or the ship sailed on something that was not water. Shipwrights climb to it to take its lines. Every people of the sea has a tale of the crew, and no two agree.
- *Placement.* Supernatural power above a half. Elevation mountains. A landlocked kingdom is best. Any biome.
- *After.* A ship wrecked far from water (§3.7); shipwreck (§3.3); The Eye (§3.4).

**150. Titan's ribs** · magical · legendary · several hamlets
- *Sight.* Arches of bone, each higher than a tower, stand in a row for miles across the land, bleached white, with a road running between them. A village is built inside the skull at one end.
- *Lore.* No beast of this size could have walked, so it did not walk: it fell, or it swam when the land was sea. Its bone does not rot and is worked like ivory. The Dwarves call the row a mountain range that failed.
- *Placement.* Supernatural power 1. Biome hot desert, cold desert, cold steppe, tundra or savanna: open land. Elevation flat land or lowland. A natural home of the arcane material dragonbone.
- *After.* Great skeletons, Skar, Rotten Vale, Bonefields, Leviathan Coast (§3.4); Ancient Dragon Hoard (§3.2).

---

## 5. Index

The numbers are the entries of §4. An entry stands under every biome its placement names. This is my reading of my own placements and has not been run against a generated world.

### 5.1 By biome

| Biome | Entries |
|---|---|
| Ice & snow | 74, 75, 77, 79, 80, 81, 83, 86, 145 |
| Tundra | 18, 39, 70, 74, 76, 77, 78, 79, 81, 83, 100, 116, 120, 125, 129, 133, 144, 145, 150 |
| Cold steppe | 6, 9, 39, 52, 70, 100, 101, 104, 111, 119, 122, 130, 131, 141, 150 |
| Boreal forest | 18, 29, 39, 44, 52, 53, 78, 79, 83, 120, 125, 129, 133 |
| Cold desert | 5, 6, 9, 10, 33, 58, 63, 64, 65, 66, 67, 69, 70, 72, 73, 86, 107, 110, 111, 122, 128, 130, 131, 135, 139, 150 |
| Temperate grassland | 14, 57, 59, 100, 101, 103, 104, 105, 106, 113, 116, 117, 118, 119, 120, 126, 141 |
| Woodland & shrubland | 6, 14, 28, 54, 100, 101, 106, 111, 116, 122 |
| Temperate mixed forest | 18, 50, 52, 53, 56, 118, 120, 125, 129, 147 |
| Temperate broadleaf forest | 1, 2, 4, 43, 53, 56, 109, 118, 137, 147 |
| Temperate rain forest | 4, 29, 39, 43, 47, 50, 125, 137 |
| Hot desert | 5, 7, 9, 10, 32, 33, 34, 58, 63, 64, 65, 66, 67, 69, 70, 72, 73, 86, 107, 110, 113, 117, 128, 130, 131, 135, 139, 150 |
| Thorn scrub | 5, 7, 9, 10, 14, 32, 34, 54, 59, 61, 62, 65, 70, 84, 110, 111, 113, 117, 130, 131, 139, 141 |
| Savanna | 3, 7, 13, 14, 28, 32, 34, 57, 59, 61, 62, 84, 100, 104, 113, 117, 141, 150 |
| Tropical dry forest | 1, 2, 3, 13, 28, 36, 47, 61, 62, 114, 117 |
| Tropical rain forest | 1, 2, 3, 4, 13, 28, 36, 43, 47, 56, 114, 134, 137 |
| Mangrove | 30, 60, 114 |
| Volcano, and beside one | 93, 94, 97; beside: 37, 46, 81, 90, 91 |
| Ocean hamlets | 26, 27, 31, 75, 123 |
| Any biome: placed by rock, water or height | 8, 11, 12, 15, 16, 17, 19, 20, 21, 22, 23, 24, 25, 35, 38, 40, 41, 42, 44, 45, 46, 48, 49, 51, 55, 68, 71, 82, 85, 87, 88, 89, 90, 91, 92, 95, 96, 98, 99, 102, 108, 112, 115, 121, 124, 127, 132, 136, 138, 140, 142, 143, 146, 148, 149 |

The deserts have the most, the mangrove and the ice the fewest. The real world is the cause: dry land keeps its shapes bare and lasting, and its types are well documented. If every biome is to have its share, the mangrove, the ice and the boreal forest need more entries.

### 5.2 By bedrock

| Bedrock | Entries that name it |
|---|---|
| Carbonate platform | 1, 2, 10, 11, 13, 17, 21, 23, 27, 28, 37, 38, 41, 42, 43, 44, 45, 47, 48, 54, 105, 106, 109, 115, 122, 126, 132, 138 |
| Clastic basin | 3, 4, 5, 6, 7, 9, 10, 11, 16, 21, 23, 33, 40, 49, 63, 65, 66, 68, 69, 72, 92, 98, 99, 108, 110, 111, 117, 130, 131, 132 |
| Granite intrusion, crystalline shield | 3, 7, 8, 14, 18, 42, 101, 108, 115, 121 |
| Volcanic arc, flood basalt | 12, 21, 22, 23, 34, 37, 42, 44, 46, 81, 90, 91, 92, 93, 95, 96, 97, 108, 112, 122 |
| Fold belt, ophiolite | 72, 98, 115 |
| Unconsolidated cover | 40, 63, 69, 105, 117 |

Carbonate platform and clastic basin carry more than half of the rock-bound wonders, as limestone and sandstone do in the real world. Fold belt and ophiolite have almost none: a gap.

### 5.3 By kind, rarity and scale

| | Common | Uncommon | Rare | Legendary | Total |
|---|---|---|---|---|---|
| Natural | 2 | 44 | 49 | 4 | 99 |
| Ancient | 2 | 11 | 23 | 0 | 36 |
| Magical | 0 | 1 | 9 | 5 | 15 |
| Total | 4 | 56 | 81 | 9 | 150 |

By scale: 86 are a point, 47 a hamlet and 17 several hamlets.

---

## 6. Open questions for the user

Decided by the user on 2026-12-12 and not open: some magical wonders are wanted, as a minority, each wonder marked natural, ancient or magical; and a wonder is a new concept of the domain model and not a Prospect. Nothing else is decided. The readme decides the domain model, and it does not have the concept yet.

**The concept**

1. What is a wonder in the model: one entity with a type from a list of the reference data (a `Wonder` with a `WonderType`, as a hamlet has a `Biome`), or something lighter? The type would hold the name, the kind, the description and the lore, as a biome does.
2. Is a wonder of several hamlets one entity that names its hamlets, and may it cross a county or a kingdom border? A fjord, a great gorge and a row of white cliffs do not stop at one.
3. Its identity: the hamlet it stands in (then at most one per hamlet), or its kingdom and a slot index, as a settlement has?
4. Does a hamlet hold at most one wonder? May a wonder stand in an ocean hamlet (five entries ask for it)?

**The relation to Prospects, settlements and routes** (left open by the ruling)

5. Does a wonder keep clear of Prospects, or may a hamlet hold both? Some wonders want people near them (the chalk figure is kept by a village, the tide island draws a shrine) and some want none (the giant grove, the moonbow).
6. Does a wonder draw a settlement or a route: a village at the geyser basin, a road to the great falls, a faction of the type Belief or Magic with its seat near one? Or does it only repel: a Prospect score lowered on a sorcerer's waste?
7. Which is placed first? If wonders come before the Prospects they can shape them; if after, they can only fit around them. Civilization V places player starts, then wonders, then city-states [CF-476856].
8. Is an Old Realm bridge part of the travel network, and may a road use it?

**The count and the placing**

9. How many per kingdom: a fixed count, a count by the land (as the Prospects on show follow the scores), or a chance per hamlet or per grid square that leaves some kingdoms without any? The world is unbounded, so a rarity of "one per world" cannot exist: the rarest step can only be a very low chance.
10. A grid of attempts (the Minecraft scheme) or the best-scored hamlets of a kingdom (the scheme of the Prospects for cities and towns)? The first needs no neighbour; the second gives a count that can be promised.
11. How far apart, and is the spacing between all wonders or between wonders of one kind or one type? Two stone rings a day apart are fine; two lone peaks are not.
12. Should every biome and every bedrock have a fair share (§5 shows they do not), and should a kingdom be barred from holding two of one type?
13. In which kingdom generation stage? The rock-bound and biome-bound wonders can be placed when a kingdom is Detailed, on the estimated form. Those that read the height (lone peak, falls, spectre ridge, wind gate, standing storm) need the Elevated stage. Those that want to relate to Prospects need Planned.

**The shape of the land**

14. Does a wonder change the map, or is it only told? A great gorge, great falls and a table mountain ask for a change of the height map or of a river profile, and the height map is built from the rivers. A fjord asks for a new shape of coast. If a wonder is only a marker with a text, none of this is needed, and a picture carries the rest.
15. Five entries are water bodies that the lake rule forbids where they stand: the crater lake in a mountains county, the pink lake, the soda lake and the lakes of the star dunes in deserts, the sinkhole wells in a river-poor flat county. Are they wonders with water of their own, outside the lakes of the map?
16. The Volcano is a biome today, one hamlet, about one in nine kingdoms. Is it itself a wonder, does it stay a biome that some wonders hang on (the fire lake, the smoking ground, the glass flow), or both? The user's note asks for more volcanoes and names geysers as a biome.
17. The user's note names Crystal and Flatland caves as possible new biomes. The catalogue has them as wonders (the crystal waste, the sinkhole wells). Which is meant?

**What a wonder gives**

18. Does a wonder have an effect in play, or is it a sight only? The games give yields and unit effects (§2.1), a gift per repeated type (§2.4) or nothing but a name (Humankind's landmarks, Old World). Nothing of phase 2 is in the model.
19. Does a wonder give resources to its hamlet? Several entries are written as the natural home of a resource the map already has (salt at the mirror flat, tar at the tar pits, obsidian at the glass flow), and seven as the home of an arcane material (star metal at the sky crater, dragonbone at the great bones). Does the wonder follow the resource, or the resource the wonder?
20. Does a wonder have flora and fauna of its own (the birds of the bird cliffs, the pale beasts of the white dunes)?
21. Is finding a wonder a thing of play (a discoverer, a journal), and are some hidden until found, as the Pathfinder table splits landmarks from secrets [PF2-HEX]? That is played data and comes with phase 2.

**The magical and the ancient**

22. How large is the minority? The catalogue has 15 magical of 150, all bound to the Supernatural power, so nine tenths of the map has none. Is that the wanted share, and should some magical wonders be allowed where the field is low?
23. May the magical wonders look less natural than these: built things that still work, gates, towers? The catalogue keeps to things of the land.
24. Is an ancient wonder only a sight, or a place with an inside (a tomb to enter, a town under the ground)? The second leads to dungeons, which nothing has decided.
25. The ancient entries hang on the four ages of `races-basis.md`. Should a wonder carry its age as data, and should the races of its kingdom decide which people tells of it? A stone ship fits a kingdom with Northmen and is odd in one without a coast people.
26. Are the remains of the named races wanted (an abandoned hold of the Dwarves, a legion fort of the Orcs, a garden of the Elves gone wild)? The catalogue has none: every ancient entry is of a forgotten people.

**Names, texts and pictures**

27. What names an instance: the name generator of the lead race of the kingdom, a list per type, or a pattern from the type and a nearby settlement? Humankind uses lists of real names [HK-LM], Age of Wonders 4 a list per type [AOW-MAP], Caves of Qud its generated history [GB17].
28. Are the descriptions and the lore of the catalogue to become the `Description` and the `Lore` of the type, as for a biome, and does an instance get authored text of its own from an LLM, as a settlement will?
29. Does every wonder type need an icon? The icon rules hold for five lists today, and "no two icons show the same object" would have to hold against 150 more.
30. Should the lore keep its mentions of races? They are my reading of the races and add facts that `races-basis.md` does not have.

---

## 7. What could not be verified or reached

**Not reached.** See also the fetch notes at the head.

- `civilization.fandom.com`: 402 to the fetch tool. Only its list for Civilization VI was read, through the browser. No Civilopedia text was read from a first-party source.
- The Firaxis data and script files of the three Civilization games: not online.
- `game8.co`, `sportskeeda.com`, `deltiasgaming.com`, `civ7.wiki.fextralife.com`: refused or missing, so Civilization VII rests on two guides, one weak blog and the patch notes.
- `wiki.hoodedhorse.com`: bot check. Old World rests on a community reference and one post of the developer; Endless Legend 2 and Against the Storm are not covered.
- `humankind.wiki.gg`, `valheim.wiki.gg`, `pillarsofeternity.wiki.gg`, `kenshi.wiki.gg`: 401.
- `www.zeldadungeon.net`: 403. `gothic.fandom.com`: every page tried was missing, so Gothic rests on Wikipedia.
- D&D Beyond redirects the Dungeon Master's Guide to its shop. `campaignwiki.org` (Hex Describe) and `www.basicfantasy.org` refused. The PDF of Wilderness Hexplore was downloaded and could not be read.
- US Geological Survey pages timed out; three pages of the US National Park Service were missing.
- Not looked at: Songs of Syx, Heroes of Might and Magic, Total War: Warhammer, Northgard, No Man's Sky, Final Fantasy, Hollow Knight. The brief named Songs of Syx.

**Marked in the text.**

- From memory, **[unverified]**: the entries of the two tables of the Dungeon Master's Guide; the giant mushrooms of Morrowind; the false night sky of the Siofra River; the whale graveyard of The Witcher 3; the stone circles of Gothic; the glowing bay and the cliff-face tombs of Lycia; every example marked "(mem)" in §3.5; that the map sizes of Civilization VI other than huge have 2 to 6 wonders.
- **[partially verified]**: the rows of §3.4 from UESP, Fandom and Zelda Wiki rest on the lead of each article; the minimum of 8 hexes between wonders in Civilization VI; the structure of Worlds Without Number.
- The placement rules of Civilization V are Unciv's, a reimplementation. Its authors mark two of them (the reef, the coastal rock) as guesses [U-KT].
- The tile counts of Civilization VII come from one weak source and conflict with a search excerpt of another.
- Conflict left open: the number of wonders per map in Civilization VI (7 on a huge map by the map file, "continents plus one" by two guides).
- Entry 62 (termite city) has no source at all.

**Not checked against the repo.** The variants I name in placements (obsidian as a variant of stone, peat and coal of fuel, sulphur of reagents, gypsum) are read from Appendix F of `map-generation.md`, which says what a bedrock gives. I did not check them against the variant lists of Appendix D. The frequency of each placement was not measured on a generated world: some entries may fit thousands of hamlets and some none.

---

## 8. Sources

Read on 2026-12-12 by the four research passes. "Community wiki" means a wiki kept by players, not by the publisher.

**Address patterns**

| Key | Address | Kind |
|---|---|---|
| `W:X` | `https://en.wikipedia.org/wiki/X` | Encyclopedia, used as a pointer |
| `U:N` | `https://whc.unesco.org/en/list/N` | UNESCO World Heritage Centre, the page of a property |
| `UESP X` | `https://en.uesp.net/wiki/X` | Community wiki, well kept; read through the browser |
| `ZW X` | `https://zeldawiki.wiki/wiki/X` | Community wiki; read through the browser |
| `ER X` | `https://eldenring.wiki.gg/wiki/X` | Community wiki |
| `BG3 X` | `https://bg3.wiki/wiki/X` | Community wiki |
| `F:name X` | `https://name.fandom.com/wiki/X` (witcher, dragonage, forgottenrealms, pillarsofeternity, kenshi, outward, dragonsdogma, divinity, darksouls, wowpedia, xenoblade, monsterhunter, subnautica) | Community wikis on Fandom; those of Pillars of Eternity and Outward carry the label "Official Wiki". Read through the browser |
| `FX-W3 X`, `FX-ER X`, `FX-DOS2 X` | `https://thewitcher3.wiki.fextralife.com/X`, `https://eldenring.wiki.fextralife.com/X`, `https://divinityoriginalsin2.wiki.fextralife.com/X` | Community wikis, thinner |

**Civilization**

- [U-JSON] Unciv, `Terrains.json` of the rule set "Civ V - Gods & Kings". https://raw.githubusercontent.com/yairm210/Unciv/master/android/assets/jsons/Civ%20V%20-%20Gods%20%26%20Kings/Terrains.json
- [U-KT] Unciv, `NaturalWonderGenerator.kt`. https://raw.githubusercontent.com/yairm210/Unciv/master/core/src/com/unciv/logic/map/mapgenerator/NaturalWonderGenerator.kt
- [WOS5] Well of Souls, Civilization V terrain. https://well-of-souls.com/civ/civ5_terrain.html
- [CF-469115] CivFanatics forum, "Easy way to add more natural wonders". https://forums.civfanatics.com/threads/easy-way-to-add-more-natural-wonders.469115
- [CF-476856] CivFanatics forum, "Natural wonder frequency". https://forums.civfanatics.com/threads/natural-wonder-frequency.476856/latest
- [CF-508236] CivFanatics forum, "Help with natural wonders terrain features file". https://forums.civfanatics.com/threads/help-with-natural-wonders-terrain-features-file.508236
- [X6] CivFanatics forum, "Terrain requirements for natural wonders from XML files". https://forums.civfanatics.com/threads/terrain-requirements-for-natural-wonders-from-xml-files.643037
- [WB6] CivFanatics forum, "Natural wonders in World Builder". https://forums.civfanatics.com/threads/natural-wonders-in-world-builder.612696
- [CF-682501] CivFanatics forum, "More natural wonders" (quotes `NaturalWonderGenerator.lua` and `Maps.xml`). https://forums.civfanatics.com/threads/more-natural-wonders.682501/latest
- [CF-627781] CivFanatics forum, "Problem with huge maps natural wonder selection". https://forums.civfanatics.com/threads/1-0-0-194-problem-with-huge-maps-natural-wonder-selection.627781/
- [GR6] Game Rant, Civilization VI natural wonders guide. https://gamerant.com/civ-6-natural-wonders-guide/
- [BBG] Civ6 BBG reference, natural wonders of the base game (the in-game descriptions). https://civ6bbg.github.io/en_US/natural_wonder_base_game.html
- [CP6] civilopedia.net, per-wonder pages. https://www.civilopedia.net/gathering-storm/features/feature_barrier_reef
- [FW-CIV6] Civilization Wiki (Fandom, community wiki), "Natural wonder (Civ6)". https://civilization.fandom.com/wiki/Natural_wonder_(Civ6)
- [GX7] Gameranx, all natural wonders of Civilization VII. https://gameranx.com/features/id/529321/article/civilization-7-all-natural-wonders-and-bonuses/
- [TS7] TechnoSports, Civilization VII natural wonders (weak). https://technosports.co.in/civilization-7-natural-wonders-earths-marvels/?amp=1
- [M7] Method, all natural wonders in Civilization VII. https://www.method.gg/civ-7/all-natural-wonders-in-civilization-7-stats-bonuses-more
- [P110] 2K, Civilization VII update 1.1.0 (official). https://civilization.2k.com/civ-vii/game-update-notes/2025-mar-04-patch-1-1-0/
- [P111] 2K, Civilization VII update 1.1.1 (official). https://civilization.2k.com/civ-vii/game-update-notes/2025-mar-25-patch-1-1-1/
- [CIV7-EARTH] 2K, game guide, the Earth map (official). https://civilization.2k.com/civ-vii/game-guide/gameplay/earth-map/
- [CF-696291] CivFanatics forum, "Natural wonder spawn fixes". https://forums.civfanatics.com/threads/natural-wonder-spawn-fixes.696291/latest
- [CF-698397] CivFanatics forum, "Mod for crowded maps found". https://forums.civfanatics.com/threads/mod-for-crowded-maps-found.698397/
- [CF-695705] CivFanatics forum, "How do I delete a natural wonder". https://forums.civfanatics.com/threads/how-do-i-delete-a-natural-wonder.695705

**Other strategy, simulation and sandbox games**

- [HK-NW] Humankind Wiki (Fandom), "Natural Wonder" and per-wonder pages. https://humankind.fandom.com/wiki/Natural_Wonder
- [HK-LM] Humankind Wiki (Fandom), "Landmark". https://humankind.fandom.com/wiki/Landmark
- [HK-BOL] Amplitude Studios, the Bolivar update (official). https://community.amplitude-studios.com/amplitudestudios/humankind/blogs/820-bolivar-update-and-cultures-of-latin-america-available-now
- [AOW-MAP] Age of Wonders 4 Wiki (Paradox, official wiki), "Map". https://aow4.paradoxwikis.com/Map
- [AOW-DD9] Paradox Interactive, Age of Wonders 4 dev diary 9 (official). https://www.paradoxinteractive.com/games/age-of-wonders-4/news/age-of-wonders-4-dev-diary-9
- [EL-ANOM] Endless Legend Wiki (wiki.gg), "Anomalies". https://endlesslegend.wiki.gg/wiki/Anomalies
- [EL-RUINS] Endless Legend Wiki (wiki.gg), "Ruins". https://endlesslegend.wiki.gg/wiki/Ruins
- [OW-TERR] Old World reference (community), terrain. https://alcaras.github.io/owreference/terrain
- [OW-UPD1] Mohawk Games, Old World update 1 (official). https://mohawkgames.com/?p=2302
- [MOM-EZ] Master of Magic Wiki (Fandom), "Encounter Zone", "Node", "Tower of Wizardry". https://masterofmagic.fandom.com/wiki/Encounter_Zone
- [DF-WG] [DF-AWG] [DF-REG] [DF-SUR] [DF-SITE] [DF-LANG] [DF-VOLC] [DF-CAVE] [DF-LAIR] [DF-SHRINE] [DF-LAB] [DF-VAULT] [DF-TOMB] [DF-RUINS] Dwarf Fortress Wiki (community): World_generation, Advanced_world_generation, Region, Surroundings, Site, Language, Volcano, Cave, Lair, Shrine_(megabeast), Labyrinth, Vault, Tomb, Ruins. https://dwarffortresswiki.org/index.php/World_generation
- [QUD-WM] [QUD-HS] [QUD-VIL] [QUD-LAIR] Caves of Qud Wiki (official wiki): World_map, Historic_site, Village, Lair. https://wiki.cavesofqud.com/wiki/Historic_site
- [GB17] Grinblat, J. and Bucklew, C. B., "Subverting historical cause and effect: generation of mythic biographies in Caves of Qud", 2017. https://pcgworkshop.com/archive/grinblat2017subverting.pdf
- [MC-SET] Minecraft Wiki (community), "Structure set". https://minecraft.wiki/w/Structure_set
- [MC-STRUCT] Minecraft Wiki (community), "Structure" (its last part was not read). https://minecraft.wiki/w/Structure
- [VH-POI] Valheim Wiki (Fandom), "Point of interest". https://valheim.fandom.com/wiki/Point_of_interest
- [TR-PYR] [TR-FI] [TR-ESS] [TR-DUN] Terraria Wiki (official wiki on wiki.gg): Pyramid, Floating_Island, Enchanted_Sword_Shrine, Dungeon. https://terraria.wiki.gg/wiki/Pyramid

**The real world**

- [NPS-ARCH] US National Park Service, Arches, how arches form. https://www.nps.gov/arch/learn/nature/arches.htm
- [NPS-BRCA] US National Park Service, Bryce Canyon, hoodoos. https://www.nps.gov/brca/learn/nature/hoodoos.htm
- [NPS-DETO] US National Park Service, Devils Tower, geologic formations. https://www.nps.gov/deto/learn/nature/geologicformations.htm
- [NPS-PEFO] US National Park Service, Petrified Forest, petrified wood. https://www.nps.gov/pefo/learn/nature/petrified-wood.htm
- [NPS-SEKI] US National Park Service, Sequoia and Kings Canyon, giant sequoias. https://www.nps.gov/seki/learn/nature/bigtrees.htm
- [NPS-GRSM] US National Park Service, Great Smoky Mountains, synchronous fireflies. https://www.nps.gov/grsm/learn/nature/fireflies.htm
- YELL: US National Park Service, Yellowstone, hydrothermal features. https://www.nps.gov/yell/learn/nature/hydrothermal-features.htm
- [NOAA-ATOLL] NOAA, how coral reefs form. https://oceanservice.noaa.gov/education/tutorial_corals/coral04_reefs.html
- [NOAA-RED] NOAA, what is a red tide. https://oceanservice.noaa.gov/facts/redtide.html
- [NOAA-AUR] NOAA Space Weather Prediction Center, aurora. https://www.spaceweather.gov/phenomena/aurora
- GL: Wikipedia, "Glossary of landforms" (its first part). https://en.wikipedia.org/wiki/Glossary_of_landforms
- The UNESCO pages and the Wikipedia articles are named in the tables of §3.5 and §3.6 by `U:N` and `W:X`.

**Tabletop**

- [SLY] Sly Flourish, an index of the random tables of the Dungeon Master's Guide. https://slyflourish.com/random_tables_of_the_dmg.html
- [PW] The Perilous Wilds, discovery tables, as ported to code by a third party. https://rdrr.io/github/rpg-tips/RPGTips/src/R/perilous_wilds_discovery.R ; the book: https://lampblack-brimstone.itch.io/the-perilous-wilds-revised-edition
- [IRON] Ironsworn, location oracle, a fan transcription. https://chartopia.d12dev.com/chart/2000/print ; the publisher: https://tomkinpress.com/pages/ironsworn
- [SF] Starforged, location themes, from the dataforged package. https://app.unpkg.com/dataforged@1.5.3/files/markdown/oracles/location-themes.md
- [PF2-HEX] Archives of Nethys, Pathfinder 2, hexploration, random terrain features. https://2e.aonprd.com/Rules.aspx?ID=1265
- [WP2] Welsh Piper, "Hex-based campaign design (part 2)". https://welshpiper.com/hex-based-campaign-design-part-2/
- [D4C] d4 Caltrops, "d100 wilderness landmarks, d100 overland discoveries". https://blog.d4caltrops.com/2022/10/d100-wilderness-landmarks-d100-overland.html
- [KP50] Kobold Press, "Fifty landmarks". https://koboldpress.com/?p=49307
- [KPENV] Kobold Press, "Environmental encounters". https://koboldpress.com/?p=39175
- [INK] Inkwell Ideas, "Fantasy landmark generator table". https://inkwellideas.com/2014/07/fantasy-landmark-generatortable
- [ZARBAN] Zarban, "Populate your hexes with dice rolls". https://zarban.com/2025/09/21/populate-your-hexes-with-dice-rolls/
- [BTD] Back to the Dungeon, wilderness hex-crawl generator. https://backtothedungeon.blogspot.com/2025/11/back-to-dungeon-wilderness-hex-crawl.html
- [GS100] Gnome Stew, "100 overland descriptors table". https://gnomestew.com/100-overland-descriptors-table/
- [CAIRN] Cairn, second edition, Warden's Guide, forest seeds. https://cairnrpg.com/second-edition/wardens-guide/forest-seeds/
- [WWN] Worlds Without Number, free edition, as described by Tenkar's Tavern and a fan chart. https://www.tenkarstavern.com/2025/04/free-osr-worlds-without-number-free.html ; https://chartopia.d12dev.com/chart/33531/print
- [HC] Hill Cantons, "Crawling without hexes: the pointcrawl". https://hillcantons.blogspot.com/2012/01/crawling-without-hexes-pointcrawl.html






