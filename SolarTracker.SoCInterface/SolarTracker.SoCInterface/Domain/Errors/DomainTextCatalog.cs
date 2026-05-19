using System.Globalization;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Domain.Errors;

internal static class DomainTextCatalog
{
    internal const string GpioPinMustBeNonNegative = "GPIO pin number must be greater than or equal to zero.";
    internal const string LinearMotorPinPairMustDiffer = "Linear motor move-up and move-down pins must reference different GPIO pins.";
    internal const string LinearMotorIdMustBePositive = "Linear motor id must be greater than zero.";
    internal const string StepDurationMustBePositive = "Step duration in milliseconds must be greater than zero.";
    internal const string ThresholdDegreesMustBeNonNegative = "Threshold in degrees must be greater than or equal to zero.";
    internal const string MaxStepsMustBePositive = "Maximum number of adjustment steps must be greater than zero.";
    internal const string PanelMotorsRequired = "A panel must reference at least one linear motor.";
    internal const string PanelMotorIdsMustBeUnique = "A panel must not reference the same linear motor id twice.";

    private const string UnknownSteeringDirectionTemplate = "Unknown steering direction '{0}'.";

    internal static string UnknownSteeringDirection(SteeringDirection direction) =>
        string.Format(CultureInfo.InvariantCulture, UnknownSteeringDirectionTemplate, direction);
}
