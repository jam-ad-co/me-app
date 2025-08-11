using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Ten : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReceiptCashItems",
                schema: "Treasury");

            migrationBuilder.CreateTable(
                name: "ReceiptCashLines",
                schema: "Treasury",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReceiptId = table.Column<long>(type: "bigint", nullable: false),
                    CashDeskId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptCashLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceiptCashLines_CashDesks_CashDeskId",
                        column: x => x.CashDeskId,
                        principalSchema: "Common",
                        principalTable: "CashDesks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReceiptCashLines_Receipts_ReceiptId",
                        column: x => x.ReceiptId,
                        principalSchema: "Treasury",
                        principalTable: "Receipts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptCashLines_CashDeskId",
                schema: "Treasury",
                table: "ReceiptCashLines",
                column: "CashDeskId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptCashLines_ReceiptId",
                schema: "Treasury",
                table: "ReceiptCashLines",
                column: "ReceiptId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReceiptCashLines",
                schema: "Treasury");

            migrationBuilder.CreateTable(
                name: "ReceiptCashItems",
                schema: "Treasury",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    CashDeskId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    ReceiptId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptCashItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceiptCasheItems_CashDesks_CashDeskId",
                        column: x => x.CashDeskId,
                        principalSchema: "Common",
                        principalTable: "CashDesks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReceiptCasheItems_Receipts_ReceiptId",
                        column: x => x.ReceiptId,
                        principalSchema: "Treasury",
                        principalTable: "Receipts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptCashItems_CashDeskId",
                schema: "Treasury",
                table: "ReceiptCashItems",
                column: "CashDeskId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptCashItems_ReceiptId",
                schema: "Treasury",
                table: "ReceiptCashItems",
                column: "ReceiptId");
        }
    }
}
