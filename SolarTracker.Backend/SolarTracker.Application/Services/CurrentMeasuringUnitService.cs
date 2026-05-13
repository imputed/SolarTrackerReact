using Microsoft.Extensions.Logging;
using SolarTracker.Application.Dtos.CurrentMeasuringUnit;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Logging;
using SolarTracker.Application.Mapping;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.Errors;
using SolarTracker.Domain.Services;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Application.Services;

public sealed class CurrentMeasuringUnitService(
    ICurrentMeasuringUnitRepository repository,
    IInstallationSiteGpioPinReader gpioPinReader,
    ILogger<CurrentMeasuringUnitService> logger) : ICurrentMeasuringUnitService
{
    public async ValueTask<int> AddAsync(CreateCurrentMeasuringUnitDto dto, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        await EnsurePinIsFreeAsync(
            dto.SolarPanelId,
            excludedOwnerEntityId: null,
            dto.GpioPin,
            cancellationToken);

        CurrentMeasuringUnit entity = dto.ToDomain();
        await repository.AddAsync(entity, cancellationToken);
        ApplicationLog.CreatedCurrentMeasuringUnit(logger, entity.Id, entity.SolarPanelId);
        return entity.Id;
    }

    public async ValueTask UpdateAsync(UpdateCurrentMeasuringUnitDto dto, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        await EnsurePinIsFreeAsync(
            dto.SolarPanelId,
            excludedOwnerEntityId: dto.Id,
            dto.GpioPin,
            cancellationToken);

        CurrentMeasuringUnit entity = dto.ToDomain();
        await repository.UpdateAsync(entity, cancellationToken);
        ApplicationLog.UpdatedCurrentMeasuringUnit(logger, entity.Id);
    }

    public async ValueTask DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await repository.DeleteAsync(id, cancellationToken);
        ApplicationLog.DeletedCurrentMeasuringUnit(logger, id);
    }

    private async ValueTask EnsurePinIsFreeAsync(
        int solarPanelId,
        int? excludedOwnerEntityId,
        int gpioPin,
        CancellationToken cancellationToken)
    {
        InstallationSiteGpioPinSnapshot? snapshot =
            await gpioPinReader.GetSnapshotForSolarPanelAsync(solarPanelId, cancellationToken);
        if (snapshot is null)
            return;

        (int Pin, string PropertyName)[] proposed =
        [
            (gpioPin, nameof(CreateCurrentMeasuringUnitDto.GpioPin)),
        ];

        IReadOnlyList<GpioPinConflict> conflicts = GpioPinUniquenessChecker.FindConflicts(
            snapshot.Assignments,
            GpioPinOwnerKind.CurrentMeasuringUnit,
            excludedOwnerEntityId,
            proposed);

        if (conflicts.Count == 0)
            return;

        ApplicationLog.GpioPinAssignmentRejected(logger, solarPanelId, conflicts.Count);
        throw new GpioPinAlreadyAssignedException(conflicts);
    }
}
