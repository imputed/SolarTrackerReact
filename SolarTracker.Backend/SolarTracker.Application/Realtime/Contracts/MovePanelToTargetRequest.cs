namespace SolarTracker.Application.Realtime.Contracts;

/// <summary>
/// Wire-level payload of <see cref="SoCInterfaceHubMethods.Client.MovePanelToTarget"/>:
/// instructs the SoC to drive a single solar panel to <paramref name="TargetDegrees"/>
/// using its own closed-loop iteration.
/// </summary>
/// <param name="TargetDegrees">Target tilt angle in degrees (range <c>[0, 90]</c>).</param>
/// <param name="ThresholdDegrees">
/// Maximum absolute deviation from <paramref name="TargetDegrees"/> considered "on target".
/// Must be non-negative.
/// </param>
/// <param name="StepDurationMs">Duration of a single drive step in milliseconds; must be positive.</param>
/// <param name="MaxAdjustmentSteps">Hard cap on closed-loop iterations; must be positive.</param>
/// <param name="TiltSensorGpioPin">GPIO pin to read for tilt feedback; must be non-negative.</param>
/// <param name="Motors">
/// Ordered list of motors that participate in the move (driven sequentially by ascending <see cref="MotorPinAssignment.MotorId"/>).
/// </param>
public sealed record MovePanelToTargetRequest(
    double TargetDegrees,
    double ThresholdDegrees,
    int StepDurationMs,
    int MaxAdjustmentSteps,
    int TiltSensorGpioPin,
    IReadOnlyList<MotorPinAssignment> Motors);
