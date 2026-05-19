using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Logging;

namespace SolarTracker.SoCInterface.Application.UseCases;

internal sealed class ApplySteeringUseCase(
    ILinearMotorActuator actuator,
    IGpioPinSetProvider pinSetProvider,
    ILogger<ApplySteeringUseCase> logger)
{
    internal async ValueTask ExecuteAsync(
        Guid solarModuleGuid,
        SteeringDirection direction,
        CancellationToken cancellationToken)
    {
        foreach (LinearMotorPinPair pins in pinSetProvider.GetRequired(solarModuleGuid).MotorPinPairs)
        {
            SoCInterfaceLog.Application.ApplyingSteering(logger, direction, pins.MoveUpPin, pins.MoveDownPin);
            await actuator.DriveAsync(pins, direction, cancellationToken).ConfigureAwait(false);
        }
    }
}