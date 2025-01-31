using App.Framework.Domain.Entities;

namespace App.Core.Domain
{
    public interface IRepository<TEntity, TPrimaryKey>
        where TEntity : AggregateRoot<TPrimaryKey>
    {
        Task<TPrimaryKey> GenerateNextIdAsync(CancellationToken cancellationToken = default);
        IQueryable<TEntity> GetAll();
        Task<TEntity> GetAsync(TPrimaryKey id, CancellationToken cancellationToken = default);
        Task AddAsync(TEntity bank, CancellationToken cancellationToken = default);
        Task UpdateAsync(TEntity bank, CancellationToken cancellationToken = default);
        Task RemoveAsync(TEntity bank, CancellationToken cancellationToken = default);
    }
}
