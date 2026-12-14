# Plan: skills

Status: implemented 2026-12-14, as society-generation.md section 12. The user asked for
skills and that a vocation and a race unlock and boost them, and then for this plan to be
implemented. The seven points of "To rule" were built as recommended, without a ruling on
each: they are still the user's to rule on (see "As built"). Where this plan and the rule
documents differ, the rule documents hold.

## What was asked

On 2026-12-14 the user asked for a plan to introduce skills:

- for travel, of the player and of an NPC: riding, mountaineering and the like
- for interaction between the player and an NPC
- for the actions of a quest: pick a lock, pick a pocket, disarm a trap, hide in the
  shadows "and much more"

The vocations work for the economy and the building of the society, and stay as they are.
The skills are for play. A vocation unlocks and boosts skills, and a race can unlock and
boost others. The plan is to include an extensive list of skills.

## What exists

- **An ability** (society-generation.md section 10) is what a person can do by nature:
  ten of them, 1 to 20, 7 for the average human. It ages with the person.
- **A vocation** (section 8) is the work of a person. It trains a main and a secondary
  ability (+2 and +1) and leans convictions. It has variants (the guide of Hunter, the
  locksmith-like trades of Jeweller), which no rule draws yet.
- **The role of a person in its vocation** (apprentice, master) is open in sections 7 and 8.
- **A race** leans abilities, facets and convictions. A human race leans convictions only
  (person-stats.md, decision 4).
- **The skills wait.** person-stats.md decision 7 left them for the role of a person in its
  vocation. It weighed the 33 skills of the character creation project and left them out:
  their only production skills were Labor and Craft, so about twenty vocations would have
  shared one number, and "a skill that no check reads cannot be tuned".
  society-generation.md section 10 lists the skills as open.
- **The start demo** (player-start.md) has a row "Skills, 1 cp each" that does nothing,
  and bravais-lattice.md a row "Skill: nothing yet".

## Names

| Name | Meaning |
|---|---|
| Skill | Something a person has learned to do that play asks for: ride, climb, pick a lock, haggle. One value of the list `Skill` |
| Skill group | The kind of play a skill serves: travel, stealth, interaction. One value of the list `SkillGroup` |
| Rank | How far a person has learned a skill: 0 to 10 |
| Open skill | A skill anybody can try at rank 0: climb, swim, hide, lie |
| Locked skill | A skill a person cannot try at all until something unlocks it: pick a lock, read, cast a spell |
| Unlock | What makes a locked skill one that the person holds: its vocation, its race, and for the player more (see "The player") |
| Boost | The ranks a vocation or a race gives in a skill |
| Grade | How far a person is in its vocation: apprentice, journeyman or master. One value of the list `Grade` |

The user wrote "bust": the plan reads it as boost.

**A skill is not production.** The vocation is the craft: a smith makes iron goods because
it is a smith, and no skill says how well. A skill is what the same smith can do away
from the forge: mend a broken buckle on the road, judge a blade. So no vocation of the
economy depends on a skill, and the objection of person-stats.md (twenty vocations sharing
one number) falls away.

**A skill is not an ability.** Dexterity is the hand. Pick locks and Forgery both use it,
and a person who has learned one has not learned the other. A check reads the two
together (see "What reads a skill").

## Scope

| Part | Where it lands |
|---|---|
| The lists `Skill`, `SkillGroup` and `Grade` | **This plan**: reference data |
| What a vocation and a race unlock and boost | **This plan**: on `Vocation` and `Race` |
| The skills and the grade of every person at the start of play | **This plan**: derived data on the Stub, drawn in the Peopled stage |
| The skills of the player at its creation | **This plan**: the start demo |
| What a variant, a by-work, a faction, a wonder and a tool add | Later (see "Open"): the plan leaves room for each |
| The check, a rank that rises in play, a teacher | Gameplay, phase 2. The plan proposes the scale of the check, so that the numbers mean something |
| Languages | Not here: they need a list of tongues first |

## To rule

The plan needs the user's ruling on these. Each has the recommendation first.

1. **A human race boosts skills.** person-stats.md decision 4 says the human races differ
   in body and convictions only, and races-basis.md says "and in nothing else". A skill is
   learned, not of the body, and the way of life of a human race is what teaches it: a
   Grass rider rides. *Recommended*: a human race can unlock and boost skills, by at most
   2. *Else*: only the races that are not human have skills, and a Grass rider rides as
   well as a Canal folk boatman.
2. **The grade from the years in the vocation.** The role of a person in its vocation is
   open. *Recommended*: as a first cut, the grade follows from the years since the working
   age: apprentice under 5, journeyman 5 to 14, master 15 and more. The list of roles of
   section 8 can replace it later. *Else*: the skills wait for that list again.
3. **A locked skill cannot be tried.** *Recommended*: 20 of the 92 skills are locked
   (Pick locks, Reading and writing, Spellcraft and the like). Without an unlock a person
   has no rank in them and the game offers no check. *Else*: every skill is open and a
   locked one only costs more to learn.
4. **The scale.** *Recommended*: a rank is 0 to 10, and a check adds the ability and twice
   the rank. A master of a vocation has 5 to 7 in its main skills. 10 is a legend or a
   player after a long game.
5. **The whole list at once.** *Recommended*: all 92 skills, since the generator gives
   each person a few and a skill costs a person 2 bytes. Those no rule leans on are cheap.
   *Else*: a core of about 40, with the list growing at its end.
6. **Fighting by weapon group.** No combat is designed. *Recommended*: eleven skills of
   combat by kind of weapon and of fighting, as the vocations and the tools have them, to
   be tuned when combat is designed.
