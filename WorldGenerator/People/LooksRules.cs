using model;
using WorldGenerator.Basics;
using WorldGenerator.Factions;
using WorldGenerator.Households;

namespace WorldGenerator.People;

/// <summary>
/// What the portrait components ask about a person: who can wear a hairstyle, an outfit or an
/// accessory (society-generation.md section 9.3).
/// </summary>
/// <param name="Race">The race of the person.</param>
/// <param name="Sex">The sex of the person.</param>
/// <param name="Age">The age of the person in human years: the limits of a look are in human years.</param>
/// <param name="Wealth">The wealth of the household of the person.</param>
/// <param name="Married">Whether the husband or the wife of the person lives in the household.</param>
/// <param name="Vocation">The vocation of the person. Null without one.</param>
public readonly record struct Wearer(Race Race, Sex Sex, int Age, WealthLevel Wealth, bool Married, Vocation? Vocation)
{
    /// <summary>The wearer a person of a household is.</summary>
    public static Wearer Of(Person person, Household household) =>
        new(person.Race, person.Sex, person.HumanAge, household.Wealth, person.Spouse != null, person.Vocation);
}

/// <summary>
/// The portrait components (society-generation.md section 9): the skin, eye and hair colors,
/// the hairstyles, the outfits and the accessories. It answers which of them a person can have, and draws the looks
/// of the persons of a household (section 9.7): a pure function of the household, its faction
/// and its persons, each person from a stream of its own.
/// </summary>
public sealed class LooksRules
{
    /// <summary>Hash purpose of the draws for the looks of a person.</summary>
    public const uint PersonPurpose = 0x4e03;
    /// <summary>Hash purpose of the draws for the colors of a father or a mother who does not live in the household.</summary>
    public const uint AbsentParentPurpose = 0x4e04;

    /// <summary>The hair of a person starts to grey at an age drawn evenly from this range.</summary>
    public const int GreyingFrom = 35, GreyingTo = 55;
    /// <summary>The hair takes a further step of its greying every this many years.</summary>
    public const int GreyingStep = 12;
    /// <summary>The weight of a hairstyle, an outfit or an accessory that is the dress or the mark of the vocation of the person. Any other weighs 1.</summary>
    public const double VocationWeight = 4;
    /// <summary>The weight of the first favourite color of the race of the person when a color of its outfit is drawn. The second has half of it, the third a third.</summary>
    public const double FavouriteColorWeight = 4;
    /// <summary>The weight of a color that is not a favourite color of the race of the person.</summary>
    public const double OtherColorWeight = 0.2;
    /// <summary>How much the lightness of the accent color must differ from that of the main color, where a color does.</summary>
    public const double ColorContrast = 0.25;
    /// <summary>The chance that a person of a household of a faction wears the colors of the faction.</summary>
    public const double LiveryChance = 0.5;
    /// <summary>Nobody wears more accessories than this.</summary>
    public const int MostAccessories = 3;
    /// <summary>How many numbers the stream of a person gives: every person takes them all, in a fixed order.</summary>
    private const int NumbersPerPerson = 11 + MostAccessories;
    /// <summary>Which number of the stream of a person draws the fabric of its outfit: the last one, after those of the accessories.</summary>
    private const int FabricNumber = 10 + MostAccessories;

    /// <summary>How many accessories a person of a household of a wealth wears: a count, and the chance of one more.</summary>
    public static (int Count, double OneMoreChance) AccessoryCountOf(WealthLevel wealth) =>
        wealth == WealthLevel.Destitute ? (0, 0.1)
        : wealth == WealthLevel.Poor ? (0, 0.3)
        : wealth == WealthLevel.Common ? (0, 0.5)
        : wealth == WealthLevel.Comfortable ? (1, 0.5)
        : (2, 0.5);

    private readonly uint _seed;
    /// <summary>The colors an outfit can be drawn in, in the order of <see cref="Color.All"/>, with their lightness.</summary>
    private readonly (Color Color, double Lightness)[] _palette;
    /// <summary>Per race, by its index, and per color of <see cref="_palette"/>: the place of the color among the favourite colors of the race from 1, or 0.</summary>
    private readonly int[][] _favouriteOf;

