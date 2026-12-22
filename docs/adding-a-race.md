# Adding a race

The races are reference data, written out in code: a race is a value of `Race` in
[model/static/Race.cs](../model/static/Race.cs), and `Race.All` is the list, in the order
the values are declared. No file loads a race, so a race is added in the code. There are
two steps, and they differ a lot in work:

- **Try it out**: give the race its value and its place words, and look at the kingdoms it
  gives.
- **Make it a race of the world**: change everything that goes with the list. This touches
  code, tests and five docs.

The rules behind both are in [society-generation.md](society-generation.md) sections 2,
3 and 4, and the list is its Appendix A. The term Race is defined in the
[readme](../README.md).

A change to the list changes the derived data of every foundation, so the reference hashes
of the tests are set again (step 3). Once the project is out of active development it is a
new generator version (readme, "Reference data").

## 1. Decide what the race is

A race is twenty-one things, the arguments of its value:

| Argument | What to decide |
|---|---|
| `id` | The id the race is known by in data that is written out: camelCase like `frostFolk`. Two races with the same id stop the program when the list is first read. |
| `name` | The name shown for the race. |
| `common` | How common the race is in the world (see the frequencies below). |
| `habitat` | How well the race lives in each of the 17 biomes: 1 tolerated, 2 good or 3 native. A biome that is left out is avoided. |
| `leaning` | How much the race leans to each of the six types of faction, 0 to 3. Every type must have a value. |
| `description` | What a person of the race looks like: build, skin, hair, eyes, dress and the marks that tell the race apart. It is written for a reader: no picture is drawn from it. |
| `lore` | Where the race comes from and what it tells about itself. |
| `portrait` | What a head-and-shoulders picture shows of every person of the race: the head, the face, the ears, the neck and the marks that tell the race apart. It is written for the image model: only what can be seen, no clothes, and no color or hairstyle that differs from person to person, since the looks of the person say those. |
| `fullBody` | What a full-body picture shows beyond `portrait`: the build, the proportions, the limbs and the marks of the body. A full-body picture is drawn from both. |
| `showsExpression` | False for a race whose `portrait` says that its face is still, such as the Stillfaces: a portrait of it then says no expression from the facets of the person (society-generation.md section 9, "The expression"). Left out, it is true. |
| `human` | Optional. `true` for a human people. A kingdom whose ruling faction it leads is then named from the word lists of the human races (society-generation.md section 4.10). Any other race does not set it. |
| `nameStyle` | Optional. Which name model the names of the race come from: `NameStyle.Common` (British), `NameStyle.Exotic` (elven) or `NameStyle.Dark` (dark elven). Not set, the race has `Common`. |
| `heightModifier` | Optional. How the height of the land changes the frequency. Not set, the height does not matter to the race. |
| `appreciated` | Optional. The ids of the other races the race appreciates. |
| `hated` | Optional. The ids of the other races the race hates. |
| `favouriteColors` | Optional. The favourite colors of the race, the dearest first: values of `Color`. |
| `favouredFauna`, `favouredFlora` | The kinds the race holds dear, the dearest first: values of `Fauna` and of `Flora`, each with an `Emblem`. Either can be left out, not both. |
| `favouredFigures` | Optional. The figures the race holds dear, the dearest first: values of `Figure`. |
| `skinColors` | Optional. The skin colors a person of the race can have, the commonest first: values of `SkinColor`. Not set, the looks of its persons hold no skin color. |
| `eyeColors` | Optional. The same for the eyes: values of `EyeColor`. |
| `hairColors` | Optional. The same for the hair before it greys: values of `HairColor`. A race without hair has none. |
| `heightCm` | Optional. The height of a grown man of the race, in cm. Not set, it is 172. |
| `build` | Optional. The weight of a grown person in kg per square metre of its height: 20 slight, 23 middling, 27 stout. Not set, it is 23. |
| `grownAge` | Optional. The age at which a person of the race is fully grown, in its own years: what 18 is to a human. Not set, it is 18. A race with `human: true` cannot set it. |
| `lifespan` | Optional. The age a person of the race lives to, in its own years: what 60 is to a human. Not set, it is 60. It is above the grown age. A race with `human: true` cannot set it. |
| `abilities` | Optional. How the race leans the abilities of its persons, −3 to 3 for the abilities it names. A human race names none. |
| `facets` | Optional. How the race leans the facets of its persons, −20 to 20 for the facets it names. A human race names none. |
| `convictions` | Optional. How the race leans the convictions of its persons, −20 to 20 for the convictions it names. |
| `skills` | The skills the race unlocks and boosts (society-generation.md section 12): −2 to 3, and at most 2 for a human race. A boost of 0 only unlocks a locked skill, and a negative boost cannot stand on a locked one. Take them from the hidden trait, the way of life and the vocations of its entry in races-basis.md. `SkillTests` fails for a race that lists none. |

