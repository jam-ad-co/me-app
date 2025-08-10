using App.Shared.Domain;

namespace App.Core.Domain.Purchasing.PurchaseInvoices
{
    public interface IPurchaseInvoicesRepository : IRepositoryForNumberedEntity<PurchaseInvoice, long>
    {
    }
}
