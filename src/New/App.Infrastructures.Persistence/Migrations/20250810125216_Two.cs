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
                name: "FK_SalesInvoiceItems_Invoices_InvoiceId",
                schema: "Sales",
                table: "SalesInvoiceItems");

            migrationBuilder.RenameColumn(
                name: "InvoiceId",
                schema: "Sales",
                table: "SalesInvoiceItems",
                newName: "SalesInvoiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoiceItems_SalesInvoices_SalesInvoiceId",
                schema: "Sales",
                table: "SalesInvoiceItems",
                column: "SalesInvoiceId",
                principalSchema: "Sales",
                principalTable: "SalesInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoiceItems_SalesInvoices_SalesInvoiceId",
                schema: "Sales",
                table: "SalesInvoiceItems");

            migrationBuilder.RenameColumn(
                name: "SalesInvoiceId",
                schema: "Sales",
                table: "SalesInvoiceItems",
                newName: "InvoiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoiceItems_Invoices_InvoiceId",
                schema: "Sales",
                table: "SalesInvoiceItems",
                column: "InvoiceId",
                principalSchema: "Sales",
                principalTable: "SalesInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
