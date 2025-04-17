using System;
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
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Common",
                table: "BankAccounts",
                type: "datetime2(0)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<short>(
                name: "CreatedBy",
                schema: "Common",
                table: "BankAccounts",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedAt",
                schema: "Common",
                table: "BankAccounts",
                type: "datetime2(0)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<short>(
                name: "ModifiedBy",
                schema: "Common",
                table: "BankAccounts",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Common",
                table: "BankAccounts");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Common",
                table: "BankAccounts");

            migrationBuilder.DropColumn(
                name: "ModifiedAt",
                schema: "Common",
                table: "BankAccounts");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "Common",
                table: "BankAccounts");
        }
    }
}
