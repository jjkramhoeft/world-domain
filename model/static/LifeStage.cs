namespace model;

/// <summary>
/// A life stage: a span of the ages of a person (society-generation.md section 10). Nine stages,
/// youngest first, that cover every age. A stage has a factor for each group of abilities: what a
/// person of that stage has of its grown ability. The ages are those of the human races, and
/// every race has them until the races have ages of their own. The description says what a
/// picture shows of a person of the stage: the text a portrait is drawn from, beside the
/// description of the race and the looks. It names no hair: the looks hold the hair color at the
/// age of the person.
/// </summary>
public sealed class LifeStage : StaticType<LifeStage>
{
    public static readonly LifeStage Infant = new("infant", "Infant", 0, 1,
        body: 0.15, mind: 0.15, bearing: 0.5,
        description: "A baby in arms: a large head, round cheeks, short limbs and a toothless mouth.");
    public static readonly LifeStage Toddler = new("toddler", "Toddler", 2, 4,
        body: 0.3, mind: 0.3, bearing: 0.6,
        description: "A small child on unsteady legs: a round belly, a head large for the body, chubby hands and a soft face.");
    public static readonly LifeStage Child = new("child", "Child", 5, 12,
        body: 0.55, mind: 0.6, bearing: 0.7,
        description: "A child: slight and smooth-faced, with thin limbs and a head still a little large for the body.");
    public static readonly LifeStage Teenager = new("teenager", "Teenager", 13, 17,
        body: 0.85, mind: 0.85, bearing: 0.9,
        description: "A youth not yet fully grown: lanky and long in the limbs, with a smooth face that is losing its roundness.");
    public static readonly LifeStage Young = new("young", "Young", 18, 29,
        body: 1, mind: 0.95, bearing: 1,
        description: "A young adult in full strength: smooth, firm skin, a straight back and clear eyes.");
    public static readonly LifeStage Adult = new("adult", "Adult", 30, 44,
        body: 1, mind: 1, bearing: 1,
        description: "A grown adult in the prime of life: a settled face with the first fine lines at the eyes, and a full frame.");
    public static readonly LifeStage MiddleAged = new("middleAged", "Middle-aged", 45, 59,
        body: 0.9, mind: 1.05, bearing: 1,
        description: "Past the prime of life: lines across the brow and beside the mouth, a heavier middle and skin that has begun to slacken.");
    public static readonly LifeStage Senior = new("senior", "Senior", 60, 74,
        body: 0.75, mind: 1.05, bearing: 0.95,
        description: "Old: deep wrinkles, loose skin at the neck, spotted hands and a slight stoop.");
    public static readonly LifeStage VeryOld = new("veryOld", "Very old", 75, int.MaxValue,
        body: 0.6, mind: 1, bearing: 0.9,
        description: "Very old and frail: a bent back, sunken cheeks, skin thin as paper over the bones, and knotted hands.");

    /// <summary>The youngest age of the stage, in years.</summary>
    public int FirstAge { get; }

    /// <summary>The oldest age of the stage, in years. The last stage has no oldest age.</summary>
    public int LastAge { get; }

    /// <summary>What a picture shows of a person of the stage: its build, its face and its bearing. No rule reads it.</summary>
    public string Description { get; }

    private readonly double body, mind, bearing;

    private LifeStage(string id, string name, int firstAge, int lastAge, double body, double mind, double bearing, string description) : base(id, name)
    {
        var expected = Index == 0 ? 0 : All[Index - 1].LastAge + 1;
        if (firstAge != expected || lastAge < firstAge)
            throw new ArgumentException($"Life stage '{id}' does not follow the stage before it.", nameof(firstAge));
        if (!(body > 0) || !(mind > 0) || !(bearing > 0))
            throw new ArgumentException($"Life stage '{id}' needs a factor above 0 for every group of abilities.");
        (FirstAge, LastAge) = (firstAge, lastAge);
        (this.body, this.mind, this.bearing) = (body, mind, bearing);
        Description = description;
    }

    /// <summary>What a person of the stage has of a grown ability of the group: 1 is all of it.</summary>
    public double Factor(AbilityGroup group) =>
        group == AbilityGroup.Body ? body
        : group == AbilityGroup.Mind ? mind
        : group == AbilityGroup.Bearing ? bearing
        : throw new ArgumentOutOfRangeException(nameof(group), group, null);

    /// <summary>The life stage of an age in years. An age below 0 is of the first stage.</summary>
    public static LifeStage Of(int age)
    {
        foreach (var stage in All)
            if (age <= stage.LastAge) return stage;
        return All[^1];
    }
}
