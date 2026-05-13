namespace SolarTracker.Domain.ValueObjects;

public sealed record InstallationSiteGpioPinSnapshot(
    int InstallationSiteId,
    IReadOnlyList<GpioPinAssignment> Assignments);
