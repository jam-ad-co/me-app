using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Dapper;
using App.Framework.EntityFrameworkCore.Extensions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using App.Infrastructures.Persistence.Extensions;
using App.Core.Domain.Core.Identity;
using App.Core.Domain.Core.Sequences;
using App.Core.Domain.Common.Banks;
using App.Core.Domain.Common.SaleTypes;
using App.Core.Domain.Common.Units;
using System.Data;
using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Common.Groups;
using App.Core.Domain.Common.Parties;
using App.Core.Domain.Common.Warehouses;
using App.Core.Domain.Common.Items;
using System.Numerics;
using App.Core.Domain.Common.CashDesks;
using App.Core.Domain.Treasury.Receipts;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.Poses;
using App.Core.Domain.Treasury.ReceivableChecks;
using App.Core.Domain.Treasury.ReceivableCheckBankings;
using App.Core.Domain.Common.BarcodeTemplates;
using App.Core.Domain.Trade.SalesPrices;
using App.Core.Domain.Trade.SalesInvoices;
using App.Core.Domain.Trade.PurchaseInvoices;
using App.Core.Domain.Trade.SalesReturnInvoices;
using App.Core.Domain.Trade.PurchaseReturnInvoices;
using App.Core.Domain.Trade.SalesProformaInvoices;
using App.Core.Domain.Common.Expenses;
using App.Core.Domain.Expenses.ExpenseInvoices;
using App.Core.Domain.Inventory.WarehouseReceipts;
using App.Core.Domain.Inventory.WarehouseIssues;
using App.Core.Domain.Inventory.WarehouseTransfers;
using App.Core.Domain.Treasury.Payments;
using App.Core.Domain.Treasury.PayableChecks;
using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Treasury.PayableCheckTransactions;

namespace App.Infrastructures.Persistence
{
    public class WriteDbContext : IdentityDbContext<User, Role, int, UserClaim, UserRole, UserLogin, RoleClaim, UserToken>
    {
        public WriteDbContext(DbContextOptions<WriteDbContext> options) : base(options)
        {
        }

        #region Common
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<BankAccountOpening> BankAccountOpenings { get; set; }
        public DbSet<Bank> Banks { get; set; }
        public DbSet<BarcodeTemplate> BarcodeTemplates { get; set; }
        public DbSet<CashDesk> CashDesks { get; set; }
        public DbSet<DetailAccount> DetailAccounts { get; set; }
        public DbSet<CashDeskOpening> CashDeskOpenings { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<FiscalPeriod> FiscalPeriods { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<ItemOpening> ItemOpenings { get; set; }
        public DbSet<ItemCode> ItemCodes { get; set; }
        public DbSet<ItemUnit> ItemUnits { get; set; }
        public DbSet<Party> Parties { get; set; }
        public DbSet<PartyOpening> PartyOpenings { get; set; }
        //public DbSet<PartySummary> PartySummaries { get; set; }
        public DbSet<Pos> Poses { get; set; }
        public DbSet<PosOpening> PosOpenings { get; set; }
        public DbSet<SaleType> SaleTypes { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Unit> Units { get; set; }

        //public DbSet<TransactionHistory> TransactionHistories { get; set; }
        //public DbSet<TransactionSummary> DetailedAccountSummaries { get; set; }

        #endregion

        #region Core

        public DbSet<Sequence> Sequences { get; set; }
        public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }

        #endregion

        #region Expenses

        public DbSet<ExpenseInvoice> ExpenseInvoices { get; set; }
        public DbSet<ExpenseInvoiceLine> ExpenseInvoiceLines { get; set; }
        public DbSet<ExpenseInvoiceClaim> ExpenseInvoiceClaims { get; set; }

        #endregion

        #region Inventory

        public DbSet<WarehouseIssue> WarehouseIssues { get; set; }
        public DbSet<WarehouseIssueLine> WarehouseIssueLines { get; set; }
        public DbSet<WarehouseIssueClaim> WarehouseIssueClaims { get; set; }

        public DbSet<WarehouseReceipt> WarehouseReceipts { get; set; }
        public DbSet<WarehouseReceiptLine> WarehouseReceiptLines { get; set; }
        public DbSet<WarehouseReceiptClaim> WarehouseReceiptClaims { get; set; }

        public DbSet<WarehouseTransfer> WarehouseTransfers { get; set; }
        public DbSet<WarehouseTransferLine> WarehouseTransferLines { get; set; }
        public DbSet<WarehouseTransferClaim> WarehouseTransferClaims { get; set; }

        #endregion

        #region Trade

        public DbSet<SalesPrice> SalesPrices { get; set; }

        #endregion

        #region Purchasing

        public DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }
        public DbSet<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; }
        public DbSet<PurchaseInvoiceCliam> PurchaseInvoiceClaims { get; set; }
        public DbSet<PurchaseReturnInvoice> PurchaseReturnInvoices { get; set; }
        public DbSet<PurchaseReturnInvoiceItem> PurchaseReturnInvoiceItems { get; set; }
        public DbSet<PurchaseReturnInvoiceCliam> PurchaseReturnInvoiceClaims { get; set; }

