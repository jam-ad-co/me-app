using App.Core.Domain.Trade.SalesProformaInvoices;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Trade.SalesProformaInvoices
{
    [ServiceRegistration(serviceType: typeof(ISalesProformaInvoicesRepository), lifetime: ServiceLifetime.Scoped)]
    public class SalesProformaInvoicesRepository : NumberedEntityRepository<SalesProformaInvoice, long>, ISalesProformaInvoicesRepository
    {
        public SalesProformaInvoicesRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
