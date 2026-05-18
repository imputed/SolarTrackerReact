using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCContracts.Realtime.Contracts.Responses;

namespace SolarTracker.SoCInterface.Application.Mapping;

internal static class SteeringContractMapping
{
    internal static TiltReadResponse ToWire(this TiltMeasurement measurement) =>
        new(measurement.Degrees, measurement.TimestampUtc);
}
