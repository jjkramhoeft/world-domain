# Plan: the stats of a person

Status: implemented 2026-12-10. The rules are in
[society-generation.md](../society-generation.md) section 10 and Appendix A, and the
readme has the concepts "Stats", "Ability", "Facet", "Conviction" and "Life stage". The
user decided the seven points under "Decided" that day. This document keeps what was
asked, the decisions, what was weighed and, at the end, what was built otherwise than
planned. Where the two differ, the rule documents hold.

## What was asked

On 2026-12-10 the user asked how far the readme of the repository `charactorcreation`
could be adapted for the stats of a person in this domain, and then for this plan.

The source is two documents outside this repo, so the plan carries what it takes from
them:

- "Character Creation and Stats model for RPGs: Players, NPCs", the readme, dated
  2026-12-05. An early draft: one stat model for the player and every NPC, in layers.
- "Character Stats for RPGs: Players, NPCs, Dialogue and Economy", dated 2026-11-25. The
  earlier note behind it, with a survey of stat systems, a check rule and an economy.

[braindump.md](../../braindump.md), "Character Stats", says the stats should live on
`Person` and lists base traits and current values. Its base traits are nearly a subset of
the abilities below.

## What exists

- **A person** (society-generation.md section 7) has a name, a race, a sex, an age, a role
  in its household, a vocation, family links and looks. Its household gives the wealth,
  the faction and the home. Nothing says what a person is good at, how it acts or what it
  believes.
- **A race** (section 2) has no size and no lifespan. Both are open there. Every race ages
  as the human races do (section 7, "Open").
- **A vocation** (section 8) has a sector, a lowest tier, a share and a standing. The role
  of a person in its vocation (apprentice, master) is open.
- **The looks** (section 9) are the pattern this plan follows: derived data on the Stub,
  drawn with the person from streams of their own, with the natural hair color kept beside
  the greyed one.

## Scope

The source has more than a generator of derived data can hold. Each part lands in one of
four places:

| Part of the source | Where it lands |
|---|---|
| Race, gender, age, looks, hometown, family, wealth, faction, professions, guilds | Here already: `Race`, `Sex`, `Age`, `Looks`, `Settlement`, `Household`, `WealthLevel`, `Faction`, `Vocation`, and a guild is a form of faction |
| Attributes, facets, values, height, weight | **This plan**: derived data on the Stub of a person |
| Skills | Later, with the role of a person in its vocation (see "What was weighed") |
| The weights of the needs | Later: a pure function of the facets, the values and the race. Calculated when something reads it, never stored. Built on 2026-12-17, with the satisfaction at the start of play: [needs.md](needs.md) |
| Need satisfaction, stress, mood, opinions, fame, health, actual and perceived wealth | Played data, phase 2 |
| Creation points, the reason to be adventuring, the pick of a portrait | The playthrough, phase 2 |
| Checks, dialogue, quests, prices, production and consumption | Gameplay, phase 2 |
| Faith | Waits for the belief system, which is not defined |

## Decided

The user decided these on 2026-12-10:

1. **What a person believes is a conviction.** The source calls it a "value". In this repo
   a value is an entry of a list of the reference data ("a value of `Race`") on every
   page.
2. **What a person can do is an ability.** The source calls it an "attribute". A type
   `Attribute` in the namespace `model` would hide `System.Attribute`, and
   char-gen-stump.md already lists "Abilities". "Facet" is kept.
3. **An ability runs from 1 to 20, and the average human has 7**, as the readme of the
   source says. Its earlier note has 1 to 10 with 5.
4. **The human races differ in body and in convictions only.** races-basis.md says of the
   seven human races that they differ in homeland, way of life, build and coloring "and
   in nothing else". A human race has a height and a build, and leanings in its
   convictions from its way of life. It has no factor on any ability or facet.
5. **The sex moves the height and Might**, and nothing else. No ability of the mind, no
   facet and no conviction reads the sex.
6. **No new stage.** The stats are drawn in the Peopled stage, after the looks.
7. **The skills wait** for the role of a person in its vocation.

## Names

| The source says | Here |
|---|---|
| Character, NPC | Person |
| Gender | Sex |
| Profession, secondary profession | Vocation, by-work (section 8) |
| Region | Kingdom |
| Family (name, wealth, faction) | Household |
| Guild | A faction of the type Vocation |
| Attribute | Ability |
| Facet | Facet |
| Value | Conviction |
| Stats | Stats: the abilities, the facets, the convictions, the height and the weight of a person |

