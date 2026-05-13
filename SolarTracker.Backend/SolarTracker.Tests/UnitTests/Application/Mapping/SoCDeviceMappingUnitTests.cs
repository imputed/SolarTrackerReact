using SolarTracker.Application.Dtos.SoCDevice;
using SolarTracker.Application.Mapping;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Application.Mapping;

public sealed class SoCDeviceMappingUnitTests
{
    [Fact]
    public void ToDto_ShouldProjectAllScalarFieldsAndOmitTokenHash_WhenEntityIsActive()
    {
        SoCDevice entity = new()
        {
            Id = 11,
            InstallationSiteId = 5,
            Name = "rpi-roof",
            TokenHash = new string('a', 64),
            CreatedAt = new DateTimeOffset(2026, 5, 13, 8, 0, 0, TimeSpan.Zero),
            LastSeenAt = new DateTimeOffset(2026, 5, 13, 8, 30, 0, TimeSpan.Zero),
            IsActive = true,
        };

        SoCDeviceDto dto = entity.ToDto();

        Assert.Equal(11, dto.Id);
        Assert.Equal(5, dto.InstallationSiteId);
        Assert.Equal("rpi-roof", dto.Name);
        Assert.Equal(entity.CreatedAt, dto.CreatedAt);
        Assert.Equal(entity.LastSeenAt, dto.LastSeenAt);
        Assert.True(dto.IsActive);
    }
}
