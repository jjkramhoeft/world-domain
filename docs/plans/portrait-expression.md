# Plan: a facial expression in the portrait, from three facets

Status: implemented 2026-12-17, as society-generation.md section 9, "The expression". The
user said to build it as recommended: the nine points of "To decide" were built as
recommended, without a ruling on each. Where this plan and the rule document differ, the
rule document holds. The part "As built" at the end says what differs and what is left. The
numbers and the words are first values.

## What was asked

On 2026-12-17 the user asked that the text of the portrait of a person says its facial
expression (a smile and the like), driven by three facets: Compassion (cruel to kind),
Honesty (deceitful to candid) and Greed (generous to grasping).

## What is now

`PicturePrompt.Portrait` says nothing of the expression, so the image model picks one. The
text holds the style, the frame with the background, who the person is, its life stage, the
text of its race, its skin, eyes, hair and hairstyle, the outfit down to the shoulders and
the accessories a portrait shows (society-generation.md section 9, "What a portrait is drawn
from").

`PicturePrompt` reads a `Sitter`, and a `Sitter` holds no facet. `Sitter.Of(person)` makes
one from a person of the world. The start demo and the play demo make one by hand for the
player.

A facet is 0 to 100 with a mean of 50 and a standard deviation of 15 (section 10). A race
leans a facet by up to 20: the Widegaze and the Stillfaces have Honesty +20, the Dwarves, the
Brinefolk and the Lanternkin +15, the Hearthbloods Compassion +15, the Dwarves Greed +10,
the Orcs and the Noonfolk Greed −10.

Two races have a text that already fixes the face. The Stillfaces: "no smile, no frown, a
closed, level mouth". The Hoarkin: "calm and without expression" (`Race.cs` line 970; check
whether that line is its text for the portrait or its description).

## The rule proposed

Each facet moves one part of the face, so the three never say two things of the same part
and any mix of them can be written as one sentence. A kind and deceitful person smiles with
a sidelong look, with no table of mixes.

| Facet | Part | 20 and lower | 21 to 35 | 65 to 79 | 80 and higher |
|---|---|---|---|---|---|
| Compassion | The mouth | a cold sneer, one corner of the mouth curled | a hard, unsmiling mouth | a soft, gentle smile | a warm, kind smile that creases the cheeks |
| Honesty | The eyes | a sly sidelong look from narrowed eyes | a guarded look, the eyes turned slightly aside | a steady, direct gaze | wide, open eyes that look straight at the viewer |
| Greed | The brow | raised, open brows and an easy, unguarded face | a relaxed, smooth brow | a slightly furrowed, calculating brow | drawn brows and a tight jaw, a pinched, hungry face |

A facet from 36 to 64 says nothing. The sentence is "He has" or "She has" and the phrases
of the mouth, the eyes and the brow, in that order: "She has a soft, gentle smile and a
sly sidelong look from narrowed eyes." With all three facets in the middle it is "He has a
calm, neutral expression."

Expected, from the spread of a facet and before any measurement: a facet is mild for three
persons in ten and strong for one in twenty, and about two persons in three have at least
one phrase.

The sentence stands after the hairstyle and before the outfit. A full-body picture does not
say it (point 6).

## To decide

1. **A part of the face for each facet, or a table of the 27 mixes.** *Recommended*: a part
   for each, as above. It is 12 phrases against 27 sentences, and every mix has a text. A
   table would give better words for the eight mixes of three, which about one person in
   thirty has.

2. **Where a phrase starts.** *Recommended*: mild from 15 off the middle and strong from 30,
   as constants of `Portraits` beside the phrases, not in the Parameter Set: no generation
   rule reads them. Mild from 20 gives a phrase to under half of the persons.

3. **The facet as it is, or beside the lean of the race.** With the facet as it is, about
   six in ten of the Widegaze have the direct gaze and a quarter of them the wide eyes.
   *Recommended*: as it is. The facet says what the person is, the talk reads it the same
   way (`Speaker`), and a candid people may look candid. Measure the share per race before
   it is settled.

4. **Children.** *Recommended*: nobody under 5 in human years has the sentence at all, and
   from 5 to 17 a strong facet is said with its mild phrase. A sneering toddler is not
   wanted, and an infant has a facet only because every person has (section 10, open
   points).

5. **A race whose face does not move.** *Recommended*: a `Race` says whether its face shows
   an expression (true for all but the Stillfaces, and the Hoarkin if the line above is its
   portrait text), and a race that does not has no sentence. The other way is to leave it
   to the model, which then gets a blank face and a kind smile in one text.

