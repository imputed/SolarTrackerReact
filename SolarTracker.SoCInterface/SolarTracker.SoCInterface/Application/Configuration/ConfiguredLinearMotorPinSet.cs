using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Application.Configuration;

internal readonly record struct ConfiguredLinearMotorPinSet(int SolarPanelId, int LinearMotorId, LinearMotorPinPair Pins);
