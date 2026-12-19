# Plan: the rework of the talk

**Status: implemented on 2026-12-19**, in `Play` (`Talk.cs`, `Regard.cs`, `Business.cs`,
`Troubles.cs`, `Memory.cs`, `Rules.cs`, the save), `PlayDemo`, `Voices` and `Play.Tests`. The
user ruled on four points. The rest was built as recommended, without a ruling on each: the
part "Built without a ruling" lists it. Every number is a first value. Nothing of `model` or
of `WorldGenerator` changed, so no world changed.

It builds on [first-play.md](first-play.md), "Second: talk". What stays from there: the rule
decides the facts, the facts decide what the player learns, the LLM only words them, a person
tells one thing of a topic at a time in a fixed order, and a talk costs no time.

## What was asked

The talk worked, and was simple: five topics, anybody of 5 or older was asked anything,
everybody told the same facts in the same detail, and a person held no view of the player. The
user asked for:

- new topics: introduction, vocation, needs;
- an amount of detail that reflects the age, the vocation and the Wits of the person;
- what a person thinks of the player, in a simple version that will be expanded;
- a memory of the dialog with a person;
- topics that are on offer by the age of the person (no talking to babies), its vocation (craft
  and sales people would like to do business), what it thinks of the player, and the memory
  (the introduction first, then the others).

## Ruled by the user

1. **Needs** is the topic "How you fare" reworked, not a second topic beside it. Its id stays
   `howYouFare`: the saves and the `.talks` files hold it.
2. **Business** is a topic of its own, as a hook: it tells what a person makes or sells. Nothing
   is bought yet, and trade plugs in there.
3. **Names stay visible.** The list of a settlement shows everybody with its name, as before.
   The introduction is the greeting that opens the other topics.
4. **The regard** is a rule with no draw, and play adds small gains to it.

## The topics

Eight, in the order a view shows them (`Topic.Shown`). `Topic.All` keeps the order of the ids,
and a new topic goes last there.

| Topic | Question | What a person tells, in its order | What the player learns |
|---|---|---|---|
| Introduction | Who are you? | One thing: its name; from plain what it is in its household, by its head, and its vocation with its grade; in full the faction of its household | The head and the faction, heard of |
| This place | What is this place? | The settlement, then the households of standing | As before |
| The kingdom | Whose land is this? | Who rules, the capital, the wonder | As before |
| The roads from here | Where do the roads go from here? | The routes from the settlement | As before |
| The kingdoms around | What lies beyond this kingdom? | The kingdoms across the border | As before |
| Vocation | What is your work? | What it is, with its grade, and in full what the vocation does (`Vocation.Description`); its tools (`Vocation.Tools`); what the land gives its work | Nothing |
| Business | What do you have to offer? | What it sells, and that it would do business; a crafter in full: that its workshop can be used, for a fee | Nothing yet |
| Needs | How are you faring? | Its pressing needs (`Troubles`), as before | Nothing |

- **The land** of the topic Vocation is the `Fortune` of the household where the person holds
  the vocation of its head: "There is plenty of iron ore around here, which is good for my
  work", or little, or the trade of the place. Otherwise it is the main resources of the
  vocation ("My work needs timber"), or that the work lives off trade.
- **What a vocation sells** (`Business.GoodsOf`) is made up in `Play`, a few words for each of
  22 vocations, as what a reason knows is. The domain has no goods: the plan of trade replaces
  the list.

## What a person offers

`Talks.Offers(person, topic)` says whether a person ever offers a topic, and
`Talks.Offered(playthrough, world, person)` gives its offers now, each **open** or **closed**
with the reason. `Talks.Ask` on a topic that is not open answers `TalkResult.Refused`: no line,
no action, and nothing is kept of it.

- **Its age.** Under 5 (`Rules.TalksFromAge`) a person offers nothing: it is met, and not
  asked. Under 12 it offers nothing of the kingdom, the roads and the kingdoms around.
- **Its vocation.** Only who has a vocation offers it. Only who does business offers Business
  (`Business.Does`): the sectors Processing and Craft, the merchant, the shopkeeper and the
  innkeeper, and not an apprentice.
- **The memory.** Until the person has introduced itself, only the introduction is open.
- **The regard** (`Rules.RegardFor`). A person names itself to anybody. It tells of its place
  unless it is hostile, and of the kingdom, the roads, the kingdoms around, its vocation and
  its business from neutral. Its needs it tells to somebody it is friendly to, and a child
  under the working age from neutral.
