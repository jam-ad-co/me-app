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
            migrationBuilder.DropIndex(
                name: "UIX_UserRefreshTokens_Token",
                schema: "Core",
                table: "UserRefreshTokens");

            migrationBuilder.AlterColumn<string>(
                name: "Token",
                schema: "Core",
                table: "UserRefreshTokens",
                type: "varchar(64)",
                unicode: false,
                maxLength: 64,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "UIX_UserRefreshTokens_Token",
                schema: "Core",
                table: "UserRefreshTokens",
                column: "Token",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UIX_UserRefreshTokens_Token",
                schema: "Core",
                table: "UserRefreshTokens");

            migrationBuilder.AlterColumn<string>(
                name: "Token",
                schema: "Core",
                table: "UserRefreshTokens",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(64)",
                oldUnicode: false,
                oldMaxLength: 64);

            migrationBuilder.CreateIndex(
                name: "UIX_UserRefreshTokens_Token",
                schema: "Core",
                table: "UserRefreshTokens",
                column: "Token",
                unique: true,
                filter: "[Token] IS NOT NULL");
        }
    }
}
