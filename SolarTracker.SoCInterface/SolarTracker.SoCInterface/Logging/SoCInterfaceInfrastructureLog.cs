using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Logging;

internal static partial class SoCInterfaceLog
{
    internal static partial class Infrastructure
    {
        [LoggerMessage(EventId = 4001, Level = LogLevel.Information, Message = "Fake actuator drive {Direction} on pins up={MoveUpPin} down={MoveDownPin}.")]
        internal static partial void FakeDrive(ILogger logger, SteeringDirection direction, int moveUpPin, int moveDownPin);

        [LoggerMessage(EventId = 4002, Level = LogLevel.Information, Message = "Fake actuator stop on pins up={MoveUpPin} down={MoveDownPin}.")]
        internal static partial void FakeStop(ILogger logger, int moveUpPin, int moveDownPin);

        [LoggerMessage(EventId = 4003, Level = LogLevel.Debug, Message = "Fake tilt read {Degrees}° on I2C channel {MultiplexerChannel} address {DeviceAddress}.")]
        internal static partial void FakeTiltRead(ILogger logger, double degrees, int multiplexerChannel, int deviceAddress);

        [LoggerMessage(EventId = 4004, Level = LogLevel.Debug, Message = "Fake current read {Milliamps} mA on I2C channel {MultiplexerChannel} address {DeviceAddress}.")]
        internal static partial void FakeCurrentRead(ILogger logger, double milliamps, int multiplexerChannel, int deviceAddress);

        [LoggerMessage(EventId = 4011, Level = LogLevel.Information, Message = "GPIO drive {Direction} on pins up={MoveUpPin} down={MoveDownPin}.")]
        internal static partial void GpioDrive(ILogger logger, SteeringDirection direction, int moveUpPin, int moveDownPin);

        [LoggerMessage(EventId = 4012, Level = LogLevel.Information, Message = "GPIO stop on pins up={MoveUpPin} down={MoveDownPin}.")]
        internal static partial void GpioStop(ILogger logger, int moveUpPin, int moveDownPin);

        [LoggerMessage(EventId = 4013, Level = LogLevel.Debug, Message = "I2C tilt read {Degrees}° on channel {MultiplexerChannel} address {DeviceAddress}.")]
        internal static partial void I2cTiltRead(ILogger logger, double degrees, int multiplexerChannel, int deviceAddress);

        [LoggerMessage(EventId = 4014, Level = LogLevel.Debug, Message = "I2C current read {Milliamps} mA on channel {MultiplexerChannel} address {DeviceAddress}.")]
        internal static partial void I2cCurrentRead(ILogger logger, double milliamps, int multiplexerChannel, int deviceAddress);

        [LoggerMessage(EventId = 4030, Level = LogLevel.Information, Message = "Persisted device token to {Path}.")]
        internal static partial void DeviceTokenPersisted(ILogger logger, string path);

        [LoggerMessage(EventId = 4031, Level = LogLevel.Warning, Message = "Failed to load persisted device token from {Path}.")]
        internal static partial void DeviceTokenLoadFailed(ILogger logger, string path, Exception exception);

        [LoggerMessage(EventId = 4032, Level = LogLevel.Warning, Message = "Failed to restrict permissions on device token file {Path}; the token remains readable to the process owner only via inherited directory ACLs.")]
        internal static partial void DeviceTokenPermissionAdjustFailed(ILogger logger, string path, Exception exception);
    }
}
