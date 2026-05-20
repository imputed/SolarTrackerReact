using Moq;
using SolarTracker.Application.Dtos.SolarPanel;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Services;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Application.Services;

public sealed class SolarPanelServiceCrudUnitTests
{
    [Fact]
    public async Task AddAsync_ShouldPersistMappedEntityAndReturnId_WhenDtoIsValid()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        Mock<ISolarPanelRepository> repository = new();
        repository.Setup(x => x.AddAsync(It.IsAny<SolarPanel>(), cancellationToken))
            .Callback<SolarPanel, CancellationToken>((entity, _) => entity.Id = 44)
            .Returns(ValueTask.CompletedTask);

        SolarPanelService service = SolarPanelServiceFixture.BuildService(repository.Object);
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

        SolarPanelService service = SolarPanelServiceFixture.BuildService(repository.Object);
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

        SolarPanelService service = SolarPanelServiceFixture.BuildService(repository.Object);

        await service.DeleteAsync(44, cancellationToken);

        repository.Verify(x => x.DeleteAsync(44, cancellationToken), Times.Once);
    }
}
