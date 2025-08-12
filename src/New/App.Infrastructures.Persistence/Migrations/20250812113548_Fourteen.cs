using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Fourteen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReceiptBankTransferLines",
                schema: "Treasury",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReceiptId = table.Column<long>(type: "bigint", nullable: false),
                    BankAccountId = table.Column<int>(type: "int", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "date", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptBankTransferLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceiptBankTransferLines_BankAccounts_BankAccountId",
                        column: x => x.BankAccountId,
                        principalSchema: "Common",
                        principalTable: "BankAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReceiptBankTransferLines_Receipts_ReceiptId",
                        column: x => x.ReceiptId,
                        principalSchema: "Treasury",
                        principalTable: "Receipts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReceiptDiscountLines",
                schema: "Treasury",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReceiptId = table.Column<long>(type: "bigint", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptDiscountLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceiptDiscountLines_Receipts_ReceiptId",
                        column: x => x.ReceiptId,
                        principalSchema: "Treasury",
                        principalTable: "Receipts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptBankTransferLines_BankAccountId",
                schema: "Treasury",
                table: "ReceiptBankTransferLines",
                column: "BankAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptBankTransferLines_ReceiptId",
                schema: "Treasury",
                table: "ReceiptBankTransferLines",
                column: "ReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptDiscountLines_ReceiptId",
                schema: "Treasury",
                table: "ReceiptDiscountLines",
                column: "ReceiptId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReceiptBankTransferLines",
                schema: "Treasury");

            migrationBuilder.DropTable(
                name: "ReceiptDiscountLines",
                schema: "Treasury");
        }
    }
}