    /// <param name="seed">The seed of the foundation: it gives the draws.</param>
    public LooksRules(uint seed = 0)
    {
        _seed = seed;
        // The colors an outfit can be drawn in: those with a value, as for the factions (section 4.9).
        _palette = Color.All
            .Select(c => (Color: c, Known: FactionRules.TryLightness(c.Hex, out var lightness), Lightness: lightness))
            .Where(c => c.Known)
            .Select(c => (c.Color, c.Lightness))
            .ToArray();
        _favouriteOf = Race.All
            .Select(race =>
            {
                // The place of a color that is listed twice is its first one.
                var favourites = race.FavouriteColors.Where(f => Array.Exists(_palette, c => c.Color == f)).Distinct().ToArray();
                return _palette.Select(c => Array.IndexOf(favourites, c.Color) + 1).ToArray();
            })
            .ToArray();
    }

    /// <summary>The skin colors a person of a race can have, the commonest first. Empty for a race that lists none.</summary>
    public static IReadOnlyList<SkinColor> SkinColorsOf(Race race) => race.SkinColors;

    /// <summary>The eye colors a person of a race can have, the commonest first. Empty for a race that lists none.</summary>
    public static IReadOnlyList<EyeColor> EyeColorsOf(Race race) => race.EyeColors;

    /// <summary>The hair colors a person of a race can have before the hair greys, the commonest first. Empty for a race without hair.</summary>
    public static IReadOnlyList<HairColor> HairColorsOf(Race race) => race.HairColors;

    /// <summary>The hairstyles a person can wear, in the order of <see cref="Hairstyle.All"/>: those that fit the person.</summary>
    public static IReadOnlyList<Hairstyle> HairstylesOf(Wearer wearer) =>
        Hairstyle.All.Where(h => Fits(h.WornBy, wearer)).ToArray();

    /// <summary>The outfits a person can wear, in the order of <see cref="Outfit.All"/>: those that fit the person.</summary>
    public static IReadOnlyList<Outfit> OutfitsOf(Wearer wearer) =>
        Outfit.All.Where(o => Fits(o.WornBy, wearer)).ToArray();

    /// <summary>The accessories a person can wear, in the order of <see cref="Accessory.All"/>: those that fit the person. A person wears at most one of a kind.</summary>
    public static IReadOnlyList<Accessory> AccessoriesOf(Wearer wearer) =>
        Accessory.All.Where(a => Fits(a.WornBy, wearer)).ToArray();

    /// <summary>
    /// Whether a person can wear what the limits are of: every limit holds for the person. A limit
    /// that is left out holds for everybody.
    /// </summary>
    public static bool Fits(WornBy? wornBy, Wearer wearer)
    {
        if (wornBy is null) return true;
        if (wornBy.Sex is { } sex && sex != wearer.Sex) return false;
        if (wornBy.Races.Count > 0 && !wornBy.Races.Contains(wearer.Race)) return false;
        if (wearer.Wealth.Value < wornBy.LowestWealth.Value || wearer.Wealth.Value > wornBy.HighestWealth.Value) return false;
        if (wornBy.Vocations.Count > 0 && (wearer.Vocation is not { } held || !wornBy.Vocations.Contains(held))) return false;
        if (wearer.Age < wornBy.LowestAge || wearer.Age > wornBy.HighestAge) return false;
        return wornBy.Married is not { } married || married == wearer.Married;
    }

    // ───────────────────────── The draw (section 9.7) ─────────────────────────

    /// <summary>The colors a person is born with: of the skin, of the eyes and of the hair before it greys.</summary>
    private readonly record struct Coloring(SkinColor? Skin, EyeColor? Eyes, HairColor? Hair);

    /// <summary>
    /// The hair color a picture shows at an age: the natural color until the hair starts to
    /// grey, then one step along its greying, and a further step every twelve years, to the end
    /// of the chain. A color that does not grey stays.
    /// </summary>
    /// <param name="natural">The hair color before it greys. Null for a person without hair.</param>
    /// <param name="greyingAge">The age at which the hair of the person starts to grey.</param>
    public static HairColor? HairColorAt(HairColor? natural, int age, int greyingAge)
    {
        if (natural is null || age < greyingAge) return natural;
        var color = natural;
        for (var steps = 1 + (age - greyingAge) / GreyingStep; steps > 0; steps--)
        {
            if (color.Greying is not { } next) break;
            color = next;
        }
        return color;
    }

