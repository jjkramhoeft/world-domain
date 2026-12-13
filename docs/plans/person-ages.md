# Plan: the two ages of a person

Status: implemented 2026-12-13. The user accepted the direction on that day (point 1 of
"To decide"), and then asked for it to be built with what this plan proposes for the other
six points: none of them has a ruling of its own. The rule is in
[society-generation.md](../society-generation.md) section 7, "The two ages". Where the two
differ, the rule document holds. The part "As built" at the end says what differs from
the proposal.

## What was asked

On 2026-12-13 the user asked for two ages on a person, and for a plan for the model and the
demo project:

- **Age**: the age of the person in years.
- **Human Age**: the age of the person in human years, calculated from the race and the age
  of the person. It is used for the pictures.
- For the seven human races the two are the same.

## What exists

- **A person has one age**, `Person.Age`, "the age in years at the start of play"
  ([society-generation.md](../society-generation.md) section 7). A household has
  `HeadAge`, the age of its head, drawn with the Stub (section 6).
- **Every race ages as the human races do.** Sections 7, 9.7 and 10 each list it as open.
  So the age the generator draws today is a human age for every race: an Elf head is 20 to
  65, and nobody is older than 90.
- **Every rule that reads an age reads it as a human age:**

  | Rule | Reads the age for |
  |---|---|
  | `PersonRules` (section 7) | The gaps of a family: a parent 16 years older, a mother at most 45, a spouse from 16, a sibling within 10 years. The working age of 14 |
  | `BeliefRules` (section 11.6) | The working age |
  | `LooksRules` (section 9) | `LowestAge` and `HighestAge` of a `WornBy`, and the greying of the hair from 35 to 55 |
  | `StatsRules` (section 10) | The life stage, the growth to 18 |
  | `PicturePrompt` | "A 30-year-old woman", "boy" or "man", and the description of the life stage |
  | `HomeFinder` and `StartHost` of the start demo | The same gaps as `PersonRules`, between the player and a household, and the stats of the player |

- **races-basis.md has a lifespan for each race**, and the reference data has none: about
  60 years for six of the human races, 500 to 600 for the Elves, about 30 for the
  Swiftborn. It names the age at which a race is grown for two: the Orcs at twelve and the
  Swiftborn at seven.

## The proposal in short

The age the generator draws stays what it is, and becomes the human age. The age in the
years of the race is new, and is made from it. So no rule of the table above changes: each
reads the human age. A world keeps its families, vocations, looks, stats and pictures, and
gains ages that fit the races: an Elf mother of 220 with a daughter of 90.

## 1. A race says how it ages

`Race` gets two numbers (section 2 and Appendix A):

| Property | Meaning |
|---|---|
| `GrownAge` | The age at which the race is fully grown: what 18 is to a human |
| `Lifespan` | The age the race lives to: what 60 is to a human, as in races-basis.md |

A human race has 18 and 60 and cannot be given anything else: `Race` refuses it, as it
refuses a human race that leans an ability. This holds the Grass riders too, whose entry
says about 55 years.

The two points make a line with one bend. `h` is a human age, `a` the age of the race:

```
a(h) = h · GrownAge / 18                                   for h ≤ 18
       GrownAge + (h − 18) · (Lifespan − GrownAge) / 42    for h > 18
```

The line goes on past the lifespan at the same slope, as a human of the generator can be
90. `Race` holds the two directions:

| Method | Gives |
|---|---|
| `Race.HumanAgeOf(age)` | The human age of a person of the race at an age: the whole number `h` with `a(h) ≤ age < a(h + 1)` |
| `Race.FirstAgeOf(humanAge)`, `Race.LastAgeOf(humanAge)` | The first and the last age of the race that is this human age. No age at all where the race ages faster than a human and skips the human age |

They are a calculation on reference data, like `LifeStage.Of(age)`, so they are in `model`.

### The numbers

The lifespans are those of races-basis.md. Of the grown ages only those of the Orcs and
the Swiftborn are in the basis. **The others are proposals of this plan.**

The last two columns are the line at a human age of 30 and of 70, rounded.

| Race | Grown age | Lifespan | A human of 30 | A human of 70 |
|---|---|---|---|---|
| The seven human races | 18 | 60 | 30 | 70 |
| Elves | 80 | 550 | 214 | 662 |
| Dwarves | 40 | 250 | 100 | 300 |
| Gnomes | 35 | 200 | 82 | 239 |
| Amberbloods | 20 | 110 | 46 | 131 |
| Hoarkin | 20 | 100 | 43 | 119 |
| Halflings | 22 | 90 | 41 | 106 |
| Stillfaces | 18 | 75 | 34 | 89 |
| Brinefolk, Noonfolk, Lanternkin | 18 | 70 | 33 | 82 |
| Duskreaders, Boughwalkers, Twofold, Catfolk | 18 | 65 | 31 | 76 |
| Widegaze, Shoalfolk | 18 | 60 | 30 | 70 |
| Bitterbloods | 18 | 55 | 29 | 64 |
| Flinchless | 16 | 50 | 26 | 58 |
| Hearthbloods | 15 | 45 | 24 | 52 |
| Orcs | 12 | 45 | 21 | 53 |
| Swiftborn | 7 | 30 | 14 | 35 |

