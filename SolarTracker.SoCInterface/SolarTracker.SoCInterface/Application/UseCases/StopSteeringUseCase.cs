using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Logging;

namespace SolarTracker.SoCInterface.Application.UseCases;

internal sealed class StopSteeringUseCase(
    ILinearMotorActuator actuator,
    IGpioPinSetProvider pinSetProvider,
    ILogger<StopSteeringUseCase> logger)
{
    internal async ValueTask ExecuteAsync(Guid solarModuleGuid, CancellationToken cancellationToken)
    {
        foreach (LinearMotorPinPair pins in pinSetProvider.GetRequired(solarModuleGuid).MotorPinPairs)
        {
            SoCInterfaceLog.Application.StoppingSteering(logger, pins.MoveUpPin, pins.MoveDownPin);
            await actuator.StopAsync(pins, cancellationToken).ConfigureAwait(false);
        }
    }
}
