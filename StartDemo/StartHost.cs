using System.Diagnostics;
using System.Text.Json;
using Icons;
using Play;
using model;
using Portraits;
using WorldGenerator;
using WorldGenerator.Basics;
using WorldGenerator.Names;
using WorldGenerator.People;
using WorldGenerator.Rendering;

namespace StartDemo;

/// <summary>What the page sends of the first part of the creation: the ids of what the player has picked. Null where nothing is picked yet.</summary>
public sealed class Choices
{
    public string? Race { get; set; }
    public string? Sex { get; set; }
    /// <summary>The age in human years: it says the life stage. The buttons of the stages send it.</summary>
    public int? Age { get; set; }
    /// <summary>The age in the years of the race, from the slider. It holds while it is an age of the race in the life stage.</summary>
    public int? RaceAge { get; set; }
    public int? WeightKg { get; set; }
    public int? HeightCm { get; set; }
    public string? Reason { get; set; }
    /// <summary>The wealth of the player. Null for what its reason leaves it with.</summary>
    public string? Wealth { get; set; }
    public string? Skin { get; set; }
    public string? Eyes { get; set; }
    public string? Hair { get; set; }
    public string? Hairstyle { get; set; }
    public string? Outfit { get; set; }
    public string? MainColor { get; set; }
    public string? AccentColor { get; set; }
    public List<string> Accessories { get; set; } = [];
    public string? GivenName { get; set; }
    /// <summary>Which suggested given name: one more gives another.</summary>
    public int NameRoll { get; set; }
}

/// <summary>What the page sends of the sheet: what the player has moved of what the game gave it.</summary>
public sealed class SheetInput
{
    public string? Vocation { get; set; }
    /// <summary>Whether the player has picked its vocation, also where it picked none. Until then an adult has the one its age came with.</summary>
    public bool VocationPicked { get; set; }
    public string? SecondVocation { get; set; }
    /// <summary>The steps bought in each ability, by its id.</summary>
    public Dictionary<string, int> Bought { get; set; } = [];
    /// <summary>The facets the player has set, by id. One that is left out stays as generated.</summary>
    public Dictionary<string, int> Facets { get; set; } = [];
    public Dictionary<string, int> Convictions { get; set; } = [];
    /// <summary>The ranks bought in each skill, by its id.</summary>
    public Dictionary<string, int> Skills { get; set; } = [];
}

/// <summary>The progress of a find, read by the page while it runs.</summary>
public sealed class FindJob
{
    /// <summary>searching, second (the second search), done or failed.</summary>
    public volatile string Phase = "searching";
    public volatile int Planned, Holding, Ring;
    public volatile string? Warning, Error;
    public volatile HomeFound? Result;
    public double Seconds;
}

/// <summary>The home of the player, with everything the later steps read.</summary>
public sealed record HomeFound(
    Player Player, Candidate Home, Candidate? Next, AddedPerson? Parent, Story Story, IReadOnlyList<Kingdom> Searched,
    Kingdom Start, Settlement StartSettlement, int Planned, double Seconds);

/// <summary>A picture that is wanted ahead of time: the file it is kept in, what it is, and how it is made.</summary>
public sealed record Wish(string File, string Label, Func<PictureStore, CancellationToken, Task> Make);

/// <summary>
/// Holds the one world and the one player of the demo. The world is not thread-safe, so every use
/// is serialised. The player is kept in memory only, until "Begin" writes the first save of its playthrough.
/// Looking asks ComfyUI for pictures: once the player has left the first page, <see cref="Ahead"/>
/// makes the pictures of places the play demo will want (docs/plans/start-demo-changes.md).
/// </summary>
public sealed class StartHost
{
    /// <summary>How far out a find looks for kingdoms that hold a race, in rings of kingdoms around the center.</summary>
    public const int MaxRing = 8;
    /// <summary>The kingdoms of one search.</summary>
    public const int KingdomsPerSearch = 10;
    /// <summary>A height and a build are picked within this many spreads of the middle: where the draw of section 10 ends.</summary>
    public const double BodySpreads = 3;

