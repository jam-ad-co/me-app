using App.Shared.Domain;

namespace App.Core.Domain.Trade.PurchaseInvoices
{
    public interface IPurchaseInvoicesRepository : INumberedEntityRepository<PurchaseInvoice, long>
    {
    }
}
