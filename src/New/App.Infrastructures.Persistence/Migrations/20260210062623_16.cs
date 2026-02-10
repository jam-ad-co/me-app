using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class _16 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Inventory");

            migrationBuilder.CreateTable(
                name: "WarehouseReceipts",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Type = table.Column<short>(type: "smallint", nullable: false),
                    Number = table.Column<long>(type: "bigint", nullable: false),
                    SecondaryNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    WarehouseId = table.Column<short>(type: "smallint", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "date", nullable: false),
                    TotalGrossAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalDiscountAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalTaxAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalDutyAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalAdditionAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalNetAmount = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    FiscalPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    IssuerSystem = table.Column<int>(type: "int", nullable: false),
                    IssuerReferenceId = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: true),
                    IssuerReferenceNumber = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: true),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    ProcessedFlags = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseReceipts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarehouseReceipts_FiscalPeriods_FiscalPeriodId",
                        column: x => x.FiscalPeriodId,
                        principalSchema: "Common",
                        principalTable: "FiscalPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseReceipts_Warehouses_PartyId",
                        column: x => x.WarehouseId,
                        principalSchema: "Common",
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseReceiptClaims",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseReceiptId = table.Column<long>(type: "bigint", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseReceiptClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarehouseReceiptClaims_WarehouseReceipts_WarehouseReceiptId",
                        column: x => x.WarehouseReceiptId,
                        principalSchema: "Inventory",
                        principalTable: "WarehouseReceipts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseReceiptLines",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseReceiptId = table.Column<long>(type: "bigint", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    ItemCode = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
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
                    table.PrimaryKey("PK_WarehouseReceiptLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarehouseReceiptItems_Units_UnitId",
                        column: x => x.UnitId,
                        principalSchema: "Common",
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseReceiptLines_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Common",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseReceiptLines_WarehouseReceipts_WarehouseReceiptId",
                        column: x => x.WarehouseReceiptId,
                        principalSchema: "Inventory",
                        principalTable: "WarehouseReceipts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseReceiptClaims_WarehouseReceiptId_Key",
                schema: "Inventory",
                table: "WarehouseReceiptClaims",
                columns: new[] { "WarehouseReceiptId", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseReceiptItems_InvoiceId",
                schema: "Inventory",
                table: "WarehouseReceiptLines",
                column: "WarehouseReceiptId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseReceiptItems_ItemId",
                schema: "Inventory",
                table: "WarehouseReceiptLines",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseReceiptItems_UnitId",
                schema: "Inventory",
                table: "WarehouseReceiptLines",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseReceipts_WarehouseId",
                schema: "Inventory",
                table: "WarehouseReceipts",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "UIX_WarehouseReceipts_FiscalPeriodId",
                schema: "Inventory",
                table: "WarehouseReceipts",
                columns: new[] { "FiscalPeriodId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_WarehouseReceipts_Type",
                schema: "Inventory",
                table: "WarehouseReceipts",
                columns: new[] { "FiscalPeriodId", "Type" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WarehouseReceiptClaims",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "WarehouseReceiptLines",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "WarehouseReceipts",
                schema: "Inventory");
        }
    }
}
