using SolarTracker.SoCInterface.Application.Mapping;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCContracts.Realtime.Contracts.Responses;

namespace SolarTracker.SoCInterface.Tests.Application.Mapping;

public sealed class SteeringContractMappingUnitTests
{
    [Fact]
    public void ToWire_FromMeasurement_PreservesValues()
    {
        DateTime timestamp = new(2026, 5, 13, 10, 47, 0, DateTimeKind.Utc);
        TiltMeasurement measurement = new(Degrees: 42.5d, TimestampUtc: timestamp);

        TiltReadResponse wire = measurement.ToWire();

        Assert.Equal(42.5d, wire.Degrees);
        Assert.Equal(timestamp, wire.TimestampUtc);
    }
}
