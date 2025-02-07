using App.Core.Domain.SaleTypes.Contracts;
using App.Core.Domain.SaleTypes.Entities;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.SaleTypes
{
    [ServiceRegistration(serviceType: typeof(ISaleTypesRepository), lifetime: ServiceLifetime.Scoped)]
    public class SaleTypesRepository : Repository<SaleType, long>, ISaleTypesRepository
    {
        public SaleTypesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextIdAsync(cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.SaleTypes
                .AnyAsync(x => x.Title == title, cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(long currentId, string newTitle, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.SaleTypes
                .AnyAsync(x => x.Title == newTitle && x.Id != currentId, cancellationToken);
        }
    }
}
