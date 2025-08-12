using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Twelve : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UIX_BankAccounts_BankId",
                schema: "Common",
                table: "BankAccounts");

            migrationBuilder.CreateTable(
                name: "Poses",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    TerminalNumber = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    BankAccountId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Poses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Poses_BankAccounts_BankAccountId",
                        column: x => x.BankAccountId,
                        principalSchema: "Common",
                        principalTable: "BankAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BankAccounts_BankId",
                schema: "Common",
                table: "BankAccounts",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_Poses_BankAccountId",
                schema: "Common",
                table: "Poses",
                column: "BankAccountId");

            migrationBuilder.CreateIndex(
                name: "UIX_Poses_Code",
                schema: "Common",
                table: "Poses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_Poses_TerminalNumber",
                schema: "Common",
                table: "Poses",
                column: "TerminalNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Poses",
                schema: "Common");

            migrationBuilder.DropIndex(
                name: "IX_BankAccounts_BankId",
                schema: "Common",
                table: "BankAccounts");

            migrationBuilder.CreateIndex(
                name: "UIX_BankAccounts_BankId",
                schema: "Common",
                table: "BankAccounts",
                column: "BankId",
                unique: true);
        }
    }
}
