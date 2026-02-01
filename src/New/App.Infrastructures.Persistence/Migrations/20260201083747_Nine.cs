using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Nine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PayableAmount",
                schema: "Trade",
                table: "PurchaseInvoices");

            migrationBuilder.CreateTable(
                name: "PurchaseInvoiceClaims",
                schema: "Trade",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PurchaseInvoiceId = table.Column<long>(type: "bigint", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseInvoiceClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseInvoiceClaims_PurchaseInvoices_PurchaseInvoiceId",
                        column: x => x.PurchaseInvoiceId,
                        principalSchema: "Trade",
                        principalTable: "PurchaseInvoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoiceClaims_PurchaseInvoiceId_Key",
                schema: "Trade",
                table: "PurchaseInvoiceClaims",
                columns: new[] { "PurchaseInvoiceId", "Key" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PurchaseInvoiceClaims",
                schema: "Trade");

            migrationBuilder.AddColumn<decimal>(
                name: "PayableAmount",
                schema: "Trade",
                table: "PurchaseInvoices",
                type: "decimal(19,4)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
