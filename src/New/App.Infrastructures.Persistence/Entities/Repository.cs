using App.Shared.Domain;
using App.Framework.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace App.Infrastructures.Persistence.Entities
{
    public abstract class Repository<TEntity, TPrimaryKey> : IRepository<TEntity, TPrimaryKey>
        where TEntity : AggregateRoot<TPrimaryKey>
        where TPrimaryKey : INumber<TPrimaryKey>
    {
        protected readonly ApplicationDbContext ApplicationDbContext;
        protected readonly DbSet<TEntity> DbSet;

        protected Repository(ApplicationDbContext applicationDbContext)
        {
            ApplicationDbContext = applicationDbContext;
            DbSet = applicationDbContext.Set<TEntity>();
        }

        public virtual async Task<TPrimaryKey> GenerateNextIdAsync(CancellationToken cancellationToken = default) 
        {
            return await ApplicationDbContext.GenerateNextSequenceAsync<TEntity, TPrimaryKey>(cancellationToken);
        }

        public virtual IQueryable<TEntity> GetAll()
        {
            return DbSet.AsNoTracking();
        }

        public virtual async Task<TEntity> GetAsync(TPrimaryKey id, CancellationToken cancellationToken = default)
        {
            return await DbSet.FindAsync(id, cancellationToken);
        }

        public virtual async Task<IReadOnlyList<TEntity>> GetAsync(IEnumerable<TPrimaryKey> ids, CancellationToken cancellationToken = default)
        {
            if (ids == null) throw new ArgumentNullException(nameof(ids));

            if (!ids.Any())
                return new List<TEntity>();

            return await DbSet.Where(x => ids.Contains(x.Id))
                .ToListAsync(cancellationToken);
        }

        public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            await DbSet.AddAsync(entity, cancellationToken);
        }

        public virtual async Task AddAsync(IEnumerable<TEntity> entites, CancellationToken cancellationToken = default)
        {
            await DbSet.AddRangeAsync(entites, cancellationToken);
        }

        public virtual Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            DbSet.Update(entity);
            return Task.CompletedTask;
        }

        public virtual Task UpdateAsync(IEnumerable<TEntity> entites, CancellationToken cancellationToken = default)
        {
            DbSet.UpdateRange(entites);
            return Task.CompletedTask;
        }

        public virtual Task RemoveAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            DbSet.Remove(entity);
            return Task.CompletedTask;
        }

        public Task RemoveAsync(IEnumerable<TEntity> entites, CancellationToken cancellationToken = default)
        {
            DbSet.RemoveRange(entites);
            return Task.CompletedTask;
        }
    }
}
