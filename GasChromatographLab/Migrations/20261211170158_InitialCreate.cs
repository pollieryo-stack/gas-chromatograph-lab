using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GasChromatographLab.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GasStations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Region = table.Column<string>(type: "TEXT", nullable: false),
                    IsOperating = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GasStations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Chromatographs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SerialNumber = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Model = table.Column<string>(type: "TEXT", nullable: false),
                    CommissionedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GasStationId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chromatographs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Chromatographs_GasStations_GasStationId",
                        column: x => x.GasStationId,
                        principalTable: "GasStations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GasAnalyses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ChromatographId = table.Column<int>(type: "INTEGER", nullable: false),
                    PerformedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    MethanePercent = table.Column<double>(type: "REAL", nullable: false),
                    EthanePercent = table.Column<double>(type: "REAL", nullable: false),
                    NitrogenPercent = table.Column<double>(type: "REAL", nullable: false),
                    CarbonDioxidePercent = table.Column<double>(type: "REAL", nullable: false),
                    DensityKgM3 = table.Column<double>(type: "REAL", nullable: false),
                    LowerHeatingValueMjM3 = table.Column<double>(type: "REAL", nullable: false),
                    WobbeIndexMjM3 = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GasAnalyses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GasAnalyses_Chromatographs_ChromatographId",
                        column: x => x.ChromatographId,
                        principalTable: "Chromatographs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Chromatographs_GasStationId",
                table: "Chromatographs",
                column: "GasStationId");

            migrationBuilder.CreateIndex(
                name: "IX_Chromatographs_SerialNumber",
                table: "Chromatographs",
                column: "SerialNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GasAnalyses_ChromatographId",
                table: "GasAnalyses",
                column: "ChromatographId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GasAnalyses");

            migrationBuilder.DropTable(
                name: "Chromatographs");

            migrationBuilder.DropTable(
                name: "GasStations");
        }
    }
}
