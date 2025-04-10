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
            migrationBuilder.DropIndex(
                name: "UIX_DetailedAccounts_Code",
                schema: "Accounting",
                table: "DetailedAccounts");

            migrationBuilder.AlterColumn<string>(
                name: "OwnerName",
                schema: "Common",
                table: "BankAccounts",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(256)",
                oldUnicode: false,
                oldMaxLength: 256);

            migrationBuilder.CreateIndex(
                name: "UIX_DetailedAccounts_Code",
                schema: "Accounting",
                table: "DetailedAccounts",
                columns: new[] { "Type", "Code" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UIX_DetailedAccounts_Code",
                schema: "Accounting",
                table: "DetailedAccounts");

            migrationBuilder.AlterColumn<string>(
                name: "OwnerName",
                schema: "Common",
                table: "BankAccounts",
                type: "varchar(256)",
                unicode: false,
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256);

            migrationBuilder.CreateIndex(
                name: "UIX_DetailedAccounts_Code",
                schema: "Accounting",
                table: "DetailedAccounts",
                column: "Code",
                unique: true);
        }
    }
}
