using Moq;
using SolarTracker.Application.Errors;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Results;
using SolarTracker.Application.Services;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class SolarPanelServiceOptimizeUnitTests
{
    [Fact]
    public async Task OptimizeAsync_ShouldReturnNotFound_WhenSolarPanelDoesNotExist()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISolarPanelRepository> repository = new();
        Mock<ISolarPanelQueryHandler> queryHandler = new();
        queryHandler.Setup(x => x.GetByIdAsync(5, cancellationToken))
            .Returns(ValueTask.FromResult<SolarPanel?>(null));

        SolarPanelService service = SolarPanelServiceFixture.BuildService(repository.Object, queryHandler.Object);

        Result result = await service.OptimizeAsync(5, cancellationToken);

        Assert.True(result.IsNotFound);
        Assert.Equal(SolarTrackerErrorCatalog.SolarPanel.NotFound(5), result.Error);
    }

    [Fact]
    public async Task OptimizeAsync_ShouldDispatchMoveAndReturnSuccess_WhenPanelEnabledAndValid()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISolarPanelRepository> repository = new();
        Mock<ISolarPanelQueryHandler> queryHandler = new();
        Mock<IPanelMovementExecutor> executor = new();
        Mock<ISolarOptimalPositionCalculator> calculator = new();
        SolarPanel panel = SolarPanelServiceFixture.BuildOptimizablePanel(enabled: true);
        DateTimeOffset utcNow = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        DateTime arrived = new(2026, 12, 21, 12, 0, 1, DateTimeKind.Utc);
        queryHandler.Setup(x => x.GetByIdAsync(10, cancellationToken))
            .Returns(ValueTask.FromResult<SolarPanel?>(panel));
        calculator.Setup(x => x.CalculateOptimalPosition(50.1m, 8.6m, utcNow)).Returns(35d);
        executor.Setup(x => x.MoveToTargetAsync(panel, 35d, cancellationToken))
            .Returns(ValueTask.FromResult(SolarPanelMoveResult.Success(new TiltMeasurement(35d, arrived))));

        SolarPanelService service = SolarPanelServiceFixture.BuildService(
            repository.Object,
            queryHandler.Object,
            executor.Object,
            calculator.Object,
            new SolarPanelServiceFixture.FixedTimeProvider(utcNow));

        Result result = await service.OptimizeAsync(10, cancellationToken);

        Assert.True(result.IsSuccess);
        executor.Verify(x => x.MoveToTargetAsync(panel, 35d, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task OptimizeAsync_ShouldReturnDisabledFailure_WhenTrackingDisabled()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISolarPanelRepository> repository = new();
        Mock<ISolarPanelQueryHandler> queryHandler = new();
        Mock<IPanelMovementExecutor> executor = new(MockBehavior.Strict);
        Mock<ISolarOptimalPositionCalculator> calculator = new(MockBehavior.Strict);
        SolarPanel panel = SolarPanelServiceFixture.BuildOptimizablePanel(enabled: false);
        queryHandler.Setup(x => x.GetByIdAsync(10, cancellationToken))
            .Returns(ValueTask.FromResult<SolarPanel?>(panel));

        SolarPanelService service = SolarPanelServiceFixture.BuildService(
            repository.Object,
            queryHandler.Object,
            executor.Object,
            calculator.Object);

        Result result = await service.OptimizeAsync(10, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal(SolarTrackerErrorCatalog.SolarPanel.Disabled(10).Code, result.Error?.Code);
        executor.VerifyNoOtherCalls();
        calculator.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task OptimizeAsync_ShouldReturnMovementFailure_WhenExecutorReportsFailure()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISolarPanelRepository> repository = new();
        Mock<ISolarPanelQueryHandler> queryHandler = new();
        Mock<IPanelMovementExecutor> executor = new();
        Mock<ISolarOptimalPositionCalculator> calculator = new();
        SolarPanel panel = SolarPanelServiceFixture.BuildOptimizablePanel(enabled: true);
        DateTimeOffset utcNow = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        queryHandler.Setup(x => x.GetByIdAsync(10, cancellationToken))
            .Returns(ValueTask.FromResult<SolarPanel?>(panel));
        calculator.Setup(x => x.CalculateOptimalPosition(50.1m, 8.6m, utcNow)).Returns(35d);
        executor.Setup(x => x.MoveToTargetAsync(panel, 35d, cancellationToken))
            .Returns(ValueTask.FromResult(SolarPanelMoveResult.MovementFailed(30, "motor blocked")));

        SolarPanelService service = SolarPanelServiceFixture.BuildService(
            repository.Object,
            queryHandler.Object,
            executor.Object,
            calculator.Object,
            new SolarPanelServiceFixture.FixedTimeProvider(utcNow));

        Result result = await service.OptimizeAsync(10, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal("solar-panel-movement-failed", result.Error?.Code);
    }
}
