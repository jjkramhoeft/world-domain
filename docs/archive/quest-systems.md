# Quest Systems: How Role-Playing Games Model, Structure and Generate Quests

*Research date: 2026-12-06. Scope: how shipped role-playing games and published research model a quest as data, classify quests, generate them, and tie them to factions and reputation, and what each approach needs from the world underneath it. Nothing about quests is decided in this repo; this note is groundwork. §1 gives the findings that matter most. §2 reads the data model of a quest in six engines, from source code and official documentation. §3 reads the taxonomies and the structure theory. §4 reads the generation approaches and what is known about their weaknesses. §5 covers factions, reputation and consequences. §6 is the summary table of what each approach reads from the world. §7 maps the approaches onto what this generator produces; it is my own synthesis. §8 lists what could not be verified or reached. §9 lists the sources.*

**How to read the citations**

- Each claim cites the source that owns it, by key in square brackets. The keys are listed in §9.
- **[partially verified]** means the source exists and is cited, but the claim was confirmed only from a search-index excerpt, an abstract or a secondary account, not from the text itself.
- **[secondary]** means a third party's report of what a developer or author said. It is used only where the primary could not be reached, and never for a number that a rule would rest on.
- **[unverified]** means general knowledge that was not checked against any source in this pass.
- Prose is paraphrased, not quoted. Field names, enum members, grammar rules, numbers and script lines are given as the source has them.
- PDFs and source files were read as text. HTML pages (the AzerothCore, TrinityCore, REDkit, Bannerlord, Wildermyth and Bay 12 pages, the patent, the DHQ article and three OpenMW files) were read through the fetch tool, which returns a model's extraction of the page and not the page itself. Enumerators and field lists from those pages are as the tool returned them.
- All of §7, and every paragraph headed **What it needs from the world**, are my own reading. They are not sourced claims.

