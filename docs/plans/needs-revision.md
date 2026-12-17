# Plan: the needs of a person, revised

Status: implemented 2026-12-17, as [society-generation.md](../society-generation.md) section
13. The user said "Implement the plan, measure after": the nine points under "To decide" were
built as recommended, without a ruling on each, and the measuring came after the building and
not before it. "As built", at the end, says what the measurement changed and what it showed.
Where the text and the rule document differ in a number, the rule document is right.

It changes the rule of [needs.md](needs.md), which is implemented as
[society-generation.md](../society-generation.md) section 13. A section without a document is
a section of society-generation.md.

## What was asked

On 2026-12-17 the user asked what is odd about the needs as built, and then for a plan that
fixes the odd things and starts from eight suggestions:

1. Vary the need for love with the age, topping at 25 to 35 in human years.
2. Children "18" get a boost in purpose for each parent with a vocation. Read here as
   children under 18 (point 2 of "To decide").
3. Boost purpose for the head of a house.
4. A fully satisfied person has no pressing need (null).
5. A need Shelter, which a cold land raises.
6. A need Health.
7. A need Status.
8. Boost belonging in the larger villages and the smaller towns.

## What is odd today

Found by reading `NeedRules`, `PersonNeeds` and section 13. Each has its answer under "The
changes".

| # | What | Why it is odd |
|---|---|---|
| A | Love follows Decency alone | A single person has an urgency of 0.75 × its weight, so Love presses only from a weight of 54, which is a Decency under 22. The 1.7 % with a pressing Love are the indecent, not the lonely. |
| B | The weight of Love halves on the 60th birthday | A step, where everything else of a person moves smoothly. |
| C | A person turns 18 and loses 20 of Belonging | The term of the parents ends on that day, and an unmet Love starts on the same day. |
| D | A youth of 14 to 17 without a vocation has a Purpose of 20 | The lowest there is, though the need names "learning". |
| E | Purpose is never above 75 | A master with a belief has all the rule can give. |
| F | Drink is never above 95 | A place with a lake has all the water there is. |
| G | One bandit among 30 persons takes 17 of Safety from all of them | The outlaws and the guards are counted in a hundred persons, so a small village swings. |
| H | A thief fears itself | The outlaws lower the Safety of the outlaws too. `Troubles` keeps the line away, the number stays. |
| I | An opposition takes 10 of Safety from everybody | A household of no faction has the least to fear from it. |
| J | A person with every need met has Food as its most pressing need | `PersonNeeds` takes the first need with a weight, also at an urgency of 0. |
| K | Rest is "sleep and a sound roof" | The roof is a need of its own once Shelter is there. |

Not changed by this plan, and why:

- **Income is the wealth of the household, not what the person earns.** Its real cause is the
  economy of a settlement, which is a plan of its own (needs.md, point 9).
- **Love counts in the stress and is never told.** Both are rulings of the user (needs.md,
  point 5). A rich, single person therefore has a stress the player cannot ask the reason of.
- **Love knows no history.** A widow, a priest and a person who wants nobody are not told
  apart: the model holds no past of a person.

## To decide

1. **Three new needs, last in the list: Shelter, Health, Status.** *Recommended.* The list
   grows from 8 to 11. Every person gets three more terms in its stress, so the stress of the
   world moves and the pressing needs are measured again.
2. **"Children 18" is children under 18.** *Recommended reading.* Purpose starts at the
   working age, 14, so the boost reaches the persons of 14 to 17. The other way is Purpose
   from an earlier age, 5 say, so that a small child has it too: not recommended, a child
   below the working age tells of Food, Rest and Belonging only.
3. **The head of a house gets its Purpose only where it heads somebody.** *Recommended*: a
   head who lives alone heads nothing. The other way is every head.
4. **Health without illness.** *Recommended.* The needs hold no draw (needs.md, point 3), so
   nobody is ill at the start of play: Health reads the age, the body, the work, the wealth
   and the healers of the place. An illness or a wound is played data, later. The other way
   is a draw for who is ill, which gives up "every need has a reason the player can find".
5. **Status from 18.** *Recommended.* A child has the standing of its household. The other way
   is the working age, as Income and Purpose.
6. **A cold land raises the weight of Shelter, and is told as a reason.** The user asked for
   the weight. A reason comes from a term of the satisfaction today, and a weight has none.
   *Recommended*: `Troubles` adds "and the winters here are cold" to the line of Shelter where
   the cold is half or more of its most. It is true of the place, as every reason must be.
7. **Rest keeps the wealth of the household.** *Recommended*: Shelter takes the roof, and
   Rest stays the hours of toil, which follow the wealth as well. The two then move
   together, and the poor get one more unmet need. Step 1 measures what that does to the
   stress of the destitute; if it is too much, the spread of Rest by wealth is narrowed.