7. **Supernatural skills as placeholders.** No magic is designed. *Recommended*: seven
   skills under the Magic ability, which the magic system may rename.

## Proposed decisions

These are the design of the plan.

1. **Skills are derived data and part of the Stub.** They are facts of a person at the
   start of play, so they are a pure function of the foundation. `Person` gets `Skills` and
   `Grade`, as it has `Stats`.
2. **Three new lists in the reference data**: `Skill` (92 entries), `SkillGroup` (9) and
   `Grade` (3). A rule reads `Index`, so a new entry goes last.
3. **A skill names its ability**, the one a check adds to the rank, and whether it is
   locked.
4. **What unlocks and boosts is said on the lists.** A vocation and a race each list
   skills with a boost. A vocation boosts 0 to 4, a race −2 to 3. Listing a locked skill
   unlocks it. A boost of 0 only unlocks. A negative boost never unlocks, and no list puts
   one on a locked skill.
5. **The grade scales the boosts of the vocation**: half for an apprentice, the full boost
   for a journeyman, one and a half for a master. The race boosts in full from the working
   age, by half from 5, and not at all below 5.
6. **A small draw** moves each rank the person has from its vocation or its race, so two
   masters of the same race and vocation differ by a rank or so. An open skill that
   nothing lists stays at 0 and takes no draw, so that a person is not a little good at
   everything.
7. **The sex moves no skill.** Decision 5 of person-stats.md holds for the skills too.
8. **The skills do not age.** The ability ages (the life stages of section 10) and the
   rank stays: an old master climbs worse because its Might and Agility fall.
9. **One new hash purpose, 0x4e0b.** The stream of a person draws one bell for every skill
   of the list, in its order, whether the person holds the skill or not. So a change of
   what a vocation lists moves no other rank, and a new skill moves nothing.
10. **No new stage.** The skills are drawn in the Peopled stage, after the stats.
11. **The Stub keeps the skills a person holds**: every skill its vocation or its race
    lists, with its rank, in the order of the list. An open skill that is missing is rank
    0, and a locked skill that is missing is not held.

## The lists

### Skill groups

| Group | Covers | What play reads it in |
|---|---|---|
| Travel | Moving across the map: mounts, carts, boats, ships, the land of each biome | A journey: speed, cost, the dangers of a route |
| Wilderness | Living off the land and dealing with beasts | A journey off the roads, a hunt |
| Body | What a trained body can do: lift, climb, swim, tumble | Quest actions, travel |
| Combat | Fighting, by kind of weapon | Combat, when it is designed |
| Stealth | Not being seen, and seeing those who try | Quest actions |
| Interaction | Dealing with people | Dialogue, trade, a faction |
| Knowledge | What a person knows and can read | Dialogue, quest clues |
| Care | Keeping bodies and gear going | Travel, after a fight |
| Supernatural | Magic and the holy | Quest actions, when magic is designed |

### Skills

Locked: the skill cannot be tried until unlocked. The ability is the one a check adds.

**Travel**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 1 | Riding | Agility | | Ride a horse, a mule, a camel or a reindeer: speed on the road, long days in the saddle, staying on in a fall or a fight |
| 2 | Driving | Attunement | | Drive a cart, a wagon, a sled or a team of oxen or dogs, and keep it out of the ditch |
| 3 | Caravaneering | Wits | | Run a train of pack animals or carts: water, fodder, loads, camps and the order of march |
| 4 | Boating | Agility | | Row, pole and paddle a small boat on rivers, lakes and the shore |
| 5 | Seamanship | Agility | yes | Work a sailing ship: rigging, sails, helm and knots, in calm and in storm |
| 6 | Navigation | Wits | yes | Find the way at sea or in trackless land by the stars, the sun, charts and instruments |
| 7 | Pathfinding | Attunement | | Find a way through open land without a road: the pass, the ford, the safe spring, and not getting lost |
| 8 | Mountaineering | Endurance | | Cross mountains and climb peaks: ropes, ice, crevasses, avalanche sense and thin air |
| 9 | Ice craft | Endurance | | Travel on snow, glaciers and sea ice: skis, snowshoes, thin ice and the cold |
| 10 | Desert craft | Endurance | | Travel desert and dry scrub: water, heat, dunes, salt flats and sandstorms |
| 11 | Forest craft | Attunement | | Move through deep forest and rain forest: trails, undergrowth, keeping a heading under the canopy |
| 12 | Marsh craft | Attunement | | Cross marsh, swamp and mangrove: firm ground, channels, leeches and fevers |
| 13 | Weather lore | Attunement | | Read the sky: the storm, the snow, the flood, and the right day to set out |
| 14 | Running | Endurance | | Run far and fast: carry a message, outrun a pursuer, keep a forced march with a load |

**Wilderness**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 15 | Survival | Endurance | | Live off the land: food, water, shelter and fire for days away from any settlement |
| 16 | Tracking | Insight | | Read tracks and signs, and follow a beast or a person for days |
| 17 | Trapping | Wits | | Set snares, pits and deadfalls for game, or for people |
| 18 | Fishing | Attunement | | Catch fish with line, net, trap or spear |
| 19 | Herbalism | Wits | | Find and know plants: food, remedies, poisons, dyes |
| 20 | Animal handling | Attunement | | Calm, lead and care for beasts: mounts, pack animals, dogs, herds |
| 21 | Animal training | Attunement | yes | Train a beast to a task: a hawk to hunt, a horse to war, a dog to guard |

