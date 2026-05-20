using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace SolarTracker.Infrastructure.Migrations
{
    public partial class AddPairingOwnedHardwareModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "HardwareConfigurationGuid",
                table: "SolarPanels",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "'00000000-0000-0000-0000-000000000000'");

            migrationBuilder.AddColumn<Guid>(
                name: "SolarModuleGuid",
                table: "SolarPanels",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "'00000000-0000-0000-0000-000000000000'");

            migrationBuilder.CreateIndex(
                name: "IX_SolarPanels_SolarModuleGuid",
                table: "SolarPanels",
                column: "SolarModuleGuid");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SolarPanels_SolarModuleGuid",
                table: "SolarPanels");

            migrationBuilder.DropColumn(
                name: "HardwareConfigurationGuid",
                table: "SolarPanels");

            migrationBuilder.DropColumn(
                name: "SolarModuleGuid",
                table: "SolarPanels");
        }
    }
}
