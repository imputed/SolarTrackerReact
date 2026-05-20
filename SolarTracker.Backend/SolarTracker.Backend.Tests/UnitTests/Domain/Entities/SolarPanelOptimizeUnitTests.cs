using Moq;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.Enums;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Domain.Entities;

public sealed class SolarPanelOptimizeUnitTests
{
    [Fact]
    public async Task OptimizeAsync_ShouldReturnDisabled_WhenTrackingConfigurationIsDisabled()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        SolarPanel solarPanel = SolarPanelOptimizeUnitTestSupport.BuildOptimizablePanel(enabled: false);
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
        SolarPanel solarPanel = SolarPanelOptimizeUnitTestSupport.BuildOptimizablePanel(enabled: true);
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
        SolarPanel solarPanel = SolarPanelOptimizeUnitTestSupport.BuildOptimizablePanel(enabled: true);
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
        SolarPanel solarPanel = SolarPanelOptimizeUnitTestSupport.BuildOptimizablePanel(enabled: true);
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
}
