using Microsoft.Extensions.Logging;
using SolarTracker.Application.Dtos.LinearMotor;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Application.Interfaces.Services;
using SolarTracker.Application.Logging;
using SolarTracker.Application.Mapping;
using SolarTracker.Domain.Entities;
using SolarTracker.Domain.Errors;
using SolarTracker.Domain.Services;
using SolarTracker.Domain.ValueObjects;

namespace SolarTracker.Application.Services;

public sealed class LinearMotorService(
    ILinearMotorRepository repository,
    IInstallationSiteGpioPinReader gpioPinReader,
    ILogger<LinearMotorService> logger) : ILinearMotorService
{
    public async ValueTask<int> AddAsync(CreateLinearMotorDto dto, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        await EnsurePinsAreFreeAsync(
            dto.SolarPanelId,
            excludedOwnerEntityId: null,
            dto.MoveUpGpioPin,
            dto.MoveDownGpioPin,
            cancellationToken);

        LinearMotor entity = dto.ToDomain();
        await repository.AddAsync(entity, cancellationToken);
        ApplicationLog.CreatedLinearMotor(logger, entity.Id, entity.SolarPanelId);
        return entity.Id;
    }

    public async ValueTask UpdateAsync(UpdateLinearMotorDto dto, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        await EnsurePinsAreFreeAsync(
            dto.SolarPanelId,
            excludedOwnerEntityId: dto.Id,
            dto.MoveUpGpioPin,
            dto.MoveDownGpioPin,
            cancellationToken);

        LinearMotor entity = dto.ToDomain();
        await repository.UpdateAsync(entity, cancellationToken);
        ApplicationLog.UpdatedLinearMotor(logger, entity.Id);
    }

    public async ValueTask DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await repository.DeleteAsync(id, cancellationToken);
        ApplicationLog.DeletedLinearMotor(logger, id);
    }

    private async ValueTask EnsurePinsAreFreeAsync(
        int solarPanelId,
        int? excludedOwnerEntityId,
        int moveUpGpioPin,
        int moveDownGpioPin,
        CancellationToken cancellationToken)
    {
        InstallationSiteGpioPinSnapshot? snapshot =
            await gpioPinReader.GetSnapshotForSolarPanelAsync(solarPanelId, cancellationToken);
        if (snapshot is null)
            return;

        (int Pin, string PropertyName)[] proposed =
        [
            (moveUpGpioPin, nameof(CreateLinearMotorDto.MoveUpGpioPin)),
            (moveDownGpioPin, nameof(CreateLinearMotorDto.MoveDownGpioPin)),
        ];

        IReadOnlyList<GpioPinConflict> conflicts = GpioPinUniquenessChecker.FindConflicts(
            snapshot.Assignments,
            GpioPinOwnerKind.LinearMotor,
            excludedOwnerEntityId,
            proposed);

        if (conflicts.Count == 0)
            return;

        ApplicationLog.GpioPinAssignmentRejected(logger, solarPanelId, conflicts.Count);
        throw new GpioPinAlreadyAssignedException(conflicts);
    }
}
