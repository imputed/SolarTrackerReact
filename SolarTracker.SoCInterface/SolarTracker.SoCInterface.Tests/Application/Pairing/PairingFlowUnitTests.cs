using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Moq;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Application.HardwareTypes;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.SoCInterface.Tests.Application.Pairing;

public sealed class PairingFlowUnitTests
{
    private const int IntervalSeconds = 5;
    private const int ExpiresInSeconds = 60;
    private const int MaxConsecutiveTransportFailures = 5;
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(IntervalSeconds);

    [Fact]
    public async Task RunAsync_PersistsTokenAndUpdatesHolder_WhenPollReturnsApproved()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        client
            .Setup(c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(BuildStartResponse());
        client
            .Setup(c => c.PollAsync("device-code", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PairingPollResultDto(PairingTokenStatus.Approved, "issued-token", []));

        Mock<IDeviceTokenStore> store = new();
        store
            .Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);
        DeviceTokenHolder holder = new();

        PairingFlow flow = new(
            client.Object,
            BuildPassingHardwareTypeCatalogValidator().Object,
            BuildOptions(),
            store.Object,
            holder,
            timeProvider,
            NullLogger<PairingFlow>.Instance);

        Task run = flow.RunAsync(CancellationToken.None);
        await DriveUntilCompleted(run, timeProvider);

        Assert.Equal("issued-token", holder.Current);
        store.Verify(s => s.SaveAsync("issued-token", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RunAsync_RestartsLoop_WhenPollReturnsDenied()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        client
            .SetupSequence(c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(BuildStartResponse("device-1", "USERCODE"))
            .ReturnsAsync(BuildStartResponse("device-2", "USERCODE2"));
        client
            .Setup(c => c.PollAsync("device-1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PairingPollResultDto(PairingTokenStatus.Denied, null, []));
        client
            .Setup(c => c.PollAsync("device-2", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PairingPollResultDto(PairingTokenStatus.Approved, "issued-token", []));

        Mock<IDeviceTokenStore> store = new();
        store
            .Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);
        DeviceTokenHolder holder = new();

        PairingFlow flow = new(
            client.Object,
            BuildPassingHardwareTypeCatalogValidator().Object,
            BuildOptions(),
            store.Object,
            holder,
            timeProvider,
            NullLogger<PairingFlow>.Instance);

        Task run = flow.RunAsync(CancellationToken.None);
        await DriveUntilCompleted(run, timeProvider);

        Assert.Equal("issued-token", holder.Current);
        client.Verify(
            c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()),
            Times.Exactly(2));
    }

    [Fact]
    public async Task RunAsync_LogsBackendUnreachableAndRetries_WhenStartThrowsHttpRequestException()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        client
            .SetupSequence(c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("Connection refused"))
            .ReturnsAsync(BuildStartResponse());
        client
            .Setup(c => c.PollAsync("device-code", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PairingPollResultDto(PairingTokenStatus.Approved, "issued-token", []));

        Mock<IDeviceTokenStore> store = new();
        store
            .Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);
        DeviceTokenHolder holder = new();

        Mock<ILogger<PairingFlow>> logger = new();
        logger.Setup(x => x.IsEnabled(It.IsAny<LogLevel>())).Returns(true);

        PairingFlow flow = new(
            client.Object,
            BuildPassingHardwareTypeCatalogValidator().Object,
            BuildOptions(),
            store.Object,
            holder,
            timeProvider,
            logger.Object);

        Task run = flow.RunAsync(CancellationToken.None);
        await DriveUntilCompleted(run, timeProvider);

        Assert.Equal("issued-token", holder.Current);
        client.Verify(
            c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()),
            Times.Exactly(2));
        VerifyLogged(logger, LogLevel.Error, expectedEventId: 3049, Times.Once());
    }

    [Fact]
    public async Task RunAsync_LogsBackendUnreachableAndRetries_WhenStartThrowsTaskCanceledException()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        client
            .SetupSequence(c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TaskCanceledException("HTTP timeout"))
            .ReturnsAsync(BuildStartResponse());
        client
            .Setup(c => c.PollAsync("device-code", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PairingPollResultDto(PairingTokenStatus.Approved, "issued-token", []));

        Mock<IDeviceTokenStore> store = new();
        store
            .Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);
        DeviceTokenHolder holder = new();

        Mock<ILogger<PairingFlow>> logger = new();
        logger.Setup(x => x.IsEnabled(It.IsAny<LogLevel>())).Returns(true);

        PairingFlow flow = new(
            client.Object,
            BuildPassingHardwareTypeCatalogValidator().Object,
            BuildOptions(),
            store.Object,
            holder,
            timeProvider,
            logger.Object);

        Task run = flow.RunAsync(CancellationToken.None);
        await DriveUntilCompleted(run, timeProvider);

        Assert.Equal("issued-token", holder.Current);
        VerifyLogged(logger, LogLevel.Error, expectedEventId: 3049, Times.Once());
    }

    [Fact]
    public async Task RunAsync_ThrowsBackendUnreachableAndLogsCritical_AfterMaxConsecutiveTransportFailures()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        client
            .Setup(c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("Connection refused"));

        Mock<IDeviceTokenStore> store = new();
        DeviceTokenHolder holder = new();

        Mock<ILogger<PairingFlow>> logger = new();
        logger.Setup(x => x.IsEnabled(It.IsAny<LogLevel>())).Returns(true);

        PairingFlow flow = new(
            client.Object,
            BuildPassingHardwareTypeCatalogValidator().Object,
            BuildOptions(),
            store.Object,
            holder,
            timeProvider,
            logger.Object);

        Task run = flow.RunAsync(CancellationToken.None);
        BackendUnreachableException ex = await Assert.ThrowsAsync<BackendUnreachableException>(
            () => DriveUntilCompleted(run, timeProvider));

        Assert.Equal(MaxConsecutiveTransportFailures, ex.Attempts);
        client.Verify(
            c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()),
            Times.Exactly(MaxConsecutiveTransportFailures));
        VerifyLogged(logger, LogLevel.Error, expectedEventId: 3049, Times.Exactly(MaxConsecutiveTransportFailures - 1));
        VerifyLogged(logger, LogLevel.Critical, expectedEventId: 3050, Times.Once());
        store.Verify(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RunAsync_ThrowsAndDoesNotStartPairing_WhenConfiguredHardwareTypeIsMissingFromBackendCatalog()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 5, 13, 12, 0, 0, TimeSpan.Zero));
        Mock<ISoCPairingClient> client = new();
        Mock<IHardwareTypeCatalogValidator> hardwareTypeCatalogValidator = new();
        hardwareTypeCatalogValidator
            .Setup(v => v.ValidateAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HardwareTypeCatalogValidationException(["UNKNOWN"]));

        Mock<IDeviceTokenStore> store = new();
        DeviceTokenHolder holder = new();
        Mock<ILogger<PairingFlow>> logger = new();
        logger.Setup(x => x.IsEnabled(It.IsAny<LogLevel>())).Returns(true);

        PairingFlow flow = new(
            client.Object,
            hardwareTypeCatalogValidator.Object,
            BuildOptions(),
            store.Object,
            holder,
            timeProvider,
            logger.Object);

        Task run = flow.RunAsync(CancellationToken.None);

        await Assert.ThrowsAsync<HardwareTypeCatalogValidationException>(() => run);
        client.Verify(
            c => c.StartAsync(It.IsAny<PairingStartRequestDto>(), It.IsAny<CancellationToken>()),
            Times.Never);
        store.Verify(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        VerifyLogged(logger, LogLevel.Critical, expectedEventId: 3051, Times.Once());
    }

    private static PairingStartResponseDto BuildStartResponse(
        string deviceCode = "device-code",
        string userCode = "USERCODE") =>
        new(
            deviceCode,
            userCode,
            userCode,
            "/pairings",
            IntervalSeconds,
            ExpiresInSeconds);

    private static Mock<IHardwareTypeCatalogValidator> BuildPassingHardwareTypeCatalogValidator()
    {
        Mock<IHardwareTypeCatalogValidator> validator = new();
        validator
            .Setup(v => v.ValidateAsync(It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);
        return validator;
    }

    private static IOptions<SoCInterfaceClientOptions> BuildOptions() =>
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
                    LinearMotors = [new LinearMotorPinOptions { Type = "L298N", LinearMotorId = 1, MoveUpPin = 17, MoveDownPin = 27 }],
                },
            ],
        });

    private static async Task DriveUntilCompleted(Task task, FakeTimeProvider timeProvider)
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

    private static void VerifyLogged<T>(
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