- **Unchanged**: of the kingdoms around only who deals with far places can tell
  (`Talks.CanTell`). The others offer the topic all the same and answer that they know
  nothing: finding who knows is play.

## The regard

What a person thinks of the player: a number from −100 to 100 (`Regard`), read as one of five
levels (`RegardLevel`): hostile under −30, wary under −5, neutral under 12, friendly under 50,
trusting from 50. `Regards.Of` is the first view and what play has gained. A playthrough stores
nothing of it.

```
first view = 10   the player is of the race of the person
           + 40   the player is of its household, where its story lets it know its surname
             10   else: the home of the player is in its settlement, where its story lets it know its hometown
           + round((Sociability − 50) × 15 / 50)          # −15 to 15
           + round((Compassion − 50) × 10 / 50)           # −10 to 10
           + clamp((Presence of the player − 7) × 2, −12, 12)
           + clamp(4 × levels the player is poorer than the household, or 2 × levels it is richer, −10, 10)
           + 8    the person holds the vocation of the player, or its second
           + 10   the person is under 13
gained     = 5    the person has introduced itself
           + 5    it has told of its vocation
           + min(15, 5 × the later days they met on)   once it has introduced itself
```

- No draw: the facets of the persons are varied enough, and a rule without one can be read back.
- A later day is counted when the player meets the person, not when it asks: `Memory.Visits`
  and `Memory.LastDay`, moved by `Memories.Meet`.
- The player sees the level as a word on the card ("wary of you"): a face shows it. On
  2026-12-19 the user asked for the number too: the play demo shows it beside the word, with the
  number the next level starts from.
- The home of the player is kept from it unless its story tells it. So its kin think of it as
  kin only where it knows its surname, and its neighbours where it knows its hometown. That is
  not ruled on.

## The detail

How much a person tells in one answer (`Talks.DetailOf`): brief, plain or full. It is a
function of the person and the topic only. It never reads the regard or anything play changes,
so the things a person has to tell of a topic are a fixed list, and the number in its memory
stays a place in it.

```
level = plain
      − 1   its Wits at its age are 5 or less          # the 10th percentile of kingdom-statistics.md
      + 1   its Wits at its age are 10 or more         # the 90th
      + 1   the topic is of the field of its vocation  (Rules.KnowsWell)
      + 1   of its vocation and its business: it is a master        − 1   it is an apprentice
brief   always, under 13
plain   at the most, under 18
```

The fields: this place for the innkeeper, the official, the priest and the guard; the kingdom
for the official, the noble and the scholar; the roads for the carter, the merchant, the sailor
and the innkeeper; the kingdoms around for the merchant, the sailor and the scholar.

| | Brief | Plain | Full |
|---|---|---|---|
| This place | "This is Haverminster." | Its kind and its kingdom, the temples | And its persons and households |
| Households of standing | 1, by its name | 3, with its wealth, its faction and its head | 5 |
| The kingdom | Its name, the capital | Who rules, the capital, the wonder | The same |
| The roads | 2 routes, without where they lie | 4, with the direction | All |
| The kingdoms around | 2, by name and direction | 4, with the capital | All, with the route across |
| Vocation | What it is, one tool | Its grade, three tools, the land | What the vocation does, six tools, the land |
| Business | What it sells | And that it would do business | And the workshop of a crafter |
| Needs | 1 need, no reason | 2 needs, one reason each | All, two reasons each |

Only what is told is learned: somebody brief teaches the name of a kingdom across the border
and not its capital.

## The memory

`Memory` holds beside what it held: the hour the person introduced itself (`Introduced`), on
how many days they met (`Visits`) and the day of the last meeting (`LastDay`). The save writes
them, and its format is still 1: a memory from before reads as met on one day, and one that
has told of a topic as introduced at its first hour, so an old save plays on.

## The words

`Speaker` (`Voices`) gains what the speaker thinks of the one who asks, the name of the player
once the person has introduced itself, whether they talked on an earlier day, and the detail.
`TalkPrompt.Asked` says it: a stranger or "Ada, a traveller", one short sentence from somebody
brief, "You are wary of Ada, and it shows in how you speak". `Voice.SayAsync` lets a line use
the name of the player. Earlier lines are not sent to the model: it is small.

## Built without a ruling

