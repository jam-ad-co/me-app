using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class _12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalesProformaInvoices",
                schema: "Trade",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Number = table.Column<long>(type: "bigint", nullable: false),
                    PartyId = table.Column<int>(type: "int", nullable: false),
                    SaleTypeId = table.Column<short>(type: "smallint", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "date", nullable: false),
                    ExpireDate = table.Column<DateTime>(type: "date", nullable: false),
                    TotalGrossAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalDiscountAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalTaxAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalDutyAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalAdditionAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalNetAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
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
                    table.PrimaryKey("PK_SalesProformaInvoices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesProformaInvoices_FiscalPeriods_FiscalPeriodId",
                        column: x => x.FiscalPeriodId,
                        principalSchema: "Common",
                        principalTable: "FiscalPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesProformaInvoices_Parties_PartyId",
                        column: x => x.PartyId,
                        principalSchema: "Common",
                        principalTable: "Parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesProformaInvoices_SaleTypes_SaleTypeId",
                        column: x => x.SaleTypeId,
                        principalSchema: "Common",
                        principalTable: "SaleTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SalesProformaInvoiceClaims",
                schema: "Trade",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalesProformaInvoiceId = table.Column<long>(type: "bigint", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesProformaInvoiceClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesProformaInvoiceClaims_SalesProformaInvoices_SalesProformaInvoiceId",
                        column: x => x.SalesProformaInvoiceId,
                        principalSchema: "Trade",
                        principalTable: "SalesProformaInvoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SalesProformaInvoiceItems",
                schema: "Trade",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalesProformaInvoiceId = table.Column<long>(type: "bigint", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    ItemCode = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ItemTitle = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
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
                    table.PrimaryKey("PK_SalesProformaInvoiceItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesProformaInvoiceItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Common",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesProformaInvoiceItems_SalesProformaInvoices_SalesProformaInvoiceId",
                        column: x => x.SalesProformaInvoiceId,
                        principalSchema: "Trade",
                        principalTable: "SalesProformaInvoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SalesProformaInvoiceItems_Units_UnitId",
                        column: x => x.UnitId,
                        principalSchema: "Common",
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalesProformaInvoiceClaims_SalesProformaInvoiceId_Key",
                schema: "Trade",
                table: "SalesProformaInvoiceClaims",
                columns: new[] { "SalesProformaInvoiceId", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesProformaInvoiceItems_ItemId",
                schema: "Trade",
                table: "SalesProformaInvoiceItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesProformaInvoiceItems_SalesProformaInvoiceId",
                schema: "Trade",
                table: "SalesProformaInvoiceItems",
                column: "SalesProformaInvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesProformaInvoiceItems_UnitId",
                schema: "Trade",
                table: "SalesProformaInvoiceItems",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesProformaInvoices_PartyId",
                schema: "Trade",
                table: "SalesProformaInvoices",
                column: "PartyId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesProformaInvoices_SaleTypeId",
                schema: "Trade",
                table: "SalesProformaInvoices",
                column: "SaleTypeId");

            migrationBuilder.CreateIndex(
                name: "UIX_SalesProformaInvoices_FiscalPeriodId",
                schema: "Trade",
                table: "SalesProformaInvoices",
                columns: new[] { "FiscalPeriodId", "Number" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalesProformaInvoiceClaims",
                schema: "Trade");

            migrationBuilder.DropTable(
                name: "SalesProformaInvoiceItems",
                schema: "Trade");

            migrationBuilder.DropTable(
                name: "SalesProformaInvoices",
                schema: "Trade");
        }
    }
}
