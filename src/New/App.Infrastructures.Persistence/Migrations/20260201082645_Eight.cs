using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Eight : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PurchaseReturnInvoices",
                schema: "Trade",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Number = table.Column<long>(type: "bigint", nullable: false),
                    SecondaryNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    PartyId = table.Column<int>(type: "int", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "date", nullable: false),
                    TotalGrossAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalItemDiscountAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalTaxAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalDutyAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalAdditionAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalItemNetAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    PayableAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    FiscalPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    ProcessedFlags = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseReturnInvoices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseReturnInvoices_FiscalPeriods_FiscalPeriodId",
                        column: x => x.FiscalPeriodId,
                        principalSchema: "Common",
                        principalTable: "FiscalPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseReturnInvoices_Parties_PartyId",
                        column: x => x.PartyId,
                        principalSchema: "Common",
                        principalTable: "Parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseReturnInvoiceClaims",
                schema: "Trade",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PurchaseReturnInvoiceId = table.Column<long>(type: "bigint", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseReturnInvoiceClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseReturnInvoiceClaims_PurchaseReturnInvoices_PurchaseReturnInvoiceId",
                        column: x => x.PurchaseReturnInvoiceId,
                        principalSchema: "Trade",
                        principalTable: "PurchaseReturnInvoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseReturnInvoiceItems",
                schema: "Trade",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PurchaseReturnInvoiceId = table.Column<long>(type: "bigint", nullable: false),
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
                    table.PrimaryKey("PK_PurchaseReturnInvoiceItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseReturnInvoiceItems_Invoices_InvoiceId",
                        column: x => x.PurchaseReturnInvoiceId,
                        principalSchema: "Trade",
                        principalTable: "PurchaseReturnInvoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseReturnInvoiceItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Common",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseReturnInvoiceItems_Units_UnitId",
                        column: x => x.UnitId,
                        principalSchema: "Common",
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseReturnInvoiceItems_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalSchema: "Common",
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturnInvoiceClaims_PurchaseReturnInvoiceId_Key",
                schema: "Trade",
                table: "PurchaseReturnInvoiceClaims",
                columns: new[] { "PurchaseReturnInvoiceId", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturnInvoiceItems_InvoiceId",
                schema: "Trade",
                table: "PurchaseReturnInvoiceItems",
                column: "PurchaseReturnInvoiceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturnInvoiceItems_ItemId",
                schema: "Trade",
                table: "PurchaseReturnInvoiceItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturnInvoiceItems_UnitId",
                schema: "Trade",
                table: "PurchaseReturnInvoiceItems",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturnInvoiceItems_WarehouseId",
                schema: "Trade",
                table: "PurchaseReturnInvoiceItems",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturnInvoices_PartyId",
                schema: "Trade",
                table: "PurchaseReturnInvoices",
                column: "PartyId");

            migrationBuilder.CreateIndex(
                name: "UIX_PurchaseReturnInvoices_FiscalPeriodId",
                schema: "Trade",
                table: "PurchaseReturnInvoices",
                columns: new[] { "FiscalPeriodId", "Number" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PurchaseReturnInvoiceClaims",
                schema: "Trade");

            migrationBuilder.DropTable(
                name: "PurchaseReturnInvoiceItems",
                schema: "Trade");

            migrationBuilder.DropTable(
                name: "PurchaseReturnInvoices",
                schema: "Trade");
        }
    }
}