- The regard shows as a word; a closed topic shows as a button that waits, with the reason.
- The detail changes what the player learns, not only the words.
- Processing does business (the baker, the brewer, the butcher). The carter, the sailor and
  the healer wait for rides and services. The courtesan is left out: the player can be under 18.
- The topics of the kingdom are not offered under 12. Before, a child was asked and knew nothing.
- The names: Offer, Regard, Detail.
- A wary person tells of its place only, and a hostile one says who it is and no more.
- Kin and neighbours know the player only where its story lets the player know them.

## As built

What differs from the plan the user approved:

- **Nothing is stored of the gains.** The plan had a number `Gained` in the memory. The gains
  follow from the memory as it is (introduced, told of its vocation, the days), so the regard
  cannot drift from what happened. A gain that has no trace of its own, such as a gift, will
  need a number.
- **A later day is counted at the meeting**, whether or not anything is asked: the card shows
  the topics that opened as soon as the player opens it.
- **The first view adds in whole numbers.** Each part is rounded by itself, so the same race is
  10 more whatever the facets are. A sum that was rounded once made it 10 or 11.
- **The levels were set by the measurement**, not as planned (−40, −10, 20, 50): see below.
- **A cap cuts the list, not what is told.** A person who is brief has the first two kingdoms
  around to tell of; where one of them has no capital, it tells of one.

**Measured** on 2026-12-19 with `TalkMeasures` (`TALK_MEASURE=1`), on the 6,314 persons of the
kingdoms (0, 0), (1, 0) and (0, 1) of the default seed:

- **Who talks**: 5,719 are 5 or older, and 595, 9.4 %, are too young.
- **The detail** of those of 18 or older, on their place: 19 % brief, 62 % plain, 19 % full.
  Of everybody who talks: 29 % brief, since every child is. Of their vocation 31 % tell in
  full, and of their business 41 %: the masters.
- **The first view** of a common stranger of another race and of middling Presence: −23 to
  28, 1 in the middle, and −8 to 10 for eight in ten. Of the player of the tests, of the first
  race, comfortable and with a Presence of 9: −15 to 39, 8 in the middle.
- **With the levels as planned** nobody was hostile or wary, and a grown person told the
  stranger its needs at once in 0.8 % of the cases, and in 52 % after two later days. The
  levels were set to −30, −5, 12 and 50.
- **With the levels as set**, for the stranger: 6 % are wary after the introduction and 21 %
  friendly; the needs are open for 15 % of the grown after the introduction, 39 % after asking
  of the work, 70 % after one later day, 89 % after two and 98 % after three. For the player of
  the tests: 53 %, 80 %, 95 % and 99 %. Nobody is hostile, and next to nobody trusting: only
  kin get there.
- **Who does business**: 17 % of who talks. A capital has 84 in the middle, a city 39, a town
  9, and a village 1: 36 of 87 villages have nobody.
- **How much there is to ask**: in the capital a person has 2 to 6 things to tell of its place,
  4 in the middle, 2 of the kingdom, 2 to 3 of the roads, 2 to 3 of its work, 1 to 2 of its
  business and 1 to 4 of its needs.

**In the browser**, on a copy of a save of 2026-12-17 in a village: a child of 0 has no topic
and the page says it is too young; a carpenter that was wary offered the introduction only,
and asking of the kingdom was refused; after it said who it was ("I am Iria Uralendove. I am
the head of my household. I am a master carpenter.") the other topics opened but the needs,
and it was neutral; it told of its work in three things; a line of its business came worded by
the model; back on the next day it was still neutral, and on the day after friendly, with the
needs open. A person met in the old save counted as introduced.

Found on the way, and not part of this change: the old save names a settlement the world of
today does not have, so `/api/known` fails for it and the map shows no names. The world has
changed since the save was made.

## Open

- **What else moves the regard**: a gift, a trade, a quest, a crime, the faction and the belief
  of the player, and a regard that falls. The simple version only rises.
- **Hostile and trusting** are reached by next to nobody. They wait for what moves the regard.
- **The household and the settlement** have no regard of their own: a person does not think
  better of the player because its wife does.
- **Trade**: what Business sells for, and the workshop of a crafter.
- **The words of the model** with the new facts were not measured. A fact of a vocation is
  long, and a long fact is recited or bent more often.
- **The player says nothing of itself.** The person learns the name of the player at the
  introduction, and no more.
