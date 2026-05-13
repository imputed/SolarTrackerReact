using SolarTracker.Application.Dtos.SoCDevicePairing;
using SolarTracker.Application.Results;

namespace SolarTracker.Application.Interfaces.Services;

public interface ISoCDevicePairingService
{
    ValueTask<PairingStartResponseDto> StartAsync(CancellationToken cancellationToken);

    ValueTask<PairingPollResultDto> PollAsync(string deviceCode, CancellationToken cancellationToken);

    ValueTask<IReadOnlyList<PairingPendingDto>> ListPendingAsync(CancellationToken cancellationToken);

    ValueTask<Result> ApproveAsync(
        string userCode,
        ApproveSoCDevicePairingDto dto,
        CancellationToken cancellationToken);

    ValueTask<Result> DenyAsync(string userCode, CancellationToken cancellationToken);
}
