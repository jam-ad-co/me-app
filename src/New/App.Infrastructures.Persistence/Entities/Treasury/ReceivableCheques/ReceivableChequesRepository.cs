using App.Core.Domain.Treasury.ReceivableCheques;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Treasury.ReceivableCheques
{
    [ServiceRegistration(serviceType: typeof(IReceivableChequeRepository), lifetime: ServiceLifetime.Scoped)]
    public class ReceivableChequesRepository : Repository<ReceivableCheque, long>, IReceivableChequeRepository
    {
        public ReceivableChequesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
