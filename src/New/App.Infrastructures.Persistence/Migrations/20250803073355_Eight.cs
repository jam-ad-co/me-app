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
                name: "Items",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GroupId = table.Column<short>(type: "smallint", nullable: true),
                    PrimaryUnitId = table.Column<short>(type: "smallint", nullable: false),
                    DefaultStockId = table.Column<short>(type: "smallint", nullable: true),
                    DefaultTaxPercent = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    DefaultDutyPercent = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    IsExemptFromPurchaseTaxesAndDuties = table.Column<bool>(type: "bit", nullable: false),
                    IsExemptFromSalesTaxesAndDuties = table.Column<bool>(type: "bit", nullable: false),
                    MinimumStockLevel = table.Column<decimal>(type: "decimal(19,4)", nullable: true),
                    MaximumStockLevel = table.Column<decimal>(type: "decimal(19,4)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Items_Groups_GroupId",
                        column: x => x.GroupId,
                        principalSchema: "Common",
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Items_Stocks_DefaultStockId",
                        column: x => x.DefaultStockId,
                        principalSchema: "Common",
                        principalTable: "Stocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Items_Units_PrimaryUnitId",
                        column: x => x.PrimaryUnitId,
                        principalSchema: "Common",
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemCodes",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    UnitId = table.Column<short>(type: "smallint", nullable: true),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemCodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemCodes_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Common",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemCodes_UnitId",
                        column: x => x.UnitId,
                        principalSchema: "Common",
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemUnits",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    UnitId = table.Column<short>(type: "smallint", nullable: false),
                    ConversionRate = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemUnits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemUnits_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Common",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemUnits_UnitId",
                        column: x => x.UnitId,
                        principalSchema: "Common",
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemCodes_UnitId",
                schema: "Common",
                table: "ItemCodes",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "UIX_ItemCodes_Code",
                schema: "Common",
                table: "ItemCodes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_ItemCodes_ItemId_IsPrimary",
                schema: "Common",
                table: "ItemCodes",
                columns: new[] { "ItemId", "IsPrimary" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Items_DefaultStockId",
                schema: "Common",
                table: "Items",
                column: "DefaultStockId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_GroupId",
                schema: "Common",
                table: "Items",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_PrimaryUnitId",
                schema: "Common",
                table: "Items",
                column: "PrimaryUnitId");

            migrationBuilder.CreateIndex(
                name: "UIX_Items_Code",
                schema: "Common",
                table: "Items",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_Items_Title",
                schema: "Common",
                table: "Items",
                column: "Title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemUnits_UnitId",
                schema: "Common",
                table: "ItemUnits",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "UIX_ItemUnits_ItemId_Primary",
                schema: "Common",
                table: "ItemUnits",
                column: "ItemId",
                unique: true,
                filter: "[IsPrimary] = 1");

            migrationBuilder.CreateIndex(
                name: "UIX_ItemUnits_ItemId_UnitId",
                schema: "Common",
                table: "ItemUnits",
                columns: new[] { "ItemId", "UnitId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemCodes",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "ItemUnits",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "Items",
                schema: "Common");
        }
    }
}
