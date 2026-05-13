namespace SolarTracker.Application.Realtime.Contracts;

public sealed record MovePanelToTargetRequest(
    double TargetDegrees,
    double ThresholdDegrees,
    int StepDurationMs,
    int MaxAdjustmentSteps,
    int TiltSensorGpioPin,
    IReadOnlyList<MotorPinAssignment> Motors);
