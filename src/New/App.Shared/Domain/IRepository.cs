using App.Framework.Domain.Entities;
using App.Shared.Domain.Entites;
using System.Numerics;

namespace App.Shared.Domain
{
    public interface IRepository<TEntity, TPrimaryKey>
        where TEntity : Entity<TPrimaryKey>
        where TPrimaryKey : INumber<TPrimaryKey>
    {
        IQueryable<TEntity> GetAll();
        Task<TPrimaryKey> GenerateNextIdAsync(CancellationToken cancellationToken = default);
        Task<TEntity> FindByIdAsync(TPrimaryKey id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TEntity>> FindByIdsAsync(IEnumerable<TPrimaryKey> ids, CancellationToken cancellationToken = default);
        Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

        [Obsolete("This methos is wrong. in DDD just one aggregate should save.")]
        Task AddAsync(IEnumerable<TEntity> entites, CancellationToken cancellationToken = default);
        Task RemoveAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task RemoveAsync(IEnumerable<TEntity> entites, CancellationToken cancellationToken = default);
    }

    public interface INumberedEntityRepository<TEntity, TPrimaryKey> : IRepository<TEntity, TPrimaryKey>
        where TEntity : Entity<TPrimaryKey>, IHaveNumber
        where TPrimaryKey : INumber<TPrimaryKey>
    {
        Task<long> GenerateNextNumberAsync(short fiscalPeriodId, CancellationToken cancellationToken = default);
        Task<TEntity> FindByNumberAsync(short fiscalPeriodId, long number, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TEntity>> FindByNumbersAsync(short fiscalPeriodId, IEnumerable<long> numbers, CancellationToken cancellationToken = default);
        Task<bool> NumberExistsAsync(short fiscalPeriodId, long number, CancellationToken cancellationToken = default);
    }

    public interface ICodedEntityRepository<TEntity, TPrimaryKey> : IRepository<TEntity, TPrimaryKey> 
        where TEntity : Entity<TPrimaryKey>, IHaveCode
        where TPrimaryKey : INumber<TPrimaryKey>
    {
        Task<string> GenerateNextCodeAsync(long initialCode = 0, CancellationToken cancellationToken = default);
        Task<TEntity> FindByCodeAsync(string code, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TEntity>> FindByCodesAsync(IEnumerable<string> codes, CancellationToken cancellationToken = default);
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
    }
}
