namespace model;

/// <summary>
/// A belief (society-generation.md section 11): one aspect of the nature of God held above the
/// others. It began in one kingdom and is found in the kingdoms around it, a few kingdoms out.
/// It is not a faction: a faction lives in one kingdom, and a belief crosses the borders. A
/// faction of the type Belief, a household and a person hold a belief.
/// </summary>
/// <remarks>
/// A belief belongs to no kingdom and has no stage: it is a pure function of the foundation,
/// like a field. Everything in it is derived data.
/// </remarks>
public class Belief
{
    /// <summary>The identity: the square of kingdoms the belief is drawn in, and the slot in it.</summary>
    public BeliefId Id { get; init; }

    /// <summary>The aspect of God it holds above the others.</summary>
    public required Aspect Aspect { get; init; }

    /// <summary>What it is about: what God is, how to live, or how people are to be ordered.</summary>
    public required BeliefBent Bent { get; init; }

    /// <summary>The kingdom it began in.</summary>
    public KingdomId Origin { get; init; }

    /// <summary>How far it is found, in kingdoms from its origin.</summary>
    public double Reach { get; init; }

    /// <summary>How firmly it holds the land it reaches.</summary>
    public double Strength { get; init; }

    /// <summary>The race of its founder: it gives the name style of the founder and the tongue of the holy place.</summary>
    public required Race FoundingRace { get; init; }

    /// <summary>The sex of its founder.</summary>
    public required Sex FounderSex { get; init; }

    /// <summary>The given name of its founder.</summary>
    public required string Founder { get; init; }

    /// <summary>The name of the belief, as it stands in a sentence: "the Way of Mercy", "Edrith's Rule".</summary>
    public required string Name { get; init; }

    /// <summary>The name people say: its symbol, its founder or its holy place.</summary>
    public required string ShortName { get; init; }

    /// <summary>Those who hold it, as it stands in a sentence: "the Weighers".</summary>
    public required string Faithful { get; init; }

    /// <summary>The title of its head: "the Voice of the Even Scale".</summary>
    public required string Head { get; init; }

    /// <summary>What it calls God: "the Even Scale".</summary>
    public required string Epithet { get; init; }

    /// <summary>What those who are opposed to it, and its rivals, call it.</summary>
    public required string Byname { get; init; }

    /// <summary>The kind of its holy place.</summary>
    public required HolyPlaceKind HolyPlaceKind { get; init; }

    /// <summary>The name of the place its holy place stands in, coined in the tongue of the founding race.</summary>
    public required string HolyPlaceName { get; init; }

    /// <summary>Its color: banners and robes.</summary>
    public required Color Color { get; init; }

    /// <summary>The holy place, as it stands in a sentence: "the Cave of Morr Dun".</summary>
    public string HolyPlace => $"the {HolyPlaceKind.Name} of {HolyPlaceName}";

    /// <summary>How the belief stands to another.</summary>
    public BeliefRelation RelationTo(Belief other) =>
        Aspect.Opposite == other.Aspect ? BeliefRelation.Opposed
        : Aspect.Group == other.Aspect.Group || (Bent == BeliefBent.Doctrine && other.Bent == BeliefBent.Doctrine) ? BeliefRelation.Rival
        : BeliefRelation.Indifferent;
}
