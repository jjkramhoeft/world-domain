# Plan: the needs and the stress of a person

Status: implemented 2026-12-17, as [society-generation.md](../society-generation.md) section
13 and the fifth topic of the talk. The user accepted the nine points under "To decide" as
recommended on that day ("Accept and build it"). "As built", at the end, says what differs
from the text below. What play changes of a need is not built. Where the text and the rule
document differ in a number, the rule document is right.

A section without a document is a section of
[society-generation.md](../society-generation.md).

## What was asked

On 2026-12-17 the user asked what place the needs of people have in the domain model, and
then for this plan. [braindump.md](../../braindump.md), "TalkPreompt Speaker", asks for:

- needs for all people, with their values set at generation;
- a stress level, defined and calculated;
- some level of settlement economy, to drive the common stress level and the needs.

Its notes on alignment, flirting, the workshop of a crafter and what a child talks about
are not in this plan, but for the two rules on age below.

The source of the list is the readme of the repository `charactorcreation`, outside this
repo, which [person-stats.md](person-stats.md) and [player-start.md](player-start.md) read
before. It has eight needs, each with a satisfaction, what satisfies it and what raises its
weight, and a stress that rises from the unmet ones.

## What exists

- **No need of a person**, in the readme, the model or a rule.
- **An earlier split.** person-stats.md, "Scope", puts the weights of the needs later, as "a
  pure function of the facets, the values and the race. Calculated when something reads it,
  never stored", and the satisfaction and the stress in the played data of phase 2. The
  braindump now wants values at generation. Point 1 below brings the two together.
- **A postponement.** [first-play.md](first-play.md) postpones the needs (health, hunger,
  stress), since the braindump did not ask for them then. It does now.
- **What can weigh a need**: the abilities, the facets and the convictions (section 10), the
  human age and the land.
- **What can satisfy one**: the wealth and the faction of the household (section 6), the
  family in it, the vocation and the grade (sections 7 and 12), the belief (section 11),
  the kind of the settlement with its guards and its thieves, and the food, the water and
  the climate of its hamlet.
- **No economy.** The wealth of a household reads the kind of its place and its faction only.
  A vocation holds no inputs and outputs, and no settlement has a stock or a price.

## The idea in short

A person has eight needs. Each has two numbers:

- its **weight**: how much the need matters to this person;
- its **satisfaction**: how well it is met.

From the two follow the **urgency** of each need, the **most pressing need** of the person
and its **stress**. At the start of play all of them are calculated from what the generator
already holds. Play then changes the satisfaction, and the rest follows.

```text
derived, calculated when read          played, in the playthrough (later)
weight                                 what has changed since the start:
satisfaction at the start of play  ◂── laid over it, per person, household or settlement
        └────────────┬─────────────────────────┘
          urgency ▸ most pressing need, stress
```

## To decide

1. **The start is derived data, and what changes is played data.** *Recommended*: as the
   readme has it for everything ("Derived, authored and played data"). So the values are
   set at generation, as the braindump asks, and person-stats.md holds for what play does.
   The other way is a satisfaction in the played data only: then a person has no need until
   something in play gives it one.
2. **Calculated when read, not stored on `Person`.** *Recommended*: the rule is a pure
   function of a person, its household, its settlement and its kingdom. No entity grows, no
   reference hash changes and no stage is added. It took 46 ms for 46,523 persons. The
   other way is eight bytes or more on every person and new hashes for the Peopled stage.
3. **No random draw.** *Recommended*: two persons already differ by their stats, their
   family and their work. A draw was tried and changes almost nothing ("Measured"). Without
   one, everything a need says has a reason the player can find.
4. **The eight needs and their names.** *Recommended*: Food, Drink, Rest, Safety, Income,
   Belonging, Purpose and Love. The source has "Procreation" for the last.
5. **Love is for grown persons only.** *Recommended, and not to be loosened*: the need does
   not exist below a human age of 18. No person tells the player of it in the talk of this
   plan. If flirting is built later, both persons must be 18 or older in human years, the
   player too.
6. **Which needs a child has.** *Recommended*: Food, Drink, Rest, Safety and Belonging from
   birth, and Income and Purpose from the working age (14).
7. **The stress is the weighted share of what is not met**, 0 to 100. *Recommended*. The
   source also raises it when a person acts against its facets or its convictions. That is
   an act, so it is played data and comes later.
8. **The first reader is the talk**: a fifth topic, "How are you faring?", told by a rule
   like the other four. *Recommended* over a line in the `Speaker`: the text model bends or
   adds to what it is given, and a need is a fact that a quest will later stand on.
9. **The economy is a plan of its own.** *Recommended*: this plan reads the food supply of
   the hamlet and the wealth of the household. The economy later replaces those two terms
   and nothing else. The order could be turned around, and the needs would then wait for
   the largest open part of the society (section 8).

