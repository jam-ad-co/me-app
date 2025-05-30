using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class One : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SecondaryNmber",
                table: "ReceivableCheques",
                newName: "SecondaryNumber");

            migrationBuilder.RenameColumn(
                name: "SecondaryNmber",
                table: "ReceiptCheque",
                newName: "SecondaryNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SecondaryNumber",
                table: "ReceivableCheques",
                newName: "SecondaryNmber");

            migrationBuilder.RenameColumn(
                name: "SecondaryNumber",
                table: "ReceiptCheque",
                newName: "SecondaryNmber");
        }
    }
}
