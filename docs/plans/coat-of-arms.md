# Plan: the coat of arms of a kingdom

Status: implemented 2026-12-13. The user asked for the implementation without ruling on
the points of the part "To decide" one by one, so the recommendations were built; the user
had ruled on the picture (point 8). The rule is in
[society-generation.md](../society-generation.md) section 4.11. This document keeps what
was asked, what was weighed and, at the end, what was built and where it differs. Where the
two differ, the rule document holds. The material is
[research/heraldry-coat-of-arms-generation.md](../research/heraldry-coat-of-arms-generation.md)
(2026-11-18). Its section 7 is a proposal for every bearer at once. This plan is the first
cut of it: one coat for a kingdom, built so that a ruling family and the player can follow.

## What was asked

On 2026-12-13 the user asked for a plan for the generation of coats of arms. The first use
is a coat of arms for a kingdom. Later it is to reach the ruling families and the player.
The user asked to consider a list of favoured flora and fauna on a race, if it would help.

## What exists

The research note found the map side ready and the society side missing. Most of what it
missed exists since.

| Input | Where | What it gives a coat |
|---|---|---|
| The ruling faction | `Kingdom.Ruling`, Planned stage | Its `Type`, its `Form` (crown, hold, temple state), its `LeadRace`, its `Seat` and its `Vocations` |
| The two colors of a faction | `Faction.MainColor`, `SecondaryColor` (society 4.9) | The rule already calls them "the field of its banner" and "the device on the banner", and the secondary color already stands out against the main one by lightness. That is the rule of tincture in a plain form |
| Fauna and flora | `Fauna.All` (167 kinds), `Flora.All` (208), and 3 to 6 of each on every hamlet (`HamletForm`, map 13.4) | The charges. The list holds what the note missed: lion, golden eagle, grey wolf, raven, falcon, crane, brown bear, and 40 monsters (griffin, unicorn, dragon, phoenix) where the Supernatural is high |
| The texts of a kind | `Description` of a kind of fauna and flora | "The text a picture of it is drawn from" (map 13.4): what a painted coat needs |
| The beliefs | `Faction.Belief`, `Aspect.Symbol` ("Scale", "Rose", "Open Hand") | The charge of a temple state. belief-system.md already says that the symbol is also the emblem |
| The tools | `Tool.EmblemWeight` (society 8.1) | The charge of a guild that rules |
| The wonder | `Kingdom.Wonder` | A figure only this kingdom has |
| The land | `Kingdom.HasSeaAccess`, the facts of the Prospect of the seat (coast, river, mouth), the elevation of its county | The ordinary and its line: a wavy band for water, a chevron for mountains |
| Favourite colors | `Race.FavouriteColors` | A third color, where a coat needs one |

What does not exist: a rank and an age of a faction, an overlord, a name with a meaning to
pun on (the kingdom name is drawn from name models), and links between families beyond the
household. So this cut has no exterior (helm, crest, supporters), no inheritance, no
canting and no marshalling.

