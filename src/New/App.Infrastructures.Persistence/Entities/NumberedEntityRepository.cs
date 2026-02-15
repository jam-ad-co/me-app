using App.Shared.Domain;
using App.Framework.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using App.Shared.Domain.Entites;
using App.Infrastructures.Persistence.Extensions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace App.Infrastructures.Persistence.Entities
{
    public abstract class NumberedEntityRepository<TEntity, TPrimaryKey> :
        Repository<TEntity, TPrimaryKey>,
        INumberedEntityRepository<TEntity, TPrimaryKey>
        where TEntity : Entity<TPrimaryKey>, IHaveNumber
        where TPrimaryKey : INumber<TPrimaryKey>
    {
        protected NumberedEntityRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public async Task<long> GenerateNextNumberAsync(short fiscalPeriodId, CancellationToken cancellationToken = default)
        {
            var entityType = ApplicationDbContext.Model.FindEntityType(typeof(TEntity));
            var schema = entityType.GetSchema() ?? "dbo";
            var tableName = entityType.GetTableName();

            await ApplicationDbContext.GetAppLockAsync($"{schema}.{tableName}.Number", cancellationToken);

            return await DbSet.Where(x => x.FiscalPeriodId == fiscalPeriodId)
                .NextAsync(x => x.Number);
        }

        public async Task<TEntity> FindByNumberAsync(short fiscalPeriodId, long number, CancellationToken cancellationToken = default)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.FiscalPeriodId == fiscalPeriodId 
                && x.Number == number, cancellationToken);
        }

        public async Task<IReadOnlyList<TEntity>> FindByNumbersAsync(short fiscalPeriodId, IEnumerable<long> numbers, CancellationToken cancellationToken = default)
        {
            if (numbers == null) throw new ArgumentNullException(nameof(numbers));

            if (!numbers.Any())
                return [];

            return await DbSet.Where(x => x.FiscalPeriodId == fiscalPeriodId && numbers.Contains(x.Number))
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> NumberExistsAsync(short fiscalPeriodId, long number, CancellationToken cancellationToken = default)
        {
            return await DbSet.AnyAsync(x => x.FiscalPeriodId == fiscalPeriodId 
                && x.Number == number, cancellationToken);
        }
    }
}
