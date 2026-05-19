using SolarTracker.Domain.ValueObjects;

using SolarTracker.Domain.Enums;
namespace SolarTracker.Domain.Services;

public static class GpioPinUniquenessChecker
{

    public static IReadOnlyList<GpioPinConflict> FindConflicts(
        IReadOnlyList<GpioPinAssignment> existing,
        GpioPinOwnerKind proposedOwnerKind,
        int? excludedOwnerEntityId,
        IReadOnlyList<(int Pin, string PropertyName)> proposedPins)
    {
        ArgumentNullException.ThrowIfNull(existing);
        ArgumentNullException.ThrowIfNull(proposedPins);

        if (proposedPins.Count == 0 || existing.Count == 0)
            return [];

        List<GpioPinConflict>? conflicts = null;
        foreach ((int pin, string propertyName) in proposedPins)
        {
            foreach (GpioPinAssignment assignment in existing)
            {
                if (assignment.Pin != pin)
                    continue;
                if (excludedOwnerEntityId is { } excludedId
                    && assignment.OwnerKind == proposedOwnerKind
                    && assignment.OwnerEntityId == excludedId)
                {
                    continue;
                }

                conflicts ??= [];
                conflicts.Add(new GpioPinConflict(pin, propertyName, assignment.OwnerKind, assignment.OwnerEntityId));
                break;
            }
        }

        return conflicts is null ? [] : conflicts;
    }
}
