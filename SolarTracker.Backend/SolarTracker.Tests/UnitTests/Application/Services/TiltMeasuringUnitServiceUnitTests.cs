using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Application.Dtos.TiltMeasuringUnit;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Services;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.Errors;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class TiltMeasuringUnitServiceUnitTests
{
    [Fact]
    public async Task AddAsync_ShouldPersistMappedEntityAndReturnId_WhenDtoIsValid()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ITiltMeasuringUnitRepository> repository = new();
        repository.Setup(x => x.AddAsync(It.IsAny<TiltMeasuringUnit>(), cancellationToken))
            .Callback<TiltMeasuringUnit, CancellationToken>((entity, _) => entity.Id = 31)
            .Returns(ValueTask.CompletedTask);

        Mock<IInstallationSiteGpioPinReader> gpioPinReader = new();
        gpioPinReader.Setup(x => x.GetSnapshotForSolarPanelAsync(8, cancellationToken))
            .ReturnsAsync(new InstallationSiteGpioPinSnapshot(InstallationSiteId: 99, Assignments: []));

        TiltMeasuringUnitService service = new(
            repository.Object,
            gpioPinReader.Object,
            NullLogger<TiltMeasuringUnitService>.Instance);
        CreateTiltMeasuringUnitDto dto = new(8, "Tilt sensor", 12);

        int id = await service.AddAsync(dto, cancellationToken);

        Assert.Equal(31, id);
        repository.Verify(
            x => x.AddAsync(
                It.Is<TiltMeasuringUnit>(entity =>
                    entity.SolarPanelId == 8 &&
                    entity.Name == "Tilt sensor" &&
                    entity.GpioPin == 12),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistMappedEntity_WhenDtoIsValid()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ITiltMeasuringUnitRepository> repository = new();
        repository.Setup(x => x.UpdateAsync(It.IsAny<TiltMeasuringUnit>(), cancellationToken))
            .Returns(ValueTask.CompletedTask);

        Mock<IInstallationSiteGpioPinReader> gpioPinReader = new();
        gpioPinReader.Setup(x => x.GetSnapshotForSolarPanelAsync(8, cancellationToken))
            .ReturnsAsync(new InstallationSiteGpioPinSnapshot(
                InstallationSiteId: 99,
                Assignments:
                [
                    new GpioPinAssignment(13, GpioPinOwnerKind.TiltMeasuringUnit, 31),
                ]));

        TiltMeasuringUnitService service = new(
            repository.Object,
            gpioPinReader.Object,
            NullLogger<TiltMeasuringUnitService>.Instance);
        UpdateTiltMeasuringUnitDto dto = new(31, 8, "Updated tilt sensor", 13);

        await service.UpdateAsync(dto, cancellationToken);

        repository.Verify(
            x => x.UpdateAsync(
                It.Is<TiltMeasuringUnit>(entity =>
                    entity.Id == 31 &&
                    entity.SolarPanelId == 8 &&
                    entity.Name == "Updated tilt sensor" &&
                    entity.GpioPin == 13),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldForwardIdAndCancellationToken_WhenCalled()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ITiltMeasuringUnitRepository> repository = new();
        repository.Setup(x => x.DeleteAsync(31, cancellationToken))
            .Returns(ValueTask.CompletedTask);
        Mock<IInstallationSiteGpioPinReader> gpioPinReader = new();

        TiltMeasuringUnitService service = new(
            repository.Object,
            gpioPinReader.Object,
            NullLogger<TiltMeasuringUnitService>.Instance);

        await service.DeleteAsync(31, cancellationToken);

        repository.Verify(x => x.DeleteAsync(31, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task AddAsync_ShouldThrowGpioPinAlreadyAssigned_WhenPinIsTakenInSite()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ITiltMeasuringUnitRepository> repository = new();
        Mock<IInstallationSiteGpioPinReader> gpioPinReader = new();
        gpioPinReader.Setup(x => x.GetSnapshotForSolarPanelAsync(8, cancellationToken))
            .ReturnsAsync(new InstallationSiteGpioPinSnapshot(
                InstallationSiteId: 99,
                Assignments:
                [
                    new GpioPinAssignment(12, GpioPinOwnerKind.LinearMotor, 11),
                ]));

        TiltMeasuringUnitService service = new(
            repository.Object,
            gpioPinReader.Object,
            NullLogger<TiltMeasuringUnitService>.Instance);
        CreateTiltMeasuringUnitDto dto = new(8, "Tilt sensor", 12);

        GpioPinAlreadyAssignedException ex = await Assert.ThrowsAsync<GpioPinAlreadyAssignedException>(
            async () => await service.AddAsync(dto, cancellationToken));

        Assert.Single(ex.Conflicts);
        Assert.Equal(12, ex.Conflicts[0].Pin);
        Assert.Equal(nameof(CreateTiltMeasuringUnitDto.GpioPin), ex.Conflicts[0].PropertyName);
        Assert.Equal(GpioPinOwnerKind.LinearMotor, ex.Conflicts[0].ExistingOwnerKind);
        Assert.Equal(11, ex.Conflicts[0].ExistingOwnerEntityId);
        repository.Verify(x => x.AddAsync(It.IsAny<TiltMeasuringUnit>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
