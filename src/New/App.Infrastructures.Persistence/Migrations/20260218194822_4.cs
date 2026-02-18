using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class _4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PaymentBankTransfers",
                schema: "Treasury",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentId = table.Column<long>(type: "bigint", nullable: false),
                    BankAccountId = table.Column<int>(type: "int", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    IssueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentBankTransfers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentBankTransfers_BankAccounts_BankAccountId",
                        column: x => x.BankAccountId,
                        principalSchema: "Common",
                        principalTable: "BankAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PaymentBankTransfers_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalSchema: "Treasury",
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PaymentCashes",
                schema: "Treasury",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentId = table.Column<long>(type: "bigint", nullable: false),
                    CashDeskId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentCashes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentCashes_CashDesks_CashDeskId",
                        column: x => x.CashDeskId,
                        principalSchema: "Common",
                        principalTable: "CashDesks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PaymentCashes_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalSchema: "Treasury",
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentBankTransfers_BankAccountId",
                schema: "Treasury",
                table: "PaymentBankTransfers",
                column: "BankAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentBankTransfers_PaymentId",
                schema: "Treasury",
                table: "PaymentBankTransfers",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCashes_CashDeskId",
                schema: "Treasury",
                table: "PaymentCashes",
                column: "CashDeskId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCashes_PaymentId",
                schema: "Treasury",
                table: "PaymentCashes",
                column: "PaymentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PaymentBankTransfers",
                schema: "Treasury");

            migrationBuilder.DropTable(
                name: "PaymentCashes",
                schema: "Treasury");
        }
    }
}