**The frequencies.** By the plain shares, the races share a hamlet in proportion
to their frequency in its biome. Only the proportions between the races within one biome
matter. The plain shares decide the main races of a kingdom and are the weights its races
share the land by (society-generation.md sections 3.2 to 3.4). The list builds each frequency as

```
frequency(race, biome) = habitat(race, biome) · common(race)
```

- `habitat` is 0 avoided, 1 tolerated, 2 good or 3 native.
- `common` is how common the race is in the world: 2.5 to 4 for the human races, 4 for
  Elves, 7 for Dwarves, who live from 200 m and up only, 2 for Halflings, 1.75 for Orcs,
  1 for Gnomes, 1.8 for Catfolk, and 1 or 0.5 for the other new races.

Follow the same scheme, so the new race compares to the others. A race with `common` 1
that is native to a biome gets 3 there, against 10.5 for Midlanders in Temperate grassland.

The biomes, in the order of `Biome.All`, are: `IceAndSnow`, `Tundra`, `ColdSteppe`,
`BorealForest`, `ColdDesert`, `TemperateGrassland`, `WoodlandAndShrubland`,
`TemperateMixedForest`, `TemperateBroadleafForest`, `TemperateRainForest`, `HotDesert`,
`ThornScrub`, `Savanna`, `TropicalDryForest`, `TropicalRainForest`, `Mangrove`, `Volcano`.

**The height modifier.** A list of control points `(height in m, factor)`. The factor
multiplies the frequencies of the race. It runs in a straight line between two points and
is constant below the first and above the last. Two points at the same height make a step.

| Points | Meaning |
|---|---|
| `(200, 0), (200, 1)` | Only from 200 m and up |
| `(200, 1), (200, 0)` | Only below 200 m |
| `(100, 0), (300, 1)` | Fades in: none below 100 m, half weight at 200 m, full weight from 300 m |

**The heights of the land.** A height modifier acts on the mean height of a land hamlet,
so pick its heights from how the land is spread. Measured on 8,394 land hamlets of 50
kingdoms (the 25 kingdoms around kingdom 0,0 of the seeds `cellgen` and `gameworld`) with the
default Parameter Set:

| Share of the land hamlets below | Height |
|---|---|
| 5 % | 23 m |
| 10 % | 37 m |
| 25 % | 77 m |
| 50 % (the median) | 155 m |
| 75 % | 270 m |
| 90 % | 432 m |
| 95 % | 629 m |
| 99 % | 1,084 m |
| 100 % (the highest hamlet) | 2,000 m |

| Height band | Share of the land hamlets | Share of the potential population | Persons per km² |
|---|---|---|---|
| 0 to 50 m | 15.0 % | 16.3 % | 0.155 |
| 50 to 100 m | 17.6 % | 18.1 % | 0.145 |
| 100 to 200 m | 29.2 % | 31.0 % | 0.145 |
| 200 to 300 m | 17.7 % | 17.8 % | 0.140 |
| 300 to 500 m | 12.8 % | 11.6 % | 0.125 |
| 500 to 750 m | 4.5 % | 3.4 % | 0.105 |
| 750 to 1,000 m | 1.9 % | 1.3 % | 0.100 |
| 1,000 to 1,500 m | 1.2 % | 0.5 % | 0.060 |
| 1,500 to 2,000 m | 0.2 % | 0.03 % | 0.025 |

| A race that only lives from | gets this share of the land hamlets | which feed this share of all persons |
|---|---|---|
| 100 m and up | 67 % | 66 % |
| 200 m and up | 38 % | 35 % |
| 300 m and up | 21 % | 17 % |
| 500 m and up | 8 % | 5 % |
| 1,000 m and up | 1.4 % | 0.5 % |

