using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Application.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Application.UseCases;

internal sealed class ApplySteeringUseCase(
    ILinearMotorActuator actuator,
    ILogger<ApplySteeringUseCase> logger)
{
    internal async ValueTask ExecuteAsync(
        LinearMotorPinPair pins,
        SteeringDirection direction,
        CancellationToken cancellationToken)
    {
        ApplicationLog.ApplyingSteering(logger, direction, pins.MoveUpPin, pins.MoveDownPin);
        await actuator.DriveAsync(pins, direction, cancellationToken).ConfigureAwait(false);
    }
}
