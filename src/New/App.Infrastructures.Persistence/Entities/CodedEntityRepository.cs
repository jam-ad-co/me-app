using App.Shared.Domain;
using App.Framework.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using App.Shared.Domain.Entites;

namespace App.Infrastructures.Persistence.Entities
{
    public abstract class CodedEntityRepository<TEntity, TPrimaryKey> :
        Repository<TEntity, TPrimaryKey>,
        ICodedEntityRepository<TEntity, TPrimaryKey>
        where TEntity : AggregateRoot<TPrimaryKey>, IHaveCode
        where TPrimaryKey : INumber<TPrimaryKey>
    {
        protected CodedEntityRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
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

        public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return await DbSet.AnyAsync(x => x.Code == code, cancellationToken);
        }
    }
}
