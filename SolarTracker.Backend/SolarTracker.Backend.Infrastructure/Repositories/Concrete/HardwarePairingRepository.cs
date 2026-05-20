using Microsoft.EntityFrameworkCore;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.Infrastructure.Persistence.Entities;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Infrastructure.Repositories.Concrete;

public sealed class HardwarePairingRepository(SolarTrackerDbContext dbContext) : IHardwarePairingRepository
{
    public async ValueTask<int?> FindExistingInstallationSiteIdAsync(
        PairingStartRequestDto manifest,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(manifest);

        HashSet<Guid> manifestModuleGuids = manifest.SolarModules
            .Select(static module => module.SolarModuleGuid)
            .ToHashSet();

        var candidates = await dbContext.SolarPanels
            .AsNoTracking()
            .Where(panel => panel.HardwareConfigurationGuid == manifest.HardwareConfigurationGuid)
            .Select(panel => new { panel.InstallationSiteId, panel.SolarModuleGuid })
            .ToListAsync(cancellationToken);

        List<int> matchingSiteIds = candidates
            .GroupBy(static panel => panel.InstallationSiteId)
            .Where(group =>
                group.Count() == manifestModuleGuids.Count &&
                group.All(panel => manifestModuleGuids.Contains(panel.SolarModuleGuid)))
            .Select(static group => group.Key)
            .ToList();

        return matchingSiteIds.Count == 1 ? matchingSiteIds[0] : null;
    }

    public async ValueTask<IReadOnlyList<PairingSolarModuleAssignmentDto>> ApplyAsync(
        int installationSiteId,
        PairingStartRequestDto manifest,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(manifest);

        List<SolarPanelDb> sitePanels = await dbContext.SolarPanels
            .Include(panel => panel.TiltMeasuringUnit)
            .Include(panel => panel.CurrentMeasuringUnit)
            .Include(panel => panel.LinearMotors)
            .Where(panel => panel.InstallationSiteId == installationSiteId)
            .ToListAsync(cancellationToken);

        bool sameConfiguration = sitePanels.Any(panel =>
            panel.HardwareConfigurationGuid == manifest.HardwareConfigurationGuid);
        if (!sameConfiguration)
            ClearSiteHardware(sitePanels);

        foreach (PairingSolarModuleManifestDto module in manifest.SolarModules)
        {
            SolarPanelDb panel = sitePanels.FirstOrDefault(panel => panel.SolarModuleGuid == module.SolarModuleGuid)
                ?? await CreatePanelAsync(
                    sitePanels,
                    installationSiteId,
                    manifest.HardwareConfigurationGuid,
                    module,
                    cancellationToken);

            bool shouldWriteHardware = !sameConfiguration || panel.Id == 0 || !HasSameLinearMotorLayout(panel, module);
            panel.HardwareConfigurationGuid = manifest.HardwareConfigurationGuid;
            panel.SolarModuleGuid = module.SolarModuleGuid;

            if (shouldWriteHardware)
                ReplacePanelHardware(panel, module);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return sitePanels
            .Where(panel => manifest.SolarModules.Any(module => module.SolarModuleGuid == panel.SolarModuleGuid))
            .Select(panel => new PairingSolarModuleAssignmentDto(panel.Id, panel.SolarModuleGuid))
            .OrderBy(assignment => assignment.SolarPanelId)
            .ToList();
    }

    public async ValueTask ClearConfiguredHardwareAsync(
        int installationSiteId,
        CancellationToken cancellationToken)
    {
        List<SolarPanelDb> sitePanels = await dbContext.SolarPanels
            .Where(panel => panel.InstallationSiteId == installationSiteId)
            .ToListAsync(cancellationToken);

        if (sitePanels.Count == 0)
            return;

        dbContext.SolarPanels.RemoveRange(sitePanels);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async ValueTask<SolarPanelDb> CreatePanelAsync(
        List<SolarPanelDb> sitePanels,
        int installationSiteId,
        Guid hardwareConfigurationGuid,
        PairingSolarModuleManifestDto module,
        CancellationToken cancellationToken)
    {
        var panel = new SolarPanelDb
        {
            InstallationSiteId = installationSiteId,
            SolarModuleGuid = module.SolarModuleGuid,
            HardwareConfigurationGuid = hardwareConfigurationGuid,
            SerialNumber = module.SolarModuleGuid.ToString("D"),
        };

        await dbContext.SolarPanels.AddAsync(panel, cancellationToken);
        dbContext.SolarTrackingConfigurations.Add(new SolarTrackingConfigurationDb
        {
            SolarPanel = panel,
            PositionThresholdDegrees = 1d,
            StepDurationMs = 1000,
            MaxAdjustmentSteps = 10,
            Enabled = true,
        });
        sitePanels.Add(panel);
        return panel;
    }

    private void ClearSiteHardware(IEnumerable<SolarPanelDb> panels)
    {
        foreach (SolarPanelDb panel in panels)
            ClearPanelHardware(panel);
    }

    private void ReplacePanelHardware(SolarPanelDb panel, PairingSolarModuleManifestDto module)
    {
        ClearPanelHardware(panel);
        panel.TiltMeasuringUnit = new TiltMeasuringUnitDb
        {
            SolarPanel = panel,
            Name = module.TiltSensor.Type,
        };
        panel.CurrentMeasuringUnit = new CurrentMeasuringUnitDb
        {
            SolarPanel = panel,
            Name = module.CurrentSensor.Type,
        };
        panel.LinearMotors = module.LinearMotors
            .Select(motor => new LinearMotorDb
            {
                SolarPanel = panel,
                Name = motor.Type,
                Ordinal = motor.Ordinal,
            })
            .ToList();
    }

    private static bool HasSameLinearMotorLayout(SolarPanelDb panel, PairingSolarModuleManifestDto module)
    {
        if (panel.LinearMotors.Count != module.LinearMotors.Count)
            return false;

        return module.LinearMotors.All(manifestMotor =>
            panel.LinearMotors.Any(persistedMotor =>
                string.Equals(persistedMotor.Name, manifestMotor.Type, StringComparison.Ordinal) &&
                persistedMotor.Ordinal == manifestMotor.Ordinal));
    }

    private void ClearPanelHardware(SolarPanelDb panel)
    {
        if (panel.TiltMeasuringUnit is not null)
            dbContext.TiltMeasuringUnits.Remove(panel.TiltMeasuringUnit);
        if (panel.CurrentMeasuringUnit is not null)
            dbContext.CurrentMeasuringUnits.Remove(panel.CurrentMeasuringUnit);
        dbContext.LinearMotors.RemoveRange(panel.LinearMotors);
        panel.TiltMeasuringUnit = null;
        panel.CurrentMeasuringUnit = null;
        panel.LinearMotors = [];
    }
}
