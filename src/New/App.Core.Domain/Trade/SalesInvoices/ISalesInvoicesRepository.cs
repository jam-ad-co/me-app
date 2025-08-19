using App.Shared.Domain;

namespace App.Core.Domain.Trade.SalesInvoices
{
    public interface ISalesInvoicesRepository : IRepositoryForNumberedEntity<SalesInvoice, long>
    {
    }
}
