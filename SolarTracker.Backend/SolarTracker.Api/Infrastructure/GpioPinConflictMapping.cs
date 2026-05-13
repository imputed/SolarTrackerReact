using Microsoft.AspNetCore.Http.HttpResults;
using SolarTracker.Domain.Errors;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Api.Infrastructure;

internal static class GpioPinConflictMapping
{
    internal static ValidationProblem ToValidationProblem(this GpioPinAlreadyAssignedException exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        Dictionary<string, string[]> errors = exception.Conflicts
            .GroupBy(static c => c.PropertyName)
            .ToDictionary(
                static g => g.Key,
                static g => g
                    .Select(static c => DomainTextCatalog.Gpio.PinAlreadyAssigned(
                        c.Pin,
                        c.ExistingOwnerKind,
                        c.ExistingOwnerEntityId))
                    .ToArray());

        return TypedResults.ValidationProblem(errors);
    }
}
