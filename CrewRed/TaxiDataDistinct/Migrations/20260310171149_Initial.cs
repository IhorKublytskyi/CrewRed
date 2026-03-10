using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrewRed.TaxiDataDistinct.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "taxi_data_distinct");

            migrationBuilder.CreateTable(
                name: "SourceNameEntities",
                schema: "taxi_data_distinct",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SourceNameEntities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TaxiDataEntities",
                schema: "taxi_data_distinct",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SourceNameId = table.Column<int>(type: "int", nullable: false),
                    Pickup = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DropOff = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PassengerCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaxiDataEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaxiDataEntities_SourceNameEntities_SourceNameId",
                        column: x => x.SourceNameId,
                        principalSchema: "taxi_data_distinct",
                        principalTable: "SourceNameEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SourceNameEntities_Name",
                schema: "taxi_data_distinct",
                table: "SourceNameEntities",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaxiDataEntities_SourceNameId_Pickup_DropOff_PassengerCount",
                schema: "taxi_data_distinct",
                table: "TaxiDataEntities",
                columns: new[] { "SourceNameId", "Pickup", "DropOff", "PassengerCount" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaxiDataEntities",
                schema: "taxi_data_distinct");

            migrationBuilder.DropTable(
                name: "SourceNameEntities",
                schema: "taxi_data_distinct");
        }
    }
}
