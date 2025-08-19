using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class One : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BankAccountOpenings",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BankAccountId = table.Column<int>(type: "int", nullable: false),
                    FiscalPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    IsFromClosing = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankAccountOpenings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankAccountOpenings_BankAccounts_BankAccountId",
                        column: x => x.BankAccountId,
                        principalSchema: "Common",
                        principalTable: "BankAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BankAccountOpenings_FiscalPeriods_FiscalPeriodId",
                        column: x => x.FiscalPeriodId,
                        principalSchema: "Common",
                        principalTable: "FiscalPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BankAccountOpenings_FiscalPeriodId",
                schema: "Common",
                table: "BankAccountOpenings",
                column: "FiscalPeriodId");

            migrationBuilder.CreateIndex(
                name: "UIX_BankAccountOpenings_BankAccountID_FiscalPeriodId",
                schema: "Common",
                table: "BankAccountOpenings",
                columns: new[] { "BankAccountId", "FiscalPeriodId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BankAccountOpenings",
                schema: "Common");
        }
    }
}