## The list

`Need`, a list of the reference data in `model/static`, with an id, a name, a description
and the first human age it exists at. The rule names its entries, and a new one goes last.

| Need | What it is | From age | Weight raised by |
|---|---|---|---|
| Food | Enough to eat, every day | 0 | Endurance |
| Drink | Clean water | 0 | Low Endurance, a hot land |
| Rest | Sleep and a sound roof | 0 | Low Endurance, low Discipline |
| Safety | No harm from others | 0 | Low Boldness |
| Income | To earn what the household lives by | 14 | Greed, the conviction Wealth |
| Belonging | Family, friends and company | 0 | Sociability, the conviction Family |
| Purpose | Work, learning or worship that means something | 14 | Discipline, Curiosity, the conviction Faith or Knowledge |
| Love | A partner | 18 | Low Decency, an age under 60 |

The source writes "Low Endurance, Discipline" for Rest. It is read here as low Discipline:
the lazy want their rest.

## The rule

`NeedRules` in `WorldGenerator/People`. Every number is a first value and becomes a
parameter of `PeopleParameters`, with the name in the text of the rule document.

```
F(x) = facet x − 50        V(x) = conviction x        E = Endurance at its age − 7
v    = the value of the wealth level, 0 Destitute to 4 Rich
```

**The weight**, 0 to 100. Food and Drink never fall under 30. A need that the person is too
young for has the weight 0.

```
Food       70 + 2·E
Drink      60 − 2·E + 20·ramp(temperature of the hamlet, 20, 30)
Rest       50 − 2·E − 0.2·F(Discipline)
Safety     50 − 0.5·F(Boldness)
Income     40 + 0.5·F(Greed) + 0.5·V(Wealth)
Belonging  50 + 0.5·F(Sociability) + 0.5·V(Family)
Purpose    40 + 0.25·F(Discipline) + 0.25·F(Curiosity) + 0.5·max(0, V(Faith), V(Knowledge))
Love       40, or 20 from the age of 60, − 0.5·F(Decency)
```

**The satisfaction at the start of play**, 0 to 100:

| Need | Base | Then |
|---|---|---|
| Food | 25, 45, 70, 85, 95 by wealth | + 40 · (food supply of the hamlet − 0.5), the supply of section 3.1 |
| Drink | 50 | + 45 · water: the most of river ÷ 2, a lake, and ramp(aridity, 0.5, 1.5), each 0 to 1 |
| Rest | 25, 50, 70, 85, 90 by wealth | − 10 for a servant |
| Safety | 55, 62, 70 in a village, a town, a city | + 4 per guard or soldier in a hundred persons, at most 20; − 5 per thief or bandit in a hundred, at most 30; − 10 where the kingdom holds an opposition; + 5 · (v − 2) |
| Income | 10, 35, 60, 80, 90 by wealth | − 15 for a person of 18 or older without a vocation |
| Belonging | 40, and 45 for a servant | + 20 with a husband or a wife, + 8 for each other of the family in the household up to four (neither for a servant); + 5 in a household of a faction |
| Purpose | 45, 60, 75 for an apprentice, a journeyman, a master; 30 without a vocation | + 10 for a person that holds a belief |
| Love | 25 | 80 with a husband or a wife |

The husband or the wife is also counted among the family of Belonging, so a spouse gives 28.

**What follows**, for the needs with a weight above 0:

```
urgency(n)          = weight(n) · (100 − satisfaction(n)) / 100
most pressing need  = the need of the highest urgency; the first in the list where two are equal
a need is pressing  when its urgency is 40 or more
stress              = 100 · Σ urgency / Σ weight
```

The stress of a household or a settlement is the mean of its persons of 18 and older. That is
the "common stress level" of the braindump.

## Measured

A throwaway program tried the rule above on the 5 × 5 kingdoms around (0, 0) of the default
seed at the Peopled stage: 46,523 persons, 35,127 of them 18 or older.

**The needs of the grown persons:**

| Need | Weight, mean (10 % to 90 %) | Satisfaction, mean (10 % to 90 %) | Satisfaction under 30 | Most pressing for |
|---|---|---|---|---|
| Food | 72 (66 to 78) | 75 (45 to 100) | 1.9 % | 18 % |
| Drink | 61 (54 to 70) | 93 (95 to 95) | 0 % | 1 % |
| Rest | 48 (41 to 55) | 65 (50 to 85) | 7.7 % | 3 % |
| Safety | 50 (40 to 60) | 54 (34 to 76) | 7.6 % | 27 % |
| Income | 40 (23 to 58) | 55 (35 to 80) | 7.7 % | 12 % |
| Belonging | 54 (37 to 72) | 68 (45 to 92) | 0 % | 12 % |
| Purpose | 50 (38 to 62) | 69 (60 to 85) | 0 % | 6 % |
| Love | 37 (23 to 49) | 51 (25 to 80) | 52 % | 21 % |

