using App.Core.Domain.Trade.PurchaseInvoices;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Trade.PurchaseInvoices
{
    [ServiceRegistration(serviceType: typeof(IPurchaseInvoicesRepository), lifetime: ServiceLifetime.Scoped)]
    public class PurchaseInvoicesRepository : RepositoryForNumberedEntity<PurchaseInvoice, long>, IPurchaseInvoicesRepository
    {
        public PurchaseInvoicesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