8. **Who tells of what.** *Recommended*: a grown person tells of all three new needs. A child
   below the working age tells of Shelter too ("Our house is cold."), and not of Health:
   without illness a child is well.
9. **The fixes A to K as "The changes" has them.** *Recommended.* Each can be ruled out on
   its own.

## The changes

```
F(x) = facet x − 50        V(x) = conviction x        E = Endurance at its age − 7
v    = the value of the wealth level, 0 Destitute to 4 Rich
line(a, x1 → y1, x2 → y2) = y1 below x1, y2 above x2, and straight between
```

### The list

| Need | What it is | From human age |
|---|---|---|
| Rest | Sleep and time away from work (was: "Sleep and a sound roof") | 0 |
| Shelter | A sound, warm roof | 0 |
| Health | A body that is well | 0 |
| Status | The regard of others | 18 |

The other seven stand. The three new ones go last, in this order: the rule and `PersonNeeds`
read a need by its index.

### Love (suggestion 1, A, B)

```
weight = line(age, 18 → 30, 25 → 45), 45 to the age of 35, line(age, 35 → 45, 60 → 20)
         + 0.25·F(Sociability) − 0.25·F(Decency) + 0.25·max(0, V(Family))
```

- The age gives 30 at 18, 45 from 25 to 35 and 20 from 60 on, with no step. `LoveWeight`,
  `OldLoveWeight` and `OldLoveAge` become the points of the line.
- Decency moves it half as much as today, and Sociability and the conviction Family move it
  too. A single person of 25 to 35 has an urgency of 34 before its facets, so a sociable
  one has a pressing Love and a retiring one does not. Today the age does not matter.
- The satisfaction stands: 25, and 80 with a husband or a wife.
- Nobody under 18 has the need, as before. A test holds it.

### Purpose (suggestions 2 and 3, D, E)

| Who | Base | Then |
|---|---|---|
| With a vocation | 35, 50, 65 by grade, as today | |
| Under 18, without a vocation | 35, as an apprentice: it is learning (D) | + 8 for a father and + 8 for a mother in the household who has a vocation (suggestion 2) |
| 18 or older, without a vocation | 20, as today | |
| Everybody | | + 10 with a belief, as today; + 10 for the head of a household with a family of two or more (suggestion 3) |

- A youth with a vocation gets the 8 of each working parent too.
- The most is 85, for a master who heads a family and holds a belief (E).
- New causes: `Parents` (it exists; here "my father and my mother have no work") and `Head`.
  No line is told for `Head`: not being the head is not a complaint.
- Purpose was set 10 lower in needs.md so that it leads for 17 % of the grown persons. With
  these boosts it is measured again, and its base may move.

### Belonging (suggestion 8, C)

- **The settlement**: + 10 at the most, by the persons of the settlement
  (`Settlement.Persons`). It is full from `SmallCommunity` to `LargeCommunity` persons and
  falls to 0 at a quarter of the first and at four times the second, straight on the
  logarithm of the persons. First values: 150 and 1,500, to be set in step 1 from the sizes
  the villages and the towns have: the upper third of the villages and the lower third of
  the towns should have it in full. A hamlet of three farms is too few to belong to, and in
  a city nobody knows its neighbour. New cause `Community`, with the lines "few live here"
  and "nobody knows anybody here".
- **A servant has the term too**: it lives in the place.
- **The parents after 18** (C): the 20 of a father or a mother in the household falls
  straight to 10 from 18 to 25 and stays 10. A grown person with a spouse and a parent in
  the household has the larger of the two, not both.

### Shelter (suggestion 5, K)

```
weight       = 45 + 30·cold                    cold = ramp(10 − temperature of the hamlet, 0, 15)
satisfaction = 20, 45, 70, 85, 95 by wealth    − 10 for a servant
```

- The cold is 0 from 10 °C and full at −5 °C. The temperature is that of the hamlet, which
  the weight of Drink reads for the heat (`NeedPlace.TemperatureC`).
- Causes: `Wealth` and `Service`. The cold is told as point 6 has it.
- Lines: "My house does not keep the weather out", and for a child "Our house is cold."
- Rest loses the roof from its description only (point 7).

### Health (suggestion 6)

```
weight       = 35 + 30·ramp(age, 40, 70)
satisfaction = 60
               + 3·(Endurance fully grown − 7), at least −15 and at most 15
               − 30·ramp(age, 45, 75)
               + 4·(v − 2)
               + 8 per healer in a hundred persons of the settlement, at most 10
               − 8 for a Miner, a Quarryman, a Smelter, a Tanner, a Charcoal burner or a Soldier
```

- It reads the Endurance of the person fully grown, not at its age: the age has its own
  term, and the ability at its age would count it twice.
