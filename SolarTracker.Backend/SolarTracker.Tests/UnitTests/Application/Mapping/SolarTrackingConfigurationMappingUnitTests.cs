using SolarTracker.Application.Dtos.SolarTrackingConfiguration;
using SolarTracker.Application.Mapping;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Application.Mapping;

public sealed class SolarTrackingConfigurationMappingUnitTests
{
    [Fact]
    public void ToDto_ShouldMapAllProperties_WhenEntityIsValid()
    {
        SolarTrackingConfiguration entity = new()
        {
            SolarPanelId = 7,
            PositionThresholdDegrees = 2.5d,
            StepDurationMs = 750,
            MaxAdjustmentSteps = 30,
            Enabled = false,
        };

        SolarTrackingConfigurationDto dto = entity.ToDto();

        Assert.Equal(new SolarTrackingConfigurationDto(7, 2.5d, 750, 30, false), dto);
    }

    [Fact]
    public void ToDomain_ShouldMapSolarPanelIdAndUpdateDto_WhenCalled()
    {
        UpdateSolarTrackingConfigurationDto dto = new(3.5d, 900, 45, true);

        SolarTrackingConfiguration entity = dto.ToDomain(9);

        Assert.Equal(9, entity.SolarPanelId);
        Assert.Equal(3.5d, entity.PositionThresholdDegrees);
        Assert.Equal(900, entity.StepDurationMs);
        Assert.Equal(45, entity.MaxAdjustmentSteps);
        Assert.True(entity.Enabled);
    }
}
