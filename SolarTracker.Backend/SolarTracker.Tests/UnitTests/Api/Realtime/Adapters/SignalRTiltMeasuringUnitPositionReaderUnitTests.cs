using Microsoft.AspNetCore.SignalR;
using Moq;
using SolarTracker.Api.Realtime;
using SolarTracker.Api.Realtime.Adapters;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Realtime;
using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Tests.UnitTests.Api.Realtime.Adapters;

public sealed class SignalRTiltMeasuringUnitPositionReaderUnitTests
{
    private const int InstallationSiteId = 4;
    private const string ConnectionId = "conn-soc-1";

    [Fact]
    public async Task GetCurrentPositionAsync_ShouldThrow_WhenInstallationSiteHasNoConnectedDevice()
    {
        Mock<IHubContext<SoCInterfaceHub>> hubContext = new();
        Mock<ISoCConnectionRegistry> registry = new();
        registry.Setup(x => x.GetConnectionIdByInstallationSite(InstallationSiteId))
            .Returns((string?)null);

        SignalRTiltMeasuringUnitPositionReader sut = new(hubContext.Object, registry.Object);
        TiltMeasuringUnit unit = new() { Id = 3, SolarPanelId = 10, GpioPin = 17 };

        SoCDeviceNotConnectedException exception = await Assert.ThrowsAsync<SoCDeviceNotConnectedException>(
            () => sut.GetCurrentPositionAsync(unit, InstallationSiteId, CancellationToken.None).AsTask());

        Assert.Equal(InstallationSiteId, exception.InstallationSiteId);
    }

    [Fact]
    public async Task GetCurrentPositionAsync_ShouldUnwrapTiltReadResponse_WhenDeviceConnected()
    {
        DateTime sampledAt = new(2026, 5, 13, 12, 0, 0, DateTimeKind.Utc);
        TiltReadResponse response = new(37.5d, sampledAt);

        Mock<IHubContext<SoCInterfaceHub>> hubContext = new();
        Mock<IHubClients> hubClients = new();
        Mock<ISingleClientProxy> proxy = new();
        Mock<ISoCConnectionRegistry> registry = new();

        registry.Setup(x => x.GetConnectionIdByInstallationSite(InstallationSiteId))
            .Returns(ConnectionId);
        hubContext.SetupGet(x => x.Clients).Returns(hubClients.Object);
        hubClients.Setup(x => x.Client(ConnectionId)).Returns(proxy.Object);
        proxy.Setup(x => x.InvokeCoreAsync<TiltReadResponse>(
                SoCInterfaceHubMethods.Client.ReadTilt,
                It.Is<object?[]>(args => MatchesGpioPin(args, 17)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        SignalRTiltMeasuringUnitPositionReader sut = new(hubContext.Object, registry.Object);
        TiltMeasuringUnit unit = new() { Id = 3, SolarPanelId = 10, GpioPin = 17 };

        TiltMeasurement measurement = await sut.GetCurrentPositionAsync(unit, InstallationSiteId, CancellationToken.None);

        Assert.Equal(37.5d, measurement.Degrees);
        Assert.Equal(sampledAt, measurement.Timestamp);
    }

    private static bool MatchesGpioPin(object?[] args, int expectedGpioPin) =>
        args.Length == 1 && args[0] is int pin && pin == expectedGpioPin;
}
