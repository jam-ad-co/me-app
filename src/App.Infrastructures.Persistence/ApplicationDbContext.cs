using App.Core.Domain.Accounting.Accounts.Entities;
using App.Core.Domain.Accounting.DetailedAccounts.Entites;
using App.Core.Domain.BankAccounts.Entities;
using App.Core.Domain.Banks.Entities;
using App.Core.Domain.Categories.Entities;
using App.Core.Domain.FiscalYears.Entities;
using App.Core.Domain.SaleTypes.Entities;
using App.Core.Domain.Stocks.Entites;
using App.Core.Domain.Units.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Reflection;

namespace App.Infrastructures.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        #region accounting

        public DbSet<Account> Accounts { get; set; }
        public DbSet<DetailedAccount> DetailedAccounts { get; set; }

        #endregion

        public DbSet<Bank> Banks { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SaleType> SaleTypes { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<FiscalYear> FiscalYears { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasSequence<long>("ApplicationSequence")
                .StartsAt(1)
                .IncrementsBy(1);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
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
    }
}