    public static readonly JsonSerializerOptions Json = new()
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNameCaseInsensitive = true,
    };

    private readonly object _gate = new();
    private World _world = World.Create(Seed.DefaultText);
    private Player? _player;
    private FindJob? _job;
    private SheetInput _sheet = new();
    private Unlocked _unlocked = Unlocked.FirstPlaythrough;
    private (int Version, byte[] Png, MapView View)? _map;
    private int _version;
    // The playthrough that was begun last: Begin with the same creation saves it again and begins no other.
    private Playthrough? _begun;
    // Whether the player has left the first page with this world: the pictures ahead wait for it.
    private bool _chosen;

    /// <summary>Something the pictures ahead read has changed: the world was chosen, or a home was found.</summary>
    public event Action? Changed;

    /// <summary>Another world: a picture of the old one is wanted no more.</summary>
    public event Action? Replaced;

    private uint SeedValue => _world.Foundation.Seed.Value;
    private PeopleParameters People => _world.Parameters.People;

    /// <summary>What the player has unlocked in earlier playthroughs. Another set starts the player over; a new seed keeps it.</summary>
    public object Unlock(Unlocked unlocked)
    {
        lock (_gate)
        {
            _unlocked = unlocked.Held();
            (_player, _job, _sheet, _map) = (null, null, new(), null);
            return _unlocked;
        }
    }

    /// <summary>
    /// Another foundation: its seed, and the image style and the image background of its
    /// pictures, by their ids. An id that is not in its list gives the default. It discards the
    /// world and the player, also when only the style or the background is another.
    /// </summary>
    public void Replace(string seedText, string? imageStyle, string? imageBackground)
    {
        var world = World.Create(seedText, imageStyle: Pick(imageStyle, ImageStyle.All), imageBackground: Pick(imageBackground, ImageBackground.All));
        lock (_gate)
        {
            _world = world;
            (_player, _job, _sheet, _map) = (null, null, new(), null);
            _version++;
            _chosen = false;
        }
        Replaced?.Invoke();
        Changed?.Invoke();
    }

    /// <summary>The player has left the first page: the world is chosen, and its pictures can be made ahead.</summary>
    public void WorldChosen()
    {
        lock (_gate)
        {
            if (_chosen) return;
            _chosen = true;
        }
        Changed?.Invoke();
    }

    /// <summary>
    /// The player as the sitter of its portrait, with the foundation of its world. Null until
    /// the player has chosen who it is. The player is no person of the model: the picture is
    /// drawn from its choices.
    /// </summary>
    public (Foundation Foundation, Sitter Sitter, string Label)? PlayerSitter()
    {
        lock (_gate)
        {
            if (_player is not { } p) return null;
            var sitter = new Sitter(p.Race, p.Sex, p.HumanAge, p.Skin, p.Eyes, p.Hair, p.Hairstyle, p.Outfit?.DescriptionIn(p.MainColor, p.AccentColor, p.Fabric), p.Accessories);
            return (_world.Foundation, sitter, $"{p.GivenName} (the player)");
        }
    }

    // ───────────────────────── The lists ─────────────────────────

    public object Reference() => new
    {
        Seed = _world.Foundation.Seed.Text,
        // The style and the background of the pictures of the world, and what there is to choose from.
        ImageStyle = _world.Foundation.ImageStyle.Id,
        ImageBackground = _world.Foundation.ImageBackground.Id,
        ImageStyles = ImageStyle.All.Select(s => new { s.Id, s.Name, s.Prompt, Default = s == ImageStyle.Default }),
        ImageBackgrounds = ImageBackground.All.Select(b => new { b.Id, b.Name, b.Prompt, Default = b == ImageBackground.Default }),
        Costs.Points,
        Races = Race.All.Select(r => new
        {
            r.Id, r.Name, Group = Costs.GroupOf(r), Cost = Costs.Of(r), r.Description, Svg = IconSet.Svg(r),
            Color = r.FavouriteColors.FirstOrDefault()?.Hex,
        }),
        Sexes = Sex.All.Select(s => new { s.Id, s.Name, Cost = Costs.Sex }),
        Ages = Costs.Ages.Select(a => new { a.Stage.Id, a.Stage.Name, a.Stage.FirstAge, a.Stage.LastAge, a.Cost, a.Vocations, a.HasVocation, a.Stage.Description }),
        Reasons = Reason.All.Select(r => new { r.Id, r.Name, r.FamilyKnown, r.Estate, r.Text }),
        Vocations = Vocation.All.Select(v => new { v.Id, v.Name, Sector = v.Sector.Name }),
        Unlocked = _unlocked, Unlocked.FirstPlaythrough, Unlocked.Everything,
        Abilities = Ability.All.Select(a => new { a.Id, a.Name, a.Description, Group = a.Group.Name, Svg = IconSet.Svg(a) }),
        Facets = Facet.All.Select(f => new { f.Id, f.Name, f.LowEnd, f.HighEnd, f.Description, Svg = IconSet.Svg(f) }),
        Convictions = Conviction.All.Select(c => new { c.Id, c.Name, c.Description }),
        // The locked skills: those the player can unlock in an earlier playthrough.
        Skills = Skill.All.Where(s => s.Locked).Select(s => new { s.Id, s.Name, Group = s.Group.Name, s.Description }),
        // The icons of the biomes, and every glyph by its group and its id: the page shows one beside the word it stands for.
        Biomes = Biome.All.ToDictionary(b => b.Id, b => IconSet.Svg(b)),
        Glyphs = IconSet.GlyphFiles.GroupBy(g => g.Group).ToDictionary(g => g.Key, g => g.ToDictionary(x => x.Id, x => IconSet.Glyph(x.Group, x.Id))),
    };

    /// <summary>The id of the glyph of a settlement: that of the capital, or that of its kind.</summary>
    private static string KindIdOf(Settlement settlement) => settlement.Capital ? "capital" : settlement.Kind.Id;

    /// <summary>The biome a settlement stands in: that of its hamlet.</summary>
    private static object? BiomeOf(Kingdom kingdom, Settlement settlement) =>
        kingdom.Hamlets.FirstOrDefault(h => h.Id == settlement.Hamlet)?.Biome is { } biome ? new { biome.Id, biome.Name } : null;

    // ───────────────────────── Part one: the player chooses ─────────────────────────

    private static bool Wears(WornBy? wornBy, Race race, Sex sex, int age) =>
        wornBy is null
        || ((wornBy.Sex is null || wornBy.Sex == sex)
            && (wornBy.Races.Count == 0 || wornBy.Races.Contains(race))
            && !(age < wornBy.LowestAge) && !(age > wornBy.HighestAge)
            && wornBy.Married != true);

    private static T? Pick<T>(string? id, IEnumerable<T> among) where T : StaticType<T> => among.FirstOrDefault(v => v.Id == id);

    /// <summary>
    /// Takes the choices of the first part, holds them to what can be chosen, and says what there
    /// is to choose from and what it costs. Only a race and a reason that are unlocked can be
    /// chosen. The wealth of the player limits its outfits; the vocations an outfit names are not
    /// read: the vocation comes after the looks.
    /// </summary>
    public object Choose(Choices c)
    {
        lock (_gate)
        {
            var race = Pick(c.Race, Race.All.Where(r => _unlocked.Races.Contains(r.Id)));
            var sex = Pick(c.Sex, Sex.All);
            var age = c.Age is { } a ? Math.Clamp(a, Costs.Ages[0].Stage.FirstAge, Costs.Ages[^1].Stage.LastAge) : (int?)null;
            // The age in the years of the race: the one of the slider while it is in the life
            // stage, the middle of the stage otherwise. The human age then follows from it.
            int? raceAge = null;
            if (race is not null && age is { } human)
            {
                var (first, last) = StageAges(race, LifeStage.Of(human));
                raceAge = c.RaceAge is { } picked && picked >= first && picked <= last ? picked : (first + last) / 2;
                age = race.HumanAgeOf(raceAge.Value);
            }
            var reason = _unlocked.Reasons.Contains(c.Reason ?? "") ? Reason.FromId(c.Reason) : null;
            var costs = new List<(string What, int Points)>();
            if (race is not null) costs.Add(($"Race: {race.Name} ({Costs.GroupOf(race).ToLowerInvariant()})", Costs.Of(race)));
            if (sex is not null) costs.Add(($"Sex: {sex.Name.ToLowerInvariant()}", Costs.Sex));
            if (age is { } years) costs.Add(($"Age: {LifeStage.Of(years).Name.ToLowerInvariant()}", Costs.Of(LifeStage.Of(years)).Cost));

            // The wealth: what the reason leaves the player with, or a level it picks. A level above that costs.
            WealthLevel? wealth = null;
            object? wealthView = null;
            if (reason is not null)
            {
                var free = reason.FreeWealth;
                wealth = Pick(c.Wealth, WealthLevel.All) ?? free;
                if (wealth.Value > free.Value)
                    costs.Add(($"Wealth: {wealth.Name.ToLowerInvariant()}, above {free.Name.ToLowerInvariant()}", (wealth.Value - free.Value) * Costs.WealthStep));
                wealthView = new
                {
                    Level = wealth.Id, Free = free.Id, FreeName = free.Name,
                    Levels = WealthLevel.All.Select(w => new { w.Id, w.Name, w.Description, Cost = Math.Max(0, w.Value - free.Value) * Costs.WealthStep }),
                };
            }

            object? body = null, looks = null;
            Player? player = null;
            if (race is not null && sex is not null && age is { } now)
            {
                // The weight and the height: fully grown, within what the draw of section 10 can give.
                var middle = race.HeightCm * (sex == Sex.Female ? People.FemaleHeight : 1);
                var heightReach = People.HeightSpread * BodySpreads;
                var (lowHeight, highHeight) = (Rounded(middle * (1 - heightReach)), Rounded(middle * (1 + heightReach)));
                var height = Math.Clamp(c.HeightCm ?? Rounded(middle), lowHeight, highHeight);
                var metres = height / 100.0;
                var buildReach = People.BuildSpread * BodySpreads;
                var (lowWeight, highWeight) = (Rounded(race.Build * (1 - buildReach) * metres * metres), Rounded(race.Build * (1 + buildReach) * metres * metres));
                var weight = Math.Clamp(c.WeightKg ?? Rounded(race.Build * metres * metres), lowWeight, highWeight);
                body = new
                {
                    HeightCm = height, LowHeight = lowHeight, HighHeight = highHeight,
                    WeightKg = weight, LowWeight = lowWeight, HighWeight = highWeight,
                    HeightNow = StatsRules.HeightAt(height, now), WeightNow = StatsRules.WeightAt(weight, height, now),
                    Grown = now >= StatsRules.GrownAge,
                };

                var skin = Pick(c.Skin, race.SkinColors) ?? race.SkinColors.FirstOrDefault();
                var eyes = Pick(c.Eyes, EyeColor.All) ?? race.EyeColors.FirstOrDefault();
                var hair = race.HairColors.Count == 0 ? null : Pick(c.Hair, HairColor.All) ?? race.HairColors[0];
                var hairstyles = Hairstyle.All.Where(h => Wears(h.WornBy, race, sex, now)).ToList();
                var outfits = Outfit.All.Where(o => Wears(o.WornBy, race, sex, now)).ToList();
                var accessories = Accessory.All.Where(x => Wears(x.WornBy, race, sex, now)).ToList();
                var hairstyle = hair is null ? null : Pick(c.Hairstyle, hairstyles) ?? hairstyles.FirstOrDefault();
                // An outfit is worn at some levels of wealth: that of the player, once it has one.
                bool Affords(Outfit o) => wealth is null || (o.WornBy.LowestWealth.Value <= wealth.Value && wealth.Value <= o.WornBy.HighestWealth.Value);
                var outfit = Pick(c.Outfit, outfits.Where(Affords)) ?? outfits.FirstOrDefault(Affords) ?? outfits.FirstOrDefault();
                var favourites = race.FavouriteColors;
                var main = outfit is null ? null : outfit.MainColor ?? Pick(c.MainColor, Color.All) ?? favourites.FirstOrDefault() ?? Color.All[0];
                var accent = outfit is null ? null : outfit.AccentColor ?? Pick(c.AccentColor, Color.All) ?? favourites.Skip(1).FirstOrDefault() ?? Color.All[0];
                // The fabric follows the wealth of the player and is no choice: the dearest the outfit is made in for it.
                var fabric = outfit is null || wealth is null ? null : outfit.FabricsAt(wealth).LastOrDefault();
                // At most three accessories, and one of a kind.
                var worn = c.Accessories.Select(id => Pick(id, accessories)).Where(x => x is not null).Select(x => x!)
                    .DistinctBy(x => x.Kind).Take(LooksRules.MostAccessories).ToList();

                var presence = 0;
                if (eyes is not null && !race.EyeColors.Contains(eyes)) { costs.Add(($"Eyes not of the race: {eyes.Name.ToLowerInvariant()}", Costs.OtherColor)); presence += Costs.OtherColorPresence; }
                if (hair is not null && !race.HairColors.Contains(hair)) { costs.Add(($"Hair not of the race: {hair.Name.ToLowerInvariant()}", Costs.OtherColor)); presence += Costs.OtherColorPresence; }
                if (outfit is { MainColor: null } && main is not null && favourites.Count > 0 && !favourites.Contains(main))
                    costs.Add(($"Outfit not in a color of the race: {main.Name.ToLowerInvariant()}", Costs.OtherColor));

                var kind = sex == Sex.Male ? NameKind.Male : NameKind.Female;
                var suggested = NameGenerator.Default.Generate(race.NameStyle, kind,
                    new Sfc32(Hashing.Hash4(SeedValue, HomeFinder.GivenNamePurpose, race.Index * 2 + sex.Index, c.NameRoll)));
                var given = string.IsNullOrWhiteSpace(c.GivenName) ? suggested : c.GivenName.Trim();

                looks = new
                {
                    Skin = skin?.Id, Eyes = eyes?.Id, Hair = hair?.Id, Hairstyle = hairstyle?.Id, Outfit = outfit?.Id,
                    MainColor = main?.Id, AccentColor = accent?.Id, Fabric = fabric?.Name, Accessories = worn.Select(x => x.Id),
                    GivenName = given, Suggested = suggested, PresenceBonus = presence,
                    Skins = race.SkinColors.Select(s => new { s.Id, s.Name, s.Description }),
                    EyeColors = EyeColor.All.Select(e => new { e.Id, e.Name, e.Description, OfRace = race.EyeColors.Contains(e) }).OrderBy(e => e.OfRace ? 0 : 1),
                    HairColors = race.HairColors.Count == 0 ? null
                        : HairColor.All.Select(h => new { h.Id, h.Name, h.Description, OfRace = race.HairColors.Contains(h) }).OrderBy(h => h.OfRace ? 0 : 1),
                    Hairstyles = hairstyles.Select(h => new { h.Id, h.Name, h.Description }),
                    Outfits = outfits.Select(o => new
                    {
                        o.Id, o.Name, FixedColors = o.MainColor is not null, Fits = Affords(o),
                        Wealth = o.WornBy.LowestWealth == o.WornBy.HighestWealth ? o.WornBy.LowestWealth.Name
                            : $"{o.WornBy.LowestWealth.Name} to {o.WornBy.HighestWealth.Name.ToLowerInvariant()}",
                    }),
                    OutfitFixesColors = outfit?.MainColor is not null,
                    Colors = Color.All.Select(x => new { x.Id, x.Name, x.Hex, OfRace = favourites.Count == 0 || favourites.Contains(x) }),
                    AllAccessories = accessories.Select(x => new { x.Id, x.Name, Kind = x.Kind.Name }),
                    // The text the portrait of the player is made from, in the style and against the background of the world.
                    Portrait = PicturePrompt.Portrait(
                        new Sitter(race, sex, now, skin, eyes, hair, hairstyle, outfit?.DescriptionIn(main, accent, fabric), worn), _world.Foundation),
                };

                if (reason is not null)
                    player = new Player(race, sex, raceAge ?? now, now, height, weight, reason, wealth!, skin, eyes, hair, hairstyle, outfit, main, accent, fabric, worn, given,
                        costs.Sum(x => x.Points), presence);
            }

            var spent = costs.Sum(x => x.Points);
            // New choices leave a home that was found for the old ones behind.
            var same = player is not null && _player is not null
                && player with { Accessories = _player.Accessories } == _player && player.Accessories.SequenceEqual(_player.Accessories);
            if (!same) (_player, _job, _sheet, _map) = (player, null, new(), null);
            return new
            {
                Race = race?.Id, Sex = sex?.Id, Age = raceAge ?? age, HumanAge = age,
                // The ages of each life stage in the years of the race, once a race is picked.
                StageAges = race is null ? null : Costs.Ages.Select(x => new { x.Stage.Id, First = StageAges(race, x.Stage).First, Last = StageAges(race, x.Stage).Last }),
                Stage = age is { } y ? LifeStage.Of(y).Id : null, Reason = reason?.Id,
                Wealth = wealthView, Body = body, Looks = looks,
                Costs = costs.Select(x => new { x.What, x.Points }), Spent = spent, Left = Costs.Points - spent,
                Ready = player is not null && spent <= Costs.Points,
                Missing = new[] { race is null ? "a race" : null, sex is null ? "a sex" : null, age is null ? "an age" : null, reason is null ? "a reason" : null }.Where(m => m is not null),
            };
        }
    }

    /// <summary>The first and the last age of a race in a life stage, in the years of the race.</summary>
    private static (int First, int Last) StageAges(Race race, LifeStage stage)
    {
        var first = race.FirstAgeOf(stage.FirstAge);
        return (first, Math.Max(first, race.LastAgeOf(stage.LastAge)));
    }

    private static int Rounded(double value) => (int)Math.Floor(value + 0.5);

    /// <summary>A text as a sentence: with a capital first and a full stop last.</summary>
    private static string Sentence(string? text)
    {
        var t = text!.Trim();
        return char.ToUpperInvariant(t[0]) + t[1..] + (t[^1] is '.' or '!' or '?' ? "" : ".");
    }

    // ───────────────────────── Part two: the game finds ─────────────────────────

    /// <summary>The kingdoms around the center, ring by ring, and within a ring the nearest to the center first.</summary>
    private IEnumerable<(GridCoord Coord, int Ring)> Rings()
    {
        var sites = _world.Cells.Kingdoms;
        var center = sites.Site(new GridCoord(0, 0));
        for (var ring = 0; ring <= MaxRing; ring++)
        {
            var coords = new List<GridCoord>();
            for (var i = -ring; i <= ring; i++)
                for (var j = -ring; j <= ring; j++)
                    if (Math.Max(Math.Abs(i), Math.Abs(j)) == ring) coords.Add(new GridCoord(i, j));
            foreach (var coord in coords.OrderBy(k => sites.Site(k).DistanceTo(center)).ThenBy(k => k))
                yield return (coord, ring);
        }
    }

    /// <summary>Starts the find for the player as it is chosen. False where the choices are not complete.</summary>
    public bool StartFind()
    {
        Player player;
        World world;
        FindJob job;
        lock (_gate)
        {
            if (_player is null || _player.Spent > Costs.Points) return false;
            (player, world, job) = (_player, _world, new FindJob());
            (_job, _sheet, _map) = (job, new(), null);
        }
        Task.Run(() => Run(player, world, job));
        return true;
    }

    private void Run(Player player, World world, FindJob job)
    {
        var watch = Stopwatch.StartNew();
        try
        {
            // The world is taken one kingdom at a time, so the page can read the progress in between.
            Kingdom Advance(GridCoord coord, KingdomStage stage)
            {
                lock (_gate) return world.Advance(new KingdomId(coord), stage);
            }

            var start = Advance(new GridCoord(0, 0), KingdomStage.Peopled);
            var holding = new List<Kingdom>();
            Found? found = null;
            var (searchedTo, agesFit) = (0, 0);

            void Search()
            {
                if (searchedTo == holding.Count) return;
                found = HomeFinder.Find(player, holding.Select((k, rank) => (k, rank)).Skip(searchedTo));
                agesFit += found.AgesFit;
                searchedTo = holding.Count;
            }

            foreach (var (coord, ring) in Rings())
            {
                job.Ring = ring;
                var kingdom = Advance(coord, KingdomStage.Planned);
                job.Planned++;
                if (!(kingdom.Population?.KingdomRaces.Contains(player.Race) ?? false)) continue;
                holding.Add(Advance(coord, KingdomStage.Peopled));
                job.Holding = holding.Count;
                if (holding.Count % KingdomsPerSearch != 0) continue;

                Search();
                if (found!.Best is not null || holding.Count >= 2 * KingdomsPerSearch) break;
                job.Warning = $"No {player.Race.Name} household of the first {KingdomsPerSearch} kingdoms fits the reason \"{player.Reason.Name}\". "
                    + $"Searching {KingdomsPerSearch} kingdoms more: this takes longer.";
                job.Phase = "second";
            }
            if (found?.Best is null) Search();

            job.Seconds = watch.Elapsed.TotalSeconds;
            if (found?.Best is not { } home)
            {
                job.Error = holding.Count == 0
                    ? $"No kingdom within {MaxRing} rings of the center holds the {player.Race.Name}: {job.Planned} kingdoms were looked at."
                    : agesFit == 0
                        ? $"A {player.Race.Name} of {player.Age} can be neither a child nor a sibling of the head of any {player.Race.Name} household in the {holding.Count} kingdoms that were searched."
                        : $"No {player.Race.Name} household in the {holding.Count} kingdoms that were searched fits the reason \"{player.Reason.Name}\".";
                job.Phase = "failed";
                return;
            }

            lock (_gate)
            {
                var startSettlement = HomeFinder.StartOf(start, home);
                var parent = HomeFinder.AddedParent(world.Foundation.Seed.Value, player, home);
                var story = Stories.Of(player, home, parent, holding, start, startSettlement);
                job.Result = new HomeFound(player, home, found.Next, parent, story, holding, start, startSettlement, job.Planned, job.Seconds);
            }
            job.Phase = "done";
            Changed?.Invoke();
        }
        catch (Exception e)
        {
            job.Seconds = watch.Elapsed.TotalSeconds;
            job.Error = e.Message;
            job.Phase = "failed";
        }
    }

    /// <summary>How far the find has come. With the home, where it is done: only what the player is told of it.</summary>
    public object? FindStatus()
    {
        var job = _job;
        if (job is null) return null;
        var r = job.Result;
        return new
        {
            job.Phase, job.Planned, job.Holding, job.Ring, MaxRing, job.Warning, job.Error, Seconds = Math.Round(job.Seconds, 1),
            Knows = r?.Story.Knows,
        };
    }

    // ───────────────────────── Part three: the game gives, the player adjusts ─────────────────────────

    private HomeFound? Home => _job?.Result;

    /// <summary>A journeyman has the vocation of the head of its household from its reason: it is not picked, and costs nothing.</summary>
    private static bool VocationGiven(HomeFound r) => r.Player.Reason.Id == "journeyman";

    /// <summary>The vocations the player has to choose from, its vocation and its second vocation.</summary>
    /// <param name="Hand">The vocations on offer, the trade of the family first.</param>
    /// <param name="Why">Why a vocation is not on offer, for each that is not.</param>
    /// <param name="Free">Whether the vocation costs nothing: it is given by the reason, or the age of the player came with one.</param>
    private sealed record VocationPicks(IReadOnlyList<Vocation> Hand, IReadOnlyDictionary<Vocation, string> Why, Vocation? Vocation, Vocation? Second, bool Free);

    /// <summary>
    /// The vocations of the player. On offer are those that are unlocked, that somebody of the
    /// home household could hold (its wealth and the tier of its settlement), and of them as many
    /// as the age of the player allows: the trade of the head first, the rest in an order drawn
    /// for the household. An adult starts with the first of them until the player picks.
    /// </summary>
    private VocationPicks VocationsOf(HomeFound r)
    {
        var (player, household) = (r.Player, r.Home.Household);
        var tier = PersonRules.TierOf(r.Home.Settlement);
        var age = Costs.Of(player.Stage);
        var why = new Dictionary<Vocation, string>();
        var fits = new List<Vocation>();
        foreach (var v in Vocation.All)
        {
            if (!_unlocked.Vocations.Contains(v.Id)) why[v] = "Not unlocked";
            // The trade of the head is on offer whatever the land made of the wealth of the house.
            else if (v != household.HeadVocation && !PersonRules.Fits(v, household.Wealth)) why[v] = "Not for the wealth of your family";
            else if (v.LowestTier.Index > tier.Index) why[v] = $"Needs a {v.LowestTier.Name.ToLowerInvariant()}";
            else if (v.ForSex is { } only && only != player.Sex) why[v] = only == Sex.Female ? "Only for a woman" : "Only for a man";
            else if (player.HumanAge < v.FromAge) why[v] = $"Not before {v.FromAge}";
            else if (player.HumanAge > v.ToAge) why[v] = $"Not after {v.ToAge}";
            else fits.Add(v);
        }
        var coord = household.Id.Kingdom.Coord;
        var key = Hashing.Hash4(SeedValue, HomeFinder.VocationHandPurpose, coord.I, coord.J);
        var ordered = fits.OrderBy(v => v == household.Head?.Vocation ? 0 : 1)
            .ThenBy(v => Hashing.Hash4(key, HomeFinder.VocationHandPurpose, household.Slot, v.Index)).ToList();
        foreach (var v in ordered.Skip(age.Vocations)) why[v] = $"Past the {age.Vocations} of your age";
        var hand = ordered.Take(age.Vocations).ToList();

        var given = VocationGiven(r);
        var vocation = given ? household.Head!.Vocation
            : _sheet.VocationPicked ? Pick(_sheet.Vocation, hand)
            : age.HasVocation ? hand.FirstOrDefault() : null;
        var second = vocation is null ? null : Pick(_sheet.SecondVocation, hand.Where(v => v != vocation));
        return new VocationPicks(hand, why, vocation, second, given || age.HasVocation);
    }

    /// <summary>
    /// The sheet: the stats a child of the home household would have, drawn as section 10 draws
    /// them, with what the player has moved. Null before a home is found.
    /// </summary>
    public object? Sheet(SheetInput? input)
    {
        lock (_gate)
        {
            if (Home is not { } r) return null;
            if (input is not null) _sheet = input;
            var player = r.Player;
            var picks = VocationsOf(r);
            var (vocation, second) = (picks.Vocation, picks.Second);
            var drawn = DrawnStats(r, vocation);
            var skills = SkillsOf(r, picks);
            var costs = CostsOf(r, picks, drawn, skills.Rows);
            var abilities = Ability.All.Select(a =>
            {
                var generated = GeneratedAbility(drawn, a, player, second);
                var bought = BoughtAbility(a, generated);
                var trained = new[]
                {
                    vocation?.MainAbility == a ? "main of your vocation" : vocation?.SecondaryAbility == a ? "secondary of your vocation" : null,
                    second?.MainAbility == a ? $"+{Costs.SecondVocationAbility} of your second vocation" : null,
                }.Where(t => t is not null);
                return new
                {
                    a.Id, Generated = generated, Bought = bought, Grown = generated + bought,
                    Now = StatsRules.AbilityAt(a, generated + bought, player.Stage),
                    Trained = trained,
                };
            }).ToList();

            var spent = costs.Sum(c => c.Points);
            return new
            {
                Abilities = abilities,
                Facets = Facet.All.Select(f => new
                {
                    f.Id, Generated = drawn.Of(f), Value = FacetOf(drawn, f),
                }),
                Convictions = Conviction.All.Select(c => new
                {
                    c.Id, Generated = drawn.Of(c), Value = ConvictionOf(drawn, c),
                }),
                Wealth = new { Level = player.Wealth.Name, player.Wealth.Description },
                Vocation = vocation?.Id, SecondVocation = second?.Id, VocationGiven = VocationGiven(r), VocationFree = picks.Free,
                // Whether the vocation is the one the age of the player came with: the player has not picked yet.
                VocationOfAge = !VocationGiven(r) && !_sheet.VocationPicked && vocation is not null,
                VocationsOfAge = Costs.Of(player.Stage).Vocations,
                // Every vocation, those on offer first: one that is not says why.
                Vocations = picks.Hand.Concat(Vocation.All.Except(picks.Hand)).Select(v => new
                {
                    v.Id, v.Name, Sector = v.Sector.Name, Main = v.MainAbility.Name, MainId = v.MainAbility.Id,
                    Secondary = v.SecondaryAbility.Name, SecondaryId = v.SecondaryAbility.Id, v.Description,
                    Why = picks.Why.GetValueOrDefault(v),
                }),
                Stage = player.Stage.Name,
                Grade = skills.Grade?.Name,
                Skills = SkillGroup.All.Select(g => new
                {
                    g.Id, g.Name, g.Description,
                    Skills = skills.Rows.Where(s => s.Skill.Group == g).Select(s => new
                    {
                        s.Skill.Id, s.Skill.Name, s.Skill.Description, Ability = s.Skill.Ability.Name, s.Skill.Locked,
                        s.Held, s.Generated, s.Bought, s.Rank, s.From,
                        CanBuy = s.Held && s.Rank < Costs.MostBoughtRank,
                    }),
                }),
                Costs.MostBoughtRank,
                Costs = costs.Select(c => new { c.What, c.Points }), Spent = spent, Left = Costs.Points - spent,
                Ready = spent <= Costs.Points,
            };
        }
    }

    /// <summary>The stats a child of the home household would have, with what a wonder in the county of the home adds.</summary>
    private Stats DrawnStats(HomeFound r, Vocation? vocation)
    {
        var (player, household, kingdom) = (r.Player, r.Home.Household, r.Home.Kingdom);
        // A wonder in the county of the home moves an ability of the player as it does of the others who live there.
        var wonder = WorldGenerator.Stages.PeopleBuilder.WonderAbilitiesAt(_world.PlanOf(kingdom.Id), r.Home.Settlement.Hamlet);
        return _world.StatsRules.StatsOfOneMore(
            household, Stories.FactionOf(kingdom, household.Faction), 0, player.Race, player.Sex, player.HumanAge, vocation, wonder);
    }

    /// <summary>An ability fully grown as the game gives it: drawn, with the presence of the looks and the main ability of a second vocation.</summary>
    private static int GeneratedAbility(Stats drawn, Ability a, Player player, Vocation? second) =>
        Math.Min(Ability.Highest, drawn.Grown(a) + (a == Ability.Presence ? player.PresenceBonus : 0)
            + (second?.MainAbility == a ? Costs.SecondVocationAbility : 0));

    /// <summary>The steps the player has bought of an ability, held to the highest.</summary>
    private int BoughtAbility(Ability a, int generated) => Math.Clamp(_sheet.Bought.GetValueOrDefault(a.Id), 0, Ability.Highest - generated);

    private int FacetOf(Stats drawn, Facet f) =>
        _sheet.Facets.TryGetValue(f.Id, out var v) ? Math.Clamp(v, Facet.Lowest, Facet.Highest) : drawn.Of(f);

    private int ConvictionOf(Stats drawn, Conviction c) =>
        _sheet.Convictions.TryGetValue(c.Id, out var v) ? Math.Clamp(v, Conviction.Lowest, Conviction.Highest) : drawn.Of(c);

    /// <summary>What the creation costs: the choices before the find, the abilities bought, the vocations and the ranks bought.</summary>
    private List<(string What, int Points)> CostsOf(HomeFound r, VocationPicks picks, Stats drawn, IReadOnlyList<SkillRow> skills)
    {
        var player = r.Player;
        var costs = new List<(string What, int Points)> { ("The choices before the find", player.Spent) };
        foreach (var a in Ability.All)
        {
            var bought = BoughtAbility(a, GeneratedAbility(drawn, a, player, picks.Second));
            if (bought > 0) costs.Add(($"{a.Name} +{bought}", bought * Costs.AbilityStep));
        }
        if (picks.Vocation is { } vocation && !picks.Free) costs.Add(($"Vocation: {vocation.Name.ToLowerInvariant()}", Costs.Vocation));
        if (picks.Second is { } second) costs.Add(($"Second vocation: {second.Name.ToLowerInvariant()}", Costs.SecondVocation));
        foreach (var s in skills.Where(s => s.Bought > 0))
            costs.Add(($"{s.Skill.Name} +{s.Bought}", s.Bought * Costs.SkillStep));
        return costs;
    }

    /// <summary>
    /// The player as the playthrough holds it, with every value of the sheet resolved. A skill the player holds a rank in is
    /// there, and a locked skill it can try at 0.
    /// </summary>
    private Creation CreationOf(HomeFound r)
    {
        var picks = VocationsOf(r);
        var drawn = DrawnStats(r, picks.Vocation);
        var skills = SkillsOf(r, picks);
        var sheet = new Sheet(picks.Vocation, picks.Second, skills.Grade,
            Ability.All.ToDictionary(a => a.Id, a =>
            {
                var generated = GeneratedAbility(drawn, a, r.Player, picks.Second);
                return generated + BoughtAbility(a, generated);
            }),
            Facet.All.ToDictionary(f => f.Id, f => FacetOf(drawn, f)),
            Conviction.All.ToDictionary(c => c.Id, c => ConvictionOf(drawn, c)),
            skills.Rows.Where(s => s.Held && (s.Rank > 0 || s.Skill.Locked)).ToDictionary(s => s.Skill.Id, s => s.Rank));
        return new Creation(r.Player, sheet, r.Home.Household.Id, r.Home.Relation, r.Home.Household.Surname, r.Parent, r.Story);
    }

    /// <summary>A skill on the sheet: what the game gives, what the player has bought, and what unlocks it.</summary>
    private sealed record SkillRow(Skill Skill, bool Held, int Generated, int Bought, IReadOnlyList<string> From)
    {
        public int Rank => Generated + Bought;
    }

    /// <summary>
    /// The skills of the player (docs/plans/skills.md, "The player"): what the game gives, drawn as
    /// section 12 draws those of a person of the household, and what the player has bought on top.
    /// A locked skill can be tried, and bought, when the vocations, the race, the reason or an earlier
    /// playthrough unlocks it.
    /// </summary>
    private (Grade? Grade, IReadOnlyList<SkillRow> Rows) SkillsOf(HomeFound r, VocationPicks picks)
    {
        var player = r.Player;
        var (vocation, second) = (picks.Vocation, picks.Second);
        var drawn = _world.SkillRules.SkillsOfOneMore(r.Home.Household, 0, player.Race, player.HumanAge, vocation, second);
        var rows = Skill.All.Select(skill =>
        {
            var given = drawn.Skills.Where(x => x.Skill == skill).Select(x => (int?)x.Rank).FirstOrDefault();
            var from = new List<string>();
            if (vocation?.SkillBoosts.ContainsKey(skill) == true) from.Add("your vocation");
            if (second?.SkillBoosts.ContainsKey(skill) == true) from.Add("your second vocation");
            // The race reads in a household of its wealth only (society-generation.md section 12.4).
            if (_world.SkillRules.RaceBoost(player.Race, skill, r.Home.Household.Wealth) is { } byRace) from.Add(byRace < 0 ? $"your race, {byRace}" : "your race");
            if (skill.Locked && player.Reason.Unlocks.Contains(skill)) from.Add("your reason");
            if (skill.Locked && _unlocked.Skills.Contains(skill.Id)) from.Add("an earlier playthrough");
            // A locked skill is held where the draw gives it, or the reason or an earlier playthrough unlocks it.
            var held = !skill.Locked || given is not null || from.Contains("your reason") || from.Contains("an earlier playthrough");
            var generated = given ?? 0;
            var bought = held ? Math.Clamp(_sheet.Skills.GetValueOrDefault(skill.Id), 0, Math.Max(0, Costs.MostBoughtRank - generated)) : 0;
            return new SkillRow(skill, held, generated, bought, from);
        }).ToList();
        return (drawn.Grade, rows);
    }

    // ───────────────────────── The start of play ─────────────────────────

    /// <summary>The start of play: who the player is, where it stands, what it knows and what it is after. With the secret, for the one who tunes the find.</summary>
    public object? Start()
    {
        lock (_gate)
        {
            if (Home is not { } r) return null;
            var (player, home, story) = (r.Player, r.Home, r.Story);
            var household = home.Household;
            var creation = CreationOf(r);
            var sheet = creation.Sheet;
            var ruling = r.Start.Ruling;

            // The routes of the travel network that start or end where the player stands.
            var links = r.Start.Routes
                .Where(route => route.From == r.StartSettlement.Hamlet || route.To == r.StartSettlement.Hamlet)
                .Select(route =>
                {
                    var (otherKingdom, otherHamlet) = route.From == r.StartSettlement.Hamlet ? (route.ToKingdom, route.To) : (route.FromKingdom, route.From);
                    var there = _world.Find(otherKingdom);
                    var end = there?.Prospects.FirstOrDefault(p => p.Hamlet == otherHamlet);
                    var capital = there?.Seat?.Hamlet == otherHamlet;
                    return new
                    {
                        Kind = route.Kind.Name, To = end?.Name ?? "a place without a name", Kingdom = there?.Name,
                        ToKind = capital ? "capital" : end?.For.Id,
                    };
                })
                .DistinctBy(l => (l.Kind, l.To)).ToList();

            var view = MapOf(r);
            object Marker(string kind, string label, WorldPoint at, bool secret) =>
                new { Kind = kind, Label = label, X = Math.Round(view.ToPixelX(at.X), 1), Y = Math.Round(view.ToPixelY(at.Y), 1), Secret = secret };
            var markers = new List<object>();
            if (Stories.SpotOf(r.Start, r.StartSettlement) is { } here) markers.Add(Marker("start", r.StartSettlement.Name, here, false));
            if (Stories.SpotOf(home.Kingdom, home.Settlement) is { } spot) markers.Add(Marker("home", home.Settlement.Name, spot, !story.HometownKnown));
            foreach (var part in story.After)
                if (part.Where is { } where && part.Place is not null) markers.Add(Marker("part", $"{part.Role}: {part.Place}", where, !part.PlaceKnown));

            return new
            {
                Player = new
                {
                    creation.Name,
                    Race = player.Race.Name, RaceSvg = IconSet.Svg(player.Race), Sex = player.Sex.Name, player.Age, player.HumanAge, Stage = player.Stage.Name,
                    HeightCm = StatsRules.HeightAt(player.GrownHeightCm, player.HumanAge),
                    WeightKg = StatsRules.WeightAt(player.GrownWeightKg, player.GrownHeightCm, player.HumanAge),
                    Vocation = sheet.Vocation?.Name, VocationId = sheet.Vocation?.Id, SecondVocation = sheet.SecondVocation?.Name, SecondVocationId = sheet.SecondVocation?.Id,
                    Wealth = player.Wealth.Name, Reason = player.Reason.Name, ReasonText = player.Reason.Text,
                    Grade = sheet.Grade?.Name,
                    // The skills the player has a rank in, and the locked ones it can try at 0.
                    Skills = Skill.All.Where(s => sheet.Skills.ContainsKey(s.Id))
                        .Select(s => new { s.Name, Group = s.Group.Name, s.Locked, Rank = creation.RankOf(s) }),
                },
                Where = new
                {
                    Settlement = r.StartSettlement.Name, Kind = Stories.KindOf(r.StartSettlement), KindId = KindIdOf(r.StartSettlement), Kingdom = r.Start.Name,
                    Ruler = ruling is null ? null : Stories.Describe(ruling), RulerType = ruling?.Type.Id, r.StartSettlement.Persons,
                    Biome = BiomeOf(r.Start, r.StartSettlement),
                },
                Links = links,
                story.Knows,
                After = story.After.Select(p => new { p.Role, p.Known, p.Secret }),
                Map = new { view.Width, view.Height, Version = _version, KmPerPixel = Math.Round(view.MetresPerPixel / 1000, 2) },
                Markers = markers,
                Secret = new
                {
                    Household = $"{household.Surname}, {household.Wealth.Name.ToLowerInvariant()}, {household.Race.Name}",
                    Place = Stories.PlaceOf(home.Settlement, home.Kingdom), PlaceKind = KindIdOf(home.Settlement),
                    Biome = BiomeOf(home.Kingdom, home.Settlement),
                    Faction = Stories.FactionOf(home.Kingdom, household.Faction) is { } f ? Stories.Describe(f) : null,
                    FactionType = Stories.FactionOf(home.Kingdom, household.Faction)?.Type.Id,
                    Relation = home.Relation == Relation.Child ? "A new child of the head" : "A new sibling of the head",
                    KingdomRank = home.Rank + 1,
                    Persons = household.Persons.Select(p => new { p.Name, p.Age, p.HumanAge, Sex = p.Sex.Name, Role = p.Role.Name, RoleId = p.Role.Id, Vocation = p.Vocation?.Name, VocationId = p.Vocation?.Id }),
                    Added = r.Parent is { } parent ? new { parent.Name, parent.Age, parent.HumanAge, Sex = parent.Sex.Name, parent.Role, parent.State } : null,
                    Score = Describe(home),
                    Next = r.Next is { } next
                        ? new { Household = $"{next.Household.Surname}, {next.Household.Wealth.Name.ToLowerInvariant()}", Place = Stories.PlaceOf(next.Settlement, next.Kingdom), Score = Describe(next) }
                        : null,
                    Searched = r.Searched.Select(k => k.Name), r.Planned, Seconds = Math.Round(r.Seconds, 1),
                },
            };
        }
    }

    /// <summary>
    /// Begins the playthrough of the player as it is created now, and writes its first save
    /// (docs/plans/first-play.md, "The playthrough and its save"): the creation, hour 0, the
    /// player at the place of the start and what it knows there. Begun twice with the same
    /// creation on the same world, it is one playthrough: the save is written again. Null
    /// before a home is found. The stored portrait of the player goes with the playthrough: it
    /// is copied under the name of the playthrough, where the game finds it.
    /// </summary>
    /// <exception cref="InvalidOperationException">The creation costs more points than there are.</exception>
    public object? Begin(PlaythroughStore store, PictureStore pictures)
    {
        lock (_gate)
        {
            if (Home is not { } r) return null;
            var picks = VocationsOf(r);
            var spent = CostsOf(r, picks, DrawnStats(r, picks.Vocation), SkillsOf(r, picks).Rows).Sum(c => c.Points);
            if (spent > Costs.Points) throw new InvalidOperationException($"The creation costs {spent} points, and there are {Costs.Points}.");

            var creation = CreationOf(r);
            var again = _begun is { } was && was.Foundation == FoundationRef.Of(_world.Foundation)
                && PlaythroughJson.Write(was.Creation) == PlaythroughJson.Write(creation);
            if (!again) _begun = Playthrough.Begin(_world, creation, r.Start, r.StartSettlement);
            var begun = _begun!;
            var file = store.Save(begun);

            // The portrait the player made of these looks, whichever roll it is: the one of other looks is left behind.
            var portrait = false;
            if (PlayerSitter() is { } sitter)
            {
                var folder = Path.Combine(pictures.Folder, _world.Foundation.Seed.Text);
                var (from, to) = (Path.Combine(folder, "player-portrait"), Path.Combine(folder, $"{begun.Name}-portrait"));
                if (File.Exists(from + ".png") && File.Exists(from + ".txt")
                    && File.ReadAllText(from + ".txt").EndsWith($"\n\n{PicturePrompt.Portrait(sitter.Sitter, sitter.Foundation)}\n", StringComparison.Ordinal))
                {
                    File.Copy(from + ".png", to + ".png", true);
                    File.Copy(from + ".txt", to + ".txt", true);
                    portrait = true;
                }
            }
            return new
            {
                begun.Name, File = file, New = !again, Portrait = portrait,
                Day = Clock.DayOf(begun.Hour), Hour = Clock.HourOfDay(begun.Hour),
                Known = begun.Knowledge.Count,
            };
        }
    }

    private static object Describe(Candidate c) => new
    {
        Total = Math.Round(c.Score, 1), Prefers = Math.Round(c.Prefers, 2), c.Wealth, c.Rank, c.AddsParent, c.Colors,
        Relation = c.Relation.ToString().ToLowerInvariant(),
    };

    // ───────────────────────── The map ─────────────────────────

    public const int MapWidth = 900, MapHeight = 560;

    /// <summary>The view of the map of the start: the place the player stands at, its home and the places of its story, with room around them.</summary>
    private MapView MapOf(HomeFound r)
    {
        if (_map is { } held && held.Version == _version) return held.View;
        var points = new List<WorldPoint>();
        if (Stories.SpotOf(r.Start, r.StartSettlement) is { } here) points.Add(here);
        if (Stories.SpotOf(r.Home.Kingdom, r.Home.Settlement) is { } home) points.Add(home);
        points.AddRange(r.Story.After.Where(p => p.Where is not null).Select(p => p.Where!.Value));
        if (points.Count == 0) points.Add(_world.Cells.Kingdoms.Site(new GridCoord(0, 0)));

        var (left, right) = (points.Min(p => p.X), points.Max(p => p.X));
        var (top, bottom) = (points.Min(p => p.Y), points.Max(p => p.Y));
        // At least two kingdoms across, and a fifth of the span as room on every side.
        var size = _world.Cells.KingdomSize;
        var mpp = Math.Max(Math.Max((right - left) * 1.4 / MapWidth, (bottom - top) * 1.4 / MapHeight), 2 * size / MapWidth);
        var view = new MapView((left + right) / 2 - mpp * MapWidth / 2, (top + bottom) / 2 - mpp * MapHeight / 2, mpp, MapWidth, MapHeight);
        var png = MapRenderer.Render(_world, view, MapMode.Atlas, new MapLayers { OtherBorders = false }).ToPng();
        _map = (_version, png, view);
        return view;
    }

    public byte[]? MapPng()
    {
        lock (_gate)
        {
            if (Home is not { } r) return null;
            MapOf(r);
            return _map?.Png;
        }
    }

    // ───────────────────────── The pictures ahead ─────────────────────────

    /// <summary>How many cities and towns get the picture of their place ahead. A first value: some 12 a kingdom.</summary>
    public const int CitiesAndTowns = 24;
    /// <summary>The rings of kingdoms around the center whose cities and towns are read, where the find has peopled them.</summary>
    public const int CitiesAndTownsRing = 1;

    /// <summary>
    /// The picture that is wanted most now and that <paramref name="skip"/> does not name
    /// (docs/plans/start-demo-changes.md): nothing before the player has left the first page;
    /// once a home is found the place of the start and the hamlets one step from it, in the order
    /// of the play demo; then the cities and towns of the kingdom at the center and of the
    /// kingdoms around it that are Peopled already, nearest to the start first. The home is
    /// secret and has none. The list is not kept: it is made again for every picture.
    /// </summary>
    /// <param name="skip">The file of a picture that is not wanted: one that was made or found, or that failed.</param>
    public Wish? Wish(PictureStore pictures, Func<string, bool> skip)
    {
        lock (_gate)
        {
            if (!_chosen) return null;
            var world = _world;
            var seed = world.Foundation.Seed.Text;
            // Read to the first wish inside the lock: the text of a picture is made only for the one that is wished.
            foreach (var at in WishedPlaces(world))
            {
                var file = pictures.PlaceFileOf(seed, at.Hamlet);
                if (skip(file)) continue;
                var p = PlacePictureOf(world, at);
                return new Wish(file, p.Label, (store, stop) => store.PlaceAsync(p.Foundation, p.Hamlet, p.Label, p.Prompt, stop: stop));
            }
            return null;
        }
    }

    /// <summary>The places whose pictures are wanted, the most wanted first. Inside the lock.</summary>
    private IEnumerable<Position> WishedPlaces(World world)
    {
        var center = new KingdomId(new GridCoord(0, 0));
        WorldPoint? from = null;
        if (Home is { } r)
        {
            var at = new Position(r.Start.Id, r.StartSettlement.Hamlet);
            yield return at;
            // The hamlets one step away, as the play demo orders them: by road first, then the nearest in hours, and those of another kingdom last.
            foreach (var step in Steps.From(world, at).OrderBy(s => s.To.Kingdom == at.Kingdom ? 0 : 1).ThenBy(s => s.Road ? 0 : 1).ThenBy(s => s.Hours))
                yield return step.To;
            from = Stories.SpotOf(r.Start, r.StartSettlement);
        }

        // The cities and towns: of the kingdom at the center, which the find peoples anyway, and of the kingdoms
        // around it only where they are Peopled already. No other kingdom is advanced for a picture.
        var middle = world.Advance(center, KingdomStage.Peopled);
        if (from is null && middle.Capital is { } capital) from = Stories.SpotOf(middle, capital);
        var kingdoms = new List<Kingdom> { middle };
        for (var i = -CitiesAndTownsRing; i <= CitiesAndTownsRing; i++)
            for (var j = -CitiesAndTownsRing; j <= CitiesAndTownsRing; j++)
            {
                var id = new KingdomId(new GridCoord(i, j));
                if (id != center && world.StageOf(id) >= KingdomStage.Peopled) kingdoms.Add(world.Advance(id, KingdomStage.Peopled));
            }
        var places = kingdoms
            .SelectMany(k => k.Settlements.Where(s => !s.IsVillage).Select(s => (Kingdom: k, Settlement: s)))
            .OrderBy(x => Stories.SpotOf(x.Kingdom, x.Settlement) is { } p && from is { } q ? p.DistanceTo(q) : double.MaxValue)
            .ThenBy(x => x.Kingdom.Id.Coord).ThenBy(x => x.Settlement.Slot)
            .Take(CitiesAndTowns)
            .Select(x => new Position(x.Kingdom.Id, x.Settlement.Hamlet))
            .ToList();
        foreach (var place in places) yield return place;
    }

    /// <summary>
    /// A place as its picture is made. This must match PlayHost.PlacePictureOf of the play demo
    /// character for character: the label and the prompt are in the text file beside a picture,
    /// and the play demo makes a picture again whose text file says other than it would.
    /// </summary>
    private static (Foundation Foundation, HamletId Hamlet, string Label, string Prompt) PlacePictureOf(World world, Position at)
    {
        var place = Place.Of(world, at);
        int? households = place.Settlement is { } s ? place.Kingdom.Households.Count(h => h.Settlement == s.Id) : null;
        var label = $"{place.Settlement?.Name ?? place.Hamlet.Biome?.Name ?? "Land"}, {place.Kingdom.Name} ({place.Hamlet.Id})";
        return (world.Foundation, place.Hamlet.Id, label, PlacePrompt.Place(place.Hamlet, place.County, place.Settlement, households, place.Wonder, world.Foundation));
    }
}
