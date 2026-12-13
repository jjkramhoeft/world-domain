using model;
using WorldGenerator.Basics;
using WorldGenerator.Names;

namespace StartDemo;

/// <summary>What the player has chosen of itself, with every choice resolved: the first part of the creation.</summary>
/// <param name="Age">The age in the years of its race.</param>
/// <param name="HumanAge">The age in human years: the find, the looks and the stats read it.</param>
public sealed record Player(
    Race Race, Sex Sex, int Age, int HumanAge, int GrownHeightCm, int GrownWeightKg, Reason Reason, WealthLevel Wealth,
    SkinColor? Skin, EyeColor? Eyes, HairColor? Hair, Hairstyle? Hairstyle, Outfit? Outfit, Color? MainColor, Color? AccentColor, Fabric? Fabric,
    IReadOnlyList<Accessory> Accessories, string GivenName, int Spent, int PresenceBonus)
{
    public LifeStage Stage => LifeStage.Of(HumanAge);
}

/// <summary>What the player is to the head of its home household.</summary>
public enum Relation { Child, Sibling }

/// <summary>
/// A person the playthrough adds to the family of the player, beside the player: a parent the
/// household does not hold. It is played data, and no person of the world.
/// </summary>
/// <param name="Age">The age in the years of its race.</param>
/// <param name="HumanAge">The age in human years.</param>
/// <param name="State">Where the person is at the start of play: dead or missing.</param>
public sealed record AddedPerson(string GivenName, string Surname, Sex Sex, int Age, int HumanAge, string Role, string State)
{
    public string Name => GivenName + " " + Surname;
}

/// <summary>A household the player could come from, with what the player would be to its head.</summary>
/// <param name="Rank">The place of the kingdom among those that were searched: 0 the nearest to the start.</param>
/// <param name="AddsParent">The head has no husband or wife, so the other parent of the player is added.</param>
/// <param name="Prefers">How much the reason prefers the household: 0 to 1.</param>
/// <param name="Colors">How many of the skin, the eye and the hair color of the player a parent has: 0 to 3.</param>
/// <param name="Wealth">How near the wealth of the household is to the one a player of that wealth and reason would have left: 4 the same, one less for each level off. 0 where the reason says nothing of it.</param>
public sealed record Candidate(
    Kingdom Kingdom, int Rank, Household Household, Settlement Settlement, Relation Relation, bool AddsParent, double Prefers, int Colors, int Wealth)
{
    /// <summary>
    /// The score: what the reason prefers first, then a wealth that fits the one the player
    /// chose, then a nearer kingdom, then a family nobody but the player is added to, then the colors.
    /// </summary>
    public double Score => Prefers * 1000 + Wealth * 50 + (40 - Rank) * 10 + (AddsParent ? 0 : 5) + Colors;
}

/// <summary>One part of the story of a reason: somebody or something of the world the player is after.</summary>
/// <param name="Known">What the player is told of it at the start.</param>
/// <param name="Secret">Who or what it is in the world: for the one who tunes the find, not for the player.</param>
/// <param name="PlaceKnown">Whether the player knows where it is.</param>
public sealed record Part(string Role, string Known, string Secret, WorldPoint? Where = null, string? Place = null, bool PlaceKnown = false);

/// <summary>The story of the player at the start: what it knows of its home, and what it is after.</summary>
public sealed record Story(IReadOnlyList<string> Knows, IReadOnlyList<Part> After, bool SurnameKnown, bool HometownKnown);

/// <summary>What a search has found: the home of the player, or why there is none.</summary>
public sealed record Found(Candidate? Best, Candidate? Next, int AgesFit, int ReasonFits);

/// <summary>
/// The find (docs/plans/player-start.md, "The find"): the household the player comes from, among
/// the households of its race in the kingdoms that were searched. A pure function of those
/// kingdoms and the choices of the player.
/// </summary>
public static class HomeFinder
{
    /// <summary>Hash purpose of the draws for a person that is added to the family of the player. Of the prototype.</summary>
    public const uint AddedPersonPurpose = 0x7a01;
    /// <summary>Hash purpose of the draws for a suggested given name of the player. Of the prototype.</summary>
    public const uint GivenNamePurpose = 0x7a02;
    /// <summary>Hash purpose of the order of the vocations a household has on offer for the player. Of the prototype.</summary>
    public const uint VocationHandPurpose = 0x7a03;

    // The ages of society-generation.md section 7, as PersonRules has them.
    public const int ParentAgeGap = 16, MotherAgeSpan = 45, SiblingAgeSpread = 10, MinSiblingAge = 14, MaxAge = 90;
    public const int HusbandYounger = 3, HusbandOlder = 10;

