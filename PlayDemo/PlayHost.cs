using System.Diagnostics;
using System.Text.Json;
using Icons;
using model;
using Play;
using Portraits;
using WorldGenerator;
using WorldGenerator.People;

namespace PlayDemo;

/// <summary>A picture that is wanted before it is asked for: its file, what it shows, and how it is made.</summary>
public sealed record Wish(string File, string Label, Func<PictureStore, CancellationToken, Task> Make);

/// <summary>
/// Holds the one world and the one playthrough of the demo, and shows them. The world is not
/// thread-safe, so every use is serialised. The rules are those of <c>Play</c>: the host loads a
/// save, asks for the place and the steps, takes a step, writes the save after every action, and
/// evicts the kingdoms the player has left behind.
/// </summary>
public sealed class PlayHost(PlaythroughStore store)
{
    /// <summary>Past this many kingdoms held, the host evicts those that were read longest ago.</summary>
    public const int MaxHeldKingdoms = 400;
    /// <summary>The kingdoms an eviction keeps: those around the player, and the rings their stages asked for.</summary>
    public const int KeptKingdoms = 250;

    public static readonly JsonSerializerOptions Json = new()
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly object _gate = new();

    /// <summary>
    /// A view as it is now, written out. Every view is frozen before the host lets go of the
    /// world: a list that is only read when the answer is written would read the world and the
    /// playthrough after that, beside whatever the next request does to them.
    /// </summary>
    private static object Frozen(object view) => JsonSerializer.SerializeToElement(view, Json);
    private World? _world;
    private PlayMap? _map;
    private Playthrough? _playthrough;
    private string? _warning;
    private double _lastSeconds;
    // The person the player has open: the one it met last at the place it is at.
    private PersonId? _open;

    /// <summary>The player has acted, or another save is loaded: what is wanted of the pictures may have changed.</summary>
    public event Action? Acted;

    /// <summary>The icons of the lists and every glyph by its group and its id: the page shows one beside the word it stands for.</summary>
    public static object Icons() => new
    {
        Races = Race.All.ToDictionary(r => r.Id, r => IconSet.Svg(r)),
        Biomes = Biome.All.ToDictionary(b => b.Id, b => IconSet.Svg(b)),
        Resources = Resource.All.ToDictionary(r => r.Id, r => IconSet.Svg(r)),
        Abilities = Ability.All.ToDictionary(a => a.Id, a => IconSet.Svg(a)),
        // The house of every race, as it stands in the skyline of a settlement.
        Houses = Race.All.ToDictionary(r => r.Id, Skyline.HouseOf),
        // The weave of every race, for the woven band of a settlement (docs/plans/sheet-elements.md).
        Weaves = Race.All.ToDictionary(r => r.Id, Weaves.Of),
        Glyphs = IconSet.GlyphFiles.GroupBy(g => g.Group).ToDictionary(g => g.Key, g => g.ToDictionary(x => x.Id, x => IconSet.Glyph(x.Group, x.Id))),
    };

    public object Saves() => new
    {
        store.Folder,
        Loaded = _playthrough?.Name,
        Saves = store.List().Select(s => new { s.Name, s.Player, s.Race, s.Seed, s.Day, HourOfDay = Clock.HourOfDay(s.Hour), s.Written, s.Error }),
    };

    /// <summary>
    /// Loads a save. Where the host holds no world, or a world of another seed or of other
    /// pictures, it makes the world of the save. A save of another generator version loads with
    /// a warning: the world it was played in may have been another.
    /// </summary>
    public object? Load(string name)
    {
        lock (_gate)
        {
            var playthrough = store.Load(name);
            var foundation = playthrough.Foundation;
            if (_world is null || foundation != FoundationRef.Of(_world.Foundation) with { GeneratorVersion = foundation.GeneratorVersion })
                _world = World.Create(foundation.Seed, imageStyle: foundation.ImageStyle, imageBackground: foundation.ImageBackground);
            // The map is that of one playthrough: its tiles are kept by what that player knows.
            _map = new PlayMap(_world);
            _warning = foundation.FitOf(_world.Foundation) switch
            {
                WorldFit.Same => null,
                WorldFit.OtherVersion => $"This save was made with version {foundation.GeneratorVersion} of the generator, and this is version {_world.Foundation.GeneratorVersion}: the world may have changed under it.",
                _ => throw new SaveException($"The save is of the world '{foundation.Seed}', which could not be made."),
            };
            _playthrough = playthrough;
            _open = null;
            Acted?.Invoke();
            return Frozen(ViewOf(playthrough, _world, null));
        }
    }

    /// <summary>The game as it stands. Null before a save is loaded.</summary>
    public object? View()
    {
        lock (_gate) return _playthrough is { } playthrough && _world is { } world ? Frozen(ViewOf(playthrough, world, null)) : null;
    }

    /// <summary>
    /// A step to a neighbouring hamlet: the action, the save, and the eviction of the kingdoms
    /// left behind. Null before a save is loaded.
    /// </summary>
    public object? Step(int i, int j)
    {
        lock (_gate)
        {
            if (_playthrough is not { } playthrough || _world is not { } world) return null;
            var taken = Steps.Take(playthrough, world, new HamletId(i, j));
            store.Save(playthrough);
            if (world.HeldCount > MaxHeldKingdoms) world.EvictOldest(KeptKingdoms);
            world.Trim();
            _open = null;
            Acted?.Invoke();
            return Frozen(ViewOf(playthrough, world, taken));
        }
    }

    /// <summary>
    /// A survey of the land where the player stands (docs/plans/map-explored.md): the action and
    /// the save. Null before a save is loaded.
    /// </summary>
    public object? Survey()
    {
        lock (_gate)
        {
            if (_playthrough is not { } playthrough || _world is not { } world) return null;
            Play.Survey.Take(playthrough, world);
            store.Save(playthrough);
            Acted?.Invoke();
            return Frozen(ViewOf(playthrough, world, null));
        }
    }

    // ───────────────────────── The persons ─────────────────────────

