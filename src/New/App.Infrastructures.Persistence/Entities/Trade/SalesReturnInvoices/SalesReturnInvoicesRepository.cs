using App.Core.Domain.Trade.SalesReturnInvoices;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Trade.SalesReturnInvoices
{
    [ServiceRegistration(serviceType: typeof(ISalesReturnInvoicesRepository), lifetime: ServiceLifetime.Scoped)]
    public class SalesReturnInvoicesRepository : NumberedEntityRepository<SalesReturnInvoice, long>, ISalesReturnInvoicesRepository
    {
        public SalesReturnInvoicesRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
