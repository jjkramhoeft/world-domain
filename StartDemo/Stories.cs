using model;
using Play;

namespace StartDemo;

/// <summary>
/// The story of each reason (docs/plans/player-start.md, "The reasons"): the other part of it
/// among the persons of the world, and what the player knows of its home at the start. What the
/// player knows is made up for the first version, and is to be fixed later.
/// </summary>
public static class Stories
{
    /// <param name="searched">The kingdoms that were searched, nearest to the start first.</param>
    /// <param name="start">The kingdom the playthrough starts in, and the settlement of it.</param>
    public static Story Of(Player player, Candidate home, AddedPerson? parent, IReadOnlyList<Kingdom> searched, Kingdom start, Settlement startSettlement)
    {
        var (kingdom, household, settlement) = (home.Kingdom, home.Household, home.Settlement);
        var head = household.Head!;
        var surname = $"Your surname is {household.Surname}.";
        var hometown = $"You come from {PlaceOf(settlement, kingdom)}.";
        var knows = new List<string>();
        var after = new List<Part>();
        var (surnameKnown, hometownKnown) = (player.Reason.FamilyKnown, false);

        switch (player.Reason.Id)
        {
            case "famine":
                knows.AddRange([surname, hometown]);
                hometownKnown = true;
                after.Add(new("Coin for the family", "Home expects you back with coin, or at least one mouth fewer.",
                    $"The household of {head.Name} in {settlement.Name}: {household.Wealth.Name.ToLowerInvariant()}, {household.Size} persons."));
                break;

            case "tradition":
                knows.Add(surname);
                var elder = household.Persons.FirstOrDefault(p => p.Role == HouseholdRole.Parent);
                knows.Add(elder is null
                    ? "The journey of your grandparent is still told at the table."
                    : $"Your grandparent {elder.GivenName} made the journey before you.");
                after.Add(new("A deed for the chronicle", "You may not return without a deed worth adding to the family chronicle.",
                    $"The family of {head.Name} in {PlaceOf(settlement, kingdom)} is watching."));
                break;

            case "exile":
                knows.AddRange([surname, hometown]);
                hometownKnown = true;
                var guards = PersonsOf(kingdom, settlement).Where(p => p.Vocation == Vocation.Guard).Take(3).ToList();
                after.Add(new("The guards of your hometown", $"The guards of {settlement.Name} have your description. Only a pardon, or proof of who was guilty, opens the gates.",
                    guards.Count == 0 ? $"No guard lives in {settlement.Name}." : "The guards: " + string.Join("; ", guards.Select(Describe)) + ".",
                    SpotOf(kingdom, settlement), settlement.Name, true, Settlement: settlement.Id));
                break;

            case "debt":
                knows.Add(surname);
                var lender = kingdom.Households.FirstOrDefault(h => h.Id != household.Id && h.Wealth == WealthLevel.Rich && h.Head?.Vocation == Vocation.Merchant)
                    ?? kingdom.Households.Where(h => h.Id != household.Id).OrderByDescending(h => h.Wealth.Value).ThenBy(h => h.Slot).FirstOrDefault();
                if (lender?.Head is { } lenderHead)
                {
                    var where = SettlementOf(kingdom, lender.Settlement);
                    knows.Add($"The lender is {lenderHead.Name}.");
                    after.Add(new("The lender", $"{lenderHead.Name} has set a final date. After it the house and the land are theirs.",
                        $"{Describe(lenderHead)}, head of a {lender.Wealth.Name.ToLowerInvariant()} household in {where.Name}.",
                        SpotOf(kingdom, where), where.Name, Settlement: where.Id));
                }
                break;

            case "landless":
                knows.Add(surname);
                var heir = home.Relation == Relation.Child
                    ? HomeFinder.ChildrenOf(household).Where(c => c.Age > player.Age).OrderByDescending(c => c.Age).FirstOrDefault() ?? head
                    : head;
                knows.Add($"The estate goes whole to {heir.GivenName}.");
                after.Add(new("The heir", $"{heir.GivenName} has the estate. You are welcome at the table as a guest.",
                    $"{Describe(heir)}, in {PlaceOf(settlement, kingdom)}."));
                break;

            case "razed":
                knows.AddRange([surname, hometown]);
                hometownKnown = true;
                var order = kingdom.Factions.Where(f => f.Id != household.Faction)
                    .OrderBy(f => f.Role == FactionRole.Opposition ? 0 : f.Role == FactionRole.Ruling ? 1 : 2).ThenBy(f => f.Id.Slot).FirstOrDefault();
                after.Add(new("Who gave the order", "Somebody gave the order, and you intend to learn who.",
                    (order is null ? $"No other faction is in {kingdom.Name}." : $"{Describe(order)} of {kingdom.Name}.")
                    + $" The played data is to say that the household of {head.Name} is dead or scattered.",
                    SpotOf(kingdom, settlement), settlement.Name, true, Settlement: settlement.Id));
                break;

            case "usurped":
                knows.Add(surname);
                var houses = kingdom.Factions.Where(f => f.Type == FactionType.Family && f.Id != household.Faction).Select(f => (FactionId?)f.Id).ToHashSet();
                var rival = kingdom.Households.FirstOrDefault(h => h.Id != household.Id && h.Surname != household.Surname && houses.Contains(h.Faction))
                    ?? kingdom.Households.Where(h => h.Id != household.Id && h.Settlement == settlement.Id && h.Surname != household.Surname)
                        .OrderByDescending(h => h.Wealth.Value).ThenBy(h => h.Slot).FirstOrDefault();
                if (rival is not null)
                {
                    var where = SettlementOf(kingdom, rival.Settlement);
                    knows.Add($"The {rival.Surname} family took your estate.");
                    after.Add(new("The rival family", $"The {rival.Surname} family holds what is yours, and the law has ruled for them.",
                        $"The household of {(rival.Head is { } r ? Describe(r) : rival.Surname)} in {where.Name}: {rival.Wealth.Name.ToLowerInvariant()}"
                        + (FactionOf(kingdom, rival.Faction) is { } rf ? $", of {Describe(rf)}." : "."),
                        SpotOf(kingdom, where), where.Name, Settlement: where.Id));
                }
                break;

            case "pilgrimage":
                knows.Add(surname);
                var holy = searched.SelectMany(k => k.Factions.Where(f => f.Type == FactionType.Belief && f.Seat is not null)
                        .Select(f => (Kingdom: k, Faction: f, Seat: k.Settlements.FirstOrDefault(s => s.Hamlet == f.Seat))))
                    .Where(x => x.Seat is not null && x.Seat.Id != settlement.Id).Take(3).ToList();
                if (holy.Count == 0)
                    after.Add(new("The holy places", "Your vow sends you to holy places far from home.", "No faction of the type Belief has a seat in the kingdoms that were searched."));
                foreach (var (k, faction, seat) in holy)
                    after.Add(new("A holy place", $"Your vow sends you to {seat!.Name} in {k.Name}.",
                        $"The seat of {Describe(faction)}.", SpotOf(k, seat), seat.Name, true, Settlement: seat.Id));
                break;

            case "journeyman":
                knows.Add(surname);
                var trade = head.Vocation!;
                knows.Add($"You are a {trade.Name.ToLowerInvariant()}, as {head.GivenName} is.");
                var guild = kingdom.Factions.Where(f => f.Type == FactionType.Vocation)
                    .OrderBy(f => f.Vocations.Contains(trade) ? 0 : 1).ThenBy(f => f.Id.Slot).FirstOrDefault();
                if (guild is not null) knows.Add($"Your guild is {Describe(guild)} of {kingdom.Name}.");
                var masters = searched.OrderBy(k => k.Id == kingdom.Id ? 1 : 0)
                    .SelectMany(k => k.Households.Where(h => h.Settlement != settlement.Id && h.Head?.Vocation == trade).Take(1).Select(h => (Kingdom: k, Household: h)))
                    .Take(3).ToList();
                if (masters.Count == 0)
                    after.Add(new("The foreign masters", "You must work under foreign masters before the guild lets you open a workshop.", $"No other {trade.Name.ToLowerInvariant()} heads a household in the kingdoms that were searched."));
                foreach (var (k, h) in masters)
                {
                    var where = SettlementOf(k, h.Settlement);
                    after.Add(new("A foreign master", "You must work under foreign masters before the guild lets you open a workshop.",
                        $"{Describe(h.Head!)}, in {PlaceOf(where, k)}.", SpotOf(k, where), where.Name, Settlement: where.Id));
                }
                break;

            case "betrothal":
                knows.Add(surname);
                var match = kingdom.Households.Where(h => h.Id != household.Id && h.Race == household.Race && h.Surname != household.Surname)
                    .Select(h => (Household: h, Person: HomeFinder.FamilyOf(h).FirstOrDefault(p =>
                        p.Sex != player.Sex && p.Spouse is null && p.HumanAge >= HomeFinder.ParentAgeGap && Math.Abs(p.HumanAge - player.HumanAge) <= 10)))
                    .Where(x => x.Person is not null)
                    .OrderBy(x => x.Household.Settlement == settlement.Id ? 0 : 1).ThenByDescending(x => x.Household.Wealth.Value).ThenBy(x => x.Household.Slot)
                    .FirstOrDefault();
                if (match.Person is { } betrothed)
                {
                    var where = SettlementOf(kingdom, match.Household.Settlement);
                    knows.Add($"You were to marry into the {match.Household.Surname} family.");
                    after.Add(new("The other family", $"The {match.Household.Surname} family considers itself insulted, and so does yours.",
                        $"You were to marry {Describe(betrothed)}, of a {match.Household.Wealth.Name.ToLowerInvariant()} household in {where.Name}.",
                        SpotOf(kingdom, where), where.Name, Settlement: where.Id));
                }
                break;

            case "missingKin":
                knows.Add(surname);
                var town = TownFrom(kingdom, settlement, searched);
                if (parent is not null) knows.Add($"Your {parent.Role.ToLowerInvariant()} {parent.GivenName} left on an errand and never came back.");
                if (town is { } t)
                {
                    knows.Add($"The last letter names {t.Settlement.Name}.");
                    after.Add(new("The one who is missing", $"The last letter of {parent?.GivenName ?? "the one who is missing"} names {t.Settlement.Name}.",
                        $"{PlaceOf(t.Settlement, t.Kingdom)}. {parent?.Name ?? "The one who is missing"}, {parent?.Age}, is a person the playthrough added.",
                        SpotOf(t.Kingdom, t.Settlement), t.Settlement.Name, true, Settlement: t.Settlement.Id));
                }
                break;

            case "curse":
                knows.Add(surname);
                Vocation[] lifters = [Vocation.Healer, Vocation.Priest, Vocation.Mage, Vocation.Seer];
                var lifter = searched.OrderBy(k => k.Id == kingdom.Id ? 1 : 0)
                    .SelectMany(k => k.Households.SelectMany(h => h.Persons.Where(p => lifters.Contains(p.Vocation)).Select(p => (Kingdom: k, Household: h, Person: p))))
                    .Select(x => ((Kingdom Kingdom, Household Household, Person Person)?)x).FirstOrDefault();
                after.Add(lifter is { } l
                    ? new("Whoever can lift the curse", "Whoever can lift it lives somewhere else.",
                        $"{Describe(l.Person)}, in {PlaceOf(SettlementOf(l.Kingdom, l.Household.Settlement), l.Kingdom)}.",
                        SpotOf(l.Kingdom, SettlementOf(l.Kingdom, l.Household.Settlement)), SettlementOf(l.Kingdom, l.Household.Settlement).Name, Settlement: SettlementOf(l.Kingdom, l.Household.Settlement).Id)
                    : new("Whoever can lift the curse", "Whoever can lift it lives somewhere else.", "No healer, priest, mage or seer lives in the kingdoms that were searched."));
                break;

            case "amnesia":
                knows.Add("You know nothing of where you come from. Even your name is a guess.");
                after.Add(new("Who you are", "Somewhere there may be a family searching for you, or one relieved that you are gone.",
                    $"The household of {head.Name} in {PlaceOf(settlement, kingdom)}."));
                break;

            case "orphan":
                knows.Add($"You grew up in {PlaceOf(settlement, kingdom)}.");
                knows.Add("You never knew your parents, and you do not have their name.");
                hometownKnown = true;
                after.Add(new("Your parents", "Nobody is waiting for you.", $"The household of {head.Name} in {settlement.Name}."));
                break;

            case "stolen":
                var raisers = start.Households.Where(h => h.Race != player.Race && h.Id != household.Id)
                    .OrderBy(h => h.Settlement == startSettlement.Id ? 0 : 1).ThenBy(h => h.Slot).FirstOrDefault();
                knows.Add("You remember being carried away, but not from where.");
                if (raisers is not null)
                {
                    var where = SettlementOf(start, raisers.Settlement);
                    knows.Add($"The {raisers.Surname} household of {where.Name} raised you: {raisers.Race.Name}.");
                }
                after.Add(new("The people you were taken from", "You are free to go looking for the people you were taken from.",
                    $"The household of {head.Name} in {PlaceOf(settlement, kingdom)}."));
                break;

            case "runaway":
                var owner = start.Households.Where(h => h.ServantCount > 0 && h.Id != household.Id)
                    .OrderByDescending(h => h.Wealth.Value).ThenBy(h => h.Settlement == startSettlement.Id ? 0 : 1).ThenBy(h => h.Slot).FirstOrDefault();
                if (owner?.Head is { } ownerHead)
                {
                    var where = SettlementOf(start, owner.Settlement);
                    knows.Add($"Your owner is {ownerHead.Name} of {where.Name}.");
                    after.Add(new("Your owner", $"{ownerHead.Name} has a bill of sale with your description on it, and people paid to return you.",
                        $"{Describe(ownerHead)}, head of a {owner.Wealth.Name.ToLowerInvariant()} household with {owner.ServantCount} servants in {where.Name}.",
                        SpotOf(start, where), where.Name, true, Settlement: where.Id));
                }
                knows.Add("You do not know your parents.");
                after.Add(new("Your parents", "You know the name of your owner far better than those of your parents.",
                    $"The household of {head.Name} in {PlaceOf(settlement, kingdom)}."));
                break;

            case "spoiledBrat":
                knows.AddRange([surname, hometown]);
                hometownKnown = true;
                after.Add(new("Your allowance", "Your parents expect you back when the purse is empty, and not before you have earned your own keep.",
                    $"The household of {head.Name} in {settlement.Name}: {household.Wealth.Name.ToLowerInvariant()}, {household.Size} persons, {household.ServantCount} servants."));
                if (household.Persons.FirstOrDefault(p => p.Role == HouseholdRole.Servant) is { } servant)
                    after.Add(new("The one sent after you", "Somebody of the house is surely keeping an eye on you.",
                        $"{Describe(servant)}, of the household of {head.Name}.", Settlement: settlement.Id));
                break;

            case "earlyInheritance":
                knows.AddRange([surname, hometown]);
                hometownKnown = true;
                knows.Add(parent is not null
                    ? $"Your {parent.Role.ToLowerInvariant()} {parent.GivenName} died, and you had your share early."
                    : "Your parents are dead, and you had your share early.");
                after.Add(new("The family at home", $"The house and the fields stayed with {head.GivenName}, and everyone is waiting to see what you make of your share.",
                    $"{Describe(head)}, in {PlaceOf(settlement, kingdom)}."));
                var reader = PersonsOf(kingdom, settlement).FirstOrDefault(p => p.Vocation == Vocation.Scribe)
                    ?? PersonsOf(kingdom, settlement).FirstOrDefault(p => p.Vocation == Vocation.Priest);
                if (reader is not null)
                    after.Add(new("The one who read the will", $"{reader.Name} read the will.",
                        $"{Describe(reader)}, in {PlaceOf(settlement, kingdom)}.", SpotOf(kingdom, settlement), settlement.Name, true, Settlement: settlement.Id));
                break;
        }
        return new Story(knows, after, surnameKnown, hometownKnown);
    }

