using SolarTracker.Application.Results;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Application.Interfaces.Services;

public interface ISoCDevicePairingService
{
    ValueTask<PairingStartResponseDto> StartAsync(PairingStartRequestDto dto, CancellationToken cancellationToken);

    ValueTask<PairingPollResultDto> PollAsync(string deviceCode, CancellationToken cancellationToken);

    ValueTask<IReadOnlyList<PairingPendingDto>> ListPendingAsync(CancellationToken cancellationToken);

    ValueTask<Result> ApproveAsync(
        string userCode,
        ApproveSoCDevicePairingDto dto,
        CancellationToken cancellationToken);

    ValueTask<Result> DenyAsync(string userCode, CancellationToken cancellationToken);
}
