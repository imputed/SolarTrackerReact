using Moq;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Domain.Entities;

public sealed class LinearMotorUnitTests
{
    private const int InstallationSiteId = 4;
    private const int SolarPanelId = 20;
    private const int LinearMotorId = 7;
    private static readonly Guid SolarModuleGuid = Guid.Parse("d2e9c729-7efb-4b11-bd01-7cb68e21c2e0");

    [Fact]
    public async Task MoveUpAsync_ShouldPassPanelAndSiteToReceiver_WhenInvoked()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        LinearMotor linearMotor = new()
        {
            Id = LinearMotorId,
            SolarPanelId = SolarPanelId,
            MoveUpGpioPin = 17,
            MoveDownGpioPin = 18,
        };
        Mock<ISteeringCommandReceiver> receiver = new();

        await linearMotor.MoveUpAsync(receiver.Object, InstallationSiteId, SolarModuleGuid, cancellationToken);

        receiver.Verify(
            x => x.MoveUpAsync(InstallationSiteId, SolarPanelId, SolarModuleGuid, LinearMotorId, cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task MoveDownAsync_ShouldPassPanelAndSiteToReceiver_WhenInvoked()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        LinearMotor linearMotor = new()
        {
            Id = LinearMotorId,
            SolarPanelId = SolarPanelId,
            MoveUpGpioPin = 17,
            MoveDownGpioPin = 18,
        };
        Mock<ISteeringCommandReceiver> receiver = new();

        await linearMotor.MoveDownAsync(receiver.Object, InstallationSiteId, SolarModuleGuid, cancellationToken);

        receiver.Verify(
            x => x.MoveDownAsync(InstallationSiteId, SolarPanelId, SolarModuleGuid, LinearMotorId, cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task StopAsync_ShouldPassPanelAndSiteToReceiver_WhenInvoked()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        LinearMotor linearMotor = new()
        {
            Id = LinearMotorId,
            SolarPanelId = SolarPanelId,
            MoveUpGpioPin = 17,
            MoveDownGpioPin = 18,
        };
        Mock<ISteeringCommandReceiver> receiver = new();

        await linearMotor.StopAsync(receiver.Object, InstallationSiteId, SolarModuleGuid, cancellationToken);

        receiver.Verify(
            x => x.StopAsync(InstallationSiteId, SolarPanelId, SolarModuleGuid, LinearMotorId, cancellationToken),
            Times.Once);
    }
}
