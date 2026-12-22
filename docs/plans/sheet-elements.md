# More graphic elements for the sheets

Status: implemented on 2026-12-22, in the play demo only. All eleven were built as proposed here, without a ruling on each: the points under "To rule on" are open. These are sketches 3 to 13 of the 13 that were made for the sheets of the play demo. For sketches 1 and 2 see [skyline-and-way-rose.md](skyline-and-way-rose.md).

The sketches are in [sheet-elements-sketches.html](sheet-elements-sketches.html), which opens in a browser straight from the folder. They show how an element could look before it was built. Their values are samples, and where a sketch and this text differ, follow this text.

## Overview

| # | Element | Sheet | What it shows | Drawn by |
| --- | --- | --- | --- | --- |
| 3 | Trade signs | Settlement | Who sells here | `tradeSigns` |
| 4 | Travel stamps | Player | The settlements and wonders it has visited | `stampsOf` |
| 5 | Woven band | Settlement | The races by their share of the persons | `Weaves`, `weaveBand` |
| 6 | Cut through the ground | Settlement | Bedrock and resources | `GroundCut` |
| 7 | Life candles | Person | How much of its life each member of the household has left | `lifeCandles` |
| 8 | Height rule | Person | Its height beside that of the player | `heightRule` |
| 9 | Cord of regard | Person | What it thinks of the player | `regardCord` |
| 10 | Swatches | Person | Its cloth and its colors | `Swatches` |
| 11 | Craft mark | Person, player | Vocation and grade | `craftMark` |
| 12 | Constellation | Player | The ten abilities | `constellation` |
| 13 | Frame by wealth | Person, player | The wealth of the household | `frameOf`, `ornament` |

A name with a capital is a class of `PlayDemo`. The others are functions in `PlayDemo/wwwroot/index.html`, under "The drawings of the sheets".

## Rules for all of them

Keep these when an element is changed or added.

- **Drawing only.** No rule reads an element, no save holds it, and the generator version does not change. Random numbers are its own, not those of `Hashing`, and the same thing always looks the same.
- **Show only what the player knows.** A person's abilities, facets, convictions and skills never show.
- **Keep the covers.** A thief, a bandit or a courtesan shows its cover until it has confided. Read the work of a person through `PlayHost.WorkOf`, never `Person.Vocation`.
- **Words beside the picture.** A drawing replaces no text. Where the text says the same, the drawing is `aria-hidden`.
- **Where the code goes.** A small drawing is a function in the page. One that needs much of the world is a class of its own. A new view is made inside the lock of `PlayHost` and frozen (`Frozen`).
- **Look.** Lines and text use the colors of the page (`--ink`, `--muted`, `--line`, `--accent`). Things made of wood, cloth or earth have colors of their own in both themes. Icons are at least 20 pixels. Check it at phone width.

## As built: the settlement

### 3. Trade signs

Painted boards on a beam, one for each trade that sells here, with its glyph and the number of its sellers. The most common trade has the largest board.

- **Data**: `Settlement.Trades` in the view, counted with `Business.Does`. That leaves out apprentices, healers and every hidden trade.
- **Limit**: the largest eight have a board. The rest is named in words.
- **Use**: a click on a board or a word sets the vocation filter of "Who is here". The list shows the apprentices too, so it can be longer than the number on the board.

### 5. Woven band

One strip of cloth under the skyline. Each race has a weave of its own and is as wide as its share of the persons.

- **Colors**: those of the roofs in the skyline (`Skyline.RoofOf`), so a race has one color on the sheet.
- **Place**: at full width under the skyline and not in the row "Races", where it was too narrow on a phone. A note says that the band counts persons and the skyline households.
- **Thin races**: one under 3 % is named in words.
- **Made up**: races-basis.md names a weave for the Widegaze alone. The figures of the others come from their crafts and their way of life, or are made up: the comments in `Weaves.cs` say which.
- `Patterns` must hold every race, or the page does not load.

### 6. Cut through the ground

A section through the land: crops, animals and trees on top, the bedrock under them, and each resource where it is found, with its icon and its name. `GET /api/place/ground.svg` gives it.

- **Before the land is explored**: one dark picture with "not yet surveyed", the same for every place. The view sends the bedrock and the resources only of explored land.
- **Tables**: a look for each of the 9 bedrocks and the 17 biomes, and for each of the 27 resources where it lies and how it looks, by its variant. The number or the size follows the amount. A value without an entry gets a plain look.
- **Narrow**: under 565 pixels the labels go, since their icons would be too small. The row "Resources" says the same.
- **Told in a talk**: a person who knows its county explores the land the player stands on. The answer of `AskAsync` then carries the place again, and the page redraws "The land" (`landOf`).

