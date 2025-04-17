using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace App.Infrastructures.Persistence.Extensions
{
    public static class QueryableExtensions
    {
        public static async Task<short> NextAsync<T>(this IQueryable<T> source, Expression<Func<T, short>> selector, CancellationToken cancellationToken = default)
            where T : class
        {
            short max = 0;
            if (source.Any())
                max = await source.MaxAsync(selector, cancellationToken);

            return (short)(max + 1);
        }
    }
}