6. **The full-body picture.** *Recommended*: not said again, like the colors and the hair:
   it is made from the portrait. Look at ten of them. If the face goes blank, add the
   sentence after the text of the race.

7. **The player.** *Recommended*: no sentence in the first cut. The player picks its looks
   before its sheet, so the portrait would be old after every change of a facet, and the
   start demo and the play demo would both have to hand the same three numbers to keep the
   stored portrait. Open for later.

8. **What the player may read off a face.** The play demo never shows a facet of a person.
   With this, the portrait of a person the player has met hints at three of them.
   *Recommended*: accept it. That is what a face is for, and it is a hint, not a number.

9. **Does a deceitful person look deceitful?** A liar who looks like one is a poor liar.
   *Recommended*: yes for now, as the user asked. The picture is a reading aid for the
   player. A later rule could let a skill hide the eyes of a liar.

## What changes

1. `Portraits/Expression.cs`: the rule. The phrases, the two limits, and
   `Expression.Of(sex, human age, race, compassion, honesty, greed)`, which gives the
   sentence or nothing.
2. `Sitter`: three optional numbers, Compassion, Honesty and Greed. `Sitter.Of(person)`
   takes them from the stats. A sitter without them has no sentence, so the player is as
   before.
3. `PicturePrompt.Portrait`: the sentence after the hairstyle.
4. `Race`, if point 5 is ruled as recommended: the property, false for the Stillfaces. It
   goes into section 2 and Appendix A of society-generation.md and into adding-a-race.md.
5. The command of `Portraits`: `--facets 80,50,20` on `prompt` and `portrait`, to make the
   same person with the same seed and another face. Only for trying the words.
6. society-generation.md section 9: "What a portrait is drawn from" names the expression,
   and the table of the phrases stands there. The table and `Expression` change together.
   Section 10 says under what reads a facet that the portrait does.
7. `PortraitTests`: the rule on every band without a world, the portrait of every person of
   a kingdom against the rule, nobody under 5 and no Stillface with the sentence, and no
   full-body text with it.
8. CLAUDE.md: the paragraph of `Portraits`.

No entity changes and no rule of the generator: no reference hash moves and the generator
version stays.

## What it costs

The text of every portrait of a person changes, so every stored portrait is old and is made
again when it is next asked for with its button, and its full-body picture after it. The
pictures of the coats, the places and the player are not touched.

## To measure and to look at

- On the 25 kingdoms around (0, 0) of the default seed: the share of persons with each
  phrase, with none and with three, as a whole and per race.
- By eye, with `--facets` on one seed: the 12 phrases one by one on a Midlander, and the
  strong ones on an Orc, a Catfolk and a Dwarf. A muzzle or tusks may not carry a smile.
- Whether the sentence is drawn at all where it stands. If not, try it right after the age
  and the sex.
- Whether "a pinched, hungry face" with "a warm, kind smile" gives a usable picture. If
  not, the brow phrases lose their words about the whole face.

## As built

Built on 2026-12-17 as recommended in all nine points. The rule is `Portraits/Expression.cs`
and society-generation.md section 9, "The expression".

**What differs from the plan:**

- Both the Stillfaces and the Hoarkin have `ShowsExpression` false: the line of the Hoarkin
  is its text for the portrait.
- `Expression.Of` takes no sex: it gives what follows "He has", and `PicturePrompt` writes
  the pronoun.
- A portrait made with `--facets` is not the portrait of the person: it is kept under a name
  of its own (`try-<i>-<j>-<household>-<slot>-<the three numbers>`), with the same seed for
  every three numbers, so two of them differ by their text alone.
- Section 10 of society-generation.md was not changed: it has no part on what reads a
  facet. Section 9 and section 2 say it.
- `ExpressionMeasures` (in `PortraitTests.cs`) writes the measurement with
  `EXPRESSION_MEASURE=1`.

**Measured** on the 25 kingdoms around (0, 0) of the default seed, 46,683 persons. 10.3 %
have no sentence (under 5, a Hoarkin or a Stillface). Of the others:

| Neutral | One phrase | Two | Three |
|---|---|---|---|
| 25.6 % | 44.2 % | 25.3 % | 4.8 % |

| Facet | Far below | Below | Above | Far above |
|---|---|---|---|---|
| Compassion | 1.9 % | 15.3 % | 16.2 % | 1.9 % |
| Honesty | 1.4 % | 12.8 % | 19.6 % | 3.9 % |
| Greed | 2.5 % | 16.3 % | 15.4 % | 2.0 % |

