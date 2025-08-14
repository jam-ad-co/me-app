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
            migrationBuilder.DropForeignKey(
                name: "FK_BankAccounts_Nodes_Id",
                schema: "Common",
                table: "BankAccounts");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                schema: "Common",
                table: "Poses",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_BankAccounts_Nodes_Id",
                schema: "Common",
                table: "BankAccounts",
                column: "Id",
                principalSchema: "Common",
                principalTable: "Nodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CashDesks_Nodes_Id",
                schema: "Common",
                table: "CashDesks",
                column: "Id",
                principalSchema: "Common",
                principalTable: "Nodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Parties_Nodes_Id",
                schema: "Common",
                table: "Parties",
                column: "Id",
                principalSchema: "Common",
                principalTable: "Nodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Poses_Nodes_Id",
                schema: "Common",
                table: "Poses",
                column: "Id",
                principalSchema: "Common",
                principalTable: "Nodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BankAccounts_Nodes_Id",
                schema: "Common",
                table: "BankAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_CashDesks_Nodes_Id",
                schema: "Common",
                table: "CashDesks");

            migrationBuilder.DropForeignKey(
                name: "FK_Parties_Nodes_Id",
                schema: "Common",
                table: "Parties");

            migrationBuilder.DropForeignKey(
                name: "FK_Poses_Nodes_Id",
                schema: "Common",
                table: "Poses");

            migrationBuilder.DropColumn(
                name: "Title",
                schema: "Common",
                table: "Poses");

            migrationBuilder.AddForeignKey(
                name: "FK_BankAccounts_Nodes_Id",
                schema: "Common",
                table: "BankAccounts",
                column: "Id",
                principalSchema: "Common",
                principalTable: "Nodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