The Widegaze and the Shoalfolk age as humans do, with these numbers.

## 2. The model

- `Person.Age`: the age in the years of its race, at the start of play.
- `Person.HumanAge`: new. The age in human years. Always `Race.HumanAgeOf(Age)`: a test
  holds it for every person.
- `Household.HeadAge` and a new `Household.HeadHumanAge`, the same pair for the head, so
  that the Stub still says what its head will be.
- [README.md](../../README.md) defines the two names under Person, and its code sample
  stays as it is.

Both are stored, `init`, though one follows from the other: every reader wants one of the
two, and none should have to know the rule.

## 3. The generation

**The draw is not touched.** Section 6 draws the age of a head and section 7 the ages of a
family, with the same numbers from the same streams. What they draw is called the drawn
age here. It is a human age.

**The age** follows from the drawn age `d`, for a person and for a head:

```
ages = the whole numbers from FirstAgeOf(d) to LastAgeOf(d)
Age  = one of them, drawn evenly            if there is one
       the whole part of a(d)               otherwise: the race skips this human age
HumanAge = Race.HumanAgeOf(Age)
```

- A race that ages slower than a human has several ages for one human age: an Elf of the
  human age 30 is 215 to 225. The draw among them is one number from a stream with a
  purpose of its own (the next free one beside 0x4e01 and 0x4e02 of section 7), keyed by
  the person. So no other draw moves. Without it every Elf of a world would have one of 90
  ages.
- A human race has one age for each human age: `Age`, `HumanAge` and the drawn age are the
  same, and nothing of a human person changes.
- Five races age faster than a human in some part of their life: the Orcs, the
  Hearthbloods, the Flinchless, the Bitterbloods and the Swiftborn. They skip human ages, so
  `HumanAge` can be below the drawn age: by one or two years for the first four, and by up to
  three for a Swiftborn child, who has seven years for the eighteen of a human.
- A parent is still older than its child in both ages: the line only rises.

**What reads which age:**

| Reads | Age |
|---|---|
| The family and the vocation of a person as it is built (`PersonRules`) | The drawn age, as today. It is not kept |
| The looks, the stats, the life stage, the belief, the pictures | `HumanAge` |
| Whatever shows a person to the player | `Age`, and `HumanAge` beside it where it helps |

So the limits of section 7 hold on the drawn age. On `HumanAge` they can be off by the
years a fast race skips: a Swiftborn with a vocation whose `HumanAge` is 12. Decision 2
below is about that.

**Tests.** A new test of `Race` without a world: a human race gives every age back, the
line only rises, `HumanAgeOf` of every age between `FirstAgeOf(h)` and `LastAgeOf(h)` is
`h`. In `PeopleTests`: `HumanAge` is `Race.HumanAgeOf(Age)` for every person, the two are
equal for a human, and `HeadAge` is the `Age` of the head. `LooksTests`, `PortraitTests`
and the tests of the stats read `HumanAge`. The reference hashes of the Housed and the
Peopled stage change, since `PeopleDigest` prints both ages: every world changes, in the
ages of its non-human persons and nothing else. The looks and the stats of the five fast
races move where a life stage or an age limit lies in the years they skip.

## 4. The pictures

`PicturePrompt` reads `HumanAge` in its three places: the age it names, "boy" or "man",
and the description of the life stage. The text of a picture is then what it is today for
23 races, so no stored picture of them is made again. A picture of one of the five fast
races is made again where its human age moved.

## 5. The map demo

- `Program.cs` sends `HumanAge` beside `Age` wherever it sends a person, and the life
  stage of `HumanAge`. The reference data of a race gets `GrownAge` and `Lifespan`.
- `index.html`: the list of persons of a household shows `Age`. Its tip says
  "220 years old, as a human of 30" where the two differ.
- `person.html`: the line under the name shows `Age`. The row "Age" shows
  `220 · as a human 30 · adult`, and for a human `30 · young` as today. The list of the
  household shows `Age`.
- The panel of a race says when it is grown and how old it gets.

## 6. The start demo

The start demo is in the plan because it builds a person of its own and compares ages.