    /// <summary>
    /// The looks of the persons of one household (society-generation.md section 9.7), by slot.
    /// The head, its siblings and its children take each color of skin, eyes and hair from their
    /// father or their mother; everybody else has the colors of the race. The hairstyle, the
    /// outfit, its two colors, its fabric and the accessories are drawn among what the person can wear.
    /// </summary>
    /// <param name="household">The household: its wealth and its race, and the identity the draws are seeded from.</param>
    /// <param name="faction">The faction of the household: its colors. Null for a household of no faction.</param>
    /// <param name="persons">The persons of the household, by slot.</param>
    public IReadOnlyList<Looks> LooksOf(Household household, Faction? faction, IReadOnlyList<Person> persons)
    {
        var kingdom = household.Id.Kingdom.Coord;
        var numbers = new double[persons.Count][];
        for (var slot = 0; slot < persons.Count; slot++)
        {
            var rng = new Sfc32(HouseholdRules.Key(_seed, PersonPurpose, kingdom, household.Slot, slot));
            var u = numbers[slot] = new double[NumbersPerPerson];
            for (var n = 0; n < u.Length; n++) u[n] = rng.Next();
        }

        // A father or a mother who does not live in the household has the colors of the race of
        // the family, drawn once for each of the two couples: 0 the parents of the head, 1 the
        // head and its husband or wife. So brothers and sisters share them.
        var absent = new (Coloring Father, Coloring Mother)?[2];
        (Coloring Father, Coloring Mother) Absent(int couple)
        {
            if (absent[couple] is { } known) return known;
            var rng = new Sfc32(HouseholdRules.Key(_seed, AbsentParentPurpose, kingdom, household.Slot, couple));
            var father = OfRace(household.Race, rng.Next(), rng.Next(), rng.Next());
            var mother = OfRace(household.Race, rng.Next(), rng.Next(), rng.Next());
            absent[couple] = (father, mother);
            return (father, mother);
        }

        var born = new Coloring?[persons.Count];
        var asked = new bool[persons.Count]; // the persons whose colors are being settled: a link back to one of them is not followed
        Coloring Born(int slot)
        {
            if (born[slot] is { } known) return known;
            var person = persons[slot];
            var u = numbers[slot];
            Coloring coloring;
            if (person.Role.In(HouseholdRole.Head, HouseholdRole.Sibling, HouseholdRole.Child))
            {
                asked[slot] = true;
                var couple = person.Role == HouseholdRole.Child ? 1 : 0;
                var father = Living(person.Father, slot) is { } f ? Born(f) : Absent(couple).Father;
                var mother = Living(person.Mother, slot) is { } m ? Born(m) : Absent(couple).Mother;
                coloring = new Coloring(
                    u[0] < 0.5 ? father.Skin : mother.Skin,
                    u[1] < 0.5 ? father.Eyes : mother.Eyes,
                    u[2] < 0.5 ? father.Hair : mother.Hair);
            }
            else coloring = OfRace(person.Race, u[0], u[1], u[2]);
            born[slot] = coloring;
            return coloring;
        }
        // A father or a mother of another household is not read: it counts as one who does not live here.
        int? Living(PersonId? parent, int child) =>
            parent is { } id && id.Household == household.Id && id.Slot is var slot
            && slot >= 0 && slot < persons.Count && slot != child && !(asked[slot] && born[slot] is null) ? slot : null;

        var looks = new Looks[persons.Count];
        for (var slot = 0; slot < persons.Count; slot++)
        {
            var person = persons[slot];
            var u = numbers[slot];
            var coloring = Born(slot);
            var wearer = Wearer.Of(person, household);

            var hairstyle = Pick(HairstylesOf(wearer), h => WeightOf(h.WornBy), u[4]);
            var outfit = Pick(OutfitsOf(wearer), o => WeightOf(o.WornBy), u[5]);
            var (main, accent) = outfit is null ? (null, null) : ColorsOf(outfit, person.Race, faction, u[6], u[7], u[8]);

            // The accessories: one after the other, never two of a kind.
            var (count, oneMore) = AccessoryCountOf(household.Wealth);
            if (u[9] < oneMore) count++;
            var open = AccessoriesOf(wearer).ToList();
            var worn = new List<Accessory>();
            for (var n = 0; n < Math.Min(count, MostAccessories); n++)
            {
                if (Pick(open, a => WeightOf(a.WornBy), u[10 + n]) is not { } accessory) break;
                worn.Add(accessory);
                open.RemoveAll(a => a.Kind == accessory.Kind);
            }

            // The fabric: among those the outfit is made in for the wealth of the household.
            var fabric = outfit is null ? null : Pick(outfit.FabricsAt(household.Wealth), _ => 1, u[FabricNumber]);

            looks[slot] = new Looks
            {
                SkinColor = coloring.Skin,
                EyeColor = coloring.Eyes,
                HairColor = HairColorAt(coloring.Hair, person.HumanAge, Hashing.Between(GreyingFrom, GreyingTo, u[3])),
                NaturalHairColor = coloring.Hair,
                Hairstyle = hairstyle,
                Outfit = outfit,
                OutfitMainColor = main,
                OutfitAccentColor = accent,
                OutfitFabric = fabric,
                Accessories = worn,
            };
        }
        return looks;
    }

