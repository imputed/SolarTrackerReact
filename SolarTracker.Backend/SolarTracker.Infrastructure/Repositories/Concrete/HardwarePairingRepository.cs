using Microsoft.EntityFrameworkCore;
using SolarTracker.Application.Interfaces.Repositories;
using SolarTracker.Infrastructure.Persistence;
using SolarTracker.Infrastructure.Persistence.Entities;
using SolarTracker.SoCContracts.Pairing;

namespace SolarTracker.Infrastructure.Repositories.Concrete;

public sealed class HardwarePairingRepository(SolarTrackerDbContext dbContext) : IHardwarePairingRepository
{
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

            bool shouldWriteHardware = !sameConfiguration || panel.Id == 0;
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
            GpioPin = module.TiltSensor.MultiplexerChannel,
        };
        panel.CurrentMeasuringUnit = new CurrentMeasuringUnitDb
        {
            SolarPanel = panel,
            Name = module.CurrentSensor.Type,
            GpioPin = module.CurrentSensor.MultiplexerChannel,
        };
        panel.LinearMotors = module.LinearMotors
            .Select(motor => new LinearMotorDb
            {
                SolarPanel = panel,
                Name = motor.Type,
                MoveUpGpioPin = motor.MoveUpPin,
                MoveDownGpioPin = motor.MoveDownPin,
            })
            .ToList();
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