**Fetch notes.** The Creation Kit wiki (`ck.uesp.net`, `skyrimck.uesp.net`, `falloutck.uesp.net`) and the UESP file-format pages answered 403 behind a bot check, to the fetch tool and to a browser; the check was not worked around. The Skyrim data model in §2.1 is therefore read from the record definitions of xEdit, the open-source plugin editor, and the wiki appears only through search-index excerpts. `itu.dk/people/tosca/quest.htm` (Tosca's paper) returns 404. Aarseth's chapter is behind the Springer paywall. `gamestudies.org`, `rpgpatterns.soe.ucsc.edu` and `gram.cs.mcgill.ca` refused the connection, `users.soe.ucsc.edu` and `eis.ucsc.edu` failed on their certificates, and McGill's thesis repository redirects every old link to its front page, so Karlsen's article, the pattern library of Smith and others and both ReGEN papers were not read. `taleworlds.com` blog pages, the Aalto file server, `ojs.aaai.org` and Kate Compton's Tumblr answered 403. `wildermyth.com/wiki` timed out on two of four pages. The fetch tool refuses `web.archive.org`. The Game AI Pro chapter by Tarn Adams exists and was read, but it is about world generation and says nothing on quests.

**What the generator already has** (from `readme.md` at commit `88ed7d7`; the generation docs were not read)

| Fact | What it is | Stage |
|---|---|---|
| Region | About 128 km across; name; up to six races with a potential population each | Planned |
| Patch | 8 km; biome; 3 to 6 kinds of flora and of fauna (fauna types Critter, Animal, Beast, Monster); an amount and a variant for each of 27 resources | Detailed, Elevated |
| Fields | Prosperity and Supernatural, sampled anywhere | none |
| Prospect | Site of a city or town; score; Rich, Average or Poor; on show or not; name | Planned |
| Travel network | Roads, river routes and sea lanes between the Prospects on show | Settled |
| Faction | Region and slot; type (Family, Race, Vocation, Belief, Magic, Place); form; role (ruling, opposition, lesser); lead race; seat; grip; two colours; up to two households of leaders. An opposition has a ground | Planned, Housed |
| City and town | On a Prospect on show; name; races; persons per race; the capital is the seat of the ruling faction | Settled |
| Household | Region and slot; race; surname; wealth (Destitute, Poor, Common, Comfortable, Rich); faction or none; family and servants | Housed |
| Person | Household and slot; name; sex; age; race; role (head, spouse, child, parent, sibling, servant); husband or wife, father and mother where they live in the household; vocation; looks | Peopled |
| Race | Appreciated races and hated races; a leaning to each type of faction | Parameter Set |
| Vocation | Sector; lowest tier of place; standing (outcast to ruling); variants; tools | Parameter Set |

Three properties of the generator bear on every finding below. All of this is derived data: a pure function of the foundation, with no shared random stream and no dependence on the order regions are generated in. Nothing is simulated over time: there is no history, no changing state and no player state yet. And text and pictures are authored data, produced once by an LLM or a diffusion model from the Stub of an entity and then stored.

---

## 1. Overview

Ten findings shape a later decision.

1. **In every engine read here a quest is a small state machine plus bindings to world objects, and the two are stored apart.** Skyrim has numbered stages, objectives and aliases [XEDIT-TES5]. Daggerfall Unity has named tasks that are booleans and declared Person, Place, Item, Foe and Clock resources [DFU-TASK] [DFU-Q16]. Morrowind has one integer per quest and nothing else [OMW-QUEST]. The World of Warcraft emulators have one database row with fixed slots for required creatures and items [AC-QT]. The Witcher 3 has a graph that a signal runs through, and a global store of numbered facts [RK-NODES].
2. **The binding of a quest role to a world object at run time is the mechanism that makes a quest reusable, and two shipped engines document it in detail.** Skyrim calls the role an alias and has six ways to fill a reference alias, among them "Find Matching Reference" with conditions and "Create Reference to Object" [XEDIT-TES5]. Daggerfall declares `Person _dummy_ face 9 group Noble remote` and `Place _mondung_ remote dungeon`, and the engine picks a noble and a dungeon of the player's region when the quest starts [DFU-Q16] [DFU-PERSON] [DFU-PLACE]. Daggerfall's case is the closest to this repo: authored templates over a generated land of people and places.
3. **Quest structure is small.** Doran and Parberry analysed 753 quests from four MMORPGs and found nine NPC motivations, 39 strategies of one to six actions each, and 20 atomic actions; 18 grammar rules expand the actions into subquests [DP11]. In one World of Warcraft zone, 55 % of the quest experience came from kill tasks and 22 % from collection [SMW09].
4. **A motivation of the quest giver is what the research uses to make a generated quest look intended.** Doran and Parberry start generation from a motivation [DP11]. CONAN gives each NPC action preferences as costs and lets a planner find the cheapest plan for a goal; the plan is the quest [CONAN].
5. **Generation from the state of the world exists in shipped games in two forms.** Bannerlord attaches "issues" to notables and lords: 36 issue types, each with a frequency, conditions to stay alive, effects on eleven settlement and clan values while unsolved, and up to three ways to resolve it [BL-NS] [BL-ISSUEBASE] [BL-EFFECTS]. Shadow of Mordor runs "missions" between ranked orcs (duel, execution, ambush, feast, recruitment, betrayal) whose outcomes change rank, power and traits, with or without the player [WB-PAT].
6. **A cause can be invented after the event.** Caves of Qud picks a historical event at random and then writes a cause for it from the state of the entities involved, creating that state when it is missing; the authors rely on the player's tendency to see patterns [GB17]. This needs no simulation.
7. **The storylet model states the same idea as a database query.** A storylet is a reorderable unit of content gated by preconditions; a parametrized storylet runs queries over the game state and binds the results to named parameters, and is offered only when every parameter binds [KW18]. That is the alias mechanism of finding 2, described in general terms.
8. **The documented weakness of generated quests is sameness and lack of purpose, and the documented remedies are few.** Bethesda's designer reported that players want only so many generated "job quests", and that the team restricted them to fitting NPCs such as innkeepers, wrote more voice-specific dialogue and widened the conditions so events fire less often [NESMITH] **[secondary]**. Researchers say the same of earlier generators: formulaic and repetitive [VHG24]. Remedies in the sources: a motivation for the giver [DP11], a player choice in how to complete the quest [SMW09], limits on how often a template repeats [XEDIT-TES5] [BL-IM], and an explicit plan to flatten the distribution of quest kinds, not implemented [CONAN].
9. **Language models write the description of a quest from an outline; they do not yet write reliable quests.** A fine-tuned GPT-2 given the giver, the objective, the location, the characters and the reward produced descriptions of which about one in five were acceptable to players (349 participants, 500 descriptions), with a large spread between quests; it dropped ingredients and split one character into several [VHG24].
10. **Reputation is a number per faction that gates the offer and is changed by the outcome.** Daggerfall Unity offers a quest when the player's rank or reputation meets `minReq`, and gives +5 reputation with the giver's faction on success and −2 on failure [DFU-QLM] [DFU-QUEST]. The World of Warcraft schema has a minimum and a maximum reputation to accept a quest and five reward slots of faction and amount [AC-QTA] [AC-QT]. Bannerlord has a relation change with the issue owner and effects on the settlement [BL-ISSUEBASE] [BL-EFFECTS].

---

## 2. The data model of a quest in shipped engines

### 2.1 Skyrim (Creation Engine)

Source: the `QUST`, `SMEN`, `SMBN`, `SMQN` and `FACT` record definitions of xEdit [XEDIT-TES5] [XEDIT-COMMON]. xEdit decodes the plugin file format; its labels follow the Creation Kit's editor. Bethesda's own documentation could not be reached, so what a field does at run time is **[partially verified]** wherever the text below goes beyond the field's name.

**The quest record.** A quest has general data, conditions, stages, objectives and aliases [XEDIT-TES5].

| Part | Fields |
|---|---|
| General (`DNAM`) | `Flags`, `Priority` (one byte), `Type` |
| `Flags` | Start Game Enabled, Completed, Add Idle topic to Hello, Allow repeated stages, Starts Enabled, Displayed In HUD, Failed, Stage Wait, Run Once, Exclude from dialogue export, Warn on alias fill failure, Active, Repeats Conditions, Keep Instance, Want Dormant, Has Dialogue Data |
| `Type` | None, Main Quest, Mages' Guild, Thieves' Guild, Dark Brotherhood, Companion Quests, Miscellaneous, Daedric, Side Quest, Civil War, DLC01 - Vampire, DLC02 - Dragonborn |
| `ENAM` Event | The Story Manager event type the quest is started by |
| Conditions | Two lists: Quest Dialogue Conditions and Story Manager Conditions |
| Stage | `Stage Index` (16 bit), flags Start Up Stage, Shut Down Stage, Keep Instance Data From Here On, and a list of log entries |
| Log entry | Stage flags Complete Quest and Fail Quest, conditions, the log text, `Next Quest` |
| Objective | `Objective Index`, `ORed With Previous`, `Display Text`, and a list of targets |
| Objective target | An alias, `Compass Marker Ignores Locks`, conditions |

So a stage is a number, completion and failure are flags on a log entry of a stage, and an objective points at aliases and not at world objects. A quest can name a next quest on a log entry, which is the record's only chain link [XEDIT-TES5].

**Aliases.** An alias is a named slot of the quest. There are two kinds [XEDIT-TES5].

A *reference alias* is filled with one placed object or actor. Its fill type is one of:

| Fill type | Fields |
|---|---|
| Specific Reference | a reference |
| Unique Actor | an NPC |
| Location Alias Reference | a location alias of the same quest and a `Ref Type` |
| External Alias Reference | another quest and an alias of it |
| Create Reference to Object | an object, an alias to create it `At` or `In`, and a level: Easy, Medium, Hard, Very Hard, None |
| Find Matching Reference | either `Near Alias`, or `From Event` with an event type and an event data member; plus Match Conditions |

Its flags are Reserves Reference, Optional, Quest Object, Allow Reuse in Quest, Allow Dead, Matching Ref - In Loaded Area, Essential, Allow Disabled, Stores Text, Allow Reserved, Protected, Forced By Aliases, Allow Destroyed, Matching Ref - Closest, Uses Stored Text, Initially Disabled, Clear Names When Removed. An alias also carries what the filled object gets while the quest holds it: keywords, items, four override package lists, a display name, spells, factions, packages and voice types [XEDIT-TES5].

A *location alias* is filled with a location. Its fill type is Specific Location, Reference Alias Location (an alias and a keyword), External Alias Location, or Find Matching Location (from an event, with match conditions). Its flags are Reserves Location, Optional, Allow Reuse in Quest, Stores Text, Allow Reserved, Forced by Aliases, Allow Cleared [XEDIT-TES5].

The flags show three design decisions. A filled object can be reserved, so that two quests do not take the same NPC or place. An alias can be optional, so a quest can start with a role empty. And the quest flag "Warn on alias fill failure" shows that a fill can fail [XEDIT-TES5]. The Creation Kit wiki says of a location alias that when the quest starts the Story Manager tries to find a matching reference type in that location to fill it [CK-WIKI] **[partially verified]**.

**The Story Manager.** Quests that are not started by script are started from events. The Story Manager is a tree per event type: an event node (`SMEN`) holds the type, branch nodes (`SMBN`) hold conditions, and quest nodes (`SMQN`) hold a list of quests [XEDIT-TES5]. Every node has conditions, a `Max concurrent quests` number and the flags Random and Warn if no child quest started. A quest node adds the flags Do all before repeating, Shares event and Num quests to run, a `Num quests to run` number, and for each quest an `Hours until reset` value [XEDIT-TES5]. The wiki says that a node whose conditions fail is skipped with its children, and that without Shares event the event is consumed by the first node that takes it [CK-WIKI] **[partially verified]**.

Skyrim's event types in the definition are 31: Crime Gold Event, Actor Dialogue Event, Player Activate Actor, Actor Hello Event, Player Add Item, Arrest Event, Assault Actor Event, Bribe, Cast Magic Event, Change Relationship Rank, Change Location Event, Craft Item, Player Cured, Dead Body, Escape Jail, Flatter, Player Infected, Intimidate, Jail Event, Kill Actor Event, Increase Level, Lock Pick, New Voice Power, Pay Fine Event, Player Recieves Favor, Quest Start, Player Remove Item, Script Event, Skill Increase, Served Time, Trespass Actor Event [XEDIT-COMMON]. An event carries data members that an alias can be filled from: Actor 1, Actor 2, Created Object, Form, Keyword, Location 1, Location 2, Quest, Value 1, Value 2 [XEDIT-TES5].

**Radiant quests.** Kybartas and Bidarra describe a Radiant quest as a plot structure that is authored by hand with roles in place of characters; when the quest is generated the roles are filled with characters and items that exist, or with new ones that are created and placed in the world [KB17]. That matches the alias fill types above. Anti-repetition is in the Story Manager fields: Do all before repeating, Hours until reset, Max concurrent quests [XEDIT-TES5].

**What it needs from the world.** Objects that can be queried by condition (an actor of a faction, a location with a keyword, a reference type inside a location), a store of which objects are reserved, and templates of things to create (a boss at a level).

### 2.2 Daggerfall Unity

Source: the quest classes and data files of Daggerfall Unity at `master`, commit `3d85a28` (2026-11-13) [DFU-Q16] [DFU-PERSON] [DFU-PLACE] [DFU-TASK] [DFU-CLOCK] [DFU-QUEST] [DFU-QLM] [DFU-QLIST] [DFU-PLACES]. Daggerfall Unity re-implements the quest system of Daggerfall (1996) and runs the original quests from text files.

**The file.** A quest is one text file with a header and two sections [DFU-Q16]. `QRC` holds the messages and `QBN` holds the resources and the logic. The example read here is `M0B00Y16`, "Giant Killing", a Fighters Guild quest for members.

Ten message slots have fixed numbers: `QuestorOffer` 1000, `RefuseQuest` 1001, `AcceptQuest` 1002, `QuestFail` 1003, `QuestComplete` 1004, `RumorsDuringQuest` 1005, `RumorsPostfailure` 1006, `RumorsPostsuccess` 1007, `QuestorPostsuccess` 1008, `QuestorPostfailure` 1009 [DFU-Q16]. So a quest brings its own rumours for the townspeople during and after it, and its own greeting from the giver afterwards. The other messages are numbered freely (1020 is a journal entry in the example).

**Resources.** The `QBN` section first declares what the quest uses [DFU-Q16]:

```
Item _gold_ gold
Item _magic_ magic_item
Person _questgiver_ group Questor
Person _dummy_ face 9 group Noble remote
Person _villager_ face 8 group Shopkeeper remote
Place _mondung_ remote dungeon
Place _newdung_ remote dungeon
Place _store_ remote generalstore
Clock _qtime_ 00:00 0 flag 17 range 0 2
Foe _giant_ is Giant
```

Each line is a symbol and a constraint, not a world object. The engine resolves it when the quest starts.

- **Person.** The options are `named`, `face`, `factionType`, `faction`, `group`, `female` or `male`, `local` or `remote`, and `atHome`. The engine tries them in a fixed order: a named individual NPC, then a `group` (such as Noble, Shopkeeper or Questor; the code calls it a career alliance), then a `factionType`, then a `faction`; a line with none of them is an error. It then assigns race, gender, face, display name and home town [DFU-PERSON]. A faction type is resolved against where the player is: Province gives the faction of the current region, Courts gives the court of the current region, a vampire clan is that of the current region, and most other types give a random faction of the type [DFU-PERSON]. A person with no scope gets `local` or `remote` at even chance when the town has buildings, and a house as home unless its faction hints at another building type [DFU-PERSON].
- **Place.** The scope is local, remote or fixed. Local is a building of the given type in the town the player is in; the code comments note that this fails when the town has none, as with a local palace in a town without one, and recommend remote for such types. Remote is a site in the same region as the player. A remote building is found by drawing random towns of the region until one has the building type: the comment says locations are generic enough that a match comes within a few tries, so no index of candidates is built. A remote dungeon is drawn from the dungeons of the region, of one of 17 types or of any type. Fixed places are named rows of a table, such as `DaggerfallCastle` [DFU-PLACE] [DFU-PLACES].
- **Clock.** A clock is an alarm that runs the task of the same name when it ends. It is started and stopped by actions and runs in game time. With bit 16 of its flag set, its length is computed from the travel time to the places of the quest; the comments give factors of 1.5 and 2.5 over the travel time and say the original rule is not fully worked out [DFU-CLOCK]. So the time limit of a quest follows from how far its target lies.
- **Foe and Item.** A foe is a kind of enemy (`is Giant`) and an item a kind of item or an amount of gold [DFU-Q16].

**Text macros.** A message refers to a resource by its symbol. For a person, one to four leading underscores select the display name, the name of the building, the name of the town and the name of the region [DFU-PERSON]. Places use the same forms: the example writes `_store_` for the shop, `__store_` for where it stands and `___mondung_` for the dungeon [DFU-Q16]. `=qtime_` stands where the text gives the number of days of the clock. Macros that begin with `%`, such as `%pcf` and `%god`, are not quest resources [DFU-Q16].

**Tasks.** The logic is a list of tasks. A task is a named block of trigger conditions and actions; its name doubles as a boolean that other tasks test. A task without a name runs at start-up, a `variable` is a task with no body, and a repeating task runs until a target task is set [DFU-TASK]. From the example [DFU-Q16]:

```
--	Quest start-up:
	start timer _qtime_ 
	reveal _mondung_ 
	log 1020 step 0 
	pick one of _victim_ _S.09_ _S.09_ 
	place foe _giant_ at _mondung_ 

_S.03_ task:
	killed 1 _giant_ 
	say 1031

_success_ task:
	when _clickqgiver_ and _S.03_ 
	give pc _gold_ 

_S.18_ task:
	when _qtime_ or _S.15_ or _S.16_ or _S.17_ or _S.19_
	end quest 
```

There are no numbered stages. The state of the quest is the set of tasks that are true. `pick one of` chooses a task at random from a list, and repeating a name weights it: here the side plot of a captive merchant starts one time in three. The engine has 82 source files of conditions and actions, among them `PlaceNpc`, `PlaceFoe`, `PlaceItem`, `CreateFoe`, `KilledFoe`, `ClickedNpc`, `PcAt`, `WhenReputeWith`, `ChangeReputeWith`, `LegalRepute`, `RumorMill`, `RevealLocation`, `StartQuest`, `RunQuest` and `EndQuest` [DFU-ACTIONS].

**Offer and outcome.** A list file names each quest with a group, a membership letter, a minimum requirement and a flag: `M0B00Y16, FightersGuild, M, 0, 0`. A requirement below 10 is a guild rank or a player level, and 10 or more is a reputation; the flag `1` marks a one-time quest [DFU-QLIST]. When the player asks a guild for work, the engine builds the pool of quests whose group, membership and requirement fit, drops one-time quests already taken, and draws one uniformly [DFU-QLM]. The file counts 249 classic quests: 36 main-quest and tutorial quests, 2 cure quests and 211 that are offered this way [DFU-QLIST]. When a quest ends, the giver's faction gets `QuestSuccessRep = 5` or `QuestFailureRep = -2` reputation [DFU-QUEST], and a script can change reputation with any person of the quest (`change repute with _villager_ by +15`) [DFU-Q16].

**What it needs from the world.** People that can be found by social group or faction, in the player's town or anywhere in the region; buildings by type inside a town; dungeons by type inside a region; a travel time between places; a faction for every giver, with a reputation for the player; and a region as the boundary of every search.

### 2.3 Morrowind, as OpenMW implements it

Source: OpenMW's dialogue code [OMW-QUEST] [OMW-INFO] [OMW-COND].

A quest is a journal topic with two values: `mIndex`, an integer, and `mFinished`, a flag [OMW-QUEST]. Each journal line is a record with a journal index and a status: `QS_None = 0`, `QS_Name = 1`, `QS_Finished = 2`, `QS_Restart = 3` [OMW-INFO]. Adding a line whose index is higher than the current one raises the index; a lower one does not move it back. A `QS_Finished` line sets the flag and a `QS_Restart` line clears it [OMW-QUEST].

There are no objectives, targets or roles. The rest of a quest is ordinary dialogue: every line of dialogue is filtered by the speaker (`mActor`, `mRace`, `mClass`, `mFaction`, `mCell`), by the player's faction and rank, by a disposition value, and by a list of conditions [OMW-INFO]. The condition functions include `Function_Journal` (the index of a quest), `Function_Global`, `Function_Local`, `Function_Item`, `Function_Dead`, `Function_Choice`, `Function_FacReactionLowest`, `Function_FacReactionHighest`, `Function_RankRequirement`, `Function_Reputation`, `Function_PcReputation`, `Function_PcCrimeLevel`, `Function_PcExpelled`, `Function_SameSex`, `Function_SameRace`, `Function_SameFaction`, `Function_FactionRankDifference` and `Function_TalkedToPc` [OMW-COND].

So the smallest working model of a quest is one integer, and the cost of it is that every binding to the world is written by hand in the dialogue filters.

### 2.4 World of Warcraft server emulators

Source: the `quest_template` and `quest_template_addon` tables of AzerothCore (the 3.3.5a client) and `quest_template` of TrinityCore `master` [AC-QT] [AC-QTA] [TC-QT]. These are open reimplementations of the server; the tables mirror what the client expects.

A quest is one row. The row has fixed slots and no script [AC-QT]:

| Group | Columns |
|---|---|
| Identity and kind | `ID`, `QuestType` (0 auto-complete, 1 disabled, 2 normal), `QuestLevel`, `MinLevel`, `QuestSortID` (a zone, or a category such as a profession), `QuestInfoID` (group, dungeon, raid, escort), `SuggestedGroupNum` |
| Objectives | `RequiredNpcOrGo1-4` with `RequiredNpcOrGoCount1-4` (a creature to kill or an object to use), `RequiredItemId1-6` with `RequiredItemCount1-6`, `RequiredPlayerKills`, `RequiredFactionId1-2` with `RequiredFactionValue1-2`, `AreaDescription` (an objective completed by an area trigger, a spell or a script) |
| Rewards | `RewardXPDifficulty`, `RewardMoney`, `RewardItem1-4` with amounts (all given), `RewardChoiceItemID1-6` (one chosen), `RewardSpell`, `RewardHonor`, `RewardTitle`, `RewardFactionID1-5` with `RewardFactionValue1-5` or `RewardFactionOverride1-5` |
| Limits | `TimeAllowed` in seconds (the quest fails when it runs out), `AllowableRaces`, the flag `STAY_ALIVE` (the quest fails if the player dies) |
| Chain | `RewardNextQuest` (offered at once on turn-in) |
| Text | `LogTitle`, `LogDescription`, `QuestDescription`, `QuestCompletionLog`, `ObjectiveText1-4`; the description takes the placeholders `$N` (name), `$R` (race), `$C` (class), `$G` (gender variants) |

Repetition is a flag: `DAILY` (4096), `WEEKLY` (32768) on the row, `REPEATABLE` (1) and `MONTHLY` (16) on the add-on row [AC-QT] [AC-QTA].

Prerequisites are on the add-on row [AC-QTA]. `PrevQuestID` above zero means that quest must be completed first; below zero means that quest must be active. `ExclusiveGroup` above zero means only one quest of the group can be taken; below zero means all quests of the group must be rewarded before a quest that depends on one of them opens. `RequiredMinRepFaction` with `RequiredMinRepValue` and `RequiredMaxRepFaction` with `RequiredMaxRepValue` bound the reputation at which the quest can be taken. `RequiredSkillID`, `AllowableClasses` and `MaxLevel` bound the rest.

Targets are bound by type, not by instance: a required creature is an entry of `creature_template`, and any spawned creature of that entry counts [AC-QT]. That is why the model needs no alias: there is no single target to find.

### 2.5 The Witcher 3 (REDkit)

Source: CD Projekt's REDkit documentation [RK-NODES] [RK-COND]; the page was cut off before the scripting and scene nodes.

A quest is a graph. A signal enters at an `In` node and moves along connections; a node holds it or passes it on [RK-NODES]. `Pause` holds the signal until every condition in its list is met; `Condition` tests once and leaves through a True or a False output; `Random` leaves through one of several outputs; `And` waits for all inputs and `Xor` passes the first only; `Cut Control` kills the signal in a connected node. A `Phase` is a subgraph: when the signal leaves it through an `Out` node, every node inside stops, which is how a branch of logic is switched off [RK-NODES].

State that outlives a graph is held as facts. The `FactsDB Change` node has `factID`, `value` and `setExactValue` [RK-NODES]; the older REDkit wiki says the value is added to the current one by default and that facts are tested in Condition and Pause blocks, so a later quest can react to a choice made in an earlier one [RK-WIKI] **[partially verified]**. The journal is driven from the graph: a journal node takes a `questEntry` and can track it, and there are `Objective Counter` and `Map Pin State` nodes [RK-NODES]. Scripted conditions include item quantity, item used, actor health and actor state [RK-COND].

Nothing in the pages read binds a role to a world object at run time; actors are addressed by tag (`actorTags`, `entityTag`) [RK-NODES]. The model fits authored quests, and it is listed here for its two reusable ideas: the fact store as the only memory between quests, and the phase as a scope that switches its content off.

### 2.6 Mount & Blade II: Bannerlord

Source: TaleWorlds' API documentation for version 1.2.9 [BL-NS] [BL-ISSUEBASE] [BL-PID] [BL-IM] [BL-EFFECTS] [BL-HNG] [BL-QUEST]. The documentation gives names and signatures, not method bodies, so the conditions under which each issue arises are not known here.

Bannerlord separates the problem from the quest. An **issue** (`IssueBase`) belongs to a hero, exists whether or not the player knows of it, and has a creation time and a due time (`IssueCreationTime`, `IssueDueTime`) [BL-ISSUEBASE]. The issue manager keeps one issue per hero (`Issues` is a dictionary from hero to issue) [BL-IM]. A **quest** (`QuestBase`) is what an issue generates when the player takes it (`GenerateIssueQuest`) [BL-HNG] [BL-QUEST].

- **Arising.** Each issue type has a behaviour class with `OnCheckForIssue(Hero hero)` [BL-HNG]. A `PotentialIssueData` holds an issue type, a frequency (`VeryCommon`, `Common`, `Rare`), a related object and a delegate that starts the issue for an owner [BL-PID] [BL-ISSUEBASE]. The manager has `AddPotentialIssueData(Hero hero, PotentialIssueData issueData)`, `CheckForIssues(Hero issueOwner)`, which returns a list of them, and `CreateNewIssue(in PotentialIssueData pid, Hero issueOwner)` [BL-IM]. That the behaviours offer candidates for a hero and the manager picks among them by frequency is my reading of these signatures. Cooldowns are per type and hero (`HasIssueCoolDown(Type type, Hero hero)`) [BL-IM].
- **The catalogue.** The namespace holds 36 issue behaviours. Their names say who has the problem and what it is: `HeadmanNeedsGrain`, `HeadmanNeedsToDeliverAHerd`, `HeadmanVillageNeedsDraughtAnimals`, `VillageNeedsTools`, `VillageNeedsCraftingMaterials`, `LandLordNeedsManualLaborers`, `LandlordNeedsAccessToVillageCommons`, `LandlordTrainingForRetainers`, `ArtisanCantSellProductsAtAFairPrice`, `ArtisanOverpricedGoods`, `MerchantNeedsHelpWithOutlaws`, `MerchantArmyOfPoachers`, `EscortMerchantCaravan`, `CaravanAmbush`, `GangLeaderNeedsRecruits`, `GangLeaderNeedsWeapons`, `GangLeaderNeedsToOffloadStolenGoods`, `NearbyBanditBase`, `ExtortionByDeserters`, `LordNeedsGarrisonTroops`, `LordNeedsHorses`, `LordsNeedsTutor`, `LordWantsRivalCaptured`, `ArmyNeedsSupplies`, `RaidAnEnemyTerritory`, `ScoutEnemyGarrisons`, `LesserNobleRevolt`, `RevenueFarming`, `Smugglers`, `BettingFraud` and others [BL-NS]. The giver's kind (headman, landlord, artisan, merchant, gang leader, lord) is part of the type.
- **Staying alive.** An issue has `IssueStayAliveConditions()`, which returns a boolean [BL-HNG]. By its name the issue ends when the conditions no longer hold; the method body was not read.
- **Effects while unsolved.** An issue reports an amount for each of eleven effects: `SettlementLoyalty`, `SettlementSecurity`, `SettlementMilitia`, `SettlementProsperity`, `VillageHearth`, `SettlementFood`, `SettlementTax`, `SettlementGarrison`, `HalfVillageProduction`, `IssueOwnerPower`, `ClanInfluence` [BL-EFFECTS] [BL-HNG]. A TaleWorlds blog of 2019 describes the same thing: an issue lowers values of its settlement until it is resolved [BL-BLOG] **[partially verified]**.
- **Three resolutions.** The quest by the player; an *alternative solution*, in which the player sends a companion with troops for a number of days (`AlternativeSolutionBaseNeededMenCount`, `GetTotalAlternativeSolutionDurationInDays`, a required skill, and scaling flags `Duration`, `RequiredTroops`, `Casualties`, `FailureRisk`); and a *lord solution* that costs influence (`NeededInfluenceForLordSolution`) and can draw a counter-offer from another hero (`CounterOfferHero`) [BL-ISSUEBASE] [BL-HNG].
- **Preconditions on the player.** `CanPlayerTakeQuestConditions` returns flags: `Relation`, `Skill`, `Money`, `Renown`, `Influence`, `Wounded`, `AtWar`, `ClanTier`, `NotEnoughTroops`, `NotInSameFaction`, `PartySizeLimit`, `ClanIsMercenary`, `MainHeroIsKingdomLeader`, `PlayerIsOwnerOfSettlement` [BL-ISSUEBASE] [BL-HNG].
- **Outcomes.** The update details list how an issue ends: `IssueFinishedWithSuccess`, `IssueFinishedWithBetrayal`, `IssueFinishedByAILord`, `IssueFail`, `IssueCancel`, `IssueTimedOut`, and the states of the alternative solution [BL-ISSUEBASE]. A quest ends as `Success`, `Cancel`, `Fail`, `Timeout` or `FailWithBetrayal` [BL-QUEST]. An issue has a `RelationshipChangeWithIssueOwner` and a text `IssueAsRumorInSettlement` [BL-ISSUEBASE].
- **Locks on the world.** The manager and the quest base class implement hooks that answer whether a hero can die, be taken prisoner, marry, lead a party or move to a settlement (`CanHeroDie`, `CanHeroBecomePrisoner`, `CanHeroMarry`, `CanHeroLeadParty`, `CanMoveToSettlement`; on a quest `OnHeroCanDieInfoIsRequested` and its siblings) [BL-IM] [BL-QUEST]. So an issue or a quest can hold its persons in place while it runs. This is the same need as Skyrim's Reserves Reference and Essential flags.

**What it needs from the world.** Named persons with a role in a settlement (headman, landlord, artisan, merchant, gang leader), settlement values that change over time and that an issue can push down, goods and troops as countable things, and a clock.

### 2.7 The data model side by side

| | State | Objectives | Binding of targets | Prerequisites | Failure | Rewards |
|---|---|---|---|---|---|---|
| Skyrim [XEDIT-TES5] | Stage index; flags Completed, Failed | Numbered, with alias targets and conditions | Aliases filled at start: specific, unique actor, from a location alias, from another quest, created, or found by conditions or from the event | Story Manager conditions; `Next Quest` | Fail Quest flag on a log entry | In script; not in the record |
| Daggerfall Unity [DFU-Q16] [DFU-TASK] | Set of true tasks | None as data; journal messages | Person, Place, Item, Foe resources resolved at start by group, faction, type and scope | Group, membership, rank or reputation in the quest list | Clock runs out; a task ends the quest without success | `give pc _gold_`; +5 or −2 reputation |
| Morrowind [OMW-QUEST] | One integer and a finished flag | None | By hand, in dialogue filters | Dialogue conditions | A finished line of a failure branch | In dialogue results |
| WoW emulators [AC-QT] [AC-QTA] | Per-player counters of the fixed slots | 4 creature or object slots, 6 item slots, reputation, player kills, area | By type of creature or item, not by instance | `PrevQuestID`, `ExclusiveGroup`, level, race, class, skill, reputation range | `TimeAllowed`; `STAY_ALIVE` | XP, money, items, choice of item, spell, title, 5 faction slots |
| Witcher 3 [RK-NODES] | Position of the signal; facts | Journal nodes | By tag | Facts tested in Pause and Condition nodes | A branch of the graph | Script functions |
| Bannerlord [BL-ISSUEBASE] [BL-QUEST] | Issue alive or not; quest ongoing or finalised | Journal logs with progress counters (`AddDiscreteLog`) | The issue owner and its settlement; a related object | Precondition flags on the player | Fail, Timeout, FailWithBetrayal; the issue can also be solved by an AI lord | `RewardGold`; relation with the owner; settlement effects end |

---

## 3. Quest taxonomies and structure theory

### 3.1 What a quest is

- **Aarseth.** A player-avatar must move through a landscape to fulfil a goal while mastering a series of challenges; the definition has three elements: the space, the challenges and the goal. Read only as quoted by Ashmore and Nitsche [AN07] and by Howard [HOW07] **[secondary, not verified against the primary]**. CONAN's authors report that Aarseth divides quests into place-oriented, time-oriented and objective-oriented ones, which can be combined, nested and put in series [CONAN] **[secondary]**.
- **Tosca.** The quest or mission format puts the actions of a game into the context of a more or less meaningful story. Read only as Howard quotes her abstract [HOW07] **[secondary]**.
- **Howard.** A quest is a goal-oriented search, and its meaning and its action belong together; he separates the functional meaning of a quest object (what it does) from its thematic meaning (what it stands for) [HOW07]. His book of 2008 was not read.
- **Ashmore and Nitsche** add a fourth element to Aarseth's three, the setting, and require of a generated quest that the player learns the goal, that the space is reachable, that the goal can be attained and that obstacles stand in the way [AN07].
- **Developers do not share a definition.** Yu, Guzdial and Sturtevant interviewed fifteen developers; twelve said the industry has no single definition of a quest. The elements the developers named most gave the working definition "any game object that includes a task and a reward, and is intended for a player". The authors propose reading a quest through three things: its definition (the elements), its context (the game it is in) and its purpose [YGS21].
- **CONAN's working definition.** A set of actions that must be performed to reach a goal, usually for a reward, given by an NPC and embedded in a piece of narrative that makes the actions make sense for that NPC and the state of the world [CONAN].

### 3.2 Doran and Parberry: motivations, strategies, actions

Doran and Parberry read the descriptions of 753 quests (Everquest 266, World of Warcraft 205, Eve Online 145, Vanguard 137) and found that human-written quests share a structure with far less variety than expected [DP11]. The structure has three levels.

**Nine motivations of the giver** [DP11]:

| Motivation | Description | Quests | Share |
|---|---|---|---|
| Knowledge | Information known to a character | 138 | 18.3 % |
| Comfort | Physical comfort | 12 | 1.6 % |
| Reputation | How others perceive a character | 49 | 6.5 % |
| Serenity | Peace of mind | 103 | 13.7 % |
| Protection | Security against threats | 137 | 18.2 % |
| Conquest | Desire to prevail over enemies | 152 | 20.2 % |
| Wealth | Economic power | 15 | 2.0 % |
| Ability | Character skills | 8 | 1.1 % |
| Equipment | Usable assets | 139 | 18.5 % |

The authors hold that the motivation is what makes a quest appear intended and not random, and that an NPC's motivation should change as events unfold [DP11].

**Thirty-nine strategies**, two to seven per motivation, each a verb and a noun with a fixed sequence of actions [DP11]:

| Motivation | Strategy: sequence of actions |
|---|---|
| Knowledge | Deliver item for study: `<get> <goto> give` · Spy: `<spy>` · Interview NPC: `<goto> listen <goto> report` · Use an item in the field: `<get> <goto> use <goto> <give>` |
| Comfort | Obtain luxuries: `<get> <goto> <give>` · Kill pests: `<goto> damage <goto> report` |
| Reputation | Obtain rare items: `<get> <goto> <give>` · Kill enemies: `<goto> <kill> <goto> report` · Visit a dangerous place: `<goto> <goto> report` |
| Serenity | Revenge, Justice: `<goto> damage` · Capture Criminal (1): `<get> <goto> use <goto> <give>` · Capture Criminal (2): `<get> <goto> use capture <goto> <give>` · Check on NPC (1): `<goto> listen <goto> report` · Check on NPC (2): `<goto> take <goto> give` · Recover lost/stolen item: `<get> <goto> <give>` · Rescue captured NPC: `<goto> damage escort <goto> report` |
| Protection | Attack threatening entities: `<goto> damage <goto> report` · Treat or repair (1): `<get> <goto> use` · Treat or repair (2): `<goto> repair` · Create Diversion: `<get> <goto> use` · Create Diversion: `<goto> damage` · Assemble fortification: `<goto> repair` · Guard Entity: `<goto> defend` |
| Conquest | Attack enemy: `<goto> damage` · Steal stuff: `<goto> <steal> <goto> give` |
| Wealth | Gather raw materials: `<goto> <get>` · Steal valuables for resale: `<goto> <steal>` · Make valuables for resale: `repair` |
| Ability | Assemble tool for new skill: `repair use` · Obtain training materials: `<get> use` · Use existing tools: `use` · Practice combat: `damage` · Practice skill: `use` · Research a skill (1): `<get> use` · Research a skill (2): `<get> experiment` |
| Equipment | Assemble: `repair` · Deliver supplies: `<get> <goto> <give>` · Steal supplies: `<steal>` · Trade for supplies: `<goto> exchange` |

The text of the PDF came out with the motivation column shifted against the strategies. The grouping above is rebuilt from the paper's own statements (two to seven strategies per motivation; Spy is line 2 and Treat or repair (1) is line 18 of the table) and from CONAN's quotation of the Knowledge, Serenity, Ability and Equipment rows [CONAN]. The paper itself is not consistent here: its worked example calls a Treat or repair quest motivated by Protection and then writes the rule as `<Serenity> ::= <Treat or Repair (1)>` [DP11].

**Twenty atomic actions with a precondition and a postcondition** [DP11]: an empty action, capture, damage, defend, escort, exchange, experiment, explore, gather, give, goto, kill, listen, read, repair, report, spy, stealth, take, use. For example: *give* needs somebody there and something in hand, and afterwards they have it; *goto* needs the player to know where to go and how to get there; *listen* gives the player some of the other's information; *report* gives the other the information the player has.

**Eighteen rules** turn an action into a subquest [DP11]:

```
 1. <subquest> ::= <goto>
 2. <subquest> ::= <goto> <QUEST> goto
 3. <goto>     ::=                                  (you are already there)
 4. <goto>     ::= explore
 5. <goto>     ::= <learn> goto
 6. <learn>    ::=                                  (you already know it)
 7. <learn>    ::= <goto> <subquest> listen
 8. <learn>    ::= <goto> <get> read
 9. <learn>    ::= <get> <subquest> give listen
10. <get>      ::=                                  (you already have it)
11. <get>      ::= <steal>
12. <get>      ::= <goto> gather
13. <get>      ::= <goto> <get> <goto> <subquest> exchange
14. <steal>    ::= <goto> stealth take
15. <steal>    ::= <goto> <kill> take
16. <spy>      ::= <goto> spy <goto> report
17. <capture>  ::= <get> <goto> capture
18. <kill>     ::= <goto> kill
```

The rules that matter most are 5 to 9 and 13. A quest becomes long because the player does not know where something is and must *learn* it from somebody, who may want something first; or because the thing must be *got* from somebody in exchange for another thing. The authors analyse an Everquest quest of 27 steps this way [DP11].

**What it needs from the world.** For `<learn>`: who knows where a person or a thing is. For `<get>`: who has what, and what each would take in exchange. For `<goto>`: places and whether the player knows them. The paper's generator invents these facts as it expands the tree [DP11]; a world that already has them would constrain the expansion.

### 3.3 Task lists, and tasks against goals

Sullivan, Mateas and Wardrip-Fruin combine earlier taxonomies of World of Warcraft quests into seven tasks: kill X enemies; kill enemies until X of an item drop; collect X items from the environment; deliver an item to an NPC; talk to someone; escort someone; use a special ability [SMW09]. They counted the 133 quests open to an Alliance player in the zone Howling Fjord and weighted them by the experience they give: 55 % comes from kill tasks and 22 % from collection, most of it in places full of enemies [SMW09].

Their argument is about choice. A *task-based* quest gives the player a list of actions that must all be done; the only choice is to take the quest or not. A *goal-based* quest gives an end to reach and lets the player choose the means inside the rules of the world. Their example is a farm troubled by wolves: the task version says kill the wolves; the goal version says wolves are killing the livestock, and killing them, building better fences or restoring the deer are all ways to end it. A quest becomes playable when the choices are interesting and have a visible effect on later rewards, on the world or on later quests [SMW09]. They note the cost: multiple-solution quests are a burden to author and prone to bugs, and give Morrowind's case of a later quest that sends the player to talk to an NPC an earlier quest let them kill [SMW09].

Bannerlord's three resolutions of an issue (§2.6) are a shipped form of the goal-based quest: the issue is the goal, and the quest, the companion and the lord's influence are the means [BL-ISSUEBASE].

### 3.4 Missions and spaces, keys and locks, patterns

- **Dormans** separates the *mission* of a level, a directed graph of the tasks the player must complete and which task opens which, from its *space*, the graph of rooms and connections. The same mission can be mapped onto many spaces and one space can hold many missions. He proposes to generate the mission first with a graph grammar and then a space that accommodates it [DOR10].
- **Ashmore and Nitsche** generate quests in a world that is itself generated tile by tile as the player explores, which is this repo's situation. A quest is a key and a lock: an obstacle in the terrain (a river needs the ability to swim; a crumbling wall needs bombs) and an item elsewhere that passes it. The world is held as a graph of areas whose connections carry locks. Each time a new tile is to be made, every possible configuration is scored by about thirteen rules, called evaluators, and the best is taken. Two of the rules: at least three locks of a type must appear before its key; many types of lock should be visible early [AN07]. Doran and Parberry's criticism is that key-and-lock quests lack the sense of purpose of quests that come from the goals of an NPC [DP11].
- **Smith and others** publish design patterns for quests and for levels in role-playing games and argue that the two shape each other: the quest sets the content of a level, and the structure of a level suggests the quests that fit it [SMITH11]. Only the abstract was read. The counts of 33 quest patterns and 57 level patterns from over 20 games are **[partially verified]**.

---

## 4. Procedural and dynamic quest generation

Kybartas and Bidarra order generators by how much of the plot and how much of the space the computer makes, and note that tighter constraints give a narrower set of stories: grammar-based generators are often limited to one genre [KB17]. The approaches below are ordered from the most authored to the least.

### 4.1 Templates with roles

A person writes the plot; the engine fills the roles. This is Skyrim's Radiant quest [KB17] [XEDIT-TES5] and Daggerfall's whole quest system [DFU-Q16]. The two differ in where the search runs. Skyrim fills an alias by conditions over the loaded world, from the data of the triggering event, or by creating the object [XEDIT-TES5]. Daggerfall searches by scope: the town the player stands in, or the region [DFU-PLACE] [DFU-PERSON].

Both need an answer to a role that cannot be filled. Skyrim has the Optional flag and a warning flag for a failed fill [XEDIT-TES5]. Daggerfall Unity throws an error for a local building type the town lacks, and its comments advise template authors to ask for a remote one [DFU-PLACE].

Variation inside a template comes from random branches. The Daggerfall example draws three times at start-up (`pick one of`), so the same file gives a plain giant hunt, one with a captive to escort, one with a map to another dungeon, or one with a magic item on the giant [DFU-Q16].

### 4.2 Grammars

Doran and Parberry's prototype takes a motivation and a seed, picks one of the motivation's strategies, and expands the actions with the rules of §3.2 into a tree of any depth. Where several rules apply, the choice follows what the player is assumed to know and the state of the game, and is random among what remains; the details (which item, from where, to whom) are assigned at random while the tree grows. It is written in Prolog so that a branch that cannot be expanded is abandoned and another tried [DP11]. Their generated example is a spy quest of 28 steps in which finding the target takes four people who each know where the next one is [DP11]. The authors state that more work is needed before the output can match hand-made quests [DP11].

Two grammar systems over an existing world are described by Kybartas and Bidarra [KB17]. SQUEGE takes an authored space and a grammar of plot structures and fills the roles with arbitrary characters and items of the space. ReGEN rewrites a graph of the world: it accounts for the relationships between characters and for how the events of the plot change them, so that a generated narrative reflects the present state of the world and modifies it. The ReGEN papers themselves were not reached; that its narratives compare well with authored ones on the authors' metrics is from the abstract **[partially verified]**.

### 4.3 Planning

CONAN treats a quest as a plan [CONAN]. The world is a set of facts: `location(Castle)`, who is where, who has what, which places connect. Actions are written in PDDL with preconditions and effects; the action set is Doran and Parberry's twenty. Each NPC has preferences that change the cost of actions: the base cost is 2, a preferred action costs 1 and a disliked one 3, as in the list `["+kill", "-exchange", "-use", "+escort"]` where a minus marks a cheaper action. A goal is a set of statements to make true, built from fifteen predicates such as `(has ?c ?o)`, `(at ?c ?l)`, `(dead ?m)`, `(defended ?c)`, `(explored ?l)`. For each NPC the engine draws four random goals by default, plans each with the Fast Downward planner (A* search), and keeps the goal whose plan has the lowest mean action cost, that is, the one that best fits the character. The plan is handed to the player as the quest. After the player acts, the facts are updated and the NPCs plan again [CONAN].

Results [CONAN]. In a world of seven agents and eight connected locations, about a thousand quests per NPC covered all nine motivations of Doran and Parberry; in a five-agent world they did not. The authors conclude that the variety of the quests follows the richness of the world given as input. Many goals gave no quest: random goals were often already true, contradictory, or not solved within five minutes of search. The classifier that assigned motivations agreed with two human raters at Krippendorff's alpha 0.38 to 0.40, and the two humans agreed with each other at 0.44, so the motivation of a quest cannot be read reliably from its action sequence. The paper does not test the quests on players and does not assess whether the characters are believable. It plans, but does not implement, a filter that compares each new quest with the distribution of those already given so that kinds are not overused.

Doran and Parberry give the reason they avoided general planning: it is intractable in general, and the patterns of human quests let a restricted grammar do the same work [DP11].

**What it needs from the world.** A fact base that is complete enough to plan over (locations and their connections, the place and the possessions of every character, the monsters), a per-character preference list, and a planner at run time.

### 4.4 Generation from the state of the world

- **Bannerlord's issues** (§2.6) are the clearest shipped case: the quest is offered because a named person has a problem that is a fact of the simulation, the problem has a measurable cost while it lasts, and it can end without the player [BL-ISSUEBASE] [BL-EFFECTS].
- **Shadow of Mordor.** The patent describes each orc as a record of parameters that persist apart from the game state: name, title, tribe, appearance, power level, rank, relationships (rival, bodyguard, follower), fighting style, traits (strengths, weaknesses, fears), location, and a score of interactions with the player. The orcs form a hierarchy: overlord, warchiefs, captains, soldiers [WB-PAT]. Missions happen between them whether the player is there or not: duel, execution, ambush, feast, recruitment, betrayal, trial by ordeal, beast hunt. The outcome is drawn with weights for power, mission type and the interaction score, and the winner gains power; a soldier who kills the player can be promoted to captain. Changes are queued and applied at triggers such as the player's death, entering a new zone or time passing. An orc remembers what happened in earlier meetings, and the game picks a spoken line that refers to it [WB-PAT]. The player's "quests" here are the missions on the board: join one, prevent one, or use a dominated orc to start one [WB-PAT]. The claims of the patent were not read.
- **Wildermyth.** Stories are authored events that declare roles. The official wiki says an event can read the state of the company, the heroes present (`party`), any other hero, the map tile and the site, and that a role can filter heroes by personality, relationship, hook, other aspect or stat; roles are bound in the order they are declared, and a mandatory role that cannot be matched keeps the story from running. An event can add a history line, a hook or an aspect to a hero, and hooks are starting points for later stories [WM-IO]. An early design page of the same wiki shows the pattern: slots such as `<coward>` and `<leader>` filled by whichever heroes fit, and choices gated by hooks [WM-PHIL]. Who wrote the pages is not stated on them.
- **Dwarf Fortress.** The game generates a world and then simulates civilisation (settlements, trade routes, wars) up to the point where play starts [DF-ADAMS]. Bay 12's development notes list what quests are meant to draw on: reputation with populations, site governments, families and individuals; rumours and tips; artifacts that somebody wants retrieved or stolen, as quests that the player or another character can take; and villains whose plots are chains built from existing mechanics [DF-DEV]. The notes are plans, not a description of the shipped system, and no rule for generating a quest is given.

### 4.5 Storylets

Kreminski and Wardrip-Fruin define storylets as discrete, self-contained, reorderable units of narrative content gated by preconditions [KW18]. They map the designs along four dimensions.

| Dimension | Options found |
|---|---|
| Precondition type | A check of a quality (a number on the player character); a location; a dynamic query that treats the game state as a database and binds what it finds to named parameters (Starfreighter) |
| Repeatability | Never; usually; chosen by the author per storylet |
| Internal structure | Fixed text; text templates; a replacement grammar; branching |
| Content selection | The player chooses from a list; random; weighted random (Reigns deals a relevant card into the deck several times); salience (the storylet whose ideal state is closest to the current state, with generic ones as fallback); search towards a story goal; a drama manager |

A parametrized storylet is offered only when every parameter binds, can be satisfied by several sets of bindings, and its text and effects depend on the binding chosen [KW18]. A quest template with aliases is a parametrized storylet, and a quest giver's list of offers is a content selection architecture.

### 4.6 Effect before cause

Grinblat and Bucklew generate the lives of five historical rulers in Caves of Qud without simulating history [GB17]. A ruler is a record of a few properties (name, birth region, a domain such as ice or scholarship, allied factions). The system picks a life event at random from a pool, about thirteen per ruler; there is no logic in the choice. The event reads the ruler's state, resolves an outcome, changes the state, and writes one text snippet through a replacement grammar. The cause that the text claims is made up inside the event from the state: `Acting against #injustice#, #sultanName# led an army to the gates of #location#.` fills `#injustice#` with "the persecution of frogs" if the ruler has frogs as allies, and if the state offers nothing the event first adds an allied faction and then uses it. The shared state makes separate events refer to each other, and players read a causal story into them; the authors name apophenia, the tendency to perceive patterns, as what they rely on. They chose this over simulation because the system was secondary to the game and had to fit handwritten lore [GB17]. The snippets are found in any order, from NPCs and on shrines, and collected in a journal; the player trades them with NPCs for reputation with factions [GB17].

### 4.7 Language models

- **Värtinen, Hämäläinen and Guckelsberger** collected 978 quests from six role-playing games and fine-tuned GPT-2 to write the quest description, the short text in which the giver explains the quest, from an outline of the quest's ingredients: the giver, the objective, the location, the characters involved and the reward [VHG24]. They state that this is one block of a pipeline that would also need a generator of the ingredients from the narrative and gameplay context, a dialogue generator and a generator of the game logic. In a study with 349 players rating 500 descriptions of 50 quests, about one in five descriptions was acceptable, and quality varied widely from quest to quest. Faults they report: the description leaves out ingredients of the outline; a character named several times in the outline appears as several people; pronouns flip unless the gender is given. Replacing names and numbers with placeholder tokens before generation and putting them back afterwards gave the lowest loss in every format. Players judged the descriptions on correctness against the outline, internal logic, tone, interest and lack of repetition [VHG24].
- **Ammanabrolu and others** generate quests for text adventures, defined as a series of actions towards a goal, with a Markov model and a neural model trained on recipes, and evaluate perceived creativity and coherence with people. Only the abstract was read; it gives no numbers [AMM20].
- **Ashby and others** match player input to a knowledge graph of the game world, build the quest from paths of the graph and a grammar, and condition a fine-tuned GPT-2 on that quest to write its title and dialogue [ASHBY23] **[partially verified: from a later survey's description; the paper was not reached]**.

The common shape is that the structure of the quest comes from a symbolic source (an outline, a graph, a grammar) and the model writes the words.

### 4.8 Known weaknesses and mitigations

| Weakness | Source | Mitigation in the sources |
|---|---|---|
| Players tire of generated job quests that do not advance a story | [NESMITH] **[secondary]** | Offer them only from NPCs they suit, such as innkeepers; write dialogue per voice type; add hand-made content; do not use the system for the main quest |
| Reactions fire too often (the whole town reacts to a dropped item) | [NESMITH] **[secondary]** | Wider conditions on the events |
| The same template recurs | [XEDIT-TES5] [BL-IM] [DFU-QLM] | `Do all before repeating`, `Hours until reset`, `Max concurrent quests`; a cooldown per issue type and hero; a one-time flag |
| Generated quests are formulaic, and were measured against other quests instead of against players | [VHG24] | Player studies |
| A quest looks random | [DP11] | Start from a motivation of the giver |
| A quest is a checklist with no choice | [SMW09] | State the goal and allow several means; Bannerlord's three resolutions [BL-ISSUEBASE] |
| Kinds of quest are overused | [CONAN] | Compare with the distribution of quests already given (planned, not built) |
| A goal is already true, contradictory or too costly to plan | [CONAN] | Discard it; the paper suggests reading an already-true goal as "keep it so" |
| A role cannot be filled | [XEDIT-TES5] [DFU-PLACE] | Optional roles; search the region instead of the town |
| Multiple solutions contradict later quests | [SMW09] | None given; the authors propose tooling |
| Generated text drops or duplicates the facts it was given | [VHG24] | Placeholders for names and numbers; state the gender |
| A quest's target is killed or moved by something else | [BL-IM] [XEDIT-TES5] | Lock the hero while the issue lasts; Reserves Reference, Essential, Protected |

Nothing read here measures the effect of a mitigation. Nesmith's remarks are the only account of a shipped team changing course, and they reach this note through a journalist.

---

## 5. Factions, reputation and consequences

**Reputation gates the offer.** Daggerfall Unity offers a guild quest when the player's guild rank or reputation meets the quest's `minReq`, and a quest from a social group when the player's level or reputation with it does [DFU-QLM]. The World of Warcraft add-on row has a faction with a minimum reputation and a faction with a maximum, so a quest can be closed to friends of a faction as well as to its enemies; the main row has an "opposing faction" objective that closes the quest above a value [AC-QTA] [AC-QT]. Bannerlord tests relation, renown, clan tier and whether the player is at war or in the same faction [BL-ISSUEBASE]. Morrowind filters every line by the speaker's faction, the player's rank in it, the reaction between factions and whether the player was expelled [OMW-INFO] [OMW-COND].

**The outcome changes reputation.** Daggerfall Unity: +5 on success and −2 on failure with the giver's faction, plus whatever the script changes with single persons and with the law (`LegalRepute`) [DFU-QUEST] [DFU-Q16] [DFU-ACTIONS]. World of Warcraft: up to five factions per quest, each with an amount that can be negative; a special flag stops the spill-over of reputation to allied factions [AC-QT] [AC-QTA]. Bannerlord: `RelationshipChangeWithIssueOwner`, and an outcome `IssueFinishedWithBetrayal` [BL-ISSUEBASE].

**A faction is also a container of quests.** Skyrim's quest type enum is mostly a list of factions (Mages' Guild, Thieves' Guild, Dark Brotherhood, Companion Quests, Civil War) [XEDIT-TES5]. Daggerfall's quest list is grouped by guild and by social group [DFU-QLIST].

**A faction record holds relations and ranks.** Skyrim's faction has a list of relations, each to another faction or a race with a modifier and a group combat reaction (Neutral, Enemy, Ally, Friend); a list of ranks with a male and a female title; crime values (gold for murder, assault, trespass, pickpocketing); and flags for which crimes it ignores [XEDIT-TES5] [XEDIT-COMMON]. An alias can put the object that fills it into factions for as long as the quest holds it [XEDIT-TES5].

**Consequences beyond reputation.**

- On a place: an unsolved Bannerlord issue pushes down loyalty, security, prosperity, food, tax and village production [BL-EFFECTS].
- On persons: in Shadow of Mordor the result of a mission changes rank, power, traits and appearance of the orcs involved and of related ones [WB-PAT].
- On what people say: Daggerfall quests carry rumours for during, after success and after failure, and lines for the giver after each outcome [DFU-Q16]; Bannerlord issues carry a rumour text [BL-ISSUEBASE].
- On later quests: The Witcher 3 stores choices as facts that later quests test [RK-NODES] [RK-WIKI]; World of Warcraft chains by `PrevQuestID` and closes alternatives with `ExclusiveGroup` [AC-QTA].
- On the giver: Doran and Parberry assume the motivation of an NPC changes once its quest is done [DP11]; CONAN replans every NPC after each player action [CONAN].

---

## 6. What each approach reads from the world

| Approach | Persons | Relations between persons | Factions | Places | Things | Distance and time | State that changes |
|---|---|---|---|---|---|---|---|
| Fixed row (WoW) [AC-QT] [AC-QTA] | A giver and an ender by type | None | Reputation per faction | A zone for sorting; an area trigger | Types of creature and item | A time limit in seconds | Per-player counters only |
| Journal integer (Morrowind) [OMW-INFO] [OMW-COND] | Speaker by id, race, class, cell | Disposition to the player | Faction, rank, reaction between factions | Cell | Items held; who is dead | None | Global and local variables |
| Template with roles (Daggerfall) [DFU-PERSON] [DFU-PLACE] [DFU-CLOCK] | By social group, faction type or faction; local or remote; a home | Reputation of the player with each person | Faction of the giver; faction of the region; court of the region | Buildings by type in a town; dungeons by type in a region | Kinds of foe and item | Travel time sets the time limit | None beyond the quest |
| Template with aliases (Skyrim) [XEDIT-TES5] | By conditions; unique actors; actors of an event | Relationship rank (an event type) | Factions on aliases; faction relations | Locations by keyword; reference types inside a location | Created objects; items in aliases | Closest match; loaded area | Events of the game; reserved objects |
| Grammar from a motivation [DP11] | A giver with a motivation; people who know things | Who knows where whom is | None | Places the player knows or not | Who has what; what can be exchanged | None | The motivation of the giver |
| Planning (CONAN) [CONAN] | Every agent with a place and preferences | Cooperative or hostile | None | Locations and their connections | Items and monsters with a place and an owner | Path length as cost | The whole fact base after each action |
| Issues (Bannerlord) [BL-ISSUEBASE] [BL-EFFECTS] | Notables and lords by role | Relation of the player with the owner | Clan, kingdom, war | The owner's settlement | Goods, animals, troops | Due time; days for the companion | Loyalty, security, prosperity, food, tax, hearth, militia |
| Hierarchy missions (Mordor) [WB-PAT] | Ranked characters with traits | Rival, bodyguard, follower | One hierarchy | A location per character; forts | None | Triggers: death, zone change, time | Rank, power, traits, memory of meetings |
| Roles over heroes (Wildermyth) [WM-IO] | Heroes by personality, hook, aspect, stat | Relationship aspects | Enemy factions | Map tile and site kind | Gear as outcome | Chapter | Hooks, aspects and history lines |
| Effect before cause (Qud) [GB17] | One subject with a few properties | Allied factions | Factions as allies | A birth region; named locations | Named items | A year counter | The subject's properties |
| Language model [VHG24] | Giver and characters, named in the outline | None | None | A location, named | A reward | None | None |

---

## 7. Mapping onto this generator (own synthesis)

**Everything in this section is my own reading of the findings against `readme.md`. None of it is a sourced claim, and none of it is a decision.**

### 7.1 What is already there

| Need of a quest system | What the generator produces |
|---|---|
| A giver who is a named person with a place in society | Every person of a city or town: name, age, vocation with a standing, household wealth, faction or none |
| Roles filled by query (Daggerfall's `group Noble remote`, Skyrim's match conditions) | Persons can be selected by vocation, sector, standing, wealth, race, faction, role in the household, city or town, and region. This is a richer filter than Daggerfall's social groups |
| A boundary for the search | The region. Daggerfall uses the same unit |
| Places with a kind | Cities, towns, the capital and the seats of the factions, each with a name and a Prospect class (Rich, Average, Poor) |
| Travel time for a time limit | The travel network between the Prospects on show |
| A faction for the giver, with a rival | Ruling faction, opposition with its ground, up to four lesser factions; grip; lead race |
| A starting attitude between groups | The appreciated and hated races of each race |
| A motive | Household wealth, the standing of the vocation, the role of the faction, the ground of the opposition, the Prospect class and the resource amounts are all static facts a motive can be read from (see 7.3) |
| Threats in the land | Fauna of the types Beast and Monster per patch, and the Supernatural Field |
| Things worth fetching | 27 resources with variants and amounts per patch; arcane materials where the Supernatural is high |
| Family for personal quests | Spouse, father, mother, children and siblings inside a household; the households of one house share a surname |
| Text written from an outline | The Stub of an entity becomes authored text once. A quest outline (giver, objective, place, persons, reward) is the same kind of input as the "quest ingredients" of [VHG24] |

### 7.2 What is missing

| Need | Why the approaches want it | Status here |
|---|---|---|
| Sites below the level of a town | Daggerfall binds to buildings and dungeons; Skyrim to reference types inside a location; most kill and fetch quests end at a site | No buildings, no dungeons, lairs, ruins or camps. A Prospect not on show is the only unused site |
| Things | `<get>`, `give`, `exchange`, rewards, quest objects | No items, no inventory, no produced goods. Tools exist as a list but are not drawn |
| Who knows what | The `<learn>` rules make quests long and connect persons | No knowledge model |
| Links between persons outside the household | Rival, friend, debtor, patron; ReGEN and the Nemesis system run on them | Only kin inside one household. No links between households except the shared surname of a house |
| Rank inside a faction | Promotion, betrayal, a hierarchy to climb or to break | A faction has at most two households of leaders and no ranks |
| State that changes | Issues with effects, motivations that change, memory of meetings | Nothing changes: the world is a pure function of the foundation |
| Player state | Reputation, accepted and finished quests, reserved persons | Phase 2; the readme's identities (parent and slot) are built so that player state can point at derived data |
| Persons on the land | Herders, farmers, hermits as givers and targets | A count per race only |
| Relations between regions | Quests that cross a border; war | A faction belongs to one region |
| A catalogue of templates | Every shipped system has one: 211 offered quests in Daggerfall, 36 issue types in Bannerlord | Nothing authored |

### 7.3 How each approach would sit on this world

1. **Templates with roles are the nearest fit.** The Daggerfall model needs what the generator has (persons by group, places by kind, a region as boundary, travel time) plus sites and things. The declared-resource form (`Person _x_ group Noble remote`) translates directly into a query over Stubs. The binding should not be random at run time as in Daggerfall Unity (`UnityEngine.Random`) but hashed from the foundation, the giver's identity and a purpose number, like every other draw in this repo. Then the offer of a quest is derived data: the same giver offers the same quest with the same target in every playthrough of a foundation, and it can be evicted and recomputed. Only acceptance and progress are player state. Whether that sameness is wanted is a design question; it is what the readme's rule on randomness implies.
2. **Motives can be derived instead of simulated.** Doran and Parberry's nine motivations map onto static facts: a Destitute or Poor household to Wealth or Comfort; a vocation with tools to Equipment; a scholar's or priest's vocation to Knowledge; a household of the opposition to Conquest; a household of the ruling faction with a weak grip to Protection or Reputation; a patch with a Monster nearby to Protection or Serenity. This gives the "intended" look that [DP11] asks for without any state. It is a table to design, not a finding.
3. **Issues without a simulation.** Bannerlord's issues read values that move. Here the values stand still, but many are of the same kind: a town on a Poor Prospect, a region whose grain amount is low for its persons, a seat of an opposition, a road link that passes a patch with Beasts. A "standing issue" computed from such facts would be a pure function, and it could be marked solved only in player state. What is lost against Bannerlord is that an issue never arises or ends by itself, and that it has no cost while it lasts.
4. **Effect before cause fits the Stub and authoring split.** The Qud method decides the event first and then writes a cause from the state at hand. Here that would be: draw the quest shape by hash, bind the roles, and let the authoring step write why this smith wants that thing, from the Stubs of the giver, the target and the place. No history has to exist. The risk is the one [VHG24] measured: the text drops or doubles the facts it was given, so the outline must stay the source of truth and the text must not add facts. The readme already requires that the Realised presentation does not contradict the Stub.
5. **The grammar needs a knowledge model, or a stand-in.** Rules 5 to 9 of [DP11] are what turn a fetch into a chain of people. Without stored knowledge, "who knows where X is" could be derived: kin of X, members of X's faction, people of X's vocation in the same town. That is an invention of this note.
6. **Planning is the worst fit today.** CONAN needs a complete fact base with places and possessions for every agent and a planner at run time, and its own results show unsolvable and trivial goals in a small world. The generator has many persons but few facts per person.
7. **Hierarchy missions need ranks and memory.** The Nemesis system rests on a ranked hierarchy and a per-character memory of meetings with the player. Factions here have leaders' households but no ranks, and memory is player state.
8. **Lazy regions limit the search.** A person is known only when the region is Peopled; a Prospect's name, races and faction seats are known when it is Planned. A template that asks for a remote person in a neighbouring region would force that region through four more stages. Daggerfall's rule, search the player's region only, avoids this. A quest could still name a place in a neighbouring region from its Planned data, and bind the person there later.
9. **Quest offers need a limit that does not depend on order.** Skyrim's and Bannerlord's limits (max concurrent, hours until reset, cooldown per hero) are counters over play. A derived offer cannot use a counter. A share of persons who have an offer at all, drawn by hash per person, would be the order-independent form.

### 7.4 Questions the findings leave open

- Is an offer derived data (same in every playthrough of a foundation) or player state (drawn when asked)?
- What is the smallest set of sites and things that makes kill, fetch and deliver quests possible: a lair per Monster patch, a single trade good per town?
- Do factions get ranks, and do persons get links outside the household, before quests or because of them?
- Is the quest text authored per offer (cost per quest) or assembled from templates with the names filled in, as Daggerfall does?
- Which resolutions beside the task list does a quest allow, given that [SMW09] and Bannerlord both point at more than one?

---

## 8. Gaps

- **Creation Kit documentation.** Not reached. Everything about Skyrim beyond field names is from xEdit's labels, from one paragraph of [KB17] and from search-index excerpts. What "Stores Text", "Keep Instance" and "Stage Wait" do, the order in which aliases are filled, and what happens exactly when a required alias cannot be filled are **[unverified]**. No talk by Bethesda on Radiant Story was found; Nesmith's lecture is known only through GamesBeat.
- **Tosca, Aarseth, Howard's book.** Not read. Tosca's distinction between hard and soft rules and her player and designer levels are reported by other authors only and are left out of §3. Howard's book *Quests: Design, Theory, and History in Games and Narratives* is represented by his 2007 article.
- **Smith and others.** Abstract only. The pattern library site refused the connection, so no pattern is named here.
- **ReGEN.** Neither the 2014 journal paper nor the 2013 conference paper nor the thesis was reached. Its world graph, its rewrite rules and its metrics are not described here.
- **Karlsen's comparison of Discworld and World of Warcraft quests** (Game Studies 8:1) was not reached. It may hold counts of quest types.
- **Bannerlord.** The conditions under which each issue type arises, the number of issues a settlement can hold, the cooldown lengths and the size of the effects are in method bodies that the API documentation does not show. The 2019 developer blog on issues answered 403. `IssueStayAliveConditions`, `GetFrequency`, `GenerateIssueQuest` and `CanPlayerTakeQuestConditions` were read on a concrete issue class, not on `IssueBase`, whose page does not list them.
- **Doran and Parberry.** CONAN speaks of an analysis of more than 3000 quests and cites the authors' technical report of 2010 (LARC-2010-02) for it; the 2011 paper says over 750 and its tables sum to 753. The technical report was not read, so the larger figure is not used here. The grouping of strategies under motivations is rebuilt as described in §3.2.
- **Daggerfall Unity.** The meaning of the `%` macros was not looked up. The clock's `flag` and `range` are marked as not fully understood in the code itself. Only one quest file was read in full. This is the reimplementation; the original game's behaviour is as its authors reconstructed it.
- **The Nemesis patent.** The claims section was not read, and the last quarter of the description was not read. No talk by Monolith was read.
- **Wildermyth.** The targets and scoring guide and the quest chain page timed out. How candidate heroes are scored against a role, and how an event is chosen among those that can run, are known only from a search excerpt and are left out. Authorship of the wiki pages is not confirmed as the developers'.
- **Dwarf Fortress.** Only the development notes, which are plans. How adventure mode offers work today was not found in a primary source.
- **Kenshi, Caves of Qud's village quests, Watch Dogs: Legion, Fallout: New Vegas reputation.** Not researched.
- **Language models.** Only one paper was read in full, and its model is GPT-2. Ashby and others (CHI 2023) was not reached. No paper with results for current models on quest logic, as opposed to quest text, was found in this pass.
- **Kate Compton's "10,000 bowls of oatmeal".** The post answered 403. The term is left out of the text.
- **The fetch tool.** HTML pages were read through a model's extraction. A field the tool did not list may still be on the page.

---

## 9. Sources

### 9.1 Engines: source code and official documentation

- **XEDIT-TES5** — xEdit (TES5Edit), `Core/wbDefinitionsTES5.pas`, branch `dev-4.1.6`, commit `610b60c`: record definitions `QUST`, `SMBN`, `SMQN`, `SMEN`, `FACT`, the quest type enum and the event data members. Community-written decoder of Bethesda's plugin format, MPL 2.0. https://github.com/TES5Edit/TES5Edit/blob/dev-4.1.6/Core/wbDefinitionsTES5.pas
- **XEDIT-COMMON** — same repository, `Core/wbDefinitionsCommon.pas`: `wbQuestEventEnum` (the Story Manager event types per game), `wbFactionRelations`. https://github.com/TES5Edit/TES5Edit/blob/dev-4.1.6/Core/wbDefinitionsCommon.pas
- **CK-WIKI** — Creation Kit wiki (Bethesda's documentation, hosted by UESP), pages "Story Manager", "SM Event Node", "Quest Alias Tab", "Radiant Story". https://ck.uesp.net/wiki/Story_Manager, https://ck.uesp.net/wiki/Quest_Alias_Tab, https://ck.uesp.net/wiki/Radiant_Story **[partially verified: 403; search-index excerpts only]**
- **DFU-Q16** — Daggerfall Unity, `Assets/StreamingAssets/Quests/M0B00Y16.txt` ("Giant Killing"), at `master`, commit `3d85a28` (2026-11-13). https://github.com/Interkarma/daggerfall-unity/blob/master/Assets/StreamingAssets/Quests/M0B00Y16.txt
- **DFU-PERSON** — same repository, `Assets/Scripts/Game/Questing/Person.cs`: `SetResource`, `ExpandMacro`, `GetFactionTypeFactionID`, home assignment. https://github.com/Interkarma/daggerfall-unity/blob/master/Assets/Scripts/Game/Questing/Person.cs
- **DFU-PLACE** — same repository, `Assets/Scripts/Game/Questing/Place.cs`: scopes, local and remote site selection, dungeon types. https://github.com/Interkarma/daggerfall-unity/blob/master/Assets/Scripts/Game/Questing/Place.cs
- **DFU-TASK** — same repository, `Assets/Scripts/Game/Questing/Task.cs`. https://github.com/Interkarma/daggerfall-unity/blob/master/Assets/Scripts/Game/Questing/Task.cs
- **DFU-CLOCK** — same repository, `Assets/Scripts/Game/Questing/Clock.cs`. https://github.com/Interkarma/daggerfall-unity/blob/master/Assets/Scripts/Game/Questing/Clock.cs
- **DFU-QUEST** — same repository, `Assets/Scripts/Game/Questing/Quest.cs`: `QuestSuccessRep`, `QuestFailureRep`. https://github.com/Interkarma/daggerfall-unity/blob/master/Assets/Scripts/Game/Questing/Quest.cs
- **DFU-QLM** — same repository, `Assets/Scripts/Game/Questing/QuestListsManager.cs`: `GetGuildQuestPool`, `GetSocialQuest`. https://github.com/Interkarma/daggerfall-unity/blob/master/Assets/Scripts/Game/Questing/QuestListsManager.cs
- **DFU-ACTIONS** — same repository, folder `Assets/Scripts/Game/Questing/Actions` (82 source files, the demo folder not counted; file names read, and `EndQuest.cs`). https://github.com/Interkarma/daggerfall-unity/tree/master/Assets/Scripts/Game/Questing/Actions
- **DFU-QLIST** — same repository, `Assets/StreamingAssets/Tables/QuestList-Classic.txt`. https://github.com/Interkarma/daggerfall-unity/blob/master/Assets/StreamingAssets/Tables/QuestList-Classic.txt
- **DFU-PLACES** — same repository, `Assets/StreamingAssets/Tables/Quests-Places.txt` (adapted from Template 1.11 by Donald Tipton). https://github.com/Interkarma/daggerfall-unity/blob/master/Assets/StreamingAssets/Tables/Quests-Places.txt
- **OMW-QUEST** — OpenMW, `apps/openmw/mwdialogue/quest.cpp` at `master`. https://github.com/OpenMW/openmw/blob/master/apps/openmw/mwdialogue/quest.cpp
- **OMW-INFO** — OpenMW, `components/esm3/loadinfo.hpp`: `QuestStatus`, the `DATA` struct, the speaker filters. https://github.com/OpenMW/openmw/blob/master/components/esm3/loadinfo.hpp
- **OMW-COND** — OpenMW, `components/esm3/dialoguecondition.hpp`: the `Function` enum. https://github.com/OpenMW/openmw/blob/master/components/esm3/dialoguecondition.hpp
- **AC-QT** — AzerothCore wiki, "quest_template". https://www.azerothcore.org/wiki/quest_template
- **AC-QTA** — AzerothCore wiki, "quest_template_addon". https://www.azerothcore.org/wiki/quest_template_addon
- **TC-QT** — TrinityCore documentation, "quest_template" (`master`). Read for comparison; most columns have no description there. https://trinitycore.info/database/master/world/quest_template
- **RK-NODES** — CD Projekt RED, The Witcher 3 REDkit documentation, "HOW-TO: Use quest nodes" (the page was cut off before its last sections). https://cdprojektred.atlassian.net/wiki/spaces/W3REDkit/pages/6327742/HOW-TO+Use+quest+nodes
- **RK-COND** — same, "HOW-TO: Use quest conditions and functions". https://cdprojektred.atlassian.net/wiki/spaces/W3REDkit/pages/135987240/HOW-TO+Use+quest+conditions+and+functions
- **RK-WIKI** — CD Projekt RED, REDkit wiki for The Witcher 2, "Facts" and "Phases". https://redkitwiki.cdprojektred.com/facts.htm, https://redkitwiki.cdprojektred.com/phases.htm **[partially verified: search-index excerpts only]**
- **BL-NS** — TaleWorlds, Bannerlord API documentation v1.2.9, namespace `TaleWorlds.CampaignSystem.Issues`. https://apidoc.bannerlord.com/v/1.2.9/namespace_tale_worlds_1_1_campaign_system_1_1_issues.html
- **BL-ISSUEBASE** — same, class `IssueBase`. https://apidoc.bannerlord.com/v/1.2.9/class_tale_worlds_1_1_campaign_system_1_1_issues_1_1_issue_base.html
- **BL-PID** — same, struct `PotentialIssueData`. https://apidoc.bannerlord.com/v/1.2.9/struct_tale_worlds_1_1_campaign_system_1_1_issues_1_1_potential_issue_data.html
- **BL-IM** — same, class `IssueManager`. https://apidoc.bannerlord.com/v/1.2.9/class_tale_worlds_1_1_campaign_system_1_1_issues_1_1_issue_manager.html
- **BL-EFFECTS** — same, class `DefaultIssueEffects`. https://apidoc.bannerlord.com/v/1.2.9/class_tale_worlds_1_1_campaign_system_1_1_issues_1_1_default_issue_effects.html
- **BL-HNG** — same, classes `HeadmanNeedsGrainIssueBehavior` and its nested `HeadmanNeedsGrainIssue`. https://apidoc.bannerlord.com/v/1.2.9/class_tale_worlds_1_1_campaign_system_1_1_issues_1_1_headman_needs_grain_issue_behavior.html, https://apidoc.bannerlord.com/v/1.2.9/class_tale_worlds_1_1_campaign_system_1_1_issues_1_1_headman_needs_grain_issue_behavior_1_1_headman_needs_grain_issue.html
- **BL-QUEST** — same, class `QuestBase`. https://apidoc.bannerlord.com/v/1.2.9/class_tale_worlds_1_1_campaign_system_1_1_quest_base.html
- **BL-BLOG** — TaleWorlds, "Dev Blog 18/04/19". https://www.taleworlds.com/en/Games/Bannerlord/Blog/106 **[partially verified: 403; search-index excerpt only]**
- **WB-PAT** — Michael de Plater, Christopher Herman Hoge, Robert Kenyon Hull Roberts, Daniel Paul Valerius, Rocky Albert Newton and Kevin Leslie Stephens, "Nemesis characters, nemesis forts, social vendettas and followers in computer games", US 2016/0279522 A1, Warner Bros. Entertainment Inc., filed 2016-03-25, published 2016-09-29 (granted as US 10,926,179 B2). Description read to about three quarters; claims not read. https://patents.google.com/patent/US20160279522A1/en
- **WM-IO** — Wildermyth wiki (on the developer's domain), "Story Inputs and Outputs". https://wildermyth.com/wiki/Story_Inputs_and_Outputs
- **WM-PHIL** — Wildermyth wiki, "Event design philosophy" (last edited 2019-12-04; marks itself as an early format). https://wildermyth.com/wiki/Event_design_philosophy
- **DF-DEV** — Bay 12 Games, Dwarf Fortress development notes. https://bay12games.com/dwarves/dev.html
- **DF-ADAMS** — Tarn Adams, "Simulation Principles from Dwarf Fortress", in *Game AI Pro 2* (CRC Press, 2015), chapter 41. http://www.gameaipro.com/GameAIPro2/GameAIPro2_Chapter41_Simulation_Principles_from_Dwarf_Fortress.pdf
- **NESMITH** — GamesBeat, "Bethesda's Nesmith reflects on the difficult birth of Skyrim's 'Radiant Story' system", 2012-01-27, a report of Bruce Nesmith's lecture at the Game Design Expo, Vancouver, 2012-01-21. https://gamesbeat.com/bethesdas-nesmith-reflects-on-the-difficult-birth-of-skyrims-radiant-story-system/ **[secondary]**

### 9.2 Research

- **DP11** — Jonathon Doran and Ian Parberry, "A Prototype Quest Generator Based on a Structural Analysis of Quests from Four MMORPGs", *Proceedings of the Second International Workshop on Procedural Content Generation in Games* (PCGames '11), Bordeaux, 2011, pp. 1–8. https://ianparberry.com/pubs/pcg2011.pdf
- **CONAN** — Vincent Breault, Sébastien Ouellet and Jim Davies, "Let CONAN tell you a story: Procedural quest generation", arXiv:1808.06217, 2018 (preprint; no journal reference on the arXiv record). https://arxiv.org/abs/1808.06217
- **AN07** — Calvin Ashmore and Michael Nitsche, "The Quest in a Generated World", *Situated Play, Proceedings of DiGRA 2007*, pp. 503–509. https://dl.digra.org/index.php/dl/article/view/312
- **DOR10** — Joris Dormans, "Adventures in Level Design: Generating Missions and Spaces for Action Adventure Games", PCGames 2010, Monterey. Read to the end of section 2. https://www.pcgworkshop.com/archive/dormans2010adventures.pdf
- **KB17** — Ben Kybartas and Rafael Bidarra, "A Survey on Story Generation Techniques for Authoring Computational Narratives", *IEEE Transactions on Computational Intelligence and AI in Games* 9 (3), 2017, 239–253. Read for its passages on quests, SQUEGE, ReGEN and Radiant. https://doi.org/10.1109/TCIAIG.2016.2546063, https://www.cs.uky.edu/~sgware/reading/papers/kybartas2016survey.pdf
- **GB17** — Jason Grinblat and C. Brian Bucklew, "Subverting Historical Cause & Effect: Generation of Mythic Biographies in Caves of Qud", *Proceedings of FDG '17*, 2017. Read through section 4.5. https://doi.org/10.1145/3102071.3110574, https://pcgworkshop.com/archive/grinblat2017subverting.pdf
- **KW18** — Max Kreminski and Noah Wardrip-Fruin, "Sketching a Map of the Storylets Design Space", *ICIDS 2018*, LNCS 11318, pp. 160–164. https://doi.org/10.1007/978-3-030-04028-4_14, https://mkremins.github.io/publications/Storylets_SketchingAMap.pdf
- **SMW09** — Anne Sullivan, Michael Mateas and Noah Wardrip-Fruin, "QuestBrowser: Making Quests Playable with Computer-Assisted Design", 2009. Read through section 5. https://escholarship.org/uc/item/2tk0h882
- **YGS21** — Kristen K. Yu, Matthew Guzdial and Nathan R. Sturtevant, "The Definition-Context-Purpose Paradigm and Other Insights from Industry Professionals About the Definition of a Quest", arXiv:2110.04148, 2021. Read in part. https://arxiv.org/abs/2110.04148
- **HOW07** — Jeff Howard, "Interpretative Quests in Theory and Pedagogy", *Digital Humanities Quarterly* 1 (1), 2007. https://dhq.digitalhumanities.org/vol/1/1/000002/000002.html
- **SMITH11** — Gillian Smith, Ryan Anderson, Brian Kopleck, Zach Lindblad, Lauren Scott, Adam Wardell, Jim Whitehead and Michael Mateas, "Situating Quests: Design Patterns for Quest and Level Design in Role-Playing Games", *ICIDS 2011*, LNCS 7069, pp. 326–329. https://doi.org/10.1007/978-3-642-25289-1_40 **[partially verified: abstract only]**
- **VHG24** — Susanna Värtinen, Perttu Hämäläinen and Christian Guckelsberger, "Generating Role-Playing Game Quests With GPT Language Models", *IEEE Transactions on Games* 16 (1), 2024, 127–139 (CC BY). Record and abstract at Aalto; the text was read from a mirror of the published PDF, its tables are images and were not read. https://doi.org/10.1109/TG.2022.3228480, https://research.aalto.fi/en/publications/generating-role-playing-game-quests-with-gpt-language-models/, https://akillness.github.io/assets/pdf/Generating_Role-Playing_Game_Quests_With_GPT_Language_Models.pdf
- **AMM20** — Prithviraj Ammanabrolu, William Broniec, Alex Mueller, Jeremy Paul and Mark O. Riedl, "Toward Automated Quest Generation in Text-Adventure Games", ICCC 2020, arXiv:1909.06283. https://arxiv.org/abs/1909.06283 **[partially verified: abstract only]**
- **ASHBY23** — Trevor Ashby and others, "Personalized Quest and Dialogue Generation in Role-Playing Games: A Knowledge Graph- and Language Model-based Approach", CHI 2023. https://doi.org/10.1145/3544548.3581441 **[partially verified: not reached; described from a search excerpt of a later survey]**

### 9.3 Named in the brief and not read

- Espen Aarseth, "From Hunt the Wumpus to EverQuest: Introduction to Quest Theory", *ICEC 2005*, LNCS 3711, pp. 496–506. https://doi.org/10.1007/11558651_48 (paywall)
- Susana Tosca, "The Quest Problem in Computer Games", TIDSE 2003. http://www.itu.dk/people/tosca/quest.htm (404)
- Jeff Howard, *Quests: Design, Theory, and History in Games and Narratives* (A K Peters, 2008).
- Ben Kybartas and Clark Verbrugge, "Analysis of ReGEN as a Graph-Rewriting System for Quest Generation", *IEEE Transactions on Computational Intelligence and AI in Games* 6 (2), 2014, 228–242.
- Faltin Karlsen, "Quests in Context: A Comparative Analysis of Discworld and World of Warcraft", *Game Studies* 8 (1), 2008. https://gamestudies.org/0801/articles/karlsen (connection refused)
