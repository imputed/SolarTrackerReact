using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Application.Dtos.CurrentMeasuringUnit;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Services;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.Errors;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class CurrentMeasuringUnitServiceUnitTests
{
    [Fact]
    public async Task AddAsync_ShouldPersistMappedEntityAndReturnId_WhenDtoIsValid()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ICurrentMeasuringUnitRepository> repository = new();
        repository.Setup(x => x.AddAsync(It.IsAny<CurrentMeasuringUnit>(), cancellationToken))
            .Callback<CurrentMeasuringUnit, CancellationToken>((entity, _) => entity.Id = 17)
            .Returns(ValueTask.CompletedTask);

        Mock<IInstallationSiteGpioPinReader> gpioPinReader = new();
        gpioPinReader.Setup(x => x.GetSnapshotForSolarPanelAsync(5, cancellationToken))
            .ReturnsAsync(new InstallationSiteGpioPinSnapshot(InstallationSiteId: 99, Assignments: []));

        CurrentMeasuringUnitService service = new(
            repository.Object,
            gpioPinReader.Object,
            NullLogger<CurrentMeasuringUnitService>.Instance);
        CreateCurrentMeasuringUnitDto dto = new(5, "Current sensor", 21);

        int id = await service.AddAsync(dto, cancellationToken);

        Assert.Equal(17, id);
        repository.Verify(
            x => x.AddAsync(
                It.Is<CurrentMeasuringUnit>(entity =>
                    entity.SolarPanelId == 5 &&
                    entity.Name == "Current sensor" &&
                    entity.GpioPin == 21),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistMappedEntity_WhenDtoIsValid()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ICurrentMeasuringUnitRepository> repository = new();
        repository.Setup(x => x.UpdateAsync(It.IsAny<CurrentMeasuringUnit>(), cancellationToken))
            .Returns(ValueTask.CompletedTask);

        Mock<IInstallationSiteGpioPinReader> gpioPinReader = new();
        gpioPinReader.Setup(x => x.GetSnapshotForSolarPanelAsync(5, cancellationToken))
            .ReturnsAsync(new InstallationSiteGpioPinSnapshot(
                InstallationSiteId: 99,
                Assignments:
                [
                    new GpioPinAssignment(22, GpioPinOwnerKind.CurrentMeasuringUnit, 13),
                ]));

        CurrentMeasuringUnitService service = new(
            repository.Object,
            gpioPinReader.Object,
            NullLogger<CurrentMeasuringUnitService>.Instance);
        UpdateCurrentMeasuringUnitDto dto = new(13, 5, "Updated sensor", 22);

        await service.UpdateAsync(dto, cancellationToken);

        repository.Verify(
            x => x.UpdateAsync(
                It.Is<CurrentMeasuringUnit>(entity =>
                    entity.Id == 13 &&
                    entity.SolarPanelId == 5 &&
                    entity.Name == "Updated sensor" &&
                    entity.GpioPin == 22),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldForwardIdAndCancellationToken_WhenCalled()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ICurrentMeasuringUnitRepository> repository = new();
        repository.Setup(x => x.DeleteAsync(13, cancellationToken))
            .Returns(ValueTask.CompletedTask);
        Mock<IInstallationSiteGpioPinReader> gpioPinReader = new();

        CurrentMeasuringUnitService service = new(
            repository.Object,
            gpioPinReader.Object,
            NullLogger<CurrentMeasuringUnitService>.Instance);

        await service.DeleteAsync(13, cancellationToken);

        repository.Verify(x => x.DeleteAsync(13, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task AddAsync_ShouldThrowGpioPinAlreadyAssigned_WhenPinIsTakenInSite()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ICurrentMeasuringUnitRepository> repository = new();
        Mock<IInstallationSiteGpioPinReader> gpioPinReader = new();
        gpioPinReader.Setup(x => x.GetSnapshotForSolarPanelAsync(5, cancellationToken))
            .ReturnsAsync(new InstallationSiteGpioPinSnapshot(
                InstallationSiteId: 99,
                Assignments:
                [
                    new GpioPinAssignment(21, GpioPinOwnerKind.LinearMotor, 11),
                ]));

        CurrentMeasuringUnitService service = new(
            repository.Object,
            gpioPinReader.Object,
            NullLogger<CurrentMeasuringUnitService>.Instance);
        CreateCurrentMeasuringUnitDto dto = new(5, "Current sensor", 21);

        GpioPinAlreadyAssignedException ex = await Assert.ThrowsAsync<GpioPinAlreadyAssignedException>(
            async () => await service.AddAsync(dto, cancellationToken));

        Assert.Single(ex.Conflicts);
        Assert.Equal(21, ex.Conflicts[0].Pin);
        Assert.Equal(nameof(CreateCurrentMeasuringUnitDto.GpioPin), ex.Conflicts[0].PropertyName);
        Assert.Equal(GpioPinOwnerKind.LinearMotor, ex.Conflicts[0].ExistingOwnerKind);
        Assert.Equal(11, ex.Conflicts[0].ExistingOwnerEntityId);
        repository.Verify(x => x.AddAsync(It.IsAny<CurrentMeasuringUnit>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
