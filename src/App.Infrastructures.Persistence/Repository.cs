using App.Core.Domain;
using App.Framework.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructures.Persistence
{
    public abstract class Repository<TEntity, TPrimaryKey> : IRepository<TEntity, TPrimaryKey>
        where TEntity : AggregateRoot<TPrimaryKey>
    {
        protected readonly ApplicationDbContext ApplicationDbContext;
        protected readonly DbSet<TEntity> DbSet;
        
        protected Repository(ApplicationDbContext applicationDbContext)
        {
            ApplicationDbContext = applicationDbContext;
            DbSet = applicationDbContext.Set<TEntity>();
        }

        public abstract Task<TPrimaryKey> GenerateNextIdAsync(CancellationToken cancellationToken = default);
        
        public virtual IQueryable<TEntity> GetAll()
        {
            return DbSet.AsNoTracking();
        }

        public virtual async Task<TEntity> GetAsync(TPrimaryKey id, CancellationToken cancellationToken = default) 
        {
            return await DbSet.FindAsync(id, cancellationToken);
        }

        public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) 
        {
            await DbSet.AddAsync(entity, cancellationToken);
        }

        public virtual Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            DbSet.Update(entity);
            return Task.CompletedTask;
        }

        public virtual Task RemoveAsync(TEntity entity, CancellationToken cancellationToken = default) 
        {
            DbSet.Remove(entity);
            return Task.CompletedTask;
        }
    }
}
