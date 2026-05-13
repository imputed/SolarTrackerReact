using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Application.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Application.UseCases;

/// <summary>
/// Use case that translates a steering command (move-up or move-down) into a
/// single motor drive operation. The use case does not stop the motor; the
/// caller is responsible for issuing a follow-up <see cref="StopSteeringUseCase"/>.
/// </summary>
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