    /// <summary>
    /// The work of a person as the player knows it (docs/plans/talk-covers.md): the cover of a
    /// hidden trade until the person has confided, with an id of its own that is no vocation and
    /// has no glyph, else its vocation. Every view of a person of the world reads it.
    /// </summary>
    private static (string? Id, string? Name, bool Covered) WorkOf(Person person, Playthrough playthrough) =>
        Covers.Of(person.Vocation) is { } cover && !Covers.Confided(person, playthrough.Memories.Of(person.Id))
            ? ("cover-" + cover.Name, char.ToUpperInvariant(cover.Name[0]) + cover.Name[1..], true)
            : (person.Vocation?.Id, person.Vocation?.Name, false);

    /// <summary>
    /// Everybody of the settlement the player is at (docs/plans/first-play.md, point 7): the
    /// persons it has met first, then those of the vocations that meet the public, then the rest
    /// by their households. The order is a matter of the view. Null where nobody lives.
    /// </summary>
    public object? Persons(PictureStore pictures)
    {
        lock (_gate)
        {
            if (_playthrough is not { } playthrough || _world is not { } world) return null;
            var place = Place.Of(world, playthrough.Position);
            if (place.Settlement is null) return null;
            var known = playthrough.Knowledge.Persons;
            var seed = world.Foundation.Seed.Text;
            var households = place.Kingdom.Households.Where(h => h.Settlement == place.Settlement.Id).ToList();
            return Frozen(new
            {
                Households = households.Select(h => new { h.Slot, h.Surname, Wealth = h.Wealth.Name, Size = h.Persons.Count }),
                Persons = households.SelectMany(h => h.Persons.Select(p => new
                    {
                        Household = h.Slot, p.Slot, p.Name, Race = p.Race.Id, Sex = p.Sex.Id, p.Age,
                        Vocation = WorkOf(p, playthrough).Id, VocationName = WorkOf(p, playthrough).Name, Role = p.Role.Id, RoleName = p.Role.Name,
                        Met = Met(known, p.Id), Heard = known.ContainsKey(p.Id) && !Met(known, p.Id), Public = Rules.MeetsThePublic(p.Vocation),
                        // Whether its portrait is stored, made ahead or asked for: the list marks it beside the meeting.
                        Portrait = File.Exists(pictures.FileOf(seed, p.Id, PictureKind.Portrait)),
                        // What a person the player has met thinks of it: its level, which names its glyph, with its words. Nothing for one it has not met.
                        Regard = Met(known, p.Id) ? RegardView(Regards.Of(playthrough, place.Kingdom, h, p).Level) : null,
                    }))
                    .OrderBy(p => p.Met ? 0 : p.Public ? 1 : 2).ThenBy(p => p.Household).ThenBy(p => p.Slot),
            });
        }
    }

    /// <summary>
    /// The player meets a person of the settlement it is at: what it sees of it and of its
    /// household. The first meeting is an action, and the save is written. Null before a save is loaded.
    /// </summary>
    public object? Meet(int household, int slot)
    {
        lock (_gate)
        {
            if (_playthrough is not { } playthrough || _world is not { } world) return null;
            var id = new PersonId(playthrough.Position.Kingdom, household, slot);
            var first = Meetings.Meet(playthrough, world, id);
            // Saved every time: a meeting that is no action still moves the last hour of the memory.
            store.Save(playthrough);
            var place = Place.Of(world, playthrough.Position);
            var home = place.Kingdom.Households[household];
            var person = home.Persons[slot];
            var met = playthrough.Knowledge.Persons[id];
            _open = id;
            Acted?.Invoke();
            return Frozen(new
            {
                First = first, MetDay = Clock.DayOf(met.Hour),
                Person = new
                {
                    Household = household, Slot = slot, person.Name, Race = new { person.Race.Id, person.Race.Name }, Sex = person.Sex.Name, person.Age,
                    Stage = LifeStage.Of(person.HumanAge).Name,
                    // A person of a hidden trade shows its cover until it has confided: no description and no grade of the trade.
                    Vocation = WorkOf(person, playthrough) is { Id: { } workId } work ? new { Id = workId, work.Name, Description = work.Covered ? null : person.Vocation!.Description } : null,
                    Grade = WorkOf(person, playthrough).Covered ? null : person.Grade?.Name,
                    Role = new { person.Role.Id, person.Role.Name },
                    // What one sees of a person: its build and its looks. Its abilities, its facets and its skills do not show.
                    person.Stats?.HeightCm, person.Stats?.WeightKg, Growth = StatsRules.GrowthAt(person.HumanAge),
                    Skin = person.Looks?.SkinColor?.Name, Eyes = person.Looks?.EyeColor?.Name, Hair = person.Looks?.HairColor?.Name,
                    Hairstyle = person.Looks?.Hairstyle?.Name, Outfit = person.Looks?.OutfitDescription,
                    Accessories = person.Looks?.Accessories.Select(a => a.Name) ?? [],
                    // The cloth and the colors of the person as a drawing, for the words above.
                    Swatches = Swatches.Of(person.Looks),
                },
                Home = new
                {
                    home.Surname, Wealth = new { home.Wealth.Name, home.Wealth.Description }, Race = home.Race.Name,
                    Members = home.Persons.Select(p => new
                    {
                        p.Slot, p.Name, p.Age, Role = p.Role.Id, RoleName = p.Role.Name, Vocation = WorkOf(p, playthrough).Id, VocationName = WorkOf(p, playthrough).Name,
                        Met = Met(playthrough.Knowledge.Persons, p.Id),
                        // What is left of the lifespan of its race, as a share: nothing in the world says when a person dies.
                        p.Race.Lifespan, Left = Math.Round(Math.Max(0, 1 - (double)p.Age / p.Race.Lifespan), 3),
                        // How tall it is, only where the player has met it.
                        Body = Met(playthrough.Knowledge.Persons, p.Id) && p.Stats is { } stats
                            ? new { stats.HeightCm, stats.WeightKg, Growth = StatsRules.GrowthAt(p.HumanAge) } : null,
                    }),
                },
                // What the player can ask the person about now, what the person thinks of the player, and what was said before.
                Talk = TalkView(playthrough, world, person),
                Said = store.SaidBy(playthrough.Name, id).Select(said => SaidView(said)),
                Known = KnownView(_world, playthrough.Knowledge),
                Clock = new { playthrough.Hour, Day = Clock.DayOf(playthrough.Hour), HourOfDay = Clock.HourOfDay(playthrough.Hour), playthrough.Actions },
            });
        }
    }

