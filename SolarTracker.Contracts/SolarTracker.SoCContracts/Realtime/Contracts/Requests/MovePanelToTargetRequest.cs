namespace SolarTracker.SoCContracts.Realtime.Contracts;

public sealed record MovePanelToTargetRequest(
    int SolarPanelId,
    double TargetDegrees,
    double ThresholdDegrees,
    int StepDurationMs,
    int MaxAdjustmentSteps);