    public static IEnumerable<Person> FamilyOf(Household household) => household.Persons.Where(p => p.Role != HouseholdRole.Servant);

    public static Person? SpouseOf(Household household) => household.Persons.FirstOrDefault(p => p.Role == HouseholdRole.Spouse);

    public static IEnumerable<Person> ChildrenOf(Household household) => household.Persons.Where(p => p.Role == HouseholdRole.Child);

    /// <summary>The best household of the kingdoms for the player, and the next best.</summary>
    /// <param name="kingdoms">The kingdoms to search, each Peopled, with its rank.</param>
    public static Found Find(Player player, IEnumerable<(Kingdom Kingdom, int Rank)> kingdoms)
    {
        var (agesFit, reasonFits) = (0, 0);
        Candidate? best = null, next = null;
        foreach (var (kingdom, rank) in kingdoms)
        {
            var hamlets = new Lazy<Dictionary<HamletId, Hamlet>>(() => kingdom.Hamlets.ToDictionary(h => h.Id));
            var settlements = kingdom.Settlements.ToDictionary(s => s.Id);
            foreach (var household in kingdom.Households)
            {
                if (household.Race != player.Race || household.Head is not { } head) continue;
                var settlement = settlements[household.Settlement];
                foreach (var relation in (Relation[])[Relation.Child, Relation.Sibling])
                {
                    if (!AgesFit(player, household, head, relation)) continue;
                    agesFit++;
                    var addsParent = relation == Relation.Child && SpouseOf(household) is null;
                    if (Ask(player, kingdom, rank, household, settlement, head, relation, addsParent, hamlets) is not { } prefers) continue;
                    reasonFits++;
                    var wealth = player.Reason.HomeWealth(player.Wealth) is { } left ? 4 - Math.Abs(household.Wealth.Value - left.Value) : 0;
                    var candidate = new Candidate(kingdom, rank, household, settlement, relation, addsParent,
                        Math.Clamp(prefers, 0, 1), ColorsOf(player, household, head, relation), wealth);
                    // The first that is seen wins a tie: the nearer kingdom, the lower slot, a child before a sibling.
                    if (best is null || candidate.Score > best.Score) (best, next) = (candidate, best);
                    else if (next is null || candidate.Score > next.Score) next = candidate;
                }
            }
        }
        return new Found(best, next, agesFit, reasonFits);
    }

    /// <summary>Whether the player can be a child or a sibling of the head, by the ages of section 7: in human years.</summary>
    private static bool AgesFit(Player player, Household household, Person head, Relation relation)
    {
        var age = player.HumanAge;
        if (relation == Relation.Sibling)
            return age >= MinSiblingAge && Math.Abs(head.HumanAge - age) <= SiblingAgeSpread;

        if (head.HumanAge - age < ParentAgeGap) return false;
        var spouse = SpouseOf(household);
        if (spouse is not null && spouse.HumanAge - age < ParentAgeGap) return false;
        var mother = head.Sex == Sex.Female ? head : spouse?.Sex == Sex.Female ? spouse : null;
        return mother is null || mother.HumanAge - age <= MotherAgeSpan;
    }