- The land is low. Half of it lies below 155 m and nine tenths below 432 m. A limit above
  500 m leaves a race with very little land.
- High land also feeds fewer persons per km², so a highland race gets less than its share
  of the land suggests.
- These are the heights of hamlets, the mean over 64 km² or more. Peaks in the height map
  are higher than the highest hamlet.
- The two seeds differ a little: 39 % of the hamlets lie at 200 m or higher in one and
  37 % in the other.

The biome and the height are not independent: cold biomes lie higher, deserts lower.

| Biome | Share of the land hamlets | Median height | 10 % below | 10 % above | At 200 m or higher |
|---|---|---|---|---|---|
| Ice & snow | 7.3 % | 183 m | 36 m | 651 m | 46 % |
| Tundra | 5.9 % | 263 m | 51 m | 821 m | 58 % |
| Cold steppe | 2.9 % | 131 m | 36 m | 308 m | 30 % |
| Boreal forest | 10.0 % | 182 m | 38 m | 472 m | 47 % |
| Cold desert | 9.0 % | 115 m | 28 m | 306 m | 25 % |
| Temperate grassland | 4.0 % | 145 m | 45 m | 495 m | 38 % |
| Woodland & shrubland | 6.6 % | 188 m | 51 m | 601 m | 47 % |
| Temperate mixed forest | 5.5 % | 184 m | 59 m | 529 m | 45 % |
| Temperate broadleaf forest | 6.1 % | 171 m | 37 m | 498 m | 42 % |
| Temperate rain forest | 7.1 % | 144 m | 25 m | 395 m | 37 % |
| Hot desert | 10.1 % | 114 m | 30 m | 287 m | 22 % |
| Thorn scrub | 5.0 % | 164 m | 50 m | 338 m | 40 % |
| Savanna | 6.4 % | 181 m | 48 m | 401 m | 42 % |
| Tropical dry forest | 7.6 % | 140 m | 36 m | 329 m | 31 % |
| Tropical rain forest | 4.1 % | 161 m | 35 m | 396 m | 38 % |
| Mangrove | 2.4 % | 119 m | 23 m | 308 m | 26 % |

Volcano is not in the table. It came after the measurement and is 0.07 % of the land:
single hamlets of mountains counties, about one in nine kingdoms.

So a hot desert race that only lives from 200 m and up has about a fifth of the hot
desert, and a tundra race with the same limit keeps more than half of the tundra.

**The leaning.** One number from 0 to 3 for each type of faction: `Family`, `Race`,
`Vocation`, `Belief`, `Magic` and `Place`. 3 is the kind of group the race forms first, 2
one that fits it, 1 one it seldom forms and 0 one it never forms. The leaning weighs the
race when the type and the lead race of a faction are drawn
(society-generation.md section 4.4). A race that leans 3 to Race and 0 to Place is a people
under its chiefs wherever it leads, and never a free town.

**The appreciated and the hated races.** Two lists of ids of other races. To appreciate
is to trade with a people, live well beside it or look up to it. To hate is to fear it,
fight it or hold a grudge against it. The lists run one way, so decide both directions:
whom the new race appreciates and hates, and which of the other races should list the new
race. Read them from the relations of the race, as the list does from the
"Relations" part of races-basis.md. No generation rule reads the lists yet. They are meant
for the factions of a kingdom.

**The favourite colors.** A list of values of `Color`
(society-generation.md section 9.1), the dearest first: the colors of the dress, the
banners and the goods of the race. Three or four is enough. The main and the secondary
color of a faction are drawn mostly from the favourite colors of its lead race, the first
ones most often (section 4.9). A color the list lacks is added to `Color` first, at the
end.

**The favoured fauna and flora.** Two lists of kinds (map-generation.md section 13.4),
the dearest first: the animals and the plants of the tales, the signs and the coats of
arms of the race. Three or four of each is enough, and a kind need not live where the race
lives. The figure of the coat of arms of a kingdom is drawn mostly from the lists of the
lead race of its ruling faction (society-generation.md section 4.11). Every kind in them
has an `Emblem`, and a race names one or more: `ArmsTests` fails otherwise. Say in the
lore of a kind why the race holds it dear.

**The favoured figures.** A list of values of `Figure`, the dearest first: things of the
tales of the race that are no animal and no plant, such as the sun, a mountain or a ship.
One or two is enough, and none is allowed. A thing the list lacks is added to `Figure`
first, at the end, with no form and with a description a picture can be drawn from.

