using SolarTracker.Application.Dtos.LinearMotor;
using SolarTracker.Application.Mapping;
using SolarTracker.Domain.Entities;

namespace SolarTracker.Tests.UnitTests.Application.Mapping;

public sealed class LinearMotorMappingUnitTests
{
    [Fact]
    public void ToDto_ShouldMapAllProperties_WhenEntityIsValid()
    {

        LinearMotor entity = new()
        {
            Id = 8,
            SolarPanelId = 5,
            Name = "Motor A",
            MoveUpGpioPin = 17,
            MoveDownGpioPin = 18,
        };

        LinearMotorDto dto = entity.ToDto();

        Assert.Equal(new LinearMotorDto(8, 5, "Motor A", 17, 18), dto);
    }

    [Fact]
    public void ToDomain_ShouldMapCreateDto_WhenCalled()
    {

        CreateLinearMotorDto dto = new(5, "Motor A", 17, 18);

        LinearMotor entity = dto.ToDomain();

        Assert.Equal(5, entity.SolarPanelId);
        Assert.Equal("Motor A", entity.Name);
        Assert.Equal(17, entity.MoveUpGpioPin);
        Assert.Equal(18, entity.MoveDownGpioPin);
    }

    [Fact]
    public void ToDomain_ShouldMapUpdateDto_WhenCalled()
    {

        UpdateLinearMotorDto dto = new(8, 5, "Motor B", 19, 20);

        LinearMotor entity = dto.ToDomain();

        Assert.Equal(8, entity.Id);
        Assert.Equal(5, entity.SolarPanelId);
        Assert.Equal("Motor B", entity.Name);
        Assert.Equal(19, entity.MoveUpGpioPin);
        Assert.Equal(20, entity.MoveDownGpioPin);
    }
}
