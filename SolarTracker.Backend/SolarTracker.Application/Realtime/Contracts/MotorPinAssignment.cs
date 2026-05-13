namespace SolarTracker.Application.Realtime.Contracts;

/// <summary>
/// Identifies one linear motor by its backend-assigned id together with the
/// GPIO pin pair that drives it on the SoC. Used as part of
/// <see cref="MovePanelToTargetRequest"/>.
/// </summary>
public readonly record struct MotorPinAssignment(int MotorId, int MoveUpPin, int MoveDownPin);
