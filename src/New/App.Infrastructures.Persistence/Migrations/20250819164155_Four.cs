using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Four : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PartyOpenings",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartyId = table.Column<int>(type: "int", nullable: false),
                    FiscalPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    Debit = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Credit = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    IsFromClosing = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartyOpenings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartyOpenings_FiscalPeriods_FiscalPeriodId",
                        column: x => x.FiscalPeriodId,
                        principalSchema: "Common",
                        principalTable: "FiscalPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartyOpenings_Parties_PartyId",
                        column: x => x.PartyId,
                        principalSchema: "Common",
                        principalTable: "Parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PartyOpenings_FiscalPeriodId",
                schema: "Common",
                table: "PartyOpenings",
                column: "FiscalPeriodId");

            migrationBuilder.CreateIndex(
                name: "UIX_PartyOpenings_PartyId_FiscalPeriodId",
                schema: "Common",
                table: "PartyOpenings",
                columns: new[] { "PartyId", "FiscalPeriodId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PartyOpenings",
                schema: "Common");
        }
    }
}