**The looks.** A race names the skin colors, the eye colors and the hair colors of its
persons: values of `SkinColor`, `EyeColor` and `HairColor`,
the commonest first (society-generation.md section 9.2). A color the lists lack is
added to its list first, at the end, with a description of what a picture shows. A race without hair
has no hair colors.

What the race wears is not on the race. A hairstyle, an outfit and an accessory each name
the races that wear them, in `WornBy.Races` (section 9.3). So a new race gets its dress by
being named there: in entries that exist, or in new values of `Hairstyle`, `Outfit`
and `Accessory` written for it. The looks of every person are
drawn from these lists in the Peopled stage (section 9.7), and one whose race lists no colors
has none.

The race needs a hairstyle and an outfit for each sex, at each wealth and at every age:
`LooksTests` fails until it has them. The child under 5 is given: a new race is in the four
groups of `RaceGroups` that wear the baby's down, the small child's hair, the swaddling
bands and the child's smock. Take it out of a group, as the Noonfolk are, when its babies
are not covered or have no hair. From 5 on it wears what names it, so give each entry the
lowest age its lore asks for (section 9.3, "The young"), and write an entry for the young
where the only entry of the race belongs to a grown person. The favourite colors of the race are the commonest colors of its outfits.

**The stats.** The stats of every person are drawn in the Peopled stage
(society-generation.md section 10). A race gives its persons their height and their build,
and leans the abilities, the facets and the convictions it names: values of `Ability`,
`Facet` and `Conviction`. An ability of 7 is the average of a grown person of a human
race, so a leaning of 2 is a people that is known for it, and 3 is the most. Read the
height and the build from the looks of the race, the abilities and the facets from what
sets its body apart, and the convictions from its way of life. The human races differ in
body and in convictions only: a race with `human: true` that leans an ability or a facet
stops the program.

**What a new race does to the world.** Adding a race does not change
how many persons the land could feed. It changes how the land is shared: the new race takes
its share from the races already there. The one exception is land where nobody lived before.
With the 28 races the only such land by the plain shares is a Volcano hamlet below
200 m: the seven human races live in every other biome and at every height between them,
and the Dwarves live on the Volcano from 200 m and up. In a world with fewer races a new
race can add persons.

**Where the new race shows up.** A kingdom holds seven races: its four main races and three
minority races (society-generation.md section 3.3). The new race is a race of a kingdom
where it is among the four largest by the plain shares, or where it has its turn for a
minority place and the land feeds at least half a person of it. A race that is never among the four
largest is in about one kingdom in eight. Elsewhere it has 0 persons.

**The turns move.** The order of the turns and the stride of the turn pattern follow from
the races of the list. So one more race gives other minority races to kingdoms all over
the world, not only where the new race lives. With 29 races a race has its turn in a
minority place once in every 29 kingdoms.

## 2. Try the race out

A world is generated with a new race once the race has two things:

1. **Its value.** Add a value at the end of `Race` in
   [model/static/Race.cs](../model/static/Race.cs), after the last race. The generation
   reads the place of a race in the list (`Index`) in hashes and tables, so a value that is
   put in between moves every race after it.

   ```csharp
   public static readonly Race Moonfolk = new(
       "moonfolk", "Moon folk",
       common: 1,
       habitat: new Dictionary<Biome, int>
       {
           [Biome.BorealForest] = 2,
           [Biome.TemperateMixedForest] = 3,
           [Biome.TemperateBroadleafForest] = 2,
       },
       leaning: new Dictionary<FactionType, double>
       {
           [FactionType.Family] = 1,
           [FactionType.Race] = 2,
           [FactionType.Vocation] = 1,
           [FactionType.Belief] = 2,
           [FactionType.Magic] = 3,
           [FactionType.Place] = 1,
       },
       nameStyle: NameStyle.Exotic,
       heightModifier: [new(100, 0), new(300, 1)],
       appreciated: ["elf"],
       hated: ["orc"],
       favouriteColors: [Color.Silver, Color.Indigo],
       skinColors: [SkinColor.VeryFairCool],
       eyeColors: [EyeColor.Grey],
       hairColors: [HairColor.SilverWhite],
       heightCm: 178, build: 21,
       grownAge: 60, lifespan: 400,
       abilities: new Dictionary<Ability, int> { [Ability.Magic] = 2, [Ability.Might] = -1 },
       facets: new Dictionary<Facet, int> { [Facet.Curiosity] = 10 },
       convictions: new Dictionary<Conviction, int> { [Conviction.Knowledge] = 15 },
       description: "To be written.",
       lore: "To be written.",
       portrait: "To be written.",
       fullBody: "To be written.");
   ```

   The description, the lore and the two texts for the pictures are needed by the compiler,
   so a race that is tried out has a line of its own for each. `PortraitTests` fails while the two texts for the
   pictures are the same, or the same as those of another race: write the two, or give each a placeholder of its own.
   `Race.OnlyFrom(200)` and `Race.OnlyBelow(200)` make the
   two step modifiers.