    /// <summary>A level of regard as a view shows it: the id of its glyph in the group "Regards", its name and its words.</summary>
    private static object RegardView(RegardLevel level) =>
        new { Glyph = level.ToString().ToLowerInvariant(), Name = level.ToString(), Words = Regard.Words(level) };

    /// <summary>Whether the player has met a person: one it has only heard of is not met.</summary>
    private static bool Met(IReadOnlyDictionary<PersonId, Learned> known, PersonId id) =>
        known.TryGetValue(id, out var learned) && learned.Familiarity >= Familiarity.Seen;

    /// <summary>
    /// The talk with a person as it stands (docs/plans/talk-rework.md): whether it talks at all,
    /// what it thinks of the player as the word of its level with the number and where the next level starts, the topics it
    /// offers, open or closed with the reason, and on how many days they have met.
    /// </summary>
    private static object TalkView(Playthrough playthrough, World world, Person person)
    {
        var memory = playthrough.Memories.Of(person.Id);
        var kingdom = world.Advance(person.Id.Kingdom, KingdomStage.Peopled);
        var value = Regards.Of(playthrough, kingdom, kingdom.Households[person.Household.Slot], person);
        var regard = value.Level;
        return new
        {
            CanTalk = person.HumanAge >= Rules.TalksFromAge,
            Regard = new
            {
                Id = regard.ToString(), Glyph = regard.ToString().ToLowerInvariant(), Words = Regard.Words(regard), value.Value,
                Next = regard == RegardLevel.Trusting ? null : (int?)Regard.From(regard + 1),
            },
            Introduced = memory?.Introduced is not null,
            Visits = memory?.Visits ?? 0,
            Topics = Talks.Offered(playthrough, world, person).Select(o => new
            {
                o.Topic.Id, o.Topic.Name, o.Topic.Question, o.Open, State = o.State.ToString(), Asked = memory?.Asked(o.Topic) ?? false,
            }).ToList(),
        };
    }

    private static object SaidView(Said said) => new
    {
        Day = Clock.DayOf(said.Hour), said.Topic, Question = Topic.FromId(said.Topic)?.Question ?? said.Topic,
        Result = said.Result.ToString(), said.Lines, said.By,
        // The facts of the rule, where a model worded the lines.
        Facts = said.Told,
    };

    /// <summary>
    /// The player asks a person of the settlement it is at about a topic (docs/plans/first-play.md,
    /// "What a person tells is a rule" and "The LLM"). The rule decides the facts and the
    /// knowledge gains them, and the save is written. Then the facts are put into the words of
    /// the person, where a voice is given and ComfyUI is there: the host has let go of the world
    /// by then, so the game does not wait on the model. What was said is kept beside the save
    /// where the asking was an action: the words of the person, or the facts where there are none.
    /// A topic that is not open is refused: nothing is kept of that. Null before a save is loaded.
    /// </summary>
    /// <param name="voice">Who words the facts. Null for the plain lines.</param>
    /// <exception cref="ArgumentException">There is no such topic.</exception>
    public async Task<object?> AskAsync(int household, int slot, string topicId, Voices.Voice? voice, CancellationToken stop)
    {
        Playthrough playthrough;
        Told told;
        Said said;
        Voices.Speaker? speaker = null;
        Func<int, uint> seedOf;
        bool more, explored;
        lock (_gate)
        {
            if (_playthrough is not { } held || _world is not { } world) return null;
            playthrough = held;
            var topic = Topic.FromId(topicId) ?? throw new ArgumentException($"There is no topic '{topicId}'.");
            var id = new PersonId(playthrough.Position.Kingdom, household, slot);
            // A person who knows its county explores it for the player, and with it the land they both stand on.
            var wasExplored = Explored(playthrough.Knowledge, playthrough.Position.Hamlet);
            told = Talks.Ask(playthrough, world, id, topic);
            explored = !wasExplored && Explored(playthrough.Knowledge, playthrough.Position.Hamlet);
            said = new Said(id, playthrough.Hour, topic.Id, told.Result, told.Lines);
            store.Save(playthrough);
            // The words follow from the playthrough and the action, so the same asking gives the same words.
            var (seed, action) = (playthrough.Seed, playthrough.Actions);
            seedOf = attempt => Draws.SeedOf(seed, Draws.LinePurpose, action, attempt);
            var memory = playthrough.Memories.Of(id)!;
            more = memory.ToldOf(topic) > 1;
            if (voice is not null && told is { Result: TalkResult.Told, Acted: true })
            {
                var place = Place.Of(world, playthrough.Position);
                var home = place.Kingdom.Households[household];
                var person = home.Persons[slot];
                // How it speaks: by what it thinks of the player, whom it names once it has said who it is itself, and in as many words as it tells in.
                speaker = Voices.Speaker.Of(person, home, place.Settlement!, place.Kingdom) with
                {
                    Regard = Regards.Of(playthrough, place.Kingdom, home, person).Level,
                    Asker = topic == Topic.Introduction ? null : playthrough.Creation.Player.GivenName,
                    MetBefore = memory.Visits > 1,
                    Detail = Talks.DetailOf(person, topic),
                    // What it said to the player before, in its own words: it stays with what it made up there.
                    Before = store.SaidBy(playthrough.Name, id).Where(s => s.By != Said.Facts).TakeLast(Voices.Speaker.MostBefore).SelectMany(s => s.Lines).ToList(),
                };
                // A person of a hidden trade speaks as its cover until it has confided, so that a worded line cannot give the trade away.
                if (Covers.Of(person.Vocation) is { } cover && !Covers.Confided(person, memory))
                    speaker = speaker with { Vocation = null, Grade = null, Cover = cover.Name };
            }
        }

        // Only an answer with facts goes to the model: that a person knows nothing, or has no more, is said by the rule.
        string? why = null;
        if (speaker is not null && voice is not null)
        {
            var worded = await voice.SayAsync(speaker, told.Topic.Question, told.Lines, seedOf, more, stop);
            if (worded is not null) said = said with { Lines = [worded.Line], By = worded.By, Told = told.Lines };
            else why = voice.Why;
        }

        lock (_gate)
        {
            if (told.Acted && told.Result != TalkResult.Refused) store.Keep(playthrough, said);
            // What the person offers now: the introduction opens the other topics, and it may think better of the player than before.
            var here = _world is not null && ReferenceEquals(_playthrough, playthrough) ? Place.Of(_world, playthrough.Position) : null;
            var talk = here is not null
                ? TalkView(playthrough, _world!, here.Kingdom.Households[household].Persons[slot]) : null;
            return Frozen(new
            {
                Said = SaidView(said), told.More, told.Acted, Talk = talk,
                // Why the answer is in plain lines though a voice was asked for.
                NoVoice = why,
                Known = KnownView(_world, playthrough.Knowledge),
                Clock = new { playthrough.Hour, Day = Clock.DayOf(playthrough.Hour), HourOfDay = Clock.HourOfDay(playthrough.Hour), playthrough.Actions },
                // The map is drawn again when the player has learned something it shows.
                Version = PlayMap.VersionOf(playthrough.Knowledge),
                // The place again where the asking has explored its land: the page shows what the land holds then.
                Place = explored && here is not null ? PlaceView(here, true, here: true) : null,
                Survey = explored && here is not null ? SurveyView(playthrough) : null,
            });
        }
    }

