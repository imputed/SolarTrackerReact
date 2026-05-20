using SolarTracker.Application.Dtos.SolarOptimizationScheduleConfiguration;
using SolarTracker.Application.Mapping;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Application.Mapping;

public sealed class SolarOptimizationScheduleConfigurationMappingUnitTests
{
    [Fact]
    public void ToDto_ShouldMapIntervalMinutes_WhenEntityIsValid()
    {

        SolarOptimizationScheduleConfiguration entity = new() { IntervalMinutes = 15 };

        SolarOptimizationScheduleConfigurationDto dto = entity.ToDto();

        Assert.Equal(new SolarOptimizationScheduleConfigurationDto(15), dto);
    }

    [Fact]
    public void ToDomain_ShouldUseSingletonIdAndMapUpdateDto_WhenCalled()
    {

        UpdateSolarOptimizationScheduleConfigurationDto dto = new(20);

        SolarOptimizationScheduleConfiguration entity = dto.ToDomain();

        Assert.Equal(SolarOptimizationScheduleConfiguration.SingletonId, entity.Id);
        Assert.Equal(20, entity.IntervalMinutes);
    }
}
