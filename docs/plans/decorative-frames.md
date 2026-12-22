# Decorative frames around the pictures

Status: implemented on 2026-12-22, in the play demo only. It was built as recommended, without a ruling on each point: the points under "To rule on" are open.

## What it is

A decorative frame over the portrait and the full-body picture of the player and of a person it has met. The project `Frames` draws it: a style, a size and a seed give an SVG, and the same input always gives the same frame. It is copied from the frames repository (https://github.com/jjkramhoeft/frames, commit `00380b8`).

It is drawing, not generation. No entity holds a frame, no save names one, no rule reads one, and the generator version does not change. The frame code keeps its own random numbers (`Rng`) and does not go through `Hashing`: replacing them would change every drawing.

## To rule on

1. **Which pictures get a frame.** Built: the portraits and the full-body pictures of the play demo, which share one box (`.frame`). Not built: the picture of a place, the coat of arms in the map demo, the start demo. The picture of a place needs a box of its own first, since its buttons are in the same element.
2. **What decides the style.** Built at first: `classic` for all. Since the same day it follows the wealth of the household, from `modern` for Destitute to `victorian` for Rich ([sheet-elements.md](sheet-elements.md), element 13). It is not ruled on.
3. **What decides the seed.** Built: the identity of what the picture shows, so a person has the same frame every time: the name of the playthrough for the player, and the kingdom by its name, the household and the slot for a person. The full-body picture has a frame of its own.
4. **The name.** Built: `Frames`. The source calls it a border, which here is the border of a kingdom.
5. **Over the picture or around it.** Built: over it. The picture shows between and outside the lines.

## As built

- `Frames` has no package and references no project. The PNG renderer of the source is left out, with the options `Mode` and `Grey` that only it read. Do not reorder the arithmetic, the rounding or the draws: they decide what a seed draws.
- `FrameTests` (`WorldGenerator.Tests`) holds two drawings of each style by reference hashes taken from the source repository, that a frame has two colors only, that a seed gives one frame, and that bad input is refused. The hashes were taken on Windows x64: `Math.Sin` and the like may differ in the last bits on another platform.
- The play demo has a new endpoint, `/api/frame.svg?style=&width=&height=&seed=`. The answer follows from the address alone, so a browser may keep it for a day.
- The page function `ornament` puts the frame in a box. `drawFace`, `drawBody` and `drawPerson` call it last, since they write the box again on every redraw. It waits for the picture, because a full-body box has no height before it, keeps each answer, and leaves a box without a picture as it was.
- The page swaps the black of a frame for `currentColor` and the white for `var(--panel)`, so a frame follows the light and the dark theme.
- A box with a frame has no line and no round corners of its own: they would cut the corners of the frame.

## What was checked

- All tests pass (592 and 97), and the reference hashes of the world are unchanged.
- The play demo ran in Chromium with a new save, in the light and the dark theme: one frame a picture after redraws, after another person was opened and after a talk, and no errors. ComfyUI was off, so the pictures were stand-ins made in the browser.
- Not checked: pictures from ComfyUI, and Firefox or Safari.

## Reference

### The options

| Option | Meaning | Limits |
| --- | --- | --- |
| `Style` | The id, the full name, or a part of one that fits only one style | An unknown style throws `FrameException` |
| `Width`, `Height` | Size in pixels | 96 to 4096, else `FrameException` |
| `Seed` | Any text. The style is part of it, so seed "1" of two styles is unrelated | Default "1" |
| `Thickness` | The band as a share of the shorter side | Default 0.13. `ParseThickness` allows 0.05 to 0.3, but `GenerateSvg` does not check it |

`GenerateMarkup` gives the same drawing without the `<svg>` element, to place in a larger SVG. A `FrameException` has a message that can be shown as it is.

### The styles

*Depth* is how far the artwork reaches in from the edge, as a share of the shorter side: the most over 12 seeds at 168×168, 168×252 and 760×428. Keep text and faces clear of it. *Size* is the SVG uncompressed, average and most over 30 seeds.

| Id | Look | Depth | 168×168 | 760×428 |
| --- | --- | --- | --- | --- |
| `classic` | Thick and thin rules with quiet corners | 0.11 | 1 / 3 KB | 2 / 4 KB |
| `modern` | A few clean lines, one accent | 0.07 | 1 / 1 KB | 1 / 1 KB |
| `geometric` | Greek key, zigzag, rings | 0.13 | 8 / 10 KB | 10 / 14 KB |
| `art-deco` | Ruled lines, stepped corners, sunbursts | 0.17 | 8 / 12 KB | 9 / 15 KB |
| `calligraphic` | Broad-nib pen flourishes | 0.18 | 18 / 20 KB | 65 / 71 KB |
| `victorian` | Scrolls in the corners and mid-sides | 0.18 | 38 / 40 KB | 112 / 119 KB |
| `art-nouveau` | Stems that rise from the foot, not the same top and bottom | 0.18 | 38 / 49 KB | 118 / 138 KB |
| `whiplash` | Long tapering lines that snap into curls | 0.15 | 39 / 55 KB | 104 / 127 KB |
| `botanical` | A vine with leaves and flowers | 0.14 | 67 / 100 KB | 103 / 177 KB |
| `engraved` | Dense hatched leaves in a band | 0.13 | 223 / 244 KB | 357 / 390 KB |
| `organic` | Pebbles or wood grain, not symmetric | 0.14 | 252 / 533 KB | 440 / 830 KB |

Making one takes 0.1 to 10 ms at 760×428, `organic` the longest. `engraved` and `organic` put a lot of elements in a page, so do not use them for a list with many pictures.

### The files

| File | Holds |
| --- | --- |
| `FrameGenerator.cs` | The list of styles, the options, the checks, `GenerateSvg` |
| `Frame.cs` | What a style draws on: `W`, `H`, the band `T`, the line unit `U`, `Rnd`; the mirroring of corners and edges; `Track`, a path around the frame by arc length |
| `Geom.cs` | `Rng`, noise, splines, ribbons of varying width, numbers and elements of SVG |
| `Ornament.cs` | Scrolls, leaves, flowers, buds, berries |
| `Styles/*.cs` | One file a style: `Draw(Frame)` gives the markup |

A new style is a class with `Draw(Frame)` and a line in `FrameGenerator.Styles`. It must draw with `Geom.INK` and `Geom.PAPER` only, and take every random number from `frame.Rnd`.

### If a PNG is needed later

World-domain can encode a PNG (`Canvas.ToPng`) but cannot turn an SVG into pixels. For a frame inside a stored picture, copy `PngRenderer.cs` too, with the package `Svg.Skia` 5.2.3, and put back `Mode`, `Grey` and `ParseGrey`. Give it a project of its own, so that the demos do not carry SkiaSharp for nothing. On Linux it also needs `SkiaSharp.NativeAssets.Linux`.
