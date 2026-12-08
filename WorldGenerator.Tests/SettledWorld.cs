namespace WorldGenerator.Tests;

/// <summary>
/// One world of the default seed for the tests of the Settled, the Housed and the Peopled stage.
/// Settling a kingdom plans the nine kingdoms around it, so the tests share the work. A kingdom
/// is the same whatever was generated before it, so sharing changes no result. A world is not
/// thread-safe: the tests that use this one are in one collection and run one after the other.
/// </summary>
public sealed class SettledWorld
{
    public const string Collection = "the settled world";

    public World World { get; } = World.Create(model.Seed.DefaultText);
}

[CollectionDefinition(SettledWorld.Collection)]
public sealed class SettledWorldCollection : ICollectionFixture<SettledWorld>;
