using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Moq;
using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Application.UseCases;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCInterface.Presentation.Realtime;
using SolarTracker.SoCContracts.Realtime.Contracts.Enums;
using SolarTracker.SoCContracts.Realtime.Contracts.Requests;
using SolarTracker.SoCContracts.Realtime.Contracts.Responses;

namespace SolarTracker.SoCInterface.Tests.Presentation.Realtime;

public sealed class SoCHubMethodBindingsUnitTests
{
    private const int SolarPanelId = 10;
    private static readonly Guid SolarModuleGuid = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public async Task HandleMoveUpAsync_DrivesActuatorAndLogsCommandReceived()
    {
        Mock<ILinearMotorActuator> actuator = new();
        actuator
            .Setup(a => a.DriveAsync(It.IsAny<LinearMotorPinPair>(), SteeringDirection.Up, It.IsAny<CancellationToken>()))
            .Returns(ValueTask.CompletedTask);

        Mock<ILogger<SoCHubMethodBindings>> bindingsLogger = new();
        SoCHubMethodBindings sut = BuildBindings(bindingsLogger, actuator: actuator.Object);

        await sut.HandleMoveUpAsync(
            new SolarPanelHardwareRequest(SolarPanelId, SolarModuleGuid),
            CancellationToken.None);

        actuator.Verify(
            a => a.DriveAsync(It.IsAny<LinearMotorPinPair>(), SteeringDirection.Up, It.IsAny<CancellationToken>()),
            Times.Once);

        VerifyInformationLogged(bindingsLogger, expectedEventId: 5100);
        VerifyInformationLogged(bindingsLogger, expectedEventId: 5104);
    }

    [Fact]
    public async Task HandleReadTiltAsync_ReturnsWireResponseAndLogsQueryReceivedAndResponseReturned()
    {
        DateTime sampledAt = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);
        TiltMeasurement measurement = new(Degrees: 42.5d, TimestampUtc: sampledAt);

        Mock<ITiltSensor> sensor = new();
        sensor
            .Setup(s => s.ReadAsync(It.Is<I2cSensorEndpoint>(e => e.MultiplexerChannel == 0), It.IsAny<CancellationToken>()))
            .ReturnsAsync(measurement);

        Mock<ILogger<SoCHubMethodBindings>> bindingsLogger = new();
        SoCHubMethodBindings sut = BuildBindings(bindingsLogger, tiltSensor: sensor.Object);

        TiltReadResponse response = await sut.HandleReadTiltAsync(
            new SolarPanelHardwareRequest(SolarPanelId, SolarModuleGuid),
            CancellationToken.None);

        Assert.Equal(42.5d, response.Degrees);
        Assert.Equal(sampledAt, response.TimestampUtc);

