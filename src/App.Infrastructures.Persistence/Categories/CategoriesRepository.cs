using App.Core.Domain.Categories.Contracts;
using App.Core.Domain.Categories.Entities;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Categories
{
    [ServiceRegistration(serviceType: typeof(ICategoriesRepository), lifetime: ServiceLifetime.Scoped)]
    public class CategoriesRepository : Repository<Category, long>, ICategoriesRepository
    {
        public CategoriesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextIdAsync(cancellationToken);
        }

        public async Task<bool> TitleAndTypeExistsAsync(string title, CategoryType type, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Categories
                .AnyAsync(x => x.Title == title && x.Type == type, cancellationToken);
        }

        public async Task<bool> TitleAndTypeExistsAsync(long currentId, string newTitle, CategoryType newType, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Categories
                .AnyAsync(x => x.Title == newTitle && x.Type == newType && x.Id != currentId, cancellationToken);
        }
    }

}
