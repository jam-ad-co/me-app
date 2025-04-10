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
        private int transactionCount = 0;

        public EFCoreUnitOfWork(TDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public void BeginTransaction()
        {
            if (transaction is null)
                transaction = dbContext.Database.BeginTransaction();

            transactionCount++;
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (transaction is null)
                transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

            transactionCount++;
        }

        public void CommitTransaction()
        {
            if (transaction == null)
                return;

            dbContext.SaveChanges();

            if (transactionCount == 1)
            {
                transaction.Commit();
                CloseTransaction();
            }
            else
                transactionCount--;
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (transaction == null)
                return;

            await dbContext.SaveChangesAsync(cancellationToken);

            if (transactionCount == 1) 
            {
                await transaction.CommitAsync(cancellationToken);
                CloseTransaction();
            }
            else
                transactionCount--;
        }

        public void RollbackTransaction()
        {
            if (transaction == null)
                return;

            if (transactionCount == 1)
            { 
                transaction.Rollback();
                CloseTransaction();
            }
            else
                transactionCount--;
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (transaction == null)
                return;

            if (transactionCount == 1)
            {
                await transaction.RollbackAsync(cancellationToken);
                CloseTransaction();
            }
            else
                transactionCount--;
        }

        private void CloseTransaction() 
        {
            transaction = null;
            transactionCount = 0;
        }
    }
}