## Proposed decisions

These are the design of the plan. The user has seen them and has not ruled on each.

1. **Stats are derived data and part of the Stub.** They are gameplay-relevant facts of a
   person at the start of play, so they are a pure function of the foundation. `Person`
   gets `Stats`, as it has `Looks`.
2. **Four new lists in the reference data**: `Ability`, `Facet` and `Conviction`,
   ten entries each, with an id, a name and a description, and `LifeStage`, nine entries
   with their ages. The rules read `Index`, and a later rule can name an entry
   (`Ability.Might`), so a new entry goes last.
3. **The Stub keeps the grown value.** An ability and the height are drawn as the person
   has them fully grown. What the person has at its age is calculated from that, as the
   looks keep the natural hair color beside the greyed one. So played data can let a
   person age without a new draw.
4. **Every person has stats**, a newborn too. A child has no vocation, so nothing of a
   vocation is in its stats.
5. **A stat is a small whole number**: an ability 1 to 20, a facet 0 to 100 with 50 in
   the middle, a conviction −50 to 50 with 0 in the middle, the height in cm and the
   weight in kg.
6. **What moves a stat** is said on the lists, not in the code:
   - a race leans its abilities, its facets and its convictions, and has a height and a
     build
   - a vocation trains a main and a secondary ability, and can lean a conviction
   - a faction leans the conviction of its type in the households that belong to it
7. **A family is alike in what it believes.** Half of the draw of a conviction is the
   household's and half the person's own. A servant has only its own.
8. **Five new hash purposes**, 0x4e05 to 0x4e09, one stream per kind of stat. So no name,
   age, vocation or look of any person moves, and a new entry in one list moves only that
   list's stats.
9. **Nothing reads the stats yet** but the demo app. The first reader in the generator is
   to be chosen when the rules of the vocations (section 8) are written.

## The lists

**Abilities**: what a person can do.

| Ability | Covers | Group |
|---|---|---|
| Might | Strength, force | Body |
| Magic | Power, how fast it comes back | Mind |
| Agility | Speed, coordination | Body |
| Dexterity | Precise work of hands and fingers | Body |
| Endurance | Stamina, health, toughness | Body |
| Wits | Reasoning, memory, learning | Mind |
| Insight | Perception, reading people, intuition | Mind |
| Presence | Charm, authority, force of personality | Bearing |
| Beauty | Looks, build, posture | Bearing |
| Attunement | Bond with beasts, feel for land, weather and living things | Mind |

**Facets**: how a person tends to act. 0 is the low end, 100 the high end.

| Facet | Low end to high end |
|---|---|
| Boldness | Timid to reckless |
| Greed | Generous to grasping |
| Honesty | Deceitful to candid |
| Compassion | Cruel to kind |
| Sociability | Reclusive to gregarious |
| Temper | Calm to volatile |
| Discipline | Lazy to diligent |
| Curiosity | Incurious to inquisitive |
| Decency | Promiscuous to chaste |
| Seriousness | Prankster to stiff |

**Convictions**: what a person believes. −50 rejects it, 50 holds it fully.

| Conviction | At 50 |
|---|---|
| Law | Rules must be obeyed |
| Tradition | The old ways are right |
| Family | Kin come first |
| Wealth | Money is the measure of worth |
| Faith | The gods are real and watching |
| Knowledge | Learning is sacred |
| Power | Strength earns the right to rule |
| Freedom | No one should be ruled |
| Pleasures | Life is for enjoying |
| Nature | The wild and its creatures come first |

## The rule

Stage: Peopled, after the looks (section 9.7). The rule reads the Stub of the person, the
Stub of its household and the type of the faction of the household, and changes none of
them.

| Parameter | Default |
|---|---|
| Ability average | 7 |
| Ability spread | 2 |
| Facet spread | 15 |
| Conviction spread | 20 |
| Household share of a conviction | 0.5 |
| Main and secondary ability of a vocation | +2 and +1 |
| Faction conviction | +15 |
| Might of a man | +1 |
| Height of a woman | 0.93 of that of a man |
| Height spread, build spread | 0.04 and 0.10 |

