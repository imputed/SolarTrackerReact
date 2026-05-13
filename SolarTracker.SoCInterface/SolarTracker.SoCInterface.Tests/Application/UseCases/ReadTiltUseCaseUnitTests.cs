using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Application.UseCases;
using SolarTracker.SoCInterface.Domain.Sensing;

namespace SolarTracker.SoCInterface.Tests.Application.UseCases;

public sealed class ReadTiltUseCaseUnitTests
{
    [Fact]
    public async Task ExecuteAsync_DelegatesToSensorAndReturnsMeasurement()
    {
        DateTime timestamp = new(2026, 5, 13, 10, 47, 0, DateTimeKind.Utc);
        TiltMeasurement expected = new(Degrees: 42.5d, TimestampUtc: timestamp);
        GpioPin pin = new(22);

        Mock<ITiltSensor> sensor = new(MockBehavior.Strict);
        sensor
            .Setup(s => s.ReadAsync(pin, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        ReadTiltUseCase useCase = new(sensor.Object, NullLogger<ReadTiltUseCase>.Instance);

        TiltMeasurement actual = await useCase.ExecuteAsync(pin, CancellationToken.None);

        Assert.Equal(expected, actual);
        sensor.Verify(
            s => s.ReadAsync(pin, It.IsAny<CancellationToken>()),
            Times.Once);
        sensor.VerifyNoOtherCalls();
    }
}