**Body**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 22 | Athletics | Might | | Lift, push, carry, throw a heavy thing, break down a door, jump a gap |
| 23 | Climbing | Might | | Climb walls, cliffs, trees, ropes and rigging |
| 24 | Swimming | Endurance | | Swim, keep afloat in armour or a current, cross a river |
| 25 | Diving | Endurance | | Dive deep, hold the breath long, work and see under water |
| 26 | Acrobatics | Agility | | Tumble, balance on a ledge or a rope, fall without harm, squeeze through a gap |
| 27 | Escape artist | Agility | | Slip bonds and manacles, wriggle through bars and out of a grip |

**Combat**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 28 | Blades | Agility | | Swords, sabres, long knives and daggers |
| 29 | Axes and maces | Might | | Axes, maces, hammers, clubs and flails |
| 30 | Spears and polearms | Might | | Spears, pikes, halberds and staves |
| 31 | Bows | Dexterity | | Short bows, long bows, horse bows |
| 32 | Crossbows | Dexterity | | Crossbows of every size, and their loading |
| 33 | Throwing | Dexterity | | Knives, javelins, slings, bolas and stones |
| 34 | Brawling | Might | | Fists, wrestling and the dirty tricks of a tavern fight |
| 35 | Shields | Endurance | | Block, cover another, hold a shield wall |
| 36 | Evasion | Agility | | Dodge a blow, an arrow or a falling stone |
| 37 | Mounted fighting | Agility | yes | Fight from the saddle: the lance, the charge, the bow on horseback |
| 38 | Tactics | Wits | | Lead a small band in a fight: choose the ground, the moment and who goes where |

**Stealth**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 39 | Sneaking | Agility | | Move without being heard or seen |
| 40 | Hiding | Agility | | Stay unseen while still: in the shadows, behind cover, in a crowd |
| 41 | Shadowing | Insight | | Follow a person through a town without being noticed |
| 42 | Watchfulness | Insight | | Keep watch: notice the one who sneaks, the hand in a pocket, the ambush ahead |
| 43 | Searching | Insight | | Find what is hidden in a place: a door, a compartment, a trap, a clue |
| 44 | Sleight of hand | Dexterity | | Palm, swap and conjure small things, cheat at dice and cards |
| 45 | Pick pockets | Dexterity | yes | Take a purse or a key from a person who does not notice, or plant one |
| 46 | Pick locks | Dexterity | yes | Open a lock without its key |
| 47 | Disarm traps | Dexterity | yes | Make a found trap safe, or set it off from a distance |
| 48 | Disguise | Wits | | Look like somebody else: another rank, trade, people or sex |
| 49 | Forgery | Dexterity | yes | Copy a hand, a seal or a document so that it passes |
| 50 | Poisons | Wits | yes | Make, use, taste out and treat poisons |
| 51 | Smuggling | Wits | | Hide goods and carry them past a toll, a gate or a search |
| 52 | Streetwise | Insight | | Know the underside of a town: the fence, the black market, who to ask and who not to |
| 53 | Ambush | Wits | | Lay an ambush and strike first from hiding |
| 54 | Lip reading | Insight | yes | Read what is said from the lips, across a hall or a square |

**Interaction**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 55 | Persuasion | Presence | | Win somebody over with reasons and good will |
| 56 | Deception | Presence | | Lie, bluff and mislead, and keep a story straight |
| 57 | Intimidation | Presence | | Make somebody afraid enough to do what is asked |
| 58 | Reading people | Insight | | Tell a lie, a mood or an intent from a face, a voice or a smell |
| 59 | Haggling | Wits | | Bargain over a price, a wage or a ransom |
| 60 | Bribery | Insight | | Know whom to bribe, how much and how to offer it without offence |
| 61 | Etiquette | Presence | | Behave right at a court, a temple or a foreign hearth: titles, gifts, precedence |
| 62 | Leadership | Presence | | Lead, rally and hold a band together, in a fight and on a long road |
| 63 | Oratory | Presence | | Move a crowd or an assembly with a speech |
| 64 | Diplomacy | Wits | | Settle a quarrel, broker a deal between two sides, keep a truce |
| 65 | Seduction | Beauty | | Charm somebody who is drawn to the person |
| 66 | Carousing | Endurance | | Drink, sing and make friends in a tavern, and hear what is said there |
| 67 | Performance | Presence | | Music, song, story and dance before an audience |
| 68 | Gambling | Wits | | Know the odds of dice, cards and bets, and the players at a table |
| 69 | Interrogation | Insight | | Get the truth out of somebody who does not want to give it |
| 70 | Teaching | Presence | | Teach a skill to another: the way the player learns from a person of the world |

**Knowledge**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 71 | Reading and writing | Wits | yes | Read and write: letters, signs, contracts, books. Most persons cannot |
| 72 | Reckoning | Wits | | Count, weigh and keep accounts, and see where the numbers do not add up |
| 73 | Law | Wits | | The law of a kingdom: rights, courts, fines, contracts and who may judge whom |
| 74 | History | Wits | | The past: the Old Realms, the Ashen Years, the ruins and who built them |
| 75 | Heraldry | Wits | | Read a coat of arms, and know the houses and the factions behind it |
| 76 | Religion | Wits | | The beliefs and their aspects, rites, holy places and taboos |
| 77 | Arcane lore | Wits | | What is known of magic, its workings, its places and its dangers |
| 78 | Monster lore | Wits | | The beasts that hunt people: their signs, their lairs, their weak spots |
| 79 | Geography | Wits | | The lands, the routes, the peoples, and reading and drawing maps |
| 80 | Engineering | Wits | yes | How mines, bridges, canals, walls, siege engines and mechanisms are built, and how they fail |
| 81 | Appraisal | Insight | | Judge the worth of a thing: a gem, a horse, a blade, a fake |
| 82 | Ciphers | Wits | yes | Write and break codes and hidden writing |

