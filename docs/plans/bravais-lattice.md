# Plan: the Bravais lattice as a constraint on the player's creation

Status: proposed 2026-12-12, not implemented. Nothing of it is in the readme, the rule
documents or `StartDemo`. It is a proposal for part three of the creation of
[player-start.md](player-start.md), and answers its open item "The crystal structures of
the source as a picture of a character type".

## What was asked

On 2026-12-12 the user asked to bring the proposal "The Bravais Lattice as a Character
Creation Constraint" of the character creation project into this repo, fitted to it. The
source is outside this repo: `bravais-lattice-character-creation.md` of the repository
`charactorcreation`, dated 2026-12-12. It builds on the section "Visual representation and
Imposed Restrictions" of that project's readme, which names the Bravais lattices as a
candidate picture of character types. The gem names come from its note
`bravais-lattices-real-crystals.md`, and its folder `images/` holds photos of the gems;
neither is copied here.

This plan keeps the idea and the numbers of the source, and changes what the domain
names otherwise:

| The source says | Here |
|---|---|
| Attribute | Ability (`Ability`, section 10 of [society-generation.md](../society-generation.md)) |
| The groups Body, Mind, Bearing, with Attunement in Bearing | `AbilityGroup`: Attunement is of the mind, so the groups have 4, 4 and 2 abilities |
| Value | Conviction (`Conviction`), −50 to 50 as in the source |
| Profession | Vocation (`Vocation`) |
| Skill | Skill (`Skill`, section 12 of [society-generation.md](../society-generation.md)). The start demo sells a rank for 1 cp: the row "Skill" is the cp spent there |
| Hometown, family | Found by the game and kept mostly secret (player-start.md, decisions 2 and 3) |
| Faction | The faction of the home household (`Household.Faction`): the player does not choose it |
| Faith | Nothing yet: it waits for the belief system |
| Region | Kingdom |
| Stress, opinion, needs, drift of facets and convictions | Played data, phase 2: not in the domain |

A section without a document is a section of
[society-generation.md](../society-generation.md).

![The 14 Bravais lattices](bravais-lattice-pics/Bravais-lattices.png)

## The idea in short

Every person, the player or not, has one of the 14 Bravais lattices. The lattice costs no
creation points (cp). It decides how the points may be spent:

- The three **edges** of the unit cell hold the abilities.
- The three **angles** hold the facets.
- The **centring**, the extra points of the lattice, holds what the person is tied to:
  its home, a conviction, or its family, faction and faith.

A lattice of high symmetry is a tight set of rules that pays back in steadiness and trust.
One of low symmetry is nearly free and pays back nothing but the freedom. The player
chooses where on that scale to build.

What makes it more than a list of classes comes from crystallography: 7 lattice systems
times 4 centrings would give 28 combinations, and only 14 exist. The other 14 break the
symmetry of their own system, or are a smaller cell of a lattice already on the list. The
game keeps the same rule, so some builds are impossible for a reason the player can see
and learn.

## Why a lattice fits the stats

Section 10 keeps apart what a person can do (abilities), how it tends to act (facets) and
what it believes (convictions). A unit cell has the same split: three lengths and three
angles, six numbers of two kinds. The centring adds a third kind, which fits what is
neither ability nor facet: the household, its faction, a belief and the hometown.

The same 14 lattices can describe the player and every person of the world, so a lattice is
a constraint on the player's creation and a way to read any other person (see "Other
persons").

## The unit cell as a sheet

### The edges: the abilities

Each edge is one group of abilities (`AbilityGroup`):

| Edge | Abilities |
|---|---|
| Body | Might, Agility, Dexterity, Endurance |
| Mind | Magic, Wits, Attunement, Insight |
| Bearing | Presence, Beauty |

The **length of an edge** is the cp the player spends on it: every cp of an ability step in
the group, and the cp of the vocation when its main ability is in the group. The race, the
sex, the life stage, the draw of section 10 and the +1 Presence of a color that is not of
the race do not count, so the lattice holds what the player chooses and not what the world
gives.

