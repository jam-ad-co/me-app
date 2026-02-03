using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class _15 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ExpenseInvoiceLines_InvoiceId",
                schema: "Expenses",
                table: "ExpenseInvoiceLines");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseInvoiceLines_InvoiceId",
                schema: "Expenses",
                table: "ExpenseInvoiceLines",
                column: "ExpenseInvoiceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ExpenseInvoiceLines_InvoiceId",
                schema: "Expenses",
                table: "ExpenseInvoiceLines");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseInvoiceLines_InvoiceId",
                schema: "Expenses",
                table: "ExpenseInvoiceLines",
                column: "ExpenseInvoiceId",
                unique: true);
        }
    }
}
