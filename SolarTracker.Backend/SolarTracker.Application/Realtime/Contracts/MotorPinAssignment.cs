namespace SolarTracker.Application.Realtime.Contracts;

public readonly record struct MotorPinAssignment(int MotorId, int MoveUpPin, int MoveDownPin);
