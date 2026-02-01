using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class _11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExtraDiscountAmount",
                schema: "Trade",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "PayableAmount",
                schema: "Trade",
                table: "SalesInvoices");

            migrationBuilder.RenameColumn(
                name: "TotalItemNetAmount",
                schema: "Trade",
                table: "SalesInvoices",
                newName: "TotalNetAmount");

            migrationBuilder.RenameColumn(
                name: "TotalItemDiscountAmount",
                schema: "Trade",
                table: "SalesInvoices",
                newName: "TotalDiscountAmount");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TotalNetAmount",
                schema: "Trade",
                table: "SalesInvoices",
                newName: "TotalItemNetAmount");

            migrationBuilder.RenameColumn(
                name: "TotalDiscountAmount",
                schema: "Trade",
                table: "SalesInvoices",
                newName: "TotalItemDiscountAmount");

            migrationBuilder.AddColumn<decimal>(
                name: "ExtraDiscountAmount",
                schema: "Trade",
                table: "SalesInvoices",
                type: "decimal(19,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PayableAmount",
                schema: "Trade",
                table: "SalesInvoices",
                type: "decimal(19,4)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
