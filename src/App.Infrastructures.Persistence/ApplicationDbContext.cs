using App.Core.Domain.Common.FinancialPeriods;
using App.Core.Domain.Core.Sequences;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Dapper;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Infrastructures.Persistence.Extensions;
using App.Framework.EntityFrameworkCore.Extensions;
using App.Core.Domain.Common.Groups;
using App.Core.Domain.Accounting.Accounts;
using App.Core.Domain.Common.Units;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Common.CashBoxes;
using App.Core.Domain.Common.Stocks;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.Items;
using App.Core.Domain.Core.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using App.Core.Domain.Common.CostCenters;
using App.Core.Domain.Common.Poses;
using App.Core.Domain.Treasury.Receipts;
using App.Core.Domain.Common.TransactionHistories;
using App.Core.Domain.Common.TransactionSummaries;
using App.Core.Domain.Treasury.Operations;
using App.Core.Domain.Treasury.Reasons;
using App.Core.Domain.Common.SaleTypes;
using App.Core.Domain.Common.Banks;
using App.Core.Domain.Treasury.ReceivableCheques;
using App.Core.Domain.Treasury.Payments;
using App.Core.Domain.Treasury.PayableCheques;

namespace App.Infrastructures.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<User, Role, int, UserClaim, UserRole, UserLogin, RoleClaim, UserToken>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        #region Core

        public DbSet<Sequence> Sequences { get; set; }
        public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }

        #endregion

        #region Accounting

        public DbSet<Account> Accounts { get; set; }
        public DbSet<DetailedAccount> DetailedAccounts { get; set; }

        #endregion

        #region Common
        public DbSet<Bank> Banks { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<BankAccountOpening> BankAccountOpenings { get; set; }
        public DbSet<BankAccountSummary> BankAccountSummaries { get; set; }
        public DbSet<CashBox> CashBoxes { get; set; }
        public DbSet<CashBoxOpening> CashBoxOpenings { get; set; }
        public DbSet<CashBoxSummary> CashBoxSummaries { get; set; }
        public DbSet<CostCenter> CostCenters { get; set; }
        public DbSet<FinancialPeriod> FinancialPeriods { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<ItemCode> ItemCodes { get; set; }
        public DbSet<ItemUnit> ItemUnits { get; set; }
        public DbSet<Party> Parties { get; set; }
        public DbSet<PartyOpening> PartyOpenings { get; set; }
        public DbSet<PartySummary> PartySummaries { get; set; }
        public DbSet<Pos> Poses { get; set; }
        public DbSet<PosOpening> PosOpenings { get; set; }
        public DbSet<PosSummery> PosSummaries { get; set; }
        public DbSet<SaleType> SaleTypes { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Unit> Units { get; set; }

        public DbSet<TransactionHistory> TransactionHistories { get; set; }
        public DbSet<TransactionSummary> DetailedAccountSummaries { get; set; }

        #endregion

        #region Treasury

        public DbSet<Operation> Operations { get; set; }
        public DbSet<Reason> Reasons { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<ReceiptCash> ReceiptCashes { get; set; }
        public DbSet<ReceiptBank> ReceiptBanks { get; set; }
        public DbSet<ReceiptPos> ReceiptPoses { get; set; }
        public DbSet<ReceiptCheque> ReceiptCheques { get; set; }
        public DbSet<ReceivableCheque> ReceivableCheques { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentCashe> PaymentCashes { get; set; }
        public DbSet<PaymentBankTransfer> PaymentBankTransfers { get; set; }
        public DbSet<PaymentCheque> PaymentCheques { get; set; }
        public DbSet<PaymentChequeEndorsement> PaymentChequeEndorsements { get; set; }
        public DbSet<PayableCheque> PayableCheques { get; set; }


        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyNumberVersionedEntitiesConfiguration();
            modelBuilder.ApplyAuditableEntitiesConfiguration();
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<TransactionHistory>().Property(x => x.Id).ValueGeneratedNever();
        }

        public async Task<long> GenerateNextSequenceAsync<TEntity>(CancellationToken cancellationToken = default)
            where TEntity : class
        {
            var entityType = Model.FindEntityType(typeof(TEntity));
            var schema = entityType.GetSchema();
            var tableName = entityType.GetTableName();

            var query = @"
IF NOT EXISTS (SELECT 1 FROM Core.Sequences WHERE Name = @Name)
BEGIN
    INSERT INTO Core.Sequences (Name, CurrentValue)
    VALUES (@Name, 0)
END;

UPDATE Core.Sequences
    SET CurrentValue = CurrentValue + 1
    OUTPUT INSERTED.CurrentValue
    WHERE Name = @Name;
";

            var param = new
            {
                Name = $"{schema}.{tableName}"
            };

            using var connection = new SqlConnection(Database.GetConnectionString());
            var id = await connection.ExecuteScalarAsync<long>(query, param);
            return id; 
        }
    }
}
