using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SolarTracker.Infrastructure.Persistence.Entities;

namespace SolarTracker.Infrastructure.Persistence.Configurations;

internal sealed class HardwareTypeDbConfiguration : IEntityTypeConfiguration<HardwareTypeDb>
{
    public void Configure(EntityTypeBuilder<HardwareTypeDb> entity)
    {
        entity.ToTable("HardwareTypes");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.Key).IsUnique();
        entity.Property(e => e.Key).HasMaxLength(64).IsRequired();
        entity.Property(e => e.DisplayName).HasMaxLength(128).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(64).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(512).IsRequired();

        entity.HasData(
            new HardwareTypeDb
            {
                Id = 1,
                Key = "MPU6050",
                DisplayName = "MPU-6050",
                Category = "TiltSensor",
                Description = "I2C accelerometer and gyroscope module used for tilt sensing.",
            },
            new HardwareTypeDb
            {
                Id = 2,
                Key = "INA219",
                DisplayName = "INA219",
                Category = "CurrentSensor",
                Description = "I2C current and voltage monitor used for solar panel instrumentation.",
            },
            new HardwareTypeDb
            {
                Id = 3,
                Key = "TCA9548A",
                DisplayName = "TCA9548A",
                Category = "I2cMultiplexer",
                Description = "I2C multiplexer used to isolate sensor channels on the SoC bus.",
            },
            new HardwareTypeDb
            {
                Id = 4,
                Key = "L298N",
                DisplayName = "L298N",
                Category = "MotorDriver",
                Description = "Dual H-bridge motor driver used to control linear motor movement.",
            });
    }
}
