using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrewRed.DataStoring.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "taxi_data");

            migrationBuilder.CreateTable(
                name: "SourceFile",
                schema: "taxi_data",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Path = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SourceFile", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TaxiRide",
                schema: "taxi_data",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SourceNameId = table.Column<int>(type: "int", nullable: false),
                    Pickup = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DropOff = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TravelingTime = table.Column<int>(type: "int", nullable: false),
                    PassengerCount = table.Column<int>(type: "int", nullable: false),
                    TripDistance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StoreAndFwdFlag = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    PuLocationId = table.Column<int>(type: "int", nullable: false),
                    DoLocationId = table.Column<int>(type: "int", nullable: false),
                    FareAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TipAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaxiRide", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaxiRide_SourceFile_SourceNameId",
                        column: x => x.SourceNameId,
                        principalSchema: "taxi_data",
                        principalTable: "SourceFile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SourceFile_Path",
                schema: "taxi_data",
                table: "SourceFile",
                column: "Path");

            migrationBuilder.CreateIndex(
                name: "IX_TaxiRide_SourceNameId",
                schema: "taxi_data",
                table: "TaxiRide",
                column: "SourceNameId");

            migrationBuilder.CreateIndex(
                name: "IX_TaxiRide_TipAmount",
                schema: "taxi_data",
                table: "TaxiRide",
                column: "TipAmount")
                .Annotation("SqlServer:Include", new[] { "PuLocationId" });

            migrationBuilder.CreateIndex(
                name: "IX_TaxiRide_TravelingTime",
                schema: "taxi_data",
                table: "TaxiRide",
                column: "TravelingTime");

            migrationBuilder.CreateIndex(
                name: "IX_TaxiRide_TripDistance",
                schema: "taxi_data",
                table: "TaxiRide",
                column: "TripDistance");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaxiRide",
                schema: "taxi_data");

            migrationBuilder.DropTable(
                name: "SourceFile",
                schema: "taxi_data");
        }
    }
}
