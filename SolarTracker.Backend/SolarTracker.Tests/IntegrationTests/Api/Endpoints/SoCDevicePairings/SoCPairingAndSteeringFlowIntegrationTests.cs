using System.Net;
using System.Net.Http.Json;
using SolarTracker.Application.Dtos.InstallationSite;
using SolarTracker.SoCContracts.Api;
using SolarTracker.SoCContracts.Pairing;
using SolarTracker.SoCContracts.Realtime;
using SolarTracker.SoCContracts.Realtime.Contracts.Requests;
using SolarTracker.Tests.IntegrationTests.Common;

namespace SolarTracker.Tests.IntegrationTests.Api.Endpoints.SoCDevicePairings;

[Collection(SignalRApiIntegrationCollection.Name)]
public sealed class SoCPairingAndSteeringFlowIntegrationTests(SignalRSqliteApiIntegrationTestFixture fixture)
{
    [Fact]
    public async Task PairingApproveAndSteeringCommands_ShouldDispatchToRegisteredSoCConnection_WhenSitePairedAndDeviceConnected()
    {
        await fixture.ResetDatabaseAsync();
        ClearCapturedHubInvocations();

        HttpResponseMessage createSiteResponse = await fixture.Client.PostAsJsonAsync(
            "/api/v1/installation-sites",
            new CreateInstallationSiteDto("Site A", 49.5m, 8.1m));
        Assert.Equal(HttpStatusCode.Created, createSiteResponse.StatusCode);
        InstallationSiteDto? site = await createSiteResponse.Content.ReadFromJsonAsync<InstallationSiteDto>();
        Assert.NotNull(site);

        PairingStartRequestDto manifest = IntegrationTestPairingManifest.Build();
        HttpResponseMessage startResponse = await fixture.Client.PostAsJsonAsync(
            $"{SoCApiRouteCatalog.SoCPairingsPath}/start",
            manifest);
        Assert.Equal(HttpStatusCode.OK, startResponse.StatusCode);
        PairingStartResponseDto? start = await startResponse.Content.ReadFromJsonAsync<PairingStartResponseDto>();
        Assert.NotNull(start);

        HttpResponseMessage approveResponse = await fixture.Client.PostAsJsonAsync(
            $"{SoCApiRouteCatalog.SoCPairingsPath}/{start.UserCode}/approve",
            new ApproveSoCDevicePairingDto(site.Id, "rpi-test"));
        Assert.Equal(HttpStatusCode.NoContent, approveResponse.StatusCode);

        HttpResponseMessage pollResponse = await fixture.Client.PostAsJsonAsync(
            $"{SoCApiRouteCatalog.SoCPairingsPath}/token",
            new PairingTokenRequestDto(start.DeviceCode));
        Assert.Equal(HttpStatusCode.OK, pollResponse.StatusCode);
        PairingPollResultDto? poll = await pollResponse.Content.ReadFromJsonAsync<PairingPollResultDto>();
        Assert.NotNull(poll);
        Assert.Equal(PairingTokenStatus.Approved, poll.Status);
        Assert.False(string.IsNullOrWhiteSpace(poll.Token));
        PairingSolarModuleAssignmentDto assignment = Assert.Single(poll.SolarModules);
        Assert.Equal(IntegrationTestPairingManifest.SolarModuleGuid, assignment.SolarModuleGuid);

        await fixture.RegisterPairedSoCDeviceAsConnectedAsync(site.Id);

        HttpResponseMessage moveUpResponse =
            await fixture.Client.PostAsync($"/api/v1/solar-panels/{assignment.SolarPanelId}/move-up", null);
        Assert.Equal(HttpStatusCode.NoContent, moveUpResponse.StatusCode);

        await Task.Delay(TimeSpan.FromSeconds(1.1));

        HttpResponseMessage moveDownResponse =
            await fixture.Client.PostAsync($"/api/v1/solar-panels/{assignment.SolarPanelId}/move-down", null);
        Assert.Equal(HttpStatusCode.NoContent, moveDownResponse.StatusCode);

        HttpResponseMessage stopResponse =
            await fixture.Client.PostAsync($"/api/v1/solar-panels/{assignment.SolarPanelId}/stop", null);
        Assert.Equal(HttpStatusCode.NoContent, stopResponse.StatusCode);

        Assert.Contains(
            fixture.SteeringHubCapture.Invocations,
            invocation => invocation.Method == SoCInterfaceHubMethods.Client.MoveUp
                && MatchesSolarPanelRequest(invocation.Args, assignment));
        Assert.Contains(
            fixture.SteeringHubCapture.Invocations,
            invocation => invocation.Method == SoCInterfaceHubMethods.Client.MoveDown
                && MatchesSolarPanelRequest(invocation.Args, assignment));
        Assert.Contains(
            fixture.SteeringHubCapture.Invocations,
            invocation => invocation.Method == SoCInterfaceHubMethods.Client.Stop
                && MatchesSolarPanelRequest(invocation.Args, assignment));
    }

    private void ClearCapturedHubInvocations()
    {
        while (fixture.SteeringHubCapture.Invocations.TryDequeue(out _))
        {
        }
    }

    private static bool MatchesSolarPanelRequest(
        object?[] args,
        PairingSolarModuleAssignmentDto assignment) =>
        args.Length == 1
        && args[0] is SolarPanelHardwareRequest request
        && request.SolarPanelId == assignment.SolarPanelId
        && request.SolarModuleGuid == assignment.SolarModuleGuid;
}