**By wealth**, the grown persons:

| Wealth | Stress, mean | Most pressing, the first three | Persons with a pressing need |
|---|---|---|---|
| Destitute | 48 | Food 47 %, Income 27 %, Rest 19 % | 86.9 % |
| Poor | 39 | Food 40 %, Income 22 %, Safety 17 % | 28.1 % |
| Common | 30 | Safety 39 %, Love 24 %, Belonging 11 % | 7.1 % |
| Comfortable | 23 | Love 31 %, Safety 29 %, Belonging 23 % | 5.6 % |
| Rich | 22 | Love 41 %, Belonging 31 %, Safety 14 % | 7.2 % |

**The stress** of the grown persons has a mean of 32, with 20 at the tenth and 45 at the
ninetieth percentile. It is 35 in a village, 31 in a town and 29 in a city. Nobody to speak
of (under 0.1 %) stands above 70, where the source takes one off every check. So the world
starts calm, and play has room to make it worse.

**The settlements.** Of the 558 with 20 or more grown persons, the mean stress runs from 22
to 52, and nine in ten lie between 26 and 42. Seven in ten of them (407) have five or more
different most pressing needs among their persons, so a place does not speak with one voice.

**Who has something to tell.** Without Love, 17.3 % of the grown persons have a pressing
need: Food 44 % of them, Safety 21 %, Income 18 %, Belonging 11 %, Rest 6 %. Half of the
villages have 3 such persons or fewer, half of the towns 7 and half of the cities 18. In 45
of 245 villages there is none.

**With a draw** of up to 18 points either way on every satisfaction (three numbers for a
bell): the stress stays at 32, the most pressing needs move by 2 % at most, and 18.9 %
instead of 17.3 % have a pressing need. The grown persons of a household share their most
pressing need in 34 % of the households instead of 39 %.

What the numbers show:

- **Drink does nothing at the start.** A Prospect stands where there is water
  (map-generation.md section 15), so it is met nearly everywhere. It is a need of the road,
  for the player. It is kept for that, and for a race that feels it more.
- **Purpose is never pressing.** It needs a lower base, or it stays a need that only play
  takes away.
- **Safety leads in the villages** (41 %) by its low base and not by a threat: nothing in
  the world threatens a place yet.

## The first reader: a topic

`Topic` gets a fifth value, last: "How you fare", with the question "How are you faring?". It
is a rule like the others (first-play.md, "What a person tells is a rule"), and costs no time.

- A person with a pressing need tells it, with its reason, as a plain line: "The household
  Temanson is short of food: it is poor, and the land here feeds few." The reason is the
  term that took the most from the satisfaction.
- The next thing it tells is its next pressing need. After that, or where it has none, it
  has nothing to complain of.
- Love is never told, and it does not stand in for another need: the next one is told.
- A person below the working age tells of Food, Rest or Belonging only, in a simple line. One
  under 5 tells nothing, as with every topic.
- What is told teaches no identity. It is kept in the memory of the person as the other
  topics are, so a quest can later point at it.

The stress is not told as a number. It can give the `Speaker` one word (at ease, weary,
desperate), which colors the speech and is no fact.

## Later

Each is a plan of its own, or a part of one.

- **What play changes.** The playthrough holds a change of a need with its cause, its hour
  and when it fades, for a person, a household (Food, Rest, Income) or a settlement
  (Safety). What it holds nothing of stands as at the start: a person that ate every day
  before the start goes on eating. So no need ticks for a world of persons, and a kingdom
  can still be evicted.
- **The needs of the player.** Hunger, thirst and tiredness fall by the hour on the road, so
  they need a clock, food in an inventory and places to sleep. The inventory comes first
  (first-play.md, "Later").
- **The economy of a settlement**: what its vocations make and what its persons use, and so
  its food, its work and its prices. It gives Food and Income their real cause.
- **Quests** from a pressing need, as first-play.md has it: persons give them "from what
  they need and want".
- **What stress does**: a penalty on a check, a break, and the Composure of
  [bravais-lattice.md](bravais-lattice.md).
- **Mood, opinion and health**, which the source has beside the needs.

## What changes in the readme

When it is built, and before the code, since the readme decides the names:

- A concept "Need and stress" under "The society", after "Conviction".
- "Reference data": the list of the needs.
- "Playthrough": the fifth topic.

## Steps

1. `README.md`: the changes above.
2. `society-generation.md`: a section 13 "Needs" with the list, the rule, the parameters and
   the measurements.
3. `model/static/Need.cs`, and a `PersonNeeds` in `model/helpers`: the two numbers of every
   need, with the urgency, the most pressing need and the stress.
