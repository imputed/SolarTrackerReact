using SolarTracker.Domain.Entities;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Infrastructure.Persistence.Mapping;

internal static class SolarTrackingConfigurationPersistenceMapping
{
    public static SolarTrackingConfiguration ToDomain(this SolarTrackingConfigurationDb db) =>
        new()
        {
            Id = db.Id,
            SolarPanelId = db.SolarPanelId,
            PositionThresholdDegrees = db.PositionThresholdDegrees,
            StepDurationMs = db.StepDurationMs,
            MaxAdjustmentSteps = db.MaxAdjustmentSteps,
            Enabled = db.Enabled,
        };

    public static SolarTrackingConfigurationDb ToDb(this SolarTrackingConfiguration domain) =>
        new()
        {
            Id = domain.Id,
            SolarPanelId = domain.SolarPanelId,
            PositionThresholdDegrees = domain.PositionThresholdDegrees,
            StepDurationMs = domain.StepDurationMs,
            MaxAdjustmentSteps = domain.MaxAdjustmentSteps,
            Enabled = domain.Enabled,
        };

    public static void CopyScalarsFrom(this SolarTrackingConfigurationDb target, SolarTrackingConfiguration source)
    {
        target.SolarPanelId = source.SolarPanelId;
        target.PositionThresholdDegrees = source.PositionThresholdDegrees;
        target.StepDurationMs = source.StepDurationMs;
        target.MaxAdjustmentSteps = source.MaxAdjustmentSteps;
        target.Enabled = source.Enabled;
    }
}
