using App.Core.Domain.Common.Items;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.Items
{
    [ServiceRegistration(serviceType: typeof(IItemsRepository), lifetime: ServiceLifetime.Scoped)]
    public class ItemsRepository : Repository<Item, int>, IItemsRepository
    {
        private readonly ApplicationDbContext applicationDbContext;

        public ItemsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
            this.applicationDbContext = applicationDbContext;
        }

        public override async Task<int> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return (int)await applicationDbContext.GenerateNextSequenceAsync<Item>(cancellationToken);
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
