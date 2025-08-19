using Microsoft.Extensions.DependencyInjection;
using App.Framework.DI;
using App.Core.Domain.Trade.SalesInvoices;

namespace App.Infrastructures.Persistence.Entities.Trade.SalesInvoices
{
    [ServiceRegistration(serviceType: typeof(ISalesInvoicesRepository), lifetime: ServiceLifetime.Scoped)]
    public class SalesInvoicesRepository : RepositoryForNumberedEntity<SalesInvoice, long>, ISalesInvoicesRepository
    {
        public SalesInvoicesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
