using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.SoCInterface.Application.Pairing;

public interface ISoCPairingClient
{
    ValueTask<PairingStartResponseDto> StartAsync(PairingStartRequestDto request, CancellationToken cancellationToken);

    ValueTask<PairingPollResultDto> PollAsync(string deviceCode, CancellationToken cancellationToken);
}
