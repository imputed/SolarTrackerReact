using Microsoft.Extensions.Logging;
using SolarTracker.Application.Dtos.InstallationSite;
using SolarTracker.Application.Interfaces.QueryHandlers;
using SolarTracker.Application.Interfaces.Realtime;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Logging;
using SolarTracker.Application.Mapping;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Services;

public sealed class InstallationSiteService(
    IInstallationSiteRepository repository,
    IHardwarePairingRepository hardwarePairingRepository,
    ISoCDeviceQueryHandler socDeviceQueryHandler,
    ISoCDeviceRepository socDeviceRepository,
    ISoCInstallationSiteConnectionDisconnect connectionDisconnect,
    ILogger<InstallationSiteService> logger) : IInstallationSiteService
{
    public async ValueTask<int> AddAsync(CreateInstallationSiteDto dto, CancellationToken cancellationToken)
    {
        var entity = dto.ToDomain();
        await repository.AddAsync(entity, cancellationToken);
        ApplicationLog.CreatedInstallationSite(logger, entity.Id, entity.Name);
        return entity.Id;
    }

    public async ValueTask UpdateAsync(UpdateInstallationSiteDto dto, CancellationToken cancellationToken)
    {
        var entity = dto.ToDomain();
        await repository.UpdateAsync(entity, cancellationToken);
        ApplicationLog.UpdatedInstallationSite(logger, entity.Id);
    }

    public async ValueTask DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await repository.DeleteAsync(id, cancellationToken);
        ApplicationLog.DeletedInstallationSite(logger, id);
    }

    public async ValueTask RevokeConfiguredPairingAsync(int id, CancellationToken cancellationToken)
    {
        int disconnectedDeviceId = await connectionDisconnect.TryDisconnectAsync(id, cancellationToken);
        await hardwarePairingRepository.ClearConfiguredHardwareAsync(id, cancellationToken);

        SoCDevice? device = await socDeviceQueryHandler
            .FindByInstallationSiteIdAsync(id, cancellationToken);
        if (device is not null)
            await socDeviceRepository.DeleteAsync(device.Id, cancellationToken);

        ApplicationLog.RevokedConfiguredInstallationSitePairing(logger, id, disconnectedDeviceId, device?.Id);
    }
}