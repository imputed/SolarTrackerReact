using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SolarTracker.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddHardwareTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HardwareTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Key = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    DisplayName = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 512, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HardwareTypes", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "HardwareTypes",
                columns: new[] { "Id", "Category", "Description", "DisplayName", "Key" },
                values: new object[,]
                {
                    { 1, "TiltSensor", "I2C accelerometer and gyroscope module used for tilt sensing.", "MPU-6050", "MPU6050" },
                    { 2, "CurrentSensor", "I2C current and voltage monitor used for solar panel instrumentation.", "INA219", "INA219" },
                    { 3, "I2cMultiplexer", "I2C multiplexer used to isolate sensor channels on the SoC bus.", "TCA9548A", "TCA9548A" },
                    { 4, "MotorDriver", "Dual H-bridge motor driver used to control linear motor movement.", "L298N", "L298N" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_HardwareTypes_Key",
                table: "HardwareTypes",
                column: "Key",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HardwareTypes");
        }
    }
}
