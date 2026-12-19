using model;
using WorldGenerator;
using Xunit.Abstractions;

namespace Play.Tests;

/// <summary>
/// The measurements of docs/plans/talk-rework.md, "As built". They run only with TALK_MEASURE=1,
/// and write what they find:
/// <c>dotnet test Play.Tests -c Release --filter TalkMeasures --logger "console;verbosity=detailed"</c>.
/// </summary>
public sealed class TalkMeasures(ITestOutputHelper output)
{
    [Fact]
    public void The_detail_the_regard_and_the_topics_of_the_persons_of_three_kingdoms()
    {
        if (Environment.GetEnvironmentVariable("TALK_MEASURE") != "1") return;

        var world = World.Create(Seed.DefaultText);
        var working = world.Parameters.People.WorkingAge;
        // Two players: the one of the tests, of the first race, comfortable and of some presence, and a common stranger of middling presence.
        var full = PlaythroughTests.FullCreation();
        var plain = full with
        {
            Player = full.Player with { Race = Race.All[^1], Wealth = WealthLevel.Common },
            Sheet = full.Sheet with { Vocation = null, SecondVocation = null, Abilities = Ability.All.ToDictionary(a => a.Id, _ => Rules.MiddlingPresence) },
        };
        var persons = new List<(Kingdom Kingdom, Settlement Settlement, Household Home, Person Person)>();
        foreach (var id in new[] { new KingdomId(0, 0), new KingdomId(1, 0), new KingdomId(0, 1) })
        {
            var kingdom = world.Advance(id, KingdomStage.Peopled);
            foreach (var home in kingdom.Households)
                persons.AddRange(home.Persons.Select(p => (kingdom, kingdom.Settlements.First(s => s.Id == home.Settlement), home, p)));
        }
        var talking = persons.Where(x => x.Person.HumanAge >= Rules.TalksFromAge).ToList();
        string Share(int part, int of) => of == 0 ? "-" : $"{100.0 * part / of:0.0} %";
        output.WriteLine($"{persons.Count} persons in three kingdoms, {talking.Count} of {Rules.TalksFromAge} or older, {persons.Count - talking.Count} too young to talk ({Share(persons.Count - talking.Count, persons.Count)}).");

        output.WriteLine("\nThe detail, by topic, of those who offer it (brief / plain / full):");
        foreach (var topic in Topic.Shown)
        {
            var offering = talking.Where(x => Talks.Offers(x.Person, topic)).ToList();
            var by = Enum.GetValues<Detail>().Select(d => offering.Count(x => Talks.DetailOf(x.Person, topic) == d)).ToList();
            output.WriteLine($"  {topic.Name,-20} {offering.Count,6} offer it ({Share(offering.Count, talking.Count)}): {string.Join(" / ", by.Select(n => Share(n, offering.Count)))}");
        }
        var grown = talking.Where(x => x.Person.HumanAge >= Rules.SpeaksInFullFromAge).ToList();
        output.WriteLine($"  Of the {grown.Count} of {Rules.SpeaksInFullFromAge} or older, on this place: "
            + string.Join(" / ", Enum.GetValues<Detail>().Select(d => Share(grown.Count(x => Talks.DetailOf(x.Person, Topic.ThisPlace) == d), grown.Count))));

        foreach (var (name, creation) in new[] { ("the player of the tests", full), ("a common stranger", plain) })
        {
            var first = talking.Select(x => (x.Person, x.Kingdom, View: Regards.FirstOf(creation, x.Kingdom, x.Home, x.Person))).ToList();
            var sorted = first.Select(x => x.View).Order().ToList();
            output.WriteLine($"\nThe first view of {name}: least {sorted[0]}, 10 % {sorted[sorted.Count / 10]}, median {sorted[sorted.Count / 2]}, 90 % {sorted[sorted.Count * 9 / 10]}, most {sorted[^1]}.");
            (string Name, int Gained)[] stages =
            [
                ("at the first view", 0), ("after the introduction", Rules.IntroductionGain), ("after asking of its work", Rules.IntroductionGain + Rules.VocationGain),
                ("after one day more", Rules.IntroductionGain + Rules.VocationGain + Rules.ReturnGain),
                ("after two days more", Rules.IntroductionGain + Rules.VocationGain + 2 * Rules.ReturnGain),
                ("after every gain", Rules.IntroductionGain + Rules.VocationGain + Rules.MostReturnGain),
            ];
            foreach (var (stage, gained) in stages)
            {
                // Who has no vocation does not gain by it.
                int At((Person Person, Kingdom Kingdom, int View) x) => x.View + (x.Person.Vocation is null ? Math.Min(gained, gained - (gained > Rules.IntroductionGain ? Rules.VocationGain : 0)) : gained);
                var levels = Enum.GetValues<RegardLevel>().Select(l => first.Count(x => Regard.LevelOf(At(x)) == l)).ToList();
                var adults = first.Where(x => x.Person.HumanAge >= working).ToList();
                var needs = adults.Count(x => Regard.LevelOf(At(x)) >= Rules.RegardFor(Topic.Needs, false));
                var kingdomOpen = first.Count(x => Talks.Offers(x.Person, Topic.TheKingdom) && Regard.LevelOf(At(x)) >= Rules.RegardFor(Topic.TheKingdom, false));
                output.WriteLine($"  {stage,-26} {string.Join(" / ", Enum.GetValues<RegardLevel>().Zip(levels, (l, n) => $"{l} {Share(n, first.Count)}"))}"
                    + $"; Needs open for {Share(needs, adults.Count)} of the grown, the kingdom for {Share(kingdomOpen, first.Count(x => Talks.Offers(x.Person, Topic.TheKingdom)))} of who offers it.");
            }
        }

        // docs/plans/talk-covers.md: who keeps a cover, and how soon it tells the truth of its work.
        var covered = talking.Where(x => Covers.Keeps(x.Person)).ToList();
        output.WriteLine($"\nOf a hidden trade (talk-covers): {covered.Count} of the {talking.Count} who talk ({Share(covered.Count, talking.Count)}): "
            + string.Join(", ", Covers.Vocations.Select(v => $"{v.Name} {covered.Count(x => x.Person.Vocation == v)}")) + ".");
        foreach (var (name, creation) in new[] { ("the player of the tests", full), ("a common stranger", plain) })
        {
            (string Name, int Gained, int Visits)[] stages =
            [
                ("after the introduction", Rules.IntroductionGain, 1), ("after asking of its work", Rules.IntroductionGain + Rules.VocationGain, 1),
                ("after one day more", Rules.IntroductionGain + Rules.VocationGain + Rules.ReturnGain, 2),
                ("after two days more", Rules.IntroductionGain + Rules.VocationGain + 2 * Rules.ReturnGain, 3),
                ("after three days more", Rules.IntroductionGain + Rules.VocationGain + 3 * Rules.ReturnGain, 4),
            ];
            // Friendly by the regard alone, and candid by the rule, which waits for a later day.
            int Friendly((Kingdom Kingdom, Settlement Settlement, Household Home, Person Person) x, int gained) =>
                Regard.LevelOf(Regards.FirstOf(creation, x.Kingdom, x.Home, x.Person) + gained) >= Rules.CandidFrom ? 1 : 0;
            output.WriteLine($"  Friendly to {name}: " + string.Join("; ", stages.Select(s => $"{s.Name} {Share(covered.Sum(x => Friendly(x, s.Gained)), covered.Count)}")) + ".");
            output.WriteLine($"  Candid to {name}: " + string.Join("; ", stages.Select(s =>
                $"{s.Name} {Share(s.Visits < Rules.CandidFromVisit ? 0 : covered.Sum(x => Friendly(x, s.Gained)), covered.Count)}")) + ".");
        }

        output.WriteLine("\nWho does business, by the kind of settlement (persons that offer the topic, of those who talk, and settlements with nobody):");
        foreach (var kind in talking.GroupBy(x => x.Settlement.Capital ? "Capital" : x.Settlement.Kind.Name).OrderBy(g => g.Key))
        {
            var places = kind.GroupBy(x => x.Settlement.Id).ToList();
            var sellers = kind.Count(x => Business.Does(x.Person));
            output.WriteLine($"  {kind.Key,-10} {places.Count,4} settlements, {sellers,5} of {kind.Count(),6} persons ({Share(sellers, kind.Count())}), {places.Count(p => !p.Any(x => Business.Does(x.Person))),4} settlements without one, "
                + $"{places.Select(p => p.Count(x => Business.Does(x.Person))).Order().ElementAt(places.Count / 2)} in the middle one.");
        }

        output.WriteLine("\nThe things a person has to tell, by topic, of those who can (least / median / most), asked through:");
        foreach (var (kingdom, settlement) in new[] { (0, true), (0, false) }.Select(x =>
                 {
                     var k = world.Advance(new KingdomId(0, 0), KingdomStage.Peopled);
                     return (k, x.Item2 ? k.Capital! : k.Settlements.First(s => s.IsVillage));
                 }))
        {
            var here = persons.Where(x => x.Settlement.Id == settlement.Id && x.Person.HumanAge >= Rules.TalksFromAge).ToList();
            output.WriteLine($"  {settlement.Name} ({(settlement.Capital ? "the capital" : settlement.Kind.Name.ToLowerInvariant())}, {here.Count} who talk):");
            foreach (var topic in Topic.Shown)
            {
                var counts = new List<int>();
                foreach (var x in here.Where(x => Talks.CanTell(x.Person, topic)))
                {
                    // Every gain behind it, so that every topic is open that the regard can open.
                    var playthrough = new Playthrough(FoundationRef.Of(world.Foundation), 1, full, new Position(kingdom.Id, settlement.Hamlet), new Knowledge(), hour: 100);
                    playthrough.Memories.Put(x.Person.Id, new Memory(0, 100, settlement.Hamlet, new Dictionary<string, int> { [Topic.Introduction.Id] = topic == Topic.Introduction ? 0 : 1, [Topic.Vocation.Id] = topic == Topic.Vocation ? 0 : 1 },
                        introduced: 0, visits: 9, lastDay: Clock.DayOf(100)));
                    var told = 0;
                    while (Talks.Ask(playthrough, world, x.Person.Id, topic).Result == TalkResult.Told) told++;
                    if (told > 0) counts.Add(told);
                }
                counts.Sort();
                output.WriteLine(counts.Count == 0 ? $"    {topic.Name,-20} nobody" : $"    {topic.Name,-20} {counts.Count,4} persons: {counts[0]} / {counts[counts.Count / 2]} / {counts[^1]}");
            }
        }
    }
}
