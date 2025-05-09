using App.Core.Domain.Common.CostCenters;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.CostCenters
{

    [ServiceRegistration(serviceType: typeof(ICostCentersRepository), lifetime: ServiceLifetime.Scoped)]
    public class CostCentersRepository : Repository<CostCenter, short>, ICostCentersRepository
    {
        public CostCentersRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return (short)await ApplicationDbContext.GenerateNextSequenceAsync<CostCenter>(cancellationToken);
        }

        public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.CostCenters
                .AnyAsync(x => x.Code == code, cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.CostCenters
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }
}
