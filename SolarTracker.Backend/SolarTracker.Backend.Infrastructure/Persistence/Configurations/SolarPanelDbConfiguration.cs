using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Infrastructure.Persistence.Configurations;

internal sealed class SolarPanelDbConfiguration : IEntityTypeConfiguration<SolarPanelDb>
{
    public void Configure(EntityTypeBuilder<SolarPanelDb> entity)
    {
        entity.ToTable("SolarPanels");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.InstallationSiteId);
        entity.HasIndex(e => e.SolarModuleGuid);
        entity.Property(e => e.SerialNumber).HasMaxLength(128);
        entity.Property(e => e.SolarModuleGuid).IsRequired();
        entity.Property(e => e.HardwareConfigurationGuid).IsRequired();

        entity.HasOne(e => e.InstallationSite)
            .WithMany(e => e.SolarPanels)
            .HasForeignKey(e => e.InstallationSiteId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.TiltMeasuringUnit)
            .WithOne(e => e.SolarPanel)
            .HasForeignKey<TiltMeasuringUnitDb>(e => e.SolarPanelId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.CurrentMeasuringUnit)
            .WithOne(e => e.SolarPanel)
            .HasForeignKey<CurrentMeasuringUnitDb>(e => e.SolarPanelId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
