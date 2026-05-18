using SolarTracker.Application.Dtos.TiltMeasuringUnit;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Mapping;

public static class TiltMeasuringUnitMapping
{
    public static TiltMeasuringUnitDto ToDto(this TiltMeasuringUnit entity) =>
        new(entity.Name);

    public static TiltMeasuringUnit ToDomain(this CreateTiltMeasuringUnitDto dto) =>
        new() { SolarPanelId = dto.SolarPanelId, Name = dto.Name };

    public static TiltMeasuringUnit ToDomain(this UpdateTiltMeasuringUnitDto dto) =>
        new() { Id = dto.Id, SolarPanelId = dto.SolarPanelId, Name = dto.Name };
}
