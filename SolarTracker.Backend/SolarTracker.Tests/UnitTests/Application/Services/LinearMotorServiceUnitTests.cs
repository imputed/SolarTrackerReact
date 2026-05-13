using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.Application.Dtos.LinearMotor;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Services;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.Errors;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class LinearMotorServiceUnitTests
{
    [Fact]
    public async Task AddAsync_ShouldPersistMappedEntityAndReturnId_WhenDtoIsValid()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ILinearMotorRepository> repository = new();
        repository.Setup(x => x.AddAsync(It.IsAny<LinearMotor>(), cancellationToken))
            .Callback<LinearMotor, CancellationToken>((entity, _) => entity.Id = 23)
            .Returns(ValueTask.CompletedTask);

        Mock<IInstallationSiteGpioPinReader> gpioPinReader = new();
        gpioPinReader.Setup(x => x.GetSnapshotForSolarPanelAsync(8, cancellationToken))
            .ReturnsAsync(new InstallationSiteGpioPinSnapshot(InstallationSiteId: 99, Assignments: []));

        LinearMotorService service = new(
            repository.Object,
            gpioPinReader.Object,
            NullLogger<LinearMotorService>.Instance);
        CreateLinearMotorDto dto = new(8, "Motor A", 17, 18);

        int id = await service.AddAsync(dto, cancellationToken);

        Assert.Equal(23, id);
        repository.Verify(
            x => x.AddAsync(
                It.Is<LinearMotor>(entity =>
                    entity.SolarPanelId == 8 &&
                    entity.Name == "Motor A" &&
                    entity.MoveUpGpioPin == 17 &&
                    entity.MoveDownGpioPin == 18),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistMappedEntity_WhenDtoIsValid()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ILinearMotorRepository> repository = new();
        repository.Setup(x => x.UpdateAsync(It.IsAny<LinearMotor>(), cancellationToken))
            .Returns(ValueTask.CompletedTask);

        Mock<IInstallationSiteGpioPinReader> gpioPinReader = new();
        gpioPinReader.Setup(x => x.GetSnapshotForSolarPanelAsync(8, cancellationToken))
            .ReturnsAsync(new InstallationSiteGpioPinSnapshot(
                InstallationSiteId: 99,
                Assignments:
                [
                    new GpioPinAssignment(19, GpioPinOwnerKind.LinearMotor, 23),
                    new GpioPinAssignment(20, GpioPinOwnerKind.LinearMotor, 23),
                ]));

        LinearMotorService service = new(
            repository.Object,
            gpioPinReader.Object,
            NullLogger<LinearMotorService>.Instance);
        UpdateLinearMotorDto dto = new(23, 8, "Motor B", 19, 20);

        await service.UpdateAsync(dto, cancellationToken);

        repository.Verify(
            x => x.UpdateAsync(
                It.Is<LinearMotor>(entity =>
                    entity.Id == 23 &&
                    entity.SolarPanelId == 8 &&
                    entity.Name == "Motor B" &&
                    entity.MoveUpGpioPin == 19 &&
                    entity.MoveDownGpioPin == 20),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldForwardIdAndCancellationToken_WhenCalled()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ILinearMotorRepository> repository = new();
        repository.Setup(x => x.DeleteAsync(23, cancellationToken))
            .Returns(ValueTask.CompletedTask);
        Mock<IInstallationSiteGpioPinReader> gpioPinReader = new();

        LinearMotorService service = new(
            repository.Object,
            gpioPinReader.Object,
            NullLogger<LinearMotorService>.Instance);

        await service.DeleteAsync(23, cancellationToken);

        repository.Verify(x => x.DeleteAsync(23, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task AddAsync_ShouldThrowGpioPinAlreadyAssigned_WhenMoveUpPinIsTakenInSite()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ILinearMotorRepository> repository = new();
        Mock<IInstallationSiteGpioPinReader> gpioPinReader = new();
        gpioPinReader.Setup(x => x.GetSnapshotForSolarPanelAsync(8, cancellationToken))
            .ReturnsAsync(new InstallationSiteGpioPinSnapshot(
                InstallationSiteId: 99,
                Assignments:
                [
                    new GpioPinAssignment(17, GpioPinOwnerKind.TiltMeasuringUnit, 7),
                ]));

        LinearMotorService service = new(
            repository.Object,
            gpioPinReader.Object,
            NullLogger<LinearMotorService>.Instance);
        CreateLinearMotorDto dto = new(8, "Motor A", 17, 18);

        GpioPinAlreadyAssignedException ex = await Assert.ThrowsAsync<GpioPinAlreadyAssignedException>(
            async () => await service.AddAsync(dto, cancellationToken));

        Assert.Single(ex.Conflicts);
        Assert.Equal(17, ex.Conflicts[0].Pin);
        Assert.Equal(nameof(CreateLinearMotorDto.MoveUpGpioPin), ex.Conflicts[0].PropertyName);
        Assert.Equal(GpioPinOwnerKind.TiltMeasuringUnit, ex.Conflicts[0].ExistingOwnerKind);
        Assert.Equal(7, ex.Conflicts[0].ExistingOwnerEntityId);
        repository.Verify(x => x.AddAsync(It.IsAny<LinearMotor>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldNotConflictWithOwnPreviousAssignments_WhenSameMotorIsUpdated()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ILinearMotorRepository> repository = new();
        repository.Setup(x => x.UpdateAsync(It.IsAny<LinearMotor>(), cancellationToken))
            .Returns(ValueTask.CompletedTask);

        Mock<IInstallationSiteGpioPinReader> gpioPinReader = new();
        gpioPinReader.Setup(x => x.GetSnapshotForSolarPanelAsync(8, cancellationToken))
            .ReturnsAsync(new InstallationSiteGpioPinSnapshot(
                InstallationSiteId: 99,
                Assignments:
                [
                    new GpioPinAssignment(17, GpioPinOwnerKind.LinearMotor, 23),
                    new GpioPinAssignment(18, GpioPinOwnerKind.LinearMotor, 23),
                ]));

        LinearMotorService service = new(
            repository.Object,
            gpioPinReader.Object,
            NullLogger<LinearMotorService>.Instance);
        UpdateLinearMotorDto dto = new(23, 8, "Motor B", 17, 18);

        await service.UpdateAsync(dto, cancellationToken);

        repository.Verify(x => x.UpdateAsync(It.IsAny<LinearMotor>(), cancellationToken), Times.Once);
    }
}
