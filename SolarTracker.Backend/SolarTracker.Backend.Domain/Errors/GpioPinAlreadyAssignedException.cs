using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Domain.Errors;

public sealed class GpioPinAlreadyAssignedException : Exception
{
    public IReadOnlyList<GpioPinConflict> Conflicts { get; }

    public GpioPinAlreadyAssignedException(IReadOnlyList<GpioPinConflict> conflicts)
        : base(BuildMessage(conflicts))
    {
        Conflicts = conflicts;
    }

    private static string BuildMessage(IReadOnlyList<GpioPinConflict> conflicts)
    {
        ArgumentNullException.ThrowIfNull(conflicts);
        return DomainTextCatalog.Gpio.PinConflictSummary(conflicts.Count);
    }
}
