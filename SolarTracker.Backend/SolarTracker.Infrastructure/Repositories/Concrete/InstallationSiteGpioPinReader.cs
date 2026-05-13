using Microsoft.EntityFrameworkCore;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Domain.ValueObjects;
using SolarTracker.Infrastructure.Persistence;

namespace SolarTracker.Infrastructure.Repositories.Concrete;

public sealed class InstallationSiteGpioPinReader(SolarTrackerDbContext dbContext) : IInstallationSiteGpioPinReader
{
    public async ValueTask<InstallationSiteGpioPinSnapshot?> GetSnapshotForSolarPanelAsync(
        int solarPanelId,
        CancellationToken cancellationToken)
    {
        int? installationSiteId = await dbContext.SolarPanels
            .AsNoTracking()
            .Where(p => p.Id == solarPanelId)
            .Select(p => (int?)p.InstallationSiteId)
            .FirstOrDefaultAsync(cancellationToken);

        if (installationSiteId is null)
            return null;

        int siteId = installationSiteId.Value;

        var linearMotorRows = await dbContext.LinearMotors
            .AsNoTracking()
            .Where(m => m.SolarPanel.InstallationSiteId == siteId)
            .Select(m => new { m.Id, m.MoveUpGpioPin, m.MoveDownGpioPin })
            .ToListAsync(cancellationToken);

        var tiltRows = await dbContext.TiltMeasuringUnits
            .AsNoTracking()
            .Where(t => t.SolarPanel.InstallationSiteId == siteId)
            .Select(t => new { t.Id, t.GpioPin })
            .ToListAsync(cancellationToken);

        var currentRows = await dbContext.CurrentMeasuringUnits
            .AsNoTracking()
            .Where(c => c.SolarPanel.InstallationSiteId == siteId)
            .Select(c => new { c.Id, c.GpioPin })
            .ToListAsync(cancellationToken);

        List<GpioPinAssignment> assignments = new(
            (linearMotorRows.Count * 2) + tiltRows.Count + currentRows.Count);

        foreach (var motor in linearMotorRows)
        {
            assignments.Add(new GpioPinAssignment(motor.MoveUpGpioPin, GpioPinOwnerKind.LinearMotor, motor.Id));
            assignments.Add(new GpioPinAssignment(motor.MoveDownGpioPin, GpioPinOwnerKind.LinearMotor, motor.Id));
        }

        foreach (var tilt in tiltRows)
            assignments.Add(new GpioPinAssignment(tilt.GpioPin, GpioPinOwnerKind.TiltMeasuringUnit, tilt.Id));

        foreach (var current in currentRows)
            assignments.Add(new GpioPinAssignment(current.GpioPin, GpioPinOwnerKind.CurrentMeasuringUnit, current.Id));

        return new InstallationSiteGpioPinSnapshot(siteId, assignments);
    }
}
