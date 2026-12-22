# The skyline of a settlement and the way rose

Status: implemented on 2026-12-22, in the play demo only. The user chose the two from 13 sketches of graphic elements for the sheets of persons and settlements. The user ruled on one point, the wealth on show. The other details were built without a ruling on each: see "To rule on".

The houses and the land around them were drawn again the same day. The user found the first ones too simple and childlike, and asked for more details, more variation and better colors, in the manner of an infographic of the Financial Times or of the Civilization games. The way rose is unchanged.

The user then found the houses fine, but the settlement not: the houses stood too close to each other, there was no space for roads, and the drawing had no perspective. The settlement was laid out again the same day, with plots, streets and a square on a ground plan that is seen in perspective. The houses did not change.

## What they are

- **The skyline** is a drawing of the settlement the player is at, with one house for each household.
- **The way rose** is a compass of the steps on offer, above the list "Where you can go".

Both are drawing, not generation: no rule reads them, no save names them, and the generator version does not change. Neither needs ComfyUI.

## Ruled on 2026-12-22

**Wealth on show.** The size of a house says the wealth of its household, also before the player has met anybody of it. No house says whose it is, so what shows is how rich the place is.

**The style.** The houses look like those of an infographic of the Financial Times or of a Civilization game. Do not go back to flat house signs with outlines.

**Space, roads and perspective.** Houses stand apart, roads run between them, and what is far is drawn smaller. Do not go back to rows of houses at one scale.

**Small houses in a capital.** With space between them, the houses of a settlement of 80 households or more are small on the page. That stays: no click opens the drawing larger.

## To rule on

1. **Five made-up houses.** races-basis.md does not say how Rainkeepers, Gnomes, Swiftborn, Flinchless and Twofold build. The other 23 follow its "Way of life".
2. **The list under the rose.** It stays, because it holds what the rose does not: the ground, the wonder, the kingdom and the day a hamlet was seen. It is also what a keyboard and a screen reader use.
3. **The sky.** It is always late afternoon. It could follow the clock of the playthrough.

## The skyline as built

`Skyline` (`PlayDemo/Skyline.cs`) draws it from a `Place`, 1100 by 520, and `GET /api/place/skyline.svg` gives it, with no content where nobody lives. The settlement is seen from above, with its streets, and the land around it to the horizon.

| Part of the drawing | What it says |
| --- | --- |
| Kind of house, color of the roof | The race of the household. The color is that of the race on the population layer of the map demo, softened |
| Size of the house beside its neighbours | The wealth of the household, in five sizes. A house farther away is drawn smaller |
| Paved square with a market | A town or a city. A village has a green with a well |
| Windmill | The head is a miller |
| Chimney with smoke | The head is a brewer, a charcoal burner, a smith, a smelter, a baker or a potter |
| Temple with a banner, small shrine | A temple or a shrine, in the color of its belief |
| Hills or mountains behind | The elevation, with snow on mountains under 8 °C |
| Trees, fields and ground | The biome. Greener biomes also have fields |
| Sea with boats and a pier | The hamlet is by the sea. Else the main road runs on toward the viewer |

- The trade of a thief, a bandit or a courtesan shows nothing, so the drawing gives no cover away. Keep that when a trade gets a mark.
- The richest houses stand near the square, with some disorder. A windmill stands beside the house of its miller.
- What varies comes from the identity of the hamlet, through numbers of its own (`Vary`), so a settlement always looks the same.
- The legend under it shows the house of each race that heads a household, with their count. `/api/icons` sends the 28 houses once.
- `Houses` must hold every race, or the page does not load. A biome that `Lands` does not hold gets plain land.
- The page shows the drawing as an image and not as elements of the page, because a city has tens of thousands of shapes.

## How a house is drawn

| File | What it holds |
| --- | --- |
| `Houses.cs` | The house of each race (`Kinds`), its five sizes and its four variants |
| `HouseModel.cs` | The solid parts a house is built from: walls, roofs, windows, doors, chimneys, things in the yard |
| `HouseLandmarks.cs` | Temple, shrine, windmill, trees and boat, built from the same parts |
| `TownPlan.cs` | Where everything stands: the plan of the streets and plots, and the camera (`View`) |
| `Skyline.cs` | The drawing of it: the sky, the land, the fields, the roads, the trees and the sea |

