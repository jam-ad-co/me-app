using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Three : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_Units_PrimaryUnitId",
                schema: "Common",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "UIX_ItemUnits_ItemId_Primary",
                schema: "Common",
                table: "ItemUnits");

            migrationBuilder.RenameColumn(
                name: "IsPrimary",
                schema: "Common",
                table: "ItemUnits",
                newName: "IsBase");

            migrationBuilder.RenameColumn(
                name: "PrimaryUnitId",
                schema: "Common",
                table: "Items",
                newName: "BaseUnitId");

            migrationBuilder.RenameIndex(
                name: "IX_Items_PrimaryUnitId",
                schema: "Common",
                table: "Items",
                newName: "IX_Items_BaseUnitId");

            migrationBuilder.CreateIndex(
                name: "UIX_ItemUnits_ItemId_IsBase",
                schema: "Common",
                table: "ItemUnits",
                column: "ItemId",
                unique: true,
                filter: "[IsBase] = 1");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Units_BaseUnitId",
                schema: "Common",
                table: "Items",
                column: "BaseUnitId",
                principalSchema: "Common",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_Units_BaseUnitId",
                schema: "Common",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "UIX_ItemUnits_ItemId_IsBase",
                schema: "Common",
                table: "ItemUnits");

            migrationBuilder.RenameColumn(
                name: "IsBase",
                schema: "Common",
                table: "ItemUnits",
                newName: "IsPrimary");

            migrationBuilder.RenameColumn(
                name: "BaseUnitId",
                schema: "Common",
                table: "Items",
                newName: "PrimaryUnitId");

            migrationBuilder.RenameIndex(
                name: "IX_Items_BaseUnitId",
                schema: "Common",
                table: "Items",
                newName: "IX_Items_PrimaryUnitId");

            migrationBuilder.CreateIndex(
                name: "UIX_ItemUnits_ItemId_Primary",
                schema: "Common",
                table: "ItemUnits",
                column: "ItemId",
                unique: true,
                filter: "[IsPrimary] = 1");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Units_PrimaryUnitId",
                schema: "Common",
                table: "Items",
                column: "PrimaryUnitId",
                principalSchema: "Common",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
