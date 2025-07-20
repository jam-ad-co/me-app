using App.Framework.Domain.Entities;

namespace App.Shared.Domain
{
    public interface IRepository<TEntity, TPrimaryKey>
        where TEntity : AggregateRoot<TPrimaryKey>
    {
        Task<TPrimaryKey> GenerateNextIdAsync(CancellationToken cancellationToken = default);
        IQueryable<TEntity> GetAll();
        Task<TEntity> GetAsync(TPrimaryKey id, CancellationToken cancellationToken = default);
        Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task RemoveAsync(TEntity entity, CancellationToken cancellationToken = default);
    }
}
