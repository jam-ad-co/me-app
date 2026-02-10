using App.Framework.Domain.Entities;
using App.Shared.Domain.Entites;
using System.Numerics;

namespace App.Shared.Domain
{
    public interface IRepository<TEntity, TPrimaryKey>
        where TEntity : Entity<TPrimaryKey>
        where TPrimaryKey : INumber<TPrimaryKey>
    {
        Task<TPrimaryKey> GenerateNextIdAsync(CancellationToken cancellationToken = default);
        IQueryable<TEntity> GetAll();
        Task<TEntity> GetByIdAsync(TPrimaryKey id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TEntity>> GetByIdsAsync(IEnumerable<TPrimaryKey> ids, CancellationToken cancellationToken = default);
        Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task AddAsync(IEnumerable<TEntity> entites, CancellationToken cancellationToken = default);
        Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(IEnumerable<TEntity> entites, CancellationToken cancellationToken = default);
        Task RemoveAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task RemoveAsync(IEnumerable<TEntity> entites, CancellationToken cancellationToken = default);
    }

    public interface INumberedEntityRepository<TEntity, TPrimaryKey> : IRepository<TEntity, TPrimaryKey>
        where TEntity : Entity<TPrimaryKey>, IHaveNumber
        where TPrimaryKey : INumber<TPrimaryKey>
    {
        Task<long> GenerateNextNumberAsync(short fiscalPeriodId, CancellationToken cancellationToken = default);
        Task<TEntity> GetByNumberAsync(short fiscalPeriodId, long number, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TEntity>> GetByNumbersAsync(short fiscalPeriodId, IEnumerable<long> numbers, CancellationToken cancellationToken = default);
        Task<bool> NumberExistsAsync(short fiscalPeriodId, long number, CancellationToken cancellationToken = default);
    }

    public interface ICodedEntityRepository<TEntity, TPrimaryKey> : IRepository<TEntity, TPrimaryKey> 
        where TEntity : Entity<TPrimaryKey>, IHaveCode
        where TPrimaryKey : INumber<TPrimaryKey>
    {
        Task<string> GenerateNextCodeAsync(long initialCode = 0, CancellationToken cancellationToken = default);
        Task<TEntity> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TEntity>> GetByCodesAsync(IEnumerable<string> codes, CancellationToken cancellationToken = default);
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
    }
}