        #endregion

        #region Sales

        public DbSet<SalesInvoice> SalesInvoices { get; set; }
        public DbSet<SalesInvoiceItem> SalesInvoiceItems { get; set; }
        public DbSet<SalesInvoiceCliam> SalesInvoiceClaims { get; set; }

        public DbSet<SalesReturnInvoice> SalesReturnInvoices { get; set; }
        public DbSet<SalesReturnInvoiceItem> SalesReturnInvoiceItems { get; set; }
        public DbSet<SalesReturnInvoiceCliam> SalesReturnInvoiceClaims { get; set; }

        public DbSet<SalesProformaInvoice> SalesProformaInvoices { get; set; }
        public DbSet<SalesProformaInvoiceItem> SalesProformaInvoiceItems { get; set; }
        public DbSet<SalesProformaInvoiceCliam> SalesProformaInvoiceClaims { get; set; }

        #endregion

        #region Treasury

        public DbSet<PayableCheck> PayableChecks{ get; set; }
        public DbSet<PayableCheckTransaction> PayableCheckTransactions { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentCheck> PaymentChecks { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<ReceiptCash> ReceiptCashes { get; set; }
        public DbSet<ReceiptPosTransaction> ReceiptPosTransactions { get; set; }
        public DbSet<ReceiptBankTransfer> ReceiptBankTransfers { get; set; }
        public DbSet<ReceiptDiscount> ReceiptDiscounts { get; set; }
        public DbSet<ReceiptCheck> ReceiptChecks { get; set; }
        public DbSet<ReceivableCheck> ReceivableChecks { get; set; }
        public DbSet<ReceivableCheckHistory> ReceivableCheckHistories { get; set; }
        public DbSet<ReceivableCheckTransaction> ReceivableCheckTransactions { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyVersionableEntitiesConfiguration();
            modelBuilder.ApplyAuditableEntitiesConfiguration();
            modelBuilder.ApplyProccesableEntitiesConfiguration();
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<Payment>()
                .Property(x => x.Id)
                .ValueGeneratedNever();

            modelBuilder.Entity<PayableCheck>()
                .Property(x => x.Id)
                .ValueGeneratedNever();

            modelBuilder.Entity<PayableCheckTransaction>()
                .Property(x => x.Id)
                .ValueGeneratedNever();
        }

        public async Task GetAppLockAsync(string resource, CancellationToken cancellationToken = default)
        {
            var query = @"
EXEC sp_getapplock @Resource = @resource, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = @@LOCK_TIMEOUT
";
            var resultParam = new SqlParameter("@result", SqlDbType.Int) { Direction = ParameterDirection.ReturnValue };
            var resourceParam = new SqlParameter("@resource", resource);

            await Database.ExecuteSqlRawAsync(query, resultParam, resourceParam);

            int lockResult = (int)resultParam.Value;
            if (lockResult < 0)
                throw new InvalidOperationException($"Failed to acquire lock '{resource}'. Error code: {lockResult}");
        }

        public async Task<TResult> GenerateNextSequenceAsync<TEntity, TResult>(CancellationToken cancellationToken = default)
            where TEntity : class
            where TResult : INumber<TResult>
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
            var id = await connection.ExecuteScalarAsync<TResult>(query, param);
            return id;
        }
    }
}
