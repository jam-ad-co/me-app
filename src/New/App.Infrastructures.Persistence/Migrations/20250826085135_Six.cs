using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Six : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SalesInvoiceItems_SalesInvoiceId",
                schema: "Trade",
                table: "SalesInvoiceItems");

            migrationBuilder.CreateTable(
                name: "ItemOpenings",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    FiscalPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    WarehouseId = table.Column<short>(type: "smallint", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    PurchasePrice = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    IsFromClosing = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemOpenings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemOpenings_FiscalPeriodId",
                        column: x => x.FiscalPeriodId,
                        principalSchema: "Common",
                        principalTable: "FiscalPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemOpenings_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Common",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemOpenings_WarehouseId",
                        column: x => x.WarehouseId,
                        principalSchema: "Common",
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceItems_SalesInvoiceId",
                schema: "Trade",
                table: "SalesInvoiceItems",
                column: "SalesInvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemOpenings_ItemId",
                schema: "Common",
                table: "ItemOpenings",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemOpenings_WarehouseId",
                schema: "Common",
                table: "ItemOpenings",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "UIX_ItemOpenings_FiscalPeriodId_ItemId_WarehouseId",
                schema: "Common",
                table: "ItemOpenings",
                columns: new[] { "FiscalPeriodId", "ItemId", "WarehouseId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemOpenings",
                schema: "Common");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoiceItems_SalesInvoiceId",
                schema: "Trade",
                table: "SalesInvoiceItems");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceItems_SalesInvoiceId",
                schema: "Trade",
                table: "SalesInvoiceItems",
                column: "SalesInvoiceId",
                unique: true);
        }
    }
}