    // ───────────────────────── The pictures ─────────────────────────

    /// <summary>The place the player is at, as its picture is made: the hamlet, what it is and the text. Null before a save is loaded.</summary>
    public (Foundation Foundation, HamletId Hamlet, string Label, string Prompt)? PlacePicture()
    {
        lock (_gate)
            return _playthrough is { } playthrough && _world is { } world ? PlacePictureOf(world, playthrough.Position) : null;
    }

    /// <summary>A place as its picture is made. Its kingdom is taken to Peopled: the text says how many households its settlement has.</summary>
    private static (Foundation Foundation, HamletId Hamlet, string Label, string Prompt) PlacePictureOf(World world, Position at)
    {
        var place = Place.Of(world, at);
        int? households = place.Settlement is { } s ? place.Kingdom.Households.Count(h => h.Settlement == s.Id) : null;
        var label = $"{place.Settlement?.Name ?? place.Hamlet.Biome?.Name ?? "Land"}, {place.Kingdom.Name} ({place.Hamlet.Id})";
        return (world.Foundation, place.Hamlet.Id, label, PlacePrompt.Place(place.Hamlet, place.County, place.Settlement, households, place.Wonder, world.Foundation));
    }

    // ───────────────────────── The pictures ahead ─────────────────────────

    /// <summary>How many portraits of the settlement the player is at are made ahead. A first value.</summary>
    public const int PortraitsHere = 8;
    /// <summary>How many settlements near the player get portraits ahead, beside the one it is at. A first value.</summary>
    public const int SettlementsNear = 2;
    /// <summary>How many portraits of a settlement near the player are made ahead. A first value.</summary>
    public const int PortraitsNear = 4;
    /// <summary>How far a settlement near the player is, in hamlets. A first value.</summary>
    public const double NearHamlets = 12;
    /// <summary>The heads of this many of the richest households of a settlement are important. A first value.</summary>
    public const int RichestHouseholds = 3;

    /// <summary>
    /// The picture that is wanted most now and that <paramref name="skip"/> does not name
    /// (docs/plans/pictures-ahead.md): the place the player is at, the full-body picture of the
    /// player where its portrait is stored, the portrait of the person it has open, the hamlets
    /// one step away, the important persons of the settlement it is at, and those of the
    /// nearest settlements it knows of. Only the portrait of the person the player has open is
    /// followed by its full-body picture (docs/plans/sheet-pictures.md): that of an important
    /// person waits until the player opens it. Null where nothing is wanted, and
    /// before a save is loaded. The list is not kept: it is made again for every picture, from
    /// where the player is then.
    /// </summary>
    /// <param name="skip">The file of a picture that is not wanted: one that was made or found, or that failed.</param>
    public Wish? Wish(PictureStore pictures, Func<string, bool> skip)
    {
        lock (_gate)
        {
            if (_playthrough is not { } playthrough || _world is not { } world) return null;
            // Read to its first wish inside the lock: what comes after it is not made, and a kingdom it would read is not advanced.
            return Wishes(playthrough, world, pictures).FirstOrDefault(w => !skip(w.File));
        }
    }

    /// <summary>
    /// The files of the pictures the page waits for: that of the place the player is at, the
    /// portrait and the full-body picture of the person it has open, where it has one, and the
    /// full-body picture of the player, where its portrait is stored.
    /// </summary>
    public (string Place, string? Open, string? OpenFull, string? PlayerFull)? Shown(PictureStore pictures)
    {
        lock (_gate)
        {
            if (_playthrough is not { } playthrough || _world is not { } world) return null;
            var seed = world.Foundation.Seed.Text;
            return (pictures.PlaceFileOf(seed, playthrough.Position.Hamlet),
                _open is { } open ? pictures.FileOf(seed, open, PictureKind.Portrait) : null,
                _open is { } full ? pictures.FileOf(seed, full, PictureKind.FullBody) : null,
                File.Exists(pictures.FileOfSitter(seed, playthrough.Name, PictureKind.Portrait)) ? pictures.FileOfSitter(seed, playthrough.Name, PictureKind.FullBody) : null);
        }
    }

