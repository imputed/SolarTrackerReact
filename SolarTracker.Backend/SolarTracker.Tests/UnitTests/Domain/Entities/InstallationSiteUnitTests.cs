using Moq;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.Errors;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Domain.Entities;

public sealed class InstallationSiteUnitTests
{
    [Fact]
    public async Task OptimizeAsync_ShouldReturnSuccess_WhenAllSolarPanelsReachTargetPosition()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        TiltMeasuringUnit firstUnit = new() { Id = 3, SolarPanelId = 10, GpioPin = 17 };
        TiltMeasuringUnit secondUnit = new() { Id = 4, SolarPanelId = 11, GpioPin = 18 };
        InstallationSite installationSite = new()
        {
            Id = 4,
            Name = "North site",
            Latitude = 50.1m,
            Longitude = 8.6m,
            SolarPanels =
            [
                new SolarPanel
                {
                    Id = 10,
                    InstallationSiteId = 4,
                    TiltMeasuringUnit = firstUnit,
                    SolarTrackingConfiguration = new SolarTrackingConfiguration { SolarPanelId = 10 },
                    LinearMotors = [new LinearMotor { Id = 30, SolarPanelId = 10, MoveUpGpioPin = 11, MoveDownGpioPin = 12 }],
                },
                new SolarPanel
                {
                    Id = 11,
                    InstallationSiteId = 4,
                    TiltMeasuringUnit = secondUnit,
                    SolarTrackingConfiguration = new SolarTrackingConfiguration { SolarPanelId = 11 },
                    LinearMotors = [new LinearMotor { Id = 31, SolarPanelId = 11, MoveUpGpioPin = 13, MoveDownGpioPin = 14 }],
                },
            ],
        };
        DateTimeOffset timestamp = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        DateTime arrived = new(2026, 12, 21, 12, 0, 1, DateTimeKind.Utc);
        Mock<ISolarOptimalPositionCalculator> calculator = new();
        Mock<IPanelMovementExecutor> executor = new();
        calculator.Setup(x => x.CalculateOptimalPosition(50.1m, 8.6m, timestamp)).Returns(35d);
        executor.Setup(x => x.MoveToTargetAsync(It.IsAny<SolarPanel>(), 4, 35d, It.IsAny<SolarTrackingConfiguration>(), cancellationToken))
            .Returns(ValueTask.FromResult(SolarPanelMoveResult.Success(new TiltMeasurement(35d, arrived))));