**Care**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 83 | First aid | Dexterity | | Stop bleeding, bind a wound, set a bone, keep somebody alive until help comes |
| 84 | Medicine | Wits | yes | Treat illness and wounds properly: surgery, remedies, fevers |
| 85 | Mending | Dexterity | | Repair gear in the field: a strap, a wheel, a sail, a link of mail |

**Supernatural**

| # | Skill | Ability | Locked | What it does |
|---|---|---|---|---|
| 86 | Sense magic | Magic | | Feel a working, a ward or a cursed thing near by |
| 87 | Spellcraft | Magic | yes | Cast spells |
| 88 | Ritual | Magic | yes | The long workings: wards, circles, summonings, done with others |
| 89 | Enchanting | Magic | yes | Bind magic into a thing |
| 90 | Divination | Magic | yes | Read what is hidden or to come: by cards, bones, stars or trance |
| 91 | Alchemy | Wits | yes | Make potions, reagents and transmutations |
| 92 | Rites | Presence | yes | Bless, bury, consecrate and exorcise in the name of a belief |

92 skills, 20 of them locked. The abilities they use: Wits 25, Agility 10, Insight 10,
Dexterity 10, Endurance 9, Presence 9, Attunement 8, Might 5, Magic 5, Beauty 1.

## What a vocation unlocks and boosts

A boost is the ranks of a journeyman. 4 is the heart of the work, 3 much of it, 2 some,
1 a little, 0 unlocks only. Locked skills are in *italics*.

| Vocation | Skills |
|---|---|
| Farmer | Weather lore 3, Animal handling 2, Driving 2, Athletics 1, Haggling 1 |
| Gardener | Herbalism 3, Weather lore 2, Appraisal 1, Haggling 1 |
| Herder | Animal handling 4, Riding 2, Weather lore 2, Pathfinding 2, Mountaineering 1, *Animal training 1*, Throwing 1 |
| Fisher | Fishing 4, Boating 3, Swimming 2, Weather lore 2, Diving 1, Marsh craft 1 |
| Hunter | Tracking 4, Bows 3, Sneaking 3, Survival 2, Trapping 2, Pathfinding 2, Hiding 1, Monster lore 1, *Animal training 1* |
| Forester | Forest craft 4, Axes and maces 2, Climbing 2, Survival 1, Pathfinding 1 |
| Miner | Athletics 3, Climbing 2, Searching 1, Appraisal 1, *Engineering 0* |
| Quarryman | Athletics 4, Climbing 2, Appraisal 1 |
| Salter | Desert craft 2, Haggling 2, Reckoning 1 |
| Miller | Reckoning 2, Haggling 2, Mending 2, Athletics 1 |
| Baker | Haggling 2, Reckoning 2, Athletics 1 |
| Brewer | Carousing 3, Haggling 2, Herbalism 1, Reckoning 1 |
| Butcher | Blades 2, Athletics 2, Animal handling 1, Intimidation 1, Haggling 1 |
| Charcoal burner | Forest craft 3, Survival 2, Weather lore 1 |
| Smelter | Athletics 2, Appraisal 2, Mending 1 |
| Tanner | Mending 2, Appraisal 1, Haggling 1, Athletics 1 |
| Weaver | Mending 3, Appraisal 2, Haggling 1 |
| Smith | Mending 4, Appraisal 3, Athletics 2, Axes and maces 1 |
| Carpenter | Mending 3, Climbing 2, Axes and maces 1, *Engineering 1* |
| Shipwright | Mending 3, Boating 2, *Engineering 2*, *Seamanship 1* |
| Mason | Climbing 2, Athletics 2, Appraisal 1, *Engineering 2* |
| Potter | Mending 2, Appraisal 2, Haggling 1 |
| Glassmaker | Appraisal 2, Mending 2, Haggling 1 |
| Leatherworker | Mending 3, Appraisal 2, Haggling 1 |
| Tailor | Mending 3, Disguise 2, Etiquette 1, Haggling 1, Appraisal 1 |
| Jeweller | Appraisal 4, Haggling 2, *Pick locks 1*, *Forgery 1* |
| Artist | Appraisal 2, Disguise 1, History 1, Etiquette 1, *Forgery 2* |
| Artificer | Mending 3, Reckoning 2, *Engineering 4*, *Pick locks 2*, *Disarm traps 2* |
| Merchant | Haggling 4, Appraisal 3, Reckoning 3, Persuasion 2, Caravaneering 2, Geography 1, Bribery 1, Reading people 1, *Reading and writing 2* |
| Shopkeeper | Haggling 3, Reckoning 2, Appraisal 2, Reading people 2, Watchfulness 1 |
| Carter | Driving 4, Animal handling 3, Caravaneering 2, Geography 2, Mending 1, Weather lore 1 |
| Sailor | Boating 3, Swimming 3, Climbing 2, Weather lore 2, Carousing 1, Brawling 1, *Seamanship 4*, *Navigation 1* |
| Innkeeper | Reading people 3, Carousing 3, Haggling 2, Streetwise 2, Reckoning 2, Watchfulness 1, Brawling 1, Gambling 1 |
| Healer | First aid 4, Herbalism 3, Reading people 1, *Medicine 3*, *Poisons 0* |
| Servant | Etiquette 2, Watchfulness 2, Reading people 2, Mending 1, Sneaking 1 |
| Entertainer | Performance 4, Acrobatics 3, Sleight of hand 3, Carousing 2, Disguise 2, Persuasion 1, Throwing 1 |
| Courtesan | Seduction 4, Reading people 3, Etiquette 2, Performance 2, Deception 2, Carousing 1, *Lip reading 1* |
| Noble | Etiquette 4, Leadership 3, Heraldry 3, Riding 3, Blades 2, Law 2, Diplomacy 2, Tactics 1, *Reading and writing 2*, *Mounted fighting 1* |
| Official | Law 4, Reckoning 3, Etiquette 2, Bribery 2, Reading people 1, Heraldry 1, *Reading and writing 3* |
| Soldier | Spears and polearms 3, Shields 3, Blades 2, Running 2, Crossbows 1, Tactics 1, Survival 1, First aid 1, Brawling 1 |
| Guard | Watchfulness 4, Spears and polearms 2, Blades 2, Shields 2, Intimidation 2, Searching 2, Interrogation 1, Brawling 1, Streetwise 1 |
| Priest | Religion 4, Oratory 3, Reading people 2, History 1, First aid 1, *Rites 4*, *Reading and writing 2* |
| Scribe | Reckoning 2, Law 2, Heraldry 1, *Reading and writing 4*, *Ciphers 2*, *Forgery 1* |
| Scholar | History 4, Geography 2, Arcane lore 2, Religion 2, Teaching 2, Monster lore 1, *Reading and writing 4*, *Ciphers 2*, *Navigation 1* |
| Mage | Arcane lore 4, Sense magic 3, *Spellcraft 4*, *Ritual 2*, *Reading and writing 2*, *Enchanting 1* |
| Alchemist | Herbalism 3, Arcane lore 2, Appraisal 1, *Alchemy 4*, *Poisons 2*, *Reading and writing 2*, *Medicine 1* |
| Seer | Sense magic 3, Reading people 3, Deception 1, *Divination 4*, *Ritual 1*, *Lip reading 1* |
| Labourer | Athletics 3, Running 1, Climbing 1, Mending 1, Brawling 1 |
| Beggar | Streetwise 4, Watchfulness 2, Persuasion 2, Deception 2, Hiding 2, Disguise 1, *Pick pockets 1* |
| Thief | Sneaking 3, Hiding 3, Streetwise 3, Climbing 2, Sleight of hand 2, Escape artist 2, Shadowing 2, Deception 1, Blades 1, Smuggling 1, *Pick pockets 4*, *Pick locks 4*, *Disarm traps 2* |
| Bandit | Ambush 4, Intimidation 3, Survival 2, Pathfinding 2, Hiding 2, Sneaking 2, Bows 2, Blades 2, Riding 1, Evasion 1 |

