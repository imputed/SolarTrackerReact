using System.Net.Http.Json;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCInterface.Infrastructure.Errors;
using SolarTracker.SoCContracts.Api;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.SoCInterface.Infrastructure.Pairing;

public sealed class HttpSoCPairingClient(HttpClient httpClient) : ISoCPairingClient
{
    public async ValueTask<PairingStartResponseDto> StartAsync(
        PairingStartRequestDto request,
        CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient
            .PostAsJsonAsync(SoCApiRouteCatalog.SoCPairingStartPath, request, cancellationToken)
            .ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        PairingStartResponseDto? dto = await response.Content
            .ReadFromJsonAsync<PairingStartResponseDto>(cancellationToken)
            .ConfigureAwait(false);
        return dto ?? throw new InvalidOperationException(InfrastructureTextCatalog.PairingResponseEmpty);
    }

    public async ValueTask<PairingPollResultDto> PollAsync(string deviceCode, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(deviceCode);

        PairingTokenRequestDto request = new(deviceCode);
        using HttpResponseMessage response = await httpClient
            .PostAsJsonAsync(SoCApiRouteCatalog.SoCPairingTokenPath, request, cancellationToken)
            .ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        PairingPollResultDto? dto = await response.Content
            .ReadFromJsonAsync<PairingPollResultDto>(cancellationToken)
            .ConfigureAwait(false);
        return dto ?? throw new InvalidOperationException(InfrastructureTextCatalog.PairingResponseEmpty);
    }
}
