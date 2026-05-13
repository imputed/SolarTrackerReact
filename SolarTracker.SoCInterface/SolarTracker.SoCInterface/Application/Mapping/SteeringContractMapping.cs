using SolarTracker.Application.Realtime.Contracts;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Domain.Steering;

namespace SolarTracker.SoCInterface.Application.Mapping;

internal static class SteeringContractMapping
{
    internal static LinearMotorPinPair ToDomain(this SteeringPinPair wirePair) =>
        new(wirePair.MoveUpPin, wirePair.MoveDownPin);

    internal static GpioPin ToDomainGpioPin(this int wireGpioPin) =>
        new(wireGpioPin);

    internal static TiltReadResponse ToWire(this TiltMeasurement measurement) =>
        new(measurement.Degrees, measurement.TimestampUtc);
}
