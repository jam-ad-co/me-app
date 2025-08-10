using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Five : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SalesInvoiceClaims_InvoiceId_Key",
                schema: "Sales",
                table: "SalesInvoiceClaims");

            migrationBuilder.RenameIndex(
                name: "IX_SalesInvoiceItems_InvoiceId",
                schema: "Sales",
                table: "SalesInvoiceItems",
                newName: "IX_SalesInvoiceItems_SalesInvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceClaims_SalesInvoiceId_Key",
                schema: "Sales",
                table: "SalesInvoiceClaims",
                columns: new[] { "SalesInvoiceId", "Key" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SalesInvoiceClaims_SalesInvoiceId_Key",
                schema: "Sales",
                table: "SalesInvoiceClaims");

            migrationBuilder.RenameIndex(
                name: "IX_SalesInvoiceItems_SalesInvoiceId",
                schema: "Sales",
                table: "SalesInvoiceItems",
                newName: "IX_SalesInvoiceItems_InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceClaims_InvoiceId_Key",
                schema: "Sales",
                table: "SalesInvoiceClaims",
                columns: new[] { "SalesInvoiceId", "Key" },
                unique: true);
        }
    }
}
