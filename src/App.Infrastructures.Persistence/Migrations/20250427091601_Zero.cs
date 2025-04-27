using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructures.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Zero : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Accounting");

            migrationBuilder.EnsureSchema(
                name: "Common");

            migrationBuilder.EnsureSchema(
                name: "Core");

            migrationBuilder.CreateTable(
                name: "Accounts",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false),
                    ParentId = table.Column<short>(type: "smallint", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    NormalBalance = table.Column<int>(type: "int", nullable: false),
                    CheckNormalBalance = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Accounts_Accounts_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "Accounting",
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CashBoxes",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false),
                    Code = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    OpeningDate = table.Column<DateTime>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DetailedAccountId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashBoxes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DetailedAccounts",
                schema: "Accounting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", unicode: false, maxLength: 32, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ReferenceId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetailedAccounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FinancialPeriods",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    FromDate = table.Column<DateTime>(type: "date", nullable: false),
                    ToDate = table.Column<DateTime>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancialPeriods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SaleTypes",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sequences",
                schema: "Core",
                columns: table => new
                {
                    Name = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: false),
                    CurrentValue = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sequences", x => x.Name);
                });

            migrationBuilder.CreateTable(
                name: "Stocks",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false),
                    Code = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stocks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Units",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Units", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Banks",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    BankName = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    BranchName = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    BranchCode = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    AccountNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Iban = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    OwnerName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DetailedAccountId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Banks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Banks_DetailedAccounts_DetailedAccountId",
                        column: x => x.DetailedAccountId,
                        principalSchema: "Accounting",
                        principalTable: "DetailedAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CashBoxBalanceSnapshots",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CashBoxId = table.Column<short>(type: "smallint", nullable: false),
                    FinancialPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    TotalDebits = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    TotalCredits = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashBoxBalanceSnapshots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CashBoxBalanceSnapshots_CashBoxes_CashBoxId",
                        column: x => x.CashBoxId,
                        principalSchema: "Common",
                        principalTable: "CashBoxes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CashBoxBalanceSnapshots_FinancialPeriods_FinancialPeriodId",
                        column: x => x.FinancialPeriodId,
                        principalSchema: "Common",
                        principalTable: "FinancialPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CashBoxOpeningBalances",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CashBoxId = table.Column<short>(type: "smallint", nullable: false),
                    FinancialPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    OpeningBalance = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    IsFeedFromClosingOperation = table.Column<bool>(type: "bit", nullable: false),
                    OpeningDate = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashBoxOpeningBalances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CashBoxOpeningBalances_CashBoxes_CashBoxId",
                        column: x => x.CashBoxId,
                        principalSchema: "Common",
                        principalTable: "CashBoxes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CashBoxOpeningBalances_FinancialPeriods_FinancialPeriodId",
                        column: x => x.FinancialPeriodId,
                        principalSchema: "Common",
                        principalTable: "FinancialPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CashBoxTransactionHistories",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    CashBoxId = table.Column<short>(type: "smallint", nullable: false),
                    Date = table.Column<DateTime>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    Debit = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    Credit = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    ReferenceId = table.Column<long>(type: "bigint", nullable: false),
                    FinancialPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashBoxTransactionHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CashBoxTransactionHistories_CashBoxes_CashBoxId",
                        column: x => x.CashBoxId,
                        principalSchema: "Common",
                        principalTable: "CashBoxes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CashBoxTransactionHistories_FinancialPeriods_FinancialPeriodId",
                        column: x => x.FinancialPeriodId,
                        principalSchema: "Common",
                        principalTable: "FinancialPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Parties",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    GroupId = table.Column<short>(type: "smallint", nullable: true),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    NationalIdentityCode = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: true),
                    EconomicCode = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DetailedAccountId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<short>(type: "smallint", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Parties_Groups_GroupId",
                        column: x => x.GroupId,
                        principalSchema: "Common",
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BankOpenings",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BankId = table.Column<short>(type: "smallint", nullable: false),
                    FinancialPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    OpeningBalance = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    IsFeedFromClosingOperation = table.Column<bool>(type: "bit", nullable: false),
                    OpeningDate = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankOpenings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankOpenings_Banks_BankId",
                        column: x => x.BankId,
                        principalSchema: "Common",
                        principalTable: "Banks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BankOpenings_FinancialPeriods_FinancialPeriodId",
                        column: x => x.FinancialPeriodId,
                        principalSchema: "Common",
                        principalTable: "FinancialPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BankSummeries",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BankId = table.Column<short>(type: "smallint", nullable: false),
                    FinancialPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    TotalDebits = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    TotalCredits = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankSummeries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankSummeries_Banks_BankId",
                        column: x => x.BankId,
                        principalSchema: "Common",
                        principalTable: "Banks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BankSummeries_FinancialPeriods_FinancialPeriodId",
                        column: x => x.FinancialPeriodId,
                        principalSchema: "Common",
                        principalTable: "FinancialPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BankTransactionHistories",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    BankId = table.Column<short>(type: "smallint", nullable: false),
                    Date = table.Column<DateTime>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    Debit = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    Credit = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    ReferenceId = table.Column<long>(type: "bigint", nullable: false),
                    FinancialPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankTransactionHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankTransactionHistories_Banks_BankId",
                        column: x => x.BankId,
                        principalSchema: "Common",
                        principalTable: "Banks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BankTransactionHistories_FinancialPeriods_FinancialPeriodId",
                        column: x => x.FinancialPeriodId,
                        principalSchema: "Common",
                        principalTable: "FinancialPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PartyBalanceSnapshots",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartyId = table.Column<int>(type: "int", nullable: false),
                    FinancialPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    TotalDebits = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    TotalCredits = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartyBalanceSnapshots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartyBalanceSnapshots_FinancialPeriods_FinancialPeriodId",
                        column: x => x.FinancialPeriodId,
                        principalSchema: "Common",
                        principalTable: "FinancialPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PartyBalanceSnapshots_Parties_PartyId",
                        column: x => x.PartyId,
                        principalSchema: "Common",
                        principalTable: "Parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PartyOpeningBalances",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartyId = table.Column<int>(type: "int", nullable: false),
                    FinancialPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    Debit = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    Credit = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    IsFeedFromClosingOperation = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartyOpeningBalances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartyOpeningBalances_FinancialPeriods_FinancialPeriodId",
                        column: x => x.FinancialPeriodId,
                        principalSchema: "Common",
                        principalTable: "FinancialPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PartyOpeningBalances_Parties_PartyId",
                        column: x => x.PartyId,
                        principalSchema: "Common",
                        principalTable: "Parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PartyTransactionHistories",
                schema: "Common",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    PartyId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    Debit = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    Credit = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    ReferenceId = table.Column<long>(type: "bigint", nullable: false),
                    FinancialPeriodId = table.Column<short>(type: "smallint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartyTransactionHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartyTransactionHistories_FinancialPeriods_FinancialPeriodId",
                        column: x => x.FinancialPeriodId,
                        principalSchema: "Common",
                        principalTable: "FinancialPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartyTransactionHistories_Parties_PartyId",
                        column: x => x.PartyId,
                        principalSchema: "Common",
                        principalTable: "Parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_ParentId",
                schema: "Accounting",
                table: "Accounts",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "UIX_Accounts_Code",
                schema: "Accounting",
                table: "Accounts",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_Accounts_Title",
                schema: "Accounting",
                table: "Accounts",
                column: "Title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BankOpenings_BankId",
                schema: "Common",
                table: "BankOpenings",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_BankOpenings_FinancialPeriodId",
                schema: "Common",
                table: "BankOpenings",
                column: "FinancialPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_Banks_DetailedAccountId",
                schema: "Common",
                table: "Banks",
                column: "DetailedAccountId");

            migrationBuilder.CreateIndex(
                name: "UIX_Banks_Code",
                schema: "Common",
                table: "Banks",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_Banks_Title",
                schema: "Common",
                table: "Banks",
                column: "Title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BankSummeries_BankId",
                schema: "Common",
                table: "BankSummeries",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_BankSummeries_FinancialPeriodId",
                schema: "Common",
                table: "BankSummeries",
                column: "FinancialPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_BankTransactionHistories_BankId",
                schema: "Common",
                table: "BankTransactionHistories",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_BankTransactionHistories_FinancialPeriodId_BankAccount_Date",
                schema: "Common",
                table: "BankTransactionHistories",
                columns: new[] { "FinancialPeriodId", "BankId", "Date" });

            migrationBuilder.CreateIndex(
                name: "UIX_BankTransactionHistories_Type_Reference",
                schema: "Common",
                table: "BankTransactionHistories",
                columns: new[] { "ReferenceId", "Type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashBoxBalanceSnapshots_CashBoxId",
                schema: "Common",
                table: "CashBoxBalanceSnapshots",
                column: "CashBoxId");

            migrationBuilder.CreateIndex(
                name: "IX_CashBoxBalanceSnapshots_FinancialPeriodId",
                schema: "Common",
                table: "CashBoxBalanceSnapshots",
                column: "FinancialPeriodId");

            migrationBuilder.CreateIndex(
                name: "UIX_CashBoxes_Code",
                schema: "Common",
                table: "CashBoxes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_CashBoxes_Title",
                schema: "Common",
                table: "CashBoxes",
                column: "Title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashBoxOpeningBalances_CashBoxId",
                schema: "Common",
                table: "CashBoxOpeningBalances",
                column: "CashBoxId");

            migrationBuilder.CreateIndex(
                name: "IX_CashBoxOpeningBalances_FinancialPeriodId",
                schema: "Common",
                table: "CashBoxOpeningBalances",
                column: "FinancialPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_CashBoxTransactionHistories_CashBoxId",
                schema: "Common",
                table: "CashBoxTransactionHistories",
                column: "CashBoxId");

            migrationBuilder.CreateIndex(
                name: "IX_CashBoxTransactionHistories_FinancialPeriodId_CashBox_Date",
                schema: "Common",
                table: "CashBoxTransactionHistories",
                columns: new[] { "FinancialPeriodId", "CashBoxId", "Date" });

            migrationBuilder.CreateIndex(
                name: "UIX_CashBoxTransactionHistories_Type_Reference",
                schema: "Common",
                table: "CashBoxTransactionHistories",
                columns: new[] { "ReferenceId", "Type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_DetailedAccounts_Code",
                schema: "Accounting",
                table: "DetailedAccounts",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_DetailedAccounts_Type_Reference",
                schema: "Accounting",
                table: "DetailedAccounts",
                columns: new[] { "Type", "ReferenceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_FinancialPeriods_Title",
                schema: "Common",
                table: "FinancialPeriods",
                column: "Title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_Groups_Tyme_Title",
                schema: "Common",
                table: "Groups",
                columns: new[] { "Type", "Title" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Parties_GroupId",
                schema: "Common",
                table: "Parties",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "UIX_Parties_Code",
                schema: "Common",
                table: "Parties",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartyBalanceSnapshots_FinancialPeriodId",
                schema: "Common",
                table: "PartyBalanceSnapshots",
                column: "FinancialPeriodId");

            migrationBuilder.CreateIndex(
                name: "UIX_PartyBalanceSnapshots_Party_FinancialPeriod",
                schema: "Common",
                table: "PartyBalanceSnapshots",
                columns: new[] { "PartyId", "FinancialPeriodId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartyOpeningBalances_FinancialPeriodId",
                schema: "Common",
                table: "PartyOpeningBalances",
                column: "FinancialPeriodId");

            migrationBuilder.CreateIndex(
                name: "UIX_PartyOpeningBalances_Party_FinancialPeriod",
                schema: "Common",
                table: "PartyOpeningBalances",
                columns: new[] { "PartyId", "FinancialPeriodId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartyTransactionHistories_FinancialPeriod_Party_Date",
                schema: "Common",
                table: "PartyTransactionHistories",
                columns: new[] { "FinancialPeriodId", "PartyId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_PartyTransactionHistories_PartyId",
                schema: "Common",
                table: "PartyTransactionHistories",
                column: "PartyId");

            migrationBuilder.CreateIndex(
                name: "UIX_PartyTransactionHistories_Type_ReferenceId",
                schema: "Common",
                table: "PartyTransactionHistories",
                columns: new[] { "Type", "ReferenceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_SaleTypes_Title",
                schema: "Common",
                table: "SaleTypes",
                column: "Title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_Stocks_Code",
                schema: "Common",
                table: "Stocks",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_Stocks_Title",
                schema: "Common",
                table: "Stocks",
                column: "Title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UIX_Units_Title",
                schema: "Common",
                table: "Units",
                column: "Title",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Accounts",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "BankOpenings",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "BankSummeries",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "BankTransactionHistories",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "CashBoxBalanceSnapshots",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "CashBoxOpeningBalances",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "CashBoxTransactionHistories",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "PartyBalanceSnapshots",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "PartyOpeningBalances",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "PartyTransactionHistories",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "SaleTypes",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "Sequences",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "Stocks",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "Units",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "Banks",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "CashBoxes",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "FinancialPeriods",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "Parties",
                schema: "Common");

            migrationBuilder.DropTable(
                name: "DetailedAccounts",
                schema: "Accounting");

            migrationBuilder.DropTable(
                name: "Groups",
                schema: "Common");
        }
    }
}
