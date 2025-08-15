using App.Core.Domain.Treasury.ReceivableChecks;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Treasury.ReceivableChecks
{
    [ServiceRegistration(serviceType: typeof(IReceivableChecksRepository), lifetime: ServiceLifetime.Scoped)]
    public class ReceivableChecksRepository : Repository<ReceivableCheck, long>, IReceivableChecksRepository
    {
        public ReceivableChecksRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
