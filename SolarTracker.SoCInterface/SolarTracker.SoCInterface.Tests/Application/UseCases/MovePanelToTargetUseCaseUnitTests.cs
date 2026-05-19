using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using SolarTracker.SoCInterface.Application.Configuration;
using SolarTracker.SoCInterface.Application.UseCases;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCContracts.Realtime.Contracts.Enums;
using SolarTracker.SoCContracts.Realtime.Contracts.Requests;
using SolarTracker.SoCContracts.Realtime.Contracts.Responses;

namespace SolarTracker.SoCInterface.Tests.Application.UseCases;

public sealed class MovePanelToTargetUseCaseUnitTests
{
    private static readonly Guid SolarModuleGuid = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public async Task ExecuteAsync_DispatchesToCoordinatorAndReturnsSuccessResponse_WhenInitialReadingMatchesTarget()
    {
        const int solarPanelId = 10;
        DateTime sampledAt = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);
        TiltMeasurement measurement = new(45d, sampledAt);

        Mock<ITiltSensor> sensor = new(MockBehavior.Strict);
        Mock<ILinearMotorActuator> actuator = new(MockBehavior.Strict);
        Mock<IStepClock> clock = new(MockBehavior.Strict);

        sensor.Setup(s => s.ReadAsync(It.IsAny<I2cSensorEndpoint>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(measurement);

        MovePanelToTargetUseCase useCase = new(
            sensor.Object,
            actuator.Object,
            clock.Object,
            BuildPinSetProvider(),
            NullLogger<MovePanelToTargetUseCase>.Instance);

        MovePanelToTargetRequest request = new(
            SolarPanelId: solarPanelId,
            SolarModuleGuid: SolarModuleGuid,
            TargetDegrees: 45d,
            ThresholdDegrees: 0.5d,
            StepDurationMs: 250,
            MaxAdjustmentSteps: 5);

        MovePanelToTargetResponse response = await useCase.ExecuteAsync(request, CancellationToken.None);

        Assert.Equal(PanelMoveOutcome.Success, response.Outcome);
        Assert.Equal(45d, response.FinalDegrees);
        Assert.Equal(sampledAt, response.FinalTimestampUtc);
        actuator.VerifyNoOtherCalls();
        clock.VerifyNoOtherCalls();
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
                    LinearMotors = [new LinearMotorPinOptions { MoveUpPin = 11, MoveDownPin = 12 }],
                },
            ],
        };

        return new ConfiguredGpioPinSetProvider(Options.Create(options));
    }
}
