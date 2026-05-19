using System.Globalization;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Application.Mapping;

internal static class MovePanelToTargetMappingTextCatalog
{
    internal const string FinalMeasurementMissing =
        "Closed-loop result is missing the final measurement.";

    private const string UnknownClosedLoopOutcomeTemplate = "Unknown closed-loop outcome '{0}'.";

    internal static string UnknownClosedLoopOutcome(ClosedLoopMoveOutcome outcome) =>
        string.Format(CultureInfo.InvariantCulture, UnknownClosedLoopOutcomeTemplate, outcome);
}