```
bell = u1 + u2 + u3 − 1.5              three numbers of a stream: −1.5 to 1.5, the middle most often

streams, keyed as in section 6:
    key(0x4e05, household slot, person slot)    the abilities: one bell each, in the order of the list
    key(0x4e06, household slot, person slot)    the facets
    key(0x4e07, household slot, person slot)    the convictions, the person's own part
    key(0x4e08, household slot, person slot)    the height, then the build
    key(0x4e09, household slot, 0)              the convictions, the household's part

grown(a)   = ability average + race(a) + sex(a) + vocation(a) + ability spread · 2 · bell
             sex(Might) = 1 for a man. vocation(a) = 2 for the main and 1 for the secondary
             ability of the vocation of the person, 0 without one
ability  = grown(a) · age factor(group of a, life stage), rounded, within 1 to 20

facet      = 50 + race(f) + facet spread · 2 · bell, rounded, within 0 to 100

conviction = race(c) + faction(c) + vocation(c) + conviction spread · 2 · part, rounded, within −50 to 50
             part = √share · household bell + √(1 − share) · own bell      a person of the family
                    own bell                                                a servant
             faction(c) = 15 for the conviction of the type of the faction of the household:
                 Family Family · Race Tradition · Vocation Wealth · Belief Faith · Magic Knowledge · Place Law

grown height = height of the race · (0.93 for a woman) · (1 + height spread · 2 · bell)
height       = grown height · growth(age): a straight line through
               (0, 0.29), (2, 0.49), (10, 0.78), (18, 1)
weight       = build of the race · (1 + build spread · 2 · bell) · (0.7 + 0.3 · min(1, age / 18)) · (height in m)²
```

The life stages are those of the source. Their ages are those of the human races for
every race, until the races have ages of their own:

| Life stage | Ages | Body | Mind | Bearing |
|---|---|---|---|---|
| Infant | 0 to 1 | 0.15 | 0.15 | 0.5 |
| Toddler | 2 to 4 | 0.3 | 0.3 | 0.6 |
| Child | 5 to 12 | 0.55 | 0.6 | 0.7 |
| Teenager | 13 to 17 | 0.85 | 0.85 | 0.9 |
| Young | 18 to 29 | 1 | 0.95 | 1 |
| Adult | 30 to 44 | 1 | 1 | 1 |
| Middle-aged | 45 to 59 | 0.9 | 1.05 | 1 |
| Senior | 60 to 74 | 0.75 | 1.05 | 0.95 |
| Very old | 75 and up | 0.6 | 1 | 0.9 |

- With the defaults a grown person of a human race without a vocation has abilities of
  1 to 13, and 7 most often. A race, a vocation and the sex can add up to 6, so 20 is rare.
- Two persons of a family share half of what moves a conviction, so their convictions
  correlate by 0.5 before the leanings.
- The ages of a life stage are on the list `LifeStage`. The factors and the points of the
  growth line are first values, and fixed numbers of the rule like the ages of section 7.

**What the lists must say.** All of it is new reference data, with no leaning as the
default:

| On | New | Source |
|---|---|---|
| `Race` | `Height`, the cm of a grown man, and `Build`, the kg per m² of a grown person | The line "Looks" and the part "Appearance" of the entry in races-basis.md |
| `Race` | `Abilities`: −3 to 3 for the abilities it names. None for a human race | The hidden trait and the looks of the entry: sight almost all the way round is Insight, a heart at twice the pace Agility, a body that feels no pain Endurance |
| `Race` | `Facets`: −20 to 20 for the facets it names. None for a human race | The part "Way of life", where the hidden trait shapes it |
| `Race` | `Convictions`: −20 to 20 for the convictions it names | The parts "Way of life" and "Factions" |
| `Vocation` | `MainAbility` and `SecondaryAbility` | The table below |
| `Vocation` | `Convictions`: −15 to 15 for the convictions it names | The line "Lore" of the entry in research/vocations.md |

The abilities of a vocation follow its sector, and a vocation can say otherwise:

| Sector | Main, secondary | Vocations that say otherwise |
|---|---|---|
| Land and water | Endurance, Attunement | Miner and Quarryman: Might, Endurance. Hunter: Attunement, Dexterity |
| Processing | Endurance, Dexterity | |
| Craft | Dexterity, Wits | Smith and Mason: Might, Dexterity |
| Trade and transport | Presence, Wits | Carter: Endurance, Attunement. Sailor: Agility, Endurance |
| Service | Insight, Presence | Servant: Endurance, Insight. Entertainer: Presence, Dexterity. Courtesan: Beauty, Presence |
| Governance and war | Presence, Might | Soldier and Guard: Might, Endurance. Official: Wits, Presence |
| Faith and learning | Wits, Insight | Priest: Presence, Insight |
| Supernatural | Magic, Wits | Seer: Magic, Insight |
| Margins | Endurance, Agility | Labourer: Might, Endurance. Beggar: Insight, Presence. Thief: Dexterity, Agility. Bandit: Might, Agility |

