using App.Core.Domain.Treasury.PayableChecks;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Treasury.PayableChecks
{
    [ServiceRegistration(serviceType: typeof(IPayableCheckRepository), lifetime: ServiceLifetime.Scoped)]
    public class PayableCheckRepository : Repository<PayableCheck, long>, IPayableCheckRepository
    {
        public PayableCheckRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
