using App.Core.Domain.Trade.PurchaseReturnInvoices;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Trade.PurchaseReturnInvoices
{
    [ServiceRegistration(serviceType: typeof(IPurchaseReturnInvoicesRepository), lifetime: ServiceLifetime.Scoped)]
    public class PurchaseReturnInvoicesRepository : NumberedEntityRepository<PurchaseReturnInvoice, long>, IPurchaseReturnInvoicesRepository
    {
        public PurchaseReturnInvoicesRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
