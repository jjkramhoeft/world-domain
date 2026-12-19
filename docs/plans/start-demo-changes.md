# Start demo changes

Status: implemented on 2026-12-19. The user asked to build the proposals of the braindump, so its points were built as recommended, without a ruling on each. The numbers are first values.

## What the braindump asked

The part "Start Demo Changes" of braindump.md:

1. After page 1, when the seed is chosen, the pictures of the hamlets of the cities and towns are made ahead.
2. After page 3, "The find", the pictures of the hamlets around the start are made ahead.
3. 20 creation points at the start, not 10.
4. More reasons to be adventuring, "with wealth common": Spoiled brat and Early inheritance, each with its story.
5. Where the start is a city or a town, it moves to a village nearby.

## How it was read

The pages of the start demo are "Before you start" (1: the seed, the style, the background and the unlocks), "Who you are" (2), "The find" (3), "The sheet" (4) and "The start" (5).

**After page 1.** The pictures start when the player leaves page 1, not when a seed is typed. A seed can be typed many times on page 1, and the page sends the world it kept at load; starting on every change would make pictures of worlds that are dropped at once. The page says when it leaves page 1 (`POST /api/world/chosen`), and another world takes that back. "The cities and towns" are the settlements that are not villages, the capitals with them.

**After page 3.** Once the find is done, the start hamlet comes first, then the hamlets one step from it (`Steps.From`), in the order of the play demo: the same kingdom first, a road first, then the hours. The cities and towns follow. The home is secret and gets no picture.

**With wealth common.** Every reason before these two leaves the player at Poor or below for free: it fixes Destitute or Poor, or drops one or two levels below Common. The two new reasons are the first that leave the player at Common for free. That is their common thread, and it fits both stories: the brat was sent off with a purse, and the heir had its share in coin.

**Nearby.** The village of the start kingdom nearest to the start by the spots of their Prospects. The start is the capital of the kingdom (0, 0), so the rule moves every start.

## The points to rule on, and what was built

1. **What "with wealth common" means.** Built: both reasons leave the player at Common for free. Spoiled brat fixes Common, and the find asks for a Comfortable or Rich home, so the home is richer than the player. Early inheritance drops no level, so the home is of the player's own wealth. The other reading, Common households only, fits neither story.
2. **Who the two reasons find.** Built: Spoiled brat asks for a Comfortable or Rich household and prefers Rich (0.5), servants (0.3) and a child before a sibling (0.2). Early inheritance is a child of a head without a husband or wife, where the parent who is added is the one who died (it is marked dead already), or a sibling of a head in a household with nobody of the role Parent. The other part of the story is a servant of the house for the brat ("The one sent after you"), and the scribe, or else the priest, of the hometown who read the will for the heir. Both are made up, as the other stories are.
3. **Whether the two reasons are unlocked in a first playthrough.** Built: no. `Unlocked.FirstPlaythrough` is as it was, and the tester unlocks them on page 1; "Everything" holds them.
4. **What nearby means for the start.** Built: the nearest village of the start kingdom, ties by slot, never the home settlement of the player (it has left home), with no limit on the distance: a kingdom has some 25 villages. Where the kingdom has no other village, the start stays where it was. The start stays in the kingdom (0, 0), since the stories Stolen and Runaway and the page of the start read the start kingdom. The other choice, a radius such as 6 hamlets, adds a case of none for no gain.
5. **Which cities and towns get pictures.** Built: those of the kingdom (0, 0) and of the eight kingdoms around it that the find has Peopled already, nearest to the start first (the capital of (0, 0) before the find), at most 24 (`StartHost.CitiesAndTowns`, some 12 a kingdom). No kingdom but (0, 0) is advanced for a picture. The other choice, those of every kingdom that was searched, is hundreds of pictures.
6. **When "after page 1" starts.** Built: when the page leaves page 1. Another world drops the picture in flight.
7. **The other costs with 20 points.** Built: only `Costs.Points` changed. With 20, a new race (3) and a middle-aged player (3) still leave 14 for the abilities, the skills and the wealth, so the cheap stats will be bought out more often. Measure that before a cost is changed.
8. **The text of a place picture in two places.** Built: `StartHost.PlacePictureOf` is a copy of `PlayHost.PlacePictureOf`, with a comment, since this change did not touch the play demo. The label and the prompt are in the text file beside a picture, and the play demo makes a picture again whose text file says other than it would: a drift in either copy wastes every picture made ahead. Recommended: move it to one member of `Play` that both demos call.

## As built

- `Costs.Points` is 20 (`StartDemo/Reasons.cs`). The page reads it from the reference.
- `Reason.All` (`Play/Reason.cs`) has two more entries, last: `spoiledBrat` (family known, estate "No impact", wealth fixed at Common, unlocks Reading and writing) and `earlyInheritance` (family known, estate "Divided", no drop). A save names a reason by its id, so the saves of before still load; a save with one of the two cannot be read by an older build.
- `HomeFinder.Ask` has a case for each, and `Stories.Of` its story: both tell the surname and the hometown. The brat is after "Your allowance" (the household, its wealth, its size and its servants) and, where the house has a servant, "The one sent after you". The heir knows that its parent died, or that its parents are dead, and is after "The family at home" (the head) and, where the hometown has a scribe or a priest, "The one who read the will", at the hometown.
- `HomeFinder.StartOf` is the start settlement: `StartHost.Run` calls it in place of the capital.
- `StartHost.Wish` gives the one picture of a place that is wanted most, or none before the player has left page 1, and `StartDemo/Ahead.cs` makes it: the Ahead of the play demo with the same quiet time, the same wait when ComfyUI is away, the same check of the queue of ComfyUI and `PICTURES_AHEAD=false`. It listens to `StartHost.Changed` (the world chosen, the find done) and to `StartHost.Replaced`, which drops the picture in flight without a hold and forgets which pictures were made or failed: the name of the file of a place holds the seed of its world but not its image style or its background, so another style on page 1 with the same seed makes the pictures again. A picture that is still current costs one look at its text file. One picture is in flight at most, and no list is kept.
- `/api/player/portrait` with `make=true` takes `Ahead.YieldAsync` first. No other endpoint asks ComfyUI: Begin copies files.
- `POST /api/world/chosen` and `GET /api/ahead` answer how the pictures ahead stand (on, why none, what is made now, how many are done). The page shows that in one line on pages 1 and 5, read when the page is drawn: it does not poll.
- So looking now asks ComfyUI in the start demo too.

Tried on the default seed, with ComfyUI away: a Midlander woman of 22 found a rich household of a town with three servants as a Spoiled brat, and a common household of a town with an added father as an Early inheritance; both started in the village Ysovel, of 22 persons, in place of the capital, and the start page listed no route of the travel network. With ComfyUI away the line on the pages says so, and nothing is tried for a minute.

What is left:

- The start is now a village, and villages are not on the travel network: the start page will mostly say that no route starts here, and the start teaches no route. The stories Stolen and Runaway look first at the households of the start settlement, which is now a village, and fall back to the rest of the kingdom as before.
- Both demos at once can make the same file at the same moment. An error there marks the picture failed for that run only.
- Measure how the creation points are spent with 20.
- docs/plans/player-start.md (20 cp, the start, the two reasons in the table) and docs/plans/pictures-ahead.md (the start demo has an Ahead) point here now. The paragraph of the start demo in CLAUDE.md is not changed: it still says the start is the capital, and has no Ahead, no `/api/world/chosen` and no `/api/ahead`.
