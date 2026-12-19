# Pictures of the character sheet

Status: implemented on 2026-12-19, in the play demo only. It was built as recommended, without a ruling on each point. On the same day the user ruled against point 3: an important person gets only its portrait ahead, and its full-body picture waits until the player opens it (the fallback of point 3). The points under "To rule on" are open, and so is the measurement under "To measure".

## What the braindump asked

Three lines of "Play Demo Changes" in braindump.md:

- Show full-body portraits in the character sheet.
- Also make the full-body pictures ahead when the portraits are made.
- Remove the button "Another portrait" from the character sheet.

## How it was read

The play demo has two views with a portrait. The side panel "The player" shows the player, and it is the sheet of the player. The card of a person the player has met shows that person. Neither showed a full-body picture before.

A person of the world already had a full-body picture in the store: `PictureStore.GetAsync` makes it from the portrait, and makes the portrait first where it is missing. The player had none. The start demo stores the portrait of the player and copies it to `<playthrough>-portrait.png`, and the store could make no full-body picture of a `Sitter`.

The pictures ahead (docs/plans/pictures-ahead.md) make portraits of persons only, never of the player. A full-body picture made ahead for a person is of no use unless a view shows it. So "the character sheet" is read as both views: the sheet of the player and the card of a met person.

## To rule on

1. **What the character sheet is.** Built: both the sheet of the player and the card of a met person show the full-body picture and lose "Another portrait". The other reading is the sheet of the player only, and then the full-body pictures made ahead would only fill the store.
2. **The full-body picture beside the portrait or in its place.** Built: beside it. The portrait shows the face, and the full-body picture the outfit and the build. In the side panel the two stand side by side, each half the width; on the card of a person the full-body picture stands under the portrait.
3. **A full-body picture after every portrait made ahead.** First built as the braindump says: yes, right after each portrait. That is up to 8 here and 4 in each of 2 near settlements, so up to 32 pictures where there were 16. A fallback, if it is too slow: full-body pictures only for the person that is open and the settlement the player is at. The user ruled on 2026-12-19: only for the person that is open. The portraits of the important persons are made ahead, and the full-body picture of a person waits until the player talks to it.
4. **Where the full-body picture of the player stands among the wishes.** Built: right after the place, and only where the portrait of the player is stored. The portrait of the player is never made ahead: it comes from the start demo, with the roll the player chose.
5. **The seed of the full-body picture of the player.** Built: a new purpose, 0x7b06, one seed per world, and the file `<playthrough>-fullbody.png`. A new portrait copied by the start demo makes it old through the fingerprint the text file already holds.
6. **"Another portrait" and its parameters.** Built: the button is gone from both views. A full-body picture names its portrait by a fingerprint, so another portrait would make the full-body picture old and need a second, slower picture. "Make your portrait" and "Make the portrait" stay where no portrait is stored: they make a missing picture, not another one. "Another picture" of the place is no portrait and stays. `again` of `/api/person/portrait` is dropped, since nothing else of the play demo sent it (the map demo has its own endpoint). `roll` of `/api/player/portrait` stays: the page sends the roll it made last and never raises it.

## The rule

### What is wanted, in order

The list of pictures-ahead.md, with the full-body pictures:

1. The place the player is at.
2. The full-body picture of the player, where its portrait is stored.
3. The portrait of the person the player has open, then its full-body picture.
4. The hamlets one step away.
5. The portraits of the important persons of the settlement the player is at, with no full-body picture.
6. The same for the nearest settlements the player knows of.

There is still no queue. A full-body picture is one more wish: the host is asked for the one picture wanted most each time, and one picture is in flight at most.

### The store

`PictureStore` gains three members and changes none:

- `FileOfSitter`: the file of a picture of a sitter kept under a name, a portrait or a full-body picture.
- `FullBodyOfAsync`: the full-body picture of a sitter, made from its stored portrait with the seed purpose 0x7b06. It answers null where no portrait is stored: it never makes one.
- `StoredAsync`: the stored picture of a person, found without waiting and never made. A look at a full-body picture would otherwise wait behind the picture in flight, since `GetAsync` of a full-body picture always takes the one picture of the store.

## As built

- `PlayHost.Wishes` follows the portrait of the open person with a `FullBodyWish` of the same person (first every portrait, until the user's ruling on point 3), made by `GetAsync`, and adds the full-body picture of the player after the place. `PlayHost.Shown` also gives the file of the full-body picture of the open person and of the player. `PlayerPicture` keeps its answer; the sitter of the player is made in one place.
- The play demo has two new endpoints, `/api/person/fullbody` and `/api/player/fullbody`. Each finds the stored picture, and makes one only with `make=true`, after `Ahead.YieldAsync`. `/api/ahead` also says `OpenFull` and `PlayerFull`, and the page waits for them as it does for the portrait.
- Differs from the design: `/api/person/portrait` now finds a portrait with `StoredAsync` where it is only looked at. Before, a look at an old portrait made it again with no hold of the pictures ahead. Now a look answers no content for it, and "Make the portrait" or the pictures ahead make it.
- The full-body picture of the player can be made only once its portrait is stored: its button is disabled with a note until then. Where the player makes its portrait in the play demo, the page asks for the full-body picture next.
- The full-body picture of a met person can be made with its button even where no portrait is stored: the portrait is made first, and the page shows both.
- No test makes a picture. `PortraitTests` holds the full-body picture of a sitter without ComfyUI, beside the one it holds for a person: none where no portrait is stored and nothing is made, the file and the seed (0x7b06, not that of the portrait), a stored picture whose text names its portrait is found, and a new portrait, as the start demo copies one, makes it old.
- pictures-ahead.md points here for the full-body pictures. CLAUDE.md does not name them, the two endpoints or 0x7b06 yet: it is the user's file, and the text for it is proposed, not written.

## To measure

- How much later the far portraits come, now that a full-body picture follows the portrait of the open person. A full-body picture takes longer than a portrait.