## What changes in the readme

The readme decides the names, so it changes first, with the names of "Decided":

- The tree of concepts: a line "Stats" under the society.
- "Person": a person has stats.
- A new concept "Stats", and one each for "Ability", "Facet" and "Conviction".
- "Reference data": the four lists.
- "Kingdom generation stage": the Peopled stage contains the stats.
- "Status": the stats are generated.

## Steps

1. `README.md`: the changes above.
2. `docs/society-generation.md`: a new section 10 "Stats" with the lists, the rule and its
   parameters. The head, the table of section 1 and the Stub of sections 1.2 and 7 name
   the stats. Section 2 gets the five new facts of a race, section 8 the three of a
   vocation, and Appendix A a table of the heights, the builds and the leanings.
3. `model/static`: `Ability`, `Facet`, `Conviction` and `LifeStage`. `Race` and
   `Vocation` get the new arguments, all optional.
4. `model/Stats.cs` and `Person.Stats`. `Stats` gives the grown and the present value of an
   ability, a facet, a conviction, the two heights and the weight.
5. `model/parameters/ParameterSet.cs`: the parameters of the table in `PeopleParameters`,
   each with a `[Description]` and a `[Range]`.
6. `WorldGenerator/People/StatsRules.cs`, called from `PersonRules` after the looks.
7. Run the tests before the digest changes: every reference hash must still hold. That
   shows that no person has moved.
8. `WorldGenerator.Tests`: `PeopleDigest` writes the stats, and the hashes of the Peopled
   stage are set again. New tests: every stat is within its range, a person without a
   vocation has no vocation in its stats, and the four lists keep their rules.
9. Write the leanings of the 28 races and the 51 vocations, from the sources of the table
   above. This is the largest step. Until it is done the stats come from the sex, the age,
   the faction and the draw only.
10. `MapDemo`: the list of the persons of a household shows the stats of each.
11. Measure (see below) and write the numbers into section 10.
12. `docs/adding-a-race.md` (the five new arguments and the row of Appendix A),
    `docs/races-basis.md` (where the leanings of an entry come from) and `CLAUDE.md` (the
    section, the lists and the status of this plan).

## To measure

On the 196 kingdoms of section 7 (361,482 persons):

- The mean and the spread of each ability, each facet and each conviction: of all
  persons, of the grown ones, and per race.
- The share of the stats that stand at an end of their range.
- How alike two persons of a family are in a conviction, against two of a settlement.
- The height and the weight of the grown persons of each race, by sex.
- The time to the Peopled stage and the size of a peopled kingdom, before and after. A
  person gains about 35 small numbers, so a median kingdom is expected to grow by well
  under a tenth of its 2 MB.

## Done when

- `dotnet test world-domain.slnx -c Release` passes, with the new tests.
- Step 7 held: the hashes of the Peopled stage were unchanged before the digest was.
- A grown person of a human race without a vocation has 7 as the mean of every ability,
  within 0.2.
- Under 1 % of the abilities stand at 1 or at 20.
- An evicted kingdom comes back with the same stats (`EvictionTests`).
- The demo app shows the stats of the persons of a household.

## What was weighed

- **Other names.** "Value" and "Ideal" for a conviction, "Attribute" (with a type
  `PersonAttribute`) and "Trait" for an ability. The user chose on 2026-12-10.
- **A human race that leans like any other race**, and one with a body and nothing else.
  The first goes against races-basis.md. The second leaves the way of life of a human
  race out of what its persons believe.
- **The sex moving the height only, or a table per ability.** Might alone is the one
  ability where the body decides.
- **The skills now.** The source has 33 skills, unlocked by a profession. Left out: Labor
  and Craft are its only skills of production, so about twenty of the 51 vocations would
  share one number. The level of a person in its vocation is closer to the open role of
  section 7 (apprentice, master), and a skill that no check reads cannot be tuned.
- **A stage of its own.** A stage after Peopled would leave the Peopled hashes alone. It
  would also add a row to the stage table, a state to `World` and a second pass over every
  person, for a draw that needs nothing the Peopled stage lacks. The looks were added to
  the Peopled stage the same way.
- **The abilities before the vocation**, so that the strong become smiths. That is the
  better cause, and it changes the vocation of every person. The plan draws the stats
  after the vocation and lets the vocation train its abilities. It can be turned around
  when the vocations of a place are specified (section 8).