Three persons in four have a phrase, a little more than the two in three expected: a facet
exactly 15 off the middle counts, and the races that lean a facet add to it. Among the human races every phrase is close to the same share. A race that
leans a facet shows it, as point 3 said it would:

| Race | Lean | Its side of the facet | The other side |
|---|---|---|---|
| Widegaze | Honesty +20 | 64.7 % (25.8 % strong) | 0.4 % |
| Lanternkin | Honesty +15 | 54.1 % | 3.1 % |
| Brinefolk | Honesty +15 | 53.3 % | 1.8 % |
| Dwarves | Honesty +15 | 51.6 % | 2.4 % |
| Dwarves | Greed +10 | 40.7 % | 5.5 % |
| Elves, Catfolk, Orcs | Honesty +10 | 38 to 40 % | 5 % |
| Hearthbloods | Compassion +15 | 52.7 % | 1.2 % |
| Amberbloods, Twofold | Compassion +10 | 38 to 39 % | 4 to 5 % |
| Noonfolk, Orcs | Greed −10 | 41.1 % and 38.5 % | 6 % |

A Dwarf is neutral in one case of six, a human in more than one of four. Whether that is
too much of one face in a Dwarf town is for the user to say: reading the facet beside the
lean of the race (point 3) would even it out.

**Tried on pictures** on 2026-12-17, at the user's word: 43 portraits with `--facets`, of a
Northman of 52, a Midlander woman of 44, an Orc, a Catfolk woman and a Dwarf, each person
with one picture seed, so two pictures of it differ by the sentence alone. A portrait takes
6 seconds.

The first words of the table above were made one by one on the Northman. The four of the
mouth were drawn as written, and so were the sly look and the wide eyes. Seven were written
again:

| Phrase | As proposed | What it drew | Now |
|---|---|---|---|
| Compassion, 20 and lower | a cold sneer, one corner of the mouth curled | a scowl with a level mouth | a contemptuous sneer, the upper lip curled on one side |
| Honesty, 21 to 35 | a guarded look, the eyes turned slightly aside | the neutral face | a guarded look, the eyes a little narrowed |
| Honesty, 65 to 79 | a steady, direct gaze | the neutral face | an open, frank look, the clear eyes meeting the viewer |
| Greed, 20 and lower | raised, open brows and an easy, unguarded face | a worried face | high, relaxed brows and an open, easy, good-humoured face |
| Greed, 21 to 35 | a relaxed, smooth brow | the neutral face | a smooth, untroubled brow |
| Greed, 65 to 79 | a slightly furrowed, calculating brow | a tense frown | one eyebrow raised in an appraising look |
| Greed, 80 and higher | drawn brows and a tight jaw, a pinched, hungry face | an angry face | low, drawn brows and a tight jaw, a hard, covetous face |

"A wary look, the eyes glancing to one side" was tried for the mild Honesty and drew more
than the strong phrase does, with the head turned: left out.

What the pictures show with the words as they are now:

- The model draws the sentence where it stands, after the hairstyle. It need not move.
- It is drawn on every one of the five. The tusks of an Orc carry a smile and a scowl, and
  the Catfolk and the Dwarf are as clear as the humans. The person stays the same person.
- The mouth leads. A smile is the clearest of all, in two grades, and the warm one shows
  teeth where the eyes are wide too.
- Beside a smile the eyes and the brow are hardly seen: kind and sly is a smile with at most
  a small turn of the eyes, and kind and grasping is a smile. So the mix of a smile with the
  covetous face gives a usable picture, and the greed is not in it.
- The sneer, the sly look and the covetous face all draw a scowl. A cruel person and a
  grasping one look much the same: the picture tells a kind person from a hard one well, and
  the three facets apart poorly. One raised eyebrow is the one phrase of Greed that is its
  own.
- All three at their worst is close to a caricature on the Midlander woman. That is fewer
  than one person in a thousand.
- The open frank look, the untroubled brow and the guarded look are still close to the
  neutral face. They do no harm.

**What is left:**

- Telling Greed from Compassion in a picture. A brow does not carry it. A table of mixes
  (point 1) would not help: the words are drawn, they just draw the same face.
- Whether the full-body picture keeps the face of its portrait (point 6): none was made.
- A child of 5 to 17 was not tried.
- Every stored portrait of a person is old now and is made again when it is asked for with
  its button, and its full-body picture after it.
- The player has no expression (point 7).