4. `WorldGenerator/People/NeedRules.cs` and its parameters. The shares of guards and thieves
   are counted once for a settlement and not for each person.
5. `MapDemo`: the needs and the stress on the page of a person, and the mean stress in the
   info of a settlement.
6. `Play`: the topic, with its tests. `PlayDemo` shows it without a change of its own: its
   page lists the topics it is sent.
7. Measure again, and set the base of Purpose and of Safety.
8. `CLAUDE.md`: the list, the rule and the status of this plan.

## Done when

- `dotnet test world-domain.slnx -c Release` passes with every reference hash unchanged.
- Every weight, satisfaction and stress is 0 to 100, and an evicted kingdom gives the same.
- No person under 18 in human years has the need Love, and no line of a talk names it. A
  test holds both on a Peopled kingdom.
- Every need but Drink is the most pressing one of at least 3 % of the grown persons.
- Asked how it fares, a destitute person names a need, with a reason that is true of its
  household or its place.

## What was weighed

- **The needs on the Stub**, beside the stats. It is what "set at generation" says at first
  sight. They follow wholly from what the Stub holds, so storing them adds bytes and a new
  hash and no fact.
- **The satisfaction as 0 to 1**, as the source has it. The stats here are whole numbers, and
  a facet already runs from 0 to 100.
- **Stress as the most pressing need alone.** A person with one bad need and seven good ones
  would be as troubled as one with eight bad ones.
- **Faith as a need of its own.** It is in Purpose, as in the source. It can be split off
  when a belief asks something of those who hold it.
- **The most pressing need as a line of the `Speaker`.** See point 8.

## Open

- **The races.** A Hoarkin needs a third of the food of a human, an Amberblood feels thirst
  more sharply than hunger, and a Catfolk cannot live on bread ([races-basis.md](../races-basis.md)).
  The first two are a factor of the race on the weight. The third reads the livestock, the
  fish and the game of the hamlet in place of its food supply. A human race would have no
  factor, as with the abilities.
- **A vocation that meets its own need.** A farmer eats before the town does, and a Baker, a
  Fisher and a Hunter too.
- **Safety in the land**: the monsters of the hamlet, a border, the tension of the kingdom
  (section 4.5) in place of the opposition.
- **The family outside the household.** Belonging counts who lives under the same roof. A
  person whose only kin live next door counts as alone.
- **The persons without a partner.** They are 52 % of the grown persons, so Love is unmet for
  half of them. A widow, a priest and a person who wants none are not told apart.
- **The old list of the braindump**, "Current Values", also had cleanliness and reputation.
  Neither is a need here.

## As built

On 2026-12-17: `Need`, `PersonNeeds`, `NeedParameters`, `NeedRules`, the two views of the map
demo, and the topic `howYouFare` with `Troubles` in `Play`. No reference hash changed.

What differs from the text above:

- **Purpose starts 10 lower**: 35, 50 and 65 by grade and 20 without a vocation, in place of
  45, 60, 75 and 30. It is the most pressing need of 17 % of the grown persons and not of 6 %.
  It is still seldom pressing (0.3 %, mostly apprentices), so few speak of it.
- **Safety starts higher in a village and a town**: 62 and 66, in place of 55 and 62. It leads
  in 26 % of the grown persons of the villages and not in 42 %. Going on to 65 and 67, with a
  Purpose that starts 15 lower, was tried: Purpose then led of all needs (21 %).
- **A person under 18 has the 20 of a spouse for a father or a mother** in the household. With
  the rule above a child with both parents had less of Belonging than a couple without children.
- **The reasons.** The satisfaction is kept as terms, each with its cause and the most it can
  give, and the term that falls the shortest is told first. A second is told where it takes
  more than 10 points. Two were not true when every line was counted, and are kept out: the
  land "feeds few" only where its food supply is under 0.5, and a thief or a bandit does not
  complain of outlaws.
- **A person speaks for itself**: "My household is short of food: it is poor, and the land
  here feeds few." Not "the household Temanson".
- **One with nothing to tell says so**: "I have nothing to complain of." is a line that is
  told once, and after it the person has no more.
- **No word for the stress in the `Speaker`**. It was optional, and ComfyUI did not answer
  on the day, so it could not be tried.

Measured: section 13.4. Of the 39,129 persons from 5 years in settlements of up to 400
persons, 16 % have something to complain of. The lines they tell are 31 in all, the most
common being a poor household on poor land that is short of food (1,682).

Not tried: these lines in the words of the text model. The reading of a line (`Voice.Keeps`)
knows the words they open with, and a test holds two lines it takes and one it does not.
`dotnet run --project Voices -c Release -- measure 6` writes lines of every topic, once
ComfyUI is there.