    private IEnumerable<Wish> Wishes(Playthrough playthrough, World world, PictureStore pictures)
    {
        var foundation = world.Foundation;
        var seed = foundation.Seed.Text;
        var at = playthrough.Position;
        Wish PlaceWish(Position of)
        {
            var p = PlacePictureOf(world, of);
            return new Wish(pictures.PlaceFileOf(seed, of.Hamlet), p.Label, (store, stop) => store.PlaceAsync(p.Foundation, p.Hamlet, p.Label, p.Prompt, stop: stop));
        }
        Wish PortraitWish(Person person) => new(pictures.FileOf(seed, person.Id, PictureKind.Portrait), $"{person.Name} ({person.Id})",
            async (store, stop) => await store.GetAsync(foundation, person, PictureKind.Portrait, stop: stop));
        // Made from the portrait, right after it: the next wish, not a second picture in flight.
        Wish FullBodyWish(Person person) => new(pictures.FileOf(seed, person.Id, PictureKind.FullBody), $"{person.Name} ({person.Id}), full body",
            async (store, stop) => await store.GetAsync(foundation, person, PictureKind.FullBody, stop: stop));

        yield return PlaceWish(at);

        // The full-body picture of the player, from the portrait the start demo stored: the portrait itself is never made ahead.
        if (File.Exists(pictures.FileOfSitter(seed, playthrough.Name, PictureKind.Portrait)))
        {
            var (_, name, label, sitter) = PlayerPictureOf(playthrough, world);
            yield return new Wish(pictures.FileOfSitter(seed, name, PictureKind.FullBody), $"{label}, full body",
                async (store, stop) => await store.FullBodyOfAsync(foundation, name, label, sitter, true, stop));
        }

        var here = Place.Of(world, at);
        if (_open is { } open && here.Persons.FirstOrDefault(p => p.Id == open) is { } opened)
        {
            yield return PortraitWish(opened);
            yield return FullBodyWish(opened);
        }

        // The hamlets one step away: by road first, then the nearest in hours, and those of another kingdom last.
        foreach (var step in Steps.From(world, at).OrderBy(s => s.To.Kingdom == at.Kingdom ? 0 : 1).ThenBy(s => s.Road ? 0 : 1).ThenBy(s => s.Hours))
            yield return PlaceWish(step.To);

        // Only the portrait of a person the player has not opened: its full-body picture waits until the player talks to it.
        if (here.Settlement is { } settlement)
            foreach (var person in Important(here.Kingdom, settlement).Take(PortraitsHere))
                yield return PortraitWish(person);

        // The nearest settlements the player has seen or heard of. A settlement it knows nothing of is not read.
        var far = NearHamlets * world.Cells.HamletSize;
        var near = playthrough.Knowledge.Settlements.Keys
            // A save of another generator version can name a settlement this world does not have: it is passed over.
            .Select(id => world.Advance(id.Kingdom, KingdomStage.Settled).Settlements.FirstOrDefault(s => s.Id == id))
            .Where(s => s is not null && s.Hamlet != at.Hamlet)
            .Select(s => (Settlement: s!,Distance: world.Cells.HamletShapeOf(s.Hamlet.Coord).Site.DistanceTo(here.Hamlet.Site)))
            .Where(s => s.Distance <= far)
            .OrderBy(s => s.Distance).ThenBy(s => s.Settlement.Id.Kingdom.Coord.I).ThenBy(s => s.Settlement.Id.Kingdom.Coord.J).ThenBy(s => s.Settlement.Slot)
            .Take(SettlementsNear).Select(s => s.Settlement).ToList();
        foreach (var other in near)
            foreach (var person in Important(world.Advance(other.Id.Kingdom, KingdomStage.Peopled), other).Take(PortraitsNear))
                yield return PortraitWish(person);
    }

    /// <summary>
    /// The important persons of a settlement, the most important first: a point for a vocation
    /// that meets the public, one for doing business, one for the head of a household of a
    /// faction and one more where the faction rules, and one for the head of one of the richest
    /// households. Nobody too young to talk. A rule of the view, with no draw: it only says
    /// whose portrait is made ahead.
    /// </summary>
    private static IEnumerable<Person> Important(Kingdom kingdom, Settlement settlement)
    {
        var households = kingdom.Households.Where(h => h.Settlement == settlement.Id).ToList();
        var richest = households.OrderByDescending(h => h.Wealth.Index).ThenBy(h => h.Slot).Take(RichestHouseholds).Select(h => h.Id).ToHashSet();
        var ruling = kingdom.Ruling?.Id;
        return households
            .SelectMany(h => h.Persons.Where(p => p.HumanAge >= Rules.TalksFromAge).Select(p =>
            {
                var head = p.Slot == 0;
                var points = (Rules.MeetsThePublic(p.Vocation) ? 1 : 0) + (Business.Does(p) ? 1 : 0)
                    + (head && h.Faction is not null ? 1 : 0) + (head && h.Faction is { } f && f == ruling ? 1 : 0)
                    + (head && richest.Contains(h.Id) ? 1 : 0);
                return (Person: p, Points: points, Household: h.Slot);
            }))
            .Where(p => p.Points > 0)
            .OrderByDescending(p => p.Points).ThenBy(p => p.Household).ThenBy(p => p.Person.Slot)
            .Select(p => p.Person);
    }

    /// <summary>A person the player has met in the settlement it is at, for its portrait and its full-body picture. Null for anybody else.</summary>
    public (Foundation Foundation, Person Person)? PersonPicture(int household, int slot)
    {
        lock (_gate)
        {
            if (_playthrough is not { } playthrough || _world is not { } world) return null;
            var id = new PersonId(playthrough.Position.Kingdom, household, slot);
            if (!Met(playthrough.Knowledge.Persons, id)) return null;
            return Place.Of(world, playthrough.Position).Persons.FirstOrDefault(p => p.Id == id) is { } person ? (world.Foundation, person) : null;
        }
    }

    /// <summary>
    /// The player as the sitter of its pictures, which are kept under the name of the playthrough:
    /// the portrait and the full-body picture made from it. Null before a save is loaded.
    /// </summary>
    public (Foundation Foundation, string Name, string Label, Sitter Sitter)? PlayerPicture()
    {
        lock (_gate)
            return _playthrough is { } playthrough && _world is { } world ? PlayerPictureOf(playthrough, world) : null;
    }

    private static (Foundation Foundation, string Name, string Label, Sitter Sitter) PlayerPictureOf(Playthrough playthrough, World world)
    {
        var p = playthrough.Creation.Player;
        var sitter = new Sitter(p.Race, p.Sex, p.HumanAge, p.Skin, p.Eyes, p.Hair, p.Hairstyle, p.Outfit?.DescriptionIn(p.MainColor, p.AccentColor, p.Fabric), p.Accessories);
        return (world.Foundation, playthrough.Name, $"{playthrough.Creation.Name} (the player of {playthrough.Name})", sitter);
    }

    // ───────────────────────── The map ─────────────────────────

    /// <summary>A tile of the map of what the player knows. Null before a save is loaded, or for a zoom level there is none of.</summary>
    public byte[]? Tile(int z, int x, int y)
    {
        lock (_gate)
            return _playthrough is { } playthrough && _map is { } map && z >= 0 && z < PlayMap.MetresPerPixel.Length ? map.Tile(playthrough.Knowledge, z, x, y) : null;
    }

