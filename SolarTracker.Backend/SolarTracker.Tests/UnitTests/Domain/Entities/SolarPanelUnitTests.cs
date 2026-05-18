using Moq;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.Errors;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Domain.Entities;

public sealed class SolarPanelUnitTests
{
    private static readonly Guid SolarModuleGuid = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public async Task GetPosition_ShouldReturnTiltMeasurement_WhenTiltMeasuringUnitExists()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        TiltMeasuringUnit tiltMeasuringUnit = new() { Id = 3, SolarPanelId = 10, GpioPin = 17 };
        SolarPanel solarPanel = new()
        {
            Id = 10,
            InstallationSiteId = 4,
            SolarModuleGuid = SolarModuleGuid,
            TiltMeasuringUnit = tiltMeasuringUnit,
        };
        TiltMeasurement expected = new(12.5d, new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
        Mock<ITiltMeasuringUnitPositionReader> positionReader = new();
        positionReader.Setup(x => x.GetCurrentPositionAsync(tiltMeasuringUnit, 4, SolarModuleGuid, cancellationToken))
            .Returns(ValueTask.FromResult(expected));

        TiltMeasurement result = await solarPanel.GetPosition(positionReader.Object, cancellationToken);

        Assert.Equal(expected, result);
        positionReader.Verify(
            x => x.GetCurrentPositionAsync(tiltMeasuringUnit, 4, SolarModuleGuid, cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task GetPosition_ShouldThrow_WhenTiltMeasuringUnitDoesNotExist()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        SolarPanel solarPanel = new()
        {
            Id = 10,
            InstallationSiteId = 4,
            TiltMeasuringUnit = null,
        };
        Mock<ITiltMeasuringUnitPositionReader> positionReader = new();

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => solarPanel.GetPosition(positionReader.Object, cancellationToken).AsTask());

        Assert.Equal(DomainTextCatalog.SolarPanel.PositionRequiresTiltMeasuringUnit(), exception.Message);
    }

    [Fact]
    public void ValidateSolarPanelForMovement_ReturnsValid_WhenTiltUnitAndMotorsArePresent()
    {
        SolarPanel solarPanel = new()
        {
            Id = 10,
            InstallationSiteId = 4,
            TiltMeasuringUnit = new TiltMeasuringUnit { Id = 3, SolarPanelId = 10, GpioPin = 17 },
            LinearMotors = [new LinearMotor { Id = 20, SolarPanelId = 10, MoveUpGpioPin = 11, MoveDownGpioPin = 12 }],
        };

        SolarPanelMovementValidationResult result = solarPanel.ValidateSolarPanelForMovement();

        Assert.Equal(SolarPanelMovementValidationResult.Valid, result);
    }

    [Fact]
    public void ValidateSolarPanelForMovement_ReturnsTiltMeasuringUnitMissing_WhenTiltUnitIsNull()
    {
        SolarPanel solarPanel = new()
        {
            Id = 10,
            InstallationSiteId = 4,
            TiltMeasuringUnit = null,
            LinearMotors = [new LinearMotor { Id = 20, SolarPanelId = 10, MoveUpGpioPin = 11, MoveDownGpioPin = 12 }],
        };

        SolarPanelMovementValidationResult result = solarPanel.ValidateSolarPanelForMovement();

        Assert.Equal(SolarPanelMovementValidationResult.TiltMeasuringUnitMissing, result);
    }

    [Fact]
    public void ValidateSolarPanelForMovement_ReturnsLinearMotorsMissing_WhenNoMotorsPresent()
    {
        SolarPanel solarPanel = new()
        {
            Id = 10,
            InstallationSiteId = 4,
            TiltMeasuringUnit = new TiltMeasuringUnit { Id = 3, SolarPanelId = 10, GpioPin = 17 },
            LinearMotors = [],
        };

        SolarPanelMovementValidationResult result = solarPanel.ValidateSolarPanelForMovement();

        Assert.Equal(SolarPanelMovementValidationResult.LinearMotorsMissing, result);
    }

    [Fact]
    public async Task OptimizeAsync_ShouldReturnDisabled_WhenTrackingConfigurationIsDisabled()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        SolarPanel solarPanel = BuildOptimizablePanel(enabled: false);
        DateTimeOffset timestamp = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        Mock<ISolarOptimalPositionCalculator> calculator = new(MockBehavior.Strict);
        Mock<IPanelMovementExecutor> executor = new(MockBehavior.Strict);

        SolarPanelOptimizationResult result = await solarPanel.OptimizeAsync(
            calculator.Object,
            timestamp,
            executor.Object,
            cancellationToken);

        Assert.Equal(SolarPanelOptimizationResultStatus.Disabled, result.Status);
        Assert.True(result.IsDisabled);
    }

