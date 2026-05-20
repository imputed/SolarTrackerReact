using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SolarTracker.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPanelInstrumentationSamplesAndCaptureSchedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PanelInstrumentationCaptureScheduleConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IntervalMinutes = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelInstrumentationCaptureScheduleConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PanelInstrumentationSamples",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SolarPanelId = table.Column<int>(type: "INTEGER", nullable: false),
                    RecordedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TiltDegrees = table.Column<double>(type: "REAL", nullable: false),
                    CurrentMilliamps = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelInstrumentationSamples", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PanelInstrumentationSamples_SolarPanels_SolarPanelId",
                        column: x => x.SolarPanelId,
                        principalTable: "SolarPanels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PanelInstrumentationSamples_RecordedAtUtc",
                table: "PanelInstrumentationSamples",
                column: "RecordedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_PanelInstrumentationSamples_SolarPanelId",
                table: "PanelInstrumentationSamples",
                column: "SolarPanelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PanelInstrumentationCaptureScheduleConfigurations");

            migrationBuilder.DropTable(
                name: "PanelInstrumentationSamples");
        }
    }
}
