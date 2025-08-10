using App.Core.Domain.Sales.Invoices;
using Microsoft.Extensions.DependencyInjection;
using App.Framework.DI;

namespace App.Infrastructures.Persistence.Entities.Sales.Invoices
{
    [ServiceRegistration(serviceType: typeof(ISalesInvoicesRepository), lifetime: ServiceLifetime.Scoped)]
    public class SalesInvoicesRepository : RepositoryForNumberedEntity<SalesInvoice, long>, ISalesInvoicesRepository
    {
        public SalesInvoicesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
