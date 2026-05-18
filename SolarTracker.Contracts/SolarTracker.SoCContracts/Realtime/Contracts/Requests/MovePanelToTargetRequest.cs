namespace SolarTracker.SoCContracts.Realtime.Contracts.Requests;

public sealed record MovePanelToTargetRequest(
    int SolarPanelId,
    Guid SolarModuleGuid,
    double TargetDegrees,
    double ThresholdDegrees,
    int StepDurationMs,
    int MaxAdjustmentSteps);
