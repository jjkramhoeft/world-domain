using model;

namespace WorldGenerator.Tests;

/// <summary>What the generator relies on in the reference data of model/static.</summary>
public class StaticTypeTests
{
    [Fact]
    public void The_index_of_a_value_is_its_place_in_the_list()
    {
        Assert.Equal(Enumerable.Range(0, Resource.All.Count), Resource.All.Select(r => r.Index));
        Assert.Equal(Enumerable.Range(0, Biome.All.Count), Biome.All.Select(b => b.Index));
        Assert.Equal(Enumerable.Range(0, Crop.All.Count), Crop.All.Select(c => c.Number));
    }

    /// <summary>The height map and the land elevation draw read the elevations by their place: Ocean first, then the land from flat to mountains.</summary>
    [Fact]
    public void The_elevations_run_from_ocean_to_mountains()
    {
        Assert.Equal(
            [Elevation.Ocean, Elevation.FlatLand, Elevation.Lowland, Elevation.Hills, Elevation.Mountains],
            Elevation.All);
    }

    /// <summary>The resource rules compare thermal belts by their place: coldest first.</summary>
    [Fact]
    public void The_thermal_belts_run_from_cold_to_warm()
    {
        Assert.Equal(
            [ThermalBelt.Polar, ThermalBelt.Subpolar, ThermalBelt.Boreal, ThermalBelt.Temperate, ThermalBelt.Tropical],
            ThermalBelt.All);
    }

    /// <summary>The stats of a person hold one small number per ability, facet and conviction, by their place.</summary>
    [Fact]
    public void The_life_stages_cover_every_age_youngest_first()
    {
        Assert.Equal(0, LifeStage.All[0].FirstAge);
        Assert.Equal(int.MaxValue, LifeStage.All[^1].LastAge);
        for (var age = 0; age <= 120; age++)
        {
            var stage = LifeStage.Of(age);
            Assert.InRange(age, stage.FirstAge, stage.LastAge);
        }
        Assert.Same(LifeStage.Infant, LifeStage.Of(-1));
        Assert.All(LifeStage.All, stage => Assert.All(AbilityGroup.All, group => Assert.True(stage.Factor(group) > 0)));
        // A portrait is drawn from the description of the stage.
        Assert.All(LifeStage.All, stage => Assert.False(string.IsNullOrWhiteSpace(stage.Description)));
        Assert.Equal(LifeStage.All.Count, LifeStage.All.Select(stage => stage.Description).Distinct().Count());
    }

    /// <summary>The human races differ in body and in convictions only (society-generation.md section 10).</summary>
    [Fact]
    public void A_human_race_has_one_age_and_every_race_ages_along_a_rising_line()
    {
        Assert.All(Race.All, race =>
        {
            Assert.True(race.GrownAge > 0 && race.Lifespan > race.GrownAge, race.Id);
            // The grown age is the age of a human of 18, and the lifespan that of a human of 60.
            Assert.Equal(race.GrownAge, race.AgeAt(Race.HumanGrownAge), 9);
            Assert.Equal(race.Lifespan, race.AgeAt(Race.HumanLifespan), 9);
            Assert.Equal(Race.HumanGrownAge, race.HumanAgeOf(race.GrownAge));
            Assert.Equal(Race.HumanLifespan, race.HumanAgeOf(race.Lifespan));

            var before = -1;
            for (var human = 0; human <= 120; human++)
            {
                if (race.Human) Assert.Equal((human, human), (race.FirstAgeOf(human), race.LastAgeOf(human)));
                // Every age of the race that is this human age says so, and the ages follow each other.
                for (var age = race.FirstAgeOf(human); age <= race.LastAgeOf(human); age++)
                {
                    Assert.Equal(human, race.HumanAgeOf(age));
                    Assert.Equal(before + 1, age);
                    before = age;
                }
            }
            // The human age never falls as a person ages.
            for (var age = 1; age <= before; age++) Assert.True(race.HumanAgeOf(age) >= race.HumanAgeOf(age - 1), race.Id);
        });
        Assert.All(Race.All.Where(r => r.Human), race =>
            Assert.Equal((Race.HumanGrownAge, Race.HumanLifespan), (race.GrownAge, race.Lifespan)));
    }