    /// <summary>
    /// What the reason of the player asks of a household: null where the household is not what it
    /// asks for, and otherwise how much the reason prefers it, 0 to 1.
    /// </summary>
    private static double? Ask(Player player, Kingdom kingdom, int rank, Household household, Settlement settlement, Person head,
        Relation relation, bool addsParent, Lazy<Dictionary<HamletId, Hamlet>> hamlets)
    {
        var wealth = household.Wealth;
        var child = relation == Relation.Child;
        switch (player.Reason.Id)
        {
            case "famine":
                if (wealth.Value > WealthLevel.Poor.Value) return null;
                var food = hamlets.Value.TryGetValue(settlement.Hamlet, out var hamlet) ? hamlet.Resources.Food : 1;
                return 0.5 * (wealth == WealthLevel.Destitute ? 1 : 0) + 0.5 * (1 - Math.Clamp(food, 0, 1));
            case "tradition":
                if (!child || ChildrenOf(household).Any(c => c.Age >= player.Age)) return null;
                return (household.Persons.Any(p => p.Role == HouseholdRole.Parent) ? 0.6 : 0) + (ChildrenOf(household).Any() ? 0.4 : 0);
            case "exile":
                return kingdom.Households.Any(h => h.Settlement == settlement.Id && h.Persons.Any(p => p.Vocation == Vocation.Guard)) ? 1 : 0;
            case "debt":
                return wealth == WealthLevel.Destitute ? null : wealth == WealthLevel.Common || wealth == WealthLevel.Comfortable ? 1 : 0.5;
            case "landless":
                if (child && !ChildrenOf(household).Any(c => c.Age > player.Age)) return null;
                return wealth.Value / 4.0;
            case "razed":
                return household.Faction is null ? 0 : 1;
            case "usurped":
                if (household.Faction is null && wealth.Value < WealthLevel.Comfortable.Value) return null;
                return (household.Faction is null ? 0 : 0.5) + wealth.Value / 8.0;
            case "pilgrimage":
                var faith = FamilyOf(household).Where(p => p.Stats is not null).Select(p => (double)p.Stats!.Of(Conviction.Faith)).DefaultIfEmpty(0).Average();
                return (faith - Conviction.Lowest) / (Conviction.Highest - Conviction.Lowest);
            case "journeyman":
                if (head.Vocation?.Sector != VocationSector.Craft) return null;
                return kingdom.Factions.Any(f => f.Id == household.Faction && f.Type == FactionType.Vocation) ? 1 : 0;
            case "betrothal":
                return wealth.Value / 4.0;
            case "missingKin":
                return child && addsParent ? 0 : null;
            case "orphan":
                return settlement.IsVillage ? 0 : 1;
            case "stolen":
                return rank > 0 ? 1 : 0;
            default:
                return 0;
        }
    }

    /// <summary>How many of the skin, the eye and the hair color of the player a parent has: the head for a sibling, who has the same parents.</summary>
    private static int ColorsOf(Player player, Household household, Person head, Relation relation)
    {
        var parents = relation == Relation.Child && SpouseOf(household) is { } spouse ? new[] { head, spouse } : [head];
        var looks = parents.Select(p => p.Looks).Where(l => l is not null).ToArray();
        return (player.Skin is not null && looks.Any(l => l!.SkinColor == player.Skin) ? 1 : 0)
            + (player.Eyes is not null && looks.Any(l => l!.EyeColor == player.Eyes) ? 1 : 0)
            + (player.Hair is not null && looks.Any(l => l!.NaturalHairColor == player.Hair) ? 1 : 0);
    }

    /// <summary>A stream of the playthrough for a household: no person of the world draws from it.</summary>
    public static Sfc32 Stream(uint seed, uint purpose, HouseholdId household, int n) =>
        new(Hashing.Hash4(Hashing.Hash4(seed, purpose, household.Kingdom.Coord.I, household.Kingdom.Coord.J), purpose, household.Slot, n));

    /// <summary>
    /// The other parent of the player, where the head of its home household has no husband or
    /// wife: of the other sex than the head, with the ages of section 7, a given name in the name
    /// style of the race and the surname of the household.
    /// </summary>
    public static AddedPerson? AddedParent(uint seed, Player player, Candidate home)
    {
        if (!home.AddsParent || home.Household.Head is not { } head) return null;
        var rng = Stream(seed, AddedPersonPurpose, home.Household.Id, 0);
        var sex = head.Sex == Sex.Male ? Sex.Female : Sex.Male;
        int lo, hi;
        if (sex == Sex.Female)
        {
            // A mother: 16 to 45 years older than the player, and from 10 years younger to 3 years older than her husband.
            (lo, hi) = (player.HumanAge + ParentAgeGap, Math.Min(MaxAge, player.HumanAge + MotherAgeSpan));
            var (near, far) = (Math.Max(lo, head.HumanAge - HusbandOlder), Math.Min(hi, head.HumanAge + HusbandYounger));
            if (near <= far) (lo, hi) = (near, far);
        }
        else
        {
            (lo, hi) = (Math.Max(player.HumanAge + ParentAgeGap, head.HumanAge - HusbandYounger), Math.Min(MaxAge, head.HumanAge + HusbandOlder));
            if (lo > hi) hi = lo;
        }
        // The ages are drawn in human years, and the age of the race is made from it, as section 7 does.
        var drawn = Hashing.Between(lo, hi, rng.Next());
        var name = NameGenerator.Default.Generate(player.Race.NameStyle, sex == Sex.Male ? NameKind.Male : NameKind.Female, rng);
        var age = WorldGenerator.People.AgeRules.AgeOf(player.Race, drawn, rng.Next());
        return new AddedPerson(name, home.Household.Surname, sex, age, player.Race.HumanAgeOf(age), sex == Sex.Male ? "Father" : "Mother",
            player.Reason.Id == "missingKin" ? "missing" : "dead");
    }
}
