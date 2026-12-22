# Graphical elements

Everything in the repo that is drawn or shown as a picture: what it is, where it is made and where it is shown. The rules behind each element are in the documents linked here.

| Element | Form | Made by | Shown in |
| --- | --- | --- | --- |
| [Icons and glyphs](#icons-and-glyphs) | SVG files, drawn by hand | `Icons` | All three demos |
| [Decorative frames](#decorative-frames) | SVG, from a style, a size and a seed | `Frames` | Play demo |
| [Skyline of a settlement](#skyline-of-a-settlement) | SVG, drawn in code | `PlayDemo` | Play demo |
| [Way rose](#way-rose) | SVG, drawn by the page | `PlayDemo` | Play demo |
| [Drawings of the settlement sheet](#drawings-of-the-settlement-sheet) | SVG, drawn in code and by the page | `PlayDemo` | Play demo |
| [Drawings of the player and the persons](#drawings-of-the-player-and-the-persons) | SVG, drawn in code and by the page | `PlayDemo` | Play demo |
| [Coat of arms](#coat-of-arms) | Generated description, PNG from ComfyUI | `WorldGenerator`, `Portraits` | Map demo |
| [Portrait images](#portrait-images) | PNG from ComfyUI | `Portraits` | All three demos |
| [Full-body images](#full-body-images) | PNG from ComfyUI | `Portraits` | Map demo, play demo |
| [Pictures of places](#pictures-of-places) | PNG from ComfyUI | `Portraits` | Play demo |
| [Map atlas](#map-atlas) | PNG, drawn in code | `WorldGenerator/Rendering`, `PlayDemo` | All three demos |
| [Other map modes and layers](#other-map-modes-and-layers) | PNG tiles, drawn in code | `WorldGenerator/Rendering` | Map demo |
| [Names and marks on the map](#names-and-marks-on-the-map) | HTML and SVG over the map | The pages of the demos | All three demos |
| [Bars and color swatches](#bars-and-color-swatches) | HTML, drawn by the pages | The pages of the demos | Map demo, start demo |

## Icons and glyphs

- **Icons**: 92, one for every value of five lists: 28 races, 17 biomes, 27 resources, 10 abilities and 10 facets.
- **Glyphs**: 134 in 15 groups, for everything else a view needs a picture for, such as vocations, convictions, settlement kinds and the five faces of a regard.
- **Look**: a grid of 32 by 32, lines of width 2, and one color (`currentColor`), so an icon takes the color of the text around it. No icon is shown smaller than 20 pixels, and no two show the same object.
- **See them**: open [Icons/index.html](../Icons/index.html) from the folder, or `/icons.html` in the map demo.

Code: [IconSet.cs](../Icons/IconSet.cs).

## Decorative frames

An ornamental border drawn over a picture. The same style, size and seed always give the same frame.

- **Styles**: 11, from quiet (`classic`, `modern`) to rich (`victorian`, `engraved`, `organic`).
- **In use**: five of them, over the portraits and the full-body pictures of the play demo. The style says the wealth of the household: `modern`, `classic`, `geometric`, `art-deco` and `victorian`, from Destitute to Rich. Pictures of places and coats of arms have no frame.
- **Colors**: two, which the page swaps for its own, so a frame follows the light and the dark theme.

Code: [FrameGenerator.cs](../Frames/FrameGenerator.cs). More: [plans/decorative-frames.md](plans/decorative-frames.md).

## Skyline of a settlement

A drawing of the settlement the player is at, with one house for each household. The kind of house and the color of its roof say the race, and the size beside its neighbours says the wealth. The houses stand on plots along streets around a square, seen in perspective, with roads that lead into the land. A windmill or a smoking chimney shows the trade of some heads, and never a hidden one. Temples have the color of their belief, and the land behind follows the elevation and the biome. Each of the 28 races has a house of its own, in five sizes and four variants. A house is a small solid model in one light, with materials and a yard, in the manner of a strategy game.

Code: [Skyline.cs](../PlayDemo/Skyline.cs), [TownPlan.cs](../PlayDemo/TownPlan.cs), [Houses.cs](../PlayDemo/Houses.cs), [HouseModel.cs](../PlayDemo/HouseModel.cs) and [HouseLandmarks.cs](../PlayDemo/HouseLandmarks.cs). More: [plans/skyline-and-way-rose.md](plans/skyline-and-way-rose.md).

## Way rose

A compass of the steps on offer from a place: each in its true direction, the longer the more hours, with a double line for a road and the sea as a blue sector. A click on a hamlet takes the step.

Code: `wayRose` in [index.html](../PlayDemo/wwwroot/index.html). More: [plans/skyline-and-way-rose.md](plans/skyline-and-way-rose.md).

## Drawings of the settlement sheet

- **Trade signs**: painted boards on a beam, one for each trade that sells here, the larger the more sellers. A click shows who.
- **Woven band**: one strip of cloth in which each race has a weave of its own and is as wide as its share of the persons.
- **Cut through the ground**: a section through the land, with the bedrock and every resource where it is found. It is dark until the land is explored.

Code: [Weaves.cs](../PlayDemo/Weaves.cs), [GroundCut.cs](../PlayDemo/GroundCut.cs), and `tradeSigns` and `weaveBand` in [index.html](../PlayDemo/wwwroot/index.html). More: [plans/sheet-elements.md](plans/sheet-elements.md).

## Drawings of the player and the persons

- **Travel stamps** (player): one for every settlement and wonder it has visited, with the day.
- **Constellation** (player): the ten abilities as ten stars, with a ring at the average.
- **Craft mark** (player and person): a badge with the glyph of the vocation and a star for each grade.
- **Life candles** (person): what is left of the lifespan of its race, for each member of the household.
- **Height rule** (person): the player, the person and its household on one scale.
- **Cord of regard** (person): what it thinks of the player, from a cut cord to a knotted one.
- **Swatches** (person): the cloth of its outfit, and its skin, hair and eyes as dabs of paint.

Code: [Swatches.cs](../PlayDemo/Swatches.cs), and the functions under "The drawings of the sheets" in [index.html](../PlayDemo/wwwroot/index.html). More: [plans/sheet-elements.md](plans/sheet-elements.md).

## Coat of arms

Every kingdom has one: a field, which may be divided, a band on some, and a figure wherever something fits, which can be an animal, a plant, a tool, a symbol of a belief, a wonder or another figure. It is generated data with a blazon in plain words. The picture is drawn from that text, and the text is the truth: a picture that contradicts it is made again.

The map demo shows it in the info of a kingdom. A new picture is made only when its button is pressed.

Code: [CoatOfArms.cs](../model/helpers/CoatOfArms.cs), [CoatPrompt.cs](../Portraits/CoatPrompt.cs). Rules: [society-generation.md](society-generation.md) section 4.11.

## Generated images

The coat of arms, the portrait, the full-body picture and the picture of a place come from an image model on a ComfyUI machine, and share these points:

- **Style**: Painted (the default), Realistic Photography, Cartoon or Anime. A world has one style for all its pictures.
- **Background**: Neutral (the default), White, Black or Green field. Also one per world. Pictures of places do not use it.
- **Storage**: `pictures/<world seed>/`, which git ignores, each with a text file that says what it was made from. A stored picture is reused until that text no longer fits.
- **Without ComfyUI**: only stored pictures are shown.

Code: [PictureStore.cs](../Portraits/PictureStore.cs), [ImageWorkflow.cs](../Portraits/ImageWorkflow.cs).

### Portrait images

A square picture of a person or of the player, made from text alone: race, age, looks, outfit and, for most persons, a facial expression that follows from three facets of the person. The player has no facets, so its portrait names no expression.

Code: [PicturePrompt.cs](../Portraits/PicturePrompt.cs), [Expression.cs](../Portraits/Expression.cs). Rules: [society-generation.md](society-generation.md) section 9.

### Full-body images

The whole figure of the same person, made from the stored portrait together with a text, so that the two show the same face. When the portrait changes, the full-body picture is made again.

Code: [PicturePrompt.cs](../Portraits/PicturePrompt.cs). Rules: [society-generation.md](society-generation.md) section 9.

### Pictures of places

A wide landscape (16:9) of one hamlet: its biome, elevation and plants, the sea where it is near, its settlement and its wonder. The start demo makes some of them ahead for the play demo, and shows none itself.

Code: [PlacePrompt.cs](../Portraits/PlacePrompt.cs).

## Map atlas

The map in the muted colors of a printed atlas: every hamlet in the color of its biome, with a grey-blue sea, dark coasts and brown kingdom borders. It is the map made to be played on.

- **Map demo**: the mode Atlas, with place names in the old typeface IM Fell English.
- **Start demo**: one picture of the land around the start, the home and the places of the story.
- **Play demo**: tiles that show only what the player knows. Unknown land and sea are under a dark-grey veil, land heard of is light grey and sea heard of light blue, and seen and explored land is in full color. This demo has a renderer of its own.

Code: [MapRenderer.cs](../WorldGenerator/Rendering/MapRenderer.cs), [PlayMap.cs](../PlayDemo/PlayMap.cs). More: [plans/map-explored.md](plans/map-explored.md).

## Other map modes and layers

The map demo has four more base maps: Elevation, Biomes, Height and Blank. Over any of them it can draw:

- **Lines and water**: borders, rivers, lakes and the travel network.
- **Places**: Prospects as markers and wonders as four-pointed stars.
- **Relief**: hillshade.
- **Fields**: temperature, precipitation, prosperity and the supernatural, as bands of color.
- **Society**: population as dots in the color of each race, and beliefs as a tint of the kingdom.

Code: the `MapRenderer` files in [WorldGenerator/Rendering](../WorldGenerator/Rendering).

## Names and marks on the map

The pages draw these over the map:

- **Map demo**: names of settlements and wonders, kingdom names along a curve through their land ([KingdomLabels.cs](../MapDemo/KingdomLabels.cs)), biome and resource icons, and a legend.
- **Start demo**: a dot with a label for the player, the home and each place of the story. A place the player does not know shows only with "Show the secret" ticked, with a dashed ring.
- **Play demo**: names, the resources of explored hamlets, the player, the steps on offer, and pins for the places of the story. Pins for quests and events are drawn but not used yet.

## Bars and color swatches

Plain shapes that show a value or a color beside its words:

- **Map demo**: on the page of a person, a bar for each ability, conviction, facet, skill and need. A small square shows the color of a belief, of clothes and of a coat of arms.
- **Start demo**: a square for each color the player can choose for its outfit, and a bar while the home is searched for.

Code: [person.html](../MapDemo/wwwroot/person.html) and the two `index.html` of [MapDemo](../MapDemo/wwwroot/index.html) and [StartDemo](../StartDemo/wwwroot/index.html).
