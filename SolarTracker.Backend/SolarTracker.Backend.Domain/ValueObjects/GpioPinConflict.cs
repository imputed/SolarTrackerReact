using SolarTracker.Domain.Enums;

namespace SolarTracker.Domain.ValueObjects;

public readonly record struct GpioPinConflict(
    int Pin,
    string PropertyName,
    GpioPinOwnerKind ExistingOwnerKind,
    int ExistingOwnerEntityId);