- Every locked skill is unlocked by at least one vocation. Every other skill is boosted
  by one too, but Ice craft, which only the Hoarkin and the Hearthbloods have.
- The boosts of a vocation sum to 5 (the baker, the salter and four crafts of the
  workshop) to 30 (Thief). A vocation of the margins
  or of service is what play needs most, so it has more. To measure, not to even out.
- The servants (17 % of the persons with a vocation) and the labourers (15 %) hold few
  skills. They are the persons a quest meets most, and their skills (Watchfulness,
  Etiquette, Reading people) are those of a witness.

## What a race unlocks and boosts

−2 to 3. A human race at most 2 (To rule 1). From the hidden trait, the way of life and the
vocations of the entry in races-basis.md.

| Race | Skills | From |
|---|---|---|
| Northmen | *Seamanship 1*, Boating 1, Axes and maces 1, Law 1 | The sea-road, the Thing and its law-speaker |
| Midlanders | Heraldry 1, Etiquette 1 | Knights and courts of the Old Realm |
| Saltroad folk | Desert craft 2, Caravaneering 2, Reckoning 1, *Reading and writing 0* | Caravans, and the books they kept |
| Sunlanders | Animal handling 1, Spears and polearms 1, History 1, Performance 1 | Cattle, and remembered words |
| Grass riders | Riding 2, Bows 1, Animal handling 1, *Mounted fighting 1* | Life in the saddle, the mounted archer |
| Rainkeepers | Weather lore 2, Boating 1, *Engineering 0* | The monsoon and the reservoirs |
| Canal folk | Boating 2, Etiquette 1, *Reading and writing 0*, *Engineering 0* | The canal, the examination, the dike |
| Elf | Forest craft 2, Bows 2, Sneaking 1, History 1, Herbalism 1 | The old forest, the long memory |
| Dwarf | Appraisal 2, Law 1, Swimming −2, Riding −1, *Engineering 1*, *Reading and writing 0* | Contracts in writing, short legs and heavy bones |
| Halfling | Hiding 2, Sneaking 1, Boating 1, Carousing 1, Throwing 1 | Small, river barges, full cellars |
| Gnome | Appraisal 1, *Engineering 1*, *Pick locks 1*, *Reading and writing 0* | Small exact things, the locksmith |
| Orc | Survival 2, Intimidation 2, Axes and maces 1 | The poor land, soldiers of the Realms |
| Hoarkin | Ice craft 3, Swimming 1, Fishing 1, Desert craft −2 | A cold body on the sea ice |
| Hearthbloods | Mountaineering 3, Ice craft 2, Desert craft −1 | Fever-hot blood in the high cold |
| Widegaze | Watchfulness 3, Searching −1, *Lip reading 1* | Sight all round and far, poor depth close up |
| Amberbloods | Forest craft 3, Herbalism 1 | Forest wardens |
| Brinefolk | Desert craft 2, Appraisal 1, Haggling 1 | The salt flats, the weigh-master |
| Duskreaders | Tracking 2, Desert craft 2, Watchfulness 1, Sneaking 1 | They see heat: night guides and trackers |
| Noonfolk | Athletics 1, Weather lore 1 | Field hands of the sun |
| Boughwalkers | Climbing 3, Acrobatics 2, Forest craft 1, *Ciphers 0* | The canopy, writing in an unseen color |
| Shoalfolk | Diving 3, Swimming 3, Boating 1, Fishing 1 | A quarter of an hour under water |
| Swiftborn | Running 3, Acrobatics 1 | A heart at twice the pace, the runners |
| Flinchless | First aid 2, Shields 1, Intimidation 1, *Medicine 0* | The legion, the world's surgeons |
| Lanternkin | Reckoning 2, Diplomacy 1, Law 1, *Reading and writing 0* | Notaries, bankers, envoys |
| Stillfaces | Tracking 3, Reading people 2, Herbalism 1, Gambling 1 | A hound's nose, scent speech, a face that never moves |
| Twofold | Reading people 1, Haggling 1 | Pedlars and caravan traders of the Going |
| Bitterbloods | Marsh craft 2, Herbalism 2, *Poisons 3* | The swamp, the poison and its cure |
| Catfolk | Sneaking 2, Hiding 1, Climbing 1, Acrobatics 1 | A hunter's body, awake at dusk |