- `Player` and `AddedPerson` hold both ages. The player picks a life stage and then an age
  in the years of its race: the slider runs from `FirstAgeOf` of the first human age of the
  stage to `LastAgeOf` of its last, and the buttons of the stages show those ranges once a
  race is picked ("Young, 80 to 214" for an Elf). Before a race is picked they show the
  human ranges.
- `HomeFinder` compares human ages: `HumanAge` of the player against `HumanAge` of the
  persons, with the gaps it has today. A parent it adds draws a human age as today and gets
  its `Age` by the rule of part 3, with a number of the demo's own stream.
- `StatsRules.StatsOfOneMore`, `HeightAt`, `WeightAt` and the costs by life stage take the
  human age.
- The pages show `Age`, and the life stage beside it as today.

## 7. The documents

- README.md: the two ages of a Person.
- society-generation.md: section 2 and Appendix A (the two numbers of a race and the
  table), section 6 (the head), section 7 (the rule of part 3, and "The ages of the races"
  leaves the open list), sections 9.7 and 10 (they read the human age, and their open
  points on the ages of the races close).
- races-basis.md: the grown age in the fact table of each race. adding-a-race.md: the two
  numbers.
- CLAUDE.md: `GrownAge` and `Lifespan` of a `Race` are also the table of Appendix A.
- kingdom-statistics.md is a snapshot: its mean age is a mean human age from then on.

## To decide

1. **The direction.** Accepted by the user on 2026-12-13. The plan draws the human age and makes the age from it, because
   every rule is written in human years. What was asked says the human age is calculated
   from the age: that holds of the stored pair, `HumanAge` is `Race.HumanAgeOf(Age)`, and
   it is how play would age a person. The other way, drawing the age in the years of the
   race, means writing every gap of sections 6 and 7 per race.
2. **The skipped years of a fast race.** As planned, a Swiftborn can hold a vocation at a
   `HumanAge` of 12 and be married at 14. The alternative is to store the drawn age as
   `HumanAge`: the limits then hold exactly, and `HumanAge` is no longer a calculation on
   `Age` for five races.
3. **The grown ages** of the table in part 1. All but two are proposals.
4. **The Swiftborn.** Their description says one of twenty-five looks like a human of
   seventy. The line gives 35 for a human of 70, with a lifespan of 30 as the age of a
   human of 60. Either the text changes ("one of thirty-five"), or the lifespan of the
   Swiftborn becomes about 22, or the lifespan of every race is read as the age of a human
   of 75 and not of 60.
5. **The oldest.** A person of the generator is up to 90 in human years, which is an Elf
   of 886 to 896 against a lifespan of 500 to 600. It follows from a human of 90 against "about
   60 years". A cap at a share of the lifespan would end it, and would make every very old
   Elf the same age.
6. **The Amberbloods** live "about 110 years walking, then centuries standing". The plan
   reads 110 and has nobody standing.
7. **What the demo shows.** The plan shows `Age` everywhere and the human age beside it on
   the page of a person and in a tip. The life stage is always that of the human age.

## As built

- **The Stub keeps the human age of the head.** The drawn age of a head is not kept: the
  family is drawn around `HeadHumanAge`, and so is the kin of a house. For a head of one of
  the five fast races that can be a year or two below what was drawn.
- **The purpose of the draw** is 0x4e0a, `AgeRules.AgePurpose`, keyed by the household and
  the slot of the person. The head draws with slot 0 in the Stub.
- **The points of "To decide" 2 to 7** are built as proposed: `HumanAge` is a calculation
  on `Age`, the grown ages are those of the table, the description of the Swiftborn says
  thirty-five, nobody is capped, and the Amberbloods have a lifespan of 110.
- **The tests hold the limits with slack for the five fast races**: a parent is older than
  its child in both ages, and by 16 human years less up to three. The working age is held
  the same way.
- **Checked**: with the digest of `PeopleDigest` in its old form and the human age in the
  place of the age, the two reference kingdoms without a person of a fast race, (0, 0) and
  (−1, 0), gave their old hashes. So nothing but the ages changed there. The three with
  such persons differ.
- **The map demo has no panel of a race.** The page of a person says when its race is
  grown and how old it gets, in the row "Race", for a race that is not human.
- **The start demo** keeps the life stage as a human age (`Choices.Age`) and the age of the
  slider in the years of the race (`Choices.RaceAge`). The age of the slider holds while it
  is an age of the race in the life stage: after another race or another stage is picked,
  the age is the middle of the stage.
- kingdom-statistics.md is not measured again.

## Not in this plan

- Fertility per race (section 2, "Open"): an Elf family is as large as a human one.
- Age limits of a look in the years of a race: a `WornBy` stays in human years.
- A calendar and the passing of time. Played data can age a person with `HumanAgeOf`, as
  section 10 lets it grow.
