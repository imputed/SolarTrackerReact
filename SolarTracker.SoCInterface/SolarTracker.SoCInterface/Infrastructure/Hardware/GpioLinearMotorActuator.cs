using System.Device.Gpio;
using Microsoft.Extensions.Logging;
using SolarTracker.SoCInterface.Domain.Abstractions;
using SolarTracker.SoCInterface.Domain.Steering;
using SolarTracker.SoCInterface.Infrastructure.Logging;

namespace SolarTracker.SoCInterface.Infrastructure.Hardware;

/// <summary>
/// Real GPIO-backed adapter. Opens a fresh <see cref="GpioController"/> per
/// operation so the pin lease lifetime is bounded by the call; the controller
/// is disposed at the end of each operation.
/// </summary>
internal sealed class GpioLinearMotorActuator(ILogger<GpioLinearMotorActuator> logger) : ILinearMotorActuator
{
    public ValueTask DriveAsync(LinearMotorPinPair pins, SteeringDirection direction, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        int activePin = pins.ActivePinFor(direction);

        using var controller = new GpioController();
        OpenOutputPin(controller, pins.MoveUpPin);
        OpenOutputPin(controller, pins.MoveDownPin);

        controller.Write(pins.MoveUpPin, PinValue.Low);
        controller.Write(pins.MoveDownPin, PinValue.Low);

        InfrastructureLog.GpioDrive(logger, direction, pins.MoveUpPin, pins.MoveDownPin);
        controller.Write(activePin, PinValue.High);
        return ValueTask.CompletedTask;
    }

    public ValueTask StopAsync(LinearMotorPinPair pins, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using var controller = new GpioController();
        OpenOutputPin(controller, pins.MoveUpPin);
        OpenOutputPin(controller, pins.MoveDownPin);

        InfrastructureLog.GpioStop(logger, pins.MoveUpPin, pins.MoveDownPin);
        controller.Write(pins.MoveUpPin, PinValue.Low);
        controller.Write(pins.MoveDownPin, PinValue.Low);
        return ValueTask.CompletedTask;
    }

    private static void OpenOutputPin(GpioController controller, int pinNumber)
    {
        if (!controller.IsPinOpen(pinNumber))
            controller.OpenPin(pinNumber, PinMode.Output);
    }
}
