using SolarTracker.Application.Dtos.CurrentMeasuringUnit;
using SolarTracker.Application.Mapping;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Application.Mapping;

public sealed class CurrentMeasuringUnitMappingUnitTests
{
    [Fact]
    public void ToDto_ShouldMapAllProperties_WhenEntityIsValid()
    {

        CurrentMeasuringUnit entity = new() { Id = 4, SolarPanelId = 6, Name = "Current sensor" };

        CurrentMeasuringUnitDto dto = entity.ToDto();

        Assert.Equal(new CurrentMeasuringUnitDto("Current sensor"), dto);
    }

    [Fact]
    public void ToDomain_ShouldMapCreateDto_WhenCalled()
    {

        CreateCurrentMeasuringUnitDto dto = new(6, "Current sensor");

        CurrentMeasuringUnit entity = dto.ToDomain();

        Assert.Equal(6, entity.SolarPanelId);
        Assert.Equal("Current sensor", entity.Name);
    }

    [Fact]
    public void ToDomain_ShouldMapUpdateDto_WhenCalled()
    {

        UpdateCurrentMeasuringUnitDto dto = new(4, 6, "Updated sensor");

        CurrentMeasuringUnit entity = dto.ToDomain();

        Assert.Equal(4, entity.Id);
        Assert.Equal(6, entity.SolarPanelId);
        Assert.Equal("Updated sensor", entity.Name);
    }
}