2. **Its place words.** Add a lexicon under `[Race.Moonfolk]` in
   [WorldGenerator/Names/SettlementNameLexicons.cs](../WorldGenerator/Names/SettlementNameLexicons.cs).
   Every race has one, and the generation stops with a message where a race without one
   names a place. To try a race out, the lexicon of a race with a like tongue will do.

Then run the demo app and look at the map:

```bash
dotnet run --project MapDemo -c Release
```

Open http://localhost:5288, turn the layer Prospects or Names on and click the map. "Under
the pointer" then lists the races of the kingdom with their persons, the minority races
marked, the factions with their lead race, and the races of the Prospect of the hamlet.
With the travel network on, it shows the settlement of the hamlet with the persons of each
race. A race that is not a race of the kingdom is not listed. The reference tests of the
Planned stage and later fail from now on: the new race has changed every world (step 3).

Check the result. A race has 0 persons in a kingdom it is not a race of, so look at more
than a handful of kingdoms. For numbers, read them in a throwaway program:
`World.Create(seed).Advance(id, KingdomStage.Planned)` gives a kingdom, and
`Kingdom.Population` holds the persons of each race with its standing: `Main`, `Minority`
or `Absent`. A race that is `Absent` everywhere and never has 0.5 persons by the plain
shares finds no land: check its biomes and its height modifier against each other, with
the tables of step 1. A race that only lives from 1,000 m and up has 1.4 % of the land,
and no hamlet lies above 2,000 m.

A race is in the list once, does not list itself, and does not list the same race as both
appreciated and hated. The program stops on an id that stands twice, on a habitat weight
outside 0 to 3, on a leaning that is missing or outside 0 to 3, on a leaning in the
stats outside its range, on a human race that leans an ability or a facet, and on an
appreciated or hated id that no race has, the last only when the relations are first read. Nothing
checks the rest. Taking a race out of the world means taking its value out of `Race`: the
compiler then points at every list that names it, and the appreciated and hated ids of
the other races are searched by hand.

## 3. Make it a race of the world

Do step 2 first and look at the numbers. Then change these together:

| Where | What |
|---|---|
| [model/static/Race.cs](../model/static/Race.cs) | Write the description and the lore of the race: the parts "Appearance" and "History and lore" of its entry in races-basis.md, each broken over source lines, a sentence or so to a line. Write its two texts for the pictures, `portrait` and `fullBody`, from the description. Add its id to the `appreciated` and `hated` lists of the races that appreciate or hate it. The value stays last in the file, as every new value of the reference data does (readme, "Reference data"), so the race is the last row of every table in the docs too. Update the counts in the summary of the type. |
| [model/static/Hairstyle.cs](../model/static/Hairstyle.cs), [Outfit.cs](../model/static/Outfit.cs), [Accessory.cs](../model/static/Accessory.cs) | Name the race in the hairstyles, the outfits and the accessories it wears (`WornBy.Races`), or add values for it, each with its description and lore. Every race needs a hairstyle and an outfit for each sex at each wealth and every age: `LooksTests` fails until it has them. [model/static/RaceGroups.cs](../model/static/RaceGroups.cs) holds the groups of races that dress alike. A new value goes last in its list, with its description, its lore and who wears it written in the manner of [research/portrait-components.md](research/portrait-components.md) (society-generation.md section 9.6). |
| [WorldGenerator/Names/SettlementNameLexicons.cs](../WorldGenerator/Names/SettlementNameLexicons.cs) | Write the lexicon of the race: its first parts and its place words for the names of its cities, towns and villages (society-generation.md section 5.3). Every tongue has place words for a city and for a town, and no first part or place word stands twice in a list: nothing checks the two. Adding a lexicon does not change the names the other races give. |
| [city-and-town-names.md](city-and-town-names.md) | Add the section of the race: what its names are built from, and 50 names. Update the counts at the top. |
| [society-generation.md](society-generation.md) section 2 | Update the count in the parameter table ("28") and the list of names below it. |
| [society-generation.md](society-generation.md) section 5.3 | Add the row of the race to the table of lexicons, and update the count of 28. |
| [society-generation.md](society-generation.md) sections 9.2 and 9.6 | Add the row of the race to the table of colors and to the table of what each race wears, and update the counts of the lists that grew. |
| [society-generation.md](society-generation.md) Appendix A | Add the row to the table. Update the height modifier table and the note below it ("The other 23 races have none"). Add the row to the table of leanings and to the table of appreciated and hated races, and the name to the rows of the races that list it. Add the row to the table of favourite colors and to the table of favoured fauna, flora and figures, to the table of grown ages and lifespans where it is not 18 and 60 (and the count in section 2), and to the table of heights, builds and leanings, and the name to its row in the table of name styles. Update the counts of the name styles in section 2. |
| [society-generation.md](society-generation.md) section 12.3 | Add the row of the race to the table of the skills of the races, with what they come from. |
| [races-basis.md](races-basis.md) | Add the entry of the race, its row in the list and in the habitat table, and the counts at the top. |
| [README.md](../README.md), Race | Update the count ("the 28 values of `Race`") and the number of human peoples. |
| [map-generation-research.md](map-generation-research.md) section 10.7 | Update the count of 28 and say where the weights of the new race come from. |
| [Icons/Races](../Icons/Races) | Draw the icon of the race: a file named by its id, such as `moonfolk.svg`, drawn like the others (a size and a view box of 32 by 32, lines of width 2, `currentColor` only, the name of the race as its `title`). Add its line at the end of the races in [Icons/index.html](../Icons/index.html), the page of all icons. `IconTests` fails until the file and the line are there. Look at the icon in that page, or tinted on the icons page of the demo app. |
| [PlayDemo/Houses.cs](../PlayDemo/Houses.cs) | Build the house of the race from the parts of `HouseModel` and add it to `Kinds`, after how the race builds in races-basis.md. How a house is drawn is in [plans/skyline-and-way-rose.md](plans/skyline-and-way-rose.md). The page of the play demo does not load until it is there, and no test checks it. |
| [PlayDemo/Weaves.cs](../PlayDemo/Weaves.cs) | Draw the weave of the race and add it to `Patterns`: a tile that repeats without a seam, after its crafts in races-basis.md. The page of the play demo does not load until it is there, and no test checks it. |
| `WorldGenerator.Tests` | Set the reference hashes that fail again: those of the Planned kingdoms in `ReferenceTests`, and those of `SettleTests` and `PeopleTests`. The hashes of the map and of its views stay: a race changes nothing before the Planned stage. A failing test prints the new hash. |

The Parameter Set holds no race, so it does not change.

Every race of the list is in the world, so more changes with it:

- society-generation.md sections 3.3, 3.4 and 5.1 and races-basis.md "Measured shares" quote
  measured shares. Measure them again (see the end of that part of races-basis.md).
- The turn pattern of the minority races is that of 28 races: the stride 6, and a turn for
  each of the 28 races in every 6 × 5 block of kingdoms. With 29 races both change.
- Every world changes, since the new race takes land from the other 28
  and moves the turns of the minority races.

Then run the tests:

```bash
dotnet test world-domain.slnx -c Release
```

## What a race does not have yet

- **Person names of its own.** The name generator has three styles (GB, elven and dark elven),
  and a race picks one of them with `NameStyle`. A new name model needs a new style in the
  code. See [NameGenerator-Reuse.md](NameGenerator-Reuse.md), "Making a new model". The
  names of cities, towns and villages are another matter: every race has word lists of its
  own for them (section 5.3).
- **Its own density.** A race changes its share of the land, not the capacity of the land.
- **Other habitat rules.** Bedrock, water, the Supernatural field and clustering per race
  are open. See the open topics of map-generation-research.md section 10.7.