    [Fact]
    public async Task OptimizeAsync_ShouldReturnValidationFailed_WhenTiltMeasuringUnitMissing()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        SolarPanel solarPanel = BuildOptimizablePanel(enabled: true);
        solarPanel.TiltMeasuringUnit = null;
        DateTimeOffset timestamp = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        Mock<ISolarOptimalPositionCalculator> calculator = new(MockBehavior.Strict);
        Mock<IPanelMovementExecutor> executor = new(MockBehavior.Strict);

        SolarPanelOptimizationResult result = await solarPanel.OptimizeAsync(
            calculator.Object,
            timestamp,
            executor.Object,
            cancellationToken);

        Assert.Equal(SolarPanelOptimizationResultStatus.ValidationFailed, result.Status);
        Assert.Equal(SolarPanelMovementValidationResult.TiltMeasuringUnitMissing, result.ValidationResult);
    }

    [Fact]
    public async Task OptimizeAsync_ShouldReturnSuccess_WhenExecutorReportsSuccess()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        SolarPanel solarPanel = BuildOptimizablePanel(enabled: true);
        DateTimeOffset timestamp = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        DateTime arrived = new(2026, 12, 21, 12, 0, 1, DateTimeKind.Utc);
        Mock<ISolarOptimalPositionCalculator> calculator = new();
        Mock<IPanelMovementExecutor> executor = new();
        calculator.Setup(x => x.CalculateOptimalPosition(50.1m, 8.6m, timestamp)).Returns(35d);
        executor.Setup(x => x.MoveToTargetAsync(solarPanel, 35d, cancellationToken))
            .Returns(ValueTask.FromResult(SolarPanelMoveResult.Success(new TiltMeasurement(35d, arrived))));

        SolarPanelOptimizationResult result = await solarPanel.OptimizeAsync(
            calculator.Object,
            timestamp,
            executor.Object,
            cancellationToken);

        Assert.Equal(SolarPanelOptimizationResultStatus.Success, result.Status);
        Assert.True(result.IsSuccess);
        executor.Verify(x => x.MoveToTargetAsync(solarPanel, 35d, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task OptimizeAsync_ShouldReturnMovementFailed_WhenExecutorReportsFailure()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        SolarPanel solarPanel = BuildOptimizablePanel(enabled: true);
        DateTimeOffset timestamp = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        Mock<ISolarOptimalPositionCalculator> calculator = new();
        Mock<IPanelMovementExecutor> executor = new();
        calculator.Setup(x => x.CalculateOptimalPosition(50.1m, 8.6m, timestamp)).Returns(35d);
        executor.Setup(x => x.MoveToTargetAsync(solarPanel, 35d, cancellationToken))
            .Returns(ValueTask.FromResult(SolarPanelMoveResult.MovementFailed(30, "motor blocked")));

        SolarPanelOptimizationResult result = await solarPanel.OptimizeAsync(
            calculator.Object,
            timestamp,
            executor.Object,
            cancellationToken);

        Assert.Equal(SolarPanelOptimizationResultStatus.MovementFailed, result.Status);
        Assert.Equal(SolarPanelMoveResultStatus.MovementFailed, result.MoveResult?.Status);
        Assert.Equal(30, result.MoveResult?.FailedLinearMotorId);
    }

    private static SolarPanel BuildOptimizablePanel(bool enabled) =>
        new()
        {
            Id = 10,
            InstallationSiteId = 4,
            InstallationSite = new InstallationSite
            {
                Id = 4,
                Name = "Primary site",
                Latitude = 50.1m,
                Longitude = 8.6m,
            },
            SolarTrackingConfiguration = new SolarTrackingConfiguration
            {
                SolarPanelId = 10,
                Enabled = enabled,
            },
            TiltMeasuringUnit = new TiltMeasuringUnit { Id = 3, SolarPanelId = 10, GpioPin = 17 },
            LinearMotors = [new LinearMotor { Id = 30, SolarPanelId = 10, MoveUpGpioPin = 11, MoveDownGpioPin = 12 }],
        };
}
