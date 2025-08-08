using App.Core.Domain.Common.Banks;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.Banks
{
    [ServiceRegistration(serviceType: typeof(IBanksRepository), lifetime: ServiceLifetime.Scoped)]
    public class BanksRepository : Repository<Bank, short>, IBanksRepository
    {
        public BanksRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Banks
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }
}