    /// <summary>
    /// What the map writes and draws on the tiles: every settlement and wonder the player knows
    /// of, with its name, where it is and whether the player has seen it, the resources of every
    /// hamlet it has explored, and the marks: the places the player is after
    /// (docs/plans/map-veil.md, docs/plans/map-explored.md).
    /// </summary>
    public object? KnownPlaces()
    {
        lock (_gate)
        {
            if (_playthrough is not { } playthrough || _world is not { } world || _map is not { } map) return null;
            var known = playthrough.Knowledge;
            var kingdoms = new Dictionary<KingdomId, Kingdom>();
            Kingdom Of(KingdomId id) => kingdoms.TryGetValue(id, out var k) ? k : kingdoms[id] = world.Advance(id, KingdomStage.Settled);
            Hamlet HamletOf(HamletId id) => Of(new KingdomId(world.Cells.HamletShapeOf(id.Coord).Kingdom)).Hamlets.First(h => h.Id == id);
            return Frozen(new
            {
                Settlements = known.Settlements.Select(entry =>
                {
                    var settlement = Of(entry.Key.Kingdom).Settlements.First(s => s.Id == entry.Key);
                    var site = map.SiteOf(settlement.Hamlet);
                    return new { site.X, site.Y, settlement.Name, KindId = KindIdOf(settlement), Rank = settlement.Capital ? 0 : settlement.IsCity ? 1 : settlement.IsTown ? 2 : 3, Seen = entry.Value.Familiarity >= Familiarity.Seen };
                }),
                Wonders = known.Wonders.Select(entry =>
                {
                    var wonder = Of(entry.Key.Kingdom).Wonder!;
                    var site = map.SiteOf(wonder.Hamlet);
                    return new { site.X, site.Y, wonder.Type.Name, Seen = entry.Value.Familiarity >= Familiarity.Seen };
                }),
                // The three resources a hamlet the player has explored holds most of.
                Hamlets = known.Hamlets.Where(entry => entry.Value.Familiarity >= Familiarity.Explored).Select(entry =>
                {
                    var site = map.SiteOf(entry.Key);
                    return new { site.X, site.Y, Resources = HamletOf(entry.Key).Resources.Listed.OrderByDescending(r => r.Amount.Amount).Take(3).Select(r => r.Resource.Id) };
                }),
                Marks = MarksOf(playthrough, map, Of),
            });
        }
    }

    /// <summary>
    /// The marks of the map, each with its kind: today only "story", a place the story of the
    /// player is after and that it knows the place of, by its role and what it was told, never its
    /// secret. The kinds "quest" and "event" are for play to add here: they have no source yet,
    /// and the page has a mark ready for each.
    /// </summary>
    private static List<object> MarksOf(Playthrough playthrough, PlayMap map, Func<KingdomId, Kingdom> kingdomOf)
    {
        var marks = new List<object>();
        foreach (var part in playthrough.Creation.Story.After)
        {
            if (!part.PlaceKnown) continue;
            WorldPoint? site = part.Settlement is { } id ? map.SiteOf(kingdomOf(id.Kingdom).Settlements.First(s => s.Id == id).Hamlet) : part.Where;
            if (site is { } at) marks.Add(new { Kind = "story", part.Role, part.Known, at.X, at.Y });
        }
        return marks;
    }

    /// <summary>
    /// A look at a point of the map: what the player knows of the hamlet there. Nothing of the sea
    /// and of a hamlet it knows nothing of; of a hamlet it has heard of what it heard; and of a
    /// hamlet it has seen the place, as it was told at the start of play, with what it holds where
    /// the player has explored it.
    /// </summary>
    public object? Look(double x, double y)
    {
        lock (_gate)
        {
            if (_playthrough is not { } playthrough || _world is not { } world || _map is not { } map) return null;
            var cell = world.Cells.CellAt(x, y);
            var id = new HamletId(new HamletCellId(cell.Hamlet));
            if (cell.Ocean) return new { Known = "sea" };
            if (!playthrough.Knowledge.Hamlets.TryGetValue(id, out var learned)) return new { Known = "nothing" };
            var at = new Position(new KingdomId(cell.Kingdom), id);
            var site = map.SiteOf(id);
            var here = at == playthrough.Position;
            var step = here ? null : Steps.From(world, playthrough.Position).FirstOrDefault(s => s.To == at);
            var seen = learned.Familiarity >= Familiarity.Seen;
            return Frozen(new
            {
                Known = learned.Familiarity >= Familiarity.Explored ? "explored" : seen ? "seen" : "heardOf", Here = here, I = id.Coord.I, J = id.Coord.J, site.X, site.Y,
                Day = Clock.DayOf(learned.Hour),
                Heard = HeardView(world, at),
                Place = seen ? PlaceView(Place.Of(world, at), learned.Familiarity >= Familiarity.Explored, here) : null,
                Step = step is null ? null : new { step.Hours, step.Road, Km = Math.Round(step.Km, 1) },
            });
        }
    }

    /// <summary>What the player has heard of a hamlet: its biome, its ground, its settlement and its wonder.</summary>
    private static object HeardView(World world, Position at)
    {
        var kingdom = world.Advance(at.Kingdom, KingdomStage.Settled);
        var hamlet = kingdom.Hamlets.First(h => h.Id == at.Hamlet);
        var settlement = kingdom.Settlements.FirstOrDefault(s => s.Hamlet == hamlet.Id);
        return new
        {
            Kingdom = kingdom.Name,
            Biome = hamlet.Biome is { } biome ? new { biome.Id, biome.Name } : null,
            Elevation = kingdom.Counties.First(c => c.Id == hamlet.County).Elevation is { } elevation ? new { elevation.Id, elevation.Name } : null,
            Settlement = settlement is null ? null : new { settlement.Name, Kind = settlement.Capital ? "Capital" : settlement.Kind.Name, KindId = KindIdOf(settlement) },
            Wonder = kingdom.Wonder is { } wonder && wonder.Hamlet == hamlet.Id ? wonder.Type.Name : null,
        };
    }

    // ───────────────────────── The view ─────────────────────────

