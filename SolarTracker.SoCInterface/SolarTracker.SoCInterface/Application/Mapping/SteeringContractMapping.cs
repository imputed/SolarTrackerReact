using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Application.Mapping;

/// <summary>
/// Pure translation between the realtime wire contracts (linked from the
/// backend) and the SoC's domain value objects. Mapping has no I/O and no
/// business rules; it only renames and clamps.
/// </summary>
internal static class SteeringContractMapping
{
    internal static LinearMotorPinPair ToDomain(SteeringPinPair wirePair) =>
        new(wirePair.MoveUpPin, wirePair.MoveDownPin);

    internal static GpioPin ToDomainGpioPin(int wireGpioPin) =>
        new(wireGpioPin);

    internal static TiltReadResponse ToWire(TiltMeasurement measurement) =>
        new(measurement.Degrees, measurement.TimestampUtc);
}
