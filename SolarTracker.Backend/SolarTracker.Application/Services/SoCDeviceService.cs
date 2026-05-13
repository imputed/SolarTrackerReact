using Microsoft.Extensions.Logging;
using SolarTracker.Application.Authentication;
using SolarTracker.Application.Dtos.SoCDevice;
using SolarTracker.Application.Errors;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Logging;
using SolarTracker.Application.Mapping;
using SolarTracker.Application.Results;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Services;

public sealed class SoCDeviceService(
    ISoCDeviceRepository repository,
    ISoCDeviceQueryHandler queryHandler,
    IInstallationSiteQueryHandler installationSiteQueryHandler,
    TimeProvider timeProvider,
    ILogger<SoCDeviceService> logger) : ISoCDeviceService
{
    public async Task<Result<SoCDeviceIssuanceDto>> AddAsync(
        CreateSoCDeviceDto dto,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (await installationSiteQueryHandler.GetByIdAsync(dto.InstallationSiteId, cancellationToken) is null)
        {
            ResultError error = SolarTrackerErrorCatalog.SoCDevice.InstallationSiteMissing(dto.InstallationSiteId);
            ApplicationLog.SoCDeviceCreationRejected(logger, dto.InstallationSiteId, error.Code, error.Message);
            return Result<SoCDeviceIssuanceDto>.NotFound(error);
        }

        if (await queryHandler.ExistsForInstallationSiteAsync(dto.InstallationSiteId, cancellationToken))
        {
            ResultError error = SolarTrackerErrorCatalog.SoCDevice.InstallationSiteAlreadyHasDevice(dto.InstallationSiteId);
            ApplicationLog.SoCDeviceCreationRejected(logger, dto.InstallationSiteId, error.Code, error.Message);
            return Result<SoCDeviceIssuanceDto>.Failure(error);
        }

        string plaintextToken = SoCDeviceToken.Generate();
        SoCDevice entity = new()
        {
            InstallationSiteId = dto.InstallationSiteId,
            Name = dto.Name,
            TokenHash = SoCDeviceToken.Hash(plaintextToken),
            CreatedAt = timeProvider.GetUtcNow(),
            LastSeenAt = null,
            IsActive = true,
        };

        await repository.AddAsync(entity, cancellationToken);
        ApplicationLog.IssuedSoCDevice(logger, entity.Id, entity.InstallationSiteId);
        return Result<SoCDeviceIssuanceDto>.Success(SoCDeviceMapping.ToIssuance(entity, plaintextToken));
    }

    public async ValueTask DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await repository.DeleteAsync(id, cancellationToken);
        ApplicationLog.DeletedSoCDevice(logger, id);
    }

    public ValueTask TouchLastSeenAsync(int id, DateTimeOffset timestamp, CancellationToken cancellationToken) =>
        repository.TouchLastSeenAsync(id, timestamp, cancellationToken);
}