    private object ViewOf(Playthrough playthrough, World world, Step? taken)
    {
        var watch = Stopwatch.StartNew();
        var place = Place.Of(world, playthrough.Position);
        var steps = Steps.From(world, playthrough.Position);
        var view = new
        {
            playthrough.Name,
            World = new { playthrough.Foundation.Seed, Warning = _warning },
            Clock = new { playthrough.Hour, Day = Clock.DayOf(playthrough.Hour), HourOfDay = Clock.HourOfDay(playthrough.Hour), playthrough.Actions },
            Taken = taken is null ? null : new { taken.Hours, taken.Road, Km = Math.Round(taken.Km, 1) },
            Place = PlaceView(place, Explored(playthrough.Knowledge, place.Hamlet.Id), here: true),
            // A survey of the land here, where it is not explored (docs/plans/map-explored.md).
            Survey = SurveyView(playthrough),
            // The map: where the player is, the zoom levels, and a number that grows when the player learns something.
            Map = new
            {
                place.Hamlet.Site.X, place.Hamlet.Site.Y, PlayMap.TileSize, PlayMap.MetresPerPixel, Version = PlayMap.VersionOf(playthrough.Knowledge),
                HamletSize = world.Cells.HamletSize, Drawn = _map?.Drawn, Kept = _map?.Kept,
            },
            Steps = steps.Select(step => StepView(world, playthrough, place, step)),
            // The sites of the hamlets of the sea beside this one, for the way rose: an arrival hears of them.
            Sea = SeaBeside(world, place.Hamlet.Id),
            Known = KnownView(_world, playthrough.Knowledge),
            Player = PlayerView(playthrough.Creation),
            Stamps = StampsOf(playthrough.Knowledge, world),
            Held = world.HeldCount,
            Seconds = 0.0,
        };
        _lastSeconds = watch.Elapsed.TotalSeconds;
        return view with { Seconds = Math.Round(_lastSeconds, 2) };
    }

    private static IEnumerable<object> SeaBeside(World world, HamletId hamlet) =>
        world.Cells.HamletShapeOf(hamlet.Coord).Neighbours.Select(n => world.Cells.HamletShapeOf(n)).Where(n => n.Ocean).Select(n => new { n.Site.X, n.Site.Y });

    /// <summary>The skyline of the settlement the player is at (docs/plans/skyline-and-way-rose.md). Null before a save is loaded, and where nobody lives.</summary>
    public string? SkylineHere()
    {
        lock (_gate)
            return _playthrough is { } playthrough && _world is { } world ? Skyline.Of(Place.Of(world, playthrough.Position)) : null;
    }

    /// <summary>
    /// The cut through the ground of the hamlet the player is at (docs/plans/sheet-elements.md):
    /// what it holds where the player has explored it, and a dark section else. Null before a save is loaded.
    /// </summary>
    public string? GroundHere()
    {
        lock (_gate)
            return _playthrough is { } playthrough && _world is { } world
                ? GroundCut.Of(Place.Of(world, playthrough.Position), Explored(playthrough.Knowledge, playthrough.Position.Hamlet)) : null;
    }

    private static bool Explored(Knowledge known, HamletId hamlet) =>
        known.Hamlets.TryGetValue(hamlet, out var learned) && learned.Familiarity >= Familiarity.Explored;

    /// <summary>
    /// The travel stamps of the player (docs/plans/sheet-elements.md): the settlements and the
    /// wonders it has been to, the newest first, each with the day of the first visit. The hour is
    /// that of the settlement: exploring a hamlet writes a new hour on the hamlet.
    /// </summary>
    private static List<object> StampsOf(Knowledge known, World world)
    {
        // A save of another generator version can name what this world does not have: it is passed over.
        var settlements = known.Settlements.Where(entry => entry.Value.Familiarity >= Familiarity.Seen).Select(entry =>
        {
            var kingdom = world.Advance(entry.Key.Kingdom, KingdomStage.Settled);
            return kingdom.Settlements.FirstOrDefault(s => s.Id == entry.Key) is { } settlement
                ? (entry.Value.Hour, Stamp: (object)new { Id = entry.Key.ToString(), settlement.Name, Kingdom = kingdom.Name, KindId = KindIdOf(settlement), Day = Clock.DayOf(entry.Value.Hour) }) : default;
        });
        var wonders = known.Wonders.Where(entry => entry.Value.Familiarity >= Familiarity.Seen).Select(entry =>
        {
            var kingdom = world.Advance(entry.Key.Kingdom, KingdomStage.Settled);
            return kingdom.Wonder is { } wonder
                ? (entry.Value.Hour, Stamp: (object)new { Id = entry.Key.ToString(), wonder.Type.Name, Kingdom = kingdom.Name, KindId = "wonder", Day = Clock.DayOf(entry.Value.Hour) }) : default;
        });
        return settlements.Concat(wonders).Where(s => s.Stamp is not null).OrderByDescending(s => s.Hour).Select(s => s.Stamp).ToList();
    }

    private static string KindIdOf(Settlement settlement) => settlement.Capital ? "capital" : settlement.Kind.Id;

    /// <summary>The survey on offer where the player stands. Null where the land is explored already.</summary>
    private static object? SurveyView(Playthrough playthrough) => Play.Survey.CanTake(playthrough) ? new { Hours = Rules.SurveyHours } : null;

