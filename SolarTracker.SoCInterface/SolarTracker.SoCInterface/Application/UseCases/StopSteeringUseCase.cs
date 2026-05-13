using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Application.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Application.UseCases;

internal sealed class StopSteeringUseCase(
    ILinearMotorActuator actuator,
    ILogger<StopSteeringUseCase> logger)
{
    internal async ValueTask ExecuteAsync(LinearMotorPinPair pins, CancellationToken cancellationToken)
    {
        ApplicationLog.StoppingSteering(logger, pins.MoveUpPin, pins.MoveDownPin);
        await actuator.StopAsync(pins, cancellationToken).ConfigureAwait(false);
    }
}
