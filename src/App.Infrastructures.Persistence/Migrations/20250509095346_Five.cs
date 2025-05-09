using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Five : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Poses",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    BankId = table.Column<short>(type: "smallint", nullable: false),
                    DetailedAccountId = table.Column<int>(type: "int", nullable: false),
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
                        name: "FK_Poses_BankId",
                        column: x => x.BankId,
                        principalSchema: "Common",
                        principalTable: "Banks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PosOpenings",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PosId = table.Column<short>(type: "smallint", nullable: false),
                    FinancialPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    OpeningBalance = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    IsFeedFromClosingOperation = table.Column<bool>(type: "bit", nullable: false),
                    OpeningDate = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PosOpenings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PosOpenings_FinancialPeriods_FinancialPeriodId",
                        column: x => x.FinancialPeriodId,
                        principalSchema: "Common",
                        principalTable: "FinancialPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PosOpenings_PosId",
                        column: x => x.PosId,
                        principalSchema: "Common",
                        principalTable: "Poses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PosSummaries",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PosId = table.Column<short>(type: "smallint", nullable: false),
                    FinancialPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    TotalDebits = table.Column<decimal>(type: "decimal(19,4)", nullable: false),
                    TotalCredits = table.Column<decimal>(type: "decimal(19,4)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PosSummaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PosSummaries_FinancialPeriods_FinancialPeriodId",
                        column: x => x.FinancialPeriodId,
                        principalSchema: "Common",
                        principalTable: "FinancialPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PosSummaries_PosId",
                        column: x => x.PosId,
                        principalSchema: "Common",
                        principalTable: "Poses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Poses_BankId",
                schema: "Common",
                table: "Poses",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "UIX_Poses_Code",
                schema: "Common",
                table: "Poses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_Poses_Title",
                schema: "Common",
                table: "Poses",
                column: "Title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PosOpenings_FinancialPeriodId",
                schema: "Common",
                table: "PosOpenings",
                column: "FinancialPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_PosOpenings_PosId",
                schema: "Common",
                table: "PosOpenings",
                column: "PosId");

            migrationBuilder.CreateIndex(
                name: "IX_PosSummaries_FinancialPeriodId",
                schema: "Common",
                table: "PosSummaries",
                column: "FinancialPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_PosSummaries_PosId",
                schema: "Common",
                table: "PosSummaries",
                column: "PosId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PosOpenings",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "PosSummaries",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "Poses",
                schema: "Common");
        }
    }
}
