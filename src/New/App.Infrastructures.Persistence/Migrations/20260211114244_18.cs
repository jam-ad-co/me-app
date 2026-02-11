using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class _18 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseInvoiceItems_Invoices_InvoiceId",
                schema: "Trade",
                table: "PurchaseInvoiceItems");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReturnInvoiceItems_Invoices_InvoiceId",
                schema: "Trade",
                table: "PurchaseReturnInvoiceItems");

            migrationBuilder.DropForeignKey(
                name: "FK_WarehouseIssues_Warehouses_PartyId",
                schema: "Inventory",
                table: "WarehouseIssues");

            migrationBuilder.DropForeignKey(
                name: "FK_WarehouseReceipts_Warehouses_PartyId",
                schema: "Inventory",
                table: "WarehouseReceipts");

            migrationBuilder.RenameIndex(
                name: "IX_WarehouseReceiptItems_InvoiceId",
                schema: "Inventory",
                table: "WarehouseReceiptLines",
                newName: "IX_WarehouseReceiptItems_WarehouseReceiptId");

            migrationBuilder.RenameIndex(
                name: "IX_WarehouseIssueItems_InvoiceId",
                schema: "Inventory",
                table: "WarehouseIssueLines",
                newName: "IX_WarehouseIssueItems_WarehouseIssueId");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseInvoiceItems_InvoiceId",
                schema: "Trade",
                table: "PurchaseInvoiceItems",
                newName: "IX_PurchaseInvoiceItems_PurchaseInvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_ExpenseInvoiceLines_InvoiceId",
                schema: "Expenses",
                table: "ExpenseInvoiceLines",
                newName: "IX_ExpenseInvoiceLines_ExpenseInvoiceId");

            migrationBuilder.CreateTable(
                name: "WarehouseTransfers",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Number = table.Column<long>(type: "bigint", nullable: false),
                    FromWarehouseId = table.Column<short>(type: "smallint", nullable: false),
                    ToWarehouseId = table.Column<short>(type: "smallint", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    FiscalPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    WarehouseIssueId = table.Column<long>(type: "bigint", nullable: true),
                    WarehouseReceiptId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    ProcessedFlags = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseTransfers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarehouseTransfers_FiscalPeriods_FiscalPeriodId",
                        column: x => x.FiscalPeriodId,
                        principalSchema: "Common",
                        principalTable: "FiscalPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseTransfers_Warehouses_FromWarehouseId",
                        column: x => x.FromWarehouseId,
                        principalSchema: "Common",
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseTransfers_Warehouses_ToWarehouseId",
                        column: x => x.ToWarehouseId,
                        principalSchema: "Common",
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseTransferClaims",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseTransferId = table.Column<long>(type: "bigint", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseTransferClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarehouseTransferClaims_WarehouseTransfers_WarehouseTransferId",
                        column: x => x.WarehouseTransferId,
                        principalSchema: "Inventory",
                        principalTable: "WarehouseTransfers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseTransferLines",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseTransferId = table.Column<long>(type: "bigint", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    ItemCode = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    UnitId = table.Column<short>(type: "smallint", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    BaseUnitQuantity = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseTransferLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarehouseTransferItems_Units_UnitId",
                        column: x => x.UnitId,
                        principalSchema: "Common",
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseTransferLines_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Common",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarehouseTransferLines_WarehouseTransfers_WarehouseTransferId",
                        column: x => x.WarehouseTransferId,
                        principalSchema: "Inventory",
                        principalTable: "WarehouseTransfers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTransferClaims_WarehouseTransferId_Key",
                schema: "Inventory",
                table: "WarehouseTransferClaims",
                columns: new[] { "WarehouseTransferId", "Key" });

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTransferItems_ItemId",
                schema: "Inventory",
                table: "WarehouseTransferLines",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTransferItems_UnitId",
                schema: "Inventory",
                table: "WarehouseTransferLines",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTransferItems_WarehouseTransferId",
                schema: "Inventory",
                table: "WarehouseTransferLines",
                column: "WarehouseTransferId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTransfers_FromWarehouseId",
                schema: "Inventory",
                table: "WarehouseTransfers",
                column: "FromWarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTransfers_ToWarehouseId",
                schema: "Inventory",
                table: "WarehouseTransfers",
                column: "ToWarehouseId");

            migrationBuilder.CreateIndex(
                name: "UIX_WarehouseTransfers_FiscalPeriodId",
                schema: "Inventory",
                table: "WarehouseTransfers",
                columns: new[] { "FiscalPeriodId", "Number" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseInvoiceItems_Invoices_PurchaseInvoiceId",
                schema: "Trade",
                table: "PurchaseInvoiceItems",
                column: "PurchaseInvoiceId",
                principalSchema: "Trade",
                principalTable: "PurchaseInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReturnInvoiceItems_Invoices_PurchaseReturnInvoiceId",
                schema: "Trade",
                table: "PurchaseReturnInvoiceItems",
                column: "PurchaseReturnInvoiceId",
                principalSchema: "Trade",
                principalTable: "PurchaseReturnInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarehouseIssues_Warehouses_WarehouseId",
                schema: "Inventory",
                table: "WarehouseIssues",
                column: "WarehouseId",
                principalSchema: "Common",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WarehouseReceipts_Warehouses_WarehouseId",
                schema: "Inventory",
                table: "WarehouseReceipts",
                column: "WarehouseId",
                principalSchema: "Common",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseInvoiceItems_Invoices_PurchaseInvoiceId",
                schema: "Trade",
                table: "PurchaseInvoiceItems");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReturnInvoiceItems_Invoices_PurchaseReturnInvoiceId",
                schema: "Trade",
                table: "PurchaseReturnInvoiceItems");

            migrationBuilder.DropForeignKey(
                name: "FK_WarehouseIssues_Warehouses_WarehouseId",
                schema: "Inventory",
                table: "WarehouseIssues");

            migrationBuilder.DropForeignKey(
                name: "FK_WarehouseReceipts_Warehouses_WarehouseId",
                schema: "Inventory",
                table: "WarehouseReceipts");

            migrationBuilder.DropTable(
                name: "WarehouseTransferClaims",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "WarehouseTransferLines",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "WarehouseTransfers",
                schema: "Inventory");

            migrationBuilder.RenameIndex(
                name: "IX_WarehouseReceiptItems_WarehouseReceiptId",
                schema: "Inventory",
                table: "WarehouseReceiptLines",
                newName: "IX_WarehouseReceiptItems_InvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_WarehouseIssueItems_WarehouseIssueId",
                schema: "Inventory",
                table: "WarehouseIssueLines",
                newName: "IX_WarehouseIssueItems_InvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseInvoiceItems_PurchaseInvoiceId",
                schema: "Trade",
                table: "PurchaseInvoiceItems",
                newName: "IX_PurchaseInvoiceItems_InvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_ExpenseInvoiceLines_ExpenseInvoiceId",
                schema: "Expenses",
                table: "ExpenseInvoiceLines",
                newName: "IX_ExpenseInvoiceLines_InvoiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseInvoiceItems_Invoices_InvoiceId",
                schema: "Trade",
                table: "PurchaseInvoiceItems",
                column: "PurchaseInvoiceId",
                principalSchema: "Trade",
                principalTable: "PurchaseInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReturnInvoiceItems_Invoices_InvoiceId",
                schema: "Trade",
                table: "PurchaseReturnInvoiceItems",
                column: "PurchaseReturnInvoiceId",
                principalSchema: "Trade",
                principalTable: "PurchaseReturnInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarehouseIssues_Warehouses_PartyId",
                schema: "Inventory",
                table: "WarehouseIssues",
                column: "WarehouseId",
                principalSchema: "Common",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WarehouseReceipts_Warehouses_PartyId",
                schema: "Inventory",
                table: "WarehouseReceipts",
                column: "WarehouseId",
                principalSchema: "Common",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
