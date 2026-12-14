# Plan: fewer and older masters, and fewer readers

Status: implemented 2026-12-14, as society-generation.md section 12. The user asked for
the changes, and then for this plan to be built as recommended: the five points of "To
decide" were built as recommended, without a ruling on each. Where this plan and the rule
document differ, the rule document holds. The part "As built" at the end says what differs.

## What was asked

On 2026-12-14 the user asked for changes for the two open results of the skills (seven in
ten persons with a vocation are masters, a third of the grown persons can read), and added:
young people should not be masters.

## What is now

The grade follows from the years since the working age (14) alone: apprentice 0 to 4,
journeyman 5 to 14, master 15 and more. A person is a master from a human age of 29, and
every person of 50 and older with a vocation is a master.

A race that lists Reading and writing with a boost of 0 (the Saltroad folk, the Canal folk,
the Dwarves, the Gnomes and the Lanternkin) unlocks it for every one of its persons from
the age of 5. These five peoples are 27 % of the grown persons of the default seed, so they
make most of the readers. A reader is as common in a destitute household as in a common
one.

## Measured

On the 5 × 5 kingdoms around (0, 0) of the default seed, at the Peopled stage: 46,523
persons, 37,656 of them with a vocation. The other rules were tried on the same persons,
with a draw of their own for each.

The human age of the persons with a vocation:

| 12 to 17 | 18 to 24 | 25 to 29 | 30 to 34 | 35 to 39 | 40 to 49 | 50 to 59 | 60 and older |
|---|---|---|---|---|---|---|---|
| 6.7 % | 14.7 % | 11.3 % | 10.7 % | 9.9 % | 18.0 % | 15.5 % | 13.2 % |

The median person with a vocation has 24 years in it. Under any rule by years alone, half
or more of them are masters.

**The grade**, by rule (apprentice, journeyman, master, of the persons with a vocation):

| Rule | Apprentice | Journeyman | Master | Youngest master | Masters of 50 and older |
|---|---|---|---|---|---|
| Now: 0–4, 5–14, 15 and more years | 8.2 % | 22.3 % | 69.5 % | 29 | 100 % |
| Years only: 0–6, 7–21, 22 and more | 12.2 % | 33.5 % | 54.3 % | 36 | 100 % |
| Years only: 0–6, 7–25, 26 and more | 12.2 % | 41.1 % | 46.7 % | 40 | 100 % |
| The head of a household, from 16 years | 12.2 % | 57.5 % | 30.3 % | 30 | 46.8 % |
| The head of a Common or richer household, from 16 years | 12.2 % | 68.7 % | 19.2 % | 30 | 29.4 % |
| **A chance from 16 years, rising to a half over 20 years** | 12.2 % | 63.6 % | 24.3 % | 30 | 50.4 % |
| The same, in Common or richer households only | 12.2 % | 72.3 % | 15.5 % | 30 | 31.3 % |

Under the rule now and under every rule but the last, the vocations with the most masters
are Servant, Labourer, Farmer and Beggar. In Common or richer households they are Farmer,
Weaver, Priest and Herder.

**Reading**, of the grown persons (18 and older):

| Rule | Readers | Destitute | Poor | Common | Comfortable | Rich |
|---|---|---|---|---|---|---|
| Now | 32.3 % | 26.9 % | 28.1 % | 26.2 % | 42.8 % | 62.1 % |
| The race unlocks it in a Common or richer household | 22.5 % | | | | | |
| **The race unlocks it in a Comfortable or richer household** | 12.2 % | 0 % | 0 % | 0.2 % | 42.8 % | 62.1 % |
| The race unlocks it in a Rich household | 8.4 % | | | | | |
| The race unlocks it for a third of its persons, by a draw | 15.9 % | | | | | |
| The vocations alone | 7.6 % | | | | | |

The vocations that write (Priest 1,526 grown persons, Official 506, Noble 329, Scribe 211,
Merchant 70, Alchemist 11, Scholar 21, Mage 7) make 7.6 % readers by themselves, and stay
as they are.

## To decide

1. **A master is a master by years and by chance.** *Recommended*: apprentice for the
   first 7 years in the vocation (a human age of 14 to 20, a medieval apprenticeship),
   journeyman after that, and master only from 16 years (a human age of 30) and then by a
   chance that rises evenly from nothing at 15 years to a half at 35 years (a human age of
   49) and stays there. A quarter of the persons with a vocation are masters, none is
   younger than 30, an eighth of them are in their thirties, and half the persons of 50
   and older are masters. Years alone cannot make a master the exception, since the median
   person has 24 years in its vocation, and the head of a household as the master leaves a
   priest who lives with its brother a journeyman for life.