The player decides which group sits on which edge (a, b, c). That only matters where the
lattice singles one edge out.

### The angles: the facets

Each angle lies between two edges and holds the cluster of facets that bridges their
groups. The clusters take all ten facets of `Facet`:

| Angle between | Cluster | Facets |
|---|---|---|
| Body and Mind | Nerve | Boldness, Temper, Discipline |
| Mind and Bearing | Tongue | Honesty, Curiosity, Seriousness |
| Body and Bearing | Heart | Greed, Compassion, Sociability, Decency |

The **lean** of a cluster is the largest distance from 50 among its facets: a facet at 80
or at 20 gives a lean of 30. The lean stands in for the distance of the angle from 90°:

- **Right angle (90°)**: a lean of 15 or less. Every facet of the cluster is between 35 and
  65.
- **Oblique angle**: any lean. The cluster is free.
- **120° (hexagonal only)**: a lean of exactly 30. The furthest facet of the cluster is at
  20 or at 80.

The game gives the facets (player-start.md, "The generated stats"), so the player's set
facets would be rounded to steps of 5 when it adjusts them, and equal leans can be checked
exactly. The draw of section 10 is not changed: only the player's sheet is in steps.

### The centring: the anchors

A primitive cell has points at its corners only. A centred cell has more, and each extra
point is an **anchor**: something outside the person's own stats that it is tied to. An
anchor always gives a boon and an obligation.

| Centring | Extra points | Anchor | Boon | Obligation | Needs |
|---|---|---|---|---|---|
| P, primitive | none | None: self-made | none | none | nothing |
| C, base-centred | one pair of faces | **Home**: the hometown and the estate of the household | A better opinion in the home kingdom, one wealth level free | Stress that rises the longer the estate is lost, barred or neglected | A reason with a known family and an estate |
| I, body-centred | the center | **Conviction**: one conviction at 40 or more, or at −40 or less | Half the stress when the person acts on it, a resistance to arguments against it | Double the stress when it acts against it | nothing |
| F, face-centred | all six faces | **Three ties**: the household, its faction and a faith | A better opinion and one contact in each | Each of the three can call on the person, and their enemies are its enemies | A reason with a known family, a household with a faction, and a faith |

The points of a cell (P 1, C 2, I 2, F 4) are the person and its anchors.

The boons and the obligations are played data: the opinion, the stress and the calls of a
tie do not exist yet. Only the free wealth level is a step of the creation today
(`Costs.WealthStep`).

## The seven systems as sets of rules

An equality is enforced. An inequality is not, as in crystallography, where a ≠ b only
means "need not be equal". When a build happens to meet a lattice of more symmetry, the
game offers it.

| System | Rule of the edges | Rule of the angles | Free parameters | The person |
|---|---|---|---|---|
| Cubic | All three equal | All three clusters square | 1 | Balanced: as much in Body, Mind and Bearing, no marked traits |
| Tetragonal | Two equal, the third free | All three square | 2 | The specialist: one edge longer or shorter than an even base, a moderate temper |
| Orthorhombic | All free | All three square | 3 | Any spread of ability, an even temper |
| Hexagonal | Two equal, the third free | The cluster between the two equal edges leans exactly 30, the other two square | 2 | One fixed, strong quirk on an even base |
| Rhombohedral | All three equal | All three clusters lean as much, more than 15 | 2 | Balanced in ability, slanted the same way all through |
| Monoclinic | All free | Two clusters square, one free | 4 | Free ability, one side of the temper allowed to run wild |
| Triclinic | All free | All free | 6 | No rules: the creation as it is without the lattice |

"Free parameters" is the real number of free lattice parameters of each system. It is used
again under "What symmetry pays".

## The 14 lattices

Each lattice has the mineral of the source as its name in the game, so a player says "a
Garnet" and never "body-centred cubic".

