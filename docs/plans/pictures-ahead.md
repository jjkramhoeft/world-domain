# Pictures ahead of time

Status: implemented on 2026-12-19 in the play demo. The numbers are first values. The points under "To measure" are open. The start demo has had an Ahead of its own since the same day, built on this one, which makes the pictures of places the play demo will want first: see [start-demo-changes.md](start-demo-changes.md). Since the same day a full-body picture follows the portrait of the person the player has open (not those of the important persons, by the user's ruling), and the full-body picture of the player comes right after the place: see [sheet-pictures.md](sheet-pictures.md), which gives the list below with them.

## Why

In the play demo a picture was made only when its button was pressed, and the player then waited for ComfyUI. The pictures the player is likely to want next can be made while it reads and decides: the picture of the place it stands at, those of the hamlets one step away, and the portraits of the important persons near it.

A long queue of pictures would make the wait worse: a picture nobody wants any more would stand before one that is wanted, and the words of a talk come from the same machine. So there is no queue.

## What the user ruled on (2026-12-19)

- **Important persons** are those of a vocation that meets the public, those who do business, the heads of the households of a faction, and the heads of the richest households.
- **Nearby** is the settlement the player is at, then the nearest settlements it has seen or heard of. A settlement the player knows nothing of is not read.
- **A picture in flight is interrupted** when the player asks for a line of a talk or presses a button of a picture.
- **The place the player stands at is made by itself**, first of all. This ends "looking asks nothing of ComfyUI" for the play demo. The map demo keeps it. The start demo kept it until its own Ahead ([start-demo-changes.md](start-demo-changes.md)).

## The rule

### No queue

One picture is in flight at most. Each time, the host is asked for the picture that is wanted most from where the player is then (`PlayHost.Wish`), and nothing else is held. A step therefore aims the next picture at the new place at once, and at most one picture is ever made for a place the player has left. When nothing is wanted, the worker waits until the player acts (a load, a step, a meeting).

### What is wanted, in order

1. The place the player is at.
2. The portrait of the person the player has open: the one it met last at this place. Not ruled on: it is the picture the player is looking at.
3. The hamlets one step away (`Steps.From`): those of the kingdom the player is in before those of another, by road before without, then by the hours of the step.
4. The portraits of the important persons of the settlement the player is at, at most 8 (`PortraitsHere`).
5. The portraits of the important persons of the 2 nearest settlements the player knows of (`SettlementsNear`), within 12 hamlets (`NearHamlets`), at most 4 each (`PortraitsNear`).

That is at most about 25 pictures for a place. With the full-body pictures of [sheet-pictures.md](sheet-pictures.md) it is two more: that of the player and that of the open person.

### Who is important

`PlayHost.Important` gives a person a point for each of: a vocation that meets the public (`Rules.MeetsThePublic`), doing business (`Business.Does`), being the head of a household of a faction, one more where that faction rules, and being the head of one of the 3 richest households of the settlement (`RichestHouseholds`). The most points first, then by household and slot. Nobody under `Rules.TalksFromAge`, and nobody with no point. No draw. It is a rule of the view, as the order of the list of persons is: it says only whose portrait is made ahead.

### Nothing leaks

A picture made ahead is a file. The views show the picture of a place only where the player is, and a portrait only of a person it has met, as before.

### The worker

`Ahead` (`PlayDemo/Ahead.cs`) is a background service of the host.

- Before it sends a picture that must be made, it reads the queue of ComfyUI and waits while anything is in it: it never stands behind the work of another demo.
- `Ahead.YieldAsync` is the player coming first: it cancels the picture in flight, waits until the worker has let go, and holds the worker off until the request is done and 3 seconds more (`Ahead.Quiet`: a talk comes in runs). `/api/ask` takes it where a voice words the answer, and the picture requests where they make a picture: since [sheet-pictures.md](sheet-pictures.md) five of them, with the two full-body pictures.
- Where ComfyUI does not answer or lacks what a workflow needs, nothing is tried for a minute (`Ahead.Away`), and `/api/ahead` says why. A picture that fails otherwise is not wished again while the host runs.
- `PICTURES_AHEAD=false` turns it off: the play demo is then as it was.

### What changed outside the play demo

- `ComfyClient` takes a workflow off ComfyUI when the wait for it is given up or runs out (`DropAsync`): out of the queue where it waits, interrupted where it runs. It reads the queue first and names its own prompt, so the work of somebody else is not interrupted. This holds for every caller.
- `PictureStore` finds a stored picture without waiting for the one that is being made: only a picture that must be made waits its turn. Before, a look at a stored picture waited behind a picture in flight. A new picture is written beside its file and moved into place, so a picture is never read half written.

### The page

Where the picture of the place or the portrait of the open person is not stored, the page asks `/api/ahead` every two seconds whether it is still to come, shows that it is being made, and fetches it once it is there. The buttons stay for another picture, and for making one where nothing is made ahead. The page waits for the full-body picture of the open person and of the player in the same way, and the button "Another portrait" is gone ([sheet-pictures.md](sheet-pictures.md)).

## To measure

- A hamlet across a border, and a known settlement of another kingdom, need that kingdom Peopled for the text of the picture. That takes seconds inside the lock of the host and holds one more kingdom. Those wishes come late for that reason. If it is felt in play, leave them out until the player is in that kingdom.
- The text model of the talk and the image model share one machine. If ComfyUI swaps the two, the first line after a picture may be slower than before, also with the interrupt. `Ahead.Quiet` is the number to set.
- How long a picture takes decides whether 25 pictures for a place are too many to ever be done. The five numbers of `PlayHost` are the ones to set.
- Whether the order is right in a town: the hamlets one step away come before the portraits, as the user ruled, though a player in a town may meet somebody before it leaves.
