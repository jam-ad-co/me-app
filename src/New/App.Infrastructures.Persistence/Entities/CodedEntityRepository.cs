using App.Shared.Domain;
using App.Framework.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using App.Shared.Domain.Entites;
using App.Core.Domain.Common.FiscalPeriods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace App.Infrastructures.Persistence.Entities
{
    public abstract class CodedEntityRepository<TEntity, TPrimaryKey> :
        Repository<TEntity, TPrimaryKey>,
        ICodedEntityRepository<TEntity, TPrimaryKey>
        where TEntity : Entity<TPrimaryKey>, IHaveCode
        where TPrimaryKey : INumber<TPrimaryKey>
    {
        protected CodedEntityRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public async Task<string> GenerateNextCodeAsync(long initialCode = 0, CancellationToken cancellationToken = default)
        {
            var entityType = ApplicationDbContext.Model.FindEntityType(typeof(TEntity));
            var schema = entityType.GetSchema() ?? "dbo";
            var table = entityType.GetTableName();

            await ApplicationDbContext.GetAppLockAsync($"{schema}.{table}.Code", cancellationToken);

            var query = $@"
SELECT ISNULL(MAX(CAST(Code AS BIGINT)) + 1, {initialCode}) Value
    FROM {schema}.{table} 
    WHERE ISNUMERIC(Code) = 1";

            var result = await ApplicationDbContext.Database
                .SqlQueryRaw<long>(query)
                .FirstOrDefaultAsync();

            return result.ToString();
        }

        public async Task<TEntity> FindByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
        }

        public async Task<IReadOnlyList<TEntity>> FindByCodesAsync(IEnumerable<string> codes, CancellationToken cancellationToken = default)
        {
            if (codes == null) throw new ArgumentNullException(nameof(codes));

            if (!codes.Any())
                return [];

            return await DbSet.Where(x => codes.Contains(x.Code))
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return await DbSet.AnyAsync(x => x.Code == code, cancellationToken);
        }
    }
}
