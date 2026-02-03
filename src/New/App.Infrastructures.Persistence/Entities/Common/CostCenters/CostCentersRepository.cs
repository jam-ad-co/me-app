using App.Core.Domain.Common.CostCenters;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.CostCenters
{
    [ServiceRegistration(serviceType: typeof(ICostCentersRepository), lifetime: ServiceLifetime.Scoped)]
    public class CostCentersRepository : CodedEntityRepository<CostCenter, int>, ICostCentersRepository
    {
        public CostCentersRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default)
        {
            return ApplicationDbContext.CostCenters
                .AnyAsync(x => x.Title == title, cancellationToken);
        }
    }
}
