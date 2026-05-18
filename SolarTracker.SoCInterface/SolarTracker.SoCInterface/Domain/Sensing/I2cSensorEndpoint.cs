namespace SolarTracker.SoCInterface.Domain.Sensing;

public readonly record struct I2cSensorEndpoint(string Type, int MultiplexerChannel, int DeviceAddress);