| # | Pearson | Gem | System | Anchors | The person |
|---|---|---|---|---|---|
| 1 | aP | Kyanite | Triclinic | none | Unbound: no rules, no ties, no boons |
| 2 | mP | Azurite | Monoclinic | none | Even-tempered on two sides, wild on one, on its own |
| 3 | mC | Orthoclase | Monoclinic | Home | The same, with a place that holds it |
| 4 | oP | Topaz | Orthorhombic | none | Uneven talents, a steady temper, self-made |
| 5 | oC | Gallium | Orthorhombic | Home | Steady, and rooted in an estate |
| 6 | oI | Hemimorphite | Orthorhombic | Conviction | Steady, and driven by one belief |
| 7 | oF | Sulfur | Orthorhombic | Three ties | Steady, and bound on every side |
| 8 | tP | Cassiterite | Tetragonal | none | The pure specialist |
| 9 | tI | Zircon | Tetragonal | Conviction | The specialist with a cause |
| 10 | hR | Calcite | Rhombohedral | none | Balanced talents, one slant all through |
| 11 | hP | Beryl | Hexagonal | none | An even base with one fixed quirk |
| 12 | cP | Pyrite | Cubic | none | Perfectly balanced and answerable to no one |
| 13 | cI | Garnet | Cubic | Conviction | Perfectly balanced around one belief |
| 14 | cF | Halite | Cubic | Three ties | Perfectly balanced and woven into its society: the tightest build |

## Why only 14: the missing combinations

When the player picks a system and a centring that do not exist together, the game shows
what the combination is and offers that instead:

| Attempt | What it is | In the world |
|---|---|---|
| Cubic + Home (C) | Tetragonal P | A home singles out one direction: a person rooted in one place is no longer the same in every direction |
| Tetragonal + Home (C) | Tetragonal P, a smaller cell | The home sits on the edge that is already special, so it adds nothing |
| Tetragonal + Three ties (F) | Tetragonal I | For a specialist, ties on every side fall together into one conviction |
| Monoclinic + Conviction (I) or Three ties (F) | Monoclinic C | A person that leans can hold one anchor only, and it reads as Home |
| Hexagonal, Rhombohedral or Triclinic + any anchor | The same lattice, primitive | Such a person cannot be anchored at the creation |

The first row is the one players will meet most, and the one to teach on the screen: a
perfectly balanced person cannot also be a homebody.

## The reasons to be adventuring

The lattice is picked in part three of the creation, after the home is found. The reasons
of `StartDemo` (`Reason`) already say whether the family is known and what became of the
estate:

- **No known family**: `amnesia`, `orphan`, `stolen` and `runaway`. Home and Three ties are
  closed, so Orthoclase, Gallium, Sulfur and Halite are not on offer. Ten lattices remain.
- **A damaged estate**: `exile` (barred), `debt` (mortgaged), `razed` (destroyed) and
  `usurped` (seized) may still take Home. The anchor starts with its obligation already
  on, which gives the reason weight from the first day.
- **No claim**: `landless` has a family and no estate of its own. Whether it may take Home
  is open.
- **A belief**: `pilgrimage` and `curse` fit Conviction.

## What symmetry pays

Three numbers come from the system. All three are real counts of crystallography.

| System | Symmetry operations | Mirror planes | Free parameters |
|---|---|---|---|
| Cubic | 48 | 9 | 1 |
| Hexagonal | 24 | 7 | 2 |
| Tetragonal | 16 | 5 | 2 |
| Rhombohedral | 12 | 3 | 2 |
| Orthorhombic | 8 | 3 | 3 |
| Monoclinic | 4 | 1 | 4 |
| Triclinic | 2 | 0 | 6 |

- **Composure**, from the symmetry operations. It raises the two thresholds of stress of
  the source (−1 on checks above 70, a break above 90). Draft: Cubic +8, Hexagonal +6,
  Tetragonal +5, Rhombohedral +4, Orthorhombic +3, Monoclinic +1, Triclinic 0.
