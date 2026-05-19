using System.Device.I2c;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Presentation.Configuration;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Logging;
using TiltMeasurement = SolarTracker.SoCInterface.Domain.Sensing.TiltMeasurement;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware.TiltSensor;

internal sealed class GpioTiltSensor(
    TimeProvider timeProvider,
    IOptions<SoCInterfaceClientOptions> options,
    ILogger<GpioTiltSensor> logger) : ITiltSensor
{
    private const byte PowerManagementRegister = 0x6B;
    private const byte AccelerometerStartRegister = 0x3B;
    private const int AccelerometerScale = 16_384;

    public ValueTask<TiltMeasurement> ReadAsync(I2cSensorEndpoint endpoint, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        SelectMultiplexerChannel(endpoint.MultiplexerChannel);

        using I2cDevice device = I2cDevice.Create(new I2cConnectionSettings(options.Value.I2c.BusId, endpoint.DeviceAddress));
        device.Write([PowerManagementRegister, 0x00]);

        Span<byte> writeBuffer = [AccelerometerStartRegister];
        Span<byte> readBuffer = stackalloc byte[6];
        device.WriteRead(writeBuffer, readBuffer);

        double x = ReadInt16(readBuffer[0], readBuffer[1]) / (double)AccelerometerScale;
        double y = ReadInt16(readBuffer[2], readBuffer[3]) / (double)AccelerometerScale;
        double z = ReadInt16(readBuffer[4], readBuffer[5]) / (double)AccelerometerScale;
        double rawDegrees = Math.Abs(Math.Atan2(x, Math.Sqrt((y * y) + (z * z))) * 180d / Math.PI);

        SoCInterfaceLog.Infrastructure.I2cTiltRead(logger, rawDegrees, endpoint.MultiplexerChannel, endpoint.DeviceAddress);
        return ValueTask.FromResult(TiltMeasurement.Clamp(rawDegrees, timeProvider.GetUtcNow().UtcDateTime));
    }

    private void SelectMultiplexerChannel(int channel)
    {
        using I2cDevice multiplexer = I2cDevice.Create(
            new I2cConnectionSettings(options.Value.I2c.BusId, options.Value.I2c.Multiplexer.Address));
        multiplexer.WriteByte((byte)(1 << channel));
    }

    private static short ReadInt16(byte high, byte low) =>
        unchecked((short)((high << 8) | low));
}
