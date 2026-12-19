# Covers and the years of the work

Status: implemented on 2026-12-19, in `Play` (`Talks`, `Covers`, `Rules`). Built as recommended, without a ruling on each point, except one point that the measurement changed (see "As built"). The words of the covers and the numbers are first values. The play demo and the voices do not read the cover yet: see "Left for the play demo and the voices".

## What the braindump asked

The part "Play Demo Changes" of braindump.md asks two things of the talk:

- In the answer to "Who are you?" some vocations present themselves more subtly. A courtesan names something more flattering. A thief calls itself a traveller or an adventurer and hints that it can obtain things. The same goes for bandits and other vocations that are not socially accepted. This is most true when the player is a new acquaintance. A person that trusts the player and thinks well of it can be more candid.
- "What is your work?" should not always say "I am a journeyman". It should name how long the person has done the work, or say that the work is new to it.

## How it was read

- **The hidden trades** are the vocations that the law hangs or that the town despises. The thief and the bandit are hanged (their lore, and Law −15 among their convictions). The courtesan is "tolerated, taxed and despised at once". The beggar is low, but begging is public: a beggar has to be seen to beg. Every other vocation is accepted, among them the labourer, the servant, the seer, the entertainer, the alchemist and the mage.
- **A cover** is the work a person names instead, and one line of what it does. The words are made up, as the goods of `Business` are.
- **The truth is told of the work only.** The introduction is the first thing of every talk, so there the player is always a new acquaintance and hears the cover. The truth is the next thing a person tells of its work once it is candid.
- **The facts decide what is learned.** Neither the cover nor the truth teaches the knowledge anything: the knowledge holds no vocations. Whether a person has told the truth follows from its memory.
- **Years, not a grade.** The grade word "journeyman" is never said. A master names its mastery and an apprentice says it is learning. Everybody names its years in the work.

## The points, and what was built

1. **Which vocations keep a cover.** Built: the thief, the bandit and the courtesan. The beggar keeps none.
2. **The covers.** Built:

   | Vocation | Cover | What it says |
   |---|---|---|
   | Thief | traveller | "I am a traveller." "I have a knack for coming by things that are hard to find." |
   | Bandit | woodsman | "I am a woodsman." "I know the wild country and the trails through it, and who passes along them." |
   | Courtesan | companion | "I am a companion." "I keep good company for those who can afford it: music, wit and conversation." |

   No cover is the name of a vocation, and no line holds a word that `Voice.Terms` reads, so a worded line is not asked to keep a vocation. The bandit says "trails", not "roads": "road" is a word a line may not add (`Voice.Barred`). The text model calls the player "a traveller" too. Another word for the thief would be "a dealer in odds and ends".
3. **When the truth is told.** Recommended: from the regard Friendly (`Rules.CandidFrom`), the level at which a person tells what troubles it. Trusting is reached by next to nobody but kin, so for a thief it would mean never. Built: Friendly, and from a later day than the first meeting (`Rules.CandidFromVisit`, 2). The second part was added after the measurement: see "As built".
4. **Where the truth is told.** Built: only under "What is your work?". The introduction always tells the cover, even to kin.
5. **What the player learns.** Built: nothing in the knowledge. `Covers.Confided` says whether a person has told the truth: it keeps a cover and its memory has told of its work past the cover (`Memory.ToldOf(Vocation) >= 2`). `Covers.Shown` is the work as the player knows it: the cover until then, the vocation after. Nothing new is stored, and a save is unchanged.
6. **What others say.** Built: the households of standing under "This place" name a head of a hidden trade by its cover ("Its head is Mara Stone, a companion."). The true vocation only ever comes from the person itself.
7. **The introduction drops the grade.** Built: "I am a smith." The grade and the years are told under "What is your work?".
8. **The years.** Built:
   - The first line, from plain up: "I am a master smith.", "I am learning to be a smith." or "I am a smith.". Brief says "I am a smith.".
   - A second line from plain up: "I have done this work for 12 years.", "I have done this work for a year." or "I took up this work only this year.". The last is said under `Rules.NewToWorkUnderYears` (1) human year. Brief names no time.
   - The years count from the working age or the first age of the vocation (`Vocation.FromAge`), whichever is later, so a courtesan does not count from 14. They are said in the years of the race: the age less the first age of the race at the human age the work began (`Race.FirstAgeOf`). An elf's years then agree with the age a view shows. `Talks.YearsOfWork` gives both.
   - The detail of the topic still reads the grade (a master tells more of its work), and the regard rules are unchanged.

