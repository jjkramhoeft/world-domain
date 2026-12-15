# Work in progress - Notes & Thoughts

This document contains unstructured parts of prompts for future work

## Game Play Planning

this phase is about defining the main gameplay loop and the main components of the game.
The game is a single player game.

### Main Experiences of the Game Play 

#### Travel
Move between Hamlets, Counties, and Kingdoms. 
Different travel modes can be unlocked via personal skills or a ride can be bought.
Travel brings exploration and discovery of new locations, NPCs, and quests to the game.
The unexplored world is covered by a thin fog of war. The map only shows details for known places (either by previous visits or from talking to NPCs)
Travel presents the gameworld via the travel map (atlas) and by dedicated UI with text and images for the current location.
The progression of travel starts with the player being able to travel between neighboring hamlets.
Later on, other travel modes and the ability to travel further distances will be unlocked.
In later development phases setbacks and random encounters with beasts can be introduced to travel to give it a more dangerous feel.
#### Trade
Buy better gear, food, and outfits. Sell gathered or crafted items. Trade with NPCs.
Trade brings the player the possibility for wealth and to influence the gameworld without violence.
Initially trade is limited to shopkeepers and traders in the local hamlet, but later on, NPCs and Estate can generate income for the player.
Trade UI should be simple, intuitive and efficient. Trade should not be slowed down by LLM generated small talk or negotiation. The player should be able to quickly buy and sell items.
Getting rich gives the player a sense of accomplishment and progression.
#### Talk
Talking to an NPC gives the player information about the current Kingdom. 
An NPC with a fitting skill, vocation, or knowledge can give the player information about neighboring Kingdoms
Talking to NPC with a fitting skill, vocation can unlock travel options to neighboring Kingdoms.
Talking to NPCs should make the gameworld feel alive.
#### Fight
Could be against beasts or against other NPCs. The player can choose to fight or flee. 
Fighting is not the main focus of the game, but it is an important driver for fame and progression of some related abilities and skills.
(Hunting wild game is not fighting, but gathering.)
#### Quests
Quests will drive longer term goals for the player. Quests will be given by NPCs and be related to their needs and wants.
#### Building
Gives the player a possibility for a place in the game world. 
The player can build a house, a farm, or a workshop. Building gives the player a sense of accomplishment and progression.
It can boost crafting and trade.
It can be a source of income and fame.
It can be used as a place for Companion NPCs to live and work in.
#### Crafting
Needs a household with a fitting vocation. Crafting gives the player a sense of accomplishment and progression.
#### Gathering
Mainly in Hamlets without settlements. Gathering gives the player an early way to earn money
Gathering can be used to get food, herbs, and other resources for crafting and trade.
Hunting is similar to gathering.

### Needed Components

#### Inventory both model and UI

#### Game Map with travel UI

#### A way to persist what and where the player has discovered and explored in the game world. This is needed for the travel map.

#### Location UI with text and images and a list of NPCs

#### Dialog UI and model for NPCs and an LLM-based generator for the text of the dialogs

#### A way to persist interactions with NPCs. This is needed for the dialog system. Later on the Quest system will overlap with some of this

#### Quest System - this is postponed for a later phase.

#### Building, Estate and Construction System - this is postponed for a later phase.

#### Gathering is mainly for the Hamlets without settlements. Its own UI or just an addition to the location UI is needed.

#### Crafting is only for settlements. Needs an NPC with a fitting vocation. Its own UI or just an addition to the location UI is needed.

### Loop

**The loop of a place**, a few minutes of play:

```text
arrive at a hamlet ─▸ look: the text and the pictures of the place, and who is there
        ▴                 │
        │                 ▾
     travel ◂─ choose ◂─ act: talk, trade, gather, craft, a step of a quest
```
