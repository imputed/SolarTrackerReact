using SolarTracker.Application.Dtos.SoCDevicePairing;

namespace SolarTracker.SoCInterface.Application.Pairing;

public interface ISoCPairingClient
{
    ValueTask<PairingStartResponseDto> StartAsync(CancellationToken cancellationToken);

    ValueTask<PairingPollResultDto> PollAsync(string deviceCode, CancellationToken cancellationToken);
}
