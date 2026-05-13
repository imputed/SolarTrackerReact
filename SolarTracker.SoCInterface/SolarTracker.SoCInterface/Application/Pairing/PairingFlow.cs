using Microsoft.Extensions.Logging;
using SolarTracker.Application.Dtos.SoCDevicePairing;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Application.Logging;

namespace SolarTracker.SoCInterface.Application.Pairing;

public sealed class PairingFlow(
    ISoCPairingClient client,
    IDeviceTokenStore store,
    DeviceTokenHolder holder,
    TimeProvider timeProvider,
    ILogger<PairingFlow> logger)
{
    private const int MaxConsecutiveTransportFailures = 5;

    private static readonly TimeSpan TransportFailureBackoff = TimeSpan.FromSeconds(10);

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        ApplicationLog.PairingFlowEntering(logger);

        int consecutiveTransportFailures = 0;

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            PairingAttemptOutcome outcome;
            try
            {
                outcome = await TryPairOnceAsync(cancellationToken).ConfigureAwait(false);
                consecutiveTransportFailures = 0;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                consecutiveTransportFailures++;
                if (consecutiveTransportFailures >= MaxConsecutiveTransportFailures)
                {
                    ApplicationLog.PairingFlowBackendUnreachableGivingUp(
                        logger,
                        MaxConsecutiveTransportFailures);
                    throw new BackendUnreachableException(MaxConsecutiveTransportFailures);
                }

                ApplicationLog.PairingFlowBackendUnreachable(
                    logger,
                    consecutiveTransportFailures,
                    MaxConsecutiveTransportFailures);
                await Task.Delay(TransportFailureBackoff, timeProvider, cancellationToken).ConfigureAwait(false);
                continue;
            }
            catch (Exception ex)
            {
                ApplicationLog.PairingFlowTransportFailed(logger, ex);
                await Task.Delay(TransportFailureBackoff, timeProvider, cancellationToken).ConfigureAwait(false);
                continue;
            }

            if (outcome == PairingAttemptOutcome.Approved)
                return;
        }
    }

    private async Task<PairingAttemptOutcome> TryPairOnceAsync(CancellationToken cancellationToken)
    {
        PairingStartResponseDto start = await client.StartAsync(cancellationToken).ConfigureAwait(false);
        ApplicationLog.PairingFlowAwaitingApproval(
            logger,
            start.FormattedUserCode,
            start.VerificationUri,
            start.ExpiresInSeconds);

        TimeSpan interval = TimeSpan.FromSeconds(start.IntervalSeconds);
        DateTimeOffset deadline = timeProvider.GetUtcNow().AddSeconds(start.ExpiresInSeconds);

        while (!cancellationToken.IsCancellationRequested && timeProvider.GetUtcNow() < deadline)
        {
            await Task.Delay(interval, timeProvider, cancellationToken).ConfigureAwait(false);

            PairingPollResultDto result = await client.PollAsync(start.DeviceCode, cancellationToken).ConfigureAwait(false);
            switch (result.Status)
            {
                case PairingTokenStatus.Pending:
                    continue;
                case PairingTokenStatus.Approved:
                    if (string.IsNullOrEmpty(result.Token))
                    {
                        ApplicationLog.PairingFlowMissingToken(logger);
                        return PairingAttemptOutcome.MissingToken;
                    }
                    await store.SaveAsync(result.Token, cancellationToken).ConfigureAwait(false);
                    holder.Set(result.Token);
                    ApplicationLog.PairingFlowApproved(logger);
                    return PairingAttemptOutcome.Approved;
                case PairingTokenStatus.Denied:
                    ApplicationLog.PairingFlowDenied(logger, start.FormattedUserCode);
                    return PairingAttemptOutcome.Denied;
                case PairingTokenStatus.Expired:
                    ApplicationLog.PairingFlowExpired(logger, start.FormattedUserCode);
                    return PairingAttemptOutcome.Expired;
            }
        }

        cancellationToken.ThrowIfCancellationRequested();
        ApplicationLog.PairingFlowExpired(logger, start.FormattedUserCode);
        return PairingAttemptOutcome.Expired;
    }
}
