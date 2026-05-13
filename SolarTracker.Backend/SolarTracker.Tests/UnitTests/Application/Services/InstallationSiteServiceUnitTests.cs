using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Application.Dtos.InstallationSite;
using SolarTracker.Application.Errors;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Results;
using SolarTracker.Application.Services;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class InstallationSiteServiceUnitTests
{
    [Fact]
    public async Task AddAsync_ShouldPersistMappedEntityAndReturnId_WhenDtoIsValid()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<IInstallationSiteRepository> repository = new();
        Mock<IInstallationSiteQueryHandler> queryHandler = new();
        Mock<IPanelMovementExecutor> executor = new();
        Mock<ISolarOptimalPositionCalculator> calculator = new();
        repository.Setup(x => x.AddAsync(It.IsAny<InstallationSite>(), cancellationToken))
            .Callback<InstallationSite, CancellationToken>((entity, _) => entity.Id = 42)
            .Returns(ValueTask.CompletedTask);

        InstallationSiteService service = new(
            repository.Object,
            queryHandler.Object,
            executor.Object,
            calculator.Object,
            TimeProvider.System,
            NullLogger<InstallationSiteService>.Instance);
        CreateInstallationSiteDto dto = new("Primary site", 50.1m, 8.6m);

        int id = await service.AddAsync(dto, cancellationToken);

        Assert.Equal(42, id);
        repository.Verify(
            x => x.AddAsync(
                It.Is<InstallationSite>(entity =>
                    entity.Name == "Primary site" &&
                    entity.Latitude == 50.1m &&
                    entity.Longitude == 8.6m &&
                    entity.SolarPanels.Count == 0),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistMappedEntity_WhenDtoIsValid()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<IInstallationSiteRepository> repository = new();
        Mock<IInstallationSiteQueryHandler> queryHandler = new();
        Mock<IPanelMovementExecutor> executor = new();
        Mock<ISolarOptimalPositionCalculator> calculator = new();
        repository.Setup(x => x.UpdateAsync(It.IsAny<InstallationSite>(), cancellationToken))
            .Returns(ValueTask.CompletedTask);

        InstallationSiteService service = new(
            repository.Object,
            queryHandler.Object,
            executor.Object,
            calculator.Object,
            TimeProvider.System,
            NullLogger<InstallationSiteService>.Instance);
        UpdateInstallationSiteDto dto = new(7, "Updated site", 49.2m, 9.4m);

        await service.UpdateAsync(dto, cancellationToken);

        repository.Verify(
            x => x.UpdateAsync(
                It.Is<InstallationSite>(entity =>
                    entity.Id == 7 &&
                    entity.Name == "Updated site" &&
                    entity.Latitude == 49.2m &&
                    entity.Longitude == 9.4m &&
                    entity.SolarPanels.Count == 0),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldForwardIdAndCancellationToken_WhenCalled()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<IInstallationSiteRepository> repository = new();
        Mock<IInstallationSiteQueryHandler> queryHandler = new();
        Mock<IPanelMovementExecutor> executor = new();
        Mock<ISolarOptimalPositionCalculator> calculator = new();
        repository.Setup(x => x.DeleteAsync(9, cancellationToken)).Returns(ValueTask.CompletedTask);

        InstallationSiteService service = new(
            repository.Object,
            queryHandler.Object,
            executor.Object,
            calculator.Object,
            TimeProvider.System,
            NullLogger<InstallationSiteService>.Instance);

        await service.DeleteAsync(9, cancellationToken);

        repository.Verify(x => x.DeleteAsync(9, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task MoveToOptimumAsync_ShouldReturnNotFound_WhenInstallationSiteDoesNotExist()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<IInstallationSiteRepository> repository = new();
        Mock<IInstallationSiteQueryHandler> queryHandler = new();
        Mock<IPanelMovementExecutor> executor = new();
        Mock<ISolarOptimalPositionCalculator> calculator = new();
        queryHandler.Setup(x => x.GetByIdAsync(5, cancellationToken))
            .Returns(ValueTask.FromResult<InstallationSite?>(null));

        InstallationSiteService service = new(
            repository.Object,
            queryHandler.Object,
            executor.Object,
            calculator.Object,
            TimeProvider.System,
            NullLogger<InstallationSiteService>.Instance);

        Result result = await service.Optimize(5, cancellationToken);

        Assert.True(result.IsNotFound);
        Assert.Equal(SolarTrackerErrorCatalog.InstallationSite.NotFound(5), result.Error);
    }

    [Fact]
    public async Task MoveToOptimumAsync_ShouldDispatchOneExecutorCallPerSolarPanel_WhenInstallationSiteExists()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<IInstallationSiteRepository> repository = new();
        Mock<IInstallationSiteQueryHandler> queryHandler = new();
        Mock<IPanelMovementExecutor> executor = new();
        Mock<ISolarOptimalPositionCalculator> calculator = new();
        TiltMeasuringUnit firstTiltMeasuringUnit = new() { Id = 21, SolarPanelId = 12, GpioPin = 17 };
        TiltMeasuringUnit secondTiltMeasuringUnit = new() { Id = 22, SolarPanelId = 14, GpioPin = 18 };
        InstallationSite installationSite = new()
        {
            Id = 5,
            Name = "Primary site",
            Latitude = 50.1m,
            Longitude = 8.6m,
            SolarPanels =
            [
                new SolarPanel
                {
                    Id = 12,
                    InstallationSiteId = 5,
                    SerialNumber = "panel-12",
                    SolarTrackingConfiguration = new SolarTrackingConfiguration { SolarPanelId = 12 },
                    TiltMeasuringUnit = firstTiltMeasuringUnit,
                    LinearMotors = [new LinearMotor { Id = 31, SolarPanelId = 12, MoveUpGpioPin = 10, MoveDownGpioPin = 11 }],
                },
                new SolarPanel
                {
                    Id = 14,
                    InstallationSiteId = 5,
                    SerialNumber = "panel-14",
                    SolarTrackingConfiguration = new SolarTrackingConfiguration { SolarPanelId = 14 },
                    TiltMeasuringUnit = secondTiltMeasuringUnit,
                    LinearMotors = [new LinearMotor { Id = 32, SolarPanelId = 14, MoveUpGpioPin = 12, MoveDownGpioPin = 13 }],
                },
            ],
        };
        DateTimeOffset utcNow = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        DateTime arrived = new(2026, 12, 21, 12, 0, 1, DateTimeKind.Utc);
        queryHandler.Setup(x => x.GetByIdAsync(5, cancellationToken))
            .Returns(ValueTask.FromResult<InstallationSite?>(installationSite));
        calculator.Setup(x => x.CalculateOptimalPosition(50.1m, 8.6m, utcNow)).Returns(35.0d);
        executor.Setup(x => x.MoveToTargetAsync(It.IsAny<SolarPanel>(), 5, 35d, It.IsAny<SolarTrackingConfiguration>(), cancellationToken))
            .Returns(ValueTask.FromResult(SolarPanelMoveResult.Success(new TiltMeasurement(35d, arrived))));

        InstallationSiteService service = new(
            repository.Object,
            queryHandler.Object,
            executor.Object,
            calculator.Object,
            new FixedTimeProvider(utcNow),
            NullLogger<InstallationSiteService>.Instance);

        Result result = await service.Optimize(5, cancellationToken);

        Assert.True(result.IsSuccess);
        executor.Verify(
            x => x.MoveToTargetAsync(It.IsAny<SolarPanel>(), 5, 35d, It.IsAny<SolarTrackingConfiguration>(), cancellationToken),
            Times.Exactly(2));
    }

    [Fact]
    public async Task MoveToOptimumAsync_ShouldReturnFailure_WhenExecutorReportsFailure()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<IInstallationSiteRepository> repository = new();
        Mock<IInstallationSiteQueryHandler> queryHandler = new();
        Mock<IPanelMovementExecutor> executor = new();
        Mock<ISolarOptimalPositionCalculator> calculator = new();
        TiltMeasuringUnit tiltMeasuringUnit = new() { Id = 21, SolarPanelId = 12, GpioPin = 17 };
        InstallationSite installationSite = new()
        {
            Id = 5,
            Name = "Primary site",
            Latitude = 50.1m,
            Longitude = 8.6m,
            SolarPanels =
            [
                new SolarPanel
                {
                    Id = 12,
                    InstallationSiteId = 5,
                    SerialNumber = "panel-12",
                    SolarTrackingConfiguration = new SolarTrackingConfiguration { SolarPanelId = 12 },
                    TiltMeasuringUnit = tiltMeasuringUnit,
                    LinearMotors = [new LinearMotor { Id = 31, SolarPanelId = 12, MoveUpGpioPin = 10, MoveDownGpioPin = 11 }],
                },
            ],
        };
        DateTimeOffset utcNow = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        queryHandler.Setup(x => x.GetByIdAsync(5, cancellationToken))
            .Returns(ValueTask.FromResult<InstallationSite?>(installationSite));
        calculator.Setup(x => x.CalculateOptimalPosition(50.1m, 8.6m, utcNow)).Returns(35.0d);
        executor.Setup(x => x.MoveToTargetAsync(It.IsAny<SolarPanel>(), 5, 35d, It.IsAny<SolarTrackingConfiguration>(), cancellationToken))
            .Returns(ValueTask.FromResult(SolarPanelMoveResult.MovementFailed(31, "motor blocked")));

        InstallationSiteService service = new(
            repository.Object,
            queryHandler.Object,
            executor.Object,
            calculator.Object,
            new FixedTimeProvider(utcNow),
            NullLogger<InstallationSiteService>.Instance);

        Result result = await service.Optimize(5, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal("solar-panel-movement-failed", result.Error?.Code);
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
