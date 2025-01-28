using App.Core.Domain.Banks.Contracts;
using App.Core.Domain.Banks.Entities;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Banks
{
    [ServiceRegistration(serviceType: typeof(IBanksRepository), lifetime: ServiceLifetime.Scoped)]
    public class BanksRepository : Repository<Bank, long>, IBanksRepository
    {
        public BanksRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextIdAsync(cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Banks
                .AnyAsync(x => x.Title == title, cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(long currentId, string newTitle, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Banks
                .AnyAsync(x => x.Title == newTitle && x.Id != currentId, cancellationToken);
        }
    }
}
