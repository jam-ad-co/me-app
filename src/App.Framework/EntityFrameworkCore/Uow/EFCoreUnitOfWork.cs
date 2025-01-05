using App.Framework.Domain.Uow;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace App.Framework.EntityFrameworkCore.Uow
{
    public class EFCoreUnitOfWork<TDbContext> : IUnitOfWork
        where TDbContext : DbContext
    {
        private readonly DbContext dbContext;
        private IDbContextTransaction transaction;

        public EFCoreUnitOfWork(DbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public void BeginTransaction()
        {
            transaction = dbContext.Database.BeginTransaction();
        }

        public async Task BeginTransactionAsync()
        {
            transaction = await dbContext.Database.BeginTransactionAsync();
        }

        public void CommitTransaction()
        {
            if (transaction == null)
                return;

            dbContext.SaveChanges();
            transaction.Commit();
            transaction = null;
        }

        public async Task CommitTransactionAsync()
        {
            if (transaction == null)
                return;

            await dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
            transaction = null;
        }

        public void RollbackTransaction()
        {
            if (transaction == null)
                return;

            transaction.Rollback();
            transaction = null;
        }

        public async Task RollbackTransactionAsync()
        {
            if (transaction == null)
                return;

            await transaction.RollbackAsync();
            transaction = null;
        }
    }
}
