using Microsoft.Extensions.Logging;
using SolarTracker.Application.Authentication;
using SolarTracker.Application.Errors;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Logging;
using SolarTracker.Application.Mapping;
using SolarTracker.Application.Results;
using SolarTracker.Domain.Entities;
using SolarTracker.SoCContracts.Pairing;

using SolarTracker.Application.Enums;
namespace SolarTracker.Application.Services;

public sealed class SoCDevicePairingService(
    ISoCDevicePairingStore store,
    ISoCDeviceRepository deviceRepository,
    IHardwarePairingRepository hardwarePairingRepository,
    ISoCDeviceQueryHandler deviceQueryHandler,
    IInstallationSiteQueryHandler installationSiteQueryHandler,
    ISoCConnectionRegistry connectionRegistry,
    TimeProvider timeProvider,
    ILogger<SoCDevicePairingService> logger) : ISoCDevicePairingService
{
    private const int IntervalSeconds = 5;
    private const int ExpiresInSeconds = 600;
    private const int MaxUserCodeAttempts = 16;
    private const string VerificationUri = "/pairings";
    private const string UserCodeAllocationFailed =
        "Failed to allocate a unique SoC device pairing user code after the maximum number of attempts.";
    private const string UnsupportedPairingStatusTemplate =
        "Unsupported SoC device pairing status '{0}'.";

    public ValueTask<PairingStartResponseDto> StartAsync(PairingStartRequestDto dto, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        DateTimeOffset now = timeProvider.GetUtcNow();
        SweepExpired(now);

        string deviceCode = SoCDeviceToken.Generate();
        string userCode = AllocateUniqueUserCode();
        DateTimeOffset expiresAt = now.AddSeconds(ExpiresInSeconds);

        SoCDevicePairing pairing = new()
        {
            DeviceCode = deviceCode,
            UserCode = userCode,
            CreatedAt = now,
            ExpiresAt = expiresAt,
            Manifest = dto,
        };
        store.Add(pairing);

        ApplicationLog.SoCDevicePairingStarted(logger, userCode, expiresAt);
        return ValueTask.FromResult(new PairingStartResponseDto(
            deviceCode,
            userCode,
            SoCPairingUserCode.Format(userCode),
            VerificationUri,
            IntervalSeconds,
            ExpiresInSeconds));
    }

    public ValueTask<PairingPollResultDto> PollAsync(string deviceCode, CancellationToken cancellationToken)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        SweepExpired(now);

        SoCDevicePairing? pairing = store.FindByDeviceCode(deviceCode);
        if (pairing is null)
            return ValueTask.FromResult(new PairingPollResultDto(PairingTokenStatus.Expired, null, []));

        if (pairing.IsExpired(now))
        {
            store.Remove(pairing.DeviceCode);
            return ValueTask.FromResult(new PairingPollResultDto(PairingTokenStatus.Expired, null, []));
        }

        return pairing.Status switch
        {
            SoCDevicePairingStatus.Pending =>
                ValueTask.FromResult(new PairingPollResultDto(PairingTokenStatus.Pending, null, [])),
            SoCDevicePairingStatus.Denied =>
                ConsumeDenied(pairing),
            SoCDevicePairingStatus.Approved =>
                ConsumeApproved(pairing),
            _ => throw new InvalidOperationException(
                string.Format(
                    System.Globalization.CultureInfo.InvariantCulture,
                    UnsupportedPairingStatusTemplate,
                    pairing.Status)),
        };
    }

    public async ValueTask<IReadOnlyList<PairingPendingDto>> ListPendingAsync(CancellationToken cancellationToken)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        SweepExpired(now);

        List<SoCDevicePairing> pending = store.ListAll()
            .Where(p => p.Status == SoCDevicePairingStatus.Pending && !p.IsExpired(now))
            .OrderBy(p => p.CreatedAt)
            .ToList();

        List<PairingPendingDto> result = new(pending.Count);
        foreach (SoCDevicePairing pairing in pending)
        {
            PairingMatchedSoCDeviceDto? matchedDevice =
                await FindMatchedDeviceAsync(pairing, cancellationToken);
            result.Add(pairing.ToPendingDto(matchedDevice));
        }

        return result;
    }

    public async ValueTask<Result> ApproveAsync(
        string userCode,
        ApproveSoCDevicePairingDto dto,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        DateTimeOffset now = timeProvider.GetUtcNow();
        SweepExpired(now);

        SoCDevicePairing? pairing = store.FindByUserCode(userCode);
        if (pairing is null)
        {
            ResultError error = SolarTrackerErrorCatalog.SoCDevicePairing.NotFound(userCode);
            ApplicationLog.SoCDevicePairingRejected(logger, userCode, error.Code, error.Message);
            return Result.NotFound(error);
        }

        if (pairing.IsExpired(now))
        {
            store.Remove(pairing.DeviceCode);
            ResultError error = SolarTrackerErrorCatalog.SoCDevicePairing.Expired(userCode);
            ApplicationLog.SoCDevicePairingRejected(logger, userCode, error.Code, error.Message);
            return Result.NotFound(error);
        }

        if (pairing.Status != SoCDevicePairingStatus.Pending)
        {
            ResultError error = SolarTrackerErrorCatalog.SoCDevicePairing.AlreadyResolved(
                userCode,
                pairing.Status.ToString());
            ApplicationLog.SoCDevicePairingRejected(logger, userCode, error.Code, error.Message);
            return Result.Failure(error);
        }

        if (await installationSiteQueryHandler.GetByIdAsync(dto.InstallationSiteId, cancellationToken) is null)
        {
            ResultError error = SolarTrackerErrorCatalog.SoCDevice.InstallationSiteMissing(dto.InstallationSiteId);
            ApplicationLog.SoCDevicePairingRejected(logger, userCode, error.Code, error.Message);
            return Result.NotFound(error);
        }

        SoCDevice? existingDevice = await deviceQueryHandler
            .FindByInstallationSiteIdAsync(dto.InstallationSiteId, cancellationToken);
        string plaintextToken = SoCDeviceToken.Generate();
        string tokenHash = SoCDeviceToken.Hash(plaintextToken);
        SoCDevice device;
        if (existingDevice is not null)
        {
            if (connectionRegistry.GetConnectionId(existingDevice.Id) is not null)
            {
                ResultError error = SolarTrackerErrorCatalog.SoCDevice.InstallationSiteAlreadyHasDevice(dto.InstallationSiteId);
                ApplicationLog.SoCDevicePairingRejected(logger, userCode, error.Code, error.Message);
                return Result.Failure(error);
            }

            await deviceRepository.ReissueTokenAsync(existingDevice.Id, dto.Name, tokenHash, cancellationToken);
            existingDevice.Name = dto.Name;
            existingDevice.TokenHash = tokenHash;
            existingDevice.LastSeenAt = null;
            existingDevice.IsActive = true;
            device = existingDevice;
        }
        else
        {
            device = new SoCDevice
            {
                InstallationSiteId = dto.InstallationSiteId,
                Name = dto.Name,
                TokenHash = tokenHash,
                CreatedAt = now,
                LastSeenAt = null,
                IsActive = true,
            };
            await deviceRepository.AddAsync(device, cancellationToken);
        }
        IReadOnlyList<PairingSolarModuleAssignmentDto> solarModules =
            await hardwarePairingRepository.ApplyAsync(dto.InstallationSiteId, pairing.Manifest, cancellationToken);

        pairing.Status = SoCDevicePairingStatus.Approved;
        pairing.IssuedPlaintextToken = plaintextToken;
        pairing.IssuedDeviceId = device.Id;
        pairing.IssuedSolarModules = solarModules;

        ApplicationLog.SoCDevicePairingApproved(logger, userCode, dto.InstallationSiteId, device.Id);
        return Result.Success();
    }

    private async ValueTask<PairingMatchedSoCDeviceDto?> FindMatchedDeviceAsync(
        SoCDevicePairing pairing,
        CancellationToken cancellationToken)
    {
        int? installationSiteId =
            await hardwarePairingRepository.FindExistingInstallationSiteIdAsync(pairing.Manifest, cancellationToken);
        if (!installationSiteId.HasValue)
            return null;

        SoCDevice? device = await deviceQueryHandler
            .FindByInstallationSiteIdAsync(installationSiteId.Value, cancellationToken);
        if (device is null || connectionRegistry.GetConnectionId(device.Id) is not null)
            return null;

        InstallationSite? site = await installationSiteQueryHandler
            .GetByIdAsync(installationSiteId.Value, cancellationToken);
        if (site is null)
            return null;

        return new PairingMatchedSoCDeviceDto(device.Id, site.Id, site.Name, device.Name);
    }

    public ValueTask<Result> DenyAsync(string userCode, CancellationToken cancellationToken)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        SweepExpired(now);

        SoCDevicePairing? pairing = store.FindByUserCode(userCode);
        if (pairing is null)
        {
            ResultError error = SolarTrackerErrorCatalog.SoCDevicePairing.NotFound(userCode);
            ApplicationLog.SoCDevicePairingRejected(logger, userCode, error.Code, error.Message);
            return ValueTask.FromResult(Result.NotFound(error));
        }

        if (pairing.IsExpired(now))
        {
            store.Remove(pairing.DeviceCode);
            ResultError error = SolarTrackerErrorCatalog.SoCDevicePairing.Expired(userCode);
            ApplicationLog.SoCDevicePairingRejected(logger, userCode, error.Code, error.Message);
            return ValueTask.FromResult(Result.NotFound(error));
        }

        if (pairing.Status != SoCDevicePairingStatus.Pending)
        {
            ResultError error = SolarTrackerErrorCatalog.SoCDevicePairing.AlreadyResolved(
                userCode,
                pairing.Status.ToString());
            ApplicationLog.SoCDevicePairingRejected(logger, userCode, error.Code, error.Message);
            return ValueTask.FromResult(Result.Failure(error));
        }

        pairing.Status = SoCDevicePairingStatus.Denied;
        ApplicationLog.SoCDevicePairingDenied(logger, userCode);
        return ValueTask.FromResult(Result.Success());
    }

    private ValueTask<PairingPollResultDto> ConsumeApproved(SoCDevicePairing pairing)
    {
        string? token = pairing.IssuedPlaintextToken;
        store.Remove(pairing.DeviceCode);
        if (pairing.IssuedDeviceId.HasValue)
            ApplicationLog.SoCDevicePairingTokenConsumed(logger, pairing.IssuedDeviceId.Value);
        return ValueTask.FromResult(new PairingPollResultDto(
            PairingTokenStatus.Approved,
            token,
            pairing.IssuedSolarModules));
    }

    private ValueTask<PairingPollResultDto> ConsumeDenied(SoCDevicePairing pairing)
    {
        store.Remove(pairing.DeviceCode);
        return ValueTask.FromResult(new PairingPollResultDto(PairingTokenStatus.Denied, null, []));
    }

    private string AllocateUniqueUserCode()
    {
        for (int attempt = 0; attempt < MaxUserCodeAttempts; attempt++)
        {
            string candidate = SoCPairingUserCode.Generate();
            if (!store.ContainsUserCode(candidate))
                return candidate;
        }

        throw new InvalidOperationException(UserCodeAllocationFailed);
    }

    private void SweepExpired(DateTimeOffset now)
    {
        int removed = store.RemoveExpired(now);
        if (removed > 0)
            ApplicationLog.SoCDevicePairingExpiredSwept(logger, removed);
    }
}
