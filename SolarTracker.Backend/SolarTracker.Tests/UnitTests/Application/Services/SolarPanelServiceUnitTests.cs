using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Application.Dtos.SolarPanel;
using SolarTracker.Application.Errors;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Results;
using SolarTracker.Application.Services;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class SolarPanelServiceUnitTests
{
    [Fact]
    public async Task AddAsync_ShouldPersistMappedEntityAndReturnId_WhenDtoIsValid()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISolarPanelRepository> repository = new();
        repository.Setup(x => x.AddAsync(It.IsAny<SolarPanel>(), cancellationToken))
            .Callback<SolarPanel, CancellationToken>((entity, _) => entity.Id = 44)
            .Returns(ValueTask.CompletedTask);

        SolarPanelService service = BuildService(repository.Object);
        CreateSolarPanelDto dto = new(12, "panel-44");

        int id = await service.AddAsync(dto, cancellationToken);

        Assert.Equal(44, id);
        repository.Verify(
            x => x.AddAsync(
                It.Is<SolarPanel>(entity =>
                    entity.InstallationSiteId == 12 &&
                    entity.SerialNumber == "panel-44" &&
                    entity.SolarTrackingConfiguration == null &&
                    entity.TiltMeasuringUnit == null &&
                    entity.CurrentMeasuringUnit == null &&
                    entity.LinearMotors.Count == 0),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistMappedEntity_WhenDtoIsValid()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISolarPanelRepository> repository = new();
        repository.Setup(x => x.UpdateAsync(It.IsAny<SolarPanel>(), cancellationToken))
            .Returns(ValueTask.CompletedTask);

        SolarPanelService service = BuildService(repository.Object);
        UpdateSolarPanelDto dto = new(44, 12, "panel-44-updated");

        await service.UpdateAsync(dto, cancellationToken);

        repository.Verify(
            x => x.UpdateAsync(
                It.Is<SolarPanel>(entity =>
                    entity.Id == 44 &&
                    entity.InstallationSiteId == 12 &&
                    entity.SerialNumber == "panel-44-updated" &&
                    entity.LinearMotors.Count == 0),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldForwardIdAndCancellationToken_WhenCalled()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISolarPanelRepository> repository = new();
        repository.Setup(x => x.DeleteAsync(44, cancellationToken))
            .Returns(ValueTask.CompletedTask);

        SolarPanelService service = BuildService(repository.Object);

        await service.DeleteAsync(44, cancellationToken);

        repository.Verify(x => x.DeleteAsync(44, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task OptimizeAsync_ShouldReturnNotFound_WhenSolarPanelDoesNotExist()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISolarPanelRepository> repository = new();
        Mock<ISolarPanelQueryHandler> queryHandler = new();
        queryHandler.Setup(x => x.GetByIdAsync(5, cancellationToken))
            .Returns(ValueTask.FromResult<SolarPanel?>(null));

        SolarPanelService service = BuildService(repository.Object, queryHandler.Object);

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
        SolarPanel panel = BuildPanel(enabled: true);
        DateTimeOffset utcNow = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        DateTime arrived = new(2026, 12, 21, 12, 0, 1, DateTimeKind.Utc);
        queryHandler.Setup(x => x.GetByIdAsync(10, cancellationToken))
            .Returns(ValueTask.FromResult<SolarPanel?>(panel));
        calculator.Setup(x => x.CalculateOptimalPosition(50.1m, 8.6m, utcNow)).Returns(35d);
        executor.Setup(x => x.MoveToTargetAsync(panel, 35d, cancellationToken))
            .Returns(ValueTask.FromResult(SolarPanelMoveResult.Success(new TiltMeasurement(35d, arrived))));

        SolarPanelService service = BuildService(
            repository.Object,
            queryHandler.Object,
            executor.Object,
            calculator.Object,
            new FixedTimeProvider(utcNow));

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
        SolarPanel panel = BuildPanel(enabled: false);
        queryHandler.Setup(x => x.GetByIdAsync(10, cancellationToken))
            .Returns(ValueTask.FromResult<SolarPanel?>(panel));

        SolarPanelService service = BuildService(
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
        SolarPanel panel = BuildPanel(enabled: true);
        DateTimeOffset utcNow = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        queryHandler.Setup(x => x.GetByIdAsync(10, cancellationToken))
            .Returns(ValueTask.FromResult<SolarPanel?>(panel));
        calculator.Setup(x => x.CalculateOptimalPosition(50.1m, 8.6m, utcNow)).Returns(35d);
        executor.Setup(x => x.MoveToTargetAsync(panel, 35d, cancellationToken))
            .Returns(ValueTask.FromResult(SolarPanelMoveResult.MovementFailed(30, "motor blocked")));

        SolarPanelService service = BuildService(
            repository.Object,
            queryHandler.Object,
            executor.Object,
            calculator.Object,
            new FixedTimeProvider(utcNow));

        Result result = await service.OptimizeAsync(10, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal("solar-panel-movement-failed", result.Error?.Code);
    }

    private static SolarPanelService BuildService(
        ISolarPanelRepository repository,
        ISolarPanelQueryHandler? queryHandler = null,
        IPanelMovementExecutor? executor = null,
        ISolarOptimalPositionCalculator? calculator = null,
        TimeProvider? timeProvider = null) =>
        new(
            repository,
            queryHandler ?? Mock.Of<ISolarPanelQueryHandler>(),
            executor ?? Mock.Of<IPanelMovementExecutor>(),
            calculator ?? Mock.Of<ISolarOptimalPositionCalculator>(),
            timeProvider ?? TimeProvider.System,
            NullLogger<SolarPanelService>.Instance);

    private static SolarPanel BuildPanel(bool enabled) =>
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

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
