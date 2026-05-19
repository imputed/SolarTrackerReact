using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using SolarTracker.Api.Realtime;
using SolarTracker.Application.Interfaces.Realtime;

namespace SolarTracker.Tests.IntegrationTests.Common;

public sealed class SteeringHubInvocationCapture
{
    private const string IntegrationTestConnectionId = "integration-test-soc-connection";

    public ConcurrentQueue<(string Method, object?[] Args)> Invocations { get; } = new();

    public IHubContext<SoCInterfaceHub> HubContext { get; private set; } = null!;

    public void Install(IServiceCollection services)
    {
        HubContext = BuildHubContext();
        services.RemoveAll<IHubContext<SoCInterfaceHub>>();
        services.AddSingleton(HubContext);
    }

    public void RegisterConnectedDevice(ISoCConnectionRegistry registry, int deviceId, int installationSiteId) =>
        registry.Register(deviceId, installationSiteId, IntegrationTestConnectionId, out _);

    private IHubContext<SoCInterfaceHub> BuildHubContext()
    {
        Mock<IHubContext<SoCInterfaceHub>> hubContext = new();
        Mock<IHubClients> clients = new();
        Mock<ISingleClientProxy> proxy = new();

        hubContext.SetupGet(x => x.Clients).Returns(clients.Object);
        clients.Setup(x => x.Client(IntegrationTestConnectionId)).Returns(proxy.Object);
        proxy
            .Setup(x => x.SendCoreAsync(
                It.IsAny<string>(),
                It.IsAny<object?[]>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, object?[], CancellationToken>((method, args, _) => Invocations.Enqueue((method, args)))
            .Returns(Task.CompletedTask);

        return hubContext.Object;
    }
}