    /// <summary>The colors of a person of a race: the k-th color of each list of the race weighs 1/k.</summary>
    private static Coloring OfRace(Race race, double uSkin, double uEyes, double uHair) => new(
        Commonest(SkinColorsOf(race), uSkin),
        Commonest(EyeColorsOf(race), uEyes),
        Commonest(HairColorsOf(race), uHair));

    private static T? Commonest<T>(IReadOnlyList<T> colors, double u) where T : class
    {
        var picked = PickIndex(colors.Count, k => 1.0 / (k + 1), u);
        return picked < 0 ? null : colors[picked];
    }

    /// <summary>The weight of what a person can wear: more for the dress or the mark of its vocation.</summary>
    private static double WeightOf(WornBy? wornBy) => wornBy?.Vocations.Count > 0 ? VocationWeight : 1;

    /// <summary>
    /// The main and the accent color of the outfit of a person. A color the outfit decides
    /// stands. A person who wears the colors of its faction takes the main and the secondary
    /// color of the faction. Any other color is drawn, mostly from the favourite colors of the
    /// race, and the accent color is one that stands out against the main color.
    /// </summary>
    private (Color? Main, Color? Accent) ColorsOf(Outfit outfit, Race race, Faction? faction, double uLivery, double uMain, double uAccent)
    {
        var livery = faction?.MainColor != null && uLivery < LiveryChance;
        var favourite = _favouriteOf[race.Index];
        double Weight(int c) => favourite[c] > 0 ? FavouriteColorWeight / favourite[c] : OtherColorWeight;

        var main = outfit.MainColor
            ?? (livery ? faction!.MainColor : null)
            ?? (_palette.Length > 0 ? _palette[PickIndex(_palette.Length, Weight, uMain)].Color : null);

        var accent = outfit.AccentColor ?? (livery && faction!.SecondaryColor != main ? faction.SecondaryColor : null);
        if (accent is null)
        {
            var at = Array.FindIndex(_palette, c => c.Color == main);
            bool Other(int c) => _palette[c].Color != main;
            bool StandsOut(int c) => Other(c) && (at < 0 || Math.Abs(_palette[c].Lightness - _palette[at].Lightness) >= ColorContrast);
            var allowed = Enumerable.Range(0, _palette.Length).Any(StandsOut) ? StandsOut : (Func<int, bool>)Other;
            var picked = PickIndex(_palette.Length, c => allowed(c) ? Weight(c) : 0, uAccent);
            accent = picked < 0 ? null : _palette[picked].Color;
        }
        return (main, accent);
    }

    /// <summary>One of the candidates by weight, in the order of the list; null when none has a weight.</summary>
    private static T? Pick<T>(IReadOnlyList<T> candidates, Func<T, double> weight, double u) where T : class
    {
        var weights = new double[candidates.Count];
        for (var k = 0; k < weights.Length; k++) weights[k] = weight(candidates[k]);
        var picked = PickIndex(weights.Length, k => weights[k], u);
        return picked < 0 ? null : candidates[picked];
    }

    /// <summary>
    /// An index by weight: the first one where the running sum of the weights passes u times the
    /// total. -1 when no index has a weight.
    /// </summary>
    private static int PickIndex(int count, Func<int, double> weight, double u)
    {
        var total = 0.0;
        for (var k = 0; k < count; k++) total += Math.Max(0, weight(k));
        if (!(total > 0)) return -1;
        var target = u * total;
        var sum = 0.0;
        var last = -1;
        for (var k = 0; k < count; k++)
        {
            var w = weight(k);
            if (!(w > 0)) continue;
            sum += w;
            last = k;
            if (target < sum) return k;
        }
        return last;
    }
}