- The healers are counted with the guards, once for a settlement (`NeedPlace`).
- New causes: `Body`, `Age`, `Healers` and `Hazard`. Lines: "My health is failing", with "I
  am old", "I was never strong", "there is no healer here", "my work wears me down" or the
  wealth.
- The list of the vocations that wear a person down is in the rule document and a parameter
  is not: it is a list. It goes in `NeedRules`, as the guards and the outlaws do.

### Status (suggestion 7)

```
weight       = 35 + 0.5·V(Power) + 0.25·F(Boldness)
satisfaction = 20
               + 10·v
               + 10 for the head of a household, − 10 for a servant
               + 0, 5, 10 for an apprentice, a journeyman, a master
               + 5 in a household of a faction, and 10 more in one of the ruling faction
               + 15 for a Noble; 8 for an Official, a Priest, a Mage or a Scholar;
                 − 15 for a Beggar, a Thief or a Bandit
```

- A destitute beggar has 5 and a rich noble who heads a house of the ruling faction 100.
- `NeedPlace` gains the ruling faction of the kingdom, so that the rule still reads a
  settlement once for all its persons.
- New cause `Calling` for the vocation. The others exist: `Wealth`, `Service`, `Work`,
  `Faction`, and `Head` from Purpose.
- Lines: "Nobody here thinks much of me", with the wealth, "I serve in the house of others",
  "I am still learning my work", "my house stands with no faction" or "my trade is looked
  down on".

### Safety (G, H, I)

- **A small place** (G): the guards and the outlaws are counted in a hundred persons, or in
  the persons of the settlement where they are fewer than a hundred as if they were a
  hundred. One bandit among 30 persons then takes 5, not 17.
- **An outlaw** (H): the term of the outlaws is 0 for a Thief and a Bandit. The check in
  `Troubles` that keeps the line from them goes.
- **The opposition** (I): − 10 for a household of the ruling faction or of the opposition,
  − 4 for every other. The base of Safety was set against − 10 for all, so it is measured
  again.

### Drink (F)

A dry place has 55 and not 50, so a place with a lake has 100.

### No most pressing need (suggestion 4, J)

`PersonNeeds.MostPressing` is null where no need has an urgency above 0. Section 13.2 says
so: "the need of the highest urgency above 0". The map demo counts the most pressing needs
of a settlement and must skip a person without one.

## What it touches

- `README.md`, "Need and stress" and "Reference data": the three needs, before the code.
- `model/static/Need.cs`: three values, last; the description of Rest.
- `model/helpers/PersonNeeds.cs`: the most pressing need.
- `model/parameters/ParameterSet.cs`, `NeedParameters`: every number above, each with its
  `[Description]` and its `[Range]`.
- `WorldGenerator/People/NeedRules.cs`: the rule, `NeedPlace` (the persons, the healers, the
  ruling faction), `NeedCause` (`Head`, `Community`, `Body`, `Age`, `Healers`, `Hazard`,
  `Calling`).
- `Play/Troubles.cs` and `Play/Rules.cs`: a line for each new need, the words of each new
  cause, the cold, and what a child tells of.
- `Voices`: `Voice.Keeps` knows the words a line of this topic opens with, so it needs the
  new ones.
- `MapDemo`: its two views list the needs they are sent; the count of the most pressing
  needs skips a null.
- `society-generation.md` section 13, and `CLAUDE.md` (the list is 11, the status of this plan).
- No entity changes, no stage and no cache is added, and no reference hash moves: the needs
  are in none.

## Steps

1. **Measure first**, with a throwaway program on the 5 × 5 kingdoms around (0, 0) of the
   default seed, as needs.md did: the table of 13.4 for the eleven needs, the stress by
   wealth, how many persons have something to tell, and the sizes of the villages and the
   towns for the bounds of the community. Set the numbers from it, and write the results
   into this plan.
2. `README.md`.
3. `Need`, `PersonNeeds`, `NeedParameters`.
4. `NeedRules`, one need at a time, with `NeedTests` for each: the terms sum to the
   satisfaction, the rule as the document writes it, nobody under 18 with Love or Status.
5. `Troubles` and `Rules`, with `TalkTests`. Count every line over the persons of step 1: a
   reason that is not true of its person, its household or its place is kept out, as two
   were in needs.md.
6. `Voices`: the opening words, with `VoiceTests`.
7. `MapDemo`.
8. `society-generation.md` section 13 with the new measurements, and `CLAUDE.md`.

## Done when

- `dotnet test world-domain.slnx -c Release` passes with every reference hash unchanged.
- A person with every need met has no most pressing need.
- No person under 18 in human years has Love or Status, and no line of a talk names Love.
- The weight of Love of two persons who differ in their age only is highest from 25 to 35.
- Every need but Drink is the most pressing one of at least 3 % of the grown persons.
- The mean stress of the grown persons stays between 25 and 40, and that of the destitute
  under 60: the world still starts calm.
