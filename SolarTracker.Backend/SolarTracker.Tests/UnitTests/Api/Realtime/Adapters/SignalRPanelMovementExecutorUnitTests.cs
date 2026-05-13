using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Api.Realtime;
using SolarTracker.Api.Realtime.Adapters;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Realtime;
using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Api.Realtime.Adapters;

public sealed class SignalRPanelMovementExecutorUnitTests
{
    private const int InstallationSiteId = 4;
    private const string ConnectionId = "conn-soc-1";

    [Fact]
    public async Task MoveToTargetAsync_ShouldThrow_WhenInstallationSiteHasNoConnectedDevice()
    {
        Mock<IHubContext<SoCInterfaceHub>> hubContext = new();
        Mock<ISoCConnectionRegistry> registry = new();
        registry.Setup(x => x.GetConnectionIdByInstallationSite(InstallationSiteId))
            .Returns((string?)null);

        SignalRPanelMovementExecutor sut = new(
            hubContext.Object,
            registry.Object,
            NullLogger<SignalRPanelMovementExecutor>.Instance);
        SolarPanel panel = BuildPanel();

        SoCDeviceNotConnectedException exception = await Assert.ThrowsAsync<SoCDeviceNotConnectedException>(
            () => sut.MoveToTargetAsync(panel, 35d, CancellationToken.None).AsTask());

        Assert.Equal(InstallationSiteId, exception.InstallationSiteId);
    }

    [Fact]
    public async Task MoveToTargetAsync_ShouldDispatchOrderedMotorPinAssignmentsAndUnwrapSuccessResponse_WhenDeviceConnected()
    {
        DateTime sampledAt = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);
        MovePanelToTargetResponse response = new(
            Outcome: PanelMoveOutcome.Success,
            FinalDegrees: 35d,
            FinalTimestampUtc: sampledAt,
            FailedMotorId: null,
            FailureMessage: null,
            RecoveryFailureMessage: null);

        Mock<IHubContext<SoCInterfaceHub>> hubContext = new();
        Mock<IHubClients> hubClients = new();
        Mock<ISingleClientProxy> proxy = new();
        Mock<ISoCConnectionRegistry> registry = new();
        registry.Setup(x => x.GetConnectionIdByInstallationSite(InstallationSiteId)).Returns(ConnectionId);
        hubContext.SetupGet(x => x.Clients).Returns(hubClients.Object);
        hubClients.Setup(x => x.Client(ConnectionId)).Returns(proxy.Object);

        SolarPanel panel = BuildPanel(motorsInReverseOrder: true);

        proxy.Setup(x => x.InvokeCoreAsync<MovePanelToTargetResponse>(
                SoCInterfaceHubMethods.Client.MovePanelToTarget,
                It.Is<object?[]>(args => MatchesExpectedRequest(args, panel, 35d)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        Mock<ILogger<SignalRPanelMovementExecutor>> loggerMock = new();
        loggerMock.Setup(x => x.IsEnabled(It.IsAny<LogLevel>())).Returns(true);
        SignalRPanelMovementExecutor sut = new(hubContext.Object, registry.Object, loggerMock.Object);

        SolarPanelMoveResult result = await sut.MoveToTargetAsync(
            panel,
            35d,
            CancellationToken.None);

        Assert.Equal(SolarPanelMoveResultStatus.Success, result.Status);
        Assert.Equal(35d, result.Measurement?.Degrees);
        Assert.Equal(sampledAt, result.Measurement?.Timestamp);

        VerifyInformationLogged(loggerMock, expectedEventId: 3201);
        VerifyInformationLogged(loggerMock, expectedEventId: 3202);
    }

    [Fact]
    public async Task MoveToTargetAsync_ShouldMapMovementRecoveryFailedOutcome_WhenSocReportsFailure()
    {
        DateTime sampledAt = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);
        MovePanelToTargetResponse response = new(
            Outcome: PanelMoveOutcome.MovementRecoveryFailed,
            FinalDegrees: 12.3d,
            FinalTimestampUtc: sampledAt,
            FailedMotorId: 31,
            FailureMessage: "motor blocked",
            RecoveryFailureMessage: "revert failed");

        Mock<IHubContext<SoCInterfaceHub>> hubContext = new();
        Mock<IHubClients> hubClients = new();
        Mock<ISingleClientProxy> proxy = new();
        Mock<ISoCConnectionRegistry> registry = new();
        registry.Setup(x => x.GetConnectionIdByInstallationSite(InstallationSiteId)).Returns(ConnectionId);
        hubContext.SetupGet(x => x.Clients).Returns(hubClients.Object);
        hubClients.Setup(x => x.Client(ConnectionId)).Returns(proxy.Object);
        proxy.Setup(x => x.InvokeCoreAsync<MovePanelToTargetResponse>(
                SoCInterfaceHubMethods.Client.MovePanelToTarget,
                It.IsAny<object?[]>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        SolarPanel panel = BuildPanel();
        SignalRPanelMovementExecutor sut = new(
            hubContext.Object,
            registry.Object,
            NullLogger<SignalRPanelMovementExecutor>.Instance);

        SolarPanelMoveResult result = await sut.MoveToTargetAsync(
            panel,
            35d,
            CancellationToken.None);

        Assert.Equal(SolarPanelMoveResultStatus.MovementRecoveryFailed, result.Status);
        Assert.Equal(31, result.FailedLinearMotorId);
        Assert.Equal("motor blocked", result.FailureMessage);
        Assert.Equal("revert failed", result.RecoveryFailureMessage);
        Assert.Equal(12.3d, result.Measurement?.Degrees);
    }

    private static SolarPanel BuildPanel(bool motorsInReverseOrder = false)
    {
        LinearMotor first = new() { Id = 30, SolarPanelId = 10, MoveUpGpioPin = 11, MoveDownGpioPin = 12 };
        LinearMotor second = new() { Id = 31, SolarPanelId = 10, MoveUpGpioPin = 13, MoveDownGpioPin = 14 };
        return new SolarPanel
        {
            Id = 10,
            InstallationSiteId = InstallationSiteId,
            TiltMeasuringUnit = new TiltMeasuringUnit { Id = 3, SolarPanelId = 10, GpioPin = 17 },
            SolarTrackingConfiguration = new SolarTrackingConfiguration
            {
                SolarPanelId = 10,
                PositionThresholdDegrees = 0.5d,
                StepDurationMs = 250,
                MaxAdjustmentSteps = 8,
            },
            LinearMotors = motorsInReverseOrder ? [second, first] : [first, second],
        };
    }

    private static bool MatchesExpectedRequest(object?[] args, SolarPanel panel, double targetDegrees)
    {
        if (args.Length != 1 || args[0] is not MovePanelToTargetRequest request)
            return false;

        SolarTrackingConfiguration config = panel.SolarTrackingConfiguration!;
        if (request.TargetDegrees != targetDegrees
            || request.ThresholdDegrees != config.PositionThresholdDegrees
            || request.StepDurationMs != config.StepDurationMs
            || request.MaxAdjustmentSteps != config.MaxAdjustmentSteps
            || request.TiltSensorGpioPin != panel.TiltMeasuringUnit!.GpioPin)
        {
            return false;
        }

        return request.Motors.Count == 2
            && request.Motors[0] == new MotorPinAssignment(30, 11, 12)
            && request.Motors[1] == new MotorPinAssignment(31, 13, 14);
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
