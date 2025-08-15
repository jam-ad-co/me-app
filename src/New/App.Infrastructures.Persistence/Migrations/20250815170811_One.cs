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
            migrationBuilder.DropForeignKey(
                name: "FK_ReceivableCheckTransactions_Nodes_DebtorNpodeId",
                schema: "Treasury",
                table: "ReceivableCheckTransactions");

            migrationBuilder.RenameColumn(
                name: "DebtorNpodeId",
                schema: "Treasury",
                table: "ReceivableCheckTransactions",
                newName: "DebtorNodeId");

            migrationBuilder.RenameIndex(
                name: "IX_ReceivableCheckTransactions_DebtorNpodeId",
                schema: "Treasury",
                table: "ReceivableCheckTransactions",
                newName: "IX_ReceivableCheckTransactions_DebtorNodeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceivableCheckTransactions_Nodes_DebtorNodeId",
                schema: "Treasury",
                table: "ReceivableCheckTransactions",
                column: "DebtorNodeId",
                principalSchema: "Common",
                principalTable: "Nodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReceivableCheckTransactions_Nodes_DebtorNodeId",
                schema: "Treasury",
                table: "ReceivableCheckTransactions");

            migrationBuilder.RenameColumn(
                name: "DebtorNodeId",
                schema: "Treasury",
                table: "ReceivableCheckTransactions",
                newName: "DebtorNpodeId");

            migrationBuilder.RenameIndex(
                name: "IX_ReceivableCheckTransactions_DebtorNodeId",
                schema: "Treasury",
                table: "ReceivableCheckTransactions",
                newName: "IX_ReceivableCheckTransactions_DebtorNpodeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceivableCheckTransactions_Nodes_DebtorNpodeId",
                schema: "Treasury",
                table: "ReceivableCheckTransactions",
                column: "DebtorNpodeId",
                principalSchema: "Common",
                principalTable: "Nodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
