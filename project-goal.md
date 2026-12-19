# Project goal

## The goal

A single-player game in a generated fantasy world that is too large to explore to its end and full of individual
people.

The project explores new gameplay and new generation algorithms for map-based worlds, and uses diffusion models and
LLMs to bring a huge world to life on demand, on a base map that is pleasing, believable and able to carry the game.

1. **A world from a seed.** An unbounded map and its society, generated on demand by rules, the same every time.
2. **A face and a voice for it.** Pictures, words, speech and music from generative models, laid over what the rules
   made.
3. **A game in it.** A player who travels, meets people, learns the world and makes their way in it.

## The game

- **Single player**, one playthrough on one world.
- **The player is somebody of the world**: a person of a race, with a reason to set out and a household to come from.
- **The loop of a place**: arrive, look at the place and who is there, act, choose where to go next, travel.
- **The world exists without the player.** Every person has a home, a trade, a belief, needs and troubles of their
  own, and will tell of them.
- **Progress is knowledge, wealth and standing** more than strength. The map fills in as it is explored, and each
  playthrough unlocks something for the next.
- **The world economy is fixed.** Even a rich player cannot change the wealth of the world.

### What the player does

| Experience | What it gives |
| --- | --- |
| Travel | New places, people and quests |
| Talk | Knowledge of the world, and a world that feels alive |
| Gathering | An early income, and the materials for crafting and trade |
| Trade | Wealth, and a way to solve problems without violence |
| Crafting | Progress, and goods to sell |
| Fight | Fame and some skills, but never the heart of the game |
| Quests | Long goals, given by people from what they need and want |
| Building | A house, a farm or a workshop of the player's own |
| Companions | More intimacy with other characters and a possibility to have a larger footprint on the game|

### Persons

An NPC is a person of the world who is not the player. The rules make every one of them as they are at the start of
play, and the playthrough keeps what play changes of them.

- **A dialog history.** The game keeps what the player and an NPC have said to each other, and every talk reads it, so
  that a conversation is coherent: an NPC remembers what it has told and what it was asked, and the next talk builds
  on the last.
- **They stay where they are, at first.** At first an NPC does not move by itself. It moves only
  through the player: it can follow the player, and it can be told to stay at a place.
- **Needs as they are now.** The game keeps track of the actual needs of an NPC: the needs the rules give it at the
  start of play, and what its dealings with the player have changed of them.
- **Evolving Reaction.** What an NPC thinks of the player is calculated and stored, and recalculated when the player interacts.

## Goals

- **Larger than anyone can explore**, even playing hours a day for half a year, with no edge and no upfront
  generation.
- **A great many people**, each an individual a player can come to know.
- **Everything generated**: geography, cities, factions, households and people come from rules; only the lists they
  draw from are hand-made.
- **Believable, with a touch of wonder**: grounded in how the real world works, with the strange kept rare enough to
  matter.
- **Worth returning to**: places that differ, things to find, a character who grows, and a reason to start again.
- **A world that hangs together**: every fact has a cause in the layers beneath it, from rivers to the troubles a
  person tells of.
- **Runs on your own machines**: the models run locally, and the game still plays without them.
- **A brisk pace**: a place is a few minutes of play, and nothing slow stands between the player and what they want to
  do.

## Principles

- **Rules decide, models describe.** A model words or pictures what the rules made; it never decides what is true.
- **Same world everywhere.** Every random choice comes from the seed, so any part of the world can be dropped and made
  again, identical, in any order.
- **Generated, stored, played.** What rules make is recomputed, what models make is stored, and what play changes is
  laid on top.
- **Believability from sources.** Rules and content are built on research, and the invented is marked as invented.
- **Try before deciding.** New gameplay is tried in prototypes before it shapes the model, and a cut that isn't good
  enough is thrown away.

## Not goals

- Multiplayer.
- A simulation of history: the world describes the start of play.
- A hosted model or a chat server of its own. the game will use a local ComfyUI for generative AI.
- Fight as the centre of the game.
- Uniform places: rarity is what makes exploring worthwhile.
- The real world by name: no real religions, gods or plain humans.
- An ending: there is no plan for the game to have a final goal or ending.
