using SolarTracker.Application.Dtos.SolarTrackingConfiguration;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Mapping;

public static class SolarTrackingConfigurationMapping
{
    public static SolarTrackingConfigurationDto ToDto(this SolarTrackingConfiguration entity) =>
        new(
            entity.SolarPanelId,
            entity.PositionThresholdDegrees,
            entity.StepDurationMs,
            entity.MaxAdjustmentSteps,
            entity.Enabled);

    public static SolarTrackingConfiguration ToDomain(this UpdateSolarTrackingConfigurationDto dto, int solarPanelId) =>
        new()
        {
            SolarPanelId = solarPanelId,
            PositionThresholdDegrees = dto.PositionThresholdDegrees,
            StepDurationMs = dto.StepDurationMs,
            MaxAdjustmentSteps = dto.MaxAdjustmentSteps,
            Enabled = dto.Enabled
        };
}
