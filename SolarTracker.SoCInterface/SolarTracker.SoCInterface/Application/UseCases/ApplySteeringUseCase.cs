using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Domain.Abstractions;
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
        int linearMotorId,
        SteeringDirection direction,
        CancellationToken cancellationToken)
    {
        LinearMotorPinPair pins = pinSetProvider.GetRequiredLinearMotor(solarModuleGuid, linearMotorId).Pins;
        SoCInterfaceLog.Application.ApplyingSteering(logger, direction, pins.MoveUpPin, pins.MoveDownPin);
        await actuator.DriveAsync(pins, direction, cancellationToken).ConfigureAwait(false);
    }
}