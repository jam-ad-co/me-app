namespace App.Framework.Domain.Uow
{
    public interface IUnitOfWork
    {
        void BeginTransaction();
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);

        void CommitTransaction();
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);

        void RollbackTransaction();
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
