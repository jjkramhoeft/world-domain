using model;

namespace WorldGenerator.Tests;

public class ParameterSetTests
{
    /// <summary>The folder of the repo: the one that holds the solution file, above the folder the tests run in.</summary>
    private static string RepoFolder()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder != null; folder = folder.Parent)
            if (File.Exists(Path.Combine(folder.FullName, "world-domain.slnx")))
                return folder.FullName;
        throw new InvalidOperationException("The tests do not run below the folder of the repo.");
    }

    /// <summary>
    /// docs/default-parameter-set.json is written from the code. When this fails after a change to
    /// a parameter, write the file again (readme, "Documentation").
    /// </summary>
    [Fact]
    public void The_default_parameter_set_is_the_file_of_the_docs()
    {
        var file = ParameterSet.Load(Path.Combine(RepoFolder(), "docs", "default-parameter-set.json"));

        Assert.Equal(ParameterSet.Default.ToJson(), file.ToJson());
    }

    [Fact]
    public void The_schema_of_the_docs_is_the_schema_of_the_code()
    {
        var file = File.ReadAllText(Path.Combine(RepoFolder(), "docs", ParameterSetSchema.FileName)).ReplaceLineEndings("\n");

        Assert.Equal(ParameterSetSchema.ToJson() + "\n", file);
    }

    [Fact]
    public void A_parameter_set_survives_json()
    {
        var changed = ParameterSet.Default with
        {
            Siting = ParameterSet.Default.Siting with { KingdomGridSizeKm = 96 },
        };

        var read = ParameterSet.FromJson(changed.ToJson());

        Assert.Equal(96, read.Siting.KingdomGridSizeKm);
        Assert.Equal(changed.ToJson(), read.ToJson());
    }

    [Fact]
    public void A_parameter_changes_the_map()
    {
        var parameters = ParameterSet.Default with
        {
            Siting = ParameterSet.Default.Siting with { OceanSeedsPerKingdom = new IntRange(3, 3) },
        };
        var id = new KingdomId(0, 0);

        var changed = KingdomDigest.Hash(World.Create(Seed.DefaultText, parameters), id);

        Assert.NotEqual(KingdomDigest.Hash(World.Create(Seed.DefaultText), id), changed);
    }
}
