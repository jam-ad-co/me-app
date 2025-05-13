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
            migrationBuilder.RenameColumn(
                name: "Transaction",
                schema: "Treasury",
                table: "PredefinedAccountMappings",
                newName: "TransactionType");

            migrationBuilder.RenameColumn(
                name: "Instrument",
                schema: "Treasury",
                table: "PredefinedAccountMappings",
                newName: "InstrumentType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TransactionType",
                schema: "Treasury",
                table: "PredefinedAccountMappings",
                newName: "Transaction");

            migrationBuilder.RenameColumn(
                name: "InstrumentType",
                schema: "Treasury",
                table: "PredefinedAccountMappings",
                newName: "Instrument");
        }
    }
}
