using Moq;
using SolarTracker.Domain.Abstractions;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Domain.Entities;

public sealed class LinearMotorUnitTests
{
    private const int InstallationSiteId = 4;

    [Fact]
    public async Task MoveUpAsync_ShouldPassPinsAndSiteToReceiver_WhenInvoked()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        LinearMotor linearMotor = new()
        {
            Id = 7,
            SolarPanelId = 20,
            MoveUpGpioPin = 17,
            MoveDownGpioPin = 18,
        };
        Mock<ISteeringCommandReceiver> receiver = new();

        await linearMotor.MoveUpAsync(receiver.Object, InstallationSiteId, cancellationToken);

        receiver.Verify(x => x.MoveUpAsync(InstallationSiteId, 17, 18, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task MoveDownAsync_ShouldPassPinsAndSiteToReceiver_WhenInvoked()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        LinearMotor linearMotor = new()
        {
            Id = 7,
            SolarPanelId = 20,
            MoveUpGpioPin = 17,
            MoveDownGpioPin = 18,
        };
        Mock<ISteeringCommandReceiver> receiver = new();

        await linearMotor.MoveDownAsync(receiver.Object, InstallationSiteId, cancellationToken);

        receiver.Verify(x => x.MoveDownAsync(InstallationSiteId, 17, 18, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task StopAsync_ShouldPassPinsAndSiteToReceiver_WhenInvoked()
    {
        CancellationToken cancellationToken = new CancellationTokenSource().Token;
        LinearMotor linearMotor = new()
        {
            Id = 7,
            SolarPanelId = 20,
            MoveUpGpioPin = 17,
            MoveDownGpioPin = 18,
        };
        Mock<ISteeringCommandReceiver> receiver = new();

        await linearMotor.StopAsync(receiver.Object, InstallationSiteId, cancellationToken);

        receiver.Verify(x => x.StopAsync(InstallationSiteId, 17, 18, cancellationToken), Times.Once);
    }
}
