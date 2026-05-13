using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Infrastructure.Logging;

internal static partial class InfrastructureLog
{
    [LoggerMessage(EventId = 4001, Level = LogLevel.Debug, Message = "Fake actuator drive {Direction} on pins up={MoveUpPin} down={MoveDownPin}.")]
    internal static partial void FakeDrive(ILogger logger, SteeringDirection direction, int moveUpPin, int moveDownPin);

    [LoggerMessage(EventId = 4002, Level = LogLevel.Debug, Message = "Fake actuator stop on pins up={MoveUpPin} down={MoveDownPin}.")]
    internal static partial void FakeStop(ILogger logger, int moveUpPin, int moveDownPin);

    [LoggerMessage(EventId = 4003, Level = LogLevel.Debug, Message = "Fake tilt read {Degrees}° on GPIO pin {GpioPin}.")]
    internal static partial void FakeTiltRead(ILogger logger, double degrees, int gpioPin);

    [LoggerMessage(EventId = 4011, Level = LogLevel.Information, Message = "GPIO drive {Direction} on pins up={MoveUpPin} down={MoveDownPin}.")]
    internal static partial void GpioDrive(ILogger logger, SteeringDirection direction, int moveUpPin, int moveDownPin);

    [LoggerMessage(EventId = 4012, Level = LogLevel.Information, Message = "GPIO stop on pins up={MoveUpPin} down={MoveDownPin}.")]
    internal static partial void GpioStop(ILogger logger, int moveUpPin, int moveDownPin);

    [LoggerMessage(EventId = 4013, Level = LogLevel.Debug, Message = "GPIO tilt read {Degrees}° on GPIO pin {GpioPin}.")]
    internal static partial void GpioTiltRead(ILogger logger, double degrees, int gpioPin);
}
