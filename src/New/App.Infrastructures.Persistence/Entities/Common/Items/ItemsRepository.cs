using App.Core.Domain.Common.Items;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.Items
{
    [ServiceRegistration(serviceType: typeof(IItemsRepository), lifetime: ServiceLifetime.Scoped)]
    public class ItemsRepository : Repository<Item, int>, IItemsRepository
    {
        private readonly WriteDbContext applicationDbContext;

        public ItemsRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
            this.applicationDbContext = applicationDbContext;
        }

        public override async Task<Item> FindByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await DbSet.Include(x => x.Units)
                .Include(x => x.Codes)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public override async Task<IReadOnlyList<Item>> FindByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
        {
            return await DbSet.Include(x => x.Units)
                .Include(x => x.Codes)
                .Where(x => ids.Contains(x.Id))
                .ToListAsync(cancellationToken);
        }

        public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return applicationDbContext.ItemCodes
                .AnyAsync(x => x.Code == code, cancellationToken);
        }

        public Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return applicationDbContext.Items
                .AnyAsync(x => x.Title == title, cancellationToken);
        }

    }
}
