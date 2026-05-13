using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Infrastructure.Persistence.Configurations;

internal sealed class PanelInstrumentationCaptureScheduleConfigurationDbConfiguration
    : IEntityTypeConfiguration<PanelInstrumentationCaptureScheduleConfigurationDb>
{
    public void Configure(EntityTypeBuilder<PanelInstrumentationCaptureScheduleConfigurationDb> builder)
    {
        builder.ToTable("PanelInstrumentationCaptureScheduleConfigurations");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.IntervalMinutes).IsRequired();
    }
}