`Kingdom.Color` exists and is "not generated yet". This plan does not fill it (see "To
decide", point 9).

## Would favoured flora and fauna on a race help

Yes. Without them the charge can only come from the land, and the land alone is a poor
source for three reasons.

- **Most of what lives in a kingdom is no emblem.** A hamlet draws 3 to 6 kinds out of 167,
  and the list is a list of the living world: lemming, leech, biting swarm, tsetse fly.
- **The land says nothing about the people.** Two kingdoms of temperate forest, one of the
  Elves and one of the Orcs, would draw from the same animals. With a list on the race the
  kingdoms of one race look like kin, and the land tells them apart.
- **Real arms show animals the bearer never saw.** The lion is on about 15 % of medieval
  arms (the note, 7.1), far from any lion. A favoured kind need not live in the kingdom.

The two sources work best together: a favoured kind that also lives in the kingdom weighs
most, and the answer to "why a bear?" is then both "the Amberbloods hold the bear dear" and
"there are bears here".

**The lore already holds most of the table.** Counted on 2026-12-13 by a search for the
names of the races in the `Lore` of the kinds: 235 mentions. 24 of the 28 races are named by
one or more kinds of fauna and all 28 but the Saltroad folk by one or more kinds of flora.
"Elves say the squirrels planted the first oak woods." The table below is a first draft
from those mentions, the dearest first. A mention is not always fondness, so every row must
be read against the lore and [races-basis.md](../races-basis.md) before it is data.

| Race | Fauna | Flora |
|---|---|---|
| Northmen | Whale, Moose, Walrus, Capercaillie | Spruce, Birch, Scots pine |
| Midlanders | Red deer, Grey wolf, Aurochs | Flax, Lavender |
| Saltroad folk | Gold-digging ant | none in the lore |
| Sunlanders | Lion, African elephant, Cattle, Leopard | Baobab, Acacia, Sorghum |
| Grass riders | Horse, Golden eagle, Grey wolf, Griffin | Feather grass, Tulip |
| Rainkeepers | Tiger, Asian elephant, Peafowl, Cobra | Lotus, Banyan and sacred fig, Mango |
| Canal folk | Otter, Silkworm | Peony, Bamboo, Mulberry |
| Elves | Hercynian stag, Red squirrel | Yew, Giant conifers, Elven sapflower |
| Dwarves | Wild sheep and ibex, Snow leopard, Hill drake, Griffin | Gentian and arnica, Glowcap |
| Halflings | Honeybee, Red fox, Tortoise, Waterfowl | Apple, Hawthorn, Clover and lucerne |
| Gnomes | none in the lore | Beech, Cep |
| Orcs | Wild boar and pig, Onager | Cedar, Wormwood |
| Hoarkin | Polar bear, Walrus, Woolly mammoth, Ringed seal | Arctic poppy |
| Hearthbloods | Musk ox, Snowy owl, Yak, Rime drake | Frost-lotus, Dwarf willow |
| Widegaze | Giraffe, Sheep, Storm crane | Tallgrass |
| Amberbloods | Brown bear | Larch, Elderwood |
| Brinefolk | Bactrian camel | Saxaul, Myrrh tree |
| Duskreaders | Horned viper, Gazelle and oryx, Basilisk | Mirage lily, Mesquite |
| Noonfolk | Hyena, Quelea | Sunflower, Sisal and agave |
| Boughwalkers | Jaguar, Parrot and macaw, Canopy spinner | Kapok, Cacao |
| Shoalfolk | Bull shark, Dugong, Roc, Fiddler crab | Mangrove, Coconut |
| Swiftborn | Sloth | Olive, Grape vine, Saffron crocus |
| Flinchless | none in the lore | Coneflower, Yarrow |
| Lanternkin | Firefly | Foxfire |
| Stillfaces | none in the lore | Lime, Truffle |
| Twofold | none in the lore | Flame of the forest |
| Bitterbloods | Python, Monitor lizard, Poison frog | Rafflesia, Fever-bark tree |
| Catfolk | Lion, Cougar | Valerian |

The draft is thin where the lore is: four races have no fauna, and the Midlanders have no
oak, no rose and no lion. Those rows need kinds the lore does not name yet, and the lore of
the kind should then say why, so that the two stay one story.

The lists would also serve what the plan does not build: the accessories and the patterns
of the looks, the name of an inn, the temple of a belief, a quest. That is a second reason
to put them on the race and not in a table of the coat rule.

## The proposal

### The model

**On a race** (`model/static/Race.cs`, society section 2):

- `FavouredFauna` and `FavouredFlora`: two lists of kinds, the dearest first, like
  `FavouriteColors`. Empty is allowed. Three or four of each is enough.

**On a kind of fauna and of flora:**

- `Emblem`: the word of the kind on a coat, or null. "Stag" for the red deer, "boar" for
  "Wild boar and pig", "oak" for the oak. A kind without the word is never a charge: the
  word is both the switch and the name, so the blazon needs no "Sable and marten". About a
  hundred of the 375 kinds would have one.

**New lists of the reference data**, each a `StaticType<T>`, a new value last:

| List | Values | Note |
|---|---|---|
| `ArmsSource` | Race, Land, Belief, Vocation, Wonder, Form, Water, Height | What gave a part of the coat: the answer to "why does it have a ship?" |
| `FieldDivision` | Plain, PerPale, PerFess, PerBend, Quarterly, PerChevron | How the field is parted |
| `Ordinary` | Fess, Pale, Bend, Chevron, Cross, Saltire, Chief, Base, Bordure | The bands |
| `OrdinaryLine` | Straight, Wavy, Indented, Embattled | The edge of an ordinary |
| `Figure` | Crown, Tower, Ship, Anchor, Sun, Moon, Star, Sword, Key, Mountain, Bridge, Wheel, and so on | Charges that are no kind of fauna or flora, no tool and no symbol of a belief. Each names the `FactionForm`s it fits |

**The coat** (`model/helpers/CoatOfArms.cs`, a record, as `HamletForm` is):

| Part | Holds |
|---|---|
| `Division`, `FieldColors` | The division and its one or two colors. The first is the main color of the ruling faction |
| `Ordinary`, `Line`, `OrdinaryColor`, `OrdinarySource` | The band, or null |
| `Charge` | What the figure is: exactly one of a `Fauna`, a `Flora`, a `Tool`, an `Aspect`, a `Figure` or the `WonderType` of the kingdom. Null in a coat without a figure |
| `ChargeCount`, `ChargeColor`, `ChargeSource` | 1 or 3; the secondary color of the ruling faction; where the charge came from |
| `Blazon` | The coat in words, computed: "Red, a gold bear" |

`Kingdom.Arms` holds it: `internal set`, from the Planned stage on, null in a kingdom
without a ruling faction, as `Kingdom.Name` is. It is derived data and comes back identical
after an eviction, with the rest of the Planned stage.

This is a small part of the `Achievement` of the note (7.3). It keeps the two points of
that design that matter later: every part says where it came from, and the coat says what
is on it, not where it is drawn.

### The rule

Stage: Planned, after the wonder, the beliefs and the factions. It reads its own kingdom
only. A kingdom without a ruling faction has no coat.

```
1. charge pool   every candidate with a weight and a source
2. layout        one draw by weight
3. charge        one draw by weight from the pool, when the layout has a figure
4. ordinary      one draw by weight, when the layout has a band; the land leans kind and line
5. colors        field = main color, figure = secondary color; a third color when needed
```

**1. The charge pool.** Every candidate is a kind with an `Emblem`, a tool, the symbol of a
belief or a figure.

| Source | Candidates | Weight |
|---|---|---|
| Race | The favoured fauna and flora of the lead race of the ruling faction | favoured weight / k for the k-th of its list, fauna and flora counted apart, as the colors are (society 4.9). Times the home factor when the kind also lives in the kingdom |
| Land | The kinds of the final forms of the land hamlets of the kingdom | land weight · the share of the land hamlets that hold the kind · the weight of its type. The hamlets of the county of the seat count double |
| Belief | The symbol of the belief of the ruling faction, when its type is Belief | belief weight |
| Vocation | The tools of the vocations of the ruling faction, when it gathers any | vocation weight · `EmblemWeight` |
| Wonder | The wonder of the kingdom | wonder weight, more for a rarer `WonderRarity` |
| Form | The figures that name the form of the ruling faction | form weight |

- A kind that is both favoured and of the land is one candidate with the two weights added,
  and its source is Race.
- The weight of a type: a beast and a monster weigh more than an animal, an animal more
  than a critter; a tree and a flower more than a herb. One number per `FaunaType` and
  `FloraType` in the Parameter Set.
- An empty pool gives a coat without a figure: the layout is drawn among those without one.

**2. The layout.** Starting weights, between the plain early arms and the tables of the
note (7.5). A realm is old and its coat is simple: one figure in most.

| Layout | Weight | Example |
|---|---|---|
| Plain field, one figure | 40 | Red, a gold bear |
| Plain field, a band and one or three figures | 20 | Blue, a white wavy band between three gold ships |
| Plain field, three of one figure | 15 | Green, three white roses |
| Parted field, one figure | 15 | Parted down the middle black and blue, a gold eagle |
| Plain field, a band alone | 7 | Gold, a black chevron |
| Parted field alone | 3 | Quartered red and white |

**4. The ordinary.** The land leans the draw, and a lean that takes gives the source:

- sea access, or a seat on a coast or a river: the line Wavy weighs more, on a fess, a
  bend or a base (source Water),
- a seat in a county of mountains or hills: the chevron, and the line Indented (Height),
- a ruling faction that holds a city by its walls (a hold, a merchant republic): the line
  Embattled (Form).

**5. The colors.** No color of the factions changes. The field is the main color and the
figure the secondary color, so the coat is the banner section 4.9 describes. A third color
is drawn only for a band or the second half of a parted field, by the weights of section
4.9 over the favourite colors of the lead race:

- a band lies on the field: its color stands out against the main color by the color
  contrast of section 4.9,
- the second half of a parted field lies under the figure: its color stands out against
  the secondary color.

So the rule of tincture holds by construction, as in the note (7.8), and nothing is drawn
and thrown away.

**The draws.** One sfc32 generator per kingdom, seeded with `hash4(seed, purpose, i, j)`,
with the numbers taken in a fixed order: the layout, the charge, the count, the ordinary,
its line, the third color. Every weighted draw walks its candidates in the order of the
reference data (the fauna, the flora, the tools, the aspects, the figures, the wonder). The
purpose is assigned in society-generation.md; 0x5001 is free today (the society uses 0x4a01
to 0x4f08). Every weight above is a new parameter of the Parameter Set with a
`[Description]`.

**Two kingdoms with the same coat.** The rule reads no neighbour, so it cannot prevent it,
and a kingdom only gains, so a later stage cannot repair it. The colors already differ
between most kingdoms of one race, and the land and the wonder differ. Measure it (below)
before adding a rule.

### The words

`Blazon` is plain language built from the names of the reference data: the color names of
`Color` (there are 24, not the seven tinctures), the `Emblem` of a kind, the name of a tool
or a figure, the `Symbol` of an aspect. No Norman French: the 28 races have no reason to
speak it, and a player reads "Red, a gold bear" at once. The count is said, the place is
not.

### The picture

The user ruled on 2026-12-13: the coat is a picture made by ComfyUI, as a portrait is.
There is no drawn set of charges and no SVG of the coat.

`Portraits` makes it, and it is no generation code: the coat of the model is the record
and its words, and the picture is a file beside the portraits.

- **The text.** A `CoatPrompt` beside `PicturePrompt` writes it from the `CoatOfArms`, and
  knows no model and no workflow. It opens with the `ImageStyle` of the world, then says a
  heraldic shield seen straight on, the field with its division and its colors, the band,
  and the figure with its count and its color. For a kind of fauna or flora it adds the
  `Description` of the kind, which map 13.4 keeps for exactly this, so an invented kind
  (a hercynian stag, a rime drake) looks the same on every coat. A tool, the symbol of an
  aspect and a figure are said by their names; the wonder by the sight of its type. It
  closes with the `ImageBackground`.
- **The colors** are said by the names of `Color`, as the outfit of a person is.
- **The workflow.** The one of the portrait, as an entry of `ImageWorkflow`. A coat needs
  no second picture made from the first.
- **The store.** `PictureStore` keeps it in `pictures/<world seed>/` under the kingdom,
  with the text file that says what it was made from, so a change to `CoatPrompt` makes
  every coat again the next time it is asked for.
- **The seed** follows from the world seed and the kingdom, through `Hashing` with a
  purpose of its own: 0x7b04 is free (0x7b01 to 0x7b03 are the portrait, the full-body
  picture and the player).
- **The command.** `dotnet run --project Portraits -c Release -- coat 0 0` for the coat of
  a kingdom, and `prompt` shows its text.
- **The map demo** shows the picture in the info of a kingdom, beside its name and the
  blazon (`/api/kingdom/picture/coat`): a stored one at once, a new one from ComfyUI, and
  without ComfyUI the blazon and its color swatches with the reason.

Not tested, and the first thing to try once the rule gives coats: whether the image model
keeps the two exact colors, a count of three and a band where the text says. One figure on
a plain field is the easy case and 40 % of the coats. If the hard layouts fail, the remedy
is in the weights of the layouts or in a workflow of its own, not in the model: the blazon
stays the truth, and a picture that contradicts it is made again.

## To measure before the weights are fixed

On the 200 kingdoms of [kingdom-statistics.md](../kingdom-statistics.md):

- how many kinds with an `Emblem` a kingdom holds, by type, and how often a favoured kind
  of the lead race lives in the kingdom: this sets the home factor and the land weight,
- the share of each source among the charges: the race should lead without owning the
  draw. A first aim: Race about half, Land a quarter, the rest a quarter,
- how many kingdoms share a coat with another kingdom of the 50 of its seed, and with a
  kingdom next to it,
- the commonest charge and its share: no kind should be on more than about a tenth of the
  coats, the lion's old share (15 %) being the upper mark.

## Later

Not part of this plan. Each needs a ruling when it comes.

- **Ruling families.** The household of the head of the ruling faction bears the coat of
  the kingdom, or a coat of its own that the kingdom took. The other households of the
  faction difference it: another color, a bordure, a second figure. This needs the links
  between households, and it is where the rule first reads another coat.
- **The other factions.** An opposition and the lesser factions get a coat by the same
  rule with their own colors, type and seat. Within a kingdom they can be told apart in
  slot order, as their main colors are.
- **Cities and towns.** A wall or a tower, the facts of the Prospect, the colors of the
  kingdom. Settled stage.
- **The player.** The start demo names "a color and a coat of arms" of the family as not
  generated (player-start.md). The player's home is a household, so it follows the ruling
  families. Whether the player composes a coat in the creation, and what it costs, is a
  question of that plan.
- **Traditions.** The note (7.4) gives each race a tradition: a shield shape, full arms or
  a clan mark or colors only. This cut treats every race alike. A shield shape per race is
  one more phrase of the text of the picture and can come first.
- **The exterior, canting, marshalling.** They wait for rank, for names with a meaning
  and for family links.

## To decide

1. **Favoured flora and fauna on a race.** Recommended: yes, two lists on `Race`, the
   dearest first, read by the coat rule and open to the looks later.
2. **Must a favoured kind live where the race lives?** Recommended: no. A test holds only
   that every race has one or more favoured kinds with an `Emblem`.
3. **The `Emblem` word on a kind**, against a weight per kind like `Tool.EmblemWeight`.
   Recommended: the word. It is needed for the blazon anyway, and the weight follows the
   type.
4. **Whose coat it is.** Recommended: the kingdom's, on `Kingdom.Arms`, made from the
   facts of its ruling faction, as `Kingdom.Name` is "the name of the realm of the ruling
   faction". The alternative is `Faction.Arms` on the ruling faction only, which reads
   better once every faction has one.
5. **The colors.** Recommended: the two colors of the ruling faction as they are, so no
   world changes and the coat and the livery agree.
6. **The wonder as a charge.** Recommended: yes, with a low weight. A wonder "changes
   nothing of its hamlet", and this changes none: the coat only shows it. The picture
   says it by the sight of its type, which may be too much for a figure on a shield: try
   it with the first pictures.
7. **Equal coats in two kingdoms.** Recommended: accept it, as the note argues history
   did (its 3.3), and measure the rate.
8. **How the coat is shown.** Ruled on 2026-12-13: a picture made by ComfyUI, as a
   portrait is (the part "The picture"). Open under it: whether the coat uses the
   workflow of the portrait or one of its own, which the first pictures decide.
9. **`Kingdom.Color`.** It is on the model and nothing fills it. The main color of the
   ruling faction is the natural value. This plan leaves it alone: say whether it should
   be filled, or removed.
10. **The language of the blazon.** Recommended: plain language only.

## Steps

1. The table of favoured fauna and flora, read against the lore, and the `Emblem` words.
   `Race`, `Fauna`, `Flora`; society section 2, map 13.4, races-basis.md and
   adding-a-race.md with them.
2. The lists `ArmsSource`, `FieldDivision`, `Ordinary`, `OrdinaryLine` and `Figure`, and
   the record `CoatOfArms`. README.md gets the concept first: it is the source of the name.
3. The measurements above, with a first version of the rule.
4. The rule: `WorldGenerator/Arms/ArmsRules.cs`, called by `PlanBuilder` after the
   factions; the parameters; society-generation.md gets a section "The coat of arms" after
   4.10, and its open point "A charge on the banner" in 4.9 goes.
5. The picture: `CoatPrompt`, the command `coat` and the store in `Portraits`, with
   `PortraitTests` holding the text of a coat against its record. Try the six layouts on
   ComfyUI before the weights of the layouts are fixed.
6. The map demo: the blazon and the picture in the info of a kingdom.

## Tests

- `ArmsTests`, without a world: every race has a favoured kind with an `Emblem`; no kind
  is twice in a list of a race; every `Figure` names a form.
- On the kingdoms of the default seed: a kingdom with a ruling faction has a coat and one
  without has none; the field is the main color and the figure the secondary color; a band
  and a second half stand out as the rule says; the source of every part is one the rule
  can give.
- A reference hash of the coats of the planned kingdoms of the default seed.
- The existing hashes must not move: the rule draws from a purpose of its own and changes
  nothing an earlier rule wrote. `EvictionTests` and the test of the order of generation
  cover the coat with the rest of the Planned stage.

## As built

Built on 2026-12-13 as proposed, with the recommendations of "To decide" (points 1 to 7
and 10), the ruling on the picture (point 8) and `Kingdom.Color` left alone (point 9).
What differs from the proposal, and what the measurements changed:

- **Water is narrower.** The proposal counted sea access, or a seat on a coast or a
  river. Measured, 187 of 200 kingdoms were water then: nearly every seat lies on a
  navigable river. Water is now a seat on a coast, a harbour, a river mouth or a great
  river (30 hamlets drained): 64 of 200.
- **Height is read from the kingdom.** The proposal read the county of the seat. Two of
  200 seats lie in hills or mountains. Height is now a quarter or more of the land
  hamlets in such counties: 45 of 200.
- **The land weighs less than proposed.** A kingdom holds about 90 kinds of fauna and 100
  kinds of flora with an emblem, so the land took 55 % of the figures at the first
  weights and gave a northern kingdom a coconut palm. With the land weight at 1.5 the race
  gives 58 % of the figures and the land 25 %.
- **A favoured kind of flora weighs half** of a favoured kind of fauna (favoured flora
  factor). The proposal weighed the two alike.
- **The share of a tool and of a figure of the form.** The tools of the vocations share
  one weight by their emblem weights, and the figures of a form share one alike, so a
  guild of many trades weighs as much as a guild of one.
- **The wonder** weighs more when it is rare by the weights of `WonderRarity`: three times.
- **A field color distance** was added: the second color of a parted field is kept apart
  from the first, after "Quartered Yellow and saffron" came up in the first measurement.
- **A parted field without a figure** takes the secondary color as its second color, and
  the division of a parted field is drawn with the number of the band.
- **A band can have no source.** `OrdinarySource` is null for a band that no lean gave.
- **`Figure`** holds 20 figures, and every form of faction has one or more.
- **The record** has one color for the field and one for a second half (`Field`,
  `SecondField`) and not a list, and the figure is an `ArmsCharge`.
- **The emblem words**: 146 kinds of fauna and 144 kinds of flora have one, more than the
  hundred the proposal guessed.
- **The favoured kinds** are the draft table of this plan, unchanged: read from the lore,
  with no kind added and no lore written. The thin rows are still thin.
- **The picture** uses the workflow of the portrait. Six coats of the default seed were
  made, one of each layout, and each held its blazon: the colors, the count of three, the
  band with its edge and the division. The description of a kind names its natural
  colors, so the text says that the figure stays in its color whatever colors the
  description names.
- **The map demo** shows the stored picture at once and makes a new one only when its
  button is pressed, so that looking at the map asks nothing of ComfyUI.
- **The reference hash** of the coats is in `ArmsTests`, over 24 kingdoms of the default
  seed, and not in the digest of the Planned stage: the existing hashes did not move. So
  `EvictionTests` and the test of the order of generation do not hold the coat, against
  "Tests" above: only the reference hash of `ArmsTests` does.
- **The text of the picture** says a tool, a figure and a wonder with their description
  too, word for word, as a kind; only the symbol of an aspect is said by its word alone.
- **The test of the text** of a picture is in `ArmsTests`, not `PortraitTests`.

The measurements the part "To measure" asked for are in society-generation.md section
4.11, "Measured".

## Favoured figures

Added on 2026-12-13, after the plan was built. The user asked whether the races could
have a list of favoured symbols as text, so that the moon, the sun or a mountain could be
used for a race, and accepted the answer: yes, as values of the list `Figure` and not as
text. A figure has a description a picture is drawn from, a test can hold a value, and
another rule can read it; a word of text gives none of the three.

- `Race.FavouredFigures`, the dearest first, beside the favoured fauna and flora. 27 races
  name one or two; the Boughwalkers name none.
- `Figure` grew from 20 to 42: 22 figures that name no form (sun, moon, star, river,
  flame, wave and 16 more). A figure must name a form or be favoured by a race.
- In the draw a favoured figure weighs as a favoured kind of fauna in the same place
  (favoured figure factor 1), without the home factor, and its source is Race.
- Measured on the same 200 kingdoms: the race gives 64 % of the figures (58 % before) and
  the land 23 %; 40 of 182 figures are of the list of figures, 31 of them from the race.
- The table is a first reading of the lore of the races, and judgement where the lore
  names no thing (society-generation.md Appendix A).
- A favoured figure can look like the symbol of a belief (the sun and the sun disc). It
  was allowed: the source of the figure says which it is.
- Two pictures were made. The star held; the model draws a star with five points whatever
  the text says, so the description of the star says five. Three spears first came out
  with four heads: the text placed every three "two above and one below". A `Figure` now
  says whether it is tall, and three of a tall figure, or of a tool, stand upright side by
  side. The three spears held after that. Three tall figures beside a band are not tried.
- Only the reference hash of the coats moved.
