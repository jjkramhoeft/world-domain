namespace model;

/// <summary>
/// A need of a person (society-generation.md section 13). Eleven needs, each with a weight, how
/// much it matters to the person, and a satisfaction, how well it is met. Neither is on the
/// person: both are calculated (<see cref="PersonNeeds"/>). A new need goes last.
/// </summary>
public sealed class Need : StaticType<Need>
{
    public static readonly Need Food = new("food", "Food", "Enough to eat, every day.");
    public static readonly Need Drink = new("drink", "Drink", "Clean water.");
    public static readonly Need Rest = new("rest", "Rest", "Sleep and time away from work.");
    public static readonly Need Safety = new("safety", "Safety", "No harm from others.");
    public static readonly Need Income = new("income", "Income", "To earn what the household lives by.", ofWork: true);
    public static readonly Need Belonging = new("belonging", "Belonging", "Family, friends and company.");
    public static readonly Need Purpose = new("purpose", "Purpose", "Work, learning or worship that means something.", ofWork: true);
    public static readonly Need Love = new("love", "Love", "A partner.", firstAge: GrownAge);
    public static readonly Need Shelter = new("shelter", "Shelter", "A sound, warm roof.");
    public static readonly Need Health = new("health", "Health", "A body that is well.");
    public static readonly Need Status = new("status", "Status", "The regard of others.", firstAge: GrownAge);

    /// <summary>The human age from which a person is grown: nobody younger has the need <see cref="Love"/> or <see cref="Status"/>.</summary>
    public const int GrownAge = 18;

    /// <summary>What the need is for.</summary>
    public string Description { get; }

    /// <summary>The human age from which a person has the need. A need of work also waits for the working age.</summary>
    public int FirstAge { get; }

    /// <summary>A need of somebody who works: a person has it from the working age (<see cref="PeopleParameters.WorkingAge"/>).</summary>
    public bool OfWork { get; }

    private Need(string id, string name, string description, int firstAge = 0, bool ofWork = false) : base(id, name) =>
        (Description, FirstAge, OfWork) = (description, firstAge, ofWork);
}
