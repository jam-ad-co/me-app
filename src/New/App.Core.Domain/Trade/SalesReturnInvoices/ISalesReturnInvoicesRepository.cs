using App.Shared.Domain;

namespace App.Core.Domain.Trade.SalesReturnInvoices
{
    public interface ISalesReturnInvoicesRepository : INumberedEntityRepository<SalesReturnInvoice, long>
    {
    }
}
