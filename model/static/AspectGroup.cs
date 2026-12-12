namespace model;

/// <summary>
/// What an aspect of God is about (society-generation.md section 11.1). The group gives its
/// aspects how often a belief of them has each bent, and two beliefs of one group are rivals.
/// </summary>
public sealed class AspectGroup : StaticType<AspectGroup>
{
    public static readonly AspectGroup Virtue = new("virtue", "Virtue", "How a person is to be.", 1, 3, 2);
    public static readonly AspectGroup Bond = new("bond", "Bond", "What ties people to each other.", 0.5, 2, 3.5);
    public static readonly AspectGroup Devotion = new("devotion", "Devotion", "How God is to be met.", 2, 4, 0);
    public static readonly AspectGroup Worldly = new("worldly", "Worldly", "The goods of this life.", 2, 2, 2);
    public static readonly AspectGroup Course = new("course", "Course", "How all things begin, run and end.", 4, 1.5, 0.5);
    public static readonly AspectGroup LivingWorld = new("livingWorld", "Living world", "What grows, hunts and burns.", 3, 2.5, 0.5);
    public static readonly AspectGroup Heavens = new("heavens", "Heavens", "What stands over the world.", 5, 1, 0);
    public static readonly AspectGroup Land = new("land", "Land", "The land, the water and the weather.", 4, 2, 0);

    public string Description { get; }

    /// <summary>How often a belief of the group is a Mystery, a Practice or a Doctrine: weights, by the index of the bent.</summary>
    public IReadOnlyList<double> BentWeights { get; }

    private AspectGroup(string id, string name, string description, double mystery, double practice, double doctrine) : base(id, name)
    {
        Description = description;
        BentWeights = [mystery, practice, doctrine];
    }
}