A boost of 0 on Reading and writing makes literacy a fact of a people: a Lanternkin
labourer can read and has no rank to speak of. A rank comes from a vocation that writes.

## The rule

Stage: Peopled, after the stats (section 10). The rule reads the Stub of the person, its
race, its vocation and its human age, and changes none of them.

| Parameter | Default |
|---|---|
| Skill spread | 0.5 |
| A race boosts a child from | 5 |
| Race boost of a child | 0.5 |

The years of each grade and its factor are on the list `Grade`, as the factors of the
life stages are on `LifeStage`:

| Grade | Years in the vocation | Factor |
|---|---|---|
| Apprentice | 0 to 4 | 0.5 |
| Journeyman | 5 to 14 | 1 |
| Master | 15 and more | 1.5 |

```
stream    = key(0x4e0b, household slot, person slot): one bell for every skill of the list, in its order
bell      = u1 + u2 + u3 − 1.5                     as in section 10

years     = human age − working age, at least 0    a person with a vocation
grade     = the grade of the years                  none without a vocation
child(h)  = 0 for h < 5 · 0.5 for 5 ≤ h < working age · 1 from it

listed(s) = the vocation of the person or its race lists s
rank(s)   = vocation(s) · factor(grade) + race(s) · child(human age) + skill spread · 2 · bell(s)
            rounded, within 0 to 10
            vocation(s), race(s) = the boost the list gives, 0 where it lists none

holds(s)  = listed(s), and for a locked skill the vocation or the race lists it with a boost of 0 or more
the Stub keeps (s, rank(s)) for every s that is listed and held, in the order of the list
```

- A journeyman of a race without a boost has its boost, and one more or one less about
  one time in three. A master of 4 has 6, and with a race boost of 2 has 8, now and then
  9. A 10 needs a race boost of 3 and the draw.
- An apprentice of a locked skill with a boost of 1 has 0 or 1: it holds the skill and is
  poor at it.
- A child under 5 holds nothing. A child of 5 to 13 holds what its race gives, at half.
- A person at a negative race boost (a Dwarf swims at −2) holds the skill as an open one
  at rank 0: the Stub keeps no line for it, and a check can read the boost of the race
  directly. The rank does not go below 0.

**Bytes.** A person with a vocation holds 4 to 15 skills, at 2 bytes each. The median
kingdom grows by about 30 KB, a sixtieth of its 2 MB.

## The player

The start demo has the row "Skills, 1 cp each". With this plan:

- **The game gives** the skills of the vocation the player chose, at the grade of its
  human age, and those of its race, as for a person of the world. `StatsRules.StatsOfOneMore`
  gets a brother, `SkillRules.SkillsOfOneMore`, on the same stream past the persons of the
  household.
- **A second vocation** (the demo has one since 2026-12-12) unlocks its locked skills and
  gives half its boosts.
- **The player buys ranks**: 1 cp each, in an open skill or one it holds, up to 6 at the
  creation.