- **The wealth of a family from its main profession**, as the source has it. Here the
  wealth of the household picks the vocation (section 7). Kept as it is.
- **The height and the weight in `Looks`.** A portrait shows them. Looks are entries of
  lists, repeated word for word in every picture, and a number is not such an entry. A
  prompt can read both.
- **One stream for all stats.** A new ability would then move every facet and conviction
  of every person. One stream per kind keeps a list to itself.
- **A child that takes after its father and its mother**, as it does in its colors. It
  needs the stats of a parent who does not live in the household, and a rule for which
  abilities are of the blood. Left open. The convictions get the cheaper rule: a share of
  the household.
- **A draw of one number per stat.** Even numbers give as many persons with a Might of 1
  as of 7. Three numbers give the bell.

## Open

- **The ages of the races** (section 7). An Orc is grown at twelve and a Swiftborn is dead
  at thirty, and both age as a Midlander here. The life stages are written so that they
  can read the lifespan of a race when it has one.
- **Magic and the Supernatural field.** Magic is drawn like any ability. Section 8 has
  decided that mages follow the field.
- **Kin alike in body.** See "What was weighed".
- **The height, the weight and the wealth.** The source lets the height and the weight
  move the abilities, and a poor household could be shorter. Neither is in the rule.
- **A small child.** An infant has a Law conviction and a Decency facet. Nothing reads
  them before the person is of age, but the rule does not say so.
- **The role of the faction.** A household of an opposition could lean to Freedom and one
  of a ruling faction to Law and Power.
- **The first reader.** The principle of the source is that every stat must show
  somewhere. In phase 1 that is the demo app and the texts a portrait and a description
  are authored from.
- **The Twofold.** A Twofold is male to about thirty and female after. Its Might and its
  height follow the sex of the Stub.
- The numbers are first values.

## As built

The steps were taken on 2026-12-10. What differs from the plan above:

- **The factors of the life stages are on the list**, not fixed numbers of the rule:
  `LifeStage` holds its ages and a factor for each group of abilities. The groups are a
  fifth small list, `AbilityGroup`.
- **A type of faction holds its conviction** (`FactionType.Conviction`), and **a sector
  holds the two abilities** its vocations train unless they name their own. So everything
  that moves a stat is on a list, as proposed decision 6 asks.
- **Three more vocations name abilities of their own** than the table of the plan has:
  the weaver (Dexterity, Endurance), the artificer (Wits, Dexterity) and the scribe (Wits,
  Dexterity).
- **What a person has at its age is calculated from the rounded grown value**, not from
  the number before rounding, so that played data can do the same from the Stub. The Stub
  keeps the grown weight where the plan kept the build.
- **`Race` refuses a human race that leans an ability or a facet**, and a test holds the
  list to it.
- **The stats are 112 bytes a person**, 0.19 MB for the median kingdom: about a tenth of
  its 2 MB, where the plan expected well under a tenth.

- **A life stage has a description** of what a picture shows of a person of the stage,
  asked for by the user the same day: the portraits will need it.

- **The abilities stand group by group in the list**: the body, the mind, then the
  bearing. The user reordered `Ability` the same day, after the first measurement. An
  ability takes its number from the stream by its place, so every person got other
  abilities; the hashes were set again and section 10 measured again. The table under
  "The lists" above has the order of the source.

Step 7 held: with the stats drawn and the digest unchanged, all 139 tests passed with
their old hashes. The three hashes of the Peopled stage were then set again for the
digest that writes the stats.

Against "Done when":

- The tests pass: 144, five of them new.
- The grown abilities of the persons of a human race without a vocation have a mean of
  6.98 to 7.01, and a man 7.99 in Might.
- 0.05 % of the grown abilities stand at 1 or at 20, and 0.06 % of the abilities of the
  persons of 18 and older. Of all persons at their age it is 3.6 %: an infant has a sixth
  of its grown ability, which is 1. The line of "Done when" did not say which was meant.
- An evicted kingdom comes back with the same stats: `EvictionTests` compares the digest.
- The demo app shows the stats in the list of the persons of a household: the height, the
  weight and the ten abilities on one line, the ten facets on the next and the ten
  convictions on the third, each with its number. A facet that stands 25 or more from
  the middle also has the word of its end.

The measurement is in society-generation.md section 10. The leanings of the races and the
vocations were written from races-basis.md and are judgement: nobody has reviewed them.