        VerifyInformationLogged(bindingsLogger, expectedEventId: 5101);
        VerifyInformationLogged(bindingsLogger, expectedEventId: 5102);
    }

    [Fact]
    public async Task HandleReadPanelInstrumentationAsync_ReturnsResponseAndLogsQueryReceivedAndResponseReturned()
    {
        DateTime sampledAt = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);
        TiltMeasurement tilt = new(Degrees: 30.0d, TimestampUtc: sampledAt);
        CurrentMeasurement current = new(Milliamps: 1500d, TimestampUtc: sampledAt);

        Mock<ITiltSensor> tiltSensor = new();
        tiltSensor
            .Setup(s => s.ReadAsync(It.Is<I2cSensorEndpoint>(e => e.MultiplexerChannel == 0), It.IsAny<CancellationToken>()))
            .ReturnsAsync(tilt);
        Mock<ICurrentSensor> currentSensor = new();
        currentSensor
            .Setup(s => s.ReadAsync(It.Is<I2cSensorEndpoint>(e => e.MultiplexerChannel == 1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(current);

        Mock<ILogger<SoCHubMethodBindings>> bindingsLogger = new();
        SoCHubMethodBindings sut = BuildBindings(
            bindingsLogger,
            tiltSensor: tiltSensor.Object,
            currentSensor: currentSensor.Object,
            timeProvider: new FakeTimeProvider(sampledAt));

        ReadPanelInstrumentationResponse response = await sut.HandleReadPanelInstrumentationAsync(
            new ReadPanelInstrumentationRequest(
                InstallationSiteId: 4,
                SolarPanelId: SolarPanelId,
                SolarModuleGuid: SolarModuleGuid),
            CancellationToken.None);

        Assert.Equal(PanelInstrumentationSampleStatus.Complete, response.Status);
        Assert.Equal(30.0d, response.TiltDegrees);
        Assert.Equal(1500d, response.CurrentMilliamps);

        VerifyInformationLogged(bindingsLogger, expectedEventId: 5101);
        VerifyInformationLogged(bindingsLogger, expectedEventId: 5102);
    }

    private static SoCHubMethodBindings BuildBindings(
        Mock<ILogger<SoCHubMethodBindings>> bindingsLogger,
        ILinearMotorActuator? actuator = null,
        ITiltSensor? tiltSensor = null,
        ICurrentSensor? currentSensor = null,
        IStepClock? stepClock = null,
        TimeProvider? timeProvider = null)
    {
        bindingsLogger.Setup(x => x.IsEnabled(It.IsAny<LogLevel>())).Returns(true);

        actuator ??= Mock.Of<ILinearMotorActuator>();
        tiltSensor ??= Mock.Of<ITiltSensor>();
        currentSensor ??= Mock.Of<ICurrentSensor>();
        stepClock ??= Mock.Of<IStepClock>();
        timeProvider ??= TimeProvider.System;
        IGpioPinSetProvider pinSetProvider = BuildPinSetProvider();

        ApplySteeringUseCase apply = new(actuator, pinSetProvider, NullLogger<ApplySteeringUseCase>.Instance);
        StopSteeringUseCase stop = new(actuator, pinSetProvider, NullLogger<StopSteeringUseCase>.Instance);
        ReadTiltUseCase readTilt = new(tiltSensor, pinSetProvider, NullLogger<ReadTiltUseCase>.Instance);
        ReadPanelInstrumentationUseCase readInstrumentation = new(
            tiltSensor,
            currentSensor,
            Options.Create(new SoCInterfaceClientOptions()),
            pinSetProvider,
            timeProvider,
            NullLogger<ReadPanelInstrumentationUseCase>.Instance);
        MovePanelToTargetUseCase movePanel = new(
            tiltSensor,
            actuator,
            stepClock,
            pinSetProvider,
            NullLogger<MovePanelToTargetUseCase>.Instance);

        return new SoCHubMethodBindings(
            apply,
            stop,
            readTilt,
            readInstrumentation,
            movePanel,
            bindingsLogger.Object);
    }

    private static IGpioPinSetProvider BuildPinSetProvider()
    {
        SoCInterfaceClientOptions options = new()
        {
            PinSets =
            [
                new GpioPinSetOptions
                {
                    SolarModuleGuid = SolarModuleGuid,
                    TiltSensor = new I2cSensorOptions { Type = "MPU6050", MultiplexerChannel = 0, DeviceAddress = 104 },
                    CurrentSensor = new I2cSensorOptions { Type = "INA219", MultiplexerChannel = 1, DeviceAddress = 64 },
                    LinearMotors = [new LinearMotorPinOptions { MoveUpPin = 22, MoveDownPin = 23 }],
                },
            ],
        };

        return new ConfiguredGpioPinSetProvider(Options.Create(options));
    }

    private static void VerifyInformationLogged<T>(Mock<ILogger<T>> loggerMock, int expectedEventId)
    {
        loggerMock.Verify(x => x.Log(
                LogLevel.Information,
                It.Is<EventId>(eid => eid.Id == expectedEventId),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