- **Legibility**, from the mirror planes. Strangers trust what they can read: the opinion
  of a stranger starts higher by the count. The cost: the person is easy to read, so others
  have a bonus to read it and its own lies a penalty (draft: mirrors ÷ 3, rounded down). A
  Kyanite is the reverse: a wary welcome and a good liar.
- **Pliancy**, from the free parameters. Facets and convictions drift in play at (free
  parameters ÷ 6) of the normal rate. A Cubic person changes at a sixth of the speed of a
  Triclinic one: a boon for a player who wants to keep the person it built, a cost for one
  who wants the game to reshape it.

All three act on played data: stress, opinion, the checks of reading and lying, and the
drift. None of them exists yet.

## After the creation: strain and change

Real crystals change lattice under heat and pressure (tin, sulfur and polonium do). So does
a person, in play:

- **Strain.** Play can push a person out of its lattice: a facet drifts out of the square
  range, a gain in an ability breaks an equality of the edges, an anchor is lost. Each
  breach adds strain, and strain adds to stress.
- **Breaking down.** A break of stress while strained changes the phase: the person drops
  to the lattice of most symmetry that fits its stats, loses the boons of the old one, and
  those who knew it remember that it has changed.
- **Annealing up.** A lattice of more symmetry needs its rules met and then a deliberate
  act: a long rest, a rite at a temple, a time of training. A goal for a player who started
  free and wants the boons.
- **Anchors change too.** Buying an estate, joining a faction or taking a vow adds an
  anchor in play, under the same rule of 14. A Pyrite that settles on an estate becomes a
  Cassiterite.

The changes follow the real relations between the symmetries of the systems:

```mermaid
graph TD
    Cubic --> Tetragonal
    Cubic --> Rhombohedral
    Hexagonal --> Rhombohedral
    Hexagonal --> Orthorhombic
    Tetragonal --> Orthorhombic
    Orthorhombic --> Monoclinic
    Rhombohedral --> Monoclinic
    Monoclinic --> Triclinic
```

## A worked example

A young male dwarf smith, exiled, built as a **Zircon** (tetragonal, Conviction). The
costs are those of `Costs` in `StartDemo`. The smith trains Might and Dexterity, both of
the body. The exile takes two levels off the wealth of the household, and he buys one back.

| Spend | cp | Edge |
|---|---|---|
| Race: Dwarf (classic) | 2 | |
| Sex: male | 1 | |
| Life stage: Young | 1 | |
| Vocation: Smith (main ability Might) | 1 | Body |
| Might +2 | 2 | Body |
| Wits +1 | 1 | Mind |
| Presence +1 | 1 | Bearing |
| Wealth +1 | 1 | |
| **Total** | **10** | Body 3, Mind 1, Bearing 1 |

- **The edges:** Mind and Bearing are equal at 1, and the Body stands alone at 3. The rule
  of the tetragonal system holds.
- **The angles:** all three clusters are square, so every facet is between 35 and 65. He
  is a moderate man.
- **The anchor:** Conviction. Tradition at 45, which suits a dwarf banished from the hall
  he believes in. His household's leaning in it is part of what the game gives him.

Two things he cannot do show the constraint at work:

- **Buy Might +1 instead of Presence +1.** The edges are Body 4, Mind 1, Bearing 0, no two
  are equal, and the game offers a **Hemimorphite** (orthorhombic, Conviction), with less
  Composure and Legibility.
- **Set Temper to 85.** Nerve is no longer square. The nearest lattice that allows it is
  monoclinic, which cannot hold a Conviction, so he gives the anchor up or reads it as
  Home: his estate is barred, so he may, and he becomes an **Orthoclase** with its
  obligation already on.

## Other persons

The source proposes to draw a lattice for a person from weights by settlement, profession
and faction, and then to draw its stats inside the lattice. Here the stats of every person
are drawn by section 10, and a new draw would change every world (`PeopleTests`). The
proposal here is the other way round:

- **The lattice of a person is read off its stats**, not drawn: the lattice of most
  symmetry that its stats fit. That draws nothing and moves no hash. It needs a length of
  the edges for a person that spent no cp: see "Open".
