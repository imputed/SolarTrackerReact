using SolarTracker.Application.Dtos.TiltMeasuringUnit;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Mapping;

public static class TiltMeasuringUnitMapping
{
    public static TiltMeasuringUnitDto ToDto(this TiltMeasuringUnit entity) =>
        new(entity.Id, entity.SolarPanelId, entity.Name, entity.GpioPin);

    public static TiltMeasuringUnit ToDomain(this CreateTiltMeasuringUnitDto dto) =>
        new() { SolarPanelId = dto.SolarPanelId, Name = dto.Name, GpioPin = dto.GpioPin };

    public static TiltMeasuringUnit ToDomain(this UpdateTiltMeasuringUnitDto dto) =>
        new() { Id = dto.Id, SolarPanelId = dto.SolarPanelId, Name = dto.Name, GpioPin = dto.GpioPin };
}
