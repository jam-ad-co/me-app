using App.Core.Domain.Trade.PurchaseReturnInvoices;
using App.Shared.Domain;

namespace App.Core.Domain.Trade.PurchaseReturnInvoices
{
    public interface IPurchaseReturnInvoicesRepository : INumberedEntityRepository<PurchaseReturnInvoice, long>
    {
    }
}
