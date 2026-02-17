using App.Framework.Domain.Entities;
using App.Framework.Exceptions;
using App.Shared.Domain;
using App.Shared.Domain.Entites;
using App.Shared.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace App.Shared.Extensions
{
    public static class NumberedEntityRepositoryExtensions
    {
        [Obsolete("should remove")]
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

        [Obsolete("should remove")]
        public static async Task<long> EnsureValidNumberAsync<TEntity, TKey>(this INumberedEntityRepository<TEntity, TKey> repository, IHaveNumber entity, short fiscalPeriodId, long number, CancellationToken cancellationToken = default)
            where TEntity : Entity<TKey>, IHaveNumber
            where TKey : INumber<TKey>
        {
            if (entity.Number != number)
                return await repository.EnsureValidNumberAsync(fiscalPeriodId, number, cancellationToken);

            return number;
        }

        public static async Task<long> ValidateOrGenerateNumber<T, TId>(this INumberedEntityRepository<T, TId> repository,
            short fiscalPeriodId,
            long number,
            CancellationToken cancellationToken = default)
            where T : Entity<TId>, IHaveNumber
            where TId : INumber<TId>
        {
            if (number <= 0)
                return await repository.GenerateNextNumberAsync(fiscalPeriodId, cancellationToken);

            await repository.EnsureNumberIsUniqueAsync(fiscalPeriodId, number, cancellationToken);

            return number;
        }

        public static async Task EnsureNumberIsUniqueAsync<T, TId>(this INumberedEntityRepository<T, TId> repository,
            short fiscalPeriodId,
            long number,
            CancellationToken cancellationToken = default)
            where T : Entity<TId>, IHaveNumber
            where TId : INumber<TId>
        {
            if (await repository.NumberExistsAsync(fiscalPeriodId, number, cancellationToken))
                throw new ConflictException("شماره تکراری است.");
        }
    }

    public static class CodedEntityRepositoryExtensions 
    {
        public static async Task EnsureCodeIsUniqueAsync<T, TId>(this ICodedEntityRepository<T, TId> repository, 
            string code, 
            CancellationToken cancellationToken = default)
            where T : Entity<TId>, IHaveCode
            where TId : INumber<TId>
        {
            if (await repository.CodeExistsAsync(code, cancellationToken))
                throw new ConflictException("کد تکراری است.");
        }
    }

    public static class RepositoryExtensions
    {
        public static async Task EnsureTitleIsUniqueAsync<T, TId>(this IRepository<T, TId> repository,
            string title,
            CancellationToken cancellationToken = default)
            where T : Entity<TId>, IHaveTitle
            where TId : INumber<TId>
        {
            if (await repository.GetAll().AnyAsync(x => x.Title == title, cancellationToken))
                throw new ConflictException("عنوان تکراری است.");
        }

        public static async Task<T> FindOrThrowAsync<T, TId>(this IRepository<T, TId> repository,
            TId id,
            CancellationToken cancellationToken = default)
            where T : Entity<TId>
            where TId : INumber<TId>
        {
            return await repository.FindOrThrowAsync(id,
                () => new NotFoundException(),
                cancellationToken);
        }

        public static async Task<T> FindDependencyOrThrowAsync<T, TId>(this IRepository<T, TId> repository,
            TId id,
            CancellationToken cancellationToken = default)
            where T : Entity<TId>
            where TId : INumber<TId>
        {
            return await repository.FindOrThrowAsync(id, 
                () => new BadRequestException(), 
                cancellationToken);
        }

        public static async Task<T> FindOrThrowAsync<T, TId>(this IRepository<T, TId> repository,
            TId id,
            Func<Exception> exceptionFactory,
            CancellationToken cancellationToken = default)
            where T : Entity<TId>
            where TId : INumber<TId>
        {
            var entity = await repository.FindByIdAsync(id, cancellationToken);
            if (entity == null)
                throw exceptionFactory();

            return entity;
        }
    }
}
