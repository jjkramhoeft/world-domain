# The map under its veil, in grey and in color

Status: implemented on 2026-12-19, in the play demo only, and replaced the same day by docs/plans/map-explored.md: in sight is gone, the veil is dark grey over land and sea, and the resources show on explored land only. The marks and the version below still stand. The user has not ruled on the points under "To rule on": each was built as it recommends. The grey and its lightening are first values.

## What the braindump asked

The part "Play Demo Changes" of braindump.md: the map should show the world more quietly. Hamlets the player has not been to should be without color. The player sees only the area around it and the areas it has explored. The map should also show points of interest and the places of quests or events.

## How it was read

Before this change the map of the play demo (`PlayMap`) had three states for a hamlet of land: Unknown (the veil), Heard of (the biome color washed out halfway towards the veil) and Seen (full color). It is docs/plans/first-play.md, "Knowledge and the map", point 6. This plan replaces the washed-out heard of with grey, and adds a state between heard of and seen.

1. **Without color is grey.** A hamlet that is only heard of is drawn grey. It is not washed out. The biome still shows as a lighter or a darker grey, and its rivers, lakes, roads and border are grey too.
2. **The area around and the areas explored are in color.** Every hamlet the player has been to is in color (it is Seen: only an arrival and the start make a hamlet Seen). So is every hamlet of land beside one it has been to, which an arrival shows it. That state is called **in sight**. The hamlets around the place the player stands at are always in sight, because that place is seen. A hamlet heard of only by talk or by the story, away from where the player has been, is grey.
3. **In sight is not stored.** It follows from the knowledge and the cell map: a hamlet heard of whose neighbours (`HamletShape.Neighbours`) hold a seen hamlet. So `Knowledge`, the save and `PlaythroughJson.Format` do not change.
4. **Points of interest** are what exists and is known: the settlements and the wonders, as before, and the places the story of the player is after (a `Part` with `PlaceKnown`, at its settlement or at its point). The start already makes such a settlement heard of. A mark shows its `Role` and what the player was told (`Known`), never its `Secret`.
5. **Quests and events** do not exist in play yet. None is made up. The map has a list of marks, each with a kind: "story" has a source, and "quest" and "event" have a drawing ready and no source.
6. **Land the player knows nothing of advances no kingdom**, as before. The in-sight test reads the cell map only. The grey and the color are read from the kingdoms the knowledge names, which an arrival or a hearing has taken to Settled already.

## To rule on

Each was built as it recommends.

1. **Which land is in color.** Recommended and built: every hamlet the player has been to, and the land hamlets beside each of them. The other reading is a ring around where the player stands now only. A tile would then depend on the position as well as the knowledge: the stamp and the version would carry the position, and every tile near the player would be drawn again after every step.
2. **How grey land shows its biome.** Recommended and built: the biome as a tone of grey (the luma of its atlas color, lightened a quarter of the way towards the veil), so the shapes of the land still read. The other way is one flat grey for all heard-of land, which hides the biome that a look at the hamlet tells anyway.
3. **How in-sight land differs from seen land.** Recommended and built: the same full color. The resources of a hamlet and its place in words stay for a seen hamlet only. The other way is a slightly paler color, to tell "been there" from "seen from beside it" on the map itself.
4. **Which points of interest count.** Recommended and built: the settlements and the wonders, with the name of one on grey land in a grey of its own, and the places of the story the player knows the place of. Holy places and the homes of the persons met are left out for now.
5. **Quests and events.** Recommended and built: no source. The marks have a kind, and the page has a mark for "quest" and for "event", so the rule that adds them later needs no work on the map. Their marks are shapes of the page, with no glyph: a glyph for each is drawn in `Icons/Glyphs/Map` when the kind gets a source.
6. **The version of the map.** Recommended and built: a version that grows by 1 for every hamlet, settlement, wonder and route heard of and by 2 for every one seen (`PlayMap.VersionOf`). It was `Knowledge.Count` before, which does not change when a hamlet heard of becomes seen, as on a step back to a hamlet whose neighbours are all known: the browser then kept its tile, which it may for a day. In-sight land makes that matter more.

## As built

### `PlayMap`

- A pixel has one of five states: Sea, Unknown, Heard of, In sight and Seen. Known land is Heard of or more, and land in color is In sight or more.
- `PlayMap.IsInSight(known, hamlet)` is the in-sight test. The neighbours of a hamlet are kept by the map, since they do not change. The map holds nothing of the world beyond what it held before, so `World.Evict` and `Trim` have nothing new to drop.
- The ground of a heard-of hamlet is drawn in its atlas color. After the rivers, the lakes and the roads are drawn, every pixel of a heard-of hamlet is greyed once by `Grey`: the luma of Rec. 709, lightened by `HeardOfLight` (0.25) towards the veil. So a road or a river that runs from color into grey changes its tone at the edge of the hamlet. A first cut greyed the ground twice, about 0.44 of the way to the veil: that was a fault, not a value. The swatch of the legend is the grey of the swatch of land in color (#566b58 gives #84827e). The dashed border of a kingdom is grey on grey land. `HeardOfWash` is gone.
- The stamp of a tile is as before (1 for a hamlet heard of, 2 for one seen, within three hamlets). A hamlet becomes in sight only when a neighbour becomes seen, which adds to the stamp of every tile it reaches, so the tile is drawn again.
- `PlayMap.VersionOf(known)` is the version in the address of a tile.

### `PlayHost`

- The version of the map in the view of the game and in the answer of a talk is `PlayMap.VersionOf`.
- `/api/known` gives every settlement and wonder with `InSight` beside `Seen`, and a list `Marks`: for each part of the story with `PlaceKnown`, the kind "story", the role, what the player was told and the point, at the site of the hamlet of its settlement or at its `Where`. A mark is drawn where the player knows it is, also on grey land or under the veil.
- `/api/look` answers "seen", "inSight" or "heardOf" for a hamlet the player knows. An in-sight hamlet is told as a heard-of one is: the player has not been there.

### The page

- A mark is drawn before the names, at every zoom level, so that no name hides it: its role as a label over a pin whose point is the place, and its role and what was told as its title. The kinds are a table (`markers`): "story", "quest", "event", and a plain pin for a kind the page does not know.
- The name of a settlement or a wonder on grey land is in grey, and italic where it is only heard of, as before.
- A look at an in-sight hamlet says that the player has seen it from beside it and has not been there.
- The legend is: seen or seen from beside it, heard of (a grey), not known, sea, and a kind of mark once a mark of that kind is on the map.

### What was looked at

The tiles were drawn from a scratch program on the default seed: a start at the capital of the kingdom (0, 0) and three steps. Of 21 hamlets known, 4 were seen and 19 in color. The other two were grey: places heard of at the start away from the walk, the settlement of the story among them. The version grew from 18 to 42. The roads into grey land turn grey at its edge, as intended.

### Not done

- docs/plans/first-play.md, "Knowledge and the map", still names the three states of before. It needs a line that this plan replaces them.
- Nothing was measured in a browser: the page was not run against a save.