        InstallationSiteOptimizationResult result = await installationSite.OptimizeAsync(
            calculator.Object,
            timestamp,
            executor.Object,
            cancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(InstallationSiteOptimizationResultStatus.Success, result.Status);
        executor.Verify(
            x => x.MoveToTargetAsync(It.Is<SolarPanel>(p => p.Id == 10), 4, 35d, It.IsAny<SolarTrackingConfiguration>(), cancellationToken),
            Times.Once);
        executor.Verify(
            x => x.MoveToTargetAsync(It.Is<SolarPanel>(p => p.Id == 11), 4, 35d, It.IsAny<SolarTrackingConfiguration>(), cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task OptimizeAsync_ShouldReturnValidationFailure_WhenSolarPanelCannotMove()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        InstallationSite installationSite = new()
        {
            Id = 4,
            Name = "North site",
            Latitude = 50.1m,
            Longitude = 8.6m,
            SolarPanels =
            [
                new SolarPanel
                {
                    Id = 10,
                    InstallationSiteId = 4,
                    SolarTrackingConfiguration = new SolarTrackingConfiguration { SolarPanelId = 10 },
                },
            ],
        };
        DateTimeOffset timestamp = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        Mock<ISolarOptimalPositionCalculator> calculator = new();
        Mock<IPanelMovementExecutor> executor = new(MockBehavior.Strict);
        calculator.Setup(x => x.CalculateOptimalPosition(50.1m, 8.6m, timestamp)).Returns(35d);

        InstallationSiteOptimizationResult result = await installationSite.OptimizeAsync(
            calculator.Object,
            timestamp,
            executor.Object,
            cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal(InstallationSiteOptimizationResultStatus.SolarPanelValidationFailed, result.Status);
        Assert.Equal(10, result.FailedSolarPanelId);
        Assert.Equal(SolarPanelMovementValidationResult.TiltMeasuringUnitMissing, result.ValidationResult);
        executor.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task OptimizeAsync_ShouldReturnMovementFailure_WhenExecutorReportsFailure()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        TiltMeasuringUnit tiltMeasuringUnit = new() { Id = 3, SolarPanelId = 10, GpioPin = 17 };
        InstallationSite installationSite = new()
        {
            Id = 4,
            Name = "North site",
            Latitude = 50.1m,
            Longitude = 8.6m,
            SolarPanels =
            [
                new SolarPanel
                {
                    Id = 10,
                    InstallationSiteId = 4,
                    TiltMeasuringUnit = tiltMeasuringUnit,
                    SolarTrackingConfiguration = new SolarTrackingConfiguration { SolarPanelId = 10 },
                    LinearMotors = [new LinearMotor { Id = 30, SolarPanelId = 10, MoveUpGpioPin = 11, MoveDownGpioPin = 12 }],
                },
            ],
        };
        DateTimeOffset timestamp = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        Mock<ISolarOptimalPositionCalculator> calculator = new();
        Mock<IPanelMovementExecutor> executor = new();
        calculator.Setup(x => x.CalculateOptimalPosition(50.1m, 8.6m, timestamp)).Returns(35d);
        executor.Setup(x => x.MoveToTargetAsync(It.IsAny<SolarPanel>(), 4, 35d, It.IsAny<SolarTrackingConfiguration>(), cancellationToken))
            .Returns(ValueTask.FromResult(SolarPanelMoveResult.MovementFailed(30, "motor blocked")));

        InstallationSiteOptimizationResult result = await installationSite.OptimizeAsync(
            calculator.Object,
            timestamp,
            executor.Object,
            cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal(InstallationSiteOptimizationResultStatus.SolarPanelMovementFailed, result.Status);
        Assert.Equal(10, result.FailedSolarPanelId);
        Assert.Equal(SolarPanelMoveResultStatus.MovementFailed, result.MoveResult?.Status);
        Assert.Equal(30, result.MoveResult?.FailedLinearMotorId);
    }

    [Fact]
    public async Task GetPosition_ShouldReturnAverageTiltMeasurement_WhenAllSolarPanelsHaveTiltMeasuringUnits()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        TiltMeasuringUnit firstUnit = new() { Id = 3, SolarPanelId = 10, GpioPin = 17 };
        TiltMeasuringUnit secondUnit = new() { Id = 4, SolarPanelId = 11, GpioPin = 18 };
        InstallationSite installationSite = new()
        {
            Id = 4,
            Name = "North site",
            Latitude = 50.1m,
            Longitude = 8.6m,
            SolarPanels =
            [
                new SolarPanel { Id = 10, InstallationSiteId = 4, TiltMeasuringUnit = firstUnit },
                new SolarPanel { Id = 11, InstallationSiteId = 4, TiltMeasuringUnit = secondUnit },
            ],
        };
        DateTime firstTimestamp = new(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc);
        DateTime secondTimestamp = new(2026, 12, 21, 12, 0, 2, DateTimeKind.Utc);
        Mock<ITiltMeasuringUnitPositionReader> positionReader = new();
        positionReader.Setup(x => x.GetCurrentPositionAsync(firstUnit, 4, cancellationToken))
            .Returns(ValueTask.FromResult(new TiltMeasurement(10d, firstTimestamp)));
        positionReader.Setup(x => x.GetCurrentPositionAsync(secondUnit, 4, cancellationToken))
            .Returns(ValueTask.FromResult(new TiltMeasurement(20d, secondTimestamp)));

        TiltMeasurement result = await installationSite.GetPosition(positionReader.Object, cancellationToken);

        Assert.Equal(15d, result.Degrees);
        Assert.Equal(secondTimestamp, result.Timestamp);
    }

    [Fact]
    public async Task GetPosition_ShouldThrow_WhenSolarPanelDoesNotHaveTiltMeasuringUnit()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        InstallationSite installationSite = new()
        {
            Id = 4,
            Name = "North site",
            Latitude = 50.1m,
            Longitude = 8.6m,
            SolarPanels =
            [
                new SolarPanel { Id = 10, InstallationSiteId = 4, TiltMeasuringUnit = null },
            ],
        };
        Mock<ITiltMeasuringUnitPositionReader> positionReader = new();

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => installationSite.GetPosition(positionReader.Object, cancellationToken).AsTask());

        Assert.Equal(DomainTextCatalog.SolarPanel.PositionRequiresTiltMeasuringUnit(), exception.Message);
    }

    [Fact]
    public void GetOptimalPosition_ShouldDelegateCoordinatesAndTimestampToCalculator_WhenInvoked()
    {
        InstallationSite installationSite = new()
        {
            Id = 4,
            Name = "North site",
            Latitude = 50.1m,
            Longitude = 8.6m,
        };
        DateTimeOffset timestamp = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        Mock<ISolarOptimalPositionCalculator> calculator = new();
        calculator.Setup(x => x.CalculateOptimalPosition(50.1m, 8.6m, timestamp)).Returns(37.5d);

        double result = installationSite.GetOptimalPosition(calculator.Object, timestamp);

        Assert.Equal(37.5d, result);
    }
}
