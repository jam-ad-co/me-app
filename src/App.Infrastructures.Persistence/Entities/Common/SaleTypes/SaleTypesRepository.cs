using App.Core.Domain.Common.SaleTypes;
using App.Core.Domain.Common.SaleTypes.Entities;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.SaleTypes
{
    [ServiceRegistration(serviceType: typeof(ISaleTypesRepository), lifetime: ServiceLifetime.Scoped)]
    public class SaleTypesRepository : Repository<SaleType, short>, ISaleTypesRepository
    {
        public SaleTypesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return (short)await ApplicationDbContext.GenerateNextSequenceAsync<SaleType>(cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.SaleTypes
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }
}