- **A locked skill needs an unlock** before a rank can be bought: the vocations, the race,
  a reason to be adventuring that knows it (the thief's apprentice knows Pick locks), or
  `Unlocked`: a skill unlocked in an earlier playthrough, beside the races, reasons and
  vocations it holds now.
- **In play** a rank rises by use and from a teacher: a person of the world with a higher
  rank and Teaching. That is played data, phase 2. The generator already says who in a
  town can teach what.

bravais-lattice.md maps the creation points of the source onto the lattices. Its row
"Skill" becomes the cp spent here.

## What reads a skill

Nothing in the generator. The first readers are the demos and then the game. The objection
of person-stats.md, that a skill no check reads cannot be tuned, is met in part by a scale
for the check, so that a rank means something before the game exists:

```
score      = the ability of the skill, at the age of the person, + 2 · rank
roll       = two dice of six − 7                     −5 to 5, 0 most often
a check    succeeds when score + roll ≥ difficulty
difficulty = Easy 8 · Normal 12 · Hard 16 · Very hard 20 · Legendary 26
opposed    = both roll: Sneaking against Watchfulness, Deception against Reading people,
             Pick pockets against Watchfulness. The higher wins, the defender on a tie
a locked skill that is not held: no check
```

| Who | Score | Normal (12) | Hard (16) |
|---|---|---|---|
| Anybody, untrained, ability 7 | 7 | 3 % | never |
| Apprentice, rank 2, ability 8 | 12 | 58 % | 8 % |
| Journeyman, rank 4, ability 9 | 17 | 100 % | 72 % |
| Master, rank 6, ability 10 | 22 | 100 % | 100 % |

**Travel** reads a skill by what a route crosses:

| Where | Skill |
|---|---|
| A road (`TravelLink` Road) | Riding on a mount, Driving with a cart, Running on foot, Caravaneering for a train |
| A river route | Boating |
| A sea lane | Seamanship, and Navigation out of sight of land |
| Off the routes, any land | Pathfinding, and Survival for days without a settlement |
| Ice and snow, Tundra | Ice craft |
| Cold desert, Hot desert, Thorn scrub | Desert craft |
| Boreal, temperate and tropical forests | Forest craft |
| Mangrove | Marsh craft |
| Mountains, Volcano | Mountaineering |
| Every journey | Weather lore: the day to set out |

**Interaction** reads the skills of the player against those of a person of the world, and
can read the facets of the person too (a candid person is easier to read). **A quest
action** is a check against a difficulty the quest sets, or an opposed check against a
person: the guard on the gate has its Watchfulness from the generator.

## What changes in the readme

The readme decides the names, so it changes first:

- The tree of concepts: a line "Skills" under the person.
- "Person": a person has skills and a grade in its vocation.
- New concepts "Skill", "Skill group" and "Grade", with "open", "locked", "rank",
  "unlock" and "boost".
- "Vocation" and "Race": each unlocks and boosts skills.
- "Reference data": the three lists.
- "Kingdom generation stage": the Peopled stage contains the skills.
- "Status": the skills are generated.

## Steps

1. The rulings of "To rule".
2. `README.md`: the changes above.
3. `docs/society-generation.md`: a new section 12 "Skills" with the lists, the tables of
   the vocations and the races, the rule and its parameters. The head, the table of
   section 1 and the Stub of sections 1.2 and 7 name the skills and the grade. Section 8
   says that the grade is the first cut of the role in a vocation, and section 10 drops
   the skills from "Open".
4. `model/static`: `Skill`, `SkillGroup` and `Grade`. `Vocation` and `Race` get `skills`,
   optional. They refuse a boost out of range and a negative boost on a locked skill.
5. `model/helpers`: `SkillRank`. `Person.Skills` (an `IReadOnlyList<SkillRank>`),
   `Person.Grade`, and `Person.Rank(skill)` and `Person.Holds(skill)`.
6. `model/parameters/ParameterSet.cs`: the three parameters in `PeopleParameters`, each
   with a `[Description]` and a `[Range]`.
7. `WorldGenerator/People/SkillRules.cs`, called from `PersonRules` after the stats, with
   `SkillsOfOneMore` for the start demo.
8. Run the tests before the digest changes: every reference hash must still hold. That
   shows that no person has moved.
9. `WorldGenerator.Tests`: `PeopleDigest` writes the skills and the grade, and the hashes
   of the Peopled stage are set again. New tests: every rank is within 0 to 10, a locked
   skill is held only where a list unlocks it, a child under 5 holds nothing, every locked
   skill is unlocked by a vocation, and the three lists keep their order.
10. `MapDemo`: the person page and the list of the persons of a household show the grade
    and the skills, grouped, each with its rank.
11. `StartDemo`: the step "Skills" of part three, with the unlocks of `Unlocked` and of the
    reasons.
12. Measure (see below) and write the numbers into section 12.
13. `docs/adding-a-race.md` (the skills of a race), `docs/plans/player-start.md`,
    `docs/plans/bravais-lattice.md`, and `CLAUDE.md` (the section, the lists and the
    status of this plan).

The glyphs of the skill groups (`Icons/Glyphs/SkillGroups`, a group named by a list) are
not a step: a view says a skill in words. They can follow.

## To measure

On the 100 kingdoms of section 7 (the 5 × 5 kingdoms around (0, 0) of the seeds `cellgen`,
`atlas`, `ember` and `tide`):

- The share of the persons who hold each skill, and the mean and the spread of the rank
  of those who hold it.
- The share of the grown persons who can read. A medieval share is a tenth or less.
- Per city, town and village: how many hold each locked skill. A quest needs somebody who
  can pick a lock in a town, and a healer who knows Medicine within reach.
- The grades: the share of apprentices, journeymen and masters.
- The share of the ranks at 0 and at 10.
- The time to the Peopled stage and the size of a peopled kingdom, before and after.

## Done when

- `dotnet test world-domain.slnx -c Release` passes, with the new tests.
- Step 8 held: the hashes of the Peopled stage were unchanged before the digest was.
- Every skill is held by somebody in the 100 kingdoms. (Every locked skill by somebody in
  most towns was dropped by the ruling of 2026-12-14: see "As built".)
- No rank is above 10, and under 1 % stand at 10.
- An evicted kingdom comes back with the same skills (`EvictionTests`).
- Both demos show the skills.

## As built

Built on 2026-12-14 in the order of "Steps". Step 8 held: with the skills drawn and the
digest not yet changed, all 495 tests passed, so no person moved. Then the digest wrote
the grade and the skills, and the five hashes of the Peopled stage were set again.

**Built as recommended, without a ruling.** All seven points of "To rule": a human race
boosts skills by at most 2 (1), the grade follows the years since the working age (2), 20
skills are locked (3), the scale of 0 to 10 and the check (4), all 92 skills (5), eleven
skills of combat (6) and seven supernatural placeholders (7).

**What differs from the plan:**

- The parameters are named `SkillSpread`, `RaceSkillChildAge` and `RaceSkillChildShare`.
- The skills of a person are kept in two bytes each (`SkillRanks`): a list of
  `SkillRank` would have taken about sixteen.
- "Up to 6 at the creation" is read as a rank: the player buys a skill up to rank 6, and
  a rank the game gives can be higher.
- The reasons to be adventuring that unlock a skill are made up, as the other numbers of
  the demo are: Orphan Pick pockets, Stolen Lip reading, Tradition and Usurped Reading and
  writing, Exile Forgery, Pilgrimage Rites, Runaway Pick locks and Curse Ritual. A first
  playthrough has no skill unlocked; "Everything" unlocks all 20.
- The start screen of the demo names the skills of the player too.
- `Person.Rank(skill)` and `Person.Holds(skill)` are on `Person`, `SkillRules` is
  `World.SkillRules`, and the grade of a person with a second vocation only is that of
  its years too.
- The table of the races had Seamanship of the Northmen in plain type: it is locked, and
  is now in italics.

**What the measurements say** (society-generation.md section 12.6). Every criterion of
"Done when" holds but one, which the user has dropped: every skill is held by somebody, no
rank is above 10 (two stand at 10), an evicted kingdom comes back with the same skills
(`EvictionTests` reads the digest) and both demos show the skills.

**Ruling of 2026-12-14: a locked skill need not be in most towns.** The first measurement
had only four locked skills in most towns (Reading and writing, Engineering, Pick pockets
and Rites), Pick locks in 37 % of them and Spellcraft, Enchanting and Alchemy in none. For
a while the tables held 33 more unlocks of a boost of 0 or 1 on the vocations a town holds
(the locksmith of the Smith, the marine and the cavalryman of the Soldier, the monk and
the shaman of the Priest, the forged licence of the Beggar and so on) and on three races,
which brought every locked skill into most towns. The user ruled that it is not needed:
every skill in every town would make the towns too uniform. The unlocks were taken out,
and the tables are those of this plan. The criterion "every locked skill by somebody in
most towns" under "Done when" no longer holds as a goal.

Two results miss what this plan expected, and are not criteria of "Done when":

- Seven in ten persons with a vocation are masters (8 % apprentices, 22 % journeymen):
  most grown persons are 15 years past the working age. Ruling 2 decides it.
- A third of the grown persons can read, against a tenth or less. The boost of 0 on
  Reading and writing of five races does it.

These were for the user to rule on. On the same day the user asked for fewer masters,
and none of them young, and the grade and the reading of a race were changed as
[skill-grades.md](skill-grades.md) says: a quarter are masters, none under 30, and 13 %
of the grown persons can read. The glyphs of the skill groups are not drawn.

## What was weighed

- **No skills: the abilities and the vocation do it.** Dexterity is both Pick locks and
  Forgery, and a thief and a scribe would be equally good at both. Play needs to tell them
  apart.
- **The 33 skills of the source.** Its skills mix production (Labor, Craft) with play.
  Here production stays with the vocation, which is why the list has no skill of a trade.
- **Production skills too** (Smithing, Weaving). They would say again what the vocation
  says, and the economy does not need them. Mending and Appraisal are what a crafter
  carries onto the road.
- **Skills inside `Stats`.** `Stats` holds a number for every ability, facet and
  conviction. A person holds a few of 92 skills, so a list of what it holds is a tenth of
  the size.
- **A draw for every open skill.** Every person would be a little good at everything,
  and a farmer would have Pick pockets 1. Nothing listed, nothing drawn.
- **The grade unlocking more skills**, so an apprentice holds fewer. A boost of half
  already makes an apprentice poor at it, and a list per grade triples the tables.
- **Skills that age.** The ability already ages. A skill that also fell would count old
  age twice.
- **The skills of a variant now.** No variant is drawn for a person (section 7). The
  tables are per vocation, and a variant can add to them when variants are drawn.
- **A stage of its own.** As for the stats: it would leave the Peopled hashes alone, and
  add a stage, a state and a pass for a draw that needs nothing the Peopled stage lacks.
- **One stream for the stats and the skills.** A new skill would move the stats. One
  stream of their own keeps them apart.
- **A skill per tool.** The tools are the gear of a vocation (section 8.1), and many tools
  serve one skill. A tool can aid a check later (see "Open").

## Open

- **Variants.** The guide of Hunter is a Pathfinding master, the falconer an Animal
  trainer, the locksmith of Jeweller a Pick locks master. A variant can list skills of its
  own when variants are drawn.
- **By-work.** A person of the world has none (section 8). When it is drawn, it gives half
  its boosts, as the second vocation of the player does.
- **Factions.** A faction of the type Vocation that gathers thieves could unlock Pick locks
  for its households, one of the type Magic Arcane lore, and the ruling faction Etiquette.
- **Wonders.** A wonder already gives an ability in its county (section 10). One could give
  a skill: the lore of the standing stone that "wakes with a skill he did not have".
- **Tools.** A tool could aid a check: lockpicks for Pick locks, a rope for Climbing.
- **Facets.** A candid person could be a worse liar. The check can read the facet, so the
  rank need not.
- **Languages.** A list of tongues, and a rank per tongue.
- **The magic system.** The seven skills of the group Supernatural are placeholders, and
  the Supernatural Field could move them as it is to move the mages (section 8).
- **The role of slave** (section 8) and what a slave is taught.
- **The race of a household and the vocation of a servant of another race**: a servant
  holds the skills of its own race.
- The numbers, the boosts and the list are first values.