- **A model, not a picture.** A house is made of solid parts, seen from one height. The parts are sorted by their distance, and sides that face away are left out.
- **One light.** The sun stands to the left of the viewer. A side in the sun is warm, a side in the shade is cool, and every house throws a shadow. There are no outlines.
- **Materials.** Roofs and walls have a pattern of their own: tile, shingle, thatch, turf, brick, stone, planks, hide.
- **Wealth.** A richer house is larger, and most gain a floor, a wing or a second building.
- **Variation.** Each race has four variants per wealth. They differ in the way the house faces, in its build (broad and low, or narrow and tall), in how the color of the race has aged, in the side its smaller huts and the things in its yard stand on, and in a washing line or a well where the yard has room. The build changes the size by less than most steps of wealth, so the size still says the wealth.
- **Size of the file.** A picture holds each house it needs once and places it as often as it is met. Tones are few and coordinates are short, for the same reason.

A new race needs its entry in `Kinds`. Look at it in all five sizes and four variants, and at the small size of the legend.

## How a settlement is laid out

`TownPlan` makes a plan of the ground first, in the units of the house models. `View` then projects it, and everything on the ground goes through it.

- **The square** is in the middle. Temples stand behind it and shrines at its sides.
- **Streets** run from side to side, and avenues between the blocks lead away from the viewer. The main road comes from the viewer to the square. Everything is bent a little, so that no street is straight.
- **Blocks** hold two to four houses along one side of a street, with a gap between them and gardens behind. Some plots stay empty. A small settlement has fewer houses in a block.
- **Roads into the land** lead to the viewer or the pier, to the horizon, and to both sides.
- **Fields** lie on the same grid outside the settlement, so their furrows run to the horizon with the streets.
- **The camera** has one vanishing point. It comes as near as the plan allows, so a village is seen larger than a city. The houses themselves are drawn from one angle and only scaled.
- **Trees** stand on no road and before no house. Those of the woods are spread by the picture and not by the ground, or nearly all of them would be at the horizon.
- **Colors of the roads**: paler than the ground, or darker where the land is pale, as in a desert or on ice.

## The way rose as built

The page draws it (`wayRose` in `wwwroot/index.html`) from the steps of the view, and from `Sea`, the sites of the sea hamlets beside the place.

- **Direction**: the true one, north up. Two hamlets that would cover each other are turned apart a little.
- **Length**: the hours, by their square root, because a step can take from 1 hour to more than 80. The rings carry the hours.
- **Line**: double for a road, dotted for none.
- **Names**: in a column on each side, with a thin line to each hamlet. On a narrow screen they are left out.
- **Use**: a click takes the step of its row in the list. Pointing at a hamlet or a row marks both.

## What was checked

The way rose, with the first drawing of the skyline:

- The play demo with three saves: a coastal town with 2 ways out, a capital with 158 households, and a village with 9 ways out. Light, dark and phone width, a step taken from the rose, and a place without a settlement.

The houses:

- All 28 houses in the five sizes and in the legend, and all four variants of each at the second, the fourth and the fifth size.
- Settlements of 6 kingdoms of the default seed, and one village in 8 biomes put in by hand (ice, tundra, two deserts, volcano, rain forest, mangrove, boreal forest).

The layout as it is now:

- All 228 settlements of 6 kingdoms of the default seed, by a program: every household has its house and none is outside the picture, the drawing is the same twice, and it is valid SVG. The largest has 128 houses.
- 11 of them looked at: villages, towns, capitals, coasts, hills and mountains, and one village in the 8 biomes above.
- The play demo with the capital of 85 households, in light at desktop width and in dark at phone width. A drawing is at most 2.0 MB and took at most 0.12 s to make. The first drawings were at most 125 KB.
- Not checked: Firefox and Safari, and a slow connection.
