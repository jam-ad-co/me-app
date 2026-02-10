using App.Framework.Domain.Entities;
using App.Shared.Domain;
using App.Shared.Domain.Entites;
using App.Shared.Domain.Exceptions;
using System.Numerics;

namespace App.Shared.Extensions
{
    public static class NumberedEntityRepositoryExtensions
    {
        public static async Task<long> EnsureValidNumberAsync<TEntity, TKey>(this INumberedEntityRepository<TEntity, TKey> repository, short fiscalPeriodId, long number, CancellationToken cancellationToken = default)
            where TEntity : Entity<TKey>, IHaveNumber
            where TKey : INumber<TKey>
        {
            if (number <= 0)
                return await repository.GenerateNextNumberAsync(fiscalPeriodId, cancellationToken);
            else if (await repository.NumberExistsAsync(fiscalPeriodId, number, cancellationToken))
                throw FieldConflictException.Create("سند", "شماره");

            return number;
        }

        public static async Task<long> EnsureValidNumberAsync<TEntity, TKey>(this INumberedEntityRepository<TEntity, TKey> repository, IHaveNumber entity, short fiscalPeriodId, long number, CancellationToken cancellationToken = default)
            where TEntity : Entity<TKey>, IHaveNumber
            where TKey : INumber<TKey>
        {
            if (entity.Number != number)
                return await repository.EnsureValidNumberAsync(fiscalPeriodId, number, cancellationToken);

            return number;
        }
    }
}