    [Fact]
    public void A_human_race_leans_no_ability_and_no_facet()
    {
        Assert.All(Race.All.Where(r => r.Human), race =>
        {
            Assert.Empty(race.AbilityLeaning);
            Assert.Empty(race.FacetLeaning);
        });
        Assert.All(Race.All, race =>
        {
            Assert.All(race.AbilityLeaning.Values, v => Assert.InRange(v, -Race.MostAbilityLeaning, Race.MostAbilityLeaning));
            Assert.All(race.FacetLeaning.Values, v => Assert.InRange(v, -Race.MostFacetLeaning, Race.MostFacetLeaning));
            Assert.All(race.ConvictionLeaning.Values, v => Assert.InRange(v, -Race.MostConvictionLeaning, Race.MostConvictionLeaning));
            Assert.True(race.HeightCm > 0 && race.Build > 0);
        });
    }

    [Fact]
    public void A_vocation_trains_two_abilities_and_a_faction_type_stands_for_a_conviction()
    {
        Assert.All(Vocation.All, vocation =>
        {
            Assert.NotSame(vocation.MainAbility, vocation.SecondaryAbility);
            Assert.All(vocation.ConvictionLeaning.Values, v => Assert.InRange(v, -Vocation.MostConvictionLeaning, Vocation.MostConvictionLeaning));
        });
        Assert.Equal(FactionType.All.Count, FactionType.All.Select(t => t.Conviction).Distinct().Count());
    }

    [Fact]
    public void Only_the_courtesan_names_a_sex_or_an_age_and_it_is_a_woman_from_18_to_59()
    {
        Assert.Equal([Vocation.Courtesan], Vocation.All.Where(v => v.ForSex != null || v.FromAge > 0 || v.ToAge != null || v.PastAge != null));
        Assert.Same(Sex.Female, Vocation.Courtesan.ForSex);
        Assert.Equal(18, Vocation.Courtesan.FromAge);
        Assert.Equal(59, Vocation.Courtesan.ToAge);
        Assert.Equal(LifeStage.MiddleAged.LastAge, Vocation.Courtesan.ToAge);
        Assert.Same(Vocation.Servant, Vocation.Courtesan.PastAge);
        Assert.True(Vocation.Courtesan.Allows(Sex.Female, 18));
        Assert.True(Vocation.Courtesan.Allows(Sex.Female, 59));
        Assert.False(Vocation.Courtesan.Allows(Sex.Female, 17));
        Assert.False(Vocation.Courtesan.Allows(Sex.Female, 60));
        Assert.False(Vocation.Courtesan.Allows(Sex.Male, 30));
        Assert.True(Vocation.Farmer.Allows(Sex.Male, 14) && Vocation.Farmer.Allows(Sex.Female, 14));
        Assert.True(Vocation.Farmer.Allows(Sex.Female, 90));
    }

    [Fact]
    public void A_courtesan_drawn_past_59_is_a_servant()
    {
        // The draw offers the courtesan to a woman of 18 and up, whatever her age past that.
        Assert.True(Vocation.Courtesan.IsDrawnFor(Sex.Female, 70));
        Assert.False(Vocation.Courtesan.IsDrawnFor(Sex.Female, 17));
        Assert.False(Vocation.Courtesan.IsDrawnFor(Sex.Male, 30));
        Assert.Same(Vocation.Courtesan, Vocation.Courtesan.HeldAt(18));
        Assert.Same(Vocation.Courtesan, Vocation.Courtesan.HeldAt(59));
        Assert.Same(Vocation.Servant, Vocation.Courtesan.HeldAt(60));
        Assert.Same(Vocation.Servant, Vocation.Courtesan.HeldAt(90));
        Assert.All(Vocation.All.Where(v => v != Vocation.Courtesan), v => Assert.Same(v, v.HeldAt(90)));
    }

    [Fact]
    public void In_finds_a_value_among_others_and_never_null()
    {
        Biome? none = null;

        Assert.True(Biome.Tundra.In(Biome.IceAndSnow, Biome.Tundra));
        Assert.False(Biome.Savanna.In(Biome.IceAndSnow, Biome.Tundra));
        Assert.False(none.In(Biome.IceAndSnow, Biome.Tundra));
    }

    [Fact]
    public void An_amount_that_was_never_set_is_a_potential_of_nothing()
    {
        var amount = HamletResources.None[Resource.Gold];

        Assert.Equal(0, amount.Amount);
        Assert.Same(ResourceOrigin.Potential, amount.Origin);
        Assert.False(amount.IsListed);
    }
}
