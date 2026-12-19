# The map in four states: unknown, heard of, seen, explored

Status: implemented on 2026-12-19, in `Play` and the play demo. The user gave the table of states and ruled on four points (below). The colours, the hours of a survey and the list of who knows its county are first values. It replaces the states of docs/plans/map-veil.md, whose marks and version still stand.

## What the user asked

| State | When | How it's drawn |
|---|---|---|
| Unknown | the player knows nothing of the hamlet | the veil, dark grey |
| Heard of | known only by talk, the story or the start | land light grey, sea light blue, with labels |
| Seen | the player has been there | full colour, with labels |
| Explored | the player has explored or surveyed the land, or talked to a fitting person (the ruler, a miner, a hunter, a trader) | as seen, and the resource icons |

Every unknown hamlet next to the one the player is at becomes heard of.

## Ruled on 2026-12-19

1. **Exploring** is an action at the hamlet the player stands on: "Survey the land". It takes some hours and explores that hamlet only.
2. **A fitting person** explores the whole county of its settlement.
3. **The sea** is in full colour only where the player has sailed on it. Nothing sails yet, so known sea is light blue.
4. **The labels** are the same on seen and heard-of land. Only the style differs: upright and dark on seen land, italic and grey on heard-of land.

The table has no state between heard of and seen, so the "in sight" of map-veil.md is gone: the land beside a hamlet the player has been to is heard of, and light grey.

## As built

### `Play`

- `Familiarity` is `HeardOf`, `Seen`, `Explored`, in that order, so a familiarity compares, and `Knowledge.Learn` still only gains. Explored is for a hamlet only and gives all that Seen gives: "has been seen" reads `>= Familiarity.Seen`. A save writes the familiarity by its name, so the saves of before load and `PlaythroughJson.Format` is still 1.
- `Arrival.Teach` also hears of every neighbouring hamlet of the sea. It learns the hamlet alone, with no kingdom, so it advances none.
- `Arrival.Explore` explores a hamlet of land: the hamlet is explored, and its kingdom, its settlement and its wonder are heard of. Being told of land is not being there, so it never makes a settlement seen.
- `Survey.Take` is the action: `Rules.SurveyHours` (4) on the clock, one action, and `Arrival.Explore` on the position. `Survey.CanTake` is false where the hamlet is explored already, and `Take` refuses there.
- `Rules.KnowsTheCounty` is the list of who knows its county: Noble (the ruler), Miner, Hunter and Merchant (the trader). It is a first list: Official, Quarryman, Forester or Carter could join it. Such a person tells "I know every corner of {county}." as the last thing of the topic Vocation, at every detail. That telling explores every hamlet of land of the county of its settlement. It goes last, so the place a memory holds in the list stays valid. None of these vocations has a cover.

### `PlayMap`

- A pixel is one of `SeaUnknown`, `SeaHeard`, `SeaSeen`, `Unknown`, `HeardOf`, `Seen` or `Explored`. Seen and explored land are drawn alike: the resources are on the page, not on the tiles.
- The veil is `#4a4845` over land and sea alike. Heard-of land is the luma of its colour lightened 55 % towards `#eceae6` (`HeardOfLight`), with what runs over it, and the swatch of the legend is `#afaeac`. Heard-of sea is `#c4dbe3`, and seen sea is the ocean of the atlas.
- The coast is drawn only where a known pixel is on one side at least, so the veil does not give away the shape of the land.
- The stamp of a tile and `VersionOf` weigh a thing by its familiarity plus one: 1 heard of, 2 seen, 3 explored. A hamlet explored by talk changes colour without a visit, and the step from seen to explored brings new resource icons, so both grow.

### The host and the page

- `POST /api/survey` takes a survey, saves it and answers with the game, as a step does. The game says `Survey` (its hours) where one can be taken.
- The view of a place has `Explored`, and its `Resources` only where it is explored. `/api/known` gives the resources of explored hamlets only, and no `InSight`. `/api/look` answers "explored", "seen" or "heardOf".
- The page has a button "Survey the land" under the land of the place, and says "Survey the land to learn what it holds." where the resources are not known. A look at a hamlet explored but not visited says "You know its land, since day N." How much the player knows counts the hamlets of land, with how many are explored, and the sea apart.

### Tests

`ExploreTests`: an arrival by the sea hears of the sea beside it alone; a survey explores the hamlet once, for its hours; and who knows the county tells it last and explores its land and no sea, while somebody else explores nothing. `PlaythroughTests` holds a hamlet explored in the save that comes back the same.

### Not done

- The look at a hamlet explored by talk names the day it was explored, not the day it was first seen: `Learned` keeps one hour, the hour of the best familiarity.
- Sailing does not exist, so no sea is seen yet.
- The tiles were checked in the browser on one save only.
