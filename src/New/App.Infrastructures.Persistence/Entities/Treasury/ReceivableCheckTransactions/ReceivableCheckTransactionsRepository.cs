using App.Core.Domain.Treasury.ReceivableCheckBankings;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Treasury.ReceivableCheckTransactions
{
    [ServiceRegistration(serviceType: typeof(IReceivableCheckTransactionsRepository), lifetime: ServiceLifetime.Scoped)]
    public class ReceivableCheckTransactionsRepository : RepositoryForNumberedEntity<ReceivableCheckTransaction, long>, IReceivableCheckTransactionsRepository
    {
        public ReceivableCheckTransactionsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