## As built: the player

### 4. Travel stamps

Each settlement and each wonder stamps the sheet on the first visit, with its name, its kingdom, its glyph and the day.

- **Data**: `Stamps` in the view, from `Knowledge.Settlements` and `Knowledge.Wonders` where the familiarity is `Seen`. Do not use the hamlets: exploring one writes a new hour.
- **Shapes**: a beaded ring for a capital, a double ring for a city, an octagon for a town, a ticket for a village and a seal for a wonder. The ink and the tilt follow from the identity of the place.
- **Limit**: the newest six, and "Show all".
- It is the only place where the page lists the visits, so the stamps have text for a screen reader.

### 12. Constellation

The ten abilities as ten stars in a night sky, in a fixed order around the center. A higher value stands further out and is a larger star. A faint ring marks 7, the average of a grown human.

It stands above the list of abilities, which stays. It is for the player only: the abilities of other persons never show.

## As built: the person

### 7. Life candles

One candle for each member of the household. What is left of it is what is left of the lifespan of the race. Who has outlived the lifespan has a stub that still burns.

- **Data**: `Left` of a member, `1 - Age / Race.Lifespan` held at 0 or more. Both ages are in the years of the race.
- **Use**: the open person is marked, and a click on another opens it.
- **Words**: it says "the lifespan of its race". Nothing in the world says when a person dies.

### 8. Height rule

The player, the open person and the members of its household the player has met, as plain figures on a scale in centimetres.

- **Data**: `HeightCm`, `WeightKg` and `Growth` of the player at its age, and `Body` of a member, which is sent only for one the player has met.
- **Figures**: scaled to the height, with a width that follows the weight and the proportions of a child for a child. The scale grows with the tallest.
- **Limit**: at most eight. Who is left out is named under it.

### 9. Cord of regard

A cord between two rings: cut when hostile, hanging by a thread when wary, slack when neutral, taut when friendly and knotted when trusting. It stands beside the word and the number. When an answer changes the level, the cord moves once, but not where the reader has asked for reduced motion.

### 10. Swatches

The outfit as two cut pieces of cloth in its colors and its fabric, and skin, hair and eyes as dabs of paint.

- **Tables**: 32 skins, 23 hairs, 27 eyes and 12 fabrics, chosen from the descriptions. A color without an entry is left out.
- **Outfits without a fabric**: plain cloth with the word "Outfit". Most persons have one of these.
- **What is no cloth**: some outfits put a color on iron, straw or paint. `NoMainPiece` and `NoAccentPiece` list them, and they get no piece.
- **Another fabric**: some texts give one of the two colors to another material, such as a wool cloak over a linen dress. `OtherMain` and `OtherAccent` list them.
- **A new outfit** of one of these kinds needs a line in its list, or its swatch says something else than its sentence.

### 11. Craft mark

A leather badge with the glyph of the vocation, and one, two or three stars for apprentice, journeyman and master. A person under cover has no grade in the view and gets no mark at all.

### 13. Frame by wealth

The frame around a portrait or a full-body picture is richer the richer the household: `modern` for Destitute, `classic` for Poor, `geometric` for Common, `art-deco` for Comfortable and `victorian` for Rich. All five read at 130 pixels. `art-deco` looks a little louder there than `victorian`.

## What was checked

- All tests pass (592 and 97), and the reference hashes of the world are unchanged.
- The play demo ran in Chromium with four saves, in the light and the dark theme and at 375 pixels: a capital with 544 persons, a village, land before and after a survey and after a talk, a household of eight, a person under cover, and one change of the regard, from neutral to friendly. No errors in the console.
- Without the page: every color, fabric, race, bedrock and resource has its entry, and the cut was drawn for 8,648 hamlets without a label over another.
- Pictures under the frames were stand-ins: ComfyUI was off.
- Not checked: Firefox and Safari, a screen reader, and pictures from ComfyUI.

## To rule on

1. **All eleven at once.** The card of a person is long now, and so is the sheet of the player. An element can be taken out by its one call in the page.
2. **Lifespan on show (7).** The candles make old age plain at a glance. The ages are in the list already.
3. **Wealth on the frame (13).** It says in the picture what the card says in words.
4. **The constellation (12).** Built beside the list of abilities. It could replace it as long as the numbers stay readable.
5. **The missing mark (11).** A person under cover has work but no grade and no badge, which can make a player suspicious. The missing grade was there before.