## The rule

- `Covers.Of(vocation)` is the cover of a vocation, or none. `Covers.Keeps(person)`, `Covers.Confided(person, memory)` and `Covers.Shown(person, memory)` are read from the person and its memory.
- Under "What is your work?" a person of a hidden trade has one thing to tell while it is not candid: its cover, both lines from plain up and the first alone when it is brief. It then has no more to tell. Once candid, its list grows at its end: the cover, then the truth ("I am in truth a master thief.", its years, and in full what the vocation does), then its tools and its land, as for anybody.
- The first thing is the same in both lists, and the list only grows at its end, so the memory stays a place in a fixed list. When the list is shorter again (the person no longer candid), asking finds no more and the memory does not go back (`Talks.Ask` keeps the larger of the two).
- Telling the cover gains the regard of asking of the work (`Rules.VocationGain`), as any answer of the topic does. Where that gain makes the person candid, the answer says that it has more to tell.
- Candid is the regard of `Rules.CandidFrom` or better, on visit `Rules.CandidFromVisit` or later. A visit is a day the player met the person (`Memory.Visits`).
- Nor does a covered person hint at its trade under "How are you faring?". That topic opens at Friendly, on the first day too, and a thief or a bandit has the reason "my trade is looked down on" for its Status (`NeedCause.Calling`). Until the person is candid or has confided, `Troubles.Of` leaves that reason out (`tellsTrade`), and the next reason takes its place. The needs it tells stay the same, so the memory stays a place in the list.

## As built

- Measured with `TALK_MEASURE=1` (`TalkMeasures`), in the kingdoms (0, 0), (1, 0) and (0, 1) of the default seed. 140 of the 5719 who talk keep a cover (2.4 %): 34 thieves, 68 bandits and 38 courtesans.
- By the regard alone, the player of the tests was liked by 74 % of them after the introduction and by 94 % after asking of the work. A common stranger was liked by 27 % and 62 %. So most would have told the truth on the day they met, two questions in. That undoes "a new acquaintance": a covered person now tells the truth only from a later day than the first meeting (`Rules.CandidFromVisit`). With it, nobody is candid on the first day. On the next day 99 % are candid to the player of the tests and 90 % to the common stranger, and after two days more nearly all. This point is not ruled on.
- The work line reads "I am in truth a thief.", not "In truth, I am a thief." `Voice.Keeps` reads a capitalised word of the facts as a name the line must keep, and "In" is no word a fact opens with.
- Not ruled on: a person past the highest age of its vocation holds another (a former courtesan is a servant). Its years count from the first age of the vocation it holds, so it may say it has served for decades.
- An old save in which a covered person told of its work before this change reads by the new rule. Where it told one thing, it heard the old "I am a journeyman thief." and now reads as not confided. Where it told two or more, it reads as confided. The `.talks` beside it keep the old lines.
- The years add a number to the facts. A worded line must keep it in digits (`Voice.Keeps`), so a few more answers may end without a worded line.
- Tests: `TalkTests` checks the introduction without a grade and with the cover. It checks the work with its years, and that nobody says "journeyman". It checks the cover until the person likes the player on a later day, then the truth, the tools, `Confided` and `Shown`, a knowledge that gains nothing, a memory that never goes back, a person friendly on the first day that keeps its cover, and the households of standing. A second test finds a thief or a bandit that likes the player on the day they met and checks that it does not name its trade among what troubles it then, and does on a later day.

## The play demo and the voices

Built on 2026-12-19, after the user said to hide the trades there too:

- **The play demo** reads `PlayHost.WorkOf`: the cover until `Covers.Confided`, else the vocation. The list of the persons of a settlement, the card of a person and the members of a household show it. A cover has the id `cover-<name>`, which is no vocation and has no glyph, so the filter of the list offers it as a work of its own. The card shows no description and no grade of a hidden trade until the person has confided. The order of the list reads the true vocation, but none of the three trades meets the public, so it tells nothing.
- **The voices.** `Speaker.Cover` holds the cover. The host sets it, and clears the vocation and the grade, while the person has not confided, so the system text says "You are a traveller" and the model never knows the trade. `VoiceTests` holds it. `Voice.Keeps` is not changed: a model that does not know the trade cannot name it, though it may still call itself a thief by chance.
- Left: the card could show the years in place of the grade.
- **The docs.** talk-rework.md (the rows Introduction and Vocation, and the table of the detail) and the paragraph on `Talks` in CLAUDE.md should name the cover, the candour and the years.
