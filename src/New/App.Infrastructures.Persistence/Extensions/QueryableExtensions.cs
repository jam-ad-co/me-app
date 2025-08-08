using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Numerics;

namespace App.Infrastructures.Persistence.Extensions
{
    public static class QueryableExtensions
    {
        public static async Task<TResult> NextAsync<TSource, TResult>(this IQueryable<TSource> source, Expression<Func<TSource, TResult>> selector, CancellationToken cancellationToken = default)
            where TResult : INumber<TResult>
        {
            TResult max = TResult.Zero;

            if (source.Any())
                max = await source.MaxAsync(selector);

            return ++max;
        }

        public static void RemoveRangeWhere<TEntity>(this DbSet<TEntity> dbSet, Expression<Func<TEntity, bool>> predicate)
            where TEntity : class
        {
            var entities = dbSet.Where(predicate).ToList();
            dbSet.RemoveRange(entities);
        }

        public static async Task RemoveRangeWhereAsync<TEntity>(this DbSet<TEntity> dbSet, Expression<Func<TEntity, bool>> predicate)
            where TEntity : class
        {
            var entities = await dbSet.Where(predicate).ToListAsync();
            dbSet.RemoveRange(entities);
        }

        public static IQueryable<TEntity> WhereIn<TEntity, TId>(this IQueryable<TEntity> source, Expression<Func<TEntity, TId>> idSelector, IEnumerable<TId> ids) 
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (idSelector == null) throw new ArgumentNullException(nameof(idSelector));

            var idList = ids?.ToList();
            if (idList == null || idList.Count == 0)
                return source.Where(_ => false);

            return source.Where(e => idList.Contains(EF.Property<TId>(e, GetMemberName(idSelector))));
        }

        private static string GetMemberName<TEntity, TId>(Expression<Func<TEntity, TId>> selector)
        {
            if (selector.Body is MemberExpression member) 
                return member.Member.Name;

            throw new ArgumentException("Only simple property selectors are supported (e.g. x => x.Id).");
        }
    }
}