2. **The draw of the grade has a stream of its own**, purpose 0x4e0c, keyed by the
   household and the person as 0x4e0b is: one number u, and the person is a master where u
   is below the chance of its years. The bells of 0x4e0b do not move, so a person whose
   grade stays keeps its ranks. And since u stays and the chance only rises, a person who is
   a master stays one as it grows older, in the world and in play. The player of the start
   demo draws its u from the slot past the household, as its skills do now.

3. **No masters in poor households?** The Poor "own no tools of a trade". A master only in
   a Common or richer household makes masters 15.5 % and takes the master labourers, the
   master servants and the master beggars out. *Recommended*: not now. The grade also
   scales the boosts of the vocation, and an old beggar knows the streets better than a
   young one. The list of roles of section 8 is the place for "who owns the workshop".

4. **A people reads where it can pay for it.** *Recommended*: a race that lists Reading and
   writing unlocks it only for the persons of a household of Comfortable wealth or richer
   ("a skilled trade, a shop or a small office"). Readers fall to 12.2 % of the grown
   persons, nobody reads in a Poor or a Destitute household but by a vocation that writes,
   and a reader is a sign of wealth. Among the five reading peoples a quarter can read, and
   among the others 7.5 %.

5. **Only Reading and writing.** The other unlocks of a race with a boost of 0 (Engineering
   of the Rainkeepers, the Canal folk; Ciphers of the Boughwalkers; Medicine of the
   Flinchless) stay for all its persons: they are the craft of a people, not schooling.
   *Recommended*: as said. The other way is one rule for every boost of 0 of a race.

## What changes

The three numbers of point 1 and the wealth of point 4 go into the Parameter Set, with a
`[Description]` and a `[Range]`:

| Parameter | Default |
|---|---|
| Master least years | 16 |
| Master chance | 0.5 |
| Master chance years: the years over which the chance rises to its height | 20 |
| Race reading wealth: the least wealth level at which a race unlocks reading | 3 (Comfortable) |

1. `Grade`: apprentice 0 to 6, journeyman from 7. `Grade.Of(years)` gives apprentice or
   journeyman, and the master is the rule's.
2. `SkillRules`: the draw of point 2, and the wealth of the household read for Reading and
   writing. `SkillsOf` already has the household; `SkillsOfOneMore` too.
3. society-generation.md section 12.1 (the grades), 12.3 (the note under the table), 12.4
   (the rule and its parameters) and 12.6 measured again. Section 1.1 names the purpose
   0x4e0c.
4. `SkillTests`: the grade against the rule, no master below 16 years, and a master who
   stays one at a later age. The hashes of the Peopled stage are set again: every world
   changes.
5. The start demo needs no change: it shows the grade it is given.
6. The readme, "Grade": "by the years since the working age" becomes "by the years since the
   working age and, for a master, by chance".

## The ranks

Fewer masters means lower ranks: a master has 1.5 times the boost of its vocation, a
journeyman 1. The share of ranks of 6 and more falls. The ranks of the persons who stay
masters do not change.

## As built

Built on 2026-12-14 as recommended in all five points. The rule is society-generation.md
section 12.4, and 12.6 is measured again.

**What differs from the plan:**

- The least years of a master are on the list `Grade` (its `FirstYear`, as the first years
  of the other two grades), not in the Parameter Set: the Parameter Set holds the chance
  (`MasterChance`, `MasterChanceYears`) and the wealth (`RaceReadingWealth`, the `Value` of
  a `WealthLevel`). `Grade` lost its last year and `Grade.Of`: the grade is the rule's,
  `SkillRules.GradeOf(vocation, human age, u)`.
- `SkillRules.RaceBoost(race, skill, wealth)` says what a race gives a skill in a household,
  and the start demo reads it, so its sheet names the race as a source of Reading and
  writing only where the race gives it. The player has the wealth of its home household,
  as its vocations do.
- `SkillTests` holds that nobody is a master below 16 years, the chance at 16, 35 and 80
  years, that a master stays one at every later age for a hundred draws, and that a race
  reads only in a Comfortable or richer household.

**What the measurements say** on the 100 kingdoms of section 12.6: masters 24.1 %, none
under 30, half the persons of 50 and older; grown readers 13.1 %, none in a Destitute or a
Poor household. What the plan measured on the 25 kingdoms of the default seed holds. The
ranks fall: 2.8 % are 5 or more, against 6.3 %, and none is 10.
