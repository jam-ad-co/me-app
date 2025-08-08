using System;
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
            migrationBuilder.DropForeignKey(
                name: "FK_ItemCodes_ItemId",
                schema: "Common",
                table: "ItemCodes");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemUnits_ItemId",
                schema: "Common",
                table: "ItemUnits");

            migrationBuilder.EnsureSchema(
                name: "Sales");

            migrationBuilder.CreateTable(
                name: "Invoices",
                schema: "Sales",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Number = table.Column<long>(type: "bigint", nullable: false),
                    PartyId = table.Column<int>(type: "int", nullable: false),
                    SaleTypeId = table.Column<short>(type: "smallint", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "date", nullable: false),
                    TotalGrossAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalItemDiscountAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalTaxAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalDutyAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalAdditionAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalItemNetAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    ExtraDiscountAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    PayableAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    FinancialPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Invoices_FinancialPeriods_FinancialPeriodId",
                        column: x => x.FinancialPeriodId,
                        principalSchema: "Common",
                        principalTable: "FinancialPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Invoices_Parties_PartyId",
                        column: x => x.PartyId,
                        principalSchema: "Common",
                        principalTable: "Parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Invoices_SaleTypes_SaleTypeId",
                        column: x => x.SaleTypeId,
                        principalSchema: "Common",
                        principalTable: "SaleTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InvoiceItems",
                schema: "Sales",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvoiceId = table.Column<long>(type: "bigint", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    ItemCode = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ItemTitle = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    WarehouseId = table.Column<short>(type: "smallint", nullable: false),
                    UnitId = table.Column<short>(type: "smallint", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    BaseUnitQuantity = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    GrossAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TaxAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    DutyAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    AdditionAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    NetAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoiceItems_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalSchema: "Sales",
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InvoiceItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Common",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InvoiceItems_Units_UnitId",
                        column: x => x.UnitId,
                        principalSchema: "Common",
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InvoiceItems_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalSchema: "Common",
                        principalTable: "Stocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItems_InvoiceId",
                schema: "Sales",
                table: "InvoiceItems",
                column: "InvoiceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItems_ItemId",
                schema: "Sales",
                table: "InvoiceItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItems_UnitId",
                schema: "Sales",
                table: "InvoiceItems",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItems_WarehouseId",
                schema: "Sales",
                table: "InvoiceItems",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_PartyId",
                schema: "Sales",
                table: "Invoices",
                column: "PartyId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_SaleTypeId",
                schema: "Sales",
                table: "Invoices",
                column: "SaleTypeId");

            migrationBuilder.CreateIndex(
                name: "UIX_Invoices_FinancialPeriodId",
                schema: "Sales",
                table: "Invoices",
                columns: new[] { "FinancialPeriodId", "Number" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemCodes_Items_ItemId",
                schema: "Common",
                table: "ItemCodes",
                column: "ItemId",
                principalSchema: "Common",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemUnits_Items_ItemId",
                schema: "Common",
                table: "ItemUnits",
                column: "ItemId",
                principalSchema: "Common",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemCodes_Items_ItemId",
                schema: "Common",
                table: "ItemCodes");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemUnits_Items_ItemId",
                schema: "Common",
                table: "ItemUnits");

            migrationBuilder.DropTable(
                name: "InvoiceItems",
                schema: "Sales");

            migrationBuilder.DropTable(
                name: "Invoices",
                schema: "Sales");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemCodes_ItemId",
                schema: "Common",
                table: "ItemCodes",
                column: "ItemId",
                principalSchema: "Common",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemUnits_ItemId",
                schema: "Common",
                table: "ItemUnits",
                column: "ItemId",
                principalSchema: "Common",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
