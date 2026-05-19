using System.Device.I2c;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Sensing;
using SolarTracker.SoCInterface.Logging;
using SolarTracker.SoCInterface.Enums;
using SolarTracker.SoCInterface.Presentation.Configuration;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware.CurrentSensor;

internal sealed class GpioCurrentSensor(
    TimeProvider timeProvider,
    IOptions<SoCInterfaceClientOptions> options,
    ILogger<GpioCurrentSensor> logger) : ICurrentSensor
{
    private const byte ConfigurationRegister = 0x00;
    private const byte CurrentRegister = 0x04;
    private const byte CalibrationRegister = 0x05;
    private const ushort ConfigurationValue = 0x399F;
    private const ushort CalibrationValue = 4096;
    private const double CurrentLsbMilliamps = 0.1d;

    public ValueTask<CurrentMeasurement> ReadAsync(I2cSensorEndpoint endpoint, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        SelectMultiplexerChannel(endpoint.MultiplexerChannel);

        using I2cDevice device = I2cDevice.Create(new I2cConnectionSettings(options.Value.I2c.BusId, endpoint.DeviceAddress));
        WriteRegister(device, ConfigurationRegister, ConfigurationValue);
        WriteRegister(device, CalibrationRegister, CalibrationValue);

        short rawCurrent = ReadRegisterInt16(device, CurrentRegister);
        double rawMilliamps = rawCurrent * CurrentLsbMilliamps;

        SoCInterfaceLog.Infrastructure.I2cCurrentRead(logger, rawMilliamps, endpoint.MultiplexerChannel, endpoint.DeviceAddress);
        return ValueTask.FromResult(CurrentMeasurement.Clamp(rawMilliamps, timeProvider.GetUtcNow().UtcDateTime));
    }

    private void SelectMultiplexerChannel(int channel)
    {
        using I2cDevice multiplexer = I2cDevice.Create(
            new I2cConnectionSettings(options.Value.I2c.BusId, options.Value.I2c.Multiplexer.Address));
        multiplexer.WriteByte((byte)(1 << channel));
    }

    private static void WriteRegister(I2cDevice device, byte register, ushort value)
    {
        Span<byte> buffer =
        [
            register,
            (byte)(value >> 8),
            (byte)(value & 0xFF),
        ];
        device.Write(buffer);
    }

    private static short ReadRegisterInt16(I2cDevice device, byte register)
    {
        Span<byte> writeBuffer = [register];
        Span<byte> readBuffer = stackalloc byte[2];
        device.WriteRead(writeBuffer, readBuffer);
        return unchecked((short)((readBuffer[0] << 8) | readBuffer[1]));
    }
}