- **A household could give its anchors**: Home where it has an estate, Three ties where it
  has a faction and a faith, Conviction where a person holds one at 40 or more. That
  needs the estate and the faith, which do not exist.
- **A settlement then has a character** that can be counted: a guild town heavy in Halite
  and Sulfur, a frontier camp of Kyanite and Azurite. Whether the draw of section 10 gives
  such spreads is to be measured before any rule leans on it.
- **Reading people.** A check of Insight shows the gem of a person, and the player infers
  the rest: a Halite merchant is moderate in everything and has a family, a faction and a
  faith to be used as leverage. A Garnet priest will not be argued out of its belief.
- **Speech.** The lattice is a short hint of tone for the voice of a person: measured for
  high symmetry, erratic for low. It only colors the phrasing.

## Pictures

- The sheet shows the unit cell itself: the edges drawn to their lengths, the angles
  skewed by the leans of the clusters, the anchors as points of light at the center or on
  the faces. A breach shows as a crack before it is confirmed.
- The gem appears in the frame of the portrait, and could be a charge in the coat of arms
  of the household when the emblems are generated (see
  [research/heraldry-coat-of-arms-generation.md](../research/heraldry-coat-of-arms-generation.md)).
- If the lattices become a list of the reference data, each needs its icon in `Icons` by
  the rules of the set, and no icon may show the same object as another: the crystal
  resource and the gem names are to be checked against `Icons/index.html` first.

## How this covers the axes the source suggested

| Suggestion | Used here as |
|---|---|
| Crystal system | The rules of the edges and the angles |
| Simple, body-, face- and base-centred | The anchors |
| Number of right angles | Number of clusters of facets held to moderate values |
| Number of equal sides | Number of edges that must match |
| Number of mirror planes | Legibility |
| Number of lattice axes | Folded into Composure (all symmetry operations) and Pliancy (free parameters) |

## Open

1. **The groups.** `AbilityGroup` gives 4, 4 and 2 abilities, where the source had 4, 3
   and 3. With lengths in cp the size of a group matters less, but the Bearing is a short
   edge to lengthen with two abilities. The clusters of facets are a first draft as well.
2. **What counts on an edge.** The vocation counts on the group of its main ability here.
   The source counted skills. The skills are built since 2026-12-14 and cost 1 cp a rank
   (skills.md, "The player"), and no edge counts them yet. The +1 Presence of a color not of the race does
   not count.
3. **Short edges.** With 10 cp, of which race, sex and age take 3 to 6, the edges are small
   numbers, and the cubic rule is easy to meet with 0/0/0 or 1/1/1. If that is too easy,
   measure the edges in grown abilities instead.
4. **The edges of other persons.** A person of the world spent no cp. Its edges could be
   its grown abilities less what the rule gives before the draw (average, race and sex), or
   that plus one for the group of the main ability of its vocation.
5. **Home against the secret.** The home is found by the game and kept mostly secret
   (player-start.md, decision 3). An anchor Home with a better opinion in the home kingdom
   tells the player where it comes from, unless the boon is felt and not shown.
6. **The faction and the faith of Three ties.** The faction is the household's, given and
   not chosen. The faith waits for the belief system: until then Three ties is out, or is
   the household and its faction only.
7. **Landless and Home.** It has a family and no estate.
8. **Race affinity.** Each race could have native lattices, and another could cost 1 cp,
   as a color not of the race does. Two native lattices for each of the 28 races would give
   each lattice exactly four races. The source would not rank the seven human races on a
   ladder of symmetry, and section 10 gives a human race no leaning in a facet.
9. **Convictions.** Only the anchor Conviction reads them. The angles could hold clusters
   of convictions beside the facets, at the cost of a busier screen.
10. **Pick first or name after.** Here the player picks the lattice and then builds inside
    it. The other way is to build freely and have the game name the lattice at the end:
    less of a constraint, easier to understand.
11. **Names.** Gallium is a metal among minerals and may want a better name in the game.
