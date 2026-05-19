using SolarTracker.Domain.Enums;

namespace SolarTracker.Domain.ValueObjects;

public readonly record struct GpioPinAssignment(int Pin, GpioPinOwnerKind OwnerKind, int OwnerEntityId);
