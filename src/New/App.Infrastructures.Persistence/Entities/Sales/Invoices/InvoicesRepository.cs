using App.Core.Domain.Sales.Invoices;
using Microsoft.Extensions.DependencyInjection;
using App.Framework.DI;

namespace App.Infrastructures.Persistence.Entities.Sales.Invoices
{
    [ServiceRegistration(serviceType: typeof(IInvoicesRepository), lifetime: ServiceLifetime.Scoped)]
    public class InvoicesRepository : RepositoryForNumberedEntity<Invoice, long>, IInvoicesRepository
    {
        public InvoicesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
