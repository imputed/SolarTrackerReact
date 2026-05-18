using SolarTracker.Application.Dtos.TiltMeasuringUnit;
using SolarTracker.Application.Mapping;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Application.Mapping;

public sealed class TiltMeasuringUnitMappingUnitTests
{
    [Fact]
    public void ToDto_ShouldMapAllProperties_WhenEntityIsValid()
    {

        TiltMeasuringUnit entity = new() { Id = 4, SolarPanelId = 6, Name = "Tilt sensor" };

        TiltMeasuringUnitDto dto = entity.ToDto();

        Assert.Equal(new TiltMeasuringUnitDto("Tilt sensor"), dto);
    }

    [Fact]
    public void ToDomain_ShouldMapCreateDto_WhenCalled()
    {

        CreateTiltMeasuringUnitDto dto = new(6, "Tilt sensor");

        TiltMeasuringUnit entity = dto.ToDomain();

        Assert.Equal(6, entity.SolarPanelId);
        Assert.Equal("Tilt sensor", entity.Name);
    }

    [Fact]
    public void ToDomain_ShouldMapUpdateDto_WhenCalled()
    {

        UpdateTiltMeasuringUnitDto dto = new(4, 6, "Updated tilt sensor");

        TiltMeasuringUnit entity = dto.ToDomain();

        Assert.Equal(4, entity.Id);
        Assert.Equal(6, entity.SolarPanelId);
        Assert.Equal("Updated tilt sensor", entity.Name);
    }
}
