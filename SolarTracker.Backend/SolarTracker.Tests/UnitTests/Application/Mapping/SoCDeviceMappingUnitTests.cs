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

        SoCDeviceDto dto = SoCDeviceMapping.ToDto(entity);

        Assert.Equal(11, dto.Id);
        Assert.Equal(5, dto.InstallationSiteId);
        Assert.Equal("rpi-roof", dto.Name);
        Assert.Equal(entity.CreatedAt, dto.CreatedAt);
        Assert.Equal(entity.LastSeenAt, dto.LastSeenAt);
        Assert.True(dto.IsActive);
    }

    [Fact]
    public void ToIssuance_ShouldIncludePlaintextTokenAndCreationMetadata_WhenInvoked()
    {
        SoCDevice entity = new()
        {
            Id = 12,
            InstallationSiteId = 6,
            Name = "barn-pi",
            TokenHash = new string('b', 64),
            CreatedAt = new DateTimeOffset(2026, 5, 13, 9, 0, 0, TimeSpan.Zero),
            LastSeenAt = null,
            IsActive = true,
        };

        SoCDeviceIssuanceDto issuance = SoCDeviceMapping.ToIssuance(entity, "plaintext-token-value");

        Assert.Equal(12, issuance.Id);
        Assert.Equal(6, issuance.InstallationSiteId);
        Assert.Equal("barn-pi", issuance.Name);
        Assert.Equal(entity.CreatedAt, issuance.CreatedAt);
        Assert.Equal("plaintext-token-value", issuance.Token);
    }
}
