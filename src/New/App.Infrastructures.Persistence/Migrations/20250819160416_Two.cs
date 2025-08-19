using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Two : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "UIX_BankAccountOpenings_BankAccountID_FiscalPeriodId",
                schema: "Common",
                table: "BankAccountOpenings",
                newName: "UIX_BankAccountOpenings_BankAccountId_FiscalPeriodId");

            migrationBuilder.CreateTable(
                name: "CashDeskOpenings",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CashDeskId = table.Column<int>(type: "int", nullable: false),
                    FiscalPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    IsFromClosing = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashDeskOpenings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CashDeskOpenings_CashDesks_CashDeskId",
                        column: x => x.CashDeskId,
                        principalSchema: "Common",
                        principalTable: "CashDesks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CashDeskOpenings_FiscalPeriods_FiscalPeriodId",
                        column: x => x.FiscalPeriodId,
                        principalSchema: "Common",
                        principalTable: "FiscalPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CashDeskOpenings_FiscalPeriodId",
                schema: "Common",
                table: "CashDeskOpenings",
                column: "FiscalPeriodId");

            migrationBuilder.CreateIndex(
                name: "UIX_CashDeskOpenings_CashDeskId_FiscalPeriodId",
                schema: "Common",
                table: "CashDeskOpenings",
                columns: new[] { "CashDeskId", "FiscalPeriodId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CashDeskOpenings",
                schema: "Common");

            migrationBuilder.RenameIndex(
                name: "UIX_BankAccountOpenings_BankAccountId_FiscalPeriodId",
                schema: "Common",
                table: "BankAccountOpenings",
                newName: "UIX_BankAccountOpenings_BankAccountID_FiscalPeriodId");
        }
    }
}