    /// <summary>A town down the travel network from a settlement: the other end of a route of it, or else another town or city near it.</summary>
    private static (Kingdom Kingdom, Settlement Settlement)? TownFrom(Kingdom kingdom, Settlement from, IReadOnlyList<Kingdom> searched)
    {
        foreach (var route in kingdom.Routes)
        {
            if (route.From != from.Hamlet && route.To != from.Hamlet) continue;
            var (otherKingdom, otherHamlet) = route.From == from.Hamlet ? (route.ToKingdom, route.To) : (route.FromKingdom, route.From);
            var there = otherKingdom == kingdom.Id ? kingdom : searched.FirstOrDefault(k => k.Id == otherKingdom);
            if (there?.Settlements.FirstOrDefault(s => s.Hamlet == otherHamlet) is { } end) return (there, end);
        }
        var spot = SpotOf(kingdom, from);
        return searched.Prepend(kingdom).Distinct()
            .SelectMany(k => k.Settlements.Where(s => !s.IsVillage && s.Id != from.Id).Select(s => (Kingdom: k, Settlement: s)))
            .OrderBy(x => SpotOf(x.Kingdom, x.Settlement) is { } p && spot is { } q ? p.DistanceTo(q) : double.MaxValue)
            .Select(x => ((Kingdom, Settlement)?)x).FirstOrDefault();
    }

