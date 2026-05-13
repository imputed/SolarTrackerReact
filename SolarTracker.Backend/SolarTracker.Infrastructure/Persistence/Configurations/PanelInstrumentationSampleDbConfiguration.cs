using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Infrastructure.Persistence.Configurations;

internal sealed class PanelInstrumentationSampleDbConfiguration : IEntityTypeConfiguration<PanelInstrumentationSampleDb>
{
    public void Configure(EntityTypeBuilder<PanelInstrumentationSampleDb> builder)
    {
        builder.ToTable("PanelInstrumentationSamples");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.RecordedAtUtc).IsRequired();
        builder.Property(x => x.TiltDegrees).IsRequired();
        builder.Property(x => x.CurrentMilliamps).IsRequired();
        builder.HasIndex(x => x.SolarPanelId);
        builder.HasIndex(x => x.RecordedAtUtc);
        builder.HasOne(x => x.SolarPanel)
            .WithMany()
            .HasForeignKey(x => x.SolarPanelId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
