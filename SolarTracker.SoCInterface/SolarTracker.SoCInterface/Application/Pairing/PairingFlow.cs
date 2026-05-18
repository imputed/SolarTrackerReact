using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Application.Authentication;
using SolarTracker.SoCInterface.Application.HardwareTypes;
using SolarTracker.SoCInterface.Logging;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.SoCInterface.Application.Pairing;

public sealed class PairingFlow(
    ISoCPairingClient client,
    IHardwareTypeCatalogValidator hardwareTypeCatalogValidator,
    IOptions<SoCInterfaceClientOptions> options,
    IDeviceTokenStore store,
    DeviceTokenHolder holder,
    TimeProvider timeProvider,
    ILogger<PairingFlow> logger) : ISoCPairingFlow
{
    private const int MaxConsecutiveTransportFailures = 5;

    private static readonly TimeSpan TransportFailureBackoff = TimeSpan.FromSeconds(10);

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        SoCInterfaceLog.Application.PairingFlowEntering(logger);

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
            catch (HardwareTypeCatalogValidationException ex)
            {
                SoCInterfaceLog.Application.PairingFlowHardwareTypesMissing(
                    logger,
                    string.Join(", ", ex.MissingHardwareTypeKeys));
                throw;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                consecutiveTransportFailures++;
                if (consecutiveTransportFailures >= MaxConsecutiveTransportFailures)
                {
                    SoCInterfaceLog.Application.PairingFlowBackendUnreachableGivingUp(
                        logger,
                        MaxConsecutiveTransportFailures);
                    throw new BackendUnreachableException(MaxConsecutiveTransportFailures);
                }

                SoCInterfaceLog.Application.PairingFlowBackendUnreachable(
                    logger,
                    consecutiveTransportFailures,
                    MaxConsecutiveTransportFailures);
                await Task.Delay(TransportFailureBackoff, timeProvider, cancellationToken).ConfigureAwait(false);
                continue;
            }
            catch (Exception ex)
            {
                SoCInterfaceLog.Application.PairingFlowTransportFailed(logger, ex);
                await Task.Delay(TransportFailureBackoff, timeProvider, cancellationToken).ConfigureAwait(false);
                continue;
            }

            if (outcome == PairingAttemptOutcome.Approved)
                return;
        }
    }

    private async Task<PairingAttemptOutcome> TryPairOnceAsync(CancellationToken cancellationToken)
    {
        await hardwareTypeCatalogValidator.ValidateAsync(cancellationToken).ConfigureAwait(false);

        PairingStartRequestDto manifest = BuildManifest();
        PairingStartResponseDto start = await client.StartAsync(manifest, cancellationToken).ConfigureAwait(false);
        SoCInterfaceLog.Application.PairingFlowAwaitingApproval(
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
                        SoCInterfaceLog.Application.PairingFlowMissingToken(logger);
                        return PairingAttemptOutcome.MissingToken;
                    }
                    await store.SaveAsync(result.Token, cancellationToken).ConfigureAwait(false);
                    holder.Set(result.Token);
                    SoCInterfaceLog.Application.PairingFlowApproved(logger);
                    return PairingAttemptOutcome.Approved;
                case PairingTokenStatus.Denied:
                    SoCInterfaceLog.Application.PairingFlowDenied(logger, start.FormattedUserCode);
                    return PairingAttemptOutcome.Denied;
                case PairingTokenStatus.Expired:
                    SoCInterfaceLog.Application.PairingFlowExpired(logger, start.FormattedUserCode);
                    return PairingAttemptOutcome.Expired;
            }
        }

        cancellationToken.ThrowIfCancellationRequested();
        SoCInterfaceLog.Application.PairingFlowExpired(logger, start.FormattedUserCode);
        return PairingAttemptOutcome.Expired;
    }

    private PairingStartRequestDto BuildManifest()
    {
        SoCInterfaceClientOptions value = options.Value;
        return new PairingStartRequestDto(
            value.HardwareConfigurationGuid,
            value.PinSets.Select(static pinSet => new PairingSolarModuleManifestDto(
                pinSet.SolarModuleGuid,
                new PairingSensorManifestDto(
                    pinSet.TiltSensor.Type,
                    pinSet.TiltSensor.MultiplexerChannel,
                    pinSet.TiltSensor.DeviceAddress),
                new PairingSensorManifestDto(
                    pinSet.CurrentSensor.Type,
                    pinSet.CurrentSensor.MultiplexerChannel,
                    pinSet.CurrentSensor.DeviceAddress),
                pinSet.LinearMotors.Select(static motor => new PairingLinearMotorManifestDto(
                    motor.LinearMotorId,
                    motor.Type,
                    motor.MoveUpPin,
                    motor.MoveDownPin)).ToList())).ToList());
    }
}
