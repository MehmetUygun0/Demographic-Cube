using DemographCube.Domain.Entities;
using DemographCube.Domain.Enums;

namespace DemographicCube.Api.Tests;

public sealed class DomainEntityTests
{
    [Fact]
    public void EntityTypes_ShouldContainAllExpectedValues()
    {
        var values = Enum.GetValues<EntityTypes>();

        Assert.Equal(17, values.Length);
        Assert.Contains(EntityTypes.DimCity, values);
        Assert.Contains(EntityTypes.FactPopulation, values);
        Assert.Contains(EntityTypes.CubeCityAgeSummary, values);
        Assert.Contains(EntityTypes.CubeNameTrendsByYearCity, values);
    }

    [Fact]
    public void DimCity_ShouldStoreAssignedProperties()
    {
        var city = new DimCity
        {
            CityKey = 34,
            CityName = "İstanbul"
        };

        Assert.Equal((short)34, city.CityKey);
        Assert.Equal("İstanbul", city.CityName);
    }

    [Fact]
    public void FactPopulation_ShouldStoreAssignedProperties()
    {
        var record = new FactPopulation
        {
            BirthYear = 1995,
            BirthMonth = 6,
            BirthDay = 15,
            HomelandCityKey = 6,
            AddressCityKey = 34,
            Gender = "E",
            MartialStatus = "Bekar",
            IsAlive = true,
            HasGsm = true
        };

        Assert.Equal((short)1995, record.BirthYear);
        Assert.Equal((short)34, record.AddressCityKey);
        Assert.True(record.IsAlive);
        Assert.Null(record.DeathYear);
    }
}
