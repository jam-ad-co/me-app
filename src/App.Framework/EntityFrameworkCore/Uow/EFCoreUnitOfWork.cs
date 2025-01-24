using App.Framework.Domain.Uow;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace App.Framework.EntityFrameworkCore.Uow
{
    public class EFCoreUnitOfWork<TDbContext> : IUnitOfWork
        where TDbContext : DbContext
    {
        private readonly TDbContext dbContext;
        private IDbContextTransaction transaction;

        public EFCoreUnitOfWork(TDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public void BeginTransaction()
        {
            transaction = dbContext.Database.BeginTransaction();
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        public void CommitTransaction()
        {
            if (transaction == null)
                return;

            dbContext.SaveChanges();
            transaction.Commit();
            transaction = null;
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (transaction == null)
                return;

            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            transaction = null;
        }

        public void RollbackTransaction()
        {
            if (transaction == null)
                return;

            transaction.Rollback();
            transaction = null;
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (transaction == null)
                return;

            await transaction.RollbackAsync(cancellationToken);
            transaction = null;
        }
    }
}
