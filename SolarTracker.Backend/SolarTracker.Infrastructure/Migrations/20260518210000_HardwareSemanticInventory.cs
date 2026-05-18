using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SolarTracker.Infrastructure.Migrations
{
    public partial class HardwareSemanticInventory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GpioPin",
                table: "TiltMeasuringUnits");

            migrationBuilder.DropColumn(
                name: "MoveDownGpioPin",
                table: "LinearMotors");

            migrationBuilder.DropColumn(
                name: "MoveUpGpioPin",
                table: "LinearMotors");

            migrationBuilder.DropColumn(
                name: "GpioPin",
                table: "CurrentMeasuringUnits");

            migrationBuilder.AddColumn<int>(
                name: "Ordinal",
                table: "LinearMotors",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("""
                WITH OrderedMotors AS (
                    SELECT
                        Id,
                        ROW_NUMBER() OVER (PARTITION BY SolarPanelId ORDER BY Id) AS NewOrdinal
                    FROM LinearMotors
                )
                UPDATE LinearMotors
                SET Ordinal = (
                    SELECT NewOrdinal
                    FROM OrderedMotors
                    WHERE OrderedMotors.Id = LinearMotors.Id
                )
                """);

            migrationBuilder.CreateIndex(
                name: "IX_LinearMotors_SolarPanelId_Ordinal",
                table: "LinearMotors",
                columns: new[] { "SolarPanelId", "Ordinal" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LinearMotors_SolarPanelId_Ordinal",
                table: "LinearMotors");

            migrationBuilder.DropColumn(
                name: "Ordinal",
                table: "LinearMotors");

            migrationBuilder.AddColumn<int>(
                name: "GpioPin",
                table: "TiltMeasuringUnits",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MoveDownGpioPin",
                table: "LinearMotors",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MoveUpGpioPin",
                table: "LinearMotors",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GpioPin",
                table: "CurrentMeasuringUnits",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
