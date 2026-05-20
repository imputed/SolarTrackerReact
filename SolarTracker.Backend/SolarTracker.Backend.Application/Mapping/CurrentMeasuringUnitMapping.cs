using SolarTracker.Application.Dtos.CurrentMeasuringUnit;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Application.Mapping;

public static class CurrentMeasuringUnitMapping
{
    public static CurrentMeasuringUnitDto ToDto(this CurrentMeasuringUnit entity) =>
        new(entity.Name);

    public static CurrentMeasuringUnit ToDomain(this CreateCurrentMeasuringUnitDto dto) =>
        new() { SolarPanelId = dto.SolarPanelId, Name = dto.Name };

    public static CurrentMeasuringUnit ToDomain(this UpdateCurrentMeasuringUnitDto dto) =>
        new() { Id = dto.Id, SolarPanelId = dto.SolarPanelId, Name = dto.Name };
}
