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
            migrationBuilder.DropForeignKey(
                name: "FK_BankAccountTransactions_FinancialPeriods_FinancialPeriodId",
                schema: "Common",
                table: "BankAccountTransactions");

            migrationBuilder.AddForeignKey(
                name: "FK_BankAccountTransactions_FinancialPeriods_FinancialPeriodId",
                schema: "Common",
                table: "BankAccountTransactions",
                column: "FinancialPeriodId",
                principalSchema: "Common",
                principalTable: "FinancialPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BankAccountTransactions_FinancialPeriods_FinancialPeriodId",
                schema: "Common",
                table: "BankAccountTransactions");

            migrationBuilder.AddForeignKey(
                name: "FK_BankAccountTransactions_FinancialPeriods_FinancialPeriodId",
                schema: "Common",
                table: "BankAccountTransactions",
                column: "FinancialPeriodId",
                principalSchema: "Common",
                principalTable: "FinancialPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
