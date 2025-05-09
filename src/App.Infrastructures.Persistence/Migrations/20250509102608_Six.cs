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
            migrationBuilder.RenameColumn(
                name: "Title",
                schema: "Common",
                table: "Poses",
                newName: "TerminalNumber");

            migrationBuilder.RenameIndex(
                name: "UIX_Poses_Title",
                schema: "Common",
                table: "Poses",
                newName: "UIX_Poses_TerminalNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TerminalNumber",
                schema: "Common",
                table: "Poses",
                newName: "Title");

            migrationBuilder.RenameIndex(
                name: "UIX_Poses_TerminalNumber",
                schema: "Common",
                table: "Poses",
                newName: "UIX_Poses_Title");
        }
    }
}
