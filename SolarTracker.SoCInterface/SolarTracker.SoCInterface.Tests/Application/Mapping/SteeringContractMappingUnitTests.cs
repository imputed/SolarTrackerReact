using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.SoCInterface.Application.Mapping;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Tests.Application.Mapping;

public sealed class SteeringContractMappingUnitTests
{
    [Fact]
    public void ToDomain_FromWirePair_PreservesPinNumbers()
    {
        SteeringPinPair wire = new(MoveUpPin: 17, MoveDownPin: 27);

        LinearMotorPinPair domain = SteeringContractMapping.ToDomain(wire);

        Assert.Equal(17, domain.MoveUpPin);
        Assert.Equal(27, domain.MoveDownPin);
    }

    [Fact]
    public void ToDomainGpioPin_FromWireInt_BuildsGpioPin()
    {
        GpioPin pin = SteeringContractMapping.ToDomainGpioPin(22);

        Assert.Equal(22, pin.Number);
    }

    [Fact]
    public void ToDomainGpioPin_NegativeInt_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => SteeringContractMapping.ToDomainGpioPin(-1));
    }

    [Fact]
    public void ToWire_FromMeasurement_PreservesValues()
    {
        DateTime timestamp = new(2026, 5, 13, 10, 47, 0, DateTimeKind.Utc);
        TiltMeasurement measurement = new(Degrees: 42.5d, TimestampUtc: timestamp);

        TiltReadResponse wire = SteeringContractMapping.ToWire(measurement);

        Assert.Equal(42.5d, wire.Degrees);
        Assert.Equal(timestamp, wire.TimestampUtc);
    }
}
