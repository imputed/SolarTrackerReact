using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Moq;
using SolarTracker.SoCInterface.Application.HardwareTypes;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.SoCInterface.Tests.Application.Pairing;

internal static class PairingFlowUnitTestSupport
{
    internal const int IntervalSeconds = 5;
    internal const int ExpiresInSeconds = 60;
    internal const int MaxConsecutiveTransportFailures = 5;
    internal static readonly TimeSpan Interval = TimeSpan.FromSeconds(IntervalSeconds);

    internal static PairingStartResponseDto BuildStartResponse(
        string deviceCode = "device-code",
        string userCode = "USERCODE") =>
        new(
            deviceCode,
            userCode,
            userCode,
            "/pairings",
            IntervalSeconds,
            ExpiresInSeconds);

    internal static Mock<IHardwareTypeCatalogValidator> BuildPassingHardwareTypeCatalogValidator()
    {
        Mock<IHardwareTypeCatalogValidator> validator = new();
        validator
            .Setup(v => v.ValidateAsync(It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);
        return validator;
    }

    internal static IOptions<SoCInterfaceClientOptions> BuildOptions() =>
        Options.Create(new SoCInterfaceClientOptions
        {
            HardwareConfigurationGuid = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            PinSets =
            [
                new GpioPinSetOptions
                {
                    SolarModuleGuid = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    TiltSensor = new I2cSensorOptions { Type = "MPU6050", MultiplexerChannel = 0, DeviceAddress = 104 },
                    CurrentSensor = new I2cSensorOptions { Type = "INA219", MultiplexerChannel = 1, DeviceAddress = 64 },
                    LinearMotors = [new LinearMotorPinOptions { Type = "L298N", MoveUpPin = 17, MoveDownPin = 27 }],
                },
            ],
        });

    internal static async Task DriveUntilCompleted(Task task, FakeTimeProvider timeProvider)
    {
        for (int i = 0; i < 200; i++)
        {
            if (task.IsCompleted)
                break;

            await Task.Yield();
            timeProvider.Advance(Interval);
        }

        await task.WaitAsync(TimeSpan.FromSeconds(5));
    }

    internal static void VerifyLogged<T>(
        Mock<ILogger<T>> loggerMock,
        LogLevel expectedLevel,
        int expectedEventId,
        Times times)
    {
        loggerMock.Verify(x => x.Log(
                expectedLevel,
                It.Is<EventId>(eid => eid.Id == expectedEventId),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            times);
    }
}
