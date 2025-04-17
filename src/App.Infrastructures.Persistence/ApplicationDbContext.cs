using App.Core.Domain.Accounting.Accounts.Entities;
using App.Core.Domain.Categories.Entities;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.FinancialPeriods;
using App.Core.Domain.SaleTypes.Entities;
using App.Core.Domain.Stocks.Entites;
using App.Core.Domain.Core.Sequences;
using App.Core.Domain.Units.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Dapper;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.BankAccountTransactions;
using App.Infrastructures.Persistence.Extensions;
using App.Framework.EntityFrameworkCore.Extensions;

namespace App.Infrastructures.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        #region Core
        public DbSet<Sequence> Sequences { get; set; }
        #endregion

        #region Accounting

        public DbSet<Account> Accounts { get; set; }
        public DbSet<DetailedAccount> DetailedAccounts { get; set; }

        #endregion

        #region Common

        public DbSet<FinancialPeriod> FinancialPeriods { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<BankAccountTransaction> BankAccountTransactions { get; set; }

        #endregion

        public DbSet<Unit> Units { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SaleType> SaleTypes { get; set; }
        public DbSet<Stock> Stocks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyNumberVersionedEntitiesConfiguration();
            modelBuilder.ApplyAuditableEntitiesConfiguration();
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.HasSequence<long>("ApplicationSequence")
                .StartsAt(1)
                .IncrementsBy(1);
        }

        public async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            SqlParameter nextValue = new SqlParameter("@nextValue", System.Data.SqlDbType.BigInt)
            {
                Direction = System.Data.ParameterDirection.Output
            };

            await Database.ExecuteSqlRawAsync("SELECT @nextValue = (NEXT VALUE FOR ApplicationSequence)", nextValue);
             
            return (long)nextValue.Value;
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