- Every reason a person tells is true of it, its household or its place, counted over the
  persons of step 1.

## What was weighed

- **Shelter as a term of Rest**, where the roof is today. The user asked for a need, and the
  cold needs a weight of its own.
- **The cold as a term of the satisfaction** (a house in a cold land is a worse house). It
  would give the reason without point 6. The user asked for the need to rise, and a poor
  house in a warm land should not count as a good one.
- **Health that reads the satisfaction of Food.** A hungry person is not well. One need
  would then read another, and the reason of the second would be the reason of the first
  told twice.
- **An outlaw that fears the guards**: the term of the guards turned around for a Thief and
  a Bandit. It is true, and one more special case for 1 % of the persons.
- **Status by the wealth of the household against that of its settlement.** A poor household
  among the destitute has standing. It needs the wealth of every household of the place in
  `NeedPlace`; it can follow when the economy does.
- **A satisfaction of Love by the age of a single person** (an unwed person of 20 lacks less
  than one of 40). The weight already carries the age, and both would count it twice.

## Open

- **Crowding**: a large family in a poor house, for Shelter and for Rest.
- **The season.** The temperature of a hamlet is one number for the year, so a land is cold
  or it is not.
- **The races**: a race of the cold or of the heat, a long-lived race and Health (the rule
  reads the human age, so a long life is already evened out), and what needs.md lists.
- **The family outside the household**, for Belonging and for Status (the kin of a house).
- **The player**: which of the eleven needs it has, and what play changes of them.

## As built

On 2026-12-17: `Need` (11), `PersonNeeds`, `NeedParameters`, `NeedRules` with `NeedPlace` and
`NeedCause`, `Troubles` and `Rules` of `Play`, the opening words of `Voices`, and the two
views of the map demo. No reference hash changed. The measurements are in section 13.4.

What the measurement changed:

- **The community is 25 to 50 persons, not 150 to 1,500**, and it falls to nothing at half
  and at twice that, not at a quarter and four times. The settlements are far smaller than
  the first values took them for: half of the villages hold 22 persons or fewer, of the towns
  55 and of the cities 155. With 150 to 1,500 no village had anything of it and three cities
  in four had all. Now the mean is 0.76 for a person of a village, 0.50 of a town and 0.03 of
  a city, which is what was asked for: the larger villages and the smaller towns.
- **A place counts as 50 persons at the least, not 100.** Nine settlements in ten hold fewer
  than 100, so with 100 the guards and the outlaws nearly stopped counting: Safety was
  pressing for 0.3 % of the grown persons. With 50 it is 1.1 %, against 2.9 % before the
  revision, and one bandit among 20 persons takes 10 and not 25.

What differs from the text above:

- **A reason is a cause the person has words for.** The head of a house is a term of Purpose
  and of Status and nobody complains of not being one, so `Troubles` now drops a cause
  without words before it picks the first and the second reason. Three causes are a reason
  only where they take something: the body (a weak one), the vocation (one looked down on)
  and the land, as before.
- **A grown person never names a parent for its Belonging.** What a parent in the house still
  gives is under the cause `Partner`: what such a person lacks is a husband or a wife.
- **The size of a place is a reason only where it takes half or more**: "few live here", or
  "the place is too large to know everybody".
- **The parents of a youth, for Purpose**: "my father has no work", "my mother has no work",
  both, or which of them is not there.
- **The healers are counted in a hundred persons with the same least size** as the guards.

What the measurement showed, against "Done when":

- **Rest and Shelter are the most pressing need of 1.8 % and 1.1 %**, under the 3 % asked for.
  Both follow the wealth of the household as Food does, and Food weighs more. Point 7 saw
  this coming. It is left as it is: the two are pressing for as many persons as Safety and
  Belonging are, so they are told.
- **Nobody has every need met.** The most pressing need is null in the rule and in a test,
  and for none of the 46,523 persons.
- **Every youth of 14 to 17 has a vocation**, so the Purpose of one who is learning (35) is
  never read. The boost for the working parents is: 679 have one and 899 both.
- **The stress stayed where it was**: a mean of 33, and 51 for the destitute (49 before).
- **Love presses for 4.3 %** of the grown persons and not for 1.7 %: for 11.7 % of those of
  25 to 35, and for under 3 % of every other age.
- **Health presses for nobody under 60** and for 17.6 % from there: without illness it is the
  need of the old.
- **Every reason told is true**, by the checks of `TalkTests` on the kingdom (0, 0) and by
  reading the 37 lines of the measurement.

Not tried: the new lines in the words of the text model, and the two demos in a browser.
