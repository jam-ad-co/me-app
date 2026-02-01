using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class _10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TotalItemNetAmount",
                schema: "Trade",
                table: "PurchaseInvoices",
                newName: "TotalNetAmount");

            migrationBuilder.RenameColumn(
                name: "TotalItemDiscountAmount",
                schema: "Trade",
                table: "PurchaseInvoices",
                newName: "TotalDiscountAmount");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TotalNetAmount",
                schema: "Trade",
                table: "PurchaseInvoices",
                newName: "TotalItemNetAmount");

            migrationBuilder.RenameColumn(
                name: "TotalDiscountAmount",
                schema: "Trade",
                table: "PurchaseInvoices",
                newName: "TotalItemDiscountAmount");
        }
    }
}