    /// <summary>
    /// A place as the player sees it: what the land holds only where the player has explored it, and the
    /// settlement with its persons only where the player is. A look at the map shows of a settlement what
    /// was heard: its land can be explored by being told of it, and the player may never have been there.
    /// </summary>
    private static object PlaceView(Place place, bool explored, bool here)
    {
        var (hamlet, settlement, wonder) = (place.Hamlet, place.Settlement, place.Wonder);
        return new
        {
            place.Text,
            Kingdom = place.Kingdom.Name,
            Elevation = place.County.Elevation is { } elevation ? new { elevation.Id, elevation.Name } : null,
            Biome = hamlet.Biome is { } biome ? new { biome.Id, biome.Name, biome.Description } : null,
            hamlet.IsCoastal,
            Flora = hamlet.Flora.Select(f => f.Name),
            Fauna = hamlet.Fauna.Select(f => f.Name),
            Explored = explored,
            Bedrock = explored && place.County.Bedrock is { } bedrock ? new { bedrock.Id, bedrock.Name } : null,
            Resources = explored ? hamlet.Resources.Listed.OrderByDescending(r => r.Amount.Amount)
                .Select(r => new { r.Resource.Id, r.Resource.Name, Variant = r.Amount.Variant, Amount = Math.Round(r.Amount.Amount, 2) }) : null,
            Settlement = settlement is null || !here ? null : new
            {
                settlement.Name, Kind = settlement.Capital ? "Capital" : settlement.Kind.Name, KindId = KindIdOf(settlement), settlement.Persons,
                Households = place.Kingdom.Households.Count(h => h.Settlement == settlement.Id),
                Races = settlement.Races.OrderByDescending(r => r.Persons).Select(r => new { r.Race.Id, r.Race.Name, r.Persons }),
                // The races of the households, the most first: whose houses stand in the skyline.
                Houses = place.Kingdom.Households.Where(h => h.Settlement == settlement.Id).GroupBy(h => h.Race)
                    .OrderByDescending(g => g.Count()).ThenBy(g => g.Key.Index).Select(g => new { g.Key.Id, g.Key.Name, Count = g.Count() }),
                // The trades that do business here with how many sell in each, the most first. No hidden trade does business.
                Trades = place.Persons.Where(Business.Does).GroupBy(p => p.Vocation!).OrderByDescending(g => g.Count()).ThenBy(g => g.Key.Index)
                    .Select(g => new { g.Key.Id, g.Key.Name, Count = g.Count() }),
                Temples = settlement.Temples.Select(t => new { t.Name, Kind = t.Kind.Name, t.HolyPlace }),
            },
            Wonder = wonder is null ? null : new { wonder.Type.Name, Kind = wonder.Type.Kind.Name, wonder.Type.Description, wonder.Type.Lore },
        };
    }

    /// <summary>A step as the player sees it: what it has heard of the hamlet it leads to, the way there and what it costs.</summary>
    private static object StepView(World world, Playthrough playthrough, Place from, Step step)
    {
        var kingdom = world.Advance(step.To.Kingdom, KingdomStage.Settled);
        var hamlet = kingdom.Hamlets.First(h => h.Id == step.To.Hamlet);
        var settlement = kingdom.Settlements.FirstOrDefault(s => s.Hamlet == hamlet.Id);
        var county = kingdom.Counties.First(c => c.Id == hamlet.County);
        var learned = playthrough.Knowledge.Hamlets.GetValueOrDefault(step.To.Hamlet);
        return new
        {
            I = step.To.Hamlet.Coord.I, J = step.To.Hamlet.Coord.J, hamlet.Site.X, hamlet.Site.Y,
            step.Hours, step.Road, Km = Math.Round(step.Km, 1),
            Direction = Compass.Of(from.Hamlet.Site, hamlet.Site),
            Biome = hamlet.Biome is { } biome ? new { biome.Id, biome.Name } : null,
            Elevation = county.Elevation is { } elevation ? new { elevation.Id, elevation.Name } : null,
            Settlement = settlement is null ? null : new { settlement.Name, Kind = settlement.Capital ? "Capital" : settlement.Kind.Name, KindId = KindIdOf(settlement) },
            Wonder = kingdom.Wonder is { } wonder && wonder.Hamlet == hamlet.Id ? wonder.Type.Name : null,
            // Another kingdom than the one the player is in, by its name.
            Kingdom = kingdom.Id == from.Kingdom.Id ? null : kingdom.Name,
            Seen = learned.Familiarity >= Familiarity.Seen && playthrough.Knowledge.Hamlets.ContainsKey(step.To.Hamlet),
            SeenDay = learned.Familiarity >= Familiarity.Seen ? Clock.DayOf(learned.Hour) : (int?)null,
        };
    }

    /// <summary>How much the player knows of each kind. The hamlets are those of land: the sea beside an arrival is counted apart.</summary>
    private static object KnownView(World? world, Knowledge known)
    {
        static object Of<T>(IEnumerable<KeyValuePair<T, Learned>> of) => new
        {
            Explored = of.Count(l => l.Value.Familiarity == Familiarity.Explored),
            Seen = of.Count(l => l.Value.Familiarity >= Familiarity.Seen),
            HeardOf = of.Count(l => l.Value.Familiarity == Familiarity.HeardOf),
        };
        var land = known.Hamlets.Where(h => world is null || !world.Cells.HamletShapeOf(h.Key.Coord).Ocean).ToList();
        return new
        {
            known.Count,
            Kingdoms = Of(known.Kingdoms), Hamlets = Of(land), Sea = known.Hamlets.Count - land.Count, Settlements = Of(known.Settlements), Wonders = Of(known.Wonders),
            Routes = Of(known.Routes), Factions = Of(known.Factions), Persons = Of(known.Persons),
        };
    }

    private static object PlayerView(Creation creation)
    {
        var (player, sheet, story) = (creation.Player, creation.Sheet, creation.Story);
        return new
        {
            creation.Name,
            Race = new { player.Race.Id, player.Race.Name }, Sex = player.Sex.Name, player.Age, Stage = player.Stage.Name,
            // The height at its age: a young player is shorter than it will be.
            HeightCm = StatsRules.HeightAt(player.GrownHeightCm, player.HumanAge), WeightKg = StatsRules.WeightAt(player.GrownWeightKg, player.GrownHeightCm, player.HumanAge),
            Growth = StatsRules.GrowthAt(player.HumanAge),
            Vocation = sheet.Vocation is { } vocation ? new { vocation.Id, vocation.Name } : null,
            SecondVocation = sheet.SecondVocation is { } second ? new { second.Id, second.Name } : null,
            Grade = sheet.Grade?.Name,
            Wealth = player.Wealth.Name,
            Reason = new { player.Reason.Name, player.Reason.Text },
            Abilities = Ability.All.Select(a => new { a.Id, a.Name, Now = creation.AbilityOf(a) }),
            // The skills the player holds a rank in, and the locked ones it can try at 0.
            Skills = SkillGroup.All.Select(g => new
            {
                g.Name,
                Skills = Skill.All.Where(s => s.Group == g && sheet.Skills.ContainsKey(s.Id)).Select(s => new { s.Name, s.Locked, Rank = creation.RankOf(s) }),
            }).Where(g => g.Skills.Any()),
            story.Knows,
            After = story.After.Select(p => new { p.Role, p.Known }),
        };
    }
}
