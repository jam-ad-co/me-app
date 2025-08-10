using App.Core.Domain.Purchasing.PurchaseInvoices;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Purchasing.PurchaseInvoices
{
    [ServiceRegistration(serviceType: typeof(IPurchaseInvoicesRepository), lifetime: ServiceLifetime.Scoped)]
    public class PurchaseInvoicesRepository : RepositoryForNumberedEntity<PurchaseInvoice, long>, IPurchaseInvoicesRepository
    {
        public PurchaseInvoicesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
