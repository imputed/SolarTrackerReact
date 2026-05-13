using System.Net.Http.Json;
using SolarTracker.Application.Dtos.SoCDevicePairing;
using SolarTracker.SoCInterface.Application.Pairing;
using SolarTracker.SoCInterface.Infrastructure.Errors;

namespace SolarTracker.SoCInterface.Infrastructure.Pairing;

public sealed class HttpSoCPairingClient(HttpClient httpClient) : ISoCPairingClient
{
    private const string StartPath = "/api/v1/soc-pairings/start";
    private const string TokenPath = "/api/v1/soc-pairings/token";

    public async ValueTask<PairingStartResponseDto> StartAsync(CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient
            .PostAsync(StartPath, content: null, cancellationToken)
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
            .PostAsJsonAsync(TokenPath, request, cancellationToken)
            .ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        PairingPollResultDto? dto = await response.Content
            .ReadFromJsonAsync<PairingPollResultDto>(cancellationToken)
            .ConfigureAwait(false);
        return dto ?? throw new InvalidOperationException(InfrastructureTextCatalog.PairingResponseEmpty);
    }
}
