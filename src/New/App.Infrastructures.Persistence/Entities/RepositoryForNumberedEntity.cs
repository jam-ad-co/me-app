using App.Shared.Domain;
using App.Framework.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using App.Shared.Domain.Entites;
using App.Infrastructures.Persistence.Extensions;

namespace App.Infrastructures.Persistence.Entities
{
    public abstract class RepositoryForNumberedEntity<TEntity, TPrimaryKey> :
        Repository<TEntity, TPrimaryKey>,
        IRepositoryForNumberedEntity<TEntity, TPrimaryKey>
        where TEntity : AggregateRoot<TPrimaryKey>, IHaveNumber
        where TPrimaryKey : INumber<TPrimaryKey>
    {
        protected RepositoryForNumberedEntity(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public async Task<long> GenerateNextNumberAsync(short financialPeriodId, CancellationToken cancellationToken = default)
        {
            var entityType = ApplicationDbContext.Model.FindEntityType(typeof(TEntity));
            var schema = entityType.GetSchema() ?? "dbo";
            var tableName = entityType.GetTableName();

            await ApplicationDbContext.GetAppLockAsync($"{schema}.{tableName}.Number", cancellationToken);

            return await DbSet.Where(x => x.FinancialPeriodId == financialPeriodId)
                .NextAsync(x => x.Number);
        }

        public async Task<bool> NumberExistsAsync(short financialPeriodId, long number, CancellationToken cancellationToken = default)
        {
            return await DbSet.AnyAsync(x => x.FinancialPeriodId == financialPeriodId 
                && x.Number == number, cancellationToken);
        }
    }
}
