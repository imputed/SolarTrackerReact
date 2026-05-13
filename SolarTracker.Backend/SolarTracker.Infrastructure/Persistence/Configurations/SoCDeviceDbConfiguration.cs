using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SolarTracker.Application.Authentication;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Infrastructure.Persistence.Configurations;

internal sealed class SoCDeviceDbConfiguration : IEntityTypeConfiguration<SoCDeviceDb>
{
    public void Configure(EntityTypeBuilder<SoCDeviceDb> entity)
    {
        entity.ToTable("SoCDevices");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).HasMaxLength(128).IsRequired();
        entity.Property(e => e.TokenHash).HasMaxLength(SoCDeviceToken.HashHexLength).IsRequired();
        entity.Property(e => e.IsActive).IsRequired();

        entity.HasIndex(e => e.InstallationSiteId).IsUnique();
        entity.HasIndex(e => e.TokenHash).IsUnique();

        entity.HasOne(e => e.InstallationSite)
            .WithMany()
            .HasForeignKey(e => e.InstallationSiteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