    public static Settlement SettlementOf(Kingdom kingdom, SettlementId id) => kingdom.Settlements.First(s => s.Id == id);

    public static Faction? FactionOf(Kingdom kingdom, FactionId? id) => id is null ? null : kingdom.Factions.FirstOrDefault(f => f.Id == id);

    public static IEnumerable<Person> PersonsOf(Kingdom kingdom, Settlement settlement) =>
        kingdom.Households.Where(h => h.Settlement == settlement.Id).SelectMany(h => h.Persons);

    /// <summary>Where a settlement stands: the spot of its Prospect.</summary>
    public static WorldPoint? SpotOf(Kingdom kingdom, Settlement settlement) =>
        kingdom.Prospects.FirstOrDefault(p => p.Hamlet == settlement.Hamlet)?.Spot;

    public static string KindOf(Settlement settlement) => settlement.Capital ? "capital" : settlement.Kind.Name.ToLowerInvariant();

    public static string PlaceOf(Settlement settlement, Kingdom kingdom) =>
        settlement.Capital ? $"{settlement.Name}, the capital of {kingdom.Name}" : $"{settlement.Name}, a {KindOf(settlement)} of {kingdom.Name}";

    public static string Describe(Person person) =>
        $"{person.Name}, {person.Age}, {person.Vocation?.Name.ToLowerInvariant() ?? "no vocation"}";

    /// <summary>A faction in words: the factions have no names yet.</summary>
    public static string Describe(Faction faction) =>
        faction.Name ?? $"the {faction.Form.Name.ToLowerInvariant()} of the {faction.LeadRace.Name} ({faction.Role.Name.ToLowerInvariant()})";
}
